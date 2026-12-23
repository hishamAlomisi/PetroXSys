using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using dataAcess.classes;
using PetroX.Database;

namespace dataAcess.forms
{
    internal sealed class MultiReceiptHeader
    {
        public long EntryID, Number, FundID, UserID;
        public DateTime Date;
        public string Notes, FundName, FundNumber, UserName, BranchName;
        public bool Posted;
        public byte[] Version;
    }

    internal static class MultiReceiptStore
    {
        internal const string DocumentType="سند قبض متعدد";
        internal static void EnsureSchema()
        {
            const string key="Accounting/004-multiple-receipts.sql";
            var scripts=SchemaMigrationRunner.EmbeddedScripts();
            using var connection=dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            SchemaMigrationRunner.ApplyAsync(connection,new[]{key},name=>scripts[name](),null,CancellationToken.None).GetAwaiter().GetResult();
        }

        internal static DataTable List(DateTime? date,bool userOnly,long entry=0) => MultiVoucherStore.Receipt.List(date,userOnly,entry);
        internal static MultiReceiptHeader Load(long entry) => MultiVoucherStore.Receipt.Load(entry);
        internal static List<MultiReceiptLine> Lines(long entry) => MultiVoucherStore.Receipt.Lines(entry);
        internal static long Create(long fund,DateTime date,string notes) => MultiVoucherStore.Receipt.Create(fund,date,notes);
        internal static void Update(MultiReceiptHeader expected,long fund,DateTime date,string notes) => MultiVoucherStore.Receipt.Update(expected,fund,date,notes);
        internal static MultiReceiptLine SaveLine(MultiReceiptHeader expected,MultiReceiptLine line) => MultiVoucherStore.Receipt.SaveLine(expected,line);
        internal static void DeleteLine(MultiReceiptHeader expected,MultiReceiptLine line) => MultiVoucherStore.Receipt.DeleteLine(expected,line);
        internal static void Delete(MultiReceiptHeader expected) => MultiVoucherStore.Receipt.Delete(expected);
        internal static void Post(MultiReceiptHeader expected,bool posted) => MultiVoucherStore.Receipt.Post(expected,posted);
        internal static void Printed(long entry) => MultiVoucherStore.Receipt.Printed(entry);
    }

    internal sealed class MultiVoucherStore
    {
        internal static readonly MultiVoucherStore Receipt = new MultiVoucherStore(MultiReceiptStore.DocumentType,
            "dbo.tblMultiReceiptHeaders", "dbo.[سند صرف متعدد]", false);
        internal static readonly MultiVoucherStore Spending = new MultiVoucherStore("سند صرف متعدد",
            "dbo.tblMultiSpendingHeaders", "dbo.tblMultiSpendingLines", true);

        private readonly string headersTable, linesTable;
        private readonly bool isSpending;
        internal string DocumentType { get; }
        internal string FundPermission => isSpending ? AccountVisibility.Credit : AccountVisibility.Debit;
        internal string AccountPermission => isSpending ? AccountVisibility.Debit : AccountVisibility.Credit;
        private string BranchColumn => isSpending ? ",BranchID" : "";
        private string BranchValue => isSpending ? ",@branch" : "";

        private MultiVoucherStore(string documentType,string headersTable,string linesTable,bool isSpending)
        {
            DocumentType=documentType;
            this.headersTable=headersTable;
            this.linesTable=linesTable;
            this.isSpending=isSpending;
        }

        private string HeaderQuery(bool includeBranchName=false)
        {
            string branchName=includeBranchName ? ", b.BranchNameArabic BranchName" : "";
            string branchJoin=includeBranchName ? " LEFT JOIN dbo.tblBranches b ON b.ID=e.BranchID" : "";
            return $@"SELECT e.ID EntryID,e.DocID Number,e.TheDate,e.Notes,e.UserID,e.Debited,
                h.FundID,h.Version,a.AccountName FundName,a.AccountNumber FundNumber,u.UserName{branchName}
                FROM dbo.tblEntries e JOIN {headersTable} h ON h.EntryID=e.ID
                JOIN dbo.tblAccounts a ON a.ID=h.FundID LEFT JOIN dbo.tblUsers u ON u.ID=e.UserID{branchJoin}";
        }

