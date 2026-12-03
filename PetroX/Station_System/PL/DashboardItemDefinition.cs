using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;

namespace Station_System.PL
{
    public sealed class DashboardItemDefinition
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string DisplayKind { get; set; } = "Card";
        public string SourceKind { get; set; } = "Accounts";
        public string BuiltinKey { get; set; } = "";
        public bool IsDebit { get; set; }
        public string IconKey { get; set; } = "sales";
        public string Description { get; set; } = "";
        public int SortOrder { get; set; }
        public List<long> AccountIds { get; set; } = new List<long>();
        public DashboardItemDefinition Clone()
        {
            var result = (DashboardItemDefinition)MemberwiseClone();
            result.AccountIds = new List<long>(AccountIds ?? new List<long>());
            return result;
        }
        public decimal ApplySign(decimal rawValue) { return IsDebit ? -rawValue : rawValue; }
    }

    public sealed class DashboardUserAccess
    {
        public bool ShowDashboard { get; set; }
        public bool HasExplicitPolicy { get; set; }
        public HashSet<int> EnabledItemIds { get; set; } = new HashSet<int>();
    }

    public sealed class DashboardOption
    {
        public string Key { get; private set; }
        public string Caption { get; private set; }
        public DashboardOption(string key, string caption) { Key = key; Caption = caption; }
        public override string ToString() { return Caption; }
    }

    public static class DashboardItemOptions
    {
        public static readonly DashboardOption[] DisplayKinds = {
            new DashboardOption("Card", "بطاقة مبلغ"), new DashboardOption("Donut", "دائرة نسب"),
            new DashboardOption("Tanks", "مؤشرات خزانات"), new DashboardOption("Bars", "أعمدة مقارنة"),
            new DashboardOption("Line", "منحنى بياني"), new DashboardOption("Table", "جدول تفاصيل") };
        public static readonly DashboardOption[] SourceKinds = {
            new DashboardOption("Accounts", "رصيد حسابات"), new DashboardOption("Tanks", "خزانات الوقود"),
            new DashboardOption("Stock", "رصيد المخزون"), new DashboardOption("Builtin", "المصدر الحالي للعنصر") };
        public static readonly DashboardOption[] Icons = {
            new DashboardOption("sales", "المبيعات"), new DashboardOption("customers", "العملاء"),
            new DashboardOption("suppliers", "الموردون"), new DashboardOption("wallet", "النقدية"),
            new DashboardOption("bank", "البنوك"), new DashboardOption("stock", "المخزون"),
            new DashboardOption("fuel", "الوقود"), new DashboardOption("cost", "التكلفة"),
            new DashboardOption("income", "الإيرادات"), new DashboardOption("expense", "المصروفات"),
            new DashboardOption("returns", "المرتجعات"), new DashboardOption("chart", "الإحصائية") };
        public static string Caption(IEnumerable<DashboardOption> options, string key)
        { var option = options.FirstOrDefault(x => x.Key == key); return option == null ? key : option.Caption; }

        // The selected parents and children form a set. A leaf below two selected parents
        // is included once, and hierarchy traversal uses fatherNumber rather than prefixes.
        public static HashSet<long> ResolveAccountIds(DataTable table, IEnumerable<long> selected)
        {
            if (table == null) throw new ArgumentNullException("table");
            var rows = table.Rows.Cast<DataRow>().Where(r => r.RowState != DataRowState.Deleted).ToList();
            var byId = rows.ToDictionary(r => Convert.ToInt64(r["id"], CultureInfo.InvariantCulture));
            var children = rows.GroupBy(r => Convert.ToString(r["fatherNumber"], CultureInfo.InvariantCulture).Trim())
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.Ordinal);
            var result = new HashSet<long>();
            var pending = new Stack<long>((selected ?? Enumerable.Empty<long>()).Distinct());
            while (pending.Count > 0)
            {
                long id = pending.Pop(); DataRow row;
                if (!byId.TryGetValue(id, out row) || !result.Add(id)) continue;
                List<DataRow> descendents;
                string number = Convert.ToString(row["accountNumber"], CultureInfo.InvariantCulture).Trim();
                if (children.TryGetValue(number, out descendents))
                    foreach (var child in descendents) pending.Push(Convert.ToInt64(child["id"], CultureInfo.InvariantCulture));
            }
            return result;
        }
    }
}
