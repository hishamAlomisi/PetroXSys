using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using dataAcess;

namespace Station_System.PL
{
    internal sealed class UserBranchSnapshot
    {
        internal long UserID;
        internal long? BranchID;
        internal long? DefaultBranchID;
        internal Dictionary<long, byte[]> Versions = new Dictionary<long, byte[]>();

        internal static UserBranchSnapshot Capture(DataRow user, DataTable links)
        {
            return new UserBranchSnapshot
            {
                UserID = Convert.ToInt64(user["UserID"]),
                BranchID = user.Field<long?>("BranchID"),
                DefaultBranchID = user.Field<long?>("DefaultBranchID"),
                Versions = links.AsEnumerable().Where(row => row.Field<long>("UserID") == Convert.ToInt64(user["UserID"]))
                    .ToDictionary(row => row.Field<long>("ID"), row => (byte[])row["LinkVersion"])
            };
        }
    }

    internal sealed class LoginBranch
    {
        internal long ID;
        internal string Name;
        internal long? AccountID;
    }

    internal static class UserBranchesRepository
    {
        internal const int NotesLength = 1000;
        private const string BranchCaption = "COALESCE(NULLIF(b.BranchNameArabic,N''),NULLIF(b.BranchNameEnglish,N''),CONVERT(nvarchar(30),b.ID))";

        private static void RequireSchema(SqlConnection connection)
        {
            using var command = new SqlCommand("SELECT CASE WHEN OBJECT_ID(N'dbo.tblUsersBranches',N'U') IS NOT NULL AND COL_LENGTH(N'dbo.tblUsers',N'DefaultBranchID') IS NOT NULL THEN 1 ELSE 0 END", connection);
            if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                throw new InvalidOperationException("شغّل تحديث البيانات من شاشة الإعداد الأولي لتجهيز ربط المستخدمين بالفروع.");
        }

