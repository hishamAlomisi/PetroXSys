using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using dataAcess;

namespace Station_System.PL
{
	internal static class TankRepository
	{
		private sealed class TransferTank
		{
			public long MaterialId;

			public decimal CapacityLiters;

			public decimal AvailableLiters;
		}

		private const int QueryTimeout = 30;

		private const decimal MaximumLiters = 999999999999999.999m;

		internal const string CreateSchemaSql = "\nSET XACT_ABORT ON;\nDECLARE @lockResult int;\nEXEC @lockResult = sys.sp_getapplock\n    @Resource = N'Station_System.tblStation_Tanks.schema',\n    @LockMode = N'Exclusive', @LockOwner = N'Transaction', @LockTimeout = 10000;\nIF @lockResult < 0\nBEGIN\n    RAISERROR(N'تعذر تهيئة جدول الخزانات؛ أعد المحاولة.', 16, 1);\n    RETURN;\nEND;\nIF OBJECT_ID(N'dbo.tblStation_Tanks', N'U') IS NULL\nBEGIN\n    CREATE TABLE dbo.tblStation_Tanks\n    (\n        id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblStation_Tanks PRIMARY KEY,\n        tankName nvarchar(150) NOT NULL,\n        materialID bigint NOT NULL,\n        capacityLiters decimal(18,3) NOT NULL,\n        availableLiters decimal(18,3) NOT NULL,\n        CreatedAt datetime NOT NULL CONSTRAINT DF_tblStation_Tanks_CreatedAt DEFAULT (GETDATE()),\n        UpdatedAt datetime NOT NULL CONSTRAINT DF_tblStation_Tanks_UpdatedAt DEFAULT (GETDATE()),\n        CONSTRAINT UQ_tblStation_Tanks_tankName UNIQUE (tankName),\n        CONSTRAINT FK_tblStation_Tanks_tblMaterials FOREIGN KEY (materialID) REFERENCES dbo.tblMaterials(id),\n        CONSTRAINT CK_tblStation_Tanks_tankName CHECK (LEN(LTRIM(RTRIM(tankName))) > 0),\n        CONSTRAINT CK_tblStation_Tanks_capacityLiters CHECK (capacityLiters > 0),\n        CONSTRAINT CK_tblStation_Tanks_availableLiters CHECK (availableLiters >= 0 AND availableLiters <= capacityLiters)\n    );\nEND;\nIF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.tblStation_Tanks') AND name=N'UX_tblStation_Tanks_id_material')\n    CREATE UNIQUE INDEX UX_tblStation_Tanks_id_material ON dbo.tblStation_Tanks(id,materialID);\nIF OBJECT_ID(N'dbo.tblStation_TankMovements', N'U') IS NULL\nBEGIN\n    CREATE TABLE dbo.tblStation_TankMovements\n    (\n        id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblStation_TankMovements PRIMARY KEY,\n        tankID bigint NOT NULL,\n        materialID bigint NOT NULL,\n        direction smallint NOT NULL,\n        quantityLiters decimal(18,3) NOT NULL,\n        movementDate datetime2(3) NOT NULL CONSTRAINT DF_tblStation_TankMovements_date DEFAULT(GETDATE()),\n        movementMethod nvarchar(100) NOT NULL,\n        relatedTankID bigint NULL,\n        operationID uniqueidentifier NULL,\n        userID bigint NULL,\n        notes nvarchar(250) NULL,\n        CONSTRAINT FK_tblStation_TankMovements_tankMaterial FOREIGN KEY(tankID,materialID) REFERENCES dbo.tblStation_Tanks(id,materialID),\n        CONSTRAINT FK_tblStation_TankMovements_relatedTank FOREIGN KEY(relatedTankID) REFERENCES dbo.tblStation_Tanks(id),\n        CONSTRAINT FK_tblStation_TankMovements_material FOREIGN KEY(materialID) REFERENCES dbo.tblMaterials(id),\n        CONSTRAINT CK_tblStation_TankMovements_direction CHECK(direction IN (-1,1)),\n        CONSTRAINT CK_tblStation_TankMovements_quantity CHECK(quantityLiters>0),\n        CONSTRAINT CK_tblStation_TankMovements_method CHECK(LEN(LTRIM(RTRIM(movementMethod)))>0)\n    );\n    CREATE INDEX IX_tblStation_TankMovements_tankDate ON dbo.tblStation_TankMovements(tankID,movementDate,id)\n        INCLUDE(materialID,direction,quantityLiters,movementMethod);\n    CREATE UNIQUE INDEX UX_tblStation_TankMovements_operation ON dbo.tblStation_TankMovements(operationID,tankID)\n        WHERE operationID IS NOT NULL;\n    -- Existing quantities form a baseline on migration day; old transfer history is not invented.\n    INSERT INTO dbo.tblStation_TankMovements(tankID,materialID,direction,quantityLiters,movementDate,movementMethod,notes)\n        SELECT id,materialID,1,availableLiters,GETDATE(),N'رصيد افتتاحي',N'رصيد الخزان عند تهيئة سجل الحركات'\n        FROM dbo.tblStation_Tanks WITH(UPDLOCK,HOLDLOCK) WHERE availableLiters>0;\nEND;";

