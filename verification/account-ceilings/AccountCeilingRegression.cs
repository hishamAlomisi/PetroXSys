using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using dataAcess;

internal static class AccountCeilingRegression
{
    private const string Master = @"Server=(localdb)\PetroXCeilingQA;Database=master;Integrated Security=true;Pooling=false";
    private static string target;
    private static int assertions;
    private static MethodInfo guard;

    private static void Check(bool value,string name)
    {
        if (!value) throw new Exception(name);
        Interlocked.Increment(ref assertions);
    }
    private static object Sql(SqlConnection db,SqlTransaction tx,string sql)
    {
        using(var cmd=new SqlCommand(sql,db,tx)) return cmd.ExecuteScalar();
    }
    private static object Standalone(string sql)
    {
        using(var db=new SqlConnection(target)){db.Open();return Sql(db,null,sql);}
    }
    private static int Execute(SqlConnection db,long entry,string plan,long user,Func<string,bool> confirm,
        Func<SqlConnection,SqlTransaction,int> write,SqlParameter[] parameters=null)
    {
        try { return (int)guard.Invoke(null,new object[]{db,(long?)entry,write,plan,user,confirm,parameters}); }
        catch(TargetInvocationException ex) { throw ex.InnerException; }
    }
    private static string Signed(decimal number) { return number.ToString(CultureInfo.InvariantCulture); }
    private static string Post(long account,decimal amount,decimal equivalent) { return AccountCeilingPosting.Line(account,amount,equivalent); }
    private static string WriteDocument(long account,decimal amount,decimal equivalent)
    {
        return @"INSERT dbo.tblEntries(Debited) VALUES(1);DECLARE @id bigint;SET @id=SCOPE_IDENTITY();
                INSERT dbo.tblEntriesDetails(ParentID,AccountID,Amount,MCAmount) VALUES(@id,"+account+","+Signed(amount)+","+Signed(equivalent)+@");
                INSERT dbo.MockInvoice VALUES(@id); INSERT dbo.MockStock VALUES(@id); INSERT dbo.MockAudit VALUES(@id); SELECT @id;";
    }
    private static string State() {return Convert.ToString(Standalone(@"SELECT CAST((SELECT COUNT(*) FROM dbo.tblEntries) AS varchar)+':'+
        CAST((SELECT COUNT(*) FROM dbo.tblEntriesDetails) AS varchar)+':'+CAST((SELECT COUNT(*) FROM dbo.MockInvoice) AS varchar)+':'+
        CAST((SELECT COUNT(*) FROM dbo.MockStock) AS varchar)+':'+CAST((SELECT COUNT(*) FROM dbo.MockAudit) AS varchar)"),CultureInfo.InvariantCulture);}
    private static void Scenario(string name,long user,long entry,string plan,bool prompt,bool approve,bool denied,string write,bool staged=false,SqlParameter[] parameters=null)
    {
        int calls=0,questions=0; bool stopped=false,permissionDenied=false;string before=State();
        using(var db=new SqlConnection(target))
        {
            db.Open();
            try
            {
                Execute(db,entry,plan,user,message=>{questions++;Check(message.Contains("مقدار التجاوز"),name+" message");return approve;},
                    (c,t)=>{calls++;Sql(c,t,write);return 1;},parameters);
            }
            catch(OperationCanceledException){stopped=true;}
            catch(InvalidOperationException ex){if(!ex.Message.Contains("لا تملك صلاحية"))throw;permissionDenied=stopped=true;}
            Check(Convert.ToInt32(Sql(db,null,"SELECT CASE WHEN OBJECT_ID('tempdb..#PetroXLimits') IS NULL THEN 1 ELSE 0 END"))==1,name+" temp cleanup");
        }
        Check(questions==(prompt?1:0),name+" question count"); Check(denied==permissionDenied,name+" permission");
        bool expectStop=denied || (prompt&&!approve);
        Check(stopped==expectStop,name+" disposition");
        Check(calls==(staged || !expectStop?1:0),name+" write boundary");
        if(expectStop) Check(before==State(),name+" whole document rejection");
    }

    private static void ReceiptScreen()
    {
        var assembly=typeof(AccountCeilingPosting).Assembly;
        var valuesType=assembly.GetType("dataAcess.forms.ReceiptValues",true);
        var save=assembly.GetType("dataAcess.forms.ReceiptStore",true).GetMethod("Save");
        var values=Activator.CreateInstance(valuesType);
        foreach(var pair in new System.Collections.Generic.Dictionary<string,object>{
            {"Amount",50m},{"Rate",2m},{"Currency",2L},{"Fund",15L},{"Account",12L},{"Date",DateTime.Today},
            {"Notes","receipt"},{"Handler",""},{"AccountName","Account"},{"FundName","Fund"}})
            valuesType.GetField(pair.Key).SetValue(values,pair.Value);
        clsSettings.userID="3";
        using(dataAccessLayer.con=new SqlConnection(target))
        {
            save.Invoke(null,new object[]{null,values});
            long entry=Convert.ToInt64(Standalone("SELECT EntryID FROM dbo.tblReceiving"));
            Check(Convert.ToDecimal(Standalone("SELECT SUM(MCAmount) FROM dbo.vewMain2 WHERE AccountID=15"))==-100,"receipt signed journal");
            valuesType.GetField("Amount").SetValue(values,55m);
            save.Invoke(null,new object[]{entry,values});
            Check(Convert.ToDecimal(Standalone("SELECT PayAmount FROM dbo.tblReceiving"))==55,"receipt edit excludes header");
            Check(Convert.ToInt32(Standalone("SELECT COUNT(*) FROM dbo.tblHistory"))==1,"accepted receipt audit");
            valuesType.GetField("Amount").SetValue(values,56m);
            foreach (object id in new object[]{entry,null})
            {
                bool denied=false;
                try {save.Invoke(null,new object[]{id,values});}
                catch(TargetInvocationException ex){denied=ex.InnerException.Message.Contains("لا تملك صلاحية");}
                Check(denied,"receipt mandatory block");
            }
            Check(Convert.ToDecimal(Standalone("SELECT PayAmount FROM dbo.tblReceiving"))==55 &&
                Convert.ToInt32(Standalone("SELECT COUNT(*) FROM dbo.tblReceiving"))==1 &&
                Convert.ToInt32(Standalone("SELECT COUNT(*) FROM dbo.tblHistory"))==1,"denied receipt history and voucher unchanged");
        }
    }

    private static void Run(string release)
    {
        guard=typeof(AccountCeilingPosting).GetMethod("Execute",BindingFlags.Static|BindingFlags.NonPublic).MakeGenericMethod(typeof(int));
        string dbName="PetroX_CeilingTest_"+Guid.NewGuid().ToString("N");
        using(var master=new SqlConnection(Master))
        {
            master.Open();
            Sql(master,null,"CREATE DATABASE ["+dbName+"]");
            try
            {
                target=new SqlConnectionStringBuilder(Master){InitialCatalog=dbName}.ConnectionString;
                Standalone(@"CREATE TABLE dbo.tblAccounts(ID bigint PRIMARY KEY, AccountName nvarchar(100));
                    CREATE TABLE dbo.tblAccountsSlating(ID bigint IDENTITY PRIMARY KEY, AccountID bigint, Amount float);
                    CREATE TABLE dbo.tblEntries(ID bigint IDENTITY PRIMARY KEY, Debited int);
                    CREATE TABLE dbo.tblEntriesDetails(ID bigint IDENTITY(1001,1) PRIMARY KEY, ParentID bigint,AccountID bigint,Amount float,MCAmount float,CurrencyID bigint NULL);
                    CREATE TABLE dbo.tblCurrencies(ID bigint PRIMARY KEY,ExchangePrice float);
                    CREATE TABLE dbo.tblUsers(ID bigint PRIMARY KEY,UserName nvarchar(100));
                    CREATE TABLE dbo.tbl_PermissionsGroup(ID bigint PRIMARY KEY,GroupName nvarchar(100));
                    CREATE TABLE dbo.tbl_PermissionsGroup_users(UserID bigint,GroupID bigint);
                    CREATE TABLE dbo.tblPermissions(ID bigint PRIMARY KEY,TheValues varchar(80));
                    CREATE TABLE dbo.tblRols(GroupID bigint,PermissionID bigint,RolStatu bigint);
                    CREATE TABLE dbo.MockInvoice(ID bigint); CREATE TABLE dbo.MockStock(ID bigint); CREATE TABLE dbo.MockAudit(ID bigint);
                    INSERT dbo.tblAccounts VALUES(10,N'الحساب المدين'),(11,N'الحساب الدائن'),(12,N'بدون سقف'),(13,N'صفر'),(14,N'متزامن');
                    INSERT dbo.tblAccountsSlating VALUES(10,999999),(10,10000),(11,10000),(13,0),(14,100);
                    INSERT dbo.tblUsers VALUES(3,N'موظف'),(4,N'مدير النظام'),(5,N'بالاسم'),(6,N'برقم المجموعة'),(7,N'بالإذن'),(8,N'موقوف الإذن');
                    INSERT dbo.tbl_PermissionsGroup VALUES(1,N'مجموعة رقم واحد'),(2,N'مدراء النظام'),(5,N'المحاسبون'),(6,N'بلا إذن');
                    INSERT dbo.tbl_PermissionsGroup_users VALUES(3,6),(5,2),(6,1),(7,6),(7,5),(8,6);
                    INSERT dbo.tblPermissions VALUES(9,'tS_slating'),(10,'different_permission');
                    INSERT dbo.tblRols VALUES(5,9,1),(6,9,0),(6,10,1);
                    INSERT dbo.tblCurrencies VALUES(1,1),(2,2);
                    INSERT dbo.tblEntries VALUES(1),(1);
                    INSERT dbo.tblEntriesDetails(ParentID,AccountID,Amount,MCAmount,CurrencyID) VALUES(1,10,-3000,-3000,1),(2,11,3000,3000,1);");
                Standalone(@"CREATE VIEW dbo.vewMain2 AS SELECT d.AccountID,e.ID EntryID,ROUND(d.MCAmount,3) MCAmount
                              FROM dbo.tblEntriesDetails d JOIN dbo.tblEntries e ON e.ID=d.ParentID WHERE e.Debited=1");
                const string noop="SELECT 1";
                Scenario("exact debit capacity",3,0,Post(10,-7000,-7000),false,false,false,noop);
                Scenario("exact credit capacity",3,0,Post(11,-13000,-13000),false,false,false,noop);
                Scenario("credit above cap",7,0,Post(11,-13000.01m,-13000.01m),true,false,false,noop);
                Scenario("unlimited debit",3,0,Post(12,-999999,-999999),false,false,false,noop);
                Scenario("credit excluded even with negative equivalent",3,0,Post(13,1,-100000),false,false,false,noop);
                Scenario("uncapped and capped on one document",3,0,Post(10,-4000,-4000)+Post(12,-100000,-100000)+Post(10,-3000.10m,-3000.10m),false,false,true,WriteDocument(10,-1,-1));
                Scenario("zero cap",8,0,Post(13,-1,-1),false,false,true,noop);
                Scenario("foreign currency",3,0,AccountCeilingPosting.CurrencyLine("10","3501","2",-1),false,false,true,noop);
                foreach(long authorized in new long[]{4,5,6,7})
                    Scenario("authorized refusal "+authorized,authorized,0,Post(10,-7001,-7001),true,false,false,WriteDocument(10,-7001,-7001));
                Scenario("multiple capped accounts one question",4,0,Post(10,-7001,-7001)+Post(13,-1,-1),true,false,false,noop);
                Scenario("edit excludes original entry",3,1,Post(10,-10000,-10000),false,false,false,noop);
                Scenario("edit refusal preserves original",4,1,Post(10,-10001,-10001),true,false,false,
                    "DELETE dbo.tblEntriesDetails WHERE ParentID=1; DELETE dbo.tblEntries WHERE ID=1;");
                Check(Convert.ToDecimal(Standalone("SELECT MCAmount FROM dbo.tblEntriesDetails WHERE ParentID=1"))==-3000,"old entry preserved");
                Scenario("draft siblings included",4,1,AccountCeilingPosting.DetailPlan(10,"-7001","-7001"),true,false,false,noop);
                Scenario("edited detail excludes only itself",3,1,AccountCeilingPosting.DetailPlan(10,"-10000","-10000",1001),false,false,false,noop);
                Scenario("draft release",3,1,AccountCeilingPosting.ExistingDocumentDebits,false,false,false,noop);
                foreach(long authorized in new long[]{4,5,6,7})
                    Scenario("authorized approval "+authorized,authorized,0,Post(13,-1,-1),true,true,false,WriteDocument(13,-1,-1));
                Check(Convert.ToInt32(Standalone("SELECT COUNT(*) FROM dbo.MockStock"))==4 && Convert.ToInt32(Standalone("SELECT COUNT(*) FROM dbo.MockAudit"))==4,"approved all tables");

                var type=Assembly.LoadFrom(Path.Combine(release,"PetroX.exe")).GetType("Station_System.BL.LegacyCeilingPlans",true);
                Func<string,bool,string> projection=(method,flag)=>(string)type.GetMethod(method,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{flag});
                var args=new[]{new SqlParameter("@amount","3501"),new SqlParameter("@currency_id",2),new SqlParameter("@from_acco_id",10),new SqlParameter("@to_acco_id",12),new SqlParameter("@deff","3501")};
                Scenario("procedure voucher",3,0,projection("Voucher",false),false,false,true,noop,false,args);
                Scenario("inventory positive amount",3,0,projection("Voucher",true),false,false,true,noop,false,args);
                args[0].Value="-3501";Scenario("inventory reverses accounts",3,0,projection("Voucher",true),false,false,false,noop,false,args);
                var fx=new[]{new SqlParameter("@amount",3501d),new SqlParameter("@cu_id1",2),new SqlParameter("@cu_id2",1),new SqlParameter("@total_amount",7002d),new SqlParameter("@acco_id",10),new SqlParameter("@deffid",13)};
                var currency=type.GetMethod("Currency",BindingFlags.Static|BindingFlags.NonPublic);
                Scenario("exchange purchase",3,0,(string)currency.Invoke(null,new object[]{true,false,true}),false,false,true,noop,false,fx);
                Scenario("exchange edit original rate",3,1,(string)currency.Invoke(null,new object[]{true,true,true}),false,false,false,noop,false,fx);

                var transferParams=new[]{new SqlParameter("@Transfer_amount", "6000"),new SqlParameter("@incomming_comm","1050"),
                    new SqlParameter("@Outgoing_comm","30"),new SqlParameter("@incommingComm_currencyID",1),new SqlParameter("@OutgoingComm_currencyID",1),
                    new SqlParameter("@Transfer_currencyID",1),new SqlParameter("@incommingAccoID",10),new SqlParameter("@OutAgen_id",12),
                    new SqlParameter("@process_type","insert"),new SqlParameter("@insert_type","outgoing"),new SqlParameter("@incomming_id",1),
                    new SqlParameter("@outgoing_id",2)};
                Scenario("transfer combines principal and fee",3,0,projection("Transfer",false),false,false,true,noop,false,transferParams);
                transferParams[3].Value=2;transferParams[1].Value="501";
                Scenario("transfer foreign fee",3,0,projection("Transfer",false),false,false,true,noop,false,transferParams);
                Scenario("transfer edit excludes both original parents",3,0,projection("Transfer",true),false,false,false,noop,false,transferParams);
                var gold=type.GetMethod("CurrencyDocument",BindingFlags.Static|BindingFlags.NonPublic);
                object[] mode={"updatefirstamount",true,0L,"1"};
                var goldArgs=new[]{new SqlParameter("@amount",3501d),new SqlParameter("@total_amount",SqlDbType.Float){Value=0d},new SqlParameter("@cu_id1",2),
                    new SqlParameter("@cu_id2",1),new SqlParameter("@acco_id",10),new SqlParameter("@source","12")};
                string appendPlan=(string)gold.Invoke(null,mode);
                Check((long)mode[2]==1,"legacy append resolves header");
                Scenario("appended line includes existing debits",3,1,appendPlan,false,false,true,noop,false,goldArgs);
                Standalone("CREATE PROCEDURE dbo.MockLegacy AS "+WriteDocument(10,-7001,-7001));
                Scenario("installed procedure rollback",3,0,null,false,false,true,"EXEC dbo.MockLegacy",true);
                Scenario("installed procedure approval",7,0,null,true,true,false,"EXEC dbo.MockLegacy",true);
                Check(Convert.ToInt32(Standalone("SELECT COUNT(*) FROM dbo.MockStock"))==5,"legacy transaction committed once");
                Standalone(@"INSERT dbo.tblAccounts VALUES(15,N'صندوق السند'),(16,N'كسور');
                    INSERT dbo.tblAccountsSlating VALUES(15,110),(16,10000);
                    INSERT dbo.tblEntriesDetails(ParentID,AccountID,Amount,MCAmount) VALUES(1,16,-2999.9,-2999.9);");
                Scenario("fractional exact boundary",3,0,AccountCeilingPosting.CurrencyLine("16","7000.1","1",-1),false,false,false,noop);
                Scenario("fractional over boundary",3,0,Post(16,-7000.10001m,-7000.10001m),false,false,true,noop);
                Standalone(@"ALTER TABLE dbo.tblEntries ADD EntryNumber bigint,DocNumber bigint,DocType nvarchar(100),DocID bigint,TheDate datetime,
                    Notes nvarchar(500),UserID bigint,Prints int,EnterTime nvarchar(100),TheYear int;
                    ALTER TABLE dbo.tblEntriesDetails ADD Notes nvarchar(500),CostCenterID bigint,UserID bigint,EnterTime nvarchar(100);
                    ALTER TABLE dbo.tblCurrencies ADD CurrencyName nvarchar(100);
                    CREATE TABLE dbo.tblReceiving(ID bigint IDENTITY PRIMARY KEY,TheNumber bigint,ThePay nvarchar(50),PayAmount float,PayCurrencyID bigint,
                    AccountAmount float,AccountCurrencyID bigint,ToAccountID bigint,TheDate varchar(20),Notes nvarchar(500),Monawalat nvarchar(200),
                    FromAccountID bigint,ChequeNumber varchar(50),ChequeDate varchar(50),ChequeBank varchar(50),UserID bigint,Prints int,
                    EnterTime nvarchar(100),EntryID bigint,TheYear int);
                    CREATE TABLE dbo.tblHistory(DocID bigint,OpType nvarchar(100),DocType nvarchar(100),columnsname nvarchar(max),
                    Description nvarchar(max),DescriptionNew nvarchar(max),TheDate datetime,UserID bigint,EnterTime nvarchar(100));");
                ReceiptScreen();
                bool rolledBack=false;string previous=State();
                using(var db=new SqlConnection(target))
                {
                    db.Open();
                    try { Execute(db,0,Post(12,-1,-1),3,m=>false,(c,t)=>{
                        Sql(c,t,WriteDocument(12,-1,-1));
                        throw new InvalidOperationException("side table failure");
                    }); } catch(InvalidOperationException ex){rolledBack=ex.Message=="side table failure";}
                }
                Check(rolledBack && previous==State(),"mid-document failure rolls back every table");
                var start=new ManualResetEventSlim(false);int accepted=0,rejected=0;
                Action worker=()=>{using(var db=new SqlConnection(target)){db.Open();start.Wait();
                    try { Execute(db,0,Post(14,-60,-60),3,m=>{throw new Exception("unexpected question");},(c,t)=>{Thread.Sleep(60);Sql(c,t,WriteDocument(14,-60,-60));return 1;});Interlocked.Increment(ref accepted); }
                    catch(InvalidOperationException ex){if(!ex.Message.Contains("لا تملك"))throw;Interlocked.Increment(ref rejected);}
                }};
                var first=Task.Run(worker);var second=Task.Run(worker);start.Set();Task.WaitAll(first,second);
                Check(accepted==1 && rejected==1 && Convert.ToDecimal(Standalone("SELECT SUM(MCAmount) FROM dbo.vewMain2 WHERE AccountID=14"))==-60,"concurrent limit");
            }
            finally { Sql(master,null,"DROP DATABASE ["+dbName+"]"); }
        }
        Console.WriteLine("PASS - "+assertions+" assertions");
    }
    public static int Main(string[] args)
    {
        string release=Path.GetFullPath(args[0]);
        AppDomain.CurrentDomain.AssemblyResolve+=(sender,e)=>{string file=Path.Combine(release,new AssemblyName(e.Name).Name+".dll");return File.Exists(file)?Assembly.LoadFrom(file):null;};
        try { Run(release); return 0; } catch(Exception ex){Console.Error.WriteLine(ex); return 1;}
    }
}
