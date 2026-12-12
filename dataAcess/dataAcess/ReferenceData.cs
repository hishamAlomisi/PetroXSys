using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace dataAcess
{
    public enum ReferenceKind { Accounts, Currencies, Branches, Materials, Shifts, Workers, Permissions, Pumps }

    public static class ReferenceData
    {
        private const string AccountQuery = "select * from tblAccounts";
        private static readonly object gate = new object();
        private static readonly Dictionary<(ReferenceKind Kind, string Query, long BranchID), DataTable> tables =
            new Dictionary<(ReferenceKind, string, long), DataTable>();
        private static SqlConnection source;
        private static long revision;

        internal static (DataTable Accounts, DataTable Funds, DataTable Currencies, long Revision) VoucherCatalogs
        {
            get { lock (gate) return (dataClass.dtAllAccounts, dataClass.dtFunds, dataClass.dtCurrencies, revision); }
        }

        // UI bindings get their own table and currency manager. A screen can sort or
        // edit its local rows without changing the session's reference data.
        public static DataTable Read(ReferenceKind kind, string query) =>
            Read(kind, query, connection => ReadTable(connection, query));

        public static DataTable ReadProcedure(ReferenceKind kind, string procedure) =>
            Read(kind, "EXEC " + procedure, connection => ReadTable(connection, procedure, CommandType.StoredProcedure));

        private static DataTable Read(ReferenceKind kind, string key, Func<SqlConnection, DataTable> load, string filter = "")
        {
            SqlConnection connection;
            long requestRevision;
            (ReferenceKind Kind, string Query, long BranchID) cacheKey;
            DataTable table;
            lock (gate)
            {
                connection = dataAccessLayer.con;
                if (!ReferenceEquals(source, connection))
                {
                    source = connection;
                    tables.Clear();
                    revision++;
                }
                requestRevision = revision;
                cacheKey = (kind, key, clsSettings.BranchID);
                tables.TryGetValue(cacheKey, out table);
            }
            if (table == null)
            {
                using (Presentation.FormOpeningTiming.Measure("Reference data load: " + kind)) table = load(connection);
                lock (gate)
                {
                    // A refresh or a new session can overtake a read. Only publish a result for the same cache revision.
                    if (requestRevision == revision && cacheKey.BranchID == clsSettings.BranchID &&
                        ReferenceEquals(connection, dataAccessLayer.con))
                    {
                        if (tables.TryGetValue(cacheKey, out var cached)) table = cached;
                        else if (table.Columns.Count > 0 && !table.Columns.Contains("error")) tables.Add(cacheKey, table);
                    }
                }
            }
            return string.IsNullOrWhiteSpace(filter) || table.Columns.Contains("error")
                ? table.Copy() : Filter(table, filter);
        }

        private static DataTable ReadTable(SqlConnection template, string query, CommandType type = CommandType.Text)
        {
            try
            {
                using var scope = BranchDataScope.UseReferenceData();
                using var connection = dataAccessLayer.CreateConnection(template);
                using var command = type == CommandType.StoredProcedure
                    ? new SqlCommand(query, connection) { CommandType = type }
                    : BranchDatabase.ReadCommand(query, connection);
                BranchDatabase.Open(connection);
                using var adapter = new SqlDataAdapter(command);
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
            catch (Exception ex)
            {
                var table = new DataTable();
                table.Columns.Add("error");
                table.Rows.Add(ex.Message);
                return table;
            }
        }

        public static void Invalidate(ReferenceKind kind)
        {
            lock (gate)
            {
                if (kind == ReferenceKind.Accounts) AccountListSource.Invalidate();
                revision++;
                var keys = new List<(ReferenceKind, string, long)>();
                foreach (var key in tables.Keys)
                    if (key.Kind == kind) keys.Add(key);
                foreach (var key in keys) tables.Remove(key);
            }
        }

        internal static void InvalidateAll()
        {
            lock (gate)
            {
                AccountListSource.Invalidate();
                revision++;
                tables.Clear();
            }
        }

        public static DataTable Accounts(string filter = "", params string[] allowedPermissions) =>
            AccountListSource.Read(() => AccountVisibility.Filter(RawAccounts(filter), "id", allowedPermissions));

        public static DataTable Funds(params string[] allowedPermissions)
        {
            string prefix = clsSettings.fundsAccounts.Replace("'", "''");
            return Accounts("accounttype='فرعي' and accountnumber like '" + prefix + "%' and accountnumber<>'" + prefix + "'", allowedPermissions);
        }

        internal static DataTable RawAccounts(string filter = "") =>
            Read(ReferenceKind.Accounts, AccountQuery, connection => ReadTable(connection, AccountQuery), filter);

        internal static DataTable Filter(DataTable table, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter) || table.Columns.Contains("error")) return table;
            DataTable result = table.Clone();
            foreach (DataRow row in table.Select(filter)) result.ImportRow(row);
            return result;
        }

        public static DataTable VisibleAccountTree(DataTable accounts) => AccountVisibility.FilterTree(accounts);

        internal static DataTable TreeAccounts(bool filterAccount = false)
        {
            DataTable accounts = Read(ReferenceKind.Accounts, "Account tree", connection => BuildAccountTreeTable());
            return AccountVisibility.FilterTree(accounts);
        }

        private static DataTable BuildAccountTreeTable()
        {
            var accounts = RawAccounts();
            if (accounts.Columns.Contains("error")) return accounts;
            var result = new DataTable { Locale = accounts.Locale, CaseSensitive = accounts.CaseSensitive };
            foreach (string name in new[] { "id", "accountName", "accountNumber", "accounttype", "fatherNumber" })
                result.Columns.Add(name, accounts.Columns[name].DataType);
            result.Columns.Add("fatherID", accounts.Columns["id"].DataType);
            var parents = accounts.AsEnumerable().Where(row => !row.IsNull("accountNumber"))
                .ToLookup(row => Convert.ToString(row["accountNumber"]).TrimEnd(),
                    StringComparer.Create(accounts.Locale, !accounts.CaseSensitive));
            foreach (DataRow account in accounts.Rows)
            {
                if (account.IsNull("fatherNumber")) continue;
                foreach (var parent in parents[Convert.ToString(account["fatherNumber"]).TrimEnd()])
                {
                    result.Rows.Add(account["id"], account["accountName"], account["accountNumber"],
                        account["accounttype"], parent["accountNumber"], parent["id"]);
                }
            }
            return result;
        }
    }
}
