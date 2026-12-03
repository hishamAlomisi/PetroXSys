using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Reflection;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Padding = System.Windows.Forms.Padding;

namespace Station_System
{
    internal sealed class PetroXCompactStandardButtonWindow
    {
        private static readonly ConditionalWeakTable<Button, PetroXCompactStandardButtonWindow> windows = new ConditionalWeakTable<Button, PetroXCompactStandardButtonWindow>();
        private readonly Button button;
        internal static void Apply(Button button)
        {
            windows.GetValue(button, b => new PetroXCompactStandardButtonWindow(b));
            typeof(Control).GetMethod("SetStyle", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(button, new object[] { ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true });
            button.Invalidate();
        }
        private PetroXCompactStandardButtonWindow(Button value)
        {
            button = value;
            button.Paint += delegate(object sender, PaintEventArgs e) { if (!button.IsDisposed) Paint(e.Graphics); };
        }
        private void Paint(Graphics graphics)
        {
            Rectangle bounds = button.ClientRectangle;
            if (bounds.Width < 2 || bounds.Height < 2) return;
            graphics.ResetClip();
            graphics.SetClip(bounds);
            if (PL.PetroXActionTemplate.Paint(button, graphics, button.Capture && Control.MouseButtons == MouseButtons.Left)) return;
            bool custom = PetroXDisplay.Current.ButtonColorsConfigured;
            Color back = custom ? Color.FromArgb(PetroXDisplay.Current.Button.BackArgb) : button.BackColor;
            Color fore = button.Enabled ? button.ForeColor : SystemColors.GrayText;
            bool hover = bounds.Contains(button.PointToClient(Control.MousePosition));
            bool pressed = button.Capture && (Control.MouseButtons & MouseButtons.Left) != 0;
            if (!custom && button.UseVisualStyleBackColor)
                ButtonRenderer.DrawButton(graphics, bounds, !button.Enabled ? System.Windows.Forms.VisualStyles.PushButtonState.Disabled : pressed ? System.Windows.Forms.VisualStyles.PushButtonState.Pressed : hover ? System.Windows.Forms.VisualStyles.PushButtonState.Hot : System.Windows.Forms.VisualStyles.PushButtonState.Normal);
            else
            {
                if (back.A != 255) back = button.Parent == null ? SystemColors.Control : button.Parent.BackColor;
                using (var brush = new SolidBrush(pressed ? ControlPaint.Dark(back, .06f) : hover ? ControlPaint.Light(back, .06f) : back)) graphics.FillRectangle(brush, bounds);
                using (var pen = new Pen(Color.FromArgb(PetroXDisplay.Current.FieldBorderArgb))) graphics.DrawRectangle(pen, 0, 0, bounds.Width - 1, bounds.Height - 1);
            }
            Padding inset = button.Padding;
            Rectangle text = Rectangle.FromLTRB(bounds.Left + 1 + inset.Left, bounds.Top + 1 + inset.Top,
                Math.Max(bounds.Left + 1 + inset.Left, bounds.Right - 1 - inset.Right),
                Math.Max(bounds.Top + 1 + inset.Top, bounds.Bottom - 1 - inset.Bottom));
            if (button.Image != null)
            {
                Size icon = button.Image.Size;
                bool right = button.ImageAlign == ContentAlignment.TopRight || button.ImageAlign == ContentAlignment.MiddleRight || button.ImageAlign == ContentAlignment.BottomRight;
                Rectangle image = new Rectangle(right ? text.Right - icon.Width : text.Left, text.Top + (text.Height - icon.Height) / 2, icon.Width, icon.Height);
                if (button.Enabled) graphics.DrawImage(button.Image, image); else ControlPaint.DrawImageDisabled(graphics, button.Image, image.Left, image.Top, back);
                if (!right) text.X += icon.Width;
                text.Width = Math.Max(1, text.Width - icon.Width);
            }
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping;
            if (button.TextAlign == ContentAlignment.MiddleLeft || button.TextAlign == ContentAlignment.TopLeft || button.TextAlign == ContentAlignment.BottomLeft) flags |= TextFormatFlags.Left;
            else if (button.TextAlign == ContentAlignment.MiddleRight || button.TextAlign == ContentAlignment.TopRight || button.TextAlign == ContentAlignment.BottomRight) flags |= TextFormatFlags.Right;
            else flags |= TextFormatFlags.HorizontalCenter;
            if (button.RightToLeft == RightToLeft.Yes) flags |= TextFormatFlags.RightToLeft;
            TextRenderer.DrawText(graphics, button.Text, button.Font, text, fore, flags);
            if (button.Focused) ControlPaint.DrawFocusRectangle(graphics, bounds, fore, back);
        }
    }

