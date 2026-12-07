using System;

namespace dataAcess.Presentation
{
    public static class DateFilterMode
    {
        public static bool IsRange(object value, string caption)
        {
            string text = (caption ?? string.Empty).Trim().Replace("خلال الفترة", "خلال فترة").Replace("إلى", "الى");
            return string.Equals(Convert.ToString(value), "between", StringComparison.OrdinalIgnoreCase) ||
                text == "خلال فترة" || text == "خلال فترة من" || text == "خلال فترة من الى";
        }
    }
}
