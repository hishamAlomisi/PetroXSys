SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.tblBranches', N'U') IS NULL
    CREATE TABLE dbo.tblBranches (ID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblBranches PRIMARY KEY);

IF COL_LENGTH(N'dbo.tblBranches', N'BranchNameArabic') IS NULL
    ALTER TABLE dbo.tblBranches ADD BranchNameArabic nvarchar(1500) NULL;
IF COL_LENGTH(N'dbo.tblBranches', N'BranchNameEnglish') IS NULL
    ALTER TABLE dbo.tblBranches ADD BranchNameEnglish nvarchar(150) NULL;
IF COL_LENGTH(N'dbo.tblBranches', N'Phone') IS NULL
    ALTER TABLE dbo.tblBranches ADD Phone nvarchar(50) NULL;
IF COL_LENGTH(N'dbo.tblBranches', N'Address') IS NULL
    ALTER TABLE dbo.tblBranches ADD Address nvarchar(500) NULL;
IF COL_LENGTH(N'dbo.tblBranches', N'Activity') IS NULL
    ALTER TABLE dbo.tblBranches ADD Activity nvarchar(500) NULL;
IF COL_LENGTH(N'dbo.tblBranches', N'AccountID') IS NULL
    ALTER TABLE dbo.tblBranches ADD AccountID bigint NULL;
IF COL_LENGTH(N'dbo.tblBranches', N'BranchVersion') IS NULL
    ALTER TABLE dbo.tblBranches ADD BranchVersion rowversion NOT NULL;
GO

IF OBJECT_ID(N'dbo.FK_tblBranches_Account', N'F') IS NULL
    ALTER TABLE dbo.tblBranches WITH CHECK ADD CONSTRAINT FK_tblBranches_Account
        FOREIGN KEY (AccountID) REFERENCES dbo.tblAccounts(ID);

