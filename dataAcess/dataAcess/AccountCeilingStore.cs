using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using PetroX.Database;

namespace dataAcess
{
    public sealed class AccountCeilingRecord
    {
        public long Id { get; set; }
        public long AccountId { get; set; }
        public string AccountName { get; set; }
        public decimal Amount { get; set; }
        public bool Automatic { get; set; }
        public decimal? ReductionAmount { get; set; }
        public int? ReductionDays { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? LastReductionDate { get; set; }
        public string Notes { get; set; }
        public byte[] Version { get; set; }

        public AccountCeilingRecord Copy() => (AccountCeilingRecord)MemberwiseClone();
    }

    public static class AccountCeilingStore
    {
        public const string FixedType = "سقف ثابت";
        public const string AutomaticType = "تقليص تلقائي";
        private const string Migration = "Accounting/012-account-ceiling-reductions.sql";
        private const string Procedure = "dbo.PetroXReduceAccountCeilings";
        private const string Conflict = "تغيّر سجل تسقيف الحساب منذ فتحه. أعد تحميل السجلات ثم حاول مجدداً.";
        private static readonly Lazy<string> installer = new Lazy<string>(() => DatabaseUpdate.ReadMigration(Migration));

        private static SqlConnection Open()
        {
            var connection = dataAccessLayer.CreateConnection();
            try { BranchDatabase.Open(connection); return connection; }
            catch { connection.Dispose(); throw; }
        }

        private static bool Installed(SqlConnection connection, SqlTransaction transaction = null)
        {
            using var command = new SqlCommand("SELECT OBJECT_ID(N'" + Procedure + "',N'P')", connection, transaction);
            return command.ExecuteScalar() != DBNull.Value;
        }

