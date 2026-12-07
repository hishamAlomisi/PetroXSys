using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using dataAcess.classes;
using PetroX.Database;

namespace dataAcess.forms
{
    internal sealed class MultiReceiptHeader
    {
        public long EntryID, Number, FundID, BranchID, UserID;
        public DateTime Date;
        public string Notes, FundName, UserName;
        public bool Posted;
        public byte[] Version;
    }

    internal static class MultiReceiptStore
    {
        internal const string DocumentType="سند قبض متعدد";
        private const string Headers=@"SELECT e.ID EntryID,e.DocID Number,e.TheDate,e.Notes,e.UserID,e.Debited,
            h.FundID,ISNULL(h.BranchID,0) BranchID,h.Version,a.AccountName FundName,u.UserName
            FROM dbo.tblEntries e JOIN dbo.tblMultiReceiptHeaders h ON h.EntryID=e.ID
            JOIN dbo.tblAccounts a ON a.ID=h.FundID LEFT JOIN dbo.tblUsers u ON u.ID=e.UserID";
        private static long UserID => Convert.ToInt64(clsSettings.userID);
        internal static void EnsureSchema()
        {
            const string key="Accounting/004-multiple-receipts.sql";
            var scripts=SchemaMigrationRunner.EmbeddedScripts();
            using(var connection=Open())
                SchemaMigrationRunner.ApplyAsync(connection,new[]{key},name=>scripts[name](),null,CancellationToken.None).GetAwaiter().GetResult();
        }
        private static SqlConnection Open()
        {
            var connection=(SqlConnection)((ICloneable)dataAccessLayer.con).Clone();
            try { connection.Open(); return connection; } catch { connection.Dispose(); throw; }
        }
        private static SqlCommand Command(SqlConnection connection,SqlTransaction transaction,string sql,long entry=0)
        {
            var command=new SqlCommand(@"DECLARE @allUsers bit=CASE WHEN @user=3 OR EXISTS(
                SELECT 1 FROM dbo.tblPermissions p JOIN dbo.tblRols r ON r.PermissionID=p.ID
                JOIN dbo.tbl_PermissionsGroup_users g ON g.GroupID=r.GroupID
                WHERE p.TheValues=N'tS_chkUser' AND g.UserID=@user AND r.RolStatu=1) THEN 1 ELSE 0 END; "+sql,connection,transaction);
            command.Parameters.Add("@entry",SqlDbType.BigInt).Value=entry;
            command.Parameters.Add("@type",SqlDbType.NVarChar,50).Value=DocumentType;
            command.Parameters.Add("@user",SqlDbType.BigInt).Value=UserID;
            return command;
        }
        internal static DataTable List(DateTime? date,bool userOnly,long entry=0)
        {
            using(var connection=Open())
            using(var command=Command(connection,null,Headers+@" WHERE e.DocType=@type
                AND (@allUsers=1 OR e.UserID=@user) AND (@mine=0 OR e.UserID=@user)
                AND (@date IS NULL OR e.TheDate=@date) AND (@entry=0 OR e.ID=@entry) ORDER BY e.DocID DESC",entry))
            {
                command.Parameters.Add("@mine",SqlDbType.Bit).Value=userOnly;
                command.Parameters.Add("@date",SqlDbType.DateTime).Value=(object)date??DBNull.Value;
                var table=new DataTable(); using(var reader=command.ExecuteReader())table.Load(reader); return table;
            }
        }
        internal static MultiReceiptHeader Load(long entry)
        {
            using(var connection=Open()) return ReadHeader(connection,null,entry,false);
        }
        private static MultiReceiptHeader ReadHeader(SqlConnection connection,SqlTransaction transaction,long entry,bool locked)
        {
            string sql=Headers;
            if(locked)sql=sql.Replace("dbo.tblEntries e ","dbo.tblEntries e WITH(UPDLOCK,HOLDLOCK) ");
            using(var command=Command(connection,transaction,sql+" WHERE e.ID=@entry AND e.DocType=@type AND (@allUsers=1 OR e.UserID=@user)",entry))
            using(var reader=command.ExecuteReader())
            {
                if(!reader.Read())throw new InvalidOperationException("السند غير موجود أو ليس لديك صلاحية عرضه.");
                return new MultiReceiptHeader {EntryID=entry,Number=Convert.ToInt64(reader["Number"]),
                    Date=Convert.ToDateTime(reader["TheDate"]).Date,Notes=Convert.ToString(reader["Notes"]),
                    UserID=Convert.ToInt64(reader["UserID"]),Posted=Convert.ToInt32(reader["Debited"])!=0,
                    FundID=Convert.ToInt64(reader["FundID"]),BranchID=Convert.ToInt64(reader["BranchID"]),
                    Version=(byte[])reader["Version"],FundName=Convert.ToString(reader["FundName"]),UserName=Convert.ToString(reader["UserName"])};
            }
        }
        internal static List<MultiReceiptLine> Lines(long entry)
        {
            using(var connection=Open()) { ReadHeader(connection,null,entry,false); return ReadLines(connection,null,entry); }
        }
        private static List<MultiReceiptLine> ReadLines(SqlConnection connection,SqlTransaction transaction,long entry)
        {
            using(var command=Command(connection,transaction,"SELECT * FROM dbo.[سند صرف متعدد] WHERE EntryID=@entry ORDER BY ID",entry))
            using(var reader=command.ExecuteReader())
            {
                var lines=new List<MultiReceiptLine>();
                while(reader.Read())
                {
                    var line=new MultiReceiptLine {ID=Convert.ToInt64(reader["ID"]),EntryID=entry,
                        DebitDetailID=Convert.ToInt64(reader["DebitDetailID"]),CreditDetailID=Convert.ToInt64(reader["CreditDetailID"]),
                        EnterTime=Convert.ToDateTime(reader["EnterTime"]),UserID=Convert.ToInt64(reader["UserID"]),Version=(byte[])reader["Version"]};
                    line.Restore(Convert.ToDecimal(reader["Amount"]),Convert.ToInt64(reader["CurrencyID"]),Convert.ToDecimal(reader["ExchangePrice"]),
                        Convert.ToDecimal(reader["AccountAmount"]),Convert.ToInt64(reader["AccountCurrencyID"]),Convert.ToDecimal(reader["AccountExchangePrice"]),
                        Convert.ToInt64(reader["AccountID"]),Convert.ToString(reader["Notes"]));
                    lines.Add(line);
                }
                return lines;
            }
        }
        private static MultiReceiptHeader Check(SqlConnection connection,SqlTransaction transaction,MultiReceiptHeader expected,bool allowPosted=false)
        {
            if(expected==null || expected.EntryID<=0)throw new InvalidOperationException("احفظ بيانات السند أولاً.");
            var current=ReadHeader(connection,transaction,expected.EntryID,true);
            if(!current.Version.SequenceEqual(expected.Version??new byte[0]))throw new InvalidOperationException("تغير السند بواسطة مستخدم آخر. أعد فتحه قبل المتابعة.");
            if(!allowPosted && current.Posted)throw new InvalidOperationException("السند مرحل. ألغ الترحيل قبل التعديل.");
            return current;
        }
        private static void CheckAccount(SqlConnection connection,SqlTransaction transaction,long account,bool fund)
        {
            using(var command=Command(connection,transaction,@"SELECT COUNT(*) FROM dbo.tblAccounts WITH(HOLDLOCK)
                WHERE ID=@account AND AccountType=N'فرعي' AND (@fund=0 OR AccountNumber LIKE @prefix)"))
            {
                command.Parameters.Add("@account",SqlDbType.BigInt).Value=account;
                command.Parameters.Add("@fund",SqlDbType.Bit).Value=fund;
                command.Parameters.Add("@prefix",SqlDbType.VarChar,150).Value=(clsSettings.fundsAccounts??"")+"%";
                if(Convert.ToInt32(command.ExecuteScalar())!=1)throw new InvalidOperationException(fund?"اختر حساب صندوق فرعي صالحاً.":"اختر حساباً فرعياً صالحاً.");
            }
        }
        private static void HeaderParameters(SqlCommand command,long fund,long branch,DateTime date,string notes)
        {
            if(fund<=0)throw new InvalidOperationException("اختر الصندوق.");
            if((notes??"").Length>1500)throw new InvalidOperationException("الملاحظة أطول من الحد المسموح (1500 حرف).");
            command.Parameters.Add("@fund",SqlDbType.BigInt).Value=fund;
            command.Parameters.Add("@branch",SqlDbType.BigInt).Value=branch;
            command.Parameters.Add("@date",SqlDbType.DateTime).Value=date.Date;
            command.Parameters.Add("@notes",SqlDbType.NVarChar,1500).Value=notes??"";
            command.Parameters.Add("@time",SqlDbType.VarChar,40).Value=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff",CultureInfo.InvariantCulture);
        }
        internal static long Create(long fund,long branch,DateTime date,string notes)
        {
            return AccountCeilingPosting.Execute(0,(connection,transaction)=>{
                CheckAccount(connection,transaction,fund,true);
                using(var command=Command(connection,transaction,@"DECLARE @number bigint;
                    SELECT @number=ISNULL(MAX(DocID),0)+1 FROM dbo.tblEntries WITH(UPDLOCK,HOLDLOCK) WHERE DocType=@type;
                    INSERT dbo.tblEntries(EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear)
                    VALUES(@number,@number,@type,@number,@date,@notes,@user,0,0,@time,YEAR(@date));
                    DECLARE @id bigint=CONVERT(bigint,SCOPE_IDENTITY());
                    INSERT dbo.tblMultiReceiptHeaders(EntryID,FundID,BranchID) VALUES(@id,@fund,@branch);
                    SELECT @id;"))
                {
                    HeaderParameters(command,fund,branch,date,notes); return Convert.ToInt64(command.ExecuteScalar());
                }
            });
        }
        internal static void Update(MultiReceiptHeader expected,long fund,long branch,DateTime date,string notes)
        {
            AccountCeilingPosting.Execute(expected.EntryID,(connection,transaction)=>{
                var current=Check(connection,transaction,expected); CheckAccount(connection,transaction,fund,true);
                using(var command=Command(connection,transaction,@"UPDATE dbo.tblEntries SET TheDate=@date,Notes=@notes,TheYear=YEAR(@date) WHERE ID=@entry;
                    UPDATE dbo.tblMultiReceiptHeaders SET FundID=@fund,BranchID=@branch WHERE EntryID=@entry;
                    UPDATE d SET AccountID=@fund FROM dbo.tblEntriesDetails d JOIN dbo.[سند صرف متعدد] l ON l.DebitDetailID=d.ID WHERE l.EntryID=@entry;",expected.EntryID))
                {
                    HeaderParameters(command,fund,branch,date,notes); command.ExecuteNonQuery();
                }
                foreach(var line in ReadLines(connection,transaction,expected.EntryID))
                    UpdateDetails(connection,transaction,expected.EntryID,line,fund,notes);
                Audit(connection,transaction,current,"تعديل",current.Notes,notes);
                return true;
            });
        }
        private static string DebitNotes(string account,string line,string header) => "مقابل سند قبض من حساب ("+account+") "+line+" "+header;
        private static void DecimalParameter(SqlCommand command,string name,decimal value)
        {
            var parameter=command.Parameters.Add(name,SqlDbType.Decimal);parameter.Precision=28;parameter.Scale=10;parameter.Value=value;
        }
        private static void LineParameters(SqlCommand command,MultiReceiptLine line,long fund,string header,string account)
        {
            command.Parameters.Add("@id",SqlDbType.BigInt).Value=line.ID;
            command.Parameters.Add("@fund",SqlDbType.BigInt).Value=fund;
            command.Parameters.Add("@account",SqlDbType.BigInt).Value=line.AccountID;
            command.Parameters.Add("@currency",SqlDbType.BigInt).Value=line.CurrencyID;
            command.Parameters.Add("@accountCurrency",SqlDbType.BigInt).Value=line.AccountCurrencyID;
            DecimalParameter(command,"@amount",line.Amount.Value); DecimalParameter(command,"@rate",line.Rate.Value);
            DecimalParameter(command,"@accountAmount",line.AccountAmount.Value); DecimalParameter(command,"@accountRate",line.AccountRate.Value);
            command.Parameters.Add("@base",SqlDbType.Float).Value=(double)(line.Amount.Value*line.Rate.Value);
            command.Parameters.Add("@creditBase",SqlDbType.Float).Value=(double)(line.AccountAmount.Value*line.AccountRate.Value);
            command.Parameters.Add("@notes",SqlDbType.NVarChar,1500).Value=line.Notes??"";
            command.Parameters.Add("@debitNotes",SqlDbType.NVarChar,-1).Value=DebitNotes(account,line.Notes,header).Trim();
            command.Parameters.Add("@creditNotes",SqlDbType.NVarChar,-1).Value=((line.Notes??"")+" "+header).Trim();
            command.Parameters.Add("@version",SqlDbType.Binary,8).Value=(object)line.Version??new byte[8];
            command.Parameters.Add("@debit",SqlDbType.BigInt).Value=line.DebitDetailID;
            command.Parameters.Add("@credit",SqlDbType.BigInt).Value=line.CreditDetailID;
        }
        private static string AccountName(SqlConnection connection,SqlTransaction transaction,long account)
        {
            using(var command=Command(connection,transaction,"SELECT AccountName FROM dbo.tblAccounts WHERE ID=@account"))
            { command.Parameters.Add("@account",SqlDbType.BigInt).Value=account; return Convert.ToString(command.ExecuteScalar()); }
        }
        internal static MultiReceiptLine SaveLine(MultiReceiptHeader expected,MultiReceiptLine line)
        {
            string error=line.Validate(); if(error!=null)throw new InvalidOperationException(error);
            return AccountCeilingPosting.Execute(expected.EntryID,(connection,transaction)=>{
                var header=Check(connection,transaction,expected);CheckAccount(connection,transaction,line.AccountID,false);
                using(var command=Command(connection,transaction,"",header.EntryID))
                {
                    LineParameters(command,line,header.FundID,header.Notes,AccountName(connection,transaction,line.AccountID));
                    if(line.ID>0)
                    {
                        command.CommandText=@"SELECT DebitDetailID,CreditDetailID FROM dbo.[سند صرف متعدد] WITH(UPDLOCK,HOLDLOCK)
                            WHERE ID=@id AND EntryID=@entry AND Version=@version";
                        long debit,credit;
                        using(var reader=command.ExecuteReader())
                        {
                            if(!reader.Read())throw new InvalidOperationException("تغير الصف أو حُذف. أعد فتح السند قبل التعديل.");
                            debit=Convert.ToInt64(reader[0]);credit=Convert.ToInt64(reader[1]);
                        }
                        command.Parameters["@debit"].Value=debit;command.Parameters["@credit"].Value=credit;
                        command.CommandText=UpdateDetailsSql;
                        command.ExecuteNonQuery();
                        command.CommandText=@"UPDATE dbo.[سند صرف متعدد] SET Amount=@amount,CurrencyID=@currency,ExchangePrice=@rate,
                            AccountAmount=@accountAmount,AccountCurrencyID=@accountCurrency,AccountExchangePrice=@accountRate,
                            AccountID=@account,Notes=@notes,UserID=@user WHERE ID=@id AND EntryID=@entry; SELECT @id;";
                    }
                    else command.CommandText=@"DECLARE @stamp datetime2(3)=SYSDATETIME();
                        INSERT dbo.tblEntriesDetails(ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
                        VALUES(@entry,-@amount,@currency,-@base,@fund,@debitNotes,0,@user,CONVERT(varchar(30),@stamp,121));
                        SET @debit=CONVERT(bigint,SCOPE_IDENTITY());
                        INSERT dbo.tblEntriesDetails(ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
                        VALUES(@entry,@accountAmount,@accountCurrency,@creditBase,@account,@creditNotes,0,@user,CONVERT(varchar(30),@stamp,121));
                        SET @credit=CONVERT(bigint,SCOPE_IDENTITY());
                        INSERT dbo.[سند صرف متعدد](EntryID,Amount,CurrencyID,ExchangePrice,AccountAmount,AccountCurrencyID,AccountExchangePrice,
                            AccountID,Notes,DebitDetailID,CreditDetailID,EnterTime,UserID)
                        VALUES(@entry,@amount,@currency,@rate,@accountAmount,@accountCurrency,@accountRate,@account,@notes,@debit,@credit,@stamp,@user);
                        SELECT CONVERT(bigint,SCOPE_IDENTITY());";
                    long id=Convert.ToInt64(command.ExecuteScalar());
                    Audit(connection,transaction,header,line.ID>0?"تعديل صف":"إضافة صف",line.ID.ToString(CultureInfo.InvariantCulture),id.ToString(CultureInfo.InvariantCulture));
                    return ReadLines(connection,transaction,header.EntryID).Single(saved=>saved.ID==id);
                }
            });
        }
        private const string UpdateDetailsSql=@"UPDATE dbo.tblEntriesDetails SET Amount=-@amount,CurrencyID=@currency,MCAmount=-@base,
            AccountID=@fund,Notes=@debitNotes,UserID=@user WHERE ID=@debit AND ParentID=@entry;
            IF @@ROWCOUNT<>1 RAISERROR(N'طرف المدين غير موجود. أعد فتح السند.',16,1);
            UPDATE dbo.tblEntriesDetails SET Amount=@accountAmount,CurrencyID=@accountCurrency,MCAmount=@creditBase,
            AccountID=@account,Notes=@creditNotes,UserID=@user WHERE ID=@credit AND ParentID=@entry;
            IF @@ROWCOUNT<>1 RAISERROR(N'طرف الدائن غير موجود. أعد فتح السند.',16,1);";
        private static void UpdateDetails(SqlConnection connection,SqlTransaction transaction,long entry,MultiReceiptLine line,long fund,string notes)
        {
            using(var command=Command(connection,transaction,UpdateDetailsSql,entry))
            {LineParameters(command,line,fund,notes,AccountName(connection,transaction,line.AccountID));command.ExecuteNonQuery();}
        }
        internal static void DeleteLine(MultiReceiptHeader expected,MultiReceiptLine line)
        {
            AccountCeilingPosting.Execute(expected.EntryID,(connection,transaction)=>{
                var header=Check(connection,transaction,expected);
                using(var command=Command(connection,transaction,@"DECLARE @debit bigint,@credit bigint;
                    SELECT @debit=DebitDetailID,@credit=CreditDetailID FROM dbo.[سند صرف متعدد] WITH(UPDLOCK,HOLDLOCK)
                    WHERE ID=@id AND EntryID=@entry AND Version=@version;
                    IF @debit IS NULL RAISERROR(N'تغير الصف أو حُذف. أعد فتح السند.',16,1);
                    ELSE BEGIN
                        DELETE dbo.[سند صرف متعدد] WHERE ID=@id AND EntryID=@entry;
                        DELETE dbo.tblEntriesDetails WHERE ParentID=@entry AND ID IN(@debit,@credit);
                    END;",header.EntryID))
                {
                    command.Parameters.Add("@id",SqlDbType.BigInt).Value=line.ID;
                    command.Parameters.Add("@version",SqlDbType.Binary,8).Value=line.Version;command.ExecuteNonQuery();
                }
                Audit(connection,transaction,header,"حذف صف",line.ID.ToString(CultureInfo.InvariantCulture),"");return true;
            });
        }
        internal static void Delete(MultiReceiptHeader expected)
        {
            AccountCeilingPosting.Execute(expected.EntryID,(connection,transaction)=>{
                var header=Check(connection,transaction,expected);
                Audit(connection,transaction,header,"حذف",header.Notes,"");
                using(var command=Command(connection,transaction,@"DELETE dbo.[سند صرف متعدد] WHERE EntryID=@entry;
                    DELETE dbo.tblEntriesDetails WHERE ParentID=@entry;
                    DELETE dbo.tblMultiReceiptHeaders WHERE EntryID=@entry;
                    DELETE dbo.tblEntries WHERE ID=@entry AND DocType=@type;",header.EntryID))command.ExecuteNonQuery();
                return true;
            });
        }
        internal static void Post(MultiReceiptHeader expected,bool posted)
        {
            AccountCeilingPosting.Execute(expected.EntryID,(connection,transaction)=>{
                var header=Check(connection,transaction,expected,true);
                if(header.Posted==posted)throw new InvalidOperationException("تغيرت حالة السند. أعد فتحه.");
                if(posted)
                {
                    var lines=ReadLines(connection,transaction,header.EntryID);
                    if(lines.Count==0)throw new InvalidOperationException("أضف سجلاً واحداً على الأقل قبل الترحيل.");
                    foreach(var line in lines) {string error=line.Validate();if(error!=null)throw new InvalidOperationException(error);}
                    using(var command=Command(connection,transaction,@"SELECT COUNT(*) FROM dbo.[سند صرف متعدد] l
                        JOIN dbo.tblEntriesDetails d ON d.ID=l.DebitDetailID AND d.ParentID=l.EntryID AND d.Amount<0
                        JOIN dbo.tblEntriesDetails c ON c.ID=l.CreditDetailID AND c.ParentID=l.EntryID AND c.Amount>0
                        WHERE l.EntryID=@entry;",header.EntryID))
                        if(Convert.ToInt32(command.ExecuteScalar())!=lines.Count)throw new InvalidOperationException("تفاصيل السند المحاسبية غير مكتملة. لا يمكن الترحيل.");
                }
                using(var command=Command(connection,transaction,@"UPDATE dbo.tblEntries SET Debited=@posted WHERE ID=@entry;
                    UPDATE dbo.tblMultiReceiptHeaders SET FundID=FundID WHERE EntryID=@entry;",header.EntryID))
                {command.Parameters.Add("@posted",SqlDbType.Bit).Value=posted;command.ExecuteNonQuery();}
                Audit(connection,transaction,header,posted?"ترحيل":"إلغاء الترحيل",header.Posted?"1":"0",posted?"1":"0");return true;
            });
        }
        internal static void Printed(long entry)
        {
            using(var connection=Open())
            using(var command=Command(connection,null,"UPDATE dbo.tblEntries SET Prints=ISNULL(Prints,0)+1 WHERE ID=@entry AND DocType=@type AND (@allUsers=1 OR UserID=@user)",entry))command.ExecuteNonQuery();
        }
        private static void Audit(SqlConnection connection,SqlTransaction transaction,MultiReceiptHeader header,string action,string before,string after)
        {
            using(var command=Command(connection,transaction,@"INSERT dbo.tblHistory(DocID,OpType,DocType,columnsname,Description,DescriptionNew,TheDate,UserID,EnterTime)
                VALUES(@number,@action,@type,N'رقم السند$الملاحظات',@before,@after,@date,@user,@time);",header.EntryID))
            {
                command.Parameters.AddWithValue("@number",header.Number);command.Parameters.AddWithValue("@action",action);
                command.Parameters.AddWithValue("@before",before??"");command.Parameters.AddWithValue("@after",after??"");
                command.Parameters.Add("@date",SqlDbType.DateTime).Value=header.Date;
                command.Parameters.AddWithValue("@time",DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture));command.ExecuteNonQuery();
            }
        }
    }
}
