-- Basic system settings installation, including saved account defaults from 2026-12-13.
-- Run the complete file in SSMS/sqlcmd; account IDs are resolved from account numbers.
-- 001-basic-settings.sql
-- Basic system configuration; stores account numbers, not account IDs.
BEGIN TRY
BEGIN TRANSACTION;

SET XACT_ABORT ON;
DECLARE @lockResult int;
EXEC @lockResult=sys.sp_getapplock @Resource=N'PetroX.BasicSystemSettings.schema',
    @LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=15000;
IF @lockResult<0 BEGIN RAISERROR(N'تعذر تهيئة الإعدادات الأساسية؛ أعد المحاولة.',16,1); RETURN; END;
IF OBJECT_ID(N'dbo.tblBasicSystemSettings',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblBasicSystemSettings
    (
        id smallint NOT NULL CONSTRAINT PK_tblBasicSystemSettings PRIMARY KEY
            CONSTRAINT CK_tblBasicSystemSettings_SingleRow CHECK(id=1),
        CashParentAccountNumber nvarchar(150) NULL,
        BankParentAccountNumber nvarchar(150) NULL,
        WalletParentAccountNumber nvarchar(150) NULL,
        SupplierParentAccountNumber nvarchar(150) NULL,
        CustomerParentAccountNumber nvarchar(150) NULL,
        SalesAccountNumber nvarchar(150) NULL,
        CostOfSalesAccountNumber nvarchar(150) NULL,
        SalesReturnsAccountNumber nvarchar(150) NULL,
        FuelPriceDifferenceAccountNumber nvarchar(150) NULL,
        SalesDiscountAccountNumber nvarchar(150) NULL,
        SalesUnloadingDifferenceAccountNumber nvarchar(150) NULL,
        PurchaseUnloadingDifferenceAccountNumber nvarchar(150) NULL,
        EvaporationDifferenceAccountNumber nvarchar(150) NULL,
        SalesTransportIncomeAccountNumber nvarchar(150) NULL,
        MaterialShortageSurplusIncomeAccountNumber nvarchar(150) NULL,
        UpdatedAt datetime NOT NULL CONSTRAINT DF_tblBasicSystemSettings_UpdatedAt DEFAULT(GETDATE())
    );
END;
IF NOT EXISTS(SELECT 1 FROM dbo.tblBasicSystemSettings WITH(UPDLOCK,HOLDLOCK) WHERE id=1)
BEGIN
    INSERT INTO dbo.tblBasicSystemSettings(id,CashParentAccountNumber,BankParentAccountNumber,WalletParentAccountNumber,SupplierParentAccountNumber,CustomerParentAccountNumber,SalesAccountNumber,CostOfSalesAccountNumber,SalesReturnsAccountNumber,FuelPriceDifferenceAccountNumber,SalesDiscountAccountNumber,SalesUnloadingDifferenceAccountNumber,PurchaseUnloadingDifferenceAccountNumber,EvaporationDifferenceAccountNumber,SalesTransportIncomeAccountNumber,MaterialShortageSurplusIncomeAccountNumber)
    SELECT 1,(SELECT TOP(1) LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber))) FROM dbo.tblAccounts WHERE LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber)))=N'1211' ORDER BY id),(SELECT TOP(1) LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber))) FROM dbo.tblAccounts WHERE LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber)))=N'1212' ORDER BY id),(SELECT TOP(1) LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber))) FROM dbo.tblAccounts WHERE LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber)))=N'1213' ORDER BY id),(SELECT TOP(1) LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber))) FROM dbo.tblAccounts WHERE LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber)))=N'232' ORDER BY id),(SELECT TOP(1) LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber))) FROM dbo.tblAccounts WHERE LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber)))=N'1236' ORDER BY id),(SELECT TOP(1) LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber))) FROM dbo.tblAccounts WHERE LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber)))=N'431' ORDER BY id),(SELECT TOP(1) LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber))) FROM dbo.tblAccounts WHERE LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber)))=N'328' ORDER BY id),(SELECT TOP(1) LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber))) FROM dbo.tblAccounts WHERE LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber)))=N'326' ORDER BY id),(SELECT TOP(1) LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber))) FROM dbo.tblAccounts WHERE LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber)))=N'329' ORDER BY id),NULL,NULL,NULL,NULL,NULL,(SELECT TOP(1) LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber))) FROM dbo.tblAccounts WHERE LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber)))=N'421' ORDER BY id);
END;

COMMIT TRANSACTION;
END TRY
BEGIN CATCH
IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
DECLARE @message nvarchar(4000); SET @message=ERROR_MESSAGE(); RAISERROR(@message,16,1);
END CATCH;
GO
-- 004-display-decimal-places.sql
BEGIN TRANSACTION;
GO
DECLARE @lockResult int;
EXEC @lockResult=sys.sp_getapplock @Resource=N'PetroX.BasicSystemSettings.schema', @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=15000;
IF @lockResult<0 BEGIN RAISERROR(N'تعذر تهيئة الإعدادات الأساسية.',16,1); RETURN; END;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings', N'DisplayDecimalPlaces') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD DisplayDecimalPlaces tinyint NOT NULL
        CONSTRAINT DF_BasicSettings_DisplayDecimalPlaces DEFAULT (3) WITH VALUES
        CONSTRAINT CK_BasicSettings_DisplayDecimalPlaces CHECK (DisplayDecimalPlaces BETWEEN 0 AND 9);
