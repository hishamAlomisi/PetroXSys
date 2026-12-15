SET NOCOUNT ON;
SET XACT_ABORT ON;
SET LOCK_TIMEOUT 15000;
IF @@TRANCOUNT<>0
BEGIN
    RAISERROR(N'نفّذ السكربت خارج أي معاملة مفتوحة.',16,1);
    RETURN;
END;

CREATE TABLE #Selected(Name nvarchar(517) NOT NULL PRIMARY KEY,ObjectID int NULL,SortOrder int NULL,
    RowsBefore bigint NULL,IdentityColumn sysname NULL,SeedValue decimal(38,0) NULL,
    IncrementValue decimal(38,0) NULL,LastValue decimal(38,0) NULL,ReseedValue decimal(38,0) NULL);
INSERT #Selected(Name) VALUES
    (N'dbo.tb1'),
    (N'dbo.tblAccountNotificationPhones'),
    (N'dbo.tblAccountNotifications'),
    (N'dbo.tblAccountsSlating'),
    (N'dbo.tblAjoor'),
    (N'dbo.tblAmanatSpend'),
    (N'dbo.tblAmanatStore'),
    (N'dbo.tblBackups'),
    (N'dbo.tblBuiesEntries'),
    (N'dbo.tblBuiesEntriesDetails'),
    (N'dbo.tblBuyCurrencies'),
    (N'dbo.tblBuyMaterials'),
    (N'dbo.tblChangePrice'),
    (N'dbo.tblConforming'),
    (N'dbo.tblDailySalesPaymentDetails'),
    (N'dbo.tblDocumentsFunds'),
    (N'dbo.tblEmployees'),
    (N'dbo.tblEntries'),
    (N'dbo.tblEntriesDetails'),
    (N'dbo.tblFirstAmountMaterials'),
    (N'dbo.tblFundsInventory'),
    (N'dbo.tblHistory'),
    (N'dbo.tblImportEntries'),
    (N'dbo.tblImportEntriesDetails'),
    (N'dbo.tblIncomAmanat'),
    (N'dbo.tblLockProsesses'),
    (N'dbo.tblMaterials'),
    (N'dbo.tblMaterialsPrices'),
    (N'dbo.tblMessages'),
    (N'dbo.tblMultiReceiptHeaders'),
    (N'dbo.tblMultiSpendingHeaders'),
    (N'dbo.tblMultiSpendingLines'),
    (N'dbo.tblPersonalInformation'),
    (N'dbo.tblPumps'),
    (N'dbo.tblReceiving'),
    (N'dbo.tblRegions'),
    (N'dbo.tblSellCurrencies'),
    (N'dbo.tblSettlement'),
    (N'dbo.tblSimpleTies'),
    (N'dbo.tblSpending'),
    (N'dbo.tblStation_DailySalse'),
    (N'dbo.tblStation_Entries'),
    (N'dbo.tblStation_EntriesDetails'),
    (N'dbo.tblStation_IncomingTankAllocation'),
    (N'dbo.tblStation_ReturnDetails'),
    (N'dbo.tblStation_ReturnEntries'),
    (N'dbo.tblStation_ReturnTankAllocation'),
    (N'dbo.tblStation_TankConsumptionSyncStatus'),
    (N'dbo.tblStation_TankMovements'),
    (N'dbo.tblStation_TankPumpLinkHistory'),
    (N'dbo.tblStation_TankPumpStart'),
    (N'dbo.tblStation_Tanks'),
    (N'dbo.tblStation_TankSaleAllocatedMovement'),
    (N'dbo.tblStation_TankSaleBillBoundary'),
    (N'dbo.tblStation_TankSaleLinkSnapshot'),
    (N'dbo.tblStation_TankSaleMovementLink'),
    (N'dbo.tblStation_TankSaleOrigin'),
    (N'dbo.tblWorkers'),
    (N'dbo.tblWorkersMaterials'),
    (N'dbo.سند صرف متعدد'),
    (N'petrox_api.MessageAttempts'),
    (N'petrox_api.MessageDevices'),
    (N'petrox_api.MessageLeases'),
    (N'petrox_api.MessageReceipts'),
    (N'petrox_api.PayrollPostings'),
    (N'petrox_api.Requests'),
    (N'petrox_api.VoucherReferences');

