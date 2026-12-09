-- Apply an optional administrator branch selection to the journal rows before aggregation.

-- NULL preserves the normal view behavior. XML selections use <branches><branch>2</branch></branches>.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE FUNCTION dbo.PetroXSelected_viewExchangeDeff(@Branches xml)
RETURNS TABLE
AS
RETURN (
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT accountid, accountname,currencyname, case when sum(amount)<0 then abs(sum(amount)) else 0 end as maden,
 case when sum(amount)>0 then abs(sum(amount)) else 0 end as daen,
  case when sum(mcamount)<0 then abs(sum(mcamount)) else 0 end as MCmaden,
 case when sum( mcamount)>0 then abs(sum(mcamount)) else 0 end as mcdaen,
 case when sum(amount)*tblCurrencies.exchangeprice<0 then abs(sum(amount)*tblCurrencies.exchangeprice) else 0 end as Exmaden,
 case when sum(amount)*tblCurrencies.exchangeprice>0 then abs(sum(amount)*tblCurrencies.exchangeprice) else 0 end as EXdaen

,case when sum( amount)*tblCurrencies.exchangeprice<0 and abs(sum(amount)*tblCurrencies.exchangeprice)>abs(sum(mcamount)) then -1*(abs(sum(amount)*tblCurrencies.exchangeprice)-abs(sum(mcamount)))

else case when (sum(mcamount))>0 and (sum(mcamount))>(sum(amount)*tblCurrencies.exchangeprice) and (sum(amount)*tblCurrencies.exchangeprice) >= 0
then (-1*sum(mcamount)-(sum(amount)*tblCurrencies.exchangeprice)  )

else case when sum(amount)*tblCurrencies.exchangeprice>0 and abs(sum( amount)*tblCurrencies.exchangeprice)<abs(sum(mcamount)) then  -1*(abs(sum(mcamount))-abs(sum(amount)*tblCurrencies.exchangeprice))
else 0 end end end as Defmaden
,

 case when sum(amount)*tblCurrencies.exchangeprice>0 and (sum(amount)*tblCurrencies.exchangeprice)>sum(mcamount)
 then abs(sum(amount)*tblCurrencies.exchangeprice)-abs(sum(mcamount))



else case when  sum(amount)*tblCurrencies.exchangeprice<0 and abs(sum(amount)*tblCurrencies.exchangeprice)<abs(sum(mcamount)) then abs(sum(mcamount))-abs(sum(amount)*tblCurrencies.exchangeprice)
  else 0   end  end    as Defdaen,
    CASE WHEN COUNT_BIG([tblEntriesDetails].[BranchID])=COUNT_BIG(*) AND MIN([tblEntriesDetails].[BranchID])=MAX([tblEntriesDetails].[BranchID]) THEN MIN([tblEntriesDetails].[BranchID]) END AS [BranchID]


from tblaccounts,tblCurrencies,tblEntriesDetails,tblEntries

where (tblaccounts.id=tblEntriesDetails.accountid and tblCurrencies.id=tblEntriesDetails.currencyid
and tblEntries.id=tblEntriesDetails.parentid  and tblEntries.debited=1) AND dbo.PetroXCanReadOperation([tblEntriesDetails].[BranchID])=1
AND (
    dbo.PetroXCurrentBranchID() IS NULL OR dbo.PetroXCurrentBranchID()<>1 OR @Branches IS NULL
    OR EXISTS (SELECT 1 FROM @Branches.nodes('/branches/branch') AS scope(item)
        WHERE scope.item.value('(./text())[1]','bigint')=[tblEntriesDetails].[BranchID])
)

group by accountid,accountname,currencyname,exchangeprice
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID
);
GO

