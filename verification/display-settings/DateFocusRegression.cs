using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class DateFocusRegression
{
    private static readonly BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Assembly product;
    private static int passed;
    private static Type ProductType(string name) { return product.GetType("Station_System." + name, true); }
    private static object Get(object item, string name) { return item.GetType().GetProperty(name, all).GetValue(item, null); }
    private static void Set(object item, string name, object value) { var type = item as Type ?? item.GetType(); var property = type.GetProperty(name, all); if (property != null) property.SetValue(item is Type ? null : item, value, null); else type.GetField(name, all).SetValue(item is Type ? null : item, value); }
    private static object Call(object item, string name, params object[] args) { var type = item as Type ?? item.GetType(); return type.GetMethods(all).First(m => m.Name == name && m.GetParameters().Length == args.Length).Invoke(item is Type ? null : item, args); }
    private static void Check(bool result, string name) { if (!result) throw new Exception(name); passed++; }
    private static void Repaint(Control control) { control.Invalidate(true); control.Update(); Application.DoEvents(); }
    private static Bitmap Capture(Control control)
    {
        var bitmap = new Bitmap(control.ClientSize.Width, control.ClientSize.Height);
        IntPtr source = GetDC(control.Handle);
        try
        {
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                IntPtr target = graphics.GetHdc();
                try { SetLayout(source, 0); if (!BitBlt(target, 0, 0, bitmap.Width, bitmap.Height, source, 0, 0, 0x00CC0020)) throw new Exception("Date capture failed"); }
                finally { graphics.ReleaseHdc(target); }
            }
        }
        finally { ReleaseDC(control.Handle, source); }
        return bitmap;
    }
    private static Rectangle Selection(Bitmap bitmap)
    {
        Rectangle bounds = Rectangle.Empty; Color selected = SystemColors.Highlight;
        for (int y = 2; y < bitmap.Height - 2; y++) for (int x = 2; x < bitmap.Width - 2; x++)
        {
            Color c = bitmap.GetPixel(x, y);
            if (c.R == selected.R && c.G == selected.G && c.B == selected.B)
                bounds = bounds.IsEmpty ? new Rectangle(x, y, 1, 1) : Rectangle.Union(bounds, new Rectangle(x, y, 1, 1));
        }
        return bounds;
    }
    private static int Ink(Color color) { return Math.Max(0, Math.Min(color.R, color.B) - color.G); }
    private static void Compare(Bitmap before, Bitmap focused, Bitmap after, string name)
    {
        Rectangle selected = Selection(focused); int ink = 0, differences = 0, roundtrip = 0;
        for (int y = 2; y < before.Height - 2; y++) for (int x = 2; x < before.Width - 2; x++)
        {
            int a = Ink(before.GetPixel(x, y)), b = Ink(focused.GetPixel(x, y)), c = Ink(after.GetPixel(x, y));
            if (a > 75) ink++;
            if (!selected.Contains(x, y) && Math.Abs(a - b) > 50) differences++;
            if (Math.Abs(a - c) > 50) roundtrip++;
        }
        Check(ink > 15, name + ": date text is visible");
        Check(differences < 8, name + ": nonselected date glyphs retain exact text and position on focus (" + differences + ")");
        Check(roundtrip < 8, name + ": blur retains text and alignment (" + roundtrip + ")");
    }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e) { string file = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll"); return File.Exists(file) ? Assembly.LoadFrom(file) : null; };
        try
        {
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe")); Application.EnableVisualStyles();
            var prefs = Call(ProductType("DisplayPreferences"), "CreateDefaults"); Set(ProductType("PetroXDisplay"), "current", prefs);
            var style = Get(prefs, "DateTime"); Set(style, "ForeArgb", Color.Magenta.ToArgb()); Set(style, "BackArgb", Color.Honeydew.ToArgb());
            foreach (bool rtl in new[] { false, true }) foreach (bool composite in new[] { false, true }) foreach (bool updown in new[] { false, true })
            using (var form = new Form { ClientSize = new Size(600, 130), StartPosition = FormStartPosition.Manual, Location = new Point(30, 30), ShowInTaskbar = false, TopMost = true, RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No, RightToLeftLayout = rtl })
            {
                var picker = new DateTimePicker { Name = "originalDate", Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = new DateTime(2026, 11, 22), Bounds = new Rectangle(10, 15, 400, 30), RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No, RightToLeftLayout = rtl, ShowUpDown = updown, ShowCheckBox = updown };
                int changed = 0; picker.ValueChanged += delegate { changed++; };
                form.Controls.Add(picker);
                if (composite)
                {
                    var label = new Label { Text = "تاريخ السند", Name = "originalDateCaption", Bounds = new Rectangle(430, 15, 130, 30) }; form.Controls.Add(label);
                    var constructor = ProductType("PetroXDateField").GetConstructors(all).Single(c => c.GetParameters().Length == 3);
                    var field = (Control)constructor.Invoke(new object[] { label, new Control[] { picker }, true }); field.Bounds = new Rectangle(10, 15, 560, 32); form.Controls.Add(field);
                    Check(Get(field, "InputControl") == picker, "Composite keeps original date instance");
                }
                var other = new Button { Text = "focus", Bounds = new Rectangle(10, 70, 90, 25) }; form.Controls.Add(other);
                form.Show(); other.Focus(); Application.DoEvents();
                string prefix = (rtl ? "rtl" : "ltr") + (composite ? "-composite" : "-plain") + (updown ? "-updown" : "-calendar");
                foreach (float points in new[] { 9f, 18f })
                {
                    Set(style, "FontSize", points); Call(ProductType("PetroXDisplay"), "ApplyDatePreview", picker, style);
                    other.Focus(); Repaint(picker); Rectangle bounds = picker.Bounds;
                    using (var before = Capture(picker))
                    {
                        picker.Focus(); picker.BackColor = Color.LightSkyBlue; Repaint(picker); Check(picker.Focused, prefix + ": native focus acquired");
                        using (var focused = Capture(picker))
                        {
                            other.Focus(); picker.BackColor = Color.Honeydew; Repaint(picker);
                            using (var after = Capture(picker))
                            {
                                before.Save(Path.Combine(output, prefix + "-before.png")); focused.Save(Path.Combine(output, prefix + "-focused.png")); after.Save(Path.Combine(output, prefix + "-after.png"));
                                Compare(before, focused, after, prefix + "-" + points);
                                if (points == 9f) { before.Save(Path.Combine(output, prefix + "-blur.png")); focused.Save(Path.Combine(output, prefix + "-focus.png")); }
                            }
                        }
                    }
                    Check(picker.Bounds == bounds && picker.CustomFormat == "dd/MM/yyyy", prefix + ": focus preserves bounds and requested format");
                }
                picker.Focus(); Repaint(picker);
                if (picker.ShowCheckBox) { SendMessage(picker.Handle, 0x100, new IntPtr(rtl ? 0x25 : 0x27), IntPtr.Zero); SendMessage(picker.Handle, 0x101, new IntPtr(rtl ? 0x25 : 0x27), IntPtr.Zero); }
                var value = picker.Value;
                SendMessage(picker.Handle, 0x100, new IntPtr(0x26), IntPtr.Zero); SendMessage(picker.Handle, 0x101, new IntPtr(0x26), IntPtr.Zero); Application.DoEvents();
                Check(picker.Value != value && changed > 0, prefix + ": native segment keyboard editing still raises original ValueChanged");
                if (!updown)
                {
                    SendMessage(picker.Handle, 0x100, new IntPtr(0x73), IntPtr.Zero); Application.DoEvents();
                    var info = new DateInfo { Size = Marshal.SizeOf(typeof(DateInfo)) }; SendMessage(picker.Handle, 0x100E, IntPtr.Zero, ref info);
                    Check(info.Calendar != IntPtr.Zero, prefix + ": calendar dropdown still opens");
                    SendMessage(picker.Handle, 0x100, new IntPtr(0x1B), IntPtr.Zero); Application.DoEvents();
                }
                picker.Value = new DateTime(2027, 2, 3); other.Focus(); Repaint(picker);
                Check(changed > 1, prefix + ": programmatic value updates remain connected");
                form.Close();
            }
            File.WriteAllText(Path.Combine(output, "date-focus-results.txt"), "Passed=" + passed + " Failed=0"); Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
    [StructLayout(LayoutKind.Sequential)] private struct Rect { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] private struct DateInfo { public int Size; public Rect Check; public int CheckState; public Rect Button; public int ButtonState; public IntPtr Edit, UpDown, Calendar; }
    [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr window);
    [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr window, IntPtr dc);
    [DllImport("gdi32.dll")] private static extern uint SetLayout(IntPtr dc, uint layout);
    [DllImport("gdi32.dll")] private static extern bool BitBlt(IntPtr target, int x, int y, int width, int height, IntPtr source, int sourceX, int sourceY, int operation);
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref DateInfo info);
}
