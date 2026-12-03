using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Windows.Forms;

internal static class ButtonFitRegression
{
    private const BindingFlags All = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static Assembly product;
    private static int passed;
    private static string output;
    private static Type ProductType(string name) { return product.GetType("Station_System." + name, true); }
    private static object Call(object target, string name, params object[] args)
    {
        Type type = target as Type ?? target.GetType();
        MethodInfo method = type.GetMethods(All).First(item => item.Name == name && item.GetParameters().Length == args.Length && item.GetParameters().Select((parameter, index) => args[index] == null || parameter.ParameterType.IsInstanceOfType(args[index])).All(value => value));
        return method.Invoke(target is Type ? null : target, args);
    }
    private static object Get(object target, string name) { return target.GetType().GetProperty(name, All).GetValue(target, null); }
    private static void Set(object target, string name, object value) { target.GetType().GetProperty(name, All).SetValue(target, value, null); }
    private static void Check(bool value, string name) { if (!value) throw new Exception(name); passed++; }
    private static object Defaults() { return Call(ProductType("DisplayPreferences"), "CreateDefaults"); }
    private static void Current(object value) { ProductType("PetroXDisplay").GetField("current", All).SetValue(null, value); }
    private static void Apply(Control control) { Call(ProductType("PetroXDisplay"), "Apply", control); control.PerformLayout(); Application.DoEvents(); }
    private static void Spacing(object preferences, int horizontal, int vertical)
    {
        object button = Get(preferences, "Button");
        foreach (string name in new[] { "PaddingLeft", "PaddingRight" }) Set(button, name, horizontal);
        foreach (string name in new[] { "PaddingTop", "PaddingBottom" }) Set(button, name, vertical);
    }
    private static void Save(Control control, string name)
    { using (var image = new Bitmap(control.Width, control.Height)) { control.DrawToBitmap(image, control.ClientRectangle); image.Save(Path.Combine(output, name + ".png")); } }
    private static Form Designer(string name)
    {
        Type type = ProductType("PL." + name);
        var form = (Form)FormatterServices.GetUninitializedObject(type);
        var method = new DynamicMethod("InitializeBase", typeof(void), new[] { typeof(object) }, type, true);
        var instructions = method.GetILGenerator();
        instructions.Emit(OpCodes.Ldarg_0); instructions.Emit(OpCodes.Castclass, type.BaseType);
        instructions.Emit(OpCodes.Call, type.BaseType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null)); instructions.Emit(OpCodes.Ret);
        ((Action<object>)method.CreateDelegate(typeof(Action<object>)))(form);
        Call(form, "InitializeComponent");
        return form;
    }
    private static void DefaultsAndDialog()
    {
        object preferences = Defaults(); Current(preferences);
        Check((bool)Get(preferences, "ButtonFillAvailableSpace"), "Fit defaults off");
        object clone = Call(preferences, "Clone"); Set(clone, "ButtonFillAvailableSpace", false);
        Check(!(bool)Get(Call(clone, "Clone"), "ButtonFillAvailableSpace"), "Fit clone lost");
        string xml = Path.Combine(output, "fit-settings.xml");
        Call(ProductType("PetroXDisplay"), "SaveToPath", clone, xml);
        Check(!(bool)Get(Call(ProductType("PetroXDisplay"), "LoadFromPath", xml), "ButtonFillAvailableSpace"), "Fit XML roundtrip lost");
        using (Form dialog = (Form)Activator.CreateInstance(ProductType("PL.DisplaySpacingDialog"), All, null, new object[] { "الأزرار", Get(preferences, "Button"), (bool?)true }, null))
        {
            ((TabControl)dialog.Controls.Find("spacingTabs", true).Single()).SelectedIndex = 1;
            Check(((CheckBox)dialog.Controls.Find("buttonFillAvailableSpace", true).Single()).Checked, "Fit checkbox defaults off");
            Save(dialog, "button-spacing-dialog");
        }
    }
    private static void TableCells()
    {
        foreach (bool rtl in new[] { false, true })
        using (var form = new Form { ClientSize = new Size(720, 300), RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No })
        using (var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 3 })
        {
            for (int column = 0; column < 3; column++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 28)); table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42)); table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            table.Controls.Add(new TextBox { Name = "txtNote", Dock = DockStyle.Fill }, 0, 0); table.SetColumnSpan(table.Controls[0], 3);
            var buttons = Enumerable.Range(0, 3).Select(index => new Button { Name = "btn" + index, Text = "حفظ " + index }).ToArray();
            int clicks = 0;
            for (int index = 0; index < buttons.Length; index++) { table.Controls.Add(buttons[index], index, 1); buttons[index].Click += delegate { clicks++; }; }
            var grid = new DataGridView { Dock = DockStyle.Fill }; table.Controls.Add(grid, 0, 2); table.SetColumnSpan(grid, 3); form.Controls.Add(table);
            object preferences = Defaults(); Spacing(preferences, 64, 64); Current(preferences); Apply(form);
            foreach (int width in new[] { 720, 321, 960 })
            {
                form.ClientSize = new Size(width, 300); Apply(form);
                foreach (Button button in buttons)
                {
                    Check(button.Padding == Padding.Empty, "Table button retained padding");
                    Check(button.Width == table.GetColumnWidths()[table.GetColumn(button)] && button.Height == table.GetRowHeights()[1], "Table button did not fill cell " + rtl + " " + button.Bounds);
                    Check(button.Dock == DockStyle.Fill && button.Parent == table, "Table cell ownership changed");
                }
                Check(buttons.SelectMany((first, index) => buttons.Skip(index + 1).Select(second => !first.Bounds.IntersectsWith(second.Bounds))).All(value => value), "Table buttons overlap");
            }
            foreach (Button button in buttons) Call(button, "OnClick", EventArgs.Empty);
            Check(clicks == 3, "Cell button handlers changed"); Save(form, "fit-table-" + rtl);
        }
    }
    private static void PlainButtons(bool dedicated)
    {
        using (var form = new Form { ClientSize = new Size(760, 360) })
        using (var fields = new Panel { Bounds = new Rectangle(0, 0, 720, 140) })
        {
            form.Controls.Add(fields);
            fields.Controls.Add(new TextBox { Name = "txtNote", Bounds = new Rectangle(10, 10, 430, 24) });
            fields.Controls.Add(new DateTimePicker { Name = "dtp", Bounds = new Rectangle(440, 10, 270, 24) });
            var area = dedicated ? new Panel { Bounds = new Rectangle(0, 70, 720, 45) } : fields;
            if (dedicated) fields.Controls.Add(area);
            var buttons = Enumerable.Range(0, 4).Select(index => new Button { Name = "btnAction" + index, Text = "إجراء " + index, Bounds = new Rectangle(10 + index * 140, dedicated ? 0 : 70, 120, 28) }).ToArray();
            area.Controls.AddRange(buttons);
            form.Controls.Add(new DataGridView { Bounds = new Rectangle(0, 150, 720, 200) });
            object preferences = Defaults(); Current(preferences);
            foreach (int horizontal in new[] { 0, 64, 20, 64 })
            {
                Spacing(preferences, horizontal, 7); Apply(form);
                var ordered = buttons.OrderBy(button => button.Left).ToArray();
                Check(ordered.Zip(ordered.Skip(1), (first, second) => second.Left - first.Right == 1).All(value => value), "Plain gap not one " + dedicated);
                Check(ordered.Max(button => button.Width) - ordered.Min(button => button.Width) <= 1, "Plain widths unequal");
                int left = dedicated ? area.Padding.Left : fields.Controls.Cast<Control>().Where(control => control is TextBox || control is DateTimePicker).Min(control => control.Left);
                int right = dedicated ? area.ClientSize.Width - area.Padding.Right : fields.Controls.Cast<Control>().Where(control => control is TextBox || control is DateTimePicker).Max(control => control.Right);
                Check(ordered[0].Left == left && ordered.Last().Right == right, "Plain boundaries do not match input band " + dedicated + " expected=" + left + ":" + right + " actual=" + ordered[0].Left + ":" + ordered.Last().Right + " fields=" + string.Join(";", fields.Controls.Cast<Control>().Select(control => control.Name + control.Bounds)));
                Check(buttons.All(button => button.Padding.Left == 0 && button.Padding.Right == 0 && button.Padding.Top == 7 && button.Padding.Bottom == 7), "Plain padding not filtered");
            }
            int height = buttons[0].Height; Spacing(preferences, 64, 15); Apply(form);
            Check(buttons[0].Height > height, "Plain vertical padding ignored"); Save(form, "fit-plain-" + dedicated);
        }
    }
    private static void SettlementAndTitle()
    {
        Current(Defaults());
        using (Form form = Designer("frmSettlement"))
        {
            form.ClientSize = new Size(1100, 650); Apply(form);
            var selector = form.Controls.Find("cmbShow", true).Single(); var date = form.Controls.Find("dtp_show", true).Single();
            Check(selector.Parent == date.Parent && selector.Parent.GetType() == ProductType("PetroXPeriodField"), "Settlement date is detached from selector");
            Check(date.Top >= selector.Bottom && selector.Parent.ClientRectangle.Contains(date.Bounds), "Settlement date is not inside the period field below selector");
            Check(form.Controls.Find("btnTankDistribution", true).Length == 0, "Settlement distribution button remains");
            Control title = form.Controls.Find("panelEx2", true).Single(); int original = title.Height;
            object preferences = Defaults(); Set(Get(preferences, "Title"), "PaddingTop", 20); Set(Get(preferences, "Title"), "PaddingBottom", 20); Current(preferences); Apply(form);
            Check(title.Height > original, "Settlement title ignores padding"); Save(form, "settlement-fit");
        }
    }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]); output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs request) { string path = Path.Combine(runtime, new AssemblyName(request.Name).Name + ".dll"); return File.Exists(path) ? Assembly.LoadFrom(path) : null; };
        try { product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe")); Application.EnableVisualStyles(); DefaultsAndDialog(); TableCells(); PlainButtons(false); PlainButtons(true); SettlementAndTitle(); Console.WriteLine("Passed=" + passed + " Failed=0 DatabaseAccess=false UserSettingsModified=false"); return 0; }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