DECLARE @previousContext varbinary(128)=ISNULL(CONTEXT_INFO(),0x00);
DECLARE @object int,@name nvarchar(517),@sql nvarchar(max),@count bigint,@text nvarchar(max),
    @order nvarchar(max),@trigger nvarchar(517),@join nvarchar(max),@child int,@parent int,@fk int,
    @position int=0,@last decimal(38,0),@seed decimal(38,0),@step decimal(38,0),@reset decimal(38,0);
CREATE TABLE #Preserved(ObjectID int PRIMARY KEY,Content varbinary(max),IdentityValue decimal(38,0));
CREATE TABLE #EnabledTriggers(ObjectID int PRIMARY KEY,TableName nvarchar(517),TriggerName nvarchar(517));
BEGIN TRY
    SET CONTEXT_INFO 0x00;
    BEGIN TRANSACTION;
    UPDATE #Selected SET ObjectID=OBJECT_ID(Name,N'U');
    IF EXISTS(SELECT 1 FROM #Selected WHERE ObjectID IS NULL)
        RAISERROR(N'أحد الجداول المحددة غير موجود. أُلغيت العملية.',16,1);
    IF EXISTS(SELECT 1 FROM #Selected x JOIN sys.tables t ON t.object_id=x.ObjectID WHERE t.is_replicated=1 OR t.is_merge_published=1)
        RAISERROR(N'لا يدعم السكربت تفريغ جداول منشورة للنسخ المتماثل.',16,1);

    DECLARE table_locks CURSOR LOCAL FAST_FORWARD FOR
        SELECT t.object_id,QUOTENAME(s.name)+N'.'+QUOTENAME(t.name)
        FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE t.is_ms_shipped=0 ORDER BY t.object_id;
    OPEN table_locks;
    FETCH NEXT FROM table_locks INTO @object,@name;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SET @sql=N'SELECT @rows=COUNT_BIG(*) FROM '+@name+N' WITH(TABLOCKX,HOLDLOCK);';
        EXEC sys.sp_executesql @sql,N'@rows bigint OUTPUT',@rows=@count OUTPUT;
        UPDATE #Selected SET RowsBefore=@count WHERE ObjectID=@object;
        FETCH NEXT FROM table_locks INTO @object,@name;
    END;
    CLOSE table_locks;
    DEALLOCATE table_locks;

    DECLARE external_links CURSOR LOCAL FAST_FORWARD FOR
        SELECT f.object_id,f.parent_object_id,f.referenced_object_id FROM sys.foreign_keys f
        JOIN #Selected x ON x.ObjectID=f.referenced_object_id
        WHERE NOT EXISTS(SELECT 1 FROM #Selected y WHERE y.ObjectID=f.parent_object_id);
    OPEN external_links;
    FETCH NEXT FROM external_links INTO @fk,@child,@parent;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SELECT @join=STUFF((SELECT N' AND c.'+QUOTENAME(COL_NAME(k.parent_object_id,k.parent_column_id))+
            N'=p.'+QUOTENAME(COL_NAME(k.referenced_object_id,k.referenced_column_id))
            FROM sys.foreign_key_columns k WHERE k.constraint_object_id=@fk ORDER BY k.constraint_column_id
            FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,5,N'');
        SET @name=QUOTENAME(OBJECT_SCHEMA_NAME(@child))+N'.'+QUOTENAME(OBJECT_NAME(@child));
        SET @sql=N'IF EXISTS(SELECT 1 FROM '+@name+N' c JOIN '+
            QUOTENAME(OBJECT_SCHEMA_NAME(@parent))+N'.'+QUOTENAME(OBJECT_NAME(@parent))+N' p ON '+@join+
            N') RAISERROR(N''يوجد جدول غير محدد يرتبط بسجلات الحذف: %s'',16,1,@table);';
        EXEC sys.sp_executesql @sql,N'@table nvarchar(517)',@table=@name;
        FETCH NEXT FROM external_links INTO @fk,@child,@parent;
    END;
    CLOSE external_links;
    DEALLOCATE external_links;

    WHILE EXISTS(SELECT 1 FROM #Selected WHERE SortOrder IS NULL)
    BEGIN
        SET @object=NULL;
        SELECT TOP(1) @object=x.ObjectID FROM #Selected x WHERE x.SortOrder IS NULL
          AND NOT EXISTS(SELECT 1 FROM sys.foreign_keys f JOIN #Selected c ON c.ObjectID=f.parent_object_id
              WHERE f.referenced_object_id=x.ObjectID AND c.SortOrder IS NULL AND c.ObjectID<>x.ObjectID)
        ORDER BY x.Name;
        IF @object IS NULL RAISERROR(N'توجد علاقة دائرية تمنع ترتيب الحذف. أُلغيت العملية.',16,1);
        SET @position=@position+1;
        UPDATE #Selected SET SortOrder=@position WHERE ObjectID=@object;
    END;
    UPDATE x SET IdentityColumn=c.name,SeedValue=CONVERT(decimal(38,0),c.seed_value),
        IncrementValue=CONVERT(decimal(38,0),c.increment_value),LastValue=CONVERT(decimal(38,0),c.last_value)
    FROM #Selected x JOIN sys.identity_columns c ON c.object_id=x.ObjectID;
    IF EXISTS(SELECT 1 FROM #Selected WHERE IdentityColumn IS NOT NULL AND (SeedValue<>1 OR IncrementValue<>1))
        RAISERROR(N'يوجد عمود IDENTITY لا يبدأ أو لا يتزايد بالرقم 1. أُلغيت العملية.',16,1);

    DECLARE keep_rows CURSOR LOCAL FAST_FORWARD FOR
        SELECT t.object_id,QUOTENAME(s.name)+N'.'+QUOTENAME(t.name)
        FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE t.is_ms_shipped=0 AND NOT EXISTS(SELECT 1 FROM #Selected x WHERE x.ObjectID=t.object_id) ORDER BY t.object_id;
    OPEN keep_rows;
    FETCH NEXT FROM keep_rows INTO @object,@name;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SELECT @order=STUFF((SELECT N','+QUOTENAME(c.name) FROM sys.indexes i
            JOIN sys.index_columns k ON k.object_id=i.object_id AND k.index_id=i.index_id
            JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id
            WHERE i.object_id=@object AND i.is_primary_key=1 AND k.key_ordinal>0 ORDER BY k.key_ordinal
            FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,N'');
        SET @sql=N'SELECT @content=CONVERT(nvarchar(max),(SELECT * FROM '+@name+
            CASE WHEN @order IS NULL THEN N'' ELSE N' ORDER BY '+@order END+N' FOR XML RAW,BINARY BASE64,TYPE));';
        EXEC sys.sp_executesql @sql,N'@content nvarchar(max) OUTPUT',@content=@text OUTPUT;
        INSERT #Preserved(ObjectID,Content,IdentityValue)
            SELECT @object,CONVERT(varbinary(max),@text),CONVERT(decimal(38,0),c.last_value)
            FROM (SELECT @object AS id) t LEFT JOIN sys.identity_columns c ON c.object_id=t.id;
        FETCH NEXT FROM keep_rows INTO @object,@name;
    END;
    CLOSE keep_rows;

    INSERT #EnabledTriggers SELECT t.object_id,QUOTENAME(OBJECT_SCHEMA_NAME(t.parent_id))+N'.'+QUOTENAME(OBJECT_NAME(t.parent_id)),
        QUOTENAME(OBJECT_SCHEMA_NAME(t.object_id))+N'.'+QUOTENAME(t.name)
        FROM sys.triggers t JOIN #Selected x ON x.ObjectID=t.parent_id WHERE t.is_disabled=0;
    DECLARE triggers_to_restore CURSOR LOCAL FAST_FORWARD FOR SELECT TableName,TriggerName FROM #EnabledTriggers ORDER BY ObjectID;
    OPEN triggers_to_restore;
    FETCH NEXT FROM triggers_to_restore INTO @name,@trigger;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SET @sql=N'DISABLE TRIGGER '+@trigger+N' ON '+@name+N';'; EXEC sys.sp_executesql @sql;
        FETCH NEXT FROM triggers_to_restore INTO @name,@trigger;
    END;
    CLOSE triggers_to_restore;

    DECLARE delete_rows CURSOR LOCAL FAST_FORWARD FOR
        SELECT QUOTENAME(OBJECT_SCHEMA_NAME(ObjectID))+N'.'+QUOTENAME(OBJECT_NAME(ObjectID)),RowsBefore,IdentityColumn,LastValue
        FROM #Selected ORDER BY SortOrder;
    OPEN delete_rows;
    FETCH NEXT FROM delete_rows INTO @name,@count,@trigger,@last;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SET @sql=N'DELETE FROM '+@name+N';'; EXEC sys.sp_executesql @sql;
        IF @trigger IS NOT NULL
        BEGIN
            SET @reset=NULL;
            IF @count>0 OR @last IS NOT NULL
            BEGIN
                SET @reset=0;
                SET @sql=N'DBCC CHECKIDENT(N'''+REPLACE(@name,N'''',N'''''')+N''',RESEED,0) WITH NO_INFOMSGS;';
                EXEC sys.sp_executesql @sql;
            END;
            UPDATE #Selected SET ReseedValue=@reset WHERE Name=REPLACE(REPLACE(@name,N'[',N''),N']',N'');
        END;
        SET @sql=N'IF EXISTS(SELECT 1 FROM '+@name+N') RAISERROR(N''لم يُفرّغ الجدول بالكامل.'',16,1);';
        EXEC sys.sp_executesql @sql;
        FETCH NEXT FROM delete_rows INTO @name,@count,@trigger,@last;
    END;
    CLOSE delete_rows;
    DEALLOCATE delete_rows;

    OPEN triggers_to_restore;
    FETCH NEXT FROM triggers_to_restore INTO @name,@trigger;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SET @sql=N'ENABLE TRIGGER '+@trigger+N' ON '+@name+N';'; EXEC sys.sp_executesql @sql;
        FETCH NEXT FROM triggers_to_restore INTO @name,@trigger;
    END;
    CLOSE triggers_to_restore;
    DEALLOCATE triggers_to_restore;
    IF EXISTS(SELECT 1 FROM #EnabledTriggers e JOIN sys.triggers t ON t.object_id=e.ObjectID WHERE t.is_disabled=1)
        RAISERROR(N'تعذر استعادة أحد مشغلات الحماية.',16,1);

    OPEN keep_rows;
    FETCH NEXT FROM keep_rows INTO @object,@name;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SELECT @order=STUFF((SELECT N','+QUOTENAME(c.name) FROM sys.indexes i
            JOIN sys.index_columns k ON k.object_id=i.object_id AND k.index_id=i.index_id
            JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id
            WHERE i.object_id=@object AND i.is_primary_key=1 AND k.key_ordinal>0 ORDER BY k.key_ordinal
            FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,N'');
        SET @sql=N'SELECT @content=CONVERT(nvarchar(max),(SELECT * FROM '+@name+
            CASE WHEN @order IS NULL THEN N'' ELSE N' ORDER BY '+@order END+N' FOR XML RAW,BINARY BASE64,TYPE));';
        EXEC sys.sp_executesql @sql,N'@content nvarchar(max) OUTPUT',@content=@text OUTPUT;
        IF EXISTS(SELECT 1 FROM #Preserved p WHERE p.ObjectID=@object AND p.Content<>CONVERT(varbinary(max),@text))
            RAISERROR(N'تغيّرت بيانات جدول غير محدد. أُلغيت المعاملة بالكامل.',16,1);
        SELECT @last=CONVERT(decimal(38,0),last_value) FROM sys.identity_columns WHERE object_id=@object;
        IF EXISTS(SELECT 1 FROM #Preserved p WHERE p.ObjectID=@object AND ISNULL(p.IdentityValue,-1)<>ISNULL(@last,-1))
            AND EXISTS(SELECT 1 FROM sys.identity_columns WHERE object_id=@object)
            RAISERROR(N'تغيّر ترقيم جدول غير محدد. أُلغيت المعاملة بالكامل.',16,1);
        FETCH NEXT FROM keep_rows INTO @object,@name;
    END;
    CLOSE keep_rows;
    DEALLOCATE keep_rows;
    SET CONTEXT_INFO @previousContext;
    COMMIT TRANSACTION;
    SELECT Name AS TableName,RowsBefore,CONVERT(bigint,0) AS RowsAfter,IdentityColumn,
        CASE WHEN IdentityColumn IS NOT NULL THEN 1 END AS NextIdentity FROM #Selected ORDER BY Name;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    SET CONTEXT_INFO @previousContext;
    DECLARE @message nvarchar(2048)=ERROR_MESSAGE();
    RAISERROR(N'%s',16,1,@message);
END CATCH;
