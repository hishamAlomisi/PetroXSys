using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using dataAcess;
using Station_System.Properties;
using dataAcess.Properties;

namespace Station_System.BL
{
	internal class salsePoints_databaseTables
	{
		public string viewTrialBalanc()
		{
			return "CREATE VIEW viewTrialBalanc AS SELECT CASE WHEN abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount < 0 THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20), \r\n               (CAST(abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount < 0 THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M1, \r\n               CASE WHEN abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount > 0 THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20), \r\n               (CAST(abs(SUM(CASE WHEN doctype LIKE '%افتتاحي%' AND mcamount > 0 THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M2, \r\n               CASE WHEN abs(SUM(CASE WHEN mcamount < 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20), \r\n               (CAST(abs(SUM(CASE WHEN mcamount < 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M3, \r\n               CASE WHEN abs(SUM(CASE WHEN mcamount > 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) <> 0 THEN REPLACE(CONVERT(varchar(20), \r\n               (CAST(abs(SUM(CASE WHEN mcamount > 0 AND doctype NOT LIKE '%افتتاحي%' THEN mcamount ELSE 0 END)) AS money)), 1), '.00', '') ELSE '' END AS M4, CASE WHEN SUM(mcamount) \r\n               < 0 THEN REPLACE(CONVERT(varchar(20), (CAST(abs(SUM(mcamount)) AS money)), 1), '.00', '') ELSE '' END AS MT, CASE WHEN SUM(mcamount) > 0 THEN REPLACE(CONVERT(varchar(20), \r\n               (CAST(abs(SUM(mcamount)) AS money)), 1), '.00', '') ELSE '' END AS MTT, dbo.tblAccounts.AccountNumber, dbo.tblAccounts.AccountName, CASE WHEN LEN(tblAccounts.accountnumber) \r\n               = 1 THEN 1 ELSE CASE WHEN LEN(tblAccounts.accountnumber) <> 1 AND accounttype = 'رئيسي' THEN 2 ELSE 3 END END AS levels\r\nFROM  dbo.tblAccounts LEFT OUTER JOIN\r\n               dbo.vewMain ON dbo.vewMain.AccountID = dbo.tblAccounts.ID\r\nGROUP BY dbo.tblAccounts.AccountName, dbo.tblAccounts.AccountNumber, dbo.tblAccounts.AccountType";
		}

		public string pro1(string currency, string thedate, string account)
		{
			// Run on the report connection so the procedure can use its branch selection.
			return @"SET NOCOUNT ON;
CREATE TABLE #PetroXProfessor
(
    parentID varchar(100),
    thed datetime,
    docType varchar(100) COLLATE Arabic_CI_AI,
    docid varchar(100),
    accountname varchar(100) COLLATE Arabic_CI_AI,
    accountnumber varchar(100) COLLATE Arabic_CI_AI,
    maden float,
    daen float,
    currency varchar(100) COLLATE Arabic_CI_AI,
    currencyid varchar(100),
    AccountID varchar(100),
    thenumber varchar(100)
);

INSERT INTO #PetroXProfessor EXEC dbo.proc_Professor;

" + ProfessorResult("#PetroXProfessor", currency, thedate, account);
		}

		private const string ProfessorMetadata = @"
SELECT OBJECT_DEFINITION(OBJECT_ID(N'dbo.proc_Professor',N'P')) AS ProcedureText,
    CASE WHEN HAS_PERMS_BY_NAME(N'dbo.proc_Professor',N'OBJECT',N'EXECUTE')=1
          AND HAS_PERMS_BY_NAME(N'dbo.vewMain',N'OBJECT',N'SELECT')=1
          AND HAS_PERMS_BY_NAME(N'dbo.tblCurrencies',N'OBJECT',N'SELECT')=1
          AND EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.vewMain',N'V')
                      AND name=N'parentID' AND system_type_id IN (48,52,56,127))
        THEN 1 ELSE 0 END AS CanReadSources,
    CASE WHEN HAS_PERMS_BY_NAME(N'dbo.PetroXCurrentBranchID',N'OBJECT',N'EXECUTE')=1
          AND HAS_PERMS_BY_NAME(N'dbo.PetroXCanReadOperation',N'OBJECT',N'EXECUTE')=1
        THEN 1 ELSE 0 END AS CanReadBranches;";

