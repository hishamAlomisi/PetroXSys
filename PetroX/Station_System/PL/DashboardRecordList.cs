using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Station_System.PL
{
    public enum DashboardRecordKind { Pumps, Operations, Payments }

    /// <summary>A bounded, virtual record viewport; records never resize the parent dashboard.</summary>
    public sealed class DashboardRecordList : UserControl
    {
        private readonly Font valueFont = PetroXTypography.Create(15f, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly Font smallFont = PetroXTypography.Create(13f, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font bodyFont = PetroXTypography.Create(15f, FontStyle.Regular, GraphicsUnit.Pixel);
        private static readonly Color Amber = Color.FromArgb(255, 196, 24);
        private static readonly Color Teal = Color.FromArgb(0, 221, 145);
        private static readonly Color Blue = Color.FromArgb(19, 180, 255);
        private static readonly Color Red = Color.FromArgb(255, 91, 92);
        private static readonly Color Purple = Color.FromArgb(199, 127, 246);
        private static readonly Color[] PaymentColors = { Teal, Blue, Red, Purple };
        private DashboardSnapshot snapshot;
        private DashboardRecordKind kind;
        private bool darkMode = true;
        private float scale = 1f;
        private bool updatingScroll;
        private int scrollOffset;
        private long wheelRemainder;
        private readonly DashboardScrollBar recordScroll;

        public DashboardRecordList()
        {
            AutoScroll = false;
            AutoScrollMargin = Size.Empty;
            AutoScaleMode = AutoScaleMode.None;
            RightToLeft = RightToLeft.No;
            TabStop = true;
            AccessibleRole = AccessibleRole.List;
            BackColor = Color.FromArgb(14, 44, 78);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            recordScroll = new DashboardScrollBar { Name = "recordScroll", Orientation = Orientation.Vertical,
                AccessibleName = "تمرير السجلات", Visible = false };
            recordScroll.ValueChanged += delegate { if (!updatingScroll) ScrollTo(recordScroll.Value); };
            Controls.Add(recordScroll);
        }

        public bool DarkMode
        {
            get { return darkMode; }
            set
            {
                darkMode = value;
                BackColor = value ? Color.FromArgb(14, 44, 78) : Color.White;
                if (recordScroll != null) recordScroll.DarkMode = value;
                Invalidate();
            }
        }

        public int RecordCount
        {
            get
            {
                if (snapshot == null || !snapshot.Loaded) return 0;
                if (kind == DashboardRecordKind.Pumps) return snapshot.Pumps == null ? 0 : snapshot.Pumps.Count;
                if (kind == DashboardRecordKind.Operations) return snapshot.Operations == null ? 0 : snapshot.Operations.Count;
                return snapshot.Payments == null ? 0 : snapshot.Payments.Count;
            }
        }

        public int ContentHeight { get { return ScaledContentHeight(); } }
        public int RowHeightPixels { get { return (int)Math.Ceiling(RowHeight * scale); } }
        public bool VerticalScrollRequired { get { return ContentHeight > ClientSize.Height; } }
        public int ScrollOffset { get { return scrollOffset; } }
        public DashboardScrollBar ScrollBar { get { return recordScroll; } }
        public int ContentViewportWidthPixels { get { return Math.Max(0, ClientSize.Width - (VerticalScrollRequired ? (int)Math.Ceiling(10 * scale) : 0)); } }

        public void ScrollTo(int offset)
        {
            scrollOffset = Math.Max(0, Math.Min(Math.Max(0, ContentHeight - ClientSize.Height), offset));
            if (recordScroll != null && recordScroll.Value != scrollOffset) recordScroll.Value = scrollOffset;
            Invalidate();
        }

        public void SetData(DashboardSnapshot value, DashboardRecordKind recordKind)
        {
            bool reset = kind != recordKind || snapshot == null || value == null || snapshot.Date != value.Date;
            snapshot = value;
            kind = recordKind;
            AccessibleName = recordKind == DashboardRecordKind.Pumps ? "حالة العدادات والمضخات"
                : recordKind == DashboardRecordKind.Operations ? "أحدث الورديات" : "وسائل الدفع";
            AccessibleDescription = RecordCount.ToString(CultureInfo.InvariantCulture) + " سجل. استخدم عجلة الفأرة أو مفاتيح الاتجاهات أو شريط التمرير الرفيع لعرض المزيد.";
            if (reset) { scrollOffset = 0; wheelRemainder = 0; }
            UpdateScrollSize();
            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            using (var graphics = CreateGraphics()) SetScale(graphics.DpiX / 96f);
            UpdateScrollSize();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateScrollSize();
        }

        protected override void OnScroll(ScrollEventArgs e)
        {
            base.OnScroll(e);
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
        }

        protected override bool IsInputKey(Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;
            return key == Keys.Up || key == Keys.Down || key == Keys.PageUp || key == Keys.PageDown ||
                key == Keys.Home || key == Keys.End || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            long offset = ScrollOffset;
            switch (e.KeyCode)
            {
                case Keys.Up: offset -= (int)Math.Ceiling(RowHeight * scale); break;
                case Keys.Down: offset += (int)Math.Ceiling(RowHeight * scale); break;
                case Keys.PageUp: offset -= ClientSize.Height; break;
                case Keys.PageDown: offset += ClientSize.Height; break;
                case Keys.Home: offset = 0; break;
                case Keys.End: offset = ContentHeight; break;
                default: base.OnKeyDown(e); return;
            }
            ScrollTo((int)Math.Max(0L, Math.Min((long)ContentHeight, offset)));
            e.Handled = e.SuppressKeyPress = true;
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!VerticalScrollRequired) return;
            wheelRemainder += e.Delta;
            long turns = wheelRemainder / SystemInformation.MouseWheelScrollDelta;
            wheelRemainder %= SystemInformation.MouseWheelScrollDelta;
            int lines = SystemInformation.MouseWheelScrollLines;
            long step = lines < 0 ? ClientSize.Height : (long)lines * RowHeightPixels;
            long offset = scrollOffset - turns * step;
            ScrollTo((int)Math.Max(0L, Math.Min((long)ContentHeight, offset)));
            var handled = e as HandledMouseEventArgs;
            if (handled != null) handled.Handled = true;
        }

        private float RowHeight
        {
            get { return kind == DashboardRecordKind.Pumps ? 68f : kind == DashboardRecordKind.Operations ? 56f : 42f; }
        }

        private int ScaledContentHeight()
        {
            double height = RecordCount * (double)RowHeight * scale;
            return (int)Math.Min(int.MaxValue - 1, Math.Ceiling(height));
        }

        private void SetScale(float next)
        {
            if (Math.Abs(next - scale) < .01f) return;
            scrollOffset = (int)Math.Min(int.MaxValue - 1d, Math.Round(scrollOffset * (double)next / scale));
            scale = next;
        }

        private void UpdateScrollSize()
        {
            if (updatingScroll || IsDisposed || recordScroll == null) return;
            updatingScroll = true;
            try
            {
                recordScroll.SmallChange = Math.Max(1, RowHeightPixels);
                recordScroll.LargeChange = Math.Max(1, ClientSize.Height);
                recordScroll.Maximum = Math.Max(0, ContentHeight - 1);
                recordScroll.Visible = VerticalScrollRequired;
                int thickness = Math.Max(1, (int)Math.Ceiling(8 * scale));
                recordScroll.Bounds = new Rectangle(Math.Max(0, ClientSize.Width - thickness), 0, thickness, Math.Max(1, ClientSize.Height));
                scrollOffset = Math.Max(0, Math.Min(Math.Max(0, ContentHeight - ClientSize.Height), scrollOffset));
                recordScroll.Value = scrollOffset;
            }
            finally { updatingScroll = false; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            float newScale = e.Graphics.DpiX / 96f;
            if (Math.Abs(newScale - scale) > 0.01f)
            {
                SetScale(newScale);
                UpdateScrollSize();
            }
            Graphics g = e.Graphics;
            GraphicsState original = g.Save();
            try
            {
                g.SetClip(new Rectangle(0, 0, ContentViewportWidthPixels, ClientSize.Height), CombineMode.Intersect);
                g.TranslateTransform(0, -scrollOffset);
                g.ScaleTransform(scale, scale);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                float width = ContentViewportWidthPixels / scale;
                float offset = ScrollOffset / scale;
                int first = Math.Max(0, (int)Math.Floor(offset / RowHeight));
                int last = Math.Min(RecordCount, (int)Math.Ceiling((offset + ClientSize.Height / scale) / RowHeight));
                if (RecordCount == 0)
                {
                    string message = snapshot == null || !snapshot.Loaded ? "بانتظار بيانات المحطة" : "لا توجد بيانات للفترة";
                    DrawText(g, message, new RectangleF(0, offset, width, ClientSize.Height / scale), bodyFont, Muted, true, StringAlignment.Center);
                    return;
                }
                for (int i = first; i < last; i++)
                {
                    var row = new RectangleF(0, i * RowHeight, width, RowHeight - 3f);
                    if (i % 2 == 0) FillRound(g, row, 6f, Track);
                    if (kind == DashboardRecordKind.Pumps) DrawPump(g, row, snapshot.Pumps[i]);
                    else if (kind == DashboardRecordKind.Operations) DrawOperation(g, row, snapshot.Operations[i]);
                    else DrawPayment(g, row, snapshot.Payments[i], i);
                }
            }
            finally { g.Restore(original); }
        }

        private Color Ink { get { return darkMode ? Color.FromArgb(242, 248, 255) : Color.FromArgb(27, 47, 75); } }
        private Color Muted { get { return darkMode ? Color.FromArgb(189, 207, 230) : Color.FromArgb(90, 111, 138); } }
        private Color Track { get { return darkMode ? Color.FromArgb(29, 56, 89) : Color.FromArgb(237, 243, 250); } }

        private void DrawPump(Graphics g, RectangleF row, DashboardPump pump)
        {
            if (pump == null) return;
            DrawFittedText(g, pump.Name, new RectangleF(row.X + 8, row.Y + 1, row.Width - 16, 23), valueFont, Ink, 12f, true, StringAlignment.Near);
            DrawText(g, pump.Fuel, new RectangleF(row.Right - row.Width * .28f - 8, row.Y + 29, row.Width * .28f, 22), smallFont, Muted);
            string status = string.IsNullOrWhiteSpace(pump.Status) ? "غير متاح" : pump.Status;
            DrawText(g, status, new RectangleF(row.X + row.Width * .30f, row.Y + 25, row.Width * .40f, 36), smallFont, StatusColor(status), true, StringAlignment.Center);
            DrawFittedText(g, pump.Reading.HasValue ? Number(pump.Reading.Value) : "—", new RectangleF(row.X + 8, row.Y + 25, row.Width * .30f - 8, 23), valueFont, Amber, 11f, false, StringAlignment.Near);
            DrawText(g, "القراءة الحالية", new RectangleF(row.X + 8, row.Y + 45, row.Width * .30f - 8, 19), smallFont, Muted, true, StringAlignment.Far);
        }

        private void DrawOperation(Graphics g, RectangleF row, DashboardOperation operation)
        {
            if (operation == null) return;
            DrawText(g, operation.Title, new RectangleF(row.X + 68, row.Y + 2, row.Width - 80, 20), valueFont, Ink);
            DrawText(g, operation.Subtitle, new RectangleF(row.X + 68, row.Y + 22, row.Width - 80, 18), smallFont, Muted);
            DrawText(g, operation.Date.HasValue ? operation.Date.Value.ToString("HH:mm", CultureInfo.InvariantCulture) : "—",
                new RectangleF(row.X + 7, row.Y + 3, 50, 18), smallFont, Muted, false, StringAlignment.Near);
            DrawText(g, operation.Status, new RectangleF(row.X + 7, row.Y + 22, 55, 18), smallFont, StatusColor(operation.Status), true, StringAlignment.Far);
        }

        private void DrawPayment(Graphics g, RectangleF row, DashboardPayment payment, int index)
        {
            if (payment == null) return;
            Color color = PaymentColors[index % PaymentColors.Length];
            FillRound(g, new RectangleF(row.Right - 12, row.Y + 9, 7, 7), 2f, color);
            DrawText(g, payment.Name, new RectangleF(row.X + 6, row.Y + 1, row.Width - 27, 20), valueFont, Ink);
            string currency = snapshot == null || string.IsNullOrWhiteSpace(snapshot.Currency) ? "" : " " + snapshot.Currency;
            DrawText(g, Number(payment.Amount) + currency, new RectangleF(row.X + 6, row.Y + 22, row.Width - 27, 17), smallFont, Muted);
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

        private static string Number(decimal value) { return dataAcess.DisplayNumbers.Format(value); }

        private void DrawText(Graphics g, string value, RectangleF rect, Font font, Color color,
            bool rtl = true, StringAlignment alignment = StringAlignment.Near)
        {
            if (string.IsNullOrEmpty(value) || rect.Width <= 0 || rect.Height <= 0 || !g.IsVisible(rect)) return;
            if (!darkMode && Math.Max(color.R, Math.Max(color.G, color.B)) - Math.Min(color.R, Math.Min(color.G, color.B)) > 70)
                color = Color.FromArgb((int)(color.R * .60f), (int)(color.G * .60f), (int)(color.B * .60f));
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

        private static void FillRound(Graphics g, RectangleF rect, float radius, Color color)
        {
            if (rect.Width < .5f || rect.Height < .5f || !g.IsVisible(rect)) return;
            radius = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
            using (var path = new GraphicsPath())
            {
                float d = radius * 2f;
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                using (var brush = new SolidBrush(color)) g.FillPath(brush, path);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                snapshot = null;
                valueFont.Dispose();
                smallFont.Dispose();
                bodyFont.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
