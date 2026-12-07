using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using Tabs = System.Windows.Controls.TabControl;

internal static partial class MenuLayoutRegression
{
    private static void SinglePumpHistoryLayoutCases(string output)
    {
        TypeOf("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags).SetValue(null, 96);
        using (var form = Construct("frmDailySalse2"))
        using (var host = new Form { ClientSize = new Size(1280, 720), ShowInTaskbar = false, Opacity = 0,
            StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000) })
        using (var invoices = MakeSinglePumpInvoices())
        using (var readings = MakeSinglePumpReadings())
        using (var shifts = new DataTable())
        {
            RemoveBusinessEvents(form);
            form.TopLevel = false;
            form.Dock = DockStyle.Fill;
            host.Controls.Add(form);
            var tabsHost = (ElementHost)Named(form, "singlePumpInvoiceTabs");
            var tabs = (Tabs)tabsHost.Child;
            var history = (DataGridView)Named(form, "dataGridViewX1");
            var details = (DataGridView)Named(form, "dgvPumps");
            var mode = (ComboBox)Named(form, "cmbShow");
            var date = (DateTimePicker)Named(form, "dtp_show");
            var shift = (ComboBox)Named(form, "cmbTime");
            Control refresh = Named(form, "btnRefreshInvoices");
            mode.SelectedIndex = 0;
            date.Value = new DateTime(2026, 12, 5);
            shifts.Columns.Add("id", typeof(int));
            shifts.Columns.Add("workTime");
            shifts.Rows.Add(1, "صباحي");
            shifts.Rows.Add(2, "مسائي");
            shift.DisplayMember = "workTime";
            shift.ValueMember = "id";
            shift.DataSource = shifts;
            Apply(form, 9);
            ShowGeometryOnly(form, host);
            Check(tabs.SelectedIndex == 0 && details.Visible && !history.Visible && !mode.Visible && !refresh.Visible,
                "the single-pump screen opens on the entry tab");
            CheckSinglePumpCardWidth(form);
            host.ClientSize = new Size(800, 650);
            form.Bounds = host.ClientRectangle;
            Apply(form, 9);
            CheckSinglePumpCardWidth(form);
            host.ClientSize = new Size(1280, 720);
            form.Bounds = host.ClientRectangle;
            Apply(form, 9);
            CheckInvoiceHistoryOnFirstOpen(form, tabs, history, refresh, invoices);
            Func<Control, Rectangle> rect = item => item.RectangleToScreen(item.ClientRectangle);
            var click = typeof(DataGridView).GetMethod("OnCellClick", flags);
            var doubleClick = typeof(DataGridView).GetMethod("OnCellDoubleClick", flags);

            foreach (var size in new[] { new Size(1280, 720), new Size(900, 650) })
            foreach (float points in new[] { 9f, 14f })
            {
                host.ClientSize = size;
                form.Bounds = host.ClientRectangle;
                tabs.SelectedIndex = 0;
                Apply(form, points);
                Rectangle entryDetails = rect(details);
                Control surface = Named(form, "recordFormSurface");
                Rectangle entryCard = (Rectangle)surface.GetType().GetField("cardBounds", flags).GetValue(surface);
                tabs.SelectedIndex = 1;
                Apply(form, points);
                string context = "single-pump " + size.Width + "/" + points;
                Rectangle bounds = rect(history), historyBox = rect(history.Parent), detailGrid = rect(details), page = rect(form);
                Rectangle historyCard = (Rectangle)surface.GetType().GetField("cardBounds", flags).GetValue(surface);
                Check(history.Visible && details.Visible && history.ReadOnly && history.SelectionMode == DataGridViewSelectionMode.FullRowSelect &&
                    !Named(form, "txtBillNumber").Visible,
                    context + " history shows saved invoice heads while retaining the lower detail grid");
                Check(historyCard == entryCard && page.Contains(historyBox) && historyBox.Width == rect(tabsHost).Width &&
                    page.Contains(bounds) && historyBox.Contains(bounds) &&
                    bounds.Top > rect(refresh).Bottom && bounds.Top - rect(refresh).Bottom <= 12 &&
                    history.Parent.ClientRectangle.Contains(history.Bounds) && bounds.Height >= page.Height / 5 &&
                    page.Contains(detailGrid) && detailGrid == entryDetails && detailGrid.Top > historyBox.Bottom && detailGrid.Height >= 60 && !form.VerticalScroll.Visible,
                    context + " invoice heads remain in the upper card with the details grid below");
                Check(rect(tabsHost).Bottom <= rect(mode).Top && mode.Parent == date.Parent &&
                    rect(date).Right <= rect(mode).Left && rect(refresh).Right <= rect(date).Left &&
                    new Control[] { mode, date, refresh }.All(c => c.Visible && VisibleClip(c, form).Contains(rect(c))),
                    context + " type, date, and refresh fit on one row below the tabs");
                Check(history.Rows.Count == invoices.Rows.Count && !history.Columns.Contains("EntryID") &&
                    history.Columns["التاريخ"].DefaultCellStyle.Format == "dd/MM/yyyy",
                    context + " grid has one row per invoice with display columns only");
                mode.SelectedIndex = 1;
                Check(!date.Enabled, context + " all-invoices mode disables the date");
                mode.SelectedIndex = 0;
                Check(date.Enabled, context + " date mode enables the date");
                if (size.Width == 1280 && points == 9) Capture(form, output, "single-pump-history");
            }

            host.ClientSize = new Size(1280, 720);
            form.Bounds = host.ClientRectangle;
            Apply(form, 9);
            history.Sort(history.Columns["رقم الفاتورة"], System.ComponentModel.ListSortDirection.Ascending);
            var pendingReadings = new TaskCompletionSource<DataTable>();
            int reads = 0;
            SetInvoiceReader(history, (query, token, parameters) =>
            {
                reads++;
                return pendingReadings.Task;
            });
            foreach (int number in new[] { 4, 456 })
            {
                tabs.SelectedIndex = 1;
                Application.DoEvents();
                int index = history.Rows.Cast<DataGridViewRow>().Single(row =>
                    Convert.ToInt32(((DataRowView)row.DataBoundItem)["رقم الفاتورة"]) == number).Index;
                click.Invoke(history, new object[] { new DataGridViewCellEventArgs(0, index) });
                Check(tabs.SelectedIndex == 1 && reads == (number == 4 ? 0 : 1),
                    "single-clicking an invoice only selects its row " + number);
                doubleClick.Invoke(history, new object[] { new DataGridViewCellEventArgs(0, index) });
                if (number == 4)
                {
                    bool responsive = false;
                    form.BeginInvoke(new Action(() => responsive = true));
                    DrainInvoiceRead(() => responsive);
                    Check(responsive && tabs.SelectedIndex == 1 && reads == 1, "double-click waits for readings without blocking input");
                    pendingReadings.SetResult(readings.Copy());
                }
                DrainInvoiceRead(() => tabs.SelectedIndex == 0);
                Check(tabs.SelectedIndex == 0 && !history.Visible && details.Visible &&
                    Named(form, "txtBillNumber").Text == number.ToString(),
                    "double-clicking a sorted result opens the exact selected invoice " + number);
                Check(details.Rows.Cast<DataGridViewRow>().Count(row => !row.IsNewRow) == 1 &&
                    details.Rows[0].Cells["المضخة"].Value.ToString() == (number == 4 ? "مضخة 1" : "مضخة 2") &&
                    Convert.ToInt32(shift.SelectedValue) == (number == 4 ? 1 : 2) &&
                    Named(form, "buttonX8").Enabled && Named(form, "buttonX9").Enabled,
                    "selected invoice keeps its reading, shift and original actions " + number);
            }
            Check(reads == 1, "unchanged single-pump readings are reused while opening another saved invoice");

            Control previous = Named(form, "txtPerRead").Parent;
            Control current = Named(form, "txtCurrentRead").Parent;
            int spacing = rect(current).Top - rect(previous).Bottom;
            int cardHeight = rect(details).Top - rect(Named(form, "recordTitle")).Top;
            Check(spacing >= 0 && spacing <= 4 && cardHeight <= 405,
                "the entry card uses compact rows and leaves room for details, gap=" + spacing + ", height=" + cardHeight);
            Check(new[] { "cmbPump", "cmbMaterial", "cmbWorker", "txtPerRead", "txtCurrentRead", "dtp" }.Select(n => Named(form, n))
                .All(c => c.Visible && VisibleClip(c, form).Contains(rect(c)) && c.Height <= c.Font.Height + c.Padding.Vertical + 16),
                "compact entry preserves complete single-line editors");
            Capture(form, output, "single-pump-entry");
            CheckInvoiceHistoryReadLifecycle(form, tabs, history, invoices);
        }
    }

