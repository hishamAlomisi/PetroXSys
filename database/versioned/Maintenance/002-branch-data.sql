-- Backfill the approved branch assignments and preserve existing module result shapes.
-- The desktop database updater runs this script and records its receipt in one transaction.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE FUNCTION dbo.PetroXCurrentBranchID()
RETURNS bigint
AS
BEGIN
    DECLARE @session varbinary(128)=CONTEXT_INFO();
    IF SUBSTRING(@session,1,4)<>0x50545842 OR DATALENGTH(@session)<12 RETURN NULL;
    DECLARE @branch bigint=CONVERT(bigint,SUBSTRING(@session,5,8));
    RETURN CASE WHEN @branch>0 THEN @branch END;
END;
GO

CREATE FUNCTION dbo.PetroXCanReadOperation(@rowBranchID bigint)
RETURNS bit
AS
BEGIN
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    RETURN CASE WHEN @branch IS NULL OR @branch=1 OR @rowBranchID IN (1,@branch)
                THEN 1 ELSE 0 END;
END;
GO

CREATE FUNCTION dbo.PetroXCanReadAccount(@accountID bigint,@rowBranchID bigint)
RETURNS bit
AS
BEGIN
    IF dbo.PetroXCanReadOperation(@rowBranchID)=1 RETURN 1;
    IF EXISTS (
        SELECT 1
        FROM dbo.tblAccountsGroups AS g
        WHERE LTRIM(RTRIM(g.AccountsGroupName))=N'حسابات مشتركة بين الفروع'
          AND CHARINDEX(','+CONVERT(varchar(20),@accountID)+',',
              ','+REPLACE(CONVERT(varchar(max),g.AccountsList),' ','')+',')>0
    ) RETURN 1;
    RETURN 0;
END;
GO

IF (SELECT COUNT(*) FROM dbo.tblBranches WHERE ID IN (1,2))<>2
    RAISERROR(N'يلزم وجود فرعي الإدارة والمركز الرئيسي بالرقمين 1 و2.',16,1);

DECLARE @tables TABLE (
    schema_name sysname NOT NULL,
    table_name sysname NOT NULL,
    historical_branch bigint NOT NULL,
    PRIMARY KEY (schema_name,table_name)
);
INSERT @tables (schema_name,table_name,historical_branch) VALUES

(N'dbo',N'tbl_PermissionsGroup',1),
(N'dbo',N'tbl_PermissionsGroup_users',1),
(N'dbo',N'tbl_users_accounts',1),
(N'dbo',N'tblAccountNotificationDocuments',1),
(N'dbo',N'tblAccountNotificationPhones',1),
(N'dbo',N'tblAccountNotifications',1),
(N'dbo',N'tblAccounts',1),
(N'dbo',N'tblAccountsGroups',1),
(N'dbo',N'tblAccountsInfo',1),
(N'dbo',N'tblBasicSystemSettings',1),
(N'dbo',N'tblCurrencies',1),
(N'dbo',N'tblDashboardUserAccess',1),
(N'dbo',N'tblDashboardUserItems',1),
(N'dbo',N'tblDisplaySettings',1),
(N'dbo',N'tblDocumentsFunds',1),
(N'dbo',N'tblMaterials',1),
(N'dbo',N'tblPresentationDefaults',1),
(N'dbo',N'tblProtectedAccountsExceptions',1),
(N'dbo',N'tblRegions',1),
(N'dbo',N'tblRols',1),
(N'dbo',N'tblScreenNavigationOrder',1),
(N'dbo',N'tblUserGroup',1),
(N'dbo',N'tblUsers',1),
(N'dbo',N'tblWebDisplaySettings',1),
(N'dbo',N'tblWorkTimes',1),
(N'petrox_api',N'PayrollPostings',1),
(N'petrox_api',N'Requests',1),
(N'petrox_api',N'VoucherReferences',1),
(N'dbo',N'tblAccountsSlating',2),
(N'dbo',N'tblAjoor',2),
(N'dbo',N'tblAmanatSpend',2),
(N'dbo',N'tblAmanatStore',2),
(N'dbo',N'tblBuiesEntries',2),
(N'dbo',N'tblBuiesEntriesDetails',2),
(N'dbo',N'tblBuyCurrencies',2),
(N'dbo',N'tblBuyMaterials',2),
(N'dbo',N'tblChangePrice',2),
(N'dbo',N'tblConforming',2),
(N'dbo',N'tblDailySalesPaymentDetails',2),
(N'dbo',N'tblEmployees',2),
(N'dbo',N'tblEntries',2),
(N'dbo',N'tblEntriesDetails',2),
(N'dbo',N'tblFirstAmountMaterials',2),
(N'dbo',N'tblFundsInventory',2),
(N'dbo',N'tblHistory',2),
(N'dbo',N'tblImportEntries',2),
(N'dbo',N'tblImportEntriesDetails',2),
(N'dbo',N'tblIncomAmanat',2),
(N'dbo',N'tblLockProsesses',2),
(N'dbo',N'tblMaterialsPrices',2),
(N'dbo',N'tblMessages',2),
(N'dbo',N'tblPersonalInformation',2),
(N'dbo',N'tblPumps',2),
(N'dbo',N'tblReceiving',2),
(N'dbo',N'tblSellCurrencies',2),
(N'dbo',N'tblSettlement',2),
(N'dbo',N'tblSimpleTies',2),
(N'dbo',N'tblSpending',2),
(N'dbo',N'tblStation_DailySalse',2),
(N'dbo',N'tblStation_Entries',2),
(N'dbo',N'tblStation_EntriesDetails',2),
(N'dbo',N'tblStation_IncomingTankAllocation',2),
(N'dbo',N'tblStation_ReturnDetails',2),
(N'dbo',N'tblStation_ReturnEntries',2),
(N'dbo',N'tblStation_ReturnTankAllocation',2),
(N'dbo',N'tblStation_TankConsumptionSyncStatus',2),
(N'dbo',N'tblStation_TankMovements',2),
(N'dbo',N'tblStation_TankPumpLinkHistory',2),
(N'dbo',N'tblStation_TankPumpStart',2),
(N'dbo',N'tblStation_Tanks',2),
(N'dbo',N'tblStation_TankSaleAllocatedMovement',2),
(N'dbo',N'tblStation_TankSaleBillBoundary',2),
(N'dbo',N'tblStation_TankSaleLinkSnapshot',2),
(N'dbo',N'tblStation_TankSaleMovementLink',2),
(N'dbo',N'tblStation_TankSaleOrigin',2),
(N'dbo',N'tblWorkers',2),
(N'dbo',N'tblWorkersMaterials',2),
(N'dbo',N'سند صرف متعدد',2),
(N'petrox_api',N'MessageAttempts',2),
(N'petrox_api',N'MessageDevices',2),
(N'petrox_api',N'MessageLeases',2),
(N'petrox_api',N'MessageReceipts',2);


-- The multi-receipt header already had a nullable BranchID. Its historical owner is the journal header.
IF OBJECT_ID(N'dbo.tblMultiReceiptHeaders',N'U') IS NOT NULL
    INSERT @tables (schema_name,table_name,historical_branch) VALUES (N'dbo',N'tblMultiReceiptHeaders',2);

DECLARE @schema sysname,@table sysname,@historical bigint,@name nvarchar(260),@sql nvarchar(max);
DECLARE @column int,@table_id int,@previous_default sysname,@default_name sysname,@fk_name sysname;
DECLARE branch_tables CURSOR LOCAL FAST_FORWARD FOR
    SELECT schema_name,table_name,historical_branch FROM @tables ORDER BY schema_name,table_name;
OPEN branch_tables;
FETCH NEXT FROM branch_tables INTO @schema,@table,@historical;
WHILE @@FETCH_STATUS=0
BEGIN
    SET @name=QUOTENAME(@schema)+N'.'+QUOTENAME(@table);
    SET @table_id=OBJECT_ID(@name,N'U');
    IF @table_id IS NULL
        RAISERROR(N'جدول الفروع %s غير موجود في قاعدة البيانات.',16,1,@name);

    SET @column=COLUMNPROPERTY(@table_id,N'BranchID',N'ColumnId');
    SET @default_name=N'DF_'+@schema+N'_'+@table+N'_BranchID';
    SET @fk_name=N'FK_'+@schema+N'_'+@table+N'_BranchID';
    IF @column IS NULL
    BEGIN
        -- Apply the original assignment exactly once, irrespective of the updater session.
        SET @sql=N'ALTER TABLE '+@name+N' ADD [BranchID] bigint NOT NULL CONSTRAINT '
            +QUOTENAME(@default_name)+N' DEFAULT ('+CONVERT(nvarchar(20),@historical)+N') WITH VALUES;';
        EXEC sys.sp_executesql @sql;
        SET @column=COLUMNPROPERTY(@table_id,N'BranchID',N'ColumnId');
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=@table_id AND column_id=@column
            AND system_type_id=TYPE_ID(N'bigint') AND is_computed=0 AND is_identity=0)
            RAISERROR(N'نوع BranchID في الجدول %s غير متوافق مع تحديث الفروع.',16,1,@name);

        IF @schema=N'dbo' AND @table=N'tblMultiReceiptHeaders'
            EXEC(N'UPDATE h SET BranchID=e.BranchID FROM dbo.tblMultiReceiptHeaders AS h
                JOIN dbo.tblEntries AS e ON e.ID=h.EntryID
                WHERE h.BranchID IS NULL OR h.BranchID<>e.BranchID;');
        IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=@table_id AND column_id=@column AND is_nullable=1)
        BEGIN
            SET @sql=N'UPDATE '+@name+N' SET BranchID=@historical WHERE BranchID IS NULL;
                ALTER TABLE '+@name+N' ALTER COLUMN [BranchID] bigint NOT NULL;';
            EXEC sys.sp_executesql @sql,N'@historical bigint',@historical=@historical;
        END;
    END;

    SET @previous_default=NULL;
    SELECT @previous_default=dc.name FROM sys.default_constraints AS dc
    WHERE dc.parent_object_id=@table_id AND dc.parent_column_id=@column;
    IF @previous_default IS NOT NULL
    BEGIN
        SET @sql=N'ALTER TABLE '+@name+N' DROP CONSTRAINT '+QUOTENAME(@previous_default)+N';';
        EXEC sys.sp_executesql @sql;
    END;
    SET @sql=N'ALTER TABLE '+@name+N' ADD CONSTRAINT '+QUOTENAME(@default_name)
        +N' DEFAULT (COALESCE(dbo.PetroXCurrentBranchID(),'+CONVERT(nvarchar(20),@historical)+N')) FOR [BranchID];';
    EXEC sys.sp_executesql @sql;

    IF NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys AS k
        JOIN sys.foreign_key_columns AS c ON c.constraint_object_id=k.object_id
        WHERE c.parent_object_id=@table_id AND c.parent_column_id=@column
          AND c.referenced_object_id=OBJECT_ID(N'dbo.tblBranches') AND c.referenced_column_id=COLUMNPROPERTY(OBJECT_ID(N'dbo.tblBranches'),N'ID',N'ColumnId')
          AND k.is_disabled=0 AND k.is_not_trusted=0
    )
    BEGIN
        SET @sql=N'ALTER TABLE '+@name+N' WITH CHECK ADD CONSTRAINT '+QUOTENAME(@fk_name)
            +N' FOREIGN KEY ([BranchID]) REFERENCES dbo.tblBranches(ID);';
        EXEC sys.sp_executesql @sql;
    END;
    FETCH NEXT FROM branch_tables INTO @schema,@table,@historical;
END;
CLOSE branch_tables;
DEALLOCATE branch_tables;
GO

CREATE PROCEDURE dbo.PetroXAddHistory
    @DocID bigint,
    @OpType varchar(50),
    @DocType varchar(50),
    @columnsname varchar(3000),
    @Description varchar(3000),
    @DescriptionNew varchar(3000),
    @TheDate datetime,
    @UserID bigint,
    @EnterTime varchar(30)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @previous varbinary(128)=ISNULL(CONTEXT_INFO(),0x00);
    IF dbo.PetroXCurrentBranchID()=1
    BEGIN
        DECLARE @audit varbinary(128)=SUBSTRING(@previous,1,12)+0x41554449+SUBSTRING(@previous,17,112);
        SET CONTEXT_INFO @audit;
    END;
    BEGIN TRY
        INSERT dbo.tblHistory (DocID,OpType,DocType,columnsname,Description,DescriptionNew,TheDate,UserID,EnterTime)
        VALUES (@DocID,@OpType,@DocType,@columnsname,@Description,@DescriptionNew,@TheDate,@UserID,@EnterTime);
        SET CONTEXT_INFO @previous;
    END TRY
    BEGIN CATCH
        SET CONTEXT_INFO @previous;
        DECLARE @message nvarchar(2048)=ERROR_MESSAGE();
        RAISERROR(N'%s',16,1,@message);
    END CATCH;
END;
GO
ALTER PROCEDURE dbo.NewPassword
    @userid bigint,
    @NewPassword varchar(100)
AS
BEGIN
    DECLARE @previous varbinary(128)=ISNULL(CONTEXT_INFO(),0x00);
    IF dbo.PetroXCurrentBranchID() IS NOT NULL
    BEGIN
        IF DATALENGTH(@previous)<24 OR @userid IS NULL
           OR CONVERT(bigint,SUBSTRING(@previous,17,8))<>@userid
        BEGIN
            RAISERROR(N'يمكن للمستخدم تعديل كلمة المرور الخاصة به فقط.',16,1);
            RETURN;
        END;
        DECLARE @passwordContext varbinary(128)=SUBSTRING(@previous,1,12)+0x50415353+SUBSTRING(@previous,17,112);
        SET CONTEXT_INFO @passwordContext;
    END;
    BEGIN TRY
        UPDATE dbo.tblUsers SET UserPassword=@NewPassword WHERE ID=@userid;
        SET CONTEXT_INFO @previous;
    END TRY
    BEGIN CATCH
        SET CONTEXT_INFO @previous;
        DECLARE @message nvarchar(2048)=ERROR_MESSAGE();
        RAISERROR(N'%s',16,1,@message);
    END CATCH;
END;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[vewAccountsBranshes]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT p.ID, p.fathernumber,
    CASE p.fathernumber
        WHEN '12372' THEN 'storage'
        WHEN '1227' THEN 'customer'
        WHEN '1238' THEN 'mordeen'
        WHEN '4123' THEN 'buyCurrDeff'
        WHEN '4124' THEN 'sellCurrDeff'
        WHEN '4125' THEN 'ajoor'
        WHEN '4126' THEN 'exchangex'
        ELSE ' '
    END AS accountType,
    CASE p.fathernumber WHEN '1211' THEN 'found' WHEN '4127' THEN 'Desc' ELSE 'x' END AS acc,
    g.AccountsGroupName AS accoutsGroup,
    a.AccountName,
    u.UserGroupName AS usergroupName,
    [a].[BranchID] AS [BranchID]
FROM dbo.tbl_Accounts_permessions AS p
JOIN dbo.tblAccounts AS a ON a.ID=p.accountId
JOIN dbo.tblUserGroup AS u ON u.ID=p.groupId
JOIN dbo.tbl_users_accounts AS m ON m.usergroupID=p.groupId
JOIN dbo.tblAccountsGroups AS g ON g.ID=m.accountgroupID
WHERE p.fathernumber IS NULL OR p.fathernumber NOT IN ('12371','4121','4122')
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewAccountsCeiling]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     dbo.tblAccountsSlating.ID, tblAccountsGroups_AccountsGroupID.AccountsGroupName AS [مجموعة الحسابات], dbo.tblAccounts.AccountName AS [اسم الحساب],
                      Round( dbo.tblAccountsSlating.Amount,3) AS المبلغ, dbo.tblAccountsSlating.Notes AS ملاحظات, dbo.tblUsers.UserName AS المستخدم,
                      dbo.tblAccountsSlating.EnterTime AS [وقت الإدخال],
    [tblAccountsSlating].[BranchID] AS [BranchID]
