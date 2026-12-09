-- Apply branch ownership checks and preserve the journal header branch on detail rows.
-- Maintenance/002-branch-data.sql retains the bytes already recorded in installed databases.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[adddocumentsfounds]
@user_id bigint,
@found_id bigint,
@document varchar(50),
@notes varchar(max),
@enter_time varchar(50),
@userid bigint,
@processtype varchar(20),
@docid bigint

as

DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch>1 AND (
    (@processtype IN ('update','del') AND EXISTS (SELECT 1 FROM dbo.tblDocumentsFunds WHERE ID=@docid AND BranchID NOT IN (1,@PetroXBranch)))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

if(@processtype='insert')
begin
 insert into tbldocumentsfunds ([DocumentType],[AccountID],[TheUserID],[Notes],[UserID],[EnterTime]) values(@document,@found_id,@user_id,@notes,@userid,@enter_time)
end
else if(@processtype='update')
begin
update tbldocumentsfunds set documenttype=@document,accountid=@found_id,theuserid=@user_id,notes=@notes,userid=@userid,entertime=@enter_time
where id=@docid
end
else if(@processtype='del')
begin
delete from tbldocumentsfunds where id=@docid
end;
GO

SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE [dbo].[EditAccount]
@father_id bigint,@acco_name varchar(150),@acco_number varchar(100),@acco_type varchar(50),@acco_ref varchar(50),@enter_time varchar(50),
@user_id bigint,
@acco_id bigint


AS
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch>1 AND (
    EXISTS (SELECT 1 FROM dbo.tblAccounts WHERE ID=@acco_id AND System<>1 AND BranchID NOT IN (1,@PetroXBranch))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

begin

if(@acco_number='775288883')
begin
update  tblAccounts set accountname=@acco_name,accountreference=@acco_ref,entertime=@enter_time,userid=@user_id
where tblAccounts.id=@acco_id  and tblaccounts.system<>1
end
else
begin
update  tblAccounts set FatherNumber=@father_id,accountname=@acco_name,accountnumber=@acco_number,accounttype=@acco_type,accountreference=@acco_ref,entertime=@enter_time,userid=@user_id
where tblAccounts.id=@acco_id  and tblaccounts.system<>1
end
end;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[sp_addfundinventory]
@thedate varchar(20),@notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20)
,@amount float,@currency_id bigint,@to_acco_id bigint,@to_acco_name varchar(100),@from_acco_id bigint,@from_acco_name varchar(100),@insert_type varchar(50)
,@entry_id bigint,@invent_amount float,@deff float
as
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    (@insert_type='update' AND (EXISTS (SELECT 1 FROM dbo.tblEntries WHERE ID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)) OR EXISTS (SELECT 1 FROM dbo.tblFundsInventory WHERE EntryID=@entry_id AND BranchID NOT IN (1,@PetroXBranch))))
    OR (@insert_type='update' AND EXISTS (SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

declare
 @ent_id bigint,
@doc_id bigint
,@mac_amount float
begin
set @mac_amount= convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@currency_id))
if @insert_type='insert'
begin
insert into tblfundsinventory ([TheNumber],[TheDate],[FundAccountID],[CurrencyID],[Amount],[Inventory],[Difference],[Notes],[UserID],[EnterTime],[EntryID],[InventoryAccountID],[TheYear]) values(0,@thedate,@from_acco_id,@currency_id,@amount,@invent_amount,@deff,@notes,@user_id,@entertime,0
,@to_acco_id,@theyear)
set @doc_id=CONVERT(bigint,SCOPE_IDENTITY())


insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+1,'جرد الصندوق',@doc_id,@thedate,@notes,@user_id,0,'null',@entertime,@theyear )
set @ent_id=CONVERT(bigint,SCOPE_IDENTITY())
update tblfundsinventory set thenumber=@doc_id+1,entryid=@ent_id where tblfundsinventory.id=@doc_id
end
else if @insert_type='update'
begin
set @ent_id=@entry_id


update  tblfundsinventory set thedate=@thedate,fundaccountid=@from_acco_id,currencyid=@currency_id,
amount=@amount,inventory=@invent_amount,difference=@deff
,notes=@notes,userid=@user_id,inventoryaccountid=@to_acco_id,theyear=@theyear where entryid=@entry_id
delete from tblentriesdetails where parentid=@entry_id
end


if @amount<0
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,(convert(float,@deff)),@currency_id,(convert(float,@mac_amount)*convert(float,@deff)),@from_acco_id,' فارق الجرد '+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,-(convert(float,@deff)),@currency_id,-(convert(float,@mac_amount)*convert(float,@deff)),@to_acco_id,'فارق الجرد '+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end
else
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,(convert(float,@deff)),@currency_id,(convert(float,@mac_amount)*convert(float,@deff)),@to_acco_id,' فارق الجرد '+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,-(convert(float,@deff)),@currency_id,-(convert(float,@mac_amount)*convert(float,@deff)),@from_acco_id,'فارق الجرد '+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end
end;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[sp_addmixtise]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20),@total_amount  float
,@amount float,@currency_id bigint,@acco_id bigint,@acco_name varchar(100),@insert_type varchar(50)
,@entry_id bigint,@process_type varchar(50)


as

DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    EXISTS (SELECT 1 FROM dbo.tblEntries WHERE ID=@entry_id AND BranchID NOT IN (1,@PetroXBranch))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

declare
@doc_id bigint
begin

if @insert_type='insert'
begin
if exists (select * from tblentries where tblentries.id=@entry_id)
begin
if(convert(float,@total_amount)<0)
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,round(convert(float,@amount),3),@currency_id, round(convert(float,@total_amount),3),@acco_id,'علـــــيكم الى حساب /  ' +@acco_name+' // '+@notes,0,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end

else
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,round(convert(float,@amount),3),@currency_id,round(convert(float,@total_amount),3),@acco_id,'لـــــكم من حساب /  ' +@acco_name+' // '+@notes,0,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end
end
end
else if @insert_type='deff'
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,round(convert(float,@amount),3),@currency_id,round(convert(float,@total_amount),3),@acco_id,@notes,0,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end
end;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[sp_AddReciveFound]   @thedate varchar(20),
 @notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20)
  ,@amount float,@currency_id bigint,@to_acco_id bigint,@to_acco_name varchar(100)
  ,@from_acco_id bigint,@from_acco_name varchar(100),@insert_type varchar(50)
  ,@entry_id bigint,@monawalat varchar(2000)      as  DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    (@insert_type='update' AND (EXISTS (SELECT 1 FROM dbo.tblEntries WHERE ID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)) OR EXISTS (SELECT 1 FROM dbo.tblReceiving WHERE EntryID=@entry_id AND BranchID NOT IN (1,@PetroXBranch))))
    OR (@insert_type='update' AND EXISTS (SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

declare   @ent_id bigint,
   @doc_id bigint  ,@mac_amount float
    begin  set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@currency_id))
     if @insert_type='insert'   begin
        insert into tblreceiving ([TheNumber],[ThePay],[PayAmount],[PayCurrencyID],[AccountAmount],[AccountCurrencyID],[ToAccountID],[TheDate],[Notes],[Monawalat],[FromAccountID],[ChequeNumber],[ChequeDate],[ChequeBank],[UserID],[Prints],[EnterTime],[EntryID],[TheYear]) values(0,'نقداً',@amount,@currency_id,@amount,@currency_id,@to_acco_id,convert(varchar,@thedate),N''+@notes+'',@monawalat,@from_acco_id,' ',' ',' ',@user_id,0,@entertime,0  ,@theyear)    set @doc_id=CONVERT(bigint,SCOPE_IDENTITY())    insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+1,'قبض عملاء ',@doc_id,@thedate,N''+@notes+'',@user_id,1,'null',@entertime,@theyear )
          set @ent_id=CONVERT(bigint,SCOPE_IDENTITY())    update tblreceiving set thenumber=@doc_id+1,entryid=@ent_id where tblreceiving.id=@doc_id      insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,convert(float,@amount),@currency_id,(convert(float,@mac_amount)*convert(float,@amount)),@to_acco_id,'من حساب '+@from_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,-(convert(float,@amount)),@currency_id,-(convert(float,@mac_amount)*convert(float,@amount)),@from_acco_id,' الى حساب    /  ' +@to_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))      end  else if @insert_type='update'  begin    update tblentries set thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime where tblentries.id=@entry_id    update tblreceiving set monawalat=@monawalat, accountamount=@amount,accountcurrencyid=@currency_id, payamount=@amount,paycurrencyid=@currency_id,fromaccountid=@from_acco_id,toaccountid=@to_acco_id,thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime,theyear=@theyear where tblreceiving.entryid=@entry_id  delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,convert(float,@amount),@currency_id,(convert(float,@mac_amount)*convert(float,@amount)),@to_acco_id,'من حساب '+@from_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,-(convert(float,@amount)),@currency_id,-(convert(float,@mac_amount)*convert(float,@amount)),@from_acco_id,' الى حساب    /  ' +@to_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))        end  end;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[sp_addsellbuycurrency2]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@deb bigint,@entertime varchar(50),@theyear varchar(20)
