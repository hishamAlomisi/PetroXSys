using System;

namespace dataAcess.Presentation
{
    public static class AccountTypingSearch
    {
        public static bool Matches(string name, string number, string query)
        {
            if (string.IsNullOrEmpty(query)) return true;
            name = name ?? string.Empty;
            if (!AccountSearchPreferences.MatchAnywhere)
                return name.StartsWith(query, StringComparison.CurrentCultureIgnoreCase);

            return name.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                (number ?? string.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static string NameLikePattern(string query)
        {
            string text = (query ?? string.Empty).Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return (AccountSearchPreferences.MatchAnywhere ? "%" : string.Empty) + text + "%";
        }
    }
}
