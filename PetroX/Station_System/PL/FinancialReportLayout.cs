using System.Drawing;
using System.Windows.Forms;

namespace Station_System.PL
{
    internal static class FinancialReportLayout
    {
        internal static void Install(TableLayoutPanel page, Control title, DataGridView results,
            Control status, Control[][] rows, Control[] actions, Control[] notes)
        {
            page.SuspendLayout();
            page.Controls.Clear();
            page.ColumnStyles.Clear();
            page.RowStyles.Clear();
            page.ColumnCount = 2;
            page.RowCount = 2;
            page.RightToLeft = RightToLeft.Yes;
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            title.Dock = DockStyle.Fill;
            title.MinimumSize = new Size(0, title.Height);
            title.Margin = Padding.Empty;
            page.Controls.Add(title, 0, 0);
            page.SetColumnSpan(title, 2);
            results.Dock = DockStyle.Fill;
            results.Margin = Padding.Empty;
            page.Controls.Add(results, 0, 1);
            page.SetColumnSpan(results, 1);
            var side = new Panel { Name = "reportFilters", Dock = DockStyle.Fill, AutoScroll = true, Margin = Padding.Empty };
            var fields = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, RowCount = 0,
                Padding = new Padding(4), RightToLeft = RightToLeft.Yes };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (Control[] row in rows)
            {
                int index = fields.RowCount++;
                fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                var caption = (Label)row[0];
                caption.AutoSize = true;
                caption.Anchor = AnchorStyles.Right;
                fields.Controls.Add(caption, 0, index);
                var editors = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true,
                    RowCount = 1, ColumnCount = row.Length - 1, Margin = Padding.Empty };
                for (int i = 1; i < row.Length; i++)
                {
                    editors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / (row.Length - 1)));
                    row[i].Dock = DockStyle.Top;
                    row[i].MinimumSize = Size.Empty;
                    PetroXCompactFields.AddToFieldHost(editors, row[i]);
                    editors.SetCellPosition(row[i], new TableLayoutPanelCellPosition(i - 1, 0));
                }
                fields.Controls.Add(editors, 1, index);
            }
            var buttons = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, RowCount = 0, Margin = Padding.Empty };
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            int column = 0;
            foreach (Control action in actions)
            {
                // Report navigation commands have longer captions than print and refresh.
                bool fullRow = action.Text.Length > 14;
                if (column == 0 || fullRow)
                {
                    buttons.RowCount++;
                    buttons.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    column = 0;
                }
                action.Dock = DockStyle.Fill;
                action.AutoSize = true;
                action.MinimumSize = new Size(0, 28);
                buttons.Controls.Add(action, column, buttons.RowCount - 1);
                if (fullRow) buttons.SetColumnSpan(action, 2);
                column = fullRow ? 0 : 1 - column;
            }
            AddRow(fields, buttons);
            AddRow(fields, status);
            foreach (Control note in notes)
            {
                note.AutoSize = true;
                AddRow(fields, note);
            }
            side.Controls.Add(fields);
            page.Controls.Add(side, 1, 1);
            page.ResumeLayout(true);
        }

        private static void AddRow(TableLayoutPanel fields, Control control)
        {
            int row = fields.RowCount++;
            fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            control.Dock = DockStyle.Top;
            fields.Controls.Add(control, 0, row);
            fields.SetColumnSpan(control, 2);
        }
    }
}
