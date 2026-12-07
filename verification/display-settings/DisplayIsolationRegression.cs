using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Windows.Forms;

internal static class DisplayIsolationRegression
{
    private static Assembly product;
    private static readonly BindingFlags all = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    private static int passed;
    private static void Check(bool condition, string name) { if (!condition) throw new Exception(name); passed++; }
    private static Type Type(string name) { return product.GetType("Station_System." + name, true); }
    private static object Get(object value, string name) { var t = value as Type ?? value.GetType(); var p = t.GetProperty(name, all); return p != null ? p.GetValue(value is Type ? null : value, null) : t.GetField(name, all).GetValue(value is Type ? null : value); }
    private static void Set(object value, string name, object data) { var t = value as Type ?? value.GetType(); var p = t.GetProperty(name, all); if (p != null) p.SetValue(value is Type ? null : value, data, null); else t.GetField(name, all).SetValue(value is Type ? null : value, data); }
    private static object Call(object value, string name, params object[] args) { return (value as Type ?? value.GetType()).GetMethods(all).First(m => m.Name == name && m.GetParameters().Length == args.Length).Invoke(value is Type ? null : value, args); }
    private static void Apply(object prefs, Control root) { Set(Type("PetroXDisplay"), "current", prefs); Set(Type("PetroXDisplay"), "revision", (int)Get(Type("PetroXDisplay"), "revision") + 1); Call(Type("PetroXDisplay"), "Apply", root); }
    private static Form Designer(string name)
    {
        var t = Type("PL." + name); var form = (Form)FormatterServices.GetUninitializedObject(t);
        var method = new DynamicMethod("BaseOnly", typeof(void), new[] { typeof(object) }, t, true); var il = method.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Castclass, t.BaseType); il.Emit(OpCodes.Call, t.BaseType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, System.Type.EmptyTypes, null)); il.Emit(OpCodes.Ret);
        ((Action<object>)method.CreateDelegate(typeof(Action<object>)))(form); Call(form, "InitializeComponent");
        var events = (EventHandlerList)typeof(Component).GetProperty("Events", all).GetValue(form, null);
        foreach (string nameKey in new[] { "EVENT_LOAD", "EVENT_SHOWN" }) { var key = typeof(Form).GetField(nameKey, all).GetValue(null); var handler = events[key]; if (handler != null) events.RemoveHandler(key, handler); }
        return form;
    }
    private static string[] Snapshot(Control control) { return new[] { control.Font.Name, control.Font.SizeInPoints.ToString("R"), control.ForeColor.ToArgb().ToString(), control.BackColor.ToArgb().ToString(), control.Bounds.ToString(), control.Margin.ToString(), control.Padding.ToString() }; }
    private static string[] EditorSnapshot(Control control)
    {
        var properties = TypeDescriptor.GetProperties(control);
        return Snapshot(control).Concat(new[] { "BorderStyle", "FlatStyle", "AutoSize" }.Select(name => properties[name] == null ? "" : Convert.ToString(properties[name].GetValue(control)))).ToArray();
    }
    private static int Ink(Bitmap bitmap) { int count = 0; for (int y = 0; y < bitmap.Height; y++) for (int x = 0; x < bitmap.Width; x++) { var c = bitmap.GetPixel(x, y); if (c.R > 180 && c.G > 180 && c.B < 100) count++; } return count; }
    // The test palette has background green=0 and foreground green=255.
    // Integrating that channel measures glyph coverage without penalizing the
    // different ClearType edge colors produced by a control DC and bitmap DC.
    private static double InkCoverage(Bitmap bitmap) { double count=0; for(int y=1;y<bitmap.Height-1;y++)for(int x=1;x<bitmap.Width-1;x++) count+=bitmap.GetPixel(x,y).G/255.0; return count; }
    private static string InkRows(Bitmap bitmap) { var rows = new System.Collections.Generic.List<string>(); for (int y = 1; y < bitmap.Height-1; y++) { int count = 0; for (int x = 1; x < bitmap.Width-1; x++) { var c = bitmap.GetPixel(x, y); if (c.G > 20) count++; } if (count > 0) rows.Add(y + ":" + count); } return string.Join(",", rows); }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e) { string file = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll"); return File.Exists(file) ? Assembly.LoadFrom(file) : null; };
        product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
        try
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            Call(Type("PetroXDpi"), "InitializeApplication"); Application.EnableVisualStyles(); var prefs = Call(Type("DisplayPreferences"), "CreateDefaults");
            Set(prefs, "ScreenBackArgb", Color.AliceBlue.ToArgb()); Set(prefs, "GridBackArgb", Color.LemonChiffon.ToArgb()); Set(prefs, "ButtonColorsConfigured", true);
            // This suite checks the configured category font itself. Screen scaling is covered by the layout regressions.
            Set(prefs, "ScreenDesignPercent", 100);
            var buttonStyle = Get(prefs, "Button"); Set(buttonStyle, "BackArgb", Color.DarkViolet.ToArgb()); Set(buttonStyle, "ForeArgb", Color.Yellow.ToArgb()); Set(buttonStyle, "FontSize", 14f);
            using (var login = Designer("frm_login"))
            {
                var children = login.Controls.Find("button1", true).Concat(login.Controls.Find("txt_password", true)).Concat(login.Controls.Find("cmb_username", true)).ToArray();
                var before = children.Select(Snapshot).ToArray(); Size client = login.ClientSize; Apply(prefs, login);
                for (int i = 0; i < children.Length; i++) Check(before[i].SequenceEqual(Snapshot(children[i])), "Login control is independent from display changes: " + children[i].Name);
                Check(login.ClientSize == client && login.Controls.Find("petroXDisplayContent", true).Length == 0, "Login geometry and parenting remain independent");
            }
            using (var form = new Form { ClientSize = new Size(700, 200), Opacity = 0, ShowInTaskbar = false })
            {
                var standard = new Button { Text = "إضافة", Bounds = new Rectangle(10, 10, 180, 40) };
                var dotNetType = Assembly.LoadFrom(Path.Combine(runtime, "DevComponents.DotNetBar2.dll")).GetType("DevComponents.DotNetBar.ButtonX", true);
                var dotNet = (Control)Activator.CreateInstance(dotNetType); dotNet.Text = "تعديل"; dotNet.Bounds = new Rectangle(210, 10, 180, 40);
                var petro = (Control)Activator.CreateInstance(Type("PL.PetroXButton")); petro.Text = "حفظ"; petro.Bounds = new Rectangle(410, 10, 180, 40);
                var grid = new DataGridView { Bounds = new Rectangle(10, 80, 400, 100) }; grid.Columns.Add("value", "القيمة"); form.Controls.AddRange(new Control[] { standard, dotNet, petro, grid });
                var original = Snapshot(standard); bool originalVisualStyle = standard.UseVisualStyleBackColor; Apply(prefs, form); form.Show(); Application.DoEvents();
                foreach (var control in new[] { standard, dotNet, petro })
                {
                    Check(control.BackColor.ToArgb() == Color.DarkViolet.ToArgb() && control.ForeColor.ToArgb() == Color.Yellow.ToArgb(), "Configured button colors applied: " + control.GetType().Name);
                    var expectedFont = (Font)Call(Type("PetroXDisplay"), "StyleFont", buttonStyle, FontStyle.Regular, control);
                    Check(control.Font.Equals(expectedFont), "Configured button font applied: " + control.GetType().Name);
                    using (var bitmap = new Bitmap(control.Width, control.Height))
                    {
                        control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size)); bitmap.Save(Path.Combine(output, "button-" + control.GetType().Name + ".png"));
                        Color pixel = bitmap.GetPixel(Math.Max(2, bitmap.Width / 2), 4);
                        Check(Math.Abs(pixel.R - Color.DarkViolet.R) < 20 && Math.Abs(pixel.B - Color.DarkViolet.B) < 20, "Rendered button background uses chosen color: " + control.GetType().Name);
                    }
                }
                Check(grid.BackgroundColor.ToArgb() == Color.LemonChiffon.ToArgb(), "Grid empty surface is independent from screen background");
                foreach (float points in new[] { 7f, 9f, 18f })
                {
                    Set(buttonStyle, "FontSize", points); Apply(prefs, form); Application.DoEvents();
                    using (var actual = new Bitmap(standard.Width, standard.Height))
                    using (var reference = new Bitmap(standard.Width, 100))
                    using (var graphics = Graphics.FromImage(reference))
                    {
                        standard.DrawToBitmap(actual, new Rectangle(Point.Empty, actual.Size)); graphics.Clear(Color.DarkViolet);
                        TextRenderer.DrawText(graphics, standard.Text, standard.Font, new Rectangle(Point.Empty, reference.Size), Color.Yellow, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
                        actual.Save(Path.Combine(output, "standard-button-" + points + ".png"));
                        reference.Save(Path.Combine(output, "standard-reference-" + points + ".png")); Console.WriteLine("Glyph " + points + " coverage=" + InkCoverage(actual).ToString("F3") + " referenceCoverage=" + InkCoverage(reference).ToString("F3") + " strictPixels=" + Ink(actual) + " referenceStrictPixels=" + Ink(reference) + " height=" + actual.Height + " font=" + standard.Font);
                        Console.WriteLine("ActualRows=" + InkRows(actual) + "; RefRows=" + InkRows(reference));
                        Check(InkCoverage(actual) >= InkCoverage(reference) * .9, "Standard compact button retains complete text at " + points + " points");
                    }
                }
                Apply(Call(Type("DisplayPreferences"), "CreateDefaults"), form);
                Check(standard.BackColor.ToArgb().ToString() == original[3] && standard.ForeColor.ToArgb().ToString() == original[2] && standard.UseVisualStyleBackColor == originalVisualStyle, "Default restore recovers original action colors and native theme");
            }
            using (var shell = Designer("frm_container"))
            {
                shell.Opacity = 0; shell.ShowInTaskbar = false; Apply(Call(Type("DisplayPreferences"), "CreateDefaults"), shell); shell.Show(); Application.DoEvents();
                var table = (TableLayoutPanel)Get(shell, "tableLayoutPanel1"); var tabs = (Control)Get(shell, "customTabControl1");
                Check(table.Padding == Padding.Empty && table.Margin == Padding.Empty && tabs.Padding == Padding.Empty && tabs.Margin == Padding.Empty, "Shell and tab host have no outer margins");
                Check(table.RowStyles.Count == 1 && table.ColumnStyles.Count == 1, "No unused row or column reserves tab space");
                using (var settings = (Form)Activator.CreateInstance(Type("PL.frm_DisplaySettings")))
                {
                    tabs.GetType().GetMethod("addNewTab").Invoke(tabs, new object[] { shell, "إعدادات العرض", settings }); Application.DoEvents();
                    Check(tabs.Bounds == table.ClientRectangle, "Tabs fill complete shell container");
                    var save = settings.Controls.Find("saveDisplay", true).Single(); var close = settings.Controls.Find("closeDisplay", true).Single();
                    Check(save.Visible && close.Visible && settings.RectangleToScreen(settings.ClientRectangle).Contains(save.RectangleToScreen(save.ClientRectangle)) && settings.RectangleToScreen(settings.ClientRectangle).Contains(close.RectangleToScreen(close.ClientRectangle)), "Settings actions remain visible in real shell tabs");
                    var editorTable = settings.Controls.Find("displayStyleEditors", true).Single();
                    var caption = editorTable.Controls.Cast<Control>().Single(control => control.Text == "تسميات الحقول");
                    var fontEditor = settings.Controls.Find("fontLabel", true).Single();
                    var sizeEditor = settings.Controls.Find("sizeLabel", true).Single();
                    var weightEditor = settings.Controls.Find("styleLabel", true).Single();
                    var editors = new[] { caption, fontEditor, sizeEditor, weightEditor };
                    var beforeEditors = editors.Select(EditorSnapshot).ToArray();
                    var isolatedPrefs = Call(Type("DisplayPreferences"), "CreateDefaults");
                    Set(Get(isolatedPrefs, "Label"), "FontSize", 18f);
                    Set(Get(isolatedPrefs, "Label"), "BackArgb", Color.Red.ToArgb());
                    Set(Get(isolatedPrefs, "ComboBox"), "FontSize", 18f);
                    Set(Get(isolatedPrefs, "ComboBox"), "BackArgb", Color.MediumPurple.ToArgb());
                    // Save applies the next revision to every open form, including the
                    // outer shell. Its compact traversal must leave this editor alone.
                    Apply(isolatedPrefs, shell); Application.DoEvents();
                    for (int i = 0; i < editors.Length; i++)
                    {
                        Check(beforeEditors[i].SequenceEqual(EditorSnapshot(editors[i])), "Embedded settings editor keeps its font, colors, geometry and border after outer apply: " + editors[i].Name);
                        Check(!(bool)Call(Type("PetroXCompactFields"), "IsPaired", editors[i]), "Settings editor is not decorated as a business field: " + editors[i].Name);
                    }
                    Apply(Call(Type("DisplayPreferences"), "CreateDefaults"), shell); Application.DoEvents();
                    for (int i = 0; i < editors.Length; i++)
                        Check(beforeEditors[i].SequenceEqual(EditorSnapshot(editors[i])), "Embedded settings editor remains stable after reverting outer preferences: " + editors[i].Name);
                }
                shell.Close();
            }
            File.WriteAllText(Path.Combine(output, "isolation-results.txt"), "Passed=" + passed + " Failed=0"); Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
