using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace dataAcess.Presentation
{
    public sealed class StatementDocument
    {
        public long EntryId { get; }
        public long Number { get; }
        public string Type { get; }
        public DateTime? Date { get; }
        public StatementDocument(long entryId, long number, string type, DateTime? date)
        {
            EntryId = entryId;
            Number = number;
            Type = type;
            Date = date?.Date;
        }
    }

    public static class StatementDocuments
    {
        public static Func<StatementDocument, bool> OpenRequested;

        private static object Cell(DataGridViewRow row, params string[] names)
        {
            foreach (string name in names)
                if (row.DataGridView.Columns.Contains(name)) return row.Cells[name].Value;
            return null;
        }

        public static StatementDocument FromRow(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow || row.DataGridView == null ||
                row.DataBoundItem is DataRowView bound && GridSummaryRows.Contains(bound.Row)) return null;
            return ReadDocument(names => Cell(row, names));
        }

        public static StatementDocument FromDataRow(DataRow row)
        {
            if (row == null || GridSummaryRows.Contains(row)) return null;
            return ReadDocument(names =>
            {
                foreach (string name in names)
                    if (row.Table.Columns.Contains(name)) return row[name];
                return null;
            });
        }

        private static StatementDocument ReadDocument(Func<string[], object> cell)
        {
            long.TryParse(Convert.ToString(cell(new[] { "EntryID", "parentID" }), CultureInfo.InvariantCulture), out long entry);
            long.TryParse(Convert.ToString(cell(new[] { "رقمها", "رقمه", "DocID" }), CultureInfo.InvariantCulture), out long number);
            string type = Convert.ToString(cell(new[] { "العملية", "المستند", "DocType" })).Trim();
            if (entry <= 0 && number <= 0 || string.IsNullOrWhiteSpace(type)) return null;
            object rawDate = cell(new[] { "التاريخ", "TheDate" });
            DateTime? date = rawDate is DateTime value ? value : (DateTime?)null;
            if (!date.HasValue && DateTime.TryParseExact(Convert.ToString(rawDate),
                new[] { "d/M/yyyy", "yyyy/M/d", "yyyy-MM-dd", "d/M/yyyy HH:mm:ss" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed)) date = parsed;
            return new StatementDocument(entry, number, type, date);
        }

        public static bool Open(DataGridViewRow row)
        {
            var document = FromRow(row);
            return document != null && OpenRequested != null && OpenRequested(document);
        }

        public static int Find(DataTable table, string column, long entryId)
        {
            if (table == null || !table.Columns.Contains(column) || entryId <= 0) return -1;
            for (int index = 0; index < table.Rows.Count; index++)
                if (long.TryParse(Convert.ToString(table.Rows[index][column], CultureInfo.InvariantCulture), out long value) && value == entryId)
                    return index;
            return -1;
        }

        public static bool SelectRow(DataGridView grid, string column, long entryId)
        {
            if (!grid.Columns.Contains(column) || entryId <= 0) return false;
            foreach (DataGridViewRow row in grid.Rows)
                if (!row.IsNewRow && long.TryParse(Convert.ToString(row.Cells[column].Value, CultureInfo.InvariantCulture), out long value) && value == entryId)
                {
                    var cell = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(item => item.Visible);
                    if (cell == null) return false;
                    grid.CurrentCell = cell;
                    row.Selected = true;
                    if (grid.Visible) grid.FirstDisplayedScrollingRowIndex = row.Index;
                    return true;
                }
            return false;
        }
    }
}
