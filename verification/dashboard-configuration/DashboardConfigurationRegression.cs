using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Station_System.PL;

public static class DashboardConfigurationRegression
{
    private static int passed;
    private static void Check(bool condition, string name) { if (!condition) throw new Exception(name); passed++; }
    private static Control Find(Control parent, string name) { return parent.Controls.Find(name, true).First(); }
    private static void Invoke(object target, string name, params object[] values) { target.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(target, values); }
    private static DataTable Accounts()
    {
        var table = new DataTable(); table.Columns.Add("ID", typeof(long)); table.Columns.Add("AccountNumber"); table.Columns.Add("AccountName"); table.Columns.Add("FatherNumber"); table.Columns.Add("AccountType");
        table.Rows.Add(1L, "100", "الأصول", "0", "رئيسي"); table.Rows.Add(2L, "200", "النقدية", "100", "رئيسي");
        table.Rows.Add(3L, "210", "صندوق الرياض", "200", "فرعي"); table.Rows.Add(4L, "220", "صندوق جدة", "200", "فرعي");
        table.Rows.Add(5L, "300", "العملاء", "100", "رئيسي"); table.Rows.Add(6L, "2001", "حساب مستقل مشابه الرقم", "0", "فرعي");
        table.Rows.Add(7L, "700", "دورة أ", "800", "رئيسي"); table.Rows.Add(8L, "800", "دورة ب", "700", "رئيسي"); return table;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Run(string output)
    {
        try
        {
            Application.EnableVisualStyles(); Directory.CreateDirectory(output);
            using (var accounts = Accounts())
            {
                Check(DashboardConfigurationRepository.ResolveAccountIds(accounts, new[] { 2L, 3L, 4L, 2L }).SetEquals(new[] { 2L, 3L, 4L }), "Overlapping parent/child selections are included exactly once");
                Check(!DashboardConfigurationRepository.ResolveAccountIds(accounts, new[] { 2L }).Contains(6), "Father hierarchy excludes unrelated prefix matches");
                Check(DashboardConfigurationRepository.ResolveAccountIds(accounts, new[] { 7L }).SetEquals(new[] { 7L, 8L }), "Cyclic account data terminates");
                Check(DashboardConfigurationRepository.ResolveAccountIds(accounts, new[] { 999L }).Count == 0, "Deleted selections are not replaced with unrelated accounts");
                var item = new DashboardItemDefinition { Title = "المبيعات", SourceKind = "Accounts", AccountIds = new List<long> { 2, 3 }, IsDebit = true };
                Check(item.ApplySign(-12.375m) == 12.375m, "Debit inverts negative decimal balance once"); item.IsDebit = false;
                Check(item.ApplySign(-12.375m) == -12.375m, "Credit preserves raw negative decimal balance");
                var copy = item.Clone(); copy.AccountIds.Clear(); Check(item.AccountIds.Count == 2, "Cancelled draft account changes leave original item unchanged");
                Check(DashboardConfigurationRepository.CreateDefaults().Count == 14, "All current cards and sections have independent defaults");
                Check(DashboardConfigurationRepository.CreateDefaults().Select(x => x.BuiltinKey).Distinct().Count() == 14, "Default source identities are unique");
                using (var picker = new frm_DashboardAccounts(accounts, new[] { 2L, 4L }))
                {
                    picker.LoadAccounts(accounts); picker.Show(); Application.DoEvents();
                    var tree = (TreeView)Find(picker, "treeAccounts"); var search = (TextBox)Find(picker, "txtSearch"); var grid = (DataGridView)Find(picker, "dgvSelectedAccounts");
                    Check(grid.Rows.Count == 2 && picker.SelectedAccountIds.SequenceEqual(new[] { 2L, 4L }), "Reopening picker restores parent and child selections");
                    search.Text = "صندوق"; picker.SearchAccounts();
                    Check(tree.SelectedNode.Name == "3", "Name substring search selects first matching node");
                    Check(picker.SelectedAccountIds.SequenceEqual(new[] { 2L, 4L }), "Search highlights result without changing selected accounts");
                    Check(tree.SelectedNode.Parent.IsExpanded && tree.SelectedNode.Parent.Parent.IsExpanded, "Search expands complete result ancestor path");
                    Invoke(picker, "MoveResult", 1); Check(tree.SelectedNode.Name == "4", "Next search result is selected");
                    Invoke(picker, "MoveResult", -1); Check(tree.SelectedNode.Name == "3", "Previous search result is selected");
                    search.Text = "20"; picker.SearchAccounts(); Check(tree.SelectedNode.Name == "2", "Account number substring search finds parents");
                    search.Text = "غير موجود"; picker.SearchAccounts(); Check(picker.SelectedAccountIds.Count == 2, "No-match search preserves selections");
                    tree.SelectedNode = tree.Nodes.Find("3", true).Single(); tree.SelectedNode.Checked = true;
                    Check(picker.SelectedAccountIds.SequenceEqual(new[] { 2L, 3L, 4L }), "Individual child check adds exactly that account");
                    int removeRow = grid.Rows.Cast<DataGridViewRow>().Single(r => Convert.ToInt64(r.Cells["AccountID"].Value) == 2).Index;
                    Invoke(picker, "GridClick", grid, new DataGridViewCellEventArgs(grid.Columns["Remove"].Index, removeRow));
                    Check(picker.SelectedAccountIds.SequenceEqual(new[] { 3L, 4L }), "Removing parent preserves independently selected children");
                    tree.SelectedNode = tree.Nodes.Find("5", true).Single();
                    int replaceRow = grid.Rows.Cast<DataGridViewRow>().Single(r => Convert.ToInt64(r.Cells["AccountID"].Value) == 3).Index;
                    Invoke(picker, "GridClick", grid, new DataGridViewCellEventArgs(grid.Columns["Replace"].Index, replaceRow));
                    Check(picker.SelectedAccountIds.SequenceEqual(new[] { 4L, 5L }), "Replace swaps selected row for highlighted account");
                    using (var bitmap = new Bitmap(picker.Width, picker.Height)) { picker.DrawToBitmap(bitmap, new Rectangle(Point.Empty, picker.Size)); bitmap.Save(Path.Combine(output, "dashboard-account-picker.png")); }
                    picker.Close();
                }
                using (var missing = new frm_DashboardAccounts(accounts, new[] { 999L }))
                { missing.LoadAccounts(accounts); Check(!Find(missing, "btnSave").Enabled, "Deleted saved accounts require explicit resolution before accepting"); }
                using (var permissions = new frm_DashboardPermissions())
                {
                    var type = permissions.GetType();
                    type.GetField("authorized", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(permissions, true);
                    var definitions = DashboardConfigurationRepository.CreateDefaults();
                    var access = new DashboardUserAccess { ShowDashboard = false, HasExplicitPolicy = true, EnabledItemIds = new HashSet<int> { definitions[0].Id } };
                    Invoke(permissions, "BindDraft", 1L, definitions, access);
                    var grid = (DataGridView)Find(permissions, "gridDashboardItems");
                    var show = (CheckBox)Find(permissions, "chkShowDashboard");
                    Check(!grid.Enabled && Find(permissions, "btnSave").Enabled, "Disabling dashboard blocks item editing while allowing policy save");
                    Check(Convert.ToBoolean(grid.Rows[0].Cells["Allowed"].Value), "Disabled dashboard preserves existing item flags");
                    show.Checked = true;
                    Check(grid.Enabled && Convert.ToBoolean(grid.Rows[0].Cells["Allowed"].Value), "Enabling dashboard restores editable preserved item flags");
                    type.GetField("binding", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(permissions, true);
                    var users = new DataTable(); users.Columns.Add("ID", typeof(long)); users.Columns.Add("UserName"); users.Rows.Add(2L, "المستخدم الثاني");
                    var combo = (ComboBox)Find(permissions, "cmbUser"); combo.DisplayMember = "UserName"; combo.ValueMember = "ID"; combo.DataSource = users;
                    type.GetField("binding", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(permissions, false);
                    bool failed = false;
                    try { Invoke(permissions, "LoadSelectedUser"); } catch (TargetInvocationException error) { failed = error.InnerException is UnauthorizedAccessException; }
                    Check(failed && grid.Rows.Count == 0 && !grid.Enabled && !Find(permissions, "btnSave").Enabled,
                        "Failed user-policy load removes old editable draft before changing user");
                    Check((long)type.GetField("selectedUser", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(permissions) == 0,
                        "Failed policy load cannot save to the previous user identity");
                }
                using (var editor = new frm_DashboardItems())
                {
                    var definitions = DashboardConfigurationRepository.CreateDefaults();
                    definitions.Add(new DashboardItemDefinition { Id = 15, Title = "أرصدة حسابات مختارة", SourceKind = "Accounts", Description = "النقدية والعملاء", AccountIds = new List<long> { 2, 5 }, SortOrder = 14 });
                    editor.PopulateItems(definitions); editor.GetType().GetField("ready", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(editor, true); editor.EditItem(15);
                    editor.Show(); Application.DoEvents(); editor.PerformLayout();
                    Check(((TextBox)Find(editor, "txtTitle")).Text == "أرصدة حسابات مختارة", "Item editor restores selected item title");
                    Check(Find(editor, "btnAccounts").Visible && Find(editor, "btnAccounts").Text.Contains("2"), "Accounts source restores selection count and picker action");
                    Check(Find(editor, "btnAccounts").Enabled, "Account picker remains enabled after an item is selected before its tab is displayed");
                    Check(Find(editor, "btnModify").Enabled && !Find(editor, "btnSave").Enabled, "Existing item uses modify action");
                    using (var bitmap = new Bitmap(editor.Width, editor.Height)) { editor.DrawToBitmap(bitmap, new Rectangle(Point.Empty, editor.Size)); bitmap.Save(Path.Combine(output, "dashboard-items-editor.png")); }
                }
            }
            bool secondSubscriberCalled = false;
            EventHandler failingView = delegate { throw new ObjectDisposedException("closed dashboard"); };
            EventHandler liveView = delegate { secondSubscriberCalled = true; };
            DashboardConfigurationRepository.Changed += failingView;
            DashboardConfigurationRepository.Changed += liveView;
            try
            {
                typeof(DashboardConfigurationRepository).GetMethod("NotifyChanged", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
                Check(secondSubscriberCalled, "Closed view refresh failure does not misreport committed save or block other views");
            }
            finally { DashboardConfigurationRepository.Changed -= failingView; DashboardConfigurationRepository.Changed -= liveView; }
            File.WriteAllText(Path.Combine(output, "configuration-ui-results.txt"), "Passed=" + passed + " Failed=0\r\n"); Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
    [STAThread]
    public static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        {
            string name = new AssemblyName(e.Name).Name;
            string path = Path.Combine(runtime, name + ".dll");
            if (!File.Exists(path)) path = Path.Combine(runtime, name + ".exe");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
        Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll"));
        return Run(Path.GetFullPath(args[1]));
    }
}
