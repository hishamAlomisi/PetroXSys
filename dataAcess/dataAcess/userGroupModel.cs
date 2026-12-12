using System;
using System.Data;

namespace dataAcess
{
	internal class userGroupModel
	{
		public static string tableName { get; set; } = "tblUserGroup";

		public string id { get; set; }

		public string UserGroupName { get; set; }

		public string Notes { get; set; }

		public string UserID { get; set; } = clsSettings.userID;

		public string EnterTime { get; set; } = BusinessDate.SqlTimestamp(DateTime.Now);

		public static DataTable getData()
		{
			return Requests.getData("select " + tableName + ".id as [الرقم],UserGroupName as [اسم المجموعة]," + tableName + ".Notes as [التفاصيل],UserName as [المستخدم] from tblUsers," + tableName + " where " + tableName + ".UserID=tblUsers.id");
		}
	}
}