        private bool MissingStorage(SqlException error) => isSpending && error.Errors.Cast<SqlError>().Any(item =>
            item.Number==208 && (item.Message.IndexOf("tblMultiSpendingHeaders",StringComparison.OrdinalIgnoreCase)>=0 ||
                item.Message.IndexOf("tblMultiSpendingLines",StringComparison.OrdinalIgnoreCase)>=0));

        private static InvalidOperationException StorageError(SqlException error) =>
            new InvalidOperationException("اختر «تحديث البيانات» لتحديث قاعدة البيانات وتجهيز سند الصرف المتعدد.",error);

        private T Read<T>(Func<SqlConnection,T> read)
        {
            try
            {
                using var connection=dataAccessLayer.CreateConnection();
                BranchDatabase.Open(connection);
                return read(connection);
            }
            catch(SqlException error) when(MissingStorage(error)){throw StorageError(error);}
        }

        private T Write<T>(long entry,Func<SqlConnection,SqlTransaction,T> write)
        {
            try {return AccountCeilingPosting.Execute(entry,write);}
            catch(SqlException error) when(MissingStorage(error)){throw StorageError(error);}
        }

        private SqlCommand Command(SqlConnection connection,SqlTransaction transaction,string sql,long entry=0)
        {
            var command=BranchDatabase.ReadCommand(sql,connection,transaction);
            command.Parameters.Add("@allUsers",SqlDbType.Bit).Value=BranchPermissions.CanViewOthers;
            command.Parameters.Add("@entry",SqlDbType.BigInt).Value=entry;
            command.Parameters.Add("@type",SqlDbType.NVarChar,50).Value=DocumentType;
            command.Parameters.Add("@user",SqlDbType.BigInt).Value=Convert.ToInt64(clsSettings.userID);
            if(isSpending)
                command.Parameters.Add("@branch",SqlDbType.BigInt).Value=BranchDatabase.IsInstalled && clsSettings.BranchID>0 ? clsSettings.BranchID : 2L;
            return command;
        }

        private string VisibleAccounts() => AccountVisibility.And("h.FundID",AccountVisibility.Report,FundPermission) +
            AccountVisibility.DocumentAnd("e.ID",AccountVisibility.Report,AccountVisibility.Debit,AccountVisibility.Credit);

