-- This explicitly authorized retirement can delete existing legacy records.
-- Run before Maintenance/001 for installations that still have the old gold/POS dependants.
DECLARE @retired TABLE (kind char(1) NOT NULL, name sysname NOT NULL, PRIMARY KEY (kind, name));
INSERT @retired (kind, name) VALUES
    ('U', N'tbl_bills'),
    ('U', N'tbl_Brockens'),
    ('U', N'tbl_BuysGolds'),
    ('U', N'tbl_Export_brocken'),
    ('U', N'tbl_ExportIntoBrock'),
    ('U', N'tbl_fatherProducts'),
    ('U', N'tbl_firstAmountGold'),
    ('U', N'tbl_firstTest'),
    ('U', N'tbl_GoldsStorage'),
    ('U', N'tbl_GoldsStorageIN'),
    ('U', N'tbl_importGolds'),
    ('U', N'tbl_ProductGroups'),
    ('U', N'tbl_products'),
    ('U', N'tbl_ProductsAll'),
    ('U', N'tbl_Salse'),
    ('U', N'tbl_SalseBrockens'),
    ('U', N'tbl_SalseMardodat'),
    ('U', N'tbl_Units'),
    ('U', N'tbl_UnitsProducts'),
    ('U', N'tblAccounts2'),
    ('U', N'tblAccountsRegions'),
    ('U', N'tblAccountsSettings'),
    ('U', N'tblBranches2'),
    ('U', N'tblBuyCurrenciesCash'),
    ('U', N'tblSellCurrenciesCash'),
    ('U', N'tblTransferEnterWay'),
    ('U', N'tblUserGroup2'),
    ('U', N'tblUsers2'),
    ('U', N'vewConforming'),
    ('U', N'tbl_AllStorages'),
    ('U', N'tbl_Prod'),
    ('U', N'tbl_productStorage'),
    ('U', N'tbl_Mardodat'),
    ('V', N'vewAlltransfers'),
    ('V', N'vewBills'),
    ('V', N'vewBrockens'),
    ('V', N'vewBuysGolds'),
    ('V', N'vewBuysGoldsAjel'),
    ('V', N'vewExportBrocken'),
    ('V', N'vewExportIntoBrocken'),
    ('V', N'vewFirstAmountGolds'),
    ('V', N'vewImportAjel'),
    ('V', N'vewImportFromBrock'),
    ('V', N'vewImportGolds'),
    ('V', N'vewIncomingTransfers'),
    ('V', N'vewProducts'),
    ('V', N'vewSalse'),
    ('V', N'vewSalseAjel'),
    ('V', N'vewSalseBrocken'),
    ('V', N'vewStorageinventory'),
    ('V', N'vew_StorageRpt'),
    ('V', N'vew_getProductsGroup'),
    ('V', N'vew_justMardodat'),
    ('V', N'vewbrockens_FromMored'),
    ('V', N'viewMardodat'),
    ('V', N'view_BillsDetails'),
    ('V', N'view_allProducts'),
    ('V', N'view_getAllSalse'),
    ('V', N'view_getAllStoragesDetails'),
    ('V', N'view_salseBills'),
    ('V', N'view_storageQuintity'),
    ('V', N'vewBuyCurrenciesCash'),
    ('V', N'vewSellCurrenciesCash'),
    ('P', N'sp_AddSellbuycurrency'),
    ('P', N'sp_Add_SellDeff'),
    ('P', N'sp_getProducts'),
    ('P', N'sp_get_TotalProducts'),
    ('P', N'sp_get_TotalBuyProduct_Products'),
    ('P', N'ProductsGroup_procedure');

DECLARE @pending TABLE
(
    object_id int NOT NULL PRIMARY KEY,
    kind char(1) NOT NULL,
    name sysname NOT NULL
);
DECLARE @owns_transaction bit=0;
IF @@TRANCOUNT=0
BEGIN
    BEGIN TRANSACTION;
    SET @owns_transaction=1;
END;

