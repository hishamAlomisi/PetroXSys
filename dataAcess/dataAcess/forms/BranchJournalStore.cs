using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using static dataAcess.forms.BranchVoucherStore;

namespace dataAcess.forms
{
    internal sealed class BranchJournalValues
    {
        internal decimal Amount;
        internal long Currency, DebitBranch, DebitAccount, CreditBranch, CreditAccount;
        internal DateTime Date;
        internal string Notes = "";
    }

    internal static class BranchJournalStore
    {
        internal const string Document = "سند قيد بين الفروع";
        private const string Marker = "42524A4C";
        private const string Conflict = "تغيّر سند القيد منذ عرضه أو تغيّرت قيوده. حدّث السجلات ثم أعد المحاولة.";
        internal static DataTable Branches() => Spending.Branches(true);
        internal static DataTable Accounts(long branch, bool debit) => AccountChoices(branch, debit ? AccountVisibility.Debit : AccountVisibility.Credit);
        internal static string SearchQuery(bool userOnly) => "SELECT * FROM dbo.vewBranchJournal WHERE 1=1" +
            (userOnly ? " AND UserID=" + User.ToString(CultureInfo.InvariantCulture) : "") +
            AccountVisibility.And("DebitAccountID", AccountVisibility.Debit, AccountVisibility.Report) +
            AccountVisibility.And("CreditAccountID", AccountVisibility.Credit, AccountVisibility.Report);

        internal static DataTable Load(DateTime? date, bool userOnly, long? entry = null) => LoadRecords(date, userOnly, entry, null);

        internal static DataTable LoadSaved(long voucher, bool userOnly) => LoadRecords(null, userOnly, null, voucher);

