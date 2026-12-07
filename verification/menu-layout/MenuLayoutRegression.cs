using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Windows.Forms;

internal static partial class MenuLayoutRegression
{
    private static Assembly product;
    private static int passed;
    private static readonly List<string> failures = new List<string>();
    private static readonly BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Type TypeOf(string name) { return product.GetType("Station_System." + name, true); }
    private static object Call(string type, string method, params object[] args)
    { return TypeOf(type).GetMethods(flags).Single(item => item.Name == method && item.GetParameters().Length == args.Length).Invoke(null, args); }
    private static IEnumerable<Control> All(Control root)
    { foreach (Control child in root.Controls) { yield return child; foreach (Control nested in All(child)) yield return nested; } }
    private static Control Named(Control root, string name) { return All(root).Single(item => item.Name == name); }
    private static void Check(bool value, string message)
    { if (value) passed++; else { failures.Add(message); Console.Error.WriteLine(message); } }
    private static Form Construct(string name)
    {
        Type type = name.StartsWith("Station_System.") ? product.GetType(name,true) : name.StartsWith("dataAcess.")
            ? Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(product.Location), "dataAcess.dll")).GetType(name, true) : TypeOf("PL." + name);
        if (name == "dataAcess.forms.frmAccountsReports" && type.GetInterface("IRecordPageHost") != null)
            return (Form)Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.NonPublic,
                null, new object[] { false }, null);
        MethodInfo initialize = type.GetMethod("InitializeComponent", flags);
        if (initialize == null) return (Form)Activator.CreateInstance(type);
        var form = (Form)FormatterServices.GetUninitializedObject(type);
        var constructor = type.BaseType.GetConstructor(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null);
        var method = new DynamicMethod("DesignerOnly", typeof(void), new[] { typeof(object) }, type, true);
        var il = method.GetILGenerator(); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Castclass, type.BaseType);
        il.Emit(OpCodes.Call, constructor); il.Emit(OpCodes.Ret);
        ((Action<object>)method.CreateDelegate(typeof(Action<object>)))(form);
        initialize.Invoke(form, null); return form;
    }
    private static void RemoveBusinessEvents(Form form)
    {
        int found = 0, removed = 0;
        var handlers = (EventHandlerList)typeof(Component).GetProperty("Events", flags).GetValue(form, null);
        foreach (string name in new[] { "EVENT_LOAD", "EVENT_SHOWN", "EVENT_ACTIVATED", "EVENT_CLOSING", "EVENT_CLOSED", "EVENT_FORMCLOSING", "EVENT_FORMCLOSED",
            "s_loadEvent", "s_shownEvent", "s_activatedEvent", "s_closingEvent", "s_closedEvent", "s_formClosingEvent", "s_formClosedEvent" })
        {
            FieldInfo field = typeof(Form).GetField(name, flags); if (field == null) continue;
            found++;
            object key = field.GetValue(null); Delegate handler = handlers[key];
            if (handler != null) { handlers.RemoveHandler(key, handler); removed++; }
        }
        if (found == 0) throw new InvalidOperationException("Cannot identify this runtime's Form lifecycle event keys.");
        Console.WriteLine("Removed lifecycle callbacks " + form.Name + " keys=" + found + " handlers=" + removed);
        foreach (Control tabs in All(form).Where(item => item.Name == "superTabControl1"))
        {
            MethodInfo method = form.GetType().GetMethod("superTabControl1_SelectedTabChanged", flags);
            EventInfo changed = tabs.GetType().GetEvent("SelectedTabChanged");
            if (method != null && changed != null)
                changed.RemoveEventHandler(tabs, Delegate.CreateDelegate(changed.EventHandlerType, form, method));
        }
        // Designer-only construction intentionally omits business data tables.
        // Focus handlers can query them even though no Load event is dispatched.
        foreach (Control control in All(form))
        {
            var events = (EventHandlerList)typeof(Component).GetProperty("Events", flags).GetValue(control, null);
            foreach (string name in new[] { "EventEnter", "EventLeave", "EventGotFocus", "EventLostFocus", "s_enterEvent", "s_leaveEvent", "s_gotFocusEvent", "s_lostFocusEvent" })
            {
                FieldInfo field = typeof(Control).GetField(name, flags); if (field == null) continue;
                object key = field.GetValue(null); Delegate handler = events[key];
                if (handler != null) events.RemoveHandler(key, handler);
            }
        }
    }
    private static void Apply(Form form, float points, int designPercent = 100)
    {
        object prefs = Call("DisplayPreferences", "CreateDefaults");
        prefs.GetType().GetProperty("ScreenDesignPercent").SetValue(prefs, designPercent, null);
        foreach (string category in new[] { "Label", "TextBox", "ComboBox", "DateTime", "Title", "Button" })
        {
            object style = prefs.GetType().GetProperty(category).GetValue(prefs, null);
            style.GetType().GetProperty("FontSize").SetValue(style, points, null);
        }
        Type display = TypeOf("PetroXDisplay"); display.GetField("current", flags).SetValue(null, prefs);
        FieldInfo revision = display.GetField("revision", flags); revision.SetValue(null, (int)revision.GetValue(null) + 1);
        Call("PetroXDisplay", "Apply", form);
        form.PerformLayout(); Application.DoEvents();
        Call("PetroXDpi", "RefreshMetrics", form); form.PerformLayout(); Application.DoEvents();
        Type helper = product.GetType("Station_System.PL.PetroXMenuLayout");
        if (helper != null) helper.GetMethods(flags).Single(method => method.Name == "Refresh" && method.IsStatic && method.GetParameters().Length == 1).Invoke(null, new object[] { form });
        Application.DoEvents();
    }
    private static Rectangle VisibleClip(Control control, Form form)
    {
        Rectangle visible = control.RectangleToScreen(control.ClientRectangle);
        for (Control ancestor = control.Parent; ancestor != null; ancestor = ancestor.Parent)
        {
            visible.Intersect(ancestor.RectangleToScreen(ancestor.ClientRectangle));
            if (ancestor == form) break;
        }
        return visible;
    }
    private static void Geometry(Form form, string context, bool naturalFields)
    {
        foreach (Control child in All(form).Where(item => item.Visible && !(item is Form))) { IntPtr childHandle = child.Handle; }
        Application.DoEvents();
        Check(!form.HorizontalScroll.Visible && !form.VerticalScroll.Visible, context + ": page has no outer scrollbars");
        Check(!form.AutoScroll, context + ": embedded menu page does not use outer auto-scroll");
        if (form.Name == "frmAccountsReports")
        {
            Control title = Named(form, "panelEx1");
            int requiredHeight = Math.Max(title.MinimumSize.Height, title.Controls.Cast<Control>()
                .Where(child => child.Visible).Select(child => child.MinimumSize.Height).DefaultIfEmpty(0).Max());
            int titleBudget = Math.Max(requiredHeight, title.Font.Height + 16);
            Check(title.Height >= requiredHeight && title.Height <= titleBudget, context + ": title fits its contents and requested minimum height");
            var titleBounds = title.RectangleToScreen(title.ClientRectangle);
            Control tabs = Named(form, "superTabControl1");
            Check(tabs.RectangleToScreen(tabs.ClientRectangle).Top >= titleBounds.Bottom, context + ": tabs start below the complete title bar");
        }
        if (form.Name == "frm_getContent")
        {
            Control header = Named(form, "menuPageHeader"), title = Named(form, "panelEx3");
            int actions = All(header).OfType<FlowLayoutPanel>().Select(flow => flow.Height).DefaultIfEmpty(0).Max();
            int budget = title.Height + actions + header.Padding.Vertical + 16;
            Check(header.Height <= budget, context + ": permissions header follows visible title/actions without empty rows ("
                + header.Height + " <= " + budget + ")");
        }
        Rectangle screen = form.RectangleToScreen(form.ClientRectangle);
        foreach (Control button in All(form).Where(item => item.Visible && (item is ButtonBase || item.GetType().Name == "PetroXButton" || item.GetType().Name == "ButtonX")))
        {
            Rectangle full = button.RectangleToScreen(button.ClientRectangle), clip = VisibleClip(button, form);
            Check(full.Width > 0 && full.Height > 0 && clip.Contains(full), context + ": complete action is visible " + button.Name + " " + button.Text + " full=" + full + " clip=" + clip);
        }
        DataGridView[] grids = All(form).OfType<DataGridView>().Where(item => item.Visible).ToArray();
        int bodyBottom = grids.Select(item => item.RectangleToScreen(item.ClientRectangle).Bottom).DefaultIfEmpty(screen.Bottom).Max();
        DataGridView[] bodies = grids.Where(item => Math.Abs(item.RectangleToScreen(item.ClientRectangle).Bottom - bodyBottom) <= 4).ToArray();
        foreach (DataGridView grid in grids)
        {
            Rectangle bounds = grid.RectangleToScreen(grid.ClientRectangle);
            Check(screen.Contains(bounds), context + ": data grid remains inside the page " + grid.Name);
            // Summary grids in the editor keep their own compact area. Peer
            // master/detail grids together own the remaining lower region.
            if (!bodies.Contains(grid)) continue;
            Check(bounds.Height >= 60, context + ": remaining grid area stays usable " + grid.Name + " height=" + bounds.Height);
        }
        if (bodies.Length > 0)
        {
            Rectangle region = bodies.Select(item => item.RectangleToScreen(item.ClientRectangle)).Aggregate(Rectangle.Union);
            int bodyLeft = screen.Left;
            if (form.Name == "frmAccountsReports")
            {
                Control tabs = Named(form, "superTabControl1"), tree = Named(form, "treeVew");
                bodyLeft = tabs.RectangleToScreen(tabs.ClientRectangle).Left;
                Rectangle treeBounds = tree.RectangleToScreen(tree.ClientRectangle);
                Check(Math.Abs(treeBounds.Left - screen.Left) <= 2 && Math.Abs(treeBounds.Bottom - screen.Bottom) <= 2 && treeBounds.Right < bodyLeft,
                    context + ": full-height account tree fills the left region");
            }
            Check(Math.Abs(region.Left - bodyLeft) <= 4 && Math.Abs(region.Right - screen.Right) <= 4,
                context + ": lower grid region fills its data area " + string.Join("/", bodies.Select(item => item.Name)) + " " + region + " page=" + screen);
            Check(Math.Abs(region.Bottom - screen.Bottom) <= 4,
                context + ": lower grid region fills remaining lower area bottom=" + region.Bottom + " page=" + screen.Bottom);
        }
        if (!naturalFields) return;
        foreach (Control field in All(form).Where(item => item.Visible && (item is ComboBox || item is DateTimePicker || item is NumericUpDown || item is TextBoxBase && !((TextBoxBase)item).Multiline)))
        {
            if (field.Parent is NumericUpDown || field is IDataGridViewEditingControl) continue;
            int budget = field.Font.Height + field.Padding.Vertical + 16;
            Check(field.Height <= budget, context + ": native single-line input is natural height " + field.Name + " " + field.Height + " <= " + budget);
            Rectangle full = field.RectangleToScreen(field.ClientRectangle), clip = VisibleClip(field, form);
            Check(field.Width > 12 && clip.Contains(full), context + ": single-line input stays reachable " + field.Name + " full=" + full + " clip=" + clip
                + " native=" + field.Bounds + " parent=" + field.Parent.GetType().Name + ":" + field.Parent.Name + " " + field.Parent.ClientRectangle);
        }
    }
    private static void Capture(Form form, string output, string filename)
    {
        using (var bitmap = new Bitmap(form.ClientSize.Width, form.ClientSize.Height))
        { form.DrawToBitmap(bitmap, form.ClientRectangle); bitmap.Save(Path.Combine(output, filename + ".png")); }
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr window, int command);
    private static void ShowGeometryOnly(Form form, Form host)
    {
        // Some menu forms load records in an OnLoad override, rather than an
        // event handler. Create the native child without invoking Form.Show.
        host.Show(); IntPtr handle = form.Handle;
        typeof(Control).GetMethod("SetState", flags).Invoke(form, new object[] { 2, true });
        ShowWindow(handle, 4);
        foreach (Control child in All(form).Where(item => item.Visible && !(item is Form))) { IntPtr childHandle = child.Handle; }
        Application.DoEvents();
    }
    private static void Run(string name, Size viewport, float[] points, string output, bool modern)
    {
        Console.WriteLine("Run " + name + " " + viewport);
        using (Form form = Construct(name))
        using (var host = new Form { ClientSize = viewport, ShowInTaskbar = false, Opacity = 0, StartPosition = FormStartPosition.Manual,
            Location = new Point(-30000, -30000), AutoScaleMode = AutoScaleMode.None })
        {
            Console.WriteLine("Constructed " + name);
            RemoveBusinessEvents(form);
            form.TopLevel = false; form.FormBorderStyle = FormBorderStyle.None; form.WindowState = FormWindowState.Normal;
            form.MinimumSize = Size.Empty; form.Dock = DockStyle.Fill; host.Controls.Add(form);
            Control[] original = All(form).ToArray(); ShowGeometryOnly(form, host);
            Console.WriteLine("Shown " + name);
            // A legacy designer's pre-handle Maximized flag can survive the
            // initial child-window creation. Match the shell's explicit reset.
            form.WindowState = FormWindowState.Normal; form.Bounds = new Rectangle(Point.Empty, viewport);
            host.ClientSize = viewport; host.PerformLayout(); Application.DoEvents();
            if (RunWpfAccountStatement(form, viewport, points, output)) return;
            foreach (float size in points)
            {
                Console.WriteLine("Apply " + name + " " + viewport + "/" + size);
                Apply(form, size); string context = name + " " + viewport.Width + "x" + viewport.Height + "/" + size;
                Check(form.ClientSize == viewport, context + ": page fills its host viewport");
                if (name == "frm_AccountingReport" || name == "dataAcess.forms.frmAccountsReports")
                {
                    Control tabs = Named(form, "superTabControl1");
                    PropertyInfo selected = tabs.GetType().GetProperty("SelectedTabIndex");
                    for (int index = 0; index < 2; index++)
                    {
                        selected.SetValue(tabs, index, null); Apply(form, size);
                        Geometry(form, context + " tab=" + index, true);
                        if (size == 9 && viewport.Width == 1280) Capture(form, output, name.Replace('.', '-') + "-tab-" + index);
                    }
                    // Revealing an end-date must grow the header rather than hide an action row.
                    Control date = Named(form, name == "frm_AccountingReport" ? "dtp_OneSelected2" : "dtpTo_2"); date.Visible = true; Apply(form, size);
                    Geometry(form, context + " end-date", true); date.Visible = false;
                }
                else Geometry(form, context, modern);
                if (name == "frm_accounts")
                {
                    var fields = Named(form,"accountFields"); var actions = Named(form,"accountActions");
                    var tree = Named(form,"treeView1").Parent;
                    var f = fields.RectangleToScreen(fields.ClientRectangle);
                    var a = actions.RectangleToScreen(actions.ClientRectangle);
                    var t = tree.RectangleToScreen(tree.ClientRectangle);
                    Check(Math.Abs(f.Top-t.Top)<=2 && Math.Abs(a.Bottom-t.Bottom)<=2,context+": tree spans precisely the fields and actions");
                    var heights = ((TableLayoutPanel)actions).GetRowHeights();
                    Check(heights.Length == 2 && Math.Abs(heights[0]-heights[1])<=2,context+": two equal action rows");
                    var caption = Named(form,"label13"); var input = Named(form,"cmb_g_accounts");
                    Check(caption.Parent==input.Parent && caption.Height==caption.Parent.ClientSize.Height-2,
                        context+": parent-account caption fills its frame");
                }
                if (name == "frm_TankTransfer")
                {
                    var details = Named(form,"lblTargetDetails"); var buttons = Named(form,"btnTransfer");
                    var quantity = Named(form,"numQuantity"); var before = quantity.RectangleToScreen(quantity.ClientRectangle);
                    string old = details.Text;
                    details.Text = string.Join("   •   ", Enumerable.Repeat("المادة بنزين محسن عالي الجودة والمتوفر 123,456.789 لتر", 6));
                    form.PerformLayout(); Application.DoEvents();
                    var box = details.RectangleToScreen(details.ClientRectangle);
                    var action = buttons.RectangleToScreen(buttons.ClientRectangle);
                    Check(details.Height>=details.GetPreferredSize(new Size(details.Width,0)).Height && action.Top>=box.Bottom,
                        context+": complete wrapped tank details fit above actions");
                    Check(before==quantity.RectangleToScreen(quantity.ClientRectangle),context+": growing details preserve quantity geometry");
                    if(size==9 && viewport.Width==1280) Capture(form,output,"tank-long-details");
                    details.Text = old;
                }
                Check(original.All(item => !item.IsDisposed && All(form).Contains(item)), context + ": all original controls remain alive and reachable");
                if (size == 9 && viewport.Width == 1280) Capture(form, output, name);
            }
            host.Hide();
        }
    }
    private static string Json(string text) { return "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n") + "\""; }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        { string path = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll"); return File.Exists(path) ? Assembly.LoadFrom(path) : null; };
        try
        {
            bool receiptZoom = args.Length > 2 && args[2] == "--receipt-zoom";
            bool vouchers = receiptZoom || (args.Length > 2 && args[2] == "--vouchers");
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
            if (vouchers) Call("PetroXDpi", "InitializeApplication");
            if (receiptZoom) Call("PetroXDisplay", "InitializeApplication");
            Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            Assembly data = Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll"));
            if (args.Length > 4 && args[2] == "--statement-layout-read")
                return ReadStatementPreference(data, args[3], bool.Parse(args[4]));
            data.GetType("dataAcess.BaseForm", true).GetField("BeforeDisplayLoad", flags).SetValue(null,
                new Action<Form>(form => { throw new InvalidOperationException("Geometry harness unexpectedly dispatched OnLoad: " + form.Name); }));
            if (args.Length > 2 && args[2] == "--currency-vouchers")
            {
                CurrencyVoucherCases(output);
                CheckTabPresentation();
                return WriteResults(output);
            }
            if (args.Length > 2 && args[2] == "--quick-sales")
            {
                QuickSalesLayoutCases(output);
                return WriteResults(output);
            }
            if (args.Length > 2 && args[2] == "--account-information")
            {
                PersonalInformationCases(output);
                return WriteResults(output);
            }
            if (args.Length > 2 && args[2] == "--station-entries")
            {
                StationEntryCases(output);
                return WriteResults(output);
            }
            if (args.Length > 2 && args[2] == "--purchase-history")
            {
                PurchaseHistoryLayoutCases(output);
                return WriteResults(output);
            }
            if (args.Length > 2 && args[2] == "--single-pump-history")
            {
                SinglePumpHistoryLayoutCases(output);
                return WriteResults(output);
            }
            if (args.Length > 2 && args[2] == "--notes-filters")
            {
                NotesFilterLayoutCases(output);
                return WriteResults(output);
            }
            if (args.Length > 2 && args[2] == "--date-filters")
            {
                DateFilterCases();
                return WriteResults(output);
            }
            if (args.Length > 2 && args[2] == "--statement-documents")
            {
                StatementDocumentCases(data, output);
                return WriteResults(output);
            }
            if (args.Length > 2 && args[2] == "--navigation-orders")
            {
                NavigationOrderCases(data, output);
                return WriteResults(output);
            }
            if (args.Length > 2 && args[2] == "--journals")
            {
                JournalEntryLayouts(output);
                return WriteResults(output);
            }
            AppDomain.CurrentDomain.FirstChanceException += delegate(object sender, System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs e)
            {
                string trace = e.Exception.StackTrace ?? string.Empty;
                if (e.Exception.GetType().Name == "SqlException" || trace.Contains("frm_BasicSystemSettings") || trace.Contains("frm_AccountNotifications"))
                    Console.Error.WriteLine("First chance " + e.Exception.GetType().FullName + " at " + e.Exception.TargetSite);
            };
            if (vouchers)
            {
                VoucherLayouts(data, output, receiptZoom);
                return WriteResults(output);
            }
            TypeOf("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags).SetValue(null, 96);
            if(args.Length>2 && args[2]=="--native-screens")
            {NativeScreenRollbackCases(output);return WriteResults(output);}
            if (args.Length > 2 && args[2] == "--account-statement")
            {
                VerifyStatementPersistence(data, output);
                foreach (Size viewport in new[] { new Size(1280, 720), new Size(900, 680), new Size(1600, 900) })
                    Run("dataAcess.forms.frmAccountsReports", viewport, new[] { 9f, 14f, 7f }, output, false);
                return WriteResults(output);
            }
            if (args.Length < 3 || args[2] != "--statements")
            {
                StationEntryCases(output);
                PurchaseHistoryLayoutCases(output);
                SinglePumpHistoryLayoutCases(output);
                NotesFilterLayoutCases(output);
            }
            string[] modern = { "frm_TankQuantityReport", "frm_TankTransfer", "frm_TankConsumptionStart", "frm_TankConsumptionHistory",
                "frm_BasicSystemSettings", "frm_AccountNotifications", "frm_DashboardItems", "frm_DashboardPermissions" };
            foreach (Size viewport in new[] { new Size(1280, 720), new Size(1600, 900) })
            {
                Run("frm_AccountingReport", viewport, new[] { 9f, 14f, 7f, 9f }, output, false);
                Run("dataAcess.forms.frmAccountsReports", viewport, new[] { 9f, 14f, 7f, 9f }, output, false);
                if (args.Length > 2 && args[2] == "--statements") continue;
                foreach (string name in modern) Run(name, viewport, new[] { 9f, 14f, 7f, 9f }, output, true);
                foreach (string name in new[] { "frm_accounts", "frm_Users", "frm_RecivingFound", "frm_SpeandingFound", "frmBuies", "frmReturnsMaterials", "frmDailySalse3", "frmDailySalse2", "frmPumps", "dataAcess.forms.frmFirstAmounts", "dataAcess.forms.frmSpending", "dataAcess.forms.frmRecivingFound", "frm_BranshesAccounts", "frm_AccountsGroups", "frm_BranchesGroups", "frm_ProtectedAccountException", "frm_PersonalInfo", "frm_getContent", "frm_ProfessorNoteBook", "frm_History" })
                    Run(name, viewport, name == "frm_getContent" || name == "frm_accounts" ? new[] { 9f, 14f, 7f, 9f } : new[] { 9f }, output, name == "frm_getContent");
            }
            return WriteResults(output);
        }
        catch (Exception error) { Console.Error.WriteLine(error); File.WriteAllText(Path.Combine(output, "failure.txt"), error.ToString()); return 1; }
    }

    private static int WriteResults(string output)
    {
        File.WriteAllText(Path.Combine(output, "menu-layout-results.json"), "{\"Passed\":" + passed + ",\"Failed\":" + failures.Count
            + ",\"DatabaseAccess\":false,\"UserSettingsModified\":false,\"Failures\":[" + string.Join(",", failures.Select(Json)) + "]}");
        Console.WriteLine("Passed=" + passed + " Failed=" + failures.Count);
        return failures.Count == 0 ? 0 : 1;
    }
}

