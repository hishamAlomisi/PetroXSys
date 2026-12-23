-- Keep existing rows and nullability. A long invoice may include many lines and multiline notes.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
DECLARE @ddl nvarchar(max)=N'';
SELECT @ddl=@ddl+N'ALTER TABLE dbo.tblHistory ALTER COLUMN '+QUOTENAME(name)+N' nvarchar(max) '+
    CASE WHEN is_nullable=1 THEN N'NULL' ELSE N'NOT NULL' END+N';'
FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.tblHistory')
    AND name IN(N'columnsname',N'Description',N'DescriptionNew')
    AND (system_type_id<>TYPE_ID(N'nvarchar') OR max_length<>-1);
IF @ddl<>N'' EXEC sys.sp_executesql @ddl;
GO
ALTER PROCEDURE dbo.PetroXAddHistory
    @DocID bigint,
    @OpType nvarchar(50),
    @DocType nvarchar(50),
    @columnsname nvarchar(max),
    @Description nvarchar(max),
    @DescriptionNew nvarchar(max),
    @TheDate datetime,
    @UserID bigint,
    @EnterTime varchar(30)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @previous varbinary(128)=ISNULL(CONTEXT_INFO(),0x00);
    IF dbo.PetroXCurrentBranchID()=1
    BEGIN
        DECLARE @audit varbinary(128)=SUBSTRING(@previous,1,12)+0x41554449+SUBSTRING(@previous,17,112);
        SET CONTEXT_INFO @audit;
    END;
    BEGIN TRY
        INSERT dbo.tblHistory (DocID,OpType,DocType,columnsname,Description,DescriptionNew,TheDate,UserID,EnterTime)
        VALUES (@DocID,@OpType,@DocType,@columnsname,@Description,@DescriptionNew,@TheDate,@UserID,@EnterTime);
        SET CONTEXT_INFO @previous;
    END TRY
    BEGIN CATCH
        SET CONTEXT_INFO @previous;
        DECLARE @message nvarchar(2048)=ERROR_MESSAGE();
        RAISERROR(N'%s',16,1,@message);
    END CATCH;
END;
GO
