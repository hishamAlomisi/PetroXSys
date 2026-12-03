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

		public string branchID { get; set; }

		public string note { get; set; }

		public string userID { get; set; } = clsSettings.userID;

		public string enterTime { get; set; } = DateTime.Now.ToString();

		public string isSystem { get; set; } = "0";

		public static DataTable getData(string search = "")
		{
			return Requests.getData("select a.id as [رقم],father.accountName as [الحساب الاب],a.accountName as [اسم الحساب],a.accountNumber as [رقم الحساب],a.tradingName as [الاسم التجاري],a.phone as [التلفون],a.accountType as [نوع الحساب],a.AccountReference as[الحساب الختامي],a.note as [ملاحظات],branchName as[الفرع],case when a.isSystem=1 then 'system' else 'user' end as [النوع],userName as[المستخدم],a.enterTime as [وقت الادخال],(select count(b.id) from tblAccounts as b where b.fatherNumber=a.accountNumber) as hasAccouts from tblAccounts as a,tblAccounts as father ,tblBranches,tblUsers where a.fatherNumber=father.accountNumber and a.branchID=tblBranches.id and a.userID=tblUsers.id " + search);
		}
	}
}