BEGIN TRY
    IF @owns_transaction=1
    BEGIN
        DECLARE @lock_result int;
        EXEC @lock_result=sys.sp_getapplock @Resource=N'petrox-api:schema-migrations',
             @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=60000;
        IF @lock_result<0
            RAISERROR(N'تعذّر الحصول على قفل تحديث قاعدة البيانات.',16,1);
    END;

    IF ISNULL(HAS_PERMS_BY_NAME(DB_NAME(),'DATABASE','VIEW DEFINITION'),0)<>1
        RAISERROR(N'يلزم إذن VIEW DEFINITION للتحقق من اعتماديات الكائنات المراد حذفها.',16,1);

    INSERT @pending (object_id, kind, name)
    SELECT o.object_id, r.kind, o.name
    FROM @retired r
    JOIN sys.objects o ON o.name COLLATE DATABASE_DEFAULT=r.name AND o.type COLLATE DATABASE_DEFAULT=r.kind
    WHERE o.schema_id=SCHEMA_ID(N'dbo') AND o.is_ms_shipped=0;

    DECLARE @object_id int, @name sysname, @child sysname, @kind char(1);
    DECLARE @statement nvarchar(max), @dependency nvarchar(517);

    -- The ledger's exchange action still calls this procedure. Keep its installed
    -- currency branches, parameters and SET options. The legacy gold tail follows sell.
    DECLARE @body nvarchar(max), @uses_ansi_nulls bit, @uses_quoted_identifier bit;
    SELECT @body=definition,@uses_ansi_nulls=uses_ansi_nulls,@uses_quoted_identifier=uses_quoted_identifier
    FROM sys.sql_modules WHERE object_id=OBJECT_ID(N'dbo.sp_AddSellbuycurrency2',N'P');

    DECLARE @marker int=CHARINDEX(N'''buygold''',@body COLLATE Latin1_General_CI_AS);
    IF @marker>0
    BEGIN
        DECLARE @back int=CHARINDEX(N'esle',REVERSE(LEFT(@body,@marker-1)) COLLATE Latin1_General_CI_AS);
        DECLARE @separator int=@marker-@back-3;
        IF @back=0 OR @separator<1
            RAISERROR(N'تعذّر تحديد بداية عمليات الذهب داخل إجراء مصارفة العملات.',16,1);
        DECLARE @seam nvarchar(max)=SUBSTRING(@body,@separator,@marker-@separator);
        SET @seam=LOWER(REPLACE(REPLACE(REPLACE(REPLACE(@seam,CHAR(13),N''),CHAR(10),N''),CHAR(9),N''),N' ',N''));
        IF @seam<>N'elseif@insert_type='
            RAISERROR(N'ترتيب مسارات مصارفة العملات في هذه القاعدة غير معروف.',16,1);

        SET @body=LEFT(@body,@separator-1)+CHAR(13)+CHAR(10)+N'END';
        DECLARE @head int=PATINDEX(N'%[^ '+CHAR(13)+CHAR(10)+CHAR(9)+N']%',@body);
        IF LOWER(SUBSTRING(@body,@head,6))=N'create'
            SET @body=STUFF(@body,@head,6,N'ALTER');
        ELSE IF LOWER(SUBSTRING(@body,@head,5))<>N'alter'
            RAISERROR(N'تعذّرت قراءة ترويسة إجراء مصارفة العملات.',16,1);

        DECLARE @apply nvarchar(max)=N'SET ANSI_NULLS '+CASE WHEN @uses_ansi_nulls=1 THEN N'ON' ELSE N'OFF' END
            +N'; SET QUOTED_IDENTIFIER '+CASE WHEN @uses_quoted_identifier=1 THEN N'ON' ELSE N'OFF' END
            +N'; EXEC sys.sp_executesql @definition;';
        EXEC sys.sp_executesql @apply,N'@definition nvarchar(max)',@definition=@body;
    END;

    IF OBJECT_ID(N'dbo.vewAccountsBranshes',N'V') IS NOT NULL
        EXEC sys.sp_executesql N'ALTER VIEW dbo.vewAccountsBranshes
AS
SELECT p.ID, p.fathernumber,
    CASE p.fathernumber
        WHEN ''12372'' THEN ''storage''
        WHEN ''1227'' THEN ''customer''
        WHEN ''1238'' THEN ''mordeen''
        WHEN ''4123'' THEN ''buyCurrDeff''
        WHEN ''4124'' THEN ''sellCurrDeff''
        WHEN ''4125'' THEN ''ajoor''
        WHEN ''4126'' THEN ''exchangex''
        ELSE '' ''
    END AS accountType,
    CASE p.fathernumber WHEN ''1211'' THEN ''found'' WHEN ''4127'' THEN ''Desc'' ELSE ''x'' END AS acc,
    g.AccountsGroupName AS accoutsGroup,
    a.AccountName,
    CASE u.UserGroupName WHEN ''مدراء النظام'' THEN ''المركز الرئيسي'' ELSE u.UserGroupName END AS usergroupName