,@amount float,@cu_id1 bigint,@cu_id2 bigint,@total_amount float,@cash_customer varchar(50),@price  float
,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@insert_type varchar(50),
@notes2 varchar(max),@deffid varchar(50)



as
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;

declare
 @ent_id bigint,
@doc_id bigint,
@mac_amount float,

@ma_amount float,
@mac_acmount2 float

begin


if @insert_type='buy'
begin

set @mac_amount=convert(float,(select convert(float,tblcurrencies.exchangeprice)  from tblcurrencies where tblcurrencies.id=@cu_id1))
set @ma_amount=@mac_amount*@amount
set @mac_acmount2=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id2))



insert into tblbuycurrencies ([TheNumber],[SourceAmount],[SourceCurrencyID],[accountnumber],[SourcePay],[TargetAmount],[TargetCurrencyID],[TheDate],[Notes],[CashCustomerName],[Price],[UserID],[Prints],[EnterTime],[EntryID],[TestState],[Purpose],[Source],[TheYear]) values(0,@amount,@cu_id1,@acco_id,'نقد',@total_amount,@cu_id2,@thedate,@notes,@cash_customer,@price,@user_id,'null',@entertime,0,'قيد المراجعة'
,@prop,@source,@theyear)
set @doc_id=CONVERT(bigint,SCOPE_IDENTITY())

insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+2,'شراء عملة',@doc_id,convert(datetime,@thedate),@notes,@user_id,@deb,'null',@entertime,@theyear )
set @ent_id=CONVERT(bigint,SCOPE_IDENTITY())

update tblbuycurrencies set thenumber=@doc_id+2,entryid=@ent_id where tblbuycurrencies.id=@doc_id;


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,-(convert(float,@amount)),@cu_id1,-@ma_amount,@acco_id,@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,convert(float,@total_amount),@cu_id2,convert(float,(@total_amount*@mac_acmount2)),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

if((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2))<>0)
begin

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,round((convert(float,(@mac_amount*@amount))-(convert(float,(@total_amount*@mac_acmount2)))),3),1,round((convert(float,(@mac_amount*@amount))-(convert(float,(@total_amount*@mac_acmount2)))),3),@deffid,@notes2 + ' من حـ/' +@acco_name ,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end
end
else if @insert_type='sell'
begin


set @mac_acmount2=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id2))
set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1))



insert into tblsellcurrencies ([TheNumber],[SourceAmount],[SourceCurrencyID],[accountnumber],[SourcePay],[TargetAmount],[TargetCurrencyID],[TheDate],[Notes],[CashCustomerName],[Price],[UserID],[Prints],[EnterTime],[EntryID],[TestState],[Purpose],[Source],[TheYear]) values(0,@amount,@cu_id1,@acco_id,' نقدا ',@total_amount,@cu_id2,@thedate,@notes,@cash_customer,@price,@user_id,'null',@entertime,0,'قيد المراجعة'
,@prop,@source,@theyear)

set @doc_id=CONVERT(bigint,SCOPE_IDENTITY())

insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+1,'بيع عملة',@doc_id,@thedate,@notes,@user_id,@deb,'null',@entertime,@theyear )

set @ent_id=CONVERT(bigint,SCOPE_IDENTITY())

update tblsellcurrencies set thenumber=@doc_id+1,entryid=@ent_id where tblsellcurrencies.id=@doc_id


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,convert(float,@amount),@cu_id1, convert(float,(@mac_amount*@amount)),@acco_id,@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,-convert(float,@total_amount),@cu_id2,-convert(float,(@total_amount*@mac_acmount2)),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
if((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))<>0)
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,round((convert(float,(@total_amount*@mac_acmount2))-convert(float,(@mac_amount*@amount))),3),1,round((convert(float,(@total_amount*@mac_acmount2))-convert(float,(@mac_amount*@amount))),3),@deffid,@notes2+ ' الى حـ/' +@acco_name ,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end

end

END;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[sp_addsimpletise]
@thedate varchar(20),@notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20)
,@amount float,@currency_id bigint,@to_acco_id bigint,@to_acco_name varchar(100),@from_acco_id bigint,@from_acco_name varchar(100),@insert_type varchar(50)
,@entry_id bigint


as
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    (@insert_type='update' AND (EXISTS (SELECT 1 FROM dbo.tblEntries WHERE ID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)) OR EXISTS (SELECT 1 FROM dbo.tblSimpleTies WHERE EntryID=@entry_id AND BranchID NOT IN (1,@PetroXBranch))))
    OR (@insert_type='update' AND EXISTS (SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

declare
 @ent_id bigint,
@doc_id bigint
,@mac_amount float
,@mat varchar(2)
,@amountmin float
,@amountplus float
begin
set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@currency_id))
if @insert_type='insert'
begin


insert into tblsimpleties ([TheNumber],[Amount],[CurrencyID],[FromAccountID],[ToAccountID],[TheDate],[Notes],[UserID],[Prints],[EnterTime],[EntryID],[TheYear]) values(0,@amount,@currency_id,@from_acco_id,@to_acco_id,convert(varchar,@thedate),@notes,@user_id,'null',@entertime,0
,@theyear)

set @doc_id=CONVERT(bigint,SCOPE_IDENTITY())

insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+1,'قيد بسيط',@doc_id,@thedate,@notes,@user_id,1,'null',@entertime,@theyear )
set @ent_id=CONVERT(bigint,SCOPE_IDENTITY())

update tblsimpleties set thenumber=@doc_id+1,entryid=@ent_id where tblsimpleties.id=@doc_id

set @amountmin=convert(float,-(convert(float,@mac_amount)*convert(float,@amount)))
set @amountplus=convert(float,(convert(float,@mac_amount)*convert(float,@amount)))

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,convert(float,@amount),@currency_id,@amountplus,@to_acco_id,'لـــــكم من حساب /  ' +@from_acco_name+' // '+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,convert(float,-convert(float,@amount)),@currency_id,@amountmin,@from_acco_id,'عليــــكم الى حساب    /  ' +@to_acco_name+' // '+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))



end
else if @insert_type='update'
begin

update tblentries set thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime where tblentries.id=@entry_id

update tblsimpleties set amount=@amount,currencyid=@currency_id,fromaccountid=@from_acco_id,toaccountid=@to_acco_id,thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime,theyear=@theyear where tblsimpleties.entryid=@entry_id
delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id

set @amountmin=convert(float,-(convert(float,@mac_amount)*convert(float,@amount)))
set @amountplus=convert(float,(convert(float,@mac_amount)*convert(float,@amount)))

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,convert(float,@amount),@currency_id,@amountplus,@to_acco_id,'لـــــكم من حساب /  ' +@from_acco_name+' // '+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,convert(float,-convert(float,@amount)),@currency_id,@amountmin,@from_acco_id,'عليــــكم الى حساب    /  ' +@to_acco_name+' // '+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))



