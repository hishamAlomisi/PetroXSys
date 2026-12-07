using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;
using dataAcess.Presentation;

internal static class AdoptedDefaultsRegression
{
    private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Assembly product;
    private static int checks;
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
    private static object Call(Type type, object owner, string name, params object[] arguments)
    {
        try { return type.GetMethod(name, Members).Invoke(owner, arguments); }
        catch (TargetInvocationException exception) { throw exception.InnerException; }
    }
    private static string Script(string key)
    {
        var assembly = typeof(PresentationDefaults).Assembly;
        string resource = assembly.GetManifestResourceNames().Single(name => name.Replace('\\', '/') == "PetroX.Migrations/" + key);
        using (var stream = assembly.GetManifestResourceStream(resource))
        using (var reader = new StreamReader(stream)) return reader.ReadToEnd();
    }
    private static XDocument Profile()
    {
        using (var stream = typeof(PresentationDefaults).Assembly.GetManifestResourceStream("PetroX.PresentationDefaults.xml"))
            return XDocument.Load(stream);
    }
    private static void Choices(IDictionary actual, XElement expected, bool saved = false)
    {
        foreach (var column in expected.Elements("column"))
        {
            object choice = actual[(string)column.Attribute("key")];
            Check(choice != null, "Missing adopted column " + column.Attribute("key"));
            var type = choice.GetType();
            if (!saved || (string)column.Attribute("autoSize") != "1")
                Check(Math.Abs((double)type.GetField("Width", Members).GetValue(choice) - (double)column.Attribute("width")) <= (saved ? 1 : .001), "Adopted width changed for " + column.Attribute("key") + ": " + type.GetField("Width", Members).GetValue(choice) + " expected " + column.Attribute("width"));
            Check((bool)type.GetField("Hidden", Members).GetValue(choice) == ((string)column.Attribute("hidden") == "1"), "Adopted visibility changed");
            Check((string)type.GetField("Alignment", Members).GetValue(choice) == (string)column.Attribute("alignment"), "Adopted alignment changed");
            foreach (string property in new[] { "Wrap", "AutoSize" })
            {
                var attribute = column.Attribute(property == "Wrap" ? "wrap" : "autoSize");
                bool? value = attribute == null ? (bool?)null : (string)attribute == "1";
                Check(object.Equals(type.GetField(property, Members).GetValue(choice), value), "Adopted " + property + " changed");
            }
        }
    }
    private static void PresentationChecks()
    {
        var profile = Profile();
        string seed = Script("System/010-adopted-presentation-defaults.sql");
        var match = Regex.Match(seed, "DECLARE @profile xml=N'([\\s\\S]*?)';\\s*IF NOT EXISTS");
        Check(match.Success && XNode.DeepEquals(profile.Root, XDocument.Parse(match.Groups[1].Value.Replace("''", "'")).Root), "Database seed and application baseline differ");
        var preferences = product.GetType("Station_System.DisplayPreferences", true);
        var repository = product.GetType("Station_System.DisplaySettingsRepository", true);
        object defaults = Call(preferences, null, "CreateDefaults");
        Check((string)Call(repository, null, "Serialize", defaults) == PresentationDefaults.DisplaySettingsJson, "Display restore must exactly match the adopted snapshot");
        preferences.GetProperty("ScreenDesignPercent").SetValue(defaults, 100, null);
        defaults = Call(preferences, null, "CreateDefaults");
        Check((int)preferences.GetProperty("ScreenDesignPercent").GetValue(defaults, null) == 80, "Editing display preferences changed the fixed baseline");
        product.GetType("Station_System.PetroXDisplay", true).GetField("current", Members).SetValue(null, defaults);
        Check(profile.Root.Element("Navigation").Elements("screen").Count() == 4, "Expected four adopted navigation screens");
        foreach (var screen in profile.Root.Element("Navigation").Elements("screen"))
        {
            string key = (string)screen.Attribute("key");
            string[] order = screen.Elements("field").Select(field => (string)field.Attribute("key")).ToArray();
            Check(PresentationDefaults.NavigationOrder(key).SequenceEqual(order), "Adopted navigation order changed for " + key);
            var copy = PresentationDefaults.NavigationOrder(key); copy[0] = "temporary";
            Check(PresentationDefaults.NavigationOrder(key).SequenceEqual(order), "Navigation default array is mutable");
        }
        var store = product.GetType("Station_System.GridLayoutStore", true);
        var pathField = store.GetField("DirectoryPath", Members);
        string previous = (string)pathField.GetValue(null);
        string temporary = Path.Combine(Path.GetTempPath(), "PetroX-AdoptedDefaults-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporary); pathField.SetValue(null, temporary);
        try
        {
            Check(profile.Root.Element("Grids").Elements("grid").Count() == 9, "Expected nine adopted grids");
            foreach (var grid in profile.Root.Element("Grids").Elements("grid"))
            {
                string key = (string)grid.Attribute("key");
                XElement columns = grid.Element("columns");
                Choices((IDictionary)Call(store, null, "Load", key), columns);
                var copy = PresentationDefaults.GridColumns(key); copy.RemoveAll();
                Check(PresentationDefaults.GridColumns(key).HasElements, "Grid defaults are mutable");
                using (var host = new Form { ClientSize = new Size(950, 240), ShowInTaskbar = false,
                    StartPosition = FormStartPosition.Manual, Location = new Point(-5000, -5000) })
                using (var records = new DataGridView { Name = "adoptedDefaultsGrid", Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true })
                {
                    foreach (var column in columns.Elements("column"))
                        records.Columns.Add(new DataGridViewTextBoxColumn { Name = (string)column.Attribute("key"), HeaderText = (string)column.Attribute("key"), Width = 90, MinimumWidth = 2 });
                    records.Columns.Add(new DataGridViewTextBoxColumn { Name = "privateInternal", Visible = false });
                    records.Rows.Add();
                    host.Controls.Add(records); host.Show();
                    var commandsType = product.GetType("Station_System.NativeGridCommands", true);
                    object commands = Call(commandsType, null, "Attach", records, host);
                    var layout = commandsType.BaseType;
                    layout.GetField("identity", Members).SetValue(commands, key);
                    Call(layout, commands, "Synchronize");
                    var selected = records.Columns.Cast<DataGridViewColumn>().First(column => column.Visible);
                    Call(layout, commands, "SetPresentation", selected, "Right", (bool?)false, (bool?)false);
                    selected.Width = 333;
                    Call(layout, commands, "Save");
                    Call(layout, commands, "Restore");
                    Choices((IDictionary)layout.GetField("choices", Members).GetValue(commands), columns);
                    Check(!records.Columns["privateInternal"].Visible, "Restore exposed a private column");
                    foreach (var column in columns.Elements("column").Where(column => (string)column.Attribute("hidden") != "1"))
                    {
                        var native = records.Columns[(string)column.Attribute("key")];
                        string alignment = (string)column.Attribute("alignment");
                        Check(native.InheritedStyle.Alignment == (alignment == "Left" ? DataGridViewContentAlignment.MiddleLeft : alignment == "Center" ? DataGridViewContentAlignment.MiddleCenter : DataGridViewContentAlignment.MiddleRight), "Restored grid alignment differs from the baseline");
                        if ((string)column.Attribute("autoSize") == "0")
                            Check(Math.Abs(native.Width * 96d / records.DeviceDpi - (double)column.Attribute("width")) <= 1, "Restored fixed column width differs from the baseline");
                    }
                    Call(layout, commands, "Save");
                    Choices((IDictionary)Call(store, null, "Load", key), columns, true);
                    host.Close();
                }
            }
            foreach (string user in new[] { "QA.NewUser", "QA.OtherUser" })
            {
                string original = dataAcess.clsSettings.userID;
                try { dataAcess.clsSettings.userID = user; Choices((IDictionary)Call(store, null, "Load", "Station_System.PL.frmDailySalse3/dgvPumps"), PresentationDefaults.GridColumns("Station_System.PL.frmDailySalse3/dgvPumps")); }
                finally { dataAcess.clsSettings.userID = original; }
            }
        }
        finally
        {
            pathField.SetValue(null, previous);
            foreach (string file in Directory.GetFiles(temporary)) File.Delete(file);
            Directory.Delete(temporary);
        }
        Console.WriteLine("PASS " + checks + " adopted display, navigation and grid defaults checks; no user settings or database changed");
    }
    private static void SqlChecks(string configuration)
    {
        var settings = XDocument.Load(configuration).Descendants("dataAcess.Properties.Settings").Elements("setting")
            .ToDictionary(element => (string)element.Attribute("name"), element => element.Element("value").Value);
        var builder = new SqlConnectionStringBuilder("Integrated Security=" + settings["databaseAuth"])
        { DataSource = settings["server"], InitialCatalog = "master", Pooling = false, ConnectTimeout = 8, ApplicationName = "PetroX Isolated Defaults Verification" };
        string database = "PetroX_Defaults_QA_" + Guid.NewGuid().ToString("N");
        bool created = false;
        using (var admin = new SqlConnection(builder.ConnectionString))
        {
            admin.Open();
            try
            {
                Execute(admin, "CREATE DATABASE [" + database + "]"); created = true;
                builder.InitialCatalog = database;
                using (var connection = new SqlConnection(builder.ConnectionString))
                {
                    connection.Open();
                    Check(Convert.ToString(Scalar(connection, "SELECT DB_NAME()")) == database, "Wrong isolated database target");
                    Execute(connection, "CREATE TABLE dbo.tblBasicSystemSettings(id smallint PRIMARY KEY); INSERT dbo.tblBasicSystemSettings VALUES(1); CREATE TABLE dbo.tblEntriesDetails(ID bigint PRIMARY KEY);");
                    Execute(connection, Script("003-display-settings.sql"));
                    Execute(connection, Script("System/008-screen-navigation-order.sql"));
                    string[] keys = { "System/009-account-search-options.sql", "System/010-adopted-presentation-defaults.sql", "Accounting/005-daily-sales-payment-details.sql" };
                    foreach (string key in keys) Apply(connection, Script(key));
                    Check(Convert.ToString(Scalar(connection, "SELECT SettingsJson FROM dbo.tblDisplaySettings WHERE ID=1")) == PresentationDefaults.DisplaySettingsJson, "Database display seed differs from the approved defaults");
                    Check(Convert.ToInt32(Scalar(connection, "SELECT COUNT(*) FROM dbo.tblScreenNavigationOrder")) == 70, "Database navigation defaults were not seeded");
                    Check(Convert.ToBoolean(Scalar(connection, "SELECT AccountSearchMatchAnywhere FROM dbo.tblBasicSystemSettings WHERE id=1")), "Missing account search option migration");
                    Check(Convert.ToInt32(Scalar(connection, "SELECT COUNT(*) FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID('dbo.tblDailySalesPaymentDetails')")) == 1, "Missing sales payment detail foreign key");
                    Check(Convert.ToInt32(Scalar(connection, "SELECT COUNT(*) FROM dbo.tblPresentationDefaults WHERE ProfileKey=N'2026-12-06'")) == 1, "Missing immutable database default profile");
                    foreach (string key in keys) Apply(connection, Script(key));
                    Check(Convert.ToInt32(Scalar(connection, "SELECT COUNT(*) FROM dbo.tblScreenNavigationOrder")) == 70, "Repeated seeding duplicated navigation fields");
                    var previous = dataAcess.dataAccessLayer.con;
                    try
                    {
                        dataAcess.dataAccessLayer.con = new SqlConnection(builder.ConnectionString);
                        const string screen = "dataAcess.forms.frmBuyCurrencies";
                        Check(ScreenNavigationStore.Load(screen).SequenceEqual(PresentationDefaults.NavigationOrder(screen)), "Seeded navigation order differs from the baseline");
                        ScreenNavigationStore.Save(screen, new[] { "QA.CustomField" });
                        Execute(connection, "UPDATE dbo.tblDisplaySettings SET SettingsJson=N'{\"custom\":true}',Revision=99 WHERE ID=1; UPDATE dbo.tblBasicSystemSettings SET AccountSearchMatchAnywhere=0 WHERE id=1;");
                        PresentationDefaults.SeedMissingAsync(connection).GetAwaiter().GetResult();
                        Check(ScreenNavigationStore.Load(screen).SequenceEqual(new[] { "QA.CustomField" }), "Database update overwrote a custom navigation order");
                        Check(Convert.ToInt64(Scalar(connection, "SELECT Revision FROM dbo.tblDisplaySettings WHERE ID=1")) == 99, "Database update overwrote saved display preferences");
                        Check(!Convert.ToBoolean(Scalar(connection, "SELECT AccountSearchMatchAnywhere FROM dbo.tblBasicSystemSettings WHERE id=1")), "Update overwrote saved account search preferences");
                        ScreenNavigationStore.Save(screen, new string[0]);
                        Check(ScreenNavigationStore.Load(screen).SequenceEqual(PresentationDefaults.NavigationOrder(screen)), "Restored navigation must fall back to the fixed approved order");
                        Execute(connection, "DELETE dbo.tblDisplaySettings WHERE ID=1;");
                        PresentationDefaults.SeedMissingAsync(connection).GetAwaiter().GetResult();
                        Check(Convert.ToString(Scalar(connection, "SELECT SettingsJson FROM dbo.tblDisplaySettings WHERE ID=1")) == PresentationDefaults.DisplaySettingsJson, "Repeated database update did not repair missing default data");
                        Check(ScreenNavigationStore.Load(screen).SequenceEqual(PresentationDefaults.NavigationOrder(screen)), "Repeated update did not repair missing navigation defaults");
                    }
                    finally { dataAcess.dataAccessLayer.con = previous; }
                }
                Console.WriteLine("PASS " + checks + " checks including isolated SQL migration, repeat seeding, custom preference preservation and restore; user database never opened by SQL tests");
            }
            finally
            {
                SqlConnection.ClearAllPools();
                if (created && Regex.IsMatch(database, @"\APetroX_Defaults_QA_[0-9a-f]{32}\z"))
                    Execute(admin, "ALTER DATABASE [" + database + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [" + database + "]");
            }
        }
    }
    private static void Apply(SqlConnection connection, string sql)
    {
        using (var transaction = connection.BeginTransaction())
        using (var command = new SqlCommand(sql, connection, transaction) { CommandTimeout = 60 })
        { command.ExecuteNonQuery(); transaction.Commit(); }
    }
    private static void Execute(SqlConnection connection, string sql)
    { using (var command = new SqlCommand(sql, connection) { CommandTimeout = 60 }) command.ExecuteNonQuery(); }
    private static object Scalar(SqlConnection connection, string sql)
    { using (var command = new SqlCommand(sql, connection)) return command.ExecuteScalar(); }
    [STAThread]
    private static int Main(string[] args)
    {
        AppDomain.CurrentDomain.AssemblyResolve += (sender, request) =>
        {
            string path = Path.Combine(args[0], new AssemblyName(request.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        try
        {
            Application.EnableVisualStyles(); product = Assembly.LoadFrom(Path.Combine(args[0], "PetroX.exe"));
            PresentationChecks();
            if (args.Length > 1) SqlChecks(args[1]);
            return 0;
        }
        catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
    }
}
