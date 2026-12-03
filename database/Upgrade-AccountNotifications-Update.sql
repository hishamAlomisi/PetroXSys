-- SQL Server 2008 R2 and later. Refresh existing pending messages only.
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @lockResult int;
    EXEC @lockResult=sys.sp_getapplock @Resource=N'PetroX.AccountNotifications.Schema.v1',@LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=30000;
    IF @lockResult<0 RAISERROR(N'تعذر قفل تهيئة إشعارات الحسابات.',16,1);
    IF OBJECT_ID(N'dbo.tblMessages',N'U') IS NULL OR OBJECT_ID(N'dbo.tblAccountNotifications',N'U') IS NULL
        RAISERROR(N'يجب تهيئة إشعارات الحسابات أولاً.',16,1);

    IF OBJECT_ID(N'dbo.trg_AccountNotifications_EntriesDetails_Update',N'TR') IS NULL
        EXEC(N'CREATE TRIGGER dbo.trg_AccountNotifications_EntriesDetails_Update ON dbo.tblEntriesDetails AFTER UPDATE AS BEGIN SET NOCOUNT ON; END');
    EXEC(N'ALTER TRIGGER dbo.trg_AccountNotifications_EntriesDetails_Update
ON dbo.tblEntriesDetails
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM inserted i INNER JOIN dbo.tblMessages m ON m.EntryID=i.id WHERE m.messageStatus=0)
        RETURN;
    ;WITH QueueRows AS
    (
        SELECT m.id AS messageID,e.DocType,e.DocID,e.TheDate,
            CONVERT(nvarchar(max),ISNULL(i.Notes,'''')) AS notes,
            CONVERT(decimal(38,9),ISNULL(i.Amount,0)) AS signedAmount,
            CONVERT(nvarchar(50),ISNULL(c.CurrencyName,'''')) AS currencyName,
            n.sendBalance,
            ISNULL(balance.signedBalance,CONVERT(decimal(38,9),0)) AS signedBalance
        FROM inserted i
        INNER JOIN dbo.tblMessages m ON m.EntryID=i.id AND m.messageStatus=0
        INNER JOIN dbo.tblAccountNotifications n ON n.id=m.notificationID
        LEFT JOIN dbo.tblEntries e ON e.id=i.ParentID
        LEFT JOIN dbo.tblCurrencies c ON c.id=i.CurrencyID
        OUTER APPLY
        (
            SELECT SUM(CONVERT(decimal(38,9),ISNULL(prior.Amount,0))) AS signedBalance
            FROM dbo.tblEntriesDetails prior
            LEFT JOIN dbo.tblEntries priorHeader ON priorHeader.id=prior.ParentID
            WHERE (prior.AccountID=i.AccountID OR (prior.AccountID IS NULL AND i.AccountID IS NULL))
                AND (prior.CurrencyID=i.CurrencyID OR (prior.CurrencyID IS NULL AND i.CurrencyID IS NULL))
                AND (ISNULL(priorHeader.TheDate,CONVERT(datetime,''19000101'',112))<ISNULL(e.TheDate,CONVERT(datetime,''19000101'',112))
                    OR (ISNULL(priorHeader.TheDate,CONVERT(datetime,''19000101'',112))=ISNULL(e.TheDate,CONVERT(datetime,''19000101'',112)) AND prior.id<=i.id))
        ) balance
    ), NumberText AS
    (
        SELECT q.*,CONVERT(nvarchar(80),ABS(signedAmount)) AS amountString,
            CONVERT(nvarchar(80),ABS(signedBalance)) AS balanceString
        FROM QueueRows q
    ), TrimmedText AS
    (
        SELECT q.*,
            LEFT(amountString,LEN(amountString)-PATINDEX(''%[^0]%'',REVERSE(amountString))+1) AS amountTrimmed,
            LEFT(balanceString,LEN(balanceString)-PATINDEX(''%[^0]%'',REVERSE(balanceString))+1) AS balanceTrimmed
        FROM NumberText q
    ), DisplayText AS
    (
        SELECT q.*,
            CASE WHEN RIGHT(amountTrimmed,1)=''.'' THEN LEFT(amountTrimmed,LEN(amountTrimmed)-1) ELSE amountTrimmed END AS amountDisplay,
            CASE WHEN RIGHT(balanceTrimmed,1)=''.'' THEN LEFT(balanceTrimmed,LEN(balanceTrimmed)-1) ELSE balanceTrimmed END AS balanceDisplay
        FROM TrimmedText q
    )
    UPDATE target
    SET documentType=CONVERT(nvarchar(50),q.DocType),documentNumber=q.DocID,theDate=q.TheDate,notes=q.notes,
        messageText=CASE WHEN q.signedAmount<0 THEN N''عليكم مبلغ '' ELSE N''لكم مبلغ '' END+q.amountDisplay+N'' ''+q.currencyName
            +CASE WHEN LEN(q.notes)>0 THEN NCHAR(13)+NCHAR(10)+q.notes ELSE N'''' END
            +CASE WHEN q.sendBalance=0 THEN N'''' ELSE NCHAR(13)+NCHAR(10)
                +CASE WHEN q.signedBalance=0 THEN N''الرصيد صفر''
                    WHEN q.signedBalance>0 THEN N''الرصيد لكم ''+q.balanceDisplay+N'' ''+q.currencyName
                    ELSE N''الرصيد عليكم ''+q.balanceDisplay+N'' ''+q.currencyName END END,
        amount=ABS(q.signedAmount),currencyName=q.currencyName,netBalance=ABS(q.signedBalance)
    FROM dbo.tblMessages target
    INNER JOIN DisplayText q ON q.messageID=target.id
    WHERE target.messageStatus=0;
END');
    ENABLE TRIGGER dbo.trg_AccountNotifications_EntriesDetails_Update ON dbo.tblEntriesDetails;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
    DECLARE @errorMessage nvarchar(2048);
    SET @errorMessage=ERROR_MESSAGE();
    RAISERROR(@errorMessage,16,1);
END CATCH;
