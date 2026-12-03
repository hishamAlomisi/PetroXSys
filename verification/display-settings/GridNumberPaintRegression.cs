using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class GridNumberPaintRegression
{
    private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    private static int checks;
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr buttons, IntPtr point);

    // Record the actual string delivered to the native text cell, independently of its stored value.
    private sealed class ObservedCell : DataGridViewTextBoxCell
    {
        public object PaintedText;
        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex,
            DataGridViewElementStates state, object value, object formattedValue, string errorText,
            DataGridViewCellStyle style, DataGridViewAdvancedBorderStyle border, DataGridViewPaintParts parts)
        {
            PaintedText = formattedValue;
            base.Paint(graphics, clipBounds, cellBounds, rowIndex, state, value, formattedValue, errorText, style, border, parts);
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }

    private static void PaintGrid(DataGridView grid)
    {
        using (var bitmap = new Bitmap(grid.Width, grid.Height))
            grid.DrawToBitmap(bitmap, grid.ClientRectangle);
    }

    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            var runtime = Path.GetFullPath(args[0]);
            AppDomain.CurrentDomain.AssemblyResolve += (sender, e) =>
            {
                string path = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll");
                return File.Exists(path) ? Assembly.LoadFrom(path) : null;
            };
            Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            var app = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
            var display = app.GetType("Station_System.PetroXDisplay", true);
            var preferences = app.GetType("Station_System.DisplayPreferences", true).GetMethod("CreateDefaults", Static).Invoke(null, null);
            display.GetField("current", Static).SetValue(null, preferences);
            var apply = display.GetMethod("Apply", Static);
            var places = Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll")).GetType("dataAcess.DisplayNumbers", true).GetProperty("Places");

            using (var host = new Form { ClientSize = new Size(840, 250), StartPosition = FormStartPosition.Manual,
                Location = new Point(-5000,-5000), ShowInTaskbar = false })
            using (var report = (Form)Activator.CreateInstance(app.GetType("Station_System.PL.frm_TankQuantityReport", true)))
            using (var table = new DataTable())
            using (var grid = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false })
            {
                // Host the real report grid separately so showing it cannot start a database query.
                var reportGrid = (DataGridView)report.Controls.Find("gridReport", true)[0];
                host.Controls.Add(reportGrid);
                reportGrid.Dock = DockStyle.Fill;
                table.Columns.Add("الخزان", typeof(string));
                table.Columns.Add("الكمية المتبقية", typeof(decimal));
                table.Rows.Add("أ", 600.000m);
                table.Rows.Add("ب", 600.250m);
                table.Rows.Add("ج", -12.3456789m);
                reportGrid.DataSource = table;
                host.Show();
                reportGrid.Columns[1].DefaultCellStyle.Format = "N3";
                apply.Invoke(null, new object[] { reportGrid });
                reportGrid.Refresh();
                PaintGrid(reportGrid);
                Check(reportGrid.Rows.Count == 3, "Tank report lost rows");
                Check((decimal)reportGrid[1,2].Value == -12.3456789m, "Bound quantity changed");
                reportGrid.DataSource = null;
                PaintGrid(reportGrid);
                host.Controls.Remove(reportGrid);
                reportGrid.Dispose();

                host.Controls.Add(grid);
                grid.Columns.Add(new DataGridViewColumn(new ObservedCell()) { Name = "amount", HeaderText = "المبلغ", ValueType = typeof(decimal), Width = 180 });
                grid.Columns.Add(new DataGridViewColumn(new ObservedCell()) { Name = "code", HeaderText = "رقم الحساب" });
                grid.Columns.Add(new DataGridViewColumn(new ObservedCell()) { Name = "projected", HeaderText = "الرصيد", Width = 180 });
                grid.Columns.Add(new DataGridViewCheckBoxColumn { Name = "checked" });
                grid.Columns[0].DefaultCellStyle.Format = "0.0000000";
                grid.Rows.Add(600.2500000m, "001.020", "-1234.567891234567890123", true);
                grid.Rows.Add(600.0000000m, "", DBNull.Value, false);
                grid.Rows.Add(1.0005000m, "", "", false);
                grid.Rows.Add(15.1234567m, "", "", false);
                int customPaints = 0;
                grid.CellPainting += (sender, e) =>
                {
                    if (e.RowIndex != 2 || e.ColumnIndex != 0) return;
                    e.Paint(e.ClipBounds, e.PaintParts);
                    e.Handled = true;
                    customPaints++;
                };
                apply.Invoke(null, new object[] { grid });
                grid.CurrentCell = grid[0,0];
                foreach (int precision in new[] { 3, 0, 6 })
                {
                    places.SetValue(null, precision, null);
                    grid.Refresh();
                    PaintGrid(grid);
                    Check(Equals(((ObservedCell)grid[0,0]).PaintedText, precision == 0 ? "600" : "600.25"), "Wrong decimal display");
                    Check(Equals(((ObservedCell)grid[0,1]).PaintedText, "600"), "Trailing zeroes in whole amount");
                    Check(Equals(((ObservedCell)grid[2,0]).PaintedText, precision == 3 ? "-1,234.568" : precision == 0 ? "-1,235" : "-1,234.567891"), "Wrong projected decimal display");
                    Check(Equals(((ObservedCell)grid[1,0]).PaintedText, "001.020"), "Account code was reformatted");
                    Check(Equals(grid[0,0].FormattedValue, "600.2500000"), "Business-facing format changed");
                    Check(Equals(grid[2,0].Value, "-1234.567891234567890123") && Equals(grid[3,0].Value, true), "Stored values changed");
                    Check(customPaints > 0 && Equals(((ObservedCell)grid[0,2]).PaintedText, "1.0005000"), "Custom cell was repainted");
                }
                grid.CurrentCell = grid[0,3];
                places.SetValue(null, 3, null);
                var cellStyle = preferences.GetType().GetProperty("GridCell").GetValue(preferences, null);
                cellStyle.GetType().GetProperty("MarginLeft").SetValue(cellStyle, 3, null);
                PaintGrid(grid);
                Check(Equals(((ObservedCell)grid[0,3]).PaintedText, "15.123"), "Wrong display with cell margins and selection");
                Check(grid.BeginEdit(false) && ((TextBox)grid.EditingControl).Text == "15.1234567", "Editor lost its original precision");
                grid.EndEdit();
                Check(Equals(grid[0,3].Value, 15.1234567m), "Editing changed the amount");
                host.Controls.Remove(grid);
                // The account statement uses DotNetBar's DataGridViewX, which has its own selected-cell painter.
                var themedType = Assembly.LoadFrom(Path.Combine(runtime, "DevComponents.DotNetBar2.dll"))
                    .GetType("DevComponents.DotNetBar.Controls.DataGridViewX", true);
                using (var records = (DataGridView)Activator.CreateInstance(themedType))
                {
                    records.Dock = DockStyle.Fill;
                    records.EditMode = DataGridViewEditMode.EditProgrammatically;
                    records.AllowUserToAddRows = false;
                    records.Columns.Add(new DataGridViewColumn(new ObservedCell()) { Name = "debit", HeaderText = "مدين", Width = 240 });
                    string[] raw = { "119019.000000000000000000", "600.0000", "600.250000", "600.8888", "1000000", "50000.5" };
                    string[] expected = { "119,019", "600", "600.25", "600.889", "1,000,000", "50,000.5" };
                    foreach (string value in raw) records.Rows.Add(value);
                    host.Controls.Add(records);
                    apply.Invoke(null, new object[] { records });
                    for (int i = 0; i < raw.Length; i++)
                    {
                        var cell = (ObservedCell)records[0,i];
                        var rect = records.GetCellDisplayRectangle(0, i, true);
                        var point = new IntPtr((rect.Top + rect.Height / 2) << 16 | (rect.Left + rect.Width / 2));
                        SendMessage(records.Handle, 0x0201, new IntPtr(1), point);
                        SendMessage(records.Handle, 0x0202, IntPtr.Zero, point);
                        PaintGrid(records);
                        Check(cell.Selected && records.CurrentCell == cell, "Click did not select the record cell");
                        Check(Equals(cell.PaintedText, expected[i]), "Selected amount: expected " + expected[i] + ", got " + cell.PaintedText);
                        Check(Equals(cell.Value, raw[i]), "Selection modified the source amount");
                    }
                }
                host.Close();
            }
            Console.WriteLine("PASS " + checks + " grid painting checks");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
