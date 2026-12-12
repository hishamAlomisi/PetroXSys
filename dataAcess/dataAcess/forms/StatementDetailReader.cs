using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace dataAcess.forms
{
    internal sealed class StatementDetailReader
    {
        private readonly long account;
        private readonly long? currency;
        private readonly string document;
        private readonly DateTime? from;
        private readonly DateTime through;
        private readonly bool opening;
        private readonly bool balances;
        private readonly bool invoices;

        internal StatementDetailReader(long account, long? currency, string document, DateTime? from, DateTime through,
            bool opening, bool balances, bool invoices)
        {
            this.account = account;
            this.currency = currency;
            this.document = document;
            this.from = from;
            this.through = through;
            this.opening = opening && from.HasValue;
            this.balances = balances;
            this.invoices = invoices;
        }

        // Called on the report worker. Read one ordered result directly into the final display rows.
        internal async Task<DataTable> ReadAsync(CancellationToken token)
        {
            if (from < new DateTime(1753, 1, 1) || through < new DateTime(1753, 1, 1) || through >= DateTime.MaxValue.Date)
                throw new ArgumentException("راجع الفترة والجانب ومعاملات التقريب.");

            using var connection = dataAccessLayer.CreateConnection();
            using var command = BranchDatabase.ReadCommand(BuildSql(), connection);
            command.Parameters.Add("@account", SqlDbType.BigInt).Value = account;
            if (currency.HasValue) command.Parameters.Add("@currency", SqlDbType.BigInt).Value = currency.Value;
            if (!string.IsNullOrEmpty(document)) command.Parameters.Add("@document", SqlDbType.NVarChar, 50).Value = document;
            if (from.HasValue) command.Parameters.Add("@from", SqlDbType.Date).Value = from.Value;
            command.Parameters.Add("@end", SqlDbType.DateTime).Value = through.Date.AddDays(1);
            await BranchDatabase.OpenAsync(connection, token).ConfigureAwait(false);
            using var cancellation = token.Register(command.Cancel);
            token.ThrowIfCancellationRequested();
            try
            {
                using var reader = command.ExecuteReader();
                return ReadRows(reader, token);
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
        }

        private string BuildSql()
        {
            string source = @"
FROM dbo.tblEntriesDetails d
JOIN dbo.tblEntries e ON e.ID=d.ParentID
JOIN dbo.tblCurrencies c ON c.ID=d.CurrencyID
JOIN dbo.tblAccounts a ON a.ID=d.AccountID
WHERE d.AccountID=@account AND e.Debited=1"
                + (currency.HasValue ? " AND d.CurrencyID=@currency" : "")
                + (string.IsNullOrEmpty(document) ? "" : " AND e.DocType=@document");
            string movements = @"
SELECT CONVERT(bigint,d.CurrencyID) CurrencyID, CONVERT(nvarchar(150),c.CurrencyName) CurrencyName,
       CONVERT(bit,0) Opening, e.TheDate, CONVERT(bigint,e.ID) EntryID, d.ID DetailID,
       CONVERT(decimal(38,9),d.Amount) Amount, CONVERT(nvarchar(50),e.DocType) DocType,
       CONVERT(nvarchar(30),e.DocID) DocID, CONVERT(nvarchar(max),d.Notes) Notes"
                + source + " AND e.TheDate<@end AND CONVERT(decimal(38,9),d.Amount)<>0"
                + (from.HasValue ? " AND e.TheDate>=@from" : "");
            if (opening)
                movements += @"
UNION ALL
SELECT CONVERT(bigint,d.CurrencyID), CONVERT(nvarchar(150),c.CurrencyName),
       CONVERT(bit,1), CONVERT(datetime,'17530101'), CONVERT(bigint,0), 0,
       SUM(CONVERT(decimal(38,9),d.Amount)), N'', " + (balances ? "N'0'" : "N''") + @", N'رصيد سابق'"
                    + source + @" AND e.TheDate<@from
GROUP BY d.CurrencyID,c.CurrencyName
HAVING SUM(CONVERT(decimal(38,9),d.Amount))<>0";

            string sort = " ORDER BY r.CurrencyID," + (balances ? "r.Opening DESC," : "") + "r.TheDate,r.EntryID,r.DetailID";
            const string fields = "r.CurrencyID,r.CurrencyName,r.Opening,r.TheDate,r.EntryID,r.Amount,r.DocType,r.DocID,r.Notes";
            if (!balances && !invoices)
                return "SELECT " + fields + ",CONVERT(float,NULL),N'' FROM (" + movements + ") r" + sort + " OPTION(RECOMPILE);";

            string sql = "SET NOCOUNT ON; SELECT r.* INTO #StatementRows FROM (" + movements + ") r OPTION(RECOMPILE);";
            if (balances) sql += MatchingSql();
            if (invoices) sql += InvoiceSql;
            return sql + "\nSELECT " + fields
                + (balances ? ",m.Balance" : ",CONVERT(float,NULL)")
                + (invoices ? ",i.Details" : ",N''")
                + " FROM #StatementRows r"
                + (balances ? " LEFT JOIN #StatementMatches m ON m.EntryID=r.EntryID AND m.CurrencyID=r.CurrencyID AND r.Opening=0" : "")
                + (invoices ? " LEFT JOIN #StatementInvoices i ON i.EntryID=r.EntryID AND r.Opening=0" : "")
                + sort + ";";
        }

        private static string MatchingSql()
        {
            // Earlier databases can lack the optional reconciliation table/columns. Scope the
            // SELECT before embedding it, since the branch rewriter cannot inspect dynamic SQL.
            string source = BranchDatabase.ScopeRead(
                "SELECT ID,AccountID,CurrencyID,EntryID,Balance FROM dbo.tblConforming", filterReferenceSources: false);
            return @"
CREATE TABLE #StatementMatches(CurrencyID bigint,EntryID bigint,Balance float NULL,PRIMARY KEY(CurrencyID,EntryID));
IF OBJECT_ID(N'dbo.tblConforming',N'U') IS NOT NULL
    AND COL_LENGTH('dbo.tblConforming','ID') IS NOT NULL AND COL_LENGTH('dbo.tblConforming','Balance') IS NOT NULL
    AND COL_LENGTH('dbo.tblConforming','AccountID') IS NOT NULL AND COL_LENGTH('dbo.tblConforming','CurrencyID') IS NOT NULL
    AND COL_LENGTH('dbo.tblConforming','EntryID') IS NOT NULL
BEGIN
    EXEC sys.sp_executesql N'
    ;WITH Matching AS (
        SELECT c.CurrencyID,c.EntryID,c.Balance,
               ROW_NUMBER() OVER(PARTITION BY c.CurrencyID,c.EntryID ORDER BY c.ID DESC) AS rn
        FROM (" + source.Replace("'", "''") + @") c
        WHERE c.AccountID=@account AND EXISTS (SELECT 1 FROM #StatementRows r
              WHERE r.Opening=0 AND r.CurrencyID=c.CurrencyID AND r.EntryID=c.EntryID)
    )
    INSERT #StatementMatches(CurrencyID,EntryID,Balance)
    SELECT CurrencyID,EntryID,CONVERT(float,CONVERT(decimal(38,6),Balance)) FROM Matching WHERE rn=1;',
    N'@account bigint',@account=@account;
END;";
        }

        private static string InvoiceSql => @"
SELECT DISTINCT EntryID, CASE WHEN DocType=N'عمليات البيع اليومية' THEN 2 ELSE 1 END AS InvoiceKind
INTO #StatementInvoiceTargets FROM #StatementRows
WHERE Opening=0 AND (DocType LIKE N'فاتورة مشتريات%' OR DocType IN(N'فاتورة توريد مشتقات',N'عمليات البيع اليومية'));
CREATE UNIQUE CLUSTERED INDEX IX_StatementInvoiceTargets ON #StatementInvoiceTargets(EntryID);
SELECT lines.EntryID,lines.LineOrder,lines.LineText INTO #StatementInvoiceLines
FROM (" + InvoiceLinesSql("#StatementInvoiceTargets") + @") lines;
CREATE UNIQUE CLUSTERED INDEX IX_StatementInvoiceLines ON #StatementInvoiceLines(EntryID,LineOrder);
SELECT t.EntryID,(SELECT l.LineText AS [text()] FROM #StatementInvoiceLines l WHERE l.EntryID=t.EntryID
                  ORDER BY l.LineOrder FOR XML PATH(''),TYPE).value('.','nvarchar(max)') Details
INTO #StatementInvoices FROM #StatementInvoiceTargets t;
CREATE UNIQUE CLUSTERED INDEX IX_StatementInvoices ON #StatementInvoices(EntryID);";

        internal static string InvoiceLinesSql(string targets)
        {
            // Both statement projections use the same SQL Server 2008-compatible presentation.
            // Group using the stored prices and quantities before rounding the two displayed numbers.
            string scale = DisplayNumbers.Places.ToString(CultureInfo.InvariantCulture);
            return @"
SELECT item.EntryID, ROW_NUMBER() OVER(PARTITION BY item.EntryID ORDER BY item.Material,item.Price) AS LineOrder,
       NCHAR(10)+N'-'+" + SqlNumberText("v.Quantity") + @"+N' لتر '+CONVERT(nvarchar(max),item.Material)
       +N' من سعر '+" + SqlNumberText("v.Price") + @" AS LineText
FROM (
    SELECT t.EntryID,m.materialName AS Material,sd.price AS Price,ABS(SUM(sd.quitity)) AS Quantity
    FROM " + targets + @" t
    JOIN dbo.tblStation_EntriesDetails sd ON sd.EntryID=t.EntryID
    JOIN dbo.tblMaterials m ON m.ID=sd.materialID
    WHERE t.InvoiceKind IN (1,3) GROUP BY t.EntryID,m.materialName,sd.price
    UNION ALL
    SELECT t.EntryID,m.materialName,ds.price,ABS(SUM(ds.deff))
    FROM " + targets + @" t
    JOIN dbo.tblStation_Entries se ON se.EntryID=t.EntryID
    JOIN dbo.tblStation_DailySalse ds ON ds.st_entryID=se.ID
    JOIN dbo.tblMaterials m ON m.ID=ds.materialID
    WHERE t.InvoiceKind=2 GROUP BY t.EntryID,m.materialName,ds.price
) item
CROSS APPLY (SELECT CONVERT(decimal(38," + scale + @"),item.Quantity) AS Quantity,
                    CONVERT(decimal(38," + scale + @"),item.Price) AS Price) v";
        }

        internal static string SqlNumberText(string roundedColumn) =>
            "CASE WHEN " + roundedColumn + "=ROUND(" + roundedColumn + ",0,1) THEN CONVERT(varchar(64),CONVERT(decimal(38,0),"
            + roundedColumn + ")) ELSE CONVERT(varchar(64)," + roundedColumn + ") END";

        private DataTable ReadRows(SqlDataReader reader, CancellationToken token)
        {
            var table = new DataTable();
            string[] columns = balances
                ? new[] { "مدين", "دائن", "الرصيد", "حالته", "العملة", "العملية", "رقمها", "التاريخ", "البيان", "Currency", "Conf", "EntryID" }
                : new[] { "مدين", "دائن", "العملة", "العملية", "رقمها", "التاريخ", "البيان", "Currency", "Conf", "EntryID" };
            foreach (string name in columns) table.Columns.Add(name);
            long? lastCurrency = null;
            string currencyName = "";
            long lastEntry = 0;
            int groupSize = 0;
            SqlDecimal running = 0, debit = 0, credit = 0;
            DataRow previous = null;
            double? lastMatch = null;

            table.BeginLoadData();
            while (reader.Read())
            {
                token.ThrowIfCancellationRequested();
                long currencyId = reader.GetInt64(0), entryId = reader.GetInt64(4);
                bool newCurrency = lastCurrency != currencyId;
                if (lastMatch.HasValue && (newCurrency ? groupSize > 1 : entryId != lastEntry))
                    MarkMatch(previous, lastMatch.Value, running);
                if (newCurrency)
                {
                    if (lastCurrency.HasValue) AddTotals();
                    lastCurrency = currencyId;
                    currencyName = reader.IsDBNull(1) ? "" : reader.GetString(1);
                    groupSize = 0;
                    running = debit = credit = 0;
                }
                ++groupSize;
                bool isOpening = reader.GetBoolean(2);
                var amount = reader.GetSqlDecimal(5);
                if (amount.IsPositive) credit += amount;
                else debit -= amount;
                string value = FormatAmount(amount);
                string dr = amount.IsPositive ? "" : value, cr = amount.IsPositive ? value : "";
                string date = isOpening && balances ? "" : reader.GetDateTime(3).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                object docType = balances && reader.IsDBNull(6) ? "" : reader.GetValue(6);
                string docId = reader.IsDBNull(7) ? "" : reader.GetString(7);
                string notes = (reader.IsDBNull(8) ? "" : reader.GetString(8)) + (reader.IsDBNull(10) ? "" : reader.GetString(10));
                string entry = isOpening ? "" : entryId.ToString(CultureInfo.InvariantCulture);
                if (balances)
                {
                    running += amount;
                    previous = table.Rows.Add(dr, cr, FormatAmount(running), BalanceState(running), reader.GetValue(1),
                        docType, docId, date, notes, currencyName, "0", entry);
                    if (isOpening) Presentation.GridSummaryRows.Mark(previous);
                }
                else
                {
                    table.Rows.Add(dr, cr, reader.GetValue(1), docType, docId, date, notes, currencyName, "0", entry);
                }
                lastEntry = entryId;
                lastMatch = reader.IsDBNull(9) ? (double?)null : reader.GetDouble(9);
            }
            if (lastMatch.HasValue && groupSize > 1) MarkMatch(previous, lastMatch.Value, running);
            if (lastCurrency.HasValue) AddTotals();
            table.EndLoadData();
            table.AcceptChanges();
            return table;

            void AddTotals()
            {
                SqlDecimal balance = credit - debit;
                string dr = balance.IsPositive ? "" : FormatAmount(balance);
                string cr = balance.IsPositive ? FormatAmount(balance) : "";
                if (balances)
                {
                    table.Rows.Add(FormatAmount(debit), FormatAmount(credit), "الاجمالي", "", "", "", "", "", "", currencyName, "", "");
                    table.Rows.Add(dr, cr, "الرصيد", BalanceState(balance), "", "", "", "", "", currencyName, "", "");
                }
                else
                {
                    table.Rows.Add(FormatAmount(debit), FormatAmount(credit), "الاجمالي", "", "", "", "", currencyName, "", "");
                    table.Rows.Add(dr, cr, "الرصيد", "", "", "", "", currencyName, "", "");
                }
            }
        }

        private static void MarkMatch(DataRow row, double matchedBalance, SqlDecimal running)
        {
            bool matches = Math.Round(matchedBalance, 2, MidpointRounding.ToEven) ==
                Math.Round(Math.Abs(running.ToDouble()), 2, MidpointRounding.ToEven);
            row["Conf"] = matches ? "2" : "1";
            row["البيان"] = (matches ? "الرصيد مطابق/" : "خطأ في الرصيد المطابق/") + row["البيان"];
        }

        private static string BalanceState(SqlDecimal balance) =>
            balance == 0 ? "صفر" : balance.IsPositive ? "له" : "عليه";

        private static string FormatAmount(SqlDecimal value)
        {
            if (value == 0) return "";
            var absolute = SqlDecimal.Abs(value);
            // Keep all source digits available to the grid and print converters.
            try { return absolute.Value.ToString("0.#########", CultureInfo.InvariantCulture); }
            catch (OverflowException)
            {
                // SQL decimal(38,4) has a wider range than CLR decimal.
                string number = absolute.ToString();
                int point = number.IndexOf('.');
                if (point >= 0) number = number.TrimEnd('0').TrimEnd('.');
                for (int i = (point < 0 ? number.Length : point) - 3; i > 0; i -= 3) number = number.Insert(i, ",");
                return number;
            }
        }
    }
}
