using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using System.Windows.Forms;

internal static class CompactGeometryRegression
{
    private static Assembly product;
    private static readonly BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static readonly List<string> checks = new List<string>();
    private static Type ProductType(string name) { return product.GetType("Station_System." + name, true); }
    private static object Call(Type type, string name, params object[] values)
    { return type.GetMethods(flags).Single(m => m.Name == name && m.GetParameters().Length == values.Length).Invoke(null, values); }
    private static void Check(bool condition, string message)
    { if (!condition) throw new InvalidOperationException(message); checks.Add(message); }
    private static IEnumerable<Control> Controls(Control root)
    { foreach (Control child in root.Controls) { yield return child; foreach (Control nested in Controls(child)) yield return nested; } }
    private static Form Designer(string name)
    {
        var type = ProductType("PL." + name);
        var form = (Form)FormatterServices.GetUninitializedObject(type);
        var constructor = type.BaseType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
        var method = new DynamicMethod("InitializeDesignerWithoutDatabase", typeof(void), new[] { typeof(object) }, type, true);
        var il = method.GetILGenerator(); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Castclass, type.BaseType); il.Emit(OpCodes.Call, constructor); il.Emit(OpCodes.Ret);
        ((Action<object>)method.CreateDelegate(typeof(Action<object>)))(form);
        type.GetMethod("InitializeComponent", flags).Invoke(form, null);
        return form;
    }
    private static object Defaults() { return Call(ProductType("DisplayPreferences"), "CreateDefaults"); }
    private static void Current(object preferences)
    {
        var type = ProductType("PetroXDisplay");
        var revision = type.GetField("revision", flags); revision.SetValue(null, (int)revision.GetValue(null) + 1);
        var property = type.GetProperty("Current", flags);
        if (property.GetSetMethod(true) != null) property.SetValue(null, preferences, null);
        else type.GetFields(flags).Single(field => field.FieldType == ProductType("DisplayPreferences")).SetValue(null, preferences);
    }
    private static void FontSize(object preferences, string category, float size)
    {
        object style = preferences.GetType().GetProperty(category).GetValue(preferences, null);
        style.GetType().GetProperty("FontSize").SetValue(style, size, null);
    }
    private static void Apply(Form form, object preferences)
    { Current(preferences); Call(ProductType("PetroXDisplay"), "Apply", form); form.PerformLayout(); }
    private static TableLayoutPanel MainTable(Form form)
    { return Controls(form).OfType<TableLayoutPanel>().OrderByDescending(t => t.Controls.Count).First(); }
    private static bool LocallyVisible(Control control)
    { return (bool)typeof(Control).GetMethod("GetState", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(control, new object[] { 2 }); }
    private static void ShowWithoutDatabase(Form form)
    {
        var handlers = (EventHandlerList)typeof(Component).GetProperty("Events", flags).GetValue(form, null);
        foreach (string name in new[] { "EVENT_LOAD", "EVENT_SHOWN" })
        {
            object key = typeof(Form).GetField(name, flags).GetValue(null);
            var handler = handlers[key]; if (handler != null) handlers.RemoveHandler(key, handler);
        }
        form.Opacity = 0; form.ShowInTaskbar = false; form.StartPosition = FormStartPosition.Manual;
        form.WindowState = FormWindowState.Normal;
        form.Location = new Point(-30000, -30000); form.Show(); Application.DoEvents();
    }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        { string path = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll"); return File.Exists(path) ? Assembly.LoadFrom(path) : null; };
        try
        {
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe")); Application.EnableVisualStyles();
            var dpiType = ProductType("PetroXDpi");
            var dpi = dpiType.GetField("<SystemDpi>k__BackingField", flags);
            foreach (int density in new[] { 96, 120, 144, 192 })
            foreach (string name in new[] { "frmDailySalse3", "frm_RecivingFound", "frmBuies", "frmReturnsMaterials" })
            {
                dpi.SetValue(null, density);
                using (var form = Designer(name))
                {
                    form.WindowState = FormWindowState.Normal;
                    var original = Controls(form).ToArray();
                    var main = MainTable(form);
                    int originalShiftWidth = name == "frmDailySalse3" ? original.Single(c => c.Name == "cmbTime").Width : 0;
                    var cells = main.Controls.Cast<Control>().ToDictionary(c => c, c => new[] { main.GetRow(c), main.GetColumn(c), main.GetRowSpan(c), main.GetColumnSpan(c) });
                    Apply(form, Defaults());
                    form.ClientSize = new Size((int)(1280 * density / 96f), (int)(650 * density / 96f));
                    ShowWithoutDatabase(form);
                    Call(dpiType, "RefreshMetrics", form);
                    Check(original.All(c => Controls(form).Contains(c) && !c.IsDisposed), name + " " + density + ": original controls and handlers retained");
                    Check(cells.All(p => new[] { main.GetRow(p.Key), main.GetColumn(p.Key), main.GetRowSpan(p.Key), main.GetColumnSpan(p.Key) }.SequenceEqual(p.Value)), name + " " + density + ": row, column and span membership retained");
                    var fields = main.Controls.Cast<Control>().Where(c => LocallyVisible(c) && (c is TextBoxBase && !((TextBoxBase)c).Multiline || c is ComboBox || c is DateTimePicker)).ToArray();
                    int rowMargin = (int)Math.Round(density / 96f);
                    Check(fields.All(c => c.Margin == new Padding(0, rowMargin, 0, rowMargin) && c.Padding == Padding.Empty), name + " " + density + ": fields retain the default small row separation and zero interior padding");
                    Check(fields.Max(c => c.Height) - fields.Min(c => c.Height) <= 1, name + " " + density + ": input types use a uniform compact height: " + string.Join(", ", fields.Select(c => c.Name + "=" + c.Height + "/" + c.MinimumSize.Height)));
                    var grids = main.Controls.OfType<DataGridView>().Where(g => main.GetRowSpan(g) == 1).ToArray();
                    Check(grids.All(g => main.RowStyles[main.GetRow(g)].SizeType == SizeType.Percent), name + " " + density + ": data grid receives remaining height");
                    if (name == "frmDailySalse3")
                        Check(fields.Single(c => c.Name == "cmbTime").Width >= Math.Floor(originalShiftWidth * density / 96f) - 2, name + " " + density + ": empty shift retains original input width");
                    var content = form.Controls.Cast<Control>().Single(c => c.Name == "petroXDisplayContent");
                    Size baseline = content.Size;
                    object large = Defaults();
                    foreach (string category in new[] { "Label", "TextBox", "ComboBox", "DateTime", "GridHeader", "GridCell" }) FontSize(large, category, 18);
                    Apply(form, large);
                    Check(content.Width < baseline.Width * 1.5 && content.Height < baseline.Height * 1.5, name + " " + density + ": larger fonts do not multiply the entire canvas");
                    Check(fields.All(c => Math.Abs(c.Font.SizeInPoints - 18) < .02), name + " " + density + ": configured font points retained");
                    Apply(form, Defaults());
                    Check(content.Width <= baseline.Width + 2 && content.Height <= baseline.Height + 2, name + " " + density + ": default fonts recover compact geometry");
                    if (density == 96)
                    {
                        using (var image = new Bitmap(content.ClientSize.Width, content.ClientSize.Height))
                        { content.DrawToBitmap(image, content.ClientRectangle); image.Save(Path.Combine(output, name + "-compact.png")); }
                    }
                }
            }
            dpi.SetValue(null, 96);
            using (var login = Designer("frm_login"))
            {
                login.PerformLayout();
                var original = Controls(login).ToDictionary(c => c, c => new { c.Bounds, Font = c.Font, c.BackColor, c.ForeColor });
                object changed = Defaults();
                foreach (string category in new[] { "Label", "TextBox", "ComboBox", "DateTime", "Title", "Button" }) FontSize(changed, category, 18);
                Apply(login, changed);
                Check(original.All(p => p.Key.Bounds == p.Value.Bounds && p.Key.Font.Equals(p.Value.Font) && p.Key.BackColor == p.Value.BackColor && p.Key.ForeColor == p.Value.ForeColor), "login remains independent from all display settings: "
                    + string.Join(", ", original.Where(p => p.Key.Bounds != p.Value.Bounds || !p.Key.Font.Equals(p.Value.Font) || p.Key.BackColor != p.Value.BackColor || p.Key.ForeColor != p.Value.ForeColor)
                        .Select(p => p.Key.Name + " bounds " + p.Value.Bounds + " -> " + p.Key.Bounds + "; font " + p.Value.Font + " -> " + p.Key.Font + "; colors " + p.Value.BackColor + "/" + p.Value.ForeColor + " -> " + p.Key.BackColor + "/" + p.Key.ForeColor)));
            }
            using (var dashboard = (Form)Activator.CreateInstance(ProductType("PL.frm_dashboard")))
            {
                dashboard.PerformLayout();
                var original = Controls(dashboard).ToDictionary(c => c, c => c.Bounds);
                Apply(dashboard, Defaults());
                Check(original.All(p => p.Key.Bounds == p.Value), "compact legacy geometry preserves independent dashboard layout");
            }
            File.WriteAllText(Path.Combine(output, "compact-geometry-results.json"), new JavaScriptSerializer().Serialize(new { Passed = checks.Count, Failed = 0, Checks = checks, DatabaseAccess = false, UserSettingsModified = false, Dpi = new[] { 96, 120, 144, 192 } }));
            Console.WriteLine("Passed=" + checks.Count + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
