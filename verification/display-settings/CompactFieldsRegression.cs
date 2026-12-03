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

internal static class CompactFieldsRegression
{
    private static Assembly product;
    private static string output;
    private static int passed;
    private static readonly BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Type ProductType(string name) { return product.GetType("Station_System." + name, true); }
    private static object Call(Type type, string name, params object[] values)
    { return type.GetMethods(all).Single(m => m.Name == name && m.GetParameters().Length == values.Length).Invoke(null, values); }
    private static void Check(bool value, string name) { if (!value) throw new Exception(name); passed++; }
    private static IEnumerable<Control> Descendants(Control root)
    { yield return root; foreach (Control child in root.Controls) foreach (Control item in Descendants(child)) yield return item; }
    private static Control Named(Form form, string name) { return Descendants(form).Single(c => c.Name == name); }
    private static Form Designer(string name)
    {
        Type type = ProductType("PL." + name);
        var form = (Form)FormatterServices.GetUninitializedObject(type);
        var constructor = type.BaseType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
        var method = new DynamicMethod("InitializeBaseWithoutDatabase", typeof(void), new[] { typeof(object) }, type, true);
        var il = method.GetILGenerator(); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Castclass, type.BaseType); il.Emit(OpCodes.Call, constructor); il.Emit(OpCodes.Ret);
        ((Action<object>)method.CreateDelegate(typeof(Action<object>)))(form);
        type.GetMethod("InitializeComponent", all).Invoke(form, null);
        var events = (EventHandlerList)typeof(Component).GetProperty("Events", all).GetValue(form, null);
        foreach (string keyName in new[] { "EVENT_LOAD", "EVENT_SHOWN" })
        { object key = typeof(Form).GetField(keyName, all).GetValue(null); Delegate handler = events[key]; if (handler != null) events.RemoveHandler(key, handler); }
        return form;
    }
    private static object Defaults()
    { return Call(ProductType("DisplayPreferences"), "CreateDefaults"); }
    private static void UsePreferences(object preferences)
    {
        Type display = ProductType("PetroXDisplay"); display.GetField("current", all).SetValue(null, preferences);
        var revision = display.GetField("revision", all); revision.SetValue(null, (int)revision.GetValue(null) + 1);
    }
    private static bool Paired(Control control) { return (bool)Call(ProductType("PetroXCompactFields"), "IsPaired", control); }
    private static void Capture(Form form, string file)
    {
        // Match BaseForm.BeforeDisplayLoad: native controls receive the compact
        // border policy before their first focus/paint cycle.
        Call(ProductType("PetroXDisplay"), "Apply", form);
        form.Opacity = 0; form.ShowInTaskbar = false; form.Show(); Application.DoEvents();
        Call(ProductType("PetroXDisplay"), "Apply", form); form.PerformLayout(); Application.DoEvents();
        using (var bitmap = new Bitmap(form.Width, form.Height)) { form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size)); bitmap.Save(Path.Combine(output, file)); }
    }
    private static void Synthetic()
    {
        using (var form = new Form { ClientSize = new Size(720, 220), RightToLeft = RightToLeft.Yes, RightToLeftLayout = true, Font = new Font("Segoe UI", 9f) })
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Top, Height = 145, ColumnCount = 6, RowCount = 5, RightToLeft = RightToLeft.Yes, Margin = Padding.Empty };
            foreach (int width in new[] { 100, 100, 100, 90, 180, 100 }) table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, width));
            for (int row = 0; row < 5; row++) table.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
            var invoiceLabel = new Label { Text = "رقم الفاتورة", Dock = DockStyle.Fill };
            var number = new TextBox { Text = "123", Dock = DockStyle.Fill };
            var shift = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill }; shift.Items.Add("الوردية"); shift.SelectedIndex = 0;
            var dateLabel = new Label { Text = "التاريخ", Dock = DockStyle.Fill };
            var date = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Fill };
            var totalLabel = new Label { Text = "الإجمالي", Dock = DockStyle.Fill };
            var total = new TextBox { Text = "1250", Dock = DockStyle.Fill };
            var diagnostic = new Label { Text = "رسالة حالة مستقلة", Dock = DockStyle.Fill };
            var noteLabel = new Label { Text = "ملاحظات", Dock = DockStyle.Fill };
            var note = new TextBox { Text = "سطر أول\r\nسطر ثان", Multiline = true, Dock = DockStyle.Fill };
            table.Controls.Add(invoiceLabel, 0, 0); table.Controls.Add(number, 1, 0); table.Controls.Add(shift, 2, 0); table.Controls.Add(dateLabel, 3, 0); table.Controls.Add(date, 4, 0);
            table.Controls.Add(totalLabel, 0, 1); table.Controls.Add(total, 1, 1); table.SetColumnSpan(total, 2); table.Controls.Add(diagnostic, 0, 2); table.SetColumnSpan(diagnostic, 4); form.Controls.Add(table);
            table.Controls.Add(noteLabel, 3, 3); table.Controls.Add(note, 4, 3); table.SetRowSpan(note, 2);
            Control[] originals = table.Controls.Cast<Control>().ToArray();
            Call(ProductType("PetroXDisplay"), "Apply", form);
            Check(originals.All(c => c.Parent == table) && table.Controls.Count == originals.Length, "Compact engine keeps original control identities and parents");
            Check(table.ColumnCount == 6 && table.RowCount == 5 && table.GetColumnSpan(total) == 2, "Compact engine preserves rows, columns and total span");
            Check(Paired(note) && Paired(noteLabel) && table.GetRowSpan(note) == 2 && table.GetRowSpan(noteLabel) == 1, "Multiline field gets a shared frame without changing original row spans");
            Check(Paired(invoiceLabel) && Paired(number) && Paired(shift) && Paired(date) && Paired(total), "Adjacent invoice and shift join one labeled field while other fields remain independent");
            Check(!(bool)Call(ProductType("PetroXCompactFields"), "IsAssociatedLabel", diagnostic) && !Paired(diagnostic), "Spanning standalone status label is not associated with nearby inputs");
            Check(number.BorderStyle == BorderStyle.None && total.BorderStyle == BorderStyle.None, "Paired text inputs lose their inner native frame");
            Check(originals.Where(Paired).All(c => c.Margin == new Padding(0, 1, 0, 1) && c.Padding == Padding.Empty), "Unified fields retain the configured small exterior separation and zero interior padding");
            Capture(form, "compact-synthetic.png");
            Check(number.Text == "123" && shift.SelectedIndex == 0 && total.Text == "1250", "Style and frame refresh preserve entered values and selections");
            var parentBefore = number.Parent; number.Text = "456"; Check(number.Text == "456" && number.Parent == parentBefore, "Original input continues accepting value changes");
            form.Close();
        }
    }
    private static void RealForms()
    {
        foreach (string name in new[] { "frm_RecivingFound", "frmDailySalse3", "frmBuies" })
        {
            using (Form form = Designer(name))
            {
                form.WindowState = FormWindowState.Normal; form.ClientSize = new Size(1180, 660);
                var originals = Descendants(form).ToDictionary(c => c, c => c.Parent);
                var tablePositions = Descendants(form).OfType<TableLayoutPanel>().ToDictionary(t => t,
                    t => t.Controls.Cast<Control>().ToDictionary(c => c, c => new[] { t.GetColumn(c), t.GetRow(c), t.GetColumnSpan(c), t.GetRowSpan(c) }));
                Capture(form, "compact-" + name + ".png");
                var moved = originals.Where(pair => pair.Key.Parent != pair.Value && !(pair.Value == form && pair.Key.Parent != null && pair.Key.Parent.Name == "petroXDisplayContent")).Select(pair => pair.Key.GetType().Name + ":" + pair.Key.Name + " " + (pair.Value == null ? "null" : pair.Value.Name) + " => " + (pair.Key.Parent == null ? "null" : pair.Key.Parent.Name)).ToArray();
                if (moved.Length > 0) Console.WriteLine(string.Join("\r\n", moved));
                Check(moved.Length == 0, name + " business controls remain under their original parents");
                Check(tablePositions.All(pair => pair.Value.All(position => new[] { pair.Key.GetColumn(position.Key), pair.Key.GetRow(position.Key), pair.Key.GetColumnSpan(position.Key), pair.Key.GetRowSpan(position.Key) }.SequenceEqual(position.Value))), name + " cell positions and spans are unchanged");
                Check(Descendants(form).Count(Paired) >= 10, name + " labeled entry controls use compact field frames");
                Check(Descendants(form).Where(Paired).All(c =>
                {
                    var property = c.GetType().GetProperty("FocusHighlightEnabled");
                    return property == null || !(bool)property.GetValue(c, null);
                }), name + " paired controls do not paint an inner focus-highlight frame");
                if (name == "frm_RecivingFound")
                {
                    Control branch = Named(form, "cmb_branch"); branch.Focus(); Application.DoEvents();
                    using (var inputBitmap = new Bitmap(branch.Width, branch.Height))
                    {
                        branch.DrawToBitmap(inputBitmap, new Rectangle(Point.Empty, branch.Size));
                        Color center = inputBitmap.GetPixel(branch.Width / 2, branch.Height / 2);
                        Check(center.ToArgb() == branch.BackColor.ToArgb(), "Focused editable combo has one uniform background instead of an inset white edit box");
                    }
                    using (var bitmap = new Bitmap(form.Width, form.Height))
                    { form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size)); bitmap.Save(Path.Combine(output, "compact-" + name + ".png")); }
                }
                if (name == "frmDailySalse3")
                {
                    var table = (TableLayoutPanel)Named(form, "tableLayoutPanel1");
                    Control number = Named(form, "txtBillNumber"), shift = Named(form, "cmbTime"), total = Named(form, "txtAllAmount");
                    Check(Paired(number) && Paired(shift) && Paired(total), "Real quick sale groups invoice and shift with the labeled total row");
                    Check(table.GetColumnSpan(total) == 2 && total.Width == number.Width + shift.Width, "Total row fills precisely the combined invoice and shift width");
                }
                form.Close();
            }
        }
    }
    private static void Preview()
    {
        object original = ProductType("PetroXDisplay").GetProperty("Current", all).GetValue(null, null);
        object draft = Defaults();
        object labelStyle = draft.GetType().GetProperty("Label").GetValue(draft, null);
        labelStyle.GetType().GetProperty("BackArgb").SetValue(labelStyle, Color.Coral.ToArgb(), null);
        labelStyle.GetType().GetProperty("ForeArgb").SetValue(labelStyle, Color.DarkBlue.ToArgb(), null);
        draft.GetType().GetProperty("FieldBorderArgb").SetValue(draft, Color.Black.ToArgb(), null);
        using (var table = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, RightToLeft = RightToLeft.No, Size = new Size(360, 32) })
        {
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65)); table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            var input = new TextBox { Dock = DockStyle.Fill, Text = "معاينة" };
            var label = new Label { Dock = DockStyle.Fill, Text = "الحقل" };
            table.Controls.Add(input, 0, 0); table.Controls.Add(label, 1, 0);
            Call(ProductType("PetroXCompactFields"), "ApplyPreview", table, label, input, draft);
            Call(ProductType("PetroXCompactFields"), "Refresh", table);
            Check(label.BackColor.ToArgb() == Color.Coral.ToArgb() && label.ForeColor.ToArgb() == Color.DarkBlue.ToArgb(), "Unified preview uses unsaved draft label colors");
            Check(Paired(label) && Paired(input) && input.BorderStyle == BorderStyle.None, "LTR live preview uses same compact frame engine");
            Check(ReferenceEquals(original, ProductType("PetroXDisplay").GetProperty("Current", all).GetValue(null, null)), "Preview changes never replace global saved preferences");
            table.BackColor = Color.AliceBlue;
            labelStyle.GetType().GetProperty("BackArgb").SetValue(labelStyle, Color.Transparent.ToArgb(), null);
            Call(ProductType("PetroXCompactFields"), "ApplyPreview", table, label, input, draft);
            table.CreateControl(); table.PerformLayout();
            Check(label.BackColor.ToArgb() == table.BackColor.ToArgb(), "Transparent field label uses its parent background rather than replacing the chosen setting with mint");
            using (var bitmap = new Bitmap(label.Width, label.Height))
            {
                label.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                Check(bitmap.GetPixel(3, 3).ToArgb() == Color.AliceBlue.ToArgb(), "Transparent field label paints the requested parent surface inside its frame");
            }
        }
    }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]); output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        { string stem = Path.Combine(runtime, new AssemblyName(e.Name).Name); return File.Exists(stem + ".dll") ? Assembly.LoadFrom(stem + ".dll") : File.Exists(stem + ".exe") ? Assembly.LoadFrom(stem + ".exe") : null; };
        product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe")); Application.EnableVisualStyles(); UsePreferences(Defaults());
        try { Synthetic(); RealForms(); Preview(); File.WriteAllText(Path.Combine(output, "compact-fields-results.txt"), "Passed=" + passed + " Failed=0 DatabaseAccess=False\r\n"); Console.WriteLine("Passed=" + passed + " Failed=0 DatabaseAccess=False"); return 0; }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
