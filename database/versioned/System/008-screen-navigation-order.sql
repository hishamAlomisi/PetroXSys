IF OBJECT_ID(N'dbo.tblScreenNavigationOrder', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblScreenNavigationOrder
    (
        ScreenKey nvarchar(180) NOT NULL,
        FieldKey nvarchar(240) NOT NULL,
        SortOrder int NOT NULL,
        UpdatedUtc datetime2(3) NOT NULL CONSTRAINT DF_tblScreenNavigationOrder_UpdatedUtc DEFAULT(SYSUTCDATETIME()),
        UpdatedByUserID bigint NULL,
        CONSTRAINT PK_tblScreenNavigationOrder PRIMARY KEY(ScreenKey, FieldKey),
        CONSTRAINT UQ_tblScreenNavigationOrder_Position UNIQUE(ScreenKey, SortOrder),
        CONSTRAINT CK_tblScreenNavigationOrder_Position CHECK(SortOrder >= 0)
    );
END;
