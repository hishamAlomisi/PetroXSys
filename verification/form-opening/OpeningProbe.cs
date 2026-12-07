using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Threading;
using dataAcess;
using dataAcess.Presentation;
using special_layout;

internal static class OpeningProbe
{
    private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    private static Assembly product;

    [STAThread]
    private static void Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]);
        AppDomain.CurrentDomain.AssemblyResolve += (sender, e) =>
        {
            string path = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
        try { Run(args); }
        catch (Exception exception) { Console.Error.WriteLine(exception); Environment.ExitCode = 1; }
    }

    private static void Run(string[] args)
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        Application.EnableVisualStyles();
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        Control.CheckForIllegalCrossThreadCalls = true;
        if (args[1] == "purchase-with-fees")
        {
            VerifyPurchaseWithFeesOpening();
            return;
        }
        if (args[1] == "purchase")
        {
            MeasurePurchase(int.Parse(args[2], CultureInfo.InvariantCulture));
            return;
        }
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = @"(localdb)\PetroXOpeningProbe", InitialCatalog = "OpeningProbe", IntegratedSecurity = true, ConnectTimeout = 5
        };
        dataAccessLayer.con = new SqlConnection(builder.ConnectionString);
        if (args[1] == "setup")
        {
            using (SqlConnection master = new SqlConnection(new SqlConnectionStringBuilder(builder.ConnectionString) { InitialCatalog = "master" }.ConnectionString))
            {
                master.Open();
                string fixturePath = Path.Combine(Path.GetTempPath(), "PetroX-OpeningProbe-" + Guid.NewGuid().ToString("N")).Replace("'", "''");
                using (var command = new SqlCommand("CREATE DATABASE OpeningProbe ON PRIMARY " +
                    "(NAME=N'OpeningProbe',FILENAME=N'" + fixturePath + ".mdf') LOG ON " +
                    "(NAME=N'OpeningProbe_log',FILENAME=N'" + fixturePath + ".ldf')", master))
                    command.ExecuteNonQuery();
            }
            using (var db = dataAccessLayer.CreateConnection())
            {
                db.Open();
                using (var command = new SqlCommand(File.ReadAllText(args[2]), db)) command.ExecuteNonQuery();
            }
            return;
        }
        Console.WriteLine("Seeding form lookups");
        if (args[1] == "reference")
        {
            VerifyReferenceData();
            return;
        }
        if (args[1] == "prepare-statement")
        {
            using (var db = dataAccessLayer.CreateConnection())
            using (var command = db.CreateCommand())
            {
                db.Open();
                command.CommandText = @"IF OBJECT_ID('dbo.tblBranches2') IS NULL
                    BEGIN CREATE TABLE dbo.tblBranches2(id bigint, branchName nvarchar(50));
                    INSERT dbo.tblBranches2 VALUES(1,N'المركز'),(2,N'الفرع التجريبي'); END;
                    IF OBJECT_ID('dbo.tblFundsInventory') IS NULL CREATE TABLE dbo.tblFundsInventory(EntryID bigint);
                    IF COL_LENGTH('dbo.tblEntries','DocType') IS NULL ALTER TABLE dbo.tblEntries ADD DocType nvarchar(50);";
                command.ExecuteNonQuery();
            }
            return;
        }
        clsSettings.userID = Environment.GetEnvironmentVariable("PETROX_PROBE_USER") ?? "3";
        clsSettings.per_groupName = "";
        clsSettings.FoundName = "";
        dataClass.dtAllAccounts = Requests.getData("SELECT * FROM dbo.tblAccounts WHERE ID BETWEEN 1 AND 12000");
        if (dataClass.dtAllAccounts.Rows.Count != 12000) throw new InvalidOperationException("Fixture unavailable.");
        dataClass.dtFunds = dataClass.dtAllAccounts.Select("ID<4").CopyToDataTable();
        dataClass.dtCurrencies = Requests.getData("SELECT * FROM dbo.tblCurrencies");
        dataClass.dtBranches.Columns.Add("ID", typeof(long));
        dataClass.dtBranches.Columns.Add("branchName");
        dataClass.dtBranches.Rows.Add(0, "All");
        dataClass.dtShowTypes.Columns.Add("thevalue");
        dataClass.dtShowTypes.Columns.Add("theText");
        dataClass.dtShowTypes.Rows.Add("0", "عرض حسب تاريخ");
        dataClass.dtShowTypes.Rows.Add("1", "عرض كافة السجلات");
        Type display = product.GetType("Station_System.PetroXDisplay", true);
        MethodInfo apply = display.GetMethod("Apply", Static);
        var applyDisplay = (Action<Form>)Delegate.CreateDelegate(typeof(Action<Form>), apply);
        var defaults = product.GetType("Station_System.DisplayPreferences", true).GetMethod("CreateDefaults", Static).Invoke(null, null);
        display.GetField("current", Static).SetValue(null, defaults);
        BaseForm.BeforeDisplayLoad = applyDisplay;
        Type navigation = product.GetType("Station_System.ScreenFieldNavigation", true);
        BaseForm.AfterDisplayLoad = (Action<Form>)Delegate.CreateDelegate(typeof(Action<Form>), navigation.GetMethod("Install", Static));
        Console.WriteLine("Opening the tab host");
        using (var shell = new Form { IsMdiContainer = true, ClientSize = new System.Drawing.Size(1250, 720), ShowInTaskbar = false })
        using (var tabs = new CustomTabControl { Dock = DockStyle.Fill })
        {
            shell.Controls.Add(tabs);
            shell.Show();
            if (args[1] == "account-statement")
            {
                MeasureAccountStatement(shell, tabs, applyDisplay, int.Parse(args[2], CultureInfo.InvariantCulture));
                return;
            }
            if (args[1] == "styles")
            {
                for (int i = 0; i < 10; i++)
                    Measure("RecordStyles", () => System.Windows.Application.LoadComponent(new Uri("/dataAcess;component/dataAcess/Presentation/RecordStyles.xaml", UriKind.Relative)));
                return;
            }
            Type formType = typeof(BaseForm).Assembly.GetType("dataAcess.forms." + args[1], true);
            for (int i = 0; i < int.Parse(args[2], CultureInfo.InvariantCulture); i++)
            {
                Console.WriteLine("RUN " + args[1] + " " + i);
                string scenario = args.Length > 3 ? args[3] : "";
                bool blocked = scenario == "blocked" || scenario == "lifecycle" || scenario == "on-demand" && i == 1;
                SqlConnection locker = null;
                Task release = null;
                TaskCompletionSource<bool> firstPaint = scenario == "on-demand" && blocked
                    ? new TaskCompletionSource<bool>() : null;
                if (blocked)
                {
                    locker = dataAccessLayer.CreateConnection();
                    locker.Open();
                    using (var command = new SqlCommand("BEGIN TRAN; UPDATE dbo." + Table(args[1]) + " WITH (TABLOCKX) SET Prints=Prints WHERE ID=2", locker))
                        command.ExecuteNonQuery();
                    SqlConnection held = locker;
                    Task hold = firstPaint == null ? Task.Delay(650) : Task.WhenAny(firstPaint.Task, Task.Delay(5000));
                    release = hold.ContinueWith(_ =>
                    {
                        using (var command = new SqlCommand("ROLLBACK", held)) command.ExecuteNonQuery();
                    }, TaskScheduler.Default);
                }
                try
                {
                    var elapsed = Stopwatch.StartNew();
                    Form form = null;
                    Measure("Resolve form type (legacy)", () => Array.Find(formType.Assembly.GetTypes(), t => t == formType));
                    Measure("Form constructor", () => form = (Form)Activator.CreateInstance(formType));
                    using (form)
                    {
                        Measure("Permissions", () => applayPermissions.getFormPermission(form));
                        Measure("PetroXDisplay.Apply", () => applyDisplay(form));
                        form.Load += (sender, e) => Print("Load finished", elapsed);
                        form.Shown += (sender, e) => Print("Shown finished", elapsed);
                        var page = ((IRecordPageHost)form).Page;
                        int layouts = 0;
                        page.LayoutUpdated += (sender, e) => layouts++;
                        Measure("Tab attach and Show", () => tabs.addNewTab(shell, args[1], form));
                        if (scenario == "lifecycle" && i == 0)
                        {
                            form.Close();
                            release.GetAwaiter().GetResult();
                            Drain();
                            if (!form.IsDisposed) throw new InvalidOperationException("Closing an opening form did not dispose it.");
                            Console.WriteLine("PASS close during initial read");
                            continue;
                        }
                        if (scenario == "lifecycle" && i == 2)
                        {
                            string documentType = args[1] == "frmRecivingFound" ? "قبض عملاء" : args[1] == "frmSpending" ? "صرف عملاء" : "قيد بسيط";
                            if (!((BaseForm)form).OpenStatementDocument(new StatementDocument(2, 2, documentType, DateTime.Today)))
                                throw new InvalidOperationException("Document navigation failed during initial read.");
                            Console.WriteLine("PASS document navigation during initial read");
                        }
                        NumberBox amount = null;
                        if (scenario == "lifecycle" && i == 1)
                        {
                            var view = (System.Windows.Controls.UserControl)formType.GetField("view", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form);
                            amount = (NumberBox)view.FindName("Amount");
                            amount.Text = "123.45";
                        }
                        Drain();
                        if (scenario == "on-demand")
                        {
                            Print("First paint and input", elapsed);
                            if (firstPaint != null)
                            {
                                if (release.IsCompleted || elapsed.ElapsedMilliseconds >= 5000)
                                    throw new InvalidOperationException("The ledger lock expired before the form became responsive.");
                                firstPaint.TrySetResult(true);
                            }
                            if (page.Records.Items.Count != 0) throw new InvalidOperationException("Normal opening loaded ledger records.");
                            if (i == 0)
                            {
                                string type = args[1] == "frmRecivingFound" ? "قبض عملاء" : args[1] == "frmSpending" ? "صرف عملاء" : "قيد بسيط";
                                if (!((BaseForm)form).OpenStatementDocument(new StatementDocument(2, 2, type, DateTime.Today)))
                                    throw new InvalidOperationException("The statement document was not opened.");
                                Drain();
                                var selection = page.Records.SelectedItem as DataRowView;
                                if (page.Records.Items.Count != 1 || selection == null || Convert.ToInt64(selection["EntryID"]) != 2)
                                    throw new InvalidOperationException("Statement navigation did not display the requested record by itself.");
                                Console.WriteLine("PASS normal open empty, statement opens entry 2");
                                if (clsSettings.userID == "4")
                                {
                                    if (((BaseForm)form).OpenStatementDocument(new StatementDocument(3, 3, type, DateTime.Today)))
                                        throw new InvalidOperationException("Statement navigation opened another user's entry.");
                                    Console.WriteLine("PASS statement respects the user-only restriction");
                                }
                            }
                            else
                            {
                                var refresh = page.Buttons.Children.OfType<System.Windows.Controls.Button>().Single(b => Convert.ToString(b.Content) == "تحديث");
                                refresh.RaiseEvent(new System.Windows.RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
                                var wait = Stopwatch.StartNew();
                                while (page.Records.Items.Count == 0 && wait.ElapsedMilliseconds < 4000)
                                {
                                    Drain();
                                    Thread.Sleep(1);
                                }
                                int expectedRows = clsSettings.userID == "4" ? 500 : 1000;
                                if (page.Records.Items.Count != expectedRows)
                                    throw new InvalidOperationException("Refresh loaded " + page.Records.Items.Count + " rows, expected " + expectedRows + ".");
                                Console.WriteLine("PASS opening with a locked ledger; explicit refresh returned " + expectedRows + " rows");
                            }
                            form.Close();
                            Drain();
                            continue;
                        }
                        if (scenario == "lifecycle" && i == 2 &&
                            (!(page.Records.SelectedItem is DataRowView) || Convert.ToInt64(((DataRowView)page.Records.SelectedItem)["EntryID"]) != 2))
                            throw new InvalidOperationException("The initial ledger replaced the navigated selection.");
                        Print("First paint and input", elapsed);
                        Console.WriteLine("LAYOUTS " + layouts);
                        while (page.Records.Items.Count == 0 && elapsed.ElapsedMilliseconds < 2200)
                        {
                            Drain();
                            System.Threading.Thread.Sleep(1);
                        }
                        Print("Records available", elapsed);
                        Console.WriteLine("ROWS " + page.Records.Items.Count);
                        if (amount != null)
                        {
                            if (amount.Text != "123.45") throw new InvalidOperationException("The initial ledger replaced the draft amount.");
                            Console.WriteLine("PASS draft input during initial read");
                        }
                        int expected = clsSettings.userID == "4" ? 500 : 1000;
                        if (page.Records.Items.Count != expected)
                        {
                            object view = formType.GetField("view", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form);
                            var receipt = view as System.Windows.Controls.UserControl;
                            var feedback = receipt.FindName("Feedback") as System.Windows.Controls.TextBlock;
                            var rows = formType.GetField("dtViews", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form) as DataTable;
                            string message = feedback == null ? "" : feedback.Text;
                            if (rows.Columns.Contains("error") && rows.Rows.Count > 0) message = Convert.ToString(rows.Rows[0][0]);
                            throw new InvalidOperationException("Unexpected ledger result (" + rows.Rows.Count + "): " + message);
                        }
                        Drain();
                        form.Close();
                        Drain();
                    }
                }
                finally
                {
                    if (firstPaint != null) firstPaint.TrySetResult(true);
                    if (release != null) release.GetAwaiter().GetResult();
                    if (locker != null) locker.Dispose();
                }
            }
        }
    }

    private static void VerifyPurchaseWithFeesOpening()
    {
        var accounts = new DataTable();
        accounts.Columns.Add("id", typeof(long));
        accounts.Columns.Add("accountNumber");
        accounts.Columns.Add("accountName");
        for (int i = 1; i <= 12000; i++)
            accounts.Rows.Add(i, (i <= 9000 ? "1211" : "1238") + i, "حساب " + i);
        accounts.Rows.Add(12001, "441001", "حساب آخر");
        dataClass.dtAllAccounts = accounts;
        var currencies = new DataTable();
        currencies.Columns.Add("id", typeof(long));
        currencies.Columns.Add("currencyName");
        currencies.Columns.Add("ExchangePrice", typeof(decimal));
        currencies.Rows.Add(1, "يمني", 1m);
        dataClass.dtCurrencies = currencies;
        dataClass.dtShowTypes.Columns.Add("thevalue");
        dataClass.dtShowTypes.Columns.Add("theText");
        dataClass.dtShowTypes.Rows.Add("0", "عرض حسب تاريخ");
        dataClass.dtShowTypes.Rows.Add("1", "عرض كافة السجلات");

        Type display = product.GetType("Station_System.PetroXDisplay", true);
        var apply = (Action<Form>)Delegate.CreateDelegate(typeof(Action<Form>), display.GetMethod("Apply", Static));
        typeof(dataClass).GetField("PrepareAccountSuggestions").SetValue(null,
            Delegate.CreateDelegate(typeof(Func<ComboBox, bool>), display.GetMethod("PrepareAccountSuggestions", Static)));
        display.GetField("current", Static).SetValue(null,
            product.GetType("Station_System.DisplayPreferences", true).GetMethod("CreateDefaults", Static).Invoke(null, null));
        BaseForm.BeforeDisplayLoad = apply;
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        Type type = product.GetType("Station_System.PL.frmSpecialBuies", true);
        using (var shell = new Form { IsMdiContainer = true, ClientSize = new System.Drawing.Size(1250, 720), ShowInTaskbar = false })
        using (var tabs = new CustomTabControl { Dock = DockStyle.Fill })
        {
            shell.Controls.Add(tabs);
            shell.Show();
            foreach (bool closeDuringLoad in new[] { false, true })
            {
                var materials = new TaskCompletionSource<DataTable>();
                var fees = new TaskCompletionSource<DataTable>();
                CancellationToken token = default(CancellationToken);
                int materialReads = 0, feeReads = 0;
                Func<string, CancellationToken, Task<DataTable>> read = (query, cancellation) =>
                {
                    token = cancellation;
                    if (query.Contains("tblStation_EntriesDetails")) { materialReads++; return materials.Task; }
                    if (query.Contains("fatherNumber=32")) { feeReads++; return fees.Task; }
                    throw new InvalidOperationException("Unexpected lookup in the opening path.");
                };
                var elapsed = Stopwatch.StartNew();
                using (var form = (Form)Activator.CreateInstance(type, fields, null, new object[] { read }, null))
                {
                    form.AccessibleName = "فاتورة مشتريات مشتقات";
                    if (materialReads != 0 || feeReads != 0) throw new InvalidOperationException("Opening reads ran before Show.");
                    apply(form);
                    tabs.addNewTab(shell, form.AccessibleName, form);
                    bool responsive = false;
                    form.BeginInvoke(new Action(() => responsive = true));
                    Drain();
                    var loading = (Task<bool>)type.GetField("openingLists", fields).GetValue(form);
                    var material = (ComboBox)type.GetField("cmbMaterial", fields).GetValue(form);
                    var addFee = (Control)type.GetField("buttonX1", fields).GetValue(form);
                    var refresh = (Control)type.GetField("btnPumpRef", fields).GetValue(form);
                    if (!form.Visible || !responsive || loading == null || loading.IsCompleted || material.Enabled || addFee.Enabled ||
                        !refresh.Enabled || materialReads != 1 || feeReads != 1)
                        throw new InvalidOperationException("The purchase tab did not remain available during the two opening reads.");
                    if (!closeDuringLoad) Print("First idle with lookups pending", elapsed);
                    if (closeDuringLoad) form.Close();

                    var materialRows = new DataTable();
                    materialRows.Columns.Add("id", typeof(long));
                    materialRows.Columns.Add("materialName");
                    materialRows.Columns.Add("storageID", typeof(long));
                    materialRows.Columns.Add("quitity", typeof(decimal));
                    materialRows.Columns.Add("salePrice", typeof(decimal));
                    materialRows.Rows.Add(1, "بنزين", 2, 300m, 550m);
                    var feeRows = new DataTable();
                    feeRows.Columns.Add("accountName");
                    feeRows.Columns.Add("amount");
                    feeRows.Columns.Add("notes");
                    feeRows.Columns.Add("accountID", typeof(long));
                    feeRows.Rows.Add("نقل المشتقات", "", "", 1001);
                    materials.SetResult(materialRows);
                    fees.SetResult(feeRows);
                    var wait = Stopwatch.StartNew();
                    while (!loading.IsCompleted && wait.ElapsedMilliseconds < 12000) { Drain(); Thread.Sleep(1); }
                    if (loading.Status != TaskStatus.RanToCompletion || loading.Result == closeDuringLoad)
                        throw new InvalidOperationException("Opening completed in the wrong state.");
                    if (closeDuringLoad)
                    {
                        if (!token.IsCancellationRequested || ReferenceEquals(type.GetField("dtAjoorAccounts").GetValue(null), feeRows))
                            throw new InvalidOperationException("The closed purchase applied a pending lookup.");
                        Console.WriteLine("Closing the tab cancels both reads and discards the pending results");
                        continue;
                    }

                    var invoiceAccount = (ComboBox)type.GetField("cmbInvoiceAccount", fields).GetValue(form);
                    var feeAccount = (ComboBox)type.GetField("cmbAjoorAccount", fields).GetValue(form);
                    var supplier = (ComboBox)type.GetField("cmbMored", fields).GetValue(form);
                    invoiceAccount.SelectedIndex = 0;
                    feeAccount.SelectedIndex = 1;
                    if (!material.Enabled || !addFee.Enabled || material.SelectedIndex != -1 || material.Items.Count != 1 ||
                        invoiceAccount.Items.Count != 12000 || feeAccount.Items.Count != 12000 || supplier.Items.Count != 3000 ||
                        invoiceAccount.SelectedIndex != 0 || feeAccount.SelectedIndex != 1 ||
                        !ReferenceEquals(type.GetField("dtAjoorAccounts").GetValue(null), feeRows))
                        throw new InvalidOperationException("The two payment choices or the material and fee lists were bound incorrectly.");
                    Console.WriteLine("Material, supplier, invoice account and fee account lists passed");
                    form.Close();
                    Drain();
                }
            }
        }
    }

    private static void MeasurePurchase(int iterations)
    {
        var cache = (System.Collections.IDictionary)typeof(ReferenceData).GetField("tables", Static).GetValue(null);
        var key = cache.GetType().GetGenericArguments()[0];
        var accounts = new DataTable();
        accounts.Columns.Add("id", typeof(long));
        accounts.Columns.Add("accountType");
        accounts.Columns.Add("accountNumber");
        accounts.Columns.Add("accountName");
        for (int i = 1; i <= 12000; i++)
            accounts.Rows.Add(i, "فرعي", (i <= 9000 ? "1211" : "1238") + i, "حساب " + i);
        cache.Add(Activator.CreateInstance(key, ReferenceKind.Accounts, "select * from tblAccounts"), accounts);
        var currencies = new DataTable();
        currencies.Columns.Add("id", typeof(long));
        currencies.Columns.Add("currencyName");
        currencies.Columns.Add("ExchangePrice", typeof(decimal));
        currencies.Rows.Add(1, "يمني", 1m);
        cache.Add(Activator.CreateInstance(key, ReferenceKind.Currencies, "select * from tblCurrencies"), currencies);
        var materials = new DataTable();
        materials.Columns.Add("id", typeof(long));
        materials.Columns.Add("materialName");
        materials.Columns.Add("materialPrice", typeof(decimal));
        materials.Columns.Add("storageID", typeof(long));
        materials.Rows.Add(1, "بنزين", 300m, 1);
        cache.Add(Activator.CreateInstance(key, ReferenceKind.Materials, "select * from tblMaterials"), materials);

        Type display = product.GetType("Station_System.PetroXDisplay", true);
        var apply = (Action<Form>)Delegate.CreateDelegate(typeof(Action<Form>), display.GetMethod("Apply", Static));
        var prepare = display.GetMethod("PrepareAccountSuggestions", Static);
        if (prepare != null)
            typeof(dataClass).GetField("PrepareAccountSuggestions").SetValue(null,
                Delegate.CreateDelegate(typeof(Func<ComboBox, bool>), prepare));
        display.GetField("current", Static).SetValue(null,
            product.GetType("Station_System.DisplayPreferences", true).GetMethod("CreateDefaults", Static).Invoke(null, null));
        BaseForm.BeforeDisplayLoad = apply;
        Type navigation = product.GetType("Station_System.ScreenFieldNavigation", true);
        BaseForm.AfterDisplayLoad = (Action<Form>)Delegate.CreateDelegate(typeof(Action<Form>), navigation.GetMethod("Install", Static));
        Type type = product.GetType("Station_System.PL.frmBuies", true);
        using (var shell = new Form { IsMdiContainer = true, ClientSize = new System.Drawing.Size(1250, 720), ShowInTaskbar = false })
        using (var tabs = new CustomTabControl { Dock = DockStyle.Fill })
        {
            shell.Controls.Add(tabs);
            shell.Show();
            for (int i = 0; i < iterations; i++)
            {
                Console.WriteLine("RUN purchase " + i);
                var elapsed = Stopwatch.StartNew();
                Form form = null;
                Measure("Form constructor", () => form = (Form)Activator.CreateInstance(type));
                using (form)
                {
                    form.AccessibleName = "فاتورة المشتريات بدون أجور";
                    Measure("PetroXDisplay.Apply", () => apply(form));
                    Measure("Tab attach and Show", () => tabs.addNewTab(shell, form.AccessibleName, form));
                    Drain();
                    Print("First paint and input", elapsed);
                    var fields = BindingFlags.Instance | BindingFlags.NonPublic;
                    var supplier = (ComboBox)type.GetField("cmbMored", fields).GetValue(form);
                    var material = (ComboBox)type.GetField("cmbMaterial", fields).GetValue(form);
                    while ((supplier.Items.Count != 3000 || material.Items.Count != 1) && elapsed.ElapsedMilliseconds < 8000)
                    {
                        Drain();
                        Thread.Sleep(1);
                    }
                    if (supplier.Items.Count != 3000 || material.Items.Count != 1)
                        throw new InvalidOperationException("Purchase lookup lists did not become available.");
                    Print("Purchase lookups ready", elapsed);
                    if (i == 0)
                    {
                        var payment = (ComboBox)type.GetField("txtPushType", fields).GetValue(form);
                        var account = (ComboBox)type.GetField("txtAccount", fields).GetValue(form);
                        if (payment.SelectedIndex != 0 || account.Items.Count != 9000)
                            throw new InvalidOperationException("Purchase cash accounts did not load.");
                        payment.SelectedIndex = 1;
                        if (account.Items.Count != 3000)
                            throw new InvalidOperationException("Purchase credit accounts did not load.");
                        payment.SelectedIndex = 0;
                        if (account.Items.Count != 9000)
                            throw new InvalidOperationException("Purchase cash accounts did not return after changing payment mode.");
                        Console.WriteLine("Purchase supplier, material and payment lists passed");
                    }
                    form.Close();
                    Drain();
                }
            }
            if (prepare != null) VerifyPurchaseWhileListsWait(shell, tabs, type, apply);
        }
    }

    private static void VerifyPurchaseWhileListsWait(Form shell, CustomTabControl tabs, Type type, Action<Form> apply)
    {
        object gate = typeof(ReferenceData).GetField("gate", Static).GetValue(null);
        using (var held = new ManualResetEventSlim())
        using (var release = new ManualResetEventSlim())
        {
            var blocker = Task.Run(() =>
            {
                lock (gate)
                {
                    held.Set();
                    release.Wait(TimeSpan.FromSeconds(20));
                }
            });
            try
            {
                if (!held.Wait(TimeSpan.FromSeconds(5))) throw new InvalidOperationException("Lookup gate was not held.");
                using (var form = (Form)Activator.CreateInstance(type))
                {
                    form.AccessibleName = "فاتورة المشتريات بدون أجور";
                    apply(form);
                    tabs.addNewTab(shell, form.AccessibleName, form);
                    bool responsive = false;
                    form.BeginInvoke(new Action(() => responsive = true));
                    Drain();
                    var field = type.GetField("entryListsLoading", BindingFlags.Instance | BindingFlags.NonPublic);
                    var loading = (Task<bool>)field.GetValue(form);
                    if (!form.Visible || !responsive || loading == null || loading.IsCompleted || blocker.IsCompleted)
                        throw new InvalidOperationException("Purchase did not open and accept UI callbacks during a blocked lookup.");
                    form.Close();
                    release.Set();
                    var elapsed = Stopwatch.StartNew();
                    while (!loading.IsCompleted && elapsed.ElapsedMilliseconds < 8000) { Drain(); Thread.Sleep(1); }
                    if (!form.IsDisposed || loading.Status != TaskStatus.RanToCompletion || loading.Result)
                        throw new InvalidOperationException("Purchase applied lookups after closing.");
                    Console.WriteLine("Purchase opens and closes while lookups are pending");
                }
            }
            finally
            {
                release.Set();
                blocker.GetAwaiter().GetResult();
            }
        }
    }

    private static void MeasureAccountStatement(Form shell, CustomTabControl tabs, Action<Form> apply, int iterations)
    {
        Type type = typeof(BaseForm).Assembly.GetType("dataAcess.forms.frmAccountsReports", true);
        for (int i = 0; i < iterations; i++)
        {
            Console.WriteLine("RUN account-statement " + i);
            var elapsed = Stopwatch.StartNew();
            Form form = null;
            Measure("Form constructor", () => form = (Form)Activator.CreateInstance(type));
            using (form)
            {
                Measure("PetroXDisplay.Apply", () => apply(form));
                Measure("Tab attach and Show", () => tabs.addNewTab(shell, "كشف حساب", form));
                Drain();
                Print("First paint and input", elapsed);
                var host = form as IRecordPageHost;
                if (host != null)
                {
                    var tree = (System.Windows.Controls.TreeView)host.Page.Fields.FindName("treeVew");
                    while (tree.ItemsSource == null && elapsed.ElapsedMilliseconds < 6000)
                    {
                        Drain();
                        Thread.Sleep(1);
                    }
                    if (tree.ItemsSource == null || tree.Items.Count != 1)
                        throw new InvalidOperationException("The WPF account tree did not load.");
                }
                Print("Account tree ready", elapsed);
                form.Close();
                Drain();
            }
        }
    }

    private static string Table(string form)
    {
        switch (form)
        {
            case "frmRecivingFound": return "tblReceiving";
            case "frmSpending": return "tblSpending";
            case "frmSimpleTies": return "tblSimpleTies";
            default: throw new ArgumentException("Unknown form.");
        }
    }

    private static void VerifyReferenceData()
    {
        var tree = typeof(ReferenceData).GetMethod("TreeAccounts", Static);
        Func<string, DataTable> branch = id => (DataTable)tree.Invoke(null, new object[] { id, false });
        Func<DataTable> account = () => ReferenceData.Accounts("ID=2");
        string original = Convert.ToString(account().Rows[0]["accountName"]);
        account().Rows[0]["accountName"] = "screen-local";
        if (Convert.ToString(account().Rows[0]["accountName"]) != original)
            throw new InvalidOperationException("A screen changed the shared account rows.");
        if (branch("2").Select("ID=2").Length != 1 || branch("2").Select("ID=3").Length != 0)
            throw new InvalidOperationException("Branch filtering did not retain the correct accounts.");

        using (var connection = dataAccessLayer.CreateConnection())
        {
            connection.Open();
            using (var command = new SqlCommand("UPDATE dbo.tblAccounts SET accountName=N'renamed' WHERE ID=2; " +
                "INSERT dbo.tblAccounts VALUES (12002,'12119999',N'new account','1211',N'فرعي',2); " +
                "DELETE dbo.tblAccounts WHERE ID=3", connection))
                command.ExecuteNonQuery();
            try
            {
                if (Convert.ToString(account().Rows[0]["accountName"]) != original || branch("2").Select("ID=12002").Length != 0)
                    throw new InvalidOperationException("Consumers read the database instead of the reference tables.");
                dataAcess.classes.initialClass.RefreshAccounts();
                if (Convert.ToString(account().Rows[0]["accountName"]) != "renamed" ||
                    branch("2").Select("ID=12002 AND fatherID=12001").Length != 1 ||
                    branch("0").Select("ID=3").Length != 0 ||
                    dataClass.dtAllAccounts.Select("ID=12002").Length != 1)
                    throw new InvalidOperationException("Account refresh did not replace the dropdown and tree data.");
            }
            finally
            {
                using (var command = new SqlCommand("DELETE dbo.tblAccounts WHERE ID=12002; UPDATE dbo.tblAccounts SET accountName=@name WHERE ID=2; " +
                    "INSERT dbo.tblAccounts (ID,accountNumber,accountName,fatherNumber) VALUES (3,'12113',N'حساب 3','1211')", connection))
                {
                    command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = original;
                    command.ExecuteNonQuery();
                }
            }
        }
        Console.WriteLine("PASS reference reuse, isolated copies, branch tree and account insertion/update/deletion");
    }

    private static void Drain()
    {
        Application.DoEvents();
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(() => { }));
        Application.DoEvents();
    }

    private static void Measure(string name, Action action)
    {
        var watch = Stopwatch.StartNew();
        action();
        Print(name, watch);
    }

    private static void Print(string name, Stopwatch watch)
    {
        Console.WriteLine("{0}\t{1:F3}", name, watch.Elapsed.TotalMilliseconds.ToString("F3", CultureInfo.InvariantCulture));
    }
}
