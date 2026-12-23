using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using dataAcess;

namespace Station_System.PL
{
    public static class DashboardConfigurationRepository
    {
        internal static Func<SqlConnection> ConnectionFactory;
        public static event EventHandler Changed;
        public static long CurrentUserId { get { long id; return long.TryParse(clsSettings.userID, out id) ? id : 0; } }
        public static readonly string CreateSchemaSql = BuildSchemaSql();

        public static List<DashboardItemDefinition> CreateDefaults()
        {
            string[] names = { "المبيعات", "تكلفة المبيعات", "إجمالي المخزون", "مردود مبيعات", "ديون العملاء والفواتير", "مستحقات الموردين", "إجمالي الإيرادات", "إجمالي المصروفات" };
            string[] icons = { "sales", "cost", "stock", "returns", "customers", "suppliers", "income", "expense" };
            var items = names.Select((n, i) => new DashboardItemDefinition { Id = i + 1, Title = n, BuiltinKey = "metric:" + i,
                DisplayKind = "Card", SourceKind = "Builtin", IconKey = icons[i], SortOrder = i, IsDebit = i == 1 || i == 3 || i == 4 || i == 7 }).ToList();
            string[] sectionNames = { "معدل المبيعات خلال الفترة المحددة (لتر)", "مستويات الخزانات (لتر)", "حالة العدادات والمضخات", "حركة السيولة ووسائل الدفع", "أحدث الورديات", "أعمار الديون بحسب تاريخ الحركة" };
            string[] keys = { "sales", "tanks", "pumps", "payments", "shifts", "debts" };
            string[] displays = { "Line", "Tanks", "Table", "Donut", "Table", "Bars" };
            for (int i = 0; i < keys.Length; i++) items.Add(new DashboardItemDefinition { Id = 9 + i, Title = sectionNames[i], BuiltinKey = "section:" + keys[i],
                DisplayKind = displays[i], SourceKind = i == 1 ? "Tanks" : "Builtin", IconKey = i == 1 || i == 2 ? "fuel" : "chart", SortOrder = 8 + i });
            return items;
        }

