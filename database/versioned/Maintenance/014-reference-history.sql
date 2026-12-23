-- Directory edits and deletions are captured by the database in the same transaction.
-- Generate static triggers once, using only approved fields present in this version of each table.
-- No business documents, automatic inventory movements or credentials are included here.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
DECLARE @targets TABLE (SourceName sysname PRIMARY KEY, DocType nvarchar(50));
INSERT @targets VALUES
(N'tblAccounts',N'دليل الحسابات'),
(N'tblAccountsGroups',N'مجموعات الحسابات'),
(N'tblDocumentsFunds',N'دليل الصناديق'),
(N'tblCurrencies',N'دليل العملات'),
(N'tblConforming',N'مطابقة الأرصدة'),
(N'tblPersonalInformation',N'معلومات شخصية'),
(N'tblMaterials',N'دليل المواد'),
(N'tblPumps',N'دليل المضخات'),
(N'tblStation_Tanks',N'تهيئة الخزانات'),
(N'tblWorkers',N'دليل العمال'),
(N'tblWorkersMaterials',N'ربط العمال بالمضخات'),
(N'tblWorkTimes',N'الورديات'),
(N'tblEmployees',N'الموظفون'),
(N'tblUsers',N'دليل المستخدمين'),
(N'tblUserGroup',N'مجموعات الفروع'),
(N'tbl_PermissionsGroup',N'مجموعات المستخدمين'),
(N'tbl_PermissionsGroup_users',N'ربط المستخدمين بمجموعات الصلاحيات'),
(N'tblProtectedAccountsExceptions',N'استثناءات الحسابات المحمية'),
(N'tbl_users_accounts',N'ربط مجموعات الحسابات بالمستخدمين'),
(N'tbl_Accounts_permessions',N'حسابات الفروع'),
(N'tblUsersBranches',N'ربط المستخدمين بالفروع'),
(N'tblBranches',N'إدارة الفروع'),
(N'tblLockProsesses',N'قفل العمليات');

