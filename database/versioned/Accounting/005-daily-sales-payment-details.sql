IF OBJECT_ID(N'dbo.tblDailySalesPaymentDetails',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblDailySalesPaymentDetails
    (
        DetailID bigint NOT NULL CONSTRAINT PK_tblDailySalesPaymentDetails PRIMARY KEY
            CONSTRAINT FK_tblDailySalesPaymentDetails_Detail REFERENCES dbo.tblEntriesDetails(ID) ON DELETE CASCADE,
        PaymentKind tinyint NOT NULL CONSTRAINT CK_tblDailySalesPaymentDetails_Kind CHECK(PaymentKind BETWEEN 0 AND 3),
        LineNote nvarchar(max) NOT NULL
    );
END;