FROM dbo.tbl_Accounts_permessions AS p
JOIN dbo.tblAccounts AS a ON a.ID=p.accountId
JOIN dbo.tblUserGroup AS u ON u.ID=p.groupId
JOIN dbo.tbl_users_accounts AS m ON m.usergroupID=p.groupId
JOIN dbo.tblAccountsGroups AS g ON g.ID=m.accountgroupID
WHERE p.fathernumber IS NULL OR p.fathernumber NOT IN (''12371'',''4121'',''4122'');';

    -- A foreign key on a retained table belongs to that table, even if disabled.
    SELECT TOP (1) @name=p.name, @dependency=QUOTENAME(OBJECT_SCHEMA_NAME(f.parent_object_id))+N'.'+QUOTENAME(OBJECT_NAME(f.parent_object_id))
    FROM sys.foreign_keys f
    JOIN @pending p ON p.object_id=f.referenced_object_id
    WHERE NOT EXISTS (SELECT 1 FROM @pending c WHERE c.object_id=f.parent_object_id)
    ORDER BY p.name,f.name;
    IF @dependency IS NOT NULL
        RAISERROR(N'تعذّر حذف dbo.%s لأن جدولًا باقيًا يعتمد عليه بمفتاح أجنبي: %s.',16,1,@name,@dependency);

    -- Include deferred name resolution and database triggers. Children of a retired
    -- object, such as its DML triggers and constraints, follow that object.
    SELECT TOP (1) @name=p.name,
        @dependency=COALESCE(QUOTENAME(OBJECT_SCHEMA_NAME(d.referencing_id))+N'.'+QUOTENAME(OBJECT_NAME(d.referencing_id)),
                             QUOTENAME(t.name),CONVERT(nvarchar(20),d.referencing_id))
    FROM sys.sql_expression_dependencies d
    JOIN @pending p ON d.referenced_id=p.object_id
        OR (d.referenced_id IS NULL AND d.referenced_entity_name COLLATE DATABASE_DEFAULT=p.name
            AND d.referenced_server_name IS NULL
            AND (d.referenced_database_name IS NULL OR d.referenced_database_name COLLATE DATABASE_DEFAULT=DB_NAME())
            AND (d.referenced_schema_name IS NULL OR d.referenced_schema_name=N'dbo'))
    LEFT JOIN sys.objects o ON o.object_id=d.referencing_id
    LEFT JOIN sys.triggers t ON t.object_id=d.referencing_id
    WHERE NOT EXISTS
        (SELECT 1 FROM @pending x WHERE x.object_id=d.referencing_id OR x.object_id=o.parent_object_id)
    ORDER BY p.name,d.referencing_id;
    IF @dependency IS NOT NULL
        RAISERROR(N'تعذّر حذف dbo.%s بسبب اعتماد كائن باقٍ عليه: %s.',16,1,@name,@dependency);

    SELECT TOP (1) @name=p.name, @dependency=QUOTENAME(SCHEMA_NAME(s.schema_id))+N'.'+QUOTENAME(s.name)
    FROM sys.synonyms s
    JOIN @pending p ON PARSENAME(s.base_object_name,1) COLLATE DATABASE_DEFAULT=p.name
    WHERE PARSENAME(s.base_object_name,4) IS NULL
      AND (PARSENAME(s.base_object_name,3) IS NULL OR PARSENAME(s.base_object_name,3) COLLATE DATABASE_DEFAULT=DB_NAME())
      AND (PARSENAME(s.base_object_name,2) IS NULL OR PARSENAME(s.base_object_name,2)=N'dbo')
    ORDER BY p.name,s.name;
    IF @dependency IS NOT NULL
        RAISERROR(N'تعذّر حذف dbo.%s لأن مرادفًا باقيًا يشير إليه: %s.',16,1,@name,@dependency);

    -- Object tokens in dynamic SQL need not appear in the dependency catalog.
    SELECT TOP (1) @name=p.name,
        @dependency=COALESCE(QUOTENAME(OBJECT_SCHEMA_NAME(m.object_id))+N'.'+QUOTENAME(OBJECT_NAME(m.object_id)),
                             QUOTENAME(t.name),CONVERT(nvarchar(20),m.object_id))
    FROM sys.sql_modules m
    LEFT JOIN sys.objects o ON o.object_id=m.object_id
    LEFT JOIN sys.triggers t ON t.object_id=m.object_id
    CROSS JOIN @pending p
    WHERE ISNULL(o.is_ms_shipped,ISNULL(t.is_ms_shipped,0))=0
      AND NOT EXISTS (SELECT 1 FROM @pending x WHERE x.object_id=m.object_id OR x.object_id=o.parent_object_id)
      AND (m.definition IS NULL OR PATINDEX(N'%[^0-9a-z_#$@]'+REPLACE(p.name,N'_',N'[_]')+N'[^0-9a-z_#$@]%',
            (N' '+m.definition+N' ') COLLATE Latin1_General_CI_AS)>0)
    ORDER BY p.name,m.object_id;
    IF @dependency IS NOT NULL
        RAISERROR(N'تعذّر التحقق من الاستغناء عن dbo.%s. راجع تعريف الكائن %s.',16,1,@name,@dependency);

    WHILE EXISTS (SELECT 1 FROM @pending)
    BEGIN
        SET @object_id=NULL;
        SELECT TOP (1) @object_id=p.object_id,@name=p.name,@kind=p.kind
        FROM @pending p
        WHERE NOT EXISTS
          (SELECT 1 FROM sys.foreign_keys f WHERE f.referenced_object_id=p.object_id AND f.parent_object_id<>p.object_id)
          AND NOT EXISTS
          (SELECT 1 FROM sys.sql_expression_dependencies d
           JOIN @pending x ON x.object_id=d.referencing_id
           WHERE d.referenced_id=p.object_id AND x.object_id<>p.object_id AND d.is_schema_bound_reference=1)
        ORDER BY CASE p.kind WHEN 'U' THEN 1 ELSE 0 END,p.name;

        IF @object_id IS NULL
        BEGIN
            -- Allow a cycle of foreign keys only among tables already approved for removal.
            SET @child=NULL;
            SELECT TOP (1) @name=f.name,@child=c.name
            FROM sys.foreign_keys f JOIN @pending c ON c.object_id=f.parent_object_id
            JOIN @pending p ON p.object_id=f.referenced_object_id
            WHERE c.object_id<>p.object_id
            ORDER BY f.name;
            IF @child IS NULL
                RAISERROR(N'تعذّر ترتيب حذف الكائنات بسبب اعتماد دائري في المخطط.',16,1);
            SET @statement=N'ALTER TABLE dbo.'+QUOTENAME(@child)+N' DROP CONSTRAINT '+QUOTENAME(@name)+N';';
            EXEC sys.sp_executesql @statement;
        END
        ELSE
        BEGIN
            SET @statement=N'DROP '+CASE @kind WHEN 'U' THEN N'TABLE' WHEN 'V' THEN N'VIEW' ELSE N'PROCEDURE' END
               +N' dbo.'+QUOTENAME(@name)+N';';
            EXEC sys.sp_executesql @statement;
            DELETE FROM @pending WHERE object_id=@object_id;
        END;
    END;

    -- Remove saved permissions for the retired cash voucher screens and report.
    IF COL_LENGTH(N'dbo.tblPermissions',N'ObjectName') IS NOT NULL AND COL_LENGTH(N'dbo.tblPermissions',N'ID') IS NOT NULL
    BEGIN
        IF COL_LENGTH(N'dbo.tblRols',N'PermissionID') IS NOT NULL
            EXEC(N'DELETE r FROM dbo.tblRols r JOIN dbo.tblPermissions p ON p.ID=r.PermissionID
                  WHERE p.ObjectName IN (N''frm_buy_currenciesCash'',N''frm_Sell_currenciesCash'',N''frm_SellsAndBuyCashReports'');');
        EXEC(N'DELETE FROM dbo.tblPermissions
              WHERE ObjectName IN (N''frm_buy_currenciesCash'',N''frm_Sell_currenciesCash'',N''frm_SellsAndBuyCashReports'');');
    END;

    IF COL_LENGTH(N'dbo.tbl_Accounts_permessions',N'fathernumber') IS NOT NULL
        EXEC(N'DELETE FROM dbo.tbl_Accounts_permessions WHERE fathernumber IN (N''12371'',N''4121'',N''4122'');');

    IF @owns_transaction=1 COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @owns_transaction=1 AND XACT_STATE()<>0 ROLLBACK TRANSACTION;
    DECLARE @failure nvarchar(2048)=ERROR_MESSAGE();
    RAISERROR(N'%s',16,1,@failure);
END CATCH;