        private static string BuildSchemaSql()
        {
            var sql = new StringBuilder(@"
SET XACT_ABORT ON;
DECLARE @lockResult int;
EXEC @lockResult=sys.sp_getapplock @Resource=N'PetroX.DashboardConfiguration.schema',
 @LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=15000;
IF @lockResult<0 BEGIN RAISERROR(N'تعذر تهيئة عناصر الإحصائية؛ أعد المحاولة.',16,1); RETURN; END;
IF OBJECT_ID(N'dbo.tblDashboardConfigurationState',N'U') IS NULL
 CREATE TABLE dbo.tblDashboardConfigurationState(ID smallint NOT NULL PRIMARY KEY CHECK(ID=1),Seeded bit NOT NULL);
IF OBJECT_ID(N'dbo.tblDashboardItems',N'U') IS NULL
 CREATE TABLE dbo.tblDashboardItems(
 ID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblDashboardItems PRIMARY KEY,
 Title nvarchar(150) NOT NULL,DisplayKind nvarchar(20) NOT NULL,SourceKind nvarchar(20) NOT NULL,
 BuiltinKey nvarchar(50) NOT NULL CONSTRAINT DF_tblDashboardItems_BuiltinKey DEFAULT(N''),
 IsDebit bit NOT NULL,IconKey nvarchar(30) NOT NULL,Description nvarchar(500) NOT NULL,
 SortOrder int NOT NULL,UpdatedAt datetime NOT NULL CONSTRAINT DF_tblDashboardItems_UpdatedAt DEFAULT(GETDATE()),
 CONSTRAINT CK_tblDashboardItems_Title CHECK(LEN(LTRIM(RTRIM(Title)))>0),
 CONSTRAINT CK_tblDashboardItems_Display CHECK(DisplayKind IN(N'Card',N'Donut',N'Tanks',N'Bars',N'Line',N'Table')),
 CONSTRAINT CK_tblDashboardItems_Source CHECK(SourceKind IN(N'Accounts',N'Tanks',N'Stock',N'Builtin')));
IF OBJECT_ID(N'dbo.tblDashboardItemAccounts',N'U') IS NULL
 CREATE TABLE dbo.tblDashboardItemAccounts(ItemID int NOT NULL,AccountID bigint NOT NULL,
 CONSTRAINT PK_tblDashboardItemAccounts PRIMARY KEY(ItemID,AccountID),
 CONSTRAINT FK_tblDashboardItemAccounts_Item FOREIGN KEY(ItemID) REFERENCES dbo.tblDashboardItems(ID) ON DELETE CASCADE);
IF OBJECT_ID(N'dbo.tblDashboardUserAccess',N'U') IS NULL
 CREATE TABLE dbo.tblDashboardUserAccess(UserID bigint NOT NULL CONSTRAINT PK_tblDashboardUserAccess PRIMARY KEY,
 ShowDashboard bit NOT NULL,UpdatedAt datetime NOT NULL CONSTRAINT DF_tblDashboardUserAccess_UpdatedAt DEFAULT(GETDATE()));
IF OBJECT_ID(N'dbo.tblDashboardUserItems',N'U') IS NULL
 CREATE TABLE dbo.tblDashboardUserItems(UserID bigint NOT NULL,ItemID int NOT NULL,Enabled bit NOT NULL,
 CONSTRAINT PK_tblDashboardUserItems PRIMARY KEY(UserID,ItemID),
 CONSTRAINT FK_tblDashboardUserItems_User FOREIGN KEY(UserID) REFERENCES dbo.tblDashboardUserAccess(UserID) ON DELETE CASCADE,
 CONSTRAINT FK_tblDashboardUserItems_Item FOREIGN KEY(ItemID) REFERENCES dbo.tblDashboardItems(ID) ON DELETE CASCADE);
IF NOT EXISTS(SELECT 1 FROM dbo.tblDashboardConfigurationState WITH(UPDLOCK,HOLDLOCK) WHERE ID=1)
BEGIN
 INSERT dbo.tblDashboardConfigurationState(ID,Seeded) VALUES(1,0);
END;
IF EXISTS(SELECT 1 FROM dbo.tblDashboardConfigurationState WHERE ID=1 AND Seeded=0)
BEGIN
");
            foreach (var item in CreateDefaults())
                sql.Append(" INSERT dbo.tblDashboardItems(Title,DisplayKind,SourceKind,BuiltinKey,IsDebit,IconKey,Description,SortOrder) VALUES(N'")
                    .Append(item.Title.Replace("'", "''")).Append("',N'").Append(item.DisplayKind).Append("',N'").Append(item.SourceKind)
                    .Append("',N'").Append(item.BuiltinKey).Append("',").Append(item.IsDebit ? 1 : 0).Append(",N'").Append(item.IconKey)
                    .Append("',N'',").Append(item.SortOrder).Append(");\n");
            sql.Append(" UPDATE dbo.tblDashboardConfigurationState SET Seeded=1 WHERE ID=1;\nEND;\n");
            return sql.ToString();
        }

        private static SqlConnection Open()
        {
            if (CurrentUserId <= 0 || (Program.groupUser_id <= 0 && clsSettings.BranchID <= 0))
                throw new UnauthorizedAccessException("يجب تسجيل الدخول أولاً.");
            var connection = ConnectionFactory == null ? TankRepository.OpenConnection() : ConnectionFactory();
            if (connection == null) throw new InvalidOperationException("لم يتم الاتصال بقاعدة البيانات.");
            dataAcess.BranchDatabase.Open(connection);
            try { RequireUser(connection, null); return connection; } catch { connection.Dispose(); throw; }
        }
        private static SqlCommand Command(SqlConnection connection, SqlTransaction transaction, string sql)
        { var command = dataAcess.BranchDatabase.ReadCommand(sql, connection, transaction);
            command.CommandTimeout = 40;
            return command; }
        private static void RequireUser(SqlConnection connection, SqlTransaction transaction)
        {
            using (var command = Command(connection, transaction, "SELECT COUNT_BIG(*) FROM dbo.tblUsers WHERE ID=@user AND ISNULL(UserGroupID,0)=@branch AND UserState=N'ممكن'"))
            {
                command.Parameters.Add("@user", SqlDbType.BigInt).Value = CurrentUserId;
                command.Parameters.Add("@branch", SqlDbType.Int).Value = Program.groupUser_id;
                if (Convert.ToInt64(command.ExecuteScalar()) != 1) throw new UnauthorizedAccessException("تعذر التحقق من المستخدم الحالي.");
            }
        }
        private static bool IsAdministrator(SqlConnection connection, SqlTransaction transaction)
        {
            if (CurrentUserId == 3 && string.Equals(clsSettings.userName?.Trim(), "مدير النظام", StringComparison.Ordinal))
                return true;
            using (var command = Command(connection, transaction, "SELECT COUNT_BIG(*) FROM dbo.tbl_PermissionsGroup_users WHERE UserID=@user AND GroupID=1"))
            { command.Parameters.Add("@user", SqlDbType.BigInt).Value = CurrentUserId; return Convert.ToInt64(command.ExecuteScalar()) > 0; }
        }
        private static void RequireAdministrator(SqlConnection connection, SqlTransaction transaction)
        { if (!IsAdministrator(connection, transaction)) throw new UnauthorizedAccessException("هذه الشاشة مخصصة لمدير النظام أو مجموعة مدراء النظام."); }
        public static bool IsAdministrator()
        { try { using (var connection = Open()) return IsAdministrator(connection, null); } catch { return false; } }
        public static void RequireAdministrator()
        { using (var connection = Open()) RequireAdministrator(connection, null); }
        private static void EnsureSchema(SqlConnection connection)
        {
            using (var transaction = connection.BeginTransaction())
            {
                try { using (var command = Command(connection, transaction, CreateSchemaSql)) command.ExecuteNonQuery(); transaction.Commit(); }
                catch { transaction.Rollback(); throw; }
            }
        }
        public static void EnsureSchema() { using (var connection = Open()) EnsureSchema(connection); }
        private static DataTable Read(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            using (var command = Command(connection, transaction, sql))
            {
                if (parameters != null) command.Parameters.AddRange(parameters);
                using (var adapter = new SqlDataAdapter(command)) { var table = new DataTable(); adapter.Fill(table); return table; }
            }
        }

        private static List<DashboardItemDefinition> GetItems(SqlConnection connection, SqlTransaction transaction)
        {
            using (var table = Read(connection, transaction, "SELECT ID,Title,DisplayKind,SourceKind,BuiltinKey,IsDebit,IconKey,Description,SortOrder FROM dbo.tblDashboardItems ORDER BY SortOrder,ID"))
            using (var accounts = Read(connection, transaction, "SELECT ItemID,AccountID FROM dbo.tblDashboardItemAccounts ORDER BY ItemID,AccountID"))
            {
                return table.Rows.Cast<DataRow>().Select(r => new DashboardItemDefinition {
                    Id = Convert.ToInt32(r["ID"]), Title = Convert.ToString(r["Title"]), DisplayKind = Convert.ToString(r["DisplayKind"]),
                    SourceKind = Convert.ToString(r["SourceKind"]), BuiltinKey = Convert.ToString(r["BuiltinKey"]), IsDebit = Convert.ToBoolean(r["IsDebit"]),
                    IconKey = Convert.ToString(r["IconKey"]), Description = Convert.ToString(r["Description"]), SortOrder = Convert.ToInt32(r["SortOrder"]),
                    AccountIds = accounts.Rows.Cast<DataRow>().Where(a => Convert.ToInt32(a["ItemID"]) == Convert.ToInt32(r["ID"]))
                        .Select(a => Convert.ToInt64(a["AccountID"])).ToList() }).ToList();
            }
        }
        public static List<DashboardItemDefinition> GetItems()
        { using (var connection = Open()) { EnsureSchema(connection); return GetItems(connection, null); } }
        public static List<DashboardItemDefinition> GetVisibleItems()
        {
            using (var connection = Open())
            {
                EnsureSchema(connection); var items = GetItems(connection, null); var access = GetUserAccess(connection, null, CurrentUserId, items);
                return access.ShowDashboard ? items.Where(x => access.EnabledItemIds.Contains(x.Id)).ToList() : new List<DashboardItemDefinition>();
            }
        }
        public static DataTable GetAccounts()
        {
            using (var connection = Open()) { RequireAdministrator(connection, null); return Read(connection, null,
                "SELECT ID,accountNumber AS AccountNumber,accountName AS AccountName,fatherNumber AS FatherNumber,accountType AS AccountType FROM dbo.tblAccounts WHERE 1=1" + AccountVisibility.And("ID") + " ORDER BY accountNumber,ID"); }
        }
        public static DataTable GetUsers()
        { using (var connection = Open()) { RequireAdministrator(connection, null); return Read(connection, null, "SELECT ID,UserName,UserState,UserGroupID FROM dbo.tblUsers ORDER BY UserName,ID"); } }
        public static HashSet<long> ResolveAccountIds(DataTable table, IEnumerable<long> selected)
        { return DashboardItemOptions.ResolveAccountIds(table, selected); }

        public static void ValidateItem(DashboardItemDefinition item)
        {
            if (item == null) throw new ArgumentNullException("item");
            item.Title = (item.Title ?? "").Trim(); item.Description = (item.Description ?? "").Trim();
            item.BuiltinKey = item.BuiltinKey ?? ""; item.AccountIds = (item.AccountIds ?? new List<long>()).Distinct().ToList();
            if (item.Title.Length == 0 || item.Title.Length > 150) throw new ArgumentException("أدخل اسم العنصر، بحد أقصى 150 حرفاً.");
            if (item.Description.Length > 500) throw new ArgumentException("الوصف لا يزيد عن 500 حرف.");
            if (!DashboardItemOptions.DisplayKinds.Any(x => x.Key == item.DisplayKind) || !DashboardItemOptions.SourceKinds.Any(x => x.Key == item.SourceKind)
                || !DashboardItemOptions.Icons.Any(x => x.Key == item.IconKey)) throw new ArgumentException("اختر طريقة العرض والمصدر والأيقونة من القوائم.");
            if (item.SourceKind == "Accounts" && (item.AccountIds.Count == 0 || item.AccountIds.Any(x => x <= 0))) throw new ArgumentException("اختر حساباً واحداً على الأقل.");
            if (item.SourceKind == "Builtin" && !CreateDefaults().Any(x => x.BuiltinKey == item.BuiltinKey)) throw new ArgumentException("المصدر الحالي متاح للعناصر الافتراضية فقط.");
            if (item.SortOrder < 0 || item.SortOrder > 1000000) throw new ArgumentException("ترتيب العرض غير صالح.");
        }
        private static dataAcess.OperationHistory ItemHistory(SqlTransaction transaction, int id) =>
            dataAcess.OperationHistory.CaptureSettings(transaction, "عناصر لوحة المعلومات", id, @"
                SELECT ID [الرقم],Title [العنوان],DisplayKind [العرض],SourceKind [المصدر],BuiltinKey [المؤشر],
                    IsDebit [مدين],IconKey [الأيقونة],Description [الوصف],SortOrder [الترتيب]
                FROM dbo.tblDashboardItems WITH(UPDLOCK,HOLDLOCK) WHERE ID=@id;
                SELECT AccountID [رقم الحساب] FROM dbo.tblDashboardItemAccounts WITH(UPDLOCK,HOLDLOCK)
                WHERE ItemID=@id ORDER BY AccountID;");

        public static int SaveItem(DashboardItemDefinition item)
        {
            ValidateItem(item);
            using (var connection = Open())
            {
                RequireAdministrator(connection, null); EnsureSchema(connection);
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        RequireAdministrator(connection, transaction);
                        if (item.SourceKind == "Accounts")
                            using (var accounts = Read(connection, transaction, "SELECT ID FROM dbo.tblAccounts WITH(HOLDLOCK)"))
                            { var available = new HashSet<long>(accounts.Rows.Cast<DataRow>().Select(r => Convert.ToInt64(r["ID"]))); if (item.AccountIds.Any(x => !available.Contains(x))) throw new ArgumentException("أحد الحسابات لم يعد موجوداً. حدّث قائمة الحسابات."); }
                        if (item.SourceKind == "Builtin")
                            using (var check = Command(connection, transaction, "SELECT COUNT(*) FROM dbo.tblDashboardItems WITH(UPDLOCK,HOLDLOCK) WHERE ID=@id AND BuiltinKey=@key"))
                            { check.Parameters.Add("@id", SqlDbType.Int).Value = item.Id; check.Parameters.Add("@key", SqlDbType.NVarChar, 50).Value = item.BuiltinKey; if (Convert.ToInt32(check.ExecuteScalar()) != 1) throw new ArgumentException("المصدر الحالي متاح للعنصر الافتراضي نفسه فقط."); }
                        string sql = item.Id == 0 ? "INSERT dbo.tblDashboardItems(Title,DisplayKind,SourceKind,BuiltinKey,IsDebit,IconKey,Description,SortOrder) VALUES(@title,@display,@source,@builtin,@debit,@icon,@description,@sort); SELECT CONVERT(int,SCOPE_IDENTITY());"
                            : "UPDATE dbo.tblDashboardItems SET Title=@title,DisplayKind=@display,SourceKind=@source,BuiltinKey=@builtin,IsDebit=@debit,IconKey=@icon,Description=@description,SortOrder=@sort,UpdatedAt=GETDATE() WHERE ID=@id; IF @@ROWCOUNT<>1 RAISERROR(N'العنصر لم يعد موجوداً. حدّث القائمة.',16,1); SELECT @id;";
                        var history = item.Id == 0 ? null : ItemHistory(transaction, item.Id);
                        int id;
                        using (var command = Command(connection, transaction, sql))
                        {
                            command.Parameters.Add("@id", SqlDbType.Int).Value = item.Id;
                            command.Parameters.Add("@title", SqlDbType.NVarChar, 150).Value = item.Title;
                            command.Parameters.Add("@display", SqlDbType.NVarChar, 20).Value = item.DisplayKind;
                            command.Parameters.Add("@source", SqlDbType.NVarChar, 20).Value = item.SourceKind;
                            command.Parameters.Add("@builtin", SqlDbType.NVarChar, 50).Value = item.BuiltinKey;
                            command.Parameters.Add("@debit", SqlDbType.Bit).Value = item.IsDebit;
                            command.Parameters.Add("@icon", SqlDbType.NVarChar, 30).Value = item.IconKey;
                            command.Parameters.Add("@description", SqlDbType.NVarChar, 500).Value = item.Description;
                            command.Parameters.Add("@sort", SqlDbType.Int).Value = item.SortOrder;
                            id = Convert.ToInt32(command.ExecuteScalar());
                        }
                        using (var command = Command(connection, transaction, "DELETE dbo.tblDashboardItemAccounts WHERE ItemID=@id"))
                        { command.Parameters.Add("@id", SqlDbType.Int).Value = id; command.ExecuteNonQuery(); }
                        if (item.SourceKind == "Accounts") foreach (long accountId in item.AccountIds)
                            using (var command = Command(connection, transaction, "INSERT dbo.tblDashboardItemAccounts(ItemID,AccountID) VALUES(@id,@account)"))
                            { command.Parameters.Add("@id", SqlDbType.Int).Value = id; command.Parameters.Add("@account", SqlDbType.BigInt).Value = accountId; command.ExecuteNonQuery(); }
                        history?.Complete("تعديل");
                        transaction.Commit(); item.Id = id;
                    }
                    catch { transaction.Rollback(); throw; }
                }
            }
            NotifyChanged(); return item.Id;
        }
        public static void DeleteItem(int itemId)
        {
            if (itemId <= 0) throw new ArgumentException("اختر العنصر المطلوب حذفه.");
            using (var connection = Open())
            {
                RequireAdministrator(connection, null); EnsureSchema(connection);
                using var transaction = connection.BeginTransaction();
                var history = ItemHistory(transaction, itemId);
                using (var command = Command(connection, transaction, "DELETE dbo.tblDashboardItems WHERE ID=@id"))
                { command.Parameters.Add("@id", SqlDbType.Int).Value = itemId; if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("العنصر لم يعد موجوداً. حدّث القائمة."); }
                history?.Complete("حذف");
                transaction.Commit();
            }
            NotifyChanged();
        }
        private static DashboardUserAccess GetUserAccess(SqlConnection connection, SqlTransaction transaction, long userId, List<DashboardItemDefinition> items)
        {
            if (userId != CurrentUserId) RequireAdministrator(connection, transaction);
            using (var users = Read(connection, transaction, "SELECT ID FROM dbo.tblUsers WHERE ID=@user", new SqlParameter("@user", SqlDbType.BigInt) { Value = userId }))
                if (users.Rows.Count != 1) throw new ArgumentException("المستخدم لم يعد موجوداً.");
            using (var settings = Read(connection, transaction, "SELECT ShowDashboard FROM dbo.tblDashboardUserAccess WHERE UserID=@user", new SqlParameter("@user", SqlDbType.BigInt) { Value = userId }))
            {
                // Until an administrator saves a policy, existing dashboard authorization stays in force.
                if (settings.Rows.Count == 0) return new DashboardUserAccess { ShowDashboard = true, EnabledItemIds = new HashSet<int>(items.Select(x => x.Id)) };
                bool show = Convert.ToBoolean(settings.Rows[0][0]);
                using (var enabled = Read(connection, transaction, "SELECT ItemID FROM dbo.tblDashboardUserItems WHERE UserID=@user AND Enabled=1", new SqlParameter("@user", SqlDbType.BigInt) { Value = userId }))
                    return new DashboardUserAccess { ShowDashboard = show, HasExplicitPolicy = true, EnabledItemIds = new HashSet<int>(enabled.Rows.Cast<DataRow>().Select(x => Convert.ToInt32(x[0]))) };
            }
        }
        public static DashboardUserAccess GetUserAccess(long userId)
        { using (var connection = Open()) { EnsureSchema(connection); return GetUserAccess(connection, null, userId, GetItems(connection, null)); } }
        public static bool CanShowDashboard()
        { try { return GetUserAccess(CurrentUserId).ShowDashboard; } catch { return false; } }
        public static void SaveUserAccess(long userId, bool showDashboard, IEnumerable<int> enabledItemIds)
        {
            var requested = new HashSet<int>(enabledItemIds ?? Enumerable.Empty<int>());
            using (var connection = Open())
            {
                RequireAdministrator(connection, null); EnsureSchema(connection);
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        RequireAdministrator(connection, transaction); var items = GetItems(connection, transaction);
                        if (requested.Except(items.Select(x => x.Id)).Any()) throw new ArgumentException("أحد العناصر لم يعد موجوداً. حدّث القائمة.");
                        using (var check = Command(connection, transaction, "SELECT COUNT(*) FROM dbo.tblUsers WITH(HOLDLOCK) WHERE ID=@user"))
                        { check.Parameters.Add("@user", SqlDbType.BigInt).Value = userId; if (Convert.ToInt32(check.ExecuteScalar()) != 1) throw new ArgumentException("المستخدم لم يعد موجوداً."); }
                        var history = dataAcess.OperationHistory.CaptureSettings(transaction, "صلاحيات لوحة المعلومات", userId, @"
                            SELECT u.ID [الرقم],u.UserName [المستخدم],a.ShowDashboard [إظهار اللوحة]
                            FROM dbo.tblUsers u LEFT JOIN dbo.tblDashboardUserAccess a WITH(UPDLOCK,HOLDLOCK) ON a.UserID=u.ID WHERE u.ID=@id;
                            SELECT i.Title [العنصر],s.Enabled [مفعّل] FROM dbo.tblDashboardUserItems s
                            JOIN dbo.tblDashboardItems i ON i.ID=s.ItemID WHERE s.UserID=@id ORDER BY s.ItemID;");
                        using (var command = Command(connection, transaction, "UPDATE dbo.tblDashboardUserAccess WITH(UPDLOCK,HOLDLOCK) SET ShowDashboard=@show,UpdatedAt=GETDATE() WHERE UserID=@user; IF @@ROWCOUNT=0 INSERT dbo.tblDashboardUserAccess(UserID,ShowDashboard) VALUES(@user,@show); DELETE dbo.tblDashboardUserItems WHERE UserID=@user;"))
                        { command.Parameters.Add("@user", SqlDbType.BigInt).Value = userId; command.Parameters.Add("@show", SqlDbType.Bit).Value = showDashboard; command.ExecuteNonQuery(); }
                        foreach (var item in items)
                            using (var command = Command(connection, transaction, "INSERT dbo.tblDashboardUserItems(UserID,ItemID,Enabled) VALUES(@user,@item,@enabled)"))
                            { command.Parameters.Add("@user", SqlDbType.BigInt).Value = userId; command.Parameters.Add("@item", SqlDbType.Int).Value = item.Id; command.Parameters.Add("@enabled", SqlDbType.Bit).Value = requested.Contains(item.Id); command.ExecuteNonQuery(); }
                        history?.Complete("تعديل");
                        transaction.Commit();
                    }
                    catch { transaction.Rollback(); throw; }
                }
            }
            NotifyChanged();
        }
        private static void NotifyChanged()
        {
            var handler = Changed;
            if (handler == null) return;
            foreach (EventHandler subscriber in handler.GetInvocationList())
            {
                try { subscriber(null, EventArgs.Empty); }
                catch (Exception error) { Trace.TraceError("Dashboard configuration was saved, but a view could not refresh: {0}", error); }
            }
        }
    }
}
