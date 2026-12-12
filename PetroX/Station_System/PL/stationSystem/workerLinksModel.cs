using System;
using System.Data;
using dataAcess;

namespace Station_System.PL.stationSystem
{
	public class workerLinksModel
	{
		public static string tableName { get; set; } = "tblWorkersMaterials";

		public string id { get; set; }

		public string workerID { get; set; }

		public string pumpID { get; set; }

		public string note { get; set; }

		public string userID { get; set; } = clsSettings.userID.ToString();

		public string EnterTime { get; set; } = BusinessDate.SqlTimestamp(DateTime.Now);

		public static DataTable getData()
		{
			new DataTable();
			return Requests.getData("SELECT     dbo.tblWorkersMaterials.id as[رقم], dbo.tblWorkers.workerName as[اسم العامل], dbo.tblPumps.pumpName as[اسم المضخة],dbo.tblWorkersMaterials.note as[ملاحظة], dbo.tblUsers.UserName as[المستخدم] , dbo.tblWorkersMaterials.EnterTime as [وقت الادخال]\r\nFROM         dbo.tblWorkersMaterials INNER JOIN\r\n                      dbo.tblWorkers ON dbo.tblWorkersMaterials.workerID = dbo.tblWorkers.id INNER JOIN\r\n                      dbo.tblUsers ON dbo.tblWorkersMaterials.userID = dbo.tblUsers.ID INNER JOIN\r\n                      dbo.tblPumps ON dbo.tblWorkersMaterials.pumpID = dbo.tblPumps.id");
		}
	}
}
