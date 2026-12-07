using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Windows.Forms;
using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;

internal static partial class MenuLayoutRegression
{
    private static object requestedDocument;
    private static int documentOpenCount;
    private static bool CaptureStatementDocument(object document)
    {
        requestedDocument = document;
        documentOpenCount++;
        return true;
    }

    private static object DocumentProperty(object document, string name)
    { return document.GetType().GetProperty(name).GetValue(document, null); }

    private sealed class StatementTabForm : Form { public string Number = "unchanged"; }

    private static void StatementDocumentCases(Assembly data, string output)
    {
        Type documents = data.GetType("dataAcess.Presentation.StatementDocuments", true);
        var callback = documents.GetField("OpenRequested");
        callback.SetValue(null, Delegate.CreateDelegate(callback.FieldType,
            typeof(MenuLayoutRegression).GetMethod("CaptureStatementDocument", flags)));
        try
        {
            using (var form = new Form())
            using (var grid = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false })
            {
                form.Controls.Add(grid);
                var rows = new DataTable();
                foreach (string column in new[] { "العملية", "رقمها", "التاريخ", "EntryID" }) rows.Columns.Add(column);
                rows.Rows.Add("قبض عملاء", "19", "03/06/2026", "9007199254740993");
                rows.Rows.Add("صرف عملاء", "19", "2026/06/04", "42");
                rows.Rows.Add("", "", "", "0");
                grid.DataSource = rows;
                form.Show(); Application.DoEvents();
                var first = documents.GetMethod("FromRow").Invoke(null, new object[] { grid.Rows[0] });
                Check((long)DocumentProperty(first, "EntryId") == 9007199254740993L, "statement navigation: exact global entry ID without floating-point conversion");
                Check((long)DocumentProperty(first, "Number") == 19L, "statement navigation: printed document number retained separately");
                Check((DateTime)DocumentProperty(first, "Date") == new DateTime(2026, 6, 3), "statement navigation: day-first date parsed");
                var second = documents.GetMethod("FromRow").Invoke(null, new object[] { grid.Rows[1] });
                Check((DateTime)DocumentProperty(second, "Date") == new DateTime(2026, 6, 4), "statement navigation: legacy year-first date parsed");
                Check(documents.GetMethod("FromRow").Invoke(null, new object[] { grid.Rows[2] }) == null, "statement navigation: prior balance and empty rows cannot open a document");
                data.GetType("dataAcess.Presentation.GridSummaryRows").GetMethod("Mark").Invoke(null, new object[] { rows.Rows[1] });
                Check(documents.GetMethod("FromRow").Invoke(null, new object[] { grid.Rows[1] }) == null, "statement navigation: marked totals cannot open a document");
                documents.GetMethod("Open").Invoke(null, new object[] { grid.Rows[0] });
                Check(documentOpenCount == 1 && (long)DocumentProperty(requestedDocument, "EntryId") == 9007199254740993L, "statement navigation: selected row reaches the host once");
                grid.Columns["EntryID"].Visible = false;
                bool selected = (bool)documents.GetMethod("SelectRow").Invoke(null, new object[] { grid, "EntryID", 42L });
                Check(selected && grid.CurrentRow.Index == 1, "statement navigation: exact entry selected despite duplicate displayed document number");
                Check(!(bool)documents.GetMethod("SelectRow").Invoke(null, new object[] { grid, "EntryID", 43L }), "statement navigation: missing entry does not select another record");
                form.Close();
            }

            using (Form statement = Construct("dataAcess.forms.frmAccountsReports"))
            {
                RemoveBusinessEvents(statement);
                var page = ((dataAcess.Presentation.IRecordPageHost)statement).Page;
                var tabs = (WpfControls.TabControl)page.Fields.FindName("superTabControl1");
                tabs.SelectedIndex = 1;
                var grid = page.Records;
                var rows = new DataTable();
                foreach (string column in new[] { "العملية", "رقمها", "التاريخ", "EntryID" }) rows.Columns.Add(column);
                rows.Rows.Add("قبض عملاء", "19", "03/06/2026", "731");
                rows.Rows.Add("", "", "", "0");
                statement.GetType().GetMethod("BindLedger", flags).Invoke(statement, new object[] { rows });
                grid.CurrentCell = new WpfControls.DataGridCellInfo(rows.DefaultView[0], grid.Columns[0]);
                statement.GetType().GetMethod("dgvSelection", flags).Invoke(statement, null);
                var button = (WpfControls.Button)page.Fields.FindName("btnEditDoc");
                Check(button.IsEnabled, "statement button: real document enables edit command");
                int before = documentOpenCount;
                button.RaiseEvent(new Wpf.RoutedEventArgs(WpfControls.Primitives.ButtonBase.ClickEvent));
                Check(documentOpenCount == before + 1 && (long)DocumentProperty(requestedDocument, "EntryId") == 731L, "statement button: actual click handler dispatches the selected document");
                grid.CurrentCell = new WpfControls.DataGridCellInfo(rows.DefaultView[1], grid.Columns[0]);
                statement.GetType().GetMethod("dgvSelection", flags).Invoke(statement, null);
                Check(!button.IsEnabled, "statement button: summary row disables edit command");
            }

            var special = Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(product.Location), "special layout.dll"));
            Type tabType = special.GetType("special_layout.CustomTabControl", true);
            using (var shell = new Form { IsMdiContainer = true, ClientSize = new Size(900, 600) })
            using (var tabs = (Control)Activator.CreateInstance(tabType))
            using (var document = new StatementTabForm())
            using (var other = new Form())
            {
                shell.Controls.Add(tabs); tabs.Dock = DockStyle.Fill; shell.Show();
                var add = tabType.GetMethod("addNewTab");
                add.Invoke(tabs, new object[] { shell, "سند مفتوح", document });
                add.Invoke(tabs, new object[] { shell, "تقرير آخر", other });
                var select = tabType.GetMethod("SelectFormTab", new[] { typeof(Type) });
                for (int index = 0; index < 3; index++)
                {
                    object existing = select.Invoke(tabs, new object[] { typeof(StatementTabForm) });
                    Check(ReferenceEquals(existing, document), "statement tabs: existing screen reused on request " + index);
                    document.Number = (19 + index).ToString(CultureInfo.InvariantCulture);
                    Check(((StatementTabForm)existing).Number == document.Number, "statement tabs: reused screen receives the next document number");
                }
                Check(((System.Collections.ICollection)tabType.GetProperty("Tabs").GetValue(tabs, null)).Count == 2, "statement tabs: repeated navigation creates no duplicate tabs");
                shell.Close();
            }

            using (Form shell = Construct("frm_container"))
            {
                var resolve = shell.GetType().GetMethod("StatementDocumentMenu", flags);
                string[] types = { "قبض عملاء", "سند قبض متعدد", "صرف عملاء", "قيد بسيط", "قيد مزدوج", "رصيد افتتاحي", "شراء عملة", "شراء العملات", "بيع عملة", "بيع العملات", "عمليات البيع اليومية", "فاتورة مرتجع مبيعات", "فاتورة مشتريات مشتقات", "فاتورة مشتريات", "فاتورة توريد مشتقات", "تسوية المخزون", "فارق تغيير اسعار البيع", "رصيد افتتاحي مشتقات نفطية", "جرد الصندوق", "جرد الصناديق" };
                foreach (string type in types)
                {
                    object[] args = { type, null };
                    var menu = (ToolStripMenuItem)resolve.Invoke(shell, args);
                    var editorType = (Type)args[1];
                    Check(menu != null && editorType != null, "statement routes: menu available for " + type);
                    Check(editorType.GetMethod("OpenStatementDocument").DeclaringType == editorType, "statement routes: actual data loader implemented for " + type);
                }
                object[] unknown = { "غير معروف", null };
                Check(resolve.Invoke(shell, unknown) == null && unknown[1] == null, "statement routes: unknown type cannot open a different screen");
            }
            StatementHostReceipt(data, tabType);
            AllDateEditors(data, output);
        }
        finally { callback.SetValue(null, null); }
    }

    private static void StatementHostReceipt(Assembly data, Type tabType)
    {
        var displayHook = data.GetType("dataAcess.BaseForm", true).GetField("BeforeDisplayLoad", flags);
        object originalHook = displayHook.GetValue(null);
        var settings = TypeOf("Properties.Settings").GetProperty("Default", flags).GetValue(null, null);
        var firstAccount = settings.GetType().GetProperty("firstAccount");
        object originalAccount = firstAccount.GetValue(settings, null);
        try
        {
            firstAccount.SetValue(settings, Convert.ChangeType(1, firstAccount.PropertyType), null);
            using (Form shell = Construct("frm_container"))
            using (var receipt = (Form)Activator.CreateInstance(data.GetType("dataAcess.forms.frmRecivingFound", true)))
            using (var other = new Form())
            {
                RemoveBusinessEvents(shell);
                RemoveBusinessEvents(receipt);
                displayHook.SetValue(null, new Action<Form>(form =>
                {
                    if (!ReferenceEquals(form, shell) && !ReferenceEquals(form, receipt))
                        throw new InvalidOperationException("Unexpected form during statement navigation: " + form.Name);
                }));
                var tabs = Named(shell, "customTabControl1");
                object[] route = { "قبض عملاء", null };
                var menu = (ToolStripMenuItem)shell.GetType().GetMethod("StatementDocumentMenu", flags).Invoke(shell, route);
                for (ToolStripItem item = menu; item != null; item = item.OwnerItem)
                { item.Enabled = true; item.Available = true; }
                var rows = new DataTable();
                foreach (string column in new[] { "الرقم", "الدفع", "مبلغ الدفع", "عملة الدفع", "مبلغ الحساب", "عملة الحساب", "اسم الحساب", "التاريخ", "ملاحظات", "مناولة", "الصندوق", "المستخدم", "الطبعات", "وقت الإدخال", "EntryID", "ToAccountID", "FromAccountID", "PayCurrencyID" })
                    rows.Columns.Add(column, typeof(object));
                rows.Rows.Add(19L, "نقداً", 125m, "يمني", 125m, "يمني", "حساب أول", new DateTime(2026, 6, 3), "بيان أول", "", "الصندوق", "مستخدم", 0, DateTime.Today, 731L, 201L, 101L, 1L);
                rows.Rows.Add(20L, "نقداً", 250m, "يمني", 250m, "يمني", "حساب ثان", new DateTime(2026, 6, 4), "بيان ثان", "", "الصندوق", "مستخدم", 0, DateTime.Today, 732L, 202L, 101L, 1L);
                receipt.GetType().GetMethod("ShowRecords", flags).Invoke(receipt, new object[] { rows });
                var view = (WpfControls.UserControl)receipt.GetType().GetField("view", flags).GetValue(receipt);
                object page = view.GetType().GetProperty("Page").GetValue(view, null);
                var records = (WpfControls.DataGrid)page.GetType().GetProperty("Records").GetValue(page, null);
                var add = tabType.GetMethod("addNewTab");
                add.Invoke(tabs, new object[] { shell, menu.Text, receipt });
                add.Invoke(tabs, new object[] { shell, "شاشة أخرى", other });
                var navigate = shell.GetType().GetMethod("NavigateToStatementDocument");
                Type documentType = data.GetType("dataAcess.Presentation.StatementDocument", true);
                for (int index = 0; index < 3; index++)
                {
                    int rowIndex = index % 2;
                    var row = rows.Rows[rowIndex];
                    object document = Activator.CreateInstance(documentType, new object[] { row["EntryID"], row["الرقم"], "قبض عملاء", row["التاريخ"] });
                    bool opened = (bool)navigate.Invoke(shell, new[] { document });
                    Check(opened, "statement host: receipt navigation succeeds on request " + index);
                    Check(records.SelectedItem is DataRowView && ReferenceEquals(((DataRowView)records.SelectedItem).Row, row), "statement host: actual receipt loader selects exact entry on request " + index);
                    Check(((WpfControls.TextBox)view.FindName("Notes")).Text == Convert.ToString(row["ملاحظات"]), "statement host: receipt fields populated on request " + index);
                }
                object denied = Activator.CreateInstance(documentType, new object[] { 732L, 20L, "قبض عملاء", new DateTime(2026, 6, 4) });
                menu.Enabled = false;
                Check(!(bool)navigate.Invoke(shell, new[] { denied }), "statement host: disabled document permission still blocks navigation");
                Check(records.SelectedItem is DataRowView && ReferenceEquals(((DataRowView)records.SelectedItem).Row, rows.Rows[0]), "statement host: denied navigation leaves displayed document unchanged");
                menu.Enabled = true;
                object missing = Activator.CreateInstance(documentType, new object[] { 99999L, 21L, "قبض عملاء", new DateTime(2026, 6, 3) });
                Check(!(bool)navigate.Invoke(shell, new[] { missing }), "statement host: missing receipt remains a real navigation failure");
                Check(((System.Collections.ICollection)tabType.GetProperty("Tabs").GetValue(tabs, null)).Count == 2, "statement host: receipt requests reuse the existing tab");
            }
        }
        finally
        {
            firstAccount.SetValue(settings, originalAccount, null);
            displayHook.SetValue(null, originalHook);
        }
    }

    private static void AllDateEditors(Assembly data, string output)
    {
        int screens = 0, editors = 0;
        var types = product.GetTypes().Concat(data.GetTypes()).Where(type => !type.IsAbstract && typeof(Form).IsAssignableFrom(type) &&
            (type.Namespace == "Station_System.PL" || type.Namespace == "dataAcess.forms") &&
            type.GetMethod("InitializeComponent", flags) != null && type.GetFields(flags).Any(field => field.FieldType == typeof(DateTimePicker))).ToArray();
        object preferences = Call("DisplayPreferences", "CreateDefaults");
        foreach (Type type in types)
        {
            Form form = Construct(type.Namespace == "dataAcess.forms" ? type.FullName : type.Name);
            try
            {
                foreach (var date in All(form).OfType<DateTimePicker>())
                {
                    var events = (System.ComponentModel.EventHandlerList)typeof(System.ComponentModel.Component).GetProperty("Events", flags).GetValue(date, null);
                    foreach (var handler in typeof(DateTimePicker).GetFields(flags).Where(field => !field.IsStatic && typeof(Delegate).IsAssignableFrom(field.FieldType)))
                        handler.SetValue(date, null);
                    foreach (var eventKey in typeof(DateTimePicker).GetFields(flags).Where(field => field.IsStatic && field.FieldType == typeof(object) && field.Name.IndexOf("value", StringComparison.OrdinalIgnoreCase) >= 0))
                    {
                        object key = eventKey.GetValue(null);
                        if (key != null && events[key] != null) events.RemoveHandler(key, events[key]);
                    }
                    date.Value = date.Value.Date >= date.MinDate ? date.Value.Date : date.MinDate.AddDays(1).Date;
                    DateTime value = date.Value;
                    int changes = 0; date.ValueChanged += delegate { changes++; };
                    date.Format = DateTimePickerFormat.Custom;
                    date.CustomFormat = "yyyy/MM/dd";
                    Call("RecordNativeStyle", "Apply", date, preferences, form, false, false);
                    Check(date.CustomFormat == "dd/MM/yyyy" && date.Format == DateTimePickerFormat.Custom, type.Name + "/" + date.Name + ": date-only format normalized");
                    Check(date.RightToLeft == RightToLeft.No && !date.RightToLeftLayout, type.Name + "/" + date.Name + ": date segments keep LTR order");
                    date.CustomFormat = "MM-yyyy";
                    using (var image = new Bitmap(Math.Max(1, date.Width), Math.Max(1, date.Height))) date.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                    Check(date.CustomFormat == "dd/MM/yyyy", type.Name + "/" + date.Name + ": later screen formatting cannot reverse visible date");
                    Check(date.Value == value && changes == 0, type.Name + "/" + date.Name + ": formatting preserves value and business events");
                    editors++;
                }
                screens++;
            }
            finally
            {
                var dispose = new DynamicMethod("DisposeDesignerForm", typeof(void), new[] { typeof(Form) }, typeof(MenuLayoutRegression), true);
                var code = dispose.GetILGenerator();
                code.Emit(OpCodes.Ldarg_0); code.Emit(OpCodes.Ldc_I4_1);
                code.Emit(OpCodes.Call, typeof(Form).GetMethod("Dispose", flags, null, new[] { typeof(bool) }, null));
                code.Emit(OpCodes.Ret);
                ((Action<Form>)dispose.CreateDelegate(typeof(Action<Form>)))(form);
            }
        }
        Check(screens > 40 && editors > 80, "date coverage: all discovered date editor screens inspected");
        Console.WriteLine("Date editor coverage: screens=" + screens + " editors=" + editors);
        WpfDateEditor(data);
        File.WriteAllText(Path.Combine(output, "statement-date-coverage.txt"), "Screens=" + screens + " Editors=" + editors + " DatabaseAccess=false");
    }

    private static void WpfDateEditor(Assembly data)
    {
        var view = (WpfControls.UserControl)Activator.CreateInstance(data.GetType("dataAcess.forms.ReceiptView", true));
        var window = new Wpf.Window { Width = 1100, Height = 650, Left = -30000, Top = -30000, ShowInTaskbar = false, Content = view };
        try
        {
            window.Show(); window.UpdateLayout();
            var date = (WpfControls.Control)view.FindName("EntryDate");
            date.GetType().GetProperty("Value").SetValue(date, new DateTime(2026, 6, 3), null);
            date.ApplyTemplate();
            var editor = (WpfControls.TextBox)date.Template.FindName("PART_TextBox", date);
            if (editor == null) editor = (WpfControls.TextBox)date.GetType().GetField("editor", flags).GetValue(date);
            Check(editor.Text == "03/06/2026", "WPF date: default day/month/year format");
            editor.Focus(); window.UpdateLayout();
            Check(editor.Text == "03/06/2026", "WPF date: focus retains day/month/year format");
            editor.Text = "04/07/2026";
            Check((bool)date.GetType().GetMethod("TryCommit").Invoke(date, null), "WPF date: day/month/year edit accepted");
            Check((DateTime)date.GetType().GetProperty("Value").GetValue(date, null) == new DateTime(2026, 7, 4), "WPF date: edited date interpreted correctly");
            Check(editor.Text == "04/07/2026", "WPF date: commit retains the same visible format");
        }
        finally { window.Close(); }
    }
}
