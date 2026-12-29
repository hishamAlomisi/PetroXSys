using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using dataAcess;

namespace Station_System.PL
{
    internal sealed class DailySalesInvoiceEdit
    {
        private const string HeaderSql = @"
SELECT s.id,s.entryID,s.note,s.billTotal,s.currencyID,s.pushType,s.thetimeID,e.TheDate,c.CurrencyName,
    CASE WHEN EXISTS (
        SELECT 1 FROM dbo.tblStation_DailySalse original
        WHERE original.st_EntryID=s.id AND EXISTS (
            SELECT 1 FROM dbo.tblStation_DailySalse later
            WHERE later.pumpID=original.pumpID AND later.materialID=original.materialID
              AND later.st_EntryID>original.st_EntryID
        )
        OR EXISTS (
            SELECT 1 FROM dbo.tblStation_BranchMaterialPumpReadings transfer
            WHERE transfer.PumpID=original.pumpID AND transfer.MaterialID=original.materialID
              AND transfer.BranchID=e.BranchID AND transfer.EntryID>e.ID
        )
    ) THEN 1 ELSE 0 END AS HasLaterSale
FROM dbo.tblStation_Entries s JOIN dbo.tblEntries e ON e.ID=s.entryID
LEFT JOIN dbo.tblCurrencies c ON c.ID=s.currencyID
WHERE s.entryID=@entry";

        private readonly DataRow header;
        private readonly List<DataRow> payments;
        internal bool PaymentsOnly => Convert.ToInt32(header["HasLaterSale"]) != 0;
        internal long EntryId => Convert.ToInt64(header["entryID"]);
        private long InvoiceId => Convert.ToInt64(header["id"]);
        private long CurrencyId => Convert.ToInt64(header["currencyID"]);
        private decimal Total => DailySalesPaymentPlan.Round(Convert.ToDecimal(header["billTotal"]));

        internal DailySalesInvoiceEdit(DataRow header, List<DataRow> payments)
        {
            this.header = header;
            this.payments = payments;
        }

        internal static DataRow ReadHeader(SqlConnection connection, SqlTransaction transaction, long entryId, bool forUpdate)
        {
            string sql = forUpdate ? frmDailySalse3.DailySalesEventsLockSql + HeaderSql : HeaderSql;
            using var command = BranchDatabase.ReadCommand(sql, connection, transaction);
            command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
            using var rows = new DataTable();
            using var reader = command.ExecuteReader();
            rows.Load(reader);
            if (rows.Rows.Count != 1) throw new InvalidOperationException("تعذر قراءة بيانات الفاتورة الأصلية.");
            return rows.Rows[0];
        }

        // Acquire the same event lock as quick entry before reading the journal for history.
        // The screen's earlier check can become stale while a confirmation dialog is open.
        private static void CheckLatest(SqlTransaction tx, long entry, bool singlePump, bool deleting)
        {
            var header = ReadHeader(tx.Connection, tx, entry, forUpdate: true);
            if (Convert.ToInt32(header["HasLaterSale"]) != 0)
                throw new InvalidOperationException("توجد حركة بيع أو تحويل لاحقة لنفس المضخة والمادة. حدّث الحركات وأعد المحاولة.");
            if (!singlePump) return;
            using var check = BranchDatabase.ReadCommand("SELECT TOP (1) 1 FROM dbo.tblAmanatSpend WHERE lastSellEntryID" +
                (deleting ? ">=" : ">") + "@entry", tx.Connection, tx);
            check.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
            if (check.ExecuteScalar() != null) throw new InvalidOperationException("توجد حركة صرف أمانات مرتبطة أو لاحقة لهذه الفاتورة.");
        }

        internal static string SaveSinglePump(string sql, long entry, string plan)
        {
            try
            {
                return AccountCeilingPosting.Execute(entry, (db, tx) =>
                {
                    if (entry > 0) CheckLatest(tx, entry, singlePump: true, deleting: false);
                    var history = OperationHistory.CaptureEntry(tx, entry);
                    using var command = BranchDatabase.WriteCommand((entry == 0 ? frmDailySalse3.DailySalesEventsLockSql : "") + sql, db, tx);
                    command.ExecuteNonQuery();
                    history?.Complete("تعديل");
                    return "ok";
                }, plan);
            }
            catch (Exception ex) { return ex.Message; }
        }