        private SqlCommand ListCommand(SqlConnection connection,bool userOnly,string dateFilter,long entry=0,IReadOnlyCollection<long> include=null)
        {
            // Only widen the date range. Re-read saved entries with the same account, user and branch filters.
            if (include?.Count > 0)
                dateFilter = "(" + dateFilter + ") OR e.ID IN (" + string.Join(",", include.Select(BranchDatabase.SqlNumber)) + ")";
            var command=Command(connection,null,HeaderQuery()+@" WHERE e.DocType=@type
                AND (@allUsers=1 OR e.UserID=@user) AND (@mine=0 OR e.UserID=@user)
                AND (@entry=0 OR e.ID=@entry) AND ("+dateFilter+")"+VisibleAccounts()+" ORDER BY e.DocID DESC,e.ID DESC",entry);
            command.Parameters.Add("@mine",SqlDbType.Bit).Value=userOnly;
            return command;
        }

        internal DataTable List(DateTime? date,bool userOnly,long entry=0,IReadOnlyCollection<long> include=null)
        {
            return Read(connection=>
            {
                using var command=ListCommand(connection,userOnly,"@date IS NULL OR (e.TheDate>=@date AND e.TheDate<DATEADD(day,1,@date))",entry,include);
                command.Parameters.Add("@date",SqlDbType.DateTime).Value=(object)date??DBNull.Value;
                var table=new DataTable(); using(var reader=command.ExecuteReader())table.Load(reader); return table;
            });
        }

        internal Task<DataTable> ListHistoryAsync(DateTime? from,DateTime? before,bool userOnly,CancellationToken token,long[] include)
        {
            return Task.Run(async () =>
            {
                try
                {
                    using var connection=dataAccessLayer.CreateConnection();
                    await BranchDatabase.OpenAsync(connection,token).ConfigureAwait(false);
                    using var command=ListCommand(connection,userOnly,"(@from IS NULL OR e.TheDate>=@from) AND (@before IS NULL OR e.TheDate<@before)",include:include);
                    command.Parameters.Add("@from",SqlDbType.DateTime2).Value=(object)from??DBNull.Value;
                    command.Parameters.Add("@before",SqlDbType.DateTime2).Value=(object)before??DBNull.Value;
                    using var cancellation=token.Register(command.Cancel);
                    using var reader=await command.ExecuteReaderAsync(token).ConfigureAwait(false);
                    var table=new DataTable();
                    try
                    {
                        table.Load(reader);
                        token.ThrowIfCancellationRequested();
                        return table;
                    }
                    catch {table.Dispose();throw;}
                }
                catch(SqlException error) when(token.IsCancellationRequested){throw new OperationCanceledException(null,error,token);}
                catch(SqlException error) when(MissingStorage(error)){throw StorageError(error);}
            },token);
        }

        internal MultiReceiptHeader Load(long entry) => Read(connection=>ReadHeader(connection,null,entry,false));

        private MultiReceiptHeader ReadHeader(SqlConnection connection,SqlTransaction transaction,long entry,bool locked)
        {
            bool includeBranchName=BranchDatabase.IsInstalled;
            string sql=HeaderQuery(includeBranchName);
            if(locked)sql=sql.Replace("dbo.tblEntries e ","dbo.tblEntries e WITH(UPDLOCK,HOLDLOCK) ");
            using(var command=Command(connection,transaction,sql+" WHERE e.ID=@entry AND e.DocType=@type AND (@allUsers=1 OR e.UserID=@user)"+
                VisibleAccounts(),entry))
            using(var reader=command.ExecuteReader())
            {
                if(!reader.Read())throw new InvalidOperationException("السند غير موجود أو ليس لديك صلاحية عرضه.");
                return new MultiReceiptHeader {EntryID=entry,Number=Convert.ToInt64(reader["Number"]),
                    Date=BusinessDate.Read(reader["TheDate"]).Date,Notes=Convert.ToString(reader["Notes"]),
                    UserID=Convert.ToInt64(reader["UserID"]),Posted=Convert.ToInt32(reader["Debited"])!=0,
                    FundID=Convert.ToInt64(reader["FundID"]),FundNumber=Convert.ToString(reader["FundNumber"]),
                    Version=(byte[])reader["Version"],FundName=Convert.ToString(reader["FundName"]),UserName=Convert.ToString(reader["UserName"]),
                    BranchName=includeBranchName?reader["BranchName"] as string:null};
            }
        }
        internal List<MultiReceiptLine> Lines(long entry)
        {
            return Read(connection=>{ReadHeader(connection,null,entry,false);return ReadLines(connection,null,entry);});
        }
        private List<MultiReceiptLine> ReadLines(SqlConnection connection,SqlTransaction transaction,long entry)
        {
            using(var command=Command(connection,transaction,$"SELECT * FROM {linesTable} WHERE EntryID=@entry ORDER BY ID",entry))
            using(var reader=command.ExecuteReader())
            {
                var lines=new List<MultiReceiptLine>();
                while(reader.Read())
                {
                    var line=new MultiReceiptLine {ID=Convert.ToInt64(reader["ID"]),EntryID=entry,
                        DebitDetailID=Convert.ToInt64(reader["DebitDetailID"]),CreditDetailID=Convert.ToInt64(reader["CreditDetailID"]),
                        EnterTime=BusinessDate.Read(reader["EnterTime"]),UserID=Convert.ToInt64(reader["UserID"]),Version=(byte[])reader["Version"]};
                    line.Restore(Convert.ToDecimal(reader["Amount"]),Convert.ToInt64(reader["CurrencyID"]),Convert.ToDecimal(reader["ExchangePrice"]),
                        Convert.ToDecimal(reader["AccountAmount"]),Convert.ToInt64(reader["AccountCurrencyID"]),Convert.ToDecimal(reader["AccountExchangePrice"]),
                        Convert.ToInt64(reader["AccountID"]),Convert.ToString(reader["Notes"]));
                    lines.Add(line);
                }
                return lines;
            }
        }
        private MultiReceiptHeader Check(SqlConnection connection,SqlTransaction transaction,MultiReceiptHeader expected,bool allowPosted=false)
        {
            if(expected==null || expected.EntryID<=0)throw new InvalidOperationException("احفظ بيانات السند أولاً.");
            var current=ReadHeader(connection,transaction,expected.EntryID,true);
            SuspendedAccounts.EnsureAllowed(connection,transaction,current.FundID);
            SuspendedAccounts.EnsureDocumentAllowed(connection,transaction,current.EntryID);
            if(!current.Version.SequenceEqual(expected.Version??new byte[0]))throw new InvalidOperationException("تغير السند بواسطة مستخدم آخر. أعد فتحه قبل المتابعة.");
            if(!allowPosted && current.Posted)throw new InvalidOperationException("السند مرحل. ألغ الترحيل قبل التعديل.");
            return current;
        }
        private void CheckAccount(SqlConnection connection,SqlTransaction transaction,long account,bool fund)
        {
            if (!AccountVisibility.IsVisible(account, fund ? FundPermission : AccountPermission))
                throw new InvalidOperationException("ليس لديك صلاحية للتعامل مع هذا الحساب.");
            SuspendedAccounts.EnsureAllowed(connection,transaction,account);
            using(var command=Command(connection,transaction,@"SELECT COUNT(*) FROM dbo.tblAccounts WITH(HOLDLOCK)
                WHERE ID=@account AND AccountType=N'فرعي' AND (@fund=0 OR AccountNumber LIKE @prefix)"))
            {
                command.Parameters.Add("@account",SqlDbType.BigInt).Value=account;
                command.Parameters.Add("@fund",SqlDbType.Bit).Value=fund;
                command.Parameters.Add("@prefix",SqlDbType.VarChar,150).Value=(clsSettings.fundsAccounts??"")+"%";
                if(Convert.ToInt32(command.ExecuteScalar())!=1)throw new InvalidOperationException(fund?"اختر حساب صندوق فرعي صالحاً.":"اختر حساباً فرعياً صالحاً.");
            }
        }
        private static void HeaderParameters(SqlCommand command,long fund,DateTime date,string notes)
        {
            if(fund<=0)throw new InvalidOperationException("اختر الصندوق.");
            if((notes??"").Length>1500)throw new InvalidOperationException("الملاحظة أطول من الحد المسموح (1500 حرف).");
            command.Parameters.Add("@fund",SqlDbType.BigInt).Value=fund;
            command.Parameters.Add("@date",SqlDbType.DateTime).Value=date.Date;
            command.Parameters.Add("@notes",SqlDbType.NVarChar,1500).Value=notes??"";
            command.Parameters.Add("@time",SqlDbType.VarChar,40).Value=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff",CultureInfo.InvariantCulture);
        }
        internal long Create(long fund,DateTime date,string notes)
        {
            return Write(0,(connection,transaction)=>{
                CheckAccount(connection,transaction,fund,true);
                using(var command=Command(connection,transaction,$@"DECLARE @number bigint;
                    SELECT @number=ISNULL(MAX(DocID),0)+1 FROM dbo.tblEntries WITH(UPDLOCK,HOLDLOCK) WHERE DocType=@type;
                    INSERT dbo.tblEntries(EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear)
                    VALUES(@number,@number,@type,@number,@date,@notes,@user,0,0,@time,YEAR(@date));
                    DECLARE @id bigint=CONVERT(bigint,SCOPE_IDENTITY());
                    INSERT {headersTable}(EntryID,FundID{BranchColumn}) VALUES(@id,@fund{BranchValue});
                    SELECT @id;"))
                {
                    HeaderParameters(command,fund,date,notes); return Convert.ToInt64(command.ExecuteScalar());
                }
            });
        }
        internal void Update(MultiReceiptHeader expected,long fund,DateTime date,string notes)
        {
            Write(expected.EntryID,(connection,transaction)=>{
                var current=Check(connection,transaction,expected); CheckAccount(connection,transaction,fund,true);
                var before=Snapshot(transaction,current);
                string fundDetailColumn=isSpending?"CreditDetailID":"DebitDetailID";
                using(var command=Command(connection,transaction,$@"UPDATE dbo.tblEntries SET TheDate=@date,Notes=@notes,TheYear=YEAR(@date) WHERE ID=@entry;
                    UPDATE {headersTable} SET FundID=@fund WHERE EntryID=@entry;
                    UPDATE d SET AccountID=@fund FROM dbo.tblEntriesDetails d JOIN {linesTable} l ON l.{fundDetailColumn}=d.ID WHERE l.EntryID=@entry;",expected.EntryID))
                {
                    HeaderParameters(command,fund,date,notes); command.ExecuteNonQuery();
                }
                foreach(var line in ReadLines(connection,transaction,expected.EntryID))
                    UpdateDetails(connection,transaction,expected.EntryID,line,fund,notes);
                Audit(transaction,current.Number,"تعديل",before,Snapshot(transaction,ReadHeader(connection,transaction,current.EntryID,false)));
                return true;
            });
        }
        private static void DecimalParameter(SqlCommand command,string name,decimal value)
        {
            var parameter=command.Parameters.Add(name,SqlDbType.Decimal);parameter.Precision=28;parameter.Scale=10;parameter.Value=value;
        }
        private static void LegParameters(SqlCommand command,string prefix,long account,decimal amount,long currency,decimal rate,string notes)
        {
            command.Parameters.Add(prefix+"Account",SqlDbType.BigInt).Value=account;
            command.Parameters.Add(prefix+"Currency",SqlDbType.BigInt).Value=currency;
            DecimalParameter(command,prefix+"Amount",amount);
            command.Parameters.Add(prefix+"Base",SqlDbType.Float).Value=(double)(amount*rate);
            command.Parameters.Add(prefix+"Notes",SqlDbType.NVarChar,-1).Value=notes;
        }

        private void LineParameters(SqlCommand command,MultiReceiptLine line,long fund,string header,string account)
        {
            command.Parameters.Add("@id",SqlDbType.BigInt).Value=line.ID;
            command.Parameters.Add("@account",SqlDbType.BigInt).Value=line.AccountID;
            command.Parameters.Add("@currency",SqlDbType.BigInt).Value=line.CurrencyID;
            command.Parameters.Add("@accountCurrency",SqlDbType.BigInt).Value=line.AccountCurrencyID;
            DecimalParameter(command,"@amount",line.Amount.Value); DecimalParameter(command,"@rate",line.Rate.Value);
            DecimalParameter(command,"@accountAmount",line.AccountAmount.Value); DecimalParameter(command,"@accountRate",line.AccountRate.Value);
            command.Parameters.Add("@notes",SqlDbType.NVarChar,1500).Value=line.Notes??"";
            // The detail IDs always name their signed journal legs, regardless of which leg is the fund.
            string fundNotes=((isSpending ? "مقابل سند صرف إلى حساب (" : "مقابل سند قبض من حساب (")+account+") "+line.Notes+" "+header).Trim();
            string accountNotes=((line.Notes??"")+" "+header).Trim();
            LegParameters(command,isSpending?"@credit":"@debit",fund,line.Amount.Value,line.CurrencyID,line.Rate.Value,fundNotes);
            LegParameters(command,isSpending?"@debit":"@credit",line.AccountID,line.AccountAmount.Value,line.AccountCurrencyID,line.AccountRate.Value,accountNotes);
            command.Parameters.Add("@version",SqlDbType.Binary,8).Value=(object)line.Version??new byte[8];
            command.Parameters.Add("@debit",SqlDbType.BigInt).Value=line.DebitDetailID;
            command.Parameters.Add("@credit",SqlDbType.BigInt).Value=line.CreditDetailID;
        }
        private string AccountName(SqlConnection connection,SqlTransaction transaction,long account)
        {
            using(var command=Command(connection,transaction,"SELECT AccountName FROM dbo.tblAccounts WHERE ID=@account"))
            { command.Parameters.Add("@account",SqlDbType.BigInt).Value=account; return Convert.ToString(command.ExecuteScalar()); }
        }
        internal MultiReceiptLine SaveLine(MultiReceiptHeader expected,MultiReceiptLine line)
        {
            string error=line.Validate(); if(error!=null)throw new InvalidOperationException(error);
            return Write(expected.EntryID,(connection,transaction)=>{
                var header=Check(connection,transaction,expected);CheckAccount(connection,transaction,line.AccountID,false);
                var before=line.ID>0 ? Snapshot(transaction,header,line.ID) : null;
                using(var command=Command(connection,transaction,"",header.EntryID))
                {
                    LineParameters(command,line,header.FundID,header.Notes,AccountName(connection,transaction,line.AccountID));
                    if(line.ID>0)
                    {
                        command.CommandText=BranchDatabase.ScopeRead($@"SELECT DebitDetailID,CreditDetailID FROM {linesTable} WITH(UPDLOCK,HOLDLOCK)
                            WHERE ID=@id AND EntryID=@entry AND Version=@version");
                        long debit,credit;
                        using(var reader=command.ExecuteReader())
                        {
                            if(!reader.Read())throw new InvalidOperationException("تغير الصف أو حُذف. أعد فتح السند قبل التعديل.");
                            debit=Convert.ToInt64(reader[0]);credit=Convert.ToInt64(reader[1]);
                        }
                        command.Parameters["@debit"].Value=debit;command.Parameters["@credit"].Value=credit;
                        command.CommandText=BranchDatabase.ScopeWrite(UpdateDetailsSql);
                        command.ExecuteNonQuery();
                        command.CommandText=$@"UPDATE {linesTable} SET Amount=@amount,CurrencyID=@currency,ExchangePrice=@rate,
                            AccountAmount=@accountAmount,AccountCurrencyID=@accountCurrency,AccountExchangePrice=@accountRate,
                            AccountID=@account,Notes=@notes,UserID=@user WHERE ID=@id AND EntryID=@entry; SELECT @id;";
                    }
                    else command.CommandText=$@"DECLARE @stamp datetime2(3)=SYSDATETIME();
                        INSERT dbo.tblEntriesDetails(ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
                        VALUES(@entry,-@debitAmount,@debitCurrency,-@debitBase,@debitAccount,@debitNotes,0,@user,CONVERT(varchar(30),@stamp,121));
                        SET @debit=CONVERT(bigint,SCOPE_IDENTITY());
                        INSERT dbo.tblEntriesDetails(ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
                        VALUES(@entry,@creditAmount,@creditCurrency,@creditBase,@creditAccount,@creditNotes,0,@user,CONVERT(varchar(30),@stamp,121));
                        SET @credit=CONVERT(bigint,SCOPE_IDENTITY());
                        INSERT {linesTable}(EntryID,Amount,CurrencyID,ExchangePrice,AccountAmount,AccountCurrencyID,AccountExchangePrice,
                            AccountID,Notes,DebitDetailID,CreditDetailID,EnterTime,UserID{BranchColumn})
                        VALUES(@entry,@amount,@currency,@rate,@accountAmount,@accountCurrency,@accountRate,@account,@notes,@debit,@credit,@stamp,@user{BranchValue});
                        SELECT CONVERT(bigint,SCOPE_IDENTITY());";
                    command.CommandText=BranchDatabase.ScopeWrite(command.CommandText);
                    long id=Convert.ToInt64(command.ExecuteScalar());
                    Audit(transaction,header.Number,line.ID>0?"تعديل صف":"إضافة صف",before,Snapshot(transaction,header,id));
                    return ReadLines(connection,transaction,header.EntryID).Single(saved=>saved.ID==id);
                }
            });
        }
        private const string UpdateDetailsSql=@"UPDATE dbo.tblEntriesDetails SET Amount=-@debitAmount,CurrencyID=@debitCurrency,MCAmount=-@debitBase,
            AccountID=@debitAccount,Notes=@debitNotes,UserID=@user WHERE ID=@debit AND ParentID=@entry;
            IF @@ROWCOUNT<>1 RAISERROR(N'طرف المدين غير موجود. أعد فتح السند.',16,1);
            UPDATE dbo.tblEntriesDetails SET Amount=@creditAmount,CurrencyID=@creditCurrency,MCAmount=@creditBase,
            AccountID=@creditAccount,Notes=@creditNotes,UserID=@user WHERE ID=@credit AND ParentID=@entry;
            IF @@ROWCOUNT<>1 RAISERROR(N'طرف الدائن غير موجود. أعد فتح السند.',16,1);";
        private void UpdateDetails(SqlConnection connection,SqlTransaction transaction,long entry,MultiReceiptLine line,long fund,string notes)
        {
            using(var command=Command(connection,transaction,UpdateDetailsSql,entry))
            {LineParameters(command,line,fund,notes,AccountName(connection,transaction,line.AccountID));command.ExecuteNonQuery();}
        }
        internal void DeleteLine(MultiReceiptHeader expected,MultiReceiptLine line)
        {
            Write(expected.EntryID,(connection,transaction)=>{
                var header=Check(connection,transaction,expected);
                var before=Snapshot(transaction,header,line.ID);
                using(var command=Command(connection,transaction,$@"DECLARE @debit bigint,@credit bigint;
                    SELECT @debit=DebitDetailID,@credit=CreditDetailID FROM {linesTable} WITH(UPDLOCK,HOLDLOCK)
                    WHERE ID=@id AND EntryID=@entry AND Version=@version;
                    IF @debit IS NULL RAISERROR(N'تغير الصف أو حُذف. أعد فتح السند.',16,1);
                    ELSE BEGIN
                        DELETE {linesTable} WHERE ID=@id AND EntryID=@entry;
                        DELETE dbo.tblEntriesDetails WHERE ParentID=@entry AND ID IN(@debit,@credit);
                    END;",header.EntryID))
                {
                    command.Parameters.Add("@id",SqlDbType.BigInt).Value=line.ID;
                    command.Parameters.Add("@version",SqlDbType.Binary,8).Value=line.Version;command.ExecuteNonQuery();
                }
                Audit(transaction,header.Number,"حذف صف",before,null);return true;
            });
        }
        internal void Delete(MultiReceiptHeader expected)
        {
            Write(expected.EntryID,(connection,transaction)=>{
                var header=Check(connection,transaction,expected);
                var before=Snapshot(transaction,header);
                using(var command=Command(connection,transaction,$@"DELETE {linesTable} WHERE EntryID=@entry;
                    DELETE dbo.tblEntriesDetails WHERE ParentID=@entry;
                    DELETE {headersTable} WHERE EntryID=@entry;
                    DELETE dbo.tblEntries WHERE ID=@entry AND DocType=@type;",header.EntryID))command.ExecuteNonQuery();
                Audit(transaction,header.Number,"حذف",before,null);
                return true;
            });
        }
        internal void Post(MultiReceiptHeader expected,bool posted)
        {
            Write(expected.EntryID,(connection,transaction)=>{
                var header=Check(connection,transaction,expected,true);
                if(header.Posted==posted)throw new InvalidOperationException("تغيرت حالة السند. أعد فتحه.");
                if(posted)
                {
                    var lines=ReadLines(connection,transaction,header.EntryID);
                    if(lines.Count==0)throw new InvalidOperationException("أضف سجلاً واحداً على الأقل قبل الترحيل.");
                    foreach(var line in lines) {string error=line.Validate();if(error!=null)throw new InvalidOperationException(error);}
                    using(var command=Command(connection,transaction,$@"SELECT COUNT(*) FROM {linesTable} l
                        JOIN dbo.tblEntriesDetails d ON d.ID=l.DebitDetailID AND d.ParentID=l.EntryID AND d.Amount<0
                        JOIN dbo.tblEntriesDetails c ON c.ID=l.CreditDetailID AND c.ParentID=l.EntryID AND c.Amount>0
                        WHERE l.EntryID=@entry;",header.EntryID))
                        if(Convert.ToInt32(command.ExecuteScalar())!=lines.Count)throw new InvalidOperationException("تفاصيل السند المحاسبية غير مكتملة. لا يمكن الترحيل.");
                }
                using(var command=Command(connection,transaction,$@"UPDATE dbo.tblEntries SET Debited=@posted WHERE ID=@entry;
                    UPDATE {headersTable} SET FundID=FundID WHERE EntryID=@entry;",header.EntryID))
                {command.Parameters.Add("@posted",SqlDbType.Bit).Value=posted;command.ExecuteNonQuery();}
                Audit(transaction,header.Number,posted?"ترحيل":"إلغاء الترحيل",HeaderSnapshot(header),
                    HeaderSnapshot(ReadHeader(connection,transaction,header.EntryID,false)));return true;
            });
        }
        internal void Printed(long entry)
        {
            Read(connection=>
            {
                using var command=Command(connection,null,"UPDATE dbo.tblEntries SET Prints=ISNULL(Prints,0)+1 WHERE ID=@entry AND DocType=@type AND (@allUsers=1 OR UserID=@user)",entry);
                return command.ExecuteNonQuery();
            });
        }
        private static Dictionary<string,string> HeaderSnapshot(MultiReceiptHeader header)
        {
            var fields=new Dictionary<string,string>
            {
                ["رقم السند"]=header.Number.ToString(CultureInfo.InvariantCulture),
                ["تاريخ السند"]=BusinessDate.Display(header.Date),
                ["رقم حساب الصندوق"]=header.FundNumber,
                ["الصندوق"]=header.FundName,
                ["الملاحظات"]=header.Notes,
                ["حالة الترحيل"]=header.Posted ? "مرحل" : "غير مرحل",
                ["مستخدم السند"]=header.UserName
            };
            if(header.BranchName!=null)fields.Add("الفرع",header.BranchName);
            return fields;
        }

        // The edited grid row already contains the user's changes. Read the saved values under
        // the same transaction as the mutation, including all rows for a whole-document change.
        private Dictionary<string,string> Snapshot(SqlTransaction transaction,MultiReceiptHeader header,long? lineId=null)
        {
            var fields=HeaderSnapshot(header);
            string filter=lineId.HasValue ? " AND l.ID=@lineId" : "";
            using var command=Command(transaction.Connection,transaction,$@"SELECT l.ID [رقم الصف],
                l.Amount [المبلغ],c.CurrencyName [العملة],l.ExchangePrice [سعر الصرف],
                l.AccountAmount [مبلغ الحساب],ac.CurrencyName [عملة الحساب],l.AccountExchangePrice [سعر صرف الحساب],
                a.AccountNumber [رقم الحساب],a.AccountName [الحساب],l.Notes [البيان],l.EnterTime [وقت إدخال الصف],u.UserName [مستخدم الصف]
                FROM {linesTable} l WITH(UPDLOCK,HOLDLOCK)
                LEFT JOIN dbo.tblAccounts a ON a.ID=l.AccountID
                LEFT JOIN dbo.tblCurrencies c ON c.ID=l.CurrencyID
                LEFT JOIN dbo.tblCurrencies ac ON ac.ID=l.AccountCurrencyID
                LEFT JOIN dbo.tblUsers u ON u.ID=l.UserID
                WHERE l.EntryID=@entry{filter} ORDER BY l.ID",header.EntryID);
            if(lineId.HasValue)command.Parameters.Add("@lineId",SqlDbType.BigInt).Value=lineId.Value;
            using var reader=command.ExecuteReader();
            int row=0;
            while(reader.Read())
            {
                string suffix=lineId.HasValue ? "" : " ("+(++row).ToString(CultureInfo.InvariantCulture)+")";
                for(int i=0;i<reader.FieldCount;i++)
                {
                    object value=reader[i];
                    fields.Add(reader.GetName(i)+suffix,value is DateTime time ? BusinessDate.DisplayTimestamp(time) :
                        value is decimal amount ? amount.ToString("0.##########",CultureInfo.InvariantCulture) :
                        Convert.ToString(value,CultureInfo.InvariantCulture));
                }
            }
            return fields;
        }

        private void Audit(SqlTransaction transaction,long number,string action,
            Dictionary<string,string> before,Dictionary<string,string> after)
        {
            string[] columns=(before??after).Keys.ToArray();
            string[] Values(Dictionary<string,string> fields) => fields==null ? null : columns.Select(key=>fields[key]).ToArray();
            OperationHistory.Write(transaction,number,action,DocumentType,columns,Values(before),Values(after),Convert.ToInt64(clsSettings.userID));
        }
    }
}
