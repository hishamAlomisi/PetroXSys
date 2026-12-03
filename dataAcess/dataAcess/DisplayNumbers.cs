using System;
using System.Globalization;

namespace dataAcess
{
    public static class DisplayNumbers
    {
        private static int places = 3;
        public static event EventHandler PlacesChanged;
        public static int Places
        {
            get => places;
            set
            {
                if (places == value) return;
                places = value;
                PlacesChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        public static string Mask => "#,##0" + (Places == 0 ? "" : "." + new string('#', Places));

        // Some report projections return decimal text, while SQL numeric columns arrive as CLR numbers.
        public static decimal ReadAmount(object value, IFormatProvider culture = null)
        {
            return value is string text
                ? decimal.Parse(text, NumberStyles.Number | NumberStyles.AllowExponent, culture)
                : Convert.ToDecimal(value, culture);
        }

        // SQL report projections keep their original string contract (including blank
        // cells) while carrying up to eighteen decimal places through aggregation.
        public static bool IsProjectedDecimal(string text)
        {
            if (text == null || text.Length < 20 || text[text.Length - 19] != '.') return false;
            return decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out _);
        }

        public static void FormatPrintRows(Microsoft.Reporting.WinForms.LocalReport report)
        {
            foreach (Microsoft.Reporting.WinForms.ReportDataSource source in report.DataSources)
            {
                if (!(source.Value is System.Collections.IList rows) || rows.Count == 0 || rows[0] == null) continue;
                // These objects are generated specifically for this print/preview. Data
                // tables and binding sources can also back an editor and must stay intact.
                var model = rows[0].GetType();
                if (model.Namespace != "Station_System.PL" && model.Namespace != "dataAcess.models") continue;
                foreach (var prop in model.GetProperties())
                {
                    if (prop.PropertyType != typeof(string) || !prop.CanRead || !prop.CanWrite || prop.GetIndexParameters().Length != 0) continue;
                    foreach (var row in rows)
                    {
                        string text = (string)prop.GetValue(row, null);
                        if (IsProjectedDecimal(text))
                            prop.SetValue(row, Format(decimal.Parse(text, CultureInfo.InvariantCulture)), null);
                    }
                }
            }
        }

        public static string CellText(object value, string caption)
        {
            if (value is decimal dec) return Format(dec);
            if (value is double || value is float)
            {
                try { return Format(Convert.ToDecimal(value)); } catch (OverflowException) { return null; }
            }
            string text = value as string;
            if (IsProjectedDecimal(text)) return Format(decimal.Parse(text, CultureInfo.InvariantCulture));
            if (!IsQuantity(caption)) return null;
            if (value is int || value is long || value is short || value is byte ||
                value is uint || value is ulong || value is ushort || value is sbyte)
                return Format(Convert.ToDecimal(value));
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount) ||
                decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) ? Format(amount) : null;
        }

        public static bool IsQuantity(string name)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(name ?? "",
                "amount|money|price|total|qty|quantity|liters|reading|balance|debit|credit|cost|rate|(^|txt)pay|كمية|كميه|الكمية|مبلغ|المبلغ|قيمة|القيمة|سعر|رصيد|الرصيد|مدين|دائن|إجمالي|اجمالي|قراءة|تكلفة|لتر",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }

        public static string Format(decimal value, bool grouped = true) => Format(value, grouped, CultureInfo.CurrentCulture);

        public static string Format(decimal value, bool grouped, IFormatProvider culture)
        {
            int places = Math.Min(9, Math.Max(0, Places));
            decimal rounded = Math.Round(value, places, MidpointRounding.AwayFromZero);
            string mask = (grouped ? "#,##0" : "0") + (places == 0 ? "" : "." + new string('#', places));
            return rounded.ToString(mask, culture);
        }
    }
}
