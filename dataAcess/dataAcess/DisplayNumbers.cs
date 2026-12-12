using System;
using System.Globalization;

namespace dataAcess
{
    public static class DisplayNumbers
    {
        private static int places = 3;
        private static Func<bool> printWithoutLetterhead;

        public static void ConfigureLetterhead(Func<bool> withoutLetterhead) => printWithoutLetterhead = withoutLetterhead;

        internal static bool PrintWithoutLetterhead => printWithoutLetterhead?.Invoke() == true;

        public static event EventHandler PlacesChanged;
        public static int Places
        {
            get => places;
            set
            {
                value = Math.Min(9, Math.Max(0, value));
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

        public static void PreparePrintViewer(Microsoft.Reporting.WinForms.ReportViewer viewer,
            System.Collections.Generic.IEnumerable<Microsoft.Reporting.WinForms.ReportParameter> initialParameters) =>
            PrintHeaderPresentation.PrepareViewer(viewer, initialParameters);

        public static void FormatPrintRows(Microsoft.Reporting.WinForms.LocalReport report)
        {
            PrintNumberPresentation.Apply(report);
        }
        public static void LoadPrintDefinition(Microsoft.Reporting.WinForms.LocalReport report, System.IO.Stream definition)
        {
            PrintNumberPresentation.LoadDefinition(report, definition);
        }
        public static string PrintResourceName(Microsoft.Reporting.WinForms.LocalReport report)=>PrintNumberPresentation.ResourceName(report);
        // Some station reports share an RDLC but put different account fields in its positional columns.
        public static void SetPrintAccountColumn(Microsoft.Reporting.WinForms.LocalReport report, string column) =>
            PrintNumberPresentation.SetAccountColumn(report, column);

        public static void SetPrintAccountText(Microsoft.Reporting.WinForms.LocalReport report, string column, Func<string> currentText) =>
            PrintNumberPresentation.SetAccountText(report, column, currentText);

        public static string EditorText(object value, string caption)
        {
            if (value == null || value == DBNull.Value) return null;
            if (value is decimal amount) return amount.ToString("0.############################", CultureInfo.InvariantCulture);
            if (value is double || value is float) return Convert.ToString(value, CultureInfo.InvariantCulture);
            string text = value as string;
            if (text == null || IsIdentifier(caption)) return null;
            return EditorNumberText(text, IsQuantity(caption));
        }

        // A print projection classifies its column once before walking the rows.
        internal static string EditorNumberText(string text, bool quantity)
        {
            if (!quantity && !IsProjectedDecimal(text)) return null;
            string normalized = Presentation.NumberBox.Normalize(text).Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(normalized, @"\A[+-]?(?:[0-9]+|[0-9]{1,3}(?:,[0-9]{3})+)(?:\.[0-9]+)?\z"))
            {
                if (quantity && decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal localized))
                    return localized.ToString("0.############################", CultureInfo.CurrentCulture);
                return null;
            }
            return normalized.IndexOf('.') < 0 ? normalized : normalized.TrimEnd('0').TrimEnd('.');
        }

        internal static bool IsIdentifier(string caption) => !IsQuantity(caption) &&
            System.Text.RegularExpressions.Regex.IsMatch(caption ?? "", "number|code|(^|_)id|name|phone|mobile|description|details|notes|رقم|كود|معرف|اسم|هاتف|جوال|تلفون|هوية|ملاحظ|البيان", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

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

        internal static decimal RoundForDisplay(decimal value) =>
            Math.Round(value, Places, MidpointRounding.AwayFromZero);

        public static string Format(decimal value, bool grouped = true) => Format(value, grouped, CultureInfo.InvariantCulture);

        public static string Format(decimal value, bool grouped, IFormatProvider culture)
        {
            int digits = Places;
            decimal rounded = Math.Round(value, digits, MidpointRounding.AwayFromZero);
            string mask = grouped ? "#,##0" : "0";
            if (rounded != decimal.Truncate(rounded)) mask += "." + new string('0', digits);
            return rounded.ToString(mask, culture);
        }
    }
}
