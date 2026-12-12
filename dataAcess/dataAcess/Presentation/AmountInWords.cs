using System;
using System.Data;
using System.Globalization;
using dataAcess.classes;

namespace dataAcess.Presentation
{
    public static class AmountInWords
    {
        public static bool TryDescribe(string text, string currency, out string words, out string formatted)
        {
            words = formatted = string.Empty;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string normalized = NumberBox.Normalize(text.Trim()).Replace('\u2212', '-');
            bool arabicSeparators = text.IndexOfAny(new[] { '\u066B', '\u066C' }) >= 0;
            var culture = arabicSeparators ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture;
            if (!decimal.TryParse(normalized, NumberStyles.Number, culture, out var amount) &&
                !decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out amount)) return false;

            return TryDescribe(amount, currency, out words, out formatted);
        }

        public static bool TryDescribe(decimal amount, string currency, out string words, out string formatted)
        {
            string name = string.IsNullOrWhiteSpace(currency) ? DefaultCurrencyName() : currency.Trim();
            amount = DisplayNumbers.RoundForDisplay(amount);
            words = ToWord.DescribeAmount(amount, Currency(name), name);
            formatted = DisplayNumbers.Format(amount, true, CultureInfo.CurrentCulture);
            return true;
        }

        private static string DefaultCurrencyName()
        {
            foreach (var table in new[] { dataClass.dtCurrencies, myData.dtCurrencies })
            {
                if (table == null || !table.Columns.Contains("id") || !table.Columns.Contains("currencyName")) continue;
                foreach (DataRow row in table.Rows)
                    if (row.RowState != DataRowState.Deleted && Convert.ToString(row["id"], CultureInfo.InvariantCulture) == clsSettings.generalCurrencyID)
                        return Convert.ToString(row["currencyName"]).Trim();
            }
            return string.Empty;
        }

        private static CurrencyInfo Currency(string name)
        {
            switch (name.ToUpperInvariant())
            {
                case "YER": case "YR": return new CurrencyInfo(CurrencyInfo.Currencies.yemen);
                case "SAR": return new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);
                case "USD": return new CurrencyInfo(CurrencyInfo.Currencies.USA);
                case "AED": return new CurrencyInfo(CurrencyInfo.Currencies.UAE);
                case "SYP": return new CurrencyInfo(CurrencyInfo.Currencies.Syria);
            }

            if (name.Contains("دولار") || name.Contains("سعودي") || name.Contains("يمني") || name.Contains("فضة"))
                return currencyInf.Currencys(name);
            if (name.Contains("إماراتي") || name.Contains("اماراتي")) return new CurrencyInfo(CurrencyInfo.Currencies.UAE);
            if (name.Contains("سوري")) return new CurrencyInfo(CurrencyInfo.Currencies.Syria);
            return null;
        }
    }
}
