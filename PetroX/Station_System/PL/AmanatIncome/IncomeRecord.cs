using System;
using System.Data;
using System.Globalization;
using dataAcess;

namespace Station_System.PL.AmanatIncome
{
    internal sealed class IncomeRecord
    {
        private readonly DataRow row;
        internal IncomeRecord(DataRow row) { this.row=row; }
        public long Id => Convert.ToInt64(row["الرقم"]);
        public long StoreId => Convert.ToInt64(row["storeEntryID"]);
        public long AccountId => Convert.ToInt64(row["accountID"]);
        public long MaterialId => Convert.ToInt64(row["materialID"]);
        public string Material => Convert.ToString(row["المادة"]);
        public string Account => Convert.ToString(row["حساب الامانات"]);
        public decimal Quantity => Convert.ToDecimal(row["الكمية"]);
        public decimal Percent => row.IsNull("نسبة الفائدة") ? 0 : Convert.ToDecimal(row["نسبة الفائدة"]);
        public string Note => Convert.ToString(row["ملاحظات"]);
        public string User => Convert.ToString(row["المستخدم"]);
        public string BranchName => row.Table.Columns.Contains("BranchName") ? Convert.ToString(row["BranchName"]) : string.Empty;
        internal DateTime Date => Convert.ToDateTime(row["التاريخ"]).Date;
        public string QuantityText => DisplayNumbers.Format(Quantity);
        public string PercentText => DisplayNumbers.Format(Percent);
        public string DateText => Date.ToString("yyyy/MM/dd",CultureInfo.InvariantCulture);
        public string RawTime => Convert.ToString(row["وقت الادخال"]);
        public string TimeText
        {
            get
            {
                DateTime time;
                if (DateTime.TryParse(RawTime,CultureInfo.CurrentCulture,DateTimeStyles.AllowWhiteSpaces,out time) ||
                    DateTime.TryParse(RawTime,CultureInfo.GetCultureInfo("en-GB"),DateTimeStyles.AllowWhiteSpaces,out time) ||
                    DateTime.TryParse(RawTime,CultureInfo.InvariantCulture,DateTimeStyles.AllowWhiteSpaces,out time))
                    return time.ToString("HH:mm",CultureInfo.InvariantCulture);
                return RawTime;
            }
        }
    }
}