GO
COMMIT TRANSACTION;
GO
-- 006-difference-accounts.sql
BEGIN TRANSACTION;
GO
DECLARE @lockResult int;
EXEC @lockResult=sys.sp_getapplock @Resource=N'PetroX.BasicSystemSettings.schema',
    @LockMode=N'Exclusive', @LockOwner=N'Transaction', @LockTimeout=15000;
IF @lockResult<0 BEGIN RAISERROR(N'تعذر تهيئة الإعدادات الأساسية؛ أعد المحاولة.',16,1); RETURN; END;

IF COL_LENGTH(N'dbo.tblBasicSystemSettings', N'CustomerPurchaseDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD CustomerPurchaseDifferenceAccountNumber nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings', N'CustomerSaleDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD CustomerSaleDifferenceAccountNumber nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings', N'CurrencyExchangeDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD CurrencyExchangeDifferenceAccountNumber nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings', N'PurchaseDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD PurchaseDifferenceAccountNumber nvarchar(150) NULL;
GO
COMMIT TRANSACTION;
GO
-- 009-account-search-options.sql
BEGIN TRANSACTION;
GO
DECLARE @lockResult int;
EXEC @lockResult=sys.sp_getapplock @Resource=N'PetroX.BasicSystemSettings.schema',
    @LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000;
IF @lockResult<0 BEGIN RAISERROR(N'تعذر تهيئة إعدادات البحث عن الحسابات.',16,1); RETURN; END;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'AccountSearchMatchAnywhere') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD AccountSearchMatchAnywhere bit NOT NULL
        CONSTRAINT DF_BasicSettings_AccountSearchMatchAnywhere DEFAULT(1) WITH VALUES;