FROM         dbo.tblAccountsSlating INNER JOIN
                      dbo.tblUsers ON dbo.tblAccountsSlating.UserID = dbo.tblUsers.ID LEFT OUTER JOIN
                      dbo.tblAccounts ON dbo.tblAccountsSlating.AccountID = dbo.tblAccounts.ID LEFT OUTER JOIN
                      dbo.tblAccountsGroups tblAccountsGroups_AccountsGroupID ON dbo.tblAccountsSlating.AccountsGroupID = tblAccountsGroups_AccountsGroupID.ID
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewAccountsGroups]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     dbo.tblAccountsGroups.ID, dbo.tblAccountsGroups.AccountsGroupName AS [اسم المجموعة], dbo.tblAccountsGroups.Notes AS ملاحظات,
                      dbo.tblAccountsGroups.AccountsList, dbo.tblAccountsGroups.TheType AS النوع, tblUsers_UserID.UserName AS المستخدم,
                      dbo.tblAccountsGroups.EnterTime AS [وقت الإدخال],
    [tblAccountsGroups].[BranchID] AS [BranchID]
FROM         dbo.tblAccountsGroups LEFT OUTER JOIN
                      dbo.tblUsers tblUsers_UserID ON dbo.tblAccountsGroups.UserID = tblUsers_UserID.ID
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[vewBuies]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     dbo.tblStation_EntriesDetails.id, en.ID AS entryID, ent_1.driverName, ent_1.trakNumber, ent_1.receiverName, en.Notes, storage.AccountName AS storageName,
                      dbo.tblStation_EntriesDetails.storageID, dbo.tblMaterials.materialName, dbo.tblStation_EntriesDetails.materialID, dbo.tblStation_EntriesDetails.quitity, dbo.tblStation_EntriesDetails.price,
                      dbo.tblStation_EntriesDetails.quitity * dbo.tblStation_EntriesDetails.price AS amount, ent_1.currencyID, dbo.tblCurrencies.CurrencyName, mored.AccountName AS moredName,
                      ent_1.moredAccountID, en.TheDate, ent_1.payAmount,
    [en].[BranchID] AS [BranchID]
FROM         dbo.tblAccounts AS storage INNER JOIN
                      dbo.tblStation_EntriesDetails INNER JOIN
                      dbo.tblEntries AS en ON dbo.tblStation_EntriesDetails.EntryID = en.ID INNER JOIN
                      dbo.tblMaterials ON dbo.tblStation_EntriesDetails.materialID = dbo.tblMaterials.id INNER JOIN
                          (SELECT     ent.ID AS entryID, CASE WHEN ent.doctype = 'فاتورة مشتريات' THEN
                                                       (SELECT     puyAmount
                                                         FROM          tblBuiesEntries
                                                         WHERE      tblBuiesEntries.entryID = ent.id) ELSE
                                                       (SELECT     payAmount
                                                         FROM          tblBuyMaterials
                                                         WHERE      tblBuyMaterials.entryID = ent.id) END AS payAmount, CASE WHEN ent.doctype = 'فاتورة مشتريات' THEN
                                                       (SELECT     moredAccountID
                                                         FROM          tblBuiesEntries
                                                         WHERE      tblBuiesEntries.entryID = ent.id) ELSE
                                                       (SELECT     moredAccountID
                                                         FROM          tblBuyMaterials
                                                         WHERE      tblBuyMaterials.entryID = ent.id) END AS moredAccountID, MAX(dbo.tblEntriesDetails.CurrencyID) AS currencyID, CASE WHEN ent.doctype = 'فاتورة مشتريات' THEN
                                                       (SELECT     driverName
                                                         FROM          tblBuiesEntries
                                                         WHERE      tblBuiesEntries.entryID = ent.id) ELSE '' END AS driverName, CASE WHEN ent.doctype = 'فاتورة مشتريات' THEN
                                                       (SELECT     trakNumber
                                                         FROM          tblBuiesEntries
                                                         WHERE      tblBuiesEntries.entryID = ent.id) ELSE '' END AS trakNumber, CASE WHEN ent.doctype = 'فاتورة مشتريات' THEN
                                                       (SELECT     receiverName
                                                         FROM          tblBuiesEntries
                                                         WHERE      tblBuiesEntries.entryID = ent.id) ELSE '' END AS receiverName
                            FROM          dbo.tblEntries AS ent INNER JOIN
                                                   dbo.tblEntriesDetails ON ent.ID = dbo.tblEntriesDetails.ParentID
                            WHERE      (ent.DocType IN ('فاتورة مشتريات', 'فاتورة مشتريات مشتقات'))
                            GROUP BY ent.ID, ent.DocType) AS ent_1 INNER JOIN
                      dbo.tblAccounts AS mored ON ent_1.moredAccountID = mored.ID ON en.ID = ent_1.entryID INNER JOIN
                      dbo.tblCurrencies ON ent_1.currencyID = dbo.tblCurrencies.ID ON storage.ID = dbo.tblStation_EntriesDetails.storageID
WHERE     (dbo.tblStation_EntriesDetails.quitity > 0)
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewbuys]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT    dbo.tblAccounts.AccountName AS accountName, tblAccounts.id as accountid,
 Round( dbo.tblBuyCurrencies.SourceAmount,3) AS amount,dbo.tblBuyCurrencies.sourceCurrencyID as currencyid     ,
               dbo.tblCurrencies.CurrencyName AS currency,

 Round(dbo.tblBuyCurrencies.TargetAmount ,3)AS mcamount,
 tblCurrencies_1.CurrencyName AS mcCurrency,
 dbo.tblBuyCurrencies.TheDate AS thed,


 Round( dbo.tblBuyCurrencies.price,3)    AS price,
dbo.tblBuyCurrencies.Notes AS notes,
    [tblBuyCurrencies].[BranchID] AS [BranchID]

  FROM         dbo.tblBuyCurrencies INNER JOIN
               dbo.tblAccounts ON dbo.tblBuyCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN
             dbo.tblCurrencies ON dbo.tblBuyCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN
       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblBuyCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN
   dbo.tblUsers ON dbo.tblBuyCurrencies.UserID = dbo.tblUsers.ID
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewDaily]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
select case when amount<0 then  Round(abs(amount) ,3)else 0 end as maden, case when amount>0 then  Round(amount ,3)else 0 end as daen,currencyid,accountid, case  when mcamount<0 then  Round(abs(mcamount) ,3)else 0 end as mcmaden , case when mcamount>0 then  Round(mcamount  ,3)else 0 end as mcdaen ,doctype,thedate,
    [tblentriesdetails].[BranchID] AS [BranchID]
from tblentriesdetails,tblentries where  tblentries.id=tblentriesdetails.parentid  and tblEntries.debited=1
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewDefferentExchanges]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT  round(amount,2) as amount ,tblcurrencies.exchangeprice,currencyid, round(mcamount,2) as mcamount, round(amount*exchangeprice,2) as exchangeamount,accountid,round((amount*exchangeprice)-mcamount,2) as defferent
,thedate,
    [tblentriesdetails].[BranchID] AS [BranchID]
 from tblentries,tblentriesdetails,tblcurrencies,tblaccounts
where tblentries.id=tblentriesdetails.parentid and  tblcurrencies.id=tblentriesdetails.currencyid   and  tblaccounts.id=tblentriesdetails.accountid    and   tblEntries.debited=1
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewDetailsDaily]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
select case when amount<0 then REPLACE(CONVERT(varchar(20), (CAST(abs(amount) AS money)), 1), '.00', '') else ' ' end as مدين,

 case when amount>0 then REPLACE(CONVERT(varchar(20), (CAST(abs(amount) AS money)), 1), '.00', '') else ' ' end as دائن,currencyname as العملة
,accountname as [اسم الحساب],doctype as [المستند],docnumber as [رقم المستند],tblentriesdetails.notes as [البيان], case  when mcamount<0 then REPLACE(CONVERT(varchar(20), (CAST(abs(mcamount) AS money)), 1), '.00', '') else ' ' end as [المقابل مدين]

, case when mcamount>0 then REPLACE(CONVERT(varchar(20), (CAST(abs(mcamount) AS money)), 1), '.00', '')  else ' ' end as [المقابل دائن] ,thedate,accountid,currencyid,doctype as doctype,
    [tblentriesdetails].[BranchID] AS [BranchID]
from tblentriesdetails,tblentries,tblcurrencies,tblaccounts where  tblentries.id=tblentriesdetails.parentid
and tblaccounts.id=tblentriesdetails.accountid and tblcurrencies.id=tblentriesdetails.currencyid

and tblEntries.debited=1
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewDocuments]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     dbo.tblDocumentsFunds.ID, dbo.tblDocumentsFunds.DocumentType AS المستند, dbo.tblAccounts.AccountName AS الصندوق, tblFundsUsers.UserName AS [اسم المستخدم],
                      dbo.tblDocumentsFunds.Notes AS ملاحظات, dbo.tblUsers.UserName AS المستخدم, dbo.tblDocumentsFunds.EnterTime AS [وقت الإدخال],
    [tblDocumentsFunds].[BranchID] AS [BranchID]
FROM         dbo.tblDocumentsFunds INNER JOIN
                      dbo.tblAccounts ON dbo.tblDocumentsFunds.AccountID = dbo.tblAccounts.ID INNER JOIN
                      dbo.tblUsers ON dbo.tblDocumentsFunds.UserID = dbo.tblUsers.ID INNER JOIN
                      dbo.tblUsers AS tblFundsUsers ON dbo.tblDocumentsFunds.TheUserID = tblFundsUsers.ID
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[vewEx_Deff]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     ROUND(dbo.tblEntriesDetails.Amount, 2) AS amount, dbo.tblCurrencies.ExchangePrice, dbo.tblEntriesDetails.CurrencyID, ROUND(dbo.tblEntriesDetails.MCAmount, 2) AS mcamount,                         ROUND(dbo.tblEntriesDetails.Amount * dbo.tblCurrencies.ExchangePrice, 2) AS exchangeamount, dbo.tblEntriesDetails.AccountID,                         ROUND(dbo.tblEntriesDetails.Amount * dbo.tblCurrencies.ExchangePrice - dbo.tblEntriesDetails.MCAmount, 2) AS defferent, dbo.tblEntries.TheDate,tblEntries.id as parentID,
    [tblEntriesDetails].[BranchID] AS [BranchID]  FROM         dbo.tblEntries INNER JOIN                        dbo.tblEntriesDetails ON dbo.tblEntries.ID = dbo.tblEntriesDetails.ParentID INNER JOIN                        dbo.tblCurrencies ON dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID INNER JOIN                        dbo.tblAccounts ON dbo.tblEntriesDetails.AccountID = dbo.tblAccounts.ID  WHERE     (dbo.tblEntries.Debited = 1)
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewFoundAmount]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
select case when amount<0 then Round(abs(amount),3) else 0 end as maden,
case when amount>0 then round(amount ,3) else 0 end as daen,
currencyname,
accountname,en.doctype,en.docid,en.thedate,e.notes,e.currencyid,e.accountid,
    [e].[BranchID] AS [BranchID]

from tblentries en,tblentriesdetails e,tblcurrencies,tblaccounts
where en.id=e.parentid and tblaccounts.id=e.accountid and tblcurrencies.id=e.currencyid   and   en.debited=1

and tblaccounts.accountnumber like '1211%'
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewFundinventory]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     dbo.tblFundsInventory.entryid AS الرقم, dbo.tblFundsInventory.TheDate AS التاريخ,
                      tblAccounts_1.AccountName AS الصندوق, tblCurrencies_CurrencyID.CurrencyName AS العملة, Round(dbo.tblFundsInventory.Amount ,3)AS [رصيد النظام],
                   Round(   dbo.tblFundsInventory.Inventory,3) AS [رصيد الجرد],  Round(dbo.tblFundsInventory.Difference ,3) AS الفارق, tblAccounts_FundAccountID.AccountName AS [حساب الجرد], '' AS الفئات,
                      dbo.tblFundsInventory.Notes AS ملاحظات, tblUsers_UserID.UserName AS المستخدم, '' AS التوقيع, dbo.tblFundsInventory.EnterTime AS [وقت الإدخال],
case when tblEntries.debited>0 then 'مرحل' else  'غير مرحل' end as [حالة القيد]
,tblEntries.Debited,
    [tblFundsInventory].[BranchID] AS [BranchID]
FROM     tblEntries,    dbo.tblFundsInventory INNER JOIN
                      dbo.tblAccounts tblAccounts_FundAccountID ON dbo.tblFundsInventory.FundAccountID = tblAccounts_FundAccountID.ID INNER JOIN
                      dbo.tblCurrencies tblCurrencies_CurrencyID ON dbo.tblFundsInventory.CurrencyID = tblCurrencies_CurrencyID.ID INNER JOIN
                      dbo.tblUsers tblUsers_UserID ON dbo.tblFundsInventory.UserID = tblUsers_UserID.ID LEFT OUTER JOIN
                      dbo.tblAccounts tblAccounts_1 ON dbo.tblFundsInventory.InventoryAccountID = tblAccounts_1.ID
where tblEntries.id=tblFundsInventory.EntryID
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[vewMain]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT Round( tblEntriesDetails.amount ,3)  AS amount, dbo.tblCurrencies.Currencyname as currency,tblEntriesDetails.currencyid,tblCurrencies.exchangeprice,Round(amount*exchangeprice  ,3)as exchangeAmount                                       ,a.FatherNumber as father,a.accountname ,a. accountnumber,AccountID,a.accountreference as ref,b.accountname as fathername  ,Round(dbo.tblEntriesDetails.MCAmount ,3) as MCAmount ,tblEntries.thedate as thed ,tblEntries.docType,tblEntries.docid,a.fatherid,dbo.tblEntriesDetails.notes     ,case when tblEntriesDetails.amount<0 then  Round(abs(amount*exchangeprice) ,3) else 0 end as maden ,case when tblEntriesDetails.amount>0 then  Round(amount*exchangeprice ,3) else 0 end  as daen    ,tblEntries.id as parentID    ,tblEntriesDetails.id as EntryID,  tblEntries.userID as userID,
    [tblEntriesDetails].[BranchID] AS [BranchID]  FROM      dbo. tblEntriesDetails,dbo.tblAccounts a,dbo.tblAccounts b,dbo.tblCurrencies,tblEntries                                                 WHERE       dbo.tblEntriesDetails.AccountID = a.id  and dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID  and tblEntriesDetails.parentid=tblEntries.id  and a.fathernumber=b.accountnumber and tblEntries.debited=1
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[vewMain2]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     ROW_NUMBER() OVER (ORDER BY tblEntriesDetails.currencyID ASC, tblEntries.thedate ASC, tblEntriesDetails.id ASC) AS rowNumber, ROUND(dbo.tblEntriesDetails.Amount, 3) AS amount,
dbo.tblCurrencies.CurrencyName AS currency, dbo.tblEntriesDetails.CurrencyID, dbo.tblCurrencies.ExchangePrice, ROUND(dbo.tblEntriesDetails.Amount * dbo.tblCurrencies.ExchangePrice, 3)
AS exchangeAmount, a.FatherNumber AS father, a.AccountName, a.AccountNumber, dbo.tblEntriesDetails.AccountID, a.AccountReference AS ref, b.AccountName AS fathername,
ROUND(dbo.tblEntriesDetails.MCAmount, 3) AS MCAmount, dbo.tblEntries.TheDate, dbo.tblEntries.DocType, dbo.tblEntries.DocID, a.FatherID, dbo.tblEntriesDetails.Notes,
CASE WHEN tblEntriesDetails.amount < 0 THEN Round(abs(amount * exchangeprice), 3) ELSE 0 END AS maden, CASE WHEN tblEntriesDetails.amount > 0 THEN Round(amount * exchangeprice, 3)
ELSE 0 END AS daen, dbo.tblEntries.ID AS parentID, dbo.tblEntriesDetails.id AS EntryID, dbo.tblEntries.UserID,
    [tblEntriesDetails].[BranchID] AS [BranchID]
