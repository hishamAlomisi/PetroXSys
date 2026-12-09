SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.tblPermissions', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.tblRols', N'U') IS NOT NULL
BEGIN
    DECLARE @permissions TABLE (FormName nvarchar(100), ControlName nvarchar(100), FormCaption nvarchar(100),
        Caption nvarchar(100), ControlType nvarchar(100), ActionNumber varchar(1));
    INSERT @permissions VALUES
        (N'frm_container', N'branchDirectoryToolStripMenuItem', N'الصفحة الرئيسية', N'إدارة الفروع', N'System.Windows.Forms.ToolStripMenuItem', '6'),
        (N'frm_BranchDirectory', N'btnAdd', N'إدارة الفروع', N'إضافة', N'System.Windows.Forms.Button', '1'),
        (N'frm_BranchDirectory', N'btnEdit', N'إدارة الفروع', N'تعديل', N'System.Windows.Forms.Button', '3');

    INSERT dbo.tblPermissions
    SELECT p.FormName,p.ControlName,p.FormCaption,p.Caption,p.ControlType,p.ActionNumber FROM @permissions p
    WHERE NOT EXISTS(SELECT 1 FROM dbo.tblPermissions currentPermission
        WHERE currentPermission.ObjectName=p.FormName AND currentPermission.TheValues=p.ControlName);

    DECLARE @settingsMenu bigint=(SELECT TOP (1) ID FROM dbo.tblPermissions
        WHERE ObjectName=N'frm_container' AND TheValues=N'الاعداداتالعامةللنظامToolStripMenuItem' ORDER BY ID);
    INSERT dbo.tblRols (PermissionID, GroupID, RolStatu)
    SELECT permission.ID, sourceRole.GroupID, sourceRole.RolStatu
    FROM @permissions p JOIN dbo.tblPermissions permission ON permission.ObjectName=p.FormName AND permission.TheValues=p.ControlName
    CROSS JOIN dbo.tblRols sourceRole
    WHERE sourceRole.PermissionID=@settingsMenu AND NOT EXISTS (SELECT 1 FROM dbo.tblRols currentRole
        WHERE currentRole.PermissionID=permission.ID AND currentRole.GroupID=sourceRole.GroupID);
END;