		internal const string MaterialStockSql = "\nSELECT CAST(COALESCE(s.Liters,0)+COALESCE(a.Liters,0) AS decimal(18,3)) AS availableLiters\nFROM dbo.tblMaterials m\nOUTER APPLY\n(\n    SELECT SUM(ed.quitity) AS Liters\n    FROM dbo.tblStation_EntriesDetails ed\n    INNER JOIN dbo.tblEntries en ON en.id=ed.entryID\n    WHERE ed.materialID=m.id AND en.theDate<=@asOfDate\n) s\nOUTER APPLY\n(\n    SELECT SUM(inS.quantity) AS Liters\n    FROM dbo.tblAmanatStore inS\n    INNER JOIN dbo.tblAccounts ac ON ac.id=inS.accountID\n    WHERE inS.materialID=m.id AND inS.theDate<=@asOfDate\n) a\nWHERE m.id=@materialId";

		public static void EnsureSchema()
		{
			using (SqlConnection connection = OpenConnection())
			{
				EnsureSchema(connection);
			}
		}

		public static DataTable LoadMaterials()
		{
			using (SqlConnection connection = OpenConnection())
			{
				return Read(connection, "SELECT id,materialName FROM dbo.tblMaterials ORDER BY materialName,id");
			}
		}

		public static decimal LoadMaterialStockLiters(long materialId)
		{
			if (materialId <= 0)
			{
				throw new ArgumentException("اختر المادة أولا\u064b.", "materialId");
			}
			using (SqlConnection sqlConnection = OpenConnection())
			{
				using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
				{
					sqlCommand.CommandTimeout = 30;
					sqlCommand.CommandText = "\nSELECT CAST(COALESCE(s.Liters,0)+COALESCE(a.Liters,0) AS decimal(18,3)) AS availableLiters\nFROM dbo.tblMaterials m\nOUTER APPLY\n(\n    SELECT SUM(ed.quitity) AS Liters\n    FROM dbo.tblStation_EntriesDetails ed\n    INNER JOIN dbo.tblEntries en ON en.id=ed.entryID\n    WHERE ed.materialID=m.id AND en.theDate<=@asOfDate\n) s\nOUTER APPLY\n(\n    SELECT SUM(inS.quantity) AS Liters\n    FROM dbo.tblAmanatStore inS\n    INNER JOIN dbo.tblAccounts ac ON ac.id=inS.accountID\n    WHERE inS.materialID=m.id AND inS.theDate<=@asOfDate\n) a\nWHERE m.id=@materialId";
					sqlCommand.CommandText = dataAcess.BranchDatabase.ScopeRead(sqlCommand.CommandText);
					sqlCommand.Parameters.Add("@materialId", SqlDbType.BigInt).Value = materialId;
					sqlCommand.Parameters.Add("@asOfDate", SqlDbType.DateTime).Value = DateTime.Today;
					object obj = sqlCommand.ExecuteScalar();
					if (obj == null || obj == DBNull.Value)
					{
						throw new InvalidOperationException("لم تعد المادة موجودة. حد\u0651ث قائمة المواد.");
					}
					return Convert.ToDecimal(obj, CultureInfo.InvariantCulture);
				}
			}
		}

		public static DataTable LoadTanks()
		{
			using (SqlConnection connection = OpenConnection())
			{
				EnsureSchema(connection);
				return Read(connection, "SELECT t.id,t.tankName,t.materialID,m.materialName,t.capacityLiters,\n                    CAST(ISNULL(b.balance,0) AS decimal(18,3)) AS availableLiters\n                    FROM dbo.tblStation_Tanks t INNER JOIN dbo.tblMaterials m ON m.id=t.materialID\n                    LEFT JOIN (SELECT tankID,SUM(direction*quantityLiters) AS balance\n                        FROM dbo.tblStation_TankMovements GROUP BY tankID) b ON b.tankID=t.id\n                    ORDER BY t.tankName,t.id");
			}
		}