-- v = value, m = masked, d = date, a = automatic unless the editor also writes setup fields.
DECLARE @fields TABLE (Ordinal int IDENTITY,SourceName sysname,FieldName sysname,Caption nvarchar(80),Mode char(1));
INSERT @fields (SourceName,FieldName,Caption,Mode) VALUES
(N'tblAccounts',N'AccountNumber',N'رقم الحساب','v'),
(N'tblAccounts',N'AccountName',N'اسم الحساب','v'),
(N'tblAccounts',N'FatherNumber',N'رقم الحساب الأب','v'),
(N'tblAccounts',N'AccountType',N'نوع الحساب','v'),
(N'tblAccounts',N'AccountReference',N'الحساب الختامي','v'),
(N'tblAccounts',N'TradingName',N'الاسم التجاري','v'),
(N'tblAccounts',N'Phone',N'الهاتف','m'),
(N'tblAccounts',N'Note',N'ملاحظات','v'),
(N'tblAccountsGroups',N'AccountsGroupName',N'اسم المجموعة','v'),
(N'tblAccountsGroups',N'TheType',N'النوع','v'),
(N'tblAccountsGroups',N'AccountsList',N'الحسابات','v'),
(N'tblAccountsGroups',N'Notes',N'ملاحظات','v'),
(N'tblDocumentsFunds',N'DocumentType',N'نوع المستند','v'),
(N'tblDocumentsFunds',N'AccountID',N'رقم حساب الصندوق','v'),
(N'tblDocumentsFunds',N'TheUserID',N'رقم المستخدم','v'),
(N'tblDocumentsFunds',N'Notes',N'ملاحظات','v'),
(N'tblCurrencies',N'CurrencyName',N'العملة','v'),
(N'tblCurrencies',N'ExchangePrice',N'سعر الصرف','v'),
(N'tblCurrencies',N'BuyPrice',N'سعر الشراء','v'),
(N'tblCurrencies',N'SellPrice',N'سعر البيع','v'),
(N'tblCurrencies',N'MinPrice',N'أدنى سعر','v'),
(N'tblCurrencies',N'MaxPrice',N'أعلى سعر','v'),
(N'tblCurrencies',N'ArabicCode',N'الرمز العربي','v'),
(N'tblCurrencies',N'EnglishCode',N'الرمز الإنجليزي','v'),
(N'tblConforming',N'AccountID',N'رقم حساب المطابقة','v'),
(N'tblConforming',N'CurrencyID',N'رقم العملة','v'),
(N'tblConforming',N'Balance',N'الرصيد','v'),
(N'tblConforming',N'State',N'الحالة','v'),
(N'tblConforming',N'TheDate',N'تاريخ المطابقة','d'),
(N'tblConforming',N'Notes',N'ملاحظات','v'),
(N'tblConforming',N'EntryID',N'رقم القيد','v'),
(N'tblPersonalInformation',N'TheType',N'النوع','v'),
(N'tblPersonalInformation',N'TheName',N'الاسم','v'),
(N'tblPersonalInformation',N'Nationality',N'الجنسية','v'),
(N'tblPersonalInformation',N'Resident',N'نوع الإقامة','v'),
(N'tblPersonalInformation',N'Country',N'البلد','v'),
(N'tblPersonalInformation',N'CardType',N'نوع البطاقة','v'),
(N'tblPersonalInformation',N'CardSource',N'جهة الإصدار','v'),
(N'tblPersonalInformation',N'CardDate',N'تاريخ الإصدار','d'),
(N'tblPersonalInformation',N'Mobile',N'الجوال','m'),
(N'tblPersonalInformation',N'Phone',N'الهاتف','m'),
(N'tblPersonalInformation',N'Fax',N'الفاكس','m'),
(N'tblPersonalInformation',N'Address',N'العنوان','m'),
(N'tblPersonalInformation',N'Email',N'البريد الإلكتروني','m'),
(N'tblPersonalInformation',N'CardNumber',N'رقم البطاقة','m'),
(N'tblPersonalInformation',N'Identifier',N'المعرّف','m'),
(N'tblPersonalInformation',N'Notes',N'ملاحظات','m'),
(N'tblMaterials',N'MaterialName',N'اسم المادة','v'),
(N'tblMaterials',N'MaterialPrice',N'سعر المادة','a'),
(N'tblMaterials',N'StorageID',N'حساب المخزون','v'),
(N'tblMaterials',N'Note',N'ملاحظات','v'),
(N'tblPumps',N'PumpName',N'اسم المضخة','v'),
(N'tblPumps',N'MaterialID',N'رقم المادة','v'),
(N'tblPumps',N'CurrentRead',N'قراءة العداد','a'),
(N'tblPumps',N'PortsCount',N'عدد المنافذ','v'),
(N'tblPumps',N'Note',N'ملاحظات','v'),
(N'tblStation_Tanks',N'TankName',N'اسم الخزان','v'),
(N'tblStation_Tanks',N'MaterialID',N'رقم المادة','v'),
(N'tblStation_Tanks',N'CapacityLiters',N'سعة الخزان','v'),
(N'tblStation_Tanks',N'AvailableLiters',N'الكمية المتوفرة','a'),
(N'tblWorkers',N'WorkerName',N'اسم العامل','v'),
(N'tblWorkers',N'AccountID',N'رقم الحساب','v'),
(N'tblWorkers',N'WorkTime',N'رقم الوردية','v'),
(N'tblWorkers',N'Phone',N'الهاتف','m'),
(N'tblWorkers',N'Note',N'ملاحظات','v'),
(N'tblWorkersMaterials',N'WorkerID',N'رقم العامل','v'),
(N'tblWorkersMaterials',N'PumpID',N'رقم المضخة','v'),
(N'tblWorkersMaterials',N'Note',N'ملاحظات','v'),
(N'tblWorkTimes',N'WorkTime',N'الوردية','v'),
(N'tblWorkTimes',N'Note',N'ملاحظات','v'),
(N'tblEmployees',N'AccountID',N'رقم حساب الموظف','v'),
(N'tblEmployees',N'Jop',N'الوظيفة','v'),
(N'tblEmployees',N'Salary',N'الراتب','m'),
(N'tblEmployees',N'Notes',N'ملاحظات','v'),
(N'tblUsers',N'UserName',N'اسم المستخدم','v'),
(N'tblUsers',N'UserState',N'حالة المستخدم','v'),
(N'tblUsers',N'UserGroupID',N'رقم المجموعة','v'),
(N'tblUsers',N'DefaultBranchID',N'الفرع الافتراضي','v'),
(N'tblUsers',N'DefaultBranchAccountID',N'حساب الفرع الافتراضي','v'),
(N'tblUsers',N'BranchID',N'الفرع','v'),
(N'tblUsers',N'Notes',N'ملاحظات','v'),
(N'tblUserGroup',N'UserGroupName',N'اسم المجموعة','v'),
(N'tblUserGroup',N'Notes',N'ملاحظات','v'),
(N'tbl_PermissionsGroup',N'GroupName',N'اسم المجموعة','v'),
(N'tbl_PermissionsGroup',N'Notes',N'ملاحظات','v'),
(N'tbl_PermissionsGroup_users',N'UserID',N'رقم المستخدم','v'),
(N'tbl_PermissionsGroup_users',N'GroupID',N'رقم المجموعة','v'),
(N'tblProtectedAccountsExceptions',N'AuthUserID',N'المستخدم المخول','v'),
(N'tblProtectedAccountsExceptions',N'PerName',N'الصلاحية','v'),
(N'tblProtectedAccountsExceptions',N'AccountsGroupID',N'مجموعة الحسابات','v'),
(N'tblProtectedAccountsExceptions',N'Notes',N'ملاحظات','v'),
(N'tbl_users_accounts',N'UserGroupID',N'مجموعة المستخدمين','v'),
(N'tbl_users_accounts',N'AccountGroupID',N'مجموعة الحسابات','v'),
(N'tbl_Accounts_permessions',N'GroupID',N'رقم المجموعة','v'),
(N'tbl_Accounts_permessions',N'AccountID',N'رقم الحساب','v'),
(N'tbl_Accounts_permessions',N'FatherNumber',N'رقم الحساب الأب','v'),
(N'tblUsersBranches',N'UserID',N'رقم المستخدم','v'),
(N'tblUsersBranches',N'BranchID',N'رقم الفرع','v'),
(N'tblUsersBranches',N'Notes',N'ملاحظات','v'),
(N'tblBranches',N'BranchNameArabic',N'اسم الفرع بالعربية','v'),
(N'tblBranches',N'BranchNameEnglish',N'اسم الفرع بالإنجليزية','v'),
(N'tblBranches',N'Activity',N'النشاط','v'),
(N'tblBranches',N'AccountID',N'رقم الحساب','v'),
(N'tblBranches',N'Phone',N'الهاتف','m'),
(N'tblBranches',N'Address',N'العنوان','m'),
(N'tblLockProsesses',N'LockDate',N'تاريخ القفل','d'),
(N'tblLockProsesses',N'Notes',N'ملاحظات','v');