    // Keep DotNetBar's input, validation and accessibility behavior; its themed
    // text inset cannot fit a content-height button, so paint that surface directly.
    internal sealed class PetroXCompactButtonWindow : NativeWindow
    {
        private static readonly ConditionalWeakTable<ButtonX, PetroXCompactButtonWindow> windows = new ConditionalWeakTable<ButtonX, PetroXCompactButtonWindow>();
        private readonly ButtonX button;
        private bool painting;
        internal static void Apply(ButtonX button) { windows.GetValue(button, b => new PetroXCompactButtonWindow(b)); button.Invalidate(); }
        private PetroXCompactButtonWindow(ButtonX value)
        {
            button = value;
            button.HandleCreated += delegate { AssignHandle(button.Handle); };
            button.HandleDestroyed += delegate { if (Handle != IntPtr.Zero) ReleaseHandle(); };
            button.Disposed += delegate { if (Handle != IntPtr.Zero) ReleaseHandle(); };
            if (button.IsHandleCreated) AssignHandle(button.Handle);
        }
        protected override void WndProc(ref Message message)
        {
            base.WndProc(ref message);
            if (painting || button.IsDisposed || (message.Msg != 0x0f && message.Msg != 0x318 && message.Msg != 0x317)) return;
            bool print = message.Msg != 0x0f && message.WParam != IntPtr.Zero;
            painting = true;
            try
            {
                using (Graphics graphics = print ? Graphics.FromHdc(message.WParam) : Graphics.FromHwnd(Handle)) Paint(graphics);
            }
            finally { painting = false; }
        }
        private void Paint(Graphics graphics)
        {
            Rectangle bounds = button.ClientRectangle;
            if (bounds.Width < 2 || bounds.Height < 2) return;
            if (PL.PetroXActionTemplate.Paint(button, graphics, button.Capture && Control.MouseButtons == MouseButtons.Left)) return;
            bool custom = PetroXDisplay.Current.ButtonColorsConfigured;
            Color back = custom ? Color.FromArgb(PetroXDisplay.Current.Button.BackArgb) : button.ColorScheme.ItemBackground;
            Color back2 = custom ? back : button.ColorScheme.ItemBackground2;
            if (back.IsEmpty || back.A != 255) back = button.BackColor.A == 255 ? button.BackColor : SystemColors.Control;
            if (back2.IsEmpty || back2.A != 255) back2 = back;
            bool hover = bounds.Contains(button.PointToClient(Control.MousePosition));
            if (button.Enabled && hover) { back = ControlPaint.Light(back, .06f); back2 = ControlPaint.Light(back2, .06f); }
            using (var brush = new LinearGradientBrush(bounds, back, back2, 90f)) graphics.FillRectangle(brush, bounds);
            using (var pen = new Pen(Color.FromArgb(PetroXDisplay.Current.FieldBorderArgb))) graphics.DrawRectangle(pen, 0, 0, bounds.Width - 1, bounds.Height - 1);
            Color fore = button.Enabled ? button.ForeColor : SystemColors.GrayText;
            Padding inset = button.Padding;
            Rectangle text = Rectangle.FromLTRB(bounds.Left + 1 + inset.Left, bounds.Top + 1 + inset.Top,
                Math.Max(bounds.Left + 1 + inset.Left, bounds.Right - 1 - inset.Right),
                Math.Max(bounds.Top + 1 + inset.Top, bounds.Bottom - 1 - inset.Bottom));
            float scale = graphics.DpiX / 96f;
            bool symbol = button.Image == null && !string.IsNullOrEmpty(button.Symbol);
            Size icon = button.Image == null ? symbol ? new Size((int)Math.Ceiling((button.SymbolSize > 0 ? button.SymbolSize : 16f) * scale), (int)Math.Ceiling((button.SymbolSize > 0 ? button.SymbolSize : 16f) * scale)) : Size.Empty : button.Image.Size;
            if (!icon.IsEmpty)
            {
                bool right = button.RightToLeft == RightToLeft.Yes || button.ImagePosition == eImagePosition.Right;
                Rectangle image = new Rectangle(right ? text.Right - icon.Width : text.Left, text.Top + (text.Height - icon.Height) / 2, icon.Width, icon.Height);
                if (symbol)
                {
                    Font font = Symbols.GetFont(button.SymbolSize > 0 ? button.SymbolSize : 16f, button.SymbolSet);
                    TextRenderer.DrawText(graphics, Symbols.GetSymbol(button.Symbol), font, image, button.Enabled && !button.SymbolColor.IsEmpty ? button.SymbolColor : fore, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                else if (button.Enabled) graphics.DrawImage(button.Image, image);
                else ControlPaint.DrawImageDisabled(graphics, button.Image, image.Left, image.Top, back);
                if (!right) text.X += icon.Width;
                text.Width = Math.Max(1, text.Width - icon.Width);
            }
            TextRenderer.DrawText(graphics, button.Text, button.Font, text, fore, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | (button.RightToLeft == RightToLeft.Yes ? TextFormatFlags.RightToLeft : 0));
            if (button.Focused) ControlPaint.DrawFocusRectangle(graphics, bounds, fore, back);
        }
    }
}
