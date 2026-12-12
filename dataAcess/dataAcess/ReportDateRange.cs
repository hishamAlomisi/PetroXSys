using System;

namespace dataAcess
{
    public readonly struct ReportDateRange
    {
        public DateTime? From { get; }
        public DateTime? Through { get; }

        private ReportDateRange(DateTime? from, DateTime? through)
        {
            From = from?.Date;
            Through = through?.Date;
        }

        public static ReportDateRange Day(DateTime day) => new ReportDateRange(day, day);
        public static ReportDateRange ThroughDay(DateTime day) => new ReportDateRange(null, day);

        // The five station/statement choices are ordered through-day, day, range, month, year.
        public static ReportDateRange ForIndex(int index, DateTime date, DateTime end)
        {
            switch (index)
            {
                case 0: return ThroughDay(date);
                case 1: return Day(date);
                case 2: return new ReportDateRange(date, end);
                case 3: return new ReportDateRange(new DateTime(date.Year, date.Month, 1),
                    new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month)));
                case 4: return new ReportDateRange(new DateTime(date.Year, 1, 1), new DateTime(date.Year, 12, 31));
                default: throw new ArgumentOutOfRangeException(nameof(index));
            }
        }

        public static ReportDateRange ForMode(string mode, DateTime date, DateTime end)
        {
            switch (mode)
            {
                case "toDay": return ThroughDay(date);
                case "OneDay": return Day(date);
                case "between": return ForIndex(2, date, end);
                case "OneMounth": return ForIndex(3, date, end);
                case "Oneyear": return ForIndex(4, date, end);
                case "All": return default;
                default: throw new ArgumentOutOfRangeException(nameof(mode));
            }
        }

        // Column is a SQL expression supplied by the report, never text from the editor.
        public string Predicate(string column)
        {
            string lower = From.HasValue ? column + " >= " + dataTypes.dataBaseDateFormat(From.Value) : null;
            string upper = Through.HasValue && Through.Value < DateTime.MaxValue.Date
                ? column + " < " + dataTypes.dataBaseDateFormat(Through.Value.AddDays(1)) : null;
            if (lower != null && upper != null) return "(" + lower + " AND " + upper + ")";
            return lower ?? upper ?? (Through.HasValue ? column + " IS NOT NULL" : "1=1");
        }
    }
}
