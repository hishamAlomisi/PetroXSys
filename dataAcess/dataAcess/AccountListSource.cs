using System;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace dataAcess
{
    // Keep the original query (including its permission, branch and account filters)
    // with independent UI copies so an open editor can repeat precisely that lookup.
    public static class AccountListSource
    {
        private sealed class Source
        {
            internal Func<DataTable> Read;
            internal long Revision;
        }

        private static readonly ConditionalWeakTable<DataTable, Source> sources = new ConditionalWeakTable<DataTable, Source>();
        private static long revision;
        public static long Revision => Interlocked.Read(ref revision);
        internal static void Invalidate() => Interlocked.Increment(ref revision);

        public static DataTable Read(Func<DataTable> read)
        {
            long version = Revision;
            return Mark(read(), read, version);
        }

        public static DataTable Query(string sql) => Read(() => Requests.getData(sql));

        internal static DataTable Derived(DataTable original, DataTable copy, string filter)
        {
            if (original != null && sources.TryGetValue(original, out var source))
                Mark(copy, () => myData.CopyRows(source.Read(), filter), source.Revision);
            return copy;
        }

        private static DataTable Mark(DataTable table, Func<DataTable> read, long version)
        {
            if (table != null && !table.Columns.Contains("error"))
            {
                var source = sources.GetOrCreateValue(table);
                source.Read = read;
                source.Revision = version;
            }
            return table;
        }

        public static DataTable Current(DataTable table)
        {
            if (table == null || !sources.TryGetValue(table, out var source) || source.Revision == Revision) return table;
            var fresh = Read(source.Read);
            if (fresh.Columns.Contains("error"))
                throw new DataException(Convert.ToString(fresh.Rows[0]["error"]));
            // Some report filters insert an "all accounts" row into their own copy.
            if (fresh.Columns.Contains("id") && table.Columns.Contains("id") &&
                !fresh.AsEnumerable().Any(row => Convert.ToString(row["id"]) == "0"))
            {
                var all = table.AsEnumerable().FirstOrDefault(row => row.RowState != DataRowState.Deleted && Convert.ToString(row["id"]) == "0");
                if (all != null)
                {
                    var first = fresh.NewRow();
                    foreach (DataColumn column in fresh.Columns)
                        if (!column.ReadOnly && table.Columns.Contains(column.ColumnName)) first[column] = all[column.ColumnName];
                    fresh.Rows.InsertAt(first, 0);
                }
            }
            return fresh;
        }
    }
}