FROM         dbo.tblEntriesDetails INNER JOIN
                      dbo.tblAccounts AS a ON dbo.tblEntriesDetails.AccountID = a.ID INNER JOIN
                      dbo.tblCurrencies ON dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID INNER JOIN
                      dbo.tblEntries ON dbo.tblEntriesDetails.ParentID = dbo.tblEntries.ID INNER JOIN
                      dbo.tblAccounts AS b ON a.FatherNumber = b.AccountNumber
WHERE     (dbo.tblEntries.Debited = 1)
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewMonthAmounts]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
select  case when month(thedate)=1   then Round(amount ,3) else 0 end as '1',
case when month(thedate)=2   then Round(amount ,3) else 0 end as '2',
case when month(thedate)=3   then Round(amount ,3) else 0 end as '3',
case when month(thedate)=4   then Round(amount ,3) else 0 end as '4',
case when month(thedate)=5   then Round(amount ,3) else 0 end as '5',
case when month(thedate)=6   then Round(amount ,3) else 0 end as '6',
case when month(thedate)=7   then Round(amount ,3) else 0 end as '7',
case when month(thedate)=8   then Round(amount ,3) else 0 end as '8',
case when month(thedate)=9   then Round(amount ,3) else 0 end as '9',
case when month(thedate)=10   then Round(amount ,3) else 0 end as '10',
case when month(thedate)=11   then Round(amount ,3) else 0 end as '11',
case when month(thedate)=12   then Round(amount ,3) else 0 end as '12',

'' as [رصيد سابق],

currencyName as [العملة],
accountnumber as [رقم الحساب],
accountname as [اسم الحساب],
tblEntries.theyear,
    [tblentriesdetails].[BranchID] AS [BranchID]

from tblaccounts,tblEntries,tblentriesdetails,tblcurrencies
 where tblaccounts.id=tblentriesdetails.accountid and tblEntries.debited=1 and  tblEntries.id=tblentriesdetails.parentid and tblcurrencies.id=tblentriesdetails.currencyId
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewPersonalInformation]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     dbo.tblPersonalInformation.ID, dbo.tblPersonalInformation.TheType AS النوع, dbo.tblPersonalInformation.TheName AS الاسم,                       dbo.tblPersonalInformation.Mobile AS السيار, dbo.tblPersonalInformation.Phone AS الهاتف, dbo.tblPersonalInformation.Fax AS الفاكس,                       dbo.tblPersonalInformation.Address AS العنوان, dbo.tblPersonalInformation.Email AS [البريد الإلكتروني], dbo.tblPersonalInformation.Nationality AS الجنسية,                       dbo.tblPersonalInformation.Notes AS ملاحظات, dbo.tblPersonalInformation.CardNumber AS [رقم البطاقة], dbo.tblPersonalInformation.CardType AS [نوع البطاقة],                       dbo.tblPersonalInformation.CardSource AS [جهة الإصدار], dbo.tblPersonalInformation.CardDate AS [تاريخ الإصدار],                       dbo.tblPersonalInformation.Identifier AS المعرف, tblUsers_UserID.UserName AS المستخدم, dbo.tblPersonalInformation.EnterTime AS [وقت الإدخال],                       dbo.tblPersonalInformation.Resident AS [نوع الاقامة], dbo.tblPersonalInformation.Country AS البلد,
    [tblPersonalInformation].[BranchID] AS [BranchID] FROM         dbo.tblPersonalInformation INNER JOIN                       dbo.tblUsers tblUsers_UserID ON dbo.tblPersonalInformation.UserID = tblUsers_UserID.ID
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[vewProtectedAccountsExceptions]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     tblProtectedAccountsExceptions.ID AS الرقم, AutorizedUsers.UserName AS [اسم المستخدم],
                      CASE WHEN tblProtectedAccountsExceptions.pername = 'cmb_from_account' THEN 'السماح بالعمليات المدينة'  ELSE CASE WHEN tblProtectedAccountsExceptions.pername ='cmb_to_account' THEN 'السماح بالعمليات الدائنة' ELSE CASE WHEN
                       tblProtectedAccountsExceptions.pername = 'ShowAccounts' THEN 'السماح باستعراض الحسابات' ELSE 'السماح بكافة العمليات' END END END AS الصلاحية, tblAccountsGroups.AccountsGroupName AS [مجموعة الحسابات],
                      tblProtectedAccountsExceptions.Notes AS ملاحظات, tblUsers.UserName AS المستخدم, tblProtectedAccountsExceptions.EnterTime AS [وقت الادخال],
    [tblProtectedAccountsExceptions].[BranchID] AS [BranchID]
FROM         tblProtectedAccountsExceptions INNER JOIN
                      tblUsers AS AutorizedUsers ON tblProtectedAccountsExceptions.Authuserid = AutorizedUsers.ID INNER JOIN
                      tblUsers ON tblProtectedAccountsExceptions.UserID = tblUsers.ID INNER JOIN
                      tblAccountsGroups ON tblProtectedAccountsExceptions.AccountsGroupID = tblAccountsGroups.ID
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[vewSaleMaterials]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     dbo.tblStation_Entries.entryID, dbo.tblStation_DailySalse.materialID, dbo.tblStation_DailySalse.deff AS quitity, dbo.tblStation_DailySalse.price, dbo.tblStation_DailySalse.totalAmount,
    [tblStation_DailySalse].[BranchID] AS [BranchID]
FROM         dbo.tblStation_DailySalse INNER JOIN
                      dbo.tblStation_Entries ON dbo.tblStation_DailySalse.st_EntryID = dbo.tblStation_Entries.id
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[vewSells]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT    dbo.tblAccounts.AccountName AS accountName, tblAccounts.id as accountid,
 Round( dbo.tblSellCurrencies.SourceAmount,3) AS amount,dbo.tblsellCurrencies.sourceCurrencyID as currencyid,
               dbo.tblCurrencies.CurrencyName AS currency,

 Round(dbo.tblSellCurrencies.TargetAmount,3) AS mcamount,
 tblCurrencies_1.CurrencyName AS mcCurrency,
 dbo.tblSellCurrencies.TheDate AS thed,


 Round( dbo.tblSellCurrencies.price,3)    AS price,
dbo.tblSellCurrencies.Notes AS notes,
    [tblSellCurrencies].[BranchID] AS [BranchID]

  FROM         dbo.tblSellCurrencies INNER JOIN
               dbo.tblAccounts ON dbo.tblSellCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN
             dbo.tblCurrencies ON dbo.tblSellCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN
       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSellCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN
   dbo.tblUsers ON dbo.tblSellCurrencies.UserID = dbo.tblUsers.ID
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[vewTrialBalance]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     dbo.tblEntries.ID AS EntryID, dbo.tblEntriesDetails.id AS recoredID, dbo.tblEntries.DocType, dbo.tblEntries.DocID, dbo.tblEntries.TheDate, dbo.tblEntries.Debited, dbo.tblEntries.TheYear,
                      dbo.tblEntriesDetails.Amount, dbo.tblEntriesDetails.Amount * dbo.tblCurrencies.ExchangePrice AS mcAmount, dbo.tblEntriesDetails.CurrencyID, dbo.tblCurrencies.CurrencyName,
                      dbo.tblCurrencies.ExchangePrice, dbo.tblEntriesDetails.AccountID, dbo.tblAccounts.AccountNumber, dbo.tblAccounts.AccountName, dbo.tblAccounts.FatherNumber,
                      dbo.tblAccounts.AccountType,
    [tblEntriesDetails].[BranchID] AS [BranchID]
FROM         dbo.tblAccounts INNER JOIN
                      dbo.tblEntriesDetails ON dbo.tblAccounts.ID = dbo.tblEntriesDetails.AccountID INNER JOIN
                      dbo.tblEntries ON dbo.tblEntriesDetails.ParentID = dbo.tblEntries.ID INNER JOIN
                      dbo.tblCurrencies ON dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[vewUsers]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT dbo.tblUsers.ID, dbo.tblUsers.UserName AS[اسم المستخدم],case when tblUserGroup_UserGroupID.UserGroupName='مدراء النظام' then 'المركز الرئيسي' else tblUserGroup_UserGroupID.UserGroupName end AS[الفرع], g.groupName as [مجموعة الصلاحيات],
 dbo.tblUsers.UserState AS[حالة المستخدم], dbo.tblUsers.Notes AS ملاحظات,
               tblUsers_1.UserName AS المستخدم, dbo.tblUsers.EnterTime AS[وقت الإدخال], gu.id as gu_id,
    [gu].[BranchID] AS [BranchID]
FROM tbl_PermissionsGroup g,tbl_PermissionsGroup_users gu, dbo.tblUsers INNER JOIN
               dbo.tblUserGroup AS tblUserGroup_UserGroupID ON dbo.tblUsers.UserGroupID = tblUserGroup_UserGroupID.ID LEFT OUTER JOIN
               dbo.tblUsers AS tblUsers_1 ON dbo.tblUsers.UserID = tblUsers_1.ID

WHERE g.id = gu.groupID and tblUsers.id = gu.userID and(dbo.tblUsers.UserID <> 0)
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[vewUsersGroups]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT dbo.tblUserGroup.ID, dbo.tblUserGroup.UserGroupName AS [اسم المجموعة], dbo.tblUserGroup.Notes AS ملاحظات, tblUsers_UserID.UserName AS المستخدم,
               dbo.tblUserGroup.EnterTime AS [وقت الإدخال],
    [tblUserGroup].[BranchID] AS [BranchID]
FROM  dbo.tblUserGroup INNER JOIN
               dbo.tblUsers AS tblUsers_UserID ON dbo.tblUserGroup.UserID = tblUsers_UserID.ID
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[VIEW1]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT  Round( tblEntriesDetails.amount ,3)  AS amount, dbo.tblCurrencies.Currencyname as currency,tblEntriesDetails.currencyid,tblCurrencies.exchangeprice, Round(amount*exchangeprice ,3)as exchangeAmount

                      ,a.FatherNumber as father,a.accountname ,a. accountnumber,AccountID,a.accountreference as ref,b.accountname as fathername,c.accountname as fatherfater,c.accountnumber as fatherfathernumber
,d.accountnumber as rootnumber
, Round(dbo.tblEntriesDetails.MCAmount,3) as MCAmount,tblEntries.thedate as thed ,tblEntries.docType,tblEntries.docid,a.fatherid,dbo.tblEntriesDetails.notes,
    [tblEntriesDetails].[BranchID] AS [BranchID]

FROM      dbo. tblEntriesDetails,dbo.tblAccounts a,dbo.tblAccounts b,dbo.tblCurrencies,tblEntries,tblAccounts c,tblAccounts d


WHERE       dbo.tblEntriesDetails.AccountID = a.id  and dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID  and tblEntriesDetails.parentid=tblEntries.id
and a.fathernumber=b.accountnumber and b.fathernumber=c.accountnumber
and c.fathernumber=d.accountnumber and   tblEntries.debited=1
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[VIEW2222]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT Round( tblEntriesDetails.amount ,3)  AS amount, dbo.tblCurrencies.Currencyname as currency,tblEntriesDetails.currencyid,tblCurrencies.exchangeprice,  Round(amount*exchangeprice ,3) as exchangeAmount

                      ,a.FatherNumber as father,a.accountname ,a. accountnumber,AccountID,a.accountreference as ref,b.accountname as fathername
, Round(dbo.tblEntriesDetails.MCAmount,3) as MCAmount,tblentries.thedate as thed ,tblEntries.docType,tblEntries.docid,a.fatherid,dbo.tblEntriesDetails.notes
   ,case when tblEntriesDetails.amount<0 then  Round( abs(amount*exchangeprice) ,3)else 0 end as maden ,case when tblEntriesDetails.amount>0 then  Round(amount*exchangeprice ,3) else 0 end  as daen         ,tblEntriesDetails.parentid        ,tblEntriesDetails.id as EntryID,
    [tblEntriesDetails].[BranchID] AS [BranchID]
FROM      dbo. tblEntriesDetails,dbo.tblAccounts a,dbo.tblAccounts b,dbo.tblCurrencies,tblEntries


WHERE       dbo.tblEntriesDetails.AccountID = a.id  and dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID  and tblEntriesDetails.parentid=tblEntries.id
and a.fathernumber=b.accountnumber and tblEntries.debited=1
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[viewConfiguring]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
Select tblConforming.ID AS [ID],tblAccounts_AccountID.AccountName AS [الحساب],tblConforming.Balance AS [الرصيد],tblCurrencies_CurrencyID.CurrencyName AS [العملة],tblConforming.State AS [حالته],tblConforming.TheDate AS [التاريخ ],tblConforming.Notes AS [ملاحظات],tblUsers_UserID.UserName AS [المستخدم],tblConforming.EnterTime AS [وقت الإدخال] ,
entryid,
    [tblConforming].[BranchID] AS [BranchID] From (((tblConforming INNER Join tblAccounts tblAccounts_AccountID ON tblConforming.AccountID=tblAccounts_AccountID.ID) INNER Join tblCurrencies tblCurrencies_CurrencyID ON tblConforming.CurrencyID=tblCurrencies_CurrencyID.ID) INNER Join tblUsers tblUsers_UserID ON tblConforming.UserID=tblUsers_UserID.ID)
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[viewExchangeDeff]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT accountid, accountname,currencyname, case when sum(amount)<0 then abs(sum(amount)) else 0 end as maden,
 case when sum(amount)>0 then abs(sum(amount)) else 0 end as daen,
  case when sum(mcamount)<0 then abs(sum(mcamount)) else 0 end as MCmaden,
 case when sum( mcamount)>0 then abs(sum(mcamount)) else 0 end as mcdaen,
 case when sum(amount)*tblCurrencies.exchangeprice<0 then abs(sum(amount)*tblCurrencies.exchangeprice) else 0 end as Exmaden,
 case when sum(amount)*tblCurrencies.exchangeprice>0 then abs(sum(amount)*tblCurrencies.exchangeprice) else 0 end as EXdaen

,case when sum( amount)*tblCurrencies.exchangeprice<0 and abs(sum(amount)*tblCurrencies.exchangeprice)>abs(sum(mcamount)) then -1*(abs(sum(amount)*tblCurrencies.exchangeprice)-abs(sum(mcamount)))

else case when (sum(mcamount))>0 and (sum(mcamount))>(sum(amount)*tblCurrencies.exchangeprice) and (sum(amount)*tblCurrencies.exchangeprice) >= 0
then (-1*sum(mcamount)-(sum(amount)*tblCurrencies.exchangeprice)  )

else case when sum(amount)*tblCurrencies.exchangeprice>0 and abs(sum( amount)*tblCurrencies.exchangeprice)<abs(sum(mcamount)) then  -1*(abs(sum(mcamount))-abs(sum(amount)*tblCurrencies.exchangeprice))
else 0 end end end as Defmaden
,

 case when sum(amount)*tblCurrencies.exchangeprice>0 and (sum(amount)*tblCurrencies.exchangeprice)>sum(mcamount)
 then abs(sum(amount)*tblCurrencies.exchangeprice)-abs(sum(mcamount))



else case when  sum(amount)*tblCurrencies.exchangeprice<0 and abs(sum(amount)*tblCurrencies.exchangeprice)<abs(sum(mcamount)) then abs(sum(mcamount))-abs(sum(amount)*tblCurrencies.exchangeprice)
  else 0   end  end    as Defdaen,
    CASE WHEN COUNT_BIG([tblEntriesDetails].[BranchID])=COUNT_BIG(*) AND MIN([tblEntriesDetails].[BranchID])=MAX([tblEntriesDetails].[BranchID]) THEN MIN([tblEntriesDetails].[BranchID]) END AS [BranchID]