GO
COMMIT TRANSACTION;
GO
-- 014-configured-accounts.sql
BEGIN TRANSACTION;
GO
SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.tblBasicSystemSettings',N'U') IS NULL
    RAISERROR(N'جدول التهيئة الأساسية غير موجود.',16,1);
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'CurrencyPurchaseDifferenceAccountNumber') IS NULL
AND COL_LENGTH(N'dbo.tblBasicSystemSettings',N'CustomerPurchaseDifferenceAccountNumber') IS NOT NULL
    EXEC sys.sp_rename N'dbo.tblBasicSystemSettings.CustomerPurchaseDifferenceAccountNumber',N'CurrencyPurchaseDifferenceAccountNumber',N'COLUMN';
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'CurrencySaleDifferenceAccountNumber') IS NULL
AND COL_LENGTH(N'dbo.tblBasicSystemSettings',N'CustomerSaleDifferenceAccountNumber') IS NOT NULL
    EXEC sys.sp_rename N'dbo.tblBasicSystemSettings.CustomerSaleDifferenceAccountNumber',N'CurrencySaleDifferenceAccountNumber',N'COLUMN';
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'CashParentAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [CashParentAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'BankParentAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [BankParentAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'WalletParentAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [WalletParentAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'SupplierParentAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [SupplierParentAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'CustomerParentAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [CustomerParentAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'SalesAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [SalesAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'CostOfSalesAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [CostOfSalesAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'SalesReturnsAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [SalesReturnsAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'FuelPriceDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [FuelPriceDifferenceAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'SalesDiscountAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [SalesDiscountAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'SalesUnloadingDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [SalesUnloadingDifferenceAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'PurchaseUnloadingDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [PurchaseUnloadingDifferenceAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'EvaporationDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [EvaporationDifferenceAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'SalesTransportIncomeAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [SalesTransportIncomeAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'MaterialShortageSurplusIncomeAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [MaterialShortageSurplusIncomeAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'CurrencyPurchaseDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [CurrencyPurchaseDifferenceAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'CurrencySaleDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [CurrencySaleDifferenceAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'CurrencyExchangeDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [CurrencyExchangeDifferenceAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'PurchaseDifferenceAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [PurchaseDifferenceAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'InventoryAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [InventoryAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'SalaryAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [SalaryAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'AllowedDiscountAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [AllowedDiscountAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'EarnedDiscountAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [EarnedDiscountAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'CapitalAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [CapitalAccountNumber] nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'PurchaseFeesParentAccountNumber') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD [PurchaseFeesParentAccountNumber] nvarchar(150) NULL;
GO
IF NOT EXISTS(SELECT 1 FROM dbo.tblBasicSystemSettings WHERE ID=1)
    INSERT dbo.tblBasicSystemSettings(ID) VALUES(1);
IF OBJECT_ID(N'dbo.tblPetroXConfigurationAdoptions',N'U') IS NULL
    CREATE TABLE dbo.tblPetroXConfigurationAdoptions(Name nvarchar(150) NOT NULL PRIMARY KEY,AppliedAt datetime NOT NULL DEFAULT(GETDATE()));
IF NOT EXISTS(SELECT 1 FROM dbo.tblPetroXConfigurationAdoptions WHERE Name=N'ConfiguredAccountsV1')
BEGIN
    UPDATE dbo.tblBasicSystemSettings SET
        [CashParentAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1211' AND AccountType=N'رئيسي'),
        [BankParentAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1212' AND LTRIM(RTRIM(AccountType))=N'رئيسي'),
        [WalletParentAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1213' AND LTRIM(RTRIM(AccountType))=N'رئيسي'),
        [SupplierParentAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1238' AND AccountType=N'رئيسي'),
        [CustomerParentAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1227' AND AccountType=N'رئيسي'),
        [SalesAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'431' AND AccountType=N'فرعي'),
        [CostOfSalesAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'328' AND AccountType=N'فرعي'),
        [SalesReturnsAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'3210' AND LTRIM(RTRIM(AccountType))=N'فرعي'),
        [FuelPriceDifferenceAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'329' AND AccountType=N'فرعي'),
        [SalesDiscountAccountNumber]=NULL,
        [SalesUnloadingDifferenceAccountNumber]=NULL,
        [PurchaseUnloadingDifferenceAccountNumber]=NULL,
        [EvaporationDifferenceAccountNumber]=NULL,
        [SalesTransportIncomeAccountNumber]=NULL,
        [MaterialShortageSurplusIncomeAccountNumber]=NULL,
        [CurrencyPurchaseDifferenceAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'412006' AND AccountType=N'فرعي'),
        [CurrencySaleDifferenceAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'412007' AND AccountType=N'فرعي'),
        [CurrencyExchangeDifferenceAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'412013' AND AccountType=N'فرعي'),
        [PurchaseDifferenceAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'323' AND LTRIM(RTRIM(AccountType))=N'فرعي'),
        [InventoryAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'12375' AND AccountType=N'فرعي'),
        [SalaryAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'311001' AND AccountType=N'فرعي'),
        [AllowedDiscountAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'412011' AND AccountType=N'فرعي'),
        [EarnedDiscountAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'412010' AND AccountType=N'فرعي'),
        [CapitalAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'21001' AND LTRIM(RTRIM(AccountType))=N'فرعي'),
        [PurchaseFeesParentAccountNumber]=(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'32' AND AccountType=N'رئيسي'),UpdatedAt=GETDATE() WHERE ID=1;
    INSERT dbo.tblPetroXConfigurationAdoptions(Name) VALUES(N'ConfiguredAccountsV1');
END;
GO
COMMIT TRANSACTION;
GO
-- 015-configured-account-parents.sql
BEGIN TRANSACTION;
GO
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
GO
COMMIT TRANSACTION;
GO
-- 016-saved-account-defaults.sql
BEGIN TRANSACTION;
GO
SET XACT_ABORT ON;
IF NOT EXISTS(SELECT 1 FROM dbo.tblPetroXConfigurationAdoptions WHERE Name=N'SavedAccountDefaults20261213')
BEGIN
    UPDATE dbo.tblBasicSystemSettings SET
        [CashParentAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([CashParentAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1211' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        [BankParentAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([BankParentAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1212' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        [WalletParentAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([WalletParentAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1213' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        [SupplierParentAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([SupplierParentAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1238' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        [CustomerParentAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([CustomerParentAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1227' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        [SalesAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([SalesAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'431' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [CostOfSalesAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([CostOfSalesAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'328' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [SalesReturnsAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([SalesReturnsAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'3210' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [FuelPriceDifferenceAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([FuelPriceDifferenceAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'329' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [CurrencyPurchaseDifferenceAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([CurrencyPurchaseDifferenceAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'412006' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [CurrencySaleDifferenceAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([CurrencySaleDifferenceAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'412007' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [CurrencyExchangeDifferenceAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([CurrencyExchangeDifferenceAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'412013' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [PurchaseDifferenceAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([PurchaseDifferenceAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'323' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [InventoryAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([InventoryAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'12375' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [SalaryAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([SalaryAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'311001' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [AllowedDiscountAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([AllowedDiscountAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'412011' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [EarnedDiscountAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([EarnedDiscountAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'412010' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [CapitalAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([CapitalAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'21001' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        [PurchaseFeesParentAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([PurchaseFeesParentAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'32' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        [InventoryParentAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([InventoryParentAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1237' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        [WorkerParentAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([WorkerParentAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'12331' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        [BranchParentAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([BranchParentAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'1221' AND LTRIM(RTRIM(AccountType))=N'رئيسي')),
        [PurchaseAccountNumber]=COALESCE(NULLIF(LTRIM(RTRIM([PurchaseAccountNumber])),N''),(SELECT CASE WHEN COUNT(*)=1 THEN MIN(LTRIM(RTRIM(AccountNumber))) END FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountNumber))=N'321' AND LTRIM(RTRIM(AccountType))=N'فرعي')),
        UpdatedAt=GETDATE()
    WHERE ID=1;
    INSERT dbo.tblPetroXConfigurationAdoptions(Name) VALUES(N'SavedAccountDefaults20261213');
END;
GO
COMMIT TRANSACTION;
