using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace dataAcess.Presentation
{
    internal sealed class SavedVoucherEntries
    {
        private readonly HashSet<long> entries = new HashSet<long>();

        private string displayFilter;

        internal void Remember(long entry) { if (entry > 0) entries.Add(entry); }

        internal void Clear()
        {
            entries.Clear();
            displayFilter = null;
        }

        internal void SetDisplayFilter(DateTime day, bool byDay, bool posted)
        {
            displayFilter = "tblEntries.Debited=" + (posted ? "1" : "0") +
                (byDay ? " AND " + ReportDateRange.Day(day).Predicate("tblEntries.TheDate") : "");
        }

        // Keep the list being browsed until Refresh applies changes to the date and status controls.
        internal string JournalFilter(DateTime day, bool byDay, bool posted)
        {
            if (displayFilter == null) SetDisplayFilter(day, byDay, posted);
            return " AND (" + displayFilter +
                (entries.Count == 0 ? "" : " OR tblEntries.ID IN (" + string.Join(",", entries.OrderBy(entry => entry)
                    .Select(entry => entry.ToString(CultureInfo.InvariantCulture))) + ")") + ")";
        }
    }
}
