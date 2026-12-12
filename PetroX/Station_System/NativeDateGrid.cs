using System;
using System.Windows.Forms;
using dataAcess;

namespace Station_System
{
    internal static class NativeDateGrid
    {
        internal static void Attach(DataGridView grid)
        {
            grid.CellFormatting -= Format;
            grid.CellFormatting += Format;
            grid.CellParsing -= Parse;
            grid.CellParsing += Parse;
        }

        private static void Format(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = (DataGridView)sender;
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || !(grid.Columns[e.ColumnIndex] is DataGridViewTextBoxColumn column)) return;
            string text = BusinessDate.CellText(e.Value, column.HeaderText + " " + column.DataPropertyName, e.CellStyle.Format);
            if (text == null) return;
            e.Value = text;
            e.FormattingApplied = true;
        }

        private static void Parse(object sender, DataGridViewCellParsingEventArgs e)
        {
            if (e.DesiredType != typeof(DateTime) || !(e.Value is string text) || string.IsNullOrWhiteSpace(text)) return;
            // A clock-only editor still uses its ordinary WinForms time parser.
            if (text.Contains(":") && text.IndexOfAny(new[] { '/', '-', '.' }) < 0) return;
            e.Value = BusinessDate.Read(text);
            e.ParsingApplied = true;
        }
    }
}