DECLARE @source sysname,@doc nvarchar(50),@object int,@trigger sysname,@sql nvarchar(max),
        @name nvarchar(258),@caption nvarchar(80),@mode char(1),@type tinyint,
        @values nvarchar(max),@labels nvarchar(max),@compare nvarchar(max),@manual nvarchar(max),@field nvarchar(max);
DECLARE directories CURSOR LOCAL FAST_FORWARD FOR
    SELECT t.SourceName,t.DocType,c.object_id
    FROM @targets t JOIN sys.columns c ON c.object_id=OBJECT_ID(N'dbo.'+QUOTENAME(t.SourceName),N'U')
        AND c.name=N'ID' AND c.system_type_id IN (48,52,56,127,106,108)
    ORDER BY t.SourceName;
OPEN directories;
FETCH NEXT FROM directories INTO @source,@doc,@object;
WHILE @@FETCH_STATUS=0
BEGIN
    SET @trigger=N'TR_'+@source+N'_ReferenceHistory';
    SET @labels=N'الرقم';
    -- OperationHistory.Split accepts the same marker, percent escaping and separator for all screens.
    SET @values=N'CONVERT(nvarchar(max),N''~px2~'')+CONVERT(nvarchar(30),{r}.ID)';
    SET @compare=N'{r}.ID';
    SET @manual=N'';
    DECLARE fields CURSOR LOCAL FAST_FORWARD FOR
        SELECT QUOTENAME(c.name),f.Caption,f.Mode,c.system_type_id
        FROM @fields f JOIN sys.columns c ON c.object_id=@object AND c.name=f.FieldName
        WHERE f.SourceName=@source AND c.is_computed=0 AND c.system_type_id NOT IN (34,35,99,189)
        ORDER BY f.Ordinal;
    OPEN fields;
    FETCH NEXT FROM fields INTO @name,@caption,@mode,@type;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SET @labels=@labels+N'$'+@caption;
        SET @compare=@compare+N',CONVERT(varbinary(max),{r}.'+@name+N')';
        IF @mode<>'a'
            SET @manual=@manual+CASE WHEN @manual=N'' THEN N'' ELSE N' OR ' END+N'UPDATE('+@name+N')';
        SET @field=N'CONVERT(nvarchar(max),{r}.'+@name+N')';
        IF @mode='m'
            SET @field=N'CASE WHEN {r}.'+@name+N' IS NULL THEN N''''
                WHEN N''{r}''=N''i'' AND EXISTS(SELECT CONVERT(varbinary(max),d.'+@name+N') EXCEPT SELECT CONVERT(varbinary(max),i.'+@name+N')) THEN N''تغيّرت القيمة المحجوبة''
                ELSE N''محجوب'' END';
        ELSE IF @mode='d'
        BEGIN
            IF @type IN (40,42,43,58,61)
                SET @field=N'CONVERT(nvarchar(10),{r}.'+@name+N',103)';
            ELSE
                SET @field=N'CASE WHEN LEN('+@field+N')=8 AND '+@field+N' NOT LIKE ''%[^0-9]%'' AND ISDATE('+@field+N')=1
                    THEN RIGHT('+@field+N',2)+N''/''+SUBSTRING('+@field+N',5,2)+N''/''+LEFT('+@field+N',4) ELSE '+@field+N' END';
        END;
        ELSE IF @type IN (59,62)
            SET @field=N'LTRIM(STR({r}.'+@name+N',38,8))';
        SET @values=@values+N'+N''$''+REPLACE(REPLACE(ISNULL(CONVERT(nvarchar(max),'+@field+N'),N''''),N''%'',N''%25''),N''$'',N''%24'')';
        FETCH NEXT FROM fields INTO @name,@caption,@mode,@type;
    END;
    CLOSE fields;
    DEALLOCATE fields;

    IF @manual<>N''
    BEGIN
        SET @sql=CASE WHEN OBJECT_ID(N'dbo.'+QUOTENAME(@trigger),N'TR') IS NULL THEN N'CREATE' ELSE N'ALTER' END
            +N' TRIGGER dbo.'+QUOTENAME(@trigger)+N' ON dbo.'+QUOTENAME(@source)+N' AFTER UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @session varbinary(128)=CONTEXT_INFO(),@branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR DATALENGTH(@session)<24 OR SUBSTRING(@session,13,4)<>0x00000000 RETURN;
    DECLARE @user bigint=CONVERT(bigint,SUBSTRING(@session,17,8));
    IF @user<=0 OR NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    IF EXISTS(SELECT 1 FROM inserted) AND NOT ('+@manual+N') RETURN;
    DECLARE @now datetime=GETDATE();
    INSERT dbo.tblHistory (DocID,OpType,DocType,columnsname,Description,DescriptionNew,TheDate,UserID,EnterTime,BranchID)
    SELECT d.ID,CASE WHEN i.ID IS NULL THEN N''حذف'' ELSE N''تعديل'' END,N'''+@doc+N''',N'''+@labels+N''',
        '+REPLACE(@values,N'{r}',N'd')+N',
        CASE WHEN i.ID IS NULL THEN N'''' ELSE '+REPLACE(@values,N'{r}',N'i')+N' END,
        @now,@user,CONVERT(varchar(19),@now,126),@branch
    FROM deleted d LEFT JOIN inserted i ON i.ID=d.ID
    WHERE i.ID IS NULL OR EXISTS (SELECT '+REPLACE(@compare,N'{r}',N'd')+N' EXCEPT SELECT '+REPLACE(@compare,N'{r}',N'i')+N');
END;';
        EXEC sys.sp_executesql @sql;
    END;
    FETCH NEXT FROM directories INTO @source,@doc,@object;
END;
CLOSE directories;
DEALLOCATE directories;
GO
