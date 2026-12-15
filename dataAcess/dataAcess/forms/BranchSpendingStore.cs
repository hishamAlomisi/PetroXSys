using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace dataAcess.forms
{
    internal sealed class BranchSpendingValues
    {
        internal decimal Amount;
        internal long Currency, Fund, Account, AccountBranch;
        internal DateTime Date;
        internal string Notes = "", Handler = "";
    }

    internal sealed class BranchVoucherStore
    {
        internal static readonly BranchVoucherStore Spending = new BranchVoucherStore(false);
        internal static readonly BranchVoucherStore Receiving = new BranchVoucherStore(true);
        private readonly bool receiving;
        internal string Document => receiving ? "سند قبض بين الفروع" : "سند صرف بين الفروع";
        private string Table => receiving ? "dbo.tblBranchReceiving" : "dbo.tblBranchSpending";
        private string View => receiving ? "dbo.vewBranchReceiving" : "dbo.vewBranchSpending";
        private string AccountColumn => receiving ? "ToAccountID" : "FromAccountID";
        private string FundColumn => receiving ? "FromAccountID" : "ToAccountID";
        internal string AccountPermission => receiving ? AccountVisibility.Credit : AccountVisibility.Debit;
        internal string FundPermission => receiving ? AccountVisibility.Debit : AccountVisibility.Credit;
        private string ContextMarker => receiving ? "42525243" : "42525350";
        private BranchVoucherStore(bool receiving) { this.receiving = receiving; }
        internal const string RemoteDocument = "قيد بعيد";
        private string Conflict => "تغيّر " + Document + " منذ عرضه. حدّث السجلات ثم أعد المحاولة.";
        private const string Membership = "CHARINDEX(','+CONVERT(varchar(25),a.ID)+',',','+REPLACE(COALESCE(CONVERT(varchar(max),g.AccountsList),''),' ','')+',')>0";
        private const string Accessible = @"(a.BranchID IN (1,@target) OR EXISTS(SELECT 1 FROM dbo.tblAccountsGroups g
WHERE LTRIM(RTRIM(g.AccountsGroupName))=N'حسابات مشتركة بين الفروع' AND " + Membership + "))";
        private const string Allowed = @"NOT EXISTS(SELECT 1 FROM dbo.tblAccountsGroups g WHERE g.BranchID IN(1,@target) AND " + Membership + @"
