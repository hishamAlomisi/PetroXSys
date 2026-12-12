using System;
using System.Data;
using dataAcess;

namespace Station_System.PL.stationSystem
{
	public class pumpsModel
	{
		public static string tableName { get; set; } = "tblPumps";

		public string id { get; set; }

		public string pumpName { get; set; }

		public string materialID { get; set; }

		public string currentRead { get; set; } = "0";

		public string portsCount { get; set; } = "1";

		public string note { get; set; }

		public string userID { get; set; } = clsSettings.userID.ToString();

		public string EnterTime { get; set; } = BusinessDate.SqlTimestamp(DateTime.Now);

		public static DataTable getData()
		{
			new DataTable();
			return Requests.getData("select tblPumps.id as [الرقم],pumpName as [اسم المضخة],materialName [اسم المادة],currentRead as [قراءة العداد],portsCount as [عدد المنافذ],tblPumps.note as [ملاحظات],tblusers.userName as [المستخدم],tblPumps.EnterTime as [وقت الادخال] from tblPumps,tblMaterials,tblusers where tblPumps.userID=tblUsers.id and tblPumps.materialID=tblMaterials.id");
		}
	}
}
