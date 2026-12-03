using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

internal static class HeaderLayoutRegression
{
    private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static int passed;
    private static void Check(bool result, string message) { if (!result) throw new InvalidOperationException(message); passed++; }
    [STAThread] private static int Main(string[] args)
    {
        string runtime = args[0], output = args[1]; Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs request) { string path = Path.Combine(runtime, new AssemblyName(request.Name).Name + ".dll"); return File.Exists(path) ? Assembly.LoadFrom(path) : null; };
        try
        {
            Assembly product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
            product.GetType("Station_System.PetroXDpi").GetMethod("InitializeApplication", Flags).Invoke(null, null);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException); Application.EnableVisualStyles();
            using (var host = new Form { ClientSize = new Size(1920, 400), ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000) })
            using (var header = (Control)Activator.CreateInstance(product.GetType("Station_System.PL.PetroXHeader")))
            {
                var menu = new MenuStrip();
                string[] names = { "ملف", "إدارة الحسابات", "نظام المحطات", "الأمانات", "تقارير المحطات", "بيع وشراء العملات", "السندات", "تقارير دورية", "تقارير مالية", "الحماية", "تهيئة", "أخرى" };
                foreach (string name in names) menu.Items.Add(new ToolStripMenuItem(name));
                header.Dock = DockStyle.Top; host.Controls.Add(header);
                header.GetType().GetProperty("Menu").SetValue(header, menu, null); host.Show(); Application.DoEvents();
                Control logo = header.Controls.Cast<Control>().Single(control => control.Name == "petroxLogo");
                Control search = (Control)header.GetType().GetProperty("SearchControl").GetValue(header, null), tools = search.Parent;
                object preferences = product.GetType("Station_System.DisplayPreferences").GetMethod("CreateDefaults", Flags).Invoke(null, null);
                object style = preferences.GetType().GetProperty("MainMenu").GetValue(preferences, null);
                foreach (float points in new[] { 9f, 11f, 14f, 18f })
                using (var font = new Font("Tajawal", points, FontStyle.Bold))
                {
                    header.GetType().GetMethod("ApplyDisplayStyle", Flags).Invoke(header, new[] { style, font });
                    float largeFont = 0; int largeIcon = 0, largeHeight = 0;
                    foreach (int width in new[] { 1920, 1600, 1366, 1100, 900, 1920 })
                    {
                        host.ClientSize = new Size(width, 400); header.PerformLayout(); menu.PerformLayout(); Application.DoEvents();
                        string context = points + "pt/" + width;
                        Check(tools.Right <= menu.Left && menu.Right <= logo.Left, context + ": tools, menu and logo do not overlap");
                        Check(header.ClientRectangle.Contains(tools.Bounds) && header.ClientRectangle.Contains(menu.Bounds) && header.ClientRectangle.Contains(logo.Bounds), context + ": all header sections remain inside one strip");
                        Check(menu.Items.Cast<ToolStripItem>().All(item => item.Placement == ToolStripItemPlacement.Main && menu.ClientRectangle.Contains(item.Bounds)), context + ": every menu remains visible without overflow " + menu.ClientRectangle + " " + string.Join(";", menu.Items.Cast<ToolStripItem>().Select(item => item.Text + ":" + item.Placement + item.Bounds)));
                        Check(menu.Items.Cast<ToolStripItem>().Select(item => item.Bounds.Top).Distinct().Count() == 1, context + ": menus remain on one row");
                        Check(search.ClientRectangle.Contains(search.Controls.Cast<Control>().Single(control => control is TextBox).Bounds), context + ": search editor stays inside its frame");
                        foreach (Label label in tools.Controls.OfType<Label>())
                            Check(TextRenderer.MeasureText(label.Text, label.Font).Width <= label.Width, context + ": complete date and clock fit their labels");
                        if (largeFont == 0) { largeFont = menu.Font.Size; largeIcon = menu.ImageScalingSize.Width; largeHeight = header.Height; }
                        else if (width == 1920) Check(Math.Abs(menu.Font.Size - largeFont) < .01 && menu.ImageScalingSize.Width == largeIcon && header.Height == largeHeight, context + ": restoring width restores font, icons and height");
                        else Check(menu.Font.Size <= largeFont && menu.ImageScalingSize.Width <= largeIcon && header.Height <= largeHeight, context + ": smaller widths shrink content in one row");
                        if (points == 11 && (width == 1920 || width == 1366))
                            using (var bitmap = new Bitmap(header.Width, header.Height)) { header.DrawToBitmap(bitmap, header.ClientRectangle); bitmap.Save(Path.Combine(output, "header-" + width + ".png")); }
                    }
                }
                var editor = search.Controls.OfType<TextBox>().Single();
                foreach (Color background in new[] { Color.DarkSlateBlue, Color.LightSteelBlue })
                {
                    style.GetType().GetProperty("BackArgb").SetValue(style, background.ToArgb(), null);
                    style.GetType().GetProperty("ForeArgb").SetValue(style, Color.Maroon.ToArgb(), null);
                    header.GetType().GetMethod("ApplyDisplayStyle", Flags).Invoke(header, new object[] { style, host.Font });
                    editor.Focus();editor.Text = "كشف حساب";Application.DoEvents();
                    Check(editor.BackColor.ToArgb() == Color.White.ToArgb() && editor.ForeColor.GetBrightness() < .5f,
                        "readable input on a white field after menu palette changes");
                    using (var bitmap = new Bitmap(search.Width, search.Height))
                    {
                        search.DrawToBitmap(bitmap, search.ClientRectangle);
                        Check(bitmap.GetPixel(0,0).ToArgb() == background.ToArgb() && bitmap.GetPixel(6,bitmap.Height/2).ToArgb() == Color.White.ToArgb(),
                            "rounded corners retain the configured header color");
                    }
                }
            }
            Console.WriteLine("Passed " + passed + " responsive header checks. No database or settings access."); return 0;
        }
        catch (Exception error) { Console.WriteLine(error); return 1; }
    }
}
