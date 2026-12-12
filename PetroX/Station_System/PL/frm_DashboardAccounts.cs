using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Station_System.PL
{
    public sealed class frm_DashboardAccounts : dataAcess.BaseForm
    {
        private readonly TreeView tree;
        private readonly DataGridView grid;
        private readonly TextBox search;
        private readonly Label status;
        private readonly PetroXButton save;
        private readonly HashSet<long> selected;
        private readonly Dictionary<long, TreeNode> nodes = new Dictionary<long, TreeNode>();
        private readonly List<TreeNode> results = new List<TreeNode>();
        private readonly DataTable suppliedAccounts;
        private int resultIndex = -1;
        private bool building;
        private bool ready;
        public List<long> SelectedAccountIds { get { return selected.OrderBy(x => x).ToList(); } }

        public frm_DashboardAccounts(IEnumerable<long> selectedAccountIds) : this(null, selectedAccountIds) { }
        // Supplying accounts permits a complete UI preview without opening a database.
        public frm_DashboardAccounts(DataTable accounts, IEnumerable<long> selectedAccountIds)
        {
            suppliedAccounts = accounts;
            selected = new HashSet<long>(selectedAccountIds ?? Enumerable.Empty<long>());
            Name = "frm_DashboardAccounts"; Text = "اختيار حسابات عنصر الإحصائية"; Icon = PetroXBrand.Icon;
            Font = PetroXTypography.Create(10f); ForeColor = PetroXBrand.Navy; BackColor = Color.FromArgb(241, 246, 252);
            AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96, 96);
            ClientSize = new Size(1080, 690); MinimumSize = new Size(850, 550); StartPosition = FormStartPosition.CenterParent;
            RightToLeft = RightToLeft.Yes; RightToLeftLayout = true;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(14), RightToLeft = RightToLeft.No };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            Controls.Add(layout);
            layout.Controls.Add(new Label { Text = Text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = PetroXTypography.Create(19f, FontStyle.Bold) }, 0, 0);
            var searchBar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RightToLeft = RightToLeft.No };
            searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52)); searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52));
            searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96)); searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
            var previous = new PetroXButton { Name = "btnPrevious", Text = "◀", Dock = DockStyle.Fill, AccessibleName = "نتيجة البحث السابقة" };
            var next = new PetroXButton { Name = "btnNext", Text = "▶", Dock = DockStyle.Fill, AccessibleName = "نتيجة البحث التالية" };
            var find = new PetroXButton { Name = "btnSearch", Text = "بحث", Dock = DockStyle.Fill };
            search = new TextBox { Name = "txtSearch", Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, Margin = new Padding(6, 9, 6, 5), AccessibleName = "بحث باسم أو رقم الحساب" };
            searchBar.Controls.Add(previous, 0, 0); searchBar.Controls.Add(next, 1, 0); searchBar.Controls.Add(find, 2, 0); searchBar.Controls.Add(search, 3, 0);
            searchBar.Controls.Add(new Label { Text = "اسم أو رقم الحساب", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight }, 4, 0); layout.Controls.Add(searchBar, 0, 1);

            var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RightToLeft = RightToLeft.No };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52)); body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            var selectionBox = new GroupBox { Text = "الحسابات المختارة", Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, Padding = new Padding(8) };
            var treeBox = new GroupBox { Text = "شجرة الحسابات — ضع علامة لاختيار الحساب", Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, Padding = new Padding(8) };
            grid = new DataGridView { Name = "dgvSelectedAccounts", Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "AccountID", Visible = false });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Number", HeaderText = "رقم الحساب", FillWeight = 28 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "اسم الحساب", FillWeight = 45 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Type", HeaderText = "النوع", FillWeight = 18 });
            grid.Columns.Add(new DataGridViewButtonColumn { Name = "Replace", HeaderText = "", Text = "استبدال", UseColumnTextForButtonValue = true, FillWeight = 20 });
            grid.Columns.Add(new DataGridViewButtonColumn { Name = "Remove", HeaderText = "", Text = "حذف", UseColumnTextForButtonValue = true, FillWeight = 17 });
            tree = new TreeView { Name = "treeAccounts", Dock = DockStyle.Fill, CheckBoxes = true, HideSelection = false, RightToLeft = RightToLeft.Yes, RightToLeftLayout = true,
                BorderStyle = BorderStyle.None, ItemHeight = 27, FullRowSelect = true };
            selectionBox.Controls.Add(grid); treeBox.Controls.Add(tree); body.Controls.Add(selectionBox, 0, 0); body.Controls.Add(treeBox, 1, 0); layout.Controls.Add(body, 0, 2);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 6, 0, 0) };
            save = new PetroXButton { Name = "btnSave", Text = "حفظ الاختيار", Primary = true, Width = 165, Height = 42, Enabled = false };
            var cancel = new PetroXButton { Name = "btnCancel", Text = "إلغاء", Width = 120, Height = 42 };
            buttons.Controls.Add(save); buttons.Controls.Add(cancel); layout.Controls.Add(buttons, 0, 3);
            status = new Label { Name = "lblStatus", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, AutoEllipsis = true }; layout.Controls.Add(status, 0, 4);
            tree.AfterCheck += AfterCheck; grid.CellContentClick += GridClick;
            find.Click += delegate { SearchAccounts(); }; previous.Click += delegate { MoveResult(-1); }; next.Click += delegate { MoveResult(1); };
            search.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; SearchAccounts(); } };
            save.Click += delegate { if (ready && selected.All(x => nodes.ContainsKey(x))) { DialogResult = DialogResult.OK; Close(); } };
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); }; CancelButton = cancel;
            Shown += async delegate { await LoadAsync(); };
        }

        private async Task LoadAsync()
        {
            using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
            if (ready) return;
            status.Text = "جارٍ تحميل شجرة الحسابات...";
            try
            {
                var accounts = suppliedAccounts ?? await Task.Run(() => DashboardConfigurationRepository.GetAccounts());
                if (!IsDisposed) LoadAccounts(accounts);
                if (suppliedAccounts == null) accounts.Dispose();
            }
            catch (Exception ex) { if (!IsDisposed) { status.Text = ex.Message; MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); } }
        }
        public void LoadAccounts(DataTable accounts)
        {
            building = true; tree.BeginUpdate();
            try
            {
                tree.Nodes.Clear(); nodes.Clear(); results.Clear(); resultIndex = -1;
                var rows = accounts.Rows.Cast<DataRow>().Where(r => r.RowState != DataRowState.Deleted).ToList();
                var parents = new Dictionary<string, TreeNode>(StringComparer.Ordinal);
                foreach (var row in rows)
                {
                    long id = Convert.ToInt64(row["ID"], CultureInfo.InvariantCulture);
                    string number = Convert.ToString(row["AccountNumber"], CultureInfo.InvariantCulture).Trim();
                    var node = new TreeNode(Convert.ToString(row["AccountName"]) + " (" + number + ")") { Name = id.ToString(CultureInfo.InvariantCulture), Tag = row, Checked = selected.Contains(id) };
                    nodes.Add(id, node); if (!parents.ContainsKey(number)) parents.Add(number, node);
                }
                foreach (var row in rows)
                {
                    var node = nodes[Convert.ToInt64(row["ID"])]; string parentNumber = Convert.ToString(row["FatherNumber"], CultureInfo.InvariantCulture).Trim(); TreeNode parent;
                    if (parentNumber != "0" && parents.TryGetValue(parentNumber, out parent) && parent != node && !WouldCycle(parent, node, parents)) parent.Nodes.Add(node);
                    else tree.Nodes.Add(node);
                }
                ready = true; RefreshSelected();
            }
            finally { tree.EndUpdate(); building = false; }
        }
        private static bool WouldCycle(TreeNode parent, TreeNode node, Dictionary<string, TreeNode> parents)
        {
            var seen = new HashSet<TreeNode>();
            while (parent != null && seen.Add(parent))
            {
                if (parent == node) return true;
                var row = (DataRow)parent.Tag; string number = Convert.ToString(row["FatherNumber"], CultureInfo.InvariantCulture).Trim();
                TreeNode next; parent = number != "0" && parents.TryGetValue(number, out next) ? next : null;
            }
            return false;
        }
        private void AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (building || !(e.Node.Tag is DataRow)) return;
            long id = Convert.ToInt64(((DataRow)e.Node.Tag)["ID"]); if (e.Node.Checked) selected.Add(id); else selected.Remove(id); RefreshSelected();
        }
        private void RefreshSelected()
        {
            grid.Rows.Clear();
            foreach (long id in selected.OrderBy(x => nodes.ContainsKey(x) ? Convert.ToString(((DataRow)nodes[x].Tag)["AccountNumber"]) : x.ToString(CultureInfo.InvariantCulture)))
            {
                TreeNode node; if (nodes.TryGetValue(id, out node)) { var row = (DataRow)node.Tag; grid.Rows.Add(id, row["AccountNumber"], row["AccountName"], row["AccountType"]); }
                else grid.Rows.Add(id, id, "حساب لم يعد موجوداً — احذفه أو استبدله", "غير متاح");
            }
            save.Enabled = ready && selected.All(x => nodes.ContainsKey(x));
            status.Text = "الحسابات المختارة: " + selected.Count + " — الرئيسي يشمل أرصدة حساباته الفرعية دون تكرار.";
        }
        private void GridClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string column = grid.Columns[e.ColumnIndex].Name; if (column != "Remove" && column != "Replace") return;
            long id = Convert.ToInt64(grid.Rows[e.RowIndex].Cells["AccountID"].Value);
            if (column == "Replace")
            {
                if (tree.SelectedNode == null || !(tree.SelectedNode.Tag is DataRow)) { status.Text = "حدّد الحساب البديل في الشجرة ثم اضغط استبدال في الصف المطلوب."; return; }
                long replacement = Convert.ToInt64(((DataRow)tree.SelectedNode.Tag)["ID"]);
                selected.Remove(id); selected.Add(replacement);
                building = true; if (nodes.ContainsKey(id)) nodes[id].Checked = false; nodes[replacement].Checked = true; building = false;
            }
            else { selected.Remove(id); building = true; if (nodes.ContainsKey(id)) nodes[id].Checked = false; building = false; }
            RefreshSelected();
        }
        public void SearchAccounts()
        {
            results.Clear(); resultIndex = -1; string value = search.Text.Trim();
            if (value.Length == 0) { status.Text = "أدخل جزءاً من اسم الحساب أو رقمه."; return; }
            foreach (var node in nodes.Values)
            {
                var row = (DataRow)node.Tag;
                if (CultureInfo.CurrentCulture.CompareInfo.IndexOf(Convert.ToString(row["AccountName"]), value, CompareOptions.IgnoreCase) >= 0
                    || Convert.ToString(row["AccountNumber"]).IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0) results.Add(node);
            }
            results.Sort((a, b) => string.Compare(Convert.ToString(((DataRow)a.Tag)["AccountNumber"]), Convert.ToString(((DataRow)b.Tag)["AccountNumber"]), StringComparison.Ordinal));
            if (results.Count == 0) { tree.CollapseAll(); status.Text = "لم توجد حسابات مطابقة."; return; }
            resultIndex = 0; ShowResult();
        }
        private void MoveResult(int direction)
        {
            if (results.Count == 0) { SearchAccounts(); return; }
            resultIndex = (resultIndex + direction + results.Count) % results.Count; ShowResult();
        }
        private void ShowResult()
        {
            tree.BeginUpdate();
            try
            {
                tree.CollapseAll(); var node = results[resultIndex];
                for (var parent = node.Parent; parent != null; parent = parent.Parent) parent.Expand();
                tree.SelectedNode = node; node.EnsureVisible();
            }
            finally { tree.EndUpdate(); }
            status.Text = "نتيجة " + (resultIndex + 1) + " من " + results.Count + " — التحديد للانتقال فقط؛ الاختيار بعلامة الحساب.";
        }
    }
}
