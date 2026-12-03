using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Station_System.PL
{
    public static class AccountNotificationIcon
    {
        public static Bitmap Create(int size = 32)
        {
            if (size < 16 || size > 256) throw new ArgumentOutOfRangeException("size");
            var bitmap = new Bitmap(size, size);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.ScaleTransform(size / 40f, size / 40f);
                using (var green = new SolidBrush(Color.FromArgb(37, 211, 102)))
                using (var white = new Pen(Color.White, 2.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                {
                    graphics.FillEllipse(green, 8, 1, 31, 31);
                    graphics.FillPolygon(green, new[] { new PointF(9, 25), new PointF(7, 34), new PointF(17, 29) });
                    // Handset inside the green WhatsApp speech bubble.
                    graphics.DrawArc(white, 16, 8, 15, 15, 110, 118);
                    graphics.DrawLines(white, new[] { new PointF(15.5f, 9.5f), new PointF(18, 8), new PointF(21, 12), new PointF(19, 14) });
                    graphics.DrawLines(white, new[] { new PointF(25, 21), new PointF(27, 18.5f), new PointF(31, 21), new PointF(29.5f, 24) });
                }
                using (var blue = new SolidBrush(Color.FromArgb(41, 119, 198)))
                using (var outline = new Pen(Color.White, 1.5f))
                {
                    var rectangle = new RectangleF(1, 24, 26, 13);
                    graphics.FillRectangle(blue, rectangle);
                    graphics.FillPolygon(blue, new[] { new PointF(5, 35), new PointF(3, 40), new PointF(11, 36) });
                    graphics.DrawRectangle(outline, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
                    using (var font = new Font("Arial", 8.5f, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (var white = new SolidBrush(Color.White))
                    using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        graphics.DrawString("SMS", font, white, new RectangleF(1, 25, 26, 11), format);
                }
            }
            return bitmap;
        }
    }
}
