using System;
using System.Data;

namespace dataAcess
{
	internal class userModel
	{
		public static string tableName { get; set; } = "tblUsers";

		public string id { get; set; }

		public string UserName { get; set; }

		public string UserGroupID { get; set; }

		public string UserState { get; set; }

		public string Notes { get; set; }

		public string UserPassword { get; set; } = "0";

		public string BranchID { get; set; }

		public string UserID { get; set; } = clsSettings.userID;

		public string EnterTime { get; set; } = BusinessDate.SqlTimestamp(DateTime.Now);

		public static DataTable getData()
		{
			return Requests.getData("select * from viewUsers");
		}
	}
}
