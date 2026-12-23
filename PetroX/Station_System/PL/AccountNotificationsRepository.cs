using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using dataAcess;

namespace Station_System.PL
{
    public sealed class AccountNotificationSettings
    {
        public long Id { get; set; }
        public long AccountId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        internal string BranchName { get; set; } = string.Empty;
        public List<string> PhoneNumbers { get; set; } = new List<string>();
        public List<string> DocumentTypes { get; set; } = new List<string>();
        public bool AllDocuments { get; set; }
        public bool SmsEnabled { get; set; }
        public bool WhatsAppEnabled { get; set; }
        public bool SendDocumentImage { get; set; }
        public bool GroupOnly { get; set; }
        public bool SendBalance { get; set; }
    }

    public sealed class NotificationDocumentChoice
    {
        public string Value { get; set; }
        public string Label { get; set; }
        public override string ToString() { return Label; }
    }

    public static partial class AccountNotificationsRepository
    {
        internal static Func<SqlConnection> ConnectionFactory;
        public static List<NotificationDocumentChoice> DocumentChoices
        {
            get
            {
                return EntryDocumentTypes.Names.Select(name => new NotificationDocumentChoice { Value=name, Label=name }).ToList();
            }
        }
        public static List<string> DocumentTypeChoices { get { return DocumentChoices.Select(d=>d.Value).ToList(); } }

        private static SqlConnection Open()
        {
            SqlConnection connection=ConnectionFactory==null ? TankRepository.OpenConnection() : ConnectionFactory();
            try
            {
                BranchDatabase.Open(connection);
                using(SqlCommand options=connection.CreateCommand())
                {
                    options.CommandText="SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET QUOTED_IDENTIFIER ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;";
                    options.ExecuteNonQuery();
                }
                return connection;
            }
            catch { connection.Dispose(); throw; }
        }

        public static void EnsureSchema()
        {
            using(SqlConnection connection=Open())
            using(SqlCommand command=connection.CreateCommand())
            {
                command.CommandTimeout=60;
                command.CommandText=@"SELECT CASE WHEN OBJECT_ID(N'dbo.tblAccountNotifications',N'U') IS NOT NULL
AND OBJECT_ID(N'dbo.tblAccountNotificationPhones',N'U') IS NOT NULL
AND COL_LENGTH(N'dbo.tblAccountNotificationPhones',N'phoneKey') IS NOT NULL
AND EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.tblAccountNotificationPhones') AND name=N'UX_tblAccountNotificationPhones_AccountPhoneKey')
AND OBJECT_ID(N'dbo.tblAccountNotificationDocuments',N'U') IS NOT NULL
AND COL_LENGTH(N'dbo.tblMessages',N'notificationID') IS NOT NULL
AND COL_LENGTH(N'dbo.tblMessages',N'messageText') IS NOT NULL
AND EXISTS(SELECT 1 FROM sys.triggers WHERE object_id=OBJECT_ID(N'dbo.trg_AccountNotifications_EntriesDetails_Insert') AND is_disabled=0)
AND EXISTS(SELECT 1 FROM sys.triggers WHERE object_id=OBJECT_ID(N'dbo.trg_AccountNotifications_EntriesDetails_Update') AND is_disabled=0)
THEN 1 ELSE 0 END;";
                if(Convert.ToInt32(command.ExecuteScalar(),CultureInfo.InvariantCulture)==1) return;
                command.CommandText=InstallSql;
                command.ExecuteNonQuery();
            }
        }

