using System;
using System.Data;
using System.Data.SqlClient;
using dataAcess;

namespace Station_System.PL
{
    internal static class UserAdministrationRepository
    {
        private const string SaveSql = @"
IF EXISTS (SELECT 1 FROM dbo.tblUsers WITH (UPDLOCK,HOLDLOCK) WHERE UserName=@name AND ID<>@user)
BEGIN
    RAISERROR(N'لا يمكن تكرار اسم المستخدم لمستخدم آخر.', 16, 1);
    RETURN;
END;
IF NOT EXISTS (SELECT 1 FROM dbo.tbl_PermissionsGroup WHERE ID=@permissionGroup)
BEGIN
    RAISERROR(N'مجموعة الصلاحيات المحددة غير موجودة.', 16, 1);
    RETURN;
END;

IF @user=0
BEGIN
    INSERT dbo.tblUsers(UserName,UserState,Notes,UserPassword,UserID,EnterTime,BranchID,DefaultBranchID)
        VALUES(@name,@state,@notes,'0',@changedBy,@entered,@branch,NULLIF(@branch,@administration));
    SET @user=CONVERT(bigint,SCOPE_IDENTITY());
    INSERT dbo.tbl_PermissionsGroup_users(GroupID,UserID) VALUES(@permissionGroup,@user);
    IF @branch<>@administration
        INSERT dbo.tblUsersBranches(UserID,BranchID) VALUES(@user,@branch);
END
ELSE
BEGIN
    UPDATE dbo.tblUsers SET UserName=@name,UserState=@state,Notes=@notes,UserID=@changedBy,BranchID=@branch
    WHERE ID=@user AND (@branch=@administration OR BranchID=@branch);
    IF @@ROWCOUNT<>1
    BEGIN
        RAISERROR(N'تعذّر تعديل المستخدم. حدّث السجلات وأعد اختيار المستخدم.', 16, 1);
        RETURN;
    END;
    UPDATE dbo.tbl_PermissionsGroup_users SET GroupID=@permissionGroup
    WHERE ID=@permissionLink AND UserID=@user AND (@branch=@administration OR BranchID=@branch);
    IF @@ROWCOUNT<>1
    BEGIN
        RAISERROR(N'تغيّر ربط مجموعة الصلاحيات. حدّث السجلات وأعد المحاولة.', 16, 1);
        RETURN;
    END;
END;";

        internal static void Save(long userID, long permissionLinkID, long permissionGroupID,
            string userName, string state, string notes)
        {
            if (clsSettings.BranchID <= 0) throw new InvalidOperationException("سجّل الدخول إلى أحد الفروع أولاً.");
            using var connection = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            using var command = new SqlCommand(SaveSql, connection, transaction);
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = userID;
            command.Parameters.Add("@permissionLink", SqlDbType.BigInt).Value = permissionLinkID;
            command.Parameters.Add("@permissionGroup", SqlDbType.BigInt).Value = permissionGroupID;
            command.Parameters.Add("@name", SqlDbType.NVarChar, -1).Value = userName;
            command.Parameters.Add("@state", SqlDbType.NVarChar, -1).Value = state;
            command.Parameters.Add("@notes", SqlDbType.NVarChar, -1).Value = notes;
            command.Parameters.Add("@changedBy", SqlDbType.BigInt).Value = Convert.ToInt64(clsSettings.userID);
            command.Parameters.Add("@entered", SqlDbType.VarChar, 50).Value = BusinessDate.SqlTimestamp(DateTime.Now);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = clsSettings.BranchID;
            command.Parameters.Add("@administration", SqlDbType.BigInt).Value = clsSettings.AdministrationBranchID;
            command.ExecuteNonQuery();
            transaction.Commit();
            ReferenceData.Invalidate(ReferenceKind.Permissions);
        }
    }
}
