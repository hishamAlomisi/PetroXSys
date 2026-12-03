using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using dataAcess;
using dataAcess.forms;

internal static class MultiReceiptSqlRegression
{
    private static readonly BindingFlags flags=BindingFlags.Static|BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    private static Type store;
    private static SqlConnection connection;
    private static int passed;
    private static object Call(string method,params object[] args){try{return store.GetMethod(method,flags).Invoke(null,args);}catch(TargetInvocationException exception){throw exception.InnerException;}}
    private static object Field(object owner,string name){return owner.GetType().GetField(name,flags).GetValue(owner);}
    private static void Check(bool value,string message){if(!value)throw new InvalidOperationException(message);passed++;Console.WriteLine("PASS "+message);}
    private static void Reject(Action action,string message){try{action();}catch(InvalidOperationException){Check(true,message);return;}throw new InvalidOperationException("Expected rejection: "+message);}
    private static object Scalar(string sql){using(var command=new SqlCommand(sql,connection))return command.ExecuteScalar();}
    private static void Execute(string sql){using(var command=new SqlCommand(sql,connection)){command.CommandTimeout=40;command.ExecuteNonQuery();}}
    private const string Fixture=@"
CREATE TABLE dbo.tblAccounts(ID bigint PRIMARY KEY,AccountNumber varchar(100),AccountName nvarchar(250),AccountType nvarchar(30));
CREATE TABLE dbo.tblCurrencies(ID bigint PRIMARY KEY,CurrencyName nvarchar(100),ExchangePrice float);
CREATE TABLE dbo.tblMaterials(ID bigint PRIMARY KEY);
CREATE TABLE dbo.tblUsers(ID bigint PRIMARY KEY,UserName nvarchar(100));
CREATE TABLE dbo.tblEntries(ID bigint IDENTITY PRIMARY KEY,EntryNumber bigint,DocNumber bigint,DocType nvarchar(100),DocID bigint,TheDate datetime,Notes nvarchar(1500),UserID bigint,Debited int,Prints int,EnterTime varchar(50),TheYear bigint);
CREATE TABLE dbo.tblEntriesDetails(ID bigint IDENTITY PRIMARY KEY,ParentID bigint NOT NULL REFERENCES dbo.tblEntries(ID) ON DELETE CASCADE,Amount float,CurrencyID bigint,MCAmount float,AccountID bigint,Notes nvarchar(max),CostCenterID bigint,UserID bigint,EnterTime varchar(50));
CREATE TABLE dbo.tblHistory(ID bigint IDENTITY PRIMARY KEY,DocID bigint,OpType nvarchar(50),DocType nvarchar(100),columnsname nvarchar(max),Description nvarchar(max),DescriptionNew nvarchar(max),TheDate datetime,UserID bigint,EnterTime varchar(50));
CREATE TABLE dbo.tblAccountsSlating(ID bigint IDENTITY PRIMARY KEY,AccountID bigint,Amount float);
CREATE TABLE dbo.tblPermissions(ID bigint IDENTITY PRIMARY KEY,ObjectName nvarchar(100),TheValues nvarchar(100),ObjectArabic nvarchar(100),ValueArabic nvarchar(100),ObjectType nvarchar(100),Images varchar(10));
CREATE TABLE dbo.tblRols(ID bigint IDENTITY PRIMARY KEY,PermissionID bigint,GroupID bigint,RolStatu int);
CREATE TABLE dbo.tbl_PermissionsGroup_users(ID bigint IDENTITY PRIMARY KEY,GroupID bigint,UserID bigint);
INSERT dbo.tblAccounts VALUES(101,'1211001',N'الصندوق الأول',N'فرعي'),(102,'1211002',N'الصندوق الثاني',N'فرعي'),(201,'21001',N'محمد أحمد',N'فرعي'),(202,'21002',N'أحمد علي',N'فرعي'),(300,'300',N'حساب رئيسي',N'رئيسي');
INSERT dbo.tblCurrencies VALUES(1,N'يمني',1),(2,N'سعودي',3.75);
INSERT dbo.tblUsers VALUES(3,N'مدير النظام'),(4,N'مستخدم آخر');
INSERT dbo.tblPermissions VALUES(N'frm_container',N'سندقبضعملاءToolStripMenuItem',N'الصفحة الرئيسية',N'سند قبض عملاء',N'System.Windows.Forms.ToolStripMenuItem','6');
INSERT dbo.tblRols VALUES(1,1,1),(1,2,0);
INSERT dbo.tblEntries(EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear)
VALUES(900,900,N'قيد بسيط',900,'20260101',N'مستند آخر',3,1,0,'2026-01-01',2026);
";
    private static void Cases()
    {
        clsSettings.userID="3";clsSettings.fundsAccounts="1211";
        frmMultiReceipt.PrepareDatabase();frmMultiReceipt.PrepareDatabase();
        NavigationOrderSqlRegression.Run(connection, Check);
        Check(Convert.ToInt32(Scalar("SELECT COUNT(*) FROM petrox_api.SchemaMigrations WHERE Name=N'Accounting/004-multiple-receipts.sql'"))==1,"versioned migration applies once");
        Check(Convert.ToInt32(Scalar("SELECT RolStatu FROM dbo.tblRols r JOIN dbo.tblPermissions p ON p.ID=r.PermissionID WHERE p.TheValues=N'multiReceiptToolStripMenuItem' AND r.GroupID=2"))==0,"new menu retains existing denied permission");
        long entry=Convert.ToInt64(Call("Create",101L,0L,new DateTime(2026,6,3),"ملاحظة الرأس"));
        object header=Call("Load",entry);
        Check(entry>0 && (long)Field(header,"Number")==1 && !(bool)Field(header,"Posted"),"new header receives independent number and remains unposted");
        Check(entry!=(long)Field(header,"Number"),"global entry identity is independent of printed document number");
        long empty=Convert.ToInt64(Call("Create",101L,0L,new DateTime(2026,6,4),""));object emptyHeader=Call("Load",empty);
        Check((long)Field(emptyHeader,"Number")==2,"next document number follows previous document");
        Reject(()=>Call("Post",emptyHeader,true),"empty document cannot post");
        var line=new MultiReceiptLine();line.Restore(100,2,3.75m,375,1,1,201,"بيان الصف");
        var saved=(MultiReceiptLine)Call("SaveLine",header,line);
        Check(saved.ID>0 && saved.DebitDetailID>0 && saved.CreditDetailID>0 && saved.EnterTime.HasValue,"line returns actual identities and insertion timestamp");
        Check(Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.tblEntriesDetails WHERE ParentID="+entry))==2,"exactly two accounting rows per saved line");
        Check(Convert.ToDouble(Scalar("SELECT Amount FROM dbo.tblEntriesDetails WHERE ID="+saved.DebitDetailID))==-100 && Convert.ToDouble(Scalar("SELECT MCAmount FROM dbo.tblEntriesDetails WHERE ID="+saved.DebitDetailID))==-375,"cash debit stores negative original and base amounts");
        Check(Convert.ToDouble(Scalar("SELECT Amount FROM dbo.tblEntriesDetails WHERE ID="+saved.CreditDetailID))==375 && Convert.ToDouble(Scalar("SELECT MCAmount FROM dbo.tblEntriesDetails WHERE ID="+saved.CreditDetailID))==375,"account credit stores positive converted and base amounts");
        Check(Convert.ToInt64(Scalar("SELECT CurrencyID FROM dbo.tblEntriesDetails WHERE ID="+saved.DebitDetailID))==2 && Convert.ToInt64(Scalar("SELECT CurrencyID FROM dbo.tblEntriesDetails WHERE ID="+saved.CreditDetailID))==1,"journal legs retain their own currencies");
        string debitNote=Convert.ToString(Scalar("SELECT Notes FROM dbo.tblEntriesDetails WHERE ID="+saved.DebitDetailID));
        Check(debitNote=="مقابل سند قبض من حساب (محمد أحمد) بيان الصف ملاحظة الرأس","cash receipt note contains receipt wording, selected account, row note, header note in order");
        Check(Convert.ToString(Scalar("SELECT EnterTime FROM dbo.tblEntriesDetails WHERE ID="+saved.DebitDetailID))==Convert.ToString(Scalar("SELECT EnterTime FROM dbo.tblEntriesDetails WHERE ID="+saved.CreditDetailID)),"both legs use one insertion timestamp");
        saved.Amount=200;var edited=(MultiReceiptLine)Call("SaveLine",header,saved);
        Check(edited.ID==saved.ID && edited.DebitDetailID==saved.DebitDetailID && edited.CreditDetailID==saved.CreditDetailID && edited.AccountAmount==750,"editing updates original row and both original legs");
        Check(edited.EnterTime==saved.EnterTime && Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.tblEntriesDetails WHERE ParentID="+entry))==2,"editing preserves insertion timestamp and row count");
        Reject(()=>Call("SaveLine",header,saved),"stale row version cannot overwrite newer edits");
        Execute(@"CREATE TRIGGER dbo.QA_FailCreditUpdate ON dbo.tblEntriesDetails AFTER UPDATE AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE Amount>0) BEGIN RAISERROR('QA update rollback',16,1);ROLLBACK TRANSACTION; END END");
        bool updateRejected=false;edited.Amount=300;
        try {Call("SaveLine",header,edited);}catch(SqlException){updateRejected=true;}finally{Execute("DROP TRIGGER dbo.QA_FailCreditUpdate");}
        Check(updateRejected && Convert.ToDouble(Scalar("SELECT Amount FROM dbo.tblEntriesDetails WHERE ID="+edited.DebitDetailID))==-200 && Convert.ToDecimal(Scalar("SELECT Amount FROM dbo.[سند صرف متعدد] WHERE ID="+edited.ID))==200,"failed credit update rolls back earlier debit update and source row");
        edited=((List<MultiReceiptLine>)Call("Lines",entry))[0];
        var invalid=new MultiReceiptLine();invalid.Restore(10,2,3.75m,10,1,1,202,"");Reject(()=>Call("SaveLine",header,invalid),"unbalanced source row is rejected before writing");
        Execute(@"CREATE TRIGGER dbo.QA_FailCredit ON dbo.tblEntriesDetails AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE Amount>0) BEGIN RAISERROR('QA rollback',16,1);ROLLBACK TRANSACTION; END END");
        bool rejected=false;try {var fail=new MultiReceiptLine();fail.Restore(10,1,1,10,1,1,202,"");Call("SaveLine",header,fail);}catch(SqlException){rejected=true;}finally{Execute("DROP TRIGGER dbo.QA_FailCredit");}
        Check(rejected && Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.tblEntriesDetails WHERE ParentID="+entry))==2 && Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.[سند صرف متعدد] WHERE EntryID="+entry))==1,"failed second leg rolls back first leg and source row");
        var second=new MultiReceiptLine();second.Restore(20,1,1,20,1,1,202,"صف آخر");var secondSaved=(MultiReceiptLine)Call("SaveLine",header,second);
        Check(secondSaved.ID!=edited.ID && Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.tblEntriesDetails WHERE ParentID="+entry))==4,"multiple source rows retain separate accounting pairs");
        Call("Update",header,102L,7L,new DateTime(2026,7,4),"ملاحظة معدلة");object changed=Call("Load",entry);
        Check((long)Field(changed,"FundID")==102 && (long)Field(changed,"BranchID")==7 && Convert.ToInt64(Scalar("SELECT AccountID FROM dbo.tblEntriesDetails WHERE ID="+edited.DebitDetailID))==102,"header fund change propagates to cash leg");
        Check(Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.tblEntriesDetails WHERE ParentID="+entry+" AND Amount<0 AND AccountID=102"))==2,"header fund change updates all receipt rows");
        Check(Convert.ToString(Scalar("SELECT Notes FROM dbo.tblEntriesDetails WHERE ID="+edited.CreditDetailID)).Contains("ملاحظة معدلة"),"header note change propagates to account leg");
        Check(Convert.ToString(Scalar("SELECT Notes FROM dbo.tblEntriesDetails WHERE ID="+edited.DebitDetailID))=="مقابل سند قبض من حساب (محمد أحمد) بيان الصف ملاحظة معدلة","header edit rebuilds cash receipt note with account, row note and updated header note");
        Reject(()=>Call("SaveLine",header,edited),"stale header cannot change details");
        Call("Post",changed,true);object posted=Call("Load",entry);Check((bool)Field(posted,"Posted"),"posting sets Debited=1");
        Reject(()=>Call("SaveLine",posted,edited),"posted line edit rejected");Reject(()=>Call("DeleteLine",posted,edited),"posted line deletion rejected");Reject(()=>Call("Delete",posted),"posted document deletion rejected");Reject(()=>Call("Update",posted,101L,0L,DateTime.Today,""),"posted header edit rejected");
        Call("Post",posted,false);object reopened=Call("Load",entry);Check(!(bool)Field(reopened,"Posted"),"unposting sets Debited=0");
        var rows=(List<MultiReceiptLine>)Call("Lines",entry);Check(rows.Count==2 && rows[0].ID==edited.ID && rows[1].ID==secondSaved.ID,"reopening loads exactly source rows for this entry");Call("DeleteLine",reopened,rows[0]);
        Check(Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.tblEntriesDetails WHERE ParentID="+entry))==2,"deleting one row preserves the other row and its pair");Call("DeleteLine",reopened,rows[1]);
        Check(Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.tblEntriesDetails WHERE ParentID="+entry))==0 && Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.[سند صرف متعدد] WHERE EntryID="+entry))==0,"line delete removes both linked accounting legs");
        Reject(()=>Call("Post",reopened,true),"last line removal prevents posting");
        clsSettings.userID="4";Reject(()=>Call("Load",empty),"ordinary user cannot load another user's document");clsSettings.userID="3";
        var tasks=Enumerable.Range(0,6).Select(index=>Task.Factory.StartNew(()=>Convert.ToInt64(Call("Create",101L,0L,new DateTime(2026,8,1),"parallel")))).ToArray();Task.WaitAll(tasks);
        Check(tasks.Select(task=>(long)Field(Call("Load",task.Result),"Number")).Distinct().Count()==6,"concurrent creation generates unique sequential numbers");
        Call("Delete",reopened);Call("Delete",emptyHeader);Check(Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.tblEntries WHERE ID IN("+entry+","+empty+")"))==0,"document delete removes only its own header");
        Check(Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.tblHistory"))==10,"successful mutations retain audit history and failed transactions leave none");
        Check(Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.tblEntries WHERE DocType=N'قيد بسيط' AND DocID=900"))==1,"unrelated document remains unchanged");
    }
    private static int Run(string[] args)
    {
        store=typeof(frmMultiReceipt).Assembly.GetType("dataAcess.forms.MultiReceiptStore",true);
        string database="PetroX_MultiReceipt_QA_"+Guid.NewGuid().ToString("N");string folder=Path.GetFullPath(args[2]);
        if(!folder.StartsWith(Path.GetFullPath(args[3])+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Fixture files must stay in the workspace.");
        Directory.CreateDirectory(folder);string mdf=Path.Combine(folder,database+".mdf"),ldf=Path.Combine(folder,database+".ldf");
        string master="Data Source="+args[1]+";Initial Catalog=master;Integrated Security=SSPI;Connect Timeout=8;Pooling=false";bool created=false;
        using(var admin=new SqlConnection(master))
        {
            admin.Open();
            try
            {
                using(var command=new SqlCommand("CREATE DATABASE ["+database+"] ON PRIMARY(NAME=N'"+database+"',FILENAME=N'"+mdf.Replace("'","''")+"') LOG ON(NAME=N'"+database+"_log',FILENAME=N'"+ldf.Replace("'","''")+"')",admin)){command.CommandTimeout=60;command.ExecuteNonQuery();created=true;}
                using(connection=new SqlConnection(master.Replace("Initial Catalog=master","Initial Catalog="+database)))
                {
                    connection.Open();if(Convert.ToString(Scalar("SELECT DB_NAME()"))!=database)throw new InvalidOperationException("Wrong fixture target.");Execute(Fixture);
                    dataAccessLayer.con=new SqlConnection(connection.ConnectionString);Cases();
                }
                File.WriteAllText(Path.Combine(args[4],"multiple-receipt-sql-results.txt"),"Passed="+passed+"; Failed=0; IsolatedDatabase=true; UserDatabaseAccess=false");Console.WriteLine("Passed="+passed+" Failed=0 (isolated SQL fixture)");return 0;
            }
            finally
            {
                SqlConnection.ClearAllPools();
                if(created && database.StartsWith("PetroX_MultiReceipt_QA_",StringComparison.Ordinal) && database.Length==55)
                    using(var command=new SqlCommand("ALTER DATABASE ["+database+"] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;DROP DATABASE ["+database+"]",admin))command.ExecuteNonQuery();
            }
        }
    }
    private static int Main(string[] args)
    {
        AppDomain.CurrentDomain.AssemblyResolve+=(sender,eventArgs)=>{string path=Path.Combine(args[0],new AssemblyName(eventArgs.Name).Name+".dll");return File.Exists(path)?Assembly.LoadFrom(path):null;};
        try {Assembly.LoadFrom(Path.Combine(args[0],"dataAcess.dll"));return Run(args);}catch(Exception exception){Console.Error.WriteLine(exception);return 1;}
    }
}
