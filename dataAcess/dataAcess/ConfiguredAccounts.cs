using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace dataAcess
{
    public static class ConfiguredAccounts
    {
        private static readonly string[] fields = { "SalesAccountNumber", "CostOfSalesAccountNumber", "SalesReturnsAccountNumber", "FuelPriceDifferenceAccountNumber", "CurrencyPurchaseDifferenceAccountNumber", "CurrencySaleDifferenceAccountNumber", "CurrencyExchangeDifferenceAccountNumber", "InventoryAccountNumber", "SalaryAccountNumber", "AllowedDiscountAccountNumber", "EarnedDiscountAccountNumber", "CapitalAccountNumber", "PurchaseFeesParentAccountNumber", "CashParentAccountNumber", "BankParentAccountNumber", "WalletParentAccountNumber", "CustomerParentAccountNumber", "SupplierParentAccountNumber", "InventoryParentAccountNumber", "WorkerParentAccountNumber", "BranchParentAccountNumber", "PurchaseAccountNumber" };

        public static string Number(string field)
            => Resolve(field).Number;

        public static long Id(string field) => Resolve(field).Id;

        public static string OptionalNumber(string field) => Resolve(field, true).Number;

        public static System.Data.DataTable Children(System.Data.DataTable accounts, string field, bool exclude = false)
            => AccountListSource.Read(() => myData.cloneDataTable(accounts, ChildrenFilter(field, exclude)));

        public static string ChildrenFilter(string field, bool exclude = false)
        {
            string parent = Number(field).Replace("'", "''");
            return "accounttype='فرعي' and accountnumber " + (exclude ? "not like" : "like") + " '" + parent + "%' and accountnumber<>'" + parent + "'";
        }

        private static (long Id, string Number) Resolve(string field, bool optional = false)
        {
            if (!fields.Contains(field)) throw new ArgumentOutOfRangeException(nameof(field));
            using var connection = dataAccessLayer.CreateConnection();
            connection.Open();
            using var command = new SqlCommand(@"SELECT a.ID,a.AccountType,a.AccountNumber,NULLIF(LTRIM(RTRIM(s.[" + field + @"])),N'') FROM dbo.tblBasicSystemSettings s
LEFT JOIN dbo.tblAccounts a ON LTRIM(RTRIM(a.AccountNumber))=NULLIF(LTRIM(RTRIM(s.[" + field + @"])),N'') WHERE s.ID=1", connection);
            using var reader = command.ExecuteReader();
            if (!reader.Read()) throw new InvalidOperationException("حدد الحساب في التهيئة الأساسية للنظام قبل تنفيذ العملية: " + field);
            if (optional && reader.IsDBNull(3)) return (0, string.Empty);
            if (reader.IsDBNull(0)) throw new InvalidOperationException("الحساب المحدد في التهيئة الأساسية غير موجود: " + field);
            long id = reader.GetInt64(0);
            string type = Convert.ToString(reader[1], CultureInfo.InvariantCulture).Trim();
            string number = Convert.ToString(reader[2], CultureInfo.InvariantCulture).Trim();
            if (reader.Read()) throw new InvalidOperationException("رقم الحساب مكرر في الدليل: " + field);
            string[] prefixes = field == "InventoryAccountNumber" || field == "InventoryParentAccountNumber" ? new[] { "1237" } :
                field == "SalaryAccountNumber" || field == "PurchaseFeesParentAccountNumber" ? new[] { "3" } :
                field == "CapitalAccountNumber" ? new[] { "21" } :
                field == "CashParentAccountNumber" || field == "BankParentAccountNumber" || field == "WalletParentAccountNumber" ? new[] { "121" } :
                field == "CustomerParentAccountNumber" ? new[] { "122", "123" } :
                field == "SupplierParentAccountNumber" || field == "WorkerParentAccountNumber" ? new[] { "123" } :
                field == "BranchParentAccountNumber" ? new[] { "122" } : new[] { "3", "4" };
            if (id <= 0 || !prefixes.Any(prefix => number.StartsWith(prefix, StringComparison.Ordinal)) || type != (field.Contains("Parent") ? "رئيسي" : "فرعي"))
                throw new InvalidOperationException("نوع الحساب غير صالح في التهيئة الأساسية للنظام: " + field);
            return (id, number);
        }

        public static string IdText(string field) => Id(field).ToString(CultureInfo.InvariantCulture);
    }
}
