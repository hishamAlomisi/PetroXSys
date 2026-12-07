using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;

namespace Station_System.PL
{
    internal sealed class PetroXActionTemplate
    {
        private readonly Color fill, border, ink;
        private readonly int index;
        private readonly Dictionary<int, Bitmap> images = new Dictionary<int, Bitmap>();
        private static readonly Bitmap atlas = LoadAtlas();
        private static readonly Dictionary<string, PetroXActionTemplate> actions = new Dictionary<string, PetroXActionTemplate>();

        static PetroXActionTemplate()
        {
            Add(0, "add", 0xe1f3e4, 0x81c892, 0x114421);
            Add(1, "delete", 0xffe1e4, 0xf47980, 0x9d161d);
            Add(2, "edit", 0xe1ebfc, 0x83a9ff, 0x103f9f);
            Add(3, "refresh", 0xe1f3e4, 0x81c892, 0x114421);
            Add(4, "print", 0xe1ebfc, 0x83a9ff, 0x103f9f);
            Add(5, "exit", 0xffe1e4, 0xf47980, 0x9d161d);
            Add(6, "search", 0xfff2ca, 0xe9bd43, 0x805900);
            Add(7, "save", 0xe1f3e4, 0x81c892, 0x114421);
            Add(8, "cancel", 0xffe1e4, 0xf47980, 0x9d161d);
            Add(9, "match", 0xefe6fb, 0xb394dd, 0x673197);
            Add(10, "new", 0xe1f3e4, 0x81c892, 0x114421);
            Add(11, "lock", 0xffe1e4, 0xf47980, 0x9d161d);
            Add(12, "view", 0xe1ebfc, 0x83a9ff, 0x103f9f);
        }

        private PetroXActionTemplate(int index, int fill, int border, int ink)
        {
            this.index = index;
            this.fill = Color.FromArgb(fill | unchecked((int)0xff000000));
            this.border = Color.FromArgb(border | unchecked((int)0xff000000));
            this.ink = Color.FromArgb(ink | unchecked((int)0xff000000));
        }

        private static void Add(int index, string kind, int fill, int border, int ink)
        { actions.Add(kind, new PetroXActionTemplate(index, fill, border, ink)); }

        private static Bitmap LoadAtlas()
        {
            using (var stream = typeof(PetroXActionTemplate).Assembly.GetManifestResourceStream("PetroX.ActionGlyphs.png"))
            using (var source = new Bitmap(stream)) return new Bitmap(source);
        }

        internal static PetroXActionTemplate For(Control button)
        {
            if (button is PetroXButton custom && custom.IconKind.Length > 0)
                return actions.TryGetValue(custom.IconKind, out var specified) ? specified : null;
            var kind = PetroXIcons.ButtonKind(button.Name, button.Text);
            return (button.Text ?? "").Any(char.IsLetter) && actions.TryGetValue(kind, out var template) ? template : null;
        }

        internal static int IconSize(Control button)
        { return Math.Max(1, (int)Math.Round(button.Font.SizeInPoints * PetroXDpi.ScaleFactor + 10f * PetroXDisplay.DesignScaleFactor(button))); }

        internal Bitmap ImageAt(int size)
        {
            if (images.TryGetValue(size, out var image)) return image;
            image = new Bitmap(size, size, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(image))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(atlas, new Rectangle(0, 0, size, size), index * 72, 0, 72, 72, GraphicsUnit.Pixel);
            }
            images.Add(size, image);
            return image;
        }

        internal static bool Paint(Control button, Graphics g, bool pressed)
        {
            if (RecordActionSurface.Paint(button,g,pressed)) return true;
            if (PetroXDisplay.Current.ButtonColorsConfigured && !RecordFormLayout.IsInstalled(button.FindForm())) return false;
            var template = For(button);
            if (template == null || button.Width < 3 || button.Height < 3) return false;
            template.Draw(button, g, pressed);
            return true;
        }

        private void Draw(Control button, Graphics g, bool pressed)
        {
            var bounds = button.ClientRectangle;
            var state = g.Save();
            try
            {
                g.ResetClip();
                g.SetClip(bounds);
                var behind = button.Parent?.BackColor ?? SystemColors.Control;
                using (var brush = new SolidBrush(behind)) g.FillRectangle(brush, bounds);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float diameter = Math.Min(Math.Min(bounds.Width - 1,bounds.Height - 1), Math.Max(4f, bounds.Height * .38f));
                var outline = RectangleF.FromLTRB(.5f, .5f, bounds.Right - .5f, bounds.Bottom - .5f);
                bool hover = button.Enabled && bounds.Contains(button.PointToClient(Control.MousePosition));
                Color face = !button.Enabled ? ControlPaint.Light(fill,.45f) : pressed ? ControlPaint.Dark(fill,.06f) : hover ? ControlPaint.Light(fill,.18f) : fill;
                using (var path = new GraphicsPath())
                using (var brush = new LinearGradientBrush(bounds, ControlPaint.Light(face,.14f), face, 90f))
                using (var pen = new Pen(button.Enabled ? border : ControlPaint.Light(border,.5f)))
                {
                    path.AddArc(outline.Left, outline.Top, diameter, diameter, 180, 90);
                    path.AddArc(outline.Right-diameter, outline.Top, diameter, diameter, 270, 90);
                    path.AddArc(outline.Right-diameter, outline.Bottom-diameter, diameter, diameter, 0, 90);
                    path.AddArc(outline.Left, outline.Bottom-diameter, diameter, diameter, 90, 90);
                    path.CloseFigure(); g.FillPath(brush,path); g.DrawPath(pen,path);
                }
                var p = button.Padding;
                var area = Rectangle.FromLTRB(1+p.Left, 1+p.Top, bounds.Right-1-p.Right, bounds.Bottom-1-p.Bottom);
                if (area.Width <= 0 || area.Height <= 0) return;
                int size = Math.Min(IconSize(button), Math.Min(area.Width,area.Height));
                int gap = Math.Min(area.Width-size, Math.Max(1,(int)Math.Round(3*PetroXDpi.ScaleFactor)));
                var flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.RightToLeft;
                int textWidth = Math.Min(area.Width-size-gap, TextRenderer.MeasureText(g,button.Text,button.Font,Size.Empty,flags).Width);
                int x = area.Left + (area.Width-size-gap-textWidth)/2;
                int y = area.Top + (area.Height-size)/2;
                var icon = ImageAt(size);
                if (button.Enabled) g.DrawImageUnscaled(icon,x,y);
                else ControlPaint.DrawImageDisabled(g,icon,x,y,face);
                TextRenderer.DrawText(g, button.Text, button.Font, new Rectangle(x+size+gap,area.Top,textWidth,area.Height), button.Enabled ? ink : SystemColors.GrayText, flags);
                if (dataAcess.Presentation.NativeInputState.Focused(button) && bounds.Width > 8 && bounds.Height > 8)
                    ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(bounds,-3,-3), ink,face);
            }
            finally { g.Restore(state); }
        }
    }
}
