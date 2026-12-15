using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace dataAcess.forms
{
    internal sealed class ReceiptValues
    {
        public decimal Amount, Rate;
        public long Currency, Fund, Account;
        public DateTime Date;
        public string Notes, Handler, AccountName, FundName;
    }

    internal static class ReceiptStore
    {
        internal const string Query = @"SELECT r.ID AS [الرقم], r.ThePay AS [الدفع], abs(r.PayAmount) AS [مبلغ الدفع],
            pc.CurrencyName AS [عملة الدفع], abs(r.AccountAmount) AS [مبلغ الحساب], ac.CurrencyName AS [عملة الحساب],
            a.AccountName AS [اسم الحساب], e.TheDate AS [التاريخ], r.Notes AS [ملاحظات], r.Monawalat AS [مناولة],
            f.AccountName AS [الصندوق], u.UserName AS [المستخدم], r.Prints AS [الطبعات], r.EnterTime AS [وقت الإدخال],
            r.EntryID, r.ToAccountID, r.FromAccountID, r.PayCurrencyID, a.AccountNumber AS PrintAccountNumber
            FROM tblReceiving r JOIN tblEntries e ON e.ID=r.EntryID
            JOIN tblCurrencies pc ON pc.ID=r.PayCurrencyID JOIN tblCurrencies ac ON ac.ID=r.AccountCurrencyID
            JOIN tblAccounts a ON a.ID=r.ToAccountID JOIN tblAccounts f ON f.ID=r.FromAccountID
            JOIN tblUsers u ON u.ID=r.UserID";

        private static SqlConnection Open()
        {
            var db=(SqlConnection)((ICloneable)dataAccessLayer.con).Clone();
            try { using (Presentation.FormOpeningTiming.Measure("Receipt SQL connect")) BranchDatabase.Open(db); return db; } catch { db.Dispose(); throw; }
        }

        public static DataTable Load(DateTime? date,bool userOnly,long? entryId = null)
        {
            using(var db=Open())
            using(var cmd=RecordsCommand(db,date,userOnly,entryId))
            {
                var table=new DataTable();
                SqlDataReader reader;
                using (Presentation.FormOpeningTiming.Measure("Receipt SQL execute")) reader = cmd.ExecuteReader();
                using (reader)
                using (Presentation.FormOpeningTiming.Measure("Receipt DataTable.Load")) table.Load(reader);
                return table;
            }
        }

        internal static async Task<DataTable> LoadAsync(DateTime? date,bool userOnly,CancellationToken token)
        {
            using var db=dataAccessLayer.CreateConnection();
            using var cmd=RecordsCommand(db,date,userOnly);
            using (Presentation.FormOpeningTiming.Measure("Receipt SQL connect (async)"))
                await BranchDatabase.OpenAsync(db, token).ConfigureAwait(false);
            SqlDataReader reader;
            using (Presentation.FormOpeningTiming.Measure("Receipt SQL execute (async)"))
                reader=await cmd.ExecuteReaderAsync(token).ConfigureAwait(false);
            using (reader)
            using (Presentation.FormOpeningTiming.Measure("Receipt DataTable.Load (async)"))
            {
                var table=new DataTable();
                await Task.Run(() =>
                {
                    using (token.Register(cmd.Cancel)) table.Load(reader);
                },token).ConfigureAwait(false);
                return table;
            }
        }

        private static SqlCommand RecordsCommand(SqlConnection db,DateTime? date,bool userOnly,long? entryId = null)
        {
            var cmd=BranchDatabase.ReadCommand(Query+" WHERE r.ID<>0"+(date.HasValue?" AND e.TheDate>=@date AND e.TheDate<DATEADD(day,1,@date)":"")+
                (userOnly?" AND r.UserID=@user":"")+(entryId.HasValue?" AND r.EntryID=@entry":"")+AccountVisibility.And("r.FromAccountID", AccountVisibility.Report, AccountVisibility.Debit)+
                AccountVisibility.And("r.ToAccountID", AccountVisibility.Report, AccountVisibility.Credit)+" ORDER BY r.ID DESC",db);
            if(date.HasValue) cmd.Parameters.Add("@date",SqlDbType.DateTime).Value=date.Value.Date;
            if(userOnly) cmd.Parameters.Add("@user",SqlDbType.BigInt).Value=Convert.ToInt64(clsSettings.userID);
            if(entryId.HasValue) cmd.Parameters.Add("@entry",SqlDbType.BigInt).Value=entryId.Value;
            return cmd;
        }

        private const string Insert = @"
            INSERT tblEntries (EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear)
              VALUES (0,0,N'قبض عملاء',0,@date,@note,@user,1,0,@time,YEAR(@date));
            SET @entry=CONVERT(bigint,SCOPE_IDENTITY());
            INSERT tblReceiving (TheNumber,ThePay,PayAmount,PayCurrencyID,AccountAmount,AccountCurrencyID,ToAccountID,
                TheDate,Notes,Monawalat,FromAccountID,ChequeNumber,ChequeDate,ChequeBank,UserID,Prints,EnterTime,EntryID,TheYear)
              VALUES (@entry,N'نقداً',@amount,@currency,@amount,@currency,@account,CONVERT(varchar(10),@date,23),
                @note,@handler,@fund,'','','',@user,0,@time,@entry,YEAR(@date));
            DECLARE @doc bigint=CONVERT(bigint,SCOPE_IDENTITY());
            UPDATE tblEntries SET EntryNumber=@doc,DocNumber=@doc,DocID=@doc WHERE ID=@entry;
            INSERT tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
            VALUES (@entry,-@amount,@currency,-@amount*@rate,@fund,@debitNote,0,@user,@time),
                   (@entry,@amount,@currency,@amount*@rate,@account,@creditNote,0,@user,@time);";

        private const string Update = @"
            UPDATE tblReceiving SET PayAmount=@amount,PayCurrencyID=@currency,AccountAmount=@amount,AccountCurrencyID=@currency,
                ToAccountID=@account,TheDate=CONVERT(varchar(10),@date,23),Notes=@note,Monawalat=@handler,FromAccountID=@fund,
                UserID=@user,EnterTime=@time,TheYear=YEAR(@date) WHERE EntryID=@entry;
            UPDATE tblEntries SET TheDate=@date,Notes=@note,UserID=@user,EnterTime=@time,TheYear=YEAR(@date) WHERE ID=@entry;
            UPDATE tblEntriesDetails SET Amount=-@amount,CurrencyID=@currency,MCAmount=-@amount*@rate,AccountID=@fund,
                Notes=@debitNote,UserID=@user,EnterTime=@time WHERE ParentID=@entry AND Amount<0;
            UPDATE tblEntriesDetails SET Amount=@amount,CurrencyID=@currency,MCAmount=@amount*@rate,AccountID=@account,
                Notes=@creditNote,UserID=@user,EnterTime=@time WHERE ParentID=@entry AND Amount>0;";

        private static DataRow ReadForChange(SqlCommand cmd, bool protect = true)
        {
            cmd.CommandText=BranchDatabase.ScopeRead(Query.Replace("FROM tblReceiving r ", "FROM tblReceiving r WITH(UPDLOCK,HOLDLOCK) ")+" WHERE r.EntryID=@entry"+
                (protect?AccountVisibility.And("r.FromAccountID", AccountVisibility.Report, AccountVisibility.Debit)+AccountVisibility.And("r.ToAccountID", AccountVisibility.Report, AccountVisibility.Credit):""));
            var t=new DataTable();
            using(var reader=cmd.ExecuteReader()) t.Load(reader);
            if(t.Rows.Count!=1) throw new InvalidOperationException("تغير السند. حدّث الجدول ثم اختره مجدداً.");
            return t.Rows[0];
        }

        private static string Snapshot(DataRow row) => string.Join("$",row.Table.Columns.Cast<DataColumn>().Take(15)
            .Select(c => BusinessDate.CellText(row[c], c.ColumnName) ?? Convert.ToString(row[c])));

        // Update the voucher, both journal lines and the existing audit record in one transaction.
        public static long Save(long? entry,ReceiptValues values)
        {
            string plan=values==null ? "" : AccountCeilingPosting.Line(values.Fund,-values.Amount,-values.Amount*values.Rate)
                +AccountCeilingPosting.Line(values.Account,values.Amount,values.Amount*values.Rate);
            return AccountCeilingPosting.Execute(entry??0,(db,tx)=>{
                using(var cmd=db.CreateCommand())
                {
                    cmd.Transaction=tx;
                    var entryParameter=cmd.Parameters.Add("@entry",SqlDbType.BigInt);
                    entryParameter.Value=entry.GetValueOrDefault();
                    entryParameter.Direction=ParameterDirection.InputOutput;
                    cmd.Parameters.Add("@user",SqlDbType.BigInt).Value=Convert.ToInt64(clsSettings.userID);
                    cmd.Parameters.AddWithValue("@time",BusinessDate.SqlTimestamp(DateTime.Now));
                    DataRow before=entry.HasValue ? ReadForChange(cmd) : null;
                    if (entry.HasValue) SuspendedAccounts.EnsureDocumentAllowed(db,tx,entry.Value);
                    if (values != null)
                    {
                        if (!AccountVisibility.IsVisible(values.Fund, AccountVisibility.Debit) ||
                            !AccountVisibility.IsVisible(values.Account, AccountVisibility.Credit))
                            throw new InvalidOperationException("ليس لديك صلاحية للتعامل مع هذا الحساب.");
                        SuspendedAccounts.EnsureAllowed(db,tx,values.Fund,values.Account);
                    }
                    if(values==null)
                    {
                        if(before==null) throw new ArgumentException("اختر السند أولاً.");
                        cmd.CommandText="DELETE FROM tblReceiving WHERE EntryID=@entry; DELETE FROM tblEntries WHERE ID=@entry;";
                    }
                    else
                    {
                        cmd.Parameters.Add("@date",SqlDbType.DateTime).Value=values.Date.Date;
                        cmd.Parameters.Add("@amount",SqlDbType.Float).Value=(double)values.Amount;
                        cmd.Parameters.Add("@rate",SqlDbType.Float).Value=(double)values.Rate;
                        cmd.Parameters.AddWithValue("@currency",values.Currency);
                        cmd.Parameters.AddWithValue("@account",values.Account);
                        cmd.Parameters.AddWithValue("@fund",values.Fund);
                        cmd.Parameters.AddWithValue("@note",values.Notes);
                        cmd.Parameters.AddWithValue("@handler",values.Handler);
                        string suffix=(string.IsNullOrWhiteSpace(values.Handler)?"":" مناولة "+values.Handler)+" "+values.Notes;
                        cmd.Parameters.AddWithValue("@debitNote","قبض الى حساب "+values.AccountName+suffix);
                        cmd.Parameters.AddWithValue("@creditNote","قبض الى حسابكم توريد في "+values.FundName+suffix);
                        cmd.CommandText=entry.HasValue ? Update : Insert;
                    }
                    cmd.CommandText=BranchDatabase.ScopeWrite(cmd.CommandText);
                    cmd.ExecuteNonQuery();
                    if(before!=null)
                    {
                        string after=values==null ? "" : Snapshot(ReadForChange(cmd, protect: false));
                        cmd.CommandText=Requests.HistorySql;
                        cmd.Parameters.AddWithValue("@docId",before[0]);
                        cmd.Parameters.AddWithValue("@docType","سند قبض عملاء");
                        cmd.Parameters.AddWithValue("@action",values==null?"حذف":"تعديل");
                        cmd.Parameters.AddWithValue("@cols",string.Join("$",before.Table.Columns.Cast<DataColumn>().Take(15).Select(c=>c.ColumnName)));
                        cmd.Parameters.AddWithValue("@old",Snapshot(before));
                        cmd.Parameters.AddWithValue("@new",after);
                        cmd.Parameters.AddWithValue("@historyDate",values?.Date ?? BusinessDate.Read(before["التاريخ"]));
                        cmd.ExecuteNonQuery();
                    }
                    return Convert.ToInt64(entryParameter.Value);
                }
            },plan);
        }
    }
}