-- Keep legacy names and foreign keys intact. ID 1 is reserved in the new directory.
IF COL_LENGTH(N'dbo.tblBranches', N'BranchName') IS NOT NULL
    EXEC sys.sp_executesql N'UPDATE dbo.tblBranches
        SET BranchNameArabic=NULLIF(LTRIM(RTRIM(CONVERT(nvarchar(1500), BranchName))), N'''')
        WHERE ID<>1 AND BranchNameArabic IS NULL AND BranchName IS NOT NULL;';

IF NOT EXISTS (SELECT 1 FROM dbo.tblBranches WITH (UPDLOCK, HOLDLOCK) WHERE ID=1)
BEGIN
    SET IDENTITY_INSERT dbo.tblBranches ON;
    INSERT dbo.tblBranches (ID, BranchNameArabic, BranchNameEnglish) VALUES (1, N'الادارة', N'Management');
    SET IDENTITY_INSERT dbo.tblBranches OFF;
END
ELSE
    UPDATE dbo.tblBranches SET BranchNameArabic=N'الادارة', BranchNameEnglish=COALESCE(BranchNameEnglish, N'Management')
    WHERE ID=1 AND BranchNameArabic IS NULL;

DECLARE @parentNumber varchar(150)='1221', @parentID bigint, @parents int;
SELECT @parentID=MIN(ID), @parents=COUNT(*) FROM dbo.tblAccounts WITH (UPDLOCK, HOLDLOCK) WHERE AccountNumber=@parentNumber;
IF @parents<>1
BEGIN
    RAISERROR(N'يلزم وجود حساب أب واحد برقم 1221 لإنشاء حساب المركز الرئيسي.', 16, 1);
    RETURN;
END;

DECLARE @accountsObject int=OBJECT_ID(N'dbo.tblAccounts', N'U');
DECLARE @referencePosition int=COLUMNPROPERTY(@accountsObject, N'AccountReference', 'ColumnId');
DECLARE @groupColumn sysname, @systemColumn sysname, @parentColumn sysname;
SELECT @groupColumn=COALESCE(MAX(CASE WHEN LOWER(name)=N'groupnumber' THEN name END),
           MAX(CASE WHEN LOWER(name) IN (N'groupid',N'groupno',N'groupnum',N'accountgroupid',N'accountgroupnumber') THEN name END)),
       @systemColumn=MAX(CASE WHEN LOWER(name) IN (N'system',N'issystem') THEN name END),
       @parentColumn=MAX(CASE WHEN LOWER(name) IN (N'fatherid',N'parentid',N'parentaccountid') THEN name END)
FROM sys.columns WHERE object_id=@accountsObject;

-- The original desktop schema stores group, system and parent ID between reference and audit fields.
IF COLUMNPROPERTY(@accountsObject, N'AccountType', 'ColumnId')=@referencePosition-1
   AND COLUMNPROPERTY(@accountsObject, N'EnterTime', 'ColumnId')=@referencePosition+4
   AND COLUMNPROPERTY(@accountsObject, N'UserID', 'ColumnId')=@referencePosition+5
BEGIN
    SET @groupColumn=COALESCE(@groupColumn, COL_NAME(@accountsObject, @referencePosition+1));
    SET @systemColumn=COALESCE(@systemColumn, COL_NAME(@accountsObject, @referencePosition+2));
    SET @parentColumn=COALESCE(@parentColumn, COL_NAME(@accountsObject, @referencePosition+3));
END;

-- The alternate desktop account schema already stores isSystem and has no explicit group or parent ID.
IF @groupColumn IS NULL AND COL_LENGTH(N'dbo.tblAccounts', N'TradingName') IS NOT NULL
BEGIN
    ALTER TABLE dbo.tblAccounts ADD GroupNumber bigint NULL;
    SET @groupColumn=N'GroupNumber';
END;
IF @parentColumn IS NULL AND COL_LENGTH(N'dbo.tblAccounts', N'TradingName') IS NOT NULL
BEGIN
    ALTER TABLE dbo.tblAccounts ADD FatherID bigint NULL;
    SET @parentColumn=N'FatherID';
END;
IF @groupColumn IS NULL OR @systemColumn IS NULL OR @parentColumn IS NULL
BEGIN
    RAISERROR(N'تعذر تحديد أعمدة المجموعة والنظام والحساب الأب في دليل الحسابات.', 16, 1);
    RETURN;
END;

DECLARE @name nvarchar(150)=N'المركز الرئيسي', @accountID bigint, @matches int;
SELECT @accountID=MIN(ID), @matches=COUNT(*) FROM dbo.tblAccounts WITH (UPDLOCK, HOLDLOCK)
WHERE FatherNumber=@parentNumber AND AccountName=@name;
IF @matches>1 OR EXISTS (SELECT 1 FROM dbo.tblAccounts WHERE ID=@accountID AND (AccountType IS NULL OR AccountType<>N'فرعي'))
BEGIN
    RAISERROR(N'يوجد حساب باسم المركز الرئيسي تحت 1221 يتعذر استخدامه كحساب فرعي وحيد.', 16, 1);
    RETURN;
END;

DECLARE @seedSql nvarchar(max);
IF @accountID IS NULL
BEGIN
    DECLARE @firstNumber decimal(38,0)=CONVERT(decimal(38,0), @parentNumber+'01'), @nextNumber decimal(38,0);
    SELECT @nextNumber=MAX(CONVERT(decimal(38,0), CASE
        WHEN value.NumberText NOT LIKE '%[^0-9]%' AND LEN(value.NumberText) BETWEEN 1 AND 37 THEN value.NumberText END))
    FROM dbo.tblAccounts WITH (UPDLOCK, HOLDLOCK)
    CROSS APPLY (SELECT LTRIM(RTRIM(CONVERT(varchar(150),AccountNumber))) AS NumberText) value
    WHERE FatherNumber=@parentNumber;
    SET @nextNumber=CASE WHEN @nextNumber>=@firstNumber THEN @nextNumber+1 ELSE @firstNumber END;
    WHILE EXISTS (SELECT 1 FROM dbo.tblAccounts WITH (UPDLOCK, HOLDLOCK) WHERE AccountNumber=CONVERT(varchar(40),@nextNumber))
        SET @nextNumber=@nextNumber+1;

    DECLARE @auditUser bigint=(SELECT UserID FROM dbo.tblAccounts WHERE ID=@parentID);
    IF @auditUser IS NULL AND OBJECT_ID(N'dbo.tblUsers', N'U') IS NOT NULL
        SELECT TOP (1) @auditUser=ID FROM dbo.tblUsers ORDER BY CASE WHEN UserName=N'مدير النظام' THEN 0 ELSE 1 END, ID;
    DECLARE @number varchar(40)=CONVERT(varchar(40),@nextNumber);
    SET @seedSql=N'INSERT dbo.tblAccounts (FatherNumber, AccountName, AccountNumber, AccountType, AccountReference, '
        +QUOTENAME(@groupColumn)+N', '+QUOTENAME(@systemColumn)+N', '+QUOTENAME(@parentColumn)+N', EnterTime, UserID)
        VALUES (@parentNumber, @name, @number, N''فرعي'', N''الميزانية العمومية'', 1, 1, @parentID, CONVERT(varchar(19), GETDATE(), 126), @auditUser);
        SET @accountID=CONVERT(bigint,SCOPE_IDENTITY());';
    EXEC sys.sp_executesql @seedSql, N'@parentNumber varchar(150), @name nvarchar(150), @number varchar(40), @parentID bigint, @auditUser bigint, @accountID bigint OUTPUT',
        @parentNumber, @name, @number, @parentID, @auditUser, @accountID OUTPUT;
END
ELSE
BEGIN
    SET @seedSql=N'UPDATE dbo.tblAccounts SET AccountReference=N''الميزانية العمومية'', '
        +QUOTENAME(@groupColumn)+N'=1, '+QUOTENAME(@systemColumn)+N'=1, '+QUOTENAME(@parentColumn)+N'=@parentID WHERE ID=@accountID;';
    EXEC sys.sp_executesql @seedSql, N'@parentID bigint, @accountID bigint', @parentID, @accountID;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.tblBranches WITH (UPDLOCK, HOLDLOCK) WHERE BranchNameArabic=@name AND AccountID=@accountID)
BEGIN
    DECLARE @branchID bigint=(SELECT MIN(ID) FROM dbo.tblBranches WHERE BranchNameArabic=@name AND AccountID IS NULL);
    IF @branchID IS NULL
        INSERT dbo.tblBranches (BranchNameArabic, AccountID) VALUES (@name, @accountID);
    ELSE
        UPDATE dbo.tblBranches SET AccountID=@accountID WHERE ID=@branchID;
END;
