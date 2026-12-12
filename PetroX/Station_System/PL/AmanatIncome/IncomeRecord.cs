using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using dataAcess;

namespace Station_System.PL.AmanatIncome
{
    internal sealed class IncomeRecord : INotifyPropertyChanged
    {
        private readonly DataRow row;
        internal IncomeRecord(DataRow row)
        {
            this.row = row;
            Account = Convert.ToString(row["حساب الامانات"]);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        internal void SetAccountName(string name)
        {
            if (Account == name) return;
            Account = name;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Account)));
        }
        public long Id => Convert.ToInt64(row["الرقم"]);
        public long StoreId => Convert.ToInt64(row["storeEntryID"]);
        public long AccountId => Convert.ToInt64(row["accountID"]);
        public long MaterialId => Convert.ToInt64(row["materialID"]);
        public string Material => Convert.ToString(row["المادة"]);
        public string Account { get; private set; }
        public decimal Quantity => Convert.ToDecimal(row["الكمية"]);
        public decimal Percent => row.IsNull("نسبة الفائدة") ? 0 : Convert.ToDecimal(row["نسبة الفائدة"]);
        public string Note => Convert.ToString(row["ملاحظات"]);
        public string User => Convert.ToString(row["المستخدم"]);
        public string BranchName => row.Table.Columns.Contains("BranchName") ? Convert.ToString(row["BranchName"]) : string.Empty;
        internal DateTime Date => BusinessDate.Read(row["التاريخ"]).Date;
        public string QuantityText => DisplayNumbers.Format(Quantity);
        public string PercentText => DisplayNumbers.Format(Percent);
        public string DateText => BusinessDate.Display(Date);
        public string RawTime => Convert.ToString(row["وقت الادخال"]);
        public string TimeText
        {
            get
            {
                DateTime time;
                if (BusinessDate.TryReadTimestamp(row["وقت الادخال"], out time))
                    return time.ToString("HH:mm",CultureInfo.InvariantCulture);
                return RawTime;
            }
        }
    }
}