    private static void CheckSinglePumpCardWidth(Form form)
    {
        Control surface = Named(form, "recordFormSurface");
        Type type = surface.GetType();
        double scale = Convert.ToDouble(type.GetProperty("DesignScaleFactor", flags).GetValue(surface, null));
        Func<int, int> pixels = value => Math.Max(1, (int)Math.Round(value * scale));
        int available = surface.ClientSize.Width - 2 * pixels(10);
        var board = type.GetField("board", flags).GetValue(surface);
        int ideal = (int)board.GetType().GetProperty("IdealWidth", flags).GetValue(board, null);
        var history = form.GetType().GetProperty("InvoiceHistory", flags).GetValue(form, null);
        int filterWidth = (int)history.GetType().GetProperty("MinimumBarWidth", flags).GetValue(history, null);
        int inset = 2 * pixels(6);
        int previous = Math.Min(available, Math.Max(filterWidth + inset, Math.Max(pixels(180), Math.Min(pixels(1100), ideal + inset))));
        int expected = Math.Min(available, (int)Math.Round(previous * 1.20, MidpointRounding.AwayFromZero));
        var card = (Rectangle)type.GetField("cardBounds", flags).GetValue(surface);
        Check(card.Width == expected && Math.Abs(2 * card.Left + card.Width - surface.ClientSize.Width) <= 1,
            form.ClientSize.Width + " centered entry card grows from " + previous + " to " + expected + " (actual " + card.Width + ")");
        Console.WriteLine("Single-pump entry card width " + card.Width + " at viewport " + form.ClientSize.Width);
    }

