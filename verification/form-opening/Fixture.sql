CREATE TABLE dbo.tblAccounts (ID bigint PRIMARY KEY, accountNumber varchar(20), accountName nvarchar(100), fatherNumber varchar(20),
    accountType nvarchar(20) NOT NULL DEFAULT N'فرعي', branchID bigint NOT NULL DEFAULT 1);
CREATE TABLE dbo.tblAccountsGroups (ID bigint PRIMARY KEY, AccountsList varchar(100));
CREATE TABLE dbo.tblProtectedAccountsExceptions (AccountsGroupID bigint, AuthUserID bigint, pername varchar(50));
CREATE TABLE dbo.tblUsers (ID bigint PRIMARY KEY, UserName nvarchar(50));
CREATE TABLE dbo.tblPermissions (ID bigint PRIMARY KEY, TheValues varchar(50));
CREATE TABLE dbo.tblRols (PermissionID bigint, GroupID bigint, RolStatu int);
CREATE TABLE dbo.tbl_PermissionsGroup_users (UserID bigint, groupID bigint);
CREATE TABLE dbo.tblCurrencies (ID bigint PRIMARY KEY, CurrencyName nvarchar(50), ExchangePrice decimal(18,4));
CREATE TABLE dbo.tblEntries (ID bigint PRIMARY KEY, TheDate datetime);
CREATE TABLE dbo.tblReceiving (ID bigint PRIMARY KEY, ThePay nvarchar(30), PayAmount float, PayCurrencyID bigint,
    AccountAmount float, AccountCurrencyID bigint, ToAccountID bigint, FromAccountID bigint, Notes nvarchar(300),
    Monawalat nvarchar(60), UserID bigint, Prints int, EnterTime datetime, EntryID bigint);
SELECT TOP (12000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS ID INTO #numbers
FROM sys.all_objects a CROSS JOIN sys.all_objects b;
INSERT dbo.tblAccounts (ID, accountNumber, accountName, fatherNumber)
SELECT ID, '1211'+CONVERT(varchar(10),ID), N'حساب '+CONVERT(varchar(10),ID), '1211' FROM #numbers;
INSERT dbo.tblAccounts VALUES (0,'0',N'شجرة الحسابات','0',N'رئيسي',1),(12001,'1211',N'الصناديق','0',N'رئيسي',1);
UPDATE dbo.tblAccounts SET branchID=2 WHERE ID=2;
INSERT dbo.tblEntries SELECT ID, DATEADD(day,CASE WHEN ID<=1000 THEN 0 ELSE -1 END,CONVERT(datetime,CONVERT(date,GETDATE()))) FROM #numbers;
INSERT dbo.tblAccountsGroups VALUES (5,'10,11,12');
INSERT dbo.tblProtectedAccountsExceptions VALUES (5,4,'cmb_from_account');
INSERT dbo.tblUsers VALUES (3,N'المدير'),(4,N'المستخدم');
INSERT dbo.tblPermissions VALUES (1,'tS_chkUser');
INSERT dbo.tblRols VALUES (1,1,0);
INSERT dbo.tbl_PermissionsGroup_users VALUES (4,1);
INSERT dbo.tblCurrencies VALUES (1,N'يمني',1);
INSERT dbo.tblReceiving
SELECT ID,N'نقداً',ID,1,ID,1,ID,1,N'ملاحظات',N'',CASE WHEN ID%2=0 THEN 4 ELSE 3 END,0,GETDATE(),ID FROM #numbers;
SELECT * INTO dbo.tblSpending FROM dbo.tblReceiving;
SELECT ID, PayAmount AS Amount, PayCurrencyID AS CurrencyID, FromAccountID, ToAccountID, Notes, UserID, Prints, EnterTime, EntryID
INTO dbo.tblSimpleTies FROM dbo.tblReceiving;