		public static long Save(long id, string tankName, long materialId, decimal capacityLiters, decimal availableLiters)
		{
			return SaveCore(id, tankName, materialId, capacityLiters, availableLiters, null);
		}

		public static long SaveFromSnapshot(long id, string tankName, long materialId, decimal capacityLiters, decimal availableLiters, decimal expectedAvailableLiters)
		{
			return SaveCore(id, tankName, materialId, capacityLiters, availableLiters, expectedAvailableLiters);
		}

		private static long SaveCore(long id, string tankName, long materialId, decimal capacityLiters, decimal availableLiters, decimal? expectedAvailableLiters)
		{
			tankName = (tankName ?? "").Trim();
			if (id < 0)
			{
				throw new ArgumentException("رقم الخزان غير صالح.", "id");
			}
			if (tankName.Length == 0 || tankName.Length > 150)
			{
				throw new ArgumentException("اكتب اسم الخزان، بحد أقصى 150 حرف\u064bا.", "tankName");
			}
			if (materialId <= 0)
			{
				throw new ArgumentException("اختر نوع المادة.", "materialId");
			}
			if (capacityLiters <= 0m || capacityLiters > 999999999999999.999m)
			{
				throw new ArgumentException("سعة الخزان يجب أن تكون أكبر من صفر وضمن الحد المسموح.", "capacityLiters");
			}
			if (availableLiters < 0m || availableLiters > capacityLiters)
			{
				throw new ArgumentException("الكمية المتوفرة يجب ألا تكون سالبة أو أكبر من سعة الخزان.", "availableLiters");
			}
			if (decimal.Round(capacityLiters, 3) != capacityLiters || decimal.Round(availableLiters, 3) != availableLiters)
			{
				throw new ArgumentException("يمكن إدخال اللترات بثلاث خانات عشرية كحد أقصى.");
			}
			using (SqlConnection sqlConnection = OpenConnection())
			{
				EnsureSchema(sqlConnection);
				using (SqlTransaction sqlTransaction = sqlConnection.BeginTransaction())
				{
					try
					{
						TransferTank transferTank = null;
						if (id != 0L)
						{
							transferTank = ReadTransferTank(sqlConnection, sqlTransaction, id);
							if (transferTank == null)
							{
								throw new InvalidOperationException("لم يعد الخزان موجود\u064bا. حد\u0651ث القائمة ثم أعد المحاولة.");
							}
							if (expectedAvailableLiters.HasValue && transferTank.AvailableLiters != expectedAvailableLiters.Value)
							{
								throw new InvalidOperationException("تغير رصيد الخزان بعد عرضه. اضغط تحديث ثم أعد التعديل والحفظ.");
							}
							if (transferTank.MaterialId != materialId && HasMovement(sqlConnection, sqlTransaction, id))
							{
								throw new InvalidOperationException("لا يمكن تغيير مادة خزان له حركات مسجلة. أنشئ خزان\u064bا للمادة الجديدة.");
							}
						}
						long num;
						using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
						{
							sqlCommand.Transaction = sqlTransaction;
							sqlCommand.CommandTimeout = 30;
							sqlCommand.CommandText = ((id == 0L) ? "SET XACT_ABORT ON; DECLARE @saved TABLE(id bigint);\n                                    INSERT INTO dbo.tblStation_Tanks (tankName,materialID,capacityLiters,availableLiters)\n                                    OUTPUT INSERTED.id INTO @saved VALUES (@tankName,@materialID,@capacityLiters,@availableLiters); SELECT id FROM @saved;" : "SET XACT_ABORT ON; DECLARE @saved TABLE(id bigint);\n                                    UPDATE dbo.tblStation_Tanks SET tankName=@tankName,materialID=@materialID,\n                                    capacityLiters=@capacityLiters,availableLiters=@availableLiters,UpdatedAt=GETDATE()\n                                    OUTPUT INSERTED.id INTO @saved WHERE id=@id; SELECT id FROM @saved;");
							sqlCommand.CommandText = dataAcess.BranchDatabase.ScopeWrite(sqlCommand.CommandText);
							sqlCommand.Parameters.Add("@tankName", SqlDbType.NVarChar, 150).Value = tankName;
							sqlCommand.Parameters.Add("@materialID", SqlDbType.BigInt).Value = materialId;
							AddLiters(sqlCommand, "@capacityLiters", capacityLiters);
							AddLiters(sqlCommand, "@availableLiters", availableLiters);
							if (id != 0L)
							{
								sqlCommand.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
							}
							num = Convert.ToInt64(sqlCommand.ExecuteScalar(), CultureInfo.InvariantCulture);
						}
						decimal num2 = availableLiters - (transferTank?.AvailableLiters ?? 0m);
						if (num2 != 0m)
						{
							InsertMovement(sqlConnection, sqlTransaction, num, materialId, (num2 > 0m) ? 1 : (-1), Math.Abs(num2), DateTime.Now, (id == 0L) ? "رصيد افتتاحي" : "تسوية الخزانات", null, null, (id == 0L) ? "الكمية المدخلة عند إنشاء الخزان" : "تعديل الكمية المتوفرة من شاشة تهيئة الخزانات");
						}
						sqlTransaction.Commit();
						return num;
					}
					catch (SqlException ex)
					{
						try
						{
							sqlTransaction.Rollback();
						}
						catch
						{
						}
						if (ex.Number == 2601 || ex.Number == 2627)
						{
							throw new InvalidOperationException("اسم الخزان مستخدم بالفعل. اختر اسم\u064bا مختلف\u064bا.", ex);
						}
						if (ex.Number == 547)
						{
							throw new InvalidOperationException("تعذر الحفظ؛ تحقق من المادة المختارة والسعة والكمية المتوفرة.", ex);
						}
						throw;
					}
					catch
					{
						try
						{
							sqlTransaction.Rollback();
						}
						catch
						{
						}
						throw;
					}
				}
			}
		}

