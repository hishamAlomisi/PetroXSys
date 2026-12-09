using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Station_System.PL
{
    public sealed class LastPurchasePrice
    {
        public long EntryId { get; internal set; }
        public decimal? PurchasePriceWithoutFees { get; internal set; }
        public decimal? PurchasePriceWithFees { get; internal set; }
        public decimal? SalePrice { get; internal set; }
    }

    public static class PurchasePriceHistory
    {
        internal static Func<SqlConnection> ConnectionFactory;

        internal const string LatestPurchaseSql = @"
SELECT TOP (1) b.EntryID,b.quantity,b.materialAmount,b.salePrice,b.invoiceTotalAmount,b.ajoorTotal
FROM dbo.tblBuyMaterials b
INNER JOIN dbo.tblEntries e ON e.id=b.EntryID
WHERE b.materialID=@material AND e.DocType=N'فاتورة مشتريات مشتقات'
ORDER BY b.id DESC,b.EntryID DESC;";

        public static LastPurchasePrice GetLatest(long materialId)
        {
            if (materialId <= 0) return null;
            using (SqlConnection connection = ConnectionFactory == null ? TankRepository.OpenConnection() : ConnectionFactory())
            {
                dataAcess.BranchDatabase.Open(connection);
                using (SqlCommand command = dataAcess.BranchDatabase.ReadCommand(LatestPurchaseSql, connection))
                {
                    command.CommandTimeout = 30;
                    command.Parameters.Add("@material", SqlDbType.BigInt).Value = materialId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        decimal? net = ReadAmount(reader.GetValue(2));
                        decimal? gross = ReadAmount(reader.GetValue(4)) ?? net + (ReadAmount(reader.GetValue(5)) ?? 0m);
                        return FromStoredValues(Convert.ToInt64(reader.GetValue(0), CultureInfo.InvariantCulture),
                            ReadAmount(reader.GetValue(1)), net, ReadAmount(reader.GetValue(3)), gross);
                    }
                }
            }
        }

        internal static decimal? ReadAmount(object value)
        {
            if (value == null || value == DBNull.Value || value is string text && string.IsNullOrWhiteSpace(text)) return null;
            if (value is double legacy)
                return decimal.Parse(legacy.ToString("R", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture);
            if (value is string number) value = dataAcess.Presentation.NumberBox.Normalize(number);
            return dataAcess.DisplayNumbers.ReadAmount(value, CultureInfo.CurrentCulture);
        }

        internal static LastPurchasePrice FromStoredValues(long entryId, decimal? quantity, decimal? materialAmount, decimal? salePrice, decimal? totalWithFees)
        {
            // The form stores the supplier's material amount separately from invoiceTotalAmount.
            decimal? price = quantity.HasValue && quantity.Value > 0m && materialAmount.HasValue && materialAmount.Value >= 0m
                ? materialAmount.Value / quantity.Value : (decimal?)null;
            return new LastPurchasePrice
            {
                EntryId = entryId,
                PurchasePriceWithoutFees = price,
                PurchasePriceWithFees = quantity > 0m ? totalWithFees / quantity : null,
                SalePrice = salePrice.HasValue && salePrice.Value >= 0m ? salePrice : null
            };
        }

    }
}
