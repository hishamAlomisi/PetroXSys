using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using dataAcess;

namespace Station_System.PL
{
    internal sealed class TankBalanceResult
    {
        internal TankBalanceResult(int movementCount, IReadOnlyList<string> unlinkedMaterials)
        {
            MovementCount = movementCount;
            UnlinkedMaterials = unlinkedMaterials;
        }

        internal int MovementCount { get; }
        internal IReadOnlyList<string> UnlinkedMaterials { get; }
    }

    internal static class TankBalanceRepository
    {
        internal const string MovementMethod = "موازنة الخزانات";

        private const int QueryTimeout = 45;
        private const decimal MovementUnit = 0.000000001m;

        private static readonly string SnapshotSql = @"
WITH Stock AS
(
    SELECT q.materialID,SUM(q.quantity) AS quantity
    FROM (" + StockReportQuantities.Sources("AND en.theDate<@endDate", "AND inS.theDate<@endDate") + @") q
    GROUP BY q.materialID
),
TankTotals AS
(
    SELECT tankID,
        SUM(CASE WHEN direction=1 THEN quantityLiters ELSE -quantityLiters END) AS dayBalance,
        SUM(CASE WHEN movementDate<=@postedAt THEN
            CASE WHEN direction=1 THEN quantityLiters ELSE -quantityLiters END ELSE 0 END) AS postingBalance
    FROM dbo.tblStation_TankMovements WITH (UPDLOCK,HOLDLOCK)
    WHERE movementDate<@endDate
    GROUP BY tankID
)
SELECT t.id,t.tankName,t.materialID,m.materialName,t.capacityLiters,
    CAST(ISNULL(b.dayBalance,0) AS decimal(28,9)),
    CAST(ISNULL(b.postingBalance,0) AS decimal(28,9)),
    CAST(ISNULL(s.quantity,0) AS decimal(28,9))
FROM dbo.tblStation_Tanks t WITH (UPDLOCK,HOLDLOCK)
JOIN dbo.tblMaterials m ON m.id=t.materialID
LEFT JOIN TankTotals b ON b.tankID=t.id
LEFT JOIN Stock s ON s.materialID=t.materialID
ORDER BY t.id;";

        private const string ActiveHistorySql = @"
SELECT DISTINCT h.tankID
FROM (
    SELECT x.tankID,x.isSelected,ROW_NUMBER() OVER (
        PARTITION BY x.pumpID,x.materialID ORDER BY x.EffectiveAt DESC,x.id DESC) AS position
    FROM dbo.tblStation_TankPumpLinkHistory x
    JOIN dbo.tblPumps p ON p.id=x.pumpID AND p.materialID=x.materialID
    WHERE x.isDeleted=0 AND x.EffectiveAt<=@postedAt
) h
WHERE h.position=1 AND h.isSelected=1 AND h.tankID IS NOT NULL;";

        private const string ActiveStartSql = @"
SELECT DISTINCT s.tankID
FROM dbo.tblStation_TankPumpStart s
JOIN dbo.tblPumps p ON p.id=s.pumpID AND p.materialID=s.materialID
WHERE s.isSelected=1 AND s.UpdatedAt<=@postedAt;";

        private sealed class TankSnapshot
        {
            internal long Id;
            internal string Name;
            internal long MaterialId;
            internal string MaterialName;
            internal decimal Capacity;
            internal decimal DayBalance;
            internal decimal PostingBalance;
            internal decimal Stock;
        }

