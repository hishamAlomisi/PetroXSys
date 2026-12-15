SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE VIEW dbo.vewBranchJournal
AS
SELECT r.ID AS [الرقم],ABS(r.PayAmount) AS [المبلغ],c.CurrencyName AS [العملة],db.BranchNameArabic AS [الفرع المدين],
    da.AccountName AS [الحساب المدين],cb.BranchNameArabic AS [الفرع الدائن],ca.AccountName AS [الحساب الدائن],
    e.TheDate AS [التاريخ],r.Notes AS [ملاحظات],u.UserName AS [المستخدم],r.Prints AS [الطبعات],r.EnterTime AS [وقت الإدخال],
    r.EntryID,r.RemoteEntryID,r.DebitBranchID,r.DebitAccountID,r.CreditBranchID,r.CreditAccountID,r.PayCurrencyID,r.BranchID,r.UserID,r.Version,
    da.AccountNumber AS DebitAccountNumber,ca.AccountNumber AS CreditAccountNumber
FROM dbo.tblBranchJournal r JOIN dbo.tblEntries e ON e.ID=r.EntryID
JOIN dbo.tblCurrencies c ON c.ID=r.PayCurrencyID JOIN dbo.tblBranches db ON db.ID=r.DebitBranchID
JOIN dbo.tblAccounts da ON da.ID=r.DebitAccountID JOIN dbo.tblBranches cb ON cb.ID=r.CreditBranchID
JOIN dbo.tblAccounts ca ON ca.ID=r.CreditAccountID JOIN dbo.tblUsers u ON u.ID=r.UserID
WHERE r.BranchID=dbo.PetroXCurrentBranchID();
GO
CREATE TRIGGER dbo.TR_tblBranchJournal_RecordBranch ON dbo.tblBranchJournal AFTER INSERT,UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL RETURN;
    IF @branch=1 OR EXISTS(SELECT 1 FROM deleted WHERE BranchID<>@branch)
        OR EXISTS(SELECT 1 FROM inserted WHERE BranchID<>@branch)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن حفظ أو تعديل أو حذف سند قيد بين الفروع خارج فرع تسجيل الدخول الحالي.',16,73);
        RETURN;
    END;
    IF EXISTS(SELECT 1 FROM inserted) RETURN;
    IF EXISTS(SELECT 1 FROM deleted d JOIN dbo.tblEntries e ON e.ID=d.EntryID OR e.ID=d.RemoteEntryID)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'احذف القيود وتفاصيلها ضمن عملية السند قبل حذف سجل الشاشة.',16,73);
    END;
    RETURN;
END;
GO
ALTER TRIGGER dbo.TR_tblEntries_RecordBranch ON dbo.tblEntries AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    IF SUBSTRING(CONTEXT_INFO(),13,4)=0x42524A4C AND DATALENGTH(CONTEXT_INFO())>=24
       AND NOT EXISTS(SELECT 1 FROM deleted d WHERE NOT EXISTS(SELECT 1 FROM dbo.tblBranchJournal v
           WHERE v.ID=CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)) AND v.BranchID=@branch
             AND ((v.EntryID=d.ID AND d.DocType=N'سند قيد بين الفروع' AND d.BranchID=@branch)
               OR(v.RemoteEntryID=d.ID AND d.DocType=N'قيد بعيد' AND d.BranchID>1)) AND d.DocID IN(0,v.ID)))
       AND NOT EXISTS(SELECT 1 FROM inserted i WHERE NOT EXISTS(SELECT 1 FROM dbo.tblBranchJournal v
           WHERE v.ID=CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)) AND v.BranchID=@branch AND i.DocID=v.ID
             AND ((v.EntryID=i.ID AND i.DocType=N'سند قيد بين الفروع' AND i.BranchID=@branch)
               OR(v.RemoteEntryID=i.ID AND i.DocType=N'قيد بعيد' AND i.BranchID=CASE WHEN v.DebitBranchID=@branch THEN v.CreditBranchID ELSE v.DebitBranchID END)))) RETURN;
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
    IF SUBSTRING(CONTEXT_INFO(),13,4)=0x42524A4C AND DATALENGTH(CONTEXT_INFO())>=24
       AND NOT EXISTS(SELECT 1 FROM deleted d WHERE NOT EXISTS(SELECT 1 FROM dbo.tblBranchJournal v
           WHERE v.ID=CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)) AND v.BranchID=@branch
             AND ((v.EntryID=d.ParentID AND d.BranchID=CASE WHEN v.DebitBranchID=@branch THEN v.CreditBranchID ELSE v.DebitBranchID END)
               OR(v.RemoteEntryID=d.ParentID AND d.BranchID=@branch))))
       AND NOT EXISTS(SELECT 1 FROM inserted i WHERE NOT EXISTS(SELECT 1 FROM dbo.tblBranchJournal v
           WHERE v.ID=CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)) AND v.BranchID=@branch
             AND ((v.EntryID=i.ParentID AND i.BranchID=CASE WHEN v.DebitBranchID=@branch THEN v.CreditBranchID ELSE v.DebitBranchID END)
               OR(v.RemoteEntryID=i.ParentID AND i.BranchID=@branch)))) RETURN;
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
