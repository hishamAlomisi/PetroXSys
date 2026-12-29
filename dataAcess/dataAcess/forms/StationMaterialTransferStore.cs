using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace dataAcess.forms
{
    internal sealed class StationMaterialTransferValues
    {
        internal bool ReceivingScreen;
        internal long CounterpartBranch, Material, SourceStorage, DestinationStorage, SourceTank, DestinationTank;
        internal decimal Quantity;
        internal DateTime Date;
        internal string DriverName = "", DriverPhone = "", TruckNumber = "", Notes = "";
        internal long Pump, Worker;
    }

    internal static class StationMaterialTransferStore
    {
        internal const string IssueDocument = "صرف كمية بين الفروع";
        internal const string SupplyDocument = "توريد كمية بين الفروع";
        private const string Table = "dbo.tblStation_BranchMaterialTransfers";
        private const string View = "dbo.vewStation_BranchMaterialTransfers";
        private const string Conflict = "تغيّر سجل التحويل منذ عرضه أو تغيّرت حركاته. حدّث السجلات ثم أعد المحاولة.";

        private static long User => Convert.ToInt64(clsSettings.userID, CultureInfo.InvariantCulture);

        private static SqlConnection Open()
        {
            var connection = dataAccessLayer.CreateConnection();
            try { BranchDatabase.Open(connection); return connection; }
            catch { connection.Dispose(); throw; }
        }

        internal static DataTable Branches()
        {
            using var connection = Open();
            using var command = new SqlCommand(@"SELECT ID,COALESCE(NULLIF(BranchNameArabic,N''),BranchNameEnglish) AS Caption
FROM dbo.tblBranches WHERE ID>1 AND ID<>@current ORDER BY BranchNameArabic,ID", connection);
            command.Parameters.Add("@current", SqlDbType.BigInt).Value = clsSettings.BranchID;
            var result = new DataTable();
            using var reader = command.ExecuteReader(); result.Load(reader); return result;
        }

        internal static DataTable Materials(long branch)
        {
            using var connection = Open();
            using var command = new SqlCommand(@"SELECT m.ID,m.materialName,m.storageID,COALESCE(a.AccountName,N'') AS StorageName
FROM dbo.tblMaterials m LEFT JOIN dbo.tblAccounts a ON a.ID=m.storageID
WHERE (m.BranchID IN(1,@branch) OR EXISTS(SELECT 1 FROM dbo.tblStation_EntriesDetails d WHERE d.materialID=m.ID AND d.BranchID=@branch))
ORDER BY m.materialName,m.ID", connection);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            var result = new DataTable(); using var reader = command.ExecuteReader(); result.Load(reader); return result;
        }

        internal static DataTable Storages(long branch, long material)
        {
            using var connection = Open();
            using var command = new SqlCommand(@"SELECT a.ID,a.AccountName
FROM dbo.tblAccounts a
WHERE a.ID=(SELECT m.storageID FROM dbo.tblMaterials m WHERE m.ID=@material)
   OR EXISTS(SELECT 1 FROM dbo.tblStation_EntriesDetails d WHERE d.storageID=a.ID AND d.materialID=@material AND d.BranchID=@branch)
ORDER BY a.AccountName,a.ID", connection);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            var result = new DataTable(); using var reader = command.ExecuteReader(); result.Load(reader); return result;
        }

        internal static DataTable Tanks(long branch, long material)
        {
            using var connection = Open();
            using var command = new SqlCommand(@"SELECT ID,tankName FROM dbo.tblStation_Tanks
WHERE BranchID=@branch AND materialID=@material ORDER BY tankName,ID", connection);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            var result = new DataTable(); using var reader = command.ExecuteReader(); result.Load(reader); return result;
        }

        internal static DataTable Pumps(long branch, long material)
        {
            using var connection = Open();
            using var command = new SqlCommand(@"SELECT DISTINCT p.ID,p.pumpName
FROM dbo.tblPumps p JOIN dbo.tblWorkersMaterials wm ON wm.pumpID=p.ID
JOIN dbo.tblWorkers w ON w.ID=wm.workerID
WHERE p.BranchID=@branch AND p.materialID=@material AND w.BranchID=@branch
ORDER BY p.pumpName,p.ID", connection);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            var result = new DataTable(); using var reader = command.ExecuteReader(); result.Load(reader); return result;
        }

        internal static DataTable Workers(long branch, long material, long pump)
        {
            using var connection = Open();
            using var command = new SqlCommand(@"SELECT DISTINCT w.ID,w.workerName
FROM dbo.tblWorkersMaterials wm JOIN dbo.tblWorkers w ON w.ID=wm.workerID
JOIN dbo.tblPumps p ON p.ID=wm.pumpID
WHERE wm.BranchID=@branch AND w.BranchID=@branch AND p.BranchID=@branch AND p.materialID=@material AND p.ID=@pump
ORDER BY w.workerName,w.ID", connection);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            command.Parameters.Add("@pump", SqlDbType.BigInt).Value = pump;
            var result = new DataTable(); using var reader = command.ExecuteReader(); result.Load(reader); return result;
        }

        internal static string SearchQuery(bool receivingScreen)
        {
            string branch = clsSettings.BranchID.ToString(CultureInfo.InvariantCulture);
            string direction = receivingScreen ? "DestinationBranchID=" + branch : "SourceBranchID=" + branch;
            return "SELECT * FROM " + View + " WHERE " + direction;
        }

        internal static DataTable Load(bool receivingScreen, DateTime? date = null, long? id = null)
        {
            using var connection = Open();
            string direction = receivingScreen ? "DestinationBranchID=@branch" : "SourceBranchID=@branch";
            string sql = "SELECT * FROM " + View + " WHERE " + direction +
                (date.HasValue ? " AND [التاريخ]>=@date AND [التاريخ]<DATEADD(day,1,@date)" : "") +
                (id.HasValue ? " AND [الرقم]=@id" : "") + " ORDER BY [الرقم] DESC";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = clsSettings.BranchID;
            if (date.HasValue) command.Parameters.Add("@date", SqlDbType.DateTime).Value = date.Value.Date;
            if (id.HasValue) command.Parameters.Add("@id", SqlDbType.BigInt).Value = id.Value;
            var result = new DataTable(); using var reader = command.ExecuteReader(); result.Load(reader); return result;
        }

        internal static long Save(DataRow expected, StationMaterialTransferValues values,
            Func<string, bool> confirmTankOverflow = null)
        {
            long owner = clsSettings.BranchID;
            if (owner <= 1) throw new InvalidOperationException("تحويل الكميات بين الفروع متاح من فرع تشغيلي فقط.");
            if (values == null) throw new ArgumentNullException(nameof(values));
            if (values.Quantity <= 0 || decimal.Round(values.Quantity, 3) != values.Quantity)
                throw new InvalidOperationException("أدخل كمية موجبة بثلاث منازل عشرية كحد أقصى.");
            if (values.CounterpartBranch <= 1 || values.CounterpartBranch == owner || values.Material <= 0 ||
                values.SourceStorage <= 0 || values.DestinationStorage <= 0 || values.SourceTank <= 0 || values.DestinationTank <= 0)
                throw new InvalidOperationException("اختر الفرع والمادة والمخزون والخزان لكل طرف.");
            if ((values.Pump <= 0) != (values.Worker <= 0))
                throw new InvalidOperationException("عند تفعيل الصرف أو التوريد من مضخة، يجب اختيار المضخة والعامل.");

            long source = values.ReceivingScreen ? values.CounterpartBranch : owner;
            long destination = values.ReceivingScreen ? owner : values.CounterpartBranch;
            if (!values.ReceivingScreen && source != owner || values.ReceivingScreen && destination != owner)
                throw new InvalidOperationException("لا يتطابق طرف التحويل مع الفرع الحالي.");

            using var connection = Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            long transferId = expected == null ? 0 : ReadLong(expected, "ID");
            DataRow before = null;
            if (expected != null)
            {
                using var read = new SqlCommand("SELECT * FROM " + Table + " WITH(UPDLOCK,HOLDLOCK) WHERE ID=@id", connection, transaction);
                read.Parameters.Add("@id", SqlDbType.BigInt).Value = transferId;
                var current = new DataTable(); using (var reader = read.ExecuteReader()) current.Load(reader);
                if (current.Rows.Count != 1 || ReadLong(current.Rows[0], "BranchID") != owner ||
                    !((byte[])current.Rows[0]["Version"]).SequenceEqual((byte[])expected["Version"]))
                    throw new InvalidOperationException("هذا التحويل لا يتبع فرعك أو تغير منذ عرضه.");
                before = current.Rows[0];
                if (ReadLong(before, "SourceBranchID") != source || ReadLong(before, "DestinationBranchID") != destination ||
                    ReadLong(before, "MaterialID") != values.Material)
                    throw new InvalidOperationException("لا يمكن تغيير الفرع أو المادة لسجل محفوظ. احذف التحويل ثم أنشئ تحويلاً جديداً.");
                CheckExisting(connection, transaction, before);
                EnsureNoLaterPumpMovement(connection, transaction, before, values.Pump);
            }

            LockTransfer(connection, transaction, source, destination, values.Material, values.SourceTank, values.DestinationTank);
            var sourceBranch = ReadBranch(connection, transaction, source);
            var destinationBranch = ReadBranch(connection, transaction, destination);
            if (sourceBranch.Account <= 0 || destinationBranch.Account <= 0)
                throw new InvalidOperationException("يجب ربط حساب لكل من الفرع المصدر والفرع الهدف قبل التحويل.");
            EnsureMaterialStorage(connection, transaction, source, values.Material, values.SourceStorage);
            EnsureMaterialStorage(connection, transaction, destination, values.Material, values.DestinationStorage);
            decimal availableStock = StockBalance(connection, transaction, source, values.Material, values.SourceStorage,
                before == null ? 0 : ReadLong(before, "IssueEntryID"));
            decimal oldQuantity = before != null && ReadLong(before, "SourceStorageID") == values.SourceStorage ? ReadDecimal(before, "Quantity") : 0m;
            if (availableStock + oldQuantity < values.Quantity)
                throw new InvalidOperationException("كمية المخزون المتاحة في «" + sourceBranch.Name + "» أقل من الكمية المطلوب تحويلها.");

            decimal sourceTankBalance = TankBalance(connection, transaction, source, values.SourceTank, values.Material,
                before == null ? Guid.Empty : (Guid)before["OperationID"]);
            decimal oldSourceTankQty = before != null && ReadLong(before, "SourceTankID") == values.SourceTank ? ReadDecimal(before, "Quantity") : 0m;
            if (sourceTankBalance + oldSourceTankQty < values.Quantity)
                throw new InvalidOperationException("الكمية المتاحة في خزان المصدر أقل من الكمية المطلوب تحويلها.");
            var targetTank = TankCapacityAndBalance(connection, transaction, destination, values.DestinationTank, values.Material,
                before == null ? Guid.Empty : (Guid)before["OperationID"]);
            decimal resultingTankBalance = targetTank.Balance + values.Quantity;
            if (resultingTankBalance > targetTank.Capacity && !BranchPermissions.CanExceedTank)
                throw new InvalidOperationException("الكمية تتجاوز سعة خزان الفرع الهدف «" + destinationBranch.Name + "». ");
            if (resultingTankBalance > targetTank.Capacity &&
                !(confirmTankOverflow?.Invoke("تتجاوز الكمية سعة خزان الفرع الهدف. هل تريد المتابعة؟") ?? false))
                throw new InvalidOperationException("تم إلغاء التحويل بسبب تجاوز سعة الخزان.");

            decimal unitCost = AverageCost(connection, transaction, source, values.Material, values.SourceStorage,
                before == null ? 0 : ReadLong(before, "IssueEntryID"));
            if (unitCost <= 0m) throw new InvalidOperationException("لا توجد تكلفة مخزون صالحة لهذه المادة في الفرع المصدر.");
            decimal totalCost = decimal.Round(values.Quantity * unitCost, 6, MidpointRounding.AwayFromZero);
            if (totalCost <= 0m) throw new InvalidOperationException("تعذر احتساب تكلفة التحويل.");

            long issueEntry, supplyEntry;
            Guid operation = before == null ? Guid.NewGuid() : (Guid)before["OperationID"];
            if (before == null)
            {
                transferId = InsertTransfer(connection, transaction, owner, source, destination, values, unitCost, operation);
                issueEntry = AddEntry(connection, transaction, IssueDocument, source, transferId, values.Date, values.Notes);
                supplyEntry = AddEntry(connection, transaction, SupplyDocument, destination, transferId, values.Date, values.Notes);
            }
            else
            {
                issueEntry = ReadLong(before, "IssueEntryID");
                supplyEntry = ReadLong(before, "SupplyEntryID");
                if (issueEntry <= 0 || supplyEntry <= 0) throw new InvalidOperationException(Conflict);
            }

            decimal exchangeRate = BaseCurrencyRate(connection, transaction, out long currency);
            decimal amount = totalCost / exchangeRate;
            RewriteEntry(connection, transaction, issueEntry, transferId, source, IssueDocument, values.Date, values.Notes);
            RewriteEntry(connection, transaction, supplyEntry, transferId, destination, SupplyDocument, values.Date, values.Notes);
            ReplaceAccountingDetails(connection, transaction, issueEntry, supplyEntry, source, destination,
                sourceBranch.Account, destinationBranch.Account, values.SourceStorage, values.DestinationStorage,
                amount, totalCost, currency, values.Notes);
            ReplaceStockDetails(connection, transaction, issueEntry, supplyEntry, source, destination,
                values.Material, values.SourceStorage, values.DestinationStorage, values.Quantity, unitCost);
            ReplaceTankMovements(connection, transaction, operation, source, destination, values, transferId);
            decimal previousPumpRead = RemovePumpReading(connection, transaction, before, transferId, source, values.Pump, values.Material);
            UpdateTransfer(connection, transaction, transferId, owner, values, unitCost, operation, issueEntry, supplyEntry);
            AddPumpReading(connection, transaction, transferId, issueEntry, source, values, previousPumpRead);
            transaction.Commit();
            return transferId;
        }

        internal static void Delete(DataRow expected)
        {
            if (expected == null) throw new InvalidOperationException("اختر تحويلاً أولاً.");
            long owner = clsSettings.BranchID, id = ReadLong(expected, "ID");
            using var connection = Open(); using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            using var command = new SqlCommand("SELECT * FROM " + Table + " WITH(UPDLOCK,HOLDLOCK) WHERE ID=@id", connection, transaction);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
            var rows = new DataTable(); using (var reader = command.ExecuteReader()) rows.Load(reader);
            if (rows.Rows.Count != 1 || ReadLong(rows.Rows[0], "BranchID") != owner ||
                !((byte[])rows.Rows[0]["Version"]).SequenceEqual((byte[])expected["Version"]))
                throw new InvalidOperationException("هذا التحويل لا يتبع فرعك أو تغير منذ عرضه.");
            var row = rows.Rows[0]; CheckExisting(connection, transaction, row);
            EnsureNoLaterPumpMovement(connection, transaction, row, 0);
            long source = ReadLong(row, "SourceBranchID"), destination = ReadLong(row, "DestinationBranchID");
            long issue = ReadLong(row, "IssueEntryID"), supply = ReadLong(row, "SupplyEntryID");
            Guid operation = (Guid)row["OperationID"];
            long pump = ReadLong(row, "PumpID");
            decimal previousRead = 0m;
            using (var read = new SqlCommand("SELECT PreviousRead FROM dbo.tblStation_BranchMaterialPumpReadings WHERE TransferID=@id", connection, transaction))
            {
                read.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
                object value = read.ExecuteScalar(); if (value != null && value != DBNull.Value) previousRead = Convert.ToDecimal(value);
            }
            if (pump > 0) SetPumpReading(connection, transaction, source, pump, previousRead);
            DeletePumpReading(connection, transaction, source, id);
            DeleteTankMovements(connection, transaction, operation, source, destination);
            DeleteStockDetails(connection, transaction, issue, source);
            DeleteStockDetails(connection, transaction, supply, destination);
            DeleteAccountingDetails(connection, transaction, issue, source);
            DeleteAccountingDetails(connection, transaction, supply, destination);
            using (new TransferContext(connection, transaction, owner, id, 0x42584D44))
            using (var unlink = new SqlCommand("UPDATE " + Table + " SET IssueEntryID=NULL,SupplyEntryID=NULL WHERE ID=@id AND BranchID=@branch", connection, transaction))
            {
                unlink.Parameters.Add("@id", SqlDbType.BigInt).Value = id; unlink.Parameters.Add("@branch", SqlDbType.BigInt).Value = owner;
                if (unlink.ExecuteNonQuery() != 1) throw new InvalidOperationException(Conflict);
            }
            using (new BranchContext(connection, transaction, source)) DeleteEntry(connection, transaction, issue, source);
            using (new BranchContext(connection, transaction, destination)) DeleteEntry(connection, transaction, supply, destination);
            using (var remove = new SqlCommand("DELETE " + Table + " WHERE ID=@id AND BranchID=@branch", connection, transaction))
            {
                remove.Parameters.Add("@id", SqlDbType.BigInt).Value = id; remove.Parameters.Add("@branch", SqlDbType.BigInt).Value = owner;
                if (remove.ExecuteNonQuery() != 1) throw new InvalidOperationException(Conflict);
            }
            transaction.Commit();
        }

        private static void LockTransfer(SqlConnection connection, SqlTransaction transaction, long source, long destination,
            long material, long sourceTank, long destinationTank)
        {
            string key = "PetroX.BranchMaterialTransfer." + source.ToString(CultureInfo.InvariantCulture) + "." +
                destination.ToString(CultureInfo.InvariantCulture) + "." + material.ToString(CultureInfo.InvariantCulture);
            using var command = new SqlCommand("DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource=@name,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=30000; IF @r<0 RAISERROR(N'تعذر قفل تحويل المخزون. أعد المحاولة.',16,1);", connection, transaction);
            command.Parameters.Add("@name", SqlDbType.NVarChar, 255).Value = key;
            command.ExecuteNonQuery();
            using var tanks = new SqlCommand("SELECT ID FROM dbo.tblStation_Tanks WITH(UPDLOCK,HOLDLOCK) WHERE ID IN(@sourceTank,@destinationTank) ORDER BY ID", connection, transaction);
            tanks.Parameters.Add("@sourceTank", SqlDbType.BigInt).Value = sourceTank;
            tanks.Parameters.Add("@destinationTank", SqlDbType.BigInt).Value = destinationTank;
            using var reader = tanks.ExecuteReader(); while (reader.Read()) { }
        }

        private static (long Account, string Name) ReadBranch(SqlConnection connection, SqlTransaction transaction, long id)
        {
            using var command = new SqlCommand("SELECT AccountID,COALESCE(NULLIF(BranchNameArabic,N''),BranchNameEnglish) FROM dbo.tblBranches WITH(UPDLOCK,HOLDLOCK) WHERE ID=@id", connection, transaction);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
            using var reader = command.ExecuteReader(); if (!reader.Read()) throw new InvalidOperationException("الفرع المحدد غير موجود.");
            return (reader.IsDBNull(0) ? 0 : reader.GetInt64(0), Convert.ToString(reader[1]));
        }

        private static void EnsureMaterialStorage(SqlConnection connection, SqlTransaction transaction, long branch, long material, long storage)
        {
            using var command = new SqlCommand(@"SELECT COUNT(*) FROM dbo.tblAccounts a WHERE a.ID=@storage AND
(a.ID=(SELECT m.storageID FROM dbo.tblMaterials m WHERE m.ID=@material) OR EXISTS(
SELECT 1 FROM dbo.tblStation_EntriesDetails d WHERE d.storageID=a.ID AND d.materialID=@material AND d.BranchID=@branch))", connection, transaction);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@storage", SqlDbType.BigInt).Value = storage;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            if (Convert.ToInt32(command.ExecuteScalar()) != 1) throw new InvalidOperationException("حساب المخزون المختار لا يتبع المادة المحددة.");
        }

        private static decimal StockBalance(SqlConnection connection, SqlTransaction transaction, long branch, long material, long storage, long excludeEntry)
        {
            using var command = new SqlCommand(@"SELECT COALESCE(SUM(CONVERT(decimal(28,9),quitity)),0)
FROM dbo.tblStation_EntriesDetails WITH(UPDLOCK,HOLDLOCK) WHERE BranchID=@branch AND materialID=@material AND storageID=@storage AND EntryID<>@exclude", connection, transaction);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            command.Parameters.Add("@storage", SqlDbType.BigInt).Value = storage;
            command.Parameters.Add("@exclude", SqlDbType.BigInt).Value = excludeEntry;
            return Convert.ToDecimal(command.ExecuteScalar());
        }

        private static decimal AverageCost(SqlConnection connection, SqlTransaction transaction, long branch, long material, long storage, long excludeEntry)
        {
            using var command = new SqlCommand(@"SELECT CASE WHEN SUM(CONVERT(decimal(28,9),d.quitity))>0
THEN SUM(CONVERT(decimal(28,9),d.quitity)*CONVERT(decimal(28,9),d.price))/NULLIF(SUM(CONVERT(decimal(28,9),d.quitity)),0)
ELSE COALESCE((SELECT CONVERT(decimal(28,9),p.lastPrice) FROM dbo.tblMaterialsPrices p WHERE p.materialID=@material),0) END
FROM dbo.tblStation_EntriesDetails d WITH(UPDLOCK,HOLDLOCK)
WHERE d.BranchID=@branch AND d.materialID=@material AND d.storageID=@storage AND d.EntryID<>@exclude", connection, transaction);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            command.Parameters.Add("@storage", SqlDbType.BigInt).Value = storage;
            command.Parameters.Add("@exclude", SqlDbType.BigInt).Value = excludeEntry;
            object result = command.ExecuteScalar(); return result == null || result == DBNull.Value ? 0m : Convert.ToDecimal(result);
        }

        private static decimal TankBalance(SqlConnection connection, SqlTransaction transaction, long branch, long tank, long material, Guid excludeOperation)
        {
            using var command = new SqlCommand(@"SELECT COALESCE(SUM(CONVERT(decimal(28,9),m.direction)*m.quantityLiters),0)
FROM dbo.tblStation_Tanks t WITH(UPDLOCK,HOLDLOCK) LEFT JOIN dbo.tblStation_TankMovements m WITH(UPDLOCK,HOLDLOCK) ON m.tankID=t.ID AND m.BranchID=@branch AND (@operation='00000000-0000-0000-0000-000000000000' OR m.operationID IS NULL OR m.operationID<>@operation)
WHERE t.ID=@tank AND t.BranchID=@branch AND t.materialID=@material", connection, transaction);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@tank", SqlDbType.BigInt).Value = tank;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            command.Parameters.Add("@operation", SqlDbType.UniqueIdentifier).Value = excludeOperation;
            object result = command.ExecuteScalar(); return result == null || result == DBNull.Value ? 0m : Convert.ToDecimal(result);
        }

        private static (decimal Capacity, decimal Balance) TankCapacityAndBalance(SqlConnection connection, SqlTransaction transaction,
            long branch, long tank, long material, Guid excludeOperation)
        {
            using var command = new SqlCommand(@"SELECT t.capacityLiters,COALESCE(SUM(CONVERT(decimal(28,9),m.direction)*m.quantityLiters),0)
FROM dbo.tblStation_Tanks t WITH(UPDLOCK,HOLDLOCK) LEFT JOIN dbo.tblStation_TankMovements m WITH(UPDLOCK,HOLDLOCK) ON m.tankID=t.ID AND m.BranchID=@branch AND (@operation='00000000-0000-0000-0000-000000000000' OR m.operationID IS NULL OR m.operationID<>@operation)
WHERE t.ID=@tank AND t.BranchID=@branch AND t.materialID=@material GROUP BY t.capacityLiters", connection, transaction);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@tank", SqlDbType.BigInt).Value = tank;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            command.Parameters.Add("@operation", SqlDbType.UniqueIdentifier).Value = excludeOperation;
            using var reader = command.ExecuteReader();
            if (!reader.Read()) throw new InvalidOperationException("خزان الفرع الهدف غير موجود أو لا يحتوي على المادة المحددة.");
            return (reader.GetDecimal(0), reader.GetDecimal(1));
        }

        private static decimal BaseCurrencyRate(SqlConnection connection, SqlTransaction transaction, out long currency)
        {
            currency = long.TryParse(clsSettings.generalCurrencyID, NumberStyles.Integer, CultureInfo.InvariantCulture, out long configured) && configured > 0 ? configured : 1;
            using var command = new SqlCommand("SELECT ExchangePrice FROM dbo.tblCurrencies WITH(HOLDLOCK) WHERE ID=@id", connection, transaction);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = currency;
            object value = command.ExecuteScalar();
            if (value == null || value == DBNull.Value || Convert.ToDecimal(value) <= 0m)
                throw new InvalidOperationException("العملة الأساسية أو سعر صرفها غير صالح.");
            return Convert.ToDecimal(value);
        }

        private static long InsertTransfer(SqlConnection connection, SqlTransaction transaction, long owner, long source, long destination,
            StationMaterialTransferValues values, decimal cost, Guid operation)
        {
            using var command = new SqlCommand(@"INSERT " + Table + @"(DocumentNumber,DocumentDate,BranchID,SourceBranchID,DestinationBranchID,MaterialID,Quantity,UnitCost,
SourceStorageID,DestinationStorageID,SourceTankID,DestinationTankID,DriverName,DriverPhone,TruckNumber,Notes,PumpID,WorkerID,OperationID,UserID,CreatedAt,EnterTime)
VALUES(0,@date,@owner,@source,@destination,@material,@quantity,@cost,@sourceStorage,@destinationStorage,@sourceTank,@destinationTank,
@driver,@phone,@truck,@notes,@pump,@worker,@operation,@user,GETDATE(),@stamp); SELECT CONVERT(bigint,SCOPE_IDENTITY());", connection, transaction);
            Bind(command, owner, source, destination, values, cost, operation);
            return Convert.ToInt64(command.ExecuteScalar());
        }

        private static void Bind(SqlCommand command, long owner, long source, long destination, StationMaterialTransferValues values, decimal cost, Guid operation)
        {
            command.Parameters.Add("@date", SqlDbType.DateTime).Value = values.Date.Date;
            command.Parameters.Add("@owner", SqlDbType.BigInt).Value = owner;
            command.Parameters.Add("@source", SqlDbType.BigInt).Value = source;
            command.Parameters.Add("@destination", SqlDbType.BigInt).Value = destination;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = values.Material;
            command.Parameters.Add("@quantity", SqlDbType.Decimal).Value = values.Quantity;
            command.Parameters["@quantity"].Precision = 28; command.Parameters["@quantity"].Scale = 9;
            command.Parameters.Add("@cost", SqlDbType.Decimal).Value = cost;
            command.Parameters["@cost"].Precision = 28; command.Parameters["@cost"].Scale = 9;
            command.Parameters.Add("@sourceStorage", SqlDbType.BigInt).Value = values.SourceStorage;
            command.Parameters.Add("@destinationStorage", SqlDbType.BigInt).Value = values.DestinationStorage;
            command.Parameters.Add("@sourceTank", SqlDbType.BigInt).Value = values.SourceTank;
            command.Parameters.Add("@destinationTank", SqlDbType.BigInt).Value = values.DestinationTank;
            command.Parameters.Add("@driver", SqlDbType.NVarChar, 150).Value = (object)values.DriverName ?? "";
            command.Parameters.Add("@phone", SqlDbType.NVarChar, 50).Value = (object)values.DriverPhone ?? "";
            command.Parameters.Add("@truck", SqlDbType.NVarChar, 50).Value = (object)values.TruckNumber ?? "";
            command.Parameters.Add("@notes", SqlDbType.NVarChar, -1).Value = (object)values.Notes ?? "";
            command.Parameters.Add("@pump", SqlDbType.BigInt).Value = values.Pump > 0 ? (object)values.Pump : DBNull.Value;
            command.Parameters.Add("@worker", SqlDbType.BigInt).Value = values.Worker > 0 ? (object)values.Worker : DBNull.Value;
            command.Parameters.Add("@operation", SqlDbType.UniqueIdentifier).Value = operation;
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = User;
            command.Parameters.Add("@stamp", SqlDbType.VarChar, 50).Value = BusinessDate.SqlTimestamp(DateTime.Now);
        }

        private static long AddEntry(SqlConnection connection, SqlTransaction transaction, string document, long branch, long transfer,
            DateTime date, string notes)
        {
            using var command = new SqlCommand(@"INSERT dbo.tblEntries(EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear,BranchID)
VALUES(@id,@id,@document,@id,@date,@notes,@user,1,0,@stamp,YEAR(@date),@branch); SELECT CONVERT(bigint,SCOPE_IDENTITY());", connection, transaction);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = transfer;
            command.Parameters.Add("@document", SqlDbType.NVarChar, 50).Value = document;
            command.Parameters.Add("@date", SqlDbType.DateTime).Value = date.Date;
            command.Parameters.Add("@notes", SqlDbType.NVarChar, -1).Value = notes ?? "";
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = User;
            command.Parameters.Add("@stamp", SqlDbType.VarChar, 50).Value = BusinessDate.SqlTimestamp(DateTime.Now);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            return Convert.ToInt64(command.ExecuteScalar());
        }

        private static void RewriteEntry(SqlConnection connection, SqlTransaction transaction, long entry, long id, long branch,
            string document, DateTime date, string notes)
        {
            using (new BranchContext(connection, transaction, branch))
            using (var command = new SqlCommand(@"UPDATE dbo.tblEntries SET EntryNumber=@id,DocNumber=@id,DocType=@document,DocID=@id,
TheDate=@date,Notes=@notes,UserID=@user,EnterTime=@stamp,TheYear=YEAR(@date),BranchID=@branch WHERE ID=@entry AND BranchID=@branch", connection, transaction))
            {
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
                command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
                command.Parameters.Add("@document", SqlDbType.NVarChar, 50).Value = document;
                command.Parameters.Add("@date", SqlDbType.DateTime).Value = date.Date;
                command.Parameters.Add("@notes", SqlDbType.NVarChar, -1).Value = notes ?? "";
                command.Parameters.Add("@user", SqlDbType.BigInt).Value = User;
                command.Parameters.Add("@stamp", SqlDbType.VarChar, 50).Value = BusinessDate.SqlTimestamp(DateTime.Now);
                command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
                if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException(Conflict);
            }
        }

        private static void ReplaceAccountingDetails(SqlConnection connection, SqlTransaction transaction, long issue, long supply,
            long source, long destination, long sourceAccount, long destinationAccount, long sourceStorage, long destinationStorage,
            decimal amount, decimal equivalent, long currency, string notes)
        {
            DeleteAccountingDetails(connection, transaction, issue, source);
            DeleteAccountingDetails(connection, transaction, supply, destination);
            AddAccountingDetail(connection, transaction, issue, destinationAccount, source, -amount, -equivalent, currency, notes);
            AddAccountingDetail(connection, transaction, issue, sourceStorage, source, amount, equivalent, currency, notes);
            AddAccountingDetail(connection, transaction, supply, sourceAccount, destination, amount, equivalent, currency, notes);
            AddAccountingDetail(connection, transaction, supply, destinationStorage, destination, -amount, -equivalent, currency, notes);
        }

        private static void AddAccountingDetail(SqlConnection connection, SqlTransaction transaction, long entry, long account, long branch,
            decimal amount, decimal equivalent, long currency, string notes)
        {
            using var command = new SqlCommand(@"INSERT dbo.tblEntriesDetails(ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime,BranchID)
VALUES(@entry,@amount,@currency,@equivalent,@account,@notes,0,@user,@stamp,@branch)", connection, transaction);
            command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
            command.Parameters.Add("@amount", SqlDbType.Float).Value = (double)amount;
            command.Parameters.Add("@currency", SqlDbType.BigInt).Value = currency;
            command.Parameters.Add("@equivalent", SqlDbType.Float).Value = (double)equivalent;
            command.Parameters.Add("@account", SqlDbType.BigInt).Value = account;
            command.Parameters.Add("@notes", SqlDbType.NVarChar, -1).Value = "تحويل مشتقات بين الفروع " + (notes ?? "");
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = User;
            command.Parameters.Add("@stamp", SqlDbType.VarChar, 50).Value = BusinessDate.SqlTimestamp(DateTime.Now);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.ExecuteNonQuery();
        }

        private static void DeleteAccountingDetails(SqlConnection connection, SqlTransaction transaction, long entry, long branch)
        {
            using (new BranchContext(connection, transaction, branch))
            using (var command = new SqlCommand("DELETE dbo.tblEntriesDetails WHERE ParentID=@entry AND BranchID=@branch", connection, transaction))
            {
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
                command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
                command.ExecuteNonQuery();
            }
        }

        private static void ReplaceStockDetails(SqlConnection connection, SqlTransaction transaction, long issue, long supply,
            long source, long destination, long material, long sourceStorage, long destinationStorage, decimal quantity, decimal cost)
        {
            DeleteStockDetails(connection, transaction, issue, source);
            DeleteStockDetails(connection, transaction, supply, destination);
            AddStockDetail(connection, transaction, issue, source, material, sourceStorage, -quantity, cost);
            AddStockDetail(connection, transaction, supply, destination, material, destinationStorage, quantity, cost);
        }

        private static void AddStockDetail(SqlConnection connection, SqlTransaction transaction, long entry, long branch, long material,
            long storage, decimal quantity, decimal cost)
        {
            using var command = new SqlCommand(@"INSERT dbo.tblStation_EntriesDetails(materialID,storageID,quitity,price,EntryID,BranchID)
VALUES(@material,@storage,@quantity,@price,@entry,@branch)", connection, transaction);
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            command.Parameters.Add("@storage", SqlDbType.BigInt).Value = storage;
            command.Parameters.Add("@quantity", SqlDbType.Float).Value = (double)quantity;
            command.Parameters.Add("@price", SqlDbType.Float).Value = (double)cost;
            command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.ExecuteNonQuery();
        }

        private static void DeleteStockDetails(SqlConnection connection, SqlTransaction transaction, long entry, long branch)
        {
            using (new BranchContext(connection, transaction, branch))
            using (var command = new SqlCommand("DELETE dbo.tblStation_EntriesDetails WHERE EntryID=@entry AND BranchID=@branch", connection, transaction))
            {
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
                command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
                command.ExecuteNonQuery();
            }
        }

        private static void ReplaceTankMovements(SqlConnection connection, SqlTransaction transaction, Guid operation, long source,
            long destination, StationMaterialTransferValues values, long transfer)
        {
            DeleteTankMovements(connection, transaction, operation, source, destination);
            AddTankMovement(connection, transaction, values.SourceTank, values.Material, -1, values.Quantity, values.Date, operation, source,
                "صرف كمية بين الفروع", transfer, values.Notes);
            AddTankMovement(connection, transaction, values.DestinationTank, values.Material, 1, values.Quantity, values.Date, operation, destination,
                "توريد كمية بين الفروع", transfer, values.Notes);
        }

        private static void AddTankMovement(SqlConnection connection, SqlTransaction transaction, long tank, long material, short direction,
            decimal quantity, DateTime date, Guid operation, long branch, string method, long transfer, string notes)
        {
            using var command = new SqlCommand(@"INSERT dbo.tblStation_TankMovements(tankID,materialID,direction,quantityLiters,movementDate,movementMethod,relatedTankID,operationID,userID,notes,BranchID)
VALUES(@tank,@material,@direction,@quantity,@date,@method,NULL,@operation,@user,@notes,@branch)", connection, transaction);
            command.Parameters.Add("@tank", SqlDbType.BigInt).Value = tank;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            command.Parameters.Add("@direction", SqlDbType.SmallInt).Value = direction;
            command.Parameters.Add("@quantity", SqlDbType.Decimal).Value = quantity;
            command.Parameters["@quantity"].Precision = 28; command.Parameters["@quantity"].Scale = 9;
            command.Parameters.Add("@date", SqlDbType.DateTime2).Value = date.Date;
            command.Parameters.Add("@method", SqlDbType.NVarChar, 100).Value = method;
            command.Parameters.Add("@operation", SqlDbType.UniqueIdentifier).Value = operation;
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = User;
            command.Parameters.Add("@notes", SqlDbType.NVarChar, 250).Value = ("رقم التحويل " + transfer.ToString(CultureInfo.InvariantCulture) + " " + (notes ?? "")).Substring(0, Math.Min(250, ("رقم التحويل " + transfer.ToString(CultureInfo.InvariantCulture) + " " + (notes ?? "")).Length));
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.ExecuteNonQuery();
        }

        private static void DeleteTankMovements(SqlConnection connection, SqlTransaction transaction, Guid operation, long source, long destination)
        {
            foreach (long branch in new[] { source, destination }.Distinct())
                using (new BranchContext(connection, transaction, branch))
                using (var command = new SqlCommand("DELETE dbo.tblStation_TankMovements WHERE operationID=@operation AND BranchID=@branch", connection, transaction))
                {
                    command.Parameters.Add("@operation", SqlDbType.UniqueIdentifier).Value = operation;
                    command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
                    command.ExecuteNonQuery();
                }
        }

        private static decimal RemovePumpReading(SqlConnection connection, SqlTransaction transaction, DataRow before,
            long transfer, long source, long candidatePump, long material)
        {
            decimal previous = candidatePump > 0 ? LatestPumpRead(connection, transaction, source, candidatePump, material, transfer) : 0m;
            if (before == null) return previous;
            long oldPump = ReadLong(before, "PumpID");
            using var old = new SqlCommand("SELECT PumpID,MaterialID,PreviousRead FROM dbo.tblStation_BranchMaterialPumpReadings WITH(UPDLOCK,HOLDLOCK) WHERE TransferID=@id", connection, transaction);
            old.Parameters.Add("@id", SqlDbType.BigInt).Value = transfer;
            using var reader = old.ExecuteReader();
            if (reader.Read() && oldPump > 0)
            {
                decimal oldRead = reader.GetDecimal(2);
                reader.Close();
                if (oldPump != candidatePump || candidatePump <= 0) SetPumpReading(connection, transaction, source, oldPump, oldRead);
                if (candidatePump == oldPump && candidatePump > 0) previous = oldRead;
                DeletePumpReading(connection, transaction, source, transfer);
            }
            else reader.Close();
            return previous;
        }

        private static void AddPumpReading(SqlConnection connection, SqlTransaction transaction, long transfer,
            long issueEntry, long source, StationMaterialTransferValues values, decimal previous)
        {
            if (values.Pump <= 0) return;
            EnsurePumpWorker(connection, transaction, source, values.Material, values.Pump, values.Worker);
            decimal current = previous + values.Quantity;
            if (decimal.Round(current, 3) != current) throw new InvalidOperationException("قراءة المضخة تتجاوز دقة ثلاث منازل عشرية.");
            using (new TransferContext(connection, transaction, clsSettings.BranchID, transfer, 0x42584D54))
            using (var command = new SqlCommand(@"INSERT dbo.tblStation_BranchMaterialPumpReadings(TransferID,EntryID,PumpID,MaterialID,WorkerID,PreviousRead,CurrentRead,BranchID,CreatedAt)
VALUES(@transfer,@entry,@pump,@material,@worker,@previous,@current,@branch,GETDATE())", connection, transaction))
            {
                command.Parameters.Add("@transfer", SqlDbType.BigInt).Value = transfer;
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = issueEntry;
                command.Parameters.Add("@pump", SqlDbType.BigInt).Value = values.Pump;
                command.Parameters.Add("@material", SqlDbType.BigInt).Value = values.Material;
                command.Parameters.Add("@worker", SqlDbType.BigInt).Value = values.Worker;
                command.Parameters.Add("@previous", SqlDbType.Decimal).Value = previous;
                command.Parameters.Add("@current", SqlDbType.Decimal).Value = current;
                command.Parameters.Add("@branch", SqlDbType.BigInt).Value = source;
                command.ExecuteNonQuery();
            }
            SetPumpReading(connection, transaction, source, values.Pump, current);
        }

        private static void EnsurePumpWorker(SqlConnection connection, SqlTransaction transaction, long branch, long material, long pump, long worker)
        {
            using var command = new SqlCommand(@"SELECT COUNT(*) FROM dbo.tblPumps p JOIN dbo.tblWorkersMaterials wm ON wm.pumpID=p.ID
JOIN dbo.tblWorkers w ON w.ID=wm.workerID WHERE p.ID=@pump AND p.materialID=@material AND p.BranchID=@branch
AND wm.workerID=@worker AND wm.BranchID=@branch AND w.BranchID=@branch", connection, transaction);
            command.Parameters.Add("@pump", SqlDbType.BigInt).Value = pump;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@worker", SqlDbType.BigInt).Value = worker;
            if (Convert.ToInt32(command.ExecuteScalar()) != 1) throw new InvalidOperationException("المضخة أو العامل لا يتبعان الفرع المصدر أو المادة المحددة.");
        }

        private static decimal LatestPumpRead(SqlConnection connection, SqlTransaction transaction, long branch, long pump, long material, long excludeTransfer)
        {
            using var command = new SqlCommand(@"SELECT COALESCE((SELECT TOP(1) x.currentRead FROM (
SELECT e.ID AS EntryID,CONVERT(decimal(18,3),d.currentRead) AS currentRead
FROM dbo.tblStation_DailySalse d JOIN dbo.tblStation_Entries se ON se.ID=d.st_EntryID JOIN dbo.tblEntries e ON e.ID=se.entryID
WHERE d.pumpID=@pump AND d.materialID=@material AND e.BranchID=@branch
UNION ALL
SELECT r.EntryID,r.CurrentRead FROM dbo.tblStation_BranchMaterialPumpReadings r
WHERE r.PumpID=@pump AND r.MaterialID=@material AND r.BranchID=@branch AND r.TransferID<>@exclude
) x ORDER BY x.EntryID DESC), (SELECT CONVERT(decimal(18,3),p.currentRead) FROM dbo.tblPumps p WHERE p.ID=@pump AND p.BranchID=@branch),0)", connection, transaction);
            command.Parameters.Add("@pump", SqlDbType.BigInt).Value = pump;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = material;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            command.Parameters.Add("@exclude", SqlDbType.BigInt).Value = excludeTransfer;
            return Convert.ToDecimal(command.ExecuteScalar());
        }

        private static void EnsureNoLaterPumpMovement(SqlConnection connection, SqlTransaction transaction, DataRow row, long candidatePump)
        {
            long transfer = ReadLong(row, "ID"), issue = ReadLong(row, "IssueEntryID"), oldPump = ReadLong(row, "PumpID");
            long source = ReadLong(row, "SourceBranchID");
            foreach (long pump in new[] { oldPump, candidatePump }.Where(value => value > 0).Distinct())
            {
                using var command = new SqlCommand(@"SELECT CASE WHEN EXISTS(
SELECT 1 FROM dbo.tblStation_DailySalse d JOIN dbo.tblStation_Entries s ON s.ID=d.st_EntryID
WHERE d.pumpID=@pump AND d.materialID=@material AND s.entryID>@entry AND s.BranchID=@branch)
OR EXISTS(SELECT 1 FROM dbo.tblStation_BranchMaterialPumpReadings r WHERE r.PumpID=@pump AND r.MaterialID=@material AND r.EntryID>@entry AND r.BranchID=@branch AND r.TransferID<>@transfer)
THEN 1 ELSE 0 END", connection, transaction);
                command.Parameters.Add("@pump", SqlDbType.BigInt).Value = pump;
                command.Parameters.Add("@material", SqlDbType.BigInt).Value = ReadLong(row, "MaterialID");
                command.Parameters.Add("@entry", SqlDbType.BigInt).Value = issue;
                command.Parameters.Add("@branch", SqlDbType.BigInt).Value = source;
                command.Parameters.Add("@transfer", SqlDbType.BigInt).Value = transfer;
                if (Convert.ToInt32(command.ExecuteScalar()) != 0)
                    throw new InvalidOperationException("توجد حركة لاحقة على المضخة. لا يمكن تعديل أو حذف هذا التحويل قبل معالجة الحركات اللاحقة.");
            }
        }

        private static void SetPumpReading(SqlConnection connection, SqlTransaction transaction, long branch, long pump, decimal reading)
        {
            using (new BranchContext(connection, transaction, branch))
            using (var command = new SqlCommand("UPDATE dbo.tblPumps SET currentRead=@read WHERE ID=@pump AND BranchID=@branch", connection, transaction))
            {
                command.Parameters.Add("@read", SqlDbType.Decimal).Value = reading;
                command.Parameters["@read"].Precision = 18; command.Parameters["@read"].Scale = 3;
                command.Parameters.Add("@pump", SqlDbType.BigInt).Value = pump;
                command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
                if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("تعذر تحديث قراءة المضخة في الفرع المصدر.");
            }
        }

        private static void DeletePumpReading(SqlConnection connection, SqlTransaction transaction, long branch, long transfer)
        {
            using (new TransferContext(connection, transaction, clsSettings.BranchID, transfer, 0x42584D54))
            using (var command = new SqlCommand("DELETE dbo.tblStation_BranchMaterialPumpReadings WHERE TransferID=@transfer AND BranchID=@branch", connection, transaction))
            {
                command.Parameters.Add("@transfer", SqlDbType.BigInt).Value = transfer;
                command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
                command.ExecuteNonQuery();
            }
        }

        private static void UpdateTransfer(SqlConnection connection, SqlTransaction transaction, long id, long owner,
            StationMaterialTransferValues values, decimal cost, Guid operation, long issue, long supply)
        {
            using var command = new SqlCommand(@"UPDATE " + Table + @" SET DocumentNumber=@id,DocumentDate=@date,SourceBranchID=@source,
DestinationBranchID=@destination,MaterialID=@material,Quantity=@quantity,UnitCost=@cost,SourceStorageID=@sourceStorage,
DestinationStorageID=@destinationStorage,SourceTankID=@sourceTank,DestinationTankID=@destinationTank,DriverName=@driver,
DriverPhone=@phone,TruckNumber=@truck,Notes=@notes,PumpID=@pump,WorkerID=@worker,IssueEntryID=@issue,SupplyEntryID=@supply,
OperationID=@operation,UserID=@user,EnterTime=@stamp WHERE ID=@id AND BranchID=@owner", connection, transaction);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
            command.Parameters.Add("@owner", SqlDbType.BigInt).Value = owner;
            command.Parameters.Add("@source", SqlDbType.BigInt).Value = values.ReceivingScreen ? values.CounterpartBranch : owner;
            command.Parameters.Add("@destination", SqlDbType.BigInt).Value = values.ReceivingScreen ? owner : values.CounterpartBranch;
            command.Parameters.Add("@material", SqlDbType.BigInt).Value = values.Material;
            command.Parameters.Add("@quantity", SqlDbType.Decimal).Value = values.Quantity;
            command.Parameters["@quantity"].Precision = 28; command.Parameters["@quantity"].Scale = 9;
            command.Parameters.Add("@cost", SqlDbType.Decimal).Value = cost;
            command.Parameters["@cost"].Precision = 28; command.Parameters["@cost"].Scale = 9;
            command.Parameters.Add("@sourceStorage", SqlDbType.BigInt).Value = values.SourceStorage;
            command.Parameters.Add("@destinationStorage", SqlDbType.BigInt).Value = values.DestinationStorage;
            command.Parameters.Add("@sourceTank", SqlDbType.BigInt).Value = values.SourceTank;
            command.Parameters.Add("@destinationTank", SqlDbType.BigInt).Value = values.DestinationTank;
            command.Parameters.Add("@driver", SqlDbType.NVarChar, 150).Value = (object)values.DriverName ?? "";
            command.Parameters.Add("@phone", SqlDbType.NVarChar, 50).Value = (object)values.DriverPhone ?? "";
            command.Parameters.Add("@truck", SqlDbType.NVarChar, 50).Value = (object)values.TruckNumber ?? "";
            command.Parameters.Add("@notes", SqlDbType.NVarChar, -1).Value = (object)values.Notes ?? "";
            command.Parameters.Add("@pump", SqlDbType.BigInt).Value = values.Pump > 0 ? (object)values.Pump : DBNull.Value;
            command.Parameters.Add("@worker", SqlDbType.BigInt).Value = values.Worker > 0 ? (object)values.Worker : DBNull.Value;
            command.Parameters.Add("@issue", SqlDbType.BigInt).Value = issue;
            command.Parameters.Add("@supply", SqlDbType.BigInt).Value = supply;
            command.Parameters.Add("@operation", SqlDbType.UniqueIdentifier).Value = operation;
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = User;
            command.Parameters.Add("@stamp", SqlDbType.VarChar, 50).Value = BusinessDate.SqlTimestamp(DateTime.Now);
            if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException(Conflict);
        }

        private static void CheckExisting(SqlConnection connection, SqlTransaction transaction, DataRow row)
        {
            long id = ReadLong(row, "ID"), source = ReadLong(row, "SourceBranchID"), destination = ReadLong(row, "DestinationBranchID");
            long issue = ReadLong(row, "IssueEntryID"), supply = ReadLong(row, "SupplyEntryID");
            using var command = new SqlCommand(@"SELECT COUNT(*) FROM dbo.tblEntries WITH(UPDLOCK,HOLDLOCK) WHERE DocID=@id AND
((ID=@issue AND BranchID=@source AND DocType=N'صرف كمية بين الفروع') OR (ID=@supply AND BranchID=@destination AND DocType=N'توريد كمية بين الفروع'));
SELECT ParentID,COUNT(*),SUM(CASE WHEN Amount<0 THEN 1 ELSE 0 END),SUM(CASE WHEN Amount>0 THEN 1 ELSE 0 END),MIN(BranchID),MAX(BranchID)
FROM dbo.tblEntriesDetails WITH(UPDLOCK,HOLDLOCK) WHERE ParentID IN(@issue,@supply) GROUP BY ParentID;
SELECT EntryID,materialID,storageID,quitity,price,BranchID FROM dbo.tblStation_EntriesDetails WITH(UPDLOCK,HOLDLOCK) WHERE EntryID IN(@issue,@supply);
SELECT COUNT(*) FROM dbo.tblStation_TankMovements WITH(UPDLOCK,HOLDLOCK) WHERE operationID=@operation;
SELECT COUNT(*) FROM dbo.tblStation_BranchMaterialPumpReadings WITH(UPDLOCK,HOLDLOCK) WHERE TransferID=@id;", connection, transaction);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
            command.Parameters.Add("@issue", SqlDbType.BigInt).Value = issue;
            command.Parameters.Add("@supply", SqlDbType.BigInt).Value = supply;
            command.Parameters.Add("@source", SqlDbType.BigInt).Value = source;
            command.Parameters.Add("@destination", SqlDbType.BigInt).Value = destination;
            command.Parameters.Add("@operation", SqlDbType.UniqueIdentifier).Value = row["OperationID"];
            using var reader = command.ExecuteReader();
            if (!reader.Read() || reader.GetInt32(0) != 2) throw new InvalidOperationException(Conflict);
            reader.NextResult(); int accounts = 0;
            while (reader.Read())
            {
                if (reader.GetInt32(1) != 2 || reader.GetInt32(2) != 1 || reader.GetInt32(3) != 1 ||
                    reader.IsDBNull(4) || reader.IsDBNull(5)) throw new InvalidOperationException(Conflict);
                accounts++;
            }
            if (accounts != 2) throw new InvalidOperationException(Conflict);
            reader.NextResult(); int stocks = 0;
            while (reader.Read()) stocks++;
            if (stocks != 2) throw new InvalidOperationException(Conflict);
            reader.NextResult(); if (!reader.Read() || reader.GetInt32(0) != 2) throw new InvalidOperationException(Conflict);
            reader.NextResult();
            if (!reader.Read() || reader.GetInt32(0) != (ReadLong(row, "PumpID") > 0 ? 1 : 0))
                throw new InvalidOperationException(Conflict);
        }

        private static void DeleteEntry(SqlConnection connection, SqlTransaction transaction, long entry, long branch)
        {
            using (var details = new SqlCommand("DELETE dbo.tblEntriesDetails WHERE ParentID=@entry AND BranchID=@branch", connection, transaction))
            {
                details.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
                details.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
                details.ExecuteNonQuery();
            }
            using var command = new SqlCommand("DELETE dbo.tblEntries WHERE ID=@entry AND BranchID=@branch", connection, transaction);
            command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entry;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branch;
            if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException(Conflict);
        }

        private static long ReadLong(DataRow row, string column) => row == null || !row.Table.Columns.Contains(column) || row.IsNull(column) ? 0 : Convert.ToInt64(row[column], CultureInfo.InvariantCulture);
        private static decimal ReadDecimal(DataRow row, string column) => row == null || !row.Table.Columns.Contains(column) || row.IsNull(column) ? 0m : Convert.ToDecimal(row[column], CultureInfo.InvariantCulture);

        private sealed class BranchContext : IDisposable
        {
            private readonly SqlConnection connection;
            private readonly SqlTransaction transaction;
            private readonly byte[] previous;
            internal BranchContext(SqlConnection connection, SqlTransaction transaction, long branch)
            {
                this.connection = connection; this.transaction = transaction;
                using (var read = new SqlCommand("SELECT CONTEXT_INFO()", connection, transaction)) previous = (byte[])read.ExecuteScalar();
                long.TryParse(clsSettings.userID, NumberStyles.Integer, CultureInfo.InvariantCulture, out long user);
                using var set = new SqlCommand("SET CONTEXT_INFO 0x50545842" + branch.ToString("X16", CultureInfo.InvariantCulture) + "00000000" + user.ToString("X16", CultureInfo.InvariantCulture), connection, transaction);
                set.ExecuteNonQuery();
            }
            public void Dispose()
            {
                try
                {
                    using var restore = new SqlCommand("SET CONTEXT_INFO @value", connection, transaction);
                    restore.Parameters.Add("@value", SqlDbType.VarBinary, 128).Value = previous ?? new byte[0];
                    restore.ExecuteNonQuery();
                }
                catch { }
            }
        }

        private sealed class TransferContext : IDisposable
        {
            private readonly SqlConnection connection;
            private readonly SqlTransaction transaction;
            private readonly byte[] previous;
            internal TransferContext(SqlConnection connection, SqlTransaction transaction, long owner, long transfer, int marker)
            {
                this.connection = connection; this.transaction = transaction;
                using (var read = new SqlCommand("SELECT CONTEXT_INFO()", connection, transaction)) previous = (byte[])read.ExecuteScalar();
                long.TryParse(clsSettings.userID, NumberStyles.Integer, CultureInfo.InvariantCulture, out long user);
                string context = "0x50545842" + owner.ToString("X16", CultureInfo.InvariantCulture) + marker.ToString("X8", CultureInfo.InvariantCulture) + transfer.ToString("X16", CultureInfo.InvariantCulture) + user.ToString("X16", CultureInfo.InvariantCulture);
                using var set = new SqlCommand("SET CONTEXT_INFO " + context, connection, transaction);
                set.ExecuteNonQuery();
            }
            public void Dispose()
            {
                try
                {
                    using var restore = new SqlCommand("SET CONTEXT_INFO @value", connection, transaction);
                    restore.Parameters.Add("@value", SqlDbType.VarBinary, 128).Value = previous ?? new byte[0];
                    restore.ExecuteNonQuery();
                }
                catch { }
            }
        }
    }
}
