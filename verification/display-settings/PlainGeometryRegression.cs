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
using Label = System.Windows.Forms.Label;

internal static class PlainGeometryRegression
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
    private static object Preferences(float points)
    {
        object preferences = Call(ProductType("DisplayPreferences"), "CreateDefaults");
        foreach (string category in new[] { "Label", "TextBox", "ComboBox", "DateTime", "Title", "Button", "GridHeader", "GridCell" })
        {
            object style = preferences.GetType().GetProperty(category).GetValue(preferences, null);
            style.GetType().GetProperty("FontSize").SetValue(style, points, null);
        }
        return preferences;
    }
    private static void Apply(Form form, float points)
    {
        var type = ProductType("PetroXDisplay");
        var revision = type.GetField("revision", flags); revision.SetValue(null, (int)revision.GetValue(null) + 1);
        var property = type.GetProperty("Current", flags);
        if (property.GetSetMethod(true) != null) property.SetValue(null, Preferences(points), null);
        else type.GetFields(flags).Single(field => field.FieldType == ProductType("DisplayPreferences")).SetValue(null, Preferences(points));
        Call(type, "Apply", form);
        form.PerformLayout(); Application.DoEvents(); Call(ProductType("PetroXDpi"), "RefreshMetrics", form);
    }
    private static Control Named(Form form, string name)
    { return Controls(form).Single(control => control.Name == name); }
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
    private static string[][] Pairs(string name)
    {
        if (name == "frm_Users") return new[] { new[] { "cmb_PermGroup", "label1" }, new[] { "txt_UserName", "label5" }, new[] { "txt_notes", "label4" }, new[] { "cmb_UserGroup", "label7" }, new[] { "cmb_UserStatu", "label8" } };
        if (name == "frm_UsersGroups") return new[] { new[] { "txt_Group", "label5" }, new[] { "txt_notes", "label7" } };
        if (name == "frmDailySalesPayment") return new[] { new[] { "txtInvoiceTotal", "labelInvoiceTotal" }, new[] { "cmbDifferenceAccount", "labelDifferenceAccount" } };
        return new[] { new[] { "txt_newPassword", "label1" }, new[] { "txt_com_password", "label2" } };
    }
    private static void CheckRows(Form form, string name, string prefix)
    {
        foreach (string[] pair in Pairs(name))
        {
            Control input = Named(form, pair[0]), label = Named(form, pair[1]);
            Check((bool)Call(ProductType("PetroXCompactFields"), "IsPaired", input), prefix + ": original caption pairs with " + pair[0]
                + ": " + Call(ProductType("PetroXDpi"), "OriginalBounds", input) + "/" + Call(ProductType("PetroXDpi"), "OriginalBounds", label));
            Check(input.Top == label.Top && Math.Abs(input.Height - label.Height) <= 1,
                prefix + ": paired caption and input align for " + pair[0] + ": " + input.Bounds + "/" + label.Bounds);
            Check(input.Margin.Left == 0 && input.Margin.Right == 0 && input.Margin.Top > 0 && input.Margin.Top == input.Margin.Bottom && input.Padding == Padding.Empty
                && label.Margin == input.Margin && label.Padding == Padding.Empty,
                prefix + ": original field retains configured exterior row separation and zero interior padding for " + pair[0]);
        }
        if (name == "frm_Users")
        {
            Control first = Named(form, "cmb_PermGroup"), firstRight = Named(form, "txt_UserName"), second = Named(form, "cmb_UserGroup"), third = Named(form, "cmb_UserStatu");
            Check(first.Top == firstRight.Top && second.Top == Named(form, "txt_notes").Top,
                prefix + ": original two-column row membership retained");
            Check(second.Top == first.Top + Math.Max(first.Height, firstRight.Height) + first.Margin.Bottom + second.Margin.Top
                && third.Top == second.Bottom + second.Margin.Bottom + third.Margin.Top,
                prefix + ": three original rows have only the configured exterior separation");
        }
        else if (name == "frm_UsersGroups")
            Check(Named(form, "txt_notes").Top == Named(form, "txt_Group").Bottom + Named(form, "txt_Group").Margin.Bottom + Named(form, "txt_notes").Margin.Top,
                prefix + ": original name and notes rows have the configured exterior separation");
        else if (name == "frmDailySalesPayment")
        {
            Check(Named(form, "labelTitle").Bottom + Named(form, "labelTitle").Margin.Bottom + Named(form, "txtInvoiceTotal").Margin.Top == Named(form, "txtInvoiceTotal").Top,
                prefix + ": original title stays above the invoice row with configured margins");
            Check(Named(form, "labelEntryHint").Top == Named(form, "txtInvoiceTotal").Top,
                prefix + ": original hint retains invoice row membership");
            Check(Named(form, "btnSave").Top == Named(form, "btnCancel").Top && Named(form, "btnSave").Top >= Named(form, "labelValidation").Bottom,
                prefix + ": original bottom button row remains below validation text");
        }
        else
            Check(Named(form, "txt_com_password").Top == Named(form, "txt_newPassword").Bottom + Named(form, "txt_newPassword").Margin.Bottom + Named(form, "txt_com_password").Margin.Top,
                prefix + ": password rows have only configured exterior separation");
    }

    private static void CheckHorizontal(Form form, string name, string prefix, int density)
    {
        float rasterDpi;
        using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero)) rasterDpi = graphics.DpiX;
        var fieldBounds = new List<KeyValuePair<Control, Rectangle>>();
        foreach (string[] pair in Pairs(name))
        {
            Control input = Named(form, pair[0]), label = Named(form, pair[1]);
            int textWidth = (int)Math.Ceiling(TextRenderer.MeasureText(label.Text, label.Font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width * density / rasterDpi);
            Check(label.Width >= textWidth + 1, prefix + ": full caption fits without wrapping for " + pair[0]);
            Check(label.Left == input.Right || input.Left == label.Right,
                prefix + ": caption and input share one adjoining field boundary for " + pair[0]);
            Check(input.Width > 0 && input.Right <= input.Parent.ClientSize.Width && label.Right <= label.Parent.ClientSize.Width,
                prefix + ": full field remains inside its available content for " + pair[0]);
            fieldBounds.Add(new KeyValuePair<Control, Rectangle>(input.Parent, Rectangle.Union(input.Bounds, label.Bounds)));
        }
        Check(!fieldBounds.Where((bounds, index) => fieldBounds.Skip(index + 1).Any(other => bounds.Key == other.Key && bounds.Value.IntersectsWith(other.Value))).Any(),
            prefix + ": original neighboring field columns never overlap");
        foreach (var group in Controls(form).OfType<Button>().GroupBy(button => button.Parent))
        {
            var buttons = group.ToArray();
            Check(!buttons.Where((button, index) => buttons.Skip(index + 1).Any(other => button.Bounds.IntersectsWith(other.Bounds))).Any(),
                prefix + ": neighboring buttons never overlap in " + group.Key.Name);
            Check(buttons.All(button => button.Width >= button.MinimumSize.Width && button.Left >= 0 && button.Right <= button.Parent.ClientSize.Width),
                prefix + ": complete button text and icon remain reachable in " + group.Key.Name);
        }
        if (name == "frmDailySalesPayment")
        {
            Control hint = Named(form, "labelEntryHint");
            Rectangle original = (Rectangle)Call(ProductType("PetroXDpi"), "OriginalBounds", hint);
            using (var font = new Font(hint.Font.FontFamily, hint.Font.SizeInPoints * density / rasterDpi, hint.Font.Style))
                Check(hint.Width == original.Width && hint.Height >= TextRenderer.MeasureText(hint.Text, font,
                    new Size(hint.Width, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height,
                    prefix + ": paragraph hint wraps at its original width with a measured readable height");
        }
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
            var dpi = ProductType("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags);
            foreach (int density in new[] { 96, 120, 144, 192 })
            foreach (string name in new[] { "frm_Users", "frm_UsersGroups", "frmDailySalesPayment", "newPassword" })
            {
                dpi.SetValue(null, density);
                using (var form = Designer(name))
                {
                    var original = Controls(form).ToArray();
                    var fields = Pairs(name).SelectMany(pair => pair).Select(field => Named(form, field)).ToArray();
                    var originalMembership = fields.ToDictionary(control => control, control => new { control.Parent, control.TabIndex, control.Anchor, control.Dock });
                    var multilineHeights = fields.OfType<TextBoxBase>().Where(text => text.Multiline).ToDictionary(text => text, text => text.Height);
                    Apply(form, 9);
                    ShowWithoutDatabase(form); Apply(form, 9);
                    var baseline = fields.ToDictionary(control => control, control => new[] { control.Top, control.Height });
                    var horizontalBaseline = fields.Concat(original.OfType<Button>()).Distinct()
                        .ToDictionary(control => control, control => new[] { control.Left, control.Width });
                    foreach (float points in new[] { 7f, 9f, 18f, 9f, 18f, 7f, 9f })
                    {
                        Apply(form, points);
                        string prefix = name + " " + density + " dpi / " + points + " pt";
                        CheckRows(form, name, prefix);
                        CheckHorizontal(form, name, prefix, density);
                        Check(original.All(control => !control.IsDisposed && Controls(form).Contains(control)), prefix + ": all original controls retain identity");
                        Check(originalMembership.All(pair => pair.Key.TabIndex == pair.Value.TabIndex && pair.Key.Anchor == pair.Value.Anchor && pair.Key.Dock == pair.Value.Dock
                            && (pair.Key.Parent == pair.Value.Parent || pair.Value.Parent == form && pair.Key.Parent.Name == "petroXDisplayContent")),
                            prefix + ": field parents, focus order, anchors and docking retained");
                        Check(fields.Where(control => control is TextBoxBase || control is ComboBox || control is DateTimePicker).All(control => Math.Abs(control.Font.SizeInPoints - points) < .02),
                            prefix + ": configured font points retained");
                        Check(multilineHeights.All(pair => pair.Key.Height >= pair.Value * (form.AutoScaleMode == AutoScaleMode.Dpi ? 1f : density / 96f) - 2),
                            prefix + ": multiline input retains its original readable height");
                        if (points == 9)
                        {
                            Check(baseline.All(pair => Math.Abs(pair.Key.Top - pair.Value[0]) <= 1 && Math.Abs(pair.Key.Height - pair.Value[1]) <= 1),
                                prefix + ": repeated font resets recover absolute compact geometry: " + string.Join(", ", baseline.Where(pair => Math.Abs(pair.Key.Top - pair.Value[0]) > 1 || Math.Abs(pair.Key.Height - pair.Value[1]) > 1)
                                    .Select(pair => pair.Key.Name + " " + pair.Value[0] + "/" + pair.Value[1] + " -> " + pair.Key.Top + "/" + pair.Key.Height)));
                            Check(horizontalBaseline.All(pair => pair.Key.Left == pair.Value[0] && pair.Key.Width == pair.Value[1]),
                                prefix + ": font resets recover the original compact column and button widths");
                        }
                        if (density == 96 && (points == 9 || points == 18))
                        {
                            Control content = form.Controls.Cast<Control>().FirstOrDefault(control => control.Name == "petroXDisplayContent") ?? form;
                            using (var image = new Bitmap(content.Width, content.Height))
                            { content.DrawToBitmap(image, content.ClientRectangle); image.Save(Path.Combine(output, name + "-plain-" + points + "pt.png")); }
                        }
                    }
                    foreach (var table in Controls(form).OfType<TableLayoutPanel>())
                    foreach (Control grid in table.Controls.Cast<Control>().Where(control => control is DataGridView || Controls(control).Any(child => child is DataGridView)))
                        Check(table.RowStyles[table.GetRow(grid)].SizeType == SizeType.Percent, name + " " + density + ": data region receives remaining table area");
                }
            }
            dpi.SetValue(null, 96);
            using (var form = new Form { ClientSize = new Size(600, 400), RightToLeft = RightToLeft.Yes })
            {
                var grid = new DataGridView { Name = "remainingGrid", Dock = DockStyle.Fill };
                var panel = new Panel { Name = "inputPanel", Dock = DockStyle.Top, Height = 180 };
                var label = new Label { Name = "caption", Text = "Account", Bounds = new Rectangle(430, 20, 100, 20) };
                var input = new TextBox { Name = "account", Bounds = new Rectangle(20, 20, 400, 26) };
                panel.Controls.Add(label); panel.Controls.Add(input); form.Controls.Add(grid); form.Controls.Add(panel);
                Apply(form, 9);
                Check(panel.Height <= input.Height + input.Margin.Vertical + 1 && grid.Height >= form.ClientSize.Height - panel.Height - 1,
                    "plain docked top panel releases its old padding to the fill grid");
                int compact = panel.Height; Apply(form, 18); Apply(form, 9);
                Check(panel.Height == compact && input.Top == input.Margin.Top && label.Top == label.Margin.Top, "plain docked panel font reset is stable");
            }
            using (var form = new Form { ClientSize = new Size(600, 400), RightToLeft = RightToLeft.Yes })
            {
                var panel = new Panel { Name = "stackedInputPanel", Dock = DockStyle.Top, Height = 140 };
                var label = new Label { Name = "aboveCaption", Text = "Account", Bounds = new Rectangle(20, 20, 400, 20) };
                var input = new TextBox { Name = "account", Bounds = new Rectangle(20, 44, 400, 26) };
                panel.Controls.Add(label); panel.Controls.Add(input); form.Controls.Add(panel);
                foreach (float points in new[] { 9f, 18f, 9f })
                {
                    Apply(form, points);
                    Check((bool)Call(ProductType("PetroXCompactFields"), "IsPaired", input)
                        && label.Top == label.Margin.Top && input.Top == label.Bottom + label.Margin.Bottom + input.Margin.Top && panel.Height == input.Bottom + input.Margin.Bottom,
                        "above-caption field retains its original vertical order and configured margins at " + points + " pt");
                }
            }
            using (var form = new Form { ClientSize = new Size(600, 400), RightToLeft = RightToLeft.Yes })
            {
                var panel = new Panel { Name = "arbitraryCanvas", Dock = DockStyle.Fill };
                var picture = new PictureBox { Name = "logo", Bounds = new Rectangle(10, 10, 100, 60) };
                var label = new Label { Name = "caption", Text = "Account", Bounds = new Rectangle(430, 100, 100, 20) };
                var input = new TextBox { Name = "account", Bounds = new Rectangle(20, 100, 400, 26) };
                panel.Controls.Add(picture); panel.Controls.Add(label); panel.Controls.Add(input); form.Controls.Add(panel);
                Apply(form, 9);
                Check(picture.Bounds == new Rectangle(10, 10, 100, 60) && input.Top == 100 && label.Top == 100,
                    "plain geometry leaves a mixed logo canvas at its original row positions");
            }
            File.WriteAllText(Path.Combine(output, "plain-geometry-results.json"), new JavaScriptSerializer().Serialize(new { Passed = checks.Count, Failed = 0, Checks = checks, DatabaseAccess = false, UserSettingsModified = false, Dpi = new[] { 96, 120, 144, 192 }, FontPoints = new[] { 7, 9, 18 } }));
            Console.WriteLine("Passed=" + checks.Count + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
