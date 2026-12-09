-- An explicit list audited against the desktop and API. Several similarly named legacy
-- objects are still needed by the currency procedures, API, or contain existing records.
DECLARE @retired TABLE (kind char(1) NOT NULL, name sysname NOT NULL, PRIMARY KEY (kind, name));
INSERT @retired (kind, name) VALUES
    ('U', N'tbl_allCards'),
    ('U', N'tbl_AllGust'),
    ('U', N'tbl_AllStorages'),
    ('U', N'tbl_AmountBocking'),
    ('U', N'tbl_Assets'),
    ('U', N'tbl_AssetsBues'),
    ('U', N'tbl_AssetsFristAmount'),
    ('U', N'tbl_AssetsSpinding'),
    ('U', N'tbl_AssetsStorage'),
    ('U', N'tbl_Bocking'),
    ('U', N'tbl_Descounts'),
    ('U', N'tbl_Floors'),
    ('U', N'tbl_Gust'),
    ('U', N'tbl_Mardodat'),
    ('U', N'tbl_Prod'),
    ('U', N'tbl_ProductGro_1010'),
    ('U', N'tbl_Rooms'),
    ('U', N'tbl_productStorage'),
    ('U', N'tbl_RoomsType'),
    ('U', N'tbl_SalseBills'),
    ('U', N'tbl_services'),
    ('U', N'tbl_servicesEntries'),
    ('U', N'tblIncomingDespatches'),
    ('U', N'tblIncomingTotal'),
    ('U', N'tblOutgoingDespatches'),
    ('U', N'tblOutgoingTotal'),
    ('U', N'tblProtectedTransfers'),
    ('U', N'tblStorageInventory'),
    ('U', N'tblTransfers'),
    ('U', N'tblTransfersDebitingWays'),
    ('U', N'vewAccountsInfo'),
    ('U', N'vewAccountsSlating'),
    ('U', N'vewCountries'),
    ('U', N'vewCurrenciesPrices'),
    ('U', N'vewSellTouristyCheques'),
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
    ('V', N'vewIncomingDespatches'),
    ('V', N'vewIncomingTransfers'),
    ('V', N'vewOutgoingDespatches'),
    ('V', N'vewOutgoingTransfers'),
    ('V', N'vewProducts'),
    ('V', N'vewSalse'),
    ('V', N'vewSalseAjel'),
    ('V', N'vewSalseBrocken'),
    ('V', N'vewStorageinventory'),
    ('V', N'vew_StorageRpt'),
    ('V', N'vew_getProductsGroup'),
    ('V', N'vew_justMardodat'),
    ('V', N'vewbrockens_FromMored'),
    ('V', N'vewdeliveringtransfers'),
    ('V', N'viewMardodat'),
    ('V', N'view_BillsDetails'),
    ('V', N'view_allProducts'),
    ('V', N'view_getAllSalse'),
    ('V', N'view_getAllStoragesDetails'),
    ('V', N'view_salseBills'),
    ('V', N'view_storageQuintity'),
    ('P', N'ProductsGroup_procedure'),
    ('P', N'sp_Add_EditeStorageiventory'),
    ('P', N'sp_AddTransfers'),
    ('P', N'sp_EditeTransfers'),
    ('P', N'sp_ShowTransfers');

DECLARE @pending TABLE
(
    object_id int NOT NULL PRIMARY KEY,
    kind char(1) NOT NULL,
    name sysname NOT NULL,
    checked_for_data bit NOT NULL DEFAULT (0)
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
    DECLARE @statement nvarchar(max), @dependency nvarchar(517), @has_rows bit;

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

    -- The audited tables are empty. On another installation, preserve local data.
    -- Hold the table locks until commit to keep this check valid through the drop.
    WHILE EXISTS (SELECT 1 FROM @pending WHERE kind='U' AND checked_for_data=0)
    BEGIN
        SELECT TOP (1) @object_id=object_id,@name=name
        FROM @pending WHERE kind='U' AND checked_for_data=0 ORDER BY name;
        SET @statement=N'SELECT @found=CASE WHEN EXISTS (SELECT 1 FROM dbo.'+QUOTENAME(@name)
            +N' WITH (TABLOCKX,HOLDLOCK)) THEN 1 ELSE 0 END;';
        EXEC sys.sp_executesql @statement,N'@found bit OUTPUT',@found=@has_rows OUTPUT;
        IF @has_rows=1
            RAISERROR(N'تعذّر حذف dbo.%s لأن الجدول يحتوي على سجلات في هذه القاعدة.',16,1,@name);
        UPDATE @pending SET checked_for_data=1 WHERE object_id=@object_id;
    END;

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

    -- ReportsBackend continues to use the frm_BranchesAccountingReport permission key.
    IF COL_LENGTH(N'dbo.tblPermissions',N'ObjectName') IS NOT NULL AND COL_LENGTH(N'dbo.tblPermissions',N'ID') IS NOT NULL
    BEGIN
        IF COL_LENGTH(N'dbo.tblRols',N'PermissionID') IS NOT NULL
            EXEC(N'DELETE r FROM dbo.tblRols r JOIN dbo.tblPermissions p ON p.ID=r.PermissionID
                  WHERE p.ObjectName IN (N''frm_AccountingReport'',N''frm_DeliveringTransfers'');');
        EXEC(N'DELETE FROM dbo.tblPermissions
              WHERE ObjectName IN (N''frm_AccountingReport'',N''frm_DeliveringTransfers'');');
    END;

    IF @owns_transaction=1 COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @owns_transaction=1 AND XACT_STATE()<>0 ROLLBACK TRANSACTION;
    DECLARE @failure nvarchar(2048)=ERROR_MESSAGE();
    RAISERROR(N'%s',16,1,@failure);
END CATCH;
