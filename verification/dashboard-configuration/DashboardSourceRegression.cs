using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Web.Script.Serialization;
using dataAcess;
using Station_System.PL;

internal static class DashboardSourceRegression
{
    private static int passed;
    private static readonly List<string> checks=new List<string>();
    private static void Check(bool condition,string message) { if(!condition)throw new Exception(message); passed++; checks.Add(message); }
    private static void Execute(string connectionString,string sql)
    { using(var connection=new SqlConnection(connectionString)) { connection.Open(); using(var command=new SqlCommand(sql,connection){CommandTimeout=90})command.ExecuteNonQuery(); } }
    private static void User(long id,int group)
    {
        clsSettings.userID=id.ToString();
        Type program=typeof(DashboardRepository).Assembly.GetType("Station_System.Program",true);
        program.GetField("groupUser_id").SetValue(null,1); program.GetField("Perm_groupID").SetValue(null,group);
    }
    private static DashboardConfiguredValue Value(DashboardSnapshot snapshot,int id)
    { return snapshot.ConfiguredItems.Single(x=>x.Definition.Id==id); }
    private static string FixtureSql = @"
CREATE TABLE dbo.tblUsers(ID bigint PRIMARY KEY,UserName nvarchar(100),UserGroupID int,UserState nvarchar(20));
INSERT dbo.tblUsers VALUES(1,N'مدير الاختبار',1,N'ممكن'),(2,N'مستخدم الاختبار',1,N'ممكن');
CREATE TABLE dbo.tbl_PermissionsGroup_users(UserID bigint,GroupID int);
INSERT dbo.tbl_PermissionsGroup_users VALUES(1,1),(2,2);
CREATE TABLE dbo.tblPermissions(ID int,ObjectName nvarchar(100),thevalues nvarchar(100));
CREATE TABLE dbo.tblRols(PermissionID int,GroupID int,RolStatu int);
CREATE TABLE dbo.tblAccounts(ID bigint PRIMARY KEY,AccountNumber nvarchar(50),FatherNumber nvarchar(50),FatherID bigint,AccountName nvarchar(100),AccountType nvarchar(20));
INSERT dbo.tblAccounts VALUES(10,N'100',N'0',0,N'الحساب الرئيسي',N'رئيسي'),
 (11,N'110',N'100',10,N'الحساب الأول',N'فرعي'),(12,N'120',N'100',10,N'الحساب الثاني',N'فرعي'),
 (13,N'1001',N'0',0,N'حساب مستقل مشابه الرقم',N'فرعي'),(30,N'1237001',N'0',0,N'مخزن الاختبار',N'فرعي'),
 (40,N'431',N'0',0,N'المبيعات',N'فرعي'),(41,N'328',N'0',0,N'التكلفة',N'فرعي');
CREATE TABLE dbo.tblCurrencies(ID bigint,CurrencyName nvarchar(50)); INSERT dbo.tblCurrencies VALUES(1,N'ر.ي');
CREATE TABLE dbo.vewMain2(AccountID bigint,exchangeAmount decimal(28,8),theDate datetime,docType nvarchar(100));
INSERT dbo.vewMain2 VALUES(11,-100,'20261120',N'قيد'),(12,40,'20261121',N'قيد'),(13,999,'20261121',N'قيد'),
 (11,300,'20261122',N'قيد'),(40,120,'20261121',N'قيد'),(41,-30,'20261121',N'قيد');
CREATE TABLE dbo.tblMaterials(ID bigint,materialName nvarchar(100)); INSERT dbo.tblMaterials VALUES(1,N'ديزل');
CREATE TABLE dbo.tblStation_Tanks(ID bigint,tankName nvarchar(100),materialID bigint,capacityLiters decimal(18,3));
INSERT dbo.tblStation_Tanks VALUES(1,N'خزان ديزل',1,1000);
CREATE TABLE dbo.tblStation_TankMovements(tankID bigint,materialID bigint,direction int,quantityLiters decimal(18,3),movementDate datetime);
INSERT dbo.tblStation_TankMovements VALUES(1,1,1,500,'20261120'),(1,1,-1,200,'20261121');
CREATE TABLE dbo.tblEntries(ID bigint,theDate datetime); INSERT dbo.tblEntries VALUES(1,'20261120'),(2,'20261121');
CREATE TABLE dbo.tblStation_EntriesDetails(EntryID bigint,materialID bigint,storageID bigint,quitity decimal(18,3));
INSERT dbo.tblStation_EntriesDetails VALUES(1,1,30,10),(2,1,30,-3);
CREATE TABLE dbo.tblAmanatStore(materialID bigint,accountID bigint,quantity decimal(18,3),theDate datetime);
INSERT dbo.tblAmanatStore VALUES(1,30,2,'20261121');
";
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Run(string server,string output)
    {
        string database="PetroXDashboardSources_Test_"+Guid.NewGuid().ToString("N");
        string master=new SqlConnectionStringBuilder{DataSource=server,InitialCatalog="master",IntegratedSecurity=true,ConnectTimeout=8,Pooling=false}.ConnectionString;
        string test=new SqlConnectionStringBuilder(master){InitialCatalog=database}.ConnectionString;
        bool created=false;
        try
        {
            Execute(master,"CREATE DATABASE ["+database+"]"); created=true; Execute(test,FixtureSql);
            dataAccessLayer.con=new SqlConnection(test); clsSettings.generalCurrencyID="1"; User(1,1);
            var account=new DashboardItemDefinition{Title="حسابات مدين",SourceKind="Accounts",DisplayKind="Card",IconKey="customers",IsDebit=true,AccountIds=new List<long>{10,11},SortOrder=20};
            var credit=new DashboardItemDefinition{Title="حسابات دائن",SourceKind="Accounts",DisplayKind="Donut",IconKey="customers",AccountIds=new List<long>{10,11},SortOrder=21};
            var tanks=new DashboardItemDefinition{Title="الخزانات الحالية",SourceKind="Tanks",DisplayKind="Tanks",IconKey="fuel",SortOrder=22};
            var stock=new DashboardItemDefinition{Title="المخزون الحالي",SourceKind="Stock",DisplayKind="Table",IconKey="stock",SortOrder=23};
            DashboardConfigurationRepository.SaveItem(account); DashboardConfigurationRepository.SaveItem(credit);
            DashboardConfigurationRepository.SaveItem(tanks); DashboardConfigurationRepository.SaveItem(stock);
            int[] allowed={account.Id,credit.Id,tanks.Id,stock.Id,1,2};
            DashboardConfigurationRepository.SaveUserAccess(1,true,allowed);
            var period=new DashboardPeriod{Kind=DashboardPeriodKind.Day,Date=new DateTime(2026,11,21)};
            var snapshot=DashboardRepository.Load(period);
            Check(snapshot.Loaded && snapshot.ConfiguredItems.Count==6,"only granted items are loaded");
            Check(Value(snapshot,account.Id).Value==60m,"debit inverts cumulative account raw amount once");
            Check(Value(snapshot,credit.Id).Value==-60m,"credit retains cumulative negative raw amount");
            Check(Value(snapshot,account.Id).Points.Count==3,"parent and explicit child overlap is deduplicated");
            Check(!Value(snapshot,account.Id).Points.Any(p=>p.Label.Contains("مستقل")),"similar number prefix is not treated as a descendant");
            Check(Value(snapshot,tanks.Id).Value==300m,"tank source uses current signed tank movements");
            Check(Value(snapshot,tanks.Id).Points.Single().Capacity==1000m,"tank capacities are preserved");
            Check(Value(snapshot,stock.Id).Value==9m,"stock source includes signed inventory and custody quantities");
            Check(Value(snapshot,1).Value==120m && Value(snapshot,2).Value==30m,"builtin sales and debit cost retain original signs");
            Check(snapshot.Metrics[4].Value==null && snapshot.Payments==null && snapshot.Pumps==null,"ungranted legacy values are absent from snapshot");
            var old=new DashboardPeriod{Kind=DashboardPeriodKind.Day,Date=new DateTime(2026,11,18)};
            snapshot=DashboardRepository.Load(old);
            Check(Value(snapshot,tanks.Id).Value==300m && Value(snapshot,stock.Id).Value==9m,"old selected period does not alter current tank or inventory source");
            Check(Value(snapshot,account.Id).Value==0m,"account balances respect selected through-date");
            User(2,2); snapshot=DashboardRepository.Load(period);
            Check(snapshot.ConfiguredItems.Count==0,"unsaved user policy retains legacy default denial");
            User(1,1); DashboardConfigurationRepository.SaveUserAccess(2,true,new[]{account.Id,tanks.Id});
            User(2,2); snapshot=DashboardRepository.Load(period);
            Check(snapshot.ConfiguredItems.Count==2 && Value(snapshot,account.Id).Value==60m,"explicit administrator grants authorize dedicated dashboard sources");
            User(1,1); DashboardConfigurationRepository.SaveUserAccess(2,false,new[]{account.Id});
            User(2,2); snapshot=DashboardRepository.Load(period);
            Check(snapshot.ConfiguredItems.Count==0 && snapshot.Metrics.All(m=>m.Value==null),"disabled dashboard clears all previous values");
            User(1,1); DashboardConfigurationRepository.SaveUserAccess(1,false,allowed);
            snapshot=DashboardRepository.Load(period); Check(snapshot.ConfiguredItems.Count==0,"explicit denial is respected for administrator own dashboard");
            DashboardConfigurationRepository.SaveUserAccess(1,true,new[]{account.Id});
            Execute(test,"DELETE dbo.tblAccounts WHERE ID=10"); snapshot=DashboardRepository.Load(period);
            Check(Value(snapshot,account.Id).Value==null && Value(snapshot,account.Id).Points.Count==0,"deleted saved root makes source unavailable instead of silent zero");
            bool cancelled=false;
            using(var cancellation=new CancellationTokenSource()) { cancellation.Cancel(); try{DashboardRepository.Load(period,cancellation.Token);}catch(OperationCanceledException){cancelled=true;} }
            Check(cancelled,"cancelled refresh never reads configuration or publishes values");
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output,"source-load-"+server.Replace("\\","-").Replace(".","local")+".json"),new JavaScriptSerializer().Serialize(new{Passed=passed,Failed=0,Checks=checks,Server=server,ProductionDatabaseWrites=false,IsolatedDatabase=database}));
            Console.WriteLine("Passed="+passed+" Failed=0 Server="+server); return 0;
        }
        finally
        {
            if(dataAccessLayer.con!=null){dataAccessLayer.con.Dispose();dataAccessLayer.con=null;}
            SqlConnection.ClearAllPools();
            if(created && database.StartsWith("PetroXDashboardSources_Test_",StringComparison.Ordinal) && database.Length==61)
                Execute(master,"ALTER DATABASE ["+database+"] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE ["+database+"]");
        }
    }
    private static int Main(string[] args)
    {
        string runtime=Path.GetFullPath(args[0]);
        AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs e){string name=new AssemblyName(e.Name).Name;string path=Path.Combine(runtime,name+".dll");if(!File.Exists(path))path=Path.Combine(runtime,name+".exe");return File.Exists(path)?Assembly.LoadFrom(path):null;};
        Assembly.LoadFrom(Path.Combine(runtime,"PetroX.exe")); Assembly.LoadFrom(Path.Combine(runtime,"dataAcess.dll"));
        try{return Run(args[1],Path.GetFullPath(args[2]));}catch(Exception error){Console.Error.WriteLine(error);return 1;}
    }
}
