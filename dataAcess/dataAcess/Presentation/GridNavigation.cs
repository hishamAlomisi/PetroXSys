using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace dataAcess.Presentation
{
    public static class GridNavigation
    {
        private static readonly ConditionalWeakTable<DataGridViewColumn,object> unavailable = new ConditionalWeakTable<DataGridViewColumn,object>();

        public static void SetAvailable(DataGridViewColumn column, bool available)
        {
            if (available) unavailable.Remove(column);
            else unavailable.GetOrCreateValue(column);
            column.Visible = available;
        }
        public static bool CanShow(DataGridViewColumn column) => !unavailable.TryGetValue(column,out _);

        public static DataGridViewCell VisibleCell(DataGridViewCell intended)
        {
            if (intended.Visible) return intended;
            return intended.OwningRow.Cells.Cast<DataGridViewCell>()
                .Where(cell => cell.Visible).OrderBy(cell => cell.OwningColumn.DisplayIndex).FirstOrDefault();
        }
    }
}