		public static void DeleteTank(DataRow original)
		{
			using (var connection=OpenConnection())
			using (var transaction=connection.BeginTransaction())
			using (var command=connection.CreateCommand())
			{
				command.Transaction=transaction;
				command.CommandText=@"IF NOT EXISTS(SELECT 1 FROM dbo.tblStation_Tanks WITH(UPDLOCK,HOLDLOCK)
					WHERE id=@id AND tankName=@name AND materialID=@material AND capacityLiters=@capacity AND availableLiters=@available)
					BEGIN RAISERROR(N'تغير الخزان. حدّث السجلات.',16,1); RETURN; END;
					IF EXISTS(SELECT 1 FROM dbo.tblStation_TankMovements WITH(UPDLOCK,HOLDLOCK) WHERE (tankID=@id OR relatedTankID=@id)
					AND (movementMethod<>N'رصيد افتتاحي' OR operationID IS NOT NULL OR relatedTankID IS NOT NULL))
					BEGIN RAISERROR(N'لا يمكن حذف خزان استُخدم في حركات المخزون.',16,1); RETURN; END;
					DELETE FROM dbo.tblStation_TankMovements WHERE tankID=@id AND movementMethod=N'رصيد افتتاحي';
					DELETE FROM dbo.tblStation_Tanks WHERE id=@id;";
				command.CommandText = dataAcess.BranchDatabase.ScopeWrite(command.CommandText);
				command.Parameters.Add("@id",SqlDbType.BigInt).Value=original["id"];
				command.Parameters.Add("@name",SqlDbType.NVarChar,150).Value=original["tankName"];
				command.Parameters.Add("@material",SqlDbType.BigInt).Value=original["materialID"];
				AddLiters(command,"@capacity",(decimal)original["capacityLiters"]);
				AddLiters(command,"@available",(decimal)original["availableLiters"]);
				try { command.ExecuteNonQuery(); transaction.Commit(); }
				catch(SqlException ex) when(ex.Number==547){throw new InvalidOperationException("الخزان مرتبط بمضخات أو حركات ولا يمكن حذفه.",ex);}
			}
		}

		public static DataTable LoadTransfers()
		{
			using (var connection = OpenConnection())
				return Read(connection, PetroX.Inventory.TankTransferSql.List + " ORDER BY m.movementDate,m.id");
		}