        private static void EnsureSchema(SqlConnection connection)
        {
            if (Installed(connection)) return;
            // Coordinate first use on a legacy installation with the database update button.
            using var transaction = connection.BeginTransaction();
            using var command = new SqlCommand(@"DECLARE @r int;
EXEC @r=sys.sp_getapplock @Resource=N'petrox-api:schema-migrations',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=60000;
IF @r<0 RAISERROR(N'تعذر الحصول على قفل تحديث جدول تسقيف الحسابات.',16,1);", connection, transaction) { CommandTimeout = 90 };
            command.ExecuteNonQuery();
            if (!Installed(connection, transaction))
                foreach (string batch in SchemaMigrationRunner.Batches(installer.Value))
                {
                    command.CommandText = batch;
                    command.ExecuteNonQuery();
                }
            transaction.Commit();
        }

        // Prior to the upgrade all ceilings were fixed. Querying the catalog lets
        // those databases start normally until the updater or ceiling editor installs it.
        public static void ApplyDueReductions(DateTime? asOf = null)
        {
            using var connection = Open();
            if (!Installed(connection))
            {
                using var column = new SqlCommand("SELECT COL_LENGTH(N'dbo.tblAccountsSlating',N'AutomaticReduction')", connection);
                if (column.ExecuteScalar() == DBNull.Value) return;
                EnsureSchema(connection);
            }
            using var transaction = connection.BeginTransaction();
            using var command = new SqlCommand(AccountCeilingPosting.LockSql + @"
DECLARE @day date=COALESCE(@asOf,CONVERT(date,GETDATE()));
EXEC " + Procedure + " @day;", connection, transaction) { CommandTimeout = 90 };
            command.Parameters.Add("@asOf", SqlDbType.Date).Value = (object)asOf?.Date ?? DBNull.Value;
            command.ExecuteNonQuery();
            transaction.Commit();
        }

        public static DataTable LoadRecords() => ReadRecords(false);

        public static Dictionary<long, AccountCeilingRecord> LoadForBulk()
        {
            using var scope = BranchDataScope.UseReferenceData();
            using var table = ReadRecords(true);
            // The bulk editor shows the latest visible ceiling for each account.
            return table.AsEnumerable().Where(row => !row.IsNull("AccountId")).Select(FromRow)
                .GroupBy(record => record.AccountId).ToDictionary(group => group.Key, group => group.OrderByDescending(record => record.Id).First());
        }

        private static DataTable ReadRecords(bool bulk)
        {
            using var connection = Open();
            EnsureSchema(connection);
            bool branch = BranchDatabase.IsInstalled;
            string sql = @"SELECT s.ID AS Id,a.AccountName,
    s.ReductionBalance AS Amount,
    CASE WHEN s.AutomaticReduction=1 THEN N'تقليص تلقائي' ELSE N'سقف ثابت' END AS CeilingType,
    s.ReductionAmount,s.ReductionDays,s.ReductionStartDate AS StartDate,s.Notes,u.UserName,s.EnterTime," +
                (branch ? "s.BranchID,b.BranchNameArabic AS BranchName" : "CAST(NULL AS bigint) AS BranchID,CAST(NULL AS nvarchar(200)) AS BranchName") +
                @",s.AccountID,s.LastReductionDate,s.CeilingVersion AS Version,s.Amount AS LegacyAmount
FROM dbo.tblAccountsSlating s LEFT JOIN dbo.tblAccounts a ON a.ID=s.AccountID
LEFT JOIN dbo.tblUsers u ON u.ID=s.UserID " +
                (branch ? "LEFT JOIN dbo.tblBranches b ON b.ID=s.BranchID " : "") + "WHERE 1=1 " +
                (bulk && branch ? "AND s.BranchID IN (1,@branch) AND a.BranchID IN (1,@branch) " : "") +
                AccountVisibility.And("s.AccountID") + " ORDER BY s.ID";
            using var command = BranchDatabase.ReadCommand(sql, connection);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = clsSettings.BranchID;
            using var reader = command.ExecuteReader();
            var result = new DataTable();
            result.Load(reader);
            foreach (DataRow row in result.Rows)
                if (row.IsNull("Amount") && !row.IsNull("LegacyAmount")) row["Amount"] = Convert.ToDecimal(row["LegacyAmount"]);
            result.Columns.Remove("LegacyAmount");
            result.AcceptChanges();
            return result;
        }

        public static AccountCeilingRecord FromRow(DataRow row) => new AccountCeilingRecord {
            Id = Convert.ToInt64(row["Id"]), AccountId = row.IsNull("AccountId") ? 0 : Convert.ToInt64(row["AccountId"]),
            AccountName = Convert.ToString(row["AccountName"]), Amount = row.IsNull("Amount") ? 0 : Convert.ToDecimal(row["Amount"]),
            Automatic = Convert.ToString(row["CeilingType"]) == AutomaticType, ReductionAmount = row.Field<decimal?>("ReductionAmount"),
            ReductionDays = row.Field<int?>("ReductionDays"), StartDate = row.Field<DateTime?>("StartDate"),
            LastReductionDate = row.Field<DateTime?>("LastReductionDate"), Notes = Convert.ToString(row["Notes"]),
            Version = row.Field<byte[]>("Version")
        };

        public static int Save(AccountCeilingRecord original, AccountCeilingRecord edited, DateTime? historyDate = null)
        {
            if (original == null && edited == null) return 0;
            WriteChanges(new[] { (original, edited) }, false, historyDate ?? DateTime.Today);
            return 1;
        }

        public static void SaveBatch(IDictionary<long, AccountCeilingRecord> originals, IDictionary<long, AccountCeilingRecord> edits)
        {
            var changes = new List<(AccountCeilingRecord Original, AccountCeilingRecord Edited)>();
            foreach (var pair in edits.OrderBy(item => item.Key))
            {
                originals.TryGetValue(pair.Key, out var original);
                if ((original != null && original.AccountId != pair.Key) || (pair.Value != null && pair.Value.AccountId != pair.Key))
                    throw new InvalidOperationException("تغيّر حساب أحد سجلات التسقيف.");
                if (original != null || pair.Value != null) changes.Add((original, pair.Value));
            }
            if (changes.Count != 0) WriteChanges(changes, true, DateTime.Today);
        }

        public static void Validate(AccountCeilingRecord edited, AccountCeilingRecord original = null)
        {
            if (edited.AccountId <= 0) throw new InvalidOperationException("يجب اختيار حساب فرعي.");
            if (edited.Amount < 0) throw new InvalidOperationException("لا يمكن أن يكون مبلغ التسقيف سالباً.");
            if (!edited.Automatic) return;
            bool sameInstallment = original != null && original.Automatic && original.LastReductionDate.HasValue &&
                original.AccountId == edited.AccountId && edited.Amount == original.Amount &&
                edited.ReductionAmount == original.ReductionAmount && edited.ReductionDays == original.ReductionDays &&
                edited.StartDate?.Date == original.StartDate?.Date;
            if (edited.ReductionAmount.GetValueOrDefault() <= 0 || (edited.ReductionAmount > edited.Amount && !sameInstallment))
                throw new InvalidOperationException("يجب أن يكون مبلغ التقليص أكبر من صفر وألا يتجاوز مبلغ التسقيف.");
            if (edited.ReductionDays.GetValueOrDefault() <= 0 || !edited.StartDate.HasValue)
                throw new InvalidOperationException("يجب تحديد تاريخ بدء التقليص وعدد أيام أكبر من صفر.");
            if (edited.Amount >= 1000000000000000000m || decimal.Round(edited.Amount, 10) != edited.Amount ||
                edited.ReductionAmount >= 1000000000000000000m || decimal.Round(edited.ReductionAmount.Value, 10) != edited.ReductionAmount.Value)
                throw new InvalidOperationException("تدعم مبالغ التقليص التلقائي 18 خانة صحيحة و10 خانات عشرية.");
        }

        private static void WriteChanges(IEnumerable<(AccountCeilingRecord Original, AccountCeilingRecord Edited)> changes, bool bulk, DateTime historyDate)
        {
            using var scope = BranchDataScope.UseReferenceData();
            using var db = Open();
            EnsureSchema(db);
            using var tx = db.BeginTransaction(IsolationLevel.Serializable);
            using var command = new SqlCommand(AccountCeilingPosting.LockSql, db, tx) { CommandTimeout = 90 };
            command.ExecuteNonQuery();
            long user = Convert.ToInt64(clsSettings.userID, CultureInfo.InvariantCulture);
            using var groups = new DataTable();
            using (var acl = BranchDatabase.ReadCommand(AccountVisibility.GroupsForUserQuery("@user"), db, tx))
            {
                acl.Parameters.Add("@user", SqlDbType.BigInt).Value = user;
                using var reader = acl.ExecuteReader();
                groups.Load(reader);
            }
            var hidden = AccountVisibility.ResolveHiddenIds(groups, AccountVisibility.Report);
            var protectedForEdit = AccountVisibility.ResolveHiddenIds(groups, "cmb_Accounts");
            long? groupId = null;
            DateTime now = DateTime.Now;
            foreach (var (original, edited) in changes)
            {
                if (edited != null && !groupId.HasValue)
                {
                    command.CommandText = "SELECT MIN(ID) FROM dbo.tblAccountsGroups WITH (HOLDLOCK)";
                    object id = command.ExecuteScalar();
                    if (id == DBNull.Value) throw new InvalidOperationException("تعذر حفظ سقف الحساب لعدم وجود أي مجموعة حسابات.");
                    groupId = Convert.ToInt64(id);
                }
                long account = original?.AccountId ?? edited.AccountId;
                string oldName = CheckAccount(tx, account, bulk, hidden, edited != null ? protectedForEdit : null);
                if (edited != null) Validate(edited, original);
                var existing = Versions(tx, account, bulk);
                if (bulk && original == null && existing.Count != 0)
                    throw new InvalidOperationException("للحساب سقف موجود. أعد تحميل السجلات لتعديله.");
                if (original != null && (!Matches(original, existing) || (bulk && existing.Keys.Max() != original.Id)))
                    throw new InvalidOperationException(Conflict);
                if (edited == null)
                {
                    using var remove = BranchDatabase.WriteCommand("DELETE dbo.tblAccountsSlating WHERE ID=@id AND CeilingVersion=@version", db, tx);
                    AddIdentity(remove, original);
                    if (remove.ExecuteNonQuery() == 0) throw new InvalidOperationException(Conflict);
                    History(tx, original.Id, original, null, oldName, null, user, now, historyDate);
                    continue;
                }
                string name = oldName;
                if (edited.AccountId != account)
                {
                    name = CheckAccount(tx, edited.AccountId, bulk, hidden, protectedForEdit);
                }
                long idSaved = StoreRow(tx, original, edited, groupId.Value, user, now);
                History(tx, idSaved, original, edited, oldName, name, user, now, historyDate);
            }
            tx.Commit();
        }

        private static string CheckAccount(SqlTransaction tx, long id, bool bulk, ISet<long> hidden, ISet<long> protectedForEdit)
        {
            if (hidden.Contains(id) || protectedForEdit?.Contains(id) == true)
                throw new InvalidOperationException("ليس لديك صلاحية للتعامل مع هذا الحساب.");
            string sql = "SELECT a.AccountName FROM dbo.tblAccounts a WITH(HOLDLOCK) WHERE a.ID=@id AND a.AccountType=N'فرعي' " +
                (bulk && BranchDatabase.IsInstalled ? "AND a.BranchID IN (1,@branch) " : "") +
                (protectedForEdit == null ? "" : "AND " + SuspendedAccounts.Exclusion("a.ID"));
            using var command = BranchDatabase.ReadCommand(sql, tx.Connection, tx);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = clsSettings.BranchID;
            object name = command.ExecuteScalar();
            if (name == null || name == DBNull.Value) throw new InvalidOperationException("الحساب غير متاح لهذه العملية في الفرع الحالي.");
            return Convert.ToString(name);
        }

        private static Dictionary<long, byte[]> Versions(SqlTransaction tx, long account, bool bulk)
        {
            string sql = "SELECT s.ID,s.CeilingVersion FROM dbo.tblAccountsSlating s WITH(UPDLOCK,HOLDLOCK) WHERE s.AccountID=@account" +
                (bulk && BranchDatabase.IsInstalled ? " AND s.BranchID IN (1,@branch)" : "");
            using var command = BranchDatabase.ReadCommand(sql, tx.Connection, tx);
            command.Parameters.Add("@account", SqlDbType.BigInt).Value = account;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = clsSettings.BranchID;
            var result = new Dictionary<long, byte[]>();
            using var reader = command.ExecuteReader();
            while (reader.Read()) result.Add(Convert.ToInt64(reader[0]), (byte[])reader[1]);
            return result;
        }

        private static bool Matches(AccountCeilingRecord original, IDictionary<long, byte[]> versions) =>
            original.Version != null && versions.TryGetValue(original.Id, out var version) && original.Version.SequenceEqual(version);

        private static void AddIdentity(SqlCommand command, AccountCeilingRecord row)
        {
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = row.Id;
            command.Parameters.Add("@version", SqlDbType.Binary, 8).Value = row.Version;
        }

        private static long StoreRow(SqlTransaction tx, AccountCeilingRecord original, AccountCeilingRecord row, long group, long user, DateTime now)
        {
            string write = original == null ? @"INSERT dbo.tblAccountsSlating
    (AccountsGroupID,Amount,Notes,UserID,EnterTime,AccountID,AutomaticReduction,ReductionAmount,ReductionDays,ReductionStartDate,ReductionBalance)
VALUES (@group,COALESCE(CONVERT(float,@balance),@amount),@notes,@user,@time,@account,@auto,@installment,@days,@start,@balance);
SELECT CONVERT(bigint,SCOPE_IDENTITY());" : @"UPDATE dbo.tblAccountsSlating SET
    AccountsGroupID=@group,Amount=CASE WHEN @keepAmount=1 THEN Amount ELSE COALESCE(CONVERT(float,@balance),@amount) END,
    Notes=@notes,UserID=@user,EnterTime=@time,AccountID=@account,
    AutomaticReduction=@auto,ReductionAmount=@installment,ReductionDays=@days,ReductionStartDate=@start,ReductionBalance=@balance,
    LastReductionDate=CASE WHEN @auto=1 AND AutomaticReduction=1 AND @account=AccountID AND @start=ReductionStartDate THEN LastReductionDate END
WHERE ID=@id AND CeilingVersion=@version;
SELECT CASE WHEN @@ROWCOUNT=1 THEN @id END;";
            using var command = BranchDatabase.WriteCommand(write, tx.Connection, tx);
            if (original != null)
            {
                AddIdentity(command, original);
                command.Parameters.Add("@keepAmount", SqlDbType.Bit).Value = !original.Automatic && !row.Automatic && row.Amount == original.Amount;
            }
            command.Parameters.Add("@account", SqlDbType.BigInt).Value = row.AccountId;
            command.Parameters.Add("@group", SqlDbType.BigInt).Value = group;
            command.Parameters.Add("@amount", SqlDbType.Float).Value = Convert.ToDouble(row.Amount);
            command.Parameters.Add("@notes", SqlDbType.NVarChar, -1).Value = row.Notes ?? "";
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = user;
            command.Parameters.Add("@time", SqlDbType.VarChar, 50).Value = BusinessDate.SqlTimestamp(now);
            command.Parameters.Add("@auto", SqlDbType.Bit).Value = row.Automatic;
            foreach (var field in new[] { ("@installment", row.ReductionAmount), ("@balance", (decimal?)row.Amount) })
            {
                var parameter = command.Parameters.Add(field.Item1, SqlDbType.Decimal);
                parameter.Precision = 28;
                parameter.Scale = 10;
                parameter.Value = row.Automatic ? (object)field.Item2 ?? DBNull.Value : DBNull.Value;
            }
            command.Parameters.Add("@days", SqlDbType.Int).Value = row.Automatic ? (object)row.ReductionDays ?? DBNull.Value : DBNull.Value;
            command.Parameters.Add("@start", SqlDbType.Date).Value = row.Automatic ? (object)row.StartDate?.Date ?? DBNull.Value : DBNull.Value;
            object id = command.ExecuteScalar();
            if (id == null || id == DBNull.Value) throw new InvalidOperationException(Conflict);
            return Convert.ToInt64(id);
        }

        private static void History(SqlTransaction tx, long id, AccountCeilingRecord original, AccountCeilingRecord edited,
            string oldName, string newName, long user, DateTime now, DateTime date)
        {
            string Values(AccountCeilingRecord row, string name) => row == null ? "" : string.Join("، ", name, row.Amount,
                row.Automatic ? AutomaticType : FixedType, row.Automatic ? row.ReductionAmount : null,
                row.Automatic ? row.ReductionDays : null, row.Automatic && row.StartDate.HasValue ? BusinessDate.Display(row.StartDate.Value) : "", row.Notes);
            using var command = new SqlCommand(Requests.HistorySql, tx.Connection, tx);
            command.Parameters.Add("@docId", SqlDbType.BigInt).Value = id;
            command.Parameters.Add("@action", SqlDbType.NVarChar, 50).Value = original == null ? "إضافة" : edited == null ? "حذف" : "تعديل";
            command.Parameters.Add("@docType", SqlDbType.NVarChar, 50).Value = "تسقيف الحسابات";
            command.Parameters.Add("@cols", SqlDbType.NVarChar, 3000).Value = "الحساب، مبلغ التسقيف، نوع التسقيف، مبلغ التقليص، عدد أيام التقليص، تاريخ البدء، ملاحظات";
            command.Parameters.Add("@old", SqlDbType.NVarChar, 3000).Value = Values(original, oldName);
            command.Parameters.Add("@new", SqlDbType.NVarChar, 3000).Value = Values(edited, newName);
            command.Parameters.Add("@historyDate", SqlDbType.DateTime).Value = date.Date;
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = user;
            command.Parameters.Add("@time", SqlDbType.VarChar, 30).Value = BusinessDate.SqlTimestamp(now);
            command.ExecuteNonQuery();
        }
    }
}
