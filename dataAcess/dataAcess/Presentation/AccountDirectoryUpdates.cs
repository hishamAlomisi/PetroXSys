using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace dataAcess.Presentation
{
    public static class AccountDirectoryUpdates
    {
        private sealed class Screen
        {
            internal bool Attached;
            internal Action Refresh;
            internal Action<Dictionary<string, string>> RefreshResults;
        }

        private static readonly ConditionalWeakTable<Form, Screen> screens = new ConditionalWeakTable<Form, Screen>();
        private static event Action<Form, Dictionary<string, string>> Saved;

        public static void Watch(Form form, Action refresh) => screens.GetOrCreateValue(form).Refresh += refresh;
        internal static void WatchResults(Form form, Action<Dictionary<string, string>> refresh) =>
            screens.GetOrCreateValue(form).RefreshResults += refresh;

        internal static void Attach(Form form)
        {
            var screen = screens.GetOrCreateValue(form);
            if (screen.Attached) return;
            screen.Attached = true;
            void OnSaved(Form origin, Dictionary<string, string> names)
            {
                if (form == origin || form.IsDisposed || form.Disposing || !form.IsHandleCreated) return;
                form.BeginInvoke(new MethodInvoker(() =>
                {
                    if (form.IsDisposed || form.Disposing || !form.IsHandleCreated) return;
                    try
                    {
                        var grids = new List<DataGridView>();
                        using (BranchDataScope.UseReferenceData())
                        {
                            screen.Refresh?.Invoke();
                            RefreshControls(form, grids);
                        }
                        foreach (var grid in grids) RefreshNames(grid.DataSource as DataTable, names);
                        screen.RefreshResults?.Invoke(names);
                    }
                    catch (Exception ex) { Trace.TraceError("Account directory refresh ({0}): {1}", form.Name, ex); }
                }));
            }
            Saved += OnSaved;
            form.Disposed += (s, e) => Saved -= OnSaved;
        }

        internal static void Publish(Form origin, DataTable previous, DataTable current)
        {
            if (!current.Columns.Contains("id") || !current.Columns.Contains("accountName")) return;
            var names = new Dictionary<string, string>(StringComparer.Ordinal);
            if (previous.Columns.Contains("id") && previous.Columns.Contains("accountName"))
            {
                var byId = current.AsEnumerable().ToDictionary(row => Convert.ToString(row["id"]), row => Convert.ToString(row["accountName"]));
                foreach (var group in previous.AsEnumerable().GroupBy(row => Convert.ToString(row["accountName"])))
                {
                    // Legacy reports occasionally expose only the account name. Never substitute an ambiguous name.
                    if (group.Key.Length == 0 || group.Count() != 1) continue;
                    byId.TryGetValue(Convert.ToString(group.First()["id"]), out string newName);
                    if (newName != group.Key) names.Add(group.Key, newName ?? "");
                }
            }
            Saved?.Invoke(origin, names);
        }

        private static void RefreshControls(Control parent, List<DataGridView> grids)
        {
            foreach (Control child in parent.Controls)
            {
                if (child is Form) continue; // A hosted tab subscribes for itself.
                if (child is ListControl list && list.DataSource is DataTable lookup)
                {
                    var fresh = AccountListSource.Current(lookup);
                    if (!ReferenceEquals(lookup, fresh)) ReplaceChoices(list, fresh);
                }
                if (child is DataGridView grid && grid.DataSource is DataTable records)
                {
                    var fresh = AccountListSource.Current(records);
                    if (!ReferenceEquals(fresh, records)) grid.DataSource = fresh;
                    else grids.Add(grid);
                }
                if (child.HasChildren) RefreshControls(child, grids);
            }
        }

        public static void ReplaceChoices(ListControl list, DataTable fresh)
        {
            object value = list.SelectedValue;
            bool selected = list.SelectedIndex >= 0;
            string text = list.Text;
            list.DataSource = fresh;
            if (selected && value != null && fresh.Columns.Contains(list.ValueMember))
            {
                var match = fresh.DefaultView.Cast<DataRowView>().FirstOrDefault(row =>
                    string.Equals(Convert.ToString(row[list.ValueMember]), Convert.ToString(value), StringComparison.Ordinal));
                if (match != null) { list.SelectedValue = match[list.ValueMember]; return; }
            }
            list.SelectedIndex = -1;
            if (list is ComboBox combo && combo.DropDownStyle != ComboBoxStyle.DropDownList) combo.Text = selected ? "" : text;
        }

        public static void RefreshTree(TreeView tree, Action reload)
        {
            var saved = new Dictionary<string, (bool Checked, bool Expanded)>();
            string Key(TreeNode node) => string.IsNullOrEmpty(node.Name) ? Convert.ToString(node.Tag) : node.Name;
            void Visit(TreeNodeCollection nodes, Action<TreeNode> action)
            {
                foreach (TreeNode node in nodes) { action(node); Visit(node.Nodes, action); }
            }
            Visit(tree.Nodes, node => saved[Key(node)] = (node.Checked, node.IsExpanded));
            tree.BeginUpdate();
            try
            {
                reload();
                Visit(tree.Nodes, node =>
                {
                    if (saved.TryGetValue(Key(node), out var state))
                    {
                        if (tree.CheckBoxes) node.Checked = state.Checked;
                        if (state.Expanded) node.Expand(); else node.Collapse();
                    }
                    else if (tree.CheckBoxes && node.Parent != null) node.Checked = node.Parent.Checked;
                });
            }
            finally { tree.EndUpdate(); }
        }

        private static readonly HashSet<string> accountCaptions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "accountname", "accountname2", "fundname", "fromaccountname", "toaccountname", "اسم الحساب", "الحساب", "الصندوق",
            "من حساب", "الى حساب", "إلى حساب", "الحساب المدين", "الحساب الدائن", "حساب الأمانات", "حساب الامانات",
            "الحساب الاب", "الحساب الأب", "اسم الصندوق", "المورد", "حساب المورد", "المخزن", "حساب المخزن", "حساب الفاتورة",
            "حساب الجرد", "حساب الرصيد الافتتاحي", "حساب الفارق", "حساب المبلغ", "حساب المخزون", "حساب الباقي",
            "حساب دفع الاجور", "حساب دفع الفاتورة", "2اسم الحساب", "اسم الموظف", "جهة الاشعار",
            "FoundName", "deffAccount", "moredName", "pushAccountName", "StorageName", "fathername"
        };

        internal static bool IsAccountCaption(string name) => accountCaptions.Contains(name);

        public static string CurrentName(string accountId, string fallback)
        {
            var accounts = classes.initialClass.dtGeneralAccounts;
            if (string.IsNullOrEmpty(accountId) || !accounts.Columns.Contains("id") || !accounts.Columns.Contains("accountName")) return fallback;
            var row = accounts.AsEnumerable().FirstOrDefault(account => Convert.ToString(account["id"],
                System.Globalization.CultureInfo.InvariantCulture) == accountId);
            return row == null ? "" : Convert.ToString(row["accountName"]);
        }

        internal static void RefreshNames(DataTable table, Dictionary<string, string> names)
        {
            if (table == null || names.Count == 0) return;
            foreach (DataColumn column in table.Columns)
            {
                if (column.DataType != typeof(string) || column.ReadOnly || !IsAccountCaption(column.ColumnName)) continue;
                foreach (DataRow row in table.Rows)
                    if (row.RowState != DataRowState.Deleted && !GridSummaryRows.Contains(row) &&
                        row[column] is string oldName && names.TryGetValue(oldName, out var name))
                        row[column] = name;
            }
        }
    }
}
