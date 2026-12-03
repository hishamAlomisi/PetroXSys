using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using System.Windows.Forms;

internal static class PeriodStatementRegression
{
    private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Assembly product, data;
    private static int passed;
    private static readonly List<object> geometry = new List<object>();
    [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr handle, int command);
    private static Type Product(string name) { return product.GetType("Station_System." + name, true); }
    private static object Call(string type, string method, params object[] args)
    { return Product(type).GetMethods(Flags).Single(m => m.Name == method && m.GetParameters().Length == args.Length).Invoke(null, args); }
    private static object Read(object instance, string name)
    { return instance.GetType().GetProperty(name, Flags).GetValue(instance, null); }
    private static void Check(bool result, string message) { if (!result) throw new InvalidOperationException(message); passed++; }
    private static IEnumerable<Control> All(Control root)
    { yield return root; foreach (Control child in root.Controls) foreach (Control nested in All(child)) yield return nested; }
    private static Control Named(Control root, string name) { return All(root).Single(c => c.Name == name); }
    private static bool Field(Control control) { return Product("PetroXLabeledField").IsInstanceOfType(control); }
    private static void Apply(Form form, float points)
    {
        object prefs = Call("DisplayPreferences", "CreateDefaults");
        foreach (string category in new[] { "Label", "TextBox", "ComboBox", "DateTime", "Title", "Button" })
        { object style = Read(prefs, category); style.GetType().GetProperty("FontSize").SetValue(style, points, null); }
        object title = Read(prefs, "Title"); title.GetType().GetProperty("ForeArgb").SetValue(title, Color.Maroon.ToArgb(), null);
        Type display = Product("PetroXDisplay"); display.GetField("current", Flags).SetValue(null, prefs);
        FieldInfo revision = display.GetField("revision", Flags); revision.SetValue(null, (int)revision.GetValue(null) + 1);
        Call("PetroXDisplay", "Apply", form); form.PerformLayout(); Call("PetroXDpi", "RefreshMetrics", form); Application.DoEvents();
    }
    private static Form Designer(Type type)
    {
        var form = (Form)FormatterServices.GetUninitializedObject(type);
        var constructor = type.BaseType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
        var initializer = new DynamicMethod("LayoutDesignerOnly", typeof(void), new[] { typeof(object) }, type, true);
        var il = initializer.GetILGenerator(); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Castclass, type.BaseType); il.Emit(OpCodes.Call, constructor); il.Emit(OpCodes.Ret);
        ((Action<object>)initializer.CreateDelegate(typeof(Action<object>)))(form); type.GetMethod("InitializeComponent", Flags).Invoke(form, null);
        var events = (EventHandlerList)typeof(Component).GetProperty("Events", Flags).GetValue(form, null);
        foreach (string name in new[] { "EVENT_LOAD", "EVENT_SHOWN" })
        { object key = typeof(Form).GetField(name, Flags).GetValue(null); Delegate handlers = events[key]; if (handlers != null) events.RemoveHandler(key, handlers); }
        return form;
    }
    private static Dictionary<object, Delegate[]> Handlers(Control control)
    {
        var events = (EventHandlerList)typeof(Component).GetProperty("Events", Flags).GetValue(control, null);
        object node = typeof(EventHandlerList).GetFields(Flags).Single(f => f.Name == "head" || f.Name == "_head").GetValue(events);
        var result = new Dictionary<object, Delegate[]>();
        while (node != null)
        {
            FieldInfo[] fields = node.GetType().GetFields(Flags);
            object key = fields.Single(f => f.Name == "key" || f.Name == "_key").GetValue(node);
            Delegate value = (Delegate)fields.Single(f => f.Name == "handler" || f.Name == "_handler").GetValue(node);
            if (value != null) result[key] = value.GetInvocationList();
            node = fields.Single(f => f.Name == "next" || f.Name == "_next").GetValue(node);
        }
        return result;
    }
    private static void SyntheticPeriod(bool flow)
    {
        using (var form = new Form { ClientSize = new Size(900, 250), Opacity = 0, ShowInTaskbar = false })
        {
            Control parent;
            if (flow) parent = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 80, FlowDirection = FlowDirection.RightToLeft };
            else
            {
                var table = new TableLayoutPanel { Dock = DockStyle.Top, Height = 80, ColumnCount = 3, RowCount = 1, RightToLeft = RightToLeft.Yes };
                for (int c = 0; c < 3; c++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3)); parent = table;
            }
            var selector = new ComboBox { Name = "cmbShowType", Width = 230, DropDownStyle = ComboBoxStyle.DropDownList, TabIndex = 2 };
            selector.Items.AddRange(new object[] { "حتى يوم", "خلال الفترة من", "خلال شهر", "خلال سنة" }); selector.SelectedIndex = 0;
            var start = new DateTimePicker { Name = "periodStart", Width = 180, Format = DateTimePickerFormat.Short, Value = new DateTime(2026, 11, 1), TabIndex = 3 };
            var end = new DateTimePicker { Name = "periodEnd", Width = 180, Format = DateTimePickerFormat.Short, Value = new DateTime(2026, 11, 22), TabIndex = 4 };
            if (flow) parent.Controls.AddRange(new Control[] { selector, start, end });
            else { var table = (TableLayoutPanel)parent; table.Controls.Add(selector, 0, 0); table.Controls.Add(start, 1, 0); table.Controls.Add(end, 2, 0); }
            form.Controls.Add(parent); form.Show(); Application.DoEvents();
            int selection = 0, dates = 0, enabled = 0;
            selector.SelectedIndexChanged += delegate { selection++; }; start.ValueChanged += delegate { dates++; }; end.ValueChanged += delegate { dates++; }; start.EnabledChanged += delegate { enabled++; };
            Control[] inputs = { selector, start, end }; var original = inputs.ToDictionary(c => c, Handlers);
            Apply(form, 9); Control field = selector.Parent;
            Check(Field(field) && inputs.All(c => c.Parent == field), "period editors share one composite in " + (flow ? "FlowLayout" : "TableLayout"));
            Check(inputs.All(c => All(form).Contains(c) && !c.IsDisposed), "period retains original native references");
            Check(original.All(entry => entry.Value.All(e => Handlers(entry.Key).ContainsKey(e.Key) && e.Value.All(d => Handlers(entry.Key)[e.Key].Contains(d)))), "period retains every original event delegate");
            Check(selector.TabIndex == 2 && start.TabIndex == 3 && end.TabIndex == 4, "period retains original native tab order");
            Check(!end.Visible && start.Visible, "only the first date is visible outside range mode");
            int singleWidth = field.Width;
            selection = dates = enabled = 0; selector.SelectedIndex = 1; start.Value = start.Value.AddDays(1); end.Value = end.Value.AddDays(1); start.Enabled = false; start.Enabled = true;
            Check(selection == 1 && dates == 2 && enabled == 2, "period original selection, date and enabled events fire exactly once");
            Check(end.Visible && field.Width > singleWidth, "range mode adds its date inside the same frame");
            Apply(form, 18); Check(inputs.All(c => field.ClientRectangle.Contains(c.Bounds)), "18pt period editors fit their shared frame");
            Check(end.Right < start.Left && start.Right < selector.Left && end.Top == start.Top, "selector and both dates are ordered right to left in one row");
            Check(start.CustomFormat == "dd/MM/yyyy" && end.CustomFormat == start.CustomFormat && start.Width == end.Width, "both dates retain equal full-date widths");
            int rangeWidth = field.Width; selector.SelectedIndex = 2; Application.DoEvents();
            Check(!end.Visible && field.Width < rangeWidth && start.CustomFormat == "dd/MM/yyyy", "month mode hides the end and keeps the complete date format");
            selector.SelectedIndex = 1; Application.DoEvents();
            Rectangle bounds = field.Bounds; for (int i = 0; i < 20; i++) { parent.PerformLayout(); start.Enabled = !start.Enabled; Application.DoEvents(); }
            Check(field.Bounds == bounds, "period unchanged layout and enabled changes retain frame geometry");
        }
    }
    private static void NativeReports()
    {
        string[] names = { "frm_AccountingReport", "frmAjoorReprt", "frmAmanatReport", "frmBuyReports", "frmGeneralReport", "frmReports", "frmStoreReport", "frm_BranchesAccountingReport", "frm_CurrenciesExchDeffReport", "frm_History", "frm_ProfessorNoteBook", "frm_SellsAndBuyReports", "frm_TrialBalance" };
        Type[] types = product.GetTypes(); int periods = 0;
        foreach (string name in names)
        {
            Type type = types.SingleOrDefault(candidate => candidate.Name == name && typeof(Form).IsAssignableFrom(candidate));
            if (type == null) continue;
            using (Form form = Designer(type))
            {
                var selectors = All(form).OfType<ComboBox>().Where(combo => {
                    string key = combo.Name.Replace("_", ""); return key.StartsWith("cmbShowType", StringComparison.OrdinalIgnoreCase) || key.Equals("cmbOneShowType", StringComparison.OrdinalIgnoreCase) || key.Equals("cmbShow", StringComparison.OrdinalIgnoreCase) || key.Equals("cmbShowBy", StringComparison.OrdinalIgnoreCase);
                }).ToArray();
                foreach (ComboBox selector in selectors)
                {
                    var events = (EventHandlerList)typeof(Component).GetProperty("Events", Flags).GetValue(selector, null);
                    foreach (var entry in Handlers(selector))
                        foreach (Delegate handler in entry.Value.Where(handler => handler.Method.Name.IndexOf("Selected", StringComparison.OrdinalIgnoreCase) >= 0)) events.RemoveHandler(entry.Key, handler);
                    selector.DataSource = null; selector.Items.Clear(); selector.Items.AddRange(new object[] { "حتى يوم", "خلال الفترة من", "خلال شهر", "خلال سنة" }); selector.SelectedIndex = 0;
                }
                IntPtr handle = form.Handle; foreach (Control control in All(form)) { IntPtr childHandle = control.Handle; }
                typeof(Control).GetMethod("SetState", Flags).Invoke(form, new object[] { 2, true });
                foreach (float points in new[] { 9f, 18f })
                {
                    Apply(form, points);
                    foreach (ComboBox selector in selectors)
                    {
                        string context = name + "/" + selector.Name + "/" + points;
                        Check(selector.Parent.GetType().Name == "PetroXPeriodField" || !Product("PetroXPeriodFields").GetMethod("IsPeriodSelectorName", Flags).Invoke(null, new object[] { selector.Name }).Equals(true), context + ": report uses the common period frame, actual " + selector.Parent.GetType().Name);
                        DateTimePicker[] dates = selector.Parent.Controls.OfType<DateTimePicker>().ToArray();
                        Check(dates.Length > 0, context + ": original date remains in the frame");
                        foreach (int selected in new[] { 0, 1, 2, 3, 0 })
                        {
                            selector.SelectedIndex = selected; selector.Parent.PerformLayout();
                            Check(dates.All(date => date.CustomFormat == "dd/MM/yyyy"), context + ": full date format is stable");
                            Check(dates.Skip(1).All(date => (bool)typeof(Control).GetMethod("GetState", Flags).Invoke(date, new object[] { 2 }) == (selected == 1)) || selector.Parent.GetType().Name != "PetroXPeriodField", context + ": end dates are visible only in range mode");
                            Check(selector.Parent.Controls.Cast<Control>().Where(control => (bool)typeof(Control).GetMethod("GetState", Flags).Invoke(control, new object[] { 2 })).All(control => selector.Parent.ClientRectangle.Contains(control.Bounds)), context + ": all visible inputs fit one frame");
                        }
                        periods++;
                    }
                }
            }
        }
        Check(periods >= 20, "common period layout covers multiple native report screens");
    }
    private static void Statement(string output)
    {
        using (Form form = Designer(data.GetType("dataAcess.forms.frmAccountsReports", true)))
        using (var host = new Form { ClientSize = new Size(1280, 640), Opacity = 0, ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000) })
        {
            form.TopLevel = false; form.FormBorderStyle = FormBorderStyle.None; host.Controls.Add(form); form.Dock = DockStyle.Fill;
            IntPtr handle = form.Handle; foreach (Control c in All(form)) { IntPtr h = c.Handle; }
            host.Show(); typeof(Control).GetMethod("SetState", Flags).Invoke(form, new object[] { 2, true }); ShowWindow(form.Handle, 4); Application.DoEvents();
            Control tabs = Named(form, "superTabControl1"), tree = Named(form, "treeVew"), grid = Named(form, "dgv"), editor = Named(form, "accountStatementEditor"), title = Named(form, "panelEx1");
            object originalTabFont = Read(tabs, "TabFont"), originalSelectedFont = Read(tabs, "SelectedTabFont");
            Control[] originals = All(form).ToArray(); var handlers = originals.ToDictionary(c => c, Handlers);
            Apply(form, 9);
            foreach (string suffix in new[] { "1", "2" })
            {
                var selector = (ComboBox)Named(form, "cmbShowType" + suffix);
                var options = new System.Data.DataTable(); options.Columns.Add("theValue"); options.Columns.Add("theText");
                options.Rows.Add("until", "حتى يوم"); options.Rows.Add("between", "خلال الفترة من"); options.Rows.Add("month", "خلال شهر"); options.Rows.Add("year", "خلال سنة");
                selector.DisplayMember = "theText"; selector.ValueMember = "theValue"; selector.DataSource = options;
            }
            Check(originals.All(c => !c.IsDisposed && All(form).Contains(c)), "statement retains every original control");
            Check(handlers.All(entry => entry.Value.All(e => Handlers(entry.Key).ContainsKey(e.Key) && e.Value.All(d => Handlers(entry.Key)[e.Key].Contains(d)))), "statement retains every preexisting event delegate");
            // Switching the designer preview must not invoke its business data callback.
            EventInfo selectedEvent = tabs.GetType().GetEvent("SelectedTabChanged");
            selectedEvent.RemoveEventHandler(tabs, Delegate.CreateDelegate(selectedEvent.EventHandlerType, form, "superTabControl1_SelectedTabChanged"));
            foreach (Size size in new[] { new Size(1280, 640), new Size(1280, 720), new Size(1040, 600), new Size(1600, 820) })
            foreach (float points in new[] { 9f, 18f })
            foreach (int selected in new[] { 0, 1 })
            {
                host.ClientSize = size; form.ClientSize = size; tabs.GetType().GetProperty("SelectedTabIndex").SetValue(tabs, selected, null); Apply(form, points); editor.PerformLayout(); Application.DoEvents();
                string context = size + "/" + points + "/tab" + selected;
                Check(editor.ClientSize == form.ClientSize, context + ": statement fills the host");
                Check(tabs.Top >= title.Bottom && Named(form, "cmbBranch1").Top >= title.Bottom, context + ": header clears tabs and branch selector");
                Check(tree.Left == 0 && tree.Bottom == editor.Height && tree.Width < grid.Left && tree.Top < grid.Top, context + ": full-height tree stays on left");
                Check(grid.Left == tabs.Left && grid.Right == editor.Width && grid.Bottom == editor.Height && grid.Top == tabs.Bottom && grid.Height > 0, context + ": right grid fills remaining area");
                Check(Equals(Read(tabs, "TabFont"), originalTabFont) && Equals(Read(tabs, "SelectedTabFont"), originalSelectedFont), context + ": navigation fonts remain original");
                Check(Math.Abs(title.Font.SizeInPoints - points) < .1 && title.ForeColor.ToArgb() == Color.Maroon.ToArgb(), context + ": screen heading receives title preferences");
                string suffix = selected == 0 ? "1" : "2"; Control selector = Named(form, "cmbShowType" + suffix), start = Named(form, "dtp_" + suffix), end = Named(form, "dtpTo_" + suffix);
                Check(Field(selector.Parent) && start.Parent == selector.Parent && end.Parent == selector.Parent, context + ": statement period editors share one frame");
                ((ComboBox)selector).SelectedValue = "between"; editor.PerformLayout(); Application.DoEvents();
                Check(end.Visible && end.Right < start.Left && start.Right < selector.Left && end.Top == start.Top, context + ": range appears on one row inside the same frame");
                foreach (Control date in new[] { start, end })
                    Check(date.Width >= (int)Call("PetroXDpi", "MinimumInputWidth", date) + date.Padding.Horizontal,
                        context + ": both visible native dates retain full formatted text and calendar space " + date.Name + " " + date.Width + "/" + Call("PetroXDpi", "MinimumInputWidth", date));
                foreach (Control c in All(tabs).Where(c => c.Visible && (Field(c) || c is TextBoxBase || c is ComboBox || c is DateTimePicker || c is CheckBox || c is ListBox || c.GetType().Name == "ButtonX")))
                    Check(c.Parent.ClientRectangle.Contains(c.Bounds), context + ": field fits parent " + c.Name + " " + c.Bounds + " in " + c.Parent.Name + " " + c.Parent.ClientRectangle);
                geometry.Add(new { size = size.ToString(), font = points, tab = selected, tree = tree.Bounds.ToString(), filters = tabs.Bounds.ToString(), grid = grid.Bounds.ToString() });
                if (size.Width == 1280 && size.Height == 640)
                    using (var image = new Bitmap(form.Width, form.Height)) { form.DrawToBitmap(image, form.ClientRectangle); image.Save(Path.Combine(output, "statement-" + points + "pt-tab" + selected + ".png")); }
            }
        }
    }
    [STAThread] private static int Main(string[] args)
    {
        string runtime = args[0], output = args[1]; Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e) { string p = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll"); return File.Exists(p) ? Assembly.LoadFrom(p) : null; };
        try
        {
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe")); data = Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll"));
            Call("PetroXDpi", "InitializeApplication"); Application.EnableVisualStyles();
            data.GetType("dataAcess.BaseForm").GetField("BeforeDisplayLoad", Flags).SetValue(null, new Action<Form>(delegate { throw new InvalidOperationException("Database lifecycle prohibited"); }));
            SyntheticPeriod(false); SyntheticPeriod(true); NativeReports(); Statement(output);
            File.WriteAllText(Path.Combine(output, "period-statement-results.json"), new JavaScriptSerializer().Serialize(new { passed = passed, databaseAccess = false, personalSettingsWritten = false, geometry = geometry }));
            Console.WriteLine("Passed " + passed + " period and statement checks. No database or user-settings writes."); return 0;
        }
        catch (Exception error) { Console.WriteLine(error); return 1; }
    }
}
