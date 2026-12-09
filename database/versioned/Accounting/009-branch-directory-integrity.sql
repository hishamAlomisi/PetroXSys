SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

DECLARE @firstID nvarchar(24), @otherID nvarchar(24);
SELECT TOP (1) @firstID=CONVERT(nvarchar(24), MIN(b.ID)), @otherID=CONVERT(nvarchar(24), MAX(b.ID))
FROM dbo.tblBranches b WITH (TABLOCKX, HOLDLOCK)
CROSS APPLY (VALUES (NULLIF(LTRIM(RTRIM(b.BranchNameArabic)) COLLATE DATABASE_DEFAULT,N'')),
                    (NULLIF(LTRIM(RTRIM(b.BranchNameEnglish)) COLLATE DATABASE_DEFAULT,N''))) names(BranchName)
WHERE names.BranchName IS NOT NULL
GROUP BY names.BranchName HAVING MIN(b.ID)<>MAX(b.ID)
ORDER BY MIN(b.ID),MAX(b.ID);
IF @firstID IS NOT NULL
BEGIN
    RAISERROR(N'يوجد اسم فرع مكرر بين السجلين %s و%s. صحّح التعارض ثم أعد تحديث البيانات.',16,1,@firstID,@otherID);
    RETURN;
END;

SELECT TOP (1) @firstID=CONVERT(nvarchar(24), MIN(ID)), @otherID=CONVERT(nvarchar(24), MAX(ID))
FROM dbo.tblBranches WHERE AccountID IS NOT NULL
GROUP BY AccountID HAVING COUNT(*)>1 ORDER BY MIN(ID),MAX(ID);
IF @firstID IS NOT NULL
BEGIN
    RAISERROR(N'الفرعان %s و%s مرتبطان بالحساب نفسه. صحّح الربط المتعارض ثم أعد تحديث البيانات.',16,1,@firstID,@otherID);
    RETURN;
END;

IF COL_LENGTH(N'dbo.tblBranches',N'IsProtected') IS NULL
    ALTER TABLE dbo.tblBranches ADD IsProtected bit NOT NULL CONSTRAINT DF_tblBranches_IsProtected DEFAULT (0);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tblBranches WHERE IsProtected=1)
BEGIN
    DECLARE @headOffice bigint, @candidates int;
    SELECT @headOffice=MIN(b.ID), @candidates=COUNT(*)
    FROM dbo.tblBranches b LEFT JOIN dbo.tblAccounts a ON a.ID=b.AccountID AND a.FatherNumber='1221'
    WHERE b.ID<>1 AND (LTRIM(RTRIM(b.BranchNameArabic))=N'المركز الرئيسي' OR LTRIM(RTRIM(a.AccountName))=N'المركز الرئيسي');
    IF @candidates<>1 OR NOT EXISTS (SELECT 1 FROM dbo.tblBranches WHERE ID=1)
    BEGIN
        RAISERROR(N'تعذر تحديد سجلي الإدارة والمركز الرئيسي بشكل فريد. راجع دليل الفروع ثم أعد تحديث البيانات.',16,1);
        RETURN;
    END;

    UPDATE dbo.tblBranches SET IsProtected=1 WHERE ID IN (1,@headOffice);
END
ELSE IF (SELECT COUNT(*) FROM dbo.tblBranches WHERE IsProtected=1)<>2
    OR NOT EXISTS (SELECT 1 FROM dbo.tblBranches WHERE ID=1 AND IsProtected=1)
BEGIN
    RAISERROR(N'علامات حماية الفروع الحالية لا تطابق سجلي الإدارة والمركز الرئيسي.',16,1);
    RETURN;
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.tblBranches') AND name=N'UX_tblBranches_AccountID')
    CREATE UNIQUE NONCLUSTERED INDEX UX_tblBranches_AccountID ON dbo.tblBranches(AccountID) WHERE AccountID IS NOT NULL;

IF OBJECT_ID(N'dbo.TR_tblBranches_ProtectDirectory',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER dbo.TR_tblBranches_ProtectDirectory ON dbo.tblBranches AFTER INSERT,UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER dbo.TR_tblBranches_ProtectDirectory ON dbo.tblBranches AFTER INSERT,UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted WHERE IsProtected=1) OR EXISTS (SELECT 1 FROM inserted WHERE IsProtected=1)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'فرعا الإدارة والمركز الرئيسي محميان من التعديل والحذف.',16,61);
        RETURN;
    END;

    -- The full Arabic name can exceed SQL Server 2008's index key limit. Lock the comparison so concurrent writes cannot both succeed.
    IF (UPDATE(BranchNameArabic) OR UPDATE(BranchNameEnglish)) AND EXISTS
    (
        SELECT 1
        FROM inserted i JOIN dbo.tblBranches b WITH (UPDLOCK, HOLDLOCK) ON b.ID<>i.ID
        CROSS APPLY (VALUES (NULLIF(LTRIM(RTRIM(i.BranchNameArabic)) COLLATE DATABASE_DEFAULT,N''),
                             NULLIF(LTRIM(RTRIM(i.BranchNameEnglish)) COLLATE DATABASE_DEFAULT,N''))) proposed(ArabicName,EnglishName)
        CROSS APPLY (VALUES (NULLIF(LTRIM(RTRIM(b.BranchNameArabic)) COLLATE DATABASE_DEFAULT,N''),
                             NULLIF(LTRIM(RTRIM(b.BranchNameEnglish)) COLLATE DATABASE_DEFAULT,N''))) existing(ArabicName,EnglishName)
        WHERE proposed.ArabicName IN (existing.ArabicName,existing.EnglishName)
           OR proposed.EnglishName IN (existing.ArabicName,existing.EnglishName)
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'اسم الفرع مستخدم في فرع آخر.',16,62);
        RETURN;
    END;
END;
