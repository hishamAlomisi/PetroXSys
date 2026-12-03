using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using dataAcess;
using Station_System.PL;

internal static class DashboardPersistenceRegression
{
    private static int passed;
    private static void Check(bool value, string label) { if (!value) throw new Exception(label); passed++; }
    private static void Reject<T>(Action action, string label) where T : Exception
    { try { action(); } catch (T) { Check(true, label); return; } throw new Exception(label); }
    private static void Execute(string connectionString, string sql)
    { using (var connection = new SqlConnection(connectionString)) { connection.Open(); using (var command = new SqlCommand(sql, connection) { CommandTimeout = 60 }) command.ExecuteNonQuery(); } }
    private static long Count(string connectionString, string table)
    { using (var connection = new SqlConnection(connectionString)) { connection.Open(); using (var command = new SqlCommand("SELECT COUNT_BIG(*) FROM dbo." + table, connection)) return Convert.ToInt64(command.ExecuteScalar()); } }
    private static void User(long id, int permissionGroup)
    {
        clsSettings.userID = id.ToString();
        var program = typeof(DashboardRepository).Assembly.GetType("Station_System.Program", true);
        program.GetField("groupUser_id").SetValue(null, 1); program.GetField("Perm_groupID").SetValue(null, permissionGroup);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Run(string server, string output)
    {
        const string prefix = "PetroXDashboardMetadata_Test_";
        string database = prefix + Guid.NewGuid().ToString("N");
        string master = new SqlConnectionStringBuilder { DataSource = server, InitialCatalog = "master", IntegratedSecurity = true, Pooling = false, ConnectTimeout = 8 }.ConnectionString;
        string test = new SqlConnectionStringBuilder(master) { InitialCatalog = database }.ConnectionString;
        bool created = false;
        try
        {
            Execute(master, "CREATE DATABASE [" + database + "]"); created = true;
            Execute(test, @"CREATE TABLE dbo.tblUsers(ID bigint PRIMARY KEY,UserName nvarchar(100),UserGroupID int,UserState nvarchar(20));
INSERT dbo.tblUsers VALUES(1,N'مدير الاختبار',1,N'ممكن'),(2,N'موظف الاختبار',1,N'ممكن'),(3,N'محجوب',1,N'محجوب');
CREATE TABLE dbo.tbl_PermissionsGroup_users(UserID bigint,GroupID int); INSERT dbo.tbl_PermissionsGroup_users VALUES(1,1),(2,2),(3,1);
CREATE TABLE dbo.tblAccounts(ID bigint PRIMARY KEY,AccountNumber nvarchar(50),AccountName nvarchar(100),FatherNumber nvarchar(50),AccountType nvarchar(20));
INSERT dbo.tblAccounts VALUES(10,N'100',N'رئيسي',N'0',N'رئيسي'),(11,N'110',N'فرعي',N'100',N'فرعي'),(12,N'120',N'بديل',N'100',N'فرعي');");
            dataAccessLayer.con = new SqlConnection(test); User(1, 1);
            Task.WaitAll(Task.Run(() => DashboardConfigurationRepository.EnsureSchema()), Task.Run(() => DashboardConfigurationRepository.EnsureSchema()));
            Check(DashboardConfigurationRepository.GetItems().Count == 14, "Concurrent schema initialization seeds exactly once");
            DashboardConfigurationRepository.EnsureSchema(); Check(Count(test, "tblDashboardItems") == 14, "Repeated initialization preserves seeded items");
            var item = new DashboardItemDefinition { Title = "  النقدية  ", SourceKind = "Accounts", IsDebit = true, Description = "  اختبار  ", AccountIds = new List<long> { 10, 11, 11 }, SortOrder = 20 };
            DashboardConfigurationRepository.SaveItem(item);
            var saved = DashboardConfigurationRepository.GetItems().Single(x => x.Id == item.Id);
            Check(saved.Title == "النقدية" && saved.Description == "اختبار", "Saved user text is trimmed and recovered");
            Check(saved.AccountIds.SequenceEqual(new[] { 10L, 11L }) && saved.IsDebit, "Distinct account selections and debit choice survive persistence");
            saved.Title = "النقدية المعدلة"; saved.AccountIds = new List<long> { 12 }; saved.DisplayKind = "Donut";
            DashboardConfigurationRepository.SaveItem(saved);
            var updated = DashboardConfigurationRepository.GetItems().Single(x => x.Id == item.Id);
            Check(updated.Title == saved.Title && updated.DisplayKind == "Donut" && updated.AccountIds.SequenceEqual(new[] { 12L }), "Modify atomically replaces item fields and selected accounts");
            var invalid = updated.Clone(); invalid.Title = "يجب التراجع"; invalid.AccountIds.Add(999);
            Reject<ArgumentException>(() => DashboardConfigurationRepository.SaveItem(invalid), "Saving removed account is rejected");
            Check(DashboardConfigurationRepository.GetItems().Single(x => x.Id == item.Id).Title == updated.Title && Count(test, "tblDashboardItemAccounts") == 1, "Failed modify preserves prior item and account links");
            var builtin = DashboardConfigurationRepository.GetItems().Single(x => x.BuiltinKey == "metric:0"); builtin.BuiltinKey = "metric:1";
            Reject<ArgumentException>(() => DashboardConfigurationRepository.SaveItem(builtin), "Builtin source identity cannot be reassigned to another item");
            DashboardConfigurationRepository.SaveUserAccess(2, false, new[] { item.Id });
            var policy = DashboardConfigurationRepository.GetUserAccess(2);
            Check(!policy.ShowDashboard && policy.HasExplicitPolicy && policy.EnabledItemIds.SetEquals(new[] { item.Id }), "Hidden dashboard policy retains configured item flags");
            Reject<ArgumentException>(() => DashboardConfigurationRepository.SaveUserAccess(2, true, new[] { item.Id, 999 }), "Removed item cannot be granted");
            Check(!DashboardConfigurationRepository.GetUserAccess(2).ShowDashboard, "Failed grant leaves entire previous policy intact");
            DashboardConfigurationRepository.SaveUserAccess(2, true, new[] { item.Id });
            User(2, 2);
            Check(!DashboardConfigurationRepository.IsAdministrator() && DashboardConfigurationRepository.CanShowDashboard(), "Employee can use explicit dashboard grant without administration rights");
            Check(DashboardConfigurationRepository.GetVisibleItems().Single().Id == item.Id, "Employee visible list contains only granted items");
            Reject<UnauthorizedAccessException>(() => DashboardConfigurationRepository.SaveItem(updated), "Employee cannot modify items");
            Reject<UnauthorizedAccessException>(() => DashboardConfigurationRepository.DeleteItem(item.Id), "Employee cannot delete items");
            Reject<UnauthorizedAccessException>(() => DashboardConfigurationRepository.SaveUserAccess(2, false, new int[0]), "Employee cannot modify own dashboard policy");
            Reject<UnauthorizedAccessException>(() => DashboardConfigurationRepository.GetUserAccess(1), "Employee cannot inspect another user policy");
            Reject<UnauthorizedAccessException>(() => DashboardConfigurationRepository.GetAccounts(), "Employee cannot access configuration account selector");
            User(3, 1); Check(!DashboardConfigurationRepository.IsAdministrator() && !DashboardConfigurationRepository.CanShowDashboard(), "Blocked administrator account cannot access dashboard administration");
            User(1, 1); DashboardConfigurationRepository.DeleteItem(item.Id);
            Check(Count(test, "tblDashboardItemAccounts") == 0, "Deleting an item cascades selected account links");
            Check(!DashboardConfigurationRepository.GetUserAccess(2).EnabledItemIds.Contains(item.Id), "Deleting an item cascades user item grants");
            int oldCount = DashboardConfigurationRepository.GetItems().Count;
            DashboardConfigurationRepository.DeleteItem(DashboardConfigurationRepository.GetItems()[0].Id); DashboardConfigurationRepository.EnsureSchema();
            Check(DashboardConfigurationRepository.GetItems().Count == oldCount - 1, "Intentional default deletion is not reseeded on later startup");
            Directory.CreateDirectory(output);
            string summary = "Passed=" + passed + " Failed=0 Server=" + server + " IsolatedDatabase=" + database + " ProductionDatabaseWrites=False";
            File.WriteAllText(Path.Combine(output, "metadata-" + server.Replace("\\", "-").Replace(".", "local") + ".txt"), summary + Environment.NewLine);
            Console.WriteLine(summary); return 0;
        }
        finally
        {
            if (dataAccessLayer.con != null) { dataAccessLayer.con.Dispose(); dataAccessLayer.con = null; }
            SqlConnection.ClearAllPools();
            if (created && database.StartsWith(prefix, StringComparison.Ordinal) && database.Length == prefix.Length + 32)
                Execute(master, "ALTER DATABASE [" + database + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [" + database + "]");
        }
    }
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        {
            string name = new AssemblyName(e.Name).Name;
            string path = Path.Combine(runtime, name + ".dll");
            if (!File.Exists(path)) path = Path.Combine(runtime, name + ".exe");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe")); Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll"));
        try { return Run(args[1], Path.GetFullPath(args[2])); } catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
