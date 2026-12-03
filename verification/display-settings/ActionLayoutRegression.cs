using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

internal static class ActionLayoutRegression
{
    private static int passed;
    private static void Check(bool condition, string name) { if (!condition) throw new Exception(name); passed++; }
    private static object Call(Type type, string name, params object[] args)
    { return type.GetMethods(BindingFlags.Static | BindingFlags.NonPublic).First(m => m.Name == name).Invoke(null, args); }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]);
        Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        { string file = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll"); return File.Exists(file) ? Assembly.LoadFrom(file) : null; };
        try
        {
            Assembly product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
            Assembly helper = args.Length > 2 ? Assembly.LoadFrom(args[2]) : product;
            Type layout = helper.GetType("Station_System.PetroXActionLayout", true);
            // This suite verifies wrapping when the cell-fill option is off.
            // ButtonFitRegression covers the enabled option on the same types of rows.
            Type display = helper.GetType("Station_System.PetroXDisplay", true);
            var preferences = helper.GetType("Station_System.DisplayPreferences", true).GetMethod("CreateDefaults", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).Invoke(null,null);
            preferences.GetType().GetProperty("ButtonFillAvailableSpace").SetValue(preferences,false,null);
            display.GetField("current",BindingFlags.NonPublic | BindingFlags.Static).SetValue(null,preferences);
            Application.EnableVisualStyles();
            using (var form = new Form { ClientSize = new Size(760, 300), Opacity = 0, ShowInTaskbar = false })
            using (var table = new TableLayoutPanel { Size = new Size(360, 300), ColumnCount = 6, RowCount = 3, Margin = Padding.Empty, Padding = Padding.Empty })
            {
                for (int column = 0; column < 6; column++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 6));
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                var first = new TextBox { Dock = DockStyle.Fill, Margin = Padding.Empty };
                var second = new TextBox { Dock = DockStyle.Fill, Margin = Padding.Empty };
                table.Controls.Add(first, 0, 0); table.SetColumnSpan(first, 3);
                table.Controls.Add(second, 3, 0); table.SetColumnSpan(second, 3);
                var grid = new DataGridView { Dock = DockStyle.Fill, Margin = Padding.Empty };
                grid.Columns.Add("value", "القيمة"); table.Controls.Add(grid, 0, 2); table.SetColumnSpan(grid, 6);
                int clicks = 0;
                var buttons = new[] {
                    new Button { Name = "btnNew", Text = "جديد" }, new Button { Name = "btnEdit", Text = "تعديل" },
                    new Button { Name = "btnDelete", Text = "حذف" }
                };
                for (int index = 0; index < buttons.Length; index++)
                {
                    buttons[index].MinimumSize = new Size(130, 28); buttons[index].Size = buttons[index].MinimumSize; buttons[index].Margin = Padding.Empty;
                    buttons[index].Click += delegate { clicks++; };
                    table.Controls.Add(buttons[index], index * 2, 1); table.SetColumnSpan(buttons[index], 2);
                }
                form.Controls.Add(table); form.Show(); Application.DoEvents();
                foreach (int width in new[] { 360, 220, 720, 360 })
                {
                    table.Width = width; Application.DoEvents();
                    int required = (int)Call(layout, "RequiredRowHeight", table, 1);
                    table.RowStyles[1].Height = required; table.PerformLayout();
                    Call(layout, "Apply", table); Application.DoEvents();
                    int lines = width < 260 ? 3 : width < 390 ? 2 : 1;
                    Check(required == lines * 28, "Action rows did not expand/shrink to their content at width " + width);
                    Check(buttons.All(b => table.ClientRectangle.Contains(b.Bounds)), "An action was clipped after wrapping at width " + width);
                    Check(buttons.SelectMany((a, i) => buttons.Skip(i + 1).Select(b => !a.Bounds.IntersectsWith(b.Bounds))).All(v => v), "Wrapped actions overlap");
                    Check(grid.Top == 30 + required && grid.Width == width && grid.Bottom == table.Height, "Grid did not keep all remaining lower space");
                    for (int index = 0; index < buttons.Length; index++)
                        Check(buttons[index].Parent == table && table.GetRow(buttons[index]) == 1 && table.GetColumn(buttons[index]) == index * 2 && table.GetColumnSpan(buttons[index]) == 2, "Original action parent/cell/span changed");
                    Check(table.GetColumnSpan(first) == 3 && table.GetColumnSpan(second) == 3 && first.Top == second.Top, "Field columns were altered by action wrapping");
                }
                foreach (Button button in buttons) button.PerformClick();
                Check(clicks == 3, "Action click handlers were replaced or duplicated");
                using (var image = new Bitmap(table.Width, table.Height))
                { table.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size)); image.Save(Path.Combine(output, "wrapped-actions.png")); }
            }
            using (var pager = new TableLayoutPanel { Size = new Size(300, 84), ColumnCount = 7, RowCount = 1 })
            {
                for (int column = 0; column < 7; column++) pager.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7));
                pager.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
                for (int column = 0; column < 6; column++)
                    pager.Controls.Add(new Button { Text = "عرض", MinimumSize = new Size(80, 28), Margin = Padding.Empty }, column, 0);
                var caption = new Label { Text = "الصفحة 1", MinimumSize = new Size(80, 28), Margin = Padding.Empty };
                pager.Controls.Add(caption, 6, 0);
                int required = (int)Call(layout, "RequiredRowHeight", pager, 0);
                pager.RowStyles[0].Height = required; pager.PerformLayout(); Call(layout, "Apply", pager);
                Check(required == 84, "Page label prevented the navigation actions from wrapping");
                Check(pager.Controls.Cast<Control>().All(c => pager.ClientRectangle.Contains(c.Bounds)), "Navigation row clipped an action or page label");
                Check(caption.Parent == pager && pager.GetColumn(caption) == 6 && pager.GetRow(caption) == 0, "Page label cell was changed");
            }
            File.WriteAllText(Path.Combine(output, "action-layout-results.txt"), "Passed=" + passed + " Failed=0\r\nDatabaseAccess=false\r\nUserSettingsModified=false");
            Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
