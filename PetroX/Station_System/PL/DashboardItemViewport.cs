using dataAcess;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Station_System.PL
{
    // A bounded viewport keeps large account/inventory lists usable without making
    // thousands of child controls or allowing one element to stretch the dashboard.
    public sealed class DashboardItemViewport : UserControl
    {
        private readonly Font body = PetroXTypography.Create(14f, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font small = PetroXTypography.Create(12f, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font value = PetroXTypography.Create(18f, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly DashboardScrollBar scroll = new DashboardScrollBar { Name = "itemScroll", Visible = false };
        private DashboardConfiguredValue item;
        private bool loaded, darkMode = true, updating;
        private float scale = 1f;
        private int offset;
        private Color Ink { get { return darkMode ? Color.FromArgb(240, 247, 255) : Color.FromArgb(27, 47, 75); } }
        private Color Muted { get { return darkMode ? Color.FromArgb(180, 203, 226) : Color.FromArgb(89, 108, 135); } }
        private Color Track { get { return darkMode ? Color.FromArgb(29, 56, 89) : Color.FromArgb(231, 240, 249); } }
        private static readonly Color[] Accents = { Color.FromArgb(0, 210, 145), Color.FromArgb(19, 170, 255), Color.FromArgb(255, 185, 30), Color.FromArgb(199, 127, 246), Color.FromArgb(255, 91, 92) };
        public DashboardItemViewport()
        {
            AutoScaleMode = AutoScaleMode.None; RightToLeft = RightToLeft.No; TabStop = true;
            AccessibleRole = AccessibleRole.Chart;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Controls.Add(scroll);
            scroll.ValueChanged += delegate { if (!updating) { offset = scroll.Value; Invalidate(); } };
            DarkMode = true;
        }
        public bool DarkMode
        {
            get { return darkMode; }
            set { darkMode = value; BackColor = value ? Color.FromArgb(14, 44, 78) : Color.White; scroll.DarkMode = value; Invalidate(); }
        }
        public int PointCount { get { return item == null || item.Points == null ? 0 : item.Points.Count; } }
        public int ScrollOffset { get { return offset; } }
        public int PageSize
        {
            get
            {
                if (item == null) return 1;
                if (item.Definition.DisplayKind == "Line") return Math.Max(2, (int)(Width / scale / 66f));
                if (item.Definition.DisplayKind == "Tanks") return Math.Max(1, (int)(Width / scale / 100f));
                return Math.Max(1, (int)((Height / scale - 26f) / 45f));
            }
        }
        private bool Horizontal { get { return item != null && (item.Definition.DisplayKind == "Line" || item.Definition.DisplayKind == "Tanks"); } }
        public void SetData(DashboardConfiguredValue data, bool dataLoaded)
        {
            if (item == null || data == null || item.Definition.Id != data.Definition.Id || item.Definition.DisplayKind != data.Definition.DisplayKind) offset = 0;
            item = data; loaded = dataLoaded;
            AccessibleName = data == null ? "عنصر إحصائية" : data.Definition.Title;
            AccessibleDescription = data == null ? "" : string.Join(". ", data.Points.Select(p => p.Label + ": " + (p.Value.HasValue ? Format(p.Value.Value) : "غير متاح") + " " + data.Unit + " " + p.Detail));
            UpdateScroll(); Invalidate();
        }
        public void ScrollTo(int position)
        { scroll.Value = Math.Max(0, Math.Min(Math.Max(0, PointCount - PageSize), position)); offset = scroll.Value; Invalidate(); }
        protected override void OnHandleCreated(EventArgs e)
        { base.OnHandleCreated(e); using (var graphics = CreateGraphics()) scale = graphics.DpiX / 96f; UpdateScroll(); }
        protected override void OnResize(EventArgs e) { base.OnResize(e); UpdateScroll(); }
        protected override bool IsInputKey(Keys keyData)
        { return keyData == Keys.Left || keyData == Keys.Right || keyData == Keys.Up || keyData == Keys.Down || base.IsInputKey(keyData); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Up) { ScrollTo(offset - 1); e.Handled = true; }
            else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Down) { ScrollTo(offset + 1); e.Handled = true; }
            else if (e.KeyCode == Keys.Home) { ScrollTo(0); e.Handled = true; }
            else if (e.KeyCode == Keys.End) { ScrollTo(PointCount); e.Handled = true; }
            else if (e.KeyCode == Keys.PageDown) { ScrollTo(offset + PageSize); e.Handled = true; }
            else if (e.KeyCode == Keys.PageUp) { ScrollTo(offset - PageSize); e.Handled = true; }
            base.OnKeyDown(e);
        }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (scroll.Visible)
            {
                ScrollTo(offset - Math.Sign(e.Delta));
                var handled = e as HandledMouseEventArgs; if (handled != null) handled.Handled = true;
            }
            base.OnMouseWheel(e);
        }
        protected override void OnMouseDown(MouseEventArgs e) { Focus(); base.OnMouseDown(e); }
        private void UpdateScroll()
        {
            if (scroll == null || updating) return;
            updating = true;
            try
            {
                scroll.Orientation = Horizontal ? Orientation.Horizontal : Orientation.Vertical;
                scroll.SmallChange = 1; scroll.LargeChange = PageSize;
                scroll.Maximum = Math.Max(0, PointCount - 1);
                offset = Math.Max(0, Math.Min(Math.Max(0, PointCount - PageSize), offset)); scroll.Value = offset;
                scroll.Visible = PointCount > PageSize;
                int thin = Math.Max(5, (int)Math.Ceiling(6 * scale));
                scroll.Bounds = Horizontal ? new Rectangle(0, Math.Max(0, Height - thin), Width, thin)
                    : new Rectangle(Math.Max(0, Width - thin), 25, thin, Math.Max(1, Height - 25));
            }
            finally { updating = false; }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (item == null) return;
            float paintScale = e.Graphics.DpiX / 96f;
            if (Math.Abs(paintScale - scale) > .01f) { scale = paintScale; UpdateScroll(); }
            var g = e.Graphics;
            var state = g.Save();
            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                g.ScaleTransform(scale, scale);
                var bounds = new RectangleF(0, 0, Width / scale - (!Horizontal && scroll.Visible ? 10f : 0f), Height / scale - (Horizontal && scroll.Visible ? 10f : 0f));
                if (!loaded || PointCount == 0)
                {
                    Text(g, !loaded ? "بانتظار البيانات" : !item.Value.HasValue ? "تعذر قراءة المصدر" : "لا توجد بيانات", bounds, body, Muted, StringAlignment.Center); return;
                }
                Text(g, (item.Value.HasValue ? Format(item.Value.Value) : "—") + " " + item.Unit, new RectangleF(0, 0, bounds.Width, 24), value, Ink, StringAlignment.Far, false);
                bounds.Y = 27; bounds.Height -= 27;
                switch (item.Definition.DisplayKind)
                {
                    case "Tanks": DrawTanks(g, bounds); break;
                    case "Line": DrawLine(g, bounds); break;
                    case "Donut": DrawDonut(g, bounds); break;
                    case "Bars": DrawRows(g, bounds, true); break;
                    default: DrawRows(g, bounds, false); break;
                }
            }
            finally { g.Restore(state); }
        }
        private void DrawRows(Graphics g, RectangleF rect, bool bars)
        {
            decimal maximum = item.Points.Max(p => Math.Abs(p.Value ?? 0m));
            var points = item.Points.Skip(offset).Take(PageSize).ToList();
            for (int i = 0; i < points.Count; i++)
            {
                var point = points[i]; Color accent = Accents[(offset + i) % Accents.Length];
                float y = rect.Y + i * 45f;
                Text(g, point.Label, new RectangleF(rect.X + rect.Width * .48f, y, rect.Width * .52f, 20), body, Ink);
                Text(g, point.Value.HasValue ? Format(point.Value.Value) : "—", new RectangleF(rect.X, y, rect.Width * .45f, 20), body, accent, StringAlignment.Far, false);
                if (bars)
                {
                    var track = new RectangleF(rect.X, y + 25, rect.Width, 8);
                    using (var brush = new SolidBrush(Track)) g.FillRectangle(brush, track);
                    float size = maximum == 0 ? 0 : (float)(Math.Abs(point.Value ?? 0m) / maximum) * track.Width;
                    using (var brush = new SolidBrush(point.Value < 0 ? Accents[4] : accent))
                        g.FillRectangle(brush, new RectangleF(track.Right - size, track.Y, size, track.Height));
                }
                else
                {
                    Text(g, point.Detail, new RectangleF(rect.X, y + 20, rect.Width, 18), small, Muted);
                    using (var pen = new Pen(Track)) g.DrawLine(pen, rect.X, y + 42, rect.Right, y + 42);
                }
            }
        }
        private void DrawTanks(Graphics g, RectangleF rect)
        {
            var points = item.Points.Skip(offset).Take(PageSize).ToList();
            float column = rect.Width / Math.Max(1, points.Count), cylinderHeight = Math.Max(22, rect.Height - 66f);
            for (int i = 0; i < points.Count; i++)
            {
                var point = points[i]; float x = rect.Right - (i + 1) * column + 10;
                var tank = new RectangleF(x + (column - 60) / 2, rect.Y + 20, 40, cylinderHeight);
                Color accent = Accents[(i + offset) % Accents.Length];
                using (var brush = new SolidBrush(Track)) g.FillRectangle(brush, tank);
                float fraction = point.Capacity > 0 ? (float)Math.Max(0m, Math.Min(1m, (point.Value ?? 0) / point.Capacity.Value)) : 0;
                using (var brush = new SolidBrush(accent)) g.FillRectangle(brush, new RectangleF(tank.X, tank.Bottom - fraction * tank.Height, tank.Width, fraction * tank.Height));
                using (var pen = new Pen(Muted, 1.2f))
                { g.DrawRectangle(pen, tank.X, tank.Y, tank.Width, tank.Height); g.DrawEllipse(pen, tank.X, tank.Y - 4, tank.Width, 8); g.DrawArc(pen, tank.X, tank.Bottom - 4, tank.Width, 8, 0, 180); }
                Text(g, point.Label, new RectangleF(x - 8, rect.Y, column - 4, 20), small, Ink, StringAlignment.Center);
                Text(g, point.Value.HasValue ? Format(point.Value.Value) : "—", new RectangleF(x - 8, tank.Bottom + 6, column - 4, 18), small, accent, StringAlignment.Center, false);
                string capacity = point.Capacity > 0 ? "السعة " + Format(point.Capacity.Value) : "سعة غير محددة";
                Text(g, capacity, new RectangleF(x - 8, tank.Bottom + 25, column - 4, 18), small, Muted, StringAlignment.Center);
            }
        }
        private void DrawLine(Graphics g, RectangleF rect)
        {
            var points = item.Points.Skip(offset).Take(PageSize).ToList();
            decimal minimum = Math.Min(0m, points.Min(p => p.Value ?? 0)), maximum = Math.Max(0m, points.Max(p => p.Value ?? 0));
            decimal span = maximum - minimum; if (span == 0) span = 1;
            var plot = new RectangleF(rect.X + 22, rect.Y + 22, Math.Max(1, rect.Width - 44), Math.Max(1, rect.Height - 51));
            var positions = points.Select((p, i) => new PointF(plot.X + i * plot.Width / Math.Max(1, points.Count - 1),
                plot.Bottom - (float)(((p.Value ?? 0) - minimum) / span) * plot.Height)).ToArray();
            using (var pen = new Pen(Track)) g.DrawLine(pen, plot.X, plot.Bottom, plot.Right, plot.Bottom);
            using (var pen = new Pen(Accents[0], 2f)) if (positions.Length > 1) g.DrawLines(pen, positions);
            for (int i = 0; i < positions.Length; i++)
            {
                using (var brush = new SolidBrush(Accents[0])) g.FillEllipse(brush, positions[i].X - 3, positions[i].Y - 3, 6, 6);
                Text(g, points[i].Value.HasValue ? Format(points[i].Value.Value) : "—", new RectangleF(positions[i].X - 42, positions[i].Y - 21, 84, 18), small, Ink, StringAlignment.Center, false);
                Text(g, points[i].Date.HasValue ? BusinessDate.Display(points[i].Date.Value) : points[i].Label,
                    new RectangleF(positions[i].X - 40, plot.Bottom + 5, 80, 22), small, Muted, StringAlignment.Center);
            }
        }
        private void DrawDonut(Graphics g, RectangleF rect)
        {
            decimal magnitude = item.Points.Sum(p => Math.Abs(p.Value ?? 0));
            if (magnitude == 0) { DrawRows(g, rect, false); return; }
            float diameter = Math.Min(rect.Height - 12f, rect.Width * .43f);
            if (diameter < 30) { DrawRows(g, rect, false); return; }
            var circle = new RectangleF(rect.Right - diameter - 4, rect.Y + 4, diameter, diameter);
            float angle = -90;
            // Bound drawing complexity, retaining all values in the virtual legend.
            var slices = item.Points.Take(24).Select(p => Math.Abs(p.Value ?? 0)).ToList();
            if (item.Points.Count > 24) slices.Add(item.Points.Skip(24).Sum(p => Math.Abs(p.Value ?? 0)));
            for (int i = 0; i < slices.Count; i++)
            {
                float sweep = (float)(slices[i] / magnitude) * 360f;
                if (sweep > 0) using (var pen = new Pen(Accents[i % Accents.Length], Math.Max(8, diameter * .14f)))
                    g.DrawArc(pen, circle, angle, sweep);
                angle += sweep;
            }
            Text(g, "نسب القيم", new RectangleF(circle.X + 10, circle.Y + circle.Height * .34f, circle.Width - 20, 25), body, Ink, StringAlignment.Center);
            bool signed = item.Points.Any(p => p.Value < 0);
            Text(g, signed ? "المطلقة" : "100%", new RectangleF(circle.X + 10, circle.Y + circle.Height * .55f, circle.Width - 20, 25), small, Muted, StringAlignment.Center);
            var points = item.Points.Skip(offset).Take(PageSize).ToList();
            float legendWidth = Math.Max(30, rect.Width - diameter - 25);
            for (int i = 0; i < points.Count; i++)
            {
                var point = points[i]; float y = rect.Y + i * 45;
                Text(g, point.Label, new RectangleF(rect.X, y, legendWidth, 20), small, Ink);
                string amount = (point.Value.HasValue ? Format(point.Value.Value) : "—") + " • "
                    + (Math.Abs(point.Value ?? 0) / magnitude * 100m).ToString("0.#", CultureInfo.InvariantCulture) + "%";
                Text(g, amount, new RectangleF(rect.X, y + 20, legendWidth, 20), small, Accents[(offset + i) % Accents.Length], StringAlignment.Far, false);
            }
        }
        private void Text(Graphics g, string text, RectangleF rect, Font font, Color color, StringAlignment align = StringAlignment.Near, bool rtl = true)
        {
            if (string.IsNullOrEmpty(text) || rect.Width <= 0 || rect.Height <= 0) return;
            if (!darkMode && color != Ink && color != Muted) color = Color.FromArgb(color.R / 2, color.G / 2, color.B / 2);
            using (var brush = new SolidBrush(color))
            using (var format = new StringFormat { Alignment = align, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap | (rtl ? StringFormatFlags.DirectionRightToLeft : 0) })
            {
                float measured = g.MeasureString(text, font).Width;
                if (measured > rect.Width && font == value)
                    using (var fitted = new Font(font.FontFamily, Math.Max(11f, font.Size * rect.Width / measured), font.Style, font.Unit))
                        g.DrawString(text, fitted, brush, rect, format);
                else g.DrawString(text, font, brush, rect, format);
            }
        }
        private static string Format(decimal amount) { return dataAcess.DisplayNumbers.Format(amount); }
        protected override void Dispose(bool disposing)
        { if (disposing) { body.Dispose(); small.Dispose(); value.Dispose(); } base.Dispose(disposing); }
    }
}
