DECLARE @lockResult int;
EXEC @lockResult=sys.sp_getapplock @Resource=N'PetroX.BasicSystemSettings.schema',
    @LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000;
IF @lockResult<0 BEGIN RAISERROR(N'تعذر تهيئة إعدادات البحث عن الحسابات.',16,1); RETURN; END;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings',N'AccountSearchMatchAnywhere') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD AccountSearchMatchAnywhere bit NOT NULL
        CONSTRAINT DF_BasicSettings_AccountSearchMatchAnywhere DEFAULT(1) WITH VALUES;