        internal static TankBalanceResult Balance(TankCapacityCheck approval = null) =>
            InTankTransaction((connection, transaction) =>
            {
                DateTime now = DateTime.Now;
                var postedAt = new DateTime(now.Ticks - now.Ticks % TimeSpan.TicksPerMillisecond);
                var tanks = ReadSnapshot(connection, transaction, postedAt);
                var active = ReadActiveTanks(connection, transaction, postedAt);
                var adjustments = new List<(TankSnapshot Tank, decimal Quantity)>();
                var unlinked = new List<string>();

                foreach (var material in tanks.GroupBy(tank => tank.MaterialId))
                {
                    TankSnapshot first = material.First();
                    decimal difference = first.Stock - material.Sum(tank => tank.DayBalance);
                    if (difference == 0m) continue;

                    TankSnapshot[] targets = material.Count() == 1 ? new[] { first } :
                        material.Where(tank => active.Contains(tank.Id)).ToArray();
                    if (targets.Length == 0)
                    {
                        unlinked.Add(first.MaterialName);
                        continue;
                    }

                    decimal share = difference / targets.Length;
                    share -= share % MovementUnit;
                    // Assign any indivisible decimal units in tank ID order so the movements sum to the exact difference.
                    decimal remainder = difference - share * targets.Length;
                    decimal extra = Math.Sign(remainder) * MovementUnit;
                    foreach (TankSnapshot tank in targets)
                    {
                        decimal quantity = share;
                        if (remainder != 0m)
                        {
                            quantity += extra;
                            remainder -= extra;
                        }
                        if (quantity != 0m) adjustments.Add((tank, quantity));
                    }
                }

                var capacity = new TankCapacityCheck();
                foreach (var adjustment in adjustments)
                {
                    TankSnapshot tank = adjustment.Tank;
                    decimal quantity = adjustment.Quantity;
                    (decimal lowest, decimal highest) = ReadAffectedBalances(connection, transaction, tank, postedAt);
                    if (quantity < 0m && lowest + quantity < 0m)
                        throw new InvalidOperationException("الكمية المتوفرة في الخزان «" + tank.Name +
                            "» لا تكفي لخصم فرق الموازنة مع الحركات المسجلة.");
                    if (quantity > 0m)
                        capacity.RecordBalance(tank.Id, tank.Name, tank.Capacity, highest, quantity);
                }
                capacity.RequireApproval(approval);

                Guid operationId = Guid.NewGuid();
                foreach (var adjustment in adjustments)
                    TankRepository.InsertMovement(connection, transaction, adjustment.Tank.Id,
                        adjustment.Tank.MaterialId, Math.Sign(adjustment.Quantity), Math.Abs(adjustment.Quantity),
                        postedAt, MovementMethod, null, operationId, null);
                return new TankBalanceResult(adjustments.Count, unlinked.AsReadOnly());
            });

