using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class CaptionPaintRegression
{
    private static readonly BindingFlags all = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static Assembly product;
    private static int passed;
    private static Type ProductType(string name) { return product.GetType("Station_System." + name, true); }
    private static object Get(object value, string name) { var type = value as Type ?? value.GetType(); return type.GetProperty(name, all).GetValue(value is Type ? null : value, null); }
    private static void Set(object value, string name, object data) { var type = value as Type ?? value.GetType(); var property = type.GetProperty(name, all); if (property != null) property.SetValue(value is Type ? null : value, data, null); else type.GetField(name, all).SetValue(value is Type ? null : value, data); }
    private static object Call(object value, string name, params object[] args) { var type = value as Type ?? value.GetType(); return type.GetMethods(all).First(m => m.Name == name && m.GetParameters().Length == args.Length).Invoke(value is Type ? null : value, args); }
    private static void Check(bool result, string name) { if (!result) throw new Exception(name); passed++; }
    private static Bitmap WindowPixels(Control control)
    {
        var bitmap = new Bitmap(control.Width, control.Height);
        IntPtr source = GetWindowDC(control.Handle);
        try
        {
            using (Graphics target = Graphics.FromImage(bitmap))
            {
                IntPtr destination = target.GetHdc();
                try { SetLayout(source, 0); if (!BitBlt(destination, 0, 0, bitmap.Width, bitmap.Height, source, 0, 0, 0x00CC0020)) throw new Exception("Native paint capture failed"); }
                finally { target.ReleaseHdc(destination); }
            }
        }
        finally { ReleaseDC(control.Handle, source); }
        return bitmap;
    }
    private static double Ink(Bitmap bitmap)
    {
        double amount = 0;
        for (int y = 0; y < bitmap.Height; y++) for (int x = 0; x < bitmap.Width; x++)
        {
            Color color = bitmap.GetPixel(x, y);
            amount += Math.Max(0, Math.Min(color.R, color.B) - color.G) / 255.0;
        }
        return amount;
    }
    private static Rectangle InkBounds(Bitmap bitmap)
    {
        int left = bitmap.Width, top = bitmap.Height, right = -1, bottom = -1;
        for (int y = 0; y < bitmap.Height; y++) for (int x = 0; x < bitmap.Width; x++)
        {
            Color color = bitmap.GetPixel(x, y);
            if (Math.Min(color.R, color.B) - color.G < 80) continue;
            left = Math.Min(left, x); top = Math.Min(top, y); right = Math.Max(right, x); bottom = Math.Max(bottom, y);
        }
        return right < 0 ? Rectangle.Empty : Rectangle.FromLTRB(left, top, right + 1, bottom + 1);
    }
    private static Bitmap Reference(Control label, int alignment)
    {
        var bitmap = new Bitmap(label.Width, label.Height);
        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(label.BackColor.A == 0 ? Color.White : label.BackColor);
            var inset = label.Padding;
            var flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
            flags |= alignment == 2 ? TextFormatFlags.HorizontalCenter : alignment == 3 ? TextFormatFlags.Right : TextFormatFlags.Left;
            if (label.RightToLeft == RightToLeft.Yes) flags |= TextFormatFlags.RightToLeft;
            TextRenderer.DrawText(graphics, label.Text, label.Font, new Rectangle(inset.Left, inset.Top, label.Width - inset.Horizontal, label.Height - inset.Vertical), label.ForeColor, flags);
        }
        return bitmap;
    }
    private static void PaintCheck(Control field, Control label, int alignment, string output, string prefix)
    {
        field.Invalidate(true); field.Update(); Application.DoEvents();
        using (var actual = WindowPixels(label))
        using (var reference = Reference(label, alignment))
        using (var printed = new Bitmap(label.Width, label.Height))
        {
            label.DrawToBitmap(printed, label.ClientRectangle);
            double expected = Ink(reference), screenInk = Ink(actual), printInk = Ink(printed);
            Check(expected > 5 && screenInk >= expected * .7 && screenInk <= expected * 1.3, prefix + ": native WM_PAINT has one caption, without ghost copies (" + screenInk + "/" + expected + ")");
            Check(printInk >= expected * .7 && printInk <= expected * 1.3, prefix + ": WM_PRINT has the same single caption");
            var bounds = InkBounds(actual); var expectedBounds = InkBounds(reference);
            Check(Math.Abs(bounds.Left - expectedBounds.Left) <= 3 && Math.Abs(bounds.Right - expectedBounds.Right) <= 3, prefix + ": actual native caption uses the selected physical alignment");
            if (prefix.EndsWith("initial")) { actual.Save(Path.Combine(output, prefix + "-screen.png")); printed.Save(Path.Combine(output, prefix + "-print.png")); }
        }
        using (var whole = WindowPixels(field))
        {
            double outside = 0;
            for (int y = 2; y < whole.Height - 2; y++) for (int x = 2; x < label.Left - 2; x++)
            { Color color = whole.GetPixel(x, y); outside += Math.Max(0, Math.Min(color.R, color.B) - color.G) / 255.0; }
            Check(outside < 1, prefix + ": caption rendering never spills into the input");
        }
    }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e) { string file = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll"); return File.Exists(file) ? Assembly.LoadFrom(file) : null; };
        try
        {
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe")); Application.EnableVisualStyles();
            var prefs = Call(ProductType("DisplayPreferences"), "CreateDefaults");
            Set(ProductType("PetroXDisplay"), "current", prefs);
            var labelStyle = Get(prefs, "Label"); Set(labelStyle, "ForeArgb", Color.Magenta.ToArgb()); Set(labelStyle, "FontFamily", "Segoe UI");
            foreach (bool rtl in new[] { false, true }) foreach (bool customLabel in new[] { false, true }) foreach (bool transparent in new[] { false, true })
            using (var form = new Form { ClientSize = new Size(480, 150), StartPosition = FormStartPosition.Manual,
                Location = new Point(30, 30), ShowInTaskbar = false, TopMost = true, RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No, RightToLeftLayout = rtl })
            {
                Control label = customLabel ? (Control)Activator.CreateInstance(Assembly.LoadFrom(Path.Combine(runtime, "DevComponents.DotNetBar2.dll")).GetType("DevComponents.DotNetBar.LabelX", true)) : new Label();
                label.Text = "اسم المستخدم"; label.Name = "originalCaption";
                label.Bounds = new Rectangle(300, 15, 130, 30);
                var input = new TextBox { Name = "originalInput", Bounds = new Rectangle(10, 15, 280, 30) };
                int originalPaintEvents = 0; label.Paint += delegate { originalPaintEvents++; };
                form.Controls.AddRange(new Control[] { label, input });
                var constructor = ProductType("PetroXTextField").GetConstructors(all).Single(c => c.GetParameters().Length == 3);
                var field = (Control)constructor.Invoke(new object[] { label, new Control[] { input }, true });
                field.Bounds = new Rectangle(10, 10, 450, 50); Set(field, "LabelWidth", 230); form.Controls.Add(field);
                var focus = new Button { Text = "focus", Bounds = new Rectangle(10, 80, 90, 25) }; form.Controls.Add(focus);
                form.Show(); focus.Focus(); Application.DoEvents();
                string prefix = (rtl ? "rtl" : "ltr") + (customLabel ? "-labelx" : "-label") + (transparent ? "-transparent" : "-colored");
                Set(labelStyle, "BackArgb", (transparent ? Color.Transparent : Color.PaleTurquoise).ToArgb());
                foreach (float points in new[] { 9f, 18f, 9f }) foreach (int alignment in new[] { 1, 2, 3 })
                {
                    Set(labelStyle, "FontSize", points);
                    Set(prefs, "FieldLabelAlignment", Enum.ToObject(ProductType("FieldLabelAlignment"), alignment));
                    Call(field, "ApplyPreferences", prefs);
                    string sample = prefix + "-" + points + "-" + alignment;
                    PaintCheck(field, label, alignment, output, sample + "-initial");
                    for (int repeat = 0; repeat < 3; repeat++) { label.Invalidate(new Rectangle(label.Width / 2, 0, label.Width - label.Width / 2, label.Height)); label.Update(); Application.DoEvents(); }
                    PaintCheck(field, label, alignment, output, sample + "-partial");
                }
                field.Width -= 50; Set(field, "LabelWidth", 190); Call(field, "LayoutField");
                PaintCheck(field, label, 3, output, prefix + "-resize");
                Check(originalPaintEvents > 0 && Get(field, "LabelControl") == label && Get(field, "InputControl") == input,
                    prefix + ": original label/input instances and original Paint event remain active");
                form.Close();
            }
            File.WriteAllText(Path.Combine(output, "caption-paint-results.txt"), "Passed=" + passed + " Failed=0");
            Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
    [DllImport("user32.dll")] private static extern IntPtr GetWindowDC(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hwnd, IntPtr dc);
    [DllImport("gdi32.dll")] private static extern uint SetLayout(IntPtr dc, uint layout);
    [DllImport("gdi32.dll")] private static extern bool BitBlt(IntPtr target, int x, int y, int width, int height, IntPtr source, int sourceX, int sourceY, int operation);
}
