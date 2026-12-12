using System;
using System.Data;

namespace dataAcess
{
	internal class accountModel
	{
		public static string tableName { get; set; } = "tblAccounts";

		public string id { get; set; }

		public string fatherNumber { get; set; }

		public string accountName { get; set; }

		public string accountNumber { get; set; }

		public string tradingName { get; set; }

		public string accountType { get; set; }

		public string AccountReference { get; set; }

		public string phone { get; set; }

		public string note { get; set; }

		public string userID { get; set; } = clsSettings.userID;

		public string enterTime { get; set; } = BusinessDate.SqlTimestamp(DateTime.Now);

		public string isSystem { get; set; } = "0";

		internal const string DirectoryQuery = "select a.id as [رقم],father.accountName as [الحساب الاب],a.accountName as [اسم الحساب],a.accountNumber as [رقم الحساب],a.tradingName as [الاسم التجاري],a.phone as [التلفون],a.accountType as [نوع الحساب],a.AccountReference as[الحساب الختامي],a.note as [ملاحظات],CAST(NULL AS nvarchar(1500)) AS [الفرع],case when a.isSystem=1 then 'system' else 'user' end as [النوع],userName as[المستخدم],a.enterTime as [وقت الادخال],(select count(b.id) from tblAccounts as b where b.fatherNumber=a.accountNumber) as hasAccouts from tblAccounts as a,tblAccounts as father ,tblUsers where a.fatherNumber=father.accountNumber and a.userID=tblUsers.id";

		public static DataTable getData(string search = "")
		{
			return Requests.getData(DirectoryQuery + " " + search);
		}
	}
}
