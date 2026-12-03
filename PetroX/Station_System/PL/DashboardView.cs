using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Station_System.PL
{
    /// <summary>Station overview, rendered from an interchangeable snapshot provider.</summary>
    public sealed partial class DashboardView : UserControl
    {
        private Color Ink { get { return darkMode ? Color.FromArgb(242, 248, 255) : Color.FromArgb(27, 47, 75); } }
        private Color Muted { get { return darkMode ? Color.FromArgb(189, 207, 230) : Color.FromArgb(90, 111, 138); } }
        private Color Border { get { return darkMode ? Color.FromArgb(45, 96, 143) : Color.FromArgb(192, 212, 232); } }
        private Color Surface { get { return darkMode ? Color.FromArgb(14, 44, 78) : Color.White; } }
        private Color Track { get { return darkMode ? Color.FromArgb(29, 56, 89) : Color.FromArgb(237, 243, 250); } }
        private bool darkMode = true;
        public bool DarkMode { get { return darkMode; } set { darkMode = value; BackColor = value ? PetroXBrand.Navy : Color.FromArgb(239, 245, 251); ApplyChartTheme(); ApplyConfiguredTheme(); Invalidate(); } }
        private static readonly Color Teal = Color.FromArgb(0, 221, 145);
        private static readonly Color Blue = Color.FromArgb(19, 180, 255);
        private static readonly Color Amber = Color.FromArgb(255, 196, 24);
        private static readonly Color Red = Color.FromArgb(255, 91, 92);
        private static readonly Color Purple = Color.FromArgb(199, 127, 246);
        private const float PumpRowHeight = 68f;
        private readonly Font headingFont = PetroXTypography.Create(26f, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly Font titleFont = PetroXTypography.Create(17f, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly Font bodyFont = PetroXTypography.Create(15f, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font smallFont = PetroXTypography.Create(13f, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font valueFont = PetroXTypography.Create(33f, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly Font chartValueFont = PetroXTypography.Create(15f, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly Font donutValueFont = PetroXTypography.Create(24f, FontStyle.Bold, GraphicsUnit.Pixel);
        private DashboardSnapshot snapshot;
        private float scale = 1f;
        private bool updatingScroll;
        private DashboardScrollBar dashboardHorizontalScroll, dashboardVerticalScroll;
        private Point viewportOffset;
        private Size viewportSize, scrollContentSize;
        private readonly Dictionary<Control, Rectangle> childClips = new Dictionary<Control, Rectangle>();
        private readonly Dictionary<Control, Region> childClipRegions = new Dictionary<Control, Region>();
        public Point DashboardScrollOffset { get { return new Point(-viewportOffset.X, -viewportOffset.Y); } }
        public Size ScrollContentSize { get { return scrollContentSize; } }

        public DashboardView()
        {
            Name = "dashboardView";
            AccessibleName = "لوحة إحصائيات المحطة";
            AccessibleRole = AccessibleRole.Pane;
            AutoScroll = false;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = PetroXBrand.Navy;
            RightToLeft = RightToLeft.No;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            InitializeViewportScrollBars();
            InitializeCharts();
            UpdateScrollSize();
            QueueNativeChartRefresh();
        }

        private void InitializeViewportScrollBars()
        {
            dashboardHorizontalScroll = new DashboardScrollBar { Name = "dashboardHorizontalScroll", Orientation = Orientation.Horizontal, Visible = false, SmallChange = 48 };
            dashboardVerticalScroll = new DashboardScrollBar { Name = "dashboardVerticalScroll", Orientation = Orientation.Vertical, Visible = false, SmallChange = 68 };
            dashboardHorizontalScroll.ValueChanged += ViewportScrollChanged;
            dashboardVerticalScroll.ValueChanged += ViewportScrollChanged;
            Controls.AddRange(new Control[] { dashboardHorizontalScroll, dashboardVerticalScroll });
        }

        private void ViewportScrollChanged(object sender, EventArgs e)
        {
            if (updatingScroll) return;
            viewportOffset = new Point(-dashboardHorizontalScroll.Value, -dashboardVerticalScroll.Value);
            LayoutChartControls(); Invalidate();
            QueueNativeChartRefresh();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            var bar = (ModifierKeys & Keys.Shift) != 0 ? dashboardHorizontalScroll : dashboardVerticalScroll;
            if (!bar.Visible) bar = dashboardHorizontalScroll;
            if (bar.Visible)
            {
                bar.ScrollBy(-(long)e.Delta * Math.Max(1, SystemInformation.MouseWheelScrollLines) * bar.SmallChange / 120);
                var handled = e as HandledMouseEventArgs;
                if (handled != null) handled.Handled = true;
            }
            base.OnMouseWheel(e);
        }

        public void SetSnapshot(DashboardSnapshot value)
        {
            snapshot = value;
            var text = new StringBuilder("لوحة إحصائيات المحطة. ");
            if (value != null)
            {
                text.Append(value.Status).Append(". ");
                if (value.ConfiguredItems != null)
                    foreach (var item in value.ConfiguredItems)
                        text.Append(item.Definition.Title).Append(": ").Append(item.Value.HasValue ? Number(item.Value.Value) : "غير متاح")
                            .Append(" ").Append(item.Unit).Append(". ").Append(item.Note).Append(". ");
                else if (value.Metrics != null)
                    foreach (var metric in value.Metrics)
                        if (metric != null) text.Append(metric.Title).Append(": ")
                            .Append(metric.Value.HasValue ? Number(metric.Value.Value) : "غير متاح")
                            .Append(" ").Append(metric.Unit).Append(". ").Append(metric.Note).Append(". ");
                if (value.Pumps != null) text.Append(value.Pumps.Count).Append(" مضخة. تفاصيل السجلات في قسم العدادات والمضخات. ");
            }
            AccessibleDescription = text.ToString();
            numbers.SetTargets(value == null ? null : value.Metrics, Visible && IsHandleCreated && value != null && value.Loaded);
            UpdateConfiguredControls();
            UpdateCharts();
            UpdateScrollSize();
            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            using (var graphics = CreateGraphics()) scale = graphics.DpiX / 96f;
            UpdateScrollSize();
            QueueNativeChartRefresh();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            nativeRefreshQueued = false;
            base.OnHandleDestroyed(e);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateScrollSize();
        }

        protected override void OnScroll(ScrollEventArgs e)
        {
            base.OnScroll(e);
            LayoutChartControls();
            Invalidate();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible && numbers != null) numbers.Complete();
            if (Visible) { LayoutChartControls(); QueueNativeChartRefresh(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            float newScale = e.Graphics.DpiX / 96f;
            if (Math.Abs(newScale - scale) > .01f) { scale = newScale; UpdateScrollSize(); }
            var g = e.Graphics;
            var state = g.Save();
            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                g.TranslateTransform(viewportOffset.X, viewportOffset.Y);
                g.ScaleTransform(scale, scale);
                g.SetClip(new RectangleF(-viewportOffset.X / scale, -viewportOffset.Y / scale,
                    viewportSize.Width / scale, viewportSize.Height / scale), CombineMode.Intersect);
                float width = Math.Max(1280f, viewportSize.Width / scale);
                if (IsConfigured)
                {
                    PaintConfiguredItems(g, width);
                    return;
                }
                const float margin = 20f, gap = 14f, cardHeight = 128f;
                float cardWidth = (width - margin * 2 - gap * 3) / 4f;
                for (int i = 0; i < 8; i++)
                {
                    var card = new RectangleF(width - margin - cardWidth - (i % 4) * (cardWidth + gap),
                        12f + i / 4 * (cardHeight + 12f), cardWidth, cardHeight);
                    DashboardMetric metric = snapshot != null && snapshot.Metrics != null && snapshot.Metrics.Length > i ? snapshot.Metrics[i] : null;
                    if (g.IsVisible(card)) DrawMetric(g, card, metric, i);
                }
                var panels = PanelRectangles();
                string[] titles = { "معدل المبيعات خلال الفترة المحددة (لتر)", "مستويات الخزانات (لتر)", "حالة العدادات والمضخات",
                    "حركة السيولة ووسائل الدفع", "أحدث الورديات • وقت الجهاز", "أعمار الديون بحسب تاريخ الحركة" };
                for (int i = 0; i < panels.Length; i++)
                {
                    if (!g.IsVisible(panels[i])) continue;
                    var body = Panel(g, panels[i], titles[i], "", Blue);
                    bool data = i == 0 ? SalesAvailable
                        : i == 1 ? HasValues(snapshot == null ? null : snapshot.FuelStocks)
                        : i == 2 ? HasValues(snapshot == null ? null : snapshot.Pumps)
                        : i == 3 ? HasValues(snapshot == null ? null : snapshot.Payments)
                        : i == 4 ? HasValues(snapshot == null ? null : snapshot.Operations)
                        : HasValues(snapshot == null ? null : snapshot.DebtAges);
                    if (!data) Empty(g, body, false);
                }
            }
            finally { g.Restore(state); }
        }

        private RectangleF[] PanelRectangles()
        {
            if (IsConfigured) return ConfiguredNativePanelRectangles();
            float width = Math.Max(1280f, viewportSize.Width / scale);
            float height = Math.Max(750f, viewportSize.Height / scale);
            float panelWidth = (width - 68f) / 3f;
            float panelHeight = 208f + (height - 750f) / 2f;
            float right = width - 20f - panelWidth;
            float center = right - 14f - panelWidth;
            return new[] {
                new RectangleF(right, 298f, panelWidth, panelHeight),
                new RectangleF(center, 298f, panelWidth, panelHeight),
                new RectangleF(20f, 298f, panelWidth, panelHeight),
                new RectangleF(right, 314f + panelHeight, panelWidth, panelHeight),
                new RectangleF(center, 314f + panelHeight, panelWidth, panelHeight),
                new RectangleF(20f, 314f + panelHeight, panelWidth, panelHeight)
            };
        }

        private static RectangleF PanelBody(RectangleF panel)
        { return panel.IsEmpty ? new RectangleF(0, 0, 100, 100) : new RectangleF(panel.X + 14, panel.Y + 48, panel.Width - 28, panel.Height - 62); }

        private void LayoutChartControls()
        {
            if (weeklyChart == null || initializingCharts || IsDisposed) return;
            ApplyChartScale();
            if (IsConfigured && snapshot.ConfiguredItems.Count == 0)
            {
                HideNativePanels();
                LayoutConfiguredControls();
                return;
            }
            var panels = PanelRectangles();
            var salesBody = PanelBody(panels[0]);
            SetChildBounds(salesPrevious, new RectangleF(panels[0].X + 14, panels[0].Y + 36, 30, 30));
            SetChildBounds(salesNext, new RectangleF(panels[0].X + 50, panels[0].Y + 36, 114, 30));
            SetChildBounds(salesPageCaption, new RectangleF(panels[0].X + (salesNext.Visible ? 172 : 14), panels[0].Y + 37,
                panels[0].Width - (salesNext.Visible ? 186 : 28), 28));
            salesBody.Y += 24; salesBody.Height -= 24;
            SetChildBounds(weeklyChart, new RectangleF(salesBody.X, salesBody.Y, salesBody.Width, salesBody.Height - (salesScroll.Visible ? 10 : 0)));
            SetChildBounds(salesScroll, new RectangleF(salesBody.X, salesBody.Bottom - 8, salesBody.Width, 8));
            var fuelBody = PanelBody(panels[1]);
            SetChildBounds(fuelChart, new RectangleF(fuelBody.X, fuelBody.Y, fuelBody.Width, fuelBody.Height - (fuelScroll.Visible ? 10 : 0)));
            SetChildBounds(fuelScroll, new RectangleF(fuelBody.X, fuelBody.Bottom - 8, fuelBody.Width, 8));
            SetChildBounds(pumpRecords, PanelBody(panels[2]));
            var paymentBody = PanelBody(panels[3]);
            float diameter = Math.Min(paymentBody.Height - 4, Math.Min(182, paymentBody.Width * .47f));
            var circle = new RectangleF(paymentBody.Right - diameter, paymentBody.Y + (paymentBody.Height - diameter) / 2, diameter, diameter);
            SetChildBounds(paymentChart, circle);
            SetChildBounds(paymentRecords, paymentsUsePie ? new RectangleF(paymentBody.X, paymentBody.Y,
                paymentBody.Width - diameter - 12, paymentBody.Height) : paymentBody);
            paymentPercent.X = paymentChart.Width / 2f; paymentPercent.Y = paymentChart.Height * .44f;
            paymentCaption.X = paymentChart.Width / 2f; paymentCaption.Y = paymentChart.Height * .60f;
            float innerDiameter = Math.Max(40, diameter - 64) * scale;
            paymentPercent.MaxWidth = innerDiameter * .9f;
            paymentCaption.TextSize = Math.Min(13, Math.Max(9, diameter * .075f)) * scale;
            paymentCaption.CompleteTransition(LiveChartsCore.Drawing.BaseLabelGeometry.TextSizeProperty);
            FitPaymentCaption(innerDiameter * .72f, Math.Min(28 * scale, innerDiameter * .32f));
            paymentPercentElement.IsVisible = paymentCaptionElement.IsVisible = paymentsUsePie;
            foreach (var series in paymentSeries) { series.InnerRadius = Math.Max(20, diameter / 2 - 32) * scale; series.MaxRadialColumnWidth = 30 * scale; }
            SetChildBounds(operationRecords, PanelBody(panels[4]));
            var debtBody = PanelBody(panels[5]);
            SetChildBounds(debtChart, new RectangleF(debtBody.X, debtBody.Y, debtBody.Width - (debtScroll.Visible ? 10 : 0), debtBody.Height));
            SetChildBounds(debtScroll, new RectangleF(debtBody.Right - 8, debtBody.Y, 8, debtBody.Height));
            pumpRecords.Visible = HasValues(snapshot == null ? null : snapshot.Pumps);
            operationRecords.Visible = HasValues(snapshot == null ? null : snapshot.Operations);
            paymentRecords.Visible = paymentsUsePie;
            if (IsConfigured)
            {
                ApplyNativePanelVisibility(panels);
                LayoutConfiguredControls();
            }
        }

        private void SetChildBounds(Control control, RectangleF rect)
        {
            var bounds = new Rectangle((int)Math.Round(rect.X * scale) + viewportOffset.X,
                (int)Math.Round(rect.Y * scale) + viewportOffset.Y,
                (int)Math.Max(1, Math.Round(rect.Width * scale)), (int)Math.Max(1, Math.Round(rect.Height * scale)));
            if (control.Bounds != bounds) control.Bounds = bounds;
            var clipped = Rectangle.Intersect(bounds, new Rectangle(Point.Empty, viewportSize));
            var localClip = new Rectangle(clipped.X - bounds.X, clipped.Y - bounds.Y, Math.Max(0, clipped.Width), Math.Max(0, clipped.Height));
            Rectangle previous;
            if (childClips.TryGetValue(control, out previous) && previous == localClip) return;
            childClips[control] = localClip;
            Region previousRegion;
            childClipRegions.TryGetValue(control, out previousRegion);
            var region = new Region(localClip);
            control.Region = region;
            childClipRegions[control] = region;
            if (previousRegion != null) previousRegion.Dispose();
        }

        private void UpdateScrollSize()
        {
            if (updatingScroll || IsDisposed || dashboardHorizontalScroll == null || dashboardVerticalScroll == null) return;
            updatingScroll = true;
            try
            {
                int reserved = (int)Math.Ceiling(10 * scale), thin = (int)Math.Ceiling(8 * scale);
                int minimumWidth = (int)Math.Ceiling(1280 * scale), minimumHeight = (int)Math.Ceiling((IsConfigured ? ConfiguredMinimumHeight : 750) * scale);
                bool vertical = ClientSize.Height < minimumHeight;
                bool horizontal = ClientSize.Width - (vertical ? reserved : 0) < minimumWidth;
                vertical = ClientSize.Height - (horizontal ? reserved : 0) < minimumHeight;
                horizontal = ClientSize.Width - (vertical ? reserved : 0) < minimumWidth;
                viewportSize = new Size(Math.Max(1, ClientSize.Width - (vertical ? reserved : 0)), Math.Max(1, ClientSize.Height - (horizontal ? reserved : 0)));
                scrollContentSize = new Size(Math.Max(minimumWidth, viewportSize.Width), Math.Max(minimumHeight, viewportSize.Height));
                dashboardHorizontalScroll.Visible = horizontal; dashboardVerticalScroll.Visible = vertical;
                dashboardHorizontalScroll.LargeChange = viewportSize.Width; dashboardHorizontalScroll.Maximum = scrollContentSize.Width - 1;
                dashboardVerticalScroll.LargeChange = viewportSize.Height; dashboardVerticalScroll.Maximum = scrollContentSize.Height - 1;
                if (!horizontal) dashboardHorizontalScroll.Value = 0;
                if (!vertical) dashboardVerticalScroll.Value = 0;
                viewportOffset = new Point(-dashboardHorizontalScroll.Value, -dashboardVerticalScroll.Value);
                dashboardHorizontalScroll.Bounds = new Rectangle(0, Math.Max(0, ClientSize.Height - thin), viewportSize.Width, thin);
                dashboardVerticalScroll.Bounds = new Rectangle(Math.Max(0, ClientSize.Width - thin), 0, thin, viewportSize.Height);
                dashboardHorizontalScroll.BringToFront(); dashboardVerticalScroll.BringToFront();
            }
            finally { updatingScroll = false; }
            LayoutChartControls();
            QueueNativeChartRefresh();
        }
        private void DrawMetric(Graphics g, RectangleF rect, DashboardMetric metric, int index)
        {
            Color[] defaults = { Teal, Blue, Amber, Purple, Red, Amber, Teal, Amber };
            Color accent = metric != null && !metric.Accent.IsEmpty ? metric.Accent : defaults[index];
            Card(g, rect, accent);
            var iconRect = new RectangleF(rect.Right - 56, rect.Y + 10, 42, 42);
            FillRound(g, iconRect, 11, Blend(Surface, accent, darkMode ? .16f : .08f), Color.Empty);
            string[] icons = { "fuel", "chart", "tank", "cart", "users", "truck", "chart", "tools" };
            if (index == 3) DrawSalesReturnIcon(g, RectangleF.Inflate(iconRect, -5, -5), accent);
            else if (index == 6) DrawRevenueIcon(g, RectangleF.Inflate(iconRect, -5, -5), accent);
            else PetroXIcons.Draw(g, RectangleF.Inflate(iconRect, -5, -5), accent, icons[index]);
            DrawFittedText(g, metric != null ? metric.Title : DefaultMetricTitle(index), new RectangleF(rect.X + 12, rect.Y + 10, rect.Width - 76, 26), titleFont, Ink, 13f, true, StringAlignment.Near);
            decimal? displayed = numbers == null ? (metric == null ? null : metric.Value) : numbers.GetValue(index);
            string amount = displayed.HasValue ? Number(displayed.Value) : "—";
            var valueRect = new RectangleF(rect.X + 16, rect.Y + 38, rect.Width - 80, 38);
            float measured = g.MeasureString(amount, valueFont).Width;
            if (measured > valueRect.Width)
            {
                float size = Math.Max(14f, valueFont.Size * (valueRect.Width - 4) / measured);
                using (var fitted = new Font(valueFont.FontFamily, size, valueFont.Style, valueFont.Unit))
                    DrawText(g, amount, valueRect, fitted, Ink, false, StringAlignment.Far);
            }
            else DrawText(g, amount, valueRect, valueFont, Ink, false, StringAlignment.Far);
            DrawText(g, metric != null ? metric.Unit : "", new RectangleF(rect.X + 14, rect.Y + 77, rect.Width - 28, 20), smallFont, Muted);
            DrawText(g, metric != null ? (metric.Experimental && !(metric.Note ?? "").Contains("تجريبية") ? "بيانات تجريبية • " : "") + metric.Note : "بانتظار البيانات", new RectangleF(rect.X + 14, rect.Bottom - 27, rect.Width - 28, 22), smallFont, accent);
        }

        private RectangleF Panel(Graphics g, RectangleF rect, string title, string subtitle, Color accent)
        {
            Card(g, rect, Border);
            string icon = title.Contains("السيولة") ? "card" : title.Contains("أعمار") ? "database" : title.Contains("الورديات") ? "calendar" : title.Contains("العدادات") ? "gauge" : title.Contains("الخزانات") ? "tank" : "chart";
            PetroXIcons.Draw(g, new RectangleF(rect.Right - 40, rect.Y + 10, 26, 26), Color.FromArgb(104, 202, 255), icon);
            DrawFittedText(g, title, new RectangleF(rect.X + 12, rect.Y + 9, rect.Width - 58, 28), titleFont, Ink, 13f, true, StringAlignment.Near);
            return new RectangleF(rect.X + 14, rect.Y + 48, rect.Width - 28, rect.Height - 62);
        }
        private void Card(Graphics g, RectangleF rect, Color accent)
        {
            FillRound(g, rect, 12, Surface, Blend(Border, accent, .5f));
            if (!darkMode) return;
            var state = g.Save();
            try
            {
            using (var clip = PetroXButton.Round(Rectangle.Round(rect), 12))
            using (var gradient = new LinearGradientBrush(rect, Color.FromArgb(16, 49, 84), Color.FromArgb(5, 22, 48), 90f))
            {
                g.SetClip(clip, CombineMode.Intersect);
                g.FillRectangle(gradient, rect);
                using (var wave = new GraphicsPath())
                using (var fill = new SolidBrush(Color.FromArgb(20, accent)))
                {
                    wave.AddBezier(rect.X - 30, rect.Y + rect.Height * .6f, rect.X + rect.Width * .15f, rect.Y + rect.Height * .4f, rect.X + rect.Width * .22f, rect.Bottom + 20, rect.Right + 20, rect.Bottom - 8);
                    wave.AddLine(rect.Right + 20, rect.Bottom - 8, rect.Right + 20, rect.Bottom + 20);
                    wave.AddLine(rect.Right + 20, rect.Bottom + 20, rect.X - 30, rect.Bottom + 20);
                    wave.CloseFigure(); g.FillPath(fill, wave);
                }
                using (var pen = new Pen(Blend(Border, accent, .6f), 1.2f)) g.DrawPath(pen, clip);
            }
            }
            finally { g.Restore(state); }
        }
        private static Color Blend(Color a, Color b, float weight)
        { return Color.FromArgb((int)(a.R * (1-weight) + b.R * weight), (int)(a.G * (1-weight) + b.G * weight), (int)(a.B * (1-weight) + b.B * weight)); }

        private bool HasValues<T>(IList<T> list)
        {
            return snapshot != null && snapshot.Loaded && list != null && list.Count > 0;
        }

        private void Empty(Graphics g, RectangleF rect, bool unavailable)
        {
            float center = rect.X + rect.Width / 2;
            float y = rect.Y + Math.Max(5, rect.Height / 2 - 31);
            var icon = new RectangleF(center - 18, y, 36, 30);
            using (var pen = new Pen(Color.FromArgb(191, 204, 219), 1.6f))
            {
                pen.LineJoin = LineJoin.Round;
                g.DrawRectangle(pen, icon.X + 4, icon.Y + 2, 28, 24);
                g.DrawLine(pen, icon.X + 10, icon.Y + 10, icon.X + 26, icon.Y + 10);
                g.DrawLine(pen, icon.X + 10, icon.Y + 16, icon.X + 22, icon.Y + 16);
            }
            string message;
            if (snapshot == null || !snapshot.Loaded) message = "بانتظار بيانات المحطة";
            else message = unavailable ? "هذا المؤشر غير متاح" : "لا توجد بيانات للفترة";
            DrawText(g, message, new RectangleF(rect.X, y + 37, rect.Width, 20), bodyFont, Muted, true, StringAlignment.Center);
        }

        private Color StatusColor(string status)
        {
            status = status ?? "";
            if (status.Contains("صيانة") || status.Contains("عطل")) return Red;
            if (status.Contains("انتظار")) return Blue;
            if (status.Contains("الإجراء") || status.Contains("مراجعة")) return Amber;
            if (status.Contains("مغلقة") || status.Contains("متوقف") || status.Length == 0) return Muted;
            return Teal;
        }

        private string Currency { get { return snapshot != null && !string.IsNullOrWhiteSpace(snapshot.Currency) ? snapshot.Currency : ""; } }
        private static string Number(decimal value) { return dataAcess.DisplayNumbers.Format(value); }
        private static string ShortNumber(decimal value) { return Number(value); }

        private static string DefaultMetricTitle(int index)
        {
            string[] titles = { "المبيعات", "تكلفة المبيعات", "إجمالي المخزون", "مردود مبيعات",
                "ديون العملاء والفواتير", "مستحقات الموردين", "اجمالي الإيرادات", "اجمالي المصروفات" };
            return titles[index];
        }

        private static void DrawSalesReturnIcon(Graphics g, RectangleF rect, Color color)
        {
            var state = g.Save();
            try
            {
                g.TranslateTransform(rect.X, rect.Y); g.ScaleTransform(rect.Width / 32f, rect.Height / 32f);
                using (var pen = new Pen(color, 2f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawRectangle(pen, 10, 12, 18, 16);
                    g.DrawLine(pen, 18, 12, 18, 18);
                    g.DrawLines(pen, new[] { new PointF(23, 8), new PointF(23, 4), new PointF(5, 4), new PointF(5, 11) });
                    g.DrawLines(pen, new[] { new PointF(1, 7), new PointF(5, 11), new PointF(9, 7) });
                }
            }
            finally { g.Restore(state); }
        }

        private static void DrawRevenueIcon(Graphics g, RectangleF rect, Color color)
        {
            var state = g.Save();
            try
            {
                g.TranslateTransform(rect.X, rect.Y); g.ScaleTransform(rect.Width / 32f, rect.Height / 32f);
                using (var pen = new Pen(color, 2f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawRectangle(pen, 3, 19, 6, 10); g.DrawRectangle(pen, 13, 14, 6, 15); g.DrawRectangle(pen, 23, 8, 6, 21);
                    g.DrawLines(pen, new[] { new PointF(3, 13), new PointF(13, 5), new PointF(26, 2) });
                    g.DrawLines(pen, new[] { new PointF(20, 1), new PointF(26, 2), new PointF(23, 7) });
                }
            }
            finally { g.Restore(state); }
        }

        private static Color Tint(Color color, float opacity)
        {
            return Color.FromArgb((int)(255 * (1 - opacity) + color.R * opacity),
                (int)(255 * (1 - opacity) + color.G * opacity), (int)(255 * (1 - opacity) + color.B * opacity));
        }

        private void DrawText(Graphics g, string value, RectangleF rect, Font font, Color color,
            bool rtl = true, StringAlignment alignment = StringAlignment.Near)
        {
            if (string.IsNullOrEmpty(value) || rect.Width <= 0 || rect.Height <= 0 || !g.IsVisible(rect)) return;
            if (!darkMode && Math.Max(color.R, Math.Max(color.G, color.B)) - Math.Min(color.R, Math.Min(color.G, color.B)) > 70)
                color = Blend(Color.Black, color, .60f);
            using (var format = new StringFormat())
            using (var brush = new SolidBrush(color))
            {
                format.Alignment = alignment;
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.EllipsisCharacter;
                format.FormatFlags = StringFormatFlags.NoWrap | (rtl ? StringFormatFlags.DirectionRightToLeft : (StringFormatFlags)0);
                g.DrawString(value, font, brush, rect, format);
            }
        }

        private void DrawFittedText(Graphics g, string value, RectangleF rect, Font font, Color color,
            float minimumSize, bool rtl, StringAlignment alignment)
        {
            if (string.IsNullOrEmpty(value) || rect.Width <= 0 || rect.Height <= 0 || !g.IsVisible(rect)) return;
            float width = g.MeasureString(value, font).Width;
            if (width <= rect.Width) { DrawText(g, value, rect, font, color, rtl, alignment); return; }
            float size = Math.Max(minimumSize, font.Size * (rect.Width - 4) / width);
            using (var fitted = new Font(font.FontFamily, size, font.Style, font.Unit))
                DrawText(g, value, rect, fitted, color, rtl, alignment);
        }

        private static void FillRound(Graphics g, RectangleF rect, float radius, Color fill, Color border)
        {
            if (rect.Width < .5f || rect.Height < .5f || !g.IsVisible(rect)) return;
            radius = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
            using (var path = new GraphicsPath())
            {
                float d = radius * 2;
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
                if (!border.IsEmpty) using (var pen = new Pen(border, 1f)) g.DrawPath(pen, path);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DisposeCharts();
                foreach (var region in childClipRegions.Values) region.Dispose();
                childClipRegions.Clear(); childClips.Clear();
                headingFont.Dispose(); titleFont.Dispose(); bodyFont.Dispose(); smallFont.Dispose();
                valueFont.Dispose(); chartValueFont.Dispose(); donutValueFont.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
