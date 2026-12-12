using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Station_System.PL
{
	internal static class TankReportRepository
	{
		internal const string ExcessColumn = "الزيادة عن سعة الخزان";

		private const string DetailsSql = @"
SELECT t.tankName AS [اسم الخزان],m.materialName AS [اسم المادة],
       CASE WHEN v.movementMethod=@balanceMethod THEN @balanceMethod
            WHEN v.direction=1 THEN N'وارد' ELSE N'منصرف' END AS [نوع الحركة],
       CASE WHEN v.movementMethod=@balanceMethod AND v.direction=-1 THEN -v.quantityLiters
            ELSE v.quantityLiters END AS [الكمية],
       v.movementDate AS [التاريخ],v.movementMethod AS [طريقة الحركة],
       t.id AS tankID,t.capacityLiters,v.direction,ISNULL(o.balance,0) AS openingBalance,
       CASE WHEN v.movementMethod=@balanceMethod THEN v.operationID END AS balanceOperationID
FROM dbo.tblStation_TankMovements v
INNER JOIN dbo.tblStation_Tanks t ON t.id=v.tankID
INNER JOIN dbo.tblMaterials m ON m.id=v.materialID
LEFT JOIN (
    SELECT tankID,SUM(CASE WHEN direction=1 THEN quantityLiters ELSE -quantityLiters END) AS balance
    FROM dbo.tblStation_TankMovements WHERE movementDate<@fromDate
      AND (@materialId=0 OR materialID=@materialId) AND (@tankId=0 OR tankID=@tankId)
    GROUP BY tankID
) o ON o.tankID=v.tankID
WHERE (@materialId=0 OR v.materialID=@materialId) AND (@tankId=0 OR v.tankID=@tankId)
  AND (@fromDate IS NULL OR v.movementDate>=@fromDate) AND v.movementDate<@endDate
ORDER BY v.movementDate,v.id;";

		private static string SummarySql(bool showTotals) => @"
SELECT t.tankName AS [اسم الخزان],m.materialName AS [اسم المادة]," + (showTotals ? @"
       ISNULL(q.incoming,0) AS [إجمالي وارد],ISNULL(q.outgoing,0) AS [إجمالي منصرف]," : "") + @"
       ISNULL(q.balance,0) AS [الكمية المتبقية],
       CASE WHEN q.balance>t.capacityLiters THEN CAST(q.balance AS decimal(28,9))-t.capacityLiters
            ELSE 0 END AS [" + ExcessColumn + @"]
FROM dbo.tblStation_Tanks t
INNER JOIN dbo.tblMaterials m ON m.id=t.materialID
LEFT JOIN (
    SELECT tankID,materialID,
           SUM(CASE WHEN direction=1 AND (@fromDate IS NULL OR movementDate>=@fromDate) THEN quantityLiters ELSE 0 END) AS incoming,
           SUM(CASE WHEN direction=-1 AND (@fromDate IS NULL OR movementDate>=@fromDate) THEN quantityLiters ELSE 0 END) AS outgoing,
           SUM(CASE WHEN direction=1 THEN quantityLiters ELSE -quantityLiters END) AS balance
    FROM dbo.tblStation_TankMovements WHERE movementDate<@endDate
      AND (@materialId=0 OR materialID=@materialId) AND (@tankId=0 OR tankID=@tankId)
    GROUP BY tankID,materialID
) q ON q.tankID=t.id AND q.materialID=t.materialID
WHERE (@materialId=0 OR t.materialID=@materialId) AND (@tankId=0 OR t.id=@tankId)
ORDER BY t.tankName,t.id;";

		// SQL Server 2008 has no ordered window SUM. Carry each tank's opening
		// balance through the selected movements in their posting order.
		private static void PrepareMovementDetails(DataTable table, Dictionary<DataRow, Guid> balanceOperations)
		{
			var balances = new Dictionary<long, decimal>();
			var excess = table.Columns.Add(ExcessColumn, typeof(decimal));
			foreach (DataRow row in table.Rows)
			{
				long id = (long)row["tankID"];
				if (!balances.TryGetValue(id, out decimal balance)) balance = (decimal)row["openingBalance"];
				balance += (short)row["direction"] * Math.Abs((decimal)row["الكمية"]);
				row[excess] = Math.Max(0m, balance - (decimal)row["capacityLiters"]);
				balances[id] = balance;
				if (row["balanceOperationID"] is Guid operationId && operationId != Guid.Empty)
					balanceOperations.Add(row, operationId);
			}
			foreach (string name in new[] { "tankID", "capacityLiters", "direction", "openingBalance", "balanceOperationID" })
				table.Columns.Remove(name);
		}

		internal static (DataTable Report, Dictionary<DataRow, Guid> BalanceOperations) Load(long materialId, long tankId,
			DateTime? fromInclusive, DateTime endExclusive, int reportKind)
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
					sqlCommand.CommandText = reportKind == 2 ? DetailsSql : SummarySql(reportKind == 1);
					sqlCommand.CommandText = dataAcess.BranchDatabase.ScopeRead(sqlCommand.CommandText, filterReferenceSources: false);
					sqlCommand.Parameters.Add("@materialId", SqlDbType.BigInt).Value = materialId;
					sqlCommand.Parameters.Add("@tankId", SqlDbType.BigInt).Value = tankId;
					sqlCommand.Parameters.Add("@fromDate", SqlDbType.DateTime2).Value = (fromInclusive.HasValue ? ((object)fromInclusive.Value) : DBNull.Value);
					sqlCommand.Parameters.Add("@endDate", SqlDbType.DateTime2).Value = endExclusive;
					if (reportKind == 2) sqlCommand.Parameters.Add("@balanceMethod", SqlDbType.NVarChar, 100).Value = TankBalanceRepository.MovementMethod;
					DataTable dataTable = new DataTable();
					using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
					{
						sqlDataAdapter.Fill(dataTable);
					}
					var balanceOperations = new Dictionary<DataRow, Guid>();
					if (reportKind == 2) PrepareMovementDetails(dataTable, balanceOperations);
					return (dataTable, balanceOperations);
				}
			}
		}
	}
}
