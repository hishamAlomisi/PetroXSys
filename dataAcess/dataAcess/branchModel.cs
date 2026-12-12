using System;
using System.Data;

namespace dataAcess
{
	internal class branchModel
	{
		public static string tableName { get; set; } = "tblBranches";

		public string id { get; set; }

		public string BranchName { get; set; }

		public string Notes { get; set; }

		public string UserID { get; set; } = clsSettings.userID;

		public string EnterTime { get; set; } = BusinessDate.SqlTimestamp(DateTime.Now);

		public static DataTable getData()
		{
			return Requests.getData("select " + tableName + ".id as [الرقم],BranchName as [اسم الفرع]," + tableName + ".Notes as [التفاصيل],UserName as [المستخدم] from tblUsers," + tableName + " where " + tableName + ".UserID=tblUsers.id");
		}
	}
}
