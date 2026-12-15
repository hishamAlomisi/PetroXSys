SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- The existing header IDs and branch IDs stay in place. Only convert a complete
-- journal pair in the old orientation, identified by both its keys and its lines.
;WITH OldPairs AS
(
    SELECT j.EntryID, j.RemoteEntryID
    FROM dbo.tblBranchJournal j
    JOIN dbo.tblEntries a ON a.ID=j.EntryID AND a.DocID=j.ID AND a.BranchID=j.BranchID
    JOIN dbo.tblEntries b ON b.ID=j.RemoteEntryID AND b.DocID=j.ID
        AND b.BranchID=CASE WHEN j.DebitBranchID=j.BranchID THEN j.CreditBranchID ELSE j.DebitBranchID END
    WHERE a.DocType=N'سند قيد بين الفروع' AND b.DocType=N'قيد بعيد'
      AND EXISTS (SELECT 1 FROM dbo.tblEntriesDetails d WHERE d.ParentID=a.ID
                  HAVING COUNT(*)=2 AND COUNT(d.BranchID)=2 AND MIN(d.BranchID)=b.BranchID AND MAX(d.BranchID)=b.BranchID)
      AND EXISTS (SELECT 1 FROM dbo.tblEntriesDetails d WHERE d.ParentID=b.ID
                  HAVING COUNT(*)=2 AND COUNT(d.BranchID)=2 AND MIN(d.BranchID)=j.BranchID AND MAX(d.BranchID)=j.BranchID)
)
UPDATE e SET DocType=CASE WHEN e.ID=p.EntryID THEN N'قيد بعيد' ELSE N'سند قيد بين الفروع' END
FROM dbo.tblEntries e JOIN OldPairs p ON e.ID=p.EntryID OR e.ID=p.RemoteEntryID;
GO

ALTER TRIGGER dbo.TR_tblEntries_RecordBranch ON dbo.tblEntries AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    IF SUBSTRING(CONTEXT_INFO(),13,4)=0x42524A4C AND DATALENGTH(CONTEXT_INFO())>=24
       AND NOT EXISTS(SELECT 1 FROM deleted d WHERE NOT EXISTS(SELECT 1 FROM dbo.tblBranchJournal v
           WHERE v.ID=CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)) AND v.BranchID=@branch
             AND ((v.EntryID=d.ID AND d.DocType=N'قيد بعيد' AND d.BranchID=@branch)
               OR(v.RemoteEntryID=d.ID AND d.DocType=N'سند قيد بين الفروع' AND d.BranchID>1)) AND d.DocID IN(0,v.ID)))
       AND NOT EXISTS(SELECT 1 FROM inserted i WHERE NOT EXISTS(SELECT 1 FROM dbo.tblBranchJournal v
           WHERE v.ID=CONVERT(bigint,SUBSTRING(CONTEXT_INFO(),17,8)) AND v.BranchID=@branch AND i.DocID=v.ID
             AND ((v.EntryID=i.ID AND i.DocType=N'قيد بعيد' AND i.BranchID=@branch)
               OR(v.RemoteEntryID=i.ID AND i.DocType=N'سند قيد بين الفروع' AND i.BranchID=CASE WHEN v.DebitBranchID=@branch THEN v.CreditBranchID ELSE v.DebitBranchID END)))) RETURN;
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
