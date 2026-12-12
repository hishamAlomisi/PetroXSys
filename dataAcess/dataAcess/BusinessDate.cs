using System;
using System.Globalization;
using System.Linq;

namespace dataAcess
{
    public static class BusinessDate
    {
        public const string DisplayFormat = "dd/MM/yyyy";
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        private static readonly string[] ReadFormats =
            (from date in new[] { "d/M/yyyy", "yyyy/M/d", "yyyyMMdd", "yyyy-MM-dd", "d-M-yyyy", "d.M.yyyy" }
             from time in new[] { "", " H:mm", " H:mm:ss", " H:mm:ss.FFFFFFF", "'T'HH:mm:ss.FFFFFFF", " h:mm:ss tt", " h:mm tt" }
             select date + time).ToArray();

        public static string Display(DateTime value) => value.ToString(DisplayFormat, Invariant);
        public static string DisplayTimestamp(DateTime value) => value.ToString(DisplayFormat + " HH:mm:ss", Invariant);

        // SQL Server style 112 also works for legacy procedures with varchar date parameters.
        public static string SqlText(DateTime value) => value.ToString("yyyyMMdd", Invariant);
        public static string SqlTimestamp(DateTime value) => value.ToString("yyyy-MM-ddTHH:mm:ss", Invariant);

        public static bool TryRead(object value, out DateTime result)
        {
            if (value is DateTime typed) { result = typed; return true; }
            result = default;
            if (!(value is string text)) return false;
            text = Presentation.NumberBox.Normalize(text).Trim().Replace("\u200e", "").Replace("\u200f", "")
                .Replace("\u061c", "").Replace(" ص", " AM").Replace(" م", " PM");
            return DateTime.TryParseExact(text, ReadFormats, Invariant, DateTimeStyles.AllowWhiteSpaces, out result);
        }

        // Some older audit columns contain the English Windows M/d/yyyy h:mm:ss tt pattern.
        // Accept that pattern only for timestamps, independently of the business-date input order.
        public static bool TryReadTimestamp(object value, out DateTime result)
        {
            if (value is string text && (text.EndsWith(" AM", StringComparison.OrdinalIgnoreCase) ||
                text.EndsWith(" PM", StringComparison.OrdinalIgnoreCase)) && DateTime.TryParseExact(text,
                new[] { "M/d/yyyy h:mm:ss tt", "M/d/yyyy h:mm tt" }, Invariant, DateTimeStyles.AllowWhiteSpaces, out result)) return true;
            return TryRead(value, out result);
        }

        public static void FormatLegacyMonthFirstColumn(System.Data.DataTable table, System.Data.DataColumn column)
        {
            if (column?.DataType != typeof(string)) return;
            foreach (System.Data.DataRow row in table.Rows)
            {
                if (!(row[column] is string text) || string.IsNullOrWhiteSpace(text)) continue;
                if (DateTime.TryParseExact(Presentation.NumberBox.Normalize(text.Trim()),
                    new[] { "M/d/yyyy", "MMM d yyyy h:mmtt", "MMM d yyyy" }, Invariant, DateTimeStyles.AllowWhiteSpaces, out var date) ||
                    TryRead(text, out date)) row[column] = Display(date);
            }
        }

        public static DateTime Read(object value) => TryRead(value, out var date) ? date :
            throw new FormatException("تاريخ العملية غير صالح: " + Convert.ToString(value, Invariant));

        public static bool IsDateColumn(string caption)
        {
            caption = caption ?? "";
            return caption.Contains("تاريخ") || caption.Contains("وقت") ||
                caption.IndexOf("date", StringComparison.OrdinalIgnoreCase) >= 0 ||
                caption.IndexOf("time", StringComparison.OrdinalIgnoreCase) >= 0 ||
                caption.IndexOf("EffectiveAt", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static string CellText(object value, string caption, string format = null)
        {
            if (!(value is DateTime) && (!(value is string) || !IsDateColumn(caption))) return null;
            caption = caption ?? "";
            bool timestamp = caption.Contains("وقت") || caption.IndexOf("time", StringComparison.OrdinalIgnoreCase) >= 0 ||
                caption.IndexOf("EffectiveAt", StringComparison.OrdinalIgnoreCase) >= 0;
            DateTime date;
            if (!(timestamp ? TryReadTimestamp(value, out date) : TryRead(value, out date))) return null;
            if (format == "t" || format == "T") return date.ToString(format, Invariant);
            if (!string.IsNullOrEmpty(format) && format.IndexOfAny(new[] { 'H', 'h' }) >= 0)
            {
                int start = format.IndexOfAny(new[] { 'H', 'h' });
                string clock = format.Substring(start).TrimEnd('}');
                return date.ToString(format.IndexOfAny(new[] { 'd', 'y' }) < 0 ? clock : DisplayFormat + " " + clock, Invariant);
            }
            return timestamp ? DisplayTimestamp(date) : Display(date);
        }
    }
}
