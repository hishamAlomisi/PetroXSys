ALTER PROCEDURE [dbo].[sp_editsellbuycurrency]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@entertime varchar(50),@deb varchar(20)
,@amount float,@cu_id1 bigint,@cu_id2 bigint,@cash_customer varchar(50),@price float
,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@entry_id varchar(50),@theyear varchar(20),
@total_amount float,@insert_type varchar(50),@notes2 varchar(max),@buyDifferenceAccountID bigint=NULL,@sellDifferenceAccountID bigint=NULL
AS
IF (@insert_type='buy' AND ISNULL(@buyDifferenceAccountID,0)<=0) OR (@insert_type='sell' AND ISNULL(@sellDifferenceAccountID,0)<=0)
BEGIN
 RAISERROR(N'يجب تمرير معرف حساب فارق العملة من التهيئة الأساسية للنظام.',16,1); RETURN;
END;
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



if  exists (select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id1  and parentid=@entry_id and accountid=CASE WHEN @insert_type='buy' THEN (SELECT AccountNumber FROM dbo.tblBuyCurrencies WHERE EntryID=@entry_id) ELSE (SELECT AccountNumber FROM dbo.tblSellCurrencies WHERE EntryID=@entry_id) END AND amount<>0)
begin
set @mac_amount=convert(float,(select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id1  and parentid=@entry_id and accountid=CASE WHEN @insert_type='buy' THEN (SELECT AccountNumber FROM dbo.tblBuyCurrencies WHERE EntryID=@entry_id) ELSE (SELECT AccountNumber FROM dbo.tblSellCurrencies WHERE EntryID=@entry_id) END AND amount<>0))
end
else
begin
set @mac_amount=convert(float,(select tblcurrencies.exchangeprice  from tblcurrencies where tblcurrencies.id=@cu_id1))

end
if  exists (select mcamount/amount as exchangeprice from tblentriesdetails where  currencyid=@cu_id2  and parentid=@entry_id and accountid=CASE WHEN @insert_type='buy' THEN (SELECT AccountNumber FROM dbo.tblBuyCurrencies WHERE EntryID=@entry_id) ELSE (SELECT AccountNumber FROM dbo.tblSellCurrencies WHERE EntryID=@entry_id) END AND amount<>0)
begin
set @mac_acmount2=convert(float,(select mcamount/amount as exchangeprice from tblentriesdetails where currencyid=@cu_id2  and parentid=@entry_id and accountid=CASE WHEN @insert_type='buy' THEN (SELECT AccountNumber FROM dbo.tblBuyCurrencies WHERE EntryID=@entry_id) ELSE (SELECT AccountNumber FROM dbo.tblSellCurrencies WHERE EntryID=@entry_id) END AND amount<>0))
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

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),1,round((convert(float,@mac_amount)*convert(float,@amount))-(convert(float,@total_amount)*convert(float,@mac_acmount2)),3),@buyDifferenceAccountID,@notes2 + ' من حـ/' +@acco_name ,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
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
insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@entry_id,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),1,round(((convert(float,@total_amount)*convert(float,@mac_acmount2))-(convert(float,@mac_amount)*convert(float,@amount))),3),@sellDifferenceAccountID,@notes2+ ' الى حـ/' +@acco_name ,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@entry_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))
end
end
end
end;
GO
ALTER PROCEDURE [dbo].[sp_simpleti]
@thedate varchar(50),@notes varchar(max),@user_id bigint,@deb bigint,@entertime varchar(50),@theyear varchar(20)
,@amount varchar(50),@cu_id1 bigint,@cu_id2 bigint,@total_amount varchar(50),@cash_customer varchar(50),@price varchar(50)
,@prop varchar(50),@source varchar(50),@acco_id bigint,@acco_name varchar(100),@insert_type varchar(50),@buyDifferenceAccountID bigint=NULL,@sellDifferenceAccountID bigint=NULL
AS
IF (@insert_type='buy' AND ISNULL(@buyDifferenceAccountID,0)<=0) OR (@insert_type='sell' AND ISNULL(@sellDifferenceAccountID,0)<=0)
BEGIN
 RAISERROR(N'يجب تمرير معرف حساب فارق العملة من التهيئة الأساسية للنظام.',16,1); RETURN;
END;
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

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,(1 * @mac_amount*@amount)-@total_amount,@cu_id2,(1 * @mac_amount*@amount)-@total_amount,@buyDifferenceAccountID, 'شراء '+@amount+@currency_name + ' من حـ/' +@acco_name +' مقابل '+@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))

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

insert into tblentriesdetails ([ParentID],[Amount],[CurrencyID],[MCAmount],[AccountID],[Notes],[CostCenterID],[UserID],[EnterTime],[BranchID]) values(@ent_id,1*@total_amount-(1 * @mac_amount*@amount),@cu_id2,1*@total_amount-(1 * @mac_amount*@amount),@sellDifferenceAccountID, 'بيع  '+@amount+@currency_name + ' الى حـ/' +@acco_name +' مقابل '+@total_amount+' يمني //  ' +@notes,1,@user_id,@entertime,COALESCE((SELECT e.BranchID FROM dbo.tblEntries AS e WHERE e.ID=@ent_id),dbo.PetroXCurrentBranchID(),CONVERT(bigint,2)))


end
end;
GO
