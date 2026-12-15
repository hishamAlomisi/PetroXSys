SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.tblBranchSpending',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblBranchSpending(
        ID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblBranchSpending PRIMARY KEY,
        TheNumber bigint NULL,
        ThePay varchar(50) NULL,
        PayAmount float NOT NULL,
        PayCurrencyID bigint NOT NULL,
        AccountAmount float NOT NULL,
        AccountCurrencyID bigint NOT NULL,
        FromAccountID bigint NOT NULL,
        TheDate varchar(50) NULL,
        Notes varchar(max) NULL,
        Monawalat varchar(1500) NULL,
        ToAccountID bigint NOT NULL,
        ChequeNumber varchar(20) NULL,
        ChequeDate varchar(50) NULL,
        ChequeBank varchar(50) NULL,
        UserID bigint NOT NULL,
        Prints bigint NOT NULL CONSTRAINT DF_BranchSpending_Prints DEFAULT(0),
        EnterTime varchar(50) NULL,
        EntryID bigint NOT NULL,
        RemoteEntryID bigint NOT NULL,
        TheYear int NOT NULL,
        BranchID bigint NOT NULL,
        AccountBranchID bigint NOT NULL,
        Version rowversion NOT NULL,
        CONSTRAINT UQ_BranchSpending_Entry UNIQUE(EntryID),
        CONSTRAINT UQ_BranchSpending_RemoteEntry UNIQUE(RemoteEntryID),
        CONSTRAINT FK_BranchSpending_Entry FOREIGN KEY(EntryID) REFERENCES dbo.tblEntries(ID),
        CONSTRAINT FK_BranchSpending_RemoteEntry FOREIGN KEY(RemoteEntryID) REFERENCES dbo.tblEntries(ID),
        CONSTRAINT FK_BranchSpending_Source FOREIGN KEY(BranchID) REFERENCES dbo.tblBranches(ID),
        CONSTRAINT FK_BranchSpending_Target FOREIGN KEY(AccountBranchID) REFERENCES dbo.tblBranches(ID),
        CONSTRAINT FK_BranchSpending_Account FOREIGN KEY(FromAccountID) REFERENCES dbo.tblAccounts(ID),
        CONSTRAINT FK_BranchSpending_Fund FOREIGN KEY(ToAccountID) REFERENCES dbo.tblAccounts(ID),
        CONSTRAINT FK_BranchSpending_PayCurrency FOREIGN KEY(PayCurrencyID) REFERENCES dbo.tblCurrencies(ID),
        CONSTRAINT FK_BranchSpending_AccountCurrency FOREIGN KEY(AccountCurrencyID) REFERENCES dbo.tblCurrencies(ID),
        CONSTRAINT CK_BranchSpending_Branches CHECK(BranchID>1 AND AccountBranchID>1 AND BranchID<>AccountBranchID),
        CONSTRAINT CK_BranchSpending_Entries CHECK(EntryID<>RemoteEntryID),
        CONSTRAINT CK_BranchSpending_Amount CHECK(PayAmount>0 AND AccountAmount>0)
    );
    CREATE INDEX IX_BranchSpending_Branch ON dbo.tblBranchSpending(BranchID,ID);
END;

