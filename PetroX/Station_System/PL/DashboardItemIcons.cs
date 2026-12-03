using System.Drawing;
using System.Drawing.Drawing2D;

namespace Station_System.PL
{
    public static class DashboardItemIcons
    {
        public static void Draw(Graphics graphics, string key, Rectangle bounds, Color color)
        {
            var state = graphics.Save();
            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TranslateTransform(bounds.X, bounds.Y); graphics.ScaleTransform(bounds.Width / 24f, bounds.Height / 24f);
                using (var pen = new Pen(color, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                {
                    switch (key)
                    {
                        case "customers": case "suppliers":
                            graphics.DrawEllipse(pen, 8, 3, 7, 7); graphics.DrawArc(pen, 4, 11, 15, 15, 185, 170);
                            if (key == "suppliers") { graphics.DrawLine(pen, 17, 7, 22, 7); graphics.DrawLine(pen, 20, 5, 22, 7); graphics.DrawLine(pen, 20, 9, 22, 7); } break;
                        case "wallet": graphics.DrawRectangle(pen, 3, 6, 18, 14); graphics.DrawRectangle(pen, 14, 11, 7, 5); graphics.DrawLine(pen, 4, 4, 18, 4); break;
                        case "bank": graphics.DrawPolygon(pen, new[] { new Point(2, 7), new Point(12, 2), new Point(22, 7) });
                            for (int i = 5; i <= 19; i += 7) graphics.DrawLine(pen, i, 10, i, 19); graphics.DrawLine(pen, 2, 21, 22, 21); break;
                        case "stock": graphics.DrawPolygon(pen, new[] { new Point(3, 7), new Point(12, 2), new Point(21, 7), new Point(21, 18), new Point(12, 23), new Point(3, 18) });
                            graphics.DrawLine(pen, 3, 7, 12, 12); graphics.DrawLine(pen, 21, 7, 12, 12); graphics.DrawLine(pen, 12, 12, 12, 23); break;
                        case "fuel": graphics.DrawRectangle(pen, 4, 3, 10, 18); graphics.DrawRectangle(pen, 6, 5, 6, 5); graphics.DrawLine(pen, 2, 22, 16, 22);
                            graphics.DrawLines(pen, new[] { new Point(14, 13), new Point(18, 13), new Point(18, 19), new Point(21, 19), new Point(21, 7), new Point(18, 4) }); break;
                        case "cost": graphics.DrawRectangle(pen, 5, 2, 14, 20); graphics.DrawRectangle(pen, 8, 5, 8, 4);
                            for (int y = 13; y <= 18; y += 5) for (int x = 8; x <= 16; x += 4) graphics.DrawEllipse(pen, x, y, 1, 1); break;
                        case "income": case "expense":
                            bool up = key == "income"; graphics.DrawEllipse(pen, 2, 2, 20, 20); graphics.DrawLine(pen, 12, 6, 12, 18);
                            graphics.DrawLines(pen, up ? new[] { new Point(7, 11), new Point(12, 6), new Point(17, 11) } : new[] { new Point(7, 13), new Point(12, 18), new Point(17, 13) }); break;
                        case "returns": graphics.DrawArc(pen, 4, 5, 16, 16, 220, 290); graphics.DrawLines(pen, new[] { new Point(3, 3), new Point(3, 10), new Point(10, 10) }); break;
                        case "sales": graphics.DrawLines(pen, new[] { new Point(3, 3), new Point(5, 3), new Point(8, 16), new Point(19, 16), new Point(22, 6), new Point(6, 6) });
                            graphics.DrawEllipse(pen, 8, 19, 2, 2); graphics.DrawEllipse(pen, 18, 19, 2, 2); break;
                        default: graphics.DrawLine(pen, 3, 21, 22, 21); graphics.DrawRectangle(pen, 5, 13, 3, 7); graphics.DrawRectangle(pen, 11, 8, 3, 12); graphics.DrawRectangle(pen, 17, 3, 3, 17); break;
                    }
                }
            }
            finally { graphics.Restore(state); }
        }
    }
}