from tblaccounts,tblCurrencies,tblEntriesDetails,tblEntries

where (tblaccounts.id=tblEntriesDetails.accountid and tblCurrencies.id=tblEntriesDetails.currencyid
and tblEntries.id=tblEntriesDetails.parentid  and tblEntries.debited=1) AND dbo.PetroXCanReadOperation([tblEntriesDetails].[BranchID])=1

group by accountid,accountname,currencyname,exchangeprice
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[viewRecive]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     dbo.tblReceiving.ID, dbo.tblReceiving.TheNumber AS الرقم, dbo.tblReceiving.ThePay AS الدفع,   Round(dbo.tblReceiving.PayAmount ,3) AS [مبلغ الدفع],
                      dbo.tblCurrencies.CurrencyName AS [عملة الدفع],  Round(dbo.tblReceiving.AccountAmount ,3) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب],
                      dbo.tblAccounts.AccountName AS [اسم الحساب],  dbo.tblReceiving.TheDate  AS التاريخ, dbo.tblReceiving.Notes AS ملاحظات,
                      dbo.tblReceiving.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblReceiving.ChequeNumber AS [رقم الشيك],
                      dbo.tblReceiving.ChequeDate AS [تاريخ الشيك], dbo.tblReceiving.ChequeBank AS [اسم البنك], dbo.tblUsers.UserName AS المستخدم,
                      dbo.tblReceiving.Prints AS الطبعات, dbo.tblReceiving.EnterTime AS [وقت الإدخال],
    [tblReceiving].[BranchID] AS [BranchID]
FROM         dbo.tblReceiving INNER JOIN
                      dbo.tblCurrencies ON dbo.tblReceiving.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN
                      dbo.tblCurrencies tblCurrencies_1 ON dbo.tblReceiving.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN
                      dbo.tblAccounts ON dbo.tblReceiving.ToAccountID = dbo.tblAccounts.ID INNER JOIN
                      dbo.tblAccounts tblAccounts_1 ON dbo.tblReceiving.FromAccountID = tblAccounts_1.ID INNER JOIN
                      dbo.tblUsers ON dbo.tblReceiving.UserID = dbo.tblUsers.ID
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[vewAllDaily]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     TOP (10000000) dbo.tblStation_EntriesDetails.id, dbo.tblMaterials.materialName, dbo.tblEntries.TheDate, dbo.tblEntries.DocType, dbo.tblEntries.Notes, 'لتر' AS unit,
                      ABS(CASE WHEN tblStation_EntriesDetails.quitity > 0 THEN tblStation_EntriesDetails.quitity ELSE 0 END) AS incom,
                      ABS(CASE WHEN tblStation_EntriesDetails.quitity > 0 THEN tblStation_EntriesDetails.price ELSE 0 END) AS incomPrice,
                      ABS(CASE WHEN tblStation_EntriesDetails.quitity > 0 THEN tblStation_EntriesDetails.price * tblStation_EntriesDetails.quitity ELSE 0 END) AS incomAmount,
                      ABS(CASE WHEN tblStation_EntriesDetails.quitity < 0 THEN tblStation_EntriesDetails.quitity ELSE 0 END) AS outcom, ABS(CASE WHEN tblStation_EntriesDetails.quitity < 0 THEN
                          (SELECT     AVG(v.price)
                            FROM          vewSaleMaterials AS v
                            WHERE      v.materialID = tblStation_EntriesDetails.materialID AND v.entryID = tblStation_EntriesDetails.entryID AND v.quitity = abs(tblStation_EntriesDetails.quitity)) ELSE 0 END) AS outcomPrice,
                      ABS(CASE WHEN tblStation_EntriesDetails.quitity < 0 THEN
                          (SELECT     AVG(v.price) * MAX(v.quitity)
                            FROM          vewSaleMaterials AS v
                            WHERE      v.materialID = tblStation_EntriesDetails.materialID AND v.entryID = tblStation_EntriesDetails.entryID AND v.quitity = abs(tblStation_EntriesDetails.quitity)) ELSE 0 END)
                      AS outcomAmount,
                          (SELECT     SUM(s.quitity) AS Expr1
                            FROM          dbo.tblStation_EntriesDetails AS s INNER JOIN
                                                   dbo.tblEntries AS e ON s.EntryID = e.ID
                            WHERE      (s.materialID = dbo.tblMaterials.id) AND (s.EntryID <= dbo.tblStation_EntriesDetails.EntryID) AND (s.id <= dbo.tblStation_EntriesDetails.id) AND (e.TheDate <= dbo.tblEntries.TheDate))
                      AS currentQuintity, dbo.tblStation_EntriesDetails.storageID, dbo.tblStation_EntriesDetails.materialID,
                          (SELECT     CASE WHEN COUNT(dbo.tblStation_DailySalse.amanat) > 0 THEN SUM(dbo.tblStation_DailySalse.amanat) ELSE 0 END AS Expr1
                            FROM          dbo.tblStation_DailySalse INNER JOIN
                                                   dbo.tblStation_Entries ON dbo.tblStation_DailySalse.st_EntryID = dbo.tblStation_Entries.id
                            WHERE      (dbo.tblStation_Entries.entryID = dbo.tblStation_EntriesDetails.EntryID)) AS amanat,
    [tblEntries].[BranchID] AS [BranchID]
FROM         dbo.tblMaterials INNER JOIN
                      dbo.tblStation_EntriesDetails ON dbo.tblMaterials.id = dbo.tblStation_EntriesDetails.materialID INNER JOIN
                      dbo.tblEntries ON dbo.tblStation_EntriesDetails.EntryID = dbo.tblEntries.ID
ORDER BY dbo.tblEntries.TheDate, dbo.tblMaterials.materialName
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER VIEW [dbo].[ViewDeffrent]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     accountname,currencyname, Round(sum(maden) ,3)as maden,
  Round(sum(daen),3) as daen,  Round(sum(mcmaden) ,3)as mcmaden,
  Round(sum(mcdaen),3) as mcdaen,
  Round(sum(EXmaden) ,3) as EXmaden, Round(sum(EXdaen) ,3) as EXdaen,
 Round(sum(defmaden) ,3) as defmaden, Round(sum(defdaen) ,3)as defdaen
,accountid,
    CASE WHEN COUNT_BIG([viewExchangeDeff].[BranchID])=COUNT_BIG(*) AND MIN([viewExchangeDeff].[BranchID])=MAX([viewExchangeDeff].[BranchID]) THEN MIN([viewExchangeDeff].[BranchID]) END AS [BranchID]
FROM       dbo.viewExchangeDeff

group by accountname,currencyname,accountid
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER VIEW [dbo].[viewTrialBalanc]
AS
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT CASE WHEN abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount < 0 THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20),
               (CAST(abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount < 0 THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M1,
               CASE WHEN abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount > 0 THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20),
               (CAST(abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount > 0 THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M2,
               CASE WHEN abs(SUM(CASE WHEN mcamount < 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20),
               (CAST(abs(SUM(CASE WHEN mcamount < 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M3,
               CASE WHEN abs(SUM(CASE WHEN mcamount > 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20),
               (CAST(abs(SUM(CASE WHEN mcamount > 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M4, CASE WHEN SUM(mcamount)
               < 0 THEN REPLACE(CONVERT(varchar(20), (CAST(abs(SUM(mcamount)) AS money)), 1), '.00', '') ELSE '' END AS MT, CASE WHEN SUM(mcamount) > 0 THEN REPLACE(CONVERT(varchar(20),
               (CAST(abs(SUM(mcamount)) AS money)), 1), '.00', '') ELSE '' END AS MTT, dbo.tblAccounts.AccountNumber, dbo.tblAccounts.AccountName, CASE WHEN LEN(tblAccounts.accountnumber)
               = 1 THEN 1 ELSE CASE WHEN LEN(tblAccounts.accountnumber) <> 1 AND accounttype = 'رئيسي' THEN 2 ELSE 3 END END AS levels,
    CASE WHEN COUNT_BIG([vewMain].[BranchID])=COUNT_BIG(*) AND MIN([vewMain].[BranchID])=MAX([vewMain].[BranchID]) THEN MIN([vewMain].[BranchID]) END AS [BranchID]
FROM  dbo.tblAccounts LEFT OUTER JOIN
               dbo.vewMain ON dbo.vewMain.AccountID = dbo.tblAccounts.ID AND dbo.PetroXCanReadOperation(dbo.vewMain.BranchID)=1
GROUP BY dbo.tblAccounts.AccountName, dbo.tblAccounts.AccountNumber, dbo.tblAccounts.AccountType
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

 ALTER procedure [dbo].[adddocumentsfounds]
@user_id bigint,
@found_id bigint,
@document varchar(50),
@notes varchar(max),
@enter_time varchar(50),
@userid bigint,
@processtype varchar(20),
@docid bigint

as

if(@processtype='insert')
begin
 insert into tbldocumentsfunds ([DocumentType],[AccountID],[TheUserID],[Notes],[UserID],[EnterTime]) values(@document,@found_id,@user_id,@notes,@userid,@enter_time)
end
else if(@processtype='update')
begin
update tbldocumentsfunds set documenttype=@document,accountid=@found_id,theuserid=@user_id,notes=@notes,userid=@userid,entertime=@enter_time
where id=@docid
end
else if(@processtype='del')
begin
delete from tbldocumentsfunds where id=@docid
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[AddNewAcco]
@father_id varchar(20),@acco_name varchar(150),@acco_number varchar(20),@acco_type varchar(50),@acco_ref varchar(50),@enter_time varchar(50),
@user_id varchar(20)


AS

begin

insert into tblAccounts ([FatherNumber],[AccountName],[AccountNumber],[AccountType],[AccountReference],[GroupID],[System],[FatherID],[EnterTime],[UserID])  values (@father_id,@acco_name,@acco_number,@acco_type,@acco_ref,1,0,@father_id,@enter_time,1*@user_id)

end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROC [dbo].[GetAllAccounts]
AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

SELECT     dbo.tblAccounts.ID, tblAccounts_1.AccountName AS [الحساب الأب], dbo.tblAccounts.AccountName AS [اسم الحساب],
                      dbo.tblAccounts.AccountNumber AS [رقم الحساب], dbo.tblAccounts.AccountType AS [نوع الحساب], dbo.tblAccounts.AccountReference AS [الحساب الختامي],
                      dbo.tblUsers.UserName AS المستخدم, dbo.tblAccounts.EnterTime AS [وقت الادخال], dbo.tblAccounts.System,
       [tblAccounts].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblAccounts].[BranchID]) AS BranchName
FROM         dbo.tblAccounts LEFT OUTER JOIN
                      dbo.tblUsers ON dbo.tblAccounts.UserID = dbo.tblUsers.ID LEFT OUTER JOIN
                      dbo.tblAccounts tblAccounts_1 ON dbo.tblAccounts.FatherNumber = tblAccounts_1.AccountNumber
WHERE     ((dbo.tblAccounts.FatherNumber IS NOT NULL)) AND dbo.PetroXCanReadAccount([tblAccounts].[ID],[tblAccounts].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblAccounts].[BranchID]))
order by tblAccounts.fathernumber;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

/****** Object:  View dbo.vewMain    Script Date: 31/07/2008 09:57:16 ص ******/
ALTER proc dbo.Main
AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

begin
SELECT tblEntriesDetails.amount   AS amount, dbo.tblCurrencies.Currencyname as currency,tblEntriesDetails.currencyid

                      ,FatherNumber as father,accountname ,AccountID as [رقم الحساب]
,dbo.tblEntriesDetails.MCAmount,tblEntries.thedate as thed ,tblEntries.docType,fatherid

FROM      dbo. tblEntriesDetails,dbo.tblAccounts,dbo.tblCurrencies,tblEntries


WHERE       (dbo.tblEntriesDetails.AccountID = tblaccounts.id  and dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID  and tblEntriesDetails.parentid=tblEntries.id) AND dbo.PetroXCanReadOperation([tblEntriesDetails].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblEntriesDetails].[BranchID]))



SELECT sum(tblEntriesDetails.amount)   AS amount, dbo.tblCurrencies.Currencyname as currency,tblEntriesDetails.currencyid

                      ,0 as father,0 as [رقم الحساب],
sum(dbo.tblEntriesDetails.MCAmount),0 as thed ,'00' as doctype,0 as fatherid

FROM     tblEntriesDetails,dbo.tblCurrencies,tblEntries


WHERE         (dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID) AND dbo.PetroXCanReadOperation([tblEntriesDetails].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblEntriesDetails].[BranchID]))
group by currencyid,Currencyname
end;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[pro1]
@tbls as dt_Produc readonly
as

DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

create table #Test
(
    parentID varchar(100),
    thed varchar(100),
    docType varchar(100),
    docid varchar(100),
  accountname varchar(100),
  accountnumber varchar(100),
   maden varchar(100),
   daen varchar(100),
    currency varchar(100),
      currencyid varchar(100),
        AccountID varchar(100)
)
insert into #Test SELECT top 1 convert(varchar(100),parentID) as parentID,convert(varchar(100),thed,101) as thed
, convert(varchar(100),docType) as docType,convert(varchar(100),docid) as docid
,convert(varchar(100), accountname) as accountname
, convert(varchar(100),accountnumber) as accountnumber
, convert(varchar(100),case when amount<0 then abs(amount) else 0 end) as maden,
 convert(varchar(100),case when amount>0 then abs(amount) else 0 end) as daen,
convert(varchar(100),currency) as currency,
convert(varchar(100),currencyid) currencyid,convert(varchar(100),AccountID) AccountID
FROM  dbo.vewMain
WHERE dbo.PetroXCanReadOperation([vewMain].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[vewMain].[BranchID]));
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[proc_Professor]
as
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

declare
@test varchar(150),@test2 varchar(150),
@test3 varchar(150)
begin
create table #Test
(
    parentID varchar(100),
    thed datetime,
    docType varchar(100) COLLATE Arabic_CI_AI,
    docid varchar(100),
  accountname varchar(100) COLLATE Arabic_CI_AI,
  accountnumber varchar(100) COLLATE Arabic_CI_AI,
   maden float,
   daen float,
    currency varchar(100) COLLATE Arabic_CI_AI,
      currencyid varchar(100),
        AccountID varchar(100),
          thenumber varchar(100),

)


insert into #Test SELECT convert(varchar(100),parentID) as parentID,thed as thed
, convert(varchar(100),docType) as docType,
docid as docid
,convert(varchar(100), accountname) as accountname
, convert(varchar(100),accountnumber) as accountnumber
, convert(float,case when amount<0 then abs(amount) else 0 end) as maden,
 convert(float,case when amount>0 then abs(amount) else 0 end) as daen,
convert(varchar(100),currency) as currency,
convert(varchar(100),currencyid) currencyid,convert(varchar(100),AccountID) AccountID,
ROW_NUMBER() OVER(PARTITION BY parentID ORDER BY parentID,docid DESC)
  as thenumber
FROM  dbo.vewMain v1
WHERE dbo.PetroXCanReadOperation([v1].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[v1].[BranchID]))
 order by parentID asc,currencyid desc
insert into #Test SELECT convert(varchar(100),parentID) as parentID,thed as thed
,'' as docType,docid as docid
,'-' as accountname
,'' as accountnumber
, convert(float,sum(case when amount<0 then abs(MCamount) else 0 end)) as maden,
 convert(float,sum(case when amount>0 then abs(MCamount) else 0 end)) as daen,
(select currencyName from tblCurrencies where ID=1) as currency,
 '1' as currencyid,'' AccountID,
COUNT(docid)+'1'+ROW_NUMBER() OVER(PARTITION BY parentID ORDER BY parentID,docid DESC) as thenumber
FROM  dbo.vewMain
WHERE dbo.PetroXCanReadOperation([vewMain].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[vewMain].[BranchID]))
group by parentID,docid,thed




 select * from #Test



 end;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

 ALTER procedure [dbo].[sp_addfundinventory]
@thedate varchar(20),@notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20)
,@amount float,@currency_id bigint,@to_acco_id bigint,@to_acco_name varchar(100),@from_acco_id bigint,@from_acco_name varchar(100),@insert_type varchar(50)
,@entry_id bigint,@invent_amount float,@deff float
as
declare
 @ent_id bigint,
@doc_id bigint
,@mac_amount float
begin
set @mac_amount= convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@currency_id))
if @insert_type='insert'
begin
insert into tblfundsinventory ([TheNumber],[TheDate],[FundAccountID],[CurrencyID],[Amount],[Inventory],[Difference],[Notes],[UserID],[EnterTime],[EntryID],[InventoryAccountID],[TheYear]) values(0,@thedate,@from_acco_id,@currency_id,@amount,@invent_amount,@deff,@notes,@user_id,@entertime,0
,@to_acco_id,@theyear)
set @doc_id=(select top 1 tblfundsinventory.id   from tblfundsinventory  order by tblfundsinventory. id desc)


insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+1,'جرد الصندوق',@doc_id,@thedate,@notes,@user_id,0,'null',@entertime,@theyear )
set @ent_id=(select top 1 tblentries.id  from tblentries where doctype='جرد الصندوق'  order by tblentries. id desc)
update tblfundsinventory set thenumber=@doc_id+1,entryid=@ent_id where tblfundsinventory.id=@doc_id
end
else if @insert_type='update'
begin
set @ent_id=@entry_id


update  tblfundsinventory set thedate=@thedate,fundaccountid=@from_acco_id,currencyid=@currency_id,
amount=@amount,inventory=@invent_amount,difference=@deff
,notes=@notes,userid=@user_id,inventoryaccountid=@to_acco_id,theyear=@theyear where entryid=@entry_id
delete from tblentriesdetails where parentid=@entry_id
end


if @amount<0
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,(convert(float,@deff)),@currency_id,(convert(float,@mac_amount)*convert(float,@deff)),@from_acco_id,' فارق الجرد '+@notes,1,@user_id,@entertime)
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,-(convert(float,@deff)),@currency_id,-(convert(float,@mac_amount)*convert(float,@deff)),@to_acco_id,'فارق الجرد '+@notes,1,@user_id,@entertime)
end
else
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,(convert(float,@deff)),@currency_id,(convert(float,@mac_amount)*convert(float,@deff)),@to_acco_id,' فارق الجرد '+@notes,1,@user_id,@entertime)
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,-(convert(float,@deff)),@currency_id,-(convert(float,@mac_amount)*convert(float,@deff)),@from_acco_id,'فارق الجرد '+@notes,1,@user_id,@entertime)
end
end;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

 ALTER procedure [dbo].[sp_addmixtise]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20),@total_amount  float
,@amount float,@currency_id bigint,@acco_id bigint,@acco_name varchar(100),@insert_type varchar(50)
,@entry_id bigint,@process_type varchar(50)


as

declare
@doc_id bigint
begin

if @insert_type='insert'
begin
if exists (select * from tblentries where tblentries.id=@entry_id)
begin
if(convert(float,@total_amount)<0)
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,round(convert(float,@amount),3),@currency_id, round(convert(float,@total_amount),3),@acco_id,'علـــــيكم الى حساب /  ' +@acco_name+' // '+@notes,0,@user_id,@entertime)
end

else
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,round(convert(float,@amount),3),@currency_id,round(convert(float,@total_amount),3),@acco_id,'لـــــكم من حساب /  ' +@acco_name+' // '+@notes,0,@user_id,@entertime)
end
end
end
else if @insert_type='deff'
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,round(convert(float,@amount),3),@currency_id,round(convert(float,@total_amount),3),@acco_id,@notes,0,@user_id,@entertime)
end
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[sp_AddNewCurrency]
@c_id bigint,@c_name varchar(50),@c_mac varchar(10),@c_bay varchar(10),@c_sell varchar(10),@c_min varchar(10)
,@c_max varchar(10),@c_arabic varchar(10),@c_english varchar(10),@user_id varchar(10),@date_time varchar(20)




AS

begin
if  exists (Select tblcurrencies.id from tblcurrencies where tblcurrencies.currencyname =@c_name)
begin

return

end
else
begin


 insert into tblcurrencies ([CurrencyName],[ExchangePrice],[BuyPrice],[SellPrice],[MinPrice],[MaxPrice],[ArabicCode],[EnglishCode],[UserID],[EnterTime]) values(@c_name, CONVERT(FLOAT,@c_mac),@c_bay,@c_sell,@c_min,@c_max,@c_arabic,@c_english,@user_id,@date_time)


end
end
return;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

 ALTER procedure [dbo].[sp_AddReciveFound]   @thedate varchar(20),
 @notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20)
  ,@amount float,@currency_id bigint,@to_acco_id bigint,@to_acco_name varchar(100)
  ,@from_acco_id bigint,@from_acco_name varchar(100),@insert_type varchar(50)
  ,@entry_id bigint,@monawalat varchar(2000)      as  declare   @ent_id bigint,
   @doc_id bigint  ,@mac_amount float
    begin  set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@currency_id))
     if @insert_type='insert'   begin
        insert into tblreceiving ([TheNumber],[ThePay],[PayAmount],[PayCurrencyID],[AccountAmount],[AccountCurrencyID],[ToAccountID],[TheDate],[Notes],[Monawalat],[FromAccountID],[ChequeNumber],[ChequeDate],[ChequeBank],[UserID],[Prints],[EnterTime],[EntryID],[TheYear]) values(0,'نقداً',@amount,@currency_id,@amount,@currency_id,@to_acco_id,convert(varchar,@thedate),N''+@notes+'',@monawalat,@from_acco_id,' ',' ',' ',@user_id,0,@entertime,0  ,@theyear)    set @doc_id=(select top 1 tblreceiving.id   from tblreceiving  order by tblreceiving. id desc)    insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+1,'قبض عملاء ',@doc_id,@thedate,N''+@notes+'',@user_id,1,'null',@entertime,@theyear )
          set @ent_id=(select top 1 tblentries.id  from tblentries where doctype='قبض عملاء '  order by tblentries. id desc)    update tblreceiving set thenumber=@doc_id+1,entryid=@ent_id where tblreceiving.id=@doc_id      insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,convert(float,@amount),@currency_id,(convert(float,@mac_amount)*convert(float,@amount)),@to_acco_id,'من حساب '+@from_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime)    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,-(convert(float,@amount)),@currency_id,-(convert(float,@mac_amount)*convert(float,@amount)),@from_acco_id,' الى حساب    /  ' +@to_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime)      end  else if @insert_type='update'  begin    update tblentries set thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime where tblentries.id=@entry_id    update tblreceiving set monawalat=@monawalat, accountamount=@amount,accountcurrencyid=@currency_id, payamount=@amount,paycurrencyid=@currency_id,fromaccountid=@from_acco_id,toaccountid=@to_acco_id,thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime,theyear=@theyear where tblreceiving.entryid=@entry_id  delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,convert(float,@amount),@currency_id,(convert(float,@mac_amount)*convert(float,@amount)),@to_acco_id,'من حساب '+@from_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime)    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,-(convert(float,@amount)),@currency_id,-(convert(float,@mac_amount)*convert(float,@amount)),@from_acco_id,' الى حساب    /  ' +@to_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime)        end  end;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

 ALTER procedure [dbo].[sp_addsellbuycurrency2]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@deb bigint,@entertime varchar(50),@theyear varchar(20)
,@amount float,@cu_id1 bigint,@cu_id2 bigint,@total_amount float,@cash_customer varchar(50),@price  float
,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@insert_type varchar(50),
@notes2 varchar(max),@deffid varchar(50)



as
declare
 @ent_id bigint,
@doc_id bigint,
@mac_amount float,

@ma_amount float,
@mac_acmount2 float

begin


if @insert_type='buy'
begin

set @mac_amount=convert(float,(select convert(float,tblcurrencies.exchangeprice)  from tblcurrencies where tblcurrencies.id=@cu_id1))
set @ma_amount=@mac_amount*@amount
set @mac_acmount2=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id2))



insert into tblbuycurrencies ([TheNumber],[SourceAmount],[SourceCurrencyID],[accountnumber],[SourcePay],[TargetAmount],[TargetCurrencyID],[TheDate],[Notes],[CashCustomerName],[Price],[UserID],[Prints],[EnterTime],[EntryID],[TestState],[Purpose],[Source],[TheYear]) values(0,@amount,@cu_id1,@acco_id,'نقد',@total_amount,@cu_id2,@thedate,@notes,@cash_customer,@price,@user_id,'null',@entertime,0,'قيد المراجعة'
,@prop,@source,@theyear)
set @doc_id=(select top 1  tblbuycurrencies.id  from tblbuycurrencies order by tblbuycurrencies. id desc)

insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+2,'شراء عملة',@doc_id,convert(datetime,@thedate),@notes,@user_id,@deb,'null',@entertime,@theyear )
set @ent_id=(select top 1 tblentries.id  from tblentries where doctype='شراء عملة'  order by tblentries. id desc)

update tblbuycurrencies set thenumber=@doc_id+2,entryid=@ent_id where tblbuycurrencies.id=@doc_id;


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,-(convert(float,@amount)),@cu_id1,-@ma_amount,@acco_id,@notes2,1,@user_id,@entertime)


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,convert(float,@total_amount),@cu_id2,convert(float,(@total_amount*@mac_acmount2)),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime)

if((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2))<>0)
begin

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,round((convert(float,(@mac_amount*@amount))-(convert(float,(@total_amount*@mac_acmount2)))),3),1,round((convert(float,(@mac_amount*@amount))-(convert(float,(@total_amount*@mac_acmount2)))),3),@deffid,@notes2 + ' من حـ/' +@acco_name ,1,@user_id,@entertime)
end
end
else if @insert_type='sell'
begin


set @mac_acmount2=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id2))
set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1))



insert into tblsellcurrencies ([TheNumber],[SourceAmount],[SourceCurrencyID],[accountnumber],[SourcePay],[TargetAmount],[TargetCurrencyID],[TheDate],[Notes],[CashCustomerName],[Price],[UserID],[Prints],[EnterTime],[EntryID],[TestState],[Purpose],[Source],[TheYear]) values(0,@amount,@cu_id1,@acco_id,' نقدا ',@total_amount,@cu_id2,@thedate,@notes,@cash_customer,@price,@user_id,'null',@entertime,0,'قيد المراجعة'
,@prop,@source,@theyear)

set @doc_id=(select top 1  tblsellcurrencies.id  from tblsellcurrencies order by tblsellcurrencies. id desc)

insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+1,'بيع عملة',@doc_id,@thedate,@notes,@user_id,@deb,'null',@entertime,@theyear )

set @ent_id=(select top 1 tblentries.id  from tblentries where doctype='بيع عملة'  order by tblentries. id desc)

update tblsellcurrencies set thenumber=@doc_id+1,entryid=@ent_id where tblsellcurrencies.id=@doc_id


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,convert(float,@amount),@cu_id1, convert(float,(@mac_amount*@amount)),@acco_id,@notes2,1,@user_id,@entertime)

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,-convert(float,@total_amount),@cu_id2,-convert(float,(@total_amount*@mac_acmount2)),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime)
if((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))<>0)
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,round((convert(float,(@total_amount*@mac_acmount2))-convert(float,(@mac_amount*@amount))),3),1,round((convert(float,(@total_amount*@mac_acmount2))-convert(float,(@mac_amount*@amount))),3),@deffid,@notes2+ ' الى حـ/' +@acco_name ,1,@user_id,@entertime)
end

end

END;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

 ALTER procedure [dbo].[sp_addsimpletise]
@thedate varchar(20),@notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20)
,@amount float,@currency_id bigint,@to_acco_id bigint,@to_acco_name varchar(100),@from_acco_id bigint,@from_acco_name varchar(100),@insert_type varchar(50)
,@entry_id bigint


as
declare
 @ent_id bigint,
@doc_id bigint
,@mac_amount float
,@mat varchar(2)
,@amountmin float
,@amountplus float
begin
set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@currency_id))
if @insert_type='insert'
begin


insert into tblsimpleties ([TheNumber],[Amount],[CurrencyID],[FromAccountID],[ToAccountID],[TheDate],[Notes],[UserID],[Prints],[EnterTime],[EntryID],[TheYear]) values(0,@amount,@currency_id,@from_acco_id,@to_acco_id,convert(varchar,@thedate),@notes,@user_id,'null',@entertime,0
,@theyear)

set @doc_id=(select top 1 tblsimpleties.id   from tblsimpleties  order by tblsimpleties. id desc)

insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+1,'قيد بسيط',@doc_id,@thedate,@notes,@user_id,1,'null',@entertime,@theyear )
set @ent_id=(select top 1 tblentries.id  from tblentries where doctype='قيد بسيط'  order by tblentries. id desc)

update tblsimpleties set thenumber=@doc_id+1,entryid=@ent_id where tblsimpleties.id=@doc_id

set @amountmin=convert(float,-(convert(float,@mac_amount)*convert(float,@amount)))
set @amountplus=convert(float,(convert(float,@mac_amount)*convert(float,@amount)))

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,convert(float,@amount),@currency_id,@amountplus,@to_acco_id,'لـــــكم من حساب /  ' +@from_acco_name+' // '+@notes,1,@user_id,@entertime)

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,convert(float,-convert(float,@amount)),@currency_id,@amountmin,@from_acco_id,'عليــــكم الى حساب    /  ' +@to_acco_name+' // '+@notes,1,@user_id,@entertime)



end
else if @insert_type='update'
begin

update tblentries set thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime where tblentries.id=@entry_id

update tblsimpleties set amount=@amount,currencyid=@currency_id,fromaccountid=@from_acco_id,toaccountid=@to_acco_id,thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime,theyear=@theyear where tblsimpleties.entryid=@entry_id
delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id

set @amountmin=convert(float,-(convert(float,@mac_amount)*convert(float,@amount)))
set @amountplus=convert(float,(convert(float,@mac_amount)*convert(float,@amount)))

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,convert(float,@amount),@currency_id,@amountplus,@to_acco_id,'لـــــكم من حساب /  ' +@from_acco_name+' // '+@notes,1,@user_id,@entertime)

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,convert(float,-convert(float,@amount)),@currency_id,@amountmin,@from_acco_id,'عليــــكم الى حساب    /  ' +@to_acco_name+' // '+@notes,1,@user_id,@entertime)



