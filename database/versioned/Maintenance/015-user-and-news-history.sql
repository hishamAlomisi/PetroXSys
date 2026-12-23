SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
-- The password editor uses a separate session marker. Record the event only.
-- Never copy the old or new credential to the history table.
IF OBJECT_ID(N'dbo.TR_tblUsers_PasswordHistory',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER dbo.TR_tblUsers_PasswordHistory ON dbo.tblUsers AFTER UPDATE AS RETURN;');
GO
ALTER TRIGGER dbo.TR_tblUsers_PasswordHistory ON dbo.tblUsers AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(UserPassword) RETURN;
    DECLARE @session varbinary(128)=CONTEXT_INFO(), @branch bigint=dbo.PetroXCurrentBranchID();
    IF @branch IS NULL OR DATALENGTH(@session)<24 OR SUBSTRING(@session,13,4) NOT IN (0x00000000,0x50415353) RETURN;
    DECLARE @actor bigint=CONVERT(bigint,SUBSTRING(@session,17,8)), @now datetime=GETDATE();
    IF @actor<=0 RETURN;
    INSERT dbo.tblHistory(DocID,OpType,DocType,columnsname,Description,DescriptionNew,TheDate,UserID,EnterTime,BranchID)
    SELECT d.ID,N'تعديل',N'دليل المستخدمين',N'رقم المستخدم$كلمة المرور',
           CONVERT(nvarchar(30),d.ID)+N'$محجوبة',CONVERT(nvarchar(30),i.ID)+N'$تم تغييرها',
           @now,@actor,CONVERT(varchar(19),@now,126),@branch
    FROM deleted d JOIN inserted i ON i.ID=d.ID;
END;
GO
-- Some installations do not have the legacy news bar.
IF OBJECT_ID(N'dbo.tbl_newsBar',N'U') IS NOT NULL
BEGIN
    DECLARE @sql nvarchar(max)=CASE WHEN OBJECT_ID(N'dbo.TR_tbl_newsBar_ReferenceHistory',N'TR') IS NULL
        THEN N'CREATE' ELSE N'ALTER' END + N' TRIGGER dbo.TR_tbl_newsBar_ReferenceHistory ON dbo.tbl_newsBar AFTER UPDATE,DELETE AS
    BEGIN
        SET NOCOUNT ON;
        DECLARE @session varbinary(128)=CONTEXT_INFO(),@branch bigint=dbo.PetroXCurrentBranchID();
        IF @branch IS NULL OR DATALENGTH(@session)<24 OR SUBSTRING(@session,13,4)<>0x00000000 RETURN;
        DECLARE @actor bigint=CONVERT(bigint,SUBSTRING(@session,17,8)),@now datetime=GETDATE();
        IF @actor<=0 RETURN;
        INSERT dbo.tblHistory(DocID,OpType,DocType,columnsname,Description,DescriptionNew,TheDate,UserID,EnterTime,BranchID)
        SELECT d.ID,CASE WHEN i.ID IS NULL THEN N''حذف'' ELSE N''تعديل'' END,N''شريط الأخبار'',N''نص الخبر$التاريخ'',
            N''~px2~''+REPLACE(REPLACE(ISNULL(CONVERT(nvarchar(max),d.Title),N''''),N''%'',N''%25''),N''$'',N''%24'')+N''$''+ISNULL(CONVERT(nvarchar(10),d.TheDate,103),N''''),
            CASE WHEN i.ID IS NULL THEN N'''' ELSE N''~px2~''+REPLACE(REPLACE(ISNULL(CONVERT(nvarchar(max),i.Title),N''''),N''%'',N''%25''),N''$'',N''%24'')+N''$''+ISNULL(CONVERT(nvarchar(10),i.TheDate,103),N'''') END,
            @now,@actor,CONVERT(varchar(19),@now,126),@branch
        FROM deleted d LEFT JOIN inserted i ON i.ID=d.ID;
    END;';
    EXEC sys.sp_executesql @sql;
END;
GO