        internal static DataSet Load()
        {
            if (clsSettings.BranchID <= 0) throw new InvalidOperationException("سجّل الدخول إلى أحد الفروع أولاً.");
            using var connection = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            RequireSchema(connection);
            using var command = new SqlCommand(@"SELECT u.ID AS UserID,u.UserName,u.BranchID,u.DefaultBranchID,b.AccountID AS DefaultBranchAccountID,
    " + BranchCaption + @" AS DefaultBranchCaption
FROM dbo.tblUsers u LEFT JOIN dbo.tblBranches b ON b.ID=u.DefaultBranchID AND (@administration=1 OR b.ID=@branch)
WHERE @administration=1 OR u.BranchID IN (@administrationBranch,@branch) ORDER BY u.UserName,u.ID;
SELECT b.ID AS BranchID," + BranchCaption + @" AS BranchCaption,b.AccountID FROM dbo.tblBranches b
WHERE @administration=1 OR b.ID=@branch ORDER BY b.ID;
SELECT link.ID,link.UserID,link.BranchID,link.Notes,link.LinkVersion FROM dbo.tblUsersBranches link
JOIN dbo.tblUsers u ON u.ID=link.UserID
WHERE @administration=1 OR (u.BranchID IN (@administrationBranch,@branch) AND link.BranchID=@branch)
ORDER BY link.UserID,link.BranchID;", connection);
            command.Parameters.Add("@administration", SqlDbType.Bit).Value = clsSettings.IsAdministrationBranch;
            command.Parameters.Add("@administrationBranch", SqlDbType.BigInt).Value = clsSettings.AdministrationBranchID;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = clsSettings.BranchID;
            using var adapter = new SqlDataAdapter(command);
            var data = new DataSet();
            adapter.Fill(data);
            data.Tables[0].TableName = "Users";
            data.Tables[1].TableName = "Branches";
            data.Tables[2].TableName = "Links";
            return data;
        }

        internal static DataTable LoginChoices()
        {
            using var connection = dataAccessLayer.CreateConnection();
            connection.Open();
            RequireSchema(connection);
            using var command = new SqlCommand("SELECT b.ID AS BranchID," + BranchCaption + " AS BranchCaption FROM dbo.tblBranches b ORDER BY b.ID", connection);
            using var adapter = new SqlDataAdapter(command);
            var choices = new DataTable();
            adapter.Fill(choices);
            DataRow defaultChoice = choices.NewRow();
            defaultChoice["BranchID"] = 0L;
            defaultChoice["BranchCaption"] = "الفرع الافتراضي";
            choices.Rows.InsertAt(defaultChoice, 0);
            return choices;
        }

        internal static LoginBranch ResolveLogin(long userID, long selectedBranchID)
        {
            using var connection = dataAccessLayer.CreateConnection();
            connection.Open();
            RequireSchema(connection);
            using var command = new SqlCommand(@"SELECT b.ID," + BranchCaption + @" AS BranchCaption,b.AccountID
FROM dbo.tblUsers u
JOIN dbo.tblUsersBranches defaultLink ON defaultLink.UserID=u.ID AND defaultLink.BranchID=u.DefaultBranchID
JOIN dbo.tblUsersBranches link ON link.UserID=u.ID AND link.BranchID=CASE WHEN @selected=0 THEN u.DefaultBranchID ELSE @selected END
JOIN dbo.tblBranches b ON b.ID=link.BranchID
WHERE u.ID=@user;", connection);
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = userID;
            command.Parameters.Add("@selected", SqlDbType.BigInt).Value = selectedBranchID;
            using var reader = command.ExecuteReader();
            if (!reader.Read())
                throw new InvalidOperationException(selectedBranchID == 0
                    ? "رُفض الدخول: لم يُحدد لك فرع افتراضي متاح. راجع مسؤول النظام."
                    : "رُفض الدخول: تحقق من ربطك بالفرع المحدد وتعيين فرع افتراضي. راجع مسؤول النظام.");
            return new LoginBranch { ID = reader.GetInt64(0), Name = reader.GetString(1), AccountID = reader.IsDBNull(2) ? (long?)null : reader.GetInt64(2) };
        }

        internal static void ValidateSelection(IEnumerable<long> branches, long? defaultBranchID, string notes)
        {
            var selected = new HashSet<long>(branches);
            if (selected.Count == 0) throw new InvalidOperationException("حدد فرعاً واحداً على الأقل للمستخدم.");
            if (!defaultBranchID.HasValue || !selected.Contains(defaultBranchID.Value))
                throw new InvalidOperationException("يجب اختيار الفرع الافتراضي من الفروع المحددة للمستخدم.");
            if ((notes ?? "").Length > NotesLength) throw new InvalidOperationException("تجاوزت الملاحظات الطول المسموح.");
        }

        internal static void Save(UserBranchSnapshot original, long[] branches, long? defaultBranchID, string notes)
        {
            if (original == null) throw new InvalidOperationException("اختر المستخدم أولاً.");
            ValidateSelection(branches, defaultBranchID, notes);
            var selected = new HashSet<long>(branches);
            if (!clsSettings.IsAdministrationBranch && !selected.SetEquals(new[] { clsSettings.BranchID }))
                throw new InvalidOperationException("يمكنك ربط المستخدم بفرع تسجيل الدخول الحالي فقط.");
            using var connection = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            CheckSnapshot(connection, transaction, original);
            using var command = new SqlCommand { Connection = connection, Transaction = transaction };
            command.CommandText = "SELECT COUNT(*) FROM dbo.tblBranches WITH (HOLDLOCK) WHERE ID=@branch";
            command.Parameters.Add("@branch", SqlDbType.BigInt);
            foreach (long branch in selected)
            {
                command.Parameters["@branch"].Value = branch;
                if (Convert.ToInt32(command.ExecuteScalar()) != 1) throw new InvalidOperationException("تغيّرت قائمة الفروع. اضغط تحديث وأعد المحاولة.");
            }
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = original.UserID;
            command.Parameters.Add("@notes", SqlDbType.NVarChar, NotesLength).Value = string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes.Trim();
            // Only administration sees and replaces the entire set of mappings.
            OperationHistory expandedAccess = null;
            if (clsSettings.IsAdministrationBranch)
            {
                command.CommandText = "SELECT BranchID FROM dbo.tblUsersBranches WHERE UserID=@user";
                var existing = new HashSet<long>();
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) existing.Add(reader.GetInt64(0));
                // Expanding an existing branch selection can consist solely of INSERTs.
                // The UPDATE/DELETE triggers already cover changed notes and removed links.
                if (existing.Count > 0 && selected.Except(existing).Any())
                    expandedAccess = OperationHistory.CaptureSettings(transaction, "فروع المستخدم", original.UserID, @"
                        SELECT ID [الرقم],UserName [المستخدم] FROM dbo.tblUsers WHERE ID=@id;
                        SELECT b.ID [رقم الفرع],b.BranchNameArabic [اسم الفرع] FROM dbo.tblUsersBranches l
                        JOIN dbo.tblBranches b ON b.ID=l.BranchID WHERE l.UserID=@id ORDER BY b.ID;");
                foreach (long branch in existing.Except(selected))
                {
                    command.CommandText = "DELETE dbo.tblUsersBranches WHERE UserID=@user AND BranchID=@branch";
                    command.Parameters["@branch"].Value = branch;
                    command.ExecuteNonQuery();
                }
            }
            foreach (long branch in selected)
            {
                command.CommandText = @"UPDATE dbo.tblUsersBranches SET Notes=@notes WHERE UserID=@user AND BranchID=@branch;
IF @@ROWCOUNT=0 INSERT dbo.tblUsersBranches(UserID,BranchID,Notes) VALUES(@user,@branch,@notes);";
                command.Parameters["@branch"].Value = branch;
                command.ExecuteNonQuery();
            }
            command.CommandText = @"UPDATE u SET DefaultBranchID=@branch,DefaultBranchAccountID=b.AccountID
FROM dbo.tblUsers u JOIN dbo.tblBranches b ON b.ID=@branch WHERE u.ID=@user;";
            command.Parameters["@branch"].Value = defaultBranchID.Value;
            command.ExecuteNonQuery();
            expandedAccess?.Complete("تعديل");
            transaction.Commit();
        }

        internal static void Delete(UserBranchSnapshot original)
        {
            if (original == null || original.Versions.Count == 0) throw new InvalidOperationException("اختر سجل ربط أولاً.");
            using var connection = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            CheckSnapshot(connection, transaction, original);
            using var command = new SqlCommand(@"UPDATE dbo.tblUsers SET DefaultBranchID=NULL,DefaultBranchAccountID=NULL
WHERE ID=@user AND (@administration=1 OR DefaultBranchID=@branch);
DELETE dbo.tblUsersBranches WHERE UserID=@user AND (@administration=1 OR BranchID=@branch);", connection, transaction);
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = original.UserID;
            command.Parameters.Add("@administration", SqlDbType.Bit).Value = clsSettings.IsAdministrationBranch;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = clsSettings.BranchID;
            command.ExecuteNonQuery();
            transaction.Commit();
        }

        internal static bool CanWriteBranch(long? branchID) => clsSettings.BranchID > 0 &&
            (clsSettings.IsAdministrationBranch || branchID == clsSettings.BranchID);

        private static void CheckSnapshot(SqlConnection connection, SqlTransaction transaction, UserBranchSnapshot original)
        {
            using var command = new SqlCommand(@"SELECT DefaultBranchID,BranchID FROM dbo.tblUsers WITH (UPDLOCK,HOLDLOCK) WHERE ID=@user;
SELECT ID,LinkVersion FROM dbo.tblUsersBranches WITH (UPDLOCK,HOLDLOCK)
WHERE UserID=@user AND (@administration=1 OR BranchID=@branch) ORDER BY ID;", connection, transaction);
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = original.UserID;
            command.Parameters.Add("@administration", SqlDbType.Bit).Value = clsSettings.IsAdministrationBranch;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = clsSettings.BranchID;
            using var reader = command.ExecuteReader();
            string changed = "تغيّر ربط المستخدم بعد عرضه. اضغط تحديث وأعد المحاولة.";
            if (!reader.Read()) throw new InvalidOperationException(changed);
            long? branchID = reader.IsDBNull(1) ? (long?)null : reader.GetInt64(1);
            if (!CanWriteBranch(branchID))
                throw new InvalidOperationException("لا يمكن تعديل أو حذف ربط مستخدم لا يتبع فرع تسجيل الدخول الحالي. ادخل من فرع الإدارة لإدارة ربط مستخدمي الفروع الأخرى.");
            if (branchID != original.BranchID || (reader.IsDBNull(0) ? (long?)null : reader.GetInt64(0)) != original.DefaultBranchID)
                throw new InvalidOperationException(changed);
            reader.NextResult();
            int count = 0;
            while (reader.Read())
            {
                count++;
                if (!original.Versions.TryGetValue(reader.GetInt64(0), out byte[] version) || !version.SequenceEqual((byte[])reader[1]))
                    throw new InvalidOperationException(changed);
            }
            if (count != original.Versions.Count) throw new InvalidOperationException(changed);
        }
    }
}
