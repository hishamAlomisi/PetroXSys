using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using LiveChartsCore.SkiaSharpView.VisualElements;
using LiveChartsCore.SkiaSharpView.Drawing.Geometries;
using SkiaSharp;
using LvcPadding = LiveChartsCore.Measure.Margin;

namespace Station_System.PL
{
    public sealed partial class DashboardView
    {
        static DashboardView()
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Station_System.Branding.Tajawal-Regular.ttf"))
                chartTypeface = (stream == null ? null : SKTypeface.FromStream(stream)) ?? SKTypeface.FromFamilyName("Segoe UI") ?? SKTypeface.Default;
            // LiveCharts owns per-paint resources; register the one shared font globally so
            // hiding/removing a series cannot dispose a typeface still used by other charts.
            LiveCharts.Configure(settings => settings.HasTextSettings(new TextSettings { DefaultTypeface = chartTypeface }).HasRenderingSettings(render =>
            {
                render.UseGPU = false;
                render.TryUseVSync = false;
                render.LiveChartsRenderLoopFPS = 30;
            }).UseRightToLeftSettings());
        }
        private DashboardNumberAnimator numbers;
        private CartesianChart weeklyChart, fuelChart, debtChart;
        private PieChart paymentChart;
        private DashboardRecordList pumpRecords, operationRecords, paymentRecords;
        private DashboardScrollBar fuelScroll, salesScroll;
        private Button salesNext, salesPrevious;
        private Label salesPageCaption;
        private readonly Dictionary<DateTime, decimal> salesByDate = new Dictionary<DateTime, decimal>();
        private List<DashboardDailySale> salesSource;
        private int salesSourceCount = -1;
        private DateTime? salesSourceUpdated;
        private DateTime? salesFirstDate;
        private DateTime salesRangeStart, salesRangeEnd, salesPageMonth;
        private DateTime[] salesVisibleDates = new DateTime[0];
        private bool updatingSales;
        private bool salesRangeInitialized;
        private DashboardScrollBar debtScroll;
        private LabelGeometry paymentPercent, paymentCaption;
        private DrawnLabelVisual paymentPercentElement, paymentCaptionElement;
        private bool paymentsUsePie;
        private bool paymentsNeutral;
        private string primaryPaymentName = string.Empty;
        private string paymentCaptionFitKey;
        private float chartScale;
        private readonly List<SolidColorPaint> chartPaints = new List<SolidColorPaint>();
        private static readonly SKTypeface chartTypeface;
        private readonly ObservableValue[] weekPoints = Enumerable.Range(0, 7).Select(i => new ObservableValue(0)).ToArray();
        private LineSeries<ObservableValue> weeklySeries;
        private readonly List<PieSeries<ObservableValue>> paymentSeries = new List<PieSeries<ObservableValue>>();
        private readonly List<ColumnSeries<ObservablePoint>> fuelSeries = new List<ColumnSeries<ObservablePoint>>();
        private ColumnSeries<ObservablePoint> fuelTrack;
        private readonly ObservablePoint[] fuelTracks = Enumerable.Range(0, 4).Select(i => new ObservablePoint(i, 100)).ToArray();
        private readonly ObservablePoint[] fuelPoints = Enumerable.Range(0, 4).Select(i => new ObservablePoint(i, 0)).ToArray();
        private readonly ObservablePoint[] debtPoints = Enumerable.Range(0, 3).Select(i => new ObservablePoint(i, 0)).ToArray();
        private readonly List<RowSeries<ObservablePoint>> debtSeries = new List<RowSeries<ObservablePoint>>();
        private decimal[] weeklyAmounts = new decimal[7];
        private decimal[] debtAmounts = new decimal[3];
        private double weeklyDivisor = 1d, debtDivisor = 1d;
        private string weeklyKey, fuelKey, paymentKey, debtKey;
        private bool initializingCharts;
        private bool nativeRefreshQueued;
        private readonly Color[] chartColors = { Teal, Amber, Red, Blue };
        public decimal?[] DisplayedMetricValues { get { return numbers == null ? new decimal?[8] : numbers.Values; } }
        public bool IsAnimating { get { return numbers != null && numbers.IsAnimating; } }

