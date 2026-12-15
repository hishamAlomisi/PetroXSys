using System;
using System.Data;
using System.Linq;
using System.Windows.Controls;

namespace dataAcess.Presentation
{
    public static class SavedVoucherRecords
    {
        internal static void ShowSaved(DataTable visible, DataTable saved, Action<DataTable> bind, DataGrid grid)
        {
            var records = Include(visible, saved);
            bind(records);

            // Scroll without selecting the row and refilling the cleared editors.
            var lastSaved = records.Rows[records.Rows.Count - 1];
            var item = records.DefaultView.Cast<DataRowView>().FirstOrDefault(view => view.Row == lastSaved);
            if (item != null) grid.ScrollIntoView(item);
        }

        public static DataTable Include(DataTable visible, DataTable saved, string key = "EntryID")
        {
            if (saved == null || !saved.Columns.Contains(key) || saved.Rows.Count == 0)
                throw new InvalidOperationException("تم الحفظ وتعذر عرض السند. حدّث السجلات لعرضه.");

            var result = visible != null && visible.Columns.Contains(key) ? visible.Copy() : saved.Clone();
            var ids = new System.Collections.Generic.HashSet<long>(saved.AsEnumerable().Select(row => Convert.ToInt64(row[key])));
            foreach (var existing in result.AsEnumerable().Where(row => ids.Contains(Convert.ToInt64(row[key]))).ToArray())
                result.Rows.Remove(existing);

            foreach (DataRow row in saved.Rows) result.ImportRow(row);
            if (visible != null && visible.Columns.Contains(key)) result.DefaultView.Sort = visible.DefaultView.Sort;
            return result;
        }

        public static void ScrollToSaved(System.Windows.Forms.DataGridView grid, DataTable records)
        {
            if (!grid.IsHandleCreated || records.Rows.Count == 0 || grid.DisplayedRowCount(true) == 0) return;

            var lastSaved = records.Rows[records.Rows.Count - 1];
            foreach (System.Windows.Forms.DataGridViewRow row in grid.Rows)
            {
                if (!(row.DataBoundItem is DataRowView item) || item.Row != lastSaved) continue;
                if (row.Visible && !row.Frozen && (!row.Displayed || grid.GetRowDisplayRectangle(row.Index, true).Height < row.Height))
                    grid.FirstDisplayedScrollingRowIndex = row.Index;
                break;
            }
        }
    }
}