        public static DataTable GetPostingAccounts()
        {
            using(SqlConnection connection=Open())
            using(SqlCommand command=BranchDatabase.ReadCommand(@"SELECT id,AccountNumber AS accountNumber,AccountName AS accountName,
CONVERT(nvarchar(150),ISNULL(AccountName,''))+N' ('+CONVERT(nvarchar(50),AccountNumber)+N')' AS DisplayName
FROM dbo.tblAccounts WHERE LTRIM(RTRIM(AccountType))=N'فرعي'" + AccountVisibility.And("ID") + " ORDER BY AccountNumber,AccountName;",connection))
            using(SqlDataAdapter adapter=new SqlDataAdapter(command))
            {
                var table=new DataTable(); adapter.Fill(table); return table;
            }
        }

        public static string NormalizePhone(string value)
        {
            if(string.IsNullOrWhiteSpace(value)) throw new ArgumentException("أدخل رقم الهاتف.");
            string raw=value.Trim(); var digits=new StringBuilder(); bool plus=false;
            for(int index=0;index<raw.Length;index++)
            {
                char character=raw[index]; int number=(int)char.GetNumericValue(character);
                if(char.IsDigit(character) && number>=0 && number<=9) digits.Append((char)('0'+number));
                else if(character=='+' && index==0) plus=true;
                else if(char.IsWhiteSpace(character) || character=='-' || character=='(' || character==')') { }
                else throw new ArgumentException("رقم الهاتف يحتوي على محارف غير صحيحة.");
            }
            string normalized=digits.ToString();
            if(normalized.StartsWith("00",StringComparison.Ordinal)) { plus=true; normalized=normalized.Substring(2); }
            if(normalized.Length<5 || normalized.Length>20) throw new ArgumentException("رقم الهاتف يجب أن يحتوي على 5 إلى 20 رقماً.");
            return (plus?"+":"")+normalized;
        }

        public static void Validate(AccountNotificationSettings settings)
        {
            if(settings==null) throw new ArgumentNullException("settings");
            if(settings.Id<0 || settings.AccountId<=0) throw new InvalidOperationException("اختر حساباً فرعياً صحيحاً.");
            if(!settings.WhatsAppEnabled && (settings.SendDocumentImage || settings.GroupOnly))
                throw new InvalidOperationException("يجب تفعيل إشعارات واتساب قبل إرسال صورة المستند أو الإرسال إلى المجموعة فقط.");
            settings.GroupName=(settings.GroupName??string.Empty).Trim();
            if(settings.GroupName.Length>200) throw new InvalidOperationException("اسم المجموعة أطول من الحد المسموح (200 حرف).");
            if(settings.GroupOnly && settings.GroupName.Length==0) throw new InvalidOperationException("لا توجد مجموعة واتساب. أدخل اسم المجموعة قبل الحفظ.");
            settings.PhoneNumbers=settings.PhoneNumbers??new List<string>();
            var phones=settings.PhoneNumbers.Select(NormalizePhone).ToList();
            if(phones.Count!=phones.Select(p=>p.TrimStart('+')).Distinct(StringComparer.Ordinal).Count()) throw new InvalidOperationException("رقم الهاتف مكرر في القائمة.");
            if(phones.Count==0 && !settings.GroupOnly) throw new InvalidOperationException("أضف رقم هاتف واحداً على الأقل.");
            settings.PhoneNumbers=phones;
            var docs=(settings.DocumentTypes??new List<string>()).Select(d=>(d??string.Empty).Trim()).Distinct(StringComparer.Ordinal).ToList();
            if(docs.Any(d=>!DocumentTypeChoices.Contains(d,StringComparer.Ordinal))) throw new InvalidOperationException("نوع المستند المحدد غير صحيح.");
            if(!settings.AllDocuments && docs.Count==0) throw new InvalidOperationException("حدد مستنداً واحداً على الأقل أو كافة المستندات.");
            settings.DocumentTypes=settings.AllDocuments ? new List<string>() : docs;
        }

        public static List<AccountNotificationSettings> GetAll()
        {
            EnsureSchema();
            using(SqlConnection connection=Open())
            using(SqlTransaction transaction=connection.BeginTransaction(IsolationLevel.Serializable))
            {
                List<AccountNotificationSettings> records=ReadSettings(connection,transaction,null);
                transaction.Commit();
                return records;
            }
        }

        public static AccountNotificationSettings Get(long id)
        {
            if(id<=0) return null;
            return GetAll().FirstOrDefault(s=>s.Id==id);
        }

        private static List<AccountNotificationSettings> ReadSettings(SqlConnection connection,SqlTransaction transaction,long? accountId)
        {
            string filter=accountId.HasValue ? " WHERE n.accountID=@account" : string.Empty;
            using(SqlCommand command=BranchDatabase.ReadCommand(@"SELECT n.id,n.accountID,n.groupName,n.allDocuments,n.smsEnabled,n.whatsAppEnabled,
n.sendDocumentImage,n.groupOnly,n.sendBalance,a.AccountNumber,a.AccountName
FROM dbo.tblAccountNotifications n INNER JOIN dbo.tblAccounts a ON a.id=n.accountID"+filter+@" ORDER BY n.id;
SELECT p.notificationID,p.phoneNumber FROM dbo.tblAccountNotificationPhones p INNER JOIN dbo.tblAccountNotifications n ON n.id=p.notificationID"+filter+@" ORDER BY p.phoneNumber;
SELECT d.notificationID,d.documentType FROM dbo.tblAccountNotificationDocuments d INNER JOIN dbo.tblAccountNotifications n ON n.id=d.notificationID"+filter+" ORDER BY d.documentType;",connection,transaction))
            using(SqlDataAdapter adapter=new SqlDataAdapter(command))
            {
                if(accountId.HasValue) command.Parameters.Add("@account",SqlDbType.BigInt).Value=accountId.Value;
                var data=new DataSet(); adapter.Fill(data);
                var records=new Dictionary<long,AccountNotificationSettings>();
                foreach(DataRow row in data.Tables[0].Rows)
                {
                    var record=new AccountNotificationSettings
                    {
                        Id=Convert.ToInt64(row[0]),AccountId=Convert.ToInt64(row[1]),GroupName=Convert.ToString(row[2]),
                        AllDocuments=Convert.ToBoolean(row[3]),SmsEnabled=Convert.ToBoolean(row[4]),WhatsAppEnabled=Convert.ToBoolean(row[5]),
                        SendDocumentImage=Convert.ToBoolean(row[6]),GroupOnly=Convert.ToBoolean(row[7]),SendBalance=Convert.ToBoolean(row[8]),
                        AccountNumber=Convert.ToString(row[9]),AccountName=Convert.ToString(row[10]),
                        BranchName=row.Table.Columns.Contains("BranchName") ? Convert.ToString(row["BranchName"]) : string.Empty
                    };
                    records.Add(record.Id,record);
                }
                foreach(DataRow row in data.Tables[1].Rows)
                    if(records.TryGetValue(Convert.ToInt64(row[0]), out var notification))
                        notification.PhoneNumbers.Add(Convert.ToString(row[1]));
                foreach(DataRow row in data.Tables[2].Rows)
                    if(records.TryGetValue(Convert.ToInt64(row[0]), out var notification))
                        notification.DocumentTypes.Add(Convert.ToString(row[1]));
                return records.Values.OrderBy(s=>s.Id).ToList();
            }
        }

        // The editor replaces both child collections. Keep them with the parent in one history row.
        private static OperationHistory CaptureHistory(SqlTransaction transaction, long id) =>
            OperationHistory.Capture(transaction, "إشعارات الحسابات", id, BranchDatabase.ScopeRead(@"
                SELECT n.id AS [الرقم], a.AccountName AS [الحساب], n.groupName AS [اسم المجموعة],
                    n.allDocuments AS [كل المستندات], n.smsEnabled AS [رسائل نصية], n.whatsAppEnabled AS [واتساب],
                    n.sendDocumentImage AS [صورة المستند], n.groupOnly AS [المجموعة فقط], n.sendBalance AS [إرسال الرصيد]
                FROM dbo.tblAccountNotifications n WITH(UPDLOCK,HOLDLOCK)
                LEFT JOIN dbo.tblAccounts a ON a.id=n.accountID WHERE n.id=@id;
                SELECT documentType AS [نوع المستند] FROM dbo.tblAccountNotificationDocuments WHERE notificationID=@id ORDER BY documentType;
                SELECT CASE WHEN LEN(phoneNumber)>4 THEN '****'+RIGHT(phoneNumber,4) ELSE '****' END AS [الهاتف]
                FROM dbo.tblAccountNotificationPhones WHERE notificationID=@id ORDER BY phoneNumber;"));

        public static long Save(AccountNotificationSettings settings)
        {
            Validate(settings); EnsureSchema();
            using(SqlConnection connection=Open())
            using(SqlTransaction transaction=connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    using(SqlCommand account=BranchDatabase.ReadCommand("SELECT id FROM dbo.tblAccounts WITH(UPDLOCK,HOLDLOCK) WHERE id=@account AND LTRIM(RTRIM(AccountType))=N'فرعي';",connection,transaction))
                    {
                        account.Parameters.Add("@account",SqlDbType.BigInt).Value=settings.AccountId;
                        if(account.ExecuteScalar()==null) throw new InvalidOperationException("الحساب المحدد غير موجود أو ليس حساباً فرعياً.");
                    }
                    if(settings.Id>0)
                    {
                        using(SqlCommand existing=BranchDatabase.ReadCommand("SELECT id FROM dbo.tblAccountNotifications WITH(UPDLOCK,HOLDLOCK) WHERE id=@id;",connection,transaction))
                        {
                            existing.Parameters.Add("@id",SqlDbType.BigInt).Value=settings.Id;
                            if(existing.ExecuteScalar()==null) throw new InvalidOperationException("سجل الإشعارات لم يعد موجوداً. حدّث القائمة.");
                        }
                    }
                    foreach(AccountNotificationSettings existing in ReadSettings(connection,transaction,settings.AccountId).Where(s=>s.Id!=settings.Id))
                    {
                        if(existing.PhoneNumbers.Select(p=>p.TrimStart('+')).Intersect(settings.PhoneNumbers.Select(p=>p.TrimStart('+')),StringComparer.Ordinal).Any())
                            throw new InvalidOperationException("يوجد سجل لهذا الحساب بأحد أرقام الهواتف نفسها. لا يمكن تكراره.");
                        bool sameDocuments=existing.AllDocuments && settings.AllDocuments
                            || (!existing.AllDocuments && !settings.AllDocuments && new HashSet<string>(existing.DocumentTypes,StringComparer.Ordinal).SetEquals(settings.DocumentTypes));
                        if(sameDocuments) throw new InvalidOperationException("يمكن تكرار الحساب بأرقام هواتف مختلفة فقط إذا اختلفت المستندات المحددة أيضاً.");
                    }
                    long id=settings.Id;
                    var history=id>0 ? CaptureHistory(transaction,id) : null;
                    if(id>0)
                    {
                        using(SqlCommand clear=BranchDatabase.WriteCommand("DELETE dbo.tblAccountNotificationPhones WHERE notificationID=@id; DELETE dbo.tblAccountNotificationDocuments WHERE notificationID=@id;",connection,transaction))
                        { clear.Parameters.Add("@id",SqlDbType.BigInt).Value=id; clear.ExecuteNonQuery(); }
                    }
                    using(SqlCommand command=BranchDatabase.WriteCommand(id==0 ? @"INSERT dbo.tblAccountNotifications(accountID,groupName,allDocuments,smsEnabled,whatsAppEnabled,sendDocumentImage,groupOnly,sendBalance)
VALUES(@account,@group,@all,@sms,@wa,@image,@groupOnly,@balance); SELECT CONVERT(bigint,SCOPE_IDENTITY());" : @"UPDATE dbo.tblAccountNotifications SET accountID=@account,groupName=@group,allDocuments=@all,smsEnabled=@sms,whatsAppEnabled=@wa,
sendDocumentImage=@image,groupOnly=@groupOnly,sendBalance=@balance,updatedAt=GETDATE() WHERE id=@id; SELECT @id;",connection,transaction))
                    {
                        AddValues(command,settings); id=Convert.ToInt64(command.ExecuteScalar(),CultureInfo.InvariantCulture);
                    }
                    foreach(string phone in settings.PhoneNumbers)
                    {
                        using(SqlCommand command=BranchDatabase.WriteCommand("INSERT dbo.tblAccountNotificationPhones(notificationID,accountID,phoneNumber) VALUES(@id,@account,@phone);",connection,transaction))
                        {
                            command.Parameters.Add("@id",SqlDbType.BigInt).Value=id; command.Parameters.Add("@account",SqlDbType.BigInt).Value=settings.AccountId;
                            command.Parameters.Add("@phone",SqlDbType.VarChar,25).Value=phone; command.ExecuteNonQuery();
                        }
                    }
                    foreach(string document in settings.DocumentTypes)
                    {
                        using(SqlCommand command=BranchDatabase.WriteCommand("INSERT dbo.tblAccountNotificationDocuments(notificationID,documentType) VALUES(@id,@document);",connection,transaction))
                        {
                            command.Parameters.Add("@id",SqlDbType.BigInt).Value=id; command.Parameters.Add("@document",SqlDbType.NVarChar,50).Value=document; command.ExecuteNonQuery();
                        }
                    }
                    history?.Complete("تعديل");
                    transaction.Commit(); settings.Id=id; return id;
                }
                catch { try { transaction.Rollback(); } catch(InvalidOperationException) { } throw; }
            }
        }

        private static void AddValues(SqlCommand command,AccountNotificationSettings settings)
        {
            command.Parameters.Add("@id",SqlDbType.BigInt).Value=settings.Id;
            command.Parameters.Add("@account",SqlDbType.BigInt).Value=settings.AccountId;
            command.Parameters.Add("@group",SqlDbType.NVarChar,200).Value=settings.GroupName;
            command.Parameters.Add("@all",SqlDbType.Bit).Value=settings.AllDocuments;
            command.Parameters.Add("@sms",SqlDbType.Bit).Value=settings.SmsEnabled;
            command.Parameters.Add("@wa",SqlDbType.Bit).Value=settings.WhatsAppEnabled;
            command.Parameters.Add("@image",SqlDbType.Bit).Value=settings.SendDocumentImage;
            command.Parameters.Add("@groupOnly",SqlDbType.Bit).Value=settings.GroupOnly;
            command.Parameters.Add("@balance",SqlDbType.Bit).Value=settings.SendBalance;
        }

        public static void Delete(long id)
        {
            if(id<=0) throw new InvalidOperationException("اختر السجل المراد حذفه.");
            EnsureSchema();
            using(SqlConnection connection=Open())
            using(SqlTransaction transaction=connection.BeginTransaction())
            using(SqlCommand command=BranchDatabase.WriteCommand("DELETE dbo.tblAccountNotifications WHERE id=@id;",connection,transaction))
            {
                var history=CaptureHistory(transaction,id);
                command.Parameters.Add("@id",SqlDbType.BigInt).Value=id;
                if(command.ExecuteNonQuery()==0) throw new InvalidOperationException("السجل لم يعد موجوداً. حدّث القائمة.");
                history.Complete("حذف");
                transaction.Commit();
            }
        }
    }
}
