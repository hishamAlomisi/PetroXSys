using System;
using System.Data;
using System.Globalization;
using System.Linq;
using dataAcess.Presentation;

namespace Station_System.PL
{
    internal static class LoginUserCatalog
    {
        internal static DataRow Find(DataTable users, string identity)
        {
            if (users == null || !users.Columns.Contains("userName")) return null;
            string text = (identity ?? "").Trim();
            if (text.Length == 0) return null;
            var rows = users.Rows.Cast<DataRow>().Where(row => row.RowState != DataRowState.Deleted);
            DataRow named = rows.FirstOrDefault(row => string.Equals(Convert.ToString(row["userName"]), text, StringComparison.OrdinalIgnoreCase));
            if (named != null) return named;
            if (!users.Columns.Contains("id") || !long.TryParse(NumberBox.Normalize(text), NumberStyles.None, CultureInfo.InvariantCulture, out long id)) return null;
            return rows.FirstOrDefault(row => long.TryParse(Convert.ToString(row["id"], CultureInfo.InvariantCulture), out long candidate) && candidate == id);
        }
    }
}
