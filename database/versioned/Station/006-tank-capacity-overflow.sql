-- Tank balances may exceed physical capacity after confirmation. Keep the lower bound.
IF OBJECT_ID(N'dbo.CK_tblStation_Tanks_nonnegativeAvailable', N'C') IS NULL
    OR EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.tblStation_TankMovements')
        AND name=N'quantityLiters' AND precision=18 AND scale=3)
BEGIN
    DECLARE @capacityLock int;
    EXEC @capacityLock = sys.sp_getapplock @Resource=N'Station_System.tblStation_Tanks.schema',
        @LockMode=N'Exclusive', @LockOwner=N'Transaction', @LockTimeout=15000;
    IF @capacityLock < 0
    BEGIN
        RAISERROR(N'تعذر تحديث قيد سعة الخزانات. أعد المحاولة.',16,1);
        RETURN;
    END;
    IF OBJECT_ID(N'dbo.CK_tblStation_Tanks_nonnegativeAvailable', N'C') IS NULL
    BEGIN
        ALTER TABLE dbo.tblStation_Tanks WITH CHECK ADD CONSTRAINT CK_tblStation_Tanks_nonnegativeAvailable
            CHECK (availableLiters >= 0);
        IF OBJECT_ID(N'dbo.CK_tblStation_Tanks_availableLiters', N'C') IS NOT NULL
            ALTER TABLE dbo.tblStation_Tanks DROP CONSTRAINT CK_tblStation_Tanks_availableLiters;
    END;
    -- Older desktop-only setups created the ledger at three decimals. Use the
    -- same quantity precision as the daily-sales migration for exact allocations.
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.tblStation_TankMovements')
        AND name=N'quantityLiters' AND precision=18 AND scale=3)
    BEGIN
        IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.tblStation_TankMovements')
            AND name=N'IX_tblStation_TankMovements_tankDate')
            DROP INDEX IX_tblStation_TankMovements_tankDate ON dbo.tblStation_TankMovements;
        IF OBJECT_ID(N'dbo.CK_tblStation_TankMovements_quantity', N'C') IS NOT NULL
            ALTER TABLE dbo.tblStation_TankMovements DROP CONSTRAINT CK_tblStation_TankMovements_quantity;
        ALTER TABLE dbo.tblStation_TankMovements ALTER COLUMN quantityLiters decimal(28,9) NOT NULL;
        ALTER TABLE dbo.tblStation_TankMovements WITH CHECK ADD CONSTRAINT CK_tblStation_TankMovements_quantity
            CHECK (quantityLiters>0);
        CREATE INDEX IX_tblStation_TankMovements_tankDate ON dbo.tblStation_TankMovements(tankID,movementDate,id)
            INCLUDE(materialID,direction,quantityLiters,movementMethod);
    END;
END;
