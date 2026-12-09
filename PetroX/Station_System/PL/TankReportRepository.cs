using System;
using System.Data;
using System.Data.SqlClient;

namespace Station_System.PL
{
	internal static class TankReportRepository
	{
		public static DataTable Load(long materialId, long tankId, DateTime? fromInclusive, DateTime endExclusive, int reportKind)
		{
			if (materialId < 0 || tankId < 0)
			{
				throw new ArgumentException("اختر المادة والخزان من القائمة.");
			}
			if (reportKind < 0 || reportKind > 2)
			{
				throw new ArgumentException("نوع التقرير غير صالح.");
			}
			if (fromInclusive.HasValue && fromInclusive.Value >= endExclusive)
			{
				throw new ArgumentException("تاريخ بداية الفترة يجب ألا يتجاوز تاريخ نهايتها.");
			}
			TankRepository.EnsureSchema();
			using (SqlConnection sqlConnection = TankRepository.OpenConnection())
			{
				using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
				{
					sqlCommand.CommandTimeout = 30;
					sqlCommand.CommandText = ((reportKind == 2) ? "\nSELECT t.tankName AS [اسم الخزان],m.materialName AS [اسم المادة],\n       CASE WHEN v.direction=1 THEN N'وارد' ELSE N'منصرف' END AS [نوع الحركة],\n       v.quantityLiters AS [الكمية],v.movementDate AS [التاريخ],v.movementMethod AS [طريقة الحركة]\nFROM dbo.tblStation_TankMovements v\nINNER JOIN dbo.tblStation_Tanks t ON t.id=v.tankID\nINNER JOIN dbo.tblMaterials m ON m.id=v.materialID\nWHERE (@materialId=0 OR v.materialID=@materialId) AND (@tankId=0 OR v.tankID=@tankId)\n  AND (@fromDate IS NULL OR v.movementDate>=@fromDate) AND v.movementDate<@endDate\nORDER BY v.movementDate,v.id;" : ("\nSELECT t.tankName AS [اسم الخزان],m.materialName AS [اسم المادة]," + ((reportKind == 1) ? "\n       ISNULL(q.incoming,0) AS [إجمالي وارد],ISNULL(q.outgoing,0) AS [إجمالي منصرف]," : "") + "\n       ISNULL(q.balance,0) AS [الكمية المتبقية]\nFROM dbo.tblStation_Tanks t\nINNER JOIN dbo.tblMaterials m ON m.id=t.materialID\nLEFT JOIN (\n    SELECT tankID,materialID,\n           SUM(CASE WHEN direction=1 AND (@fromDate IS NULL OR movementDate>=@fromDate) THEN quantityLiters ELSE 0 END) AS incoming,\n           SUM(CASE WHEN direction=-1 AND (@fromDate IS NULL OR movementDate>=@fromDate) THEN quantityLiters ELSE 0 END) AS outgoing,\n           SUM(CASE WHEN direction=1 THEN quantityLiters ELSE -quantityLiters END) AS balance\n    FROM dbo.tblStation_TankMovements WHERE movementDate<@endDate\n      AND (@materialId=0 OR materialID=@materialId) AND (@tankId=0 OR tankID=@tankId)\n    GROUP BY tankID,materialID\n) q ON q.tankID=t.id AND q.materialID=t.materialID\nWHERE (@materialId=0 OR t.materialID=@materialId) AND (@tankId=0 OR t.id=@tankId)\nORDER BY t.tankName,t.id;"));
					sqlCommand.CommandText = dataAcess.BranchDatabase.ScopeRead(sqlCommand.CommandText, filterReferenceSources: false);
					sqlCommand.Parameters.Add("@materialId", SqlDbType.BigInt).Value = materialId;
					sqlCommand.Parameters.Add("@tankId", SqlDbType.BigInt).Value = tankId;
					sqlCommand.Parameters.Add("@fromDate", SqlDbType.DateTime2).Value = (fromInclusive.HasValue ? ((object)fromInclusive.Value) : DBNull.Value);
					sqlCommand.Parameters.Add("@endDate", SqlDbType.DateTime2).Value = endExclusive;
					DataTable dataTable = new DataTable();
					using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
					{
						sqlDataAdapter.Fill(dataTable);
					}
					return dataTable;
				}
			}
		}
	}
}
