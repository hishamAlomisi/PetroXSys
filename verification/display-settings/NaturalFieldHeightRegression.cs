using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class NaturalFieldHeightRegression
{
    private static Assembly product;
    private static int passed;
    private static readonly BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Type TypeOf(string name) { return product.GetType("Station_System." + name, true); }
    private static object Call(string type, string method, params object[] args)
    { return TypeOf(type).GetMethods(flags).Single(item => item.Name == method && item.GetParameters().Length == args.Length).Invoke(null, args); }
    private static void Check(bool value, string message)
    { if (!value) throw new InvalidOperationException(message); passed++; }
    private static IEnumerable<Control> All(Control root)
    { foreach (Control child in root.Controls) { yield return child; foreach (Control nested in All(child)) yield return nested; } }
    private static Control Named(Control root, string name) { return All(root).Single(item => item.Name == name); }
    private static bool Composite(Control item)
    { for (Type type = item.GetType(); type != null; type = type.BaseType) if (type.Name == "PetroXLabeledField") return true; return false; }
    private static Control Field(Control input)
    { for (Control parent = input.Parent; parent != null; parent = parent.Parent) if (Composite(parent)) return parent; return input; }
    private static bool Multiline(Control field)
    { return All(field).OfType<TextBoxBase>().Any(input => input.Multiline); }
    private static Form Designer(string name)
    {
        Type type = TypeOf("PL." + name); var form = (Form)FormatterServices.GetUninitializedObject(type);
        var constructor = type.BaseType.GetConstructor(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null);
        var method = new DynamicMethod("DesignerOnly", typeof(void), new[] { typeof(object) }, type, true);
        var il = method.GetILGenerator(); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Castclass, type.BaseType); il.Emit(OpCodes.Call, constructor); il.Emit(OpCodes.Ret);
        ((Action<object>)method.CreateDelegate(typeof(Action<object>)))(form);
        type.GetMethod("InitializeComponent", flags).Invoke(form, null); return form;
    }
    private static void Show(Form form)
    {
        var handlers = (EventHandlerList)typeof(Component).GetProperty("Events", flags).GetValue(form, null);
        foreach (string name in new[] { "EVENT_LOAD", "EVENT_SHOWN" })
        { object key = typeof(Form).GetField(name, flags).GetValue(null); var handler = handlers[key]; if (handler != null) handlers.RemoveHandler(key, handler); }
        form.Opacity = 0; form.ShowInTaskbar = false; form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(-30000, -30000); form.Show(); Application.DoEvents();
    }
    private static void Apply(Form form, float points)
    {
        object prefs = Call("DisplayPreferences", "CreateDefaults");
        foreach (string category in new[] { "Label", "TextBox", "ComboBox", "DateTime", "Title", "Button" })
        { object style = prefs.GetType().GetProperty(category).GetValue(prefs, null); style.GetType().GetProperty("FontSize").SetValue(style, points, null); }
        Type display = TypeOf("PetroXDisplay");
        display.GetField("current", flags).SetValue(null, prefs);
        FieldInfo revision = display.GetField("revision", flags); revision.SetValue(null, (int)revision.GetValue(null) + 1);
        Call("PetroXDisplay", "Apply", form); form.PerformLayout(); Application.DoEvents(); Call("PetroXDpi", "RefreshMetrics", form); Application.DoEvents();
    }
    private static void NaturalFields(Form form, int dpi, string context)
    {
        float logical = dpi / 96f;
        foreach (Control field in All(form).Where(Composite).Where(item => !Multiline(item)))
        {
            // Native text/date/combo rows need a text raster plus their bezel,
            // spinner/arrow and shared one-pixel frame, never a textarea's height.
            int raster = All(field).Select(item => item.Font.Height).DefaultIfEmpty(field.Font.Height).Max();
            int padding = All(field).Select(item => item.Padding.Vertical).DefaultIfEmpty(0).Max();
            int budget = (int)Math.Ceiling(raster * logical + 16 * logical) + padding;
            Check(field.Height <= budget, context + ": single-line " + field.Name + " is natural-sized (" + field.Height + " <= " + budget + "; " + string.Join(", ", All(field).Select(c => c.Name + ":" + c.Height + "/min" + c.MinimumSize.Height + "/font" + c.Font.SizeInPoints)) + ")");
            Check(field.Height > 0 && field.Width > 0, context + ": native field remains usable " + field.Name);
        }
    }
    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect { internal int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)]
    private struct NativeDateInfo
    {
        internal int Size;
        internal NativeRect Check;
        internal int CheckState;
        internal NativeRect Button;
        internal int ButtonState;
        internal IntPtr Edit, Spinner, Calendar;
    }
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr parameter, ref NativeDateInfo info);
    private static void DateFieldsFit(Form form, int dpi, string context)
    {
        foreach (DateTimePicker date in All(form).OfType<DateTimePicker>())
        {
            var info = new NativeDateInfo { Size = Marshal.SizeOf(typeof(NativeDateInfo)) };
            SendMessage(date.Handle, 0x100E, IntPtr.Zero, ref info);
            float raster;
            using (Graphics desktop = Graphics.FromHwnd(IntPtr.Zero)) raster = desktop.DpiX;
            int text = (int)Math.Ceiling(TextRenderer.MeasureText(date.Text, date.Font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width * dpi / raster);
            int chrome = (int)Math.Ceiling((info.Button.Right - info.Button.Left
                + (date.ShowCheckBox ? info.Check.Right - info.Check.Left + 2 : 0) + 4) * dpi / raster);
            Check(date.ClientSize.Width - date.Padding.Horizontal >= text + chrome,
                context + ": complete native date text fits with its calendar/check-box area " + date.Name + " (" + date.ClientSize.Width + " >= " + (text + chrome + date.Padding.Horizontal) + "; text=" + text + ", chrome=" + chrome + ", padding=" + date.Padding.Horizontal + ", font=" + date.Font.SizeInPoints + ")");
            Check(date.Parent.ClientRectangle.Contains(date.Bounds), context + ": date minimum width remains inside its own field " + date.Name + "; date=" + date.Bounds + ", parent=" + date.Parent.ClientRectangle);
        }
    }
    private static void UsersChecks(Form form, int dpi, float points)
    {
        string context = "users " + dpi + "/" + points;
        NaturalFields(form, dpi, context);
        Control fields = Named(form, "groupBox3"), actions = Named(form, "groupBox1"), outer = Named(form, "groupBox4"), header = Named(form, "pnl_header");
        Control notes = Field(Named(form, "txt_notes")), branch = Field(Named(form, "cmb_UserGroup")), status = Field(Named(form, "cmb_UserStatu"));
        Check(notes.Height >= Named(form, "txt_notes").Height, context + ": genuine multiline note is preserved inside its own field");
        Check(notes.Top == branch.Top && notes.Bottom <= status.Bottom + (int)Math.Ceiling(4 * dpi / 96f), context + ": note spans the two original bands without enlarging ordinary fields; notes=" + notes.Bounds + ", branch=" + branch.Bounds + ", status=" + status.Bounds);
        int border = (int)Math.Ceiling(8 * dpi / 96f);
        Control[] fieldChildren = fields.Controls.Cast<Control>().Where(Composite).ToArray();
        Check(fieldChildren.Min(item => item.Top - item.Margin.Top) - fields.Padding.Top <= border, context + ": empty field box has no reserved title-sized blank strip");
        Check(fields.Height - fields.Padding.Bottom - fieldChildren.Max(item => item.Bottom + item.Margin.Bottom) <= border, context + ": field box ends at its content");
        Check(actions.Top >= fields.Bottom && actions.Top - fields.Bottom <= border, context + ": buttons follow the compact field block");
        Check(fields.Top >= header.Bottom && fields.Top - header.Bottom <= border, context + ": field block follows current header height");
        Check(outer.Height - Math.Max(actions.Bottom, fields.Bottom) <= border, context + ": outer editor/action box has no old-height whitespace");
        if (points == 9f) Check(outer.Height < 225 * dpi / 96f, context + ": editor/action box shrinks below its old 271-logical-pixel canvas");
        var table = (TableLayoutPanel)Named(form, "tableLayoutPanel1"); var grid = (DataGridView)Named(form, "dgv_currency");
        Check(table.RowStyles[0].SizeType == SizeType.Absolute && table.RowStyles[1].SizeType == SizeType.Percent,
            context + ": only data grid row expands to fill remaining screen");
        Check(grid.Height >= table.ClientSize.Height - outer.Height - grid.Margin.Vertical - 4 * dpi / 96f,
            context + ": grid receives released editor-box height");
    }
    private static void Capture(Form form, string output, string name)
    {
        Control content = All(form).FirstOrDefault(item => item.Name == "petroXDisplayContent") ?? form;
        using (var bitmap = new Bitmap(content.Width, content.Height))
        { content.DrawToBitmap(bitmap, content.ClientRectangle); bitmap.Save(Path.Combine(output, name + ".png")); }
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
                using (Form users = Designer("frm_Users"))
                {
                    Control[] natives = All(users).Where(item => item is TextBoxBase || item is ComboBox || item is DateTimePicker).ToArray();
                    Apply(users, 9); Show(users); Apply(users, 9);
                    int originalBox = Named(users, "groupBox4").Height, originalGrid = Named(users, "dgv_currency").Height;
                    foreach (float points in new[] { 9f, 18f, 7f, 9f }) { Apply(users, points); UsersChecks(users, dpi, points); }
                    Check(Named(users, "groupBox4").Height == originalBox && Named(users, "dgv_currency").Height == originalGrid,
                        "users " + dpi + ": font reset restores compact editor/grid allocation exactly");
                    Check(natives.All(item => All(users).Contains(item) && !item.IsDisposed), "users " + dpi + ": original editors remain alive and reachable");
                    for (int index = 0; index < 6; index++) Apply(users, 9);
                    Check(Named(users, "groupBox4").Height == originalBox, "users " + dpi + ": repeated refresh never increases container height");
                    if (dpi == 96) Capture(users, output, "users-natural-height");
                }
                foreach (string name in new[] { "frm_accounts", "frm_RecivingFound", "frmBuies" })
                using (Form form = Designer(name))
                {
                    Apply(form, 9); Show(form);
                    foreach (float points in new[] { 7f, 9f, 18f, 9f })
                    {
                        Apply(form, points); string context = name + " " + dpi + "/" + points;
                        NaturalFields(form, dpi, context); DateFieldsFit(form, dpi, context);
                    }
                    if (dpi == 96) Capture(form, output, name + "-natural-height");
                }
            }
            File.WriteAllText(Path.Combine(output, "natural-height-results.json"), "{\"Passed\":" + passed + ",\"Failed\":0,\"DatabaseAccess\":false}");
            Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); File.WriteAllText(Path.Combine(output, "failure.txt"), error.ToString()); return 1; }
    }
}
