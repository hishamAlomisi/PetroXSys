using System;
using System.Data;
using System.Linq;
using System.Windows.Controls;

namespace dataAcess.Presentation
{
    internal static class SavedVoucherRecords
    {
        internal static void ShowSaved(DataTable visible, DataTable saved, Action<DataTable> bind, DataGrid grid)
        {
            var records = Include(visible, saved);
            bind(records);
            if (saved.Rows.Count == 0) return;

            // Scroll without selecting the row and refilling the cleared editors.
            var lastSaved = records.Rows[records.Rows.Count - 1];
            var item = records.DefaultView.Cast<DataRowView>().FirstOrDefault(view => view.Row == lastSaved);
            if (item != null) grid.ScrollIntoView(item);
        }

        internal static DataTable Include(DataTable visible, DataTable saved, string key = "EntryID")
        {
            var result = visible != null && visible.Columns.Count > 0 ? visible.Copy() : saved.Clone();
            foreach (DataRow row in saved.Rows)
            {
                long id = Convert.ToInt64(row[key]);
                foreach (DataRow existing in result.AsEnumerable().Where(item => Convert.ToInt64(item[key]) == id).ToArray())
                    result.Rows.Remove(existing);
                result.ImportRow(row);
            }
            return result;
        }
    }
}
