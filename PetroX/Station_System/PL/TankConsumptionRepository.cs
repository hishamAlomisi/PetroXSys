using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using dataAcess;

namespace Station_System.PL
{
	internal static class TankConsumptionRepository
	{
		private sealed class StartRow
		{
			public bool IsSelected;

			public decimal PreviousRead;

			public decimal? CurrentRead;
		}

		private const int QueryTimeout = 30;

		private const decimal MaximumRead = 999999999999999.999m;

		internal const string CreateSchemaSql = "\nSET XACT_ABORT ON;\nDECLARE @lockResult int;\nEXEC @lockResult = sys.sp_getapplock @Resource=N'Station_System.tblStation_TankPumpStart.schema',\n    @LockMode=N'Exclusive', @LockOwner=N'Transaction', @LockTimeout=10000;\nIF @lockResult < 0 BEGIN RAISERROR(N'تعذر تهيئة ربط المضخات بالخزانات؛ أعد المحاولة.',16,1); RETURN; END;\nIF OBJECT_ID(N'dbo.tblStation_TankPumpStart',N'U') IS NULL\nBEGIN\n    CREATE TABLE dbo.tblStation_TankPumpStart\n    (\n        tankID bigint NOT NULL,\n        pumpID bigint NOT NULL,\n        materialID bigint NOT NULL,\n        isSelected bit NOT NULL,\n        previousRead decimal(18,3) NOT NULL,\n        currentRead decimal(18,3) NULL,\n        quantity AS (currentRead-previousRead) PERSISTED,\n        userID bigint NOT NULL,\n        UpdatedAt datetime NOT NULL CONSTRAINT DF_tblStation_TankPumpStart_UpdatedAt DEFAULT(GETDATE()),\n        CONSTRAINT PK_tblStation_TankPumpStart PRIMARY KEY(tankID,pumpID),\n        CONSTRAINT FK_tblStation_TankPumpStart_Tanks FOREIGN KEY(tankID) REFERENCES dbo.tblStation_Tanks(id),\n        CONSTRAINT FK_tblStation_TankPumpStart_Pumps FOREIGN KEY(pumpID) REFERENCES dbo.tblPumps(id),\n        CONSTRAINT FK_tblStation_TankPumpStart_Materials FOREIGN KEY(materialID) REFERENCES dbo.tblMaterials(id),\n        CONSTRAINT CK_tblStation_TankPumpStart_Reads CHECK(previousRead>=0 AND (currentRead IS NULL OR currentRead>=previousRead)\n            AND (isSelected=0 OR currentRead IS NOT NULL))\n    );\nEND;";

		public static void EnsureSchema()
		{
			TankRepository.EnsureSchema();
			using (SqlConnection connection = TankRepository.OpenConnection())
			{
				EnsureSchema(connection);
			}
		}