		internal DataTable ReadProfessor(FinancialReportReadSession session, string currency, string date, string account)
		{
			using DataTable metadata = session.GetTable(ProfessorMetadata);
			DataRow source = metadata.Rows[0];
			string query = null;
			if ((int)source["CanReadSources"] == 1 && source["ProcedureText"] is string definition)
				query = BuildProfessorBatch(definition, (int)source["CanReadBranches"] == 1, currency, date, account);
			return session.GetTable(query ?? pro1(currency, date, account));
		}

		// Fingerprints for proc_Professor() below and Maintenance/002-branch-data.sql.
		private const string LegacyProfessor = "0CFCDF11E296CEC919DD8567A1EEA683CA460AE3FF0F2ABC817EF8B427B113CE";
		private const string ScopedProfessor = "7DBE1F8475FE4B30BABFC44C372D401C42D3CFA5F6C3B191DB1329739A14CFE8";
		private const RegexOptions ProfessorSqlOptions = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;

		private static string ProfessorFingerprint(string definition)
		{
			string body = Regex.Replace(definition.Trim(), @"^(?:CREATE(?:\s+OR\s+ALTER)?|ALTER)\s+PROC(?:EDURE)?\s+", "", ProfessorSqlOptions);
			body = Regex.Replace(body, @"'(?:''|[^'])*'|\s+", match => match.Value[0] == '\'' ? match.Value : " ")
				.Trim().TrimEnd(';').TrimEnd();
			using var sha = SHA256.Create();
			return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(body))).Replace("-", "");
		}

		private static string BuildProfessorBatch(string definition, bool canReadBranches, string currency, string date, string account)
		{
			string fingerprint = ProfessorFingerprint(definition);
			bool scoped = fingerprint == ScopedProfessor;
			if (scoped ? !canReadBranches : fingerprint != LegacyProfessor) return null;

			var schema = Regex.Match(definition, @"\bCREATE\s+TABLE\s+#Test\b", ProfessorSqlOptions);
			var inserts = Regex.Matches(definition, @"\bINSERT\s+INTO\s+#Test\s+SELECT\b", ProfessorSqlOptions);
			var result = Regex.Match(definition, @"\bSELECT\s+\*\s+FROM\s+#Test\s+END;?\s*$", ProfessorSqlOptions);
			if (!schema.Success || inserts.Count != 2 || !result.Success) return null;

			string branches = scoped ? Regex.Match(definition,
				@"\bDECLARE\s+@PetroXSelectedBranches\s+TABLE\b.*?FROM\s+#PetroXSelectedBranches\s*;",
				ProfessorSqlOptions | RegexOptions.Singleline).Value : "";
			if (scoped && branches.Length == 0) return null;

			string table = definition.Substring(schema.Index, inserts[0].Index - schema.Index).TrimEnd();
			string ranked = definition.Substring(inserts[0].Index, inserts[1].Index - inserts[0].Index).TrimEnd();
			string summaries = definition.Substring(inserts[1].Index, result.Index - inserts[1].Index).TrimEnd();
			var summarySource = Regex.Match(summaries, @"\bFROM\s+dbo\.vewMain\b", ProfessorSqlOptions);
			if (!summarySource.Success) return null;
			summaries = summaries.Insert(summarySource.Index + summarySource.Length,
				"\nJOIN #PetroXProfessorParents AS qualified ON qualified.ParentKey = dbo.vewMain.parentID");
			summaries = Regex.Replace(summaries, @"\bFROM\s+tblCurrencies\b", "from dbo.tblCurrencies", ProfessorSqlOptions);

			// Keep the procedure's detail ranking, which also controls currency-only document selection.
			// Any summary that can qualify a parent uses a date present on one of its detail rows.
			return "SET NOCOUNT ON;\n" + branches + "\n" + table + ";\n" + ranked + @";
CREATE TABLE #PetroXProfessorParents (ParentKey bigint NOT NULL PRIMARY KEY);
INSERT INTO #PetroXProfessorParents (ParentKey)
SELECT DISTINCT CONVERT(bigint,parentID)
FROM #Test
WHERE parentID IS NOT NULL " + date + ";\n" + summaries + ";\n" + ProfessorResult("#Test", currency, date, account) +
				"\nDROP TABLE #PetroXProfessorParents;";
		}

		private static string ProfessorResult(string table, string currency, string date, string account)
		{
			string accountFilter = account == "" ? "thenumber in('1','775288883')" : "accountID<>0 " + account;
			return @"select case when thenumber='1' and parentID<>'775288883' then parentID else '' end as [رقم القيد],
case when thenumber='1' then convert(varchar,thed,103) else '' end as [التاريخ],
case when thenumber='1' then docType else '' end as [نوع المستند],
case when thenumber='1' then docid else '' end as [رقم المستند],
case when accountname in('-','+') then 'الاجمالي بالعملة المحلية' else accountname end as [اسم الحساب],
accountnumber as [رقم الحساب],
case when maden<>'0' then REPLACE(CONVERT(varchar(20),(CAST(maden AS money)), 1), '.00', '') else '' end as [مدين],
case when daen<>'0' then REPLACE(CONVERT(varchar(20),(CAST(daen AS money)), 1), '.00', '') else '' end as [دائن],
currency as [العملة],
currencyid,
case when accountname='-' then '-' when thenumber='775288883' then '+' else convert(varchar,AccountID) end as accountid,
thenumber
from " + table + @"
where parentID in
(
    select parentID from " + table + @"
    where " + accountFilter + " " + currency + date + @"
)
order by parentID,thenumber,currencyid;

DROP TABLE " + table + ";";
		}

		public string proc_Professor()
		{
			return "create procedure [dbo].[proc_Professor]\r\nas\r\ndeclare\r\n@test varchar(150),@test2 varchar(150),\r\n@test3 varchar(150)\r\nbegin\r\ncreate table #Test\r\n(   \r\n    parentID varchar(100),\r\n    thed datetime,\r\n    docType varchar(100) COLLATE Arabic_CI_AI,\r\n    docid varchar(100),\r\n  accountname varchar(100) COLLATE Arabic_CI_AI,\r\n  accountnumber varchar(100) COLLATE Arabic_CI_AI,\r\n   maden float,\r\n   daen float,\r\n    currency varchar(100) COLLATE Arabic_CI_AI,\r\n      currencyid varchar(100),\r\n        AccountID varchar(100),\r\n          thenumber varchar(100),\r\n         \r\n)\r\n\r\n\r\ninsert into #Test SELECT convert(varchar(100),parentID) as parentID,thed as thed\r\n, convert(varchar(100),docType) as docType,\r\ndocid as docid\r\n,convert(varchar(100), accountname) as accountname\r\n, convert(varchar(100),accountnumber) as accountnumber\r\n, convert(float,case when amount<0 then abs(amount) else 0 end) as maden, \r\n convert(float,case when amount>0 then abs(amount) else 0 end) as daen, \r\nconvert(varchar(100),currency) as currency,\r\nconvert(varchar(100),currencyid) currencyid,convert(varchar(100),AccountID) AccountID,\r\nROW_NUMBER() OVER(PARTITION BY parentID ORDER BY parentID,docid DESC) \r\n  as thenumber\r\nFROM  dbo.vewMain v1\r\n order by parentID asc,currencyid desc\r\ninsert into #Test SELECT convert(varchar(100),parentID) as parentID,thed as thed\r\n,'' as docType,docid as docid\r\n,'-' as accountname\r\n,'' as accountnumber\r\n, convert(float,sum(case when amount<0 then abs(MCamount) else 0 end)) as maden, \r\n convert(float,sum(case when amount>0 then abs(MCamount) else 0 end)) as daen, \r\n(select currencyName from tblCurrencies where ID=1) as currency,\r\n '1' as currencyid,'' AccountID,\r\nCOUNT(docid)+'1'+ROW_NUMBER() OVER(PARTITION BY parentID ORDER BY parentID,docid DESC) as thenumber\r\nFROM  dbo.vewMain\r\ngroup by parentID,docid,thed\r\n\r\n \r\n\r\n \r\n select * from #Test\r\n \r\n\r\n  \r\n end\r\n \r\n";
		}

		public string tbl_PermissionsGroup()
		{
			return "CREATE TABLE [dbo].[tbl_PermissionsGroup]\r\n                ([id] [bigint] IDENTITY(1,1) NOT FOR REPLICATION NOT NULL,\r\n                [groupName] [varchar](500) NOT NULL,\r\n [Notes] [varchar](500) NULL,\r\n [UserID] [bigint] NULL,\r\n [EnterTime] [varchar](100) NULL,\r\n CONSTRAINT [PK_tbl_PermissionsGroup] PRIMARY KEY CLUSTERED \r\n(\r\n\t[id] ASC\r\n)ON [PRIMARY]) ON [PRIMARY];  \r\n\r\ninsert into tbl_PermissionsGroup (groupName,Notes,UserID,EnterTime) values('مدراء النظام','',(select case when (select id from tblUsers where UserName like '%مدير النظام%')<>'' then (select id from tblUsers where UserName like '%مدير النظام%') else 3 end) ,'" + BusinessDate.SqlTimestamp(DateTime.Now) + "');\r\ninsert into tbl_PermissionsGroup (groupName,Notes,UserID,EnterTime) values('مجموعة الحسابات','',(select case when (select id from tblUsers where UserName like '%مدير النظام%')<>'' then (select id from tblUsers where UserName like '%مدير النظام%') else 3 end) ,'" + BusinessDate.SqlTimestamp(DateTime.Now) + "');\r\ninsert into tbl_PermissionsGroup (groupName,Notes,UserID,EnterTime) values('مجموعة الصناديق','',(select case when (select id from tblUsers where UserName like '%مدير النظام%')<>'' then (select id from tblUsers where UserName like '%مدير النظام%') else 3 end) ,'" + BusinessDate.SqlTimestamp(DateTime.Now) + "');\r\n\r\nCREATE TABLE [dbo].[tbl_PermissionsGroup_users]\r\n                ([id] [bigint] IDENTITY(1,1) NOT FOR REPLICATION NOT NULL,\r\n                [groupID] bigint NOT NULL,\r\n                [userID] bigint NOT NULL,\r\n CONSTRAINT [PK_tbl_PermissionsGroup_users] PRIMARY KEY CLUSTERED \r\n(\r\n\t[id] ASC\r\n)ON [PRIMARY]) ON [PRIMARY];\r\n\r\ninsert into tbl_PermissionsGroup_users (groupID,userID)\r\nselect 1 as groupID,tblUsers.id as userID from tblUsers\r\n\r\n";
		}

		public string sp_AddSellbuycurrency2()
		{
			return @"CREATE PROCEDURE [dbo].[sp_AddSellbuycurrency2]
@thedate varchar(50),@notes varchar(200),@user_id bigint,@deb bigint,@entertime varchar(50),@theyear varchar(20)
,@amount float,@cu_id1 bigint,@cu_id2 bigint,@total_amount float,@cash_customer varchar(50),@price  float
,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@insert_type varchar(50),
@Notes2 varchar(500),@DeffID varchar(50)



AS
declare
 @ent_id bigint,
@doc_id bigint,
@mac_amount float,

@MA_amount float,
@mac_acmount2 float

begin


if @insert_type='buy'
begin

set @mac_amount=convert(float,(select convert(float,tblcurrencies.exchangeprice)  from tblcurrencies where tblcurrencies.id=@cu_id1))
set @MA_amount=@mac_amount*@amount
set @mac_acmount2=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id2))



