using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace dataAcess
{
    public static class BranchDatabase
    {
        private static SqlConnection upgradedTemplate;
        private static SqlConnection aggregateTemplate;

        public static bool IsInstalled
        {
            get
            {
                SqlConnection template = Volatile.Read(ref upgradedTemplate);
                return template != null && ReferenceEquals(template, dataAccessLayer.con);
            }
        }

        internal static bool HasAggregateSelection
        {
            get
            {
                SqlConnection template = Volatile.Read(ref aggregateTemplate);
                return template != null && ReferenceEquals(template, dataAccessLayer.con);
            }
        }

        internal static async Task RefreshInstallationAsync(SqlConnection connection, CancellationToken token)
        {
            SqlConnection template = dataAccessLayer.con;
            if (template == null ||
                !string.Equals(template.DataSource, connection.DataSource, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(template.Database, connection.Database, StringComparison.OrdinalIgnoreCase)) return;

            using var command = new SqlCommand(@"SELECT CASE
                WHEN OBJECT_ID(N'dbo.PetroXCurrentBranchID', N'FN') IS NULL THEN 0
                WHEN OBJECT_ID(N'dbo.PetroXSelected_viewExchangeDeff', N'IF') IS NOT NULL
                 AND OBJECT_ID(N'dbo.PetroXSelected_ViewDeffrent', N'IF') IS NOT NULL
                 AND OBJECT_ID(N'dbo.PetroXSelected_viewTrialBalanc', N'IF') IS NOT NULL THEN 2
                ELSE 1 END", connection);
            int version = (int)await command.ExecuteScalarAsync(token).ConfigureAwait(false);
            if (ReferenceEquals(template, dataAccessLayer.con))
            {
                Volatile.Write(ref aggregateTemplate, version >= 2 ? template : null);
                Volatile.Write(ref upgradedTemplate, version >= 1 ? template : null);
            }
        }

        public static void Open(SqlConnection connection)
        {
            if (connection.State == ConnectionState.Open) return;
            connection.Open();
            try
            {
                using var context = CreateContextCommand(connection);
                context?.ExecuteNonQuery();
            }
            catch
            {
                connection.Close();
                throw;
            }
        }

        public static async Task OpenAsync(SqlConnection connection, CancellationToken token)
        {
            if (connection.State == ConnectionState.Open) return;
            await connection.OpenAsync(token).ConfigureAwait(false);
            try
            {
                using var context = CreateContextCommand(connection);
                if (context != null) await context.ExecuteNonQueryAsync(token).ConfigureAwait(false);
            }
            catch
            {
                connection.Close();
                throw;
            }
        }

        private static SqlCommand CreateContextCommand(SqlConnection connection)
        {
            long branchId = clsSettings.BranchID;
            if (branchId <= 0 || !IsInstalled) return null;
            long.TryParse(clsSettings.userID, NumberStyles.Integer, CultureInfo.InvariantCulture, out long userId);
            string sql = "SET CONTEXT_INFO 0x50545842" + branchId.ToString("X16", CultureInfo.InvariantCulture) +
                "00000000" + userId.ToString("X16", CultureInfo.InvariantCulture) + ";";
            var selection = BranchDataScope.Active;
            if (selection?.Branches.Length > 0)
            {
                sql += " CREATE TABLE #PetroXSelectedBranches(BranchID bigint NOT NULL PRIMARY KEY);";
                foreach (var batch in selection.Branches.Select((id, index) => new { Id = id, Batch = index / 1000 })
                    .GroupBy(item => item.Batch))
                {
                    sql += " INSERT #PetroXSelectedBranches(BranchID) VALUES " +
                        string.Join(",", batch.Select(item => "(" + SqlNumber(item.Id) + ")")) + ";";
                }
            }
            return new SqlCommand(sql, connection);
        }

        public static SqlCommand ReadCommand(string sql, SqlConnection connection, SqlTransaction transaction = null,
            bool filterReferenceSources = true)
        {
            return new SqlCommand(ScopeRead(sql, filterReferenceSources), connection, transaction);
        }

        public static SqlCommand WriteCommand(string sql, SqlConnection connection, SqlTransaction transaction = null)
        {
            return new SqlCommand(ScopeWrite(sql), connection, transaction);
        }

        public static string ScopeRead(string sql, bool filterReferenceSources = true) =>
            IsInstalled && clsSettings.BranchID > 0 ?
                BranchSql.Read(sql, clsSettings.BranchID, BranchDataScope.Active,
                    filterReferenceSources && !BranchDataScope.IsOperationReport) : sql;

        public static string ScopeWrite(string sql) =>
            IsInstalled && clsSettings.BranchID > 0 ? BranchSql.Write(sql, clsSettings.BranchID) : sql;

        internal static string SqlNumber(long value) => value.ToString(CultureInfo.InvariantCulture);
    }
}
