using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Station_System.PL
{
    public sealed class DailySalesPaymentSuggestionMaterial
    {
        public long MaterialId { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public long WorkerId { get; private set; }
        public string WorkerName { get; private set; }

        public DailySalesPaymentSuggestionMaterial(long materialId, string name, decimal price, long workerId = 0, string workerName = null)
        {
            MaterialId = materialId;
            Name = (name ?? string.Empty).Trim();
            Price = price;
            WorkerId = workerId;
            WorkerName = (workerName ?? string.Empty).Trim();
        }
    }

    public sealed class DailySalesPaymentSuggestionContext
    {
        private const string FullNumber = "#,##0.############################";

        public string CurrencyName { get; private set; }
        public IReadOnlyList<DailySalesPaymentSuggestionMaterial> Materials { get; private set; }

        public DailySalesPaymentSuggestionContext(IEnumerable<DailySalesPaymentSuggestionMaterial> materials, string currencyName)
        {
            CurrencyName = (currencyName ?? string.Empty).Trim();
            Materials = (materials ?? Enumerable.Empty<DailySalesPaymentSuggestionMaterial>())
                .Where(material => material != null && material.MaterialId > 0 && material.Price > 0m && material.Name.Length > 0)
                .GroupBy(material => new { material.MaterialId, material.WorkerId }).Select(group => group.First()).ToList().AsReadOnly();
        }

        public static DailySalesPaymentSuggestionContext FromRows(DataTable rows, string currencyName, DataTable workers = null)
        {
            var workerNames = WorkerNames(workers);
            var soldRows = ReadPumpSales(rows?.AsEnumerable()).Where(row => row.Price > 0m && row.Amount > 0m);
            var materials = new List<DailySalesPaymentSuggestionMaterial>();
            foreach (var materialRows in soldRows.GroupBy(row => new { row.Material, row.Worker }))
            {
                decimal price = materialRows.First().Price;
                if (materialRows.Any(row => row.Price != price))
                {
                    try
                    {
                        decimal effectivePrice = materialRows.Sum(row => row.Amount) / materialRows.Sum(row => row.Quantity);
                        decimal roundedPrice = decimal.Round(effectivePrice, 4, MidpointRounding.AwayFromZero);
                        price = roundedPrice > 0m ? roundedPrice : effectivePrice;
                    }
                    catch (OverflowException) { continue; }
                }
                long worker = materialRows.Key.Worker;
                if (price > 0m) materials.Add(new DailySalesPaymentSuggestionMaterial(materialRows.Key.Material,
                    materialRows.First().Name, price, worker, WorkerName(workerNames, worker)));
            }
            return new DailySalesPaymentSuggestionContext(materials, currencyName);
        }

        internal static string BuildInvoicePostingNote(IEnumerable<DataRow> rows, string currencyName, ILookup<long, string> workerNames, string invoiceNote)
        {
            string currency = string.IsNullOrWhiteSpace(currencyName) ? string.Empty : " " + currencyName.Trim();
            var descriptions = ReadPumpSales(rows).GroupBy(row => new { row.Material, row.Worker, row.Price }).Select(group =>
            {
                string worker = WorkerName(workerNames, group.Key.Worker);
                return group.Sum(row => row.Quantity).ToString(FullNumber, CultureInfo.InvariantCulture)
                    + " لتر من مادة " + group.First().Name
                    + " بسعر " + group.Key.Price.ToString(FullNumber, CultureInfo.InvariantCulture) + currency
                    + (worker == null ? string.Empty : " للعامل " + worker);
            }).ToArray();
            string salesNote = descriptions.Length > 0 ? "مقابل بيع " + string.Join("، و", descriptions) : string.Empty;
            return DailySalesPaymentJournal.MergeNotes(salesNote, invoiceNote);
        }

        private static ILookup<long, string> WorkerNames(DataTable workers) =>
            workers?.AsEnumerable().Where(row => row.RowState != DataRowState.Deleted)
                .ToLookup(row => QuickEntryPumpWorkers.ReadId(row["id"]), row => Convert.ToString(row["workerName"]).Trim());

        private static string WorkerName(ILookup<long, string> names, long id) => id > 0
            ? names?[id].FirstOrDefault(name => !string.IsNullOrWhiteSpace(name))?.Trim() ?? "رقم " + id.ToString(CultureInfo.InvariantCulture)
            : null;

        private static IEnumerable<(long Material, string Name, decimal Quantity, decimal Price, decimal Amount, long Worker)>
            ReadPumpSales(IEnumerable<DataRow> rows)
        {
            if (rows == null) yield break;
            foreach (DataRow row in rows)
            {
                var columns = row.Table.Columns;
                if (row.RowState == DataRowState.Deleted || !columns.Contains("pumpID") || !columns.Contains("materialID")
                    || !columns.Contains("المادة") || !columns.Contains("فارق القراءة") || !columns.Contains("سعر اللتر")) continue;
                long material = QuickEntryPumpWorkers.ReadId(row["materialID"]);
                if (QuickEntryPumpWorkers.ReadId(row["pumpID"]) == 0 || material == 0) continue;
                string name = Convert.ToString(row["المادة"], CultureInfo.CurrentCulture).Trim();
                if (name.Length == 0 || !TryNumber(row["فارق القراءة"], out decimal quantity) || quantity <= 0m
                    || !TryNumber(row["سعر اللتر"], out decimal price) || price < 0m) continue;
                decimal amount = 0m;
                if (columns.Contains("القيمة")) TryNumber(row["القيمة"], out amount);
                long worker = columns.Contains("workerID") ? QuickEntryPumpWorkers.ReadId(row["workerID"]) : 0;
                yield return (material, name, quantity, price, amount, worker);
            }
        }

        public List<string> GetSuggestions(decimal amount)
        {
            var result = new List<string>();
            if (amount <= 0m) return result;
            foreach (DailySalesPaymentSuggestionMaterial material in Materials)
            {
                decimal quantity;
                try { quantity = amount / material.Price; }
                catch (OverflowException) { continue; }
                // Truncate to two decimal places, matching 1000 / 150 = 6.66.
                decimal wholeQuantity = decimal.Truncate(quantity);
                quantity = wholeQuantity + decimal.Truncate((quantity - wholeQuantity) * 100m) / 100m;
                result.Add("مقابل بيع " + quantity.ToString("0.##", CultureInfo.InvariantCulture)
                    + " لتر " + material.Name + " من سعر " + material.Price.ToString(material.Price < 0.0001m ? "0.############################" : "0.####", CultureInfo.InvariantCulture)
                    + (CurrencyName.Length > 0 ? " " + CurrencyName : string.Empty)
                    + (material.WorkerName.Length > 0 ? " من العامل " + material.WorkerName : string.Empty));
            }
            return result;
        }

        private static bool TryNumber(object value, out decimal number)
        {
            var normalized = new StringBuilder();
            bool arabicSeparators = false;
            foreach (char character in Convert.ToString(value, CultureInfo.CurrentCulture).Trim())
            {
                if (character >= '٠' && character <= '٩') normalized.Append((char)('0' + character - '٠'));
                else if (character >= '۰' && character <= '۹') normalized.Append((char)('0' + character - '۰'));
                else if (character == '٫') { normalized.Append('.'); arabicSeparators = true; }
                else if (character == '٬') arabicSeparators = true;
                else normalized.Append(character);
            }
            if (arabicSeparators)
                return decimal.TryParse(normalized.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out number);
            return decimal.TryParse(normalized.ToString(), NumberStyles.Number, CultureInfo.CurrentCulture, out number)
                || decimal.TryParse(normalized.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out number);
        }
    }
}
