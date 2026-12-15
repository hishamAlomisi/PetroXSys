using System;
using System.Data;
using dataAcess;

namespace Station_System.PL
{
    internal static class AmanatPosting
    {
        // Both receipts and issues assign the parent key before writing their details.
        internal static long Save(string sql)
        {
            using var db = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(db);
            using var transaction = db.BeginTransaction();
            using var command = BranchDatabase.WriteCommand(sql, db, transaction);
            var key = command.Parameters.Add("@storeEntryID", SqlDbType.BigInt);
            key.Direction = ParameterDirection.Output;
            command.ExecuteNonQuery();
            if (!(key.Value is long storeId) || storeId <= 0)
                throw new InvalidOperationException("تعذر تحديد رقم سند الأمانات.");
            transaction.Commit();
            return storeId;
        }
    }
}
