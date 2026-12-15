-- Run as part of the database update transaction. The desktop updater installs
-- the application's versioned PermissionCatalog in this same transaction.
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.tblPermissionCatalog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblPermissionCatalog
    (
        PermissionKey nvarchar(300) COLLATE Latin1_General_100_BIN2 NOT NULL,
        ParentKey nvarchar(300) COLLATE Latin1_General_100_BIN2 NULL,
        Caption nvarchar(500) NOT NULL,
        SortIndex int NOT NULL,
        CONSTRAINT PK_tblPermissionCatalog PRIMARY KEY (PermissionKey),
        CONSTRAINT FK_tblPermissionCatalog_Parent FOREIGN KEY (ParentKey)
            REFERENCES dbo.tblPermissionCatalog(PermissionKey)
    );

    -- Retire only the obsolete UI grants, keeping groups, memberships and
    -- branch eligibility intact. No grants are inferred from old control names.
    IF OBJECT_ID(N'dbo.tblRols', N'U') IS NOT NULL DELETE FROM dbo.tblRols;
    IF OBJECT_ID(N'dbo.tblPermissions', N'U') IS NOT NULL DELETE FROM dbo.tblPermissions;
END;

-- Even an empty profile is significant. An explicit user profile replaces
-- the group profile for exactly one branch, including when all rights are off.
IF OBJECT_ID(N'dbo.tblPermissionProfiles', N'U') IS NULL
    CREATE TABLE dbo.tblPermissionProfiles
    (
        ID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblPermissionProfiles PRIMARY KEY,
        BranchID bigint NOT NULL,
        SubjectKind char(1) NOT NULL,
        SubjectID bigint NOT NULL,
        ChangedBy bigint NOT NULL,
        ChangedAt datetime2(3) NOT NULL,
        CONSTRAINT FK_tblPermissionProfiles_Branch FOREIGN KEY (BranchID) REFERENCES dbo.tblBranches(ID),
        CONSTRAINT CK_tblPermissionProfiles_Kind CHECK (SubjectKind IN ('G','U')),
        CONSTRAINT UQ_tblPermissionProfiles_Target UNIQUE (BranchID, SubjectKind, SubjectID)
    );

IF OBJECT_ID(N'dbo.tblPermissionGrants', N'U') IS NULL
    CREATE TABLE dbo.tblPermissionGrants
    (
        ProfileID bigint NOT NULL,
        PermissionKey nvarchar(300) COLLATE Latin1_General_100_BIN2 NOT NULL,
        CONSTRAINT PK_tblPermissionGrants PRIMARY KEY (ProfileID, PermissionKey),
        CONSTRAINT FK_tblPermissionGrants_Profile FOREIGN KEY (ProfileID)
            REFERENCES dbo.tblPermissionProfiles(ID) ON DELETE CASCADE,
        CONSTRAINT FK_tblPermissionGrants_Key FOREIGN KEY (PermissionKey)
            REFERENCES dbo.tblPermissionCatalog(PermissionKey) ON DELETE CASCADE
    );
GO
-- The polymorphic target cannot be enforced with a single FK. Clean up
-- all branches together, even for a profile with no checked permissions.
IF OBJECT_ID(N'dbo.TR_tblUsers_DeletePermissionProfiles',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER dbo.TR_tblUsers_DeletePermissionProfiles ON dbo.tblUsers AFTER DELETE AS RETURN;');
GO
ALTER TRIGGER dbo.TR_tblUsers_DeletePermissionProfiles ON dbo.tblUsers AFTER DELETE AS
BEGIN
    SET NOCOUNT ON;
    DELETE p FROM dbo.tblPermissionProfiles p JOIN deleted d ON d.ID=p.SubjectID WHERE p.SubjectKind='U';
END;
GO
IF OBJECT_ID(N'dbo.TR_tbl_PermissionsGroup_DeletePermissionProfiles',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER dbo.TR_tbl_PermissionsGroup_DeletePermissionProfiles ON dbo.tbl_PermissionsGroup AFTER DELETE AS RETURN;');
GO
ALTER TRIGGER dbo.TR_tbl_PermissionsGroup_DeletePermissionProfiles ON dbo.tbl_PermissionsGroup AFTER DELETE AS
BEGIN
    SET NOCOUNT ON;
    DELETE p FROM dbo.tblPermissionProfiles p JOIN deleted d ON d.ID=p.SubjectID WHERE p.SubjectKind='G';
END;
