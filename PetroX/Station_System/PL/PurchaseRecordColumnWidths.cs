using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System.PL
{
    internal sealed class PurchaseRecordColumnWidths
    {
        private readonly DataGridView grid;
        private readonly Dictionary<string, int> baseline = new Dictionary<string, int>();
        private readonly Dictionary<string, int> manual = new Dictionary<string, int>();
        private Font headerFont;
        private int headerPadding, dpi;

        internal PurchaseRecordColumnWidths(DataGridView grid)
        {
            this.grid = grid;
            grid.AllowUserToResizeColumns = true;
            grid.AllowUserToResizeRows = false;
        }

        internal bool HasBaseline(List<DataGridViewColumn> columns)
        {
            var header = grid.ColumnHeadersDefaultCellStyle;
            return Equals(headerFont, header.Font) && headerPadding == header.Padding.Horizontal && dpi == grid.DeviceDpi &&
                columns.All(column => baseline.ContainsKey(column.Name));
        }

        internal void Capture(List<DataGridViewColumn> columns)
        {
            // Snapshot all widths before taking any column out of Fill, which redistributes the remaining space.
            baseline.Clear();
            foreach (var column in columns) baseline.Add(column.Name, column.Width);
            headerFont = grid.ColumnHeadersDefaultCellStyle.Font;
            headerPadding = grid.ColumnHeadersDefaultCellStyle.Padding.Horizontal;
            dpi = grid.DeviceDpi;
        }

        internal void ResetManual() => manual.Clear();

        internal void Remember(DataGridViewColumn column)
        {
            // Bound columns can be regenerated on refresh. Store the user's width by field name.
            if (column.AutoSizeMode == DataGridViewAutoSizeColumnMode.None && baseline.ContainsKey(column.Name))
                manual[column.Name] = column.Width;
        }

        internal void Apply(List<DataGridViewColumn> columns, Dictionary<DataGridViewColumn, int> originalMinimums)
        {
            foreach (var column in columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                column.Resizable = DataGridViewTriState.True;
                if (originalMinimums.TryGetValue(column, out int minimum)) column.MinimumWidth = minimum;
                if (column.Name == "التاريخ") column.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                column.Width = manual.TryGetValue(column.Name, out int width) ? width : DefaultWidth(column);
            }
        }

        private int DefaultWidth(DataGridViewColumn column)
        {
            int width = baseline[column.Name];
            switch (column.Name)
            {
                case "المورد":
                case "ملاحظات":
                    return width * 2;
                case "طريقة حساب الاجور":
                    return (int)Math.Round(width * 1.3, MidpointRounding.AwayFromZero);
                case "المتبقي":
                    return baseline.TryGetValue("اجمالي الفاتورة", out int total) ? total : width;
                case "التاريخ":
                    var style = column.InheritedStyle;
                    // SQL style 103 supplies ten characters. Include the cell padding and its single grid line.
                    return TextRenderer.MeasureText("00/00/0000", style.Font).Width + style.Padding.Horizontal + 1;
                default:
                    return width;
            }
        }
    }
}
