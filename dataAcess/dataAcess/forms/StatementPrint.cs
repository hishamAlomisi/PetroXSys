using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Reporting.WinForms;
using dataAcess.Presentation;
using dataAcess.Reports;

namespace dataAcess.forms
{
    internal sealed class StatementPrint
    {
        internal readonly string Title, Currency, AccountId, AccountName, AccountNumber;

        internal StatementPrint(string title, string currency, DataRowView account = null)
        {
            Title = title;
            Currency = currency;
            AccountId = Convert.ToString(account?["id"], CultureInfo.InvariantCulture);
            AccountName = Convert.ToString(account?["accountName"]);
            AccountNumber = Convert.ToString(account?["accountNumber"], CultureInfo.InvariantCulture);
        }

        internal static string Period(int mode, DateTime start, DateTime end)
        {
            string Date(DateTime value, string format) => value.ToString(format, CultureInfo.InvariantCulture);
            switch (mode)
            {
                case 0: return "حتى يوم " + Date(start, "dd/MM/yyyy");
                case 1: return "خلال يوم " + Date(start, "dd/MM/yyyy");
                case 2: return "خلال الفترة من " + Date(start, "dd/MM/yyyy") + " إلى " + Date(end, "dd/MM/yyyy");
                case 3: return "خلال شهر " + Date(start, "MM/yyyy");
                case 4: return "خلال سنة " + Date(start, "yyyy");
                default: throw new ArgumentOutOfRangeException(nameof(mode));
            }
        }

        internal static string Template(DataTable source)
        {
            if (source.Columns.Contains("الرصيد")) return "rptOneDetails2";
            if (source.Columns.Contains("البيان")) return "rptOneDetails1";
            if (!source.Columns.Contains("الحساب")) return "rptOneAccountTotal";
            return source.Columns.Contains("المقابل مدين") ? "rptAllAccounts" : "rptAllAccountsByOneCurrency";
        }

        private static readonly Dictionary<string, string> fields = new Dictionary<string, string>
        {
            { "مدين", "maden" }, { "دائن", "daen" }, { "العملة", "currencyName" }, { "الحساب", "accountName" },
            { "المقابل مدين", "mcMden" }, { "المقابل دائن", "mcDaen" }, { "الرصيد", "amount" }, { "حالته", "amountType" },
            { "العملية", "processType" }, { "رقمها", "processNumber" }, { "التاريخ", "thedate" }, { "البيان", "details" }
        };

        private static StatementPrintTable Project(DataTable sourceTable, DataRow[] selection, string user, CancellationToken token)
        {
            var result = new StatementPrintTable();
            var mapped = fields.Where(pair => sourceTable.Columns.Contains(pair.Key))
                .Select(pair => (source: sourceTable.Columns[pair.Key], target: result.Columns.Add(pair.Value))).ToArray();
            var details = result.Columns["details"];
            bool byCurrency = sourceTable.Columns.Contains("Currency") && details != null;
            bool running = sourceTable.Columns.Contains("الرصيد");
            var accountId = sourceTable.Columns["AccountID"];
            var projectedId = accountId != null && result.Columns.Contains("accountName")
                ? result.Columns.Add("AccountID", accountId.DataType) : null;
            result.Columns.Add("isSummary", typeof(bool));
            result.Columns.Add("userName");
            result.Columns.Add("printRowColor");
            // Only a selected subtotal or closing balance needs to find its currency's
            // closing record. Printing a single transaction never scans the full ledger.
            ILookup<string, DataRow> closing = null;
            result.BeginLoadData();
            foreach (DataRow source in (IEnumerable<DataRow>)selection ?? sourceTable.AsEnumerable())
            {
                token.ThrowIfCancellationRequested();
                var row = result.NewRow();
                if (projectedId != null) row[projectedId] = source[accountId];
                foreach (var field in mapped)
                {
                    object value = source[field.source];
                    row[field.target] = field.target.ColumnName == "thedate" && BusinessDate.TryRead(value, out var date)
                        ? BusinessDate.Display(date) : value;
                }
                row["isSummary"] = GridSummaryRows.Contains(source) &&
                    (!source.Table.Columns.Contains("البيان") || Convert.ToString(source["البيان"]).Trim() != "رصيد سابق");
                if (byCurrency && (bool)row["isSummary"])
                {
                    string kind = Convert.ToString(source[running ? "الرصيد" : "العملة"]);
                    string currency = Convert.ToString(source["Currency"]);
                    row["currencyName"] = currency;
                    if (string.IsNullOrWhiteSpace(Convert.ToString(row["details"])))
                        row["details"] = kind == "الاجمالي" ? "الإجمالي" : kind;
                    if (running && (kind == "الاجمالي" || kind == "الرصيد"))
                    {
                        if (closing == null) closing = sourceTable.AsEnumerable()
                            .Where(item => GridSummaryRows.Contains(item) && Convert.ToString(item["الرصيد"]) == "الرصيد")
                            .ToLookup(item => Convert.ToString(item["Currency"]));
                        var balance = closing[currency].FirstOrDefault();
                        row["amount"] = "";
                        row["amountType"] = "";
                        if (balance != null)
                        {
                            string debit = Convert.ToString(balance["مدين"]), credit = Convert.ToString(balance["دائن"]);
                            row["amount"] = debit.Length > 0 ? debit : credit.Length > 0 ? credit : "0";
                            row["amountType"] = balance["حالته"];
                        }
                    }
                }
                bool openingBalance = details != null && Convert.ToString(row[details]) == "رصيد سابق";
                row["printRowColor"] = (bool)row["isSummary"] || openingBalance ? PrintReportStyle.TotalRed : "Black";
                row["userName"] = user;
                result.Rows.Add(row);
            }
            result.Prepare(token);
            result.EndLoadData();
            return result;
        }

