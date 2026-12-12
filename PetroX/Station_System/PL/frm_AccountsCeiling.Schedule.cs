using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using dataAcess;
using dataAcess.Presentation;

namespace Station_System.PL
{
    public partial class frm_AccountsCeiling
    {
        private ComboBox cmbCeilingType;
        private TextBox txtReductionAmount, txtReductionDays;
        private DateTimePicker dtpReductionStart;

        private AccountCeilingRecord selectedRecord;
        private bool loadingRecords, loadingEntry;
        private string lastReductionText = "";
        private const string ExcessReduction = "مبلغ التقليص يجب ألا يتجاوز مبلغ التسقيف.";

        private void InitializeCeilingFields()
        {
            void Field(Control input, string caption, int tabIndex)
            {
                input.TabIndex = tabIndex;
                var label = new Label { Name = "lbl" + input.Name, Text = caption };
                RecordFormLayout.AddEntryField(groupBox3, input, label);
            }
            cmbCeilingType = new ComboBox { Name = "cmbCeilingType", DropDownStyle = ComboBoxStyle.DropDownList };
            txtReductionAmount = new TextBox { Name = "txtReductionAmount", TextAlign = HorizontalAlignment.Center };
            txtReductionDays = new TextBox { Name = "txtReductionDays", TextAlign = HorizontalAlignment.Center, MaxLength = 10 };
            dtpReductionStart = new DateTimePicker
            {
                Name = "dtpReductionStart", Format = DateTimePickerFormat.Custom, CustomFormat = " ",
                MinDate = dataTypes.LegacyDatePickerMinimum
            };
            cmbCeilingType.Items.AddRange(new object[] { AccountCeilingStore.FixedType, AccountCeilingStore.AutomaticType });
            Field(cmbCeilingType, "نوع التسقيف", 3);
            Field(txtReductionAmount, "مبلغ التقليص", 4);
            Field(txtReductionDays, "عدد أيام التقليص", 5);
            Field(dtpReductionStart, "تاريخ البدء", 6);
            txt_notes.TabIndex = 7;
            cmbCeilingType.SelectedIndexChanged += (s, e) => { if (!loadingEntry) UpdateReductionEditors(); };
            txtReductionAmount.TextChanged += ReductionAmountChanged;
            txtReductionAmount.KeyPress += txt_amount_KeyPress;
            txtReductionDays.KeyPress += (s, e) => e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            NativeAmountEditors.Attach(txt_Amount, "مبلغ التسقيف");
            NativeAmountEditors.Attach(txtReductionAmount, "مبلغ التقليص");
            cmbCeilingType.SelectedIndex = 0;

            var bulk = new Button
            {
                Name = "btnBulkAccounts", Text = "انزال الحسابات", TabIndex = button5.TabIndex,
                UseVisualStyleBackColor = true, Size = button1.Size
            };
            button5.TabIndex++;
            bulk.Click += (s, e) =>
            {
                try
                {
                    using var dialog = new AccountCeilingBulkDialog(CanUse(btn_add), CanUse(btn_update), CanUse(btn_delete));
                    if (dialog.ShowDialog(this) == DialogResult.OK) refresh();
                }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, bulk.Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            groupBox5.Controls.Add(bulk);
            PetroXIcons.ApplyButton(bulk);

            dgv_currency.AutoGenerateColumns = false;
            dgv_currency.ReadOnly = true;
            dgv_currency.AllowUserToAddRows = false;
            void Column(string property, string caption, int weight, string format = "")
            {
                dgv_currency.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = property, DataPropertyName = property, HeaderText = caption,
                    FillWeight = weight, MinimumWidth = 48, DefaultCellStyle = { Format = format }
                });
            }
            Column("Id", "رقم", 45);
            Column("AccountName", "الحساب", 150);
            Column("Amount", "مبلغ التسقيف", 95);
            Column("CeilingType", "نوع التسقيف", 95);
            Column("ReductionAmount", "مبلغ التقليص", 95);
            Column("ReductionDays", "عدد أيام التقليص", 90);
            Column("StartDate", "تاريخ البدء", 90, "dd/MM/yyyy");
            Column("Notes", "ملاحظات", 150);
            Column("UserName", "المستخدم", 80);
            Column("EnterTime", "وقت الإدخال", 100);
        }

        private bool CanUse(Button button) => !applayPermissions.IsMenuRestricted(Name, button.Name) &&
            Convert.ToString(button.Tag).IndexOf("false", StringComparison.OrdinalIgnoreCase) < 0;

