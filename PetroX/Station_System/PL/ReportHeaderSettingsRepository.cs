using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using dataAcess;

namespace Station_System.PL
{
    internal static class ReportHeaderSettingsRepository
    {
        internal const int NameLength = 250;
        internal const int AddressLength = 500;
        internal const int PhonesLength = 500;
        internal const int MaximumLogoBytes = 10 * 1024 * 1024;

        internal static void RefreshCache()
        {
            long branchID = clsSettings.BranchID;
            if (branchID <= 0) { ReportHeaderCache.MarkUnavailable(); return; }

            using var connection = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            using var command = new SqlCommand(@"SELECT BranchID,ArabicName,EnglishName,ArabicAddress,EnglishAddress,Phones,LogoPng
FROM dbo.tblReportHeaders WHERE BranchID=@branch OR BranchID=@administration;", connection);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branchID;
            command.Parameters.Add("@administration", SqlDbType.BigInt).Value = clsSettings.AdministrationBranchID;
            try
            {
                var loaded = new List<ReportHeaderRecord>();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        loaded.Add(new ReportHeaderRecord(reader.GetInt64(0), Text(reader, 1), Text(reader, 2),
                            Text(reader, 3), Text(reader, 4), Text(reader, 5), reader.IsDBNull(6) ? null : (byte[])reader[6]));
                }
                ReportHeaderCache.Replace(loaded);
            }
            catch (SqlException error) when (error.Number == 208)
            {
                // The embedded migration may not have been applied yet.
                ReportHeaderCache.MarkUnavailable();
            }
        }

        internal static ReportHeaderRecord Save(long branchID, string arabicName, string englishName,
            string arabicAddress, string englishAddress, string phones, byte[] logoPng)
        {
            if (branchID <= 0 || branchID != clsSettings.BranchID)
                throw new InvalidOperationException("أعد تسجيل الدخول إلى الفرع المطلوب قبل حفظ ترويسته.");
            if (logoPng?.Length > MaximumLogoBytes)
                throw new InvalidOperationException("حجم الشعار أكبر من الحد المسموح به وهو 10 ميغابايت.");

            ValidateText(arabicName, NameLength, "الاسم العربي");
            ValidateText(englishName, NameLength, "الاسم الإنجليزي");
            ValidateText(arabicAddress, AddressLength, "العنوان العربي");
            ValidateText(englishAddress, AddressLength, "العنوان الإنجليزي");
            ValidateText(phones, PhonesLength, "أرقام الهواتف");

            using var connection = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            using var transaction = connection.BeginTransaction();
            using var command = new SqlCommand(@"UPDATE dbo.tblReportHeaders WITH (UPDLOCK,HOLDLOCK)
SET ArabicName=@arabicName,EnglishName=@englishName,ArabicAddress=@arabicAddress,
    EnglishAddress=@englishAddress,Phones=@phones,LogoPng=@logo,UpdatedAt=SYSUTCDATETIME()
WHERE BranchID=@branch;
IF @@ROWCOUNT=0
    INSERT dbo.tblReportHeaders(BranchID,ArabicName,EnglishName,ArabicAddress,EnglishAddress,Phones,LogoPng)
    VALUES(@branch,@arabicName,@englishName,@arabicAddress,@englishAddress,@phones,@logo);", connection, transaction);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branchID;
            BindText(command, "@arabicName", NameLength, arabicName);
            BindText(command, "@englishName", NameLength, englishName);
            BindText(command, "@arabicAddress", AddressLength, arabicAddress);
            BindText(command, "@englishAddress", AddressLength, englishAddress);
            BindText(command, "@phones", PhonesLength, phones);
            command.Parameters.Add("@logo", SqlDbType.VarBinary, -1).Value = (object)logoPng ?? DBNull.Value;
            command.ExecuteNonQuery();
            transaction.Commit();

            return new ReportHeaderRecord(branchID, Clean(arabicName), Clean(englishName), Clean(arabicAddress),
                Clean(englishAddress), Clean(phones), logoPng);
        }

        internal static void UseAdministrationHeader(long branchID)
        {
            if (branchID <= 0 || branchID != clsSettings.BranchID || branchID == clsSettings.AdministrationBranchID)
                throw new InvalidOperationException("لا يمكن إزالة ترويسة فرع الإدارة أو تعديل فرع غير الفرع الحالي.");
            using var connection = dataAccessLayer.CreateConnection();
            BranchDatabase.Open(connection);
            using var command = new SqlCommand("DELETE dbo.tblReportHeaders WHERE BranchID=@branch;", connection);
            command.Parameters.Add("@branch", SqlDbType.BigInt).Value = branchID;
            command.ExecuteNonQuery();
        }

        internal static byte[] NormalizeLogo(byte[] source)
        {
            if (source == null || source.Length == 0) return null;
            if (source.Length > MaximumLogoBytes)
                throw new InvalidOperationException("حجم ملف الشعار أكبر من الحد المسموح به وهو 10 ميغابايت.");

            try
            {
                using var input = new MemoryStream(source, false);
                using var image = Image.FromStream(input, false, true);
                if (image.Width < 1 || image.Height < 1 || image.Width > 4096 || image.Height > 4096)
                    throw new InvalidOperationException("أبعاد صورة الشعار غير مقبولة.");
                using var png = new MemoryStream();
                using (var bitmap = new Bitmap(image)) bitmap.Save(png, ImageFormat.Png);
                if (png.Length > MaximumLogoBytes)
                    throw new InvalidOperationException("حجم صورة الشعار بعد تحويلها أكبر من الحد المسموح به.");
                return png.ToArray();
            }
            catch (InvalidOperationException) { throw; }
            catch (Exception error) when (error is ArgumentException || error is OutOfMemoryException || error is ExternalException)
            {
                throw new InvalidOperationException("تعذر قراءة ملف الشعار. اختر صورة PNG أو JPEG أو BMP صالحة.", error);
            }
        }

        private static string Text(SqlDataReader reader, int ordinal) => reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal).Trim();

        private static void ValidateText(string value, int length, string caption)
        {
            if (Clean(value).Length > length) throw new InvalidOperationException("تجاوز حقل " + caption + " الحد المسموح لطوله.");
        }

        private static void BindText(SqlCommand command, string parameter, int length, string value)
        {
            string text = Clean(value);
            command.Parameters.Add(parameter, SqlDbType.NVarChar, length).Value = text.Length == 0 ? (object)DBNull.Value : text;
        }

        private static string Clean(string value) => (value ?? string.Empty).Trim();
    }
}
