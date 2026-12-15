SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'[dbo].[TR_tbl_PermissionsGroup_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tbl_PermissionsGroup_RecordBranch] ON [dbo].[tbl_PermissionsGroup] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tbl_PermissionsGroup_RecordBranch] ON [dbo].[tbl_PermissionsGroup] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tbl_PermissionsGroup_users_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tbl_PermissionsGroup_users_RecordBranch] ON [dbo].[tbl_PermissionsGroup_users] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tbl_PermissionsGroup_users_RecordBranch] ON [dbo].[tbl_PermissionsGroup_users] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tbl_users_accounts_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tbl_users_accounts_RecordBranch] ON [dbo].[tbl_users_accounts] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tbl_users_accounts_RecordBranch] ON [dbo].[tbl_users_accounts] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblAccountNotificationDocuments_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblAccountNotificationDocuments_RecordBranch] ON [dbo].[tblAccountNotificationDocuments] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblAccountNotificationDocuments_RecordBranch] ON [dbo].[tblAccountNotificationDocuments] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblAccountNotificationPhones_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblAccountNotificationPhones_RecordBranch] ON [dbo].[tblAccountNotificationPhones] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblAccountNotificationPhones_RecordBranch] ON [dbo].[tblAccountNotificationPhones] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblAccountNotifications_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblAccountNotifications_RecordBranch] ON [dbo].[tblAccountNotifications] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblAccountNotifications_RecordBranch] ON [dbo].[tblAccountNotifications] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblAccounts_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblAccounts_RecordBranch] ON [dbo].[tblAccounts] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblAccounts_RecordBranch] ON [dbo].[tblAccounts] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblAccountsGroups_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblAccountsGroups_RecordBranch] ON [dbo].[tblAccountsGroups] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblAccountsGroups_RecordBranch] ON [dbo].[tblAccountsGroups] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblAccountsInfo_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblAccountsInfo_RecordBranch] ON [dbo].[tblAccountsInfo] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblAccountsInfo_RecordBranch] ON [dbo].[tblAccountsInfo] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblBasicSystemSettings_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblBasicSystemSettings_RecordBranch] ON [dbo].[tblBasicSystemSettings] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblBasicSystemSettings_RecordBranch] ON [dbo].[tblBasicSystemSettings] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblCurrencies_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblCurrencies_RecordBranch] ON [dbo].[tblCurrencies] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblCurrencies_RecordBranch] ON [dbo].[tblCurrencies] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblDashboardUserAccess_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblDashboardUserAccess_RecordBranch] ON [dbo].[tblDashboardUserAccess] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblDashboardUserAccess_RecordBranch] ON [dbo].[tblDashboardUserAccess] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblDashboardUserItems_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblDashboardUserItems_RecordBranch] ON [dbo].[tblDashboardUserItems] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblDashboardUserItems_RecordBranch] ON [dbo].[tblDashboardUserItems] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblDisplaySettings_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblDisplaySettings_RecordBranch] ON [dbo].[tblDisplaySettings] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblDisplaySettings_RecordBranch] ON [dbo].[tblDisplaySettings] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblDocumentsFunds_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblDocumentsFunds_RecordBranch] ON [dbo].[tblDocumentsFunds] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblDocumentsFunds_RecordBranch] ON [dbo].[tblDocumentsFunds] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblMaterials_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblMaterials_RecordBranch] ON [dbo].[tblMaterials] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblMaterials_RecordBranch] ON [dbo].[tblMaterials] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblPresentationDefaults_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblPresentationDefaults_RecordBranch] ON [dbo].[tblPresentationDefaults] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblPresentationDefaults_RecordBranch] ON [dbo].[tblPresentationDefaults] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblProtectedAccountsExceptions_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblProtectedAccountsExceptions_RecordBranch] ON [dbo].[tblProtectedAccountsExceptions] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblProtectedAccountsExceptions_RecordBranch] ON [dbo].[tblProtectedAccountsExceptions] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblRegions_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblRegions_RecordBranch] ON [dbo].[tblRegions] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblRegions_RecordBranch] ON [dbo].[tblRegions] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblRols_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblRols_RecordBranch] ON [dbo].[tblRols] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblRols_RecordBranch] ON [dbo].[tblRols] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblScreenNavigationOrder_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblScreenNavigationOrder_RecordBranch] ON [dbo].[tblScreenNavigationOrder] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblScreenNavigationOrder_RecordBranch] ON [dbo].[tblScreenNavigationOrder] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblUserGroup_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblUserGroup_RecordBranch] ON [dbo].[tblUserGroup] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblUserGroup_RecordBranch] ON [dbo].[tblUserGroup] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblUsers_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblUsers_RecordBranch] ON [dbo].[tblUsers] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblUsers_RecordBranch] ON [dbo].[tblUsers] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF SUBSTRING(CONTEXT_INFO(),13,4)=0x50415353 AND DATALENGTH(CONTEXT_INFO())>=24
       AND UPDATE(UserPassword) AND NOT (UPDATE([ID]) OR UPDATE([UserName]) OR UPDATE([UserGroupID]) OR UPDATE([UserState]) OR UPDATE([Notes]) OR UPDATE([ComputersList]) OR UPDATE([UserID]) OR UPDATE([EnterTime]) OR UPDATE([DefaultBranchID]) OR UPDATE([DefaultBranchAccountID]) OR UPDATE([BranchID]))
       AND EXISTS (SELECT 1 FROM inserted)
       AND NOT EXISTS (SELECT 1 FROM deleted WHERE ID<>CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)))
       AND NOT EXISTS (SELECT 1 FROM inserted WHERE ID<>CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)))
        RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblWebDisplaySettings_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblWebDisplaySettings_RecordBranch] ON [dbo].[tblWebDisplaySettings] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblWebDisplaySettings_RecordBranch] ON [dbo].[tblWebDisplaySettings] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblWorkTimes_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblWorkTimes_RecordBranch] ON [dbo].[tblWorkTimes] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblWorkTimes_RecordBranch] ON [dbo].[tblWorkTimes] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[petrox_api].[TR_PayrollPostings_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [petrox_api].[TR_PayrollPostings_RecordBranch] ON [petrox_api].[PayrollPostings] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [petrox_api].[TR_PayrollPostings_RecordBranch] ON [petrox_api].[PayrollPostings] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[petrox_api].[TR_Requests_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [petrox_api].[TR_Requests_RecordBranch] ON [petrox_api].[Requests] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [petrox_api].[TR_Requests_RecordBranch] ON [petrox_api].[Requests] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[petrox_api].[TR_VoucherReferences_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [petrox_api].[TR_VoucherReferences_RecordBranch] ON [petrox_api].[VoucherReferences] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [petrox_api].[TR_VoucherReferences_RecordBranch] ON [petrox_api].[VoucherReferences] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblAccountsSlating_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblAccountsSlating_RecordBranch] ON [dbo].[tblAccountsSlating] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblAccountsSlating_RecordBranch] ON [dbo].[tblAccountsSlating] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblAjoor_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblAjoor_RecordBranch] ON [dbo].[tblAjoor] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblAjoor_RecordBranch] ON [dbo].[tblAjoor] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblAmanatSpend_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblAmanatSpend_RecordBranch] ON [dbo].[tblAmanatSpend] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblAmanatSpend_RecordBranch] ON [dbo].[tblAmanatSpend] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblAmanatStore_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblAmanatStore_RecordBranch] ON [dbo].[tblAmanatStore] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblAmanatStore_RecordBranch] ON [dbo].[tblAmanatStore] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblBuiesEntries_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblBuiesEntries_RecordBranch] ON [dbo].[tblBuiesEntries] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblBuiesEntries_RecordBranch] ON [dbo].[tblBuiesEntries] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblBuiesEntriesDetails_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblBuiesEntriesDetails_RecordBranch] ON [dbo].[tblBuiesEntriesDetails] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblBuiesEntriesDetails_RecordBranch] ON [dbo].[tblBuiesEntriesDetails] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblBuyCurrencies_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblBuyCurrencies_RecordBranch] ON [dbo].[tblBuyCurrencies] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblBuyCurrencies_RecordBranch] ON [dbo].[tblBuyCurrencies] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblBuyMaterials_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblBuyMaterials_RecordBranch] ON [dbo].[tblBuyMaterials] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblBuyMaterials_RecordBranch] ON [dbo].[tblBuyMaterials] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblChangePrice_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblChangePrice_RecordBranch] ON [dbo].[tblChangePrice] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblChangePrice_RecordBranch] ON [dbo].[tblChangePrice] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblConforming_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblConforming_RecordBranch] ON [dbo].[tblConforming] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblConforming_RecordBranch] ON [dbo].[tblConforming] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblDailySalesPaymentDetails_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblDailySalesPaymentDetails_RecordBranch] ON [dbo].[tblDailySalesPaymentDetails] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblDailySalesPaymentDetails_RecordBranch] ON [dbo].[tblDailySalesPaymentDetails] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblEmployees_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblEmployees_RecordBranch] ON [dbo].[tblEmployees] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblEmployees_RecordBranch] ON [dbo].[tblEmployees] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblEntries_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblEntries_RecordBranch] ON [dbo].[tblEntries] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblEntries_RecordBranch] ON [dbo].[tblEntries] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblEntriesDetails_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblEntriesDetails_RecordBranch] ON [dbo].[tblEntriesDetails] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblEntriesDetails_RecordBranch] ON [dbo].[tblEntriesDetails] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblFirstAmountMaterials_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblFirstAmountMaterials_RecordBranch] ON [dbo].[tblFirstAmountMaterials] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblFirstAmountMaterials_RecordBranch] ON [dbo].[tblFirstAmountMaterials] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblFundsInventory_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblFundsInventory_RecordBranch] ON [dbo].[tblFundsInventory] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblFundsInventory_RecordBranch] ON [dbo].[tblFundsInventory] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblHistory_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblHistory_RecordBranch] ON [dbo].[tblHistory] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblHistory_RecordBranch] ON [dbo].[tblHistory] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblImportEntries_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblImportEntries_RecordBranch] ON [dbo].[tblImportEntries] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblImportEntries_RecordBranch] ON [dbo].[tblImportEntries] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblImportEntriesDetails_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblImportEntriesDetails_RecordBranch] ON [dbo].[tblImportEntriesDetails] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblImportEntriesDetails_RecordBranch] ON [dbo].[tblImportEntriesDetails] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblIncomAmanat_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblIncomAmanat_RecordBranch] ON [dbo].[tblIncomAmanat] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblIncomAmanat_RecordBranch] ON [dbo].[tblIncomAmanat] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblLockProsesses_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblLockProsesses_RecordBranch] ON [dbo].[tblLockProsesses] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblLockProsesses_RecordBranch] ON [dbo].[tblLockProsesses] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblMaterialsPrices_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblMaterialsPrices_RecordBranch] ON [dbo].[tblMaterialsPrices] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblMaterialsPrices_RecordBranch] ON [dbo].[tblMaterialsPrices] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblMessages_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblMessages_RecordBranch] ON [dbo].[tblMessages] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblMessages_RecordBranch] ON [dbo].[tblMessages] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblMultiSpendingHeaders_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblMultiSpendingHeaders_RecordBranch] ON [dbo].[tblMultiSpendingHeaders] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblMultiSpendingHeaders_RecordBranch] ON [dbo].[tblMultiSpendingHeaders] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblMultiSpendingLines_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblMultiSpendingLines_RecordBranch] ON [dbo].[tblMultiSpendingLines] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblMultiSpendingLines_RecordBranch] ON [dbo].[tblMultiSpendingLines] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblPersonalInformation_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblPersonalInformation_RecordBranch] ON [dbo].[tblPersonalInformation] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblPersonalInformation_RecordBranch] ON [dbo].[tblPersonalInformation] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblPumps_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblPumps_RecordBranch] ON [dbo].[tblPumps] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblPumps_RecordBranch] ON [dbo].[tblPumps] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblReceiving_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblReceiving_RecordBranch] ON [dbo].[tblReceiving] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblReceiving_RecordBranch] ON [dbo].[tblReceiving] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblSellCurrencies_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblSellCurrencies_RecordBranch] ON [dbo].[tblSellCurrencies] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblSellCurrencies_RecordBranch] ON [dbo].[tblSellCurrencies] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblSettlement_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblSettlement_RecordBranch] ON [dbo].[tblSettlement] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblSettlement_RecordBranch] ON [dbo].[tblSettlement] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblSimpleTies_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblSimpleTies_RecordBranch] ON [dbo].[tblSimpleTies] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblSimpleTies_RecordBranch] ON [dbo].[tblSimpleTies] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblSpending_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblSpending_RecordBranch] ON [dbo].[tblSpending] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblSpending_RecordBranch] ON [dbo].[tblSpending] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_DailySalse_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_DailySalse_RecordBranch] ON [dbo].[tblStation_DailySalse] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_DailySalse_RecordBranch] ON [dbo].[tblStation_DailySalse] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_Entries_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_Entries_RecordBranch] ON [dbo].[tblStation_Entries] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_Entries_RecordBranch] ON [dbo].[tblStation_Entries] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_EntriesDetails_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_EntriesDetails_RecordBranch] ON [dbo].[tblStation_EntriesDetails] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_EntriesDetails_RecordBranch] ON [dbo].[tblStation_EntriesDetails] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_IncomingTankAllocation_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_IncomingTankAllocation_RecordBranch] ON [dbo].[tblStation_IncomingTankAllocation] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_IncomingTankAllocation_RecordBranch] ON [dbo].[tblStation_IncomingTankAllocation] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_ReturnDetails_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_ReturnDetails_RecordBranch] ON [dbo].[tblStation_ReturnDetails] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_ReturnDetails_RecordBranch] ON [dbo].[tblStation_ReturnDetails] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_ReturnEntries_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_ReturnEntries_RecordBranch] ON [dbo].[tblStation_ReturnEntries] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_ReturnEntries_RecordBranch] ON [dbo].[tblStation_ReturnEntries] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_ReturnTankAllocation_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_ReturnTankAllocation_RecordBranch] ON [dbo].[tblStation_ReturnTankAllocation] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_ReturnTankAllocation_RecordBranch] ON [dbo].[tblStation_ReturnTankAllocation] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_TankConsumptionSyncStatus_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_TankConsumptionSyncStatus_RecordBranch] ON [dbo].[tblStation_TankConsumptionSyncStatus] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_TankConsumptionSyncStatus_RecordBranch] ON [dbo].[tblStation_TankConsumptionSyncStatus] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_TankMovements_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_TankMovements_RecordBranch] ON [dbo].[tblStation_TankMovements] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_TankMovements_RecordBranch] ON [dbo].[tblStation_TankMovements] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_TankPumpLinkHistory_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_TankPumpLinkHistory_RecordBranch] ON [dbo].[tblStation_TankPumpLinkHistory] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_TankPumpLinkHistory_RecordBranch] ON [dbo].[tblStation_TankPumpLinkHistory] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_TankPumpStart_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_TankPumpStart_RecordBranch] ON [dbo].[tblStation_TankPumpStart] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_TankPumpStart_RecordBranch] ON [dbo].[tblStation_TankPumpStart] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_Tanks_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_Tanks_RecordBranch] ON [dbo].[tblStation_Tanks] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_Tanks_RecordBranch] ON [dbo].[tblStation_Tanks] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_TankSaleAllocatedMovement_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_TankSaleAllocatedMovement_RecordBranch] ON [dbo].[tblStation_TankSaleAllocatedMovement] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_TankSaleAllocatedMovement_RecordBranch] ON [dbo].[tblStation_TankSaleAllocatedMovement] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_TankSaleBillBoundary_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_TankSaleBillBoundary_RecordBranch] ON [dbo].[tblStation_TankSaleBillBoundary] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_TankSaleBillBoundary_RecordBranch] ON [dbo].[tblStation_TankSaleBillBoundary] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_TankSaleLinkSnapshot_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_TankSaleLinkSnapshot_RecordBranch] ON [dbo].[tblStation_TankSaleLinkSnapshot] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_TankSaleLinkSnapshot_RecordBranch] ON [dbo].[tblStation_TankSaleLinkSnapshot] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_TankSaleMovementLink_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_TankSaleMovementLink_RecordBranch] ON [dbo].[tblStation_TankSaleMovementLink] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_TankSaleMovementLink_RecordBranch] ON [dbo].[tblStation_TankSaleMovementLink] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblStation_TankSaleOrigin_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblStation_TankSaleOrigin_RecordBranch] ON [dbo].[tblStation_TankSaleOrigin] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblStation_TankSaleOrigin_RecordBranch] ON [dbo].[tblStation_TankSaleOrigin] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblWorkers_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblWorkers_RecordBranch] ON [dbo].[tblWorkers] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblWorkers_RecordBranch] ON [dbo].[tblWorkers] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblWorkersMaterials_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblWorkersMaterials_RecordBranch] ON [dbo].[tblWorkersMaterials] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblWorkersMaterials_RecordBranch] ON [dbo].[tblWorkersMaterials] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_LegacyMultiSpending_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_LegacyMultiSpending_RecordBranch] ON [dbo].[سند صرف متعدد] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_LegacyMultiSpending_RecordBranch] ON [dbo].[سند صرف متعدد] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[petrox_api].[TR_MessageAttempts_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [petrox_api].[TR_MessageAttempts_RecordBranch] ON [petrox_api].[MessageAttempts] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [petrox_api].[TR_MessageAttempts_RecordBranch] ON [petrox_api].[MessageAttempts] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[petrox_api].[TR_MessageDevices_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [petrox_api].[TR_MessageDevices_RecordBranch] ON [petrox_api].[MessageDevices] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [petrox_api].[TR_MessageDevices_RecordBranch] ON [petrox_api].[MessageDevices] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[petrox_api].[TR_MessageLeases_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [petrox_api].[TR_MessageLeases_RecordBranch] ON [petrox_api].[MessageLeases] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [petrox_api].[TR_MessageLeases_RecordBranch] ON [petrox_api].[MessageLeases] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[petrox_api].[TR_MessageReceipts_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [petrox_api].[TR_MessageReceipts_RecordBranch] ON [petrox_api].[MessageReceipts] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [petrox_api].[TR_MessageReceipts_RecordBranch] ON [petrox_api].[MessageReceipts] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
        RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'[dbo].[TR_tblMultiReceiptHeaders_RecordBranch]',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER [dbo].[TR_tblMultiReceiptHeaders_RecordBranch] ON [dbo].[tblMultiReceiptHeaders] AFTER UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER [dbo].[TR_tblMultiReceiptHeaders_RecordBranch] ON [dbo].[tblMultiReceiptHeaders] AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS (SELECT 1 FROM deleted) RETURN;

    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS (SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
END;
GO
