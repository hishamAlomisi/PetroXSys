using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Station_System.PL
{
    internal static class TankAllocationBalances
    {
        internal static void Validate(SqlConnection connection, SqlTransaction transaction,
            IReadOnlyDictionary<long, long> previousMovements, IReadOnlyList<SalesReturnTankAllocation> plan,
            DateTime date, TankCapacityCheck approval = null)
        {
            var allocations = plan.ToDictionary(a => a.TankId);
            var capacity = new TankCapacityCheck();
            foreach (long id in previousMovements.Keys.Union(allocations.Keys).OrderBy(id => id))
            {
                allocations.TryGetValue(id, out var allocation);
                previousMovements.TryGetValue(id, out long removedId);
                using (var command = dataAcess.BranchDatabase.ReadCommand(@"
SELECT t.materialID,t.tankName,t.capacityLiters,m.id,m.movementDate,
       CASE WHEN m.direction=1 THEN m.quantityLiters ELSE -m.quantityLiters END
FROM dbo.tblStation_Tanks t WITH(UPDLOCK,HOLDLOCK)
LEFT JOIN dbo.tblStation_TankMovements m WITH(UPDLOCK,HOLDLOCK) ON m.tankID=t.id
WHERE t.id=@id ORDER BY m.movementDate,m.id;", connection, transaction))
                {
                    command.CommandTimeout = 45;
                    command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) throw new InvalidOperationException("أحد الخزانات لم يعد موجوداً؛ حدّث التوزيع.");
                        string name = reader.GetString(1);
                        decimal limit = reader.GetDecimal(2);
                        if (allocation != null && reader.GetInt64(0) != allocation.MaterialId)
                            throw new InvalidOperationException("الخزان «" + name + "» لا يخزن المادة المحددة؛ حدّث التوزيع.");
                        var movements = new List<(DateTime Date, decimal Original, decimal Proposed)>();
                        do
                        {
                            if (reader.IsDBNull(3)) break;
                            decimal signed = reader.GetDecimal(5);
                            movements.Add((reader.GetDateTime(4), signed, reader.GetInt64(3) == removedId ? 0m : signed));
                        } while (reader.Read());
                        // A replacement movement gets a new identity after existing movements at the same time.
                        if (allocation != null) movements.Add((date, 0m, allocation.Quantity));
                        decimal original = 0m, proposed = 0m;
                        foreach (var moment in movements.GroupBy(m => m.Date).OrderBy(g => g.Key))
                        {
                            foreach (var movement in moment)
                            {
                                original += movement.Original;
                                proposed += movement.Proposed;
                                if (proposed > original) capacity.Record(id, name, proposed - limit);
                            }
                            if (proposed < 0m && proposed < original)
                                throw new InvalidOperationException("لا يمكن تعديل أو إلغاء توزيع الخزان «" + name +
                                    "»؛ استُهلكت كميات تعتمد على هذه الفاتورة.");
                        }
                        if (allocation != null) capacity.Record(id, name, proposed - limit);
                    }
                }
            }
            capacity.RequireApproval(approval);
        }
    }
}
