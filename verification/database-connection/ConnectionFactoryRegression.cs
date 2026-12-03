using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using dataAcess;

internal static class ConnectionFactoryRegression
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
    private const BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    private static int passed;

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        passed++;
    }

    private static void SimulateClosedAfterOpen(SqlConnection connection)
    {
        var type = typeof(SqlConnection);
        var state = type.Assembly.GetType("System.Data.ProviderBase.DbConnectionClosedPreviouslyOpened", true);
        var singleton = state.GetField("SingletonInstance", Static).GetValue(null);
        // This is SqlClient's actual post-open redaction state. It changes the fixture only.
        type.GetField("_innerConnection", Instance).SetValue(connection, singleton);
    }

    private static bool HasConfiguredPassword(SqlConnection connection, string expected)
    {
        var options = typeof(SqlConnection).GetProperty("UserConnectionOptions", Instance).GetValue(connection, null);
        var password = options.GetType().GetProperty("Password", Instance | BindingFlags.Public);
        return string.Equals((string)password.GetValue(options, null), expected, StringComparison.Ordinal);
    }

    private static SqlConnection SqlSession(string host, string catalog, string user, string password, int timeout)
    {
        return new SqlConnection(new SqlConnectionStringBuilder
        {
            DataSource = host,
            InitialCatalog = catalog,
            UserID = user,
            Password = password,
            ConnectTimeout = timeout,
            PersistSecurityInfo = false
        }.ConnectionString);
    }

    private static void MissingConnection(SqlConnection connection)
    {
        dataAccessLayer.con = connection;
        try
        {
            using (var owned = dataAccessLayer.CreateConnection()) { }
        }
        catch (InvalidOperationException)
        {
            passed++;
            return;
        }
        throw new InvalidOperationException("An unavailable shared connection must be rejected.");
    }

    private static void Run()
    {
        MissingConnection(null);
        using (var empty = new SqlConnection()) MissingConnection(empty);

        string firstPassword = Guid.NewGuid().ToString("N") + ";\"";
        string secondPassword = Guid.NewGuid().ToString("N") + ";'";
        using (var first = SqlSession("first.fixture.invalid", "FirstCatalog", "fixture1", firstPassword, 19))
        using (var second = SqlSession("second.fixture.invalid", "SecondCatalog", "fixture2", secondPassword, 11))
        using (var windows = new SqlConnection("Data Source=windows.fixture.invalid;Initial Catalog=WindowsCatalog;Integrated Security=SSPI;Connect Timeout=16"))
        {
            try
            {
                dataAccessLayer.con = first;
                using (var beforeOpen = dataAccessLayer.CreateConnection())
                    Check(HasConfiguredPassword(beforeOpen, firstPassword), "The configured SQL password is required before the first Open as well.");

                SimulateClosedAfterOpen(first);
                var redacted = new SqlConnectionStringBuilder(first.ConnectionString);
                Check(redacted.Password.Length == 0 && !redacted.PersistSecurityInfo, "The shared fixture must reproduce SqlClient's post-open redaction.");

                using (var owned = dataAccessLayer.CreateConnection())
                {
                    Check(!ReferenceEquals(first, owned) && owned.State == ConnectionState.Closed, "The owned connection must be a separate, unopened instance.");
                    var publicSettings = new SqlConnectionStringBuilder(owned.ConnectionString);
                    Check(publicSettings.DataSource == "first.fixture.invalid" && publicSettings.InitialCatalog == "FirstCatalog" &&
                        publicSettings.UserID == "fixture1" && !publicSettings.IntegratedSecurity, "The owned connection must keep the selected SQL server, catalog, and authentication mode.");
                    Check(HasConfiguredPassword(owned, firstPassword), "The owned connection must retain the password that the shared public connection string omits.");
                    Check(publicSettings.Password.Length == 0 && !publicSettings.PersistSecurityInfo, "The owned connection must preserve password redaction.");
                    Check(owned.ConnectionTimeout == 19, "The owned connection must preserve the configured timeout.");
                }
                Check(ReferenceEquals(dataAccessLayer.con, first) && first.State == ConnectionState.Closed && HasConfiguredPassword(first, firstPassword),
                    "Disposing a short-lived connection must leave the shared connection usable.");

                SimulateClosedAfterOpen(second);
                dataAccessLayer.con = second;
                using (var switched = dataAccessLayer.CreateConnection())
                {
                    var settings = new SqlConnectionStringBuilder(switched.ConnectionString);
                    Check(settings.DataSource == "second.fixture.invalid" && settings.InitialCatalog == "SecondCatalog" && settings.UserID == "fixture2" &&
                        switched.ConnectionTimeout == 11 && HasConfiguredPassword(switched, secondPassword), "New owned connections must follow a replacement SQL session.");
                }

                SimulateClosedAfterOpen(windows);
                dataAccessLayer.con = windows;
                using (var owned = dataAccessLayer.CreateConnection())
                {
                    var settings = new SqlConnectionStringBuilder(owned.ConnectionString);
                    Check(settings.IntegratedSecurity && settings.UserID.Length == 0 && settings.Password.Length == 0 &&
                        settings.DataSource == "windows.fixture.invalid" && settings.InitialCatalog == "WindowsCatalog" && owned.ConnectionTimeout == 16,
                        "Integrated authentication must follow the selected Windows-authenticated session without SQL credentials.");
                }
            }
            finally
            {
                dataAccessLayer.con = null;
            }
        }
    }

    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        {
            string path = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        try
        {
            Run();
            Console.WriteLine("Connection factory regression passed {0} checks without database access.", passed);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }
}
