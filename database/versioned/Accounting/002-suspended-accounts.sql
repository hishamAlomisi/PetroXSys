IF OBJECT_ID(N'dbo.tblAccountsGroups', N'U') IS NOT NULL
    UPDATE dbo.tblAccountsGroups
    SET AccountsGroupName = N'حسابات مشتركة بين الفروع'
    WHERE ID = 6 AND AccountsGroupName = N'مجموعة حسابات المركز الرئيسي';
GO
IF OBJECT_ID(N'dbo.PetroX_RejectSuspendedPosting', N'TR') IS NULL
    EXEC(N'CREATE TRIGGER dbo.PetroX_RejectSuspendedPosting ON dbo.tblEntriesDetails AFTER INSERT, UPDATE AS RETURN;');
GO
ALTER TRIGGER dbo.PetroX_RejectSuspendedPosting ON dbo.tblEntriesDetails
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted AS item
        JOIN dbo.tblAccountsGroups AS accountGroup WITH (HOLDLOCK) ON accountGroup.ID = 5
        CROSS APPLY dbo.fn_split(CONVERT(nvarchar(max), accountGroup.AccountsList), ',') AS accountId
        WHERE LTRIM(RTRIM(accountId.value)) = CONVERT(nvarchar(25), item.AccountID)
    )
    BEGIN
        RAISERROR(N'الحساب موقف ولا يمكن التعامل معه.', 16, 1);
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        RETURN;
    END;
END;
GO
IF OBJECT_ID(N'dbo.PetroX_RejectSuspendedEntryStatus', N'TR') IS NULL
    EXEC(N'CREATE TRIGGER dbo.PetroX_RejectSuspendedEntryStatus ON dbo.tblEntries AFTER UPDATE AS RETURN;');
GO
ALTER TRIGGER dbo.PetroX_RejectSuspendedEntryStatus ON dbo.tblEntries
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(Debited) RETURN;
    IF EXISTS (
        SELECT 1
        FROM inserted AS newEntry
        JOIN deleted AS oldEntry ON oldEntry.ID = newEntry.ID
        JOIN dbo.tblEntriesDetails AS detail ON detail.ParentID = newEntry.ID
        JOIN dbo.tblAccountsGroups AS accountGroup WITH (HOLDLOCK) ON accountGroup.ID = 5
        CROSS APPLY dbo.fn_split(CONVERT(nvarchar(max), accountGroup.AccountsList), ',') AS accountId
        WHERE ISNULL(newEntry.Debited, 0) <> ISNULL(oldEntry.Debited, 0)
          AND LTRIM(RTRIM(accountId.value)) = CONVERT(nvarchar(25), detail.AccountID)
    )
    BEGIN
        RAISERROR(N'الحساب موقف ولا يمكن التعامل معه.', 16, 1);
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        RETURN;
    END;
END;
