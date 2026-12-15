using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace dataAcess.Presentation
{
    internal sealed class SavedVoucherEntries
    {
        private readonly HashSet<long> entries = new HashSet<long>();

        internal void Remember(long entry) { if (entry > 0) entries.Add(entry); }
        internal void Clear() => entries.Clear();

        internal string DateFilter(DateTime day, bool enabled) => enabled
            ? " AND (" + ReportDateRange.Day(day).Predicate("tblEntries.TheDate") +
                (entries.Count == 0 ? "" : " OR tblEntries.ID IN (" + string.Join(",", entries.OrderBy(entry => entry)
                    .Select(entry => entry.ToString(CultureInfo.InvariantCulture))) + ")") + ")"
            : "";
    }
}