		private static void EnsureSchema(SqlConnection connection)
		{
			using (SqlCommand sqlCommand = connection.CreateCommand())
			{
				sqlCommand.CommandTimeout = 30;
				sqlCommand.CommandText = "SELECT OBJECT_ID(N'dbo.tblStation_TankPumpStart',N'U')";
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
						sqlCommand2.CommandText = "\nSET XACT_ABORT ON;\nDECLARE @lockResult int;\nEXEC @lockResult = sys.sp_getapplock @Resource=N'Station_System.tblStation_TankPumpStart.schema',\n    @LockMode=N'Exclusive', @LockOwner=N'Transaction', @LockTimeout=10000;\nIF @lockResult < 0 BEGIN RAISERROR(N'تعذر تهيئة ربط المضخات بالخزانات؛ أعد المحاولة.',16,1); RETURN; END;\nIF OBJECT_ID(N'dbo.tblStation_TankPumpStart',N'U') IS NULL\nBEGIN\n    CREATE TABLE dbo.tblStation_TankPumpStart\n    (\n        tankID bigint NOT NULL,\n        pumpID bigint NOT NULL,\n        materialID bigint NOT NULL,\n        isSelected bit NOT NULL,\n        previousRead decimal(18,3) NOT NULL,\n        currentRead decimal(18,3) NULL,\n        quantity AS (currentRead-previousRead) PERSISTED,\n        userID bigint NOT NULL,\n        UpdatedAt datetime NOT NULL CONSTRAINT DF_tblStation_TankPumpStart_UpdatedAt DEFAULT(GETDATE()),\n        CONSTRAINT PK_tblStation_TankPumpStart PRIMARY KEY(tankID,pumpID),\n        CONSTRAINT FK_tblStation_TankPumpStart_Tanks FOREIGN KEY(tankID) REFERENCES dbo.tblStation_Tanks(id),\n        CONSTRAINT FK_tblStation_TankPumpStart_Pumps FOREIGN KEY(pumpID) REFERENCES dbo.tblPumps(id),\n        CONSTRAINT FK_tblStation_TankPumpStart_Materials FOREIGN KEY(materialID) REFERENCES dbo.tblMaterials(id),\n        CONSTRAINT CK_tblStation_TankPumpStart_Reads CHECK(previousRead>=0 AND (currentRead IS NULL OR currentRead>=previousRead)\n            AND (isSelected=0 OR currentRead IS NOT NULL))\n    );\nEND;";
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

		public static DataTable Load(long tankId)
		{
			if (tankId <= 0)
			{
				throw new ArgumentException("اختر الخزان.", "tankId");
			}
			EnsureSchema();
			using (SqlConnection sqlConnection = TankRepository.OpenConnection())
			{
				using (SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.Serializable))
				{
					try
					{
						long materialId = ReadTankMaterial(sqlConnection, sqlTransaction, tankId, updateLock: false);
						DataTable result = ReadPumps(sqlConnection, sqlTransaction, tankId, materialId);
						sqlTransaction.Commit();
						return result;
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

		public static void Save(long tankId, DataTable settings)
		{
			Save(tankId, settings, DateTime.Now);
		}

		public static void Save(long tankId, DataTable settings, DateTime effectiveAt)
		{
			if (tankId <= 0)
			{
				throw new ArgumentException("اختر الخزان.", "tankId");
			}
			if (settings == null)
			{
				throw new ArgumentNullException("settings");
			}
			Dictionary<long, StartRow> dictionary = new Dictionary<long, StartRow>();
			foreach (DataRow row in settings.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					long num = Convert.ToInt64(row["pumpID"], CultureInfo.InvariantCulture);
					bool flag = Convert.ToBoolean(row["isSelected"], CultureInfo.InvariantCulture);
					decimal num2 = Convert.ToDecimal(row["previousRead"], CultureInfo.InvariantCulture);
					decimal? currentRead = (row.IsNull("currentRead") ? ((decimal?)null) : new decimal?(Convert.ToDecimal(row["currentRead"], CultureInfo.InvariantCulture)));
					if (num <= 0 || dictionary.ContainsKey(num))
					{
						throw new ArgumentException("قائمة المضخات غير صالحة. حد\u0651ث القائمة.");
					}
					if (num2 < 0m || num2 > 999999999999999.999m || decimal.Round(num2, 3) != num2)
					{
						throw new ArgumentException("القراءة السابقة غير صالحة. حد\u0651ث القائمة.");
					}
					if (flag && !currentRead.HasValue)
					{
						throw new ArgumentException("أدخل القراءة الحالية لكل مضخة محددة.");
					}
					if (currentRead.HasValue && (currentRead.Value < num2 || currentRead.Value > 999999999999999.999m || decimal.Round(currentRead.Value, 3) != currentRead.Value))
					{
						throw new ArgumentException("القراءة الحالية يجب ألا تقل عن السابقة، وبثلاث خانات عشرية كحد أقصى.");
					}
					dictionary.Add(num, new StartRow
					{
						IsSelected = flag,
						PreviousRead = num2,
						CurrentRead = currentRead
					});
				}
			}
			EnsureSchema();
			using (SqlConnection sqlConnection = TankRepository.OpenConnection())
			{
				using (SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.Serializable))
				{
					try
					{
						LockEvents(sqlTransaction);
						long num3 = ReadTankMaterial(sqlConnection, sqlTransaction, tankId, updateLock: true);
						using (DataTable dataTable = ReadPumps(sqlConnection, sqlTransaction, tankId, num3))
						{
							if (dataTable.Rows.Count != dictionary.Count)
							{
								throw new InvalidOperationException("تغيرت قائمة مضخات المادة. حد\u0651ث القائمة ثم أعد الحفظ.");
							}
							foreach (DataRow row2 in dataTable.Rows)
							{
								long key = Convert.ToInt64(row2["pumpID"], CultureInfo.InvariantCulture);
								if (!dictionary.TryGetValue(key, out var value))
								{
									throw new InvalidOperationException("تغيرت مادة الخزان أو المضخات. حد\u0651ث القائمة ثم أعد الحفظ.");
								}
								if (value.PreviousRead != Convert.ToDecimal(row2["previousRead"], CultureInfo.InvariantCulture))
								{
									throw new InvalidOperationException(string.Concat("تغيرت القراءة السابقة للمضخة «", row2["pumpName"], "». حد\u0651ث القراءات ثم أعد الحفظ."));
								}
							}
						}
						using (SqlCommand sqlCommand2 = sqlConnection.CreateCommand())
						{
							sqlCommand2.Transaction = sqlTransaction;
							sqlCommand2.CommandTimeout = 30;
							sqlCommand2.CommandText = "dbo.usp_Station_SaveTankPumpLink";
							sqlCommand2.CommandType = CommandType.StoredProcedure;
							sqlCommand2.Parameters.Add("@tankId", SqlDbType.BigInt).Value = tankId;
							sqlCommand2.Parameters.Add("@pumpId", SqlDbType.BigInt);
							sqlCommand2.Parameters.Add("@materialId", SqlDbType.BigInt).Value = num3;
							sqlCommand2.Parameters.Add("@IsSelected", SqlDbType.Bit);
							AddRead(sqlCommand2, "@PreviousRead");
							AddRead(sqlCommand2, "@CurrentRead");
							sqlCommand2.Parameters.Add("@EffectiveAt", SqlDbType.DateTime2).Value = effectiveAt;
							sqlCommand2.Parameters.Add("@userId", SqlDbType.BigInt).Value = Convert.ToInt64(clsSettings.userID, CultureInfo.InvariantCulture);
							foreach (KeyValuePair<long, StartRow> item in dictionary)
							{
								sqlCommand2.Parameters["@pumpId"].Value = item.Key;
								sqlCommand2.Parameters["@IsSelected"].Value = item.Value.IsSelected;
								sqlCommand2.Parameters["@PreviousRead"].Value = item.Value.PreviousRead;
								sqlCommand2.Parameters["@CurrentRead"].Value = (item.Value.CurrentRead.HasValue ? ((object)item.Value.CurrentRead.Value) : DBNull.Value);
								sqlCommand2.ExecuteNonQuery();
							}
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

		private static long ReadTankMaterial(SqlConnection connection, SqlTransaction transaction, long tankId, bool updateLock)
		{
			using var referenceScope = BranchDataScope.UseReferenceData();
			using (SqlCommand sqlCommand = connection.CreateCommand())
			{
				sqlCommand.Transaction = transaction;
				sqlCommand.CommandTimeout = 30;
				string hints = updateLock ? "UPDLOCK,HOLDLOCK" : "HOLDLOCK";
				sqlCommand.CommandText = BranchDatabase.ScopeRead("SELECT materialID FROM dbo.tblStation_Tanks WITH (" + hints + ") WHERE id=@tankId");
				sqlCommand.Parameters.Add("@tankId", SqlDbType.BigInt).Value = tankId;
				object obj = sqlCommand.ExecuteScalar();
				if (obj == null || obj == DBNull.Value)
				{
					throw new InvalidOperationException("لم يعد الخزان موجود\u064bا. حد\u0651ث الخزانات.");
				}
				return Convert.ToInt64(obj, CultureInfo.InvariantCulture);
			}
		}

		private static DataTable ReadPumps(SqlConnection connection, SqlTransaction transaction, long tankId, long materialId)
		{
			using var referenceScope = BranchDataScope.UseReferenceData();
			string pumps = BranchDatabase.ScopeRead("SELECT id,pumpName,currentRead,materialID FROM dbo.tblPumps");
			using (SqlCommand sqlCommand = connection.CreateCommand())
			{
				sqlCommand.Transaction = transaction;
				sqlCommand.CommandTimeout = 30;
				sqlCommand.CommandText = BranchDatabase.ScopeRead("SELECT p.id AS pumpID,CAST(CASE WHEN h.isSelected=1 AND h.tankID=@tankId THEN 1 ELSE 0 END AS bit) AS isSelected,p.pumpName,\n                    q.previousRead,CASE WHEN s.previousRead=q.previousRead THEN s.currentRead ELSE NULL END AS currentRead\n                    FROM (" + pumps + ") p\n                    OUTER APPLY (SELECT TOP(1) d.currentRead FROM dbo.tblStation_DailySalse d\n                        WHERE d.pumpID=p.id AND d.materialID=@materialId ORDER BY d.id DESC) d\n                    CROSS APPLY (SELECT CONVERT(decimal(18,3),COALESCE(d.currentRead,p.currentRead,0)) AS previousRead) q\n                    OUTER APPLY (SELECT TOP(1) x.tankID,x.isSelected FROM dbo.tblStation_TankPumpLinkHistory x\n                        WHERE x.pumpID=p.id AND x.materialID=@materialId AND x.isDeleted=0 ORDER BY x.id DESC) h\n                    LEFT JOIN dbo.tblStation_TankPumpStart s ON s.tankID=@tankId AND s.pumpID=p.id AND s.materialID=@materialId\n                    WHERE p.materialID=@materialId ORDER BY p.pumpName,p.id");
				sqlCommand.Parameters.Add("@tankId", SqlDbType.BigInt).Value = tankId;
				sqlCommand.Parameters.Add("@materialId", SqlDbType.BigInt).Value = materialId;
				using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
				{
					DataTable dataTable = new DataTable();
					sqlDataAdapter.Fill(dataTable);
					dataTable.Columns.Add("quantity", typeof(decimal), "currentRead-previousRead");
					return dataTable;
				}
			}
		}

		private static void AddRead(SqlCommand command, string name)
		{
			SqlParameter sqlParameter = command.Parameters.Add(name, SqlDbType.Decimal);
			sqlParameter.Precision = 18;
			sqlParameter.Scale = 3;
		}

		public static DataTable LoadHistory(long tankId)
		{
			EnsureSchema();
			using (SqlConnection sqlConnection = TankRepository.OpenConnection())
			{
				using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
				{
					sqlCommand.CommandTimeout = 30;
					string history = BranchDatabase.ScopeRead("SELECT id,sourceTankID,pumpID,materialID,previousRead,currentRead,effectiveAt,isSelected,isDeleted FROM dbo.tblStation_TankPumpLinkHistory", filterReferenceSources: false);
					sqlCommand.CommandText = "SELECT h.id AS LinkID,h.sourceTankID AS tankID,h.pumpID,h.materialID,\n                    t.tankName,p.pumpName,m.materialName,h.previousRead,h.currentRead,h.effectiveAt AS EffectiveAt,\n                    h.isSelected AS isActive,CAST(CASE WHEN EXISTS(SELECT 1 FROM dbo.tblStation_TankPumpLinkHistory later\n                        WHERE later.pumpID=h.pumpID AND later.materialID=h.materialID AND later.isDeleted=0 AND later.id>h.id)\n                        OR EXISTS(SELECT 1 FROM dbo.tblStation_DailySalse laterSale JOIN dbo.tblStation_TankSaleBillBoundary laterBill ON laterBill.st_EntryID=laterSale.st_EntryID WHERE laterBill.historyCeilingID>=h.id) THEN 0 ELSE 1 END AS bit) AS CanEdit,\n                    CASE WHEN h.isSelected=1 THEN N'بدء استهلاك' ELSE N'إيقاف استهلاك' END AS actionName\n                    FROM (" + history + ") h\n                    INNER JOIN dbo.tblStation_Tanks t ON t.id=h.sourceTankID\n                    INNER JOIN dbo.tblPumps p ON p.id=h.pumpID\n                    INNER JOIN dbo.tblMaterials m ON m.id=h.materialID\n                    WHERE h.isDeleted=0 AND (@tankId=0 OR h.sourceTankID=@tankId)\n                    ORDER BY h.effectiveAt DESC,h.id DESC";
					sqlCommand.Parameters.Add("@tankId", SqlDbType.BigInt).Value = tankId;
					using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
					{
						DataTable dataTable = new DataTable();
						sqlDataAdapter.Fill(dataTable);
						return dataTable;
					}
				}
			}
		}

		private static void LockEvents(SqlTransaction transaction)
		{
			using var command = new SqlCommand(@"DECLARE @result int; EXEC @result=sys.sp_getapplock
				@Resource=N'Station_System.TankDailySales.events',@LockMode=N'Exclusive',
				@LockOwner=N'Transaction',@LockTimeout=30000;
				IF @result<0 RAISERROR(N'تعذر حفظ الربط بسبب عملية أخرى؛ أعد المحاولة.',16,1);",
				transaction.Connection, transaction);
			command.ExecuteNonQuery();
		}

		public static void EditHistory(long linkId, decimal previousRead, decimal currentRead, DateTime effectiveAt)
		{
			if (previousRead < 0m || currentRead < previousRead || currentRead > 999999999999999.999m || decimal.Round(previousRead, 3) != previousRead || decimal.Round(currentRead, 3) != currentRead)
			{
				throw new ArgumentException("القراءة الحالية يجب ألا تقل عن السابقة، وبثلاث خانات عشرية كحد أقصى.");
			}
			ChangeHistory(linkId, command =>
			{
				AddRead(command, "@PreviousRead");
				command.Parameters["@PreviousRead"].Value = previousRead;
				AddRead(command, "@CurrentRead");
				command.Parameters["@CurrentRead"].Value = currentRead;
				command.Parameters.Add("@EffectiveAt", SqlDbType.DateTime2).Value = effectiveAt;
			});
		}

		public static void DeleteHistory(long linkId) => ChangeHistory(linkId, null);

		private static void ChangeHistory(long linkId, Action<SqlCommand> edit)
		{
			using var connection = TankRepository.OpenConnection();
			using var transaction = connection.BeginTransaction();
			// Take the procedure's event lock before locking the row for the two snapshots.
			LockEvents(transaction);
			var history = OperationHistory.Capture(transaction, "ربط المضخات بالخزانات", linkId, @"
				SELECT h.id AS [الرقم], h.effectiveAt AS [تاريخ ووقت التحويل], t.tankName AS [الخزان],
				       p.pumpName AS [المضخة], m.materialName AS [المادة], h.previousRead AS [القراءة السابقة],
				       h.currentRead AS [القراءة الحالية], CASE WHEN h.isSelected=1 THEN N'بدء استهلاك' ELSE N'إيقاف استهلاك' END AS [الحالة]
				FROM dbo.tblStation_TankPumpLinkHistory h WITH (UPDLOCK,HOLDLOCK)
				JOIN dbo.tblStation_Tanks t ON t.id=h.sourceTankID
				JOIN dbo.tblPumps p ON p.id=h.pumpID
				JOIN dbo.tblMaterials m ON m.id=h.materialID
				WHERE h.id=@id AND h.isDeleted=0" + (BranchDatabase.IsInstalled ? " AND h.BranchID=dbo.PetroXCurrentBranchID()" : ""));
			using var command = new SqlCommand(edit == null ? "dbo.usp_Station_DeleteTankPumpLink" : "dbo.usp_Station_EditTankPumpLink",
				connection, transaction) { CommandType = CommandType.StoredProcedure, CommandTimeout = QueryTimeout };
			command.Parameters.Add("@LinkID", SqlDbType.BigInt).Value = linkId;
			command.Parameters.Add("@UserID", SqlDbType.BigInt).Value = Convert.ToInt64(clsSettings.userID, CultureInfo.InvariantCulture);
			edit?.Invoke(command);
			command.ExecuteNonQuery();
			history.Complete();
			transaction.Commit();
		}
	}
}
