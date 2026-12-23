using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace dataAcess
{
    /// <summary>One effective profile per login branch. All reads and writes are explicitly branch-scoped.</summary>
    public static class BranchGrantStore
    {
        internal const string MigrationKey = "Maintenance/011-branch-permissions.sql";
        private const string UpdateRequired = "شغّل تحديث قاعدة البيانات أولاً لتجهيز صلاحيات الفروع.";

        // The catalog is supplied by the executable, never discovered by constructing forms.
        // Synchronize it under the same transaction and lock as the migration receipt.
        internal static async Task<bool> SyncCatalogAsync(DbTransaction transaction, CancellationToken token)
        {
            var catalog = new XElement("catalog");
            void Add(PermissionNode node, string parent, int index)
            {
                if (string.IsNullOrWhiteSpace(node.Key) || node.Key.Length > 300 ||
                    string.IsNullOrWhiteSpace(node.Caption) || node.Caption.Length > 500)
                    throw new InvalidOperationException("تعريف صلاحية غير صالح " + node.Key);
                catalog.Add(new XElement("p", new XAttribute("k", node.Key), new XAttribute("p", parent),
                    new XAttribute("c", node.Caption), new XAttribute("i", index)));
                for (int i = 0; i < node.Children.Count; i++) Add(node.Children[i], node.Key, i);
            }
            Add(PermissionCatalog.Root, "", 0);
            using var command = transaction.Connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandTimeout = 180;
            command.CommandText = @"
DECLARE @items TABLE (PermissionKey nvarchar(300) COLLATE Latin1_General_100_BIN2 PRIMARY KEY,
    ParentKey nvarchar(300) COLLATE Latin1_General_100_BIN2, Caption nvarchar(500), SortIndex int);
INSERT @items SELECT p.value('@k','nvarchar(300)'),NULLIF(p.value('@p','nvarchar(300)'),N''),
    p.value('@c','nvarchar(500)'),p.value('@i','int') FROM @catalog.nodes('/catalog/p') AS nodes(p);
DECLARE @changed int=0;
INSERT dbo.tblPermissionCatalog(PermissionKey,ParentKey,Caption,SortIndex)
    SELECT * FROM @items i WHERE NOT EXISTS (SELECT 1 FROM dbo.tblPermissionCatalog c WHERE c.PermissionKey=i.PermissionKey);
SET @changed=@@ROWCOUNT;
UPDATE c SET ParentKey=i.ParentKey,Caption=i.Caption,SortIndex=i.SortIndex
    FROM dbo.tblPermissionCatalog c JOIN @items i ON i.PermissionKey=c.PermissionKey
    WHERE ISNULL(i.ParentKey,N'')<>ISNULL(c.ParentKey,N'') OR i.Caption COLLATE Latin1_General_100_BIN2<>c.Caption OR i.SortIndex<>c.SortIndex;
SET @changed=@changed+@@ROWCOUNT;
DELETE c FROM dbo.tblPermissionCatalog c WHERE NOT EXISTS (SELECT 1 FROM @items i WHERE i.PermissionKey=c.PermissionKey);
SELECT @changed+@@ROWCOUNT;";
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@catalog";
            parameter.DbType = DbType.Xml;
            parameter.Value = catalog.ToString(SaveOptions.DisableFormatting);
            command.Parameters.Add(parameter);
            return Convert.ToInt32(await command.ExecuteScalarAsync(token).ConfigureAwait(false)) > 0;
        }

        // One indexed lookup at login. An empty personal profile intentionally suppresses group grants.
        public static HashSet<string> Load(long userId, long groupId, long branchId)
            => Read(userId, groupId, branchId, out _);

        public static HashSet<string> Read(long userId, long groupId, long branchId, out bool personal)
        {
            personal = false;
            if (branchId <= 0 || (!clsSettings.IsAdministrationBranch && branchId != clsSettings.BranchID))
                throw new InvalidOperationException("يمكنك اختيار فرع تسجيل الدخول فقط.");
            using var connection = dataAccessLayer.CreateConnection();
            using var command = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblPermissionProfiles',N'U') IS NULL OR OBJECT_ID(N'dbo.tblPermissionGrants',N'U') IS NULL
BEGIN SELECT N'?' AS SubjectKind, NULL AS PermissionKey; RETURN; END;
;WITH chosen AS
(
    SELECT TOP(1) p.ID,p.SubjectKind FROM dbo.tblPermissionProfiles p
    WHERE p.BranchID=@branch AND ((@user>0 AND p.SubjectKind='U' AND p.SubjectID=@user)
        OR (p.SubjectKind='G' AND p.SubjectID=@group))
    AND (@user=0 OR EXISTS(SELECT 1 FROM dbo.tblUsersBranches b
        JOIN dbo.tbl_PermissionsGroup_users g ON g.UserID=b.UserID
        WHERE b.BranchID=@branch AND b.UserID=@user AND g.GroupID=@group))
    ORDER BY p.SubjectKind DESC
)
SELECT p.SubjectKind,g.PermissionKey FROM chosen p LEFT JOIN dbo.tblPermissionGrants g ON g.ProfileID=p.ID;", connection);
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = userId;
            command.Parameters.Add("@group", SqlDbType.BigInt).Value = groupId;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branchId;
            connection.Open();
            var grants = new HashSet<string>(StringComparer.Ordinal);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                string kind = reader.GetString(0);
                if (kind == "?") return null;
                personal = kind == "U";
                if (!reader.IsDBNull(1)) grants.Add(reader.GetString(1));
            }
            return grants;
        }

        // A group can be configured before it has members. Individual choices are limited to
        // exactly the user's login links, including users shared by multiple branches.
        private const string GroupFilter = @"(@admin=1 OR (g.ID<>1 AND g.GroupName<>N'مدراء النظام'))
AND (@branch=1 OR g.BranchID IN (1,@branch) OR EXISTS
    (SELECT 1 FROM dbo.tbl_PermissionsGroup_users m JOIN dbo.tblUsersBranches b ON b.UserID=m.UserID
    WHERE m.GroupID=g.ID AND b.BranchID=@branch))";

        public static DataSet Directory()
        {
            if (clsSettings.BranchID <= 0) throw new InvalidOperationException("سجّل الدخول إلى أحد الفروع أولاً.");
            using var connection = dataAccessLayer.CreateConnection();
            using var command = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblPermissionProfiles',N'U') IS NULL RETURN;
SELECT g.ID AS GroupID,g.GroupName,
    CAST(CASE WHEN g.ID=1 OR g.GroupName=N'مدراء النظام' THEN 1 ELSE 0 END AS bit) AS IsAdmin
FROM dbo.tbl_PermissionsGroup g WHERE " + GroupFilter + @" ORDER BY IsAdmin,g.GroupName,g.ID;
SELECT u.ID AS UserID,u.UserName,m.GroupID,b.BranchID,
    CAST(CASE WHEN u.UserName=N'مدير النظام' OR g.ID=1 OR g.GroupName=N'مدراء النظام' THEN 1 ELSE 0 END AS bit) AS IsAdmin
FROM dbo.tblUsers u
JOIN dbo.tbl_PermissionsGroup_users m ON m.UserID=u.ID JOIN dbo.tbl_PermissionsGroup g ON g.ID=m.GroupID
JOIN dbo.tblUsersBranches b ON b.UserID=u.ID
WHERE (@branch=1 OR b.BranchID=@branch) AND (@admin=1 OR (u.UserName<>N'مدير النظام' AND g.ID<>1 AND g.GroupName<>N'مدراء النظام'))
ORDER BY IsAdmin,u.UserName,u.ID,b.BranchID;
SELECT b.ID AS BranchID,COALESCE(NULLIF(b.BranchNameArabic,N''),NULLIF(b.BranchNameEnglish,N''),CONVERT(nvarchar(30),b.ID)) AS Caption
    FROM dbo.tblBranches b WHERE @branch=1 OR b.ID=@branch ORDER BY b.ID;", connection);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = clsSettings.BranchID;
            command.Parameters.Add("@admin", SqlDbType.Bit).Value = BranchPermissions.IsAdministrator;
            using var adapter = new SqlDataAdapter(command);
            var data = new DataSet();
            adapter.Fill(data);
            if (data.Tables.Count != 3) throw new InvalidOperationException(UpdateRequired);
            data.Tables[0].TableName = "Groups";
            data.Tables[1].TableName = "Links";
            data.Tables[2].TableName = "Branches";
            return data;
        }

        // Revalidate the selected links in the transaction, including a group reassignment
        // between display and save. All selected branches commit together.
        public static void Save(long userId, long groupId, IEnumerable<long> branchIds,
            IEnumerable<string> keys, bool inherit = false)
        {
            var branches = branchIds.Distinct().ToArray();
            if (branches.Length == 0 || branches.Any(id => id <= 0)) throw new InvalidOperationException("اختر فرعاً للحفظ.");
            if (!clsSettings.IsAdministrationBranch && (branches.Length != 1 || branches[0] != clsSettings.BranchID))
                throw new InvalidOperationException("يمكنك حفظ صلاحيات فرع تسجيل الدخول فقط.");
            if (groupId <= 0 || userId < 0 || (inherit && userId == 0))
                throw new InvalidOperationException("اختر المجموعة أو المستخدم أولاً.");
            var selection = new XElement("selection",
                branches.Select(id => new XElement("b", id)),
                keys.Distinct(StringComparer.Ordinal).Select(key => new XElement("k", key)));
            using var connection = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            // Profiles are replaced wholesale. Read grants by their stable subject and branch keys.
            var history = branches.OrderBy(b => b).Select(branch => OperationHistory.CaptureSettings(transaction,
                userId > 0 ? "صلاحيات المستخدم" : "صلاحيات المجموعة", userId > 0 ? userId : groupId, @"
                SELECT @id [الرقم], @target [الفرع], CASE WHEN p.ID IS NULL THEN N'افتراضي' ELSE N'مخصص' END [نوع الصلاحيات]
                FROM (SELECT 1 AS n) seed LEFT JOIN dbo.tblPermissionProfiles p WITH(UPDLOCK,HOLDLOCK)
                    ON p.BranchID=@target AND p.SubjectKind=@kind AND p.SubjectID=@id;
                SELECT g.PermissionKey [رمز الصلاحية],c.Caption [الصلاحية]
                FROM dbo.tblPermissionProfiles p JOIN dbo.tblPermissionGrants g ON g.ProfileID=p.ID
                LEFT JOIN dbo.tblPermissionCatalog c ON c.PermissionKey=g.PermissionKey
                WHERE p.BranchID=@target AND p.SubjectKind=@kind AND p.SubjectID=@id ORDER BY g.PermissionKey;",
                new SqlParameter("@target", SqlDbType.BigInt) { Value = branch },
                new SqlParameter("@kind", SqlDbType.Char, 1) { Value = userId > 0 ? "U" : "G" })).ToArray();
            using var command = new SqlCommand(@"
SET XACT_ABORT ON;
DECLARE @branches TABLE(ID bigint PRIMARY KEY);
INSERT @branches SELECT n.value('.','bigint') FROM @selection.nodes('/selection/b') AS nodes(n);
IF EXISTS(SELECT 1 FROM @branches b WHERE (@branch<>1 AND b.ID<>@branch)
          OR NOT EXISTS (SELECT 1 FROM dbo.tblBranches t WHERE t.ID=b.ID)
          OR (@user>0 AND NOT EXISTS(SELECT 1 FROM dbo.tblUsersBranches l
             JOIN dbo.tblUsers u ON u.ID=l.UserID JOIN dbo.tbl_PermissionsGroup_users m ON m.UserID=u.ID
             WHERE l.UserID=@user AND (@admin=1 OR u.UserName<>N'مدير النظام') AND l.BranchID=b.ID AND m.GroupID=@group)))
    OR NOT EXISTS(SELECT 1 FROM dbo.tbl_PermissionsGroup g WHERE g.ID=@group AND " + GroupFilter + @")
BEGIN RAISERROR(N'تغيّرت المجموعة أو الفروع المتاحة. اضغط تحديث وأعد الاختيار.',16,1); RETURN; END;
DECLARE @kind char(1)=CASE WHEN @user>0 THEN 'U' ELSE 'G' END,
        @subject bigint=CASE WHEN @user>0 THEN @user ELSE @group END;
DELETE p FROM dbo.tblPermissionProfiles p JOIN @branches b ON b.ID=p.BranchID
    WHERE p.SubjectKind=@kind AND p.SubjectID=@subject;
IF @inherit=1 RETURN;
DECLARE @profiles TABLE (ID bigint PRIMARY KEY);
INSERT dbo.tblPermissionProfiles(BranchID,SubjectKind,SubjectID,ChangedBy,ChangedAt) OUTPUT inserted.ID INTO @profiles
    SELECT ID,@kind,@subject,@editor,SYSUTCDATETIME() FROM @branches;
INSERT dbo.tblPermissionGrants(ProfileID,PermissionKey)
    SELECT p.ID,n.value('.','nvarchar(300)') FROM @selection.nodes('/selection/k') AS nodes(n) CROSS JOIN @profiles p;", connection, transaction);
            command.Parameters.Add("@selection", SqlDbType.Xml).Value = selection.ToString(SaveOptions.DisableFormatting);
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = userId;
            command.Parameters.Add("@group", SqlDbType.BigInt).Value = groupId;
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = clsSettings.BranchID;
            command.Parameters.Add("@editor", SqlDbType.BigInt).Value = Convert.ToInt64(clsSettings.userID);
            command.Parameters.Add("@admin", SqlDbType.Bit).Value = BranchPermissions.IsAdministrator;
            command.Parameters.Add("@inherit", SqlDbType.Bit).Value = inherit;
            command.ExecuteNonQuery();
            foreach (var change in history) change?.Complete("تعديل");
            transaction.Commit();
        }
    }
}