end
end;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[sp_AddSpeandingFound]
  @thedate varchar(20),@notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20)
  ,@amount float,@currency_id bigint,@to_acco_id bigint,@to_acco_name varchar(100),@from_acco_id bigint,
  @from_acco_name varchar(100),@insert_type varchar(50)  ,@entry_id bigint,@monawalat varchar(2000)
    as  DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    (@insert_type='update' AND (EXISTS (SELECT 1 FROM dbo.tblEntries WHERE ID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)) OR EXISTS (SELECT 1 FROM dbo.tblSpending WHERE EntryID=@entry_id AND BranchID NOT IN (1,@PetroXBranch))))
    OR (@insert_type='update' AND EXISTS (SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

declare   @ent_id bigint,  @doc_id bigint  ,@mac_amount float  begin
     set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@currency_id))
     if @insert_type='insert'   begin
        insert into tblspending ([TheNumber],[ThePay],[PayAmount],[PayCurrencyID],[AccountAmount],[AccountCurrencyID],[FromAccountID],[TheDate],[Notes],[Monawalat],[ToAccountID],[ChequeNumber],[ChequeDate],[ChequeBank],[UserID],[Prints],[EnterTime],[EntryID],[TheYear]) values(0,'نقداً',@amount,@currency_id,@amount,@currency_id,@from_acco_id,convert(varchar,@thedate),N''+@notes+'',@monawalat,@to_acco_id,' ',' ',' ',@user_id,0,@entertime,0  ,@theyear)    set @doc_id=CONVERT(bigint,SCOPE_IDENTITY())
         insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@doc_id+1,@doc_id+1,'صرف عملاء ',@doc_id,@thedate,N''+@notes+'',@user_id,1,'null',@entertime,@theyear )
          set @ent_id=CONVERT(bigint,SCOPE_IDENTITY())
             update tblspending set thenumber=@doc_id+1,entryid=@ent_id where tblspending.id=@doc_id    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,convert(float,@amount),@currency_id,(convert(float,@mac_amount)*convert(float,@amount)),@to_acco_id,'من حساب '+@from_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,-convert(float,@amount),@currency_id,-(convert(float,@mac_amount)*convert(float,@amount)),@from_acco_id,' الى حساب    /  ' +@to_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))      end  else if @insert_type='update'  begin    update tblentries set thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime where tblentries.id=@entry_id    update tblspending set monawalat=@monawalat,accountamount=@amount,accountcurrencyid=@currency_id, payamount=@amount,paycurrencyid=@currency_id,fromaccountid=@from_acco_id,toaccountid=@to_acco_id,thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime,theyear=@theyear where tblspending.entryid=@entry_id  delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,convert(float,@amount),@currency_id,(convert(float,@mac_amount)*convert(float,@amount)),@to_acco_id,'من حساب '+@from_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))    insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,-convert(float,@amount),@currency_id,-(convert(float,@mac_amount)*convert(float,@amount)),@from_acco_id,' الى حساب    /  ' +@to_acco_name+' / مناولة '+@monawalat+'/'+@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))        end  end;
GO

SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE [dbo].[sp_delete]
@acco_id bigint,@process_type varchar(20)




AS

DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1 AND @process_type NOT IN ('account','currency')
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    (@process_type='account' AND EXISTS (SELECT 1 FROM dbo.tblAccounts WHERE AccountNumber=@acco_id AND System<>1 AND BranchID NOT IN (1,@PetroXBranch)))
    OR (@process_type='currency' AND EXISTS (SELECT 1 FROM dbo.tblCurrencies WHERE ID=@acco_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (@process_type NOT IN ('account','currency') AND EXISTS (SELECT 1 FROM dbo.tblEntries WHERE ID=@acco_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (@process_type='buy' AND EXISTS (SELECT 1 FROM dbo.tblBuyCurrencies WHERE EntryID=@acco_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (@process_type='sell' AND EXISTS (SELECT 1 FROM dbo.tblSellCurrencies WHERE EntryID=@acco_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (@process_type='Recive' AND EXISTS (SELECT 1 FROM dbo.tblReceiving WHERE EntryID=@acco_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (@process_type='speanding' AND EXISTS (SELECT 1 FROM dbo.tblSpending WHERE EntryID=@acco_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (@process_type='simpleTies' AND EXISTS (SELECT 1 FROM dbo.tblSimpleTies WHERE EntryID=@acco_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (@process_type NOT IN ('account','currency') AND EXISTS (SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@acco_id AND BranchID NOT IN (1,@PetroXBranch)))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

begin
if (@process_type<>'account' and @process_type<>'currency' and @process_type<>'mixesTies')
begin
delete from tblentries where tblentries.id=@acco_id

end

if(@process_type='buy')
begin

delete from tblbuycurrencies where tblbuycurrencies.entryid=@acco_id

end
else if(@process_type='sell')
begin
delete from tblSellcurrencies where tblSellcurrencies.entryid=@acco_id
end
else if(@process_type='Recive')
begin
delete from tblReceiving where tblReceiving.entryid=@acco_id
end
else if(@process_type='speanding')
begin
delete from tblSpending where tblSpending.entryid=@acco_id
end
else if(@process_type='simpleTies')
begin

delete from tblSimpleTies where tblSimpleTies.entryid=@acco_id

end
else if(@process_type='currency')
begin
delete from tblcurrencies where tblcurrencies.id=@acco_id
end
else if(@process_type='account')
begin

delete from tblaccounts where tblaccounts.accountnumber=@acco_id and tblaccounts.system<>1


end
else if(@process_type='mixesTies')
begin
delete from tblEntries where tblEntries.id=@acco_id

end
else  if(@process_type='detele_first')
begin
delete from tblEntries where tblEntries.id=@acco_id
end
end;
GO

SET ANSI_NULLS OFF;
SET QUOTED_IDENTIFIER OFF;
GO

ALTER PROCEDURE [dbo].[sp_edite_currency]
@c_id bigint,@c_name varchar(50),@c_mac varchar(10),@c_bay varchar(10),@c_sell varchar(10),@c_min varchar(10)
,@c_max varchar(10),@c_arabic varchar(10),@c_english varchar(10),@user_id varchar(10),@date_time varchar(20)




AS
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch>1 AND (
    EXISTS (SELECT 1 FROM dbo.tblCurrencies WHERE ID=@c_id AND BranchID NOT IN (1,@PetroXBranch))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

begin
if (@c_id > 4)
begin
update  tblcurrencies set currencyname=@c_name,exchangeprice=convert(float,@c_mac),buyprice=@c_bay,sellprice=@c_sell,minprice=@c_min,maxprice=@c_max,arabiccode=@c_arabic,englishcode=@c_english,userid=@user_id,entertime=@date_time
where tblcurrencies. id=@c_id
end
else
begin
update  tblcurrencies set exchangeprice=convert(float,@c_mac),buyprice=@c_bay,sellprice=@c_sell,minprice=@c_min,maxprice=@c_max,arabiccode=@c_arabic,englishcode=@c_english,userid=@user_id,entertime=@date_time
where tblcurrencies. id=@c_id
end

end;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[sp_editsellbuycurrency]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@entertime varchar(50),@deb varchar(20)
,@amount float,@cu_id1 bigint,@cu_id2 bigint,@cash_customer varchar(50),@price float
,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@entry_id varchar(50),@theyear varchar(20),
@total_amount float,@insert_type varchar(50),@notes2 varchar(max)


as
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    EXISTS (SELECT 1 FROM dbo.tblEntries WHERE ID=@entry_id AND BranchID NOT IN (1,@PetroXBranch))
    OR (@insert_type='buy' AND EXISTS (SELECT 1 FROM dbo.tblBuyCurrencies WHERE EntryID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (@insert_type='sell' AND EXISTS (SELECT 1 FROM dbo.tblSellCurrencies WHERE EntryID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (1=1 AND EXISTS (SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

declare
@currency_name2 varchar(50),
@mac_amount float,
@mac_acmount2 float,
@currency_name varchar(50)
begin
begin



if  exists (select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id1  and parentid=@entry_id and accountid not in(91,90))
begin
set @mac_amount=convert(float,(select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id1  and parentid=@entry_id and accountid not in(91,90)))
end
else
begin
set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1))

end
if  exists (select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id2  and parentid=@entry_id and accountid not in(91,90))
begin
set @mac_acmount2=convert(float,(select mcamount/amount as exchangeprice from tblentriesdetails where currencyid=@cu_id2  and parentid=@entry_id and accountid not in(91,90)))
end
else
begin
set @mac_acmount2=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id2))

end
end

begin
update tblentries set thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime,debited=@deb where tblentries.id=@entry_id
if @insert_type='buy'
begin
update tblbuycurrencies set sourceamount=@amount,sourcecurrencyid=@cu_id1,accountnumber=@acco_id
,targetamount=@total_amount,targetcurrencyid=@cu_id2,thedate=@thedate,notes=@notes,cashcustomername=@cash_customer
,price=@price,entertime=@entertime,purpose=@prop,source=@source where tblbuycurrencies.entryid=@entry_id

delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,-(convert(float,@amount)),@cu_id1,-(convert(float,@mac_amount)*convert(float,@amount)),@acco_id,@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,convert(float,@total_amount),@cu_id2,convert(float,@total_amount)*convert(float,@mac_acmount2),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

if((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2))<>0)
begin

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),1,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),90,@notes2 + ' من حـ/' +@acco_name ,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end
end
else if @insert_type='sell'
begin
update tblsellcurrencies set sourceamount=@amount,sourcecurrencyid=@cu_id1,accountnumber=@acco_id
,targetamount=@total_amount,targetcurrencyid=@cu_id2,thedate=@thedate,notes=@notes,cashcustomername=@cash_customer
,price=@price,entertime=@entertime,purpose=@prop,source=@source where tblsellcurrencies.entryid=@entry_id

delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,convert(float,@amount),@cu_id1, (convert(float,@mac_amount)*convert(float,@amount)),@acco_id,@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,-convert(float,@total_amount),@cu_id2,-(convert(float,@total_amount)*convert(float,@mac_acmount2)),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
if((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))<>0)
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),1,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),91,@notes2+ ' الى حـ/' +@acco_name ,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end
end
end
end;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[sp_editsellbuycurrency2]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@entertime varchar(50),@deb varchar(20)
,@amount float,@cu_id1 bigint,@cu_id2 bigint,@cash_customer varchar(50),@price float
,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@entry_id varchar(50),@theyear varchar(20),
@total_amount float,@insert_type varchar(50),@notes2 varchar(max),@deffid varchar(50)


as
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    EXISTS (SELECT 1 FROM dbo.tblEntries WHERE ID=@entry_id AND BranchID NOT IN (1,@PetroXBranch))
    OR (@insert_type='buy' AND EXISTS (SELECT 1 FROM dbo.tblBuyCurrencies WHERE EntryID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (@insert_type='sell' AND EXISTS (SELECT 1 FROM dbo.tblSellCurrencies WHERE EntryID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (1=1 AND EXISTS (SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

declare
@currency_name2 varchar(50),
@mac_amount float,
@mac_acmount2 float,
@currency_name varchar(50)
begin
begin



if  exists (select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id1  and parentid=@entry_id and accountid not in(@deffid))
begin
set @mac_amount=convert(float,(select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id1  and parentid=@entry_id and accountid not in(@deffid)))
end
else
begin
set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1))

end
if  exists (select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id2  and parentid=@entry_id and accountid not in(@deffid))
begin
set @mac_acmount2=convert(float,(select mcamount/amount as exchangeprice from tblentriesdetails where currencyid=@cu_id2  and parentid=@entry_id and accountid not in(@deffid)))
end
else
begin
set @mac_acmount2=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id2))

end
end

begin
update tblentries set thedate=@thedate,notes=@notes,userid=@user_id,entertime=@entertime,debited=@deb where tblentries.id=@entry_id
if @insert_type='buy'
begin
update tblbuycurrencies set sourceamount=@amount,sourcecurrencyid=@cu_id1,accountnumber=@acco_id
,targetamount=@total_amount,targetcurrencyid=@cu_id2,thedate=@thedate,notes=@notes,cashcustomername=@cash_customer
,price=@price,entertime=@entertime,purpose=@prop,source=@source where tblbuycurrencies.entryid=@entry_id

delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,-(convert(float,@amount)),@cu_id1,-(convert(float,@mac_amount)*convert(float,@amount)),@acco_id,@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,convert(float,@total_amount),@cu_id2,convert(float,@total_amount)*convert(float,@mac_acmount2),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

if((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2))<>0)
begin

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),1,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),@deffid,@notes2 + ' من حـ/' +@acco_name ,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end
end
else if @insert_type='sell'
begin
update tblsellcurrencies set sourceamount=@amount,sourcecurrencyid=@cu_id1,accountnumber=@acco_id
,targetamount=@total_amount,targetcurrencyid=@cu_id2,thedate=@thedate,notes=@notes,cashcustomername=@cash_customer
,price=@price,entertime=@entertime,purpose=@prop,source=@source where tblsellcurrencies.entryid=@entry_id

delete from tblentriesdetails where tblentriesdetails.parentid=@entry_id


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,convert(float,@amount),@cu_id1, (convert(float,@mac_amount)*convert(float,@amount)),@acco_id,@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,-convert(float,@total_amount),@cu_id2,-(convert(float,@total_amount)*convert(float,@mac_acmount2)),@acco_id,'قيمة '+@notes2,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
if((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))<>0)
begin
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),1,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),@deffid,@notes2+ ' الى حـ/' +@acco_name ,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end
end
end
end;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[sp_mixesties]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@entertime varchar(50),@theyear varchar(20)
,@insert_type varchar(50)
,@entry_id bigint,@process_type varchar(50)


as
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    (@insert_type IN ('send','unsend','delete') AND EXISTS (SELECT 1 FROM dbo.tblEntries WHERE ID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
    OR (@insert_type IN ('send','unsend','delete') AND EXISTS (SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@entry_id AND BranchID NOT IN (1,@PetroXBranch)))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

declare
 @ent_id bigint,
@doc_id bigint

begin
if(@insert_type='insert')
begin

if(@notes='قيد اقفال'  or @notes='قيد فوارق صرف العملات')
begin
insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (0,0,@process_type,0,@thedate,@notes,@user_id,1,'null',@entertime,@theyear )
end
else
begin
insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (0,0,@process_type,0,@thedate,@notes,@user_id,0,'null',@entertime,@theyear )

end

set @doc_id=(CONVERT(bigint,SCOPE_IDENTITY())+1)
set @ent_id=CONVERT(bigint,SCOPE_IDENTITY())
update tblentries set entrynumber=@doc_id+1,docnumber=@doc_id+2,docid=@doc_id where id=@ent_id
end
else if(@insert_type='send')
begin
update tblentries set tblentries.debited=1 where tblentries.id=@entry_id
update tblentriesdetails set tblentriesdetails.costcenterid=1 where tblentriesdetails.parentid=@entry_id
end
else if(@insert_type='unsend')
begin
update tblentries set tblentries.debited=0 where tblentries.id=@entry_id
update tblentriesdetails set tblentriesdetails.costcenterid=0 where tblentriesdetails.parentid=@entry_id
end
else if(@insert_type='delete')
begin
delete from  tblentries  where tblentries.id=@entry_id

end
end;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER procedure [dbo].[sp_simpleti]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@deb bigint,@entertime varchar(50),@theyear varchar(20)
,@amount varchar(50),@cu_id1 bigint,@cu_id2 bigint,@total_amount varchar(50),@cash_customer varchar(50),@price varchar(50)
,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@insert_type varchar(50)



as
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;

declare
 @ent_id bigint,
@doc_id bigint,
@mac_amount varchar(50),

@currency_name varchar(50)
begin
if @insert_type='buy'
begin
set @ent_id=(select max(tblentries.id)+1  from tblentries)
set @doc_id=(select max(tblbuycurrencies.id)+1  from tblbuycurrencies)
set @mac_amount=(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1)
set @currency_name=(select tblcurrencies.currencyname  from tblcurrencies where tblcurrencies.id=@cu_id1)
set @acco_id=(select tblaccounts.id from tblaccounts where  tblaccounts.accountname like @acco_name)

insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@ent_id+1,@doc_id+1,'شراء عملة',@doc_id,@thedate,@notes,@user_id,@deb,'null',@entertime,@theyear );
SET @ent_id=CONVERT(bigint,SCOPE_IDENTITY());

insert into tblbuycurrencies ([TheNumber],[SourceAmount],[SourceCurrencyID],[accountnumber],[SourcePay],[TargetAmount],[TargetCurrencyID],[TheDate],[Notes],[CashCustomerName],[Price],[UserID],[Prints],[EnterTime],[EntryID],[TestState],[Purpose],[Source],[TheYear]) values(@doc_id+1,@amount,@cu_id1,@acco_id,'نقد',@total_amount,@cu_id2,@thedate,@notes,@cash_customer,@price,@user_id,'null',@entertime,@ent_id,'قيد المراجعة'
,@prop,@source,@theyear)

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,-1*@amount,@cu_id1,-1 * @mac_amount*@amount,@acco_id,@amount+@currency_name+' شراء سعر ' +@price+ ' ويقابلها ' +@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,@total_amount,@cu_id2,@total_amount,@acco_id,@amount+@currency_name+' شراء سعر ' +@price+ ' ويقابلها ' +@total_amount+' يمني // ' +@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,(1 * @mac_amount*@amount)-@total_amount,@cu_id2,(1 * @mac_amount*@amount)-@total_amount,90, 'شراء '+@amount+@currency_name + ' من حـ/' +@acco_name +' مقابل '+@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

end
else if @insert_type='sell'
begin

set @ent_id=(select max(tblentries.id)+1  from tblentries)
set @doc_id=(select max(tblsellcurrencies.id)+1  from tblsellcurrencies)
set @mac_amount=(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1)
set @currency_name=(select tblcurrencies.currencyname  from tblcurrencies where tblcurrencies.id=@cu_id1)
set @acco_id=(select tblaccounts.id from tblaccounts where  tblaccounts.accountname like @acco_name)

insert into   tblentries ([EntryNumber],[DocNumber],[DocType],[DocID],[TheDate],[Notes],[UserID],[Debited],[Prints],[EnterTime],[TheYear]) values (@ent_id+2,@doc_id+2,'بيع عملة ',@doc_id+1,@thedate,@notes,@user_id,@deb,'null',@entertime,@theyear );
SET @ent_id=CONVERT(bigint,SCOPE_IDENTITY());

insert into tblsellcurrencies ([TheNumber],[SourceAmount],[SourceCurrencyID],[accountnumber],[SourcePay],[TargetAmount],[TargetCurrencyID],[TheDate],[Notes],[CashCustomerName],[Price],[UserID],[Prints],[EnterTime],[EntryID],[TestState],[Purpose],[Source],[TheYear]) values(@doc_id+2,@amount,@cu_id1,@acco_id,' نقدا ',@total_amount,@cu_id2,@thedate,@notes,@cash_customer,@price,@user_id,'null',@entertime,@ent_id,'قيد المراجعة'
,@prop,@source,@theyear)

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,@amount,@cu_id1, 1*@mac_amount*@amount,@acco_id,@amount+@currency_name+' بيع سعر ' +@price+ ' ويقابلها ' +@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))


insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,-1*@total_amount,@cu_id2,-1*@total_amount,@acco_id,@amount+@currency_name+' بيع سعر ' +@price+ ' ويقابلها ' +@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,1*@total_amount-(1 * @mac_amount*@amount),@cu_id2,1*@total_amount-(1 * @mac_amount*@amount),91, 'بيع  '+@amount+@currency_name + ' الى حـ/' +@acco_name +' مقابل '+@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))


end
end;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE dbo.usp_Station_DeleteTankPumpLink @LinkID bigint,@UserID bigint=NULL
AS
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    EXISTS (SELECT 1 FROM dbo.tblStation_TankPumpLinkHistory WHERE id=@LinkID AND BranchID NOT IN (1,@PetroXBranch))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @own bit,@lock int,@pump bigint,@material bigint,@source bigint,@priorTank bigint,@priorSource bigint,@priorRead decimal(18,3),@priorPrevious decimal(18,3),@priorAt datetime2(3),@priorSelected bit;
    SET @own=CASE WHEN @@TRANCOUNT=0 THEN 1 ELSE 0 END;
    BEGIN TRY
        IF @own=1 BEGIN TRANSACTION;
        EXEC @lock=sys.sp_getapplock @Resource=N'Station_System.TankDailySales.events',@LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=30000;
        IF @lock<0 RAISERROR(N'تعذر حذف الربط؛ أعد المحاولة.',16,1);
        SELECT @pump=pumpID,@material=materialID,@source=sourceTankID FROM dbo.tblStation_TankPumpLinkHistory WITH(UPDLOCK,HOLDLOCK) WHERE id=@LinkID AND isDeleted=0;
        IF @pump IS NULL RAISERROR(N'عملية الربط غير موجودة.',16,1);
        IF EXISTS(SELECT 1 FROM dbo.tblStation_TankPumpLinkHistory WHERE pumpID=@pump AND materialID=@material AND isDeleted=0 AND id>@LinkID)
            RAISERROR(N'لا يمكن حذف ربط تلاه ربط أحدث للمضخة نفسها.',16,1);
        IF EXISTS(SELECT 1 FROM dbo.tblStation_DailySalse d
            JOIN dbo.tblStation_TankSaleBillBoundary b ON b.st_EntryID=d.st_EntryID
            WHERE b.historyCeilingID>=@LinkID)
            RAISERROR(N'لا يمكن حذف ربط الاستهلاك بعد إنشاء فواتير بيع يومي من بعده. ألغِ تلك الفواتير أولاً.',16,1);
        CREATE TABLE #TankDailySalesKeys(st_EntryID bigint NOT NULL,pumpID bigint NOT NULL,materialID bigint NOT NULL,PRIMARY KEY(st_EntryID,pumpID,materialID));
        INSERT #TankDailySalesKeys SELECT DISTINCT o.st_EntryID,o.pumpID,o.materialID FROM dbo.tblStation_TankSaleLinkSnapshot s
            JOIN dbo.tblStation_TankSaleOrigin o ON o.id=s.originID WHERE s.historyID=@LinkID;
        UPDATE dbo.tblStation_TankPumpLinkHistory SET isDeleted=1 WHERE id=@LinkID;
        DELETE dbo.tblStation_TankSaleLinkSnapshot WHERE historyID=@LinkID;
        SELECT TOP(1) @priorTank=tankID,@priorSource=sourceTankID,@priorRead=currentRead,@priorPrevious=previousRead,@priorAt=EffectiveAt,@priorSelected=isSelected
            FROM dbo.tblStation_TankPumpLinkHistory WHERE pumpID=@pump AND materialID=@material AND isDeleted=0 ORDER BY id DESC;
        UPDATE dbo.tblStation_TankPumpStart SET isSelected=0 WHERE pumpID=@pump AND materialID=@material;
        IF @priorSource IS NOT NULL UPDATE dbo.tblStation_TankPumpStart SET isSelected=@priorSelected,previousRead=@priorPrevious,currentRead=@priorRead,UpdatedAt=@priorAt,userID=COALESCE(@UserID,userID)
            WHERE pumpID=@pump AND materialID=@material AND tankID=@priorSource;
        IF EXISTS(SELECT 1 FROM #TankDailySalesKeys) EXEC dbo.uspStation_ApplyTankDailySalesKeys;
        IF @own=1 COMMIT;
    END TRY
    BEGIN CATCH
        IF @own=1 AND XACT_STATE()<>0 ROLLBACK;
        DECLARE @error nvarchar(2000); SET @error=ERROR_MESSAGE(); RAISERROR(N'%s',16,1,@error);
    END CATCH;
END;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE dbo.usp_Station_EditTankPumpLink @LinkID bigint,@PreviousRead decimal(18,3),@CurrentRead decimal(18,3),@EffectiveAt datetime2(3),@UserID bigint=NULL
AS
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    EXISTS (SELECT 1 FROM dbo.tblStation_TankPumpLinkHistory WHERE id=@LinkID AND BranchID NOT IN (1,@PetroXBranch))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @own bit,@lock int,@pump bigint,@material bigint,@tank bigint,@source bigint,@selected bit,@priorRead decimal(18,3),@priorAt datetime2(3);
    SET @own=CASE WHEN @@TRANCOUNT=0 THEN 1 ELSE 0 END;
    BEGIN TRY
        IF @own=1 BEGIN TRANSACTION;
        EXEC @lock=sys.sp_getapplock @Resource=N'Station_System.TankDailySales.events',@LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=30000;
        IF @lock<0 RAISERROR(N'تعذر تعديل الربط؛ أعد المحاولة.',16,1);
        SELECT @pump=pumpID,@material=materialID,@tank=tankID,@source=sourceTankID,@selected=isSelected
            FROM dbo.tblStation_TankPumpLinkHistory WITH(UPDLOCK,HOLDLOCK) WHERE id=@LinkID AND isDeleted=0;
        IF @pump IS NULL RAISERROR(N'عملية الربط غير موجودة.',16,1);
        IF EXISTS(SELECT 1 FROM dbo.tblStation_TankPumpLinkHistory WHERE pumpID=@pump AND materialID=@material AND isDeleted=0 AND id>@LinkID)
            RAISERROR(N'لا يمكن تعديل ربط تلاه ربط أحدث للمضخة نفسها.',16,1);
        IF EXISTS(SELECT 1 FROM dbo.tblStation_DailySalse d
            JOIN dbo.tblStation_TankSaleBillBoundary b ON b.st_EntryID=d.st_EntryID
            WHERE b.historyCeilingID>=@LinkID)
            RAISERROR(N'لا يمكن تعديل ربط الاستهلاك بعد إنشاء فواتير بيع يومي من بعده. ألغِ تلك الفواتير أولاً.',16,1);
        SELECT TOP(1) @priorRead=currentRead,@priorAt=EffectiveAt FROM dbo.tblStation_TankPumpLinkHistory
            WHERE pumpID=@pump AND materialID=@material AND isDeleted=0 AND id<@LinkID ORDER BY id DESC;
        IF @PreviousRead<0 OR @CurrentRead IS NULL OR @CurrentRead<@PreviousRead OR @EffectiveAt IS NULL
            OR @CurrentRead<@priorRead OR @EffectiveAt<@priorAt
            RAISERROR(N'تحقق من القراءات والتاريخ؛ يجب ألا يسبق التعديل الربط السابق.',16,1);
        UPDATE dbo.tblStation_TankPumpLinkHistory SET previousRead=@PreviousRead,currentRead=@CurrentRead,EffectiveAt=@EffectiveAt,userID=@UserID WHERE id=@LinkID;
        UPDATE dbo.tblStation_TankPumpStart SET previousRead=@PreviousRead,currentRead=@CurrentRead,UpdatedAt=@EffectiveAt,userID=COALESCE(@UserID,userID)
            WHERE pumpID=@pump AND materialID=@material AND tankID=@source;
        CREATE TABLE #TankDailySalesKeys(st_EntryID bigint NOT NULL,pumpID bigint NOT NULL,materialID bigint NOT NULL,PRIMARY KEY(st_EntryID,pumpID,materialID));
        INSERT #TankDailySalesKeys SELECT DISTINCT o.st_EntryID,o.pumpID,o.materialID FROM dbo.tblStation_TankSaleLinkSnapshot s
            JOIN dbo.tblStation_TankSaleOrigin o ON o.id=s.originID WHERE s.historyID=@LinkID;
        UPDATE dbo.tblStation_TankSaleLinkSnapshot SET startRead=@CurrentRead WHERE historyID=@LinkID;
        IF EXISTS(SELECT 1 FROM #TankDailySalesKeys) EXEC dbo.uspStation_ApplyTankDailySalesKeys;
        IF @own=1 COMMIT;
    END TRY
    BEGIN CATCH
        IF @own=1 AND XACT_STATE()<>0 ROLLBACK;
        DECLARE @error nvarchar(2000); SET @error=ERROR_MESSAGE(); RAISERROR(N'%s',16,1,@error);
    END CATCH;
END;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE dbo.usp_Station_SaveTankPumpLink
    @TankID bigint,@PumpID bigint,@MaterialID bigint,@IsSelected bit,
    @PreviousRead decimal(18,3),@CurrentRead decimal(18,3)=NULL,@EffectiveAt datetime2(3)=NULL,@UserID bigint=NULL
AS
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    EXISTS (SELECT 1 FROM dbo.tblStation_Tanks WHERE id=@TankID AND BranchID NOT IN (1,@PetroXBranch))
    OR EXISTS (SELECT 1 FROM dbo.tblPumps WHERE id=@PumpID AND BranchID NOT IN (1,@PetroXBranch))
    OR EXISTS (SELECT 1 FROM dbo.tblStation_TankPumpStart WHERE pumpID=@PumpID AND materialID=@MaterialID AND BranchID NOT IN (1,@PetroXBranch))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @own bit,@lock int,@oldID bigint,@oldTank bigint,@oldRead decimal(18,3),@oldPrevious decimal(18,3),@oldAt datetime2(3),@newID bigint;
    SET @own=CASE WHEN @@TRANCOUNT=0 THEN 1 ELSE 0 END;
    IF @EffectiveAt IS NULL SET @EffectiveAt=GETDATE();
    BEGIN TRY
        IF @own=1 BEGIN TRANSACTION;
        EXEC @lock=sys.sp_getapplock @Resource=N'Station_System.TankDailySales.events',@LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=30000;
        IF @lock<0 RAISERROR(N'تعذر حفظ الربط؛ أعد المحاولة.',16,1);
        IF NOT EXISTS(SELECT 1 FROM dbo.tblStation_Tanks WHERE id=@TankID AND materialID=@MaterialID)
            OR NOT EXISTS(SELECT 1 FROM dbo.tblPumps WHERE id=@PumpID AND materialID=@MaterialID)
            RAISERROR(N'مادة المضخة يجب أن تطابق مادة الخزان.',16,1);
        SELECT TOP(1) @oldID=id,@oldTank=tankID,@oldRead=currentRead,@oldPrevious=previousRead,@oldAt=EffectiveAt
            FROM dbo.tblStation_TankPumpLinkHistory WITH(UPDLOCK,HOLDLOCK)
            WHERE pumpID=@PumpID AND materialID=@MaterialID AND isDeleted=0 ORDER BY id DESC;
        IF @IsSelected=0 AND (@oldTank IS NULL OR @oldTank<>@TankID)
        BEGIN
            IF @own=1 COMMIT;
            RETURN;
        END;
        IF @PreviousRead<0 OR (@IsSelected=1 AND @CurrentRead IS NULL) OR (@CurrentRead IS NOT NULL AND @CurrentRead<@PreviousRead)
            RAISERROR(N'القراءة الحالية يجب ألا تقل عن القراءة السابقة.',16,1);
        IF @CurrentRead IS NULL SET @CurrentRead=COALESCE(@oldRead,@PreviousRead);
        IF @oldID IS NOT NULL AND (@CurrentRead<@oldRead OR @EffectiveAt<@oldAt)
            RAISERROR(N'تاريخ الربط وقراءة التحويل يجب ألا يسبقا آخر ربط لهذه المضخة.',16,1);
        IF @IsSelected=1 AND @oldTank=@TankID AND @oldRead=@CurrentRead AND @oldPrevious=@PreviousRead AND @oldAt=@EffectiveAt
            SET @newID=@oldID;
        ELSE
        BEGIN
            INSERT dbo.tblStation_TankPumpLinkHistory(pumpID,materialID,tankID,sourceTankID,previousRead,currentRead,isSelected,userID,EffectiveAt)
            VALUES(@PumpID,@MaterialID,CASE WHEN @IsSelected=1 THEN @TankID ELSE NULL END,@TankID,@PreviousRead,@CurrentRead,@IsSelected,@UserID,@EffectiveAt);
            SET @newID=SCOPE_IDENTITY();
        END;
        UPDATE dbo.tblStation_TankPumpStart SET isSelected=0 WHERE pumpID=@PumpID AND materialID=@MaterialID AND tankID<>@TankID;
        UPDATE dbo.tblStation_TankPumpStart SET materialID=@MaterialID,isSelected=@IsSelected,previousRead=@PreviousRead,currentRead=@CurrentRead,userID=COALESCE(@UserID,userID),UpdatedAt=@EffectiveAt
            WHERE tankID=@TankID AND pumpID=@PumpID;
        IF @@ROWCOUNT=0 INSERT dbo.tblStation_TankPumpStart(tankID,pumpID,materialID,isSelected,previousRead,currentRead,userID,UpdatedAt)
            VALUES(@TankID,@PumpID,@MaterialID,@IsSelected,@PreviousRead,@CurrentRead,COALESCE(@UserID,0),@EffectiveAt);
        IF @own=1 COMMIT;
        SELECT @newID AS LinkID;
    END TRY
    BEGIN CATCH
        IF @own=1 AND XACT_STATE()<>0 ROLLBACK;
        DECLARE @error nvarchar(2000); SET @error=ERROR_MESSAGE(); RAISERROR(N'%s',16,1,@error);
    END CATCH;
END;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE dbo.uspStation_ApplyTankDailySalesKeys
AS
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;
IF @PetroXBranch>1 AND (
    EXISTS (SELECT 1 FROM #TankDailySalesKeys AS k JOIN dbo.tblStation_Entries AS e ON e.id=k.st_EntryID WHERE e.BranchID NOT IN (1,@PetroXBranch))
)
BEGIN
    RAISERROR(N'لا يمكن تعديل أو حذف سجلات فرع آخر.',16,1);
    RETURN;
END;

BEGIN
    SET NOCOUNT ON;
    -- #TankDailySalesKeys is populated exclusively from inserted/deleted by the trigger.
    DECLARE @lock int,@ceiling bigint;
    EXEC @lock=sys.sp_getapplock @Resource=N'Station_System.TankDailySales.events',@LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=30000;
    IF @lock<0 BEGIN RAISERROR(N'تعذر تسجيل استهلاك الخزانات؛ أعد حفظ البيع.',16,1); RETURN; END;
    SELECT @ceiling=MAX(id) FROM dbo.tblStation_TankPumpLinkHistory;
    INSERT dbo.tblStation_TankSaleBillBoundary(st_EntryID,historyCeilingID)
        SELECT DISTINCT k.st_EntryID,@ceiling FROM #TankDailySalesKeys k
        WHERE EXISTS(SELECT 1 FROM dbo.tblStation_DailySalse d WHERE d.st_EntryID=k.st_EntryID)
        AND NOT EXISTS(SELECT 1 FROM dbo.tblStation_TankSaleBillBoundary b WITH(UPDLOCK,HOLDLOCK) WHERE b.st_EntryID=k.st_EntryID);
    DECLARE @newOrigins TABLE(id bigint PRIMARY KEY);
    INSERT dbo.tblStation_TankSaleOrigin(st_EntryID,pumpID,materialID,tankID,linkID,historyCeilingID,algorithmVersion)
        OUTPUT inserted.id INTO @newOrigins(id)
        SELECT k.st_EntryID,k.pumpID,k.materialID,NULL,NULL,b.historyCeilingID,2
        FROM #TankDailySalesKeys k JOIN dbo.tblStation_TankSaleBillBoundary b ON b.st_EntryID=k.st_EntryID
        WHERE EXISTS(SELECT 1 FROM dbo.tblStation_DailySalse d WHERE d.st_EntryID=k.st_EntryID AND d.pumpID=k.pumpID AND d.materialID=k.materialID)
        AND NOT EXISTS(SELECT 1 FROM dbo.tblStation_TankSaleOrigin o WITH(UPDLOCK,HOLDLOCK) WHERE o.st_EntryID=k.st_EntryID AND o.pumpID=k.pumpID AND o.materialID=k.materialID);
    INSERT dbo.tblStation_TankSaleLinkSnapshot(originID,historyID,tankID,startRead)
        SELECT o.id,h.id,h.tankID,h.currentRead FROM @newOrigins n JOIN dbo.tblStation_TankSaleOrigin o ON o.id=n.id
        JOIN dbo.tblStation_TankPumpLinkHistory h ON h.pumpID=o.pumpID AND h.materialID=o.materialID
            AND h.id<=o.historyCeilingID AND h.isDeleted=0;

    CREATE TABLE #Desired(originID bigint NOT NULL,tankID bigint NOT NULL,materialID bigint NOT NULL,quantity decimal(28,9) NOT NULL,movementDate datetime2(3) NULL,userID bigint NULL,PRIMARY KEY(originID,tankID));
    -- Each source row is split at the immutable counter boundaries captured when
    -- its bill was first saved. The source deff is conserved across mapped and
    -- unmapped intervals, including fractional and negative correction rows.
    ;WITH Rows AS
    (
        SELECT o.id AS originID,o.algorithmVersion,o.tankID AS legacyTank,o.materialID,d.id AS saleID,
            CONVERT(decimal(28,9),d.deff) AS quantity,
            CONVERT(decimal(28,9),CASE WHEN d.currentRead>=d.perRead THEN d.perRead ELSE d.currentRead END) AS lo,
            CONVERT(decimal(28,9),CASE WHEN d.currentRead>=d.perRead THEN d.currentRead ELSE d.perRead END) AS hi,
            CONVERT(decimal(28,9),d.currentRead) AS currentRead,e.TheDate AS movementDate,e.UserID
        FROM #TankDailySalesKeys k JOIN dbo.tblStation_TankSaleOrigin o ON o.st_EntryID=k.st_EntryID AND o.pumpID=k.pumpID AND o.materialID=k.materialID
        JOIN dbo.tblStation_DailySalse d ON d.st_EntryID=k.st_EntryID AND d.pumpID=k.pumpID AND d.materialID=k.materialID
        LEFT JOIN dbo.tblStation_Entries se ON se.id=d.st_EntryID LEFT JOIN dbo.tblEntries e ON e.ID=se.entryID
    ), Segments AS
    (
        SELECT s.originID,s.historyID,s.tankID,s.startRead,
            (SELECT MIN(t.startRead) FROM dbo.tblStation_TankSaleLinkSnapshot t WHERE t.originID=s.originID
                AND (t.startRead>s.startRead OR (t.startRead=s.startRead AND t.historyID>s.historyID))) AS nextRead,
            CASE WHEN EXISTS(SELECT 1 FROM dbo.tblStation_TankSaleLinkSnapshot t WHERE t.originID=s.originID AND t.startRead=s.startRead AND t.historyID>s.historyID) THEN 1 ELSE 0 END AS superseded
        FROM dbo.tblStation_TankSaleLinkSnapshot s
    ), Pieces AS
    (
        SELECT r.originID,r.materialID,s.tankID,r.movementDate,r.UserID,r.saleID,
            r.quantity AS sourceQuantity,r.hi-r.lo AS readingSpan,q.overlap AS mappedSpan,s.historyID AS pieceOrder,
            CONVERT(decimal(28,9),CASE
                WHEN q.overlap<=0 THEN 0
                WHEN q.overlap=r.hi-r.lo THEN r.quantity
                WHEN r.quantity=r.hi-r.lo THEN q.overlap
                WHEN r.quantity=-(r.hi-r.lo) THEN -q.overlap
                ELSE r.quantity * CONVERT(decimal(18,12),
                    CONVERT(float,q.overlap)/NULLIF(CONVERT(float,r.hi-r.lo),0))
                END) AS quantity
        FROM Rows r JOIN Segments s ON s.originID=r.originID AND s.tankID IS NOT NULL AND s.superseded=0
        CROSS APPLY(SELECT (CASE WHEN s.nextRead IS NULL OR s.nextRead>r.hi THEN r.hi ELSE s.nextRead END)-
            (CASE WHEN s.startRead<r.lo THEN r.lo ELSE s.startRead END) AS overlap) q
        WHERE r.algorithmVersion=2 AND r.hi>r.lo AND q.overlap>0
        UNION ALL
        SELECT r.originID,r.materialID,h.tankID,r.movementDate,r.UserID,r.saleID,r.quantity,
            CONVERT(decimal(28,9),0),CONVERT(decimal(28,9),0),h.historyID,r.quantity FROM Rows r
        CROSS APPLY(SELECT TOP(1) s.tankID,s.historyID FROM dbo.tblStation_TankSaleLinkSnapshot s WHERE s.originID=r.originID AND s.startRead<=r.currentRead ORDER BY s.startRead DESC,s.historyID DESC) h
        WHERE r.algorithmVersion=2 AND r.hi=r.lo AND h.tankID IS NOT NULL
        UNION ALL
        SELECT r.originID,r.materialID,r.legacyTank,r.movementDate,r.UserID,r.saleID,r.quantity,
            CONVERT(decimal(28,9),0),CONVERT(decimal(28,9),0),CONVERT(bigint,0),r.quantity FROM Rows r WHERE r.algorithmVersion=1 AND r.legacyTank IS NOT NULL
    ), Rounded AS
    (
        SELECT p.*,
            SUM(quantity) OVER(PARTITION BY originID,saleID) AS roundedTotal,
            SUM(mappedSpan) OVER(PARTITION BY originID,saleID) AS mappedTotal,
            ROW_NUMBER() OVER(PARTITION BY originID,saleID ORDER BY pieceOrder DESC) AS piecePosition
        FROM Pieces p
    ), Conserved AS
    (
        -- A source deff can differ from its counter span (correction rows).
        -- Assign the final rounding residue to the last mapped interval when
        -- the whole counter span is linked, conserving that source deff exactly.
        SELECT originID,materialID,tankID,movementDate,UserID,
            quantity+CASE WHEN piecePosition=1 AND mappedTotal=readingSpan THEN sourceQuantity-roundedTotal ELSE 0 END AS quantity
        FROM Rounded
    )
    INSERT #Desired(originID,tankID,materialID,quantity,movementDate,userID)
        SELECT originID,tankID,materialID,CONVERT(decimal(28,9),SUM(quantity)),MIN(movementDate),MAX(UserID)
        FROM Conserved GROUP BY originID,tankID,materialID HAVING SUM(quantity)<>0;

    DECLARE @remove TABLE(movementID bigint PRIMARY KEY);
    INSERT @remove(movementID) SELECT a.movementID FROM dbo.tblStation_TankSaleAllocatedMovement a
        JOIN dbo.tblStation_TankSaleOrigin o ON o.id=a.originID
        JOIN #TankDailySalesKeys k ON k.st_EntryID=o.st_EntryID AND k.pumpID=o.pumpID AND k.materialID=o.materialID
        WHERE NOT EXISTS(SELECT 1 FROM #Desired x WHERE x.originID=a.originID AND x.tankID=a.tankID);
    -- Legacy references must also be removed before deleting their journal row.
    DELETE l FROM dbo.tblStation_TankSaleMovementLink l JOIN @remove r ON r.movementID=l.movementID;
    DELETE a FROM dbo.tblStation_TankSaleAllocatedMovement a JOIN @remove r ON r.movementID=a.movementID;
    DELETE m FROM dbo.tblStation_TankMovements m JOIN @remove r ON r.movementID=m.id;
    UPDATE m SET direction=CASE WHEN x.quantity<0 THEN 1 ELSE -1 END,quantityLiters=ABS(x.quantity),movementDate=COALESCE(x.movementDate,m.movementDate),userID=x.userID
        FROM dbo.tblStation_TankMovements m JOIN dbo.tblStation_TankSaleAllocatedMovement a ON a.movementID=m.id
        JOIN #Desired x ON x.originID=a.originID AND x.tankID=a.tankID
        WHERE m.direction<>CASE WHEN x.quantity<0 THEN 1 ELSE -1 END OR m.quantityLiters<>ABS(x.quantity)
        OR (x.movementDate IS NOT NULL AND m.movementDate<>x.movementDate)
        OR ISNULL(m.userID,-1)<>ISNULL(x.userID,-1);
    -- MERGE OUTPUT associates each inserted identity with its source origin,
    -- avoiding a row-by-row journal cursor and covering multirow sales statements.
    DECLARE @createdMovements TABLE(originID bigint NOT NULL,tankID bigint NOT NULL,movementID bigint NOT NULL);
    MERGE dbo.tblStation_TankMovements AS target
    USING(SELECT x.*,o.st_EntryID,o.pumpID FROM #Desired x JOIN dbo.tblStation_TankSaleOrigin o ON o.id=x.originID
        WHERE NOT EXISTS(SELECT 1 FROM dbo.tblStation_TankSaleAllocatedMovement a WHERE a.originID=x.originID AND a.tankID=x.tankID)) AS source
    ON 1=0
    WHEN NOT MATCHED THEN INSERT(tankID,materialID,direction,quantityLiters,movementDate,movementMethod,relatedTankID,operationID,userID,notes)
        VALUES(source.tankID,source.materialID,CASE WHEN source.quantity<0 THEN 1 ELSE -1 END,ABS(source.quantity),COALESCE(source.movementDate,GETDATE()),N'بيع يومي',NULL,NULL,source.userID,
        N'فاتورة البيع اليومي '+CONVERT(nvarchar(30),source.st_EntryID)+N'؛ المضخة '+CONVERT(nvarchar(30),source.pumpID))
    OUTPUT source.originID,source.tankID,inserted.id INTO @createdMovements(originID,tankID,movementID);
    INSERT dbo.tblStation_TankSaleAllocatedMovement(originID,tankID,movementID) SELECT originID,tankID,movementID FROM @createdMovements;
    UPDATE dbo.tblStation_TankConsumptionSyncStatus SET lastAttempt=GETDATE(),lastSuccess=GETDATE(),lastError=NULL WHERE id=1;
END;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE dbo.uspStation_ReconcileTankDailySales
AS
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;

BEGIN
    SET NOCOUNT ON;
    -- Compatibility guard: an accidentally running V1 worker performs no scans.
    SELECT CAST(1 AS bit) AS synchronized,N'Event driven; the sales trigger records consumption.' AS detail;
END;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE dbo.uspStation_RecordTankConsumptionError @message nvarchar(2000)
AS
DECLARE @PetroXBranch bigint=dbo.PetroXCurrentBranchID();
IF @PetroXBranch=1
BEGIN
    RAISERROR(N'هذه العملية غير متاحة من فرع الإدارة.',16,1);
    RETURN;
END;

BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.tblStation_TankConsumptionSyncStatus SET lastAttempt=GETDATE(),lastError=@message,errorCount=errorCount+1 WHERE id=1;
END;
GO