IF OBJECT_ID(N'dbo.tblPermissions',N'U') IS NOT NULL AND OBJECT_ID(N'dbo.tblRols',N'U') IS NOT NULL
BEGIN
    DECLARE @items TABLE(FormName nvarchar(100),ControlName nvarchar(100),Caption nvarchar(100),SourceName nvarchar(100),ActionNumber varchar(1));
    INSERT @items VALUES
        (N'frm_container',N'branchVouchersToolStripMenuItem',N'سندات الفروع',N'سندصرفعملاءToolStripMenuItem','6'),
        (N'frm_container',N'branchSpendingToolStripMenuItem',N'سند صرف بين الفروع',N'سندصرفعملاءToolStripMenuItem','6'),
        (N'frmBranchSpending',N'btnAdd',N'إضافة',N'btnAdd','4'),
        (N'frmBranchSpending',N'btnEdit',N'تعديل',N'btnEdit','3'),
        (N'frmBranchSpending',N'btnDelete',N'حذف',N'btnDelete','2'),
        (N'frmBranchSpending',N'buttonX1',N'طباعة السند',N'buttonX1','5'),
        (N'frmBranchSpending',N'btnSearch',N'بحث',N'btnSearch','6'),
        (N'frmBranchSpending',N'btnRefersh',N'تحديث',N'btnRefersh','6'),
        (N'frmBranchSpending',N'btnClose',N'خروج',N'btnClose','6'),
        (N'frmBranchSpending',N'cmbAccount',N'الحساب',N'cmbAccount','6'),
        (N'frmBranchSpending',N'cmbAccountBranch',N'فرع الحساب',N'cmbAccount','6'),
        (N'frmBranchSpending',N'cmbFund',N'الصندوق',N'cmbFund','6'),
        (N'frmBranchSpending',N'cmbCurrencies',N'العملة',N'cmbCurrencies','6'),
        (N'frmBranchSpending',N'txtAmount',N'المبلغ',N'txtAmount','6'),
        (N'frmBranchSpending',N'txtNote',N'ملاحظات',N'txtNote','6'),
        (N'frmBranchSpending',N'txtMnawlat',N'مناولة',N'txtMnawlat','6'),
        (N'frmBranchSpending',N'dtpDate',N'التاريخ',N'dtpDate','6'),
        (N'frmBranchSpending',N'cmbShowType',N'نوع العرض',N'cmbShowType','6'),
        (N'frmBranchSpending',N'dtpShow',N'تاريخ العرض',N'dtpShow','6'),
        (N'frmBranchSpending',N'chkUser',N'بيانات المستخدم',N'chkUser','6');
    INSERT dbo.tblPermissions(ObjectName,TheValues,objectArabic,valueArabic,thecode,images)
    SELECT i.FormName,i.ControlName,CASE WHEN i.FormName=N'frm_container' THEN N'الصفحة الرئيسية' ELSE N'سند صرف بين الفروع' END,i.Caption,
        CASE WHEN i.FormName=N'frm_container' THEN N'System.Windows.Forms.ToolStripMenuItem' ELSE N'System.Windows.Forms.Control' END,i.ActionNumber
    FROM @items i WHERE NOT EXISTS(SELECT 1 FROM dbo.tblPermissions p WHERE p.ObjectName=i.FormName AND p.TheValues=i.ControlName);
    INSERT dbo.tblRols(PermissionID,GroupID,RolStatu)
    SELECT p.ID,r.GroupID,MIN(CONVERT(int,r.RolStatu)) FROM @items i
    JOIN dbo.tblPermissions p ON p.ObjectName=i.FormName AND p.TheValues=i.ControlName
    JOIN dbo.tblPermissions source ON source.ObjectName=CASE WHEN i.FormName=N'frm_container' THEN N'frm_container' ELSE N'frmSpending' END AND source.TheValues=i.SourceName
    JOIN dbo.tblRols r ON r.PermissionID=source.ID
    WHERE NOT EXISTS(SELECT 1 FROM dbo.tblRols existing WHERE existing.PermissionID=p.ID AND existing.GroupID=r.GroupID)
    GROUP BY p.ID,r.GroupID;
    INSERT dbo.tblRols(PermissionID,GroupID,RolStatu)
    SELECT p.ID,r.GroupID,MIN(CONVERT(int,r.RolStatu)) FROM @items i
    JOIN dbo.tblPermissions p ON p.ObjectName=i.FormName AND p.TheValues=i.ControlName
    CROSS JOIN dbo.tblPermissions menu
    JOIN dbo.tblRols r ON r.PermissionID=menu.ID
    WHERE i.FormName=N'frmBranchSpending' AND menu.ObjectName=N'frm_container' AND menu.TheValues=N'branchSpendingToolStripMenuItem'
      AND NOT EXISTS(SELECT 1 FROM dbo.tblRols existing WHERE existing.PermissionID=p.ID AND existing.GroupID=r.GroupID)
    GROUP BY p.ID,r.GroupID;
END;