        internal async Task ShowAsync(DataTable table, DataRow[] selection, CancellationToken token)
        {
            if ((selection?.Length ?? table.Rows.Count) == 0) return;
            if (await SuspendedAccounts.IsSuspendedAsync(AccountId, token))
                throw new InvalidOperationException(SuspendedAccounts.Message);
            string user = clsSettings.userName;
            var data = await Task.Run(() => Project(table, selection, user, token), token);
            token.ThrowIfCancellationRequested();
            data.HeadingAccountId = AccountId;
            string template = Template(table);
            var parameters = new List<ReportParameter> { new ReportParameter("printCurrency", Currency) };
            if (template.StartsWith("rptOne", StringComparison.Ordinal))
            {
                parameters.Add(new ReportParameter("printAccountName", AccountName));
                parameters.Add(new ReportParameter("printAccountNumber", AccountNumber));
            }
            var preview = new frmShowReport(Title, parameters.ToArray());
            var report = preview.reportViewer1.LocalReport;
            report.ReportEmbeddedResource = "dataAcess.Reports." + template + ".rdlc";
            report.DataSources.Add(new ReportDataSource("DataSet1", data));
            preview.Show();
        }
    }

    // The five statement templates display these string fields directly. Preparing their
    // text and color once also lets the RDLC renderer use simple field references on every page.
    internal sealed class StatementPrintTable : DataTable
    {
        private static readonly Regex projectedDecimal = new Regex(@"^[+-]?(?:0|[1-9]\d*)\.\d{6,}$");
        private readonly List<(DataRow row, DataColumn column, decimal amount)> amounts =
            new List<(DataRow, DataColumn, decimal)>();
        private int places = -1;

        internal StatementPrintTable() : base("Statement") { }

        internal string HeadingAccountId { get; set; }

        internal string CurrentHeading(string previous, Dictionary<string, string> changes)
        {
            return AccountDirectoryUpdates.CurrentName(HeadingAccountId, changes.TryGetValue(previous, out var name) ? name : previous);
        }

        internal bool RefreshAccountNames(Dictionary<string, string> changes)
        {
            if (!Columns.Contains("accountName")) return false;
            var directory = classes.initialClass.dtGeneralAccounts;
            var accounts = Columns.Contains("AccountID") && directory.Columns.Contains("id") && directory.Columns.Contains("accountName")
                ? directory.AsEnumerable().ToDictionary(row => Convert.ToString(row["id"]), row => Convert.ToString(row["accountName"]))
                : null;
            bool changed = false;
            var removed = new List<DataRow>();
            foreach (DataRow row in Rows)
            {
                if ((bool)row["isSummary"] || Columns.Contains("AccountID") && row.IsNull("AccountID")) continue;
                string previous = Convert.ToString(row["accountName"]), current;
                if (accounts != null) accounts.TryGetValue(Convert.ToString(row["AccountID"]), out current);
                else if (!changes.TryGetValue(previous, out current)) continue;
                if (string.IsNullOrEmpty(current)) removed.Add(row);
                else if (current == previous) continue;
                else row["accountName"] = current;
                changed = true;
            }
            foreach (var row in removed) Rows.Remove(row);
            if (removed.Count > 0) amounts.RemoveAll(cell => cell.row.RowState == DataRowState.Detached);
            return changed;
        }

        internal void Prepare(CancellationToken token)
        {
            foreach (DataColumn column in Columns)
            {
                string name = column.ColumnName;
                if (column.DataType != typeof(string) || name == "printRowColor" || DisplayNumbers.IsIdentifier(name)) continue;
                bool money = DisplayNumbers.IsQuantity(name);
                foreach (DataRow row in Rows)
                {
                    token.ThrowIfCancellationRequested();
                    if (!(row[column] is string value)) continue;
                    string clean = DisplayNumbers.EditorNumberText(value, money) ?? value;
                    if (clean != value) row[column] = clean;
                    if ((money || projectedDecimal.IsMatch(clean)) && decimal.TryParse(clean,
                        NumberStyles.Number | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out decimal amount))
                        amounts.Add((row, column, amount));
                }
            }
            RefreshPrecision();
        }

        internal void RefreshPrecision()
        {
            int current = DisplayNumbers.Places;
            if (places == current) return;
            foreach (var cell in amounts)
                cell.row[cell.column] = DisplayNumbers.Format(cell.amount);
            places = current;
        }
    }
}
