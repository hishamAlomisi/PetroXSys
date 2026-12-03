namespace dataAcess
{
	internal class stringClass
	{
		public static string getAccountsQuery(string branchID = "0")
		{
			const string query = "select a.id,a.accountName,a.accountNumber,a.accounttype,father.accountNumber as fatherNumber,father.id as fatherID from tblAccounts as a,tblaccounts as father where a.fathernumber=father.accountNumber ";
			long parsedBranchID;
			if (!long.TryParse(branchID, out parsedBranchID) || parsedBranchID == 0) return query;
			return "DECLARE @BranchColumn sysname; SELECT TOP (1) @BranchColumn = name FROM sys.columns WHERE object_id = OBJECT_ID(N'tblAccounts') AND name COLLATE Latin1_General_CI_AS = N'branchID'; " +
				"DECLARE @AccountsQuery nvarchar(max) = N'" + query.Replace("'", "''") + "'; " +
				"IF @BranchColumn IS NOT NULL SET @AccountsQuery = @AccountsQuery + N' and (a.' + QUOTENAME(@BranchColumn) + N' = @BranchID OR a.accounttype=''رئيسي'')'; " +
				"EXEC sys.sp_executesql @AccountsQuery, N'@BranchID bigint', @BranchID = " + parsedBranchID + ";";
		}

		public static string getAccountsQuery2(string branchID = "0", bool filterAccount = false)
		{
			string text = filterAccount ? classes.initialClass.getGroupAccount("a.", ShowAccounts: true) : " ";
			return "select a.id,a.accountName,a.accountNumber,a.accounttype,father.accountNumber as fatherNumber,father.id as fatherID from tblAccounts as a,tblaccounts as father where a.fathernumber=father.accountNumber " + text + " " + ((branchID != "0") ? ("and(a.branchID=" + branchID + " or a.accounttype='رئيسي')") : "");
		}
	}
}
