SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.tblUsersBranches', N'U') IS NULL
    CREATE TABLE dbo.tblUsersBranches
    (
        ID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblUsersBranches PRIMARY KEY,
        UserID bigint NOT NULL,
        BranchID bigint NOT NULL,
        Notes nvarchar(1000) NULL,
        LinkVersion rowversion NOT NULL,
        CONSTRAINT UQ_tblUsersBranches_User_Branch UNIQUE (UserID, BranchID),
        CONSTRAINT FK_tblUsersBranches_User FOREIGN KEY (UserID) REFERENCES dbo.tblUsers(ID) ON DELETE CASCADE,
        CONSTRAINT FK_tblUsersBranches_Branch FOREIGN KEY (BranchID) REFERENCES dbo.tblBranches(ID)
    );

IF COL_LENGTH(N'dbo.tblUsers', N'DefaultBranchID') IS NULL
    ALTER TABLE dbo.tblUsers ADD DefaultBranchID bigint NULL;
IF COL_LENGTH(N'dbo.tblUsers', N'DefaultBranchAccountID') IS NULL
    ALTER TABLE dbo.tblUsers ADD DefaultBranchAccountID bigint NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.extended_properties
    WHERE class=1 AND major_id=OBJECT_ID(N'dbo.tblUsersBranches') AND minor_id=0 AND name=N'PetroX.InitialUsersSeeded')
BEGIN
    DECLARE @headOffice bigint;
    SELECT TOP (1) @headOffice=b.ID FROM dbo.tblBranches b JOIN dbo.tblAccounts a ON a.ID=b.AccountID
    WHERE b.BranchNameArabic=N'المركز الرئيسي' AND a.FatherNumber='1221' ORDER BY b.ID;
    IF @headOffice IS NULL
    BEGIN
        RAISERROR(N'لم يتم تجهيز فرع المركز الرئيسي. نفّذ تحديث دليل الفروع أولاً.',16,1);
        RETURN;
    END;

    INSERT dbo.tblUsersBranches (UserID,BranchID)
    SELECT u.ID,b.ID FROM dbo.tblUsers u CROSS JOIN dbo.tblBranches b
    WHERE NOT EXISTS (SELECT 1 FROM dbo.tblUsersBranches currentLink WITH (UPDLOCK,HOLDLOCK)
        WHERE currentLink.UserID=u.ID AND currentLink.BranchID=b.ID);

    UPDATE dbo.tblUsers SET DefaultBranchID=@headOffice WHERE DefaultBranchID IS NULL;
    EXEC sys.sp_addextendedproperty @name=N'PetroX.InitialUsersSeeded', @value=1,
        @level0type=N'SCHEMA', @level0name=N'dbo', @level1type=N'TABLE', @level1name=N'tblUsersBranches';
END;

UPDATE u SET DefaultBranchAccountID=b.AccountID
FROM dbo.tblUsers u LEFT JOIN dbo.tblBranches b ON b.ID=u.DefaultBranchID
WHERE u.DefaultBranchAccountID<>b.AccountID OR (u.DefaultBranchAccountID IS NULL AND b.AccountID IS NOT NULL)
    OR (u.DefaultBranchAccountID IS NOT NULL AND b.AccountID IS NULL);

IF OBJECT_ID(N'dbo.FK_tblUsers_DefaultBranch', N'F') IS NULL
    ALTER TABLE dbo.tblUsers WITH CHECK ADD CONSTRAINT FK_tblUsers_DefaultBranch
        FOREIGN KEY (DefaultBranchID) REFERENCES dbo.tblBranches(ID);
IF OBJECT_ID(N'dbo.FK_tblUsers_DefaultBranchAccount', N'F') IS NULL
    ALTER TABLE dbo.tblUsers WITH CHECK ADD CONSTRAINT FK_tblUsers_DefaultBranchAccount
        FOREIGN KEY (DefaultBranchAccountID) REFERENCES dbo.tblAccounts(ID);
GO

