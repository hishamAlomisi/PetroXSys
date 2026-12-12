using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Station_System.PL
{
    internal static class StationReportStyles
    {
        // Format the displayed cells. Walking DataGridView.Rows after every bind creates
        // native row objects for the entire result, even for records far outside the viewport.
        internal static void Attach(DataGridView grid, string column, bool excludeGrandPumpTotal = false, bool emphasizeTotals = false)
        {
            Font bold = null;
            grid.Disposed += (sender, args) => bold?.Dispose();
            grid.CellFormatting += (sender, args) =>
            {
                if (args.RowIndex < 0 || !(grid.Rows[args.RowIndex].DataBoundItem is DataRowView view) ||
                    !view.Row.Table.Columns.Contains(column)) return;
                string label = Convert.ToString(view[column]);
                if (!label.Contains("اجمالي")) return;
                if (excludeGrandPumpTotal && view.Row.Table.Columns.Contains("المضخة") &&
                    Convert.ToString(view["المضخة"]).Contains("اجمالي الكل")) return;
                args.CellStyle.BackColor = emphasizeTotals && label == "الاجمالي" ? SystemColors.MenuBar : Color.Lavender;
                if (emphasizeTotals)
                    args.CellStyle.Font = bold ?? (bold = new Font("Segoe UI Semibold", 9f, FontStyle.Bold));
            };
        }
    }
}
