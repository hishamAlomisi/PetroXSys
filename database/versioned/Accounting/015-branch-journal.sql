SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.tblBranchJournal',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblBranchJournal(
        ID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblBranchJournal PRIMARY KEY,
        TheNumber bigint NULL,
        PayAmount float NOT NULL,
        PayCurrencyID bigint NOT NULL,
        TheDate varchar(50) NULL,
        Notes varchar(max) NULL,
        DebitBranchID bigint NOT NULL,
        DebitAccountID bigint NOT NULL,
        CreditBranchID bigint NOT NULL,
        CreditAccountID bigint NOT NULL,
        UserID bigint NOT NULL,
        Prints bigint NOT NULL CONSTRAINT DF_BranchJournal_Prints DEFAULT(0),
        EnterTime varchar(50) NULL,
        EntryID bigint NOT NULL,
        RemoteEntryID bigint NOT NULL,
        TheYear int NOT NULL,
        BranchID bigint NOT NULL,
        Version rowversion NOT NULL,
        CONSTRAINT UQ_BranchJournal_Entry UNIQUE(EntryID),
        CONSTRAINT UQ_BranchJournal_RemoteEntry UNIQUE(RemoteEntryID),
        CONSTRAINT FK_BranchJournal_Source FOREIGN KEY(BranchID) REFERENCES dbo.tblBranches(ID),
        CONSTRAINT FK_BranchJournal_DebitBranch FOREIGN KEY(DebitBranchID) REFERENCES dbo.tblBranches(ID),
        CONSTRAINT FK_BranchJournal_CreditBranch FOREIGN KEY(CreditBranchID) REFERENCES dbo.tblBranches(ID),
        CONSTRAINT FK_BranchJournal_DebitAccount FOREIGN KEY(DebitAccountID) REFERENCES dbo.tblAccounts(ID),
        CONSTRAINT FK_BranchJournal_CreditAccount FOREIGN KEY(CreditAccountID) REFERENCES dbo.tblAccounts(ID),
        CONSTRAINT FK_BranchJournal_Currency FOREIGN KEY(PayCurrencyID) REFERENCES dbo.tblCurrencies(ID),
        CONSTRAINT CK_BranchJournal_Branches CHECK(BranchID>1 AND DebitBranchID>1 AND CreditBranchID>1 AND DebitBranchID<>CreditBranchID
            AND (BranchID=DebitBranchID OR BranchID=CreditBranchID)),
        CONSTRAINT CK_BranchJournal_Entries CHECK(EntryID<>RemoteEntryID),
        CONSTRAINT CK_BranchJournal_Amount CHECK(PayAmount>0)
    );
    CREATE INDEX IX_BranchJournal_Branch ON dbo.tblBranchJournal(BranchID,ID);
END;

IF OBJECT_ID(N'dbo.tblPermissions',N'U') IS NOT NULL AND OBJECT_ID(N'dbo.tblRols',N'U') IS NOT NULL
BEGIN
    DECLARE @items TABLE(FormName nvarchar(100),ControlName nvarchar(100),Caption nvarchar(100),SourceName nvarchar(100),ActionNumber varchar(1));
    INSERT @items VALUES
        (N'frm_container',N'branchJournalToolStripMenuItem',N'سند قيد بين الفروع',N'القيودالبسيطةToolStripMenuItem','6'),
        (N'frmBranchJournal',N'btnAdd',N'إضافة',N'btnAdd','4'),
        (N'frmBranchJournal',N'btnEdit',N'تعديل',N'btnEdit','3'),
        (N'frmBranchJournal',N'btnDelete',N'حذف',N'btnDelete','2'),
        (N'frmBranchJournal',N'buttonX1',N'طباعة السند',N'buttonX1','5'),
        (N'frmBranchJournal',N'btnSearch',N'بحث',N'btnSearch','6'),
        (N'frmBranchJournal',N'btnRefersh',N'تحديث',N'btnRefersh','6'),
        (N'frmBranchJournal',N'btnClose',N'خروج',N'btnClose','6'),
        (N'frmBranchJournal',N'cmbFromAccount',N'الحساب المدين',N'cmbFromAccount','6'),
        (N'frmBranchJournal',N'cmbDebitBranch',N'الفرع المدين',N'cmbFromAccount','6'),
        (N'frmBranchJournal',N'cmbCreditBranch',N'الفرع الدائن',N'cmbToAccount','6'),
        (N'frmBranchJournal',N'cmbToAccount',N'الحساب الدائن',N'cmbToAccount','6'),
        (N'frmBranchJournal',N'cmbCurrencies',N'العملة',N'cmbCurrencies','6'),
        (N'frmBranchJournal',N'txtAmount',N'المبلغ',N'txtAmount','6'),
        (N'frmBranchJournal',N'txtNote',N'ملاحظات',N'txtNote','6'),
        (N'frmBranchJournal',N'dtpDate',N'التاريخ',N'dtpDate','6'),
        (N'frmBranchJournal',N'cmbShowType',N'نوع العرض',N'cmbShowType','6'),
        (N'frmBranchJournal',N'dtpShow',N'تاريخ العرض',N'dtpShow','6'),
        (N'frmBranchJournal',N'chkUser',N'بيانات المستخدم',N'chkUser','6');
    INSERT dbo.tblPermissions(ObjectName,TheValues,objectArabic,valueArabic,thecode,images)
    SELECT i.FormName,i.ControlName,CASE WHEN i.FormName=N'frm_container' THEN N'الصفحة الرئيسية' ELSE N'سند قيد بين الفروع' END,i.Caption,
        CASE WHEN i.FormName=N'frm_container' THEN N'System.Windows.Forms.ToolStripMenuItem' ELSE N'System.Windows.Forms.Control' END,i.ActionNumber
    FROM @items i WHERE NOT EXISTS(SELECT 1 FROM dbo.tblPermissions p WHERE p.ObjectName=i.FormName AND p.TheValues=i.ControlName);
    INSERT dbo.tblRols(PermissionID,GroupID,RolStatu)
    SELECT p.ID,r.GroupID,MIN(CONVERT(int,r.RolStatu)) FROM @items i
    JOIN dbo.tblPermissions p ON p.ObjectName=i.FormName AND p.TheValues=i.ControlName
    JOIN dbo.tblPermissions source ON source.ObjectName=CASE WHEN i.FormName=N'frm_container' THEN N'frm_container' ELSE N'frmSimpleTies' END AND source.TheValues=i.SourceName
    JOIN dbo.tblRols r ON r.PermissionID=source.ID
    WHERE NOT EXISTS(SELECT 1 FROM dbo.tblRols existing WHERE existing.PermissionID=p.ID AND existing.GroupID=r.GroupID)
    GROUP BY p.ID,r.GroupID;
    INSERT dbo.tblRols(PermissionID,GroupID,RolStatu)
    SELECT p.ID,r.GroupID,MIN(CONVERT(int,r.RolStatu)) FROM @items i
    JOIN dbo.tblPermissions p ON p.ObjectName=i.FormName AND p.TheValues=i.ControlName
    CROSS JOIN dbo.tblPermissions menu
    JOIN dbo.tblRols r ON r.PermissionID=menu.ID
    WHERE i.FormName=N'frmBranchJournal' AND menu.ObjectName=N'frm_container' AND menu.TheValues=N'branchJournalToolStripMenuItem'
      AND NOT EXISTS(SELECT 1 FROM dbo.tblRols existing WHERE existing.PermissionID=p.ID AND existing.GroupID=r.GroupID)
    GROUP BY p.ID,r.GroupID;
END;
