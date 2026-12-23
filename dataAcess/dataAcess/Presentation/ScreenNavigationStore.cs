using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace dataAcess.Presentation
{
    public static class ScreenNavigationStore
    {
        private static void ValidateScreen(string screen)
        {
            if (string.IsNullOrWhiteSpace(screen) || screen.Length > 180)
                throw new ArgumentException("معرّف الشاشة غير صالح.", nameof(screen));
        }

        private static SqlConnection Open()
        {
            var connection = (SqlConnection)((ICloneable)dataAccessLayer.con).Clone();
            try { BranchDatabase.Open(connection); return connection; }
            catch { connection.Dispose(); throw; }
        }

        public static string[] Load(string screen)
        {
            ValidateScreen(screen);
            using (var connection = Open())
            using (var command = new SqlCommand(@"IF OBJECT_ID(N'dbo.tblScreenNavigationOrder',N'U') IS NOT NULL
                SELECT FieldKey FROM dbo.tblScreenNavigationOrder WHERE ScreenKey=@screen ORDER BY SortOrder;", connection))
            {
                command.Parameters.Add("@screen", SqlDbType.NVarChar, 180).Value = screen;
                var fields = new List<string>();
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) fields.Add(reader.GetString(0));
                return fields.Count == 0 ? PresentationDefaults.NavigationOrder(screen) : fields.ToArray();
            }
        }

        public static void Save(string screen, IEnumerable<string> order)
        {
            ValidateScreen(screen);
            if (order == null) throw new ArgumentNullException(nameof(order));
            string[] fields = order.ToArray();
            if (fields.Length > 1000 || fields.Any(field => string.IsNullOrWhiteSpace(field) || field.Length > 240) ||
                fields.Distinct(StringComparer.OrdinalIgnoreCase).Count() != fields.Length)
                throw new ArgumentException("توجد حقول مكررة أو غير صالحة في ترتيب التنقل.", nameof(order));
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction())
            {
                using (var command = new SqlCommand(@"IF OBJECT_ID(N'dbo.tblScreenNavigationOrder',N'U') IS NULL
                        RAISERROR(N'نفّذ تحديث قاعدة البيانات أولاً لإضافة جدول ترتيب التنقل.',16,1);
                    ELSE BEGIN
                        DECLARE @result int;
                        EXEC @result=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000;
                        IF @result<0 RAISERROR(N'تعذر حفظ ترتيب التنقل. أعد المحاولة.',16,1);
                    END;", connection, transaction))
                {
                    command.Parameters.Add("@resource", SqlDbType.NVarChar, 255).Value = "PetroX.NavigationOrder:" + screen;
                    command.Parameters.Add("@screen", SqlDbType.NVarChar, 180).Value = screen;
                    command.ExecuteNonQuery();
                }
                var history = OperationHistory.CaptureSettings(transaction, "ترتيب التنقل", 1, @"
                    SELECT @screen [الشاشة];
                    SELECT FieldKey [الحقل],SortOrder [الترتيب] FROM dbo.tblScreenNavigationOrder WITH(UPDLOCK,HOLDLOCK)
                    WHERE ScreenKey=@screen ORDER BY SortOrder,FieldKey;",
                    new SqlParameter("@screen", SqlDbType.NVarChar, 180) { Value = screen });
                using (var clear = new SqlCommand("DELETE dbo.tblScreenNavigationOrder WHERE ScreenKey=@screen", connection, transaction))
                {
                    clear.Parameters.Add("@screen", SqlDbType.NVarChar, 180).Value = screen;
                    clear.ExecuteNonQuery();
                }
                using (var command = new SqlCommand(@"INSERT dbo.tblScreenNavigationOrder
                    (ScreenKey,FieldKey,SortOrder,UpdatedByUserID) VALUES(@screen,@field,@position,@user);", connection, transaction))
                {
                    command.Parameters.Add("@screen", SqlDbType.NVarChar, 180).Value = screen;
                    var field = command.Parameters.Add("@field", SqlDbType.NVarChar, 240);
                    var position = command.Parameters.Add("@position", SqlDbType.Int);
                    command.Parameters.Add("@user", SqlDbType.BigInt).Value = long.TryParse(clsSettings.userID, out long user) ? (object)user : DBNull.Value;
                    for (int index = 0; index < fields.Length; index++)
                    {
                        field.Value = fields[index]; position.Value = index; command.ExecuteNonQuery();
                    }
                }
                history?.Complete("تعديل");
                transaction.Commit();
            }
        }
    }
}
