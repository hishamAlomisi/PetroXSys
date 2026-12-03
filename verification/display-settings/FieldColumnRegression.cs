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
using Label = System.Windows.Forms.Label;

internal static class FieldColumnRegression
{
    private static Assembly product;
    private static int passed;
    private static readonly BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Type TypeOf(string name) { return product.GetType("Station_System." + name, true); }
    private static object Call(string type, string method, params object[] values)
    { return TypeOf(type).GetMethods(flags).Single(m => m.Name == method && m.GetParameters().Length == values.Length).Invoke(null, values); }
    private static void Check(bool value, string message)
    { if (!value) throw new InvalidOperationException(message); passed++; }
    private static IEnumerable<Control> All(Control root)
    { foreach (Control child in root.Controls) { yield return child; foreach (Control nested in All(child)) yield return nested; } }
    private static Control Named(Control root, string name) { return All(root).Single(c => c.Name == name); }
    private static Control Host(Control control)
    { return control.Parent != null && IsComposite(control.Parent) ? control.Parent : control; }
    private static bool IsComposite(Control control)
    { for (Type type = control.GetType(); type != null; type = type.BaseType) if (type.Name == "PetroXLabeledField") return true; return false; }
    private static Rectangle InForm(Control root, Control control)
    { return new Rectangle(root.PointToClient(control.Parent.PointToScreen(control.Location)), control.Size); }
    private static Form Designer(string name)
    {
        Type type = TypeOf("PL." + name); var form = (Form)FormatterServices.GetUninitializedObject(type);
        var constructor = type.BaseType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
        var method = new DynamicMethod("DesignerOnly", typeof(void), new[] { typeof(object) }, type, true);
        var il = method.GetILGenerator(); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Castclass, type.BaseType); il.Emit(OpCodes.Call, constructor); il.Emit(OpCodes.Ret);
        ((Action<object>)method.CreateDelegate(typeof(Action<object>)))(form); type.GetMethod("InitializeComponent", flags).Invoke(form, null); return form;
    }
    private static void Show(Form form)
    {
        var handlers = (EventHandlerList)typeof(Component).GetProperty("Events", flags).GetValue(form, null);
        foreach (string name in new[] { "EVENT_LOAD", "EVENT_SHOWN" })
        { object key = typeof(Form).GetField(name, flags).GetValue(null); var handler = handlers[key]; if (handler != null) handlers.RemoveHandler(key, handler); }
        form.Opacity = 0; form.ShowInTaskbar = false; form.StartPosition = FormStartPosition.Manual;
        form.WindowState = FormWindowState.Normal; form.Location = new Point(-30000, -30000); form.Show(); Application.DoEvents();
    }
    private static void Apply(Form form, float points, bool spacing)
    {
        object preferences = Call("DisplayPreferences", "CreateDefaults");
        foreach (string name in new[] { "Label", "TextBox", "ComboBox", "DateTime", "Title", "Button" })
        {
            object style = preferences.GetType().GetProperty(name).GetValue(preferences, null);
            style.GetType().GetProperty("FontSize").SetValue(style, points, null);
            if (spacing) foreach (string edge in new[] { "Left", "Top", "Right", "Bottom" })
            { style.GetType().GetProperty("Margin" + edge).SetValue(style, 2, null); style.GetType().GetProperty("Padding" + edge).SetValue(style, 3, null); }
        }
        Type display = TypeOf("PetroXDisplay"); FieldInfo revision = display.GetField("revision", flags); revision.SetValue(null, (int)revision.GetValue(null) + 1);
        PropertyInfo current = display.GetProperty("Current", flags);
        if (current.GetSetMethod(true) != null) current.SetValue(null, preferences, null);
        else display.GetFields(flags).Single(field => field.FieldType == TypeOf("DisplayPreferences")).SetValue(null, preferences);
        Call("PetroXDisplay", "Apply", form);
        form.PerformLayout(); Application.DoEvents(); Call("PetroXDpi", "RefreshMetrics", form);
    }
    private static void AddField(Panel panel, string name, string text, int left, int top, int inputWidth, int labelWidth)
    {
        var input = new TextBox { Name = name, Bounds = new Rectangle(left, top, inputWidth, 24), TabIndex = panel.Controls.Count };
        var label = new Label { Name = name + "Caption", Text = text, AutoSize = false, Bounds = new Rectangle(left + inputWidth, top, labelWidth, 24) };
        panel.Controls.Add(input); panel.Controls.Add(label);
    }
    private static Form Mixed()
    {
        var form = new Form { ClientSize = new Size(1250, 420), RightToLeft = RightToLeft.Yes };
        var panel = new Panel { Name = "mixedFields", Bounds = new Rectangle(0, 0, 1220, 300), RightToLeft = RightToLeft.Yes }; form.Controls.Add(panel);
        AddField(panel, "phone", "الهاتف", 30, 20, 470, 50);
        AddField(panel, "password", "كلمة المرور", 30, 55, 470, 100);
        AddField(panel, "gender", "النوع (اختياري)", 30, 90, 470, 130);
        AddField(panel, "city", "المدينة", 930, 20, 150, 80);
        AddField(panel, "street", "الشارع", 620, 20, 230, 80);
        AddField(panel, "name", "الاسم", 620, 55, 460, 80);
        AddField(panel, "email", "البريد الإلكتروني", 620, 90, 460, 80);
        return form;
    }
    private static Rectangle Outer(Control root, string name)
    {
        Control input = Named(root, name), caption = Named(root, name + "Caption");
        Control host = Host(input);
        if (host != input)
        {
            Rectangle bounds = InForm(root, host);
            return new Rectangle(bounds.Left - host.Margin.Left, bounds.Top - host.Margin.Top, bounds.Width + host.Margin.Horizontal, bounds.Height + host.Margin.Vertical);
        }
        return Rectangle.Union(new Rectangle(input.Left - input.Margin.Left, input.Top - input.Margin.Top, input.Width + input.Margin.Horizontal, input.Height + input.Margin.Vertical),
            new Rectangle(caption.Left - caption.Margin.Left, caption.Top - caption.Margin.Top, caption.Width + caption.Margin.Horizontal, caption.Height + caption.Margin.Vertical));
    }
    private static Form TableMixed()
    {
        var form = new Form { ClientSize = new Size(1200, 400), RightToLeft = RightToLeft.Yes };
        var table = new TableLayoutPanel { Name = "mixedTable", Dock = DockStyle.Top, Height = 130, ColumnCount = 8, RowCount = 2, RightToLeft = RightToLeft.Yes };
        for (int column = 0; column < 8; column++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, column < 4 ? 120 : 100));
        for (int row = 0; row < 2; row++) table.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        Action<string, string, int, int, int> add = delegate(string name, string caption, int column, int row, int span)
        {
            var label = new Label { Name = name + "Caption", Text = caption, Dock = DockStyle.Fill };
            var input = new TextBox { Name = name, Dock = DockStyle.Fill };
            table.Controls.Add(label, column, row); table.Controls.Add(input, column + 1, row); table.SetColumnSpan(input, span);
        };
        add("tableName", "الاسم", 0, 0, 3); add("tableCity", "المدينة", 0, 1, 1); add("tableStreet", "الشارع", 2, 1, 1);
        add("tablePassword", "كلمة المرور", 4, 0, 3); add("tableEmail", "البريد الإلكتروني", 4, 1, 3);
        form.Controls.Add(table); return form;
    }
    private static Form StackedTable()
    {
        var form = new Form { ClientSize = new Size(600, 320), RightToLeft = RightToLeft.Yes };
        var table = new TableLayoutPanel { Name = "stackedTable", Dock = DockStyle.Top, Height = 160, ColumnCount = 1, RowCount = 4, RightToLeft = RightToLeft.Yes };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int row = 0; row < 4; row++) table.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        table.Controls.Add(new Label { Name = "stackNameCaption", Text = "الاسم", Dock = DockStyle.Fill }, 0, 0);
        table.Controls.Add(new TextBox { Name = "stackName", Text = "original name", Dock = DockStyle.Fill }, 0, 1);
        table.Controls.Add(new Label { Name = "stackCityCaption", Text = "المدينة", Dock = DockStyle.Fill }, 0, 2);
        table.Controls.Add(new ComboBox { Name = "stackCity", Dock = DockStyle.Fill }, 0, 3);
        form.Controls.Add(table); return form;
    }
    private static void MixedChecks(Form form, string prefix)
    {
        Control[] labels = All(form).Where(c => c.Name.EndsWith("Caption")).ToArray();
        Check(labels.Select(c => c.Width).Distinct().Count() == 1, prefix + ": colored label widths agree across both columns and the split row");
        Control[] whole = new[] { "phone", "password", "gender", "name", "email" }.Select(name => Named(form, name)).ToArray();
        Check(whole.Select(c => c.Width).Distinct().Count() == 1, prefix + ": full-row editable segments agree");
        Rectangle single = Outer(form, "name"), city = Outer(form, "city"), street = Outer(form, "street");
        Check(city.Right == single.Right && street.Left == single.Left && street.Right == city.Left, prefix + ": two fields exactly share the full column row span");
        Check(InForm(form, Named(form, "cityCaption")).Right == InForm(form, Named(form, "nameCaption")).Right && InForm(form, Named(form, "emailCaption")).Right == InForm(form, Named(form, "nameCaption")).Right,
            prefix + ": first RTL label aligns with all full-row labels");
        Check(Outer(form, "phone").Width == single.Width, prefix + ": peer columns have equal outer widths");
        Check(whole.All(c => c.Width > 0 && c.Height >= c.Padding.Vertical), prefix + ": inputs remain usable with spacing");
        Check(labels.All(c => c.Left >= 0 && c.Right <= c.Parent.ClientSize.Width), prefix + ": complete label area stays inside the field block");
        Check(InForm(form, Host(Named(form, "name"))).Top - InForm(form, Host(Named(form, "city"))).Bottom == Host(Named(form, "city")).Margin.Bottom + Host(Named(form, "name")).Margin.Top,
            prefix + ": individually framed rows retain exactly the configured small separation");
        Check(new[] { "phone", "password", "gender", "city", "street", "name", "email" }.All(name =>
            IsComposite(Host(Named(form, name))) && Named(form, name).Parent == Named(form, name + "Caption").Parent),
            prefix + ": every original native input and caption now belongs to one real composite control");
    }
    private static void Capture(Form form, string output, string name)
    {
        Control content = All(form).FirstOrDefault(c => c.Name == "petroXDisplayContent") ?? form;
        using (var bitmap = new Bitmap(content.Width, content.Height)) { content.DrawToBitmap(bitmap, content.ClientRectangle); bitmap.Save(Path.Combine(output, name + ".png")); }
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
            FieldInfo density = TypeOf("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags);
            foreach (int dpi in new[] { 96, 192 })
            {
                density.SetValue(null, dpi);
                using (Form form = Mixed())
                {
                    var originalInputs = All(form).OfType<TextBox>().ToArray();
                    var navigation = originalInputs.ToDictionary(input => input, input => new { input.TabIndex, input.Anchor });
                    int changes = 0; originalInputs[0].TextChanged += delegate { changes++; };
                    Apply(form, 9, false); Show(form); Apply(form, 9, false);
                    Check(originalInputs.All(input => All(form).Contains(input) && !input.IsDisposed), dpi + ": wrapping preserves all native editor identities");
                    Check(navigation.All(item => Host(item.Key).TabIndex == item.Value.TabIndex && Host(item.Key).Anchor == item.Value.Anchor), dpi + ": composite navigation and outer anchoring preserve original field layout");
                    originalInputs[0].Text = "value after wrapping";
                    Check(changes == 1 && originalInputs[0].Text == "value after wrapping", dpi + ": original input events and entered text remain functional");
                    originalInputs[0].Clear();
                    var initial = All(form).Where(c => c is TextBox || c is Label).ToDictionary(c => c, c => c.Bounds);
                    foreach (float points in new[] { 9f, 18f, 7f, 9f }) { Apply(form, points, false); MixedChecks(form, dpi + "/" + points); }
                    Check(initial.All(p => p.Key.Bounds == p.Value), dpi + ": repeated font resets restore column geometry");
                    if (dpi == 96) Capture(form, output, "mixed-columns-default");
                    Apply(form, 18, true); MixedChecks(form, dpi + "/spacing");
                    if (dpi == 96) Capture(form, output, "mixed-columns-spacing");
                }
                using (Form form = Designer("frm_accounts"))
                {
                    Show(form);
                    Dictionary<Control, Rectangle> baseline = null;
                    foreach (float points in new[] { 9f, 18f, 9f })
                    {
                        Apply(form, points, false);
                        var labels = new[] { "label13", "label11", "label14", "label1", "label7" }.Select(name => Named(form, name)).ToArray();
                        var inputs = new[] { "cmb_g_accounts", "txt_acco_name", "txt_acco_id", "cmb_acco_type", "cmb_acco_refrences" }.Select(name => Named(form, name)).ToArray();
                        Check(labels.Select(c => c.Width).Distinct().Count() == 1, "accounts " + dpi + "/" + points + ": five labels use the widest caption");
                        Check(inputs.Select(c => c.Width).Distinct().Count() == 1, "accounts " + dpi + "/" + points + ": five input widths agree");
                        Check(labels.Select(c => InForm(form, c).Right).Distinct().Count() == 1, "accounts " + dpi + "/" + points + ": five colored label ends align");
                        Check(!Named(form, "groupBox2").Bounds.IntersectsWith(Named(form, "groupBox4").Bounds), "accounts " + dpi + "/" + points + ": field block never overlays the original button block");
                        if (baseline == null) baseline = inputs.Select(Host).Distinct().ToDictionary(c => c, c => c.Bounds);
                        else if (points == 9) Check(baseline.All(item => item.Key.Bounds == item.Value), "accounts " + dpi + ": font reset restores exact composite bounds");
                    }
                    if (dpi == 96) Capture(form, output, "accounts-columns");
                }
                using (Form form = Designer("frm_Users"))
                {
                    Show(form);
                    foreach (float points in new[] { 9f, 18f, 9f })
                    {
                        Apply(form, points, false);
                        Control[] labels = new[] { "label1", "label5", "label4", "label7", "label8" }.Select(name => Named(form, name)).ToArray();
                        Control[] inputs = new[] { "cmb_PermGroup", "txt_UserName", "txt_notes", "cmb_UserGroup", "cmb_UserStatu" }.Select(name => Named(form, name)).ToArray();
                        Check(labels.Select(c => c.Width).Distinct().Count() == 1, "users " + dpi + "/" + points + ": peer column caption widths agree");
                        Check(inputs.Select(c => c.Width).Distinct().Count() == 1, "users " + dpi + "/" + points + ": peer column input widths agree including multiline notes");
                    }
                    if (dpi == 96) Capture(form, output, "users-columns");
                }
                using (Form form = TableMixed())
                {
                    Apply(form, 9, false); Show(form);
                    TableLayoutPanel table = (TableLayoutPanel)Named(form, "mixedTable");
                    var cells = table.Controls.Cast<Control>().ToDictionary(c => c, c => new[] { table.GetRow(c), table.GetColumn(c), table.GetRowSpan(c), table.GetColumnSpan(c) });
                    Check(table.GetColumn(Host(Named(form, "tableName"))) == 0 && table.GetColumnSpan(Host(Named(form, "tableName"))) == 4
                        && table.GetColumn(Host(Named(form, "tableStreet"))) == 2 && table.GetColumnSpan(Host(Named(form, "tableStreet"))) == 2,
                        "table " + dpi + ": composite wrappers occupy exactly the union of original label/input cells");
                    foreach (float points in new[] { 9f, 18f, 9f })
                    {
                        Apply(form, points, false);
                        Check(All(form).Where(c => c.Name.EndsWith("Caption")).Select(c => c.Width).Distinct().Count() == 1, "table " + dpi + "/" + points + ": primary and split captions agree");
                        Check(Named(form, "tableName").Width == Named(form, "tablePassword").Width && Named(form, "tableEmail").Width == Named(form, "tablePassword").Width,
                            "table " + dpi + "/" + points + ": full span input widths agree (" + Named(form, "tableName").Width + ", " + Named(form, "tablePassword").Width + ", " + Named(form, "tableEmail").Width + "; hosts " + Host(Named(form, "tableName")).Bounds + ", " + Host(Named(form, "tablePassword")).Bounds + ")");
                        if (points <= 9f) Check(new[] { "tableName", "tableCity", "tableStreet", "tablePassword", "tableEmail" }.All(name => table.ClientRectangle.Contains(Host(Named(form, name)).Bounds)),
                            "table " + dpi + "/" + points + ": default-font peer field bands remain within the stretched table");
                        Check(cells.All(p => new[] { table.GetRow(p.Key), table.GetColumn(p.Key), table.GetRowSpan(p.Key), table.GetColumnSpan(p.Key) }.SequenceEqual(p.Value)),
                            "table " + dpi + "/" + points + ": designer row, column and span membership retained");
                    }
                    if (dpi == 96) Capture(form, output, "table-mixed-columns");
                }
                using (Form form = Designer("frm_RecivingFound"))
                {
                    Show(form);
                    foreach (float points in new[] { 9f, 18f, 9f })
                    {
                        Apply(form, points, false);
                        foreach (var group in All(form).Where(IsComposite).GroupBy(control => control.Parent))
                        {
                            Control[] wrappers = group.Where(control => control.Visible).ToArray();
                            Check(!wrappers.Where((control, index) => wrappers.Skip(index + 1).Any(other => control.Bounds.IntersectsWith(other.Bounds))).Any(),
                                "receipt " + dpi + "/" + points + ": original field composites never overlap inside " + group.Key.Name + ": " + string.Join(", ", wrappers.Where((control, index) => wrappers.Skip(index + 1).Any(other => control.Bounds.IntersectsWith(other.Bounds))).Select(control => control.Name + control.Bounds)));
                        }
                    }
                    if (dpi == 96) Capture(form, output, "receipt-columns");
                }
                using (Form form = StackedTable())
                {
                    Control originalName = Named(form, "stackName"), originalCity = Named(form, "stackCity");
                    Apply(form, 9, false); Show(form);
                    var table = (TableLayoutPanel)Named(form, "stackedTable");
                    Check(Host(originalName) != originalName && Host(originalCity) != originalCity && originalName.Text == "original name", "stacked " + dpi + ": original stacked inputs are adopted intact by real composite types");
                    Check(table.GetRow(Host(originalName)) == 0 && table.GetRowSpan(Host(originalName)) == 2 && table.GetRow(Host(originalCity)) == 2 && table.GetRowSpan(Host(originalCity)) == 2,
                        "stacked " + dpi + ": wrapper consumes the original caption/input row span exactly");
                    Check(InForm(form, originalName).Right <= InForm(form, Named(form, "stackNameCaption")).Left,
                        "stacked " + dpi + ": converted stacked caption is shown on the RTL side of its editor");
                    if (dpi == 96) Capture(form, output, "stacked-table-columns");
                }
            }
            File.WriteAllText(Path.Combine(output, "field-column-results.json"), "{\"Passed\":" + passed + ",\"Failed\":0,\"DatabaseAccess\":false}");
            Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
