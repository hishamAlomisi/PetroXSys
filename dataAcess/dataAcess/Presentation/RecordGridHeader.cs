using System;
using System.Drawing;
using System.Windows.Forms;

namespace dataAcess.Presentation
{
    public static class RecordGridHeader
    {
        public static readonly Color Fill = Color.FromArgb(212, 229, 255);
        public static readonly Color Ink = Color.FromArgb(9, 15, 89);
        private static readonly Color edge = Color.FromArgb(183, 203, 237);

        public static void PaintFace(Graphics graphics, Rectangle bounds)
        {
            if (bounds.Width < 1 || bounds.Height < 1) return;
            using (var brush = new SolidBrush(Fill))
                graphics.FillRectangle(brush, bounds);
            using (var pen = new Pen(edge))
                graphics.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
        }

        // The two trial-balance screens bind three debit/credit pairs followed by the account fields.
        private static readonly string[] periods = { "رصيد اول الفترة", "حركة الفتره", "رصيد اخر الفترة" };

        public static void PaintTrialBalance(DataGridView grid, Graphics graphics)
        {
            if (!grid.ColumnHeadersVisible || grid.Columns.Count < 8) return;
            Font font = grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font;
            PaintDebitCreditPairs(grid, graphics, 0, periods);
            PaintLabel(graphics, font, HeaderBounds(grid, 6), "رقم الحساب");
            PaintLabel(graphics, font, HeaderBounds(grid, 7), "اسم الحساب");
        }

        public static void PaintDebitCreditPairs(DataGridView grid, Graphics graphics, int firstColumn, string[] groups)
        {
            if (!grid.ColumnHeadersVisible || grid.Columns.Count < firstColumn + 2 * groups.Length) return;
            Font font = grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font;
            for (int period = 0; period < groups.Length; period++)
            {
                var debit = HeaderBounds(grid, firstColumn + 2 * period);
                var credit = HeaderBounds(grid, firstColumn + 2 * period + 1);
                var topDebit = PaintHalf(graphics, font, debit, "مدين");
                var topCredit = PaintHalf(graphics, font, credit, "دائن");
                if (!topDebit.IsEmpty && !topCredit.IsEmpty &&
                    (Math.Abs(topDebit.Left - topCredit.Right) <= 1 || Math.Abs(topCredit.Left - topDebit.Right) <= 1))
                    PaintLabel(graphics, font, Rectangle.Union(topDebit, topCredit), groups[period]);
                else
                {
                    PaintLabel(graphics, font, topDebit, groups[period]);
                    PaintLabel(graphics, font, topCredit, groups[period]);
                }
            }
        }

        private static Rectangle HeaderBounds(DataGridView grid, int column)
        {
            if (!grid.Columns[column].Visible) return Rectangle.Empty;
            var bounds = grid.GetCellDisplayRectangle(column, -1, true);
            return bounds.Width > 0 && bounds.Height > 0 ? bounds : Rectangle.Empty;
        }

        private static Rectangle PaintHalf(Graphics graphics, Font font, Rectangle bounds, string label)
        {
            if (bounds.IsEmpty) return bounds;
            int middle = bounds.Top + bounds.Height / 2;
            PaintLabel(graphics, font, Rectangle.FromLTRB(bounds.Left, middle, bounds.Right, bounds.Bottom), label);
            return Rectangle.FromLTRB(bounds.Left, bounds.Top, bounds.Right, middle);
        }

        private static void PaintLabel(Graphics graphics, Font font, Rectangle bounds, string label)
        {
            if (bounds.Width < 1 || bounds.Height < 1) return;
            PaintFace(graphics, bounds);
            TextRenderer.DrawText(graphics, label, font, bounds, Ink, TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.RightToLeft |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.PreserveGraphicsClipping);
        }
    }
}
