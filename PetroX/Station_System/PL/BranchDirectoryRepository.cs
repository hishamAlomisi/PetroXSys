using System;
using System.Data;
using System.Data.SqlClient;
using dataAcess;

namespace Station_System.PL
{
    internal static class BranchDirectoryRepository
    {
        internal const int ArabicNameLength = 1500;
        internal const int EnglishNameLength = 150;
        internal const int PhoneLength = 50;
        internal const int DetailLength = 500;
        internal const string ProtectedBranchMessage = "فرعا الإدارة والمركز الرئيسي محميان من التعديل والحذف.";

        private const string EligibleAccount = "a.FatherNumber=@parent AND LTRIM(RTRIM(a.AccountType))=@accountType";
        private const string AccountCaption = "CASE WHEN a.ID IS NOT NULL THEN COALESCE(NULLIF(CONVERT(nvarchar(max),a.AccountName),N'')+N' ',N'')+" +
            "N'('+COALESCE(CONVERT(nvarchar(150),a.AccountNumber),CONVERT(nvarchar(25),a.ID))+N')' END";

        internal static (DataTable Branches, DataTable Accounts) Load()
        {
            clsSettings.RequireAdministrationBranch();
            string eligible = EligibleAccount + AccountVisibility.And("a.ID");
            using var connection = dataAccessLayer.CreateConnection();
            connection.Open();
            using (var installed = new SqlCommand("SELECT COL_LENGTH(N'dbo.tblBranches', N'IsProtected');", connection))
                if (installed.ExecuteScalar() == DBNull.Value)
                    throw new InvalidOperationException("شغّل تحديث البيانات من قائمة تهيئة لتجهيز دليل الفروع.");

            using var command = new SqlCommand(@"SELECT b.ID,b.BranchNameArabic,b.BranchNameEnglish,b.Phone,b.Address,b.Activity,b.AccountID,b.IsProtected,
       " + AccountCaption + @" AS AccountCaption,b.BranchVersion
FROM dbo.tblBranches b LEFT JOIN dbo.tblAccounts a ON a.ID=b.AccountID AND " + eligible + @"
ORDER BY b.ID;
SELECT a.ID AS AccountID," + AccountCaption + @" AS AccountCaption
FROM dbo.tblAccounts a WHERE " + eligible + " ORDER BY a.AccountNumber,a.ID;", connection);
            BindEligibility(command);
            using var adapter = new SqlDataAdapter(command);
            var result = new DataSet();
            adapter.Fill(result);
            DataTable branches = result.Tables[0];
            DataTable accounts = result.Tables[1];
            DataRow noAccount = accounts.NewRow();
            noAccount["AccountCaption"] = "بدون حساب";
            accounts.Rows.InsertAt(noAccount, 0);
            return (branches, accounts);
        }

        internal static long Save(DataRowView original, string arabicName, string englishName, string phone,
            string address, string activity, long? accountID)
        {
            clsSettings.RequireAdministrationBranch();
            if (string.IsNullOrWhiteSpace(arabicName)) throw new InvalidOperationException("أدخل اسم الفرع بالعربية.");

            bool editing = original != null;
            if (editing && original.Row.Field<bool>("IsProtected")) throw new InvalidOperationException(ProtectedBranchMessage);
            bool newAccount = accountID.HasValue && (!editing || original.Row.Field<long?>("AccountID") != accountID);
            using var connection = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            using var transaction = connection.BeginTransaction();
            using var command = new SqlCommand(@"SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON; SET QUOTED_IDENTIFIER ON; SET NUMERIC_ROUNDABORT OFF;
", connection, transaction);
            if (newAccount)
            {
                command.CommandText += @"IF NOT EXISTS (SELECT 1 FROM dbo.tblAccounts a WITH (HOLDLOCK)
    WHERE a.ID=@account AND " + EligibleAccount + AccountVisibility.And("a.ID") + @")
BEGIN
    RAISERROR(N'اختر حساباً فرعياً متاحاً تحت الحساب الأب للفروع المحدد في التهيئة الأساسية.', 16, 1);
    RETURN;
END;
";
                BindEligibility(command);
            }

            if (editing)
            {
                command.CommandText += @"UPDATE dbo.tblBranches SET BranchNameArabic=@arabic,BranchNameEnglish=@english,
    Phone=@phone,Address=@address,Activity=@activity,AccountID=@account
WHERE ID=@id AND BranchVersion=@version;
SELECT @@ROWCOUNT;";
                command.Parameters.Add("@id", SqlDbType.BigInt).Value = original["ID"];
                command.Parameters.Add("@version", SqlDbType.Binary, 8).Value = original["BranchVersion"];
            }
            else
                command.CommandText += @"INSERT dbo.tblBranches (BranchNameArabic,BranchNameEnglish,Phone,Address,Activity,AccountID)
VALUES (@arabic,@english,@phone,@address,@activity,@account);
SELECT CONVERT(bigint,SCOPE_IDENTITY());";

            command.Parameters.Add("@account", SqlDbType.BigInt).Value = (object)accountID ?? DBNull.Value;
            BindText(command, "@arabic", ArabicNameLength, arabicName);
            BindText(command, "@english", EnglishNameLength, englishName);
            BindText(command, "@phone", PhoneLength, phone);
            BindText(command, "@address", DetailLength, address);
            BindText(command, "@activity", DetailLength, activity);
            try
            {
                long result = Convert.ToInt64(command.ExecuteScalar());
                if (editing && result != 1)
                    throw new InvalidOperationException("تغيّر سجل الفرع بعد عرضه. اضغط تحديث وأعد التعديل.");

                transaction.Commit();
                return editing ? original.Row.Field<long>("ID") : result;
            }
            catch (SqlException error)
            {
                foreach (SqlError detail in error.Errors)
                {
                    if (detail.Number == 50000 && (detail.State == 61 || detail.State == 62))
                        throw new InvalidOperationException(detail.Message, error);
                    if (detail.Number == 2601 && detail.Message.IndexOf("UX_tblBranches_AccountID", StringComparison.OrdinalIgnoreCase) >= 0)
                        throw new InvalidOperationException("هذا الحساب مرتبط بفرع آخر.", error);
                    if (detail.Number == 1205)
                        throw new InvalidOperationException("تزامنت عمليتان على دليل الفروع. أعد المحاولة.", error);
                }
                throw;
            }
        }

        private static void BindEligibility(SqlCommand command)
        {
            command.Parameters.Add("@parent", SqlDbType.VarChar, 150).Value = ConfiguredAccounts.Number("BranchParentAccountNumber");
            command.Parameters.Add("@accountType", SqlDbType.NVarChar, 50).Value = "فرعي";
        }

        private static void BindText(SqlCommand command, string parameter, int length, string value)
        {
            string text = (value ?? string.Empty).Trim();
            if (text.Length > length) throw new InvalidOperationException("تجاوز أحد الحقول الحد المسموح لطوله.");
            command.Parameters.Add(parameter, SqlDbType.NVarChar, length).Value = text.Length == 0 ? (object)DBNull.Value : text;
        }
    }
}