AND (g.ID=5 OR (NOT(g.ID=6 AND LTRIM(RTRIM(g.AccountsGroupName)) IN(N'حسابات مشتركة بين الفروع',N'مجموعة حسابات المركز الرئيسي'))
AND NOT EXISTS(SELECT 1 FROM dbo.tblProtectedAccountsExceptions x WHERE x.AccountsGroupID=g.ID AND x.AuthUserID=@user AND x.BranchID IN(1,@target)
AND x.PerName IN(@permission,N'AllProcess')))))";

        internal static long User => Convert.ToInt64(clsSettings.userID, CultureInfo.InvariantCulture);

        internal static SqlConnection Open()
        {
            var connection = dataAccessLayer.CreateConnection();
            try { BranchDatabase.Open(connection); return connection; }
            catch { connection.Dispose(); throw; }
        }

        private void RequireBranch()
        {
            if (clsSettings.BranchID <= 1) throw new InvalidOperationException(Document + " متاح من فرع تشغيلي فقط. ادخل من الفرع الذي سيصدر السند.");
        }

        internal DataTable Branches(bool includeCurrent = false)
        {
            using var connection = Open();
            using var command = new SqlCommand(@"SELECT ID,COALESCE(NULLIF(BranchNameArabic,N''),BranchNameEnglish) AS Caption
FROM dbo.tblBranches WHERE ID>1 AND (@include=1 OR ID<>@source) ORDER BY BranchNameArabic,ID", connection);
            command.Parameters.Add("@include", SqlDbType.Bit).Value = includeCurrent;
            command.Parameters.Add("@source", SqlDbType.BigInt).Value = clsSettings.BranchID;
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        internal DataTable Accounts(long target) => AccountChoices(target, AccountPermission, false);

        internal static DataTable AccountChoices(long target, string permission, bool includeCurrent = true)
        {
            var table = new DataTable();
            if (target <= 1 || (!includeCurrent && target == clsSettings.BranchID)) return table;
            using var connection = Open();
            using var command = new SqlCommand(@"SELECT a.ID,a.AccountName,a.AccountNumber,a.FatherNumber,a.AccountType
FROM dbo.tblAccounts a WHERE LTRIM(RTRIM(a.AccountType))=N'فرعي' AND " + Accessible + " AND " + Allowed + " ORDER BY a.AccountNumber,a.ID", connection);
            BindAccess(command, target, permission);
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        private static void BindAccess(SqlCommand command, long branch, string permission)
        {
            command.Parameters.Add("@target", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = User;
            command.Parameters.Add("@permission", SqlDbType.NVarChar, 50).Value = permission;
        }

        internal string SearchQuery(bool userOnly) => "SELECT * FROM " + View + " WHERE 1=1" +
            (userOnly ? " AND UserID=" + User.ToString(CultureInfo.InvariantCulture) : "") +
            AccountVisibility.And(AccountColumn, AccountPermission, AccountVisibility.Report) +
            AccountVisibility.And(FundColumn, FundPermission, AccountVisibility.Report);

        internal DataTable Load(DateTime? date, bool userOnly, long? entry = null) => LoadRecords(date, userOnly, entry, null);

        internal DataTable LoadSaved(long voucher, bool userOnly) => LoadRecords(null, userOnly, null, voucher);

        private DataTable LoadRecords(DateTime? date, bool userOnly, long? entry, long? voucher)
        {
            using var connection = Open();
            using var command = new SqlCommand(SearchQuery(userOnly) + (date.HasValue ? " AND [التاريخ]>=@date AND [التاريخ]<DATEADD(day,1,@date)" : "") +
                (entry.HasValue ? " AND EntryID=@entry" : "") + (voucher.HasValue ? " AND [الرقم]=@voucher" : "") + " ORDER BY [الرقم] DESC", connection);
            if (date.HasValue) command.Parameters.Add("@date", SqlDbType.DateTime).Value = date.Value.Date;
            if (entry.HasValue) command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry.Value;
            if (voucher.HasValue) command.Parameters.Add("@voucher", SqlDbType.BigInt).Value = voucher.Value;
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        internal static string CheckAccount(SqlConnection connection, SqlTransaction transaction, long account, long branch, string permission, string parent = null, bool settlement = false)
        {
            using var command = new SqlCommand(@"SELECT a.AccountName FROM dbo.tblAccounts a WITH(UPDLOCK,HOLDLOCK)
WHERE a.ID=@account AND LTRIM(RTRIM(a.AccountType))=N'فرعي' AND " + (settlement ? "1=1" : Accessible) + " AND " + Allowed +
                (parent == null ? "" : " AND a.FatherNumber=@parent"), connection, transaction);
            BindAccess(command, branch, permission);
            command.Parameters.Add("@account", SqlDbType.BigInt).Value = account;
            if (parent != null) command.Parameters.Add("@parent", SqlDbType.VarChar, 150).Value = parent;
            object name = command.ExecuteScalar();
            if (name == null) throw new InvalidOperationException("الحساب غير متاح في الفرع المحدد، أو محمي أو موقف أو لم يعد حساباً فرعياً. حدّث الاختيارات.");
            return Convert.ToString(name);
        }

        internal static (long Account, string Name) Branch(SqlConnection connection, SqlTransaction transaction, long branch)
        {
            using var command = new SqlCommand("SELECT AccountID,COALESCE(NULLIF(BranchNameArabic,N''),BranchNameEnglish) FROM dbo.tblBranches WITH(UPDLOCK,HOLDLOCK) WHERE ID=@id", connection, transaction);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = branch;
            using var reader = command.ExecuteReader();
            if (!reader.Read() || reader.IsDBNull(0)) throw new InvalidOperationException("يجب ربط كل من الفرع الحالي والفرع المحدد بحساب محاسبي في إدارة الفروع قبل حفظ السند.");
            return (reader.GetInt64(0), Convert.ToString(reader[1]));
        }

        internal long Save(DataRow expected, BranchSpendingValues values, Func<string,bool> confirmCeiling = null)
        {
            RequireBranch();
            if (values == null && expected == null) throw new InvalidOperationException("اختر السند أولاً.");
            if (values != null && (values.Amount <= 0 || values.AccountBranch <= 1 || values.AccountBranch == clsSettings.BranchID || values.Currency <= 0))
                throw new InvalidOperationException("أدخل مبلغاً موجباً واختر عملة وفرعاً مختلفاً عن فرع الدخول والإدارة.");
            using var connection = Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            using var command = new SqlCommand(AccountCeilingPosting.LockSql, connection, transaction);
            command.ExecuteNonQuery();
            long id = expected == null ? 0 : Convert.ToInt64(expected["الرقم"]);
            long localEntry = 0, remoteEntry = 0;
            DataRow before = null;
            if (expected != null)
            {
                command.CommandText = "SELECT * FROM " + View + " WITH(UPDLOCK,HOLDLOCK) WHERE [الرقم]=@id";
                command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
                var current = new DataTable();
                using (var reader = command.ExecuteReader()) current.Load(reader);
                if (current.Rows.Count != 1 || !((byte[])current.Rows[0]["Version"]).SequenceEqual((byte[])expected["Version"])) throw new InvalidOperationException(Conflict);
                before = current.Rows[0];
                localEntry = Convert.ToInt64(before["EntryID"]);
                remoteEntry = Convert.ToInt64(before["RemoteEntryID"]);
                CheckExisting(connection, transaction, before);
                SuspendedAccounts.EnsureDocumentAllowed(connection, transaction, localEntry);
                SuspendedAccounts.EnsureDocumentAllowed(connection, transaction, remoteEntry);
                CheckAccount(connection, transaction, Convert.ToInt64(before[AccountColumn]), Convert.ToInt64(before["AccountBranchID"]), AccountPermission);
                CheckAccount(connection, transaction, Convert.ToInt64(before[FundColumn]), clsSettings.BranchID, FundPermission);
            }
            if (values == null)
            {
                command.CommandText = "DELETE " + Table + " WHERE ID=@id";
                command.ExecuteNonQuery();
                Audit(command, before, null, "حذف");
                transaction.Commit();
                return id;
            }
            var source = Branch(connection, transaction, clsSettings.BranchID);
            var target = Branch(connection, transaction, values.AccountBranch);
            string accountName = CheckAccount(connection, transaction, values.Account, values.AccountBranch, AccountPermission);
            CheckAccount(connection, transaction, values.Fund, clsSettings.BranchID, FundPermission, ConfiguredAccounts.Number("CashParentAccountNumber"));
            CheckAccount(connection, transaction, target.Account, clsSettings.BranchID, AccountPermission, settlement: true);
            CheckAccount(connection, transaction, source.Account, values.AccountBranch, FundPermission, settlement: true);
            command.CommandText = "SELECT ExchangePrice FROM dbo.tblCurrencies WITH(HOLDLOCK) WHERE ID=@currency";
            command.Parameters.Add("@currency", SqlDbType.BigInt).Value = values.Currency;
            object rateValue = command.ExecuteScalar();
            decimal rate = rateValue == null || rateValue == DBNull.Value ? 0 : Convert.ToDecimal(rateValue);
            if (rate <= 0) throw new InvalidOperationException("سعر صرف العملة غير صالح.");
            decimal equivalent = checked(values.Amount * rate);
            var debits = receiving ? new[] { (clsSettings.BranchID, values.Fund), (values.AccountBranch, source.Account) }
                : new[] { (clsSettings.BranchID, target.Account), (values.AccountBranch, values.Account) };
            CheckCeilings(connection, transaction, debits, equivalent, localEntry, remoteEntry, confirmCeiling);
            if (expected == null)
            {
                localEntry = AddEntry(connection, transaction, Document, clsSettings.BranchID, values);
                remoteEntry = AddEntry(connection, transaction, RemoteDocument, values.AccountBranch, values);
            }
            else
            {
                DeleteDetails(connection, transaction, localEntry);
                RemoteScope(connection, transaction, id, () => DeleteDetails(connection, transaction, remoteEntry));
            }
            BindValues(command, values, localEntry, remoteEntry);
            command.Parameters.Add("@from", SqlDbType.BigInt).Value = receiving ? values.Fund : values.Account;
            command.Parameters.Add("@to", SqlDbType.BigInt).Value = receiving ? values.Account : values.Fund;
            if (expected != null) command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
            command.CommandText = expected == null ? @"INSERT " + Table + @"(TheNumber,ThePay,PayAmount,PayCurrencyID,AccountAmount,AccountCurrencyID,FromAccountID,TheDate,Notes,Monawalat,ToAccountID,ChequeNumber,ChequeDate,ChequeBank,UserID,Prints,EnterTime,EntryID,RemoteEntryID,TheYear,BranchID,AccountBranchID)
VALUES(@local,N'نقداً',@amount,@currency,@amount,@currency,@from,@dateText,@notes,@handler,@to,'','','',@user,0,@stamp,@local,@remote,YEAR(@date),@source,@target); SELECT CONVERT(bigint,SCOPE_IDENTITY());" : @"UPDATE " + Table + @" SET PayAmount=@amount,PayCurrencyID=@currency,AccountAmount=@amount,AccountCurrencyID=@currency,
FromAccountID=@from,TheDate=@dateText,Notes=@notes,Monawalat=@handler,ToAccountID=@to,UserID=@user,EnterTime=@stamp,TheYear=YEAR(@date),AccountBranchID=@target WHERE ID=@id; SELECT @id;";
            id = Convert.ToInt64(command.ExecuteScalar());
            UpdateEntry(connection, transaction, localEntry, id, clsSettings.BranchID, values);
            RemoteScope(connection, transaction, id, () => UpdateEntry(connection, transaction, remoteEntry, id, values.AccountBranch, values));
            string suffix = " " + (values.Notes ?? "");
            if (receiving)
            {
                AddDetail(connection, transaction, localEntry, values.Fund, clsSettings.BranchID, -values.Amount, -equivalent, values.Currency,
                    "مقابل قبض بين الفرع من حساب " + accountName + " من فرع " + source.Name + suffix);
                AddDetail(connection, transaction, localEntry, target.Account, clsSettings.BranchID, values.Amount, equivalent, values.Currency,
                    "مقابل قبض بين الفرع لفرع " + target.Name + " الى حساب " + accountName + suffix);
                string remoteNotes = "مقابل قبض بين الفرع في فرع " + source.Name + suffix;
                AddDetail(connection, transaction, remoteEntry, source.Account, values.AccountBranch, -values.Amount, -equivalent, values.Currency, remoteNotes);
                AddDetail(connection, transaction, remoteEntry, values.Account, values.AccountBranch, values.Amount, equivalent, values.Currency, remoteNotes);
            }
            else
            {
                AddDetail(connection, transaction, localEntry, target.Account, clsSettings.BranchID, -values.Amount, -equivalent, values.Currency,
                    "مقابل صرف بين الفرع من حساب " + accountName + " من فرع " + source.Name + suffix);
                AddDetail(connection, transaction, localEntry, values.Fund, clsSettings.BranchID, values.Amount, equivalent, values.Currency,
                    "مقابل صرف بين الفرع لفرع " + target.Name + " من حساب " + accountName + suffix);
                AddDetail(connection, transaction, remoteEntry, values.Account, values.AccountBranch, -values.Amount, -equivalent, values.Currency,
                    "مقابل صرف بين الفرع من فرع " + source.Name + suffix);
                AddDetail(connection, transaction, remoteEntry, source.Account, values.AccountBranch, values.Amount, equivalent, values.Currency,
                    "مقابل صرف بين الفرع من حساب " + accountName + " من فرع " + source.Name + suffix);
            }
            command.Parameters.Clear();
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
            command.CommandText = "SELECT * FROM " + View + " WHERE [الرقم]=@id";
            var after = new DataTable();
            using (var reader = command.ExecuteReader()) after.Load(reader);
            Audit(command, before, after.Rows[0], expected == null ? "إضافة" : "تعديل");
            transaction.Commit();
            return id;
        }

        internal static void BindValues(SqlCommand command, BranchSpendingValues values, long local, long remote)
        {
            command.Parameters.Clear();
            command.Parameters.Add("@amount", SqlDbType.Float).Value = (double)values.Amount;
            command.Parameters.Add("@currency", SqlDbType.BigInt).Value = values.Currency;
            command.Parameters.Add("@account", SqlDbType.BigInt).Value = values.Account;
            command.Parameters.Add("@fund", SqlDbType.BigInt).Value = values.Fund;
            command.Parameters.Add("@source", SqlDbType.BigInt).Value = clsSettings.BranchID;
            command.Parameters.Add("@target", SqlDbType.BigInt).Value = values.AccountBranch;
            command.Parameters.Add("@date", SqlDbType.DateTime).Value = values.Date.Date;
            command.Parameters.Add("@dateText", SqlDbType.VarChar, 50).Value = values.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            command.Parameters.Add("@notes", SqlDbType.NVarChar, -1).Value = values.Notes ?? "";
            command.Parameters.Add("@handler", SqlDbType.NVarChar, 1500).Value = values.Handler ?? "";
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = User;
            command.Parameters.Add("@stamp", SqlDbType.VarChar, 50).Value = BusinessDate.SqlTimestamp(DateTime.Now);
            command.Parameters.Add("@local", SqlDbType.BigInt).Value = local;
            command.Parameters.Add("@remote", SqlDbType.BigInt).Value = remote;
        }

        internal static long AddEntry(SqlConnection connection, SqlTransaction transaction, string document, long branch, BranchSpendingValues values)
        {
            using var command = new SqlCommand(@"INSERT dbo.tblEntries(EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear,BranchID)
VALUES(0,0,@document,0,@date,@notes,@user,1,0,@stamp,YEAR(@date),@branch); SELECT CONVERT(bigint,SCOPE_IDENTITY());", connection, transaction);
            BindValues(command, values, 0, 0);
            command.Parameters.Add("@document", SqlDbType.NVarChar, 50).Value = document;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            return Convert.ToInt64(command.ExecuteScalar());
        }

        internal static void UpdateEntry(SqlConnection connection, SqlTransaction transaction, long entry, long id, long branch, BranchSpendingValues values)
        {
            using var command = new SqlCommand(@"UPDATE dbo.tblEntries SET EntryNumber=@id,DocNumber=@id,DocID=@id,TheDate=@date,Notes=@notes,UserID=@user,EnterTime=@stamp,TheYear=YEAR(@date),BranchID=@branch WHERE ID=@entry", connection, transaction);
            BindValues(command, values, 0, 0);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
            command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.ExecuteNonQuery();
        }

        internal static void AddDetail(SqlConnection connection, SqlTransaction transaction, long entry, long account, long branch, decimal amount, decimal equivalent, long currency, string notes)
        {
            using var command = new SqlCommand(@"INSERT dbo.tblEntriesDetails(ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime,BranchID)
VALUES(@entry,@amount,@currency,@equivalent,@account,@notes,0,@user,@stamp,@branch)", connection, transaction);
            command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
            command.Parameters.Add("@account", SqlDbType.BigInt).Value = account;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@currency", SqlDbType.BigInt).Value = currency;
            command.Parameters.Add("@amount", SqlDbType.Float).Value = (double)amount;
            command.Parameters.Add("@equivalent", SqlDbType.Float).Value = (double)equivalent;
            command.Parameters.Add("@notes", SqlDbType.NVarChar, -1).Value = notes;
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = User;
            command.Parameters.Add("@stamp", SqlDbType.VarChar, 25).Value = BusinessDate.SqlTimestamp(DateTime.Now);
            command.ExecuteNonQuery();
        }

        internal static void DeleteDetails(SqlConnection connection, SqlTransaction transaction, long entry)
        {
            using var command = new SqlCommand("DELETE dbo.tblEntriesDetails WHERE ParentID=@entry", connection, transaction);
            command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
            command.ExecuteNonQuery();
        }

        private void RemoteScope(SqlConnection connection, SqlTransaction transaction, long id, Action write) => WriteScope(connection, transaction, id, ContextMarker, write);

        internal static void WriteScope(SqlConnection connection, SqlTransaction transaction, long id, string marker, Action write)
        {
            using var command = new SqlCommand("SELECT CONTEXT_INFO()", connection, transaction);
            var previous = (byte[])command.ExecuteScalar();
            command.CommandText = "SET CONTEXT_INFO 0x50545842" + clsSettings.BranchID.ToString("X16", CultureInfo.InvariantCulture) + marker + id.ToString("X16", CultureInfo.InvariantCulture);
            command.ExecuteNonQuery();
            try { write(); }
            finally
            {
                command.Transaction = transaction.Connection == null ? null : transaction;
                command.CommandText = "SET CONTEXT_INFO @previous";
                command.Parameters.Add("@previous", SqlDbType.VarBinary, 128).Value = previous;
                command.ExecuteNonQuery();
            }
        }

        private void CheckExisting(SqlConnection connection, SqlTransaction transaction, DataRow row)
        {
            using var command = new SqlCommand(@"SELECT COUNT(*) FROM dbo.tblEntries e WITH(UPDLOCK,HOLDLOCK)
WHERE e.DocID=@id AND ((e.ID=@local AND e.DocType=@document AND e.BranchID=@source)
OR(e.ID=@remote AND e.DocType=N'قيد بعيد' AND e.BranchID=@target));
SELECT COUNT(*),SUM(CASE WHEN d.Amount<0 THEN 1 ELSE 0 END),SUM(CASE WHEN d.Amount>0 THEN 1 ELSE 0 END)
FROM dbo.tblEntriesDetails d WITH(UPDLOCK,HOLDLOCK) WHERE d.ParentID IN(@local,@remote);", connection, transaction);
            command.Parameters.Add("@document", SqlDbType.NVarChar, 50).Value = Document;
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = row["الرقم"];
            command.Parameters.Add("@local", SqlDbType.BigInt).Value = row["EntryID"];
            command.Parameters.Add("@remote", SqlDbType.BigInt).Value = row["RemoteEntryID"];
            command.Parameters.Add("@source", SqlDbType.BigInt).Value = clsSettings.BranchID;
            command.Parameters.Add("@target", SqlDbType.BigInt).Value = row["AccountBranchID"];
            using var reader = command.ExecuteReader();
            reader.Read();
            if (reader.GetInt32(0) != 2) throw new InvalidOperationException(Conflict);
            reader.NextResult();
            reader.Read();
            if (reader.GetInt32(0) != 4 || Convert.ToInt32(reader[1]) != 2 || Convert.ToInt32(reader[2]) != 2) throw new InvalidOperationException("تفاصيل قيود السند غير متطابقة. تعذر تعديلها أو حذفها.");
        }

        internal static void CheckCeilings(SqlConnection connection, SqlTransaction transaction, (long Branch, long Account)[] debits, decimal amount, long local, long remote, Func<string,bool> confirm)
        {
            using var command = new SqlCommand(@"SELECT limits.Amount,ISNULL((SELECT SUM(CONVERT(decimal(38,16),d.MCAmount))
FROM dbo.tblEntriesDetails d WITH(HOLDLOCK) JOIN dbo.tblEntries e WITH(HOLDLOCK) ON e.ID=d.ParentID
WHERE d.AccountID=@account AND d.BranchID=@branch AND e.Debited=1 AND e.ID NOT IN(@local,@remote)),0),a.AccountName
FROM dbo.tblAccounts a CROSS APPLY(SELECT TOP(1) s.Amount FROM dbo.tblAccountsSlating s WITH(UPDLOCK,HOLDLOCK)
WHERE s.AccountID=a.ID AND s.BranchID IN(1,@branch) ORDER BY CASE WHEN s.BranchID=@branch THEN 0 ELSE 1 END,s.ID DESC) limits WHERE a.ID=@account", connection, transaction);
            command.Parameters.Add("@account", SqlDbType.BigInt);
            command.Parameters.Add("@branch", SqlDbType.BigInt);
            command.Parameters.Add("@local", SqlDbType.BigInt).Value = local;
            command.Parameters.Add("@remote", SqlDbType.BigInt).Value = remote;
            var messages = new List<string>();
            foreach (var debit in debits.Distinct())
            {
                command.Parameters["@account"].Value = debit.Account;
                command.Parameters["@branch"].Value = debit.Branch;
                using var reader = command.ExecuteReader();
                if (!reader.Read() || reader.IsDBNull(0)) continue;
                decimal ceiling = Convert.ToDecimal(reader[0]), balance = Convert.ToDecimal(reader[1]);
                if (amount > ceiling + balance) messages.Add("الحساب «" + Convert.ToString(reader[2]) + "» في الفرع " + debit.Branch +
                    "\nالسقف: " + DisplayNumbers.Format(ceiling) + "، الرصيد: " + DisplayNumbers.Format(balance) + "، مدين السند: " + DisplayNumbers.Format(amount));
            }
            if (messages.Count > 0)
            {
                command.Parameters.Clear();
                AccountCeilingPosting.ConfirmExcess(command, User, "تجاوز المستند سقف الحساب المدين.\n\n" + string.Join("\n\n", messages), confirm);
            }
        }

        private void Audit(SqlCommand command, DataRow before, DataRow after, string action)
        {
            var row = before ?? after;
            string Snapshot(DataRow value) => value == null ? "" : string.Join("$", value.ItemArray.Take(15).Select(item => Convert.ToString(item, CultureInfo.InvariantCulture)));
            command.Parameters.Clear();
            command.CommandText = Requests.HistorySql;
            command.Parameters.AddWithValue("@docId", row["الرقم"]);
            command.Parameters.AddWithValue("@docType", Document);
            command.Parameters.AddWithValue("@action", action);
            command.Parameters.AddWithValue("@cols", string.Join("$", row.Table.Columns.Cast<DataColumn>().Take(15).Select(column => column.ColumnName)));
            command.Parameters.AddWithValue("@old", Snapshot(before));
            command.Parameters.AddWithValue("@new", Snapshot(after));
            command.Parameters.AddWithValue("@historyDate", row["التاريخ"]);
            command.Parameters.AddWithValue("@user", User);
            command.Parameters.AddWithValue("@time", BusinessDate.SqlTimestamp(DateTime.Now));
            command.ExecuteNonQuery();
        }
    }
    internal static class BranchSpendingStore
    {
        internal const string Document = "سند صرف بين الفروع";
        internal const string RemoteDocument = "قيد بعيد";
        internal static DataTable Branches() => BranchVoucherStore.Spending.Branches();
        internal static DataTable Accounts(long target) => BranchVoucherStore.Spending.Accounts(target);
        internal static string SearchQuery(bool userOnly) => BranchVoucherStore.Spending.SearchQuery(userOnly);
        internal static DataTable Load(DateTime? date, bool userOnly, long? entry = null) => BranchVoucherStore.Spending.Load(date, userOnly, entry);
        internal static long Save(DataRow expected, BranchSpendingValues values, Func<string,bool> confirmCeiling = null) => BranchVoucherStore.Spending.Save(expected, values, confirmCeiling);
    }
}
