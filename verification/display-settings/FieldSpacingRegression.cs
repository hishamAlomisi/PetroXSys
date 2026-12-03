using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class FieldSpacingRegression
{
    private static Assembly product;
    private static string output;
    private static int passed;
    private const BindingFlags all = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static Type Type(string name) { return product.GetType("Station_System." + name, true); }
    private static object Call(string type, string name, params object[] args)
    { return Type(type).GetMethods(all).Single(method => method.Name == name && method.GetParameters().Length == args.Length).Invoke(null, args); }
    private static object Get(object value, string name) { return value.GetType().GetProperty(name, all).GetValue(value, null); }
    private static void Set(object value, string name, object property) { value.GetType().GetProperty(name, all).SetValue(value, property, null); }
    private static void Check(bool value, string message) { if (!value) throw new Exception(message); passed++; }
    private static object Defaults() { return Call("DisplayPreferences", "CreateDefaults"); }
    private static void SetPadding(object style, int left, int top, int right, int bottom)
    { Set(style, "PaddingLeft", left); Set(style, "PaddingTop", top); Set(style, "PaddingRight", right); Set(style, "PaddingBottom", bottom); }
    private static void NativeInsets()
    {
        using (var form = new Form { ClientSize = new Size(520, 420), ShowInTaskbar = false, Opacity = 0 })
        {
            Control[] inputs = {
                new TextBox { Text = "text", AutoSize = false, BorderStyle = BorderStyle.None },
                new TextBox { Text = "multi\r\nline", Multiline = true, BorderStyle = BorderStyle.None },
                new ComboBox { DropDownStyle = ComboBoxStyle.DropDown, Text = "editable" },
                new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList },
                new DateTimePicker { Value = new DateTime(2026, 11, 22) },
                new NumericUpDown { Value = 12 }
            };
            int row = 0;
            foreach (Control input in inputs)
            {
                input.SetBounds(10, 10 + row++ * 54, 420, 46);
                var combo = input as ComboBox;
                if (combo != null) { combo.Items.Add("choice"); if (combo.DropDownStyle == ComboBoxStyle.DropDownList) combo.SelectedIndex = 0; }
                form.Controls.Add(input);
            }
            form.Show(); Application.DoEvents();
            foreach (Control input in inputs)
            {
                Size oldClient = input.ClientSize;
                Size oldBounds = input.Size;
                string oldText = input.Text;
                input.Padding = new Padding(7, 3, 11, 5);
                Call("PetroXCompactFields", "ApplyInputSpacing", input);
                Application.DoEvents();
                Check(input.Size == oldBounds, input.GetType().Name + " preserves original outer bounds");
                Check(input.ClientSize.Width == oldClient.Width - 18 && input.ClientSize.Height == Math.Max(1, oldClient.Height - 8),
                    input.GetType().Name + " exposes all four actual native client insets: " + oldClient + " -> " + input.ClientSize);
                Check(input.Text == oldText, input.GetType().Name + " preserves value/selection through frame recalculation");
                using (var bitmap = new Bitmap(input.Width, input.Height))
                {
                    input.DrawToBitmap(bitmap, new Rectangle(Point.Empty, input.Size));
                    bitmap.Save(Path.Combine(output, "native-padding-" + Array.IndexOf(inputs, input) + ".png"));
                }
                input.Padding = Padding.Empty;
                Call("PetroXCompactFields", "ApplyInputSpacing", input);
                Check(input.ClientSize == oldClient, input.GetType().Name + " reset removes native insets");
            }
            form.Close();
        }
    }
    private static int TextLeft(Bitmap bitmap, Color background)
    {
        int minimum = bitmap.Width;
        for (int y = 3; y < bitmap.Height - 3; y++)
            for (int x = 3; x < bitmap.Width - 3; x++)
            {
                Color pixel = bitmap.GetPixel(x, y);
                if (pixel.R < 90 && pixel.G < 90 && pixel.B < 90) minimum = Math.Min(minimum, x);
            }
        return minimum;
    }
    private static void Alignment(bool rtl)
    {
        object draft = Defaults();
        object labelStyle = Get(draft, "Label");
        Set(labelStyle, "BackArgb", Color.White.ToArgb()); Set(labelStyle, "ForeArgb", Color.Black.ToArgb());
        SetPadding(labelStyle, 8, 2, 10, 2);
        using (var form = new Form { ClientSize = new Size(580, 125), ShowInTaskbar = false, Opacity = 0 })
        using (var table = new TableLayoutPanel { Size = new Size(560, 50), Location = new Point(10, 10), ColumnCount = 2, RowCount = 1, CellBorderStyle = TableLayoutPanelCellBorderStyle.Single, RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No })
        {
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230)); table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            var label = new Label { Text = "اسم", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12f) };
            var input = new TextBox { Text = "value", Dock = DockStyle.Fill, AutoSize = false };
            // The caption is physically on the right for RTL and left for LTR.
            table.Controls.Add(label, 0, 0); table.Controls.Add(input, 1, 0); form.Controls.Add(table);
            form.Show(); Application.DoEvents();
            int[] x = new int[4];
            for (int option = 0; option < 4; option++)
            {
                Set(draft, "FieldLabelAlignment", Enum.ToObject(Type("FieldLabelAlignment"), option));
                Call("PetroXCompactFields", "ApplyPreview", table, label, input, draft);
                Check(table.CellBorderStyle == TableLayoutPanelCellBorderStyle.None, "Each field paints its own frame without a shared table border");
                table.PerformLayout(); Application.DoEvents();
                using (var bitmap = new Bitmap(label.Width, label.Height))
                {
                    label.DrawToBitmap(bitmap, new Rectangle(Point.Empty, label.Size));
                    x[option] = TextLeft(bitmap, Color.White);
                    bitmap.Save(Path.Combine(output, "label-" + (rtl ? "rtl" : "ltr") + "-" + option + ".png"));
                }
            }
            Check(x[1] < x[2] && x[2] < x[3], "Left, center and right stay physical in " + (rtl ? "RTL" : "LTR") + " labels: " + string.Join(",", x));
            Check(x[0] == (rtl ? x[1] : x[3]), "Default caption alignment faces its input in " + (rtl ? "RTL" : "LTR"));
            Check(label.Padding == new Padding(8, 2, 10, 2), "Label preserves configured internal padding");
            Set(labelStyle, "MarginLeft", 6); Set(labelStyle, "MarginRight", 8); Set(labelStyle, "MarginTop", 4); Set(labelStyle, "MarginBottom", 4);
            Call("PetroXCompactFields", "ApplyPreview", table, label, input, draft);
            table.PerformLayout(); Application.DoEvents();
            Check(label.Margin == new Padding(6, 4, 8, 4), "Field caption preserves four external margins");
            using (var bitmap = new Bitmap(table.Width, table.Height))
            {
                table.DrawToBitmap(bitmap, new Rectangle(Point.Empty, table.Size));
                int gapX = rtl ? label.Left - 3 : label.Right + 3;
                Check(bitmap.GetPixel(gapX, 2).ToArgb() == table.BackColor.ToArgb(), "Field frame leaves external margin gap uncolored");
                bitmap.Save(Path.Combine(output, "field-margin-" + (rtl ? "rtl" : "ltr") + ".png"));
            }
            form.Close();
        }
    }
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            string runtime = args[0]; output = args[1]; Directory.CreateDirectory(output);
            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs eventArgs)
            { string path = Path.Combine(runtime, new AssemblyName(eventArgs.Name).Name + ".dll"); return File.Exists(path) ? Assembly.LoadFrom(path) : null; };
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
            Call("PetroXDpi", "InitializeApplication");
            Type("PetroXDisplay").GetField("current", all).SetValue(null, Defaults());
            NativeInsets(); Alignment(true); Alignment(false);
            File.WriteAllText(Path.Combine(output, "field-spacing-results.txt"), "Passed=" + passed + " Failed=0");
            Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.WriteLine(error); return 1; }
    }
}
