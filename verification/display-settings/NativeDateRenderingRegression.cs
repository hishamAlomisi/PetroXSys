using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

internal static class NativeDateRenderingRegression
{
    private const BindingFlags all = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static Assembly product;
    private static string output;
    private static int passed;
    private static Type ProductType(string name) { return product.GetType("Station_System." + name, true); }
    private static object Call(string type, string name, params object[] args)
    { return ProductType(type).GetMethods(all).Single(m => m.Name == name && m.GetParameters().Length == args.Length).Invoke(null, args); }
    private static object Get(object value, string name) { return value.GetType().GetProperty(name, all).GetValue(value, null); }
    private static void Set(object value, string name, object data) { value.GetType().GetProperty(name, all).SetValue(value, data, null); }
    private static void Check(bool value, string message) { if (!value) throw new Exception(message); passed++; }
    private static void Pump(Control control) { control.Invalidate(); control.Update(); Application.DoEvents(); }
    private static void Key(Control control, int key)
    { SendMessage(control.Handle, 0x100, new IntPtr(key), IntPtr.Zero); SendMessage(control.Handle, 0x101, new IntPtr(key), IntPtr.Zero); Application.DoEvents(); Pump(control); }
    private static Bitmap Capture(Control control, bool printed)
    {
        var bitmap = new Bitmap(control.ClientSize.Width, control.ClientSize.Height, PixelFormat.Format24bppRgb);
        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.Lime);
            IntPtr target = graphics.GetHdc();
            try
            {
                if (printed) SendMessage(control.Handle, 0x317, target, new IntPtr(0x1C));
                else
                {
                    IntPtr source = GetDC(control.Handle);
                    try { uint old = SetLayout(source, 0); try { Check(BitBlt(target, 0, 0, bitmap.Width, bitmap.Height, source, 0, 0, 0x00CC0020), "Screen capture succeeded"); } finally { SetLayout(source, old); } }
                    finally { ReleaseDC(control.Handle, source); }
                }
            }
            finally { graphics.ReleaseHdc(target); }
        }
        return bitmap;
    }
    private static int[] CopyPixels(Bitmap bitmap)
    {
        var data = bitmap.LockBits(new Rectangle(Point.Empty, bitmap.Size), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        try
        {
            var bytes = new byte[data.Stride * data.Height];
            Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);
            var pixels = new int[bitmap.Width * bitmap.Height];
            for (int row = 0; row < bitmap.Height; row++) for (int column = 0; column < bitmap.Width; column++)
            {
                int offset = row * data.Stride + column * 3;
                pixels[row * bitmap.Width + column] = unchecked((int)0xff000000) | bytes[offset + 2] << 16 | bytes[offset + 1] << 8 | bytes[offset];
            }
            return pixels;
        }
        finally { bitmap.UnlockBits(data); }
    }
    private static Rectangle Selection(Bitmap bitmap)
    {
        int highlight = SystemColors.Highlight.ToArgb();
        int[] pixels = CopyPixels(bitmap);
        Rectangle bounds = Rectangle.Empty;
        for (int y = 1; y < bitmap.Height - 1; y++) for (int x = 1; x < bitmap.Width - 1; x++)
        {
            if (pixels[y * bitmap.Width + x] == highlight) bounds = bounds.IsEmpty ? new Rectangle(x, y, 1, 1) : Rectangle.Union(bounds, new Rectangle(x, y, 1, 1));
        }
        return bounds;
    }
    private static int Difference(Bitmap first, Bitmap second, Rectangle excluded)
    {
        int count = 0;
        int[] firstPixels = CopyPixels(first), secondPixels = CopyPixels(second);
        for (int y = 2; y < first.Height - 2; y++) for (int x = 2; x < first.Width - 2; x++)
            if (!excluded.Contains(x, y) && firstPixels[y * first.Width + x] != secondPixels[y * second.Width + x]) count++;
        return count;
    }
    private static int StyledInk(Bitmap bitmap)
    {
        int count = 0;
        int[] pixels = CopyPixels(bitmap);
        for (int y = 2; y < bitmap.Height - 2; y++) for (int x = 2; x < bitmap.Width - 2; x++)
        { int pixel = pixels[y * bitmap.Width + x]; if (Math.Min(pixel >> 16 & 255, pixel & 255) - (pixel >> 8 & 255) > 50) count++; }
        return count;
    }
    private static int Pixels(Bitmap bitmap, Color color)
    {
        int count = 0;
        int[] pixels = CopyPixels(bitmap);
        for (int y = 2; y < bitmap.Height - 2; y++) for (int x = 2; x < bitmap.Width - 20; x++)
            if (pixels[y * bitmap.Width + x] == color.ToArgb()) count++;
        return count;
    }
    private static void FocusPair(DateTimePicker picker, Control other, string name, bool save)
    {
        Console.WriteLine("Checking " + name);
        other.Focus(); Pump(picker);
        string text = picker.Text; DateTime value = picker.Value;
        using (var unfocused = Capture(picker, false))
        using (var unfocusedPrint = Capture(picker, true))
        {
            Check(!picker.Focused && StyledInk(unfocused) > 15, name + ": unfocused date text uses the saved foreground color");
            if (Difference(unfocused, unfocusedPrint, Rectangle.Empty) != 0) { unfocused.Save(Path.Combine(output, name + "-screen.png")); unfocusedPrint.Save(Path.Combine(output, name + "-print.png")); }
            Check(Difference(unfocused, unfocusedPrint, Rectangle.Empty) == 0, name + ": unfocused screen and print use identical native formatting");
            picker.Focus(); Pump(picker);
            Key(picker, picker.RightToLeft == RightToLeft.Yes ? 0x25 : 0x27);
            using (var focused = Capture(picker, false))
            using (var focusedPrint = Capture(picker, true))
            {
                Rectangle selected = Selection(focused);
                if (selected.IsEmpty) { focused.Save(Path.Combine(output, name + "-missing-selection.png")); }
                Check(picker.Focused && !selected.IsEmpty, name + ": native segment selection stays visible while focused");
                Check(Difference(focused, focusedPrint, Rectangle.Empty) == 0, name + ": focused screen and print use identical native formatting");
                selected.Inflate(1, 1);
                int changes = Difference(unfocused, focused, selected);
                Check(changes == 0, name + ": focus changes only the native selected segment, without shifting or replacing date text (changed=" + changes + ")");
                Check(picker.Text == text && picker.Value == value, name + ": focus retains the exact date text and value");
                if (save) { unfocused.Save(Path.Combine(output, name + "-unfocused.png")); focused.Save(Path.Combine(output, name + "-focused.png")); }
            }
        }
    }
    private static void Cases(string culture)
    {
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        foreach (bool rtl in new[] { false, true }) foreach (float points in new[] { 9f, 18f })
        using (var form = new Form { ClientSize = new Size(650, 160), ShowInTaskbar = false, StartPosition = FormStartPosition.Manual,
            Location = new Point(40, 40), TopMost = true, RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No, RightToLeftLayout = rtl })
        {
            var picker = new DateTimePicker { Bounds = new Rectangle(15, 15, 610, 45), Value = new DateTime(2026, 11, 22),
                Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy/M/dd", RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No, RightToLeftLayout = rtl };
            var other = new TextBox { Bounds = new Rectangle(15, 100, 200, 25) };
            form.Controls.AddRange(new Control[] { picker, other });
            var prefs = Call("DisplayPreferences", "CreateDefaults");
            var style = Get(prefs, "DateTime"); Set(style, "FontSize", points); Set(style, "FontFamily", "Segoe UI");
            Set(style, "ForeArgb", Color.Magenta.ToArgb()); Set(style, "BackArgb", Color.FromArgb(180, 230, 230).ToArgb());
            int events = 0; picker.ValueChanged += delegate { events++; };
            Call("PetroXDisplay", "ApplyDatePreview", picker, style);
            form.Show(); form.Activate(); Application.DoEvents();
            string name = culture + (rtl ? "-rtl" : "-ltr") + "-" + points.ToString(CultureInfo.InvariantCulture);
            picker.Focus(); Pump(picker);
            DateTime original = picker.Value;
            int position = 8 | (picker.ClientSize.Height / 2 << 16);
            SendMessage(picker.Handle, 0x201, new IntPtr(1), new IntPtr(position));
            SendMessage(picker.Handle, 0x202, IntPtr.Zero, new IntPtr(position));
            Key(picker, 0x26);
            Check(picker.Value.Date == original.Date.AddDays(1), name + ": leftmost visible date segment edits the day on the Windows calendar");
            picker.Value = original;
            foreach (string format in new[] { "yyyy/M/dd", "dd/MM/yyyy", "dddd, dd MMMM yyyy", "'Date:' yyyy-MM-dd" })
            {
                picker.CustomFormat = format;
                FocusPair(picker, other, name + "-" + Array.IndexOf(new[] { "yyyy/M/dd", "dd/MM/yyyy", "dddd, dd MMMM yyyy", "'Date:' yyyy-MM-dd" }, format), format == "yyyy/M/dd");
                Check(picker.Format == DateTimePickerFormat.Custom && picker.CustomFormat == "dd/MM/yyyy", name + ": date format stays day/month/year");
            }
            foreach (DateTimePickerFormat format in new[] { DateTimePickerFormat.Short, DateTimePickerFormat.Long })
            {
                picker.Format = format;
                FocusPair(picker, other, name + "-" + format, false);
                Check(picker.Format == DateTimePickerFormat.Custom && picker.CustomFormat == "dd/MM/yyyy", name + ": built-in date format follows day/month/year policy");
            }
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "yyyy/M/dd";
            picker.Focus(); Pump(picker);
            DateTime before = picker.Value; int eventsBefore = events;
            Key(picker, 0x26);
            Check(picker.Value != before && events > eventsBefore, name + ": native keyboard edit updates the value and original ValueChanged event");
            Key(picker, 0x27); before = picker.Value; Key(picker, 0x26);
            Check(picker.Value != before, name + ": keyboard segment navigation and editing remain active");
            FocusPair(picker, other, name + "-edited", false);
            Key(picker, 0x73);
            IntPtr calendar = SendMessage(picker.Handle, 0x1008, IntPtr.Zero, IntPtr.Zero);
            Check(calendar != IntPtr.Zero && IsWindowVisible(calendar), name + ": native calendar opens with F4");
            Key(picker, 0x1B);
            Check(SendMessage(picker.Handle, 0x1008, IntPtr.Zero, IntPtr.Zero) == IntPtr.Zero || !IsWindowVisible(calendar), name + ": native calendar closes with Escape");
            picker.ShowCheckBox = true; picker.Checked = true;
            FocusPair(picker, other, name + "-checkbox", false);
            picker.Checked = false; other.Focus(); Pump(picker);
            using (var uncheckedDate = Capture(picker, true))
            {
                Check(StyledInk(uncheckedDate) == 0 && Pixels(uncheckedDate, SystemColors.GrayText) > 15, name + ": unchecked date retains exact native GrayText contrast without colored fringes");
            }
            picker.Checked = true; picker.ShowCheckBox = false; picker.ShowUpDown = true;
            FocusPair(picker, other, name + "-spinner", false);
            before = picker.Value; Key(picker, 0x26);
            Check(picker.Value != before, name + ": native spinner keyboard editing works");
            picker.ShowUpDown = false; picker.Enabled = false; Pump(picker);
            using (var disabled = Capture(picker, true)) Check(StyledInk(disabled) == 0 && Pixels(disabled, SystemColors.GrayText) > 15, name + ": disabled date retains exact native GrayText contrast without colored fringes");
            picker.Enabled = true; picker.Width -= 80; Set(style, "FontSize", points == 9f ? 18f : 9f); Call("PetroXDisplay", "ApplyDatePreview", picker, style);
            FocusPair(picker, other, name + "-resized", false);
            form.Close();
        }
    }
    private static void DirectionProbe()
    {
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("ar-SA");
        string[] formats = { "dd/MM/yyyy", "yyyy/MM/dd", "dd/MM/yyyy   HH:mm:ss", "ss:mm:HH   yyyy/MM/dd" };
        using (var form = new Form { ClientSize = new Size(680, formats.Length * 44 + 8), ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(40, 40) })
        {
            for (int index = 0; index < formats.Length; index++)
            {
                form.Controls.Add(new Label { Text = index + ": " + formats[index], Bounds = new Rectangle(6, index * 44 + 10, 330, 30) });
                form.Controls.Add(new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = formats[index], Value = new DateTime(2026, 11, 22, 14, 35, 46), RightToLeft = RightToLeft.No, RightToLeftLayout = false, Bounds = new Rectangle(340, index * 44 + 5, 330, 30) });
            }
            form.Show(); Application.DoEvents();
            using (var image = new Bitmap(form.ClientSize.Width, form.ClientSize.Height))
            { form.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size)); image.Save(Path.Combine(output, "date-direction-probe.png")); }
            form.Close();
        }
    }
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            string runtime = Path.GetFullPath(args[0]); output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e) { string path = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll"); return File.Exists(path) ? Assembly.LoadFrom(path) : null; };
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe")); Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            if (args.Length > 2 && args[2] == "--direction-probe") { DirectionProbe(); return 0; }
            Cases("en-US"); Cases("ar-SA");
            File.WriteAllText(Path.Combine(output, "native-date-rendering-results.txt"), "Passed=" + passed + " Failed=0");
            Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hwnd, IntPtr dc);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("gdi32.dll")] private static extern uint SetLayout(IntPtr dc, uint layout);
    [DllImport("gdi32.dll")] private static extern bool BitBlt(IntPtr destination, int x, int y, int width, int height, IntPtr source, int sourceX, int sourceY, int operation);
}