        private void InitializeCharts()
        {
            initializingCharts = true;
            numbers = new DashboardNumberAnimator(delegate { if (!IsDisposed) Invalidate(new Rectangle(0, 0, Width, (int)Math.Ceiling(284 * scale))); });
            weeklyChart = NewCartesian("weeklyChart");
            fuelChart = NewCartesian("fuelChart");
            debtChart = NewCartesian("debtChart");
            paymentChart = new PieChart
            {
                Name = "paymentChart", AccessibleName = "توزيع وسائل الدفع",
                LegendPosition = LegendPosition.Hidden, TooltipPosition = TooltipPosition.Hidden,
                AnimationsSpeed = TimeSpan.FromMilliseconds(450),
                EasingFunction = EasingFunctions.EaseOut, UpdaterThrottler = TimeSpan.FromMilliseconds(33),
                InitialRotation = -90, BackColor = Surface, DrawMargin = new LvcPadding(0)
            };
            for (int i = 0; i < 12; i++)
                paymentSeries.Add(new PieSeries<ObservableValue>
                {
                    Values = new[] { new ObservableValue(0) }, InnerRadius = 56,
                    MaxRadialColumnWidth = 30, HoverPushout = 0, Fill = ChartPaint(new[] { Teal, Blue, Red, Purple }[i % 4]),
                    Stroke = ChartPaint(Surface, 2), IsHoverable = false, IsVisible = false
                });
            paymentChart.Series = paymentSeries.ToArray();
            paymentPercent = new LabelGeometry { Text = string.Empty, TextSize = 24, Paint = ChartPaint(Ink),
                HorizontalAlign = LiveChartsCore.Drawing.Align.Middle, VerticalAlign = LiveChartsCore.Drawing.Align.Middle };
            paymentCaption = new LabelGeometry { Text = string.Empty, TextSize = 13, Paint = ChartPaint(Muted),
                HorizontalAlign = LiveChartsCore.Drawing.Align.Middle, VerticalAlign = LiveChartsCore.Drawing.Align.Middle };
            paymentPercentElement = new DrawnLabelVisual(paymentPercent) { IsVisible = false, ZIndex = 1000 };
            paymentCaptionElement = new DrawnLabelVisual(paymentCaption) { IsVisible = false, ZIndex = 1000 };
            // DrawnLabelVisual resets geometry alignment to Start in its constructor.
            paymentPercent.HorizontalAlign = paymentCaption.HorizontalAlign = LiveChartsCore.Drawing.Align.Middle;
            paymentPercent.VerticalAlign = paymentCaption.VerticalAlign = LiveChartsCore.Drawing.Align.Middle;
            paymentChart.VisualElements = new LiveChartsCore.Kernel.IChartElement[] { paymentPercentElement, paymentCaptionElement };
            weeklySeries = new LineSeries<ObservableValue>
            {
                Values = weekPoints, Name = "مبيعات الوقود", GeometrySize = 7, LineSmoothness = 0,
                Stroke = ChartPaint(Teal, 2), Fill = ChartPaint(Color.FromArgb(28, Teal)),
                GeometryFill = ChartPaint(Teal), GeometryStroke = ChartPaint(Color.White, 1),
                DataLabelsPaint = ChartPaint(Ink), DataLabelsSize = 14,
                DataLabelsPadding = new LiveChartsCore.Drawing.Padding(1),
                DataLabelsPosition = DataLabelsPosition.Top,
                DataLabelsFormatter = point => Number(weeklyAmounts[ClampIndex(point.Index, weeklyAmounts.Length)])
            };
            weeklyChart.Series = new ISeries[] { weeklySeries };
            weeklyChart.DrawMargin = new LvcPadding(58, 28, 29, 30);
            weeklyChart.XAxes = new[] { NewAxis(false) };
            weeklyChart.YAxes = new[] { NewAxis(true) };
            fuelTrack = new ColumnSeries<ObservablePoint>
            {
                Values = fuelTracks, IgnoresBarPosition = true, Fill = ChartPaint(Track), Stroke = null,
                MaxBarWidth = 160, Padding = 9, Rx = 7, Ry = 7, IsHoverable = false
            };
            for (int i = 0; i < 4; i++)
            {
                fuelSeries.Add(new ColumnSeries<ObservablePoint>
                {
                    Values = new[] { fuelPoints[i] }, IgnoresBarPosition = true,
                    Fill = ChartPaint(chartColors[i]), Stroke = null, MaxBarWidth = 160, Padding = 12, Rx = 6, Ry = 6
                });
            }
            fuelChart.Series = new ISeries[] { fuelTrack }.Concat(fuelSeries).ToArray();
            fuelChart.DrawMargin = new LvcPadding(4, 6, 4, 64);
            fuelChart.XAxes = new[] { NewAxis(false) };
            fuelChart.YAxes = new[] { new Axis { IsVisible = false, MinLimit = 0, MaxLimit = 100 } };
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                debtSeries.Add(new RowSeries<ObservablePoint>
                {
                    Values = new[] { debtPoints[i] }, IgnoresBarPosition = true,
                    Fill = ChartPaint(new[] { Teal, Amber, Red }[i]), Stroke = null,
                    MaxBarWidth = 9, Padding = 4, Rx = 4, Ry = 4,
                    DataLabelsPaint = ChartPaint(Muted), DataLabelsSize = 12, DataLabelsPadding = new LiveChartsCore.Drawing.Padding(1),
                    DataLabelsPosition = DataLabelsPosition.Top,
                    DataLabelsFormatter = point => Number(debtAmounts[index]) + " " + Currency
                });
            }
            debtChart.Series = debtSeries.ToArray();
            debtChart.DrawMargin = new LvcPadding(15, 36, 119, 18);
            debtChart.XAxes = new[] { new Axis { IsVisible = false } };
            debtChart.YAxes = new[] { NewAxis(false) };
            fuelScroll = new DashboardScrollBar { Name = "fuelScroll", Orientation = Orientation.Horizontal, Visible = false, SmallChange = 1, LargeChange = 4, TabStop = true };
            fuelScroll.ValueChanged += delegate { if (!initializingCharts) UpdateFuel(true); };
            salesScroll = new DashboardScrollBar { Name = "salesScroll", Orientation = Orientation.Horizontal, Visible = false, SmallChange = 1, LargeChange = 7, TabStop = true };
            salesScroll.ValueChanged += delegate { if (!initializingCharts && !updatingSales) UpdateWeekly(); };
            salesPrevious = NewSalesButton("salesPrevious", "‹", "الشهر السابق");
            salesNext = NewSalesButton("salesNext", "عرض المزيد ›", "عرض الشهر التالي");
            salesPrevious.Click += delegate { ChangeSalesMonth(-1); };
            salesNext.Click += delegate { ChangeSalesMonth(1); };
            salesPageCaption = new Label { Name = "salesPageCaption", AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.No, Font = smallFont, AccessibleName = "تواريخ صفحة المبيعات", Visible = false };
            debtScroll = new DashboardScrollBar { Name = "debtScroll", Orientation = Orientation.Vertical, Visible = false, SmallChange = 1, LargeChange = 3, TabStop = true };
            debtScroll.ValueChanged += delegate { if (!initializingCharts) UpdateDebt(true); };
            weeklyChart.GetDrawnControl().MouseWheel += delegate(object sender, MouseEventArgs e) { ScrollChartWheel(salesScroll, e); };
            fuelChart.GetDrawnControl().MouseWheel += delegate(object sender, MouseEventArgs e) { ScrollChartWheel(fuelScroll, e); };
            debtChart.GetDrawnControl().MouseWheel += delegate(object sender, MouseEventArgs e) { ScrollChartWheel(debtScroll, e); };
            pumpRecords = new DashboardRecordList { Name = "pumpRecords" };
            operationRecords = new DashboardRecordList { Name = "operationRecords" };
            paymentRecords = new DashboardRecordList { Name = "paymentRecords" };
            Controls.AddRange(new Control[] { weeklyChart, fuelChart, debtChart, paymentChart, pumpRecords, operationRecords, paymentRecords, fuelScroll, debtScroll, salesScroll, salesPrevious, salesNext, salesPageCaption });
            initializingCharts = false;
            ApplyChartTheme();
        }

        private static void ScrollChartWheel(DashboardScrollBar bar, MouseEventArgs e)
        {
            if (!bar.Visible) return;
            bar.ScrollBy(-(long)e.Delta * Math.Max(1, SystemInformation.MouseWheelScrollLines) * bar.SmallChange / 120);
            var handled = e as HandledMouseEventArgs;
            if (handled != null) handled.Handled = true;
        }

        private Button NewSalesButton(string name, string text, string accessibleName)
        {
            return new Button { Name = name, Text = text, AccessibleName = accessibleName, Visible = false,
                FlatStyle = FlatStyle.Flat, Font = smallFont, Cursor = Cursors.Hand, TabStop = true,
                Padding = Padding.Empty, TextAlign = ContentAlignment.MiddleCenter, RightToLeft = RightToLeft.Yes,
                UseCompatibleTextRendering = true };
        }

        private void ChangeSalesMonth(int direction)
        {
            if (!SalesAvailable || (direction < 0 && salesPageMonth <= MonthStart(salesRangeStart))
                || (direction > 0 && salesPageMonth >= MonthStart(salesRangeEnd))) return;
            salesPageMonth = salesPageMonth.AddMonths(direction);
            updatingSales = true;
            try { salesScroll.Value = 0; }
            finally { updatingSales = false; }
            weeklyKey = null;
            UpdateWeekly(); LayoutChartControls(); Invalidate();
        }

        private bool SalesAvailable { get { return snapshot != null && snapshot.Loaded && snapshot.DailySales != null; } }
        private static DateTime MonthStart(DateTime date) { return new DateTime(date.Year, date.Month, 1); }

        private CartesianChart NewCartesian(string name)
        {
            return new CartesianChart
            {
                Name = name, BackColor = Surface,
                LegendPosition = LegendPosition.Hidden, TooltipPosition = TooltipPosition.Hidden,
                AnimationsSpeed = TimeSpan.FromMilliseconds(450), EasingFunction = EasingFunctions.EaseOut,
                UpdaterThrottler = TimeSpan.FromMilliseconds(33)
            };
        }

        private SolidColorPaint ChartPaint(Color color, float stroke = 0)
        {
            var paint = new SolidColorPaint(new SKColor(color.R, color.G, color.B, color.A), stroke);
            chartPaints.Add(paint);
            return paint;
        }

        private Axis NewAxis(bool separators)
        {
            return new Axis
            {
                LabelsPaint = ChartPaint(Muted), SeparatorsPaint = separators ? ChartPaint(Border, 1) : null,
                TextSize = 12, MinStep = 1, UnitWidth = 1
            };
        }

        private void UpdateCharts()
        {
            if (weeklyChart == null) return;
            pumpRecords.SetData(snapshot, DashboardRecordKind.Pumps);
            operationRecords.SetData(snapshot, DashboardRecordKind.Operations);
            paymentRecords.SetData(snapshot, DashboardRecordKind.Payments);
            UpdateWeekly(); UpdateFuel(false); UpdatePayments(); UpdateDebt(false);
            LayoutChartControls();
            QueueNativeChartRefresh();
        }

        private void QueueNativeChartRefresh()
        {
            if (nativeRefreshQueued || !IsHandleCreated || !Visible || IsDisposed || Disposing || weeklyChart == null) return;
            nativeRefreshQueued = true;
            BeginInvoke((MethodInvoker)delegate
            {
                try
                {
                    if (IsDisposed || Disposing || !IsHandleCreated || !Visible) return;
                    RefreshNativeChart(weeklyChart, weeklyChart.GetDrawnControl(), weeklyChart.CoreChart);
                    RefreshNativeChart(fuelChart, fuelChart.GetDrawnControl(), fuelChart.CoreChart);
                    RefreshNativeChart(debtChart, debtChart.GetDrawnControl(), debtChart.CoreChart);
                    RefreshNativeChart(paymentChart, paymentChart.GetDrawnControl(), paymentChart.CoreChart);
                }
                finally { nativeRefreshQueued = false; }
            });
        }

        private static void RefreshNativeChart(Control view, Control renderer, LiveChartsCore.Chart core)
        {
            if (view.IsDisposed || !view.Visible || renderer == null || renderer.IsDisposed || core == null) return;
            view.CreateControl(); renderer.CreateControl();
            // A native frame is required before LiveCharts accepts a measurement after
            // an initially hidden canvas becomes visible in the permanent dashboard tab.
            renderer.Refresh();
            if (!core.IsLoaded) core.Load();
            core.Update(new LiveChartsCore.Kernel.ChartUpdateParams { IsAutomaticUpdate = false, Throttling = false });
        }

        private void UpdateWeekly()
        {
            var source = SalesAvailable ? snapshot.DailySales : null;
            DateTime start = snapshot == null ? DateTime.Today : snapshot.PeriodStart.Date;
            DateTime end = snapshot == null ? start : snapshot.PeriodEnd.Date;
            if (end == DateTime.MinValue) end = snapshot == null ? DateTime.Today : snapshot.Date.Date;
            bool rebuild = !ReferenceEquals(salesSource, source) || salesSourceCount != (source == null ? 0 : source.Count)
                || salesSourceUpdated != (snapshot == null ? null : snapshot.UpdatedAt) || end != salesRangeEnd;
            if (rebuild)
            {
                salesByDate.Clear();
                salesFirstDate = null;
                if (source != null) foreach (var item in source)
                    if (item != null && item.Date.Date <= end)
                    {
                        salesByDate[item.Date.Date] = item.Liters;
                        if (!salesFirstDate.HasValue || item.Date.Date < salesFirstDate.Value) salesFirstDate = item.Date.Date;
                    }
                salesSource = source; salesSourceCount = source == null ? 0 : source.Count;
                salesSourceUpdated = snapshot == null ? null : snapshot.UpdatedAt;
            }
            // An open-ended period begins at its first actual sale, not year 0001.
            if (start == DateTime.MinValue) start = salesFirstDate ?? end;
            if (start > end) start = end;
            bool changedRange = start != salesRangeStart || end != salesRangeEnd;
            if (changedRange || !salesRangeInitialized)
            {
                salesRangeStart = start; salesRangeEnd = end; salesPageMonth = MonthStart(start);
                salesRangeInitialized = true;
                updatingSales = true;
                try { salesScroll.Value = 0; }
                finally { updatingSales = false; }
            }
            DateTime pageStart = salesPageMonth < start ? start : salesPageMonth;
            DateTime monthEnd = new DateTime(salesPageMonth.Year, salesPageMonth.Month, DateTime.DaysInMonth(salesPageMonth.Year, salesPageMonth.Month));
            DateTime pageEnd = monthEnd > end ? end : monthEnd;
            int days = (int)(pageEnd - pageStart).TotalDays + 1;
            updatingSales = true;
            try
            {
                salesScroll.Maximum = Math.Max(6, days - 1);
                if (salesScroll.Value > Math.Max(0, days - 7)) salesScroll.Value = Math.Max(0, days - 7);
            }
            finally { updatingSales = false; }
            salesScroll.Visible = SalesAvailable && days > 7;
            bool multipleMonths = MonthStart(start) != MonthStart(end);
            salesNext.Visible = salesPrevious.Visible = SalesAvailable && multipleMonths;
            salesPrevious.Enabled = salesPageMonth > MonthStart(start);
            salesNext.Enabled = salesPageMonth < MonthStart(end);
            salesPageCaption.Visible = SalesAvailable;
            salesPageCaption.Text = pageStart.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture) + " – " + pageEnd.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
            int offset = Math.Min(salesScroll.Value, Math.Max(0, days - 7));
            salesVisibleDates = SalesAvailable ? Enumerable.Range(0, Math.Min(7, days)).Select(i => pageStart.AddDays(offset + i)).ToArray() : new DateTime[0];
            var rows = salesVisibleDates.Select(date => { decimal liters; salesByDate.TryGetValue(date, out liters);
                return new DashboardDailySale { Date = date, Liters = liters }; }).ToArray();
            string key = dataAcess.DisplayNumbers.Places + "|" + string.Join("|", rows.Select(x => x.Date.Ticks + ":" + ExactKey(x.Liters)));
            weeklyChart.Visible = SalesAvailable;
            LayoutChartControls();
            if (key == weeklyKey) return;
            weeklyKey = key;
            weeklyAmounts = rows.Select(x => x.Liters).Concat(Enumerable.Repeat(0m, 7)).Take(7).ToArray();
            weeklyDivisor = PlotDivisor(weeklyAmounts);
            weeklySeries.Values = weekPoints.Take(rows.Length).ToArray();
            for (int i = 0; i < rows.Length; i++) weekPoints[i].Value = (double)rows[i].Liters / weeklyDivisor;
            var xAxis = weeklyChart.XAxes.First();
            xAxis.IsInverted = true;
            SetAxisLabels(xAxis, rows.Select(x => x.Date.ToString("MM/dd", CultureInfo.InvariantCulture)).ToArray());
            xAxis.MinLimit = -.4; xAxis.MaxLimit = Math.Max(.6, rows.Length - .6);
            var yAxis = weeklyChart.YAxes.First();
            double min = rows.Length == 0 ? 0 : Math.Min(0, rows.Min(x => (double)x.Liters / weeklyDivisor));
            double max = rows.Length == 0 ? 1 : Math.Max(0, rows.Max(x => (double)x.Liters / weeklyDivisor));
            double span = Math.Max(1e-10, max - min);
            yAxis.MinLimit = min < 0 ? min - span * .12 : 0;
            yAxis.MaxLimit = max <= min ? min + 1 : max + span * .55;
            yAxis.MinStep = span / 5;
            yAxis.Labeler = value => PlotLabel(value * weeklyDivisor);
        }

        private void UpdateFuel(bool force)
        {
            var rows = HasValues(snapshot == null ? null : snapshot.FuelStocks) ? snapshot.FuelStocks : null;
            int count = rows == null ? 0 : rows.Count;
            fuelChart.Visible = count > 0;
            fuelScroll.Visible = count > 4;
            fuelScroll.Maximum = Math.Max(3, count - 1);
            if (fuelScroll.Value > Math.Max(0, count - 4)) fuelScroll.Value = Math.Max(0, count - 4);
            int start = Math.Min(fuelScroll.Value, Math.Max(0, count - 4));
            var visibleRows = rows == null ? new DashboardFuelStock[0] : rows.Skip(start).Take(4).ToArray();
            string key = dataAcess.DisplayNumbers.Places + "|" + start + "|" + string.Join("|", visibleRows.Select(x => x.TankId + ":" + x.Name + ":" + x.MaterialName + ":" + ExactKey(x.Liters) + ":" + x.Capacity));
            if (!force && key == fuelKey) return;
            fuelKey = key;
            fuelTrack.Values = fuelTracks.Take(visibleRows.Length).ToArray();
            for (int i = 0; i < 4; i++)
            {
                fuelSeries[i].IsVisible = i < visibleRows.Length;
                if (i >= visibleRows.Length) continue;
                var item = visibleRows[i];
                double percentage = TankPercentage(item);
                fuelPoints[i].Y = Math.Max(0, Math.Min(100, percentage));
                Recolor(fuelSeries[i].Fill, TankLevelColor(percentage));
            }
            var axis = fuelChart.XAxes.First();
            SetAxisLabels(axis, visibleRows.Select(x => (x.Name ?? "—") + " • " + (x.MaterialName ?? "—") + "\n"
                + Number(x.Liters) + " / " + (x.Capacity.HasValue ? Number(x.Capacity.Value) : "—") + " لتر\n"
                + (x.Capacity.HasValue && x.Capacity.Value > 0 ? PlotLabel(TankPercentage(x)) + "%" : "السعة غير محددة")).ToArray());
            axis.IsInverted = true;
            axis.MinLimit = -.5; axis.MaxLimit = Math.Max(.5, visibleRows.Length - .5);
        }

        private static double TankPercentage(DashboardFuelStock item)
        { return item.Capacity.HasValue && item.Capacity.Value > 0 ? (double)item.Liters / (double)item.Capacity.Value * 100d : 0; }
        private static Color TankLevelColor(double percentage)
        { return percentage < 30 ? Red : percentage < 50 ? Amber : percentage < 85 ? Blue : Teal; }

        private void UpdatePayments()
        {
            var rows = HasValues(snapshot == null ? null : snapshot.Payments) ? snapshot.Payments.Where(x => x != null).ToArray() : new DashboardPayment[0];
            string key = dataAcess.DisplayNumbers.Places + "|" + string.Join("|", rows.Select(x => x.Name + ":" + ExactKey(x.Amount)));
            bool pie = rows.Length > 0;
            paymentsUsePie = pie;
            paymentChart.Visible = pie;
            if (key == paymentKey) return;
            paymentKey = key;
            // Sectors describe relative magnitudes; the record list retains every original
            // signed amount. Bound native geometries to twelve sectors, including a remainder.
            double maximum = rows.Length == 0 ? 0 : rows.Max(x => Math.Abs((double)x.Amount));
            bool neutral = pie && maximum == 0;
            paymentsNeutral = neutral;
            var sectors = rows.Length > 12 ? rows.OrderByDescending(x => Math.Abs((double)x.Amount)).Take(11).ToArray() : rows;
            double normalizedTotal = maximum == 0 ? 0 : rows.Sum(x => Math.Abs((double)x.Amount) / maximum);
            if (pie && !neutral)
            {
                int main = 0;
                for (int i = 1; i < rows.Length; i++) if (Math.Abs((double)rows[i].Amount) > Math.Abs((double)rows[main].Amount)) main = i;
                paymentPercent.Text = PlotLabel(Math.Abs((double)rows[main].Amount) / maximum / normalizedTotal * 100) + "%";
                primaryPaymentName = rows[main].Name ?? string.Empty;
            }
            else { paymentPercent.Text = "0%"; primaryPaymentName = "لا يوجد رصيد"; }
            paymentChart.AccessibleDescription = "يوضح المخطط أحجام الأرصدة؛ تحتفظ قائمة الحسابات بالقيم الموجبة والسالبة كاملة.";
            for (int i = 0; i < paymentSeries.Count; i++)
            {
                bool remainder = rows.Length > 12 && i == 11;
                paymentSeries[i].IsVisible = pie && (neutral ? i == 0 : i < sectors.Length || remainder);
                if (neutral) { paymentSeries[i].Values.First().Value = i == 0 ? 100 : 0; Recolor(paymentSeries[i].Fill, Track); continue; }
                if (!paymentSeries[i].IsVisible) { paymentSeries[i].Values.First().Value = 0; continue; }
                paymentSeries[i].Name = remainder ? "بقية الحسابات" : sectors[i].Name ?? string.Empty;
                double magnitude = remainder ? Math.Max(0, normalizedTotal - sectors.Sum(x => Math.Abs((double)x.Amount) / maximum))
                    : Math.Abs((double)sectors[i].Amount) / maximum;
                paymentSeries[i].Values.First().Value = magnitude * 100;
                int colorIndex = remainder ? 3 : Array.IndexOf(rows, sectors[i]);
                Recolor(paymentSeries[i].Fill, new[] { Teal, Blue, Red, Purple }[colorIndex % 4]);
            }
        }

        private void FitPaymentCaption(float maxWidth, float maxHeight)
        {
            string value = (primaryPaymentName ?? string.Empty).Trim();
            int suffix = value.LastIndexOf(" (", StringComparison.Ordinal);
            if (suffix > 0 && value.EndsWith(")", StringComparison.Ordinal)) value = value.Substring(0, suffix);
            string key = value + "|" + maxWidth + "|" + maxHeight + "|" + paymentCaption.TextSize;
            if (key == paymentCaptionFitKey) return;
            paymentCaptionFitKey = key;
            paymentCaption.MaxWidth = maxWidth;
            paymentCaption.Text = value;
            var measured = paymentCaption.Measure();
            if (measured.Width <= maxWidth && measured.Height <= maxHeight) return;
            int[] elements = StringInfo.ParseCombiningCharacters(value);
            int low = 0, high = Math.Max(0, elements.Length - 1);
            while (low < high)
            {
                int middle = (low + high + 1) / 2;
                paymentCaption.Text = value.Substring(0, elements[middle]) + "…";
                measured = paymentCaption.Measure();
                if (measured.Width <= maxWidth && measured.Height <= maxHeight) low = middle;
                else high = middle - 1;
            }
            paymentCaption.Text = (low == 0 ? string.Empty : value.Substring(0, elements[low])) + "…";
            measured = paymentCaption.Measure();
            if (measured.Width > maxWidth || measured.Height > maxHeight) paymentCaption.Text = string.Empty;
        }

        private void UpdateDebt(bool force)
        {
            var rows = HasValues(snapshot == null ? null : snapshot.DebtAges) ? snapshot.DebtAges : null;
            int count = rows == null ? 0 : rows.Count;
            debtChart.Visible = count > 0; debtScroll.Visible = count > 3;
            debtScroll.Maximum = Math.Max(2, count - 1);
            if (debtScroll.Value > Math.Max(0, count - 3)) debtScroll.Value = Math.Max(0, count - 3);
            int start = Math.Min(debtScroll.Value, Math.Max(0, count - 3));
            var visibleRows = rows == null ? new DashboardDebtAge[0] : rows.Skip(start).Take(3).ToArray();
            string key = dataAcess.DisplayNumbers.Places + "|" + start + "|" + string.Join("|", visibleRows.Select(x => x.Name + ":" + ExactKey(x.Amount)));
            if (!force && key == debtKey) return;
            debtKey = key;
            debtAmounts = visibleRows.Select(x => x.Amount).Concat(Enumerable.Repeat(0m, 3)).Take(3).ToArray();
            debtDivisor = PlotDivisor(debtAmounts);
            for (int i = 0; i < 3; i++)
            {
                debtSeries[i].IsVisible = i < visibleRows.Length;
                debtPoints[i].Y = (double)debtAmounts[i] / debtDivisor;
            }
            var axis = debtChart.YAxes.First();
            SetAxisLabels(axis, visibleRows.Select(x => x.Name ?? "—").ToArray());
            axis.IsInverted = true; axis.Position = AxisPosition.End;
            axis.MinLimit = -.5; axis.MaxLimit = Math.Max(.5, visibleRows.Length - .5);
            var xAxis = debtChart.XAxes.First();
            double minimum = Math.Min(0, debtAmounts.Min(x => (double)x / debtDivisor));
            double maximum = Math.Max(0, debtAmounts.Max(x => (double)x / debtDivisor));
            double span = Math.Max(1, maximum - minimum);
            xAxis.MinLimit = minimum - span * .03;
            xAxis.MaxLimit = maximum + span * .05;
        }

        private static double PlotDivisor(IEnumerable<decimal> amounts)
        {
            double maximum = amounts.Select(x => Math.Abs((double)x)).DefaultIfEmpty(0).Max();
            return maximum > 1e9 || (maximum > 0 && maximum < 1e-6) ? maximum : 1d;
        }
        private static string ExactKey(decimal value) { return value.ToString(CultureInfo.InvariantCulture); }
        private static void SetAxisLabels(LiveChartsCore.Kernel.Sketches.ICartesianAxis axis, string[] labels)
        {
            // Custom labelers return a valid string even while old ticks fade after shrinking a series.
            axis.Labels = null;
            axis.IsVisible = labels.Length > 0;
            axis.Labeler = value =>
            {
                double rounded = Math.Round(value);
                if (rounded < 0 || rounded >= labels.Length || Math.Abs(value - rounded) > .01) return string.Empty;
                return labels[(int)rounded] ?? string.Empty;
            };
        }
        private static int ClampIndex(int index, int count) { return Math.Max(0, Math.Min(Math.Max(0, count - 1), index)); }
        private static string PlotLabel(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return string.Empty;
            try { return Number(Convert.ToDecimal(value)); }
            catch (OverflowException) { return value.ToString(dataAcess.DisplayNumbers.Mask, CultureInfo.CurrentCulture); }
        }

        private void ApplyChartTheme()
        {
            if (weeklyChart == null) return;
            foreach (Control child in Controls) child.BackColor = Surface;
            foreach (var bar in Controls.OfType<DashboardScrollBar>()) bar.DarkMode = darkMode;
            salesPageCaption.ForeColor = Muted;
            foreach (var button in new[] { salesNext, salesPrevious }) { button.ForeColor = Blue; button.FlatAppearance.BorderColor = Border; }
            pumpRecords.DarkMode = operationRecords.DarkMode = paymentRecords.DarkMode = darkMode;
            Recolor(paymentPercent.Paint, Ink); Recolor(paymentCaption.Paint, Muted);
            // Update shared brushes in place; theme changes do not allocate additional chart resources.
            Recolor(weeklySeries.DataLabelsPaint, Ink);
            foreach (var axis in weeklyChart.XAxes.Concat(weeklyChart.YAxes).Concat(fuelChart.XAxes).Concat(debtChart.YAxes))
                Recolor(axis.LabelsPaint, Muted);
            foreach (var axis in weeklyChart.YAxes) Recolor(axis.SeparatorsPaint, Border);
            Recolor(fuelTrack.Fill, Track);
            foreach (var series in debtSeries) Recolor(series.DataLabelsPaint, Muted);
            foreach (var series in paymentSeries) Recolor(series.Stroke, Surface);
            if (paymentsNeutral) Recolor(paymentSeries[0].Fill, Track);
            QueueNativeChartRefresh();
        }
        private static void Recolor(object value, Color color)
        {
            var paint = value as SolidColorPaint;
            if (paint != null) paint.Color = new SKColor(color.R, color.G, color.B, color.A);
        }

        private void DisposeCharts()
        {
            if (numbers != null) numbers.Dispose();
            foreach (Control child in Controls.Cast<Control>().ToArray()) child.Dispose();
            chartPaints.Clear();
            // The registered typeface lives for the application, shared by a bounded set
            // of chart paints. Disposing it here would invalidate a newly opened dashboard.
        }

        private void ApplyChartScale()
        {
            if (Math.Abs(chartScale - scale) < .01f) return;
            chartScale = scale;
            weeklyChart.DrawMargin = new LvcPadding(58 * scale, 28 * scale, 29 * scale, 30 * scale);
            fuelChart.DrawMargin = new LvcPadding(4 * scale, 6 * scale, 4 * scale, 64 * scale);
            debtChart.DrawMargin = new LvcPadding(15 * scale, 36 * scale, 119 * scale, 18 * scale);
            weeklySeries.GeometrySize = 7 * scale;
            weeklySeries.DataLabelsSize = 14 * scale;
            foreach (var axis in weeklyChart.XAxes.Concat(weeklyChart.YAxes).Concat(fuelChart.XAxes).Concat(debtChart.YAxes)) axis.TextSize = 12 * scale;
            foreach (var series in debtSeries) { series.DataLabelsSize = 12 * scale; series.MaxBarWidth = 9 * scale; series.DataLabelsPadding = new LiveChartsCore.Drawing.Padding(1 * scale); }
            fuelTrack.Padding = 9 * scale; fuelTrack.MaxBarWidth = 160 * scale;
            foreach (var series in fuelSeries) { series.Padding = 12 * scale; series.MaxBarWidth = 160 * scale; }
            paymentPercent.TextSize = 24 * scale; paymentCaption.TextSize = 13 * scale;
        }
    }
}
