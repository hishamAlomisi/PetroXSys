using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class MenuPageLayoutRegression
{
    private static Assembly product;
    private static int passed;
    private const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr handle, int command);
    private static object Call(string type, string name, params object[] values)
    { return product.GetType("Station_System." + type, true).GetMethods(flags).Single(x => x.Name == name && x.GetParameters().Length == values.Length).Invoke(null, values); }
    private static System.Collections.Generic.IEnumerable<Control> All(Control root)
    { foreach (Control child in root.Controls) { yield return child; foreach (Control nested in All(child)) yield return nested; } }
    private static void Check(bool value, string name) { if (!value) throw new InvalidOperationException(name); passed++; }
    private static void Apply(Form form, float points)
    {
        object prefs = Call("DisplayPreferences", "CreateDefaults");
        foreach (string category in new[] { "Label", "TextBox", "ComboBox", "DateTime", "Title", "Button" })
        { object style = prefs.GetType().GetProperty(category).GetValue(prefs, null); style.GetType().GetProperty("FontSize").SetValue(style, points, null); }
        Type display = product.GetType("Station_System.PetroXDisplay", true);
        display.GetField("current", flags).SetValue(null, prefs);
        FieldInfo revision = display.GetField("revision", flags); revision.SetValue(null, (int)revision.GetValue(null) + 1);
        Call("PetroXDisplay", "Apply", form); form.PerformLayout(); Call("PL.PetroXMenuLayout", "Refresh", form); Application.DoEvents();
    }
    private static Rectangle Relative(Control owner, Control child)
    { return new Rectangle(owner.PointToClient(child.Parent.PointToScreen(child.Location)), child.Size); }
    private static Form Designer(Type type)
    {
        var form = (Form)FormatterServices.GetUninitializedObject(type);
        var constructor = type.BaseType.GetConstructor(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null);
        var initializer = new DynamicMethod("MenuDesignerOnly", typeof(void), new[] { typeof(object) }, type, true);
        var il = initializer.GetILGenerator(); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Castclass, type.BaseType); il.Emit(OpCodes.Call, constructor); il.Emit(OpCodes.Ret);
        ((Action<object>)initializer.CreateDelegate(typeof(Action<object>)))(form);
        type.GetMethod("InitializeComponent", flags).Invoke(form, null);
        // The business constructor creates report resources which are absent
        // in this designer-only preview. Skip only their custom cleanup; the
        // form still disposes its native controls through the base method.
        if (type.FullName == "Station_System.PL.frm_MoniesCenterMenu")
        {
            FieldInfo reportDisposed = type.GetField("reportResourcesDisposed", flags);
            if (reportDisposed != null) reportDisposed.SetValue(form, true);
        }
        return form;
    }
    [STAThread] private static int Main(string[] args)
    {
        string runtime = args[0], output = args[1]; Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        { string path = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll"); return File.Exists(path) ? Assembly.LoadFrom(path) : null; };
        try
        {
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
            Call("PetroXDpi", "InitializeApplication"); Application.EnableVisualStyles();
            Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll")).GetType("dataAcess.BaseForm", true).GetField("BeforeDisplayLoad", flags)
                .SetValue(null, new Action<Form>(delegate { throw new InvalidOperationException("Data-loading lifecycle must never run in menu layout preview."); }));
            bool legacy = args.Length > 2 && args[2] == "legacy";
            string[] names = legacy ? new[] { "frm_arbahLock", "frm_ProfessorNoteBook", "frm_MoniesCenterMenu", "dataAcess.forms.frmAccounts", "frm_getContent" } :
                new[] { "frm_TanksSetup", "frm_TankQuantityReport", "frm_TankTransfer", "frm_TankConsumptionStart", "frm_TankConsumptionHistory", "frm_DashboardItems", "frm_DashboardPermissions", "frm_AccountNotifications", "frm_BasicSystemSettings", "frm_PersonalInfo" };
            if (args.Length > 3 && !string.IsNullOrWhiteSpace(args[3])) names = names.Where(name => name == args[3]).ToArray();
            if (names.Length == 0) throw new ArgumentException("The requested menu page was not found.");
            foreach (string name in names)
            {
            Console.WriteLine("Constructing " + name);
            Type formType = name.StartsWith("dataAcess.") ? Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll")).GetType(name, true) : product.GetType("Station_System.PL." + name, true);
            // PersonalInfo has a business-service field initializer, so construct its
            // saved designer tree without invoking the business constructor.
            using (Form form = legacy || name == "frm_PersonalInfo" ? Designer(formType) : (Form)Activator.CreateInstance(formType))
            using (Form host = new Form { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000), Opacity = 0, ClientSize = new Size(1280, 640) })
            {
                // Create only the native handles and layout. No Show/Load/Shown is
                // raised, so constructor-independent database actions never run.
                form.TopLevel = false; form.FormBorderStyle = FormBorderStyle.None; form.WindowState = FormWindowState.Normal;
                var handlers = (EventHandlerList)typeof(Component).GetProperty("Events", flags).GetValue(form, null);
                foreach (string lifecycle in new[] { "EVENT_LOAD", "EVENT_SHOWN" })
                {
                    object key = typeof(Form).GetField(lifecycle, flags).GetValue(null);
                    Delegate existing = handlers[key]; if (existing != null) handlers.RemoveHandler(key, existing);
                }
                form.Load += delegate { throw new InvalidOperationException("Menu preview must not raise Load."); };
                form.Shown += delegate { throw new InvalidOperationException("Menu preview must not raise Shown."); };
                host.Controls.Add(form); form.Dock = DockStyle.Fill;
                form.ClientSize = new Size(1280, 640); IntPtr handle = form.Handle;
                foreach (Control child in All(form)) { IntPtr native = child.Handle; }
                host.Show();
                typeof(Control).GetMethod("SetState", flags).Invoke(form, new object[] { 2, true });
                ShowWindow(form.Handle, 4); Application.DoEvents();
                Control[] editors = All(form).Where(x => x is TextBoxBase || x is ComboBox || x is DateTimePicker || x is NumericUpDown).ToArray();
                Control[] originals = All(form).ToArray();
                foreach (Size size in new[] { new Size(1280, 640), new Size(1040, 600), new Size(1600, 820) })
                foreach (float points in new[] { 9f, 18f, 7f, 9f })
                {
                    Console.WriteLine("Applying " + name + " " + size + "/" + points);
                    host.ClientSize = size; form.ClientSize = size; Apply(form, points); string context = name + " " + size + "/" + points;
                    Control page = All(form).Single(x => x.Name == "menuPageLayout"), header = All(form).Single(x => x.Name == "menuPageHeader");
                    Check(page.ClientSize == form.ClientSize, context + ": page fills tab");
                    Check(header.Left >= 0 && header.Right <= page.Width && Math.Abs(header.Left - (page.Width - header.Width) / 2) <= 1, context + ": centered header fits tab");
                    Check(!form.AutoScroll && !((Panel)page).AutoScroll, context + ": no whole-page scroll");
                    Control[] currentControls = All(form).ToArray();
                    Check(originals.All(control => !control.IsDisposed && currentControls.Contains(control)), context + ": every original control remains alive and reachable");
                    foreach (Control field in All(header).Where(control => control.GetType().Name == "PetroXLabeledField"))
                    {
                        int required = (int)field.GetType().GetProperty("PreferredLabelWidth", flags).GetValue(field, null);
                        Control label = (Control)field.GetType().GetProperty("LabelControl", flags).GetValue(field, null);
                        Check(label.Width + 1 >= required, context + ": complete field caption fits " + field.Name + " " + label.Width + " >= " + required);
                    }
                    foreach (Control child in All(header).Where(x => x.Visible && x.Width > 0 && x.Height > 0))
                    {
                        Check(child.Parent.ClientRectangle.Contains(child.Bounds), context + ": header child fits parent " + child.Name + " " + child.Bounds + " in " + child.Parent.Name + " " + child.Parent.ClientRectangle);
                        Check(header.ClientRectangle.Contains(Relative(header, child)), context + ": header contains full control " + child.Name);
                    }
                    foreach (Control item in editors)
                    {
                        int limit = (int)Math.Ceiling(item.Font.Height * 1.2 + 18 * (float)Call("PetroXDpi", "get_ScaleFactor"));
                        TextBoxBase multiline = item as TextBoxBase;
                        if (multiline == null || !multiline.Multiline) Check(item.Height <= limit, context + ": natural input height " + item.Name + " = " + item.Height + " <= " + limit);
                        Check(!item.IsDisposed && All(form).Contains(item), context + ": original editor preserved " + item.Name);
                    }
                    foreach (DataGridView grid in All(page).OfType<DataGridView>())
                    {
                        Rectangle bounds = Relative(page, grid);
                        if (name == "frm_getContent")
                        {
                            Control area = All(page).Single(control => control.Name == "menuGridArea");
                            Check(area.Left == 0 && area.Right == page.Width && area.Bottom == page.Height, context + ": both grids share a full-width lower body");
                            Check(area.ClientRectangle.Contains(grid.Bounds), context + ": dual grid remains in its own lower cell " + bounds);
                        }
                        else Check(bounds.Left == 0 && bounds.Right == page.Width, context + ": grid spans full tab width " + bounds);
                        Check(bounds.Bottom == page.Height && bounds.Top >= header.Bottom, context + ": grid fills remaining lower area " + bounds);
                        Check(grid.Height > 0, context + ": grid retains positive space");
                    }
                    if (size.Width == 1280 && points == 9)
                    {
                        Console.WriteLine("Header " + header.Bounds + "; page " + page.Bounds);
                        foreach (Control child in All(page)) { IntPtr native = child.Handle; }
                        using (var bitmap = new Bitmap(page.Width, page.Height)) { page.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size)); bitmap.Save(Path.Combine(output, name + ".png")); }
                    }
                }
            }
            }
            File.WriteAllText(Path.Combine(output, "menu-layout-results.json"), "{\"Passed\":" + passed + ",\"Failed\":0,\"DatabaseAccess\":false,\"UserSettingsModified\":false}");
            if (File.Exists(Path.Combine(output, "failure.txt"))) File.Delete(Path.Combine(output, "failure.txt"));
            Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e); File.WriteAllText(Path.Combine(output, "failure.txt"), e.ToString()); return 1; }
    }
}
