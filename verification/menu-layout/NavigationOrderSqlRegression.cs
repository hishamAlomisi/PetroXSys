using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using dataAcess.Presentation;

internal static class NavigationOrderSqlRegression
{
    internal static void Run(SqlConnection connection, Action<bool, string> check)
    {
        const string screen = "QA.Receipt";
        const string key = "System/008-screen-navigation-order.sql";
        check(ScreenNavigationStore.Load(screen).Length == 0, "navigation: pre-upgrade database retains default order");
        bool missing = false;
        try { ScreenNavigationStore.Save(screen, new[] { "amount" }); }
        catch (SqlException exception) { missing = exception.Message.Contains("تحديث قاعدة البيانات"); }
        check(missing, "navigation: save before database update gives actionable message");
        var runner = typeof(ScreenNavigationStore).Assembly.GetType("PetroX.Database.SchemaMigrationRunner", true);
        var scripts = (Dictionary<string, Func<string>>)runner.GetMethod("EmbeddedScripts", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
        check(scripts.ContainsKey(key) && scripts.ContainsKey("Accounting/004-multiple-receipts.sql"), "database updater: navigation and multiple receipt schema and permission data are embedded");
        var apply = runner.GetMethod("ApplyAsync", BindingFlags.NonPublic | BindingFlags.Static);
        Func<int> migrate = delegate
        {
            var task = (Task<int>)apply.Invoke(null, new object[] { connection, new[] { key }, new Func<string, string>(name => scripts[name]()), null, CancellationToken.None });
            return task.GetAwaiter().GetResult();
        };
        check(migrate() == 1 && migrate() == 0, "database updater: navigation migration applies once and subsequent update is idempotent");
        var first = new[] { "native:notes", "native:currency", "native:amount" };
        ScreenNavigationStore.Save(screen, first);
        check(ScreenNavigationStore.Load(screen).SequenceEqual(first), "navigation: database preserves complete field order");
        ScreenNavigationStore.Save("QA.OtherScreen", new[] { "other" });
        check(ScreenNavigationStore.Load("QA.OtherScreen").SequenceEqual(new[] { "other" }) && ScreenNavigationStore.Load(screen).SequenceEqual(first), "navigation: each screen has independent stored order");
        bool duplicate = false;
        try { ScreenNavigationStore.Save(screen, new[] { "same", "SAME" }); }
        catch (ArgumentException) { duplicate = true; }
        check(duplicate && ScreenNavigationStore.Load(screen).SequenceEqual(first), "navigation: duplicate keys rejected without altering saved order");
        using (var command = new SqlCommand(@"CREATE TRIGGER dbo.QA_FailNavigation ON dbo.tblScreenNavigationOrder AFTER INSERT AS BEGIN
            IF EXISTS(SELECT 1 FROM inserted WHERE FieldKey=N'force-failure') BEGIN RAISERROR('QA navigation rollback',16,1);ROLLBACK TRANSACTION; END END", connection)) command.ExecuteNonQuery();
        bool failed = false;
        try { ScreenNavigationStore.Save(screen, new[] { "replacement", "force-failure" }); }
        catch (SqlException) { failed = true; }
        finally { using (var command = new SqlCommand("DROP TRIGGER dbo.QA_FailNavigation", connection)) command.ExecuteNonQuery(); }
        check(failed && ScreenNavigationStore.Load(screen).SequenceEqual(first), "navigation: failed save rolls back deletion and partial inserted order");
        using (var command = new SqlCommand("SELECT COUNT(*) FROM dbo.tblScreenNavigationOrder WHERE ScreenKey=N'QA.Receipt' AND UpdatedByUserID=3", connection))
            check(Convert.ToInt32(command.ExecuteScalar()) == first.Length, "navigation: saving user recorded without changing accounting data");
        var tasks = Enumerable.Range(0, 6).Select(index => Task.Factory.StartNew(delegate { ScreenNavigationStore.Save("QA.Concurrent", new[] { "first-" + index, "second-" + index }); })).ToArray();
        Task.WaitAll(tasks);
        var concurrent = ScreenNavigationStore.Load("QA.Concurrent");
        check(concurrent.Length == 2 && concurrent[0].Substring(6) == concurrent[1].Substring(7), "navigation: concurrent saves retain one complete order");
        ScreenNavigationStore.Save(screen, new[] { "field';DROP TABLE dbo.tblScreenNavigationOrder;--" });
        check(ScreenNavigationStore.Load(screen).Length == 1, "navigation: screen and field keys use SQL parameters");
        ScreenNavigationStore.Save(screen, new string[0]);
        check(ScreenNavigationStore.Load(screen).Length == 0 && ScreenNavigationStore.Load("QA.OtherScreen").Length == 1, "navigation: restore deletes only current screen custom order");
        check(migrate() == 0 && ScreenNavigationStore.Load("QA.OtherScreen").Length == 1, "database updater: repeat update preserves saved screen preferences");
    }
}
