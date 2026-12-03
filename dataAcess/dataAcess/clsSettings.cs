namespace dataAcess
{
	public class clsSettings
	{
		public static string userID = "0";

		public static string userName = "";

		public static string FoundName = "";

		public static string userGroupName = "";

		public static string per_groupName = "";

		public static string buyCurrencyDefferentAccountID = "90";

		public static string sellCurrencyDefferentAccountID = "91";

		public static string currencyExchangeAccountID = "107";

		public static string fundsAccounts = "1211";

		public static string salaryAccountID = "51";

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