		public static void ChangeTransfer(DataRow record, long source, long target, decimal quantity, bool remove)
		{
			using (var connection = OpenConnection())
			using (var transaction = connection.BeginTransaction())
			using (var command = dataAcess.BranchDatabase.ReadCommand(PetroX.Inventory.TankTransferSql.Change, connection, transaction))
			{
				command.Parameters.Add("@id", SqlDbType.BigInt).Value = record["id"];
				command.Parameters.Add("@expectedSource", SqlDbType.BigInt).Value = record["sourceTankId"];
				command.Parameters.Add("@expectedTarget", SqlDbType.BigInt).Value = record["targetTankId"];
				AddLiters(command, "@expectedQuantity", (decimal)record["quantityLiters"]);
				command.Parameters.Add("@source", SqlDbType.BigInt).Value = source;
				command.Parameters.Add("@target", SqlDbType.BigInt).Value = target;
				AddLiters(command, "@quantity", quantity);
				command.Parameters.Add("@remove", SqlDbType.Bit).Value = remove;
				command.ExecuteNonQuery();
				transaction.Commit();
			}
		}

		public static void Transfer(long sourceTankId, long targetTankId, decimal quantityLiters)
		{
			if (sourceTankId <= 0)
			{
				throw new ArgumentException("اختر الخزان المصدر.", "sourceTankId");
			}
			if (targetTankId <= 0)
			{
				throw new ArgumentException("اختر الخزان الهدف.", "targetTankId");
			}
			if (sourceTankId == targetTankId)
			{
				throw new ArgumentException("يجب اختيار خزان هدف مختلف عن الخزان المصدر.");
			}
			if (quantityLiters <= 0m || quantityLiters > 999999999999999.999m)
			{
				throw new ArgumentException("كمية التفريغ يجب أن تكون أكبر من صفر وضمن الحد المسموح.", "quantityLiters");
			}
			if (decimal.Round(quantityLiters, 3) != quantityLiters)
			{
				throw new ArgumentException("يمكن إدخال كمية التفريغ بثلاث خانات عشرية كحد أقصى.", "quantityLiters");
			}
			using (SqlConnection sqlConnection = OpenConnection())
			{
				EnsureSchema(sqlConnection);
				using (SqlTransaction sqlTransaction = sqlConnection.BeginTransaction())
				{
					try
					{
						long num = Math.Min(sourceTankId, targetTankId);
						long id = Math.Max(sourceTankId, targetTankId);
						TransferTank transferTank = ReadTransferTank(sqlConnection, sqlTransaction, num);
						TransferTank transferTank2 = ReadTransferTank(sqlConnection, sqlTransaction, id);
						TransferTank transferTank3 = ((sourceTankId == num) ? transferTank : transferTank2);
						TransferTank transferTank4 = ((targetTankId == num) ? transferTank : transferTank2);
						if (transferTank3 == null)
						{
							throw new InvalidOperationException("لم يعد الخزان المصدر موجود\u064bا. حد\u0651ث القائمة ثم أعد المحاولة.");
						}
						if (transferTank4 == null)
						{
							throw new InvalidOperationException("لم يعد الخزان الهدف موجود\u064bا. حد\u0651ث القائمة ثم أعد المحاولة.");
						}
						if (transferTank3.MaterialId != transferTank4.MaterialId)
						{
							throw new InvalidOperationException("لا يمكن التفريغ بين خزانين يحتويان على مواد مختلفة.");
						}
						if (quantityLiters > transferTank3.AvailableLiters)
						{
							throw new InvalidOperationException("كمية التفريغ أكبر من الكمية المتوفرة في الخزان المصدر.");
						}
						if (quantityLiters > transferTank4.CapacityLiters - transferTank4.AvailableLiters)
						{
							throw new InvalidOperationException("كمية التفريغ أكبر من السعة المتبقية في الخزان الهدف.");
						}
						Guid value = Guid.NewGuid();
						DateTime now = DateTime.Now;
						InsertMovement(sqlConnection, sqlTransaction, sourceTankId, transferTank3.MaterialId, -1, quantityLiters, now, "تفريغ إلى خزان آخر", targetTankId, value, null);
						InsertMovement(sqlConnection, sqlTransaction, targetTankId, transferTank4.MaterialId, 1, quantityLiters, now, "تفريغ من خزان آخر", sourceTankId, value, null);
						using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
						{
							sqlCommand.Transaction = sqlTransaction;
							sqlCommand.CommandTimeout = 30;
							sqlCommand.CommandText = "SET XACT_ABORT ON;\n                                SET NOCOUNT ON;\n                                UPDATE dbo.tblStation_Tanks\n                                SET availableLiters=CASE WHEN id=@sourceId THEN @sourceBalance ELSE @targetBalance END,\n                                    UpdatedAt=GETDATE()\n                                WHERE id IN (@sourceId,@targetId);\n                                IF @@ROWCOUNT <> 2\n                                    RAISERROR(N'تعذر تحديث الخزانين؛ لم يتم حفظ عملية التفريغ.',16,1);";
							sqlCommand.CommandText = dataAcess.BranchDatabase.ScopeWrite(sqlCommand.CommandText);
							sqlCommand.Parameters.Add("@sourceId", SqlDbType.BigInt).Value = sourceTankId;
							sqlCommand.Parameters.Add("@targetId", SqlDbType.BigInt).Value = targetTankId;
							AddLiters(sqlCommand, "@sourceBalance", transferTank3.AvailableLiters - quantityLiters);
							AddLiters(sqlCommand, "@targetBalance", transferTank4.AvailableLiters + quantityLiters);
							sqlCommand.ExecuteNonQuery();
						}
						sqlTransaction.Commit();
					}
					catch
					{
						try
						{
							sqlTransaction.Rollback();
						}
						catch
						{
						}
						throw;
					}
				}
			}
		}