end
end;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

 ALTER procedure [dbo].[sp_AddSpeandingFound]
  @thedate varchar(20),@notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20)
  ,@amount float,@currency_id bigint,@to_acco_id bigint,@to_acco_name varchar(100),@from_acco_id bigint,
  @from_acco_name varchar(100),@insert_type varchar(50)  ,@entry_id bigint,@monawalat varchar(2000)
    as  declare   @ent_id bigint,  @doc_id bigint  ,@mac_amount float  begin
     set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@currency_id))
     if @insert_type='insert'   begin
        insert into tblspending ([TheNumber],[ThePay],[PayAmount],[PayCurrencyID],[AccountAmount],[AccountCurrencyID],[FromAccountID],[TheDate],[Notes],[Monawalat],[ToAccountID],[ChequeNumber],[ChequeDate],[ChequeBank],[UserID],[Prints],[EnterTime],[EntryID],[TheYear]) values(0,'نقداً',@amount,@currency_id,@amount,@currency_id,@from_acco_id,convert(varchar,@thedate),N''+@notes+'',@monawalat,@to_acco_id,' ',' ',' ',@user_id,0,@entertime,0  ,@theyear)    set @doc_id=(select top 1 tblspending.id   from tblspending  order by tblspending. id desc)
         insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+1,'صرف عملاء ',@doc_id,@thedate,N''+@notes+'',@user_id,1,'null',@entertime,@theyear )
          set @ent_id=(select top 1 tblentries.id  from tblentries where doctype='صرف عملاء ' order by tblentries. id desc)
             update tblspending set thenumber=@doc_id+1,entryid=@ent_id where tblspending.id=@doc_id    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,convert(float,@amount),@currency_id,(convert(float,@mac_amount)*convert(float,@amount)),@to_acco_id,'من حساب '+@from_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime)    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,-convert(float,@amount),@currency_id,-(convert(float,@mac_amount)*convert(float,@amount)),@from_acco_id,' الى حساب    /  ' +@to_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime)      end  else if @insert_type='update'  begin    update tblentries set thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime where tblentries.id=@entry_id    update tblspending set monawalat=@monawalat,accountamount=@amount,accountcurrencyid=@currency_id, payamount=@amount,paycurrencyid=@currency_id,fromaccountid=@from_acco_id,toaccountid=@to_acco_id,thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime,theyear=@theyear where tblspending.entryid=@entry_id  delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,convert(float,@amount),@currency_id,(convert(float,@mac_amount)*convert(float,@amount)),@to_acco_id,'من حساب '+@from_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime)    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,-convert(float,@amount),@currency_id,-(convert(float,@mac_amount)*convert(float,@amount)),@from_acco_id,' الى حساب    /  ' +@to_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime)        end  end;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

 ALTER procedure [dbo].[sp_editsellbuycurrency]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@entertime varchar(50),@deb varchar(20)
,@amount float,@cu_id1 bigint,@cu_id2 bigint,@cash_customer varchar(50),@price float
,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@entry_id varchar(50),@theyear varchar(20),
@total_amount float,@insert_type varchar(50),@notes2 varchar(max)


as
declare
@currency_name2 varchar(50),
@mac_amount float,
@mac_acmount2 float,
@currency_name varchar(50)
begin
begin



if  exists (select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id1  and parentid=@entry_id and accountid not in(91,90))
begin
set @mac_amount=convert(float,(select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id1  and parentid=@entry_id and accountid not in(91,90)))
end
else
begin
set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1))

end
if  exists (select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id2  and parentid=@entry_id and accountid not in(91,90))
begin
set @mac_acmount2=convert(float,(select mcamount/amount as exchangeprice from tblentriesdetails where currencyid=@cu_id2  and parentid=@entry_id and accountid not in(91,90)))
end
else
begin
set @mac_acmount2=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id2))

end
end

begin
update tblentries set thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime,debited=@deb where tblentries.id=@entry_id
if @insert_type='buy'
begin
update tblbuycurrencies set sourceamount=@amount,sourcecurrencyid=@cu_id1,accountnumber=@acco_id
,targetamount=@total_amount,targetcurrencyid=@cu_id2,thedate=@thedate,notes=@notes,cashcustomername=@cash_customer
,price=@price,entertime=@entertime,purpose=@prop,source=@source where tblbuycurrencies.entryid=@entry_id

delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,-(convert(float,@amount)),@cu_id1,-(convert(float,@mac_amount)*convert(float,@amount)),@acco_id,@notes2,1,@user_id,@entertime)


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,convert(float,@total_amount),@cu_id2,convert(float,@total_amount)*convert(float,@mac_acmount2),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime)

if((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2))<>0)
begin

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),1,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),90,@notes2 + ' من حـ/' +@acco_name ,1,@user_id,@entertime)
end
end
else if @insert_type='sell'
begin
update tblsellcurrencies set sourceamount=@amount,sourcecurrencyid=@cu_id1,accountnumber=@acco_id
,targetamount=@total_amount,targetcurrencyid=@cu_id2,thedate=@thedate,notes=@notes,cashcustomername=@cash_customer
,price=@price,entertime=@entertime,purpose=@prop,source=@source where tblsellcurrencies.entryid=@entry_id

delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,convert(float,@amount),@cu_id1, (convert(float,@mac_amount)*convert(float,@amount)),@acco_id,@notes2,1,@user_id,@entertime)

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,-convert(float,@total_amount),@cu_id2,-(convert(float,@total_amount)*convert(float,@mac_acmount2)),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime)
if((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))<>0)
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),1,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),91,@notes2+ ' الى حـ/' +@acco_name ,1,@user_id,@entertime)
end
end
end
end;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO


ALTER procedure [dbo].[sp_editsellbuycurrency2]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@entertime varchar(50),@deb varchar(20)
,@amount float,@cu_id1 bigint,@cu_id2 bigint,@cash_customer varchar(50),@price float
,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@entry_id varchar(50),@theyear varchar(20),
@total_amount float,@insert_type varchar(50),@notes2 varchar(max),@deffid varchar(50)


as
declare
@currency_name2 varchar(50),
@mac_amount float,
@mac_acmount2 float,
@currency_name varchar(50)
begin
begin



if  exists (select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id1  and parentid=@entry_id and accountid not in(@deffid))
begin
set @mac_amount=convert(float,(select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id1  and parentid=@entry_id and accountid not in(@deffid)))
end
else
begin
set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1))

end
if  exists (select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id2  and parentid=@entry_id and accountid not in(@deffid))
begin
set @mac_acmount2=convert(float,(select mcamount/amount as exchangeprice from tblentriesdetails where currencyid=@cu_id2  and parentid=@entry_id and accountid not in(@deffid)))
end
else
begin
set @mac_acmount2=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id2))

end
end

begin
update tblentries set thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime,debited=@deb where tblentries.id=@entry_id
if @insert_type='buy'
begin
update tblbuycurrencies set sourceamount=@amount,sourcecurrencyid=@cu_id1,accountnumber=@acco_id
,targetamount=@total_amount,targetcurrencyid=@cu_id2,thedate=@thedate,notes=@notes,cashcustomername=@cash_customer
,price=@price,entertime=@entertime,purpose=@prop,source=@source where tblbuycurrencies.entryid=@entry_id

delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,-(convert(float,@amount)),@cu_id1,-(convert(float,@mac_amount)*convert(float,@amount)),@acco_id,@notes2,1,@user_id,@entertime)


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,convert(float,@total_amount),@cu_id2,convert(float,@total_amount)*convert(float,@mac_acmount2),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime)

if((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2))<>0)
begin

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),1,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),@deffid,@notes2 + ' من حـ/' +@acco_name ,1,@user_id,@entertime)
end
end
else if @insert_type='sell'
begin
update tblsellcurrencies set sourceamount=@amount,sourcecurrencyid=@cu_id1,accountnumber=@acco_id
,targetamount=@total_amount,targetcurrencyid=@cu_id2,thedate=@thedate,notes=@notes,cashcustomername=@cash_customer
,price=@price,entertime=@entertime,purpose=@prop,source=@source where tblsellcurrencies.entryid=@entry_id

delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,convert(float,@amount),@cu_id1, (convert(float,@mac_amount)*convert(float,@amount)),@acco_id,@notes2,1,@user_id,@entertime)

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,-convert(float,@total_amount),@cu_id2,-(convert(float,@total_amount)*convert(float,@mac_acmount2)),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime)
if((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))<>0)
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@entry_id,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),1,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),@deffid,@notes2+ ' الى حـ/' +@acco_name ,1,@user_id,@entertime)
end
end
end
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[sp_general_getAccount]
AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

select * from tblaccounts where (accounttype='رئيسي') AND dbo.PetroXCanReadAccount([tblaccounts].[ID],[tblaccounts].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblaccounts].[BranchID]));
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROC [dbo].[sp_get_currency]
@select_type varchar(20)
AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

begin
if(@select_type='null')
begin
SELECT     dbo.tblCurrencies.ID, dbo.tblCurrencies.CurrencyName AS [اسم العملة], dbo.tblCurrencies.ExchangePrice AS [سعر التحويل],
                      dbo.tblCurrencies.BuyPrice AS [سعر الشراء], dbo.tblCurrencies.SellPrice AS [سعر البيع], dbo.tblCurrencies.MinPrice AS [أدنى سعر],
                      dbo.tblCurrencies.MaxPrice AS [أعلى سعر], dbo.tblCurrencies.ArabicCode AS [الرمز العربي], dbo.tblCurrencies.EnglishCode AS [الرمز الأجنبي],
                      dbo.tblUsers.UserName AS المستخدم, CONVERT(VarChar(10), dbo.tblCurrencies.EnterTime, 111) AS [وقت الإدخال],
       [tblCurrencies].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblCurrencies].[BranchID]) AS BranchName
FROM         dbo.tblCurrencies LEFT OUTER JOIN
                      dbo.tblUsers ON dbo.tblCurrencies.UserID = dbo.tblUsers.ID
WHERE dbo.PetroXCanReadOperation([tblCurrencies].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblCurrencies].[BranchID]))
end
else
begin
select tblcurrencies.id  from tblcurrencies where (currencyname=@select_type) AND dbo.PetroXCanReadOperation([tblcurrencies].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblcurrencies].[BranchID]))
end
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE [dbo].[sp_getAccount] AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

select * from tblAccounts
WHERE dbo.PetroXCanReadAccount([tblAccounts].[ID],[tblAccounts].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblAccounts].[BranchID]))
order by fathernumber;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[sp_getallbuies]
@date_time varchar(50)




AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

begin
if(@date_time='null')
begin
SELECT     dbo.tblBuyCurrencies.ID, dbo.tblBuyCurrencies.TheNumber AS الرقم,round(dbo.tblBuyCurrencies.SourceAmount  ,3) AS المبلغ,                dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ], round(dbo.tblBuyCurrencies.TargetAmount  ,3) AS القيمة, tblCurrencies_1.CurrencyName AS [عملة القيمة], dbo.tblBuyCurrencies.TheDate AS التاريخ, dbo.tblBuyCurrencies.Notes AS ملاحظات,                       dbo.tblBuyCurrencies.CashCustomerName AS [اسم زبون النقد], dbo.tblBuyCurrencies.price AS السعر, dbo.tblUsers.UserName AS المستخدم, dbo.tblBuyCurrencies.Prints AS الطبعات, dbo.tblBuyCurrencies.EnterTime AS [وقت الإدخال], dbo.tblBuyCurrencies.Purpose AS الغرض, dbo.tblBuyCurrencies.Source AS المصدر ,dbo.tblBuyCurrencies.entryid AS [رقم السند],
       [tblBuyCurrencies].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblBuyCurrencies].[BranchID]) AS BranchName  FROM         dbo.tblBuyCurrencies INNER JOIN                       dbo.tblAccounts ON dbo.tblBuyCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN                                 dbo.tblCurrencies ON dbo.tblBuyCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblBuyCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN                       dbo.tblUsers ON dbo.tblBuyCurrencies.UserID = dbo.tblUsers.ID
WHERE dbo.PetroXCanReadOperation([tblBuyCurrencies].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblBuyCurrencies].[BranchID]))
order by  dbo.tblBuyCurrencies.ID
end
else
begin
SELECT     dbo.tblBuyCurrencies.ID, dbo.tblBuyCurrencies.TheNumber AS الرقم,round(dbo.tblBuyCurrencies.SourceAmount  ,3) AS المبلغ,                      dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ], round(dbo.tblBuyCurrencies.TargetAmount  ,3) AS القيمة, tblCurrencies_1.CurrencyName AS [عملة القيمة], dbo.tblBuyCurrencies.TheDate AS التاريخ, dbo.tblBuyCurrencies.Notes AS ملاحظات,                       dbo.tblBuyCurrencies.CashCustomerName AS [اسم زبون النقد], dbo.tblBuyCurrencies.price    AS السعر, dbo.tblUsers.UserName AS المستخدم, dbo.tblBuyCurrencies.Prints AS الطبعات, dbo.tblBuyCurrencies.EnterTime AS [وقت الإدخال],dbo.tblBuyCurrencies.Purpose AS الغرض, dbo.tblBuyCurrencies.Source AS المصدر  ,dbo.tblBuyCurrencies.entryid AS [رقم السند],
       [tblBuyCurrencies].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblBuyCurrencies].[BranchID]) AS BranchName  FROM         dbo.tblBuyCurrencies INNER JOIN                       dbo.tblAccounts ON dbo.tblBuyCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN                      dbo.tblCurrencies ON dbo.tblBuyCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblBuyCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN                       dbo.tblUsers ON dbo.tblBuyCurrencies.UserID = dbo.tblUsers.ID
where (tblBuyCurrencies.TheDate like @date_time) AND dbo.PetroXCanReadOperation([tblBuyCurrencies].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblBuyCurrencies].[BranchID]))  order by  dbo.tblBuyCurrencies.ID
end
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[sp_getallsellcurrencies]
@date_time varchar(50)




AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

begin
if(@date_time='null')
begin
SELECT     dbo.tblSellcurrencies.ID, dbo.tblSellcurrencies.TheNumber AS الرقم,Round(dbo.tblSellcurrencies.SourceAmount  ,3)AS المبلغ,
      dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ], round( dbo.tblSellcurrencies.TargetAmount ,3) AS القيمة,
 tblCurrencies_1.CurrencyName AS [عملة القيمة], dbo.tblSellcurrencies.TheDate AS التاريخ, dbo.tblSellcurrencies.Notes AS ملاحظات,
    dbo.tblSellcurrencies.CashCustomerName AS [اسم زبون النقد], dbo.tblSellcurrencies.price AS السعر, dbo.tblUsers.UserName AS المستخدم,
 dbo.tblSellcurrencies.Prints AS الطبعات, dbo.tblSellcurrencies.EnterTime AS [وقت الإدخال],
 dbo.tblSellcurrencies.Purpose AS الغرض, dbo.tblSellcurrencies.Source AS المصدر ,dbo.tblSellcurrencies.entryid AS [رقم السند],
       [tblSellcurrencies].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblSellcurrencies].[BranchID]) AS BranchName
FROM         dbo.tblSellcurrencies INNER JOIN                       dbo.tblAccounts ON dbo.tblSellcurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN                                 dbo.tblCurrencies ON dbo.tblSellcurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSellcurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN
      dbo.tblUsers ON dbo.tblSellcurrencies.UserID = dbo.tblUsers.ID
WHERE dbo.PetroXCanReadOperation([tblSellcurrencies].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblSellcurrencies].[BranchID]))

order by dbo.tblSellcurrencies.ID
end
else
begin
SELECT     dbo.tblSellcurrencies.ID, dbo.tblSellcurrencies.TheNumber AS الرقم,Round(dbo.tblSellcurrencies.SourceAmount  ,3)AS المبلغ,
      dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ], round( dbo.tblSellcurrencies.TargetAmount ,3) AS القيمة,
 tblCurrencies_1.CurrencyName AS [عملة القيمة], dbo.tblSellcurrencies.TheDate AS التاريخ, dbo.tblSellcurrencies.Notes AS ملاحظات,
    dbo.tblSellcurrencies.CashCustomerName AS [اسم زبون النقد], dbo.tblSellcurrencies.price AS السعر, dbo.tblUsers.UserName AS المستخدم,
 dbo.tblSellcurrencies.Prints AS الطبعات, dbo.tblSellcurrencies.EnterTime AS [وقت الإدخال],
 dbo.tblSellcurrencies.Purpose AS الغرض, dbo.tblSellcurrencies.Source AS المصدر ,dbo.tblSellcurrencies.entryid AS [رقم السند],
       [tblSellcurrencies].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblSellcurrencies].[BranchID]) AS BranchName
