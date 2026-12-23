using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace dataAcess
{
    public static class SalesReturnAccounts
    {
        public static DataTable Read(long entryId, bool cash = false)
        {
            using var connection = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            using var command = Choices(connection, null, entryId, cash);
            command.CommandText += " ORDER BY a.AccountNumber,a.ID";
            using var reader = command.ExecuteReader();
            var accounts = new DataTable();
            accounts.Load(reader);
            return accounts;
        }

        public static void Validate(SqlConnection connection, SqlTransaction transaction, long entryId, long accountId, bool cash)
        {
            using var command = Choices(connection, transaction, entryId, cash);
            command.CommandText += " AND a.ID=@account";
            command.Parameters.Add("@account", SqlDbType.BigInt).Value = accountId;
            if (command.ExecuteScalar() == null)
                throw new InvalidOperationException("حساب الدفع غير متاح لهذا الفرع أو لطريقة الدفع المحددة. حدّث الحسابات واختر حسابًا مسموحًا به.");
        }

        private static SqlCommand Choices(SqlConnection connection, SqlTransaction transaction, long entryId, bool cash)
        {
            bool branched = BranchDatabase.IsInstalled;
            long branch = clsSettings.BranchID;
            if (branched && entryId > 0)
            {
                using var invoice = BranchDatabase.ReadCommand(
                    "SELECT BranchID FROM dbo.tblStation_ReturnEntries WHERE entryID=@entry", connection, transaction);
                invoice.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
                branch = Convert.ToInt64(invoice.ExecuteScalar(), CultureInfo.InvariantCulture);
            }
            if (branched && branch <= 0) throw new InvalidOperationException("تعذر تحديد فرع فاتورة المرتجع.");

            // Account scope is explicit so shared accounts from other branches remain eligible.
            // Match the configured prefix, including funds under intermediate subgroups.
            string sql = @"SELECT a.ID,a.AccountName,a.AccountNumber,a.FatherNumber,a.AccountType
FROM dbo.tblAccounts a WHERE a.ID>0 AND LTRIM(RTRIM(a.AccountType))=N'فرعي'
AND NULLIF(LTRIM(RTRIM(a.AccountNumber)),'') IS NOT NULL AND a.AccountNumber<>'0' AND " +
                (branched ? BranchAccountAccess.Accessible + " AND " : "") + BranchAccountAccess.GroupRestrictions(branched);
            if (cash) sql += @"
AND EXISTS (SELECT 1 FROM dbo.tblBasicSystemSettings s
    CROSS APPLY (SELECT NULLIF(LTRIM(RTRIM(s.CashParentAccountNumber)),N'')) p(parentNumber)
    WHERE s.ID=1 AND LEFT(LTRIM(a.AccountNumber),LEN(p.parentNumber))=p.parentNumber
        AND LTRIM(RTRIM(a.AccountNumber))<>p.parentNumber)";
            var command = new SqlCommand(sql, connection, transaction);
            BranchAccountAccess.BindAccess(command, branch, AccountVisibility.Credit);
            return command;
        }
    }
}
