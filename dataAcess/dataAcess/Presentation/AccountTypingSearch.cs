using System;

namespace dataAcess.Presentation
{
    public static class AccountTypingSearch
    {
        public static bool Matches(string name, string number, string query) =>
            Matches(name, number, query, AccountSearchPreferences.MatchAnywhere);

        internal static bool Matches(string name, string number, string query, bool matchAnywhere)
        {
            if (string.IsNullOrEmpty(query)) return true;
            name = name ?? string.Empty;
            if (!matchAnywhere)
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