FROM         dbo.tblSellcurrencies INNER JOIN
  dbo.tblAccounts ON dbo.tblSellcurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN
        dbo.tblCurrencies ON dbo.tblSellcurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN
              dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSellcurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN
      dbo.tblUsers ON dbo.tblSellcurrencies.UserID = dbo.tblUsers.ID
where (tblSellcurrencies.TheDate like @date_time) AND dbo.PetroXCanReadOperation([tblSellcurrencies].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblSellcurrencies].[BranchID]))   order by dbo.tblSellcurrencies.ID
end
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[sp_getMaxEntryID]
@process_type varchar(50)




AS
begin
select Top 1 tblEntries.id  from tblEntries where (tblentries.doctype=@process_type) AND (dbo.PetroXCurrentBranchID() IS NULL OR [tblEntries].[BranchID]=dbo.PetroXCurrentBranchID()) ORDER BY tblEntries. id DESC

end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[sp_GetMixesTies]
@date_time varchar(50),@statues int,@Entry_id varchar(50),@process_type varchar(50)

AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

begin
if(@date_time='all')
begin
SELECT tblEntries.id from tblEntries
Where (dbo.tblEntries.DocType=@process_type and tblEntries.debited=@statues) AND dbo.PetroXCanReadOperation([tblEntries].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblEntries].[BranchID]))
end
else if(@date_time='searsh')
begin
SELECT round(abs(dbo.tblEntriesDetails.Amount) ,3) AS المبلغ,
                      dbo.tblCurrencies.CurrencyName AS العملة,Case When  dbo.tblEntriesDetails.MCAmount<=0 Then Round(abs(dbo.tblEntriesDetails.MCAmount),3) Else 0 END AS مدين, Case When  dbo.tblEntriesDetails.MCAmount>0 Then round(dbo.tblEntriesDetails.MCAmount ,3) Else 0 END AS دائن,
                       Case When  dbo.tblEntriesDetails.MCAmount<=0 Then 'من حـ/' Else 'إلى حـ /' END AS القيد, dbo.tblAccounts.AccountName AS [اسم الحساب], dbo.tblEntriesDetails.Notes AS ملاحظات,tblEntriesDetails.id AS [رقم السند],tblEntries.id
,thedate
FROM         dbo.tblEntriesDetails INNER JOIN dbo.tblEntries On dbo.tblEntries.ID=dbo.tblEntriesDetails.ParentID INNER JOIN
                      dbo.tblCurrencies ON dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID INNER JOIN
                      dbo.tblAccounts ON dbo.tblEntriesDetails.AccountID = dbo.tblAccounts.ID
Where (dbo.tblEntries.DocType=@process_type and tblEntriesDetails.parentID=@Entry_id) AND dbo.PetroXCanReadOperation([tblEntriesDetails].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblEntriesDetails].[BranchID]))
order by tblEntriesDetails.id
end
else if(@date_time='first')
begin
SELECT tblEntriesDetails.id from tblEntriesDetails where (tblEntriesDetails.parentID=@Entry_id) AND dbo.PetroXCanReadOperation([tblEntriesDetails].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblEntriesDetails].[BranchID]))  order by tblEntriesDetails.id
end
else
begin
SELECT tblEntries.id from tblEntries
Where (dbo.tblEntries.DocType=@process_type and tblEntries.debited=@statues and tblEntries.thedate=@date_time) AND dbo.PetroXCanReadOperation([tblEntries].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblEntries].[BranchID]))  order by tblEntries.id
end
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

/****** Object:  View dbo.vewReceiving    Script Date: 31/07/2008 09:57:16 ص ******/
/****** Object:  View dbo.vewReceiving    Script Date: 12/06/2008 08:35:11 م ******/
ALTER proc dbo.sp_getReciveFound
@date_time varchar(20)

AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

if(@date_time='null')
begin
SELECT     dbo.tblReceiving.entryid  AS الرقم, dbo.tblReceiving.ThePay AS الدفع,  Round(dbo.tblReceiving.PayAmount ,3) AS [مبلغ الدفع],
                      dbo.tblCurrencies.CurrencyName AS [عملة الدفع],  Round(dbo.tblReceiving.AccountAmount ,3) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب],
                      dbo.tblAccounts.AccountName AS [اسم الحساب],  dbo.tblReceiving.TheDate  AS التاريخ, dbo.tblReceiving.Notes AS ملاحظات,
                      dbo.tblReceiving.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblReceiving.ChequeNumber AS [رقم الشيك],
                      dbo.tblReceiving.ChequeDate AS [تاريخ الشيك], dbo.tblReceiving.ChequeBank AS [اسم البنك], dbo.tblUsers.UserName AS المستخدم,
                      dbo.tblReceiving.Prints AS الطبعات, dbo.tblReceiving.EnterTime AS [وقت الإدخال],
       [tblReceiving].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblReceiving].[BranchID]) AS BranchName
FROM         dbo.tblReceiving INNER JOIN
                      dbo.tblCurrencies ON dbo.tblReceiving.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN
                      dbo.tblCurrencies tblCurrencies_1 ON dbo.tblReceiving.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN
                      dbo.tblAccounts ON dbo.tblReceiving.ToAccountID = dbo.tblAccounts.ID INNER JOIN
                      dbo.tblAccounts tblAccounts_1 ON dbo.tblReceiving.FromAccountID = tblAccounts_1.ID INNER JOIN
                      dbo.tblUsers ON dbo.tblReceiving.UserID = dbo.tblUsers.ID
WHERE dbo.PetroXCanReadOperation([tblReceiving].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblReceiving].[BranchID]))
order by tblReceiving.id
end
else
begin
SELECT     dbo.tblReceiving.entryid  AS الرقم, dbo.tblReceiving.ThePay AS الدفع,  Round(dbo.tblReceiving.PayAmount ,3) AS [مبلغ الدفع],
                      dbo.tblCurrencies.CurrencyName AS [عملة الدفع],  Round(dbo.tblReceiving.AccountAmount ,3) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب],
                      dbo.tblAccounts.AccountName AS [اسم الحساب],  dbo.tblReceiving.TheDate  AS التاريخ, dbo.tblReceiving.Notes AS ملاحظات,
                      dbo.tblReceiving.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblReceiving.ChequeNumber AS [رقم الشيك],
                      dbo.tblReceiving.ChequeDate AS [تاريخ الشيك], dbo.tblReceiving.ChequeBank AS [اسم البنك], dbo.tblUsers.UserName AS المستخدم,
                      dbo.tblReceiving.Prints AS الطبعات, dbo.tblReceiving.EnterTime AS [وقت الإدخال],
       [tblReceiving].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblReceiving].[BranchID]) AS BranchName
FROM         dbo.tblReceiving INNER JOIN
                      dbo.tblCurrencies ON dbo.tblReceiving.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN
                      dbo.tblCurrencies tblCurrencies_1 ON dbo.tblReceiving.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN
                      dbo.tblAccounts ON dbo.tblReceiving.ToAccountID = dbo.tblAccounts.ID INNER JOIN
                      dbo.tblAccounts tblAccounts_1 ON dbo.tblReceiving.FromAccountID = tblAccounts_1.ID INNER JOIN
                      dbo.tblUsers ON dbo.tblReceiving.UserID = dbo.tblUsers.ID
where (thedate=@date_time) AND dbo.PetroXCanReadOperation([tblReceiving].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblReceiving].[BranchID]))
order by tblReceiving.id
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

/****** Object:  View dbo.vewSimpleTies    Script Date: 31/07/2008 09:57:16 ص ******/
/****** Object:  View dbo.vewSimpleTies    Script Date: 12/06/2008 08:35:11 م ******/
ALTER proc [dbo].[sp_getSimpleTies]
@date_time varchar(50)
AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

begin
if(@date_time='null')
begin
SELECT     dbo.tblSimpleTies.ID, dbo.tblSimpleTies.TheNumber AS الرقم,  Round(dbo.tblSimpleTies.Amount ,3) AS  المبلغ, dbo.tblCurrencies.CurrencyName AS العملة,
                      dbo.tblAccounts.AccountName AS [من حساب], tblAccounts_1.AccountName AS [إلى حساب], CONVERT(VarChar(10), dbo.tblSimpleTies.TheDate, 111)
                      AS التاريخ, dbo.tblSimpleTies.Notes AS ملاحظات, dbo.tblUsers.UserName AS المستخدم, dbo.tblSimpleTies.Prints AS الطبعات,
                      dbo.tblSimpleTies.EnterTime AS [وقت الإدخال],tblSimpleTies.entryid AS [رقم العملية],
       [tblSimpleTies].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblSimpleTies].[BranchID]) AS BranchName
FROM         dbo.tblSimpleTies INNER JOIN
                      dbo.tblCurrencies ON dbo.tblSimpleTies.CurrencyID = dbo.tblCurrencies.ID INNER JOIN
                      dbo.tblAccounts ON dbo.tblSimpleTies.FromAccountID = dbo.tblAccounts.ID INNER JOIN
                      dbo.tblAccounts tblAccounts_1 ON dbo.tblSimpleTies.ToAccountID = tblAccounts_1.ID INNER JOIN
                      dbo.tblUsers ON dbo.tblSimpleTies.UserID = dbo.tblUsers.ID
WHERE dbo.PetroXCanReadOperation([tblSimpleTies].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblSimpleTies].[BranchID]))
order by  dbo.tblSimpleTies.ID
end
else
begin
SELECT     dbo.tblSimpleTies.ID, dbo.tblSimpleTies.TheNumber AS الرقم,  Round(dbo.tblSimpleTies.Amount ,3) AS  المبلغ, dbo.tblCurrencies.CurrencyName AS العملة,
                      dbo.tblAccounts.AccountName AS [من حساب], tblAccounts_1.AccountName AS [إلى حساب], CONVERT(VarChar(10), dbo.tblSimpleTies.TheDate, 111)
                      AS التاريخ, dbo.tblSimpleTies.Notes AS ملاحظات, dbo.tblUsers.UserName AS المستخدم, dbo.tblSimpleTies.Prints AS الطبعات,
                      dbo.tblSimpleTies.EnterTime AS [وقت الإدخال],tblSimpleTies.entryid AS [رقم العملية],
       [tblSimpleTies].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblSimpleTies].[BranchID]) AS BranchName
FROM         dbo.tblSimpleTies INNER JOIN
                      dbo.tblCurrencies ON dbo.tblSimpleTies.CurrencyID = dbo.tblCurrencies.ID INNER JOIN
                      dbo.tblAccounts ON dbo.tblSimpleTies.FromAccountID = dbo.tblAccounts.ID INNER JOIN
                      dbo.tblAccounts tblAccounts_1 ON dbo.tblSimpleTies.ToAccountID = tblAccounts_1.ID INNER JOIN
                      dbo.tblUsers ON dbo.tblSimpleTies.UserID = dbo.tblUsers.ID
where (tblSimpleTies.thedate=@date_time) AND dbo.PetroXCanReadOperation([tblSimpleTies].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblSimpleTies].[BranchID]))

order by  dbo.tblSimpleTies.ID
end
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

/****** Object:  View dbo.vewReceiving    Script Date: 31/07/2008 09:57:16 ص ******/
/****** Object:  View dbo.vewReceiving    Script Date: 12/06/2008 08:35:11 م ******/
ALTER proc dbo.sp_getSpeandingfound
@date_time varchar(20)

AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

if(@date_time='null')
begin
SELECT     dbo.tblSpending.entryid AS الرقم, dbo.tblSpending.ThePay AS الدفع,  round(dbo.tblSpending.PayAmount ,3) AS [مبلغ الدفع],
                      dbo.tblCurrencies.CurrencyName AS [عملة الدفع]  , round(dbo.tblSpending.AccountAmount ,3) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب],
                      dbo.tblAccounts.AccountName AS [اسم الحساب], dbo.tblSpending.TheDate  AS التاريخ, dbo.tblSpending.Notes AS ملاحظات,
                      dbo.tblSpending.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblSpending.ChequeNumber AS [رقم الشيك],
                      dbo.tblSpending.ChequeDate AS [تاريخ الشيك], dbo.tblSpending.ChequeBank AS [اسم البنك], dbo.tblUsers.UserName AS المستخدم,
                      dbo.tblSpending.Prints AS الطبعات, dbo.tblSpending.EnterTime AS [وقت الإدخال],
       [tblSpending].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblSpending].[BranchID]) AS BranchName
FROM         dbo.tblSpending INNER JOIN
                      dbo.tblCurrencies ON dbo.tblSpending.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN
                      dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSpending.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN
                      dbo.tblAccounts ON dbo.tblSpending.FromAccountID = dbo.tblAccounts.ID INNER JOIN
                      dbo.tblAccounts tblAccounts_1 ON dbo.tblSpending.ToAccountID = tblAccounts_1.ID INNER JOIN
                      dbo.tblUsers ON dbo.tblSpending.UserID = dbo.tblUsers.ID
WHERE dbo.PetroXCanReadOperation([tblSpending].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblSpending].[BranchID]))
order by tblSpending.id
end
else
begin
SELECT     dbo.tblSpending.entryid AS الرقم, dbo.tblSpending.ThePay AS الدفع,  round(dbo.tblSpending.PayAmount ,3) AS [مبلغ الدفع],
                      dbo.tblCurrencies.CurrencyName AS [عملة الدفع]  , round(dbo.tblSpending.AccountAmount ,3) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب],
                      dbo.tblAccounts.AccountName AS [اسم الحساب], dbo.tblSpending.TheDate  AS التاريخ, dbo.tblSpending.Notes AS ملاحظات,
                      dbo.tblSpending.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblSpending.ChequeNumber AS [رقم الشيك],
                      dbo.tblSpending.ChequeDate AS [تاريخ الشيك], dbo.tblSpending.ChequeBank AS [اسم البنك], dbo.tblUsers.UserName AS المستخدم,
                      dbo.tblSpending.Prints AS الطبعات, dbo.tblSpending.EnterTime AS [وقت الإدخال],
       [tblSpending].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblSpending].[BranchID]) AS BranchName
FROM         dbo.tblSpending INNER JOIN
                      dbo.tblCurrencies ON dbo.tblSpending.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN
                      dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSpending.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN
                      dbo.tblAccounts ON dbo.tblSpending.FromAccountID = dbo.tblAccounts.ID INNER JOIN
                      dbo.tblAccounts tblAccounts_1 ON dbo.tblSpending.ToAccountID = tblAccounts_1.ID INNER JOIN
                      dbo.tblUsers ON dbo.tblSpending.UserID = dbo.tblUsers.ID
where (thedate=@date_time) AND dbo.PetroXCanReadOperation([tblSpending].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblSpending].[BranchID]))
order by tblSpending.id
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[sp_getusers]

AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

select * from tblusers
WHERE dbo.PetroXCanReadOperation([tblusers].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblusers].[BranchID]))
order by id;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

 ALTER procedure [dbo].[sp_mixesties]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20)
,@insert_type varchar(50)
,@entry_id bigint,@process_type varchar(50)


as
declare
 @ent_id bigint,
@doc_id bigint

begin
if(@insert_type='insert')
begin

if(@notes='قيد اقفال'  or @notes='قيد فوارق صرف العملات')
begin
insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (0,0,@process_type,0,@thedate,@notes,@user_id,1,'null',@entertime,@theyear )
end
else
begin
insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (0,0,@process_type,0,@thedate,@notes,@user_id,0,'null',@entertime,@theyear )

end

set @doc_id=(select top 1 tblentries.id +1  from tblentries where tblentries.doctype=@process_type order by tblentries. id desc)
set @ent_id=(select top 1 tblentries.id  from tblentries where tblentries.doctype=@process_type order by tblentries. id desc)
update tblentries set entrynumber=@doc_id+1,docnumber=@doc_id+2,docid=@doc_id where id=@ent_id
end
else if(@insert_type='send')
begin
update tblentries set tblentries.debited=1 where tblentries.id=@entry_id
update tblentriesdetails set tblentriesdetails.costcenterid=1 where tblentriesdetails.parentid=@entry_id
end
else if(@insert_type='unsend')
begin
update tblentries set tblentries.debited=0 where tblentries.id=@entry_id
update tblentriesdetails set tblentriesdetails.costcenterid=0 where tblentriesdetails.parentid=@entry_id
end
else if(@insert_type='delete')
begin
delete from  tblentries  where tblentries.id=@entry_id

