namespace dataAcess
{
	public class clsSettings
	{
		public static string userID = "0";

		public static string userName = "";

		private sealed class LoginBranch
		{
			internal LoginBranch(long id, string name, long? accountId)
			{
				ID = id;
				Name = name;
				AccountID = accountId;
			}

			internal long ID { get; }
			internal string Name { get; }
			internal long? AccountID { get; }
		}

		private static volatile LoginBranch loginBranch;

		public const long AdministrationBranchID = 1L;

		public static long BranchID => loginBranch?.ID ?? 0;

		public static string BranchName => loginBranch?.Name ?? "";

		public static long? BranchAccountID => loginBranch?.AccountID;

		public static bool IsAdministrationBranch => BranchID == AdministrationBranchID;

		public static void RequireAdministrationBranch()
		{
			if (!IsAdministrationBranch)
				throw new System.InvalidOperationException("هذه الشاشة متاحة عند تسجيل الدخول من فرع الإدارة فقط.");
		}

		public static void SetLoginBranch(long branchID, string branchName, long? branchAccountID)
		{
			if (branchID <= 0) throw new System.ArgumentOutOfRangeException(nameof(branchID));
			if (string.IsNullOrWhiteSpace(branchName)) throw new System.ArgumentException("اسم الفرع مفقود.", nameof(branchName));
			loginBranch = new LoginBranch(branchID, branchName, branchAccountID);
			ReferenceData.InvalidateAll();
		}

		public static void ClearLoginBranch()
		{
			loginBranch = null;
			ReferenceData.InvalidateAll();
		}

		public static string FoundName = "";
		public static long? DefaultFundID;

		public static string userGroupName = "";

		public static string per_groupName = "";

		public static string buyCurrencyDefferentAccountID => ConfiguredAccounts.IdText("CurrencyPurchaseDifferenceAccountNumber");

		public static string sellCurrencyDefferentAccountID => ConfiguredAccounts.IdText("CurrencySaleDifferenceAccountNumber");

		public static string currencyExchangeAccountID => ConfiguredAccounts.IdText("CurrencyExchangeDifferenceAccountNumber");

		public static string fundsAccounts => ConfiguredAccounts.Number("CashParentAccountNumber");

		public static string salaryAccountID => ConfiguredAccounts.IdText("SalaryAccountNumber");

		public static string generalCurrencyID = "1";

		public static string generalExchangePrice = "1";

		public static string salariesName = "مرتبات وأجور";

		public static string emploiesFatherName = "جاري العمال والموظفين";

		public static string loginQuery()
		{
			return "select us.*,gu.groupID as gu_id,g.groupName as per_groupName  from tblUsers us,tbl_PermissionsGroup_users gu,tbl_PermissionsGroup as g\r\nwhere gu.userID=us.id and gu.groupID=g.id  and us.UserName='{0}' and us.UserPassword='{1}'";
		}
	}
}
