using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace dataAcess
{
    public static class DailySalesPostingAccounts
    {
        public static (DataTable Receipts, DataTable Other) ReadForInvoice(long entryId)
        {
            using var connection = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            using var transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
            var accounts = ReadForInvoice(entryId, connection, transaction);
            transaction.Commit();
            return accounts;
        }

        public static (DataTable Receipts, DataTable Other) ReadForInvoice(long entryId, SqlConnection connection, SqlTransaction transaction)
        {
            bool branched = BranchDatabase.IsInstalled;
            long branchId = clsSettings.BranchID;
            if (branched && entryId != 0)
            {
                using var branch = BranchDatabase.ReadCommand("SELECT BranchID FROM dbo.tblStation_Entries WHERE entryID=@entry", connection, transaction);
                branch.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
                branchId = Convert.ToInt64(branch.ExecuteScalar(), CultureInfo.InvariantCulture);
            }
            if (branched && branchId <= 0) throw new InvalidOperationException("تعذر تحديد فرع الفاتورة.");
            // The invoice lookup uses the screen's operation scope. Account groups and
            // user exceptions use the same reference-data scope as the other pickers.
            using var referenceScope = BranchDataScope.UseReferenceData();
            string accountBranch = branched ? " WHERE a.BranchID IN (1,@branch)" : "";
            using var parentColumn = new SqlCommand("SELECT COL_LENGTH(N'dbo.tblAccounts',N'FatherID')", connection, transaction);
            string fatherId = parentColumn.ExecuteScalar() == DBNull.Value ? "NULL" : "a.FatherID";
            // An old chart may only identify a parent by number. Prefer a parent in the
            // child's branch, then the administration branch when that number is inherited.
            string sql = @";WITH InvoiceAccounts AS (
 SELECT a.ID,a.AccountNumber,a.AccountName,a.FatherNumber,a.AccountType," + fatherId + " AS FatherID," +
                (branched ? "a.BranchID" : "1") + " AS BranchID FROM dbo.tblAccounts a" + accountBranch + @"
)
SELECT a.ID,a.AccountNumber,a.AccountName,a.FatherNumber,a.AccountType," +
                (branched ? "a.BranchID" : "CAST(NULL AS bigint)") + @" AS BranchID,CAST(1 AS bit) AS IsLeaf
FROM InvoiceAccounts a
WHERE a.AccountType=N'فرعي' AND a.ID>0 AND NULLIF(LTRIM(RTRIM(a.AccountNumber)),'') IS NOT NULL
 AND a.AccountNumber<>'0'
 AND NOT EXISTS (
    SELECT 1 FROM InvoiceAccounts child WHERE child.FatherNumber=a.AccountNumber
    AND (child.FatherID=a.ID OR
         (NOT EXISTS (SELECT 1 FROM InvoiceAccounts namedParent WHERE namedParent.ID=child.FatherID AND namedParent.AccountNumber=child.FatherNumber)
          AND (child.BranchID=a.BranchID OR (a.BranchID=1 AND NOT EXISTS
              (SELECT 1 FROM InvoiceAccounts localParent WHERE localParent.BranchID=child.BranchID AND localParent.AccountNumber=child.FatherNumber))))))
 AND " + SuspendedAccounts.Exclusion("a.ID") + ";" + AccountVisibility.GroupsForUserQuery("@user") + ";";
            using var command = BranchDatabase.ReadCommand(sql, connection, transaction);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branchId;
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = Convert.ToInt64(clsSettings.userID, CultureInfo.InvariantCulture);
            using var reader = command.ExecuteReader();
            var accounts = new DataTable();
            using var groups = new DataTable();
            accounts.Load(reader);
            groups.Load(reader);
            DataTable Allowed(string permission) => AccountVisibility.FilterRows(accounts, "ID", AccountVisibility.ResolveHiddenIds(groups, permission));
            return (Allowed(AccountVisibility.Credit), Allowed(AccountVisibility.Debit));
        }
    }
}
