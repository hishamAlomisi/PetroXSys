using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Station_System.PL
{
    public sealed class frm_AccountNotifications : dataAcess.BaseForm
    {
        private static frm_AccountNotifications instance;
        private readonly ComboBox cmbAccount;
        private readonly TextBox txtPhone;
        private readonly ListBox lstPhones;
        private readonly TextBox txtGroup;
        private readonly CheckedListBox lstDocuments;
        private readonly CheckBox chkSms, chkWhatsApp, chkImage, chkGroupOnly, chkBalance;
        private readonly DataGridView gridNotifications;
        private readonly PetroXButton btnSave, btnEdit, btnDelete, btnRefresh, btnClose;
        private readonly Label lblStatus;
        private DataTable accounts;
        private List<AccountNotificationSettings> records = new List<AccountNotificationSettings>();
        private bool binding;
        private long selectedId;

        public static frm_AccountNotifications get_frm_AccountNotifications
        {
            get
            {
                if (instance == null || instance.IsDisposed) instance = new frm_AccountNotifications();
                return instance;
            }
        }

        public long SelectedNotificationId { get { return selectedId; } }

        public frm_AccountNotifications()
        {
            Name = "frm_AccountNotifications";
            Text = "إشعارات الحسابات";
            Icon = PetroXBrand.Icon;
            Font = PetroXTypography.Create(11f);
            ForeColor = PetroXBrand.Navy;
            BackColor = Color.FromArgb(241, 246, 252);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            ClientSize = new Size(1180, 800);
            MinimumSize = new Size(1040, 760);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            DoubleBuffered = true;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 8 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (float height in new[] { 54f, 30f, 278f, 52f, 58f, 32f }) root.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34f));
            Controls.Add(root);

            var heading = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
            heading.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52));
            heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var picture = new PictureBox { Name = "notificationIcon", Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.CenterImage, Image = AccountNotificationIcon.Create(38), Margin = new Padding(0, 5, 0, 5) };
            picture.Disposed += delegate { if (picture.Image != null) picture.Image.Dispose(); };
            heading.Controls.Add(picture, 0, 0);
            heading.Controls.Add(new Label { Text = Text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = PetroXTypography.Create(20f, FontStyle.Bold) }, 1, 0);
            root.Controls.Add(heading, 0, 0);
            root.Controls.Add(new Label { Name = "notificationPrompt", Text = "اختر الحساب وأرقام الهاتف والمستندات التي تريد إشعاراتها.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);

            // Keep the document list physically to the left of the account fields.
            var top = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, RightToLeft = RightToLeft.No, Margin = new Padding(0, 4, 0, 4) };
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.Controls.Add(top, 0, 2);

            var documentBox = new GroupBox { Name = "notificationDocuments", Text = "المستندات", Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, Padding = new Padding(12, 24, 12, 10), Margin = new Padding(0, 0, 10, 0) };
            lstDocuments = new CheckedListBox { Name = "lstDocuments", AccessibleName = "المستندات المحددة للإشعارات", Dock = DockStyle.Fill, CheckOnClick = true, IntegralHeight = false, BorderStyle = BorderStyle.None, BackColor = Color.White, RightToLeft = RightToLeft.Yes, Font = PetroXTypography.Create(10.5f) };
            lstDocuments.Items.Add("كافة المستندات");
            foreach (var choice in AccountNotificationsRepository.DocumentChoices) lstDocuments.Items.Add(choice);
            lstDocuments.ItemCheck += DocumentsItemCheck;
            documentBox.Controls.Add(lstDocuments);
            top.Controls.Add(documentBox, 0, 0);

            var fieldsBox = new GroupBox { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, Padding = new Padding(12, 24, 12, 10), Margin = new Padding(0) };
            var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, RightToLeft = RightToLeft.Yes };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            fieldsBox.Controls.Add(fields);
            top.Controls.Add(fieldsBox, 1, 0);

            cmbAccount = new ComboBox { Name = "cmbAccount", AccessibleName = "الحساب الفرعي؛ اكتب رقمه أو اسمه للبحث", Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown, BindingContext = new BindingContext(), IntegralHeight = false, MaxDropDownItems = 14, Margin = new Padding(4, 7, 4, 6), Font = PetroXTypography.Create(11f) };
            RecordAccountSuggestions.Attach(cmbAccount, "الحساب الفرعي");
            AddField(fields, "الحساب الفرعي", cmbAccount, 0);

            var phoneEntry = new TableLayoutPanel { Name = "phoneEntry", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, RightToLeft = RightToLeft.Yes, Margin = new Padding(0) };
            phoneEntry.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            phoneEntry.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44));
            txtPhone = new TextBox { Name = "txtPhone", AccessibleName = "رقم الهاتف", Dock = DockStyle.Fill, RightToLeft = RightToLeft.No, MaxLength = 40, Margin = new Padding(4, 7, 4, 6) };
            var btnAddPhone = new Button { Name = "btnAddPhone", Text = "+", AccessibleName = "إضافة رقم الهاتف إلى القائمة", Dock = DockStyle.Fill, Margin = new Padding(2, 4, 2, 3), Font = PetroXTypography.Create(18f, FontStyle.Bold), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = Color.FromArgb(0, 127, 196), Cursor = Cursors.Hand };
            btnAddPhone.FlatAppearance.BorderColor = Color.FromArgb(124, 185, 224);
            btnAddPhone.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "AddPhone")) return; RunAction(delegate { AddPhoneToDraft(txtPhone.Text); txtPhone.Clear(); dataAcess.Presentation.NativeInputState.Focus(txtPhone); }, null); };
            txtPhone.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnAddPhone.PerformClick(); } };
            phoneEntry.Controls.Add(txtPhone, 0, 0);
            phoneEntry.Controls.Add(btnAddPhone, 1, 0);
            AddField(fields, "رقم الهاتف", phoneEntry, 1);

            var phoneList = new TableLayoutPanel { Name = "phoneList", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, RightToLeft = RightToLeft.Yes, Margin = new Padding(0) };
            phoneList.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            phoneList.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            lstPhones = new ListBox { Name = "lstPhones", AccessibleName = "أرقام الهواتف قبل الحفظ", Dock = DockStyle.Fill, IntegralHeight = false, RightToLeft = RightToLeft.No, Margin = new Padding(4, 3, 4, 3), BackColor = Color.White };
            var remove = new PetroXButton { Name = "btnRemovePhone", Text = "إزالة", AccessibleName = "إزالة رقم الهاتف المحدد", Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, Height = 38, Margin = new Padding(2, 4, 2, 4), Font = PetroXTypography.Create(10f, FontStyle.Bold) };
            remove.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "RemovePhone")) return; if (lstPhones.SelectedIndex >= 0) lstPhones.Items.RemoveAt(lstPhones.SelectedIndex); };
            lstPhones.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Delete && lstPhones.SelectedIndex >= 0) { lstPhones.Items.RemoveAt(lstPhones.SelectedIndex); e.Handled = true; } };
            phoneList.Controls.Add(lstPhones, 0, 0);
            phoneList.Controls.Add(remove, 1, 0);
            AddField(fields, "أرقام الحساب", phoneList, 2);

            txtGroup = new TextBox { Name = "txtGroup", AccessibleName = "اسم مجموعة واتساب", Dock = DockStyle.Fill, MaxLength = 200, Margin = new Padding(4, 7, 4, 6) };
            AddField(fields, "مجموعة واتساب", txtGroup, 3);

            var options = new TableLayoutPanel { Name = "notificationOptions", Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1, RightToLeft = RightToLeft.Yes, Margin = new Padding(0, 4, 0, 4) };
            foreach (float width in new[] { 17f, 19f, 23f, 23f, 18f }) options.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
            chkSms = CreateOption("chkSms", "إشعارات SMS");
            chkWhatsApp = CreateOption("chkWhatsApp", "إشعارات واتساب");
            chkImage = CreateOption("chkImage", "إرسال صورة المستند");
            chkGroupOnly = CreateOption("chkGroupOnly", "إرسال إلى المجموعة فقط");
            chkBalance = CreateOption("chkBalance", "إرسال رصيد الحساب");
            var checks = new[] { chkSms, chkWhatsApp, chkImage, chkGroupOnly, chkBalance };
            for (int i = 0; i < checks.Length; i++) options.Controls.Add(checks[i], i, 0);
            chkWhatsApp.CheckedChanged += delegate { UpdateWhatsAppOptions(); };
            root.Controls.Add(options, 0, 3);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Margin = new Padding(0, 3, 0, 3), Padding = new Padding(0) };
            btnSave = CreateButton("btnSave", "حفظ", true);
            btnEdit = CreateButton("btnEdit", "تعديل", false);
            btnDelete = CreateButton("btnDelete", "حذف", false);
            btnRefresh = CreateButton("btnRefresh", "تحديث", false);
            btnClose = CreateButton("btnClose", "إغلاق", false);
            foreach (var button in new[] { btnSave, btnEdit, btnDelete, btnRefresh, btnClose }) actions.Controls.Add(button);
            btnSave.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "Add")) return; RunAction(delegate { SaveDraft(false); ReloadRecords(); ClearDraft(); }, "تم حفظ إعدادات الإشعارات."); };
            btnEdit.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "Edit")) return; RunAction(delegate { SaveDraft(true); ReloadRecords(); ClearDraft(); }, "تم تعديل إعدادات الإشعارات."); };
            btnDelete.Click += DeleteClicked;
            btnRefresh.Click += delegate { RunAction(delegate { ReloadRecords(); ClearDraft(); }, "تم تحديث السجلات."); };
            btnClose.Click += delegate { Close(); };
            root.Controls.Add(actions, 0, 4);
            root.Controls.Add(new Label { Name = "notificationRecordsCaption", Text = "السجلات المحفوظة — اختر سجلاً لاستعراضه وتعديله، أو اضغط تحديث لإدخال سجل جديد.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = PetroXTypography.Create(10.5f, FontStyle.Bold) }, 0, 5);

            gridNotifications = new DataGridView { Name = "gridNotifications", AccessibleName = "سجلات إعدادات إشعارات الحسابات", Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false, MultiSelect = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoGenerateColumns = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle, EnableHeadersVisualStyles = false, ColumnHeadersHeight = 42, ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing, RightToLeft = RightToLeft.Yes, Margin = new Padding(0, 2, 0, 3) };
            gridNotifications.DefaultCellStyle.Font = PetroXTypography.Create(10f);
            gridNotifications.DefaultCellStyle.ForeColor = PetroXBrand.Navy;
            gridNotifications.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 239, 254);
            gridNotifications.DefaultCellStyle.SelectionForeColor = PetroXBrand.Navy;
            gridNotifications.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 254);
            gridNotifications.ColumnHeadersDefaultCellStyle.BackColor = PetroXBrand.Navy;
            gridNotifications.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridNotifications.ColumnHeadersDefaultCellStyle.Font = PetroXTypography.Create(10f, FontStyle.Bold);
            gridNotifications.RowTemplate.Height = 34;
            AddTextColumn("Id", "المعرف", 70, false);
            AddTextColumn("AccountNumber", "رقم الحساب", 112, true);
            AddTextColumn("AccountName", "اسم الحساب", 175, true);
            AddTextColumn("Phones", "أرقام الهواتف", 185, true);
            AddTextColumn("Documents", "المستندات", 210, true);
            AddCheckColumn("SmsEnabled", "SMS", 62);
            AddCheckColumn("WhatsAppEnabled", "واتساب", 75);
            AddCheckColumn("SendDocumentImage", "صورة", 65);
            AddCheckColumn("GroupOnly", "مجموعة فقط", 98);
            AddCheckColumn("SendBalance", "الرصيد", 75);
            AddTextColumn("GroupName", "مجموعة واتساب", 170, true);
            gridNotifications.CellClick += delegate(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) LoadGridRecord(e.RowIndex); };
            gridNotifications.KeyUp += delegate(object sender, KeyEventArgs e) { if ((e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter) && gridNotifications.CurrentRow != null) LoadGridRecord(gridNotifications.CurrentRow.Index); };
            root.Controls.Add(gridNotifications, 0, 6);
            lblStatus = new Label { Name = "lblStatus", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = PetroXTypography.Create(10f), ForeColor = Color.FromArgb(68, 92, 113) };
            root.Controls.Add(lblStatus, 0, 7);
            ClearDraft();
            PetroXMenuLayout.Install(this, root, gridNotifications, 1000);
            dataAcess.Presentation.BranchRecordScreen.Configure(this, LoadNotificationRows, gridNotifications);
            dataAcess.Presentation.AccountDirectoryUpdates.Watch(this, () =>
            {
                binding = true;
                try
                {
                    accounts = AccountNotificationsRepository.GetPostingAccounts();
                    dataAcess.Presentation.AccountDirectoryUpdates.ReplaceChoices(cmbAccount, accounts);
                    LoadNotificationRows();
                }
                finally { binding = false; }
            });
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RunAction(delegate { ReloadRecords(); ClearDraft(); }, null);
        }

        private static CheckBox CreateOption(string name, string text)
        {
            return new CheckBox { Name = name, Text = text, AccessibleName = text, Dock = DockStyle.Fill, AutoSize = false, RightToLeft = RightToLeft.Yes, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3), Font = PetroXTypography.Create(10.5f) };
        }

        private static PetroXButton CreateButton(string name, string text, bool primary)
        {
            return new PetroXButton { Name = name, Text = text, AccessibleName = text, Primary = primary, Size = new Size(132, 44), Margin = new Padding(3, 0, 3, 0), Font = PetroXTypography.Create(12f, FontStyle.Bold) };
        }

        private static void AddField(TableLayoutPanel panel, string text, Control control, int row)
        {
            panel.Controls.Add(new Label { Name = "lbl_" + control.Name, Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, RightToLeft = RightToLeft.Yes, Font = PetroXTypography.Create(10.5f, FontStyle.Bold) }, 0, row);
            panel.Controls.Add(control, 1, row);
        }

        private void AddTextColumn(string property, string title, int width, bool visible)
        {
            gridNotifications.Columns.Add(new DataGridViewTextBoxColumn { Name = property, DataPropertyName = property, HeaderText = title, Width = width, MinimumWidth = width, Visible = visible, SortMode = DataGridViewColumnSortMode.NotSortable });
        }

        private void AddCheckColumn(string property, string title, int width)
        {
            gridNotifications.Columns.Add(new DataGridViewCheckBoxColumn { Name = property, DataPropertyName = property, HeaderText = title, Width = width, MinimumWidth = width, SortMode = DataGridViewColumnSortMode.NotSortable });
        }

        private void UpdateWhatsAppOptions()
        {
            bool enabled = chkWhatsApp.Checked;
            if (!enabled) { chkImage.Checked = false; chkGroupOnly.Checked = false; }
            chkImage.Enabled = enabled;
            chkGroupOnly.Enabled = enabled;
        }

        private void DocumentsItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (binding || e.NewValue != CheckState.Checked) return;
            binding = true;
            try
            {
                if (e.Index == 0)
                {
                    for (int i = 1; i < lstDocuments.Items.Count; i++) lstDocuments.SetItemChecked(i, false);
                }
                else lstDocuments.SetItemChecked(0, false);
            }
            finally { binding = false; }
        }

        public void ReloadRecords()
        {
            using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
            AccountNotificationsRepository.EnsureSchema();
            binding = true;
            try
            {
                accounts = AccountNotificationsRepository.GetPostingAccounts();
                cmbAccount.DisplayMember = "DisplayName";
                cmbAccount.ValueMember = "id";
                cmbAccount.DataSource = accounts.DefaultView;
                cmbAccount.SelectedIndex = -1;
                LoadNotificationRows();
            }
            finally { binding = false; }
        }

        private void LoadNotificationRows()
        {
            using (dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true))
                records = AccountNotificationsRepository.GetAll();
            var table = new DataTable();
            table.Columns.Add("Id", typeof(long));
            foreach (string column in new[] { "AccountNumber", "AccountName", "Phones", "Documents", "GroupName", "BranchName" })
                table.Columns.Add(column, typeof(string));
            foreach (string column in new[] { "SmsEnabled", "WhatsAppEnabled", "SendDocumentImage", "GroupOnly", "SendBalance" })
                table.Columns.Add(column, typeof(bool));
            foreach (var record in records)
            {
                var row = table.NewRow();
                row["Id"] = record.Id;
                row["AccountNumber"] = record.AccountNumber ?? "";
                row["AccountName"] = record.AccountName ?? "";
                row["Phones"] = "\u200E" + string.Join("، \u200E", record.PhoneNumbers ?? new List<string>());
                row["Documents"] = record.AllDocuments ? "كافة المستندات" : string.Join("، ", (record.DocumentTypes ?? new List<string>()).Select(DocumentLabel));
                row["GroupName"] = record.GroupName ?? "";
                row["SmsEnabled"] = record.SmsEnabled;
                row["WhatsAppEnabled"] = record.WhatsAppEnabled;
                row["SendDocumentImage"] = record.SendDocumentImage;
                row["GroupOnly"] = record.GroupOnly;
                row["SendBalance"] = record.SendBalance;
                row["BranchName"] = record.BranchName;
                table.Rows.Add(row);
            }
            gridNotifications.DataSource = table;
            gridNotifications.ClearSelection();
            gridNotifications.CurrentCell = null;
            lblStatus.Text = "عدد السجلات المحفوظة: " + records.Count.ToString(CultureInfo.CurrentCulture);
        }

        private static string DocumentLabel(string value)
        {
            var choice = AccountNotificationsRepository.DocumentChoices.FirstOrDefault(x => x.Value == value);
            return choice == null ? value : choice.Label;
        }

        public void ClearDraft()
        {
            using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
            binding = true;
            try
            {
                selectedId = 0;
                cmbAccount.SelectedIndex = -1;
                cmbAccount.Text = "";
                txtPhone.Clear();
                lstPhones.Items.Clear();
                txtGroup.Clear();
                for (int i = 0; i < lstDocuments.Items.Count; i++) lstDocuments.SetItemChecked(i, false);
                chkSms.Checked = false;
                chkWhatsApp.Checked = false;
                chkImage.Checked = false;
                chkGroupOnly.Checked = false;
                chkBalance.Checked = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                gridNotifications.ClearSelection();
            }
            finally { binding = false; }
            UpdateWhatsAppOptions();
        }

        public void AddPhoneToDraft(string phone)
        {
            string normalized = AccountNotificationsRepository.NormalizePhone(phone);
            if (string.IsNullOrEmpty(normalized)) throw new ArgumentException("أدخل رقم الهاتف أولاً.");
            foreach (object item in lstPhones.Items)
                if (AccountNotificationsRepository.NormalizePhone(Convert.ToString(item, CultureInfo.InvariantCulture)).TrimStart('+') == normalized.TrimStart('+'))
                    throw new InvalidOperationException("رقم الهاتف موجود بالفعل في القائمة.");
            lstPhones.Items.Add(normalized);
        }

        public AccountNotificationSettings ReadDraft()
        {
            if (accounts == null) throw new InvalidOperationException("لم يتم تحميل الحسابات. اضغط تحديث ثم حاول مجدداً.");
            var account = cmbAccount.SelectedItem as DataRowView;
            if (account == null || cmbAccount.SelectedValue == null || cmbAccount.SelectedValue == DBNull.Value || cmbAccount.Text != Convert.ToString(account["DisplayName"], CultureInfo.CurrentCulture))
                throw new InvalidOperationException("اختر حساباً فرعياً من نتائج البحث.");
            if (!string.IsNullOrWhiteSpace(txtPhone.Text)) throw new InvalidOperationException("اضغط + لإضافة رقم الهاتف المكتوب إلى القائمة قبل الحفظ.");
            var result = new AccountNotificationSettings
            {
                Id = selectedId,
                AccountId = Convert.ToInt64(cmbAccount.SelectedValue, CultureInfo.InvariantCulture),
                AccountNumber = Convert.ToString(account["accountNumber"], CultureInfo.InvariantCulture),
                AccountName = Convert.ToString(account["accountName"], CultureInfo.CurrentCulture),
                GroupName = txtGroup.Text.Trim(),
                PhoneNumbers = lstPhones.Items.Cast<object>().Select(x => Convert.ToString(x, CultureInfo.InvariantCulture)).ToList(),
                AllDocuments = lstDocuments.GetItemChecked(0),
                DocumentTypes = new List<string>(),
                SmsEnabled = chkSms.Checked,
                WhatsAppEnabled = chkWhatsApp.Checked,
                SendDocumentImage = chkWhatsApp.Checked && chkImage.Checked,
                GroupOnly = chkWhatsApp.Checked && chkGroupOnly.Checked,
                SendBalance = chkBalance.Checked
            };
            for (int i = 1; i < lstDocuments.Items.Count; i++)
            {
                var choice = lstDocuments.Items[i] as NotificationDocumentChoice;
                if (lstDocuments.GetItemChecked(i) && choice != null) result.DocumentTypes.Add(choice.Value);
            }
            AccountNotificationsRepository.Validate(result);
            return result;
        }

        public long SaveDraft(bool editing)
        {
            if (editing && selectedId == 0) throw new InvalidOperationException("اختر السجل المطلوب تعديله من الجدول أولاً.");
            var draft = ReadDraft();
            draft.Id = editing ? selectedId : 0;
            return AccountNotificationsRepository.Save(draft);
        }

        public void LoadDraft(AccountNotificationSettings record)
        {
            if (record == null) throw new ArgumentNullException("record");
            binding = true;
            try
            {
                selectedId = record.Id;
                cmbAccount.SelectedValue = record.AccountId;
                txtPhone.Clear();
                lstPhones.Items.Clear();
                foreach (string phone in record.PhoneNumbers ?? new List<string>()) lstPhones.Items.Add(phone);
                txtGroup.Text = record.GroupName ?? "";
                lstDocuments.SetItemChecked(0, record.AllDocuments);
                for (int i = 1; i < lstDocuments.Items.Count; i++)
                {
                    var choice = lstDocuments.Items[i] as NotificationDocumentChoice;
                    lstDocuments.SetItemChecked(i, !record.AllDocuments && choice != null && record.DocumentTypes != null && record.DocumentTypes.Contains(choice.Value));
                }
                chkSms.Checked = record.SmsEnabled;
                chkWhatsApp.Checked = record.WhatsAppEnabled;
                chkImage.Checked = record.WhatsAppEnabled && record.SendDocumentImage;
                chkGroupOnly.Checked = record.WhatsAppEnabled && record.GroupOnly;
                chkBalance.Checked = record.SendBalance;
                btnEdit.Enabled = selectedId > 0;
                btnDelete.Enabled = selectedId > 0;
                lblStatus.Text = "السجل المحدد: " + record.Id.ToString(CultureInfo.CurrentCulture) + " — " + (record.AccountName ?? "");
            }
            finally { binding = false; }
            UpdateWhatsAppOptions();
        }

        private void LoadGridRecord(int rowIndex)
        {
            if (binding || rowIndex < 0 || rowIndex >= gridNotifications.Rows.Count) return;
            long id = Convert.ToInt64(gridNotifications.Rows[rowIndex].Cells["Id"].Value, CultureInfo.InvariantCulture);
            RunAction(delegate { LoadDraft(AccountNotificationsRepository.Get(id)); }, null);
        }

        private void DeleteClicked(object sender, EventArgs e)
        {
            if (!dataAcess.BranchPermissions.Check(this, "Delete")) return;
            if (selectedId == 0) { ShowError(new InvalidOperationException("اختر السجل المطلوب حذفه من الجدول أولاً.")); return; }
            if (MessageBox.Show(this, "هل تريد حذف إعدادات الإشعارات المحددة؟", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign) != DialogResult.Yes) return;
            RunAction(delegate { AccountNotificationsRepository.Delete(selectedId); ReloadRecords(); ClearDraft(); }, "تم حذف إعدادات الإشعارات.");
        }

        private void RunAction(Action action, string success)
        {
            try
            {
                UseWaitCursor = true;
                action();
                if (!string.IsNullOrEmpty(success)) { lblStatus.Text = success; lblStatus.ForeColor = Color.FromArgb(24, 116, 78); }
            }
            catch (Exception ex) { ShowError(ex); }
            finally { UseWaitCursor = false; }
        }

        private void ShowError(Exception error)
        {
            lblStatus.Text = error.Message;
            lblStatus.ForeColor = Color.FromArgb(170, 44, 44);
            MessageBox.Show(this, error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}
