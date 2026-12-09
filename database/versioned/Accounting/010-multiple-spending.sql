SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.tblMultiSpendingHeaders',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblMultiSpendingHeaders(
        EntryID bigint NOT NULL CONSTRAINT PK_MultiSpendingHeaders PRIMARY KEY,
        FundID bigint NOT NULL,
        BranchID bigint NOT NULL CONSTRAINT DF_MultiSpendingHeaders_Branch DEFAULT (2),
        Version rowversion NOT NULL,
        CONSTRAINT FK_MultiSpendingHeaders_Entry FOREIGN KEY(EntryID) REFERENCES dbo.tblEntries(ID) ON DELETE CASCADE,
        CONSTRAINT FK_MultiSpendingHeaders_Fund FOREIGN KEY(FundID) REFERENCES dbo.tblAccounts(ID)
    );
END;

IF OBJECT_ID(N'dbo.tblMultiSpendingLines',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblMultiSpendingLines(
        ID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_MultiSpendingLines PRIMARY KEY,
        EntryID bigint NOT NULL,
        Amount decimal(28,10) NOT NULL,
        CurrencyID bigint NOT NULL,
        ExchangePrice decimal(28,10) NOT NULL,
        AccountAmount decimal(28,10) NOT NULL,
        AccountCurrencyID bigint NOT NULL,
        AccountExchangePrice decimal(28,10) NOT NULL,
        AccountID bigint NOT NULL,
        Notes nvarchar(1500) NOT NULL,
        DebitDetailID bigint NOT NULL,
        CreditDetailID bigint NOT NULL,
        EnterTime datetime2(3) NOT NULL CONSTRAINT DF_MultiSpendingLines_Time DEFAULT SYSDATETIME(),
        UserID bigint NOT NULL,
        BranchID bigint NOT NULL CONSTRAINT DF_MultiSpendingLines_Branch DEFAULT (2),
        Version rowversion NOT NULL,
        CONSTRAINT FK_MultiSpendingLines_Header FOREIGN KEY(EntryID) REFERENCES dbo.tblMultiSpendingHeaders(EntryID) ON DELETE CASCADE,
        CONSTRAINT FK_MultiSpendingLines_Currency FOREIGN KEY(CurrencyID) REFERENCES dbo.tblCurrencies(ID),
        CONSTRAINT FK_MultiSpendingLines_AccountCurrency FOREIGN KEY(AccountCurrencyID) REFERENCES dbo.tblCurrencies(ID),
        CONSTRAINT FK_MultiSpendingLines_Account FOREIGN KEY(AccountID) REFERENCES dbo.tblAccounts(ID),
        CONSTRAINT CK_MultiSpendingLines_Positive CHECK(Amount>0 AND AccountAmount>0 AND ExchangePrice>0 AND AccountExchangePrice>0)
    );
    CREATE INDEX IX_MultiSpendingLines_Entry ON dbo.tblMultiSpendingLines(EntryID,ID);
    CREATE UNIQUE INDEX UX_MultiSpendingLines_Debit ON dbo.tblMultiSpendingLines(DebitDetailID);
    CREATE UNIQUE INDEX UX_MultiSpendingLines_Credit ON dbo.tblMultiSpendingLines(CreditDetailID);
END;

IF OBJECT_ID(N'dbo.tblBranches',N'U') IS NOT NULL
BEGIN
    IF OBJECT_ID(N'dbo.FK_MultiSpendingHeaders_Branch',N'F') IS NULL
        EXEC(N'ALTER TABLE dbo.tblMultiSpendingHeaders WITH CHECK ADD CONSTRAINT FK_MultiSpendingHeaders_Branch FOREIGN KEY(BranchID) REFERENCES dbo.tblBranches(ID);');
    IF OBJECT_ID(N'dbo.FK_MultiSpendingLines_Branch',N'F') IS NULL
        EXEC(N'ALTER TABLE dbo.tblMultiSpendingLines WITH CHECK ADD CONSTRAINT FK_MultiSpendingLines_Branch FOREIGN KEY(BranchID) REFERENCES dbo.tblBranches(ID);');
END;

IF OBJECT_ID(N'dbo.tblPermissions',N'U') IS NOT NULL AND OBJECT_ID(N'dbo.tblRols',N'U') IS NOT NULL
BEGIN
    IF NOT EXISTS(SELECT 1 FROM dbo.tblPermissions WHERE ObjectName=N'frm_container' AND TheValues=N'multiSpendingToolStripMenuItem')
        INSERT dbo.tblPermissions VALUES(N'frm_container',N'multiSpendingToolStripMenuItem',N'الصفحة الرئيسية',N'سند صرف متعدد',N'System.Windows.Forms.ToolStripMenuItem',N'6');

    DECLARE @menu bigint=(SELECT TOP(1) ID FROM dbo.tblPermissions WHERE ObjectName=N'frm_container' AND TheValues=N'multiSpendingToolStripMenuItem' ORDER BY ID);
    INSERT dbo.tblRols(PermissionID,GroupID,RolStatu)
    SELECT @menu,r.GroupID,MIN(CONVERT(int,r.RolStatu))
    FROM dbo.tblRols r JOIN dbo.tblPermissions p ON p.ID=r.PermissionID
    WHERE p.ObjectName=N'frm_container' AND p.TheValues=N'سندصرفعملاءToolStripMenuItem'
      AND NOT EXISTS(SELECT 1 FROM dbo.tblRols currentRole WHERE currentRole.PermissionID=@menu AND currentRole.GroupID=r.GroupID)
    GROUP BY r.GroupID;

    DECLARE @controls TABLE(ControlName nvarchar(100),Caption nvarchar(100),SourceName nvarchar(100));
    INSERT @controls VALUES(N'btnNew',N'جديد',N'btnAdd'),(N'btnAdd',N'إضافة',N'btnAdd'),
        (N'btnEdit',N'تعديل',N'btnEdit'),(N'btnDelete',N'حذف',N'btnDelete'),(N'btnPost',N'ترحيل',N'btnEdit'),
        (N'btnUnpost',N'إلغاء الترحيل',N'btnEdit'),(N'btnPrint',N'طباعة السند',N'buttonX1'),(N'btnClose',N'خروج',N'btnClose'),
        (N'btnAddDetail',N'إضافة صف',N'btnAdd'),(N'btnEditDetail',N'تعديل صف',N'btnEdit'),(N'btnDeleteDetail',N'حذف صف',N'btnDelete'),
        (N'cmbFund',N'الصندوق',N'cmbFund'),(N'cmbBranch',N'الفرع',N'cmbBranch'),(N'txtNote',N'الملاحظات',N'txtNote'),
        (N'dtpDate',N'التاريخ',N'dtpDate'),(N'cmbShowType',N'نوع العرض',N'cmbShowType'),(N'dtpShow',N'تاريخ العرض',N'dtpShow'),
        (N'chkUser',N'بيانات المستخدم',N'chkUser'),(N'dgv',N'جدول السجلات',N'dgv');

    INSERT dbo.tblPermissions
    SELECT N'frmMultiSpending',ControlName,N'سند صرف متعدد',Caption,N'System.Windows.Forms.Control',N'6'
    FROM @controls target WHERE NOT EXISTS(SELECT 1 FROM dbo.tblPermissions p WHERE p.ObjectName=N'frmMultiSpending' AND p.TheValues=target.ControlName);

    INSERT dbo.tblRols(PermissionID,GroupID,RolStatu)
    SELECT p.ID,menuRole.GroupID,COALESCE((SELECT TOP(1) MIN(CONVERT(int,sourceRole.RolStatu)) FROM dbo.tblRols sourceRole
        JOIN dbo.tblPermissions sourcePermission ON sourcePermission.ID=sourceRole.PermissionID
        WHERE sourcePermission.ObjectName IN(N'frmSpending',N'frm_SpeandingFound') AND sourcePermission.TheValues=target.SourceName
          AND sourceRole.GroupID=menuRole.GroupID GROUP BY sourcePermission.ID ORDER BY sourcePermission.ID DESC),menuRole.RolStatu)
    FROM @controls target JOIN dbo.tblPermissions p ON p.ObjectName=N'frmMultiSpending' AND p.TheValues=target.ControlName
    CROSS JOIN (SELECT GroupID,MIN(CONVERT(int,RolStatu)) AS RolStatu FROM dbo.tblRols WHERE PermissionID=@menu GROUP BY GroupID) menuRole
    WHERE NOT EXISTS(SELECT 1 FROM dbo.tblRols currentRole WHERE currentRole.PermissionID=p.ID AND currentRole.GroupID=menuRole.GroupID);
END;
