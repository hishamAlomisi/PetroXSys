using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace dataAcess
{
    public static class AccountVisibility
    {
        public const string Report = "ShowAccounts";
        public const string Debit = "cmb_from_account";
        public const string Credit = "cmb_to_account";

        // Group 5 is the suspension list. Membership there blocks posting independently of visibility.
        private const long SuspendedGroup = 5;
        private const long SharedBranchGroup = 6;

        internal static string GroupsForUserQuery(string userIdSql) => @"SELECT g.ID AS GroupID, g.AccountsGroupName, g.AccountsList, e.PerName
FROM dbo.tblAccountsGroups g
LEFT JOIN dbo.tblProtectedAccountsExceptions e ON e.AccountsGroupID = g.ID AND e.AuthUserID = " + userIdSql;

        private static HashSet<long> HiddenIds(params string[] allowedPermissions)
        {
            long.TryParse(clsSettings.userID, NumberStyles.Integer, CultureInfo.InvariantCulture, out long userId);
            var groups = ReferenceData.Read(ReferenceKind.Permissions, GroupsForUserQuery(userId.ToString(CultureInfo.InvariantCulture)));
            if (groups.Columns.Contains("error"))
                throw new InvalidOperationException(Convert.ToString(groups.Rows[0][0]));
            return ResolveHiddenIds(groups, allowedPermissions);
        }

        internal static HashSet<long> ResolveHiddenIds(DataTable groups, params string[] allowedPermissions)
        {
            var grants = new HashSet<string>(allowedPermissions.Length == 0 ? new[] { Report } : allowedPermissions,
                StringComparer.OrdinalIgnoreCase) { "AllProcess" };
            var hidden = new HashSet<long>();
            foreach (var group in groups.AsEnumerable().GroupBy(row => Convert.ToInt64(row["GroupID"])))
            {
                DataRow first = group.First();
                string name = Convert.ToString(first["AccountsGroupName"]).Trim();
                if (group.Key == SuspendedGroup || (group.Key == SharedBranchGroup &&
                    (name == "حسابات مشتركة بين الفروع" || name == "مجموعة حسابات المركز الرئيسي"))) continue;
                if (group.Any(row => grants.Contains(Convert.ToString(row["PerName"]).Trim()))) continue;
                foreach (string member in Convert.ToString(first["AccountsList"]).Split(','))
                    if (TryAccountId(member, out long id)) hidden.Add(id);
            }
            return hidden;
        }

        private static bool TryAccountId(object value, out long id) =>
            long.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out id) && id > 0;

        public static string Condition(string accountIdColumn, params string[] allowedPermissions)
        {
            var ids = HiddenIds(allowedPermissions);
            return ids.Count == 0 ? "" : accountIdColumn + " NOT IN (" +
                string.Join(",", ids.OrderBy(id => id).Select(id => id.ToString(CultureInfo.InvariantCulture))) + ")";
        }

        public static string And(string accountIdColumn, params string[] allowedPermissions)
        {
            string condition = Condition(accountIdColumn, allowedPermissions);
            return condition.Length == 0 ? "" : " AND (" + accountIdColumn + " IS NULL OR " + condition + ") ";
        }

        public static string DocumentAnd(string entryIdColumn, params string[] allowedPermissions)
        {
            string condition = Condition("protectedLine.AccountID", allowedPermissions);
            return condition.Length == 0 ? "" : " AND NOT EXISTS (SELECT 1 FROM dbo.tblEntriesDetails AS protectedLine" +
                " WHERE protectedLine.ParentID = " + entryIdColumn + " AND NOT (" + condition + ")) ";
        }

        public static string ReportSource(string source, string alias, string accountIdColumn = "AccountID")
        {
            string condition = And(accountIdColumn);
            return condition.Length == 0 ? source + " AS " + alias
                : "(SELECT * FROM " + source + " WHERE 1=1" + condition + ") AS " + alias;
        }

        public static bool IsVisible(object value, params string[] allowedPermissions) =>
            TryAccountId(value, out long id) && !HiddenIds(allowedPermissions).Contains(id);

        public static DataTable Filter(DataTable accounts, string accountIdColumn = "id", params string[] allowedPermissions)
        {
            if (accounts.Rows.Count == 0 || accounts.Columns.Contains("error") || !accounts.Columns.Contains(accountIdColumn)) return accounts;
            return FilterRows(accounts, accountIdColumn, HiddenIds(allowedPermissions));
        }

        internal static DataTable FilterRows(DataTable accounts, string accountIdColumn, ISet<long> hidden)
        {
            if (hidden.Count == 0) return accounts;
            var rows = accounts.Clone();
            foreach (DataRow row in accounts.Rows)
                if (!TryAccountId(row[accountIdColumn], out long id) || !hidden.Contains(id)) rows.ImportRow(row);
            return rows;
        }

        internal static DataTable FilterTree(DataTable accounts)
        {
            if (accounts.Rows.Count == 0 || accounts.Columns.Contains("error")) return accounts;
            return FilterTreeRows(accounts, HiddenIds());
        }

        internal static DataTable FilterTreeRows(DataTable accounts, ISet<long> hidden)
        {
            if (hidden.Count == 0) return accounts;
            var source = accounts.AsEnumerable().ToLookup(row => Convert.ToString(row["accountNumber"]).TrimEnd(), StringComparer.OrdinalIgnoreCase);
            var result = FilterRows(accounts, "id", hidden);
            foreach (DataRow row in result.Rows)
            {
                string number = Convert.ToString(row["fatherNumber"]).TrimEnd();
                DataRow parent = source[number].FirstOrDefault();
                bool changed = false;
                var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                while (parent != null && TryAccountId(parent["id"], out long id) && hidden.Contains(id))
                {
                    changed = true;
                    number = Convert.ToString(parent["fatherNumber"]).TrimEnd();
                    parent = visited.Add(number) ? source[number].FirstOrDefault() : null;
                }
                if (!changed) continue;
                row["fatherNumber"] = parent == null ? "0" : parent["accountNumber"];
                if (result.Columns.Contains("fatherID")) row["fatherID"] = parent == null ? 0L : parent["id"];
            }
            return result;
        }
    }
}
