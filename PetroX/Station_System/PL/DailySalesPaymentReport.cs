using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using dataAcess;

namespace Station_System.PL
{
    internal sealed class DailySalesPaymentReport
    {
        internal static readonly string[] TotalCaptions = { "النقد", "المحافظ والبنوك", "الآجل", "القبوضات النقدية", "حسابات أخرى" };
        internal string Description { get; }
        internal DataTable Rows { get; } = new DataTable("PaymentRows");
        internal IReadOnlyList<decimal> Totals { get; }

        internal DailySalesPaymentReport(string invoiceNumber, DateTime date, string currency, DailySalesPaymentPlan plan,
            IEnumerable<DailySalesPaymentAccount> accounts, DataTable pumpRows)
        {
            Description = Describe(invoiceNumber, date, currency, plan.InvoiceTotal, pumpRows);
            Totals = Array.AsReadOnly(new[] { plan.CashTotal, plan.BankTotal, plan.CreditTotal, plan.ReceiptTotal, plan.OtherTotal });
            Rows.Columns.Add("Account");
            Rows.Columns.Add("Amount", typeof(decimal));
            Rows.Columns.Add("Kind");
            Rows.Columns.Add("Note");
            Rows.Columns.Add("IsReceipt", typeof(bool));

            var accountNames = accounts.ToLookup(account => account.Id, account => account.Name);
            string NameFor(long id) => accountNames[id].FirstOrDefault() ?? id.ToString(CultureInfo.InvariantCulture);
            foreach (var line in plan.Lines)
            {
                string kind = line.Kind switch
                {
                    DailySalesPaymentKind.Cash => "نقد",
                    DailySalesPaymentKind.Bank => "محافظ وبنوك",
                    DailySalesPaymentKind.Credit => "آجل",
                    DailySalesPaymentKind.Receipt => "قبض نقدي (دائن)",
                    DailySalesPaymentKind.Other => "حسابات أخرى",
                    _ => throw new InvalidOperationException("نوع التدفيع المحفوظ غير صالح.")
                };
                Rows.Rows.Add(NameFor(line.AccountId), line.Amount, kind, line.Note, line.Kind == DailySalesPaymentKind.Receipt);
            }
        }

        internal static string Format(decimal value) => DisplayNumbers.Format(value);

        private static string Describe(string invoiceNumber, DateTime date, string currency, decimal invoiceTotal, DataTable pumpRows)
        {
            var lines = new List<string> { "تدفيع فاتورة المبيعات رقم " + invoiceNumber + "، وإجمالي الفاتورة " + Format(invoiceTotal)
                + (string.IsNullOrWhiteSpace(currency) ? "" : " " + currency) };
            var readings = pumpRows.AsEnumerable().ToArray();
            foreach (var material in readings.GroupBy(row => row.Field<long>("MaterialID")))
            {
                string name = material.First().Field<string>("Material");
                var prices = material.GroupBy(row => row.Field<decimal>("Price")).ToArray();
                string price = prices.Length == 1 ? " بسعر " + Format(prices[0].Key) : " (" + string.Join("، ", prices.Select(group =>
                    Format(group.Sum(row => row.Field<decimal>("Quantity"))) + " لتر بسعر " + Format(group.Key))) + ")";
                lines.Add(name + " " + Format(material.Sum(row => row.Field<decimal>("Quantity"))) + " لتر" + price);
            }
            lines.Add("بتاريخ " + date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
            var workers = readings.Where(row => row.Field<long>("WorkerID") > 0)
                .GroupBy(row => row.Field<long>("WorkerID")).Select(group => group.First().Field<string>("Worker")).ToArray();
            if (workers.Length > 0) lines.Add((workers.Length == 1 ? "للعامل " : "للعاملين ") + string.Join(" و", workers));
            return string.Join("، ", lines);
        }

        internal void ConfigurePrint(LocalReport report)
        {
            using (Stream definition = typeof(DailySalesPaymentReport).Assembly.GetManifestResourceStream("Station_System.Reports.DailySalesPayment.rdlc"))
                DisplayNumbers.LoadPrintDefinition(report, definition);
            report.DataSources.Add(new ReportDataSource("PaymentRows", Rows));
            report.SetParameters(new[] { new ReportParameter("Description", Description),
                new ReportParameter("Cash", Format(Totals[0])), new ReportParameter("Bank", Format(Totals[1])),
                new ReportParameter("Credit", Format(Totals[2])), new ReportParameter("Receipts", Format(Totals[3])),
                new ReportParameter("Other", Format(Totals[4])) });
        }
    }