insert into tblbuycurrencies (TheNumber,SourceAmount,SourceCurrencyID,accountnumber,SourcePay,TargetAmount,TargetCurrencyID,TheDate,Notes,CashCustomerName,Price,UserID,Prints,EnterTime,EntryID,TestState,Purpose,Source,TheYear) values(0,@amount,@cu_id1,@acco_id,'نقد',@total_amount,@cu_id2,@thedate,@notes,@cash_customer,@price,@user_id,'null',@entertime,0,'قيد المراجعة'
,@prop,@source,@theyear)
set @doc_id=(select Top 1  tblbuycurrencies.id  from tblbuycurrencies ORDER BY tblbuycurrencies. id DESC)

insert into   tblEntries (EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear) values (@doc_id+1,@doc_id+2,'شراء عملة',@doc_id,convert(datetime,@thedate),@notes,@user_id,@deb,'null',@entertime,@theyear )
set @ent_id=(select Top 1 tblEntries.id  from tblEntries where doctype='شراء عملة'  ORDER BY tblEntries. id DESC)

update tblbuycurrencies set thenumber=@doc_id+2,entryid=@ent_id where tblbuycurrencies.id=@doc_id;


insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@ent_id,-(convert(float,@amount)),@cu_id1,-@MA_amount,@acco_id,@Notes2,1,@user_id,@entertime)


insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@ent_id,convert(float,@total_amount),@cu_id2,convert(float,(@total_amount*@mac_acmount2)),@acco_id,'قيمة '+@Notes2,1,@user_id,@entertime)

if((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2))<>0)
begin

insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@ent_id,Round((convert(float,(@mac_amount*@amount))-(convert(float,(@total_amount*@mac_acmount2)))),3),1,Round((convert(float,(@mac_amount*@amount))-(convert(float,(@total_amount*@mac_acmount2)))),3),@DeffID,@Notes2 + ' من حـ/' +@acco_name ,1,@user_id,@entertime)
end
end
else if @insert_type='sell'
begin


set @mac_acmount2=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id2))
set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1))



insert into tblSellCurrencies (TheNumber,SourceAmount,SourceCurrencyID,accountnumber,SourcePay,TargetAmount,TargetCurrencyID,TheDate,Notes,CashCustomerName,Price,UserID,Prints,EnterTime,EntryID,TestState,Purpose,Source,TheYear) values(0,@amount,@cu_id1,@acco_id,' نقدا ',@total_amount,@cu_id2,@thedate,@notes,@cash_customer,@price,@user_id,'null',@entertime,0,'قيد المراجعة'
,@prop,@source,@theyear)

set @doc_id=(select Top 1  tblSellCurrencies.id  from tblSellCurrencies ORDER BY tblSellCurrencies. id DESC)

