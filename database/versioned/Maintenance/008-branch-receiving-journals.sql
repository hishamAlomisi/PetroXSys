SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE VIEW dbo.vewBranchReceiving
AS
SELECT r.ID AS [الرقم],r.ThePay AS [الدفع],ABS(r.PayAmount) AS [مبلغ الدفع],c.CurrencyName AS [عملة الدفع],
    ABS(r.AccountAmount) AS [مبلغ الحساب],ac.CurrencyName AS [عملة الحساب],b.BranchNameArabic AS [الفرع],
    a.AccountName AS [اسم الحساب],e.TheDate AS [التاريخ],r.Notes AS [ملاحظات],r.Monawalat AS [مناولة],
    f.AccountName AS [الصندوق],u.UserName AS [المستخدم],r.Prints AS [الطبعات],r.EnterTime AS [وقت الإدخال],
    r.EntryID,r.RemoteEntryID,r.AccountBranchID,r.FromAccountID,r.ToAccountID,r.PayCurrencyID,r.BranchID,r.UserID,r.Version,
    a.AccountNumber AS PrintAccountNumber
FROM dbo.tblBranchReceiving r JOIN dbo.tblEntries e ON e.ID=r.EntryID
JOIN dbo.tblCurrencies c ON c.ID=r.PayCurrencyID JOIN dbo.tblCurrencies ac ON ac.ID=r.AccountCurrencyID
JOIN dbo.tblBranches b ON b.ID=r.AccountBranchID JOIN dbo.tblAccounts a ON a.ID=r.ToAccountID
JOIN dbo.tblAccounts f ON f.ID=r.FromAccountID JOIN dbo.tblUsers u ON u.ID=r.UserID
WHERE r.BranchID=dbo.PetroXCurrentBranchID();
GO
CREATE TRIGGER dbo.TR_tblBranchReceiving_RecordBranch ON dbo.tblBranchReceiving AFTER INSERT,UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL RETURN;
    IF @branch=1 OR EXISTS(SELECT 1 FROM deleted WHERE BranchID<>@branch)
        OR EXISTS(SELECT 1 FROM inserted WHERE BranchID<>@branch)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن حفظ أو تعديل أو حذف سند قبض بين الفروع خارج فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
    IF EXISTS(SELECT 1 FROM inserted) RETURN;
    DECLARE @previous varbinary(128)=CONTEXT_INFO(),@remote bigint,@local bigint,@target bigint,@id bigint,@context varbinary(128);
    DECLARE removed CURSOR LOCAL FAST_FORWARD FOR SELECT ID,EntryID,RemoteEntryID,AccountBranchID FROM deleted;
    OPEN removed;
    FETCH NEXT FROM removed INTO @id,@local,@remote,@target;
    BEGIN TRY
        WHILE @@FETCH_STATUS=0
        BEGIN
            IF NOT EXISTS(SELECT 1 FROM dbo.tblEntries WHERE ID=@remote AND DocID=@id AND DocType=N'قيد بعيد' AND BranchID=@target)
               OR NOT EXISTS(SELECT 1 FROM dbo.tblEntries WHERE ID=@local AND DocID=@id AND DocType=N'سند قبض بين الفروع' AND BranchID=@branch)
                RAISERROR(N'تغيّرت القيود المرتبطة بالسند. تعذر الحذف.',16,1);
            SET @context=0x50545842+CONVERT(binary(8),@target)+0x00000000+SUBSTRING(@previous,17,8);
            SET CONTEXT_INFO @context;
            DELETE dbo.tblEntriesDetails WHERE ParentID=@remote;
            DELETE dbo.tblEntries WHERE ID=@remote;
            SET CONTEXT_INFO @previous;
            DELETE dbo.tblEntriesDetails WHERE ParentID=@local;
            DELETE dbo.tblEntries WHERE ID=@local;
            FETCH NEXT FROM removed INTO @id,@local,@remote,@target;
        END;
        CLOSE removed;
        DEALLOCATE removed;
    END TRY
    BEGIN CATCH
        SET CONTEXT_INFO @previous;
        CLOSE removed;
        DEALLOCATE removed;
        DECLARE @message nvarchar(2048)=ERROR_MESSAGE();
        RAISERROR(@message,16,1);
    END CATCH;
