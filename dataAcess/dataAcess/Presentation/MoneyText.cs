using System.Globalization;
using System.Windows.Forms;

namespace dataAcess.Presentation
{
    public static class MoneyText
    {
        public static bool TryParse(string text, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(text)) return false;
            string normalized = NumberBox.Normalize(text.Trim()).Replace('\u2212', '-');
            const NumberStyles styles = NumberStyles.Number | NumberStyles.AllowExponent;
            return decimal.TryParse(normalized, styles, CultureInfo.CurrentCulture, out value) ||
                decimal.TryParse(normalized, styles, CultureInfo.InvariantCulture, out value);
        }

        public static string Format(decimal value) => value.ToString("0.############################", CultureInfo.CurrentCulture);

        public static string Sql(decimal value) => value.ToString(CultureInfo.InvariantCulture);

        public static void Set(TextBox editor, decimal value)
        {
            editor.Text = Format(value);
            editor.Modified = false;
        }

        public static void Set(TextBox editor, string value)
        {
            editor.Text = value ?? string.Empty;
            editor.Modified = false;
        }
    }
}
