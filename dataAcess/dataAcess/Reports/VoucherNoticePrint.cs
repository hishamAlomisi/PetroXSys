using System;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Reporting.WinForms;
using QRCoder;
using dataAcess.Presentation;

namespace dataAcess.Reports
{
    public sealed class VoucherNotice
    {
        public string Caption { get; internal set; }
        public string Number { get; internal set; }
        public string Date { get; internal set; }
        public string AccountName { get; internal set; }
        public string AccountNumber { get; internal set; }
        public decimal Amount { get; internal set; }
        public string Currency { get; internal set; }
        public string Words { get; internal set; }
        public string Message { get; internal set; }
        public string Notes { get; internal set; }
        public string Signatures { get; internal set; }
        public string EnteredBy { get; internal set; }
        public string PrintUser { get; internal set; }
        public byte[] QrImage { get; internal set; }
    }

    public static class VoucherNoticePrint
    {
        private const string JournalSignatures = "مسؤول الحسابات  ........................                 المدير العام  ........................";
        private const string CashSignatures = "أمين الصندوق  ..................       مسؤول الحسابات  ..................       المدير العام  ..................";

        private static string Field(DataRow row, string name) => Convert.ToString(row[name], CultureInfo.InvariantCulture);

        public static VoucherNotice[] Journal(string number, object date, decimal amount, string currency, string debitName,
            string debitNumber, string creditName, string creditNumber, string notes, string enteredBy, string copy = "")
        {
            return new[]
            {
                Create("سند إشعار مدين", number, date, debitName, debitNumber, amount, currency,
                    "نود إشعاركم أننا قيدنا على حسابكم لدينا حسب التفاصيل أدناه",
                    Lines("عليكم إلى حساب " + creditName, notes, copy), enteredBy, JournalSignatures),
                Create("سند إشعار دائن", number, date, creditName, creditNumber, amount, currency,
                    "نود إشعاركم أننا قيدنا لصالح حسابكم لدينا حسب التفاصيل أدناه",
                    Lines("لكم من حساب " + debitName, notes, copy), enteredBy, JournalSignatures)
            };
        }

        internal static VoucherNotice BranchSpending(DataRow row) => BranchVoucher(row, false);

        internal static VoucherNotice BranchVoucher(DataRow row, bool receiving) => Create(receiving ? "سند قبض بين الفروع" : "سند صرف بين الفروع", Field(row, "الرقم"), row["التاريخ"],
            Field(row, "اسم الحساب"), Field(row, "PrintAccountNumber"), DisplayNumbers.ReadAmount(row["مبلغ الحساب"], CultureInfo.InvariantCulture),
            Field(row, "عملة الحساب"), (receiving ? "قبض" : "صرف") + " بين الفروع حسب التفاصيل أدناه",
            Lines("فرع الحساب: " + Field(row, "الفرع"), "الصندوق: " + Field(row, "الصندوق"),
                Label("مناولة", Field(row, "مناولة")), Field(row, "ملاحظات")), Field(row, "المستخدم"), CashSignatures);

        internal static VoucherNotice[] Journal(DataRow row) => Journal(Field(row, "الرقم"), row["التاريخ"],
            DisplayNumbers.ReadAmount(row["المبلغ"], CultureInfo.InvariantCulture), Field(row, "العملة"),
            Field(row, "من حساب"), Field(row, "DebitAccountNumber"), Field(row, "الى حساب"), Field(row, "CreditAccountNumber"),
            Field(row, "ملاحظات"), Field(row, "المستخدم"));

        internal static VoucherNotice Cash(DataRow row, bool spending, string copy = "")
        {
            string paid = row.Table.Columns.Contains("مبلغ الصرف") ? "الصرف" : "الدفع";
            decimal amount = DisplayNumbers.ReadAmount(row["مبلغ الحساب"], CultureInfo.InvariantCulture);
            decimal payment = DisplayNumbers.ReadAmount(row["مبلغ " + paid], CultureInfo.InvariantCulture);
            string currency = Field(row, "عملة الحساب"), tender = Field(row, "عملة " + paid);
            string separatePayment = payment != amount || tender != currency ? (spending ? "مبلغ الصرف: " : "مبلغ الدفع: ") + DisplayNumbers.Format(payment) + " " + tender : "";
            return Create(spending ? "سند صرف عملاء" : "سند قبض عملاء", Field(row, "الرقم"), row["التاريخ"],
                Field(row, "اسم الحساب"), Field(row, "PrintAccountNumber"), amount, currency,
                spending ? "صرفنا من حسابكم لدينا حسب التفاصيل أدناه" : "استلمنا منكم لحسابكم لدينا حسب التفاصيل أدناه",
                Lines("الصندوق: " + Field(row, "الصندوق"), separatePayment, Label("مناولة", Field(row, "مناولة")), Field(row, "ملاحظات"), copy,
                    "هذا السند رسمي ولا يُعتمد أي مبلغ إلا بموجبه."),
                Field(row, "المستخدم"), CashSignatures);
        }

        internal static VoucherNotice Exchange(DataRow row, bool sale, string copy = "")
        {
            string caption = sale ? "سند بيع عملة" : "سند شراء عملة";
            string valueCurrency = Field(row, "عملة القيمة");
            decimal value = DisplayNumbers.RoundForDisplay(DisplayNumbers.ReadAmount(row["القيمة"], CultureInfo.InvariantCulture));
            AmountInWords.TryDescribe(value, valueCurrency, out string valueWords, out _);
            return Create(caption, Field(row, "الرقم"), row["التاريخ"], Field(row, "حساب المبلغ"), Field(row, "PrintAccountNumber"),
                DisplayNumbers.ReadAmount(row["المبلغ"], CultureInfo.InvariantCulture), Field(row, "العملة"), caption + " حسب التفاصيل أدناه",
                Lines("القيمة: " + DisplayNumbers.Format(value) + " " + valueCurrency, valueWords,
                    "سعر الصرف: " + DisplayNumbers.Format(DisplayNumbers.ReadAmount(row["السعر"], CultureInfo.InvariantCulture)),
                    Label("زبون النقد", Field(row, "اسم زبون النقد")), Field(row, "ملاحظات"), copy), Field(row, "المستخدم"), CashSignatures);
        }

