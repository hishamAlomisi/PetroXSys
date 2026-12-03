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

internal static class PlainFieldsRegression
{
    private static Assembly product;
    private static string output;
    private static int passed;
    private static readonly BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static object Call(string type, string method, params object[] args)
    { return product.GetType("Station_System." + type, true).GetMethods(all).Single(m => m.Name == method && m.GetParameters().Length == args.Length).Invoke(null, args); }
    private static void Check(bool value, string name) { if (!value) throw new Exception(name); passed++; }
    private static bool Paired(Control control) { return (bool)Call("PetroXCompactFields", "IsPaired", control); }
    private static Control PairedInput(Control label)
    {
        object store = product.GetType("Station_System.PetroXCompactFields", true).GetField("fields", all).GetValue(null);
        var values = new object[] { label, null };
        if (!(bool)store.GetType().GetMethod("TryGetValue").Invoke(store, values)) return null;
        object pair = values[1].GetType().GetField("Pair", all).GetValue(values[1]);
        return pair == null ? null : (Control)pair.GetType().GetField("Input", all).GetValue(pair);
    }
    private static IEnumerable<Control> Tree(Control root)
    { yield return root; foreach (Control child in root.Controls) foreach (Control item in Tree(child)) yield return item; }
    private static Control Named(Form form, string name) { return Tree(form).Single(c => c.Name == name); }
    private static Form Designer(string name)
    {
        Type type = product.GetType(name, false) ?? Assembly.Load("dataAcess").GetType(name, true);
        var form = (Form)FormatterServices.GetUninitializedObject(type);
        var constructor = type.BaseType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
        var method = new DynamicMethod("InitializeBaseWithoutDatabase", typeof(void), new[] { typeof(object) }, type, true);
        var il = method.GetILGenerator(); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Castclass, type.BaseType); il.Emit(OpCodes.Call, constructor); il.Emit(OpCodes.Ret);
        ((Action<object>)method.CreateDelegate(typeof(Action<object>)))(form);
        type.GetMethod("InitializeComponent", all).Invoke(form, null);
        var events = (EventHandlerList)typeof(Component).GetProperty("Events", all).GetValue(form, null);
        foreach (string keyName in new[] { "EVENT_LOAD", "EVENT_SHOWN", "EVENT_FORMCLOSING" })
        {
            var keyField = typeof(Form).GetField(keyName, all);
            if (keyField == null) continue;
            object key = keyField.GetValue(null); Delegate handler = events[key];
            if (handler != null) events.RemoveHandler(key, handler);
        }
        return form;
    }
    private static void Capture(Form form, string name)
    {
        form.ShowInTaskbar = false; form.Opacity = 0; form.Show(); Application.DoEvents();
        Call("PetroXDisplay", "Apply", form); form.PerformLayout(); Application.DoEvents();
        using (var bitmap = new Bitmap(form.Width, form.Height))
        { form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size)); bitmap.Save(Path.Combine(output, name + ".png")); }
    }
    private static Label Caption(string name, string text, Rectangle bounds)
    { return new Label { Name = name, Text = text, Bounds = bounds, TextAlign = ContentAlignment.MiddleCenter }; }
    private static void Synthetic()
    {
        using (var form = new Form { ClientSize = new Size(640, 280), Font = new Font("Segoe UI", 9f) })
        using (var owner = new Panel { Bounds = new Rectangle(0, 0, 640, 250), RightToLeft = RightToLeft.Yes, BackColor = Color.White })
        {
            form.Controls.Add(owner);
            var first = new TextBox { Name = "first", AutoSize = false, Text = "original", Bounds = new Rectangle(270, 24, 230, 22), BorderStyle = BorderStyle.FixedSingle };
            var firstLabel = Caption("firstLabel", "Name", new Rectangle(510, 25, 90, 18));
            var neighbor = Caption("neighborLabel", "Other field", new Rectangle(165, 25, 80, 18));
            var other = new TextBox { Name = "other", AutoSize = false, Bounds = new Rectangle(20, 24, 135, 22) };
            var multiline = new TextBox { Name = "notes", Text = "Line 1\r\nLine 2", Multiline = true, Bounds = new Rectangle(270, 70, 230, 54) };
            var noteLabel = Caption("noteLabel", "Notes", new Rectangle(510, 72, 90, 18));
            var aboveLabel = Caption("aboveLabel", "Search", new Rectangle(20, 148, 135, 18));
            var above = new TextBox { Name = "search", AutoSize = false, Bounds = new Rectangle(20, 171, 180, 22) };
            var title = Caption("labelTitle", "Header", new Rectangle(265, 147, 335, 18));
            var hint = Caption("labelEntryHint", "Enter a value here", new Rectangle(230, 171, 270, 22));
            var independent = new TextBox { Name = "independent", AutoSize = false, Bounds = new Rectangle(510, 171, 90, 22) };
            owner.Controls.AddRange(new Control[] { first, firstLabel, neighbor, other, multiline, noteLabel, aboveLabel, above, title, hint, independent });
            var original = owner.Controls.Cast<Control>().ToDictionary(c => c, c => new { c.Parent, c.Bounds, c.Anchor, c.Dock, c.TabIndex });
            int edits = 0; first.TextChanged += delegate { edits++; };
            Call("PetroXCompactFields", "Apply", owner);
            Check(original.All(p => p.Key.Parent == p.Value.Parent) && owner.Controls.Count == original.Count, "Plain fields retain every original control and parent without inserting wrapper controls");
            Check(original.All(p => p.Key.Bounds == p.Value.Bounds && p.Key.Anchor == p.Value.Anchor && p.Key.Dock == p.Value.Dock && p.Key.TabIndex == p.Value.TabIndex), "Field decoration preserves positions, sizes, anchors, docks and tab order");
            Check(Paired(first) && Paired(other) && PairedInput(firstLabel) == first && PairedInput(neighbor) == other, "Nearest RTL right captions own their original adjacent input");
            Check(Paired(multiline) && Paired(noteLabel) && multiline.Height == 54 && multiline.Multiline, "Plain multiline notes retain their original row span");
            Check(Paired(above) && Paired(aboveLabel) && above.Top > aboveLabel.Bottom, "Safe above captions retain their original stacked placement");
            Check(!Paired(title) && !Paired(hint) && !Paired(independent), "Title and entry hint do not claim an unrelated neighboring field");
            Check(first.BorderStyle == BorderStyle.None && multiline.BorderStyle == BorderStyle.None && above.BorderStyle == BorderStyle.None, "Plain paired text removes its inset native frame");
            Check(owner.Controls.Cast<Control>().Where(Paired).All(c => c.Margin == new Padding(0, 1, 0, 1) && c.Padding == Padding.Empty), "Plain paired fields retain configured exterior row separation and zero interior padding");
            first.Text = "edited"; Check(edits == 1 && first.Text == "edited", "Original text event remains attached and accepts edits");
            form.ShowInTaskbar = false; form.Opacity = 0; form.Show(); Application.DoEvents();
            using (var bitmap = new Bitmap(owner.Width, owner.Height))
            {
                owner.DrawToBitmap(bitmap, new Rectangle(Point.Empty, owner.Size));
                int gapX = first.Right + 4, middleY = first.Top + first.Height / 2;
                Check(bitmap.GetPixel(gapX, middleY).ToArgb() == firstLabel.BackColor.ToArgb(), "Same-row label segment fills the original caption-to-input gap");
                Check(bitmap.GetPixel(gapX, first.Top).ToArgb() == bitmap.GetPixel(firstLabel.Right - 2, first.Top).ToArgb(), "One continuous outside frame crosses caption and gap");
                Check(bitmap.GetPixel(above.Left + 3, above.Top - 2).ToArgb() == aboveLabel.BackColor.ToArgb(), "Stacked label segment fills the vertical gap without another input frame");
                bitmap.Save(Path.Combine(output, "plain-fields-synthetic.png"));
            }
            int invalidations = 0; owner.Invalidated += delegate { invalidations++; };
            first.Focus(); Application.DoEvents(); other.Focus(); Application.DoEvents();
            Check(invalidations > 0, "Focus changes invalidate the common field owner");
            invalidations = 0; first.Width += 5; owner.PerformLayout();
            Check(invalidations > 0, "Layout and resize invalidate the common field owner");
            owner.Controls.Remove(first);
            Check(!Paired(first) && !Paired(firstLabel) && first.BorderStyle == BorderStyle.FixedSingle, "Removing an original input releases the field association and restores its native border");
            first.Dispose(); form.Close();
        }
        using (var owner = new GroupBox { Size = new Size(350, 110), RightToLeft = RightToLeft.No })
        {
            var caption = Caption("labelPassword", "Password", new Rectangle(25, 32, 88, 20));
            var input = new TextBox { Bounds = new Rectangle(112, 30, 220, 22), UseSystemPasswordChar = true };
            owner.Controls.AddRange(new Control[] { caption, input }); Call("PetroXCompactFields", "Apply", owner);
            Check(Paired(caption) && Paired(input) && input.UseSystemPasswordChar, "LTR GroupBox fields share the same frame while preserving password behavior");
            Check((Control)Call("PetroXCompactFields", "AssociatedInput", caption) == input && caption.Right - input.Left == 1,
                "One original pixel of caption overlap retains its exact field association");
        }
    }
    private static void RealForms()
    {
        var cases = new Dictionary<string, string[]>
        {
            { "Station_System.PL.frm_Users", new[] { "txt_UserName", "cmb_UserGroup", "cmb_UserStatu", "cmb_PermGroup", "txt_notes" } },
            { "Station_System.PL.frm_UsersGroups", new[] { "txt_Group", "txt_notes" } },
            { "Station_System.PL.frmDailySalesPayment", new[] { "txtInvoiceTotal", "cmbDifferenceAccount" } },
            { "Station_System.PL.newPassword", new[] { "txt_newPassword", "txt_com_password" } },
            { "dataAcess.forms.frm_connectServer", new[] { "cmb_server", "cmb_auth", "txt_user", "txt_password" } }
        };
        foreach (var test in cases)
            using (Form form = Designer(test.Key))
            {
                form.WindowState = FormWindowState.Normal;
                var parents = Tree(form).ToDictionary(c => c, c => c.Parent);
                Call("PetroXDisplay", "Apply", form);
                Capture(form, "plain-" + form.GetType().Name);
                Check(test.Value.All(name => Paired(Named(form, name))), test.Key + " original labeled fields use the compact frame");
                Check(parents.All(p => p.Key.Parent == p.Value || (p.Value == form && p.Key.Parent != null && p.Key.Parent.Name == "petroXDisplayContent")), test.Key + " keeps original business parents");
                Check(test.Value.Select(name => Named(form, name)).All(c => c.Padding == Padding.Empty && c.Margin == new Padding(0, 1, 0, 1)), test.Key + " original fields retain the configured exterior row separation");
                Check(test.Value.Select(name => Named(form, name)).OfType<TextBoxBase>().All(c => c.BorderStyle == BorderStyle.None), test.Key + " paired original textboxes have no inset native frame");
                if (form.GetType().Name == "frmDailySalesPayment")
                {
                    Check(!Paired(Named(form, "labelTitle")) && !Paired(Named(form, "labelEntryHint")), "Real daily payment title and entry guidance remain independent");
                    Check(Paired(Named(form, "labelInvoiceTotal")) && Paired(Named(form, "labelDifferenceAccount")), "Real daily payment uses its specific total and difference captions");
                }
                if (form.GetType().Name == "frm_Users")
                    Check(PairedInput(Named(form, "label1")) == Named(form, "cmb_PermGroup") && PairedInput(Named(form, "label5")) == Named(form, "txt_UserName"), "User name and permission-group captions remain paired with their specific distinct fields");
                if (form.GetType().Name == "frm_connectServer")
                {
                    Control combo = Named(form, "cmb_server"); combo.Focus(); Application.DoEvents();
                    using (var bitmap = new Bitmap(combo.Width, combo.Height))
                    {
                        combo.DrawToBitmap(bitmap, new Rectangle(Point.Empty, combo.Size));
                        Check(bitmap.GetPixel(combo.Width / 2, combo.Height / 2).ToArgb() == combo.BackColor.ToArgb(), "Focused editable connection combo retains one uniform input background");
                    }
                }
                form.Close();
            }
    }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]); output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        { string stem = Path.Combine(runtime, new AssemblyName(e.Name).Name); return File.Exists(stem + ".dll") ? Assembly.LoadFrom(stem + ".dll") : File.Exists(stem + ".exe") ? Assembly.LoadFrom(stem + ".exe") : null; };
        product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe")); Application.EnableVisualStyles();
        var display = product.GetType("Station_System.PetroXDisplay", true); display.GetField("current", all).SetValue(null, Call("DisplayPreferences", "CreateDefaults"));
        try
        {
            Synthetic(); RealForms();
            string result = "Passed=" + passed + " Failed=0 DatabaseAccess=False\r\n";
            File.WriteAllText(Path.Combine(output, "plain-fields-results.txt"), result); Console.WriteLine(result); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