		private static TransferTank ReadTransferTank(SqlConnection connection, SqlTransaction transaction, long id)
		{
			TransferTank transferTank;
			using (SqlCommand sqlCommand = connection.CreateCommand())
			{
				sqlCommand.Transaction = transaction;
				sqlCommand.CommandTimeout = 30;
				sqlCommand.CommandText = "SELECT materialID,capacityLiters\n                    FROM dbo.tblStation_Tanks WITH (UPDLOCK,HOLDLOCK) WHERE id=@id";
				sqlCommand.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
				using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
				{
					if (!sqlDataReader.Read())
					{
						return null;
					}
					transferTank = new TransferTank
					{
						MaterialId = sqlDataReader.GetInt64(0),
						CapacityLiters = sqlDataReader.GetDecimal(1)
					};
				}
			}
			using (SqlCommand sqlCommand2 = connection.CreateCommand())
			{
				sqlCommand2.Transaction = transaction;
				sqlCommand2.CommandTimeout = 30;
				sqlCommand2.CommandText = "SELECT ISNULL(SUM(direction*quantityLiters),0) FROM dbo.tblStation_TankMovements WHERE tankID=@id";
				sqlCommand2.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
				transferTank.AvailableLiters = Convert.ToDecimal(sqlCommand2.ExecuteScalar(), CultureInfo.InvariantCulture);
				return transferTank;
			}
		}

