using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System.PL
{
    public sealed class frm_DashboardPermissions : dataAcess.BaseForm
    {
        private readonly ComboBox cmbUser;
        private readonly CheckBox chkShowDashboard;
        private readonly DataGridView grid;
        private readonly PetroXButton btnSave;
        private readonly Label lblStatus;
        private readonly Panel itemsPanel;
        private bool binding, authorized, dirty;
        private long selectedUser;
        private List<DashboardItemDefinition> items = new List<DashboardItemDefinition>();

        public frm_DashboardPermissions()
        {
            Name = "frm_DashboardPermissions";
            Text = "صلاحيات الإحصائية";
            Icon = PetroXBrand.Icon;
            Font = PetroXTypography.Create(11f);
            ForeColor = PetroXBrand.Navy;
            BackColor = Color.FromArgb(241, 246, 252);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96, 96);
            ClientSize = new Size(1040, 690);
            MinimumSize = new Size(800, 560);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 6 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (int height in new[] { 54, 54, 48 }) root.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            Controls.Add(root);
            root.Controls.Add(new Label { Text = Text, Dock = DockStyle.Fill, Font = PetroXTypography.Create(20f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft }, 0, 0);

            var userRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
            userRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            userRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            userRow.Controls.Add(new Label { Text = "المستخدم", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            cmbUser = new ComboBox { Name = "cmbUser", Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(4, 10, 4, 8), Enabled = false };
            cmbUser.SelectedIndexChanged += UserChanged;
            userRow.Controls.Add(cmbUser, 1, 0);
            root.Controls.Add(userRow, 0, 1);

            chkShowDashboard = new CheckBox { Name = "chkShowDashboard", Text = "إظهار شاشة الإحصائية لهذا المستخدم عند بداية التشغيل", Dock = DockStyle.Fill, Enabled = false, AutoSize = true };
            chkShowDashboard.CheckedChanged += delegate { if (!binding) dirty = true; UpdateEnabledState(); };
            root.Controls.Add(chkShowDashboard, 0, 2);

            itemsPanel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 4), Enabled = false };
            grid = new DataGridView { Name = "gridDashboardItems", Dock = DockStyle.Fill, AutoGenerateColumns = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RightToLeft = RightToLeft.Yes, RowTemplate = { Height = 40 } };
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ItemId", Visible = false });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ItemTitle", HeaderText = "اسم العنصر", ReadOnly = true, FillWeight = 75 });
            grid.Columns.Add(new DataGridViewCheckBoxColumn { Name = "Allowed", HeaderText = "التفعيل", FillWeight = 15, MinimumWidth = 95 });
            grid.Columns.Add(new DataGridViewButtonColumn { Name = "EditItem", HeaderText = "تعديل العنصر", Text = "+", UseColumnTextForButtonValue = true, FillWeight = 10, MinimumWidth = 110 });
            grid.CurrentCellDirtyStateChanged += delegate { if (grid.IsCurrentCellDirty) grid.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            grid.CellValueChanged += delegate(object sender, DataGridViewCellEventArgs e) { if (!binding && e.RowIndex >= 0 && e.ColumnIndex == 2) dirty = true; };
            grid.CellContentClick += EditItem;
            grid.DataError += delegate(object sender, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };
            itemsPanel.Controls.Add(grid);
            root.Controls.Add(itemsPanel, 0, 3);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Margin = new Padding(0) };
            btnSave = new PetroXButton { Name = "btnSave", Text = "حفظ", Primary = true, Width = 150, Height = 43, Enabled = false };
            var refresh = new PetroXButton { Name = "btnRefresh", Text = "تحديث", Width = 150, Height = 43 };
            var close = new PetroXButton { Name = "btnClose", Text = "إغلاق", Width = 150, Height = 43 };
            btnSave.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "Save")) return; RunAction(SaveDraft); };
            refresh.Click += delegate { if (ConfirmDiscard()) RunAction(delegate { LoadUsers(selectedUser); }); };
            close.Click += delegate { Close(); };
            actions.Controls.AddRange(new Control[] { btnSave, refresh, close });
            root.Controls.Add(actions, 0, 4);
            lblStatus = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = PetroXTypography.Create(9.5f), Text = "اختر المستخدم وحدد العناصر التي يمكنه عرضها." };
            root.Controls.Add(lblStatus, 0, 5);
            Shown += delegate { RunAction(delegate { LoadUsers(0); }); };
            FormClosing += delegate(object sender, FormClosingEventArgs e) { if (!ConfirmDiscard()) e.Cancel = true; };
            PetroXMenuLayout.Install(this, root, itemsPanel, 780);
        }

        private bool ConfirmDiscard()
        {
            return !dirty || MessageBox.Show(this, "توجد تغييرات لم تُحفظ. هل تريد تركها؟", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void EnsureAdministrator()
        {
            authorized = DashboardConfigurationRepository.IsAdministrator();
            if (!authorized)
            {
                cmbUser.Enabled = chkShowDashboard.Enabled = itemsPanel.Enabled = btnSave.Enabled = false;
                throw new UnauthorizedAccessException("هذه الشاشة متاحة لمدير النظام وأعضاء مجموعة مدراء النظام فقط.");
            }
        }

        private void LoadUsers(long preferredId)
        {
            ClearDraft();
            EnsureAdministrator();
            var users = DashboardConfigurationRepository.GetUsers();
            binding = true;
            try
            {
                cmbUser.DisplayMember = "UserName";
                cmbUser.ValueMember = "ID";
                cmbUser.DataSource = users;
                if (preferredId > 0) cmbUser.SelectedValue = preferredId;
                if (cmbUser.SelectedIndex < 0 && users.Rows.Count > 0) cmbUser.SelectedIndex = 0;
            }
            finally { binding = false; }
            cmbUser.Enabled = authorized && users.Rows.Count > 0;
            LoadSelectedUser();
        }

        private void UserChanged(object sender, EventArgs e)
        {
            if (binding) return;
            if (!ConfirmDiscard())
            {
                binding = true;
                try { cmbUser.SelectedValue = selectedUser; } finally { binding = false; }
                return;
            }
            RunAction(LoadSelectedUser);
        }

        private void LoadSelectedUser()
        {
            long userId = 0;
            bool hasUser = cmbUser.SelectedValue != null && long.TryParse(cmbUser.SelectedValue.ToString(), out userId);
            if (!hasUser) userId = 0;
            ClearDraft();
            EnsureAdministrator();
            if (userId <= 0) return;
            var definitions = DashboardConfigurationRepository.GetItems();
            var access = DashboardConfigurationRepository.GetUserAccess(userId);
            BindDraft(userId, definitions, access);
        }

        private void ClearDraft()
        {
            binding = true;
            try
            {
                selectedUser = 0;
                items = new List<DashboardItemDefinition>();
                grid.Rows.Clear();
                chkShowDashboard.Checked = false;
                dirty = false;
            }
            finally { binding = false; }
            UpdateEnabledState();
        }

        internal void BindDraft(long userId, List<DashboardItemDefinition> definitions, DashboardUserAccess access)
        {
            binding = true;
            try
            {
                selectedUser = userId;
                items = definitions;
                chkShowDashboard.Checked = access.ShowDashboard;
                grid.Rows.Clear();
                foreach (var item in items.OrderBy(i => i.SortOrder).ThenBy(i => i.Id))
                    grid.Rows.Add(item.Id, item.Title, access.EnabledItemIds.Contains(item.Id));
                dirty = false;
                lblStatus.Text = access.ShowDashboard ? "حدد العناصر التي تظهر للمستخدم، ثم اضغط حفظ." : "الإحصائية مخفية عن المستخدم؛ تعديل العناصر متوقف حتى إتاحة الشاشة.";
            }
            finally { binding = false; }
            UpdateEnabledState();
        }

        private void UpdateEnabledState()
        {
            bool ready = authorized && selectedUser > 0;
            chkShowDashboard.Enabled = btnSave.Enabled = ready;
            itemsPanel.Enabled = grid.Enabled = ready && chkShowDashboard.Checked;
        }

        private void SaveDraft()
        {
            EnsureAdministrator();
            if (selectedUser <= 0) throw new InvalidOperationException("اختر المستخدم أولاً.");
            grid.EndEdit();
            var enabled = grid.Rows.Cast<DataGridViewRow>().Where(r => Convert.ToBoolean(r.Cells["Allowed"].Value)).Select(r => Convert.ToInt32(r.Cells["ItemId"].Value)).ToList();
            DashboardConfigurationRepository.SaveUserAccess(selectedUser, chkShowDashboard.Checked, enabled);
            dirty = false;
            lblStatus.Text = "تم حفظ صلاحيات الإحصائية للمستخدم.";
        }

        private void EditItem(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 3 || !grid.Enabled) return;
            if (!dataAcess.BranchPermissions.Check(this, "EditItem") || !dataAcess.BranchPermissions.CheckOpen(nameof(frm_DashboardItems))) return;
            RunAction(delegate
            {
                EnsureAdministrator();
                int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["ItemId"].Value);
                var allowed = grid.Rows.Cast<DataGridViewRow>().ToDictionary(r => Convert.ToInt32(r.Cells["ItemId"].Value), r => Convert.ToBoolean(r.Cells["Allowed"].Value));
                bool pending = dirty, show = chkShowDashboard.Checked;
                using (var dialog = new frm_DashboardItems(id)) dialog.ShowDialog(this);
                items = DashboardConfigurationRepository.GetItems();
                var saved = DashboardConfigurationRepository.GetUserAccess(selectedUser);
                foreach (var item in items)
                {
                    bool value;
                    if (allowed.TryGetValue(item.Id, out value))
                    {
                        if (value) saved.EnabledItemIds.Add(item.Id); else saved.EnabledItemIds.Remove(item.Id);
                    }
                }
                saved.ShowDashboard = show;
                BindDraft(selectedUser, items, saved);
                dirty = pending;
            });
        }

        private void RunAction(Action action)
        {
            try { action(); }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