end
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[sp_Regions] AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

select * from tblRegions
WHERE dbo.PetroXCanReadOperation([tblRegions].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblRegions].[BranchID]));
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[sp_SearshAccount]
@acco_name varchar(150)

AS

DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

select tblAccounts.id,tblAccounts.accountnumber ,accountname,fathernumber,accountreference from tblAccounts where (tblAccounts.accountname like '%'+@acco_name+'%') AND dbo.PetroXCanReadAccount([tblAccounts].[ID],[tblAccounts].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblAccounts].[BranchID]));
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

 ALTER procedure [dbo].[sp_simpleti]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@deb bigint,@entertime varchar(50),@theyear varchar(20)
,@amount varchar(50),@cu_id1 bigint,@cu_id2 bigint,@total_amount varchar(50),@cash_customer varchar(50),@price varchar(50)
,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@insert_type varchar(50)



as
declare
 @ent_id bigint,
@doc_id bigint,
@mac_amount varchar(50),

@currency_name varchar(50)
begin
if @insert_type='buy'
begin
set @ent_id=(select max(tblentries.id)+1  from tblentries)
set @doc_id=(select max(tblbuycurrencies.id)+1  from tblbuycurrencies)
set @mac_amount=(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1)
set @currency_name=(select tblcurrencies.currencyname  from tblcurrencies where tblcurrencies.id=@cu_id1)
set @acco_id=(select tblaccounts.id from tblaccounts where  tblaccounts.accountname like @acco_name)

insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@ent_id+1,@doc_id+1,'شراء عملة',@doc_id,@thedate,@notes,@user_id,@deb,'null',@entertime,@theyear )

insert into tblbuycurrencies ([TheNumber],[SourceAmount],[SourceCurrencyID],[accountnumber],[SourcePay],[TargetAmount],[TargetCurrencyID],[TheDate],[Notes],[CashCustomerName],[Price],[UserID],[Prints],[EnterTime],[EntryID],[TestState],[Purpose],[Source],[TheYear]) values(@doc_id+1,@amount,@cu_id1,@acco_id,'نقد',@total_amount,@cu_id2,@thedate,@notes,@cash_customer,@price,@user_id,'null',@entertime,@ent_id,'قيد المراجعة'
,@prop,@source,@theyear)

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,-1*@amount,@cu_id1,-1 * @mac_amount*@amount,@acco_id,@amount+@currency_name+' شراء سعر ' +@price+ ' ويقابلها ' +@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime)


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,@total_amount,@cu_id2,@total_amount,@acco_id,@amount+@currency_name+' شراء سعر ' +@price+ ' ويقابلها ' +@total_amount+' يمني // ' +@notes,1,@user_id,@entertime)

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,(1 * @mac_amount*@amount)-@total_amount,@cu_id2,(1 * @mac_amount*@amount)-@total_amount,90, 'شراء '+@amount+@currency_name + ' من حـ/' +@acco_name +' مقابل '+@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime)

end
else if @insert_type='sell'
begin

set @ent_id=(select max(tblentries.id)+1  from tblentries)
set @doc_id=(select max(tblsellcurrencies.id)+1  from tblsellcurrencies)
set @mac_amount=(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1)
set @currency_name=(select tblcurrencies.currencyname  from tblcurrencies where tblcurrencies.id=@cu_id1)
set @acco_id=(select tblaccounts.id from tblaccounts where  tblaccounts.accountname like @acco_name)

insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@ent_id+2,@doc_id+2,'بيع عملة ',@doc_id+1,@thedate,@notes,@user_id,@deb,'null',@entertime,@theyear )

insert into tblsellcurrencies ([TheNumber],[SourceAmount],[SourceCurrencyID],[accountnumber],[SourcePay],[TargetAmount],[TargetCurrencyID],[TheDate],[Notes],[CashCustomerName],[Price],[UserID],[Prints],[EnterTime],[EntryID],[TestState],[Purpose],[Source],[TheYear]) values(@doc_id+2,@amount,@cu_id1,@acco_id,' نقدا ',@total_amount,@cu_id2,@thedate,@notes,@cash_customer,@price,@user_id,'null',@entertime,@ent_id,'قيد المراجعة'
,@prop,@source,@theyear)

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,@amount,@cu_id1, 1*@mac_amount*@amount,@acco_id,@amount+@currency_name+' بيع سعر ' +@price+ ' ويقابلها ' +@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime)


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,-1*@total_amount,@cu_id2,-1*@total_amount,@acco_id,@amount+@currency_name+' بيع سعر ' +@price+ ' ويقابلها ' +@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime)

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime]) values(@ent_id,1*@total_amount-(1 * @mac_amount*@amount),@cu_id2,1*@total_amount-(1 * @mac_amount*@amount),91, 'بيع  '+@amount+@currency_name + ' الى حـ/' +@acco_name +' مقابل '+@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime)


end
end;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO


ALTER proc [dbo].[sp_vewMain]
AS
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

SELECT     dbo.tblEntriesDetails.ID, dbo.tblEntriesDetails.ParentID EntryID, dbo.tblEntriesDetails.Amount, dbo.tblEntriesDetails.CurrencyID,
                      dbo.tblCurrencies.CurrencyName, dbo.tblCurrencies.ExchangePrice, dbo.tblEntriesDetails.MCAmount, dbo.tblEntriesDetails.AccountID,
                      dbo.tblAccounts.AccountName, dbo.tblAccounts.AccountNumber, dbo.tblAccounts.FatherNumber, dbo.tblEntries.TheDate,
                      dbo.tblEntriesDetails.Notes, dbo.tblEntries.DocNumber, dbo.tblEntries.DocID, dbo.tblEntries.DocType, dbo.tblEntries.UserID,
                      dbo.tblUsers.UserName,
       [tblEntriesDetails].[BranchID] AS BranchID,(SELECT bx.BranchNameArabic FROM dbo.tblBranches AS bx WHERE bx.ID=[tblEntriesDetails].[BranchID]) AS BranchName
FROM         dbo.tblEntries INNER JOIN
                      dbo.tblEntriesDetails ON dbo.tblEntries.ID = dbo.tblEntriesDetails.ParentID INNER JOIN
                      dbo.tblAccounts ON dbo.tblEntriesDetails.AccountID = dbo.tblAccounts.ID INNER JOIN
                      dbo.tblCurrencies ON dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID LEFT OUTER JOIN
                      dbo.tblUsers ON dbo.tblEntries.UserID = dbo.tblUsers.ID
WHERE     ((dbo.tblEntries.Debited = 1)) AND dbo.PetroXCanReadOperation([tblEntriesDetails].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[tblEntriesDetails].[BranchID]))
order by dbo.tblEntriesDetails.ID;
GO


SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[test10]
@gID varchar(50) ,@vals varchar(50)
as
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

declare @tabl table(value varchar(50),gropID varchar(50))

insert into @tabl
select value,@gID as groupID from fn_split(@vals,',')

select sum(amount) as amount,tt.gropID from  @tabl tt,vewMain where (vewMain.accountID= tt.value) AND dbo.PetroXCanReadOperation([vewMain].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[vewMain].[BranchID])) group by gropID;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[TestPro] (@query varchar(555))
as
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

declare
@test varchar(150),@test2 varchar(150)
begin
set @test=@query ;
set @test=@test+'order by parentID,thenumber,currencyid';
create table #Test
(
    parentID varchar(100),
    thed varchar(100),
    docType varchar(100) COLLATE Arabic_CI_AI,
    docid varchar(100),
  accountname varchar(100) COLLATE Arabic_CI_AI,
  accountnumber varchar(100) COLLATE Arabic_CI_AI,
   maden float,
   daen float,
    currency varchar(100) COLLATE Arabic_CI_AI,
      currencyid varchar(100),
        AccountID varchar(100),
          thenumber varchar(100),

)


insert into #Test SELECT convert(varchar(100),parentID) as parentID,convert(varchar(100),thed,101) as thed
, convert(varchar(100),docType) as docType,
docid as docid
,convert(varchar(100), accountname) as accountname
, convert(varchar(100),accountnumber) as accountnumber
, convert(float,case when amount<0 then abs(amount) else 0 end) as maden,
 convert(float,case when amount>0 then abs(amount) else 0 end) as daen,
convert(varchar(100),currency) as currency,
convert(varchar(100),currencyid) currencyid,convert(varchar(100),AccountID) AccountID,
ROW_NUMBER() OVER(PARTITION BY parentID ORDER BY parentID,docid DESC)
  as thenumber
FROM  dbo.vewMain v1
WHERE dbo.PetroXCanReadOperation([v1].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[v1].[BranchID]))
 order by parentID asc,currencyid desc

insert into #Test SELECT convert(varchar(100),parentID) as parentID,'' as thed
, '' as docType,docid as docid
,'-' as accountname
, '' as accountnumber
, convert(float,sum(case when amount<0 then abs(MCamount) else 0 end)) as maden,
 convert(float,sum(case when amount>0 then abs(MCamount) else 0 end)) as daen,
(select currencyName from tblCurrencies where ID=1) as currency,
 '1' as currencyid,'' AccountID,
COUNT(docid)+'1'+ROW_NUMBER() OVER(PARTITION BY parentID ORDER BY parentID,docid DESC) as thenumber
FROM  dbo.vewMain
WHERE dbo.PetroXCanReadOperation([vewMain].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[vewMain].[BranchID]))
group by parentID,docid


set @test2=@query;
if (@test2='')
begin
set @test2='where accountname=''-''';
end
else
begin
set @test2=@test2+' and accountname=''-''';
end
EXEC (' insert into #Test SELECT ''775288883'' as parentID,'''' as thed
, '''' as docType,'''' as docid
,''الاجمـــــالي'' as accountname
, '''' as accountnumber
, convert(float,sum(maden)) as maden,
 convert(float,sum(daen)) as daen,
currency,
 ''1'' as currencyid,'''' AccountID,
''775288883'' as thenumber
FROM  #Test '+@test2+' group by currency')

EXEC ('select case when thenumber=''1'' and parentID<>''775288883'' then parentID else '''' end as [رقم القيد],
case when thenumber=''1'' then thed else '''' end as [التاريخ],
case when thenumber=''1'' then docType else '''' end as [نوع المستند],
case when thenumber=''1'' then docid else '''' end as [رقم المستند],
case when accountname in(''-'',''+'') then '''' else accountname end as[اسم الحساب],accountnumber as [رقم الحساب],
case when maden<>''0'' then REPLACE(CONVERT(varchar(20),(CAST(maden AS money)), 1), ''.00'', '''') else '''' end as [مدين],
case when daen<>''0'' then REPLACE(CONVERT(varchar(20),(CAST(daen AS money)), 1), ''.00'', '''') else '''' end as [دائن],
currency as [العملة],currencyid,case when accountname in(''-'') then ''-''  else case when thenumber in(''775288883'') then ''+'' else convert(varchar,accountid) end end as
accountid,
thenumber
 from #Test '+@test)

 end;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[TestPro10] (@query varchar(555))
as
DECLARE @PetroXSelectedBranches TABLE (BranchID bigint NOT NULL PRIMARY KEY);
IF dbo.PetroXCurrentBranchID()=1 AND OBJECT_ID(N'tempdb..#PetroXSelectedBranches',N'U') IS NOT NULL
    INSERT @PetroXSelectedBranches (BranchID) SELECT BranchID FROM #PetroXSelectedBranches;

declare
@test varchar(150),@test2 varchar(150)
begin
set @test=@query ;
set @test=@test+' order by parentID,thenumber,currencyid';
create table #Test
(
    parentID varchar(100),
    thed varchar(100),
    docType varchar(100) COLLATE Arabic_CI_AI,
    docid varchar(100),
  accountname varchar(100) COLLATE Arabic_CI_AI,
  accountnumber varchar(100) COLLATE Arabic_CI_AI,
   maden float,
   daen float,
    currency varchar(100) COLLATE Arabic_CI_AI,
      currencyid varchar(100),
        AccountID varchar(100),
          thenumber varchar(100),

)


insert into #Test SELECT convert(varchar(100),parentID) as parentID,convert(varchar(100),thed,101) as thed
, convert(varchar(100),docType) as docType,
docid as docid
,convert(varchar(100), accountname) as accountname
, convert(varchar(100),accountnumber) as accountnumber
, convert(float,case when amount<0 then abs(amount) else 0 end) as maden,
 convert(float,case when amount>0 then abs(amount) else 0 end) as daen,
convert(varchar(100),currency) as currency,
convert(varchar(100),currencyid) currencyid,convert(varchar(100),AccountID) AccountID,
ROW_NUMBER() OVER(PARTITION BY parentID ORDER BY parentID,docid DESC)
  as thenumber
FROM  dbo.vewMain v1
WHERE dbo.PetroXCanReadOperation([v1].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[v1].[BranchID]))
 order by parentID asc,currencyid desc

insert into #Test SELECT convert(varchar(100),parentID) as parentID,'' as thed
, '' as docType,docid as docid
,'-' as accountname
, '' as accountnumber
, convert(float,sum(case when amount<0 then abs(MCamount) else 0 end)) as maden,
 convert(float,sum(case when amount>0 then abs(MCamount) else 0 end)) as daen,
(select currencyName from tblCurrencies where ID=1) as currency,
 '1' as currencyid,'' AccountID,
COUNT(docid)+'1'+ROW_NUMBER() OVER(PARTITION BY parentID ORDER BY parentID,docid DESC) as thenumber
FROM  dbo.vewMain
WHERE dbo.PetroXCanReadOperation([vewMain].[BranchID])=1 AND (NOT EXISTS (SELECT 1 FROM @PetroXSelectedBranches) OR EXISTS (SELECT 1 FROM @PetroXSelectedBranches AS px WHERE px.BranchID=[vewMain].[BranchID]))
group by parentID,docid


set @test2=@query;
if (@test2='')
begin
set @test2='where accountname=''-''';
end
else
begin
set @test2=@test2+' and accountname=''-''';
end
EXEC (' insert into #Test SELECT ''775288883'' as parentID,'''' as thed
, '''' as docType,'''' as docid
,''الاجمـــــالي'' as accountname
, '''' as accountnumber
, convert(float,sum(maden)) as maden,
 convert(float,sum(daen)) as daen,
currency,
 ''1'' as currencyid,'''' AccountID,
''775288883'' as thenumber
FROM  #Test '+@test2+' group by currency')

EXEC ('select case when thenumber=''1'' and parentID<>''775288883'' then parentID else '''' end as [رقم القيد],
case when thenumber=''1'' then thed else '''' end as [التاريخ],
case when thenumber=''1'' then docType else '''' end as [نوع المستند],
case when thenumber=''1'' then docid else '''' end as [رقم المستند],
case when accountname in(''-'',''+'') then '''' else accountname end as[اسم الحساب],accountnumber as [رقم الحساب],
case when maden<>''0'' then REPLACE(CONVERT(varchar(20),(CAST(maden AS money)), 1), ''.00'', '''') else '''' end as [مدين],
case when daen<>''0'' then REPLACE(CONVERT(varchar(20),(CAST(daen AS money)), 1), ''.00'', '''') else '''' end as [دائن],
currency as [العملة],currencyid,case when accountname in(''-'') then ''-''  else case when thenumber in(''775288883'') then ''+'' else convert(varchar,accountid) end end as
accountid,
thenumber
 from #Test '+@test)

 end;
GO


SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
