SET XACT_ABORT ON;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'InventoryParentAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD InventoryParentAccountNumber nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'WorkerParentAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD WorkerParentAccountNumber nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'BranchParentAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD BranchParentAccountNumber nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'PurchaseAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD PurchaseAccountNumber nvarchar(150) NULL;
GO
IF NOT EXISTS(SELECT 1 FROM dbo.tblPetroXConfigurationAdoptions WHERE Name=N'ConfiguredAccountParentsV1')
BEGIN
    UPDATE dbo.tblBasicSystemSettings SET
        InventoryParentAccountNumber=COALESCE(InventoryParentAccountNumber,(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1237' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        WorkerParentAccountNumber=COALESCE(WorkerParentAccountNumber,(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'12331' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        BranchParentAccountNumber=COALESCE(BranchParentAccountNumber,(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1221' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        PurchaseAccountNumber=COALESCE(PurchaseAccountNumber,(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'321' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        UpdatedAt=GETDATE()
    WHERE ID=1;
    INSERT dbo.tblPetroXConfigurationAdoptions(Name) VALUES(N'ConfiguredAccountParentsV1');
END;