        private static DataTable LoadRecords(DateTime? date, bool userOnly, long? entry, long? voucher)
        {
            using var connection = Open();
            using var command = new SqlCommand(SearchQuery(userOnly) + (date.HasValue ? " AND [التاريخ]>=@date AND [التاريخ]<DATEADD(day,1,@date)" : "") +
                (entry.HasValue ? " AND (EntryID=@entry OR RemoteEntryID=@entry)" : "") + (voucher.HasValue ? " AND [الرقم]=@voucher" : "") + " ORDER BY [الرقم] DESC", connection);
            if (date.HasValue) command.Parameters.Add("@date", SqlDbType.DateTime).Value = date.Value.Date;
            if (entry.HasValue) command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry.Value;
            if (voucher.HasValue) command.Parameters.Add("@voucher", SqlDbType.BigInt).Value = voucher.Value;
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        internal static long Save(DataRow expected, BranchJournalValues values, Func<string, bool> confirmCeiling = null)
        {
            long sourceBranch = clsSettings.BranchID;
            if (sourceBranch <= 1) throw new InvalidOperationException("ادخل من الفرع التشغيلي الذي سيصدر سند قيد بين الفروع.");
            if (values == null && expected == null) throw new InvalidOperationException("اختر السند أولاً.");
            if (values != null)
            {
                if (values.DebitBranch != sourceBranch && values.CreditBranch != sourceBranch)
                    throw new InvalidOperationException("يجب أن يكون أحد طرفي السند تابعاً لفرع تسجيل الدخول الحالي.");
                if (values.DebitBranch <= 1 || values.CreditBranch <= 1 || values.DebitBranch == values.CreditBranch)
                    throw new InvalidOperationException("اختر فرعين تشغيليين مختلفين، أحدهما فرع تسجيل الدخول الحالي.");
                if (values.Amount <= 0 || values.Currency <= 0 || values.DebitAccount <= 0 || values.CreditAccount <= 0)
                    throw new InvalidOperationException("أدخل مبلغاً موجباً واختر العملة وحسابي المدين والدائن.");
            }
            using var connection = Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            using var command = new SqlCommand(AccountCeilingPosting.LockSql, connection, transaction);
            command.ExecuteNonQuery();
            long id = expected == null ? 0 : Convert.ToInt64(expected["الرقم"]), local = 0, remote = 0;
            DataRow before = null;
            if (expected != null)
            {
                command.CommandText = "SELECT * FROM dbo.vewBranchJournal WITH(UPDLOCK,HOLDLOCK) WHERE [الرقم]=@id";
                command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
                var current = new DataTable();
                using (var reader = command.ExecuteReader()) current.Load(reader);
                if (current.Rows.Count != 1 || !((byte[])current.Rows[0]["Version"]).SequenceEqual((byte[])expected["Version"]))
                    throw new InvalidOperationException(Conflict);
                before = current.Rows[0];
                local = Convert.ToInt64(before["EntryID"]);
                remote = Convert.ToInt64(before["RemoteEntryID"]);
                CheckExisting(connection, transaction, before);
                SuspendedAccounts.EnsureDocumentAllowed(connection, transaction, local);
                SuspendedAccounts.EnsureDocumentAllowed(connection, transaction, remote);
                CheckAccount(connection, transaction, Convert.ToInt64(before["DebitAccountID"]), Convert.ToInt64(before["DebitBranchID"]), AccountVisibility.Debit);
                CheckAccount(connection, transaction, Convert.ToInt64(before["CreditAccountID"]), Convert.ToInt64(before["CreditBranchID"]), AccountVisibility.Credit);
            }
            if (values == null)
            {
                WriteScope(connection, transaction, id, Marker, () =>
                {
                    DeleteDetails(connection, transaction, local);
                    DeleteDetails(connection, transaction, remote);
                    using var deleteEntries = new SqlCommand("DELETE dbo.tblEntries WHERE ID IN(@local,@remote)", connection, transaction);
                    deleteEntries.Parameters.Add("@local", SqlDbType.BigInt).Value = local;
                    deleteEntries.Parameters.Add("@remote", SqlDbType.BigInt).Value = remote;
                    if (deleteEntries.ExecuteNonQuery() != 2) throw new InvalidOperationException(Conflict);
                });
                command.Parameters.Clear();
                command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
                command.CommandText = "DELETE dbo.tblBranchJournal WHERE ID=@id";
                command.ExecuteNonQuery();
                Audit(command, before, null, "حذف");
                transaction.Commit();
                return id;
            }
            bool sourceDebit = values.DebitBranch == sourceBranch;
            long otherBranch = sourceDebit ? values.CreditBranch : values.DebitBranch;
            long sourceAccount = sourceDebit ? values.DebitAccount : values.CreditAccount;
            long otherAccount = sourceDebit ? values.CreditAccount : values.DebitAccount;
            var source = Branch(connection, transaction, sourceBranch);
            var other = Branch(connection, transaction, otherBranch);
            string debitName = CheckAccount(connection, transaction, values.DebitAccount, values.DebitBranch, AccountVisibility.Debit);
            string creditName = CheckAccount(connection, transaction, values.CreditAccount, values.CreditBranch, AccountVisibility.Credit);
            string sourceName = sourceDebit ? debitName : creditName, otherName = sourceDebit ? creditName : debitName;
            CheckAccount(connection, transaction, source.Account, otherBranch, sourceDebit ? AccountVisibility.Debit : AccountVisibility.Credit, settlement: true);
            CheckAccount(connection, transaction, other.Account, sourceBranch, sourceDebit ? AccountVisibility.Credit : AccountVisibility.Debit, settlement: true);
            command.CommandText = "SELECT ExchangePrice FROM dbo.tblCurrencies WITH(HOLDLOCK) WHERE ID=@currency";
            command.Parameters.Add("@currency", SqlDbType.BigInt).Value = values.Currency;
            object rateValue = command.ExecuteScalar();
            decimal rate = rateValue == null || rateValue == DBNull.Value ? 0 : Convert.ToDecimal(rateValue);
            if (rate <= 0) throw new InvalidOperationException("سعر صرف العملة غير صالح.");
            decimal equivalent = checked(values.Amount * rate);
            var debits = sourceDebit ? new[] { (otherBranch, source.Account), (sourceBranch, sourceAccount) }
                : new[] { (otherBranch, otherAccount), (sourceBranch, other.Account) };
            CheckCeilings(connection, transaction, debits, equivalent, local, remote, confirmCeiling);
            var entryValues = new BranchSpendingValues { Amount = values.Amount, Currency = values.Currency, Date = values.Date, Notes = values.Notes };
            if (expected == null)
            {
                // Journal details belong to the branch opposite their header. The type follows the details.
                local = AddEntry(connection, transaction, RemoteDocument, sourceBranch, entryValues);
                remote = AddEntry(connection, transaction, Document, otherBranch, entryValues);
            }
            else WriteScope(connection, transaction, id, Marker, () =>
            {
                DeleteDetails(connection, transaction, local);
                DeleteDetails(connection, transaction, remote);
            });
            BindValues(command, entryValues, local, remote);
            command.Parameters.Add("@debitBranch", SqlDbType.BigInt).Value = values.DebitBranch;
            command.Parameters.Add("@debit", SqlDbType.BigInt).Value = values.DebitAccount;
            command.Parameters.Add("@creditBranch", SqlDbType.BigInt).Value = values.CreditBranch;
            command.Parameters.Add("@credit", SqlDbType.BigInt).Value = values.CreditAccount;
            if (expected != null) command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
            command.CommandText = expected == null ? @"INSERT dbo.tblBranchJournal(TheNumber,PayAmount,PayCurrencyID,TheDate,Notes,DebitBranchID,DebitAccountID,CreditBranchID,CreditAccountID,UserID,Prints,EnterTime,EntryID,RemoteEntryID,TheYear,BranchID)
VALUES(@local,@amount,@currency,@dateText,@notes,@debitBranch,@debit,@creditBranch,@credit,@user,0,@stamp,@local,@remote,YEAR(@date),@source); SELECT CONVERT(bigint,SCOPE_IDENTITY());" : @"UPDATE dbo.tblBranchJournal SET PayAmount=@amount,PayCurrencyID=@currency,TheDate=@dateText,Notes=@notes,
DebitBranchID=@debitBranch,DebitAccountID=@debit,CreditBranchID=@creditBranch,CreditAccountID=@credit,UserID=@user,EnterTime=@stamp,TheYear=YEAR(@date) WHERE ID=@id; SELECT @id;";
            id = Convert.ToInt64(command.ExecuteScalar());
            WriteScope(connection, transaction, id, Marker, () =>
            {
                UpdateEntry(connection, transaction, local, id, sourceBranch, entryValues);
                UpdateEntry(connection, transaction, remote, id, otherBranch, entryValues);
            });
            decimal localAmount = sourceDebit ? -values.Amount : values.Amount;
            decimal localEquivalent = sourceDebit ? -equivalent : equivalent;
            string suffix = " " + (values.Notes ?? ""), direction = sourceDebit ? "الى حساب " : "من حساب ";
            AddDetail(connection, transaction, local, source.Account, otherBranch, localAmount, localEquivalent, values.Currency,
                "مقابل قيد بين الفرع " + direction + otherName + " في فرع " + other.Name + suffix);
            AddDetail(connection, transaction, local, otherAccount, otherBranch, -localAmount, -localEquivalent, values.Currency,
                "مقابل قيد بين الفرع " + direction + otherName + " في فرع " + source.Name + suffix);
            AddDetail(connection, transaction, remote, other.Account, sourceBranch, -localAmount, -localEquivalent, values.Currency,
                "مقابل قيد بين الفرع في فرع " + source.Name + " حساب " + sourceName + suffix);
            AddDetail(connection, transaction, remote, sourceAccount, sourceBranch, localAmount, localEquivalent, values.Currency,
                "مقابل قيد بين الفرع " + (sourceDebit ? "من حساب " : "الى حساب ") + otherName + " في فرع " + other.Name + suffix);
            command.Parameters.Clear();
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
            command.CommandText = "SELECT * FROM dbo.vewBranchJournal WHERE [الرقم]=@id";
            var after = new DataTable();
            using (var reader = command.ExecuteReader()) after.Load(reader);
            Audit(command, before, after.Rows[0], expected == null ? "إضافة" : "تعديل");
            transaction.Commit();
            return id;
        }

        private static void CheckExisting(SqlConnection connection, SqlTransaction transaction, DataRow row)
        {
            using var command = new SqlCommand(@"SELECT COUNT(*) FROM dbo.tblEntries WITH(UPDLOCK,HOLDLOCK) WHERE DocID=@id AND
((ID=@local AND DocType=@remoteDocument AND BranchID=@source) OR(ID=@remote AND DocType=@document AND BranchID=@other));
SELECT ParentID,COUNT(*),SUM(CASE WHEN Amount<0 AND MCAmount<0 THEN 1 ELSE 0 END),SUM(CASE WHEN Amount>0 AND MCAmount>0 THEN 1 ELSE 0 END),
SUM(Amount),SUM(MCAmount),MIN(BranchID),MAX(BranchID) FROM dbo.tblEntriesDetails WITH(UPDLOCK,HOLDLOCK)
WHERE ParentID IN(@local,@remote) GROUP BY ParentID;", connection, transaction);
            long local = Convert.ToInt64(row["EntryID"]), source = Convert.ToInt64(row["BranchID"]);
            long other = Convert.ToInt64(row["DebitBranchID"]) == source ? Convert.ToInt64(row["CreditBranchID"]) : Convert.ToInt64(row["DebitBranchID"]);
            command.Parameters.AddWithValue("@id", row["الرقم"]);
            command.Parameters.AddWithValue("@document", Document);
            command.Parameters.AddWithValue("@remoteDocument", RemoteDocument);
            command.Parameters.AddWithValue("@local", local);
            command.Parameters.AddWithValue("@remote", row["RemoteEntryID"]);
            command.Parameters.AddWithValue("@source", source);
            command.Parameters.AddWithValue("@other", other);
            using var reader = command.ExecuteReader();
            reader.Read();
            if (reader.GetInt32(0) != 2) throw new InvalidOperationException(Conflict);
            reader.NextResult();
            int count = 0;
            while (reader.Read())
            {
                long branch = reader.GetInt64(0) == local ? other : source;
                if (reader.GetInt32(1) != 2 || reader.GetInt32(2) != 1 || reader.GetInt32(3) != 1 ||
                    Math.Abs(Convert.ToDouble(reader[4])) > 0.000001 || Math.Abs(Convert.ToDouble(reader[5])) > 0.000001 ||
                    reader.IsDBNull(6) || reader.IsDBNull(7) || reader.GetInt64(6) != branch || reader.GetInt64(7) != branch)
                    throw new InvalidOperationException(Conflict);
                count++;
            }
            if (count != 2) throw new InvalidOperationException(Conflict);
        }

        private static void Audit(SqlCommand command, DataRow before, DataRow after, string action)
        {
            var row = before ?? after;
            string Snapshot(DataRow value) => value == null ? "" : string.Join("$", value.ItemArray.Take(12).Select(item => Convert.ToString(item, CultureInfo.InvariantCulture)));
            command.Parameters.Clear();
            command.CommandText = Requests.HistorySql;
            command.Parameters.AddWithValue("@docId", row["الرقم"]);
            command.Parameters.AddWithValue("@docType", Document);
            command.Parameters.AddWithValue("@action", action);
            command.Parameters.AddWithValue("@cols", string.Join("$", row.Table.Columns.Cast<DataColumn>().Take(12).Select(column => column.ColumnName)));
            command.Parameters.AddWithValue("@old", Snapshot(before));
            command.Parameters.AddWithValue("@new", Snapshot(after));
            command.Parameters.AddWithValue("@historyDate", row["التاريخ"]);
            command.Parameters.AddWithValue("@user", User);
            command.Parameters.AddWithValue("@time", BusinessDate.SqlTimestamp(DateTime.Now));
            command.ExecuteNonQuery();
        }
    }
}
