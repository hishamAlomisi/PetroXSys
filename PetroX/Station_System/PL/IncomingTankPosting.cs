using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace Station_System.PL
{
    // The modal edits only a plan. Invoice and stock are committed here together.
    public static class IncomingTankPosting
    {
        private const int Timeout = 45;
        public const string SpecialPurchaseDocument = "فاتورة مشتريات مشتقات";
        public const string SupplyDocument = "فاتورة توريد مشتقات";
        public const string PurchaseDocument = "فاتورة مشتريات";
        public const string SettlementDocument = "تسوية المخزون";
        public const string OpeningDocument = "رصيد افتتاحي مشتقات نفطية";


        internal const string CreateSchemaSql = @"
SET XACT_ABORT ON;
DECLARE @schemaLock int;
EXEC @schemaLock=sys.sp_getapplock @Resource=N'Station_System.IncomingTank.schema',
    @LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=15000;
IF @schemaLock < 0 BEGIN RAISERROR(N'تعذر تهيئة توزيع الفاتورة الواردة؛ أعد المحاولة.',16,1); RETURN; END;
IF OBJECT_ID(N'dbo.tblStation_Tanks',N'U') IS NULL
    OR OBJECT_ID(N'dbo.tblStation_TankMovements',N'U') IS NULL
    OR OBJECT_ID(N'dbo.tblEntries',N'U') IS NULL
BEGIN RAISERROR(N'يجب تهيئة الخزانات قبل توزيع الفاتورة الواردة.',16,1); RETURN; END;
IF OBJECT_ID(N'dbo.tblStation_IncomingTankAllocation',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblStation_IncomingTankAllocation
    (
        entryID bigint NOT NULL,
        tankID bigint NOT NULL,
        movementID bigint NOT NULL,
        CONSTRAINT PK_tblStation_IncomingTankAllocation PRIMARY KEY(entryID,tankID),
        CONSTRAINT UQ_tblStation_IncomingTankAllocation_movement UNIQUE(movementID),
        CONSTRAINT FK_tblStation_IncomingTankAllocation_entry FOREIGN KEY(entryID) REFERENCES dbo.tblEntries(ID),
        CONSTRAINT FK_tblStation_IncomingTankAllocation_tank FOREIGN KEY(tankID) REFERENCES dbo.tblStation_Tanks(id),
        CONSTRAINT FK_tblStation_IncomingTankAllocation_movement FOREIGN KEY(movementID) REFERENCES dbo.tblStation_TankMovements(id)
    );
END;";

        private sealed class Movement
        {
            public long Id;
            public DateTime Date;
            public decimal SignedQuantity;
        }

        private sealed class TankState
        {
            public long TankId;
            public long MaterialId;
            public string Name;
            public decimal Capacity;
            public List<Movement> Movements;
        }

        private sealed class PreviousAllocation
        {
            public long TankId;
            public long MaterialId;
            public long MovementId;
            public decimal Quantity;
        }

        // These overloads also allow isolated tests to use a separate connection.
        internal static Func<SqlConnection> ConnectionFactory = null;

        private static SqlConnection OpenConnection()
        {
            SqlConnection connection = ConnectionFactory == null ? TankRepository.OpenConnection() : ConnectionFactory();
            try
            {
                dataAcess.BranchDatabase.Open(connection);
                return connection;
            }
            catch { connection.Dispose(); throw; }
        }

        public static void EnsureSchema()
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try { EnsureSchema(connection, transaction); transaction.Commit(); }
                catch { Rollback(transaction); throw; }
            }
        }

        private static void EnsureSchema(SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand command = Command(connection, transaction, CreateSchemaSql)) command.ExecuteNonQuery();
        }

        private static bool HasAllocationSchema(SqlConnection connection)
        {
            using (SqlCommand command = Command(connection, null,
                "SELECT CASE WHEN OBJECT_ID(N'dbo.tblStation_IncomingTankAllocation',N'U') IS NULL THEN 0 ELSE 1 END"))
                return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) == 1;
        }

        public static IReadOnlyList<SalesReturnTankOption> GetTanks(long existingEntryId = 0)
        {
            if (existingEntryId < 0) throw new ArgumentException("رقم الفاتورة غير صحيح.");
            using (SqlConnection connection = OpenConnection())
            {
                // Opening/cancelling the modal does not create tables or movements.
                bool hasLinks = HasAllocationSchema(connection);
                string oldQuantity = hasLinks ? @"OUTER APPLY (
                    SELECT SUM(m.quantityLiters) AS quantity
                    FROM dbo.tblStation_IncomingTankAllocation a
                    INNER JOIN dbo.tblStation_TankMovements m ON m.id=a.movementID
                    WHERE a.entryID=@entry AND a.tankID=t.id
                ) previous" : "OUTER APPLY (SELECT CONVERT(decimal(28,9),0) AS quantity) previous";
                using (SqlCommand command = Command(connection, null, @"
SELECT t.id,t.materialID,t.tankName,t.capacityLiters,
    CONVERT(decimal(28,9),CONVERT(decimal(28,9),ISNULL(b.balance,0))-CONVERT(decimal(28,9),ISNULL(previous.quantity,0))) AS balance
FROM dbo.tblStation_Tanks t
OUTER APPLY (SELECT SUM(CASE WHEN direction=1 THEN quantityLiters ELSE -quantityLiters END) AS balance
    FROM dbo.tblStation_TankMovements WHERE tankID=t.id) b
" + oldQuantity + " ORDER BY t.tankName,t.id;"))
                {
                    command.Parameters.Add("@entry", SqlDbType.BigInt).Value = existingEntryId;
                    var result = new List<SalesReturnTankOption>();
                    using (SqlDataReader reader = command.ExecuteReader())
                        while (reader.Read()) result.Add(new SalesReturnTankOption
                        {
                            TankId = reader.GetInt64(0), MaterialId = reader.GetInt64(1), TankName = reader.GetString(2),
                            CapacityLiters = reader.GetDecimal(3), AvailableLiters = reader.GetDecimal(4)
                        });
                    return result;
                }
            }
        }

        public static IReadOnlyList<SalesReturnTankAllocation> GetAllocations(long entryId)
        {
            if (entryId <= 0) return new List<SalesReturnTankAllocation>();
            using (SqlConnection connection = OpenConnection())
            {
                if (!HasAllocationSchema(connection)) return new List<SalesReturnTankAllocation>();
                using (SqlCommand command = Command(connection, null, @"
SELECT a.tankID,m.materialID,m.quantityLiters
FROM dbo.tblStation_IncomingTankAllocation a
INNER JOIN dbo.tblStation_TankMovements m ON m.id=a.movementID
WHERE a.entryID=@entry ORDER BY a.tankID;"))
                {
                    command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
                    var result = new List<SalesReturnTankAllocation>();
                    using (SqlDataReader reader = command.ExecuteReader())
                        while (reader.Read()) result.Add(new SalesReturnTankAllocation
                        { TankId = reader.GetInt64(0), MaterialId = reader.GetInt64(1), Quantity = reader.GetDecimal(2) });
                    return result;
                }
            }
        }

        public static IReadOnlyList<SalesReturnMaterialQuantity> GetInvoiceMaterials(long entryId)
        {
            if (entryId <= 0) return new List<SalesReturnMaterialQuantity>();
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = Command(connection, null, @"
SELECT d.materialID,m.materialName,SUM(d.quitity)
FROM dbo.tblStation_EntriesDetails d
INNER JOIN dbo.tblMaterials m ON m.id=d.materialID
WHERE d.EntryID=@entry GROUP BY d.materialID,m.materialName HAVING SUM(d.quitity)>0
ORDER BY d.materialID;"))
            {
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
                var result = new List<SalesReturnMaterialQuantity>();
                using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read()) result.Add(new SalesReturnMaterialQuantity
                    {
                        MaterialId = reader.GetInt64(0), MaterialName = reader.GetString(1),
                        Quantity = decimal.Round(Convert.ToDecimal(reader[2], CultureInfo.InvariantCulture), 9)
                    });
                return result;
            }
        }

        public static long Save(string invoiceSql, IReadOnlyList<SalesReturnMaterialQuantity> materials,
            IReadOnlyList<SalesReturnTankAllocation> allocations, DateTime invoiceDate, long userId,
            string notes, string documentType, long existingEntryId = 0, string proposedDebits = null)
        {
            if (string.IsNullOrWhiteSpace(invoiceSql)) throw new ArgumentException("لم تجهز بيانات الفاتورة الواردة.");
            if (existingEntryId < 0 || userId <= 0) throw new ArgumentException("بيانات الفاتورة أو المستخدم غير صحيحة.");
            if (invoiceDate < new DateTime(1753, 1, 1)) throw new ArgumentException("تاريخ الفاتورة غير صحيح.");
            string movementMethod = MovementMethodFor(documentType);
            Dictionary<long, SalesReturnMaterialQuantity> required = RequiredMaterials(materials, documentType == SettlementDocument);
            List<SalesReturnTankAllocation> plan = ValidatePlan(required, allocations);
            using (SqlConnection connection = OpenConnection())
            return dataAcess.AccountCeilingPosting.Execute(connection,existingEntryId,(db,transaction) =>
                {
                    LockPosting(connection, transaction);
                    EnsureSchema(connection, transaction);
                    if (existingEntryId > 0) CheckEntry(connection, transaction, existingEntryId, documentType);
                    List<PreviousAllocation> previous = ReadPrevious(connection, transaction, existingEntryId, movementMethod);
                    Dictionary<long, TankState> tanks = ReadTanks(connection, transaction,
                        previous.Select(x => x.TankId).Concat(plan.Select(x => x.TankId)));
                    foreach (SalesReturnTankAllocation allocation in plan)
                    {
                        TankState tank = tanks[allocation.TankId];
                        if (tank.MaterialId != allocation.MaterialId)
                            throw new InvalidOperationException("الخزان «" + tank.Name + "» لا يخزن المادة المحددة؛ حدّث التوزيع.");
                        decimal old = previous.Where(x => x.TankId == tank.TankId).Sum(x => x.Quantity);
                        decimal balance = tank.Movements.Sum(x => x.SignedQuantity) - old;
                        if (allocation.Quantity > tank.Capacity - balance)
                            throw new InvalidOperationException("الكمية تتجاوز السعة المتبقية في الخزان «" + tank.Name + "». حدّث التوزيع ثم أعد الحفظ.");
                    }
                    CheckTimelines(tanks, previous, plan, invoiceDate.Date);
                    RemovePrevious(connection, transaction, existingEntryId, previous);
                    long entryId;
                    using (SqlCommand command = Command(connection, transaction,
                        "SET XACT_ABORT ON; SET NOCOUNT ON;\n" + invoiceSql + "\n;SELECT CONVERT(bigint,@EntryID);"))
                    {
                        object value = command.ExecuteScalar();
                        if (value == null || value == DBNull.Value) throw new InvalidOperationException("لم يتم إرجاع رقم الفاتورة الواردة.");
                        entryId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
                    }
                    if (entryId <= 0 || (existingEntryId > 0 && entryId != existingEntryId))
                        throw new InvalidOperationException("رقم الفاتورة الواردة الناتج غير صحيح.");
                    CheckEntry(connection, transaction, entryId, documentType);
                    CheckInvoiceQuantities(connection, transaction, entryId, required, documentType == SettlementDocument);
                    Guid operationId = Guid.NewGuid();
                    foreach (SalesReturnTankAllocation allocation in plan)
                        InsertMovement(connection, transaction, entryId, allocation, invoiceDate.Date, userId, notes, operationId, movementMethod, documentType);
                    return entryId;
                },proposedDebits);
        }

        public static void Delete(string invoiceDeleteSql, long entryId, string documentType)
        {
            MovementMethodFor(documentType);
            if (entryId <= 0 || string.IsNullOrWhiteSpace(invoiceDeleteSql))
                throw new ArgumentException("اختر فاتورة واردة صحيحة لإلغائها.");
            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    LockPosting(connection, transaction);
                    EnsureSchema(connection, transaction);
                    CheckEntry(connection, transaction, entryId, documentType);
                    List<PreviousAllocation> previous = ReadPrevious(connection, transaction, entryId, MovementMethodFor(documentType));
                    Dictionary<long, TankState> tanks = ReadTanks(connection, transaction, previous.Select(x => x.TankId));
                    CheckTimelines(tanks, previous, new List<SalesReturnTankAllocation>(), DateTime.MinValue);
                    RemovePrevious(connection, transaction, entryId, previous);
                    using (SqlCommand command = Command(connection, transaction, invoiceDeleteSql)) command.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch { Rollback(transaction); throw; }
            }
        }

        public static void ValidateDistribution(IReadOnlyList<SalesReturnMaterialQuantity> materials,
            IReadOnlyList<SalesReturnTankAllocation> allocations)
        {
            ValidatePlan(RequiredMaterials(materials), allocations);
        }

        private static Dictionary<long, SalesReturnMaterialQuantity> RequiredMaterials(IReadOnlyList<SalesReturnMaterialQuantity> materials, bool allowEmpty = false)
        {
            if (materials == null || (materials.Count == 0 && !allowEmpty)) throw new ArgumentException("أدخل كمية واردة لمادة واحدة على الأقل.");
            var result = new Dictionary<long, SalesReturnMaterialQuantity>();
            foreach (SalesReturnMaterialQuantity material in materials)
            {
                if (material == null || material.MaterialId <= 0 || material.Quantity <= 0 || decimal.Round(material.Quantity, 9) != material.Quantity)
                    throw new ArgumentException("كمية الفاتورة الواردة غير صحيحة؛ استخدم تسع خانات عشرية كحد أقصى.");
                SalesReturnMaterialQuantity row;
                if (!result.TryGetValue(material.MaterialId, out row)) result.Add(material.MaterialId, row = new SalesReturnMaterialQuantity
                { MaterialId = material.MaterialId, MaterialName = material.MaterialName ?? "", Quantity = 0m });
                row.Quantity += material.Quantity;
            }
            return result;
        }

        private static List<SalesReturnTankAllocation> ValidatePlan(Dictionary<long, SalesReturnMaterialQuantity> required,
            IReadOnlyList<SalesReturnTankAllocation> allocations)
        {
            var result = new Dictionary<long, SalesReturnTankAllocation>();
            if (allocations == null) throw new ArgumentException("يجب توزيع كافة كميات الفاتورة الواردة على الخزانات.");
            foreach (SalesReturnTankAllocation allocation in allocations)
            {
                if (allocation == null || allocation.Quantity < 0 || decimal.Round(allocation.Quantity, 9) != allocation.Quantity)
                    throw new ArgumentException("كمية الخزان غير صحيحة؛ استخدم قيمة موجبة وتسع خانات عشرية كحد أقصى.");
                if (allocation.Quantity == 0) continue;
                if (allocation.TankId <= 0 || !required.ContainsKey(allocation.MaterialId))
                    throw new ArgumentException("اختر خزاناً لمادة موجودة في الفاتورة الواردة.");
                SalesReturnTankAllocation row;
                if (!result.TryGetValue(allocation.TankId, out row)) result.Add(allocation.TankId, row = new SalesReturnTankAllocation
                { TankId = allocation.TankId, MaterialId = allocation.MaterialId, Quantity = 0m });
                if (row.MaterialId != allocation.MaterialId) throw new ArgumentException("لا يمكن توزيع مادتين على الخزان نفسه.");
                row.Quantity += allocation.Quantity;
            }
            foreach (SalesReturnMaterialQuantity material in required.Values)
                if (result.Values.Where(x => x.MaterialId == material.MaterialId).Sum(x => x.Quantity) != material.Quantity)
                    throw new ArgumentException("يجب توزيع كمية الفاتورة الواردة كاملة للمادة «" + material.MaterialName + "»؛ الكمية غير المخزنة يجب أن تساوي صفرًا.");
            return result.Values.OrderBy(x => x.TankId).ToList();
        }

        private static void LockPosting(SqlConnection connection, SqlTransaction transaction)
        {
            // Same lock ordering as the existing daily-sales stock consumer.
            using (SqlCommand command = Command(connection, transaction, @"
DECLARE @lock int;
EXEC @lock=sys.sp_getapplock @Resource=N'Station_System.TankDailySales.events',
    @LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=30000;
IF @lock < 0 BEGIN RAISERROR(N'تجري عملية أخرى على الخزانات؛ أعد المحاولة بعد قليل.',16,1); RETURN; END;"))
                command.ExecuteNonQuery();
        }

        private static void CheckEntry(SqlConnection connection, SqlTransaction transaction, long entryId, string documentType)
        {
            using (SqlCommand command = Command(connection, transaction, @"
SELECT COUNT(*) FROM dbo.tblEntries e WITH(UPDLOCK,HOLDLOCK)
WHERE e.ID=@entry AND e.DocType=@type;"))
            {
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
                command.Parameters.Add("@type", SqlDbType.VarChar, 50).Value = documentType;
                if (Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) != 1)
                    throw new InvalidOperationException("لم تعد الفاتورة الواردة موجودة أو تغيرت؛ حدّث القائمة.");
            }
        }

        private static List<PreviousAllocation> ReadPrevious(SqlConnection connection, SqlTransaction transaction, long entryId, string movementMethod)
        {
            var result = new List<PreviousAllocation>();
            if (entryId == 0) return result;
            using (SqlCommand command = Command(connection, transaction, @"
SELECT a.tankID,a.movementID,m.materialID,m.quantityLiters,m.direction,m.movementMethod
FROM dbo.tblStation_IncomingTankAllocation a WITH(UPDLOCK,HOLDLOCK)
INNER JOIN dbo.tblStation_TankMovements m WITH(HOLDLOCK) ON m.id=a.movementID
WHERE a.entryID=@entry ORDER BY a.tankID;"))
            {
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
                using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read())
                    {
                        if (reader.GetInt16(4) != 1 || reader.GetString(5) != movementMethod)
                            throw new InvalidOperationException("حركة خزان الفاتورة الواردة لا تطابق الفاتورة؛ راجع مسؤول النظام.");
                        result.Add(new PreviousAllocation
                        { TankId = reader.GetInt64(0), MovementId = reader.GetInt64(1), MaterialId = reader.GetInt64(2), Quantity = reader.GetDecimal(3) });
                    }
            }
            return result;
        }

        private static Dictionary<long, TankState> ReadTanks(SqlConnection connection, SqlTransaction transaction, IEnumerable<long> ids)
        {
            var result = new Dictionary<long, TankState>();
            foreach (long id in ids.Distinct().OrderBy(x => x))
            {
                TankState tank;
                using (SqlCommand command = Command(connection, transaction,
                    "SELECT materialID,tankName,capacityLiters FROM dbo.tblStation_Tanks WITH(UPDLOCK,HOLDLOCK) WHERE id=@id"))
                {
                    command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) throw new InvalidOperationException("أحد الخزانات لم يعد موجوداً؛ حدّث التوزيع.");
                        tank = new TankState { TankId = id, MaterialId = reader.GetInt64(0), Name = reader.GetString(1), Capacity = reader.GetDecimal(2), Movements = new List<Movement>() };
                    }
                }
                using (SqlCommand command = Command(connection, transaction, @"
SELECT id,movementDate,CASE WHEN direction=1 THEN quantityLiters ELSE -quantityLiters END
FROM dbo.tblStation_TankMovements WITH(UPDLOCK,HOLDLOCK)
WHERE tankID=@id ORDER BY movementDate,id;"))
                {
                    command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
                    using (SqlDataReader reader = command.ExecuteReader())
                        while (reader.Read()) tank.Movements.Add(new Movement
                        { Id = reader.GetInt64(0), Date = reader.GetDateTime(1), SignedQuantity = reader.GetDecimal(2) });
                }
                result.Add(id, tank);
            }
            return result;
        }

        private static void CheckTimelines(Dictionary<long, TankState> tanks, List<PreviousAllocation> previous,
            List<SalesReturnTankAllocation> plan, DateTime date)
        {
            var removed = new HashSet<long>(previous.Select(x => x.MovementId));
            foreach (TankState tank in tanks.Values)
            {
                decimal added = plan.Where(x => x.TankId == tank.TankId).Sum(x => x.Quantity);
                var before = tank.Movements.GroupBy(x => x.Date).ToDictionary(x => x.Key, x => x.Sum(m => m.SignedQuantity));
                var after = tank.Movements.Where(x => !removed.Contains(x.Id)).GroupBy(x => x.Date)
                    .ToDictionary(x => x.Key, x => x.Sum(m => m.SignedQuantity));
                if (added > 0)
                {
                    decimal value;
                    after.TryGetValue(date, out value);
                    after[date] = value + added;
                }
                decimal original = 0m, proposed = 0m;
                foreach (DateTime moment in before.Keys.Concat(after.Keys).Distinct().OrderBy(x => x))
                {
                    decimal value;
                    if (before.TryGetValue(moment, out value)) original += value;
                    if (after.TryGetValue(moment, out value)) proposed += value;
                    if (proposed > tank.Capacity && proposed > original)
                        throw new InvalidOperationException("توزيع الفاتورة الواردة يتجاوز سعة الخزان «" + tank.Name + "» في تاريخ الفاتورة أو حركة لاحقة؛ راجع التاريخ والتوزيع.");
                    if (proposed < 0 && proposed < original)
                        throw new InvalidOperationException("لا يمكن تعديل أو إلغاء توزيع الخزان «" + tank.Name + "»؛ استُهلكت كميات تعتمد على هذه الفاتورة الواردة.");
                }
            }
        }

        private static void RemovePrevious(SqlConnection connection, SqlTransaction transaction, long entryId, List<PreviousAllocation> previous)
        {
            if (previous.Count == 0) return;
            using (SqlCommand command = Command(connection, transaction, @"
DECLARE @old TABLE(id bigint PRIMARY KEY);
INSERT @old SELECT movementID FROM dbo.tblStation_IncomingTankAllocation WHERE entryID=@entry;
DELETE FROM dbo.tblStation_IncomingTankAllocation WHERE entryID=@entry;
DELETE m FROM dbo.tblStation_TankMovements m INNER JOIN @old x ON x.id=m.id;"))
            {
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
                command.ExecuteNonQuery();
            }
        }

        private static void CheckInvoiceQuantities(SqlConnection connection, SqlTransaction transaction, long entryId,
            Dictionary<long, SalesReturnMaterialQuantity> required, bool allowNonPositive)
        {
            var actual = new Dictionary<long, double>();
            using (SqlCommand command = Command(connection, transaction, @"
SELECT materialID,SUM(quitity),MIN(quitity) FROM dbo.tblStation_EntriesDetails
WHERE EntryID=@entry GROUP BY materialID;"))
            {
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
                using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read())
                    {
                        double quantity = Convert.ToDouble(reader[1], CultureInfo.InvariantCulture);
                        double minimum = Convert.ToDouble(reader[2], CultureInfo.InvariantCulture);
                        if (double.IsNaN(quantity) || double.IsInfinity(quantity) || (!allowNonPositive && minimum < 0d))
                            throw new InvalidOperationException("كميات الفاتورة الواردة غير صحيحة؛ لم يتم الحفظ.");
                        if (quantity > 0d) actual.Add(reader.GetInt64(0), quantity);
                    }
            }
            if (actual.Count != required.Count) throw new InvalidOperationException("مواد الفاتورة لا تطابق مواد التوزيع؛ لم يتم الحفظ.");
            foreach (SalesReturnMaterialQuantity material in required.Values)
            {
                double quantity;
                double expected = Convert.ToDouble(material.Quantity, CultureInfo.InvariantCulture);
                double tolerance = Math.Max(1e-12, Math.Abs(expected) * 4 * 2.220446049250313e-16);
                if (!actual.TryGetValue(material.MaterialId, out quantity) || double.IsNaN(quantity) || Math.Abs(quantity - expected) > tolerance)
                    throw new InvalidOperationException("كمية الفاتورة لا تطابق توزيع المادة «" + material.MaterialName + "»؛ لم يتم الحفظ.");
            }
        }

        private static void InsertMovement(SqlConnection connection, SqlTransaction transaction, long entryId,
            SalesReturnTankAllocation allocation, DateTime date, long userId, string notes, Guid operationId, string movementMethod, string documentType)
        {
            string movementNotes = documentType + " " + entryId.ToString(CultureInfo.InvariantCulture) + (string.IsNullOrWhiteSpace(notes) ? "" : "؛ " + notes);
            if (movementNotes.Length > 250) movementNotes = movementNotes.Substring(0, 250);
            using (SqlCommand command = Command(connection, transaction, @"
INSERT dbo.tblStation_TankMovements
    (tankID,materialID,direction,quantityLiters,movementDate,movementMethod,relatedTankID,operationID,userID,notes)
VALUES(@tank,@material,1,@quantity,@date,@method,NULL,@operation,@user,@notes);
DECLARE @movement bigint; SET @movement=CONVERT(bigint,SCOPE_IDENTITY());
INSERT dbo.tblStation_IncomingTankAllocation(entryID,tankID,movementID) VALUES(@entry,@tank,@movement);"))
            {
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
                command.Parameters.Add("@tank", SqlDbType.BigInt).Value = allocation.TankId;
                command.Parameters.Add("@material", SqlDbType.BigInt).Value = allocation.MaterialId;
                SqlParameter quantity = command.Parameters.Add("@quantity", SqlDbType.Decimal);
                quantity.Precision = 28; quantity.Scale = 9; quantity.Value = allocation.Quantity;
                command.Parameters.Add("@date", SqlDbType.DateTime2).Value = date;
                command.Parameters.Add("@method", SqlDbType.NVarChar, 100).Value = movementMethod;
                command.Parameters.Add("@operation", SqlDbType.UniqueIdentifier).Value = operationId;
                command.Parameters.Add("@user", SqlDbType.BigInt).Value = userId;
                command.Parameters.Add("@notes", SqlDbType.NVarChar, 250).Value = movementNotes;
                command.ExecuteNonQuery();
            }
        }

        public static string MovementMethodFor(string documentType)
        {
            switch (documentType)
            {
                case SpecialPurchaseDocument: return "شراء مشتقات نفطية";
                case SupplyDocument: return "توريد مشتقات نفطية";
                case PurchaseDocument: return "فاتورة مشتريات";
                case SettlementDocument: return "تسوية مخزون واردة";
                case OpeningDocument: return "رصيد افتتاحي مشتقات نفطية";
                default: throw new ArgumentException("نوع الفاتورة الواردة غير مدعوم.");
            }
        }
        private static SqlCommand Command(SqlConnection connection, SqlTransaction transaction, string sql)
        {
            var command = dataAcess.BranchDatabase.ReadCommand(sql, connection, transaction);
            command.CommandTimeout = Timeout;
            return command;
        }

        private static void Rollback(SqlTransaction transaction)
        {
            try { transaction.Rollback(); } catch (InvalidOperationException) { } catch (SqlException) { }
        }
    }
}
