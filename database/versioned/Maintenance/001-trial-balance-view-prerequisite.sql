-- The branch migration alters this view. Older databases may have only viewTrialBalanc.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

IF OBJECT_ID(N'dbo.vewTrialBalance', N'V') IS NULL
BEGIN
    DECLARE @projection nvarchar(max) = N'
SELECT e.ID AS EntryID, d.ID AS recoredID, e.DocType, e.DocID, e.TheDate, e.Debited, e.TheYear,
       d.Amount, d.Amount * c.ExchangePrice AS mcAmount, d.CurrencyID, c.CurrencyName,
       c.ExchangePrice, d.AccountID, a.AccountNumber, a.AccountName, a.FatherNumber, a.AccountType';
    DECLARE @source nvarchar(max) = N'
FROM dbo.tblAccounts AS a
JOIN dbo.tblEntriesDetails AS d ON a.ID=d.AccountID
JOIN dbo.tblEntries AS e ON d.ParentID=e.ID
JOIN dbo.tblCurrencies AS c ON d.CurrencyID=c.ID';
    IF COL_LENGTH(N'dbo.tblEntriesDetails', N'BranchID') IS NOT NULL
       AND COL_LENGTH(N'dbo.tblBranches', N'BranchNameArabic') IS NOT NULL
    BEGIN
        SET @projection += N', d.BranchID, b.BranchNameArabic AS BranchName';
        SET @source += N' LEFT JOIN dbo.tblBranches AS b ON b.ID=d.BranchID';
    END;
    EXEC(N'CREATE VIEW dbo.vewTrialBalance AS ' + @projection + @source);
END;
