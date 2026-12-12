-- Value 3 is retained for historical difference postings. New receipts and other
-- accounts are identified independently of the sign or the text of a posting.
DECLARE @details int=OBJECT_ID(N'dbo.tblDailySalesPaymentDetails',N'U');
DECLARE @dropChecks nvarchar(max)=N'';
SELECT @dropChecks=@dropChecks+N'ALTER TABLE dbo.tblDailySalesPaymentDetails DROP CONSTRAINT '+QUOTENAME(name)+N';'
FROM sys.check_constraints
WHERE parent_object_id=@details
  AND (name=N'CK_tblDailySalesPaymentDetails_Kind'
       OR (is_system_named=1 AND parent_column_id=COLUMNPROPERTY(@details,'PaymentKind','ColumnId')))
  AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(definition,'[',''),']',''),'(',''),')',''),' ','')
      IN (N'PaymentKind>=0ANDPaymentKind<=3',N'PaymentKindBETWEEN0AND3');
IF @dropChecks<>N'' EXEC sys.sp_executesql @dropChecks;
IF OBJECT_ID(N'dbo.CK_tblDailySalesPaymentDetails_Kind',N'C') IS NULL
    ALTER TABLE dbo.tblDailySalesPaymentDetails WITH CHECK ADD CONSTRAINT CK_tblDailySalesPaymentDetails_Kind
        CHECK (PaymentKind BETWEEN 0 AND 5);
IF COL_LENGTH(N'dbo.tblDailySalesPaymentDetails',N'SuggestedPrefix') IS NULL
    ALTER TABLE dbo.tblDailySalesPaymentDetails ADD SuggestedPrefix nvarchar(max) NULL;