        private void LoadRecords(bool keepEntry)
        {
            using var scope = BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true);
            var records = AccountCeilingStore.LoadRecords();
            loadingRecords = true;
            try
            {
                dgv_currency.DataSource = records;
                dgv_currency.ClearSelection();
                dgv_currency.CurrentCell = null;
                if (!keepEntry || selectedRecord == null) return;
                var row = dgv_currency.Rows.Cast<DataGridViewRow>().FirstOrDefault(r =>
                    r.DataBoundItem is DataRowView view && Convert.ToInt64(view["Id"]) == selectedRecord.Id);
                if (row == null)
                {
                    selectedRecord = null;
                    btn_delete.Enabled = btn_update.Enabled = false;
                    return;
                }
                dgv_currency.CurrentCell = row.Cells["AccountName"];
                row.Selected = true;
            }
            finally { loadingRecords = false; }
        }

        private void ReloadAccountRecords()
        {
            if (dgv_currency.DataSource != null) LoadRecords(true);
        }

        private void ClearEntry()
        {
            selectedRecord = null;
            cmb_Accounts.SelectedIndex = -1;
            cmb_Accounts.Text = "";
            cmbCeilingType.SelectedIndex = 0;
            txt_Amount.Clear();
            txt_notes.Clear();
            btn_delete.Enabled = btn_update.Enabled = false;
        }

        private void SelectRecord(DataGridViewRow row)
        {
            if (loadingRecords || !(row?.DataBoundItem is DataRowView view)) return;
            var record = AccountCeilingStore.FromRow(view.Row);
            if (selectedRecord?.Id == record.Id) return;
            loadingEntry = true;
            try
            {
                selectedRecord = record;
                cmb_Accounts.SelectedValue = record.AccountId;
                txt_Amount.Text = MoneyText.Format(record.Amount);
                cmbCeilingType.SelectedIndex = record.Automatic ? 1 : 0;
                txtReductionAmount.Text = record.ReductionAmount.HasValue ? MoneyText.Format(record.ReductionAmount.Value) : "";
                lastReductionText = txtReductionAmount.Text;
                txtReductionDays.Text = record.ReductionDays?.ToString(CultureInfo.CurrentCulture) ?? "";
                dtpReductionStart.Value = record.StartDate ?? DateTime.Today;
                txt_notes.Text = record.Notes;
                btn_delete.Enabled = btn_update.Enabled = true;
            }
            finally { loadingEntry = false; }
            UpdateReductionEditors();
        }

        private void UpdateReductionEditors()
        {
            bool automatic = cmbCeilingType.SelectedIndex == 1;
            if (!automatic)
            {
                lastReductionText = "";
                txtReductionAmount.Clear();
                txtReductionDays.Clear();
                dtpReductionStart.Value = DateTime.Today;
            }
            txtReductionAmount.Enabled = automatic && MoneyText.TryParse(txt_Amount.Text, out decimal ceiling) && ceiling > 0;
            txtReductionDays.Enabled = dtpReductionStart.Enabled = automatic;
            dtpReductionStart.CustomFormat = automatic ? "dd/MM/yyyy" : " ";
        }

        private void ReductionAmountChanged(object sender, EventArgs e)
        {
            if (loadingEntry) return;
            string text = txtReductionAmount.Text;
            if (text.Length == 0 || text == "." || text == "٫" || text == CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator ||
                MoneyText.TryParse(text, out decimal amount) && amount >= 0 &&
                MoneyText.TryParse(txt_Amount.Text, out decimal ceiling) && amount <= ceiling)
            {
                lastReductionText = text;
                return;
            }
            int caret = txtReductionAmount.SelectionStart;
            loadingEntry = true;
            try
            {
                txtReductionAmount.Text = lastReductionText;
                txtReductionAmount.SelectionStart = Math.Max(0, Math.Min(caret - 1, lastReductionText.Length));
            }
            finally { loadingEntry = false; }
            if (txtReductionAmount.Focused)
            {
                ballon.SetBalloonCaption(txtReductionAmount, "مبلغ التقليص");
                ballon.SetBalloonText(txtReductionAmount, ExcessReduction);
                ballon.ShowBalloon(txtReductionAmount);
            }
        }

        private int SaveCeiling(long? recordId)
        {
            if (cmb_Accounts.SelectedIndex < 0 || !MoneyText.TryParse(txt_Amount.Text, out decimal amount) || amount < 0)
                throw new InvalidOperationException("يجب اختيار الحساب وإدخال مبلغ تسقيف صحيح.");
            var original = recordId.HasValue ? selectedRecord : null;
            if (recordId.HasValue && original?.Id != recordId.Value)
                throw new InvalidOperationException("يجب اختيار سجل التسقيف المراد تعديله.");
            var edited = new AccountCeilingRecord
            {
                AccountId = Convert.ToInt64(cmb_Accounts.SelectedValue), Amount = amount,
                Automatic = cmbCeilingType.SelectedIndex == 1, Notes = txt_notes.Text
            };
            if (edited.Automatic)
            {
                if (!MoneyText.TryParse(txtReductionAmount.Text, out decimal reduction) || reduction <= 0)
                    throw new InvalidOperationException("أدخل مبلغ تقليص أكبر من صفر.");
                if (!int.TryParse(NumberBox.Normalize(txtReductionDays.Text), NumberStyles.None, CultureInfo.InvariantCulture, out int days) || days < 1)
                    throw new InvalidOperationException("أدخل عدداً صحيحاً موجباً لأيام التقليص.");
                edited.ReductionAmount = reduction;
                edited.ReductionDays = days;
                edited.StartDate = dtpReductionStart.Value.Date;
            }
            return AccountCeilingStore.Save(original, edited, dtp_date.Value);
        }
    }
}