CREATE FUNCTION dbo.PetroXSelected_ViewDeffrent(@Branches xml)
RETURNS TABLE
AS
RETURN (
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT     accountname,currencyname, Round(sum(maden) ,3)as maden,
  Round(sum(daen),3) as daen,  Round(sum(mcmaden) ,3)as mcmaden,
  Round(sum(mcdaen),3) as mcdaen,
  Round(sum(EXmaden) ,3) as EXmaden, Round(sum(EXdaen) ,3) as EXdaen,
 Round(sum(defmaden) ,3) as defmaden, Round(sum(defdaen) ,3)as defdaen
,accountid,
    CASE WHEN COUNT_BIG([viewExchangeDeff].[BranchID])=COUNT_BIG(*) AND MIN([viewExchangeDeff].[BranchID])=MAX([viewExchangeDeff].[BranchID]) THEN MIN([viewExchangeDeff].[BranchID]) END AS [BranchID]
FROM dbo.PetroXSelected_viewExchangeDeff(@Branches) AS [viewExchangeDeff]

group by accountname,currencyname,accountid
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID
);
GO

CREATE FUNCTION dbo.PetroXSelected_viewTrialBalanc(@Branches xml)
RETURNS TABLE
AS
RETURN (
SELECT projection.*, branch.BranchNameArabic AS [BranchName]
FROM (
SELECT CASE WHEN abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount < 0 THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20),
               (CAST(abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount < 0 THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M1,
               CASE WHEN abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount > 0 THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20),
               (CAST(abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount > 0 THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M2,
               CASE WHEN abs(SUM(CASE WHEN mcamount < 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20),
               (CAST(abs(SUM(CASE WHEN mcamount < 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M3,
               CASE WHEN abs(SUM(CASE WHEN mcamount > 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20),
               (CAST(abs(SUM(CASE WHEN mcamount > 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M4, CASE WHEN SUM(mcamount)
               < 0 THEN REPLACE(CONVERT(varchar(20), (CAST(abs(SUM(mcamount)) AS money)), 1), '.00', '') ELSE '' END AS MT, CASE WHEN SUM(mcamount) > 0 THEN REPLACE(CONVERT(varchar(20),
               (CAST(abs(SUM(mcamount)) AS money)), 1), '.00', '') ELSE '' END AS MTT, dbo.tblAccounts.AccountNumber, dbo.tblAccounts.AccountName, CASE WHEN LEN(tblAccounts.accountnumber)
               = 1 THEN 1 ELSE CASE WHEN LEN(tblAccounts.accountnumber) <> 1 AND accounttype = 'رئيسي' THEN 2 ELSE 3 END END AS levels,
    CASE WHEN COUNT_BIG([vewMain].[BranchID])=COUNT_BIG(*) AND MIN([vewMain].[BranchID])=MAX([vewMain].[BranchID]) THEN MIN([vewMain].[BranchID]) END AS [BranchID]
FROM  dbo.tblAccounts LEFT OUTER JOIN
               dbo.vewMain ON dbo.vewMain.AccountID = dbo.tblAccounts.ID AND dbo.PetroXCanReadOperation(dbo.vewMain.BranchID)=1
AND (
    dbo.PetroXCurrentBranchID() IS NULL OR dbo.PetroXCurrentBranchID()<>1 OR @Branches IS NULL
    OR EXISTS (SELECT 1 FROM @Branches.nodes('/branches/branch') AS scope(item)
        WHERE scope.item.value('(./text())[1]','bigint')=dbo.vewMain.BranchID)
)
GROUP BY dbo.tblAccounts.AccountName, dbo.tblAccounts.AccountNumber, dbo.tblAccounts.AccountType
) AS projection
LEFT JOIN dbo.tblBranches AS branch ON branch.ID=projection.BranchID
);
GO

ALTER VIEW dbo.viewExchangeDeff
AS
SELECT * FROM dbo.PetroXSelected_viewExchangeDeff(NULL);
GO

ALTER VIEW dbo.ViewDeffrent
AS
SELECT * FROM dbo.PetroXSelected_ViewDeffrent(NULL);
GO

ALTER VIEW dbo.viewTrialBalanc
AS
SELECT * FROM dbo.PetroXSelected_viewTrialBalanc(NULL);
GO