IF OBJECT_ID(N'dbo.TR_tblUsers_DefaultBranchAccount', N'TR') IS NULL
    EXEC(N'CREATE TRIGGER dbo.TR_tblUsers_DefaultBranchAccount ON dbo.tblUsers AFTER INSERT,UPDATE AS RETURN;');
GO
ALTER TRIGGER dbo.TR_tblUsers_DefaultBranchAccount ON dbo.tblUsers AFTER INSERT,UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM inserted) RETURN;
    UPDATE u SET DefaultBranchAccountID=b.AccountID
    FROM dbo.tblUsers u JOIN inserted changed ON changed.ID=u.ID
    LEFT JOIN dbo.tblBranches b ON b.ID=u.DefaultBranchID
    WHERE u.DefaultBranchAccountID<>b.AccountID OR (u.DefaultBranchAccountID IS NULL AND b.AccountID IS NOT NULL)
        OR (u.DefaultBranchAccountID IS NOT NULL AND b.AccountID IS NULL);
END;
GO

IF OBJECT_ID(N'dbo.TR_tblBranches_DefaultBranchAccount', N'TR') IS NULL
    EXEC(N'CREATE TRIGGER dbo.TR_tblBranches_DefaultBranchAccount ON dbo.tblBranches AFTER UPDATE AS RETURN;');
GO
ALTER TRIGGER dbo.TR_tblBranches_DefaultBranchAccount ON dbo.tblBranches AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(AccountID)
        UPDATE u SET DefaultBranchAccountID=b.AccountID
        FROM dbo.tblUsers u JOIN inserted b ON b.ID=u.DefaultBranchID
        WHERE u.DefaultBranchAccountID<>b.AccountID OR (u.DefaultBranchAccountID IS NULL AND b.AccountID IS NOT NULL)
            OR (u.DefaultBranchAccountID IS NOT NULL AND b.AccountID IS NULL);
END;
GO

IF OBJECT_ID(N'dbo.tblPermissions', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.tblRols', N'U') IS NOT NULL
BEGIN
    DECLARE @permissions TABLE (FormName nvarchar(100),ControlName nvarchar(100),FormCaption nvarchar(100),
        Caption nvarchar(100),ControlType nvarchar(100),ActionNumber varchar(1));
    INSERT @permissions VALUES
        (N'frm_container',N'userBranchesToolStripMenuItem',N'الصفحة الرئيسية',N'ربط المستخدمين بالفروع',N'System.Windows.Forms.ToolStripMenuItem','6'),
        (N'frm_UserBranches',N'btnAdd',N'ربط المستخدمين بالفروع',N'إضافة',N'System.Windows.Forms.Button','1'),
        (N'frm_UserBranches',N'btnEdit',N'ربط المستخدمين بالفروع',N'تعديل',N'System.Windows.Forms.Button','3'),
        (N'frm_UserBranches',N'btnDelete',N'ربط المستخدمين بالفروع',N'حذف',N'System.Windows.Forms.Button','2');
    INSERT dbo.tblPermissions
    SELECT p.FormName,p.ControlName,p.FormCaption,p.Caption,p.ControlType,p.ActionNumber FROM @permissions p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.tblPermissions existing
        WHERE existing.ObjectName=p.FormName AND existing.TheValues=p.ControlName);

    DECLARE @usersMenu bigint=(SELECT TOP (1) ID FROM dbo.tblPermissions
        WHERE ObjectName=N'frm_container' AND TheValues=N'دليلالمستخدمينToolStripMenuItem' ORDER BY ID);
    INSERT dbo.tblRols (PermissionID,GroupID,RolStatu)
    SELECT permission.ID,sourceRole.GroupID,sourceRole.RolStatu
    FROM @permissions p JOIN dbo.tblPermissions permission ON permission.ObjectName=p.FormName AND permission.TheValues=p.ControlName
    JOIN dbo.tblRols sourceRole ON sourceRole.PermissionID=@usersMenu
    WHERE NOT EXISTS (SELECT 1 FROM dbo.tblRols existing
        WHERE existing.PermissionID=permission.ID AND existing.GroupID=sourceRole.GroupID);
END;