insert into   tblEntries (EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear) values (@doc_id+1,@doc_id+1,'بيع عملة',@doc_id,@thedate,@notes,@user_id,@deb,'null',@entertime,@theyear )

set @ent_id=(select Top 1 tblEntries.id  from tblEntries where doctype='بيع عملة'  ORDER BY tblEntries. id DESC)

update tblSellCurrencies set thenumber=@doc_id+1,entryid=@ent_id where tblSellCurrencies.id=@doc_id


insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@ent_id,convert(float,@amount),@cu_id1, convert(float,(@mac_amount*@amount)),@acco_id,@Notes2,1,@user_id,@entertime)

insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@ent_id,-convert(float,@total_amount),@cu_id2,-convert(float,(@total_amount*@mac_acmount2)),@acco_id,'قيمة '+@Notes2,1,@user_id,@entertime)
if((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))<>0)
begin
insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@ent_id,round((convert(float,(@total_amount*@mac_acmount2))-convert(float,(@mac_amount*@amount))),3),1,Round((convert(float,(@total_amount*@mac_acmount2))-convert(float,(@mac_amount*@amount))),3),@DeffID,@Notes2+ ' الى حـ/' +@acco_name ,1,@user_id,@entertime)
end

end
END";
		}

		public string sp_EditSellBuyCurrency2()
		{
			return "\r\nCREATE PROCEDURE [dbo].[sp_EditSellBuyCurrency2] \r\n@thedate varchar(50),@notes varchar(200),@user_id bigint,@entertime varchar(50),@deb varchar(20)\r\n,@amount float,@cu_id1 bigint,@cu_id2 bigint,@cash_customer varchar(50),@price float\r\n,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@entry_id varchar(50),@theyear varchar(20),\r\n@total_amount float,@insert_type varchar(50),@notes2 varchar(500),@DeffID varchar(50)\r\n\r\n\r\nAS\r\ndeclare\r\n@currency_name2 varchar(50),\r\n@mac_amount float,\r\n@mac_acmount2 float,\r\n@currency_name varchar(50)\r\nbegin \r\nbegin\r\n\r\n\r\n\r\nif  exists (Select MCAmount/Amount as ExchangePrice from tblEntriesDetails where  currencyID=@cu_id1  and parentID=@entry_id and accountID not in(@DeffID))\r\nbegin\r\nset @mac_amount=convert(float,(Select MCAmount/Amount as ExchangePrice from tblEntriesDetails where  currencyID=@cu_id1  and parentID=@entry_id and accountID not in(@DeffID)))\r\nend\r\nelse\r\nbegin\r\nset @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1))\r\n\r\nend\r\nif  exists (Select MCAmount/Amount as ExchangePrice from tblEntriesDetails where  currencyID=@cu_id2  and parentID=@entry_id and accountID not in(@DeffID))\r\nbegin\r\nset @mac_acmount2=convert(float,(Select MCAmount/Amount as ExchangePrice from tblEntriesDetails where currencyID=@cu_id2  and parentID=@entry_id and accountID not in(@DeffID)))\r\nend\r\nelse\r\nbegin\r\nset @mac_acmount2=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id2))\r\n\r\nend\r\nend\r\n\r\nbegin\r\nupdate tblEntries set thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime,debited=@deb where tblEntries.id=@entry_id\r\nif @insert_type='buy'\r\nbegin\r\nupdate tblbuycurrencies set sourceamount=@amount,sourcecurrencyid=@cu_id1,accountnumber=@acco_id\r\n,targetamount=@total_amount,targetcurrencyid=@cu_id2,thedate=@thedate,notes=@notes,cashcustomername=@cash_customer\r\n,price=@price,entertime=@entertime,purpose=@prop,source=@source where tblbuycurrencies.entryid=@entry_id\r\n\r\ndelete from tblEntriesDetails where tblEntriesDetails.parentid=@entry_id\r\n\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@entry_id,-(convert(float,@amount)),@cu_id1,-(convert(float,@mac_amount)*convert(float,@amount)),@acco_id,@notes2,1,@user_id,@entertime)\r\n\r\n\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@entry_id,convert(float,@total_amount),@cu_id2,convert(float,@total_amount)*convert(float,@mac_acmount2),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime)\r\n\r\nif((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2))<>0)\r\nbegin\r\n\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@entry_id,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),1,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),@DeffID,@notes2 + ' من حـ/' +@acco_name ,1,@user_id,@entertime)\r\nend\r\nend\r\nelse if @insert_type='sell'\r\nbegin\r\nupdate tblSellCurrencies set sourceamount=@amount,sourcecurrencyid=@cu_id1,accountnumber=@acco_id\r\n,targetamount=@total_amount,targetcurrencyid=@cu_id2,thedate=@thedate,notes=@notes,cashcustomername=@cash_customer\r\n,price=@price,entertime=@entertime,purpose=@prop,source=@source where tblSellCurrencies.entryid=@entry_id\r\n\r\ndelete from tblEntriesDetails where tblEntriesDetails.parentid=@entry_id\r\n\r\n\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@entry_id,convert(float,@amount),@cu_id1, (convert(float,@mac_amount)*convert(float,@amount)),@acco_id,@notes2,1,@user_id,@entertime)\r\n\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@entry_id,-convert(float,@total_amount),@cu_id2,-(convert(float,@total_amount)*convert(float,@mac_acmount2)),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime)\r\nif((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))<>0)\r\nbegin\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@entry_id,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),1,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),@DeffID,@notes2+ ' الى حـ/' +@acco_name ,1,@user_id,@entertime)\r\nend\r\nend\r\nend\r\nend";
		}

		public string vewUsers()
		{
			return " CREATE VIEW dbo.vewUsers AS\r\n                SELECT dbo.tblUsers.ID, dbo.tblUsers.UserName AS[اسم المستخدم],case when tblUserGroup_UserGroupID.UserGroupName='مدراء النظام' then 'المركز الرئيسي' else tblUserGroup_UserGroupID.UserGroupName end AS[الفرع], g.groupName as [مجموعة الصلاحيات],\r\n dbo.tblUsers.UserState AS[حالة المستخدم], dbo.tblUsers.Notes AS ملاحظات, \r\n               tblUsers_1.UserName AS المستخدم, dbo.tblUsers.EnterTime AS[وقت الإدخال], gu.id as gu_id\r\nFROM tbl_PermissionsGroup g,tbl_PermissionsGroup_users gu, dbo.tblUsers INNER JOIN\r\n               dbo.tblUserGroup AS tblUserGroup_UserGroupID ON dbo.tblUsers.UserGroupID = tblUserGroup_UserGroupID.ID LEFT OUTER JOIN\r\n               dbo.tblUsers AS tblUsers_1 ON dbo.tblUsers.UserID = tblUsers_1.ID\r\n\r\nWHERE g.id = gu.groupID and tblUsers.id = gu.userID and(dbo.tblUsers.UserID <> 0)\r\n                ";
		}

	}
}
