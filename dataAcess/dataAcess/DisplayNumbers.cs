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
            if (text == null) return false;
            int point=text.IndexOf('.');
            if(point<0 || text.Length-point-1<6)return false;
            return decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out _);
        }

        public static void PreparePrintViewer(Microsoft.Reporting.WinForms.ReportViewer viewer) => PrintHeaderPresentation.PrepareViewer(viewer);

        public static void FormatPrintRows(Microsoft.Reporting.WinForms.LocalReport report)
        {
            PrintNumberPresentation.Apply(report);
        }
        public static void LoadPrintDefinition(Microsoft.Reporting.WinForms.LocalReport report, System.IO.Stream definition)
        {
            PrintNumberPresentation.LoadDefinition(report, definition);
        }
        public static string PrintResourceName(Microsoft.Reporting.WinForms.LocalReport report)=>PrintNumberPresentation.ResourceName(report);

        public static string EditorText(object value, string caption)
        {
            if (value == null || value == DBNull.Value) return null;
            if (value is decimal amount) return amount.ToString("0.############################", CultureInfo.InvariantCulture);
            if (value is double || value is float) return Convert.ToString(value, CultureInfo.InvariantCulture);
            string text = value as string;
            if (text == null || IsIdentifier(caption) || (!IsQuantity(caption) && !IsProjectedDecimal(text))) return null;
            string normalized = Presentation.NumberBox.Normalize(text).Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(normalized, @"\A[+-]?(?:[0-9]+|[0-9]{1,3}(?:,[0-9]{3})+)(?:\.[0-9]+)?\z"))
            {
                if (IsQuantity(caption) && decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal localized))
                    return localized.ToString("0.############################", CultureInfo.CurrentCulture);
                return null;
            }
            return normalized.IndexOf('.') < 0 ? normalized : normalized.TrimEnd('0').TrimEnd('.');
        }

        internal static bool IsIdentifier(string caption) => !IsQuantity(caption) &&
            System.Text.RegularExpressions.Regex.IsMatch(caption ?? "", "number|code|(^|_)id|name|phone|mobile|description|notes|رقم|كود|معرف|اسم|هاتف|جوال|تلفون|هوية|ملاحظ|البيان", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        public static string CellText(object value, string caption)
        {
            if (value is decimal dec) return Format(dec);
            if (value is double || value is float)
            {
                try { return Format(Convert.ToDecimal(value)); } catch (OverflowException) { return null; }
            }
            string text = value as string;
            if(text!=null && IsIdentifier(caption))return null;
            if (IsProjectedDecimal(text)) return Format(decimal.Parse(text, CultureInfo.InvariantCulture));
            if (!IsQuantity(caption)) return null;
            if (value is int || value is long || value is short || value is byte ||
                value is uint || value is ulong || value is ushort || value is sbyte)
                return Format(Convert.ToDecimal(value));
            text=Presentation.NumberBox.Normalize(text ?? "");
            const NumberStyles plain=NumberStyles.AllowLeadingSign|NumberStyles.AllowDecimalPoint|NumberStyles.AllowExponent;
            return decimal.TryParse(text,plain,CultureInfo.InvariantCulture,out decimal amount) || decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out amount) ||
                decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) ? Format(amount) : null;
        }

        public static bool IsQuantity(string name)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(name ?? "",
                "amount|money|price|total|qty|quantity|liters|reading|(?:previous|current|last|start|end|new)read|balance|debit|credit|maden|madeen|dain|daen|cost|rate|paid|(^|txt)pay|كمية|كميه|الكمية|مبلغ|المبلغ|قيمة|القيمة|سعر|اسعار|أسعار|رصيد|الرصيد|أرصدة|ارصدة|مدين|دائن|إجمالي|اجمالي|قراء|قرائ|تكلفة|لتر",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }

        public static string Format(decimal value, bool grouped = true) => Format(value, grouped, CultureInfo.InvariantCulture);

        public static string Format(decimal value, bool grouped, IFormatProvider culture)
        {
            int places = Math.Min(9, Math.Max(0, Places));
            decimal rounded = Math.Round(value, places, MidpointRounding.AwayFromZero);
            string mask = (grouped ? "#,##0" : "0") + (places == 0 ? "" : "." + new string('#', places));
            return rounded.ToString(mask, culture);
        }
    }
}
