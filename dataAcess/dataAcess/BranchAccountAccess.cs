using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace dataAcess
{
    // The picker and the posting check must use the same branch and group rules for account a.
    internal static class BranchAccountAccess
    {
        private const string Membership = "CHARINDEX(','+CONVERT(varchar(25),a.ID)+',',','+REPLACE(COALESCE(CONVERT(varchar(max),g.AccountsList),''),' ','')+',')>0";
        internal const string Accessible = @"(a.BranchID IN (1,@target) OR EXISTS(SELECT 1 FROM dbo.tblAccountsGroups g
WHERE LTRIM(RTRIM(g.AccountsGroupName))=N'حسابات مشتركة بين الفروع' AND " + Membership + "))";
        internal static string Allowed => GroupRestrictions(true);

        internal static string GroupRestrictions(bool branched) =>
            "NOT EXISTS(SELECT 1 FROM dbo.tblAccountsGroups g WHERE " + (branched ? "g.BranchID IN(1,@target) AND " : "") + Membership + @"
AND (g.ID=5 OR (NOT(g.ID=6 AND LTRIM(RTRIM(g.AccountsGroupName)) IN(N'حسابات مشتركة بين الفروع',N'مجموعة حسابات المركز الرئيسي'))
AND NOT EXISTS(SELECT 1 FROM dbo.tblProtectedAccountsExceptions x WHERE x.AccountsGroupID=g.ID AND x.AuthUserID=@user " + (branched ? "AND x.BranchID IN(1,@target)" : "") + @"
AND x.PerName IN(@permission,N'AllProcess')))))";

        internal static void BindAccess(SqlCommand command, long branch, string permission)
        {
            command.Parameters.Add("@target", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = Convert.ToInt64(clsSettings.userID, CultureInfo.InvariantCulture);
            command.Parameters.Add("@permission", SqlDbType.NVarChar, 50).Value = permission;
        }
    }
}
