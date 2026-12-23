using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using dataAcess;

namespace Station_System.PL
{
    internal static class AmanatPosting
    {
        private static OperationHistory Capture(SqlTransaction transaction, long storeId, bool income)
        {
            string query = @"SELECT d.id AS [الرقم], s.theDate AS [التاريخ], a.accountName AS [حساب الأمانات],
                m.materialName AS [المادة], ABS(s.quantity) AS [الكمية], d.notes AS [ملاحظات],
                u.userName AS [المستخدم], s.EnterTime AS [وقت الإدخال], " +
                (income ? "d.percents AS [نسبة الفائدة]" : @"p.pumpName AS [المضخة], w.workerName AS [العامل],
                d.perviousRead AS [القراءة السابقة], d.currentRead AS [القراءة الحالية], d.targetName AS [الجهة],
                d.carType AS [نوع المركبة], d.carNumber AS [رقم المركبة], d.driverName AS [السائق],
                d.phone AS [هاتف السائق], d.spendNumber AS [رقم أمر الصرف]") + @"
                FROM dbo.tblAmanatStore s WITH (UPDLOCK,HOLDLOCK)
                JOIN " + (income ? "dbo.tblIncomAmanat" : "dbo.tblAmanatSpend") + @" d WITH (UPDLOCK,HOLDLOCK) ON d.storeEntryID=s.id
                LEFT JOIN dbo.tblAccounts a ON a.id=s.accountID
                LEFT JOIN dbo.tblMaterials m ON m.id=s.materialID
                LEFT JOIN dbo.tblUsers u ON u.id=s.userID " +
                (income ? "" : @"LEFT JOIN dbo.tblPumps p ON p.id=d.pumpID
                LEFT JOIN dbo.tblWorkers w ON w.id=d.workerID ") + "WHERE s.id=@id" +
                (BranchDatabase.IsInstalled ? " AND s.BranchID=dbo.PetroXCurrentBranchID() AND d.BranchID=s.BranchID" : "");
            return OperationHistory.Capture(transaction, income ? "سند استلام كمية أمانات" : "سند صرف كمية أمانات", storeId, query);
        }

        // Both receipts and issues assign the parent key before writing their details.
        internal static long Save(string sql, long existingStoreId, bool income)
        {
            using var db = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(db);
            using var transaction = db.BeginTransaction();
            var history = existingStoreId > 0 ? Capture(transaction, existingStoreId, income) : null;
            using var command = BranchDatabase.WriteCommand(sql, db, transaction);
            var key = command.Parameters.Add("@storeEntryID", SqlDbType.BigInt);
            key.Direction = ParameterDirection.Output;
            command.ExecuteNonQuery();
            if (!(key.Value is long storeId) || storeId <= 0 || existingStoreId > 0 && storeId != existingStoreId)
                throw new InvalidOperationException("تعذر تحديد رقم سند الأمانات.");
            history?.Complete();
            transaction.Commit();
            return storeId;
        }

        private static void DeleteStore(SqlTransaction transaction, long storeId, bool income)
        {
            var history = Capture(transaction, storeId, income);
            using var command = BranchDatabase.WriteCommand("DELETE FROM dbo.tblAmanatStore WHERE id=@id", transaction.Connection, transaction);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = storeId;
            command.ExecuteNonQuery();
            history.Complete();
        }

        private static void Delete(long storeId, bool income)
        {
            using var db = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(db);
            using var transaction = db.BeginTransaction();
            DeleteStore(transaction, storeId, income);
            transaction.Commit();
        }

        internal static void DeleteSaleIssues(long saleId)
        {
            if (saleId <= 0) throw new ArgumentOutOfRangeException(nameof(saleId));
            using var db = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(db);
            using var transaction = db.BeginTransaction();
            using var command = new SqlCommand(@"
                SELECT DISTINCT storeEntryID FROM dbo.tblAmanatSpend WITH (UPDLOCK,HOLDLOCK)
                WHERE lastSellEntryID=@sale" + (BranchDatabase.IsInstalled ? " AND BranchID=dbo.PetroXCurrentBranchID()" : "") +
                " ORDER BY storeEntryID", db, transaction);
            command.Parameters.Add("@sale", SqlDbType.BigInt).Value = saleId;
            var stores = new List<long>();
            using (var reader = command.ExecuteReader())
                while (reader.Read()) stores.Add(Convert.ToInt64(reader[0]));
            foreach (long storeId in stores) DeleteStore(transaction, storeId, income: false);
            transaction.Commit();
        }

        internal static bool ConfirmDelete(long storeId, bool income)
        {
            if (!msg.questionMsg("ستقوم بحذف بيانات السجل المحدد\nهل ترغب بالمتابعة؟", "حذف")) return false;
            try
            {
                Delete(storeId, income);
            }
            catch (Exception ex)
            {
                msg.errorMsg("خطأ في عملية الحذف\n" + ex.Message, "حذف");
                return false;
            }
            msg.infMsg("تمت العملية بنجاح", "حذف");
            return true;
        }
    }
}
