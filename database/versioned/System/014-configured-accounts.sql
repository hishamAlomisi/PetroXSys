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
