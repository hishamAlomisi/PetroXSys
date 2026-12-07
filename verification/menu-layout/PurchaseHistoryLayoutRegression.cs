using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using dataAcess.Presentation;
using Tabs = System.Windows.Controls.TabControl;

internal static partial class MenuLayoutRegression
{
    private static void PurchaseHistoryLayoutCases(string output)
    {
        TypeOf("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags).SetValue(null, 96);
        using (var form = Construct("frmBuies"))
        using (var host = new Form { ClientSize = new Size(1280, 720), ShowInTaskbar = false, Opacity = 0,
            StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000) })
        {
            RemoveBusinessEvents(form);
            form.TopLevel = false;
            form.Dock = DockStyle.Fill;
            host.Controls.Add(form);
            var tabsHost = (ElementHost)Named(form, "purchaseInvoiceTabs");
            var tabs = (Tabs)tabsHost.Child;
            var history = (DataGridView)Named(form, "purchaseInvoiceHistory");
            var details = (DataGridView)Named(form, "dgvPumps");
            Control refresh = Named(form, "buttonX13");
            var mode = (ComboBox)Named(form, "cmbShow");
            var date = (DateTimePicker)Named(form, "dtp_show");
            mode.SelectedIndex = 0;
            date.Value = new DateTime(2026, 12, 5);
            Apply(form, 9);
            ShowGeometryOnly(form, host);
            Check(tabs.SelectedIndex == 0 && details.Visible && !history.Visible && !mode.Visible,
                "purchase invoice starts on the entry tab");
            Check(!All(form).Any(c => new[] { "buttonX4", "buttonX10", "buttonX11", "buttonX12", "lblPage" }.Contains(c.Name)),
                "saved invoices replace the page navigation icons");

            using (var invoices = MakePurchaseHistory(date.Value))
            using (var rows = MakePurchaseDetails())
            {
                CheckInvoiceHistoryOnFirstOpen(form, tabs, history, refresh, invoices);
                Func<Control, Rectangle> rect = c => c.RectangleToScreen(c.ClientRectangle);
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
                    string context = "purchase history " + size.Width + "/" + points;
                    Rectangle ledger = rect(history), historyBox = rect(history.Parent), detailGrid = rect(details), page = rect(form);
                    Rectangle historyCard = (Rectangle)surface.GetType().GetField("cardBounds", flags).GetValue(surface);
                    Check(history.Visible && details.Visible && !Named(form, "txtBillNumber").Visible &&
                        history.ReadOnly && history.SelectionMode == DataGridViewSelectionMode.FullRowSelect,
                        context + " shows the read-only invoice ledger while keeping the detail grid visible");
                    Check(historyCard == entryCard && page.Contains(historyBox) && historyBox.Width == rect(tabsHost).Width &&
                        page.Contains(ledger) && historyBox.Contains(ledger) &&
                        ledger.Top > rect(refresh).Bottom && ledger.Top - rect(refresh).Bottom <= 12 &&
                        history.Parent.ClientRectangle.Contains(history.Bounds) && ledger.Height >= size.Height / 5 &&
                        page.Contains(detailGrid) && detailGrid == entryDetails && detailGrid.Top > historyBox.Bottom && detailGrid.Height >= 60 &&
                        !form.HorizontalScroll.Visible && !form.VerticalScroll.Visible,
                        context + " invoice heads stay in the upper card and details stay in the lower grid " + ledger + " / " + detailGrid);
                    Check(rect(Named(form, "recordTitle")).Bottom <= rect(tabsHost).Top &&
                        rect(tabsHost).Bottom <= rect(mode).Top && mode.Parent == date.Parent &&
                        rect(date).Right <= rect(mode).Left && rect(refresh).Right <= rect(date).Left &&
                        Math.Abs(rect(mode).Top + rect(mode).Bottom - rect(refresh).Top - rect(refresh).Bottom) <= 4 &&
                        new Control[] { mode, date, refresh }.All(c => c.Visible && VisibleClip(c, form).Contains(rect(c))),
                        context + " type, date and refresh share one row below the tabs");
                    Check(history.Rows.Count == invoices.Rows.Count && history.Columns["thedate"].DefaultCellStyle.Format == "dd/MM/yyyy",
                        context + " one row per saved invoice and formatted dates");
                    mode.SelectedIndex = 1;
                    Check(!date.Enabled, context + " all-invoices mode disables the date");
                    mode.SelectedIndex = 0;
                    Check(date.Enabled, context + " date mode enables the date");
                    if (size.Width == 1280 && points == 9) Capture(form, output, "purchase-invoice-history");
                }

                Application.DoEvents();
                CheckNativeRecordCellAppearance(form, history);
                CheckPurchaseHistorySelection(form, tabs, history, rows);
                Check(tabs.SelectedIndex == 0 && !history.Visible && details.Visible && !mode.Visible,
                    "double-clicking the sorted saved invoice returns to its editor");
                Check(Named(form, "txtBillNumber").Text == "456" && Named(form, "txtNote").Text == "ملاحظة الفاتورة" &&
                    details.Rows.Cast<DataGridViewRow>().Any(row => !row.IsNewRow && row.Cells["المادة"].Value.ToString() == "بنزين") &&
                    new[] { "btnTankDistribution", "buttonX8", "buttonX9" }.All(name => Named(form, name).Enabled),
                    "the chosen invoice retains its data, material and original actions");
                CheckNativeRecordCellAppearance(form, details);
                host.ClientSize = new Size(1280, 720);
                form.Bounds = host.ClientRectangle;
                Apply(form, 9);
                var newInvoice = Named(form, "buttonX1");
                var save = Named(form, "buttonX6");
                var exit = Named(form, "buttonX2");
                var distribution = Named(form, "btnTankDistribution");
                Point newPosition = newInvoice.PointToScreen(Point.Empty), savePosition = save.PointToScreen(Point.Empty);
                Point exitPosition = exit.PointToScreen(Point.Empty), distributionPosition = distribution.PointToScreen(Point.Empty);
                Check(newPosition.Y == savePosition.Y && newPosition.X >= savePosition.X + save.Width &&
                    exitPosition.Y == distributionPosition.Y && exitPosition.X + exit.Width <= distributionPosition.X,
                    "entry keeps new and exit in their respective action rows");
                Capture(form, output, "purchase-invoice-entry");
                CheckPurchaseNameSuggestions(form);
                CheckInvoiceHistoryReadLifecycle(form, tabs, history, invoices);
            }
        }
    }

    private static void CheckNativeRecordCellAppearance(Form form, DataGridView grid)
    {
        var bounds = grid.Bounds;
        var gridSizing = grid.AutoSizeColumnsMode;
        var columns = grid.Columns.Cast<DataGridViewColumn>().ToArray();
        var modes = columns.Select(column => column.AutoSizeMode).ToArray();
        var fixedWidths = columns.Where(column => column.InheritedAutoSizeMode == DataGridViewAutoSizeColumnMode.None)
            .ToDictionary(column => column, column => column.Width);
        var original = TypeOf("PetroXDisplay").GetField("current", flags).GetValue(null);
        var prefs = original.GetType().GetMethod("Clone").Invoke(original, null);
        var style = prefs.GetType().GetProperty("GridCell").GetValue(prefs, null);
        var kind = style.GetType();
        kind.GetProperty("FontFamily").SetValue(style, "Tahoma", null);
        kind.GetProperty("FontSize").SetValue(style, 11.25f, null);
        kind.GetProperty("PaddingLeft").SetValue(style, 7, null);
        kind.GetProperty("PaddingRight").SetValue(style, 9, null);
        Action<object> apply = value =>
        {
            if (grid.GetType().Name == "RecordLedger") grid.GetType().GetMethod("ApplyDisplay", flags).Invoke(grid, new[] { value });
            else Call("RecordNativeStyle", "ApplyGrid", grid, value, form);
        };
        using (var previousFont = new Font("Arial", 9f, FontStyle.Bold))
        {
            var index = grid.Columns.Cast<DataGridViewColumn>().First(column => column.Visible).Index;
            var existing = new DataGridViewCellStyle { Font = previousFont, Padding = new Padding(3) };
            try
            {
                foreach (var weight in new[] { FontStyle.Bold | FontStyle.Italic, FontStyle.Regular })
                {
                    kind.GetProperty("FontStyle").SetValue(style, weight, null);
                    apply(prefs);
                    var format = new DataGridViewCellFormattingEventArgs(index, 0, "نص تجريبي", typeof(string), existing.Clone());
                    typeof(DataGridView).GetMethod("OnCellFormatting", flags, null,
                        new[] { typeof(DataGridViewCellFormattingEventArgs) }, null).Invoke(grid, new object[] { format });
                    Check(format.CellStyle.Font.Name == "Tahoma" && format.CellStyle.Font.Style == weight &&
                        Math.Abs(format.CellStyle.Font.SizeInPoints - 11.25f) < .02f &&
                        format.CellStyle.Padding == new Padding(7, 0, 9, 0), grid.Name + " applies record text and padding " + weight);
                    Check(grid.Bounds == bounds && grid.AutoSizeColumnsMode == gridSizing &&
                        modes.SequenceEqual(columns.Select(column => column.AutoSizeMode)) &&
                        fixedWidths.All(column => column.Key.Width == column.Value),
                        grid.Name + " retains its bounds, fixed widths and existing auto-sizing");
                }
            }
            finally { apply(original); }
        }
    }

    private static void SetInvoiceReader(DataGridView history, Func<string, CancellationToken, SqlParameter[], Task<DataTable>> reader)
    {
        var view = history.Parent;
        view.GetType().GetField("readRecords", flags).SetValue(view, reader);
    }

    private static void CheckPurchaseHistorySelection(Form form, Tabs tabs, DataGridView history, DataTable rows)
    {
        form.GetType().GetField("entryListsReady", flags).SetValue(form, true);
        var earlier = new TaskCompletionSource<DataTable>();
        var selected = new TaskCompletionSource<DataTable>();
        CancellationToken earlierToken = default(CancellationToken);
        long requested = 0;
        SetInvoiceReader(history, (query, token, parameters) =>
        {
            requested = Convert.ToInt64(parameters.Single().Value);
            if (requested == 405)
            {
                earlierToken = token;
                return earlier.Task;
            }
            return selected.Task;
        });
        history.Sort(history.Columns["id"], System.ComponentModel.ListSortDirection.Ascending);
        var click = typeof(DataGridView).GetMethod("OnCellClick", flags);
        var doubleClick = typeof(DataGridView).GetMethod("OnCellDoubleClick", flags);
        int firstIndex = history.Rows.Cast<DataGridViewRow>().Single(row =>
            Convert.ToInt32(((DataRowView)row.DataBoundItem)["id"]) == 405).Index;
        click.Invoke(history, new object[] { new DataGridViewCellEventArgs(0, firstIndex) });
        Check(tabs.SelectedIndex == 1 && requested == 0 && !earlierToken.CanBeCanceled,
            "a single click selects an invoice row without opening it or reading details");
        foreach (int number in new[] { 405, 456 })
        {
            int index = history.Rows.Cast<DataGridViewRow>().Single(row =>
                Convert.ToInt32(((DataRowView)row.DataBoundItem)["id"]) == number).Index;
            doubleClick.Invoke(history, new object[] { new DataGridViewCellEventArgs(0, index) });
        }
        bool responsive = false;
        form.BeginInvoke(new Action(() => responsive = true));
        DrainInvoiceRead(() => responsive);
        Check(tabs.SelectedIndex == 1 && responsive && earlierToken.IsCancellationRequested && requested == 456,
            "purchase remains responsive and reads details for the latest sorted row");

        var staleRows = rows.Clone();
        staleRows.Rows.Add(19, "سولار", 3m, 12m, 36m, 405, 1, 2);
        selected.SetResult(rows.Copy());
        DrainInvoiceRead(() => tabs.SelectedIndex == 0);
        earlier.SetResult(staleRows);
        DrainWpf();
    }

    private static void CheckPurchaseNameSuggestions(Form form)
    {
        var driver = (ComboBox)Named(form, "txtDriver");
        var receiver = (ComboBox)Named(form, "cmbReciever");
        driver.Text = "اسم قيد الكتابة";
        receiver.Text = "مستلم الفاتورة";
        var names = new DataTable();
        names.Columns.Add("nameKind", typeof(int));
        names.Columns.Add("personName", typeof(string));
        names.Rows.Add(0, "سائق سابق");
        names.Rows.Add(1, "مستلم سابق");
        form.GetType().GetMethod("ApplyInvoiceNames", flags).Invoke(form, new object[] { names });
        Check(driver.Items.Contains("سائق سابق") && receiver.Items.Contains("مستلم سابق") &&
            driver.Text == "اسم قيد الكتابة" && receiver.Text == "مستلم الفاتورة",
            "loading purchase name suggestions preserves the current input");
    }

    private static void CheckInvoiceHistoryReadLifecycle(Form form, Tabs tabs, DataGridView grid, DataTable invoices)
    {
        tabs.SelectedIndex = 1;
        Application.DoEvents();
        var view = grid.Parent;
        var records = (OpeningRecords)view.GetType().GetField("records", flags).GetValue(view);
        var bind = form.GetType().GetMethod("BindInvoiceHistory", flags);
        var stale = new TaskCompletionSource<DataTable>();
        CancellationToken staleToken = default(CancellationToken);
        bool staleApplied = false;
        var older = records.LoadAsync(token => { staleToken = token; return stale.Task; },
            table => { staleApplied = true; table.Dispose(); });
        bool uiRan = false;
        form.BeginInvoke(new Action(() => uiRan = true));
        DrainInvoiceRead(() => uiRan);
        Check(uiRan && grid.Visible && !older.IsCompleted, form.Name + " remains responsive during a pending history read");

        var current = invoices.Copy();
        var newer = records.LoadAsync(token => Task.FromResult(current), table => bind.Invoke(form, new object[] { table }));
        DrainInvoiceRead(() => newer.IsCompleted);
        stale.SetResult(invoices.Clone());
        DrainInvoiceRead(() => older.IsCompleted);
        Check(newer.Status == TaskStatus.RanToCompletion && older.Status == TaskStatus.RanToCompletion &&
            staleToken.IsCancellationRequested && !staleApplied && ReferenceEquals(grid.DataSource, current),
            form.Name + " binds the latest result when an older read finishes afterward");

        var closing = new TaskCompletionSource<DataTable>();
        CancellationToken closingToken = default(CancellationToken);
        var pending = records.LoadAsync(token => { closingToken = token; return closing.Task; },
            table => { staleApplied = true; table.Dispose(); });
        view.Dispose();
        closing.SetResult(invoices.Clone());
        DrainInvoiceRead(() => pending.IsCompleted);
        Check(pending.Status == TaskStatus.RanToCompletion && closingToken.IsCancellationRequested && !staleApplied,
            form.Name + " discards pending history results when the view closes");
        current.Dispose();
    }

    private static void DrainInvoiceRead(Func<bool> done)
    {
        var timeout = System.Diagnostics.Stopwatch.StartNew();
        while (!done() && timeout.ElapsedMilliseconds < 2000)
        {
            Application.DoEvents();
            Thread.Sleep(1);
        }
    }

    private static void CheckInvoiceHistoryOnFirstOpen(Form form, Tabs tabs, DataGridView grid, Control refresh, DataTable invoices)
    {
        tabs.SelectedIndex = 1;
        Application.DoEvents();
        string context = form.Name + " first open";
        Check(grid.Parent == refresh.Parent && grid.Parent.Name.EndsWith("HistoryView", StringComparison.Ordinal) &&
            grid.Parent.ClientRectangle.Contains(grid.Bounds), context + " filters and grid are inside the same tab content");
        Check(grid.Visible && grid.ColumnHeadersVisible && grid.Columns.GetColumnCount(DataGridViewElementStates.Visible) > 0 &&
            grid.Rows.Count == 0 && grid.Height > grid.ColumnHeadersHeight, context + " grid and headers appear before data arrives");

        var bind = form.GetType().GetMethod("BindInvoiceHistory", flags);
        using (var empty = invoices.Clone())
        {
            bind.Invoke(form, new object[] { empty });
            Application.DoEvents();
            Check(grid.Visible && grid.Rows.Count == 0, context + " binding an empty result keeps the grid visible");
            bind.Invoke(form, new object[] { invoices });
            Application.DoEvents();
            Check(grid.Visible && grid.Rows.Count == invoices.Rows.Count, context + " refresh fills the visible grid");
        }
    }

    private static DataTable MakePurchaseHistory(DateTime date)
    {
        var invoices = new DataTable();
        invoices.Columns.Add("id", typeof(long));
        invoices.Columns.Add("EntryID", typeof(long));
        invoices.Columns.Add("thedate", typeof(DateTime));
        foreach (string name in new[] { "moredName", "currencyName", "driverName", "trakNumber", "pushType", "pushAccountName",
            "moredNote", "notes", "receiverName" })
            invoices.Columns.Add(name);
        foreach (string name in new[] { "billtotal", "puyAmount", "PaidAmount" })
            invoices.Columns.Add(name, typeof(decimal));
        for (int id = 456; id >= 405; id--)
            invoices.Rows.Add(id, id + 1000, date, "شركة النفط اليمنية", "يمني", "اسم السائق", "1234", "نقداً", "الصندوق الرئيسي",
                "ملاحظات المورد", "ملاحظة الفاتورة", "اسم المستلم", 2100m, 1300m, 800m);
        return invoices;
    }

    private static DataTable MakePurchaseDetails()
    {
        var rows = new DataTable();
        rows.Columns.Add("رقم", typeof(long));
        rows.Columns.Add("المادة");
        foreach (string name in new[] { "الكمية", "سعر اللتر", "القيمة" }) rows.Columns.Add(name, typeof(decimal));
        foreach (string name in new[] { "BuyEntryID", "materialID", "storageID" }) rows.Columns.Add(name, typeof(long));
        rows.Rows.Add(18, "بنزين", 30m, 70m, 2100m, 456, 2, 1);
        return rows;
    }
}
