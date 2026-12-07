using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Station_System.PL
{
    /// <summary>A small themed scroll control with the same range convention as WinForms ScrollBar.</summary>
    public sealed class DashboardScrollBar : Control
    {
        private int minimum, maximum = 100, value, smallChange = 1, largeChange = 10;
        private Orientation orientation = Orientation.Vertical;
        private bool darkMode = true, hovered, dragging;
        private float scale = 1f;
        private int dragAnchor;
        private long wheelRemainder;

        public DashboardScrollBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Color.FromArgb(14, 44, 78);
            TabStop = true;
            Cursor = Cursors.Hand;
            AccessibleRole = AccessibleRole.ScrollBar;
            Size = new Size(8, 96);
        }

        public event EventHandler ValueChanged;

        public Orientation Orientation
        {
            get { return orientation; }
            set
            {
                if (value != Orientation.Horizontal && value != Orientation.Vertical) throw new ArgumentOutOfRangeException("value");
                if (orientation == value) return;
                orientation = value;
                dragging = false;
                Capture = false;
                Invalidate();
            }
        }

        public bool DarkMode
        {
            get { return darkMode; }
            set { darkMode = value; BackColor = value ? Color.FromArgb(14, 44, 78) : Color.White; Invalidate(); }
        }

        public int Minimum
        {
            get { return minimum; }
            set { minimum = value; if (maximum < minimum) maximum = minimum; SetValue(this.value); Invalidate(); }
        }
        public int Maximum
        {
            get { return maximum; }
            set { maximum = Math.Max(minimum, value); SetValue(this.value); Invalidate(); }
        }
        public int Value { get { return value; } set { SetValue(value); } }
        public int SmallChange { get { return smallChange; } set { smallChange = Math.Max(1, value); } }
        public int LargeChange
        {
            get { return largeChange; }
            set { largeChange = Math.Max(1, value); SetValue(this.value); Invalidate(); }
        }
        public int MaximumValue { get { return (int)Math.Max((long)minimum, (long)maximum - largeChange + 1); } }

        public void ScrollBy(long amount)
        {
            long target = amount > 0 && value > long.MaxValue - amount ? long.MaxValue
                : amount < 0 && value < long.MinValue - amount ? long.MinValue : value + amount;
            SetValue(target);
        }

        private void SetValue(long requested)
        {
            int next = (int)Math.Max(minimum, Math.Min((long)MaximumValue, requested));
            if (next == value) return;
            value = next;
            Invalidate();
            if (IsHandleCreated) AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
            var changed = ValueChanged;
            if (changed != null) changed(this, EventArgs.Empty);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            using (var graphics = CreateGraphics()) scale = graphics.DpiX / 96f;
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            // Dashboard themes can set BackColor directly as well as through DarkMode.
            darkMode = BackColor.GetBrightness() < .5f;
            Invalidate();
        }

        private RectangleF TrackBounds
        {
            get
            {
                float padding = Math.Min(2 * scale, Math.Max(0, (orientation == Orientation.Vertical ? Height : Width) / 4f));
                return orientation == Orientation.Vertical
                    ? new RectangleF(0, padding, Width, Math.Max(0, Height - padding * 2))
                    : new RectangleF(padding, 0, Math.Max(0, Width - padding * 2), Height);
            }
        }

        private RectangleF ThumbBounds
        {
            get
            {
                RectangleF track = TrackBounds;
                float length = orientation == Orientation.Vertical ? track.Height : track.Width;
                double range = Math.Max(1d, (long)maximum - minimum + 1d);
                float thumbLength = Math.Min(length, Math.Max(Math.Min(length, 18 * scale), (float)(length * Math.Min(1d, largeChange / range))));
                double proportion = MaximumValue == minimum ? 0d : ((long)value - minimum) / (double)((long)MaximumValue - minimum);
                float start = (float)(Math.Max(0, length - thumbLength) * proportion);
                float thickness = Math.Min(hovered || dragging || Focused ? 6 * scale : 4 * scale,
                    orientation == Orientation.Vertical ? Width : Height);
                return orientation == Orientation.Vertical
                    ? new RectangleF((Width - thickness) / 2f, track.Y + start, thickness, thumbLength)
                    : new RectangleF(track.X + start, (Height - thickness) / 2f, thumbLength, thickness);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            scale = e.Graphics.DpiX / 96f;
            if (MaximumValue <= minimum) return;
            RectangleF rect = ThumbBounds;
            if (rect.Width <= 0 || rect.Height <= 0) return;
            bool active = hovered || dragging || Focused;
            Color color = darkMode ? (active ? Color.FromArgb(87, 125, 158) : Color.FromArgb(49, 82, 112))
                : (active ? Color.FromArgb(124, 155, 187) : Color.FromArgb(183, 201, 219));
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float diameter = Math.Min(rect.Width, rect.Height);
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(color))
            {
                path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
                path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
                path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                e.Graphics.FillPath(brush, path);
            }
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hovered = false; Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || MaximumValue <= minimum) return;
            Focus();
            RectangleF thumb = ThumbBounds;
            int position = orientation == Orientation.Vertical ? e.Y : e.X;
            float thumbStart = orientation == Orientation.Vertical ? thumb.Y : thumb.X;
            // The full narrow lane can be grabbed, rather than requiring a four-pixel hit.
            float thumbEnd = orientation == Orientation.Vertical ? thumb.Bottom : thumb.Right;
            if (position >= thumbStart && position <= thumbEnd)
            {
                dragging = true;
                dragAnchor = (int)Math.Round(position - thumbStart);
                Capture = true;
                Invalidate();
            }
            else ScrollBy(position < thumbStart ? -(long)largeChange : largeChange);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!dragging || !Capture) return;
            RectangleF track = TrackBounds, thumb = ThumbBounds;
            float trackStart = orientation == Orientation.Vertical ? track.Y : track.X;
            float travel = orientation == Orientation.Vertical ? track.Height - thumb.Height : track.Width - thumb.Width;
            if (travel <= 0) return;
            double fraction = ((orientation == Orientation.Vertical ? e.Y : e.X) - dragAnchor - trackStart) / travel;
            fraction = Math.Max(0d, Math.Min(1d, fraction));
            SetValue(minimum + (long)Math.Round(fraction * ((long)MaximumValue - minimum)));
        }
        protected override void OnMouseUp(MouseEventArgs e)
        { base.OnMouseUp(e); if (e.Button == MouseButtons.Left) { dragging = false; Capture = false; Invalidate(); } }
        protected override void OnMouseCaptureChanged(EventArgs e)
        { base.OnMouseCaptureChanged(e); if (!Capture) { dragging = false; Invalidate(); } }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (MaximumValue <= minimum) return;
            wheelRemainder += e.Delta;
            long turns = wheelRemainder / SystemInformation.MouseWheelScrollDelta;
            wheelRemainder %= SystemInformation.MouseWheelScrollDelta;
            int lines = SystemInformation.MouseWheelScrollLines;
            ScrollBy(-turns * (lines < 0 ? (long)largeChange : (long)lines * smallChange));
            var handled = e as HandledMouseEventArgs;
            if (handled != null) handled.Handled = true;
        }

        protected override bool IsInputKey(Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;
            return key == Keys.Home || key == Keys.End || key == Keys.PageUp || key == Keys.PageDown
                || (orientation == Orientation.Vertical && (key == Keys.Up || key == Keys.Down))
                || (orientation == Orientation.Horizontal && (key == Keys.Left || key == Keys.Right)) || base.IsInputKey(keyData);
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up: if (orientation != Orientation.Vertical) { base.OnKeyDown(e); return; } ScrollBy(-(long)smallChange); break;
                case Keys.Down: if (orientation != Orientation.Vertical) { base.OnKeyDown(e); return; } ScrollBy(smallChange); break;
                case Keys.Left: if (orientation != Orientation.Horizontal) { base.OnKeyDown(e); return; } ScrollBy(-(long)smallChange); break;
                case Keys.Right: if (orientation != Orientation.Horizontal) { base.OnKeyDown(e); return; } ScrollBy(smallChange); break;
                case Keys.PageUp: ScrollBy(-(long)largeChange); break;
                case Keys.PageDown: ScrollBy(largeChange); break;
                case Keys.Home: Value = minimum; break;
                case Keys.End: Value = MaximumValue; break;
                default: base.OnKeyDown(e); return;
            }
            e.Handled = e.SuppressKeyPress = true;
        }

        protected override AccessibleObject CreateAccessibilityInstance() { return new ScrollAccessibleObject(this); }
        private sealed class ScrollAccessibleObject : ControlAccessibleObject
        {
            private readonly DashboardScrollBar owner;
            public ScrollAccessibleObject(DashboardScrollBar owner) : base(owner) { this.owner = owner; }
            public override AccessibleRole Role { get { return AccessibleRole.ScrollBar; } }
            public override string Value
            {
                get { return owner.Value.ToString(CultureInfo.InvariantCulture); }
                set { int parsed; if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed)) owner.Value = parsed; }
            }
            public override string DefaultAction { get { return "تغيير موضع التمرير"; } }
            public override void DoDefaultAction() { dataAcess.Presentation.NativeInputState.Focus(owner); }
        }
    }
}
