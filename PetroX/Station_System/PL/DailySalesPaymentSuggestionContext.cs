using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using dataAcess;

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
        private const string NumberPattern = @"\p{Nd}+(?:[.,٫٬]\p{Nd}+)*";
        private const string WorkerReceipt = "مقابل قبض نقد الى الحساب بيد العامل ";
        private static readonly string[] OtherNotes = { "مقابل عجز من مبلغ الفاتورة", "مقابل المبلغ المتبقي في تحصيل الفاتورة وقبوضات اخرى" };
        private static readonly Regex QuantityNote = new Regex(
            @"\A(?<start>مقابل\s+(?:بيع|قيمة|قبض\s+(?:الى|إلى)\s+حسابكم\s+قيمة)\s+)" + NumberPattern +
            @"(?<unit>\s+لتر)(?:\s+(?<label>(?:من\s+)?مادة\s+)?(?<material>.+?))?(?<price>\s+من\s+سعر\s+)" + NumberPattern);
        private static readonly Regex WorkerPart = new Regex(@"\s+(?:من\s+العامل|والعامل|للعامل|العامل)\s+");
        private readonly List<(long Id, string Name)> invoiceWorkers;
        private readonly List<string> knownWorkerNames;

        public string CurrencyName { get; private set; }
        public IReadOnlyList<DailySalesPaymentSuggestionMaterial> Materials { get; private set; }

        public DailySalesPaymentSuggestionContext(IEnumerable<DailySalesPaymentSuggestionMaterial> materials, string currencyName)
            : this(materials, currencyName, null, null) { }

        private DailySalesPaymentSuggestionContext(IEnumerable<DailySalesPaymentSuggestionMaterial> materials, string currencyName,
            IEnumerable<(long Id, string Name)> workers, IEnumerable<string> knownNames)
        {
            CurrencyName = (currencyName ?? string.Empty).Trim();
            Materials = (materials ?? Enumerable.Empty<DailySalesPaymentSuggestionMaterial>())
                .Where(material => material != null && material.MaterialId > 0 && material.Price > 0m && material.Name.Length > 0)
                .GroupBy(material => new { material.MaterialId, material.WorkerId, material.Price }).Select(group => group.First()).ToList().AsReadOnly();
            invoiceWorkers = (workers ?? Materials.Select(material => (Id: material.WorkerId, Name: material.WorkerName)))
                .Where(worker => worker.Id > 0).GroupBy(worker => worker.Id).Select(group => group.First()).ToList();
            knownWorkerNames = invoiceWorkers.Select(worker => worker.Name).Concat(knownNames ?? Enumerable.Empty<string>())
                .Where(name => !string.IsNullOrWhiteSpace(name)).Distinct().OrderByDescending(name => name.Length).ToList();
        }

        public static DailySalesPaymentSuggestionContext FromRows(DataTable rows, string currencyName, DataTable workers = null)
            => FromInvoiceRows(rows?.AsEnumerable(), currencyName, workers);

        internal static DailySalesPaymentSuggestionContext FromInvoiceRows(IEnumerable<DataRow> rows, string currencyName, DataTable workers)
        {
            var workerNames = WorkerNames(workers);
            var soldRows = ReadPumpSales(rows).ToList();
            var materials = soldRows.Where(row => row.Price > 0m).Select(row => new DailySalesPaymentSuggestionMaterial(
                row.Material, row.Name, row.Price, row.Worker, WorkerName(workerNames, row.Worker)));
            return new DailySalesPaymentSuggestionContext(materials, currencyName,
                soldRows.Select(row => (row.Worker, WorkerName(workerNames, row.Worker))),
                workerNames?.SelectMany(group => group));
        }

        internal static string BuildInvoicePostingNote(IEnumerable<DataRow> rows, string currencyName, ILookup<long, string> workerNames, string invoiceNote)
        {
            string currency = string.IsNullOrWhiteSpace(currencyName) ? string.Empty : " " + currencyName.Trim();
            var descriptions = ReadPumpSales(rows).GroupBy(row => new { row.Material, row.Worker, row.Price }).Select(group =>
            {
                string worker = WorkerName(workerNames, group.Key.Worker);
                return DisplayNumbers.Format(group.Sum(row => row.Quantity))
                    + " لتر من مادة " + group.First().Name
                    + " بسعر " + DisplayNumbers.Format(group.Key.Price) + currency
                    + (worker == null ? string.Empty : " للعامل " + worker);
            }).ToArray();
            string salesNote = descriptions.Length > 0 ? "مقابل بيع " + string.Join("، و", descriptions) : string.Empty;
            return DailySalesPaymentJournal.MergeNotes(salesNote, invoiceNote);
        }

        internal static ILookup<long, string> WorkerNames(DataTable workers) =>
            workers?.AsEnumerable().Where(row => row.RowState != DataRowState.Deleted)
                .ToLookup(row => QuickEntryPumpWorkers.ReadId(row["id"]), row => Convert.ToString(row["workerName"]).Trim());

        private static string WorkerName(ILookup<long, string> names, long id) => id > 0
            ? names?[id].FirstOrDefault(name => !string.IsNullOrWhiteSpace(name))?.Trim() ?? "رقم " + id.ToString(CultureInfo.InvariantCulture)
            : null;

        private static IEnumerable<(long Material, string Name, decimal Quantity, decimal Price, long Worker)>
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
                long worker = columns.Contains("workerID") ? QuickEntryPumpWorkers.ReadId(row["workerID"]) : 0;
                yield return (material, name, quantity, price, worker);
            }
        }

        public List<string> GetSuggestions(decimal amount) =>
            GetSuggestions(DailySalesPaymentKind.Cash, amount, "", "").Select(choice => choice.Text).ToList();

        internal List<PaymentNoteSuggestion> GetSuggestions(DailySalesPaymentKind kind, decimal amount, string note, string suggestedPrefix)
        {
            note = note ?? "";
            string prefix = !string.IsNullOrEmpty(suggestedPrefix) && note.StartsWith(suggestedPrefix, StringComparison.Ordinal)
                ? suggestedPrefix : "";
            string source = prefix.Length > 0 ? prefix : note;
            Match formula = QuantityNote.Match(source);
            bool receipt = kind == DailySalesPaymentKind.Receipt;
            bool showCurrency = true;
            string workerJoin = receipt ? " العامل " : " من العامل ";
            if (formula.Success)
            {
                string afterPrice = source.Substring(formula.Length);
                string currency = " " + CurrencyName;
                int consumed = CurrencyName.Length > 0 && afterPrice.StartsWith(currency, StringComparison.Ordinal) ? currency.Length : 0;
                Match worker = WorkerPart.Match(afterPrice);
                // The stored prefix has an exact boundary even if a worker was renamed since saving.
                // For older rows use the invoice/directory names to find the end of the worker's full name.
                if (worker.Success && (prefix.Length > 0 || worker.Index == consumed))
                {
                    string afterWorker = afterPrice.Substring(worker.Index + worker.Length);
                    string name = knownWorkerNames.FirstOrDefault(value => afterWorker.StartsWith(value, StringComparison.Ordinal));
                    if (prefix.Length > 0 || name != null)
                    {
                        workerJoin = worker.Value;
                        consumed = worker.Index + worker.Length + (name?.Length ?? 0);
                    }
                }
                showCurrency = prefix.Length > 0
                    ? (worker.Success ? worker.Index : afterPrice.Length) > 0
                    : CurrencyName.Length > 0 && afterPrice.StartsWith(currency, StringComparison.Ordinal);
                if (prefix.Length == 0) prefix = source.Substring(0, formula.Length + consumed);
            }
            var result = new List<PaymentNoteSuggestion>();
            var phrases = new List<string>();
            if (!formula.Success)
            {
                if (kind == DailySalesPaymentKind.Other) phrases.AddRange(OtherNotes);
                if (receipt)
                {
                    phrases.Add("مقابل قبض نقد الى حسابكم");
                    phrases.AddRange(invoiceWorkers.Select(worker => WorkerReceipt + worker.Name));
                }
                if (prefix.Length == 0)
                    prefix = phrases.Where(phrase => note.StartsWith(phrase, StringComparison.Ordinal))
                        .OrderByDescending(phrase => phrase.Length).FirstOrDefault() ?? "";
            }
            string suffix = note.Substring(prefix.Length);
            if (prefix.Length == 0 && suffix.Length > 0 && !char.IsWhiteSpace(suffix[0])) suffix = " " + suffix;
            foreach (string phrase in phrases) result.Add(new PaymentNoteSuggestion(phrase, suffix));
            if (amount <= 0m || (kind == DailySalesPaymentKind.Other && !formula.Success)) return result;

            string start = formula.Success ? formula.Groups["start"].Value : receipt ? "مقابل قبض الى حسابكم قيمة " : "مقابل بيع ";
            string unit = formula.Success ? formula.Groups["unit"].Value : " لتر";
            string priceJoin = formula.Success ? formula.Groups["price"].Value : " من سعر ";
            var workers = invoiceWorkers.Count > 0 ? invoiceWorkers : new List<(long Id, string Name)> { (0, "") };
            foreach (var material in Materials.GroupBy(item => item.MaterialId))
            {
                foreach (var worker in workers)
                {
                    var prices = material.Where(item => item.WorkerId == worker.Id).Select(item => item.Price).ToList();
                    if (prices.Count == 0) prices.AddRange(material.Select(item => item.Price).Distinct());
                    foreach (decimal price in prices)
                    {
                        decimal quantity;
                        try { quantity = amount / price; }
                        catch (OverflowException) { continue; }
                        string materialPart = !formula.Success || formula.Groups["material"].Success
                            ? " " + formula.Groups["label"].Value + material.First().Name : "";
                        string phrase = start + DisplayNumbers.Format(quantity, false) + unit + materialPart + priceJoin
                            + DisplayNumbers.Format(price, false) + (showCurrency && CurrencyName.Length > 0 ? " " + CurrencyName : "")
                            + (worker.Name.Length > 0 ? workerJoin + worker.Name : "");
                        result.Add(new PaymentNoteSuggestion(phrase, suffix));
                    }
                }
            }
            return result;
        }

        private static bool TryNumber(object value, out decimal number)
        {
            string text = dataAcess.Presentation.NumberBox.Normalize(Convert.ToString(value, CultureInfo.InvariantCulture).Trim());
            if (dataAcess.Presentation.NumberBox.CanEdit(text))
                return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out number);
            return decimal.TryParse(text, NumberStyles.Number | NumberStyles.AllowExponent, CultureInfo.CurrentCulture, out number);
        }
    }

    internal sealed class PaymentNoteSuggestion
    {
        internal string Prefix { get; }
        internal string Text { get; }
        internal PaymentNoteSuggestion(string prefix, string suffix) { Prefix = prefix; Text = prefix + suffix; }
        public override string ToString() => Text;
    }
}