        internal static string DeleteSale(long entry, bool singlePump)
        {
            try
            {
                using var db = dataAccessLayer.CreateConnection();
                BranchDatabase.Open(db);
                using var tx = db.BeginTransaction(IsolationLevel.Serializable);
                CheckLatest(tx, entry, singlePump, deleting: true);
                var history = OperationHistory.CaptureEntry(tx, entry);
                // Only restore readings from this invoice. The globally last sale may use other pumps.
                using var command = BranchDatabase.WriteCommand(@"
                    UPDATE p SET currentRead=d.perRead
                    FROM dbo.tblPumps p JOIN dbo.tblStation_DailySalse d ON d.pumpID=p.ID AND d.materialID=p.materialID
                    JOIN dbo.tblStation_Entries h ON h.ID=d.st_EntryID
                    WHERE h.entryID=@entry AND NOT EXISTS(SELECT 1 FROM dbo.tblStation_DailySalse earlier
                        WHERE earlier.st_EntryID=d.st_EntryID AND earlier.pumpID=d.pumpID AND earlier.ID<d.ID);
                    DELETE FROM dbo.tblEntries WHERE ID=@entry;", db, tx);
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
                command.ExecuteNonQuery();
                history.Complete("حذف");
                tx.Commit();
                return "ok";
            }
            catch (Exception ex) { return ex.Message; }
        }

        internal void ValidateChanges(bool pumpsChanged, DateTime date, long shift, long currency, string notes)
        {
            if (!PaymentsOnly) return;
            if (pumpsChanged)
                throw new InvalidOperationException("توجد حركة بيع أو تحويل لاحقة لنفس المضخة والمادة. أعد بيانات المضخات والكميات إلى قيمها الأصلية لتعديل توزيع الدفع فقط.");
            if (date.Date != BusinessDate.Read(header["TheDate"]).Date || shift != Convert.ToInt64(header["thetimeID"]) ||
                currency != CurrencyId || NormalizeNotes(notes) != NormalizeNotes(Convert.ToString(header["note"])))
                throw new InvalidOperationException("يمكن تعديل توزيع الدفع فقط لفاتورة سابقة. أعد التاريخ والوردية والعملة وملاحظات الفاتورة إلى قيمها الأصلية.");
        }

        private static string NormalizeNotes(string text) => (text ?? "").Replace("\r\n", "\n");

        internal void ValidateForPosting(SqlConnection connection, SqlTransaction transaction)
        {
            // Another invoice may have been posted while the payment dialog was open.
            var current = ReadHeader(connection, transaction, EntryId, forUpdate: true);
            if (!PaymentsOnly && Convert.ToInt32(current["HasLaterSale"]) != 0)
                throw new InvalidOperationException("أُضيفت حركة بيع أو تحويل لاحقة. أعد فتح الفاتورة لتعديل توزيع الدفع فقط.");
            foreach (string field in new[] { "id", "billTotal", "TheDate", "thetimeID", "currencyID", "note" })
                if (!Equals(header[field], current[field]))
                    throw new InvalidOperationException("تغيرت بيانات الفاتورة. حدّث السجلات ثم أعد فتح الفاتورة.");
        }

        internal string BuildPaymentUpdate(DailySalesPaymentPlan plan, string paymentType, long accountId, long userId, DateTime now)
        {
            if (!PaymentsOnly || plan.InvoiceTotal != Total || Total <= 0m || payments.Count == 0)
                throw new InvalidOperationException("لا يطابق توزيع الدفع إجمالي الفاتورة المحفوظة.");

            // Keep automatic sales, cost and inventory entries intact. RestoreWithDetails identifies
            // both tagged and legacy payment lines, including receipts with the opposite sign.
            string ids = string.Join(",", payments.Select(row => Convert.ToInt64(row["DetailID"]).ToString(CultureInfo.InvariantCulture)));
            decimal rate = -payments.Sum(row => Convert.ToDecimal(row["MCAmount"])) / Total;
            string insert = DailySalesPaymentJournal.BuildSql(plan, CurrencyId, rate, Convert.ToString(header["note"]), userId, now);
            return FormattableString.Invariant($@"
DECLARE @EntryID bigint;
SET @EntryID={EntryId};
DELETE FROM dbo.tblEntriesDetails WHERE ParentID=@EntryID AND ID IN ({ids});
IF @@ROWCOUNT<>{payments.Count}
BEGIN
    RAISERROR(N'تغير توزيع الدفع. حدّث السجلات ثم أعد فتح الفاتورة.',16,1);
    RETURN;
END;
UPDATE dbo.tblEntries SET UserID={userId},EnterTime='{BusinessDate.SqlTimestamp(now)}' WHERE ID=@EntryID;
UPDATE dbo.tblStation_Entries SET payAmount=CONVERT(float,{plan.AllocatedTotal - plan.ReceiptTotal}),
    PaidAmount=CONVERT(float,{plan.Remaining}),pushType=N'{paymentType.Replace("'", "''")}',
    pushAccountID={accountId},deffAccountID={accountId} WHERE entryID=@EntryID AND id={InvoiceId};
{insert}");
        }
    }
}