        internal static int Cancel(Guid operationId)
        {
            if (operationId == Guid.Empty) throw new ArgumentException("لم يتم تحديد عملية الموازنة.");
            return InTankTransaction((connection, transaction) =>
            {
                // A balance batch can include many tanks. Use its first movement as the numeric history key.
                using var command = BranchDatabase.ReadCommand(@"
SELECT MIN(id) FROM dbo.tblStation_TankMovements WITH (UPDLOCK,HOLDLOCK)
WHERE operationID=@operationId AND movementMethod=@method;", connection, transaction);
                command.CommandTimeout = QueryTimeout;
                command.Parameters.Add("@operationId", SqlDbType.UniqueIdentifier).Value = operationId;
                command.Parameters.Add("@method", SqlDbType.NVarChar, 100).Value = MovementMethod;
                object firstId = command.ExecuteScalar();
                if (firstId == DBNull.Value) return 0;
                var history = OperationHistory.Capture(transaction, MovementMethod, (long)firstId, @"
SELECT m.id AS [رقم الحركة], m.movementDate AS [التاريخ], t.tankName AS [الخزان],
       a.materialName AS [المادة], m.direction * m.quantityLiters AS [فرق الموازنة باللتر]
FROM dbo.tblStation_TankMovements b
JOIN dbo.tblStation_TankMovements m WITH (UPDLOCK,HOLDLOCK)
    ON m.operationID=b.operationID AND m.movementMethod=b.movementMethod
JOIN dbo.tblStation_Tanks t ON t.id=m.tankID
JOIN dbo.tblMaterials a ON a.id=m.materialID
WHERE b.id=@id" + (BranchDatabase.IsInstalled ? " AND b.BranchID=dbo.PetroXCurrentBranchID() AND m.BranchID=b.BranchID" : "") +
                    " ORDER BY m.id;");
                command.CommandText = BranchDatabase.ScopeWrite(@"
DELETE FROM dbo.tblStation_TankMovements
WHERE operationID=@operationId AND movementMethod=@method;
SELECT @@ROWCOUNT;");
                int removed = (int)command.ExecuteScalar();
                if (removed > 0) history.Complete();
                return removed;
            });
        }

        private static T InTankTransaction<T>(Func<SqlConnection, SqlTransaction, T> operation)
        {
            if (BranchDatabase.IsInstalled && clsSettings.IsAdministrationBranch)
                throw new InvalidOperationException("هذه العملية غير متاحة من فرع الإدارة.");

            using var scope = BranchDataScope.UseReferenceData();
            using var connection = TankRepository.OpenConnection();
            TankRepository.EnsureSchema(connection);
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            using (var command = new SqlCommand(@"
DECLARE @lock int;
EXEC @lock=sys.sp_getapplock @Resource=N'Station_System.TankDailySales.events',
    @LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=30000;
IF @lock<0 RAISERROR(N'تجري عملية أخرى على الخزانات. أعد المحاولة بعد قليل.',16,1);",
                connection, transaction))
            {
                command.CommandTimeout = QueryTimeout;
                command.ExecuteNonQuery();
            }
            T result = operation(connection, transaction);
            transaction.Commit();
            return result;
        }

        private static List<TankSnapshot> ReadSnapshot(SqlConnection connection, SqlTransaction transaction, DateTime postedAt)
        {
            using var command = BranchDatabase.ReadCommand(SnapshotSql, connection, transaction);
            command.CommandTimeout = QueryTimeout;
            command.Parameters.Add("@endDate", SqlDbType.DateTime).Value = postedAt.Date.AddDays(1);
            AddPostingDate(command, postedAt);
            using var reader = command.ExecuteReader();
            var tanks = new List<TankSnapshot>();
            while (reader.Read())
                tanks.Add(new TankSnapshot
                {
                    Id = reader.GetInt64(0),
                    Name = reader.GetString(1),
                    MaterialId = reader.GetInt64(2),
                    MaterialName = reader.GetString(3),
                    Capacity = reader.GetDecimal(4),
                    DayBalance = reader.GetDecimal(5),
                    PostingBalance = reader.GetDecimal(6),
                    Stock = reader.GetDecimal(7)
                });
            return tanks;
        }

        private static HashSet<long> ReadActiveTanks(SqlConnection connection, SqlTransaction transaction, DateTime postedAt)
        {
            using var schema = new SqlCommand(@"
SELECT CASE WHEN OBJECT_ID(N'dbo.tblStation_TankPumpLinkHistory',N'U') IS NOT NULL THEN 2
    WHEN OBJECT_ID(N'dbo.tblStation_TankPumpStart',N'U') IS NOT NULL THEN 1 ELSE 0 END;", connection, transaction);
            schema.CommandTimeout = QueryTimeout;
            int version = (int)schema.ExecuteScalar();
            var tanks = new HashSet<long>();
            if (version == 0) return tanks;

            using var command = BranchDatabase.ReadCommand(version == 2 ? ActiveHistorySql : ActiveStartSql,
                connection, transaction);
            command.CommandTimeout = QueryTimeout;
            AddPostingDate(command, postedAt);
            using var reader = command.ExecuteReader();
            while (reader.Read()) tanks.Add(reader.GetInt64(0));
            return tanks;
        }

        private static (decimal Lowest, decimal Highest) ReadAffectedBalances(SqlConnection connection,
            SqlTransaction transaction, TankSnapshot tank, DateTime postedAt)
        {
            using var command = BranchDatabase.ReadCommand(@"
SELECT CASE WHEN direction=1 THEN quantityLiters ELSE -quantityLiters END
FROM dbo.tblStation_TankMovements WITH (UPDLOCK,HOLDLOCK)
WHERE tankID=@tankId AND movementDate>@postedAt
ORDER BY movementDate,id;", connection, transaction);
            command.CommandTimeout = QueryTimeout;
            command.Parameters.Add("@tankId", SqlDbType.BigInt).Value = tank.Id;
            AddPostingDate(command, postedAt);
            decimal balance = tank.PostingBalance, lowest = balance, highest = balance;
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                balance += reader.GetDecimal(0);
                lowest = Math.Min(lowest, balance);
                highest = Math.Max(highest, balance);
            }
            return (lowest, highest);
        }

        private static void AddPostingDate(SqlCommand command, DateTime postedAt)
        {
            var parameter = command.Parameters.Add("@postedAt", SqlDbType.DateTime2);
            parameter.Scale = 3;
            parameter.Value = postedAt;
        }
    }
}
