using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace dataAcess
{
    public static class SuspendedAccounts
    {
        public const string Message = "الحساب موقف ولا يمكن التعامل معه.";

        internal static string Exclusion(string accountIdColumn) =>
            "NOT EXISTS (SELECT 1 FROM dbo.tblAccountsGroups AS suspendedGroup WITH (HOLDLOCK) " +
            "CROSS APPLY dbo.fn_split(CONVERT(nvarchar(max), suspendedGroup.AccountsList), ',') AS suspendedId " +
            "WHERE suspendedGroup.ID = 5 AND LTRIM(RTRIM(suspendedId.value)) = CONVERT(nvarchar(25), " + accountIdColumn + "))";

        public static bool IsSuspended(object value)
        {
            var account = AccountParameter(value);
            if (account == null) return false;
            using var result = Requests.GetDataWithParameters(SuspensionQuery, account);
            return ReadSuspended(result);
        }

        internal static async Task<bool> IsSuspendedAsync(object value, CancellationToken token)
        {
            var account = AccountParameter(value);
            if (account == null) return false;
            using var result = await Requests.ReadOpeningRecordsAsync(SuspensionQuery, token, account).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            return ReadSuspended(result);
        }

        private static readonly string SuspensionQuery = "SELECT CAST(CASE WHEN " + Exclusion("@account") +
            " THEN 0 ELSE 1 END AS bit) AS Suspended";

        private static SqlParameter AccountParameter(object value) =>
            long.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out long id) && id > 0 ?
                new SqlParameter("@account", SqlDbType.BigInt) { Value = id } : null;

        private static bool ReadSuspended(DataTable result)
        {
            if (result.Columns.Contains("error")) throw new InvalidOperationException(Convert.ToString(result.Rows[0][0]));
            return Convert.ToBoolean(result.Rows[0]["Suspended"]);
        }

        public static bool CanUse(object value)
        {
            try
            {
                if (!IsSuspended(value)) return true;
                msg.errorMsg(Message);
            }
            catch (InvalidOperationException ex) { msg.errorMsg(ex.Message); }
            return false;
        }

        internal static void EnsureAllowed(SqlConnection connection, SqlTransaction transaction, params long[] accounts)
        {
            using var command = new SqlCommand("SELECT 1 WHERE NOT " + Exclusion("@account"), connection, transaction);
            var id = command.Parameters.Add("@account", SqlDbType.BigInt);
            foreach (long account in accounts)
            {
                id.Value = account;
                if (command.ExecuteScalar() != null) throw new InvalidOperationException(Message);
            }
        }

        internal static void EnsureDocumentAllowed(SqlConnection connection, SqlTransaction transaction, long entry)
        {
            using var command = new SqlCommand("SELECT TOP (1) 1 FROM dbo.tblEntriesDetails d WHERE d.ParentID = @entry AND NOT " +
                Exclusion("d.AccountID"), connection, transaction);
            command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
            if (command.ExecuteScalar() != null) throw new InvalidOperationException(Message);
        }
    }
}
