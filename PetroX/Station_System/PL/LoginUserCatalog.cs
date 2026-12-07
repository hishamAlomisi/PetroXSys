using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using dataAcess.Presentation;

namespace Station_System.PL
{
    internal sealed class LoginBranchOption
    {
        public string GroupName { get; set; }
        public string DisplayName { get; set; }
    }

    internal static class LoginUserCatalog
    {
        internal static List<LoginBranchOption> GetBranches(DataTable users)
        {
            var branches = new List<LoginBranchOption>();
            if (users == null || !users.Columns.Contains("usergroupName")) return branches;
            foreach (string group in users.Rows.Cast<DataRow>()
                .Where(row => row.RowState != DataRowState.Deleted)
                .Select(row => Convert.ToString(row["usergroupName"]).Trim())
                .Where(group => group.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                branches.Add(new LoginBranchOption
                {
                    GroupName = group,
                    DisplayName = string.Equals(group, "مدراء النظام", StringComparison.OrdinalIgnoreCase) ? "المركز الرئيسي" : group
                });
            }
            return branches;
        }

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