        // Older register windows display the entry number and rounded amounts. Fetch the
        // saved document once so its two currencies, chart number and amounts stay together.
        public static VoucherNotice SavedCash(long entry, bool spending, string copy)
        {
            string table = spending ? "tblSpending" : "tblReceiving";
            string account = spending ? "FromAccountID" : "ToAccountID";
            string fund = spending ? "ToAccountID" : "FromAccountID";
            string select = @"SELECT v.EntryID AS [الرقم], e.TheDate AS [التاريخ], ABS(v.PayAmount) AS [مبلغ الدفع],
                tender.CurrencyName AS [عملة الدفع], ABS(v.AccountAmount) AS [مبلغ الحساب], c.CurrencyName AS [عملة الحساب],
                a.AccountName AS [اسم الحساب], a.AccountNumber AS PrintAccountNumber, f.AccountName AS [الصندوق],
                v.Monawalat AS [مناولة], v.Notes AS [ملاحظات], u.UserName AS [المستخدم] FROM dbo." + table + @" v
                JOIN dbo.tblCurrencies tender ON tender.ID=v.PayCurrencyID JOIN dbo.tblCurrencies c ON c.ID=v.AccountCurrencyID
                JOIN dbo.tblAccounts a ON a.ID=v." + account + " JOIN dbo.tblAccounts f ON f.ID=v." + fund;
            using var source = ReadDocument(select, entry);
            return Cash(source.Rows[0], spending, copy);
        }

        public static VoucherNotice SavedExchange(long entry, bool sale, string copy)
        {
            string table = sale ? "tblSellCurrencies" : "tblBuyCurrencies";
            string select = @"SELECT v.EntryID AS [الرقم], e.TheDate AS [التاريخ], ABS(v.SourceAmount) AS [المبلغ],
                c.CurrencyName AS [العملة], ABS(v.TargetAmount) AS [القيمة], tender.CurrencyName AS [عملة القيمة],
                ABS(v.Price) AS [السعر], a.AccountName AS [حساب المبلغ], a.AccountNumber AS PrintAccountNumber,
                v.CashCustomerName AS [اسم زبون النقد], v.Notes AS [ملاحظات], u.UserName AS [المستخدم] FROM dbo." + table + @" v
                JOIN dbo.tblCurrencies c ON c.ID=v.SourceCurrencyID JOIN dbo.tblCurrencies tender ON tender.ID=v.TargetCurrencyID
                JOIN dbo.tblAccounts a ON a.ID=v.AccountNumber";
            using var source = ReadDocument(select, entry);
            return Exchange(source.Rows[0], sale, copy);
        }

        private static DataTable ReadDocument(string select, long entry)
        {
            var source = Requests.getData(select + " JOIN dbo.tblEntries e ON e.ID=v.EntryID JOIN dbo.tblUsers u ON u.ID=v.UserID" +
                " WHERE v.EntryID=" + entry.ToString(CultureInfo.InvariantCulture));
            if (source.Rows.Count == 1 && source.Columns.Contains("PrintAccountNumber")) return source;
            source.Dispose();
            throw new InvalidOperationException("تعذرت قراءة بيانات السند المحدد للطباعة.");
        }

        private static string Label(string label, string value) => string.IsNullOrWhiteSpace(value) ? "" : label + ": " + value;
        private static string Lines(params string[] lines) => string.Join(Environment.NewLine, lines.Where(s => !string.IsNullOrWhiteSpace(s)));

        private static VoucherNotice Create(string title, string number, object date, string account, string accountNumber,
            decimal amount, string currency, string message, string notes, string enteredBy, string signatures)
        {
            amount = DisplayNumbers.RoundForDisplay(amount);
            string day = BusinessDate.CellText(date, "التاريخ") ?? Convert.ToString(date);
            var payload = Lines("PetroX", title, "رقم المستند: " + number, "التاريخ: " + day, "رقم الحساب: " + accountNumber,
                "المبلغ: " + DisplayNumbers.Format(amount) + " " + currency);
            AmountInWords.TryDescribe(amount, currency, out string words, out _);
            using (var data = QRCodeGenerator.GenerateQrCode(payload, QRCodeGenerator.ECCLevel.M))
            using (var qr = new PngByteQRCode(data))
                return new VoucherNotice { Caption = title, Number = number, Date = day, AccountName = account,
                    AccountNumber = accountNumber, Amount = amount, Currency = currency,
                    Words = words + " لا غير",
                    Message = message, Notes = notes, Signatures = signatures, EnteredBy = enteredBy,
                    PrintUser = clsSettings.userName, QrImage = qr.GetGraphic(6) };
        }

        public static void Bind(LocalReport report, VoucherNotice[] notices)
        {
            report.ReportEmbeddedResource = "dataAcess.Reports.VoucherNotice.rdlc";
            report.DataSources.Add(new ReportDataSource("DataSet1", notices));
        }

        public static frmShowReport Preview(VoucherNotice[] notices)
        {
            string title = notices.Length == 2 ? "سند قيد بسيط" : notices[0].Caption;
            var form = new frmShowReport(title) { Text = title };
            Bind(form.reportViewer1.LocalReport, notices);
            return form;
        }
    }
}
