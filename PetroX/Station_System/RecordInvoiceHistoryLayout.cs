using System;
using System.Drawing;

namespace Station_System
{
    internal sealed partial class RecordFormLayout
    {
        private void ShowInvoiceTab()
        {
            bool history = invoiceHistory.Tabs.SelectedIndex == 1;
            SuspendLayout();
            try
            {
                viewport.Visible = !history;
                // Keep the detail ledger below the card visible on both tabs.
                foreach (var grid in results) grid.Visible = true;
                invoiceHistory.Visible = history;
            }
            finally { ResumeLayout(true); }
        }

        private void ArrangeInvoiceHistory(int gap, int x, int width, int titleHeight, int tabsHeight, int height, int cardHeight, int resultsWidth)
        {
            var title = applied.Title;
            int inset = S(6);
            int inner = Math.Max(1, width - 2 * inset);
            int top = gap + titleHeight + tabsHeight + inset;
            cardBounds = new Rectangle(x, gap, width, Math.Max(titleHeight + 1, cardHeight));
            titleHost.SetBounds(x + 1 + title.MarginLeft, gap + 1 + title.MarginTop,
                Math.Max(1, width - 2 - title.MarginLeft - title.MarginRight), Math.Max(1, titleHeight - title.MarginTop - title.MarginBottom));
            invoiceHistory.TabHost.SetBounds(x + inset, gap + titleHeight + S(3), inner, tabsHeight);
            invoiceHistory.SetBounds(x + inset, top, inner, Math.Max(1, cardBounds.Bottom - inset - top));
            ledgerBounds = Rectangle.Empty;
            if (results.Count > 0)
            {
                int y = side ? gap : cardBounds.Bottom + gap;
                ledgerBounds = new Rectangle(gap, y, side ? Math.Max(1, x - 2 * gap) : resultsWidth,
                    Math.Max(1, height - gap - y));
                var area = Rectangle.Inflate(ledgerBounds, -S(6), -S(6));
                for (int i = 0; i < results.Count; i++)
                {
                    int left = area.Left + area.Width * i / results.Count;
                    int right = area.Left + area.Width * (i + 1) / results.Count;
                    results[i].SetBounds(left, area.Top, Math.Max(1, right - left), Math.Max(1, area.Height));
                }
            }
            Invalidate();
        }
    }
}
