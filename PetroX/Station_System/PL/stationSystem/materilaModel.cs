using System;
using System.Data;
using dataAcess;

namespace Station_System.PL.stationSystem
{
	public class materilaModel
	{
		public static string tableName { get; set; } = "tblMaterials";

		public string id { get; set; }

		public string materialName { get; set; }

		public string materialPrice { get; set; } = "0";

		public string note { get; set; }

		public string storageID { get; set; }

		public string userID { get; set; } = clsSettings.userID.ToString();

		public string EnterTime { get; set; } = BusinessDate.SqlTimestamp(DateTime.Now);

		public static DataTable getData()
		{
			new DataTable();
			return Requests.getData("select tblMaterials.id as [الرقم],materialName as [اسم المادة],materialPrice as [سعر المادة],accountName as [حساب المخزون],tblMaterials.note as [ملاحظات],tblusers.userName as [المستخدم],tblMaterials.EnterTime as [وقت الادخال] from tblMaterials,tblusers,tblAccounts where tblMaterials.storageID=tblAccounts.id and tblMaterials.userID=tblUsers.id");
		}
	}
}