    internal sealed class DailySalesPaymentReportDialog : Form
    {
        internal DailySalesPaymentReportDialog(string invoiceNumber, DailySalesPaymentReport report)
        {
            Text = "تقرير التدفيع والقبوضات – فاتورة " + invoiceNumber;
            Icon = PetroXBrand.Icon;
            Font = PetroXTypography.Create(10f);
            BackColor = Color.FromArgb(239, 245, 253);
            ClientSize = new Size(900, 520);
            MinimumSize = new Size(565, 375);
            StartPosition = FormStartPosition.CenterParent;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            ShowInTaskbar = false;

            var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            body.Controls.Add(new Label { Name = "reportDescription", Text = report.Description, AutoSize = true, Dock = DockStyle.Fill,
                Padding = new Padding(10), Margin = new Padding(0, 0, 0, 8), BackColor = Color.White, ForeColor = PetroXBrand.Navy,
                UseMnemonic = false }, 0, 0);

            var grid = new RecordLedger("dailySalesPaymentReport", this) { Dock = DockStyle.Fill, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, DataSource = report.Rows,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders, Margin = Padding.Empty };
            foreach (DataGridViewColumn column in grid.Columns) column.ReadOnly = true;
            grid.ColumnAdded += (sender, args) => args.Column.ReadOnly = true;
            grid.Columns["Account"].HeaderText = "الحساب";
            grid.Columns["Amount"].HeaderText = "المبلغ";
            grid.Columns["Amount"].DefaultCellStyle.Format = DisplayNumbers.Mask;
            grid.Columns["Amount"].DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
            grid.Columns["Kind"].HeaderText = "النوع";
            grid.Columns["Note"].HeaderText = "البيان";
            grid.Columns["Note"].FillWeight = 180;
            grid.Columns["Note"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.Columns["IsReceipt"].Visible = false;
            grid.CellFormatting += (sender, e) =>
            {
                if (e.RowIndex >= 0 && grid.Rows[e.RowIndex].DataBoundItem is DataRowView row && row.Row.Field<bool>("IsReceipt"))
                {
                    e.CellStyle.BackColor = Color.FromArgb(219, 242, 234);
                    e.CellStyle.ForeColor = Color.FromArgb(22, 76, 62);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(40, 105, 87);
                    e.CellStyle.SelectionForeColor = Color.White;
                }
            };
            body.Controls.Add(grid, 0, 1);

            var totals = new TableLayoutPanel { Name = "paymentTotals", Dock = DockStyle.Top, AutoSize = true,
                ColumnCount = DailySalesPaymentReport.TotalCaptions.Length, RowCount = 1, Margin = new Padding(0, 8, 0, 4) };
            for (int i = 0; i < DailySalesPaymentReport.TotalCaptions.Length; i++)
            {
                totals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / totals.ColumnCount));
                totals.Controls.Add(new Label { Name = "paymentTotal" + i, Dock = DockStyle.Fill, AutoSize = true,
                    Padding = new Padding(4, 7, 4, 7), TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = PetroXBrand.Navy, BackColor = i == 3 ? Color.FromArgb(219, 242, 234) : Color.FromArgb(217, 232, 253),
                    Text = DailySalesPaymentReport.TotalCaptions[i] + "\n" + DailySalesPaymentReport.Format(report.Totals[i]) }, i, 0);
            }
            body.Controls.Add(totals, 0, 2);
            var print = new PetroXButton { Name = "btnPrint", Text = "طباعة التقرير", Primary = true, Width = 170, Height = 40 };
            var close = new PetroXButton { Name = "btnClose", Text = "إغلاق", Width = 120, Height = 40, DialogResult = DialogResult.Cancel };
            var actions = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            actions.Controls.AddRange(new Control[] { print, close });
            body.Controls.Add(actions, 0, 3);
            Controls.Add(body);
            CancelButton = close;
            print.Click += (s, e) => Print(report);
        }

        private void Print(DailySalesPaymentReport report)
        {
            if (!BranchPermissions.Check(nameof(frmDailySalse3), "PrintPaymentReport")) return;
            try
            {
                using (var viewer = new ReportViewer { ProcessingMode = ProcessingMode.Local })
                {
                    report.ConfigurePrint(viewer.LocalReport);
                    DisplayNumbers.PreparePrintViewer(viewer);
                    viewer.PrintDialog();
                }
            }
            catch (Exception ex) { msg.errorMsg("تعذر طباعة التقرير. " + ex.Message, Text); }
        }
    }
}
