SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.tblReportHeaders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblReportHeaders
    (
        BranchID bigint NOT NULL,
        ArabicName nvarchar(250) NULL,
        EnglishName nvarchar(250) NULL,
        ArabicAddress nvarchar(500) NULL,
        EnglishAddress nvarchar(500) NULL,
        Phones nvarchar(500) NULL,
        LogoPng varbinary(max) NULL,
        UpdatedAt datetime2(0) NOT NULL CONSTRAINT DF_tblReportHeaders_UpdatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_tblReportHeaders PRIMARY KEY (BranchID),
        CONSTRAINT FK_tblReportHeaders_tblBranches FOREIGN KEY (BranchID)
            REFERENCES dbo.tblBranches(ID)
    );
END;
GO

IF COL_LENGTH(N'dbo.tblReportHeaders', N'ArabicName') IS NULL
    ALTER TABLE dbo.tblReportHeaders ADD ArabicName nvarchar(250) NULL;
IF COL_LENGTH(N'dbo.tblReportHeaders', N'EnglishName') IS NULL
    ALTER TABLE dbo.tblReportHeaders ADD EnglishName nvarchar(250) NULL;
IF COL_LENGTH(N'dbo.tblReportHeaders', N'ArabicAddress') IS NULL
    ALTER TABLE dbo.tblReportHeaders ADD ArabicAddress nvarchar(500) NULL;
IF COL_LENGTH(N'dbo.tblReportHeaders', N'EnglishAddress') IS NULL
    ALTER TABLE dbo.tblReportHeaders ADD EnglishAddress nvarchar(500) NULL;
IF COL_LENGTH(N'dbo.tblReportHeaders', N'Phones') IS NULL
    ALTER TABLE dbo.tblReportHeaders ADD Phones nvarchar(500) NULL;
IF COL_LENGTH(N'dbo.tblReportHeaders', N'LogoPng') IS NULL
    ALTER TABLE dbo.tblReportHeaders ADD LogoPng varbinary(max) NULL;
IF COL_LENGTH(N'dbo.tblReportHeaders', N'UpdatedAt') IS NULL
    ALTER TABLE dbo.tblReportHeaders ADD UpdatedAt datetime2(0) NOT NULL
        CONSTRAINT DF_tblReportHeaders_UpdatedAt DEFAULT (SYSUTCDATETIME());
GO

IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.tblReportHeaders') AND name=N'PK_tblReportHeaders')
    ALTER TABLE dbo.tblReportHeaders ADD CONSTRAINT PK_tblReportHeaders PRIMARY KEY (BranchID);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'dbo.tblReportHeaders') AND name=N'FK_tblReportHeaders_tblBranches')
    ALTER TABLE dbo.tblReportHeaders WITH CHECK ADD CONSTRAINT FK_tblReportHeaders_tblBranches
        FOREIGN KEY (BranchID) REFERENCES dbo.tblBranches(ID);
GO
