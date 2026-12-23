using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace dataAcess
{
    // Every command of a document uses one connection and transaction, including installed procedures.
    public static class AccountCeilingPosting
    {
        internal const string LockSql = @"DECLARE @r int;
EXEC @r=sys.sp_getapplock @Resource=N'PetroX:account-ceiling-posting', @LockMode='Exclusive',
    @LockOwner='Transaction', @LockTimeout=30000;
IF @r<0 RAISERROR(N'تعذر حجز الحسابات للترحيل. أعد المحاولة.',16,1);";

        private const string LimitsSql = @"
SELECT AccountID, Amount INTO #PetroXLimits
FROM (SELECT AccountID,Amount,ROW_NUMBER() OVER(PARTITION BY AccountID ORDER BY ID DESC) rn
      FROM dbo.tblAccountsSlating WITH (HOLDLOCK)) limits WHERE rn=1;
CREATE UNIQUE CLUSTERED INDEX IX_Limits ON #PetroXLimits(AccountID);
CREATE TABLE #PetroXBefore(ID bigint PRIMARY KEY,ParentID bigint,AccountID bigint,Amount float,MCAmount float,Debited int);
CREATE TABLE #PetroXExcluded(EntryID bigint NOT NULL PRIMARY KEY);
CREATE TABLE #PetroXNewEntries(LastID bigint NOT NULL);
CREATE TABLE #PetroXDebits(EntryID bigint NOT NULL,AccountID bigint NOT NULL,Debit decimal(38,16) NOT NULL);
SELECT COUNT_BIG(*) FROM #PetroXLimits;";

        // A database-installed procedure can choose accounts and exchange rates internally. For these
        // commands compare its actual journal changes inside the transaction, before permitting commit.
        private const string CaptureSql = @"
IF @entry=0
    INSERT #PetroXNewEntries SELECT ISNULL(MAX(ID),0) FROM dbo.tblEntries WITH(UPDLOCK,HOLDLOCK);
ELSE
    INSERT #PetroXBefore SELECT d.ID,d.ParentID,d.AccountID,d.Amount,d.MCAmount,ISNULL(e.Debited,0)
    FROM dbo.tblEntriesDetails d JOIN #PetroXLimits l ON l.AccountID=d.AccountID
    JOIN dbo.tblEntries e ON e.ID=d.ParentID
    WHERE d.Amount<0 AND (@entry IS NULL OR d.ParentID=@entry) OPTION(RECOMPILE);";

        private const string PendingSql = @"
;WITH changed AS (
    SELECT DISTINCT d.ParentID,d.AccountID
    FROM dbo.tblEntriesDetails d JOIN #PetroXLimits l ON l.AccountID=d.AccountID
    JOIN dbo.tblEntries e ON e.ID=d.ParentID
    LEFT JOIN #PetroXBefore b ON b.ID=d.ID
    WHERE d.Amount<0 AND (@entry IS NULL OR d.ParentID=@entry OR
          (@entry=0 AND d.ParentID>(SELECT LastID FROM #PetroXNewEntries)))
      AND (b.ID IS NULL OR b.ParentID<>d.ParentID OR b.AccountID<>d.AccountID OR
           d.Amount<>b.Amount OR d.MCAmount<>b.MCAmount OR (b.Debited=0 AND e.Debited<>0))
)
INSERT #PetroXDebits
SELECT c.ParentID,c.AccountID,-SUM(CONVERT(decimal(38,16),d.MCAmount))
FROM changed c JOIN dbo.tblEntriesDetails d ON d.ParentID=c.ParentID AND d.AccountID=c.AccountID
WHERE d.Amount<0 GROUP BY c.ParentID,c.AccountID OPTION(RECOMPILE);";

        private const string ReviewSql = @"
;WITH candidates AS (
    SELECT p.AccountID, l.Amount AS Ceiling, SUM(p.Debit) AS Debit
    FROM #PetroXDebits p JOIN #PetroXLimits l ON l.AccountID=p.AccountID GROUP BY p.AccountID,l.Amount
)
SELECT c.AccountID, ISNULL(a.AccountName,N''),CONVERT(float,c.Ceiling),CONVERT(float,b.Balance),CONVERT(float,c.Debit)
FROM candidates c LEFT JOIN dbo.tblAccounts a ON a.ID=c.AccountID
CROSS APPLY (SELECT ISNULL(SUM(CONVERT(decimal(38,16),v.MCAmount)),0) AS Balance
    FROM dbo.vewMain2 v WITH(HOLDLOCK) WHERE v.AccountID=c.AccountID AND NOT EXISTS (SELECT 1 FROM #PetroXExcluded x WHERE x.EntryID=v.EntryID) AND NOT EXISTS
    (SELECT 1 FROM #PetroXDebits p WHERE p.AccountID=c.AccountID AND p.EntryID<>0 AND p.EntryID=v.EntryID)) b
ORDER BY c.AccountID;";

        // Expressions supplied by the posting builders are the same signed SQL quantities used for the journal.
        public static string ProposedLine(string account,string amount,string equivalent)
            => "INSERT #PetroXDebits SELECT ISNULL(@entry,0),"+account+",-CONVERT(decimal(38,16),"+equivalent+") WHERE ("+amount+")<0;\n";

        public static string CurrencyLine(string account,string amount,string rate,int sign)
        {
            string signed=(sign<0?"-":"")+"CONVERT(float,"+dataTypes.getDouble(amount).ToString("G",CultureInfo.InvariantCulture)+")";
            string price=dataTypes.getDouble(rate).ToString("G",CultureInfo.InvariantCulture);
            return ProposedLine(account,signed,"("+signed+")*CONVERT(float,"+price+")");
        }

        internal const string Cancelled = "أُلغي حفظ المستند لعدم الموافقة على تجاوز سقف الحساب.";
        // entry = 0 for a new document, its actual tblEntries.ID for edits, null for opaque legacy commands.
        public static T Execute<T>(long? entry, Func<SqlConnection,SqlTransaction,T> write, string proposedDebits = null)
        {
            using (var connection=(SqlConnection)((ICloneable)dataAccessLayer.con).Clone())
            {
                BranchDatabase.Open(connection);
                return Execute(connection,entry,write,proposedDebits,Convert.ToInt64(clsSettings.userID),Confirm);
            }
        }

        public static T Execute<T>(SqlConnection connection,long? entry,Func<SqlConnection,SqlTransaction,T> write,string proposedDebits = null)
            => Execute(connection,entry,write,proposedDebits,Convert.ToInt64(clsSettings.userID),Confirm);

        internal static T Execute<T>(SqlConnection connection,long? entry,Func<SqlConnection,SqlTransaction,T> write,
            string proposedDebits,long user,Func<string,bool> confirm,SqlParameter[] planParameters = null)
        {
            using (var tx=connection.BeginTransaction(IsolationLevel.Serializable))
            {
                using (var cmd=new SqlCommand(LockSql,connection,tx))
                {
                    cmd.ExecuteNonQuery();
                    cmd.CommandText=LimitsSql;
                    bool limited=Convert.ToInt64(cmd.ExecuteScalar())>0;
                    cmd.Parameters.Add("@entry",SqlDbType.BigInt).Value=(object)entry??DBNull.Value;
                    if (planParameters != null)
                        foreach (var parameter in planParameters) cmd.Parameters.Add(((ICloneable)parameter).Clone());
                    if (limited)
                    {
                        cmd.CommandText=proposedDebits??CaptureSql;
                        if(cmd.CommandText.Length>0) cmd.ExecuteNonQuery();
                        if(proposedDebits!=null) Review(cmd,user,confirm);
                    }
                    T result=write(connection,tx);
                    if(limited && proposedDebits==null)
                    {
                        cmd.CommandText=PendingSql;
                        cmd.ExecuteNonQuery();
                        Review(cmd,user,confirm);
                    }
                    cmd.CommandText="DROP TABLE #PetroXBefore,#PetroXNewEntries,#PetroXDebits,#PetroXLimits,#PetroXExcluded";
                    cmd.ExecuteNonQuery();
                    tx.Commit();
                    return result;
                }
            }
        }

        private static void Review(SqlCommand cmd,long user,Func<string,bool> confirm)
        {
            var messages=new List<string>();
            cmd.CommandText=ReviewSql;
            using(var rows=cmd.ExecuteReader())
                while(rows.Read())
                {
                    // The ledger stores SQL float. Convert its significant digits to decimal before comparing money.
                    decimal ceiling=Convert.ToDecimal(rows.GetDouble(2));
                    decimal balance=Convert.ToDecimal(rows.GetDouble(3));
                    decimal debit=Convert.ToDecimal(rows.GetDouble(4));
                    decimal available=ceiling+balance;
                    if(debit<=available) continue;
                    messages.Add("الحساب «"+rows.GetString(1)+"» ("+Convert.ToInt64(rows[0])+")"+
                        "\nالسقف: "+Number(ceiling)+"     الرصيد قبل المستند: "+Number(balance)+
                        "\nمدين المستند بالعملة الأساسية: "+Number(debit)+"     مقدار التجاوز: "+Number(debit-available));
                }
            if(messages.Count==0) return;
            string message="تجاوز المستند سقف الحساب المدين.\n\n"+string.Join("\n\n",messages);
            ConfirmExcess(user, message, confirm);
        }

        internal static void ConfirmExcess(long user, string message, Func<string,bool> confirm = null)
        {
            if (clsSettings.userID != user.ToString(CultureInfo.InvariantCulture) || !BranchPermissions.CanExceedCeiling)
                throw new InvalidOperationException(message+"\n\nلا تملك صلاحية تجاوز سقف الحساب.");
            if(!(confirm ?? Confirm)(message+"\n\nهل توافق على تجاوز السقف وحفظ المستند كاملًا؟"))
                throw new OperationCanceledException(Cancelled);
        }

        private static string Number(decimal value) => DisplayNumbers.Format(value, true, CultureInfo.CurrentCulture);
        private static bool Confirm(string message) => MessageBox.Show(Form.ActiveForm,message,"تجاوز تسقيف الحسابات",
            MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2,
            MessageBoxOptions.RightAlign|MessageBoxOptions.RtlReading)==DialogResult.Yes;

        public static string DecimalSql(decimal value) => value.ToString(CultureInfo.InvariantCulture);
        // Signed journal amount determines eligibility; MCAmount determines the debit in the base currency.
        public static string Line(long account,decimal amount,decimal mcAmount)
        {
            if(amount>=0) return "";
            return "INSERT #PetroXDebits VALUES(ISNULL(@entry,0),"+account.ToString(CultureInfo.InvariantCulture)+","+DecimalSql(-mcAmount)+");\n";
        }

        public static string RunBatch(string sql,long? entry,string plan, long? detail = null)
        {
            try
            {
                return Execute(entry, (db, tx) =>
                {
                    var history = OperationHistory.CaptureEntry(tx, entry.GetValueOrDefault(), detail);
                    using var cmd = BranchDatabase.WriteCommand(sql, db, tx);
                    cmd.ExecuteNonQuery();
                    history?.Complete(plan == ExistingDocumentDebits ? "ترحيل" : detail.HasValue ? "تعديل صف" : "تعديل");
                    return "ok";
                }, plan);
            }
            catch(Exception ex){return ex.Message;}
        }

        public const string ExistingDocumentDebits = @"INSERT #PetroXDebits SELECT @entry,AccountID,-SUM(CONVERT(decimal(38,16),MCAmount))
            FROM dbo.tblEntriesDetails WHERE ParentID=@entry AND Amount<0 GROUP BY AccountID;";

        public static string DetailPlan(long account, string amount, string equivalent, long replacedDetail = 0)
        {
            // A line editor replaces only one row. Include the other debits of the affected account.
            return ProposedLine(account.ToString(CultureInfo.InvariantCulture),amount,equivalent) +
                "IF (" + amount + ")<0 INSERT #PetroXDebits SELECT @entry,AccountID,-SUM(CONVERT(decimal(38,16),MCAmount))" +
                " FROM dbo.tblEntriesDetails WHERE ParentID=@entry AND Amount<0 AND AccountID=" + account +
                " AND ID<>" + replacedDetail + " GROUP BY AccountID;";
        }

        public static void ExecuteBatch(string sql,long entry,string plan,SqlParameter[] parameters)
        {
            using (var db=(SqlConnection)((ICloneable)dataAccessLayer.con).Clone())
            {
                BranchDatabase.Open(db);
                Execute(db,entry,(connection,tx) =>
                {
                    using (var cmd=BranchDatabase.WriteCommand(sql,connection,tx))
                    {
                        cmd.Parameters.Add("@entry",SqlDbType.BigInt).Value=entry;
                        cmd.Parameters.AddRange(parameters);
                        return cmd.ExecuteNonQuery();
                    }
                },plan,Convert.ToInt64(clsSettings.userID),Confirm,parameters);
            }
        }

        public static string RunProcedure(string name,SqlParameter[] parameters,long? entry,string plan)
        {
            using (var db=(SqlConnection)((ICloneable)dataAccessLayer.con).Clone())
            {
                BranchDatabase.Open(db);
                return Execute(db,entry,(connection,tx) =>
                {
                    var history = OperationHistory.CaptureEntry(tx, entry.GetValueOrDefault());
                    string action = "تعديل";
                    if (history != null && name.Equals("sp_MixesTies", StringComparison.OrdinalIgnoreCase))
                    {
                        var mode = Array.Find(parameters, p => p.ParameterName.Equals("@insert_type", StringComparison.OrdinalIgnoreCase));
                        switch (Convert.ToString(mode?.Value))
                        {
                            case "delete": action = "حذف"; break;
                            case "send": action = "ترحيل"; break;
                            case "unsend": action = "إلغاء الترحيل"; break;
                        }
                    }
                    string result = CallProcedure(tx, name, parameters);
                    history?.Complete(action);
                    return result;
                },plan,
                    Convert.ToInt64(clsSettings.userID),Confirm,parameters);
            }
        }

        public static string CallProcedure(SqlTransaction transaction,string name,SqlParameter[] parameters)
        {
            using (var cmd=new SqlCommand(name,transaction.Connection,transaction){CommandType=CommandType.StoredProcedure})
            {
                cmd.Parameters.AddRange(parameters);
                string procedure = name.Replace("[", "").Replace("]", "").Replace("dbo.", "");
                if (procedure.Equals("sp_SimpleTi", StringComparison.OrdinalIgnoreCase) || procedure.Equals("sp_EditSellBuyCurrency", StringComparison.OrdinalIgnoreCase))
                {
                    bool buy = Convert.ToString(cmd.Parameters["@insert_type"].Value) == "buy";
                    cmd.Parameters.Add("@buyDifferenceAccountID", SqlDbType.BigInt).Value = buy ? (object)ConfiguredAccounts.Id("CurrencyPurchaseDifferenceAccountNumber") : DBNull.Value;
                    cmd.Parameters.Add("@sellDifferenceAccountID", SqlDbType.BigInt).Value = buy ? DBNull.Value : (object)ConfiguredAccounts.Id("CurrencySaleDifferenceAccountNumber");
                }
                cmd.ExecuteNonQuery();
                return "ok";
            }
        }
    }
}