		private static bool HasMovement(SqlConnection connection, SqlTransaction transaction, long id)
		{
			using (SqlCommand sqlCommand = connection.CreateCommand())
			{
				sqlCommand.Transaction = transaction;
				sqlCommand.CommandTimeout = 30;
				sqlCommand.CommandText = "SELECT COUNT_BIG(*) FROM dbo.tblStation_TankMovements WHERE tankID=@id";
				sqlCommand.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
				return Convert.ToInt64(sqlCommand.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
			}
		}

		private static void InsertMovement(SqlConnection connection, SqlTransaction transaction, long tankId, long materialId, int direction, decimal quantity, DateTime movementDate, string method, long? relatedTankId, Guid? operationId, string notes)
		{
			using (SqlCommand sqlCommand = connection.CreateCommand())
			{
				sqlCommand.Transaction = transaction;
				sqlCommand.CommandTimeout = 30;
				sqlCommand.CommandText = "INSERT INTO dbo.tblStation_TankMovements\n                    (tankID,materialID,direction,quantityLiters,movementDate,movementMethod,relatedTankID,operationID,userID,notes)\n                    VALUES(@tank,@material,@direction,@quantity,@date,@method,@related,@operation,@user,@notes)";
				sqlCommand.CommandText = dataAcess.BranchDatabase.ScopeWrite(sqlCommand.CommandText);
				sqlCommand.Parameters.Add("@tank", SqlDbType.BigInt).Value = tankId;
				sqlCommand.Parameters.Add("@material", SqlDbType.BigInt).Value = materialId;
				sqlCommand.Parameters.Add("@direction", SqlDbType.SmallInt).Value = direction;
				AddLiters(sqlCommand, "@quantity", quantity);
				sqlCommand.Parameters.Add("@date", SqlDbType.DateTime2).Value = movementDate;
				sqlCommand.Parameters.Add("@method", SqlDbType.NVarChar, 100).Value = method;
				sqlCommand.Parameters.Add("@related", SqlDbType.BigInt).Value = (relatedTankId.HasValue ? ((object)relatedTankId.Value) : DBNull.Value);
				sqlCommand.Parameters.Add("@operation", SqlDbType.UniqueIdentifier).Value = (operationId.HasValue ? ((object)operationId.Value) : DBNull.Value);
				sqlCommand.Parameters.Add("@user", SqlDbType.BigInt).Value = long.Parse(clsSettings.userID, CultureInfo.InvariantCulture);
				sqlCommand.Parameters.Add("@notes", SqlDbType.NVarChar, 250).Value = ((object)notes) ?? ((object)DBNull.Value);
				sqlCommand.ExecuteNonQuery();
			}
		}

		private static void AddLiters(SqlCommand command, string name, decimal value)
		{
			SqlParameter sqlParameter = command.Parameters.Add(name, SqlDbType.Decimal);
			sqlParameter.Precision = 18;
			sqlParameter.Scale = 3;
			sqlParameter.Value = value;
		}

		internal static SqlConnection OpenConnection()
		{
			int groupUser_id = Program.groupUser_id;
			if (!long.TryParse(clsSettings.userID, out var result) || result <= 0 || groupUser_id <= 0 || Program.Perm_groupID <= 0)
			{
				throw new InvalidOperationException("يجب تسجيل الدخول قبل فتح تهيئة الخزانات.");
			}
			SqlConnection sqlConnection = dataAccessLayer.CreateConnection();
			try
			{
				dataAcess.BranchDatabase.Open(sqlConnection);
				using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
				{
					sqlCommand.CommandTimeout = 30;
					sqlCommand.CommandText = "SELECT COUNT(*) FROM dbo.tblUsers WHERE id=@userId AND UserGroupID=@userGroup";
					sqlCommand.Parameters.Add("@userId", SqlDbType.BigInt).Value = result;
					sqlCommand.Parameters.Add("@userGroup", SqlDbType.Int).Value = groupUser_id;
					if (Convert.ToInt32(sqlCommand.ExecuteScalar(), CultureInfo.InvariantCulture) != 1)
					{
						throw new InvalidOperationException("تعذر التحقق من المستخدم الحالي.");
					}
				}
				return sqlConnection;
			}
			catch
			{
				sqlConnection.Dispose();
				throw;
			}
		}

		private static void EnsureSchema(SqlConnection connection)
		{
			using (SqlCommand sqlCommand = connection.CreateCommand())
			{
				sqlCommand.CommandTimeout = 30;
				sqlCommand.CommandText = "SELECT CASE WHEN OBJECT_ID(N'dbo.tblStation_Tanks',N'U') IS NOT NULL AND OBJECT_ID(N'dbo.tblStation_TankMovements',N'U') IS NOT NULL THEN 1 ELSE NULL END";
				object obj = sqlCommand.ExecuteScalar();
				if (obj != null && obj != DBNull.Value)
				{
					return;
				}
			}
			using (SqlTransaction sqlTransaction = connection.BeginTransaction())
			{
				try
				{
					using (SqlCommand sqlCommand2 = connection.CreateCommand())
					{
						sqlCommand2.Transaction = sqlTransaction;
						sqlCommand2.CommandTimeout = 30;
						sqlCommand2.CommandText = "\nSET XACT_ABORT ON;\nDECLARE @lockResult int;\nEXEC @lockResult = sys.sp_getapplock\n    @Resource = N'Station_System.tblStation_Tanks.schema',\n    @LockMode = N'Exclusive', @LockOwner = N'Transaction', @LockTimeout = 10000;\nIF @lockResult < 0\nBEGIN\n    RAISERROR(N'تعذر تهيئة جدول الخزانات؛ أعد المحاولة.', 16, 1);\n    RETURN;\nEND;\nIF OBJECT_ID(N'dbo.tblStation_Tanks', N'U') IS NULL\nBEGIN\n    CREATE TABLE dbo.tblStation_Tanks\n    (\n        id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblStation_Tanks PRIMARY KEY,\n        tankName nvarchar(150) NOT NULL,\n        materialID bigint NOT NULL,\n        capacityLiters decimal(18,3) NOT NULL,\n        availableLiters decimal(18,3) NOT NULL,\n        CreatedAt datetime NOT NULL CONSTRAINT DF_tblStation_Tanks_CreatedAt DEFAULT (GETDATE()),\n        UpdatedAt datetime NOT NULL CONSTRAINT DF_tblStation_Tanks_UpdatedAt DEFAULT (GETDATE()),\n        CONSTRAINT UQ_tblStation_Tanks_tankName UNIQUE (tankName),\n        CONSTRAINT FK_tblStation_Tanks_tblMaterials FOREIGN KEY (materialID) REFERENCES dbo.tblMaterials(id),\n        CONSTRAINT CK_tblStation_Tanks_tankName CHECK (LEN(LTRIM(RTRIM(tankName))) > 0),\n        CONSTRAINT CK_tblStation_Tanks_capacityLiters CHECK (capacityLiters > 0),\n        CONSTRAINT CK_tblStation_Tanks_availableLiters CHECK (availableLiters >= 0 AND availableLiters <= capacityLiters)\n    );\nEND;\nIF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.tblStation_Tanks') AND name=N'UX_tblStation_Tanks_id_material')\n    CREATE UNIQUE INDEX UX_tblStation_Tanks_id_material ON dbo.tblStation_Tanks(id,materialID);\nIF OBJECT_ID(N'dbo.tblStation_TankMovements', N'U') IS NULL\nBEGIN\n    CREATE TABLE dbo.tblStation_TankMovements\n    (\n        id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblStation_TankMovements PRIMARY KEY,\n        tankID bigint NOT NULL,\n        materialID bigint NOT NULL,\n        direction smallint NOT NULL,\n        quantityLiters decimal(18,3) NOT NULL,\n        movementDate datetime2(3) NOT NULL CONSTRAINT DF_tblStation_TankMovements_date DEFAULT(GETDATE()),\n        movementMethod nvarchar(100) NOT NULL,\n        relatedTankID bigint NULL,\n        operationID uniqueidentifier NULL,\n        userID bigint NULL,\n        notes nvarchar(250) NULL,\n        CONSTRAINT FK_tblStation_TankMovements_tankMaterial FOREIGN KEY(tankID,materialID) REFERENCES dbo.tblStation_Tanks(id,materialID),\n        CONSTRAINT FK_tblStation_TankMovements_relatedTank FOREIGN KEY(relatedTankID) REFERENCES dbo.tblStation_Tanks(id),\n        CONSTRAINT FK_tblStation_TankMovements_material FOREIGN KEY(materialID) REFERENCES dbo.tblMaterials(id),\n        CONSTRAINT CK_tblStation_TankMovements_direction CHECK(direction IN (-1,1)),\n        CONSTRAINT CK_tblStation_TankMovements_quantity CHECK(quantityLiters>0),\n        CONSTRAINT CK_tblStation_TankMovements_method CHECK(LEN(LTRIM(RTRIM(movementMethod)))>0)\n    );\n    CREATE INDEX IX_tblStation_TankMovements_tankDate ON dbo.tblStation_TankMovements(tankID,movementDate,id)\n        INCLUDE(materialID,direction,quantityLiters,movementMethod);\n    CREATE UNIQUE INDEX UX_tblStation_TankMovements_operation ON dbo.tblStation_TankMovements(operationID,tankID)\n        WHERE operationID IS NOT NULL;\n    -- Existing quantities form a baseline on migration day; old transfer history is not invented.\n    INSERT INTO dbo.tblStation_TankMovements(tankID,materialID,direction,quantityLiters,movementDate,movementMethod,notes)\n        SELECT id,materialID,1,availableLiters,GETDATE(),N'رصيد افتتاحي',N'رصيد الخزان عند تهيئة سجل الحركات'\n        FROM dbo.tblStation_Tanks WITH(UPDLOCK,HOLDLOCK) WHERE availableLiters>0;\nEND;";
						sqlCommand2.ExecuteNonQuery();
					}
					sqlTransaction.Commit();
				}
				catch
				{
					try
					{
						sqlTransaction.Rollback();
					}
					catch
					{
					}
					throw;
				}
			}
		}

		private static DataTable Read(SqlConnection connection, string sql)
		{
			using (SqlCommand sqlCommand = connection.CreateCommand())
			{
				sqlCommand.CommandTimeout = 30;
				sqlCommand.CommandText = dataAcess.BranchDatabase.ScopeRead(sql);
				using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
				{
					DataTable dataTable = new DataTable();
					sqlDataAdapter.Fill(dataTable);
					return dataTable;
				}
			}
		}
	}
}