    private static DataTable MakeSinglePumpInvoices()
    {
        var invoices = new DataTable();
        foreach (string name in new[] { "رقم الفاتورة", "EntryID", "shiftID" }) invoices.Columns.Add(name, typeof(int));
        invoices.Columns.Add("التاريخ", typeof(DateTime));
        foreach (string name in new[] { "قيمة الفاتورة", "المدفوع", "المتبقي" }) invoices.Columns.Add(name, typeof(decimal));
        foreach (string name in new[] { "العملة", "طريقة الدفع", "الحساب", "ملاحظات", "المستخدم", "وقت الادخال", "deffAccount" })
            invoices.Columns.Add(name);
        invoices.Rows.Add(456, 1456, 2, new DateTime(2026, 12, 5), 2100m, 900m, 1200m, "يمني", "نقداً", "الصندوق",
            "الفاتورة المسائية", "مستخدم تجريبي", "18:00", "حساب المتبقي");
        invoices.Rows.Add(4, 1004, 1, new DateTime(2026, 12, 5), 1600m, 1600m, 0m, "يمني", "نقداً", "الصندوق",
            "الفاتورة الصباحية", "مستخدم تجريبي", "09:00", "حساب المتبقي");
        for (int i = 5; i < 55; i++)
            invoices.Rows.Add(i, 1000 + i, 1, new DateTime(2026, 12, 5), 1600m, 1600m, 0m, "يمني", "نقداً", "الصندوق",
                "فاتورة تجريبية", "مستخدم تجريبي", "09:00", "حساب المتبقي");
        return invoices;
    }

    private static DataTable MakeSinglePumpReadings()
    {
        var rows = new DataTable();
        rows.Columns.Add("رقم", typeof(int));
        rows.Columns.Add("المضخة");
        rows.Columns.Add("المادة");
        foreach (string name in new[] { "القراءة السابقة", "القراءة الحالية", "فارق القراءة", "سعر اللتر", "القيمة" })
            rows.Columns.Add(name, typeof(decimal));
        rows.Columns.Add("اسم العامل");
        foreach (string name in new[] { "st_EntryID", "pumpID", "materialID", "workerID", "storageID", "lastPrice", "amanat", "pendingAmanat" })
            rows.Columns.Add(name, typeof(int));
        rows.Columns.Add("savedAmanat", typeof(bool));
        rows.Rows.Add(18, "مضخة 1", "بنزين", 100m, 120m, 20m, 80m, 1600m, "عامل", 4, 1, 2, 1, 2, 60, 0, 0, true);
        rows.Rows.Add(19, "مضخة 2", "بنزين", 200m, 230m, 30m, 70m, 2100m, "عامل", 456, 2, 2, 1, 2, 60, 0, 0, true);
        return rows;
    }
}
