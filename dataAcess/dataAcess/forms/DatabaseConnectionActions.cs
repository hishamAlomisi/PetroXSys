using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevComponents.DotNetBar;

namespace dataAcess.forms
{
    public sealed class DatabaseConnectionActions : TableLayoutPanel
    {
        public DatabaseConnectionActions()
        {
            Dock = DockStyle.Fill;
            Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            ColumnCount = 2;
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            RowCount = 7;
            RowStyles.Add(new RowStyle(SizeType.Absolute, 0));
            for (int i = 1; i <= 4; i++) RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            RowStyles.Add(new RowStyle(SizeType.Absolute, 0));
            RowStyles.Add(new RowStyle(SizeType.Absolute, 0));
        }

        public void FitButtons()
        {
            var buttons = Controls.OfType<ButtonX>().ToArray();
            if (buttons.Length == 0) return;
            int gap = Math.Max(2, Font.Height / 5);
            int height = buttons.Max(button => Math.Max(button.MinimumSize.Height,
                Math.Max(button.GetPreferredSize(Size.Empty).Height, button.Font.Height + 12)));
            int width = buttons.Max(button => Math.Max(button.MinimumSize.Width, button.GetPreferredSize(Size.Empty).Width));
            foreach (var button in buttons)
            {
                button.Dock = DockStyle.Fill;
                button.Margin = new System.Windows.Forms.Padding(gap);
            }
            for (int row = 1; row <= 4; row++) RowStyles[row].Height = height + 2 * gap;
            var status = Controls.OfType<Label>().FirstOrDefault();
            if (status != null)
            {
                status.MinimumSize = Size.Empty;
                status.MaximumSize = new Size(2 * (width + 2 * gap), 0);
                RowStyles[5].Height = string.IsNullOrEmpty(status.Text) ? 0 :
                    status.GetPreferredSize(status.MaximumSize).Height + status.Margin.Vertical;
            }
        }
    }
}
