SET XACT_ABORT ON;
IF COL_LENGTH(N'dbo.tblAccountsSlating',N'AutomaticReduction') IS NULL
    ALTER TABLE dbo.tblAccountsSlating ADD AutomaticReduction bit NOT NULL
        CONSTRAINT DF_tblAccountsSlating_AutomaticReduction DEFAULT (0) WITH VALUES;
IF COL_LENGTH(N'dbo.tblAccountsSlating',N'ReductionAmount') IS NULL
    ALTER TABLE dbo.tblAccountsSlating ADD ReductionAmount decimal(28,10) NULL;
IF COL_LENGTH(N'dbo.tblAccountsSlating',N'ReductionDays') IS NULL
    ALTER TABLE dbo.tblAccountsSlating ADD ReductionDays int NULL;
IF COL_LENGTH(N'dbo.tblAccountsSlating',N'ReductionStartDate') IS NULL
    ALTER TABLE dbo.tblAccountsSlating ADD ReductionStartDate date NULL;
IF COL_LENGTH(N'dbo.tblAccountsSlating',N'LastReductionDate') IS NULL
    ALTER TABLE dbo.tblAccountsSlating ADD LastReductionDate date NULL;
-- Keep the exact remainder of a schedule. The original Amount column is a SQL float
-- and is still read by existing posting clients, so update both balances together.
IF COL_LENGTH(N'dbo.tblAccountsSlating',N'ReductionBalance') IS NULL
    ALTER TABLE dbo.tblAccountsSlating ADD ReductionBalance decimal(28,10) NULL;
IF COL_LENGTH(N'dbo.tblAccountsSlating',N'CeilingVersion') IS NULL
    ALTER TABLE dbo.tblAccountsSlating ADD CeilingVersion rowversion NOT NULL;
GO
IF OBJECT_ID(N'dbo.CK_tblAccountsSlating_Reduction',N'C') IS NULL
    ALTER TABLE dbo.tblAccountsSlating WITH CHECK ADD CONSTRAINT CK_tblAccountsSlating_Reduction CHECK (
        (AutomaticReduction=0 AND ReductionAmount IS NULL AND ReductionDays IS NULL
            AND ReductionStartDate IS NULL AND LastReductionDate IS NULL AND ReductionBalance IS NULL)
        OR (AutomaticReduction=1 AND ReductionAmount IS NOT NULL AND ReductionAmount>0
            AND ReductionDays IS NOT NULL AND ReductionDays>0 AND ReductionStartDate IS NOT NULL
            AND ReductionBalance IS NOT NULL AND ReductionBalance>=0 AND Amount IS NOT NULL
            AND Amount=CONVERT(float,ReductionBalance)
            AND (LastReductionDate IS NULL OR LastReductionDate>=ReductionStartDate)));
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.tblAccountsSlating') AND name=N'IX_tblAccountsSlating_Account_ID')
    CREATE INDEX IX_tblAccountsSlating_Account_ID ON dbo.tblAccountsSlating(AccountID,ID DESC);
GO
IF OBJECT_ID(N'dbo.PetroXReduceAccountCeilings',N'P') IS NULL
    EXEC(N'CREATE PROCEDURE dbo.PetroXReduceAccountCeilings AS RETURN 0;');
GO
ALTER PROCEDURE dbo.PetroXReduceAccountCeilings @AsOf date
AS
BEGIN
    SET NOCOUNT ON;
    -- The first installment is due on StartDate. Later installments use the last
    -- scheduled date, even when more than one period elapsed between two launches.
    UPDATE s SET Amount=calc.Remaining,ReductionBalance=calc.Remaining,
        LastReductionDate=DATEADD(day,(applied.Cycles-span.FirstCycle)*s.ReductionDays,span.AnchorDate)
    FROM dbo.tblAccountsSlating s WITH (UPDLOCK,HOLDLOCK)
    CROSS APPLY (SELECT COALESCE(s.LastReductionDate,s.ReductionStartDate) AS AnchorDate,
                        CASE WHEN s.LastReductionDate IS NULL THEN 1 ELSE 0 END AS FirstCycle) span
    CROSS APPLY (SELECT DATEDIFF(day,span.AnchorDate,@AsOf)/NULLIF(s.ReductionDays,0)+span.FirstCycle AS Cycles) due
    CROSS APPLY (SELECT s.ReductionAmount*CONVERT(decimal(7,0),due.Cycles) AS Total) installments
    CROSS APPLY (SELECT CASE WHEN installments.Total<s.ReductionBalance THEN s.ReductionBalance-installments.Total
                             ELSE 0 END AS Remaining) calc
    CROSS APPLY (SELECT CASE WHEN installments.Total<s.ReductionBalance THEN due.Cycles ELSE
        -- Integer quotient plus a partial final installment. Using the remainder
        -- avoids rounding an almost-integral decimal division before CEILING.
        CONVERT(int,(s.ReductionBalance-(s.ReductionBalance%NULLIF(s.ReductionAmount,0)))/NULLIF(s.ReductionAmount,0))
        +CASE WHEN s.ReductionBalance%NULLIF(s.ReductionAmount,0)>0 THEN 1 ELSE 0 END END AS Cycles) applied
    WHERE s.AutomaticReduction=1 AND s.ReductionBalance>0 AND span.AnchorDate<=@AsOf AND due.Cycles>0;
END;
