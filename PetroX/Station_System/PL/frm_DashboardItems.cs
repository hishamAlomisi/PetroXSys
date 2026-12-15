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
    public sealed class frm_DashboardItems : dataAcess.BaseForm
    {
        private readonly TextBox title, description;
        private readonly ComboBox display, source, debit, icon;
        private readonly NumericUpDown sort;
        private readonly PetroXButton accountsButton, save, modify, remove, refresh;
        private readonly DataGridView grid;
        private readonly Label status;
        private readonly int initialItemId;
        private DashboardItemDefinition draft = new DashboardItemDefinition();
        private List<DashboardItemDefinition> items = new List<DashboardItemDefinition>();
        private bool busy, ready, loading;
        public frm_DashboardItems() : this(0) { }
        public frm_DashboardItems(int itemId)
        {
            initialItemId = itemId; Name = "frm_DashboardItems"; Text = "تهيئة عناصر الإحصائية"; Icon = PetroXBrand.Icon;
            Font = PetroXTypography.Create(10f); ForeColor = PetroXBrand.Navy; BackColor = Color.FromArgb(241, 246, 252);
            AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96, 96); ClientSize = new Size(1080, 760); MinimumSize = new Size(880, 620);
            StartPosition = FormStartPosition.CenterParent; RightToLeft = RightToLeft.Yes; RightToLeftLayout = true;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(14), RightToLeft = RightToLeft.No };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 245));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            Controls.Add(layout); layout.Controls.Add(new Label { Text = Text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = PetroXTypography.Create(20f, FontStyle.Bold) }, 0, 0);
            var fields = new TableLayoutPanel { Name = "itemFields", Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 5, Padding = new Padding(10), BackColor = Color.White, RightToLeft = RightToLeft.No };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            for (int i = 0; i < 5; i++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            title = new TextBox { Name = "txtTitle", Dock = DockStyle.Fill, MaxLength = 150, RightToLeft = RightToLeft.Yes, Margin = new Padding(6, 9, 6, 4) };
            display = Combo("cmbDisplayKind", DashboardItemOptions.DisplayKinds);
            source = Combo("cmbSourceKind", DashboardItemOptions.SourceKinds.Take(3).ToArray());
            debit = Combo("cmbDebit", new[] { new DashboardOption("credit", "دائن — النتيجة كما هي"), new DashboardOption("debit", "مدين — عكس إشارة النتيجة") });
            icon = Combo("cmbIcon", DashboardItemOptions.Icons); icon.DrawMode = DrawMode.OwnerDrawFixed; icon.ItemHeight = 30; icon.DrawItem += DrawIcon;
            sort = new NumericUpDown { Name = "numSort", Dock = DockStyle.Fill, Minimum = 0, Maximum = 1000000, Margin = new Padding(6, 9, 6, 4), TextAlign = HorizontalAlignment.Right };
            description = new TextBox { Name = "txtDescription", Dock = DockStyle.Fill, MaxLength = 500, RightToLeft = RightToLeft.Yes, Margin = new Padding(6, 9, 6, 4) };
            accountsButton = new PetroXButton { Name = "btnAccounts", Text = "اختيار الحسابات (0)", Dock = DockStyle.Fill, Margin = new Padding(6, 4, 6, 4), Enabled = false };
            Field(fields, 0, 2, "اسم العنصر", title); Field(fields, 0, 0, "طريقة العرض", display);
            Field(fields, 1, 2, "نوع المصدر", source); Field(fields, 1, 0, "نوع العنصر", debit);
            Field(fields, 2, 2, "الأيقونة", icon); Field(fields, 2, 0, "ترتيب العرض", sort);
            Field(fields, 3, 2, "الحسابات", accountsButton); Field(fields, 3, 0, "وصف اختياري", description);
            var hint = new Label { Text = "المصدر الحالي يحافظ على حساب العنصر الافتراضي. رصيد الحسابات يشمل فروع الحساب الرئيسي دون تكرار.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.FromArgb(79, 104, 128), AutoEllipsis = true, RightToLeft = RightToLeft.Yes }; fields.Controls.Add(hint, 0, 4); fields.SetColumnSpan(hint, 4); layout.Controls.Add(fields, 0, 1);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 6, 0, 0) };
            save = Button("btnSave", "حفظ", true); modify = Button("btnModify", "تعديل"); remove = Button("btnDelete", "حذف"); refresh = Button("btnRefresh", "تحديث");
            var clear = Button("btnNew", "عنصر جديد"); var close = Button("btnClose", "إغلاق");
            buttons.Controls.AddRange(new Control[] { save, modify, remove, refresh, clear, close }); layout.Controls.Add(buttons, 0, 2);
            grid = new DataGridView { Name = "dgvItems", Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ID", Visible = false });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "اسم العنصر", FillWeight = 28 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Display", HeaderText = "طريقة العرض", FillWeight = 18 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Source", HeaderText = "نوع المصدر", FillWeight = 20 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Debit", HeaderText = "مدين / دائن", FillWeight = 13 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Accounts", HeaderText = "عدد الحسابات", FillWeight = 12 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "الوصف", FillWeight = 26 });
            layout.Controls.Add(grid, 0, 3); status = new Label { Name = "lblStatus", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, AutoEllipsis = true }; layout.Controls.Add(status, 0, 4);
            save.Click += async delegate { if (!dataAcess.BranchPermissions.Check(this, "Add")) return; await SaveAsync(false); }; modify.Click += async delegate { if (!dataAcess.BranchPermissions.Check(this, "Edit")) return; await SaveAsync(true); }; remove.Click += async delegate { if (!dataAcess.BranchPermissions.Check(this, "Delete")) return; await DeleteAsync(); };
            refresh.Click += async delegate { await RefreshAsync(draft.Id); }; clear.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "New")) return; if (!busy) LoadDraft(new DashboardItemDefinition { SortOrder = items.Count }); };
            close.Click += delegate { Close(); }; accountsButton.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "Pick")) return; PickAccounts(); };
            source.SelectedIndexChanged += delegate { if (!loading) UpdateAccountsButton(); };
            grid.CellClick += delegate(object sender, DataGridViewCellEventArgs e) { if (!busy && e.RowIndex >= 0) { int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["ID"].Value); var item = items.FirstOrDefault(x => x.Id == id); if (item != null) LoadDraft(item); } };
            Shown += async delegate { if (!ready) await RefreshAsync(initialItemId); }; CancelButton = close;
            LoadDraft(new DashboardItemDefinition()); SetBusy(false);
            PetroXMenuLayout.Install(this, layout, grid, 940);
        }
        private static PetroXButton Button(string name, string caption, bool primary = false)
        { return new PetroXButton { Name = name, Text = caption, Primary = primary, Width = 126, Height = 42 }; }
        private static ComboBox Combo(string name, DashboardOption[] options)
        { return new ComboBox { Name = name, Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = options, DisplayMember = "Caption", ValueMember = "Key", RightToLeft = RightToLeft.Yes, Margin = new Padding(6, 8, 6, 4) }; }
        private static void Field(TableLayoutPanel fields, int row, int column, string caption, Control control)
        { fields.Controls.Add(control, column, row); fields.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.Yes }, column + 1, row); }
        private void DrawIcon(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground(); if (e.Index < 0) return;
            var item = (DashboardOption)icon.Items[e.Index]; Color color = (e.State & DrawItemState.Selected) != 0 ? SystemColors.HighlightText : PetroXBrand.Navy;
            DashboardItemIcons.Draw(e.Graphics, item.Key, new Rectangle(e.Bounds.Right - 29, e.Bounds.Top + 3, 24, 24), color);
            TextRenderer.DrawText(e.Graphics, item.Caption, e.Font, new Rectangle(e.Bounds.Left + 5, e.Bounds.Top, e.Bounds.Width - 40, e.Bounds.Height), color,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.RightToLeft); e.DrawFocusRectangle();
        }
        private void SetBusy(bool value)
        {
            busy = value; UseWaitCursor = value;
            save.Enabled = ready && !busy && draft.Id == 0; modify.Enabled = ready && !busy && draft.Id > 0; remove.Enabled = ready && !busy && draft.Id > 0; refresh.Enabled = !busy;
            grid.Enabled = ready && !busy; title.Enabled = display.Enabled = source.Enabled = debit.Enabled = icon.Enabled = sort.Enabled = description.Enabled = ready && !busy;
            UpdateAccountsButton();
        }
        private void UpdateAccountsButton()
        {
            bool accountSource = Convert.ToString(source.SelectedValue) == "Accounts";
            accountsButton.Visible = accountSource;
            accountsButton.Enabled = ready && !busy && accountSource;
            accountsButton.Text = "اختيار الحسابات (" + draft.AccountIds.Count + ")";
        }
        private void LoadDraft(DashboardItemDefinition item)
        {
            loading = true; draft = item.Clone();
            try
            {
                title.Text = draft.Title; description.Text = draft.Description; display.SelectedValue = draft.DisplayKind;
                source.DataSource = (draft.BuiltinKey.Length > 0 ? DashboardItemOptions.SourceKinds : DashboardItemOptions.SourceKinds.Take(3)).ToArray(); source.SelectedValue = draft.SourceKind;
                debit.SelectedValue = draft.IsDebit ? "debit" : "credit"; icon.SelectedValue = draft.IconKey; sort.Value = Math.Max(sort.Minimum, Math.Min(sort.Maximum, draft.SortOrder));
            }
            finally { loading = false; }
            UpdateAccountsButton(); SetBusy(busy);
            if (ready) status.Text = draft.Id == 0 ? "أدخل بيانات العنصر الجديد ثم اضغط حفظ." : "العنصر المحدد: " + draft.Title + " — اضغط تعديل لحفظ التغييرات.";
        }
        private async Task RefreshAsync(int itemId)
        {
            using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
            if (busy) return; SetBusy(true); status.Text = "جارٍ تحميل عناصر الإحصائية...";
            try
            {
                var result = await Task.Run(() => { DashboardConfigurationRepository.RequireAdministrator(); return DashboardConfigurationRepository.GetItems(); });
                if (IsDisposed) return; ready = true; PopulateItems(result);
                var item = items.FirstOrDefault(x => x.Id == itemId); LoadDraft(item ?? new DashboardItemDefinition { SortOrder = items.Count }); status.Text = "العناصر المضافة: " + items.Count;
            }
            catch (Exception ex) { if (!IsDisposed) { ready = false; status.Text = ex.Message; MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); } }
            finally { if (!IsDisposed) SetBusy(false); }
        }
        public void PopulateItems(IEnumerable<DashboardItemDefinition> definitions)
        {
            items = definitions.Select(x => x.Clone()).ToList(); grid.Rows.Clear();
            foreach (var item in items) grid.Rows.Add(item.Id, item.Title, DashboardItemOptions.Caption(DashboardItemOptions.DisplayKinds, item.DisplayKind),
                DashboardItemOptions.Caption(DashboardItemOptions.SourceKinds, item.SourceKind), item.IsDebit ? "مدين" : "دائن", item.AccountIds.Count, item.Description);
        }
        public void EditItem(int itemId)
        { var item = items.FirstOrDefault(x => x.Id == itemId); if (item != null) LoadDraft(item); }
        private DashboardItemDefinition ReadDraft()
        {
            var item = draft.Clone(); item.Title = title.Text; item.Description = description.Text;
            item.DisplayKind = Convert.ToString(display.SelectedValue); item.SourceKind = Convert.ToString(source.SelectedValue);
            item.IsDebit = Convert.ToString(debit.SelectedValue) == "debit"; item.IconKey = Convert.ToString(icon.SelectedValue); item.SortOrder = Decimal.ToInt32(sort.Value);
            if (item.SourceKind != "Accounts") item.AccountIds.Clear(); return item;
        }
        private void PickAccounts()
        {
            if (busy || !ready) return;
            using (var dialog = new frm_DashboardAccounts(draft.AccountIds))
                if (dialog.ShowDialog(this) == DialogResult.OK) { draft.AccountIds = dialog.SelectedAccountIds; UpdateAccountsButton(); }
        }
        private async Task SaveAsync(bool updating)
        {
            using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
            if (busy || !ready || updating != (draft.Id > 0)) return;
            DashboardItemDefinition item;
            try { item = ReadDraft(); DashboardConfigurationRepository.ValidateItem(item); }
            catch (Exception ex) { status.Text = ex.Message; MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            SetBusy(true); status.Text = "جارٍ حفظ العنصر...";
            try
            {
                await Task.Run(() => DashboardConfigurationRepository.SaveItem(item));
                if (IsDisposed) return; draft = item; SetBusy(false); await RefreshAsync(item.Id); status.Text = updating ? "تم تعديل العنصر." : "تم حفظ العنصر الجديد.";
            }
            catch (Exception ex) { if (!IsDisposed) { status.Text = "لم يتم الحفظ. " + ex.Message; MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); } }
            finally { if (!IsDisposed) SetBusy(false); }
        }
        private async Task DeleteAsync()
        {
            using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
            if (busy || !ready || draft.Id <= 0) return;
            if (MessageBox.Show(this, "حذف العنصر «" + draft.Title + "» من الإحصائية وصلاحيات المستخدمين؟", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int id = draft.Id; SetBusy(true);
            try { await Task.Run(() => DashboardConfigurationRepository.DeleteItem(id)); if (!IsDisposed) { SetBusy(false); await RefreshAsync(0); status.Text = "تم حذف العنصر."; } }
            catch (Exception ex) { if (!IsDisposed) { status.Text = ex.Message; MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); } }
            finally { if (!IsDisposed) SetBusy(false); }
        }
    }
}
