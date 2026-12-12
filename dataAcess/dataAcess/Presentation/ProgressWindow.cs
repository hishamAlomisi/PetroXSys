using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace dataAcess.Presentation
{
    // A non-activating tool window, independent of the application's forms and tab order.
    internal sealed class ProgressWindow : Control
    {
        private const int CardWidth = 474, CardHeight = 144;
        private readonly Stopwatch animation = Stopwatch.StartNew();
        private readonly Font captionFont = new Font("Tahoma", 19, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly Button closeButton;
        private bool dismissible;
        private bool supportsWindowDpi = true;
        private const uint NoMoveSizeActivate = 0x0013;
        private const uint ShowWindowFlag = 0x0040, HideWindowFlag = 0x0080, NoZOrder = 0x0004;
        internal bool IsPresented { get; private set; }
        private string caption;
        private double fraction;
        internal event EventHandler UpdateRequested;
        internal event EventHandler CloseRequested;

        internal ProgressWindow()
        {
            // The native popup starts hidden. Keep managed paint enabled while native visibility is controlled without activation.
            SetTopLevel(true);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            AccessibleRole = AccessibleRole.ProgressBar;
            TabStop = false;
            closeButton = new Button
            {
                Name = "hideProgress", Text = "×", AccessibleName = "إغلاق نافذة التقدم",
                Font = captionFont, ForeColor = Color.White, BackColor = Color.FromArgb(77, 136, 201),
                FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false, Cursor = Cursors.Hand,
                TabStop = false, Visible = false
            };
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(186, 53, 61);
            closeButton.Click += (sender, args) => CloseRequested?.Invoke(this, EventArgs.Empty);
            Controls.Add(closeButton);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var p = base.CreateParams;
                p.Style = unchecked((int)0x80000000); // WS_POPUP
                p.ExStyle = 0x08080088 | (dismissible ? 0 : 0x20); // NOACTIVATE | LAYERED | TOOLWINDOW | TOPMOST
                p.ClassStyle |= 0x20000; // CS_DROPSHADOW
                return p;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SetLayeredWindowAttributes(Handle, 0, 255, 2);
        }

        internal void Present(string text, double completed, IntPtr ownerHandle, Rectangle owner)
        {
            if (caption != text) AccessibleName = caption = text;
            fraction = completed;
            var area = Screen.FromRectangle(owner).WorkingArea;
            var center = Rectangle.Intersect(area, owner);
            if (center.IsEmpty) center = area;
            int dpi = DeviceDpi;
            if (supportsWindowDpi)
            {
                try { uint ownerDpi = GetDpiForWindow(ownerHandle); if (ownerDpi > 0) dpi = (int)ownerDpi; }
                catch (EntryPointNotFoundException) { supportsWindowDpi = false; }
            }
            int width = Math.Min(area.Width, CardWidth * dpi / 96);
            int height = width * CardHeight / CardWidth;
            var bounds = new Rectangle(
                Math.Max(area.Left, Math.Min(area.Right - width, center.Left + (center.Width - width) / 2)),
                Math.Max(area.Top, Math.Min(area.Bottom - height, center.Top + (center.Height - height) / 2)), width, height);
            if (Bounds != bounds) Bounds = bounds;
            if (dismissible != (completed < 0))
            {
                dismissible = completed < 0;
                // Preparation is entirely click-through. A normal card accepts clicks on the close button.
                int style = GetWindowLong(Handle, -20);
                SetWindowLong(Handle, -20, dismissible ? style & ~0x20 : style | 0x20);
                closeButton.Visible = dismissible;
                if (dismissible) closeButton.CreateControl();
            }
            if (!IsPresented)
            {
                // The monitor only presents over the foreground PetroX window. A topmost, non-activating
                // popup stays above its busy owner even if the user clicks the rest of the shell.
                IsPresented = SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, NoMoveSizeActivate | ShowWindowFlag);
            }
            Invalidate();
        }

        internal void Dismiss()
        {
            if (IsPresented && SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, NoMoveSizeActivate | NoZOrder | HideWindowFlag))
                IsPresented = false;
        }

        protected override void WndProc(ref Message m)
        {
            if (OperationProgress.IsWakeMessage(m.Msg)) { UpdateRequested?.Invoke(this, EventArgs.Empty); return; }
            if (m.Msg == 0x0021) { m.Result = new IntPtr(3); return; } // MA_NOACTIVATE
            if (m.Msg == 0x0084) // WM_NCHITTEST
            {
                var location = PointToClient(new Point(m.LParam.ToInt32()));
                if (!dismissible || !closeButton.Bounds.Contains(location)) { m.Result = new IntPtr(-1); return; }
            }
            base.WndProc(ref m);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (Width <= 0 || Height <= 0) return;
            if (closeButton != null)
                closeButton.Bounds = new Rectangle(432 * Width / CardWidth, 3 * Height / CardHeight,
                    36 * Width / CardWidth, 31 * Height / CardHeight);
            using var path = Round(0, 0, Width, Height, 11f * Width / CardWidth);
            var previous = Region;
            Region = new Region(path);
            previous?.Dispose();
        }

        private static GraphicsPath Round(float x, float y, float width, float height, float radius)
        {
            float d = Math.Min(2 * radius, Math.Min(width, height));
            var path = new GraphicsPath();
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + width - d, y, d, d, 270, 90);
            path.AddArc(x + width - d, y + height - d, d, d, 0, 90);
            path.AddArc(x, y + height - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.ScaleTransform(Width / (float)CardWidth, Height / (float)CardHeight);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var card = new Rectangle(0, 0, CardWidth, CardHeight);
            using var surface = new LinearGradientBrush(card, Color.FromArgb(251, 253, 255), Color.FromArgb(230, 237, 250), 90f);
            g.FillRectangle(surface, card);
            var band = new Rectangle(0, 0, CardWidth, 38);
            using var blue = new LinearGradientBrush(band, Color.FromArgb(110, 168, 226), Color.FromArgb(65, 126, 199), 0f);
            blue.SetSigmaBellShape(.5f);
            g.FillRectangle(blue, band);
            using var outline = Round(1, 1, CardWidth - 2, CardHeight - 2, 10);
            using var border = new Pen(Color.FromArgb(177, 201, 230), 2);
            g.DrawPath(border, outline);

            double seconds = animation.Elapsed.TotalSeconds;
            int step = (int)(seconds * 12) % 12;
            for (int i = 0; i < 12; i++)
            {
                float shade = ((i - step + 12) % 12) / 11f;
                using var segment = new GraphicsPath();
                float angle = i * 30 - 90;
                segment.AddArc(35, 57, 64, 64, angle + 2, 24);
                segment.AddArc(45, 67, 44, 44, angle + 26, -24);
                segment.CloseFigure();
                using var ink = new SolidBrush(Color.FromArgb((int)(178 - 171 * shade), (int)(216 - 112 * shade), (int)(255 - 44 * shade)));
                g.FillPath(ink, segment);
            }

            using var format = new StringFormat(StringFormatFlags.DirectionRightToLeft)
            { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            using var navy = new SolidBrush(Color.FromArgb(13, 40, 92));
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.DrawString(caption, captionFont, navy, new RectangleF(119, 42, 338, 52), format);
            var track = new RectangleF(125, 95, 329, 20);
            using var trough = Round(track.X, track.Y, track.Width, track.Height, 10);
            using var trackBrush = new SolidBrush(Color.FromArgb(212, 223, 240));
            g.FillPath(trackBrush, trough);
            using var rim = new Pen(Color.FromArgb(182, 200, 225));
            g.DrawPath(rim, trough);
            // The first form has no completed fraction yet. Keep the bar moving during its construction.
            bool determinate = fraction > 0;
            float length = determinate ? (float)(track.Width * fraction) : track.Width * .55f;
            if (length < 1) return;
            float x = track.Left + (determinate ? 0 : (track.Width - length) * (float)(.5 - .5 * Math.Cos(seconds * 2.8)));
            using var fill = Round(x, track.Y + 1, length, track.Height - 2, 9);
            using var gradient = new LinearGradientBrush(track, Color.Cyan, Color.RoyalBlue, 90f);
            gradient.InterpolationColors = new ColorBlend
            {
                Positions = new[] { 0f, .32f, .62f, 1f },
                Colors = new[] { Color.FromArgb(88, 221, 255), Color.FromArgb(17, 185, 249), Color.FromArgb(0, 131, 234), Color.FromArgb(12, 102, 216) }
            };
            g.FillPath(gradient, fill);
            g.SetClip(fill);
            float light = x - 60 + (length + 60) * (float)(seconds % 1.6 / 1.6);
            using var shine = new LinearGradientBrush(new RectangleF(light, track.Y, 60, track.Height), Color.Transparent, Color.FromArgb(95, Color.White), 0f);
            shine.SetSigmaBellShape(.5f);
            g.FillRectangle(shine, light, track.Y, 60, track.Height);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) captionFont.Dispose();
            base.Dispose(disposing);
        }

        [DllImport("user32.dll")] private static extern uint GetDpiForWindow(IntPtr window);
        [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr window, int index);
        [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr window, int index, int style);
        [DllImport("user32.dll")] private static extern bool SetLayeredWindowAttributes(IntPtr window, int color, byte alpha, uint flags);
        [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int w, int h, uint flags);
    }
}