END;
GO
ALTER TRIGGER dbo.TR_tblEntries_RecordBranch ON dbo.tblEntries AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    IF SUBSTRING(CONTEXT_INFO(),13,4) IN(0x42525350,0x42525243) AND DATALENGTH(CONTEXT_INFO())>=24
       AND NOT EXISTS(SELECT 1 FROM deleted d WHERE NOT EXISTS(SELECT 1 FROM (SELECT ID,BranchID,AccountBranchID,RemoteEntryID FROM dbo.tblBranchSpending WHERE SUBSTRING(CONTEXT_INFO(),13,4)=0x42525350
                UNION ALL SELECT ID,BranchID,AccountBranchID,RemoteEntryID FROM dbo.tblBranchReceiving WHERE SUBSTRING(CONTEXT_INFO(),13,4)=0x42525243) v
           WHERE v.ID=CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)) AND v.BranchID=@branch
             AND v.RemoteEntryID=d.ID AND d.DocType=N'قيد بعيد' AND d.DocID IN(0,v.ID)))
       AND NOT EXISTS(SELECT 1 FROM inserted i WHERE NOT EXISTS(SELECT 1 FROM (SELECT ID,BranchID,AccountBranchID,RemoteEntryID FROM dbo.tblBranchSpending WHERE SUBSTRING(CONTEXT_INFO(),13,4)=0x42525350
                UNION ALL SELECT ID,BranchID,AccountBranchID,RemoteEntryID FROM dbo.tblBranchReceiving WHERE SUBSTRING(CONTEXT_INFO(),13,4)=0x42525243) v
           WHERE v.ID=CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)) AND v.BranchID=@branch
             AND v.RemoteEntryID=i.ID AND i.DocType=N'قيد بعيد' AND i.DocID=v.ID AND i.BranchID=v.AccountBranchID)) RETURN;
    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;
    IF EXISTS(SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS(SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
    END;
END;
GO
ALTER TRIGGER dbo.TR_tblEntriesDetails_RecordBranch ON dbo.tblEntriesDetails AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    IF SUBSTRING(CONTEXT_INFO(),13,4) IN(0x42525350,0x42525243) AND DATALENGTH(CONTEXT_INFO())>=24
       AND NOT EXISTS(SELECT 1 FROM deleted d WHERE NOT EXISTS(SELECT 1 FROM (SELECT ID,BranchID,AccountBranchID,RemoteEntryID FROM dbo.tblBranchSpending WHERE SUBSTRING(CONTEXT_INFO(),13,4)=0x42525350
                UNION ALL SELECT ID,BranchID,AccountBranchID,RemoteEntryID FROM dbo.tblBranchReceiving WHERE SUBSTRING(CONTEXT_INFO(),13,4)=0x42525243) v
           WHERE v.ID=CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)) AND v.BranchID=@branch AND v.RemoteEntryID=d.ParentID))
       AND NOT EXISTS(SELECT 1 FROM inserted i WHERE NOT EXISTS(SELECT 1 FROM (SELECT ID,BranchID,AccountBranchID,RemoteEntryID FROM dbo.tblBranchSpending WHERE SUBSTRING(CONTEXT_INFO(),13,4)=0x42525350
                UNION ALL SELECT ID,BranchID,AccountBranchID,RemoteEntryID FROM dbo.tblBranchReceiving WHERE SUBSTRING(CONTEXT_INFO(),13,4)=0x42525243) v
           WHERE v.ID=CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)) AND v.BranchID=@branch AND v.RemoteEntryID=i.ParentID AND i.BranchID=v.AccountBranchID)) RETURN;
    IF @branch=1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرع الإدارة غير مخوّل بتعديل أو حذف سجلات هذه الشاشة.',16,74);
        RETURN;
    END;
    IF EXISTS(SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS(SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل أو حذف سجل لا يتبع فرع تسجيل الدخول الحالي.',16,73);
    END;
END;
GO
