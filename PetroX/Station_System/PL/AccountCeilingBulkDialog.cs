using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using dataAcess;
using dataAcess.Presentation;
using DevComponents.DotNetBar.Controls;
using DevComponents.Editors;

namespace Station_System.PL
{
    internal sealed class AccountCeilingBulkDialog : Form
    {
        private const int Account = 0, Amount = 1, Fixed = 2, Reduction = 3, Days = 4, Start = 5, Notes = 6, Remove = 7;
        private readonly bool canAdd, canEdit, canDelete;
        private readonly IDictionary<long, AccountCeilingRecord> originals;
        private readonly Dictionary<long, DataGridViewRow> selected = new Dictionary<long, DataGridViewRow>();
        private readonly HashSet<long> changed = new HashSet<long>();
        private readonly HashSet<long> removed = new HashSet<long>();
        private readonly TreeView tree;
        private readonly Dictionary<long, TreeNode> accountNodes = new Dictionary<long, TreeNode>();
        private readonly RecordLedger grid;
        private readonly PetroXButton save;
        private readonly Label status;
        private readonly ImageList treeIcons;
        private readonly Bitmap removeIcon, disabledRemoveIcon;
        private DataGridViewRow pressedRemoveRow;
        private bool updating;

        internal AccountCeilingBulkDialog(bool canAdd, bool canEdit, bool canDelete)
            : this(canAdd, canEdit, canDelete, LoadAccounts(), AccountCeilingStore.LoadForBulk()) { }

        private AccountCeilingBulkDialog(bool canAdd, bool canEdit, bool canDelete, DataTable accounts,
            IDictionary<long, AccountCeilingRecord> originals)
        {
            this.canAdd = canAdd;
            this.canEdit = canEdit;
            this.canDelete = canDelete;
            this.originals = originals;
            Text = "إنزال الحسابات";
            Name = "accountCeilingBulkDialog";
            Font = PetroXTypography.Create(10f);
            Icon = PetroXBrand.Icon;
            BackColor = Color.FromArgb(239, 245, 253);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            ShowInTaskbar = false;

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(6)
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var resources = new ComponentResourceManager(typeof(frm_accounts));
            treeIcons = new ImageList { ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream") };
            tree = new TreeView
            {
                Name = "ceilingAccountsTree", Dock = DockStyle.Fill, CheckBoxes = true, RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true, Font = new Font("Tahoma", 9f), FullRowSelect = true, HotTracking = true,
                HideSelection = false, BackColor = Color.White, ImageList = treeIcons, Indent = 19, ItemHeight = 22
            };
            PopulateTree(accounts);
            grid = new RecordLedger("ceilingAccountsGrid", this)
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.CellSelect, EditMode = DataGridViewEditMode.EditOnEnter,
                ColumnHeadersHeight = 32, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders
            };
            int iconSize = Math.Max(16, 20 * grid.DeviceDpi / 96);
            removeIcon = PetroXIcons.Create("delete", iconSize, Color.Firebrick);
            if (!canDelete) disabledRemoveIcon = PetroXIcons.Create("delete", iconSize, SystemColors.GrayText);
            AddColumns();
            status = new Label { Name = "ceilingChanges", AutoSize = true, Dock = DockStyle.Fill, UseMnemonic = false };
            save = new PetroXButton { Name = "saveCeilings", Text = "حفظ", IconKind = "save",
                Primary = true, Enabled = false, Size = new Size(100, 35) };
            var close = new PetroXButton { Name = "closeCeilings", Text = "إغلاق", IconKind = "exit",
                DialogResult = DialogResult.Cancel, CausesValidation = false, Size = save.Size };
            var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
            actions.Controls.AddRange(new Control[] { save, close });
            body.Controls.Add(tree, 0, 0);
            body.Controls.Add(grid, 0, 1);
            body.Controls.Add(status, 0, 2);
            body.Controls.Add(actions, 0, 3);
            Controls.Add(body);
            CancelButton = close;

            tree.BeforeCheck += (s, e) => { if (!updating && grid.IsCurrentCellInEditMode && !grid.EndEdit()) e.Cancel = true; };
            tree.AfterCheck += CheckAccounts;
            grid.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (grid.IsCurrentCellDirty && grid.CurrentCell is DataGridViewCheckBoxCell)
                    grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            grid.CellValueChanged += CellChanged;
            grid.CellContentClick += (s, e) =>
            {
                if (e.ColumnIndex == Remove && e.RowIndex >= 0) RemoveAccount(grid.Rows[e.RowIndex]);
            };
            grid.CellMouseDown += (s, e) => pressedRemoveRow = RemoveRowAt(e);
            grid.CellMouseUp += (s, e) =>
            {
                var pressed = pressedRemoveRow;
                pressedRemoveRow = null;
                // A rejected cell edit keeps focus and suppresses the grid's normal content click.
                if (pressed != null && grid.IsCurrentCellInEditMode && grid.CurrentCell.ColumnIndex != Remove &&
                    pressed == RemoveRowAt(e)) RemoveAccount(pressed);
            };
            grid.CellEndEdit += (s, e) =>
            {
                if (!updating && e.RowIndex >= 0) TrackChange(grid.Rows[e.RowIndex]);
            };
            grid.EditingControlShowing += ShowEditor;
            grid.CellValidating += ValidateCell;
            grid.DataError += (s, e) => { ShowError("تعذر إدخال قيمة الحقل. " + e.Exception?.Message); e.ThrowException = false; };
            save.Click += SaveChanges;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            var area = Screen.FromControl(Owner ?? this).WorkingArea;
            Size = new Size((int)Math.Round(area.Width * .4), (int)Math.Round(area.Height * .75));
            if (Owner != null) CenterToParent(); else CenterToScreen();
            Location = new Point(Math.Max(area.Left, Math.Min(Left, area.Right - Width)),
                Math.Max(area.Top, Math.Min(Top, area.Bottom - Height)));
        }

        private static DataTable LoadAccounts()
        {
            string query = "SELECT * FROM dbo.tblAccounts";
            if (BranchDatabase.IsInstalled)
                query += " WHERE BranchID IN (1," + clsSettings.BranchID.ToString(CultureInfo.InvariantCulture) + ")";
            var accounts = ReferenceData.Read(ReferenceKind.Accounts, query + " ORDER BY FatherNumber, AccountNumber, ID");
            if (accounts.Columns.Contains("error")) throw new InvalidOperationException(Convert.ToString(accounts.Rows[0][0]));
            return ReferenceData.VisibleAccountTree(accounts);
        }

        private static string TextOf(DataRow row, string column) => Convert.ToString(row[column]).Trim();

        private void PopulateTree(DataTable accounts)
        {
            var root = new TreeNode("شجرة الحسابات") { Name = "0", ImageIndex = 0, SelectedImageIndex = 0 };
            tree.Nodes.Add(root);
            var rows = accounts.AsEnumerable().Where(r => !r.IsNull("FatherNumber") &&
                TextOf(r, "AccountNumber") != "0" && TextOf(r, "AccountNumber").Length > 0).ToList();
            var byNumber = rows.ToLookup(r => TextOf(r, "AccountNumber"), StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in rows)
            {
                long id = Convert.ToInt64(row["ID"]);
                int icon = TextOf(row, "AccountType") == "فرعي" ? 1 : 0;
                accountNodes[id] = new TreeNode(TextOf(row, "AccountName") + "(" + TextOf(row, "AccountNumber") + ")")
                {
                    Name = id.ToString(CultureInfo.InvariantCulture), Tag = row, ImageIndex = icon, SelectedImageIndex = icon
                };
            }
            foreach (DataRow row in rows)
            {
                var node = accountNodes[Convert.ToInt64(row["ID"])];
                var candidates = byNumber[TextOf(row, "FatherNumber")];
                DataRow parent = null;
                if (accounts.Columns.Contains("FatherID") && !row.IsNull("FatherID"))
                    parent = candidates.FirstOrDefault(r => Convert.ToInt64(r["ID"]) == Convert.ToInt64(row["FatherID"]));
                if (parent == null && accounts.Columns.Contains("BranchID"))
                    parent = candidates.FirstOrDefault(r => Equals(r["BranchID"], row["BranchID"]));
                parent = parent ?? candidates.FirstOrDefault();
                var parentNode = parent == null ? root : accountNodes[Convert.ToInt64(parent["ID"])];
                for (var ancestor = parentNode; ancestor != null; ancestor = ancestor.Parent)
                    if (ancestor == node) { parentNode = root; break; }
                parentNode.Nodes.Add(node);
            }
            root.Expand();
        }

        private void AddColumns()
        {
            DataGridViewTextBoxColumn TextColumn(string name, string caption, int width) =>
                new DataGridViewTextBoxColumn { Name = name, HeaderText = caption, MinimumWidth = width,
                    FillWeight = width, SortMode = DataGridViewColumnSortMode.NotSortable };
            var start = new DataGridViewDateTimeInputColumn
            {
                Name = "StartDate", HeaderText = "تاريخ بدء التقليص", AllowEmptyState = true, DefaultInputValues = false,
                Format = eDateTimePickerFormat.Custom, CustomFormat = BusinessDate.DisplayFormat,
                DisplayControlForCurrentCellOnly = true, FillWeight = 120, SortMode = DataGridViewColumnSortMode.NotSortable
            };
            start.ButtonDropDown.Visible = true;
            grid.Columns.AddRange(TextColumn("Account", "اسم الحساب", 140), TextColumn("Amount", "مبلغ التسقيف", 104),
                new DataGridViewCheckBoxColumn { Name = "Fixed", HeaderText = "سقف دائم", FillWeight = 80,
                    SortMode = DataGridViewColumnSortMode.NotSortable },
                TextColumn("Reduction", "مبلغ التقليص", 104), TextColumn("Days", "عدد أيام التقليص", 100),
                start, TextColumn("Notes", "ملاحظات", 130),
                new DataGridViewImageColumn
                {
                    Name = "RemoveCeiling", HeaderText = "إزالة", Image = removeIcon,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader, ReadOnly = true,
                    Description = "إزالة سجل التسقيف", SortMode = DataGridViewColumnSortMode.NotSortable
                });
            grid.Columns[Remove].DisplayIndex = 1;
            grid.Columns[Account].ReadOnly = true;
            grid.Columns[Start].DefaultCellStyle.Format = BusinessDate.DisplayFormat;
            grid.Columns[Start].DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
            grid.Columns[Notes].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            // Keep every heading legible on the narrow dialog. The grid scrolls horizontally.
            int[] widths = { 140, 104, 82, 104, 102, 125, 130 };
            for (int i = 0; i < widths.Length; i++)
                grid.Columns[i].MinimumWidth = Math.Max(grid.Columns[i].MinimumWidth, widths[i] * grid.DeviceDpi / 96);
        }

        private void CheckAccounts(object sender, TreeViewEventArgs e)
        {
            if (updating) return;
            ApplyCheck(e.Node, e.Node.Checked);
            UpdateStatus();
        }

        private void ApplyCheck(TreeNode node, bool value)
        {
            updating = true;
            tree.BeginUpdate();
            grid.SuspendLayout();
            try
            {
                SetChecked(node, value);
                for (var ancestor = node.Parent; ancestor != null; ancestor = ancestor.Parent)
                    ancestor.Checked = ancestor.Nodes.Cast<TreeNode>().All(child => child.Checked);
            }
            finally
            {
                grid.ResumeLayout();
                tree.EndUpdate();
                updating = false;
            }
        }

        private void SetChecked(TreeNode node, bool value)
        {
            node.Checked = value;
            foreach (TreeNode child in node.Nodes) SetChecked(child, value);
            if (node.Nodes.Count != 0 || !(node.Tag is DataRow account) || TextOf(account, "AccountType") != "فرعي") return;
            long id = Convert.ToInt64(account["ID"]);
            if (!value)
            {
                if (!selected.TryGetValue(id, out var oldRow)) return;
                selected.Remove(id);
                changed.Remove(id);
                grid.Rows.Remove(oldRow);
                return;
            }
            if (selected.ContainsKey(id)) return;
            originals.TryGetValue(id, out var original);
            removed.Remove(id);
            var row = grid.Rows[grid.Rows.Add(TextOf(account, "AccountName"), original?.Amount,
                original?.Automatic != true, original?.ReductionAmount, original?.ReductionDays,
                original?.StartDate, original?.Notes)];
            row.Tag = id;
            selected.Add(id, row);
            var removeCell = row.Cells[Remove];
            removeCell.ToolTipText = "إزالة السجل من الجدول";
            if (original != null && !canDelete)
            {
                removeCell.Value = disabledRemoveIcon;
                removeCell.ToolTipText = "لا تملك صلاحية حذف سجل التسقيف.";
            }
            SetEditableCells(row);
        }

        private DataGridViewRow RemoveRowAt(DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.ColumnIndex != Remove || e.RowIndex < 0 || e.RowIndex >= grid.RowCount) return null;
            var row = grid.Rows[e.RowIndex];
            return row.Cells[Remove].ContentBounds.Contains(e.Location) ? row : null;
        }

        private void RemoveAccount(DataGridViewRow row)
        {
            long id = (long)row.Tag;
            bool saved = originals.ContainsKey(id);
            if (saved && (!canDelete || !dataAcess.BranchPermissions.Check("frm_AccountsCeiling", "Delete") || !Confirm("هل تريد إزالة سجل التسقيف للحساب «" + row.Cells[Account].Value +
                "» من الجدول؟\nسيُحذف السجل من قاعدة البيانات عند تأكيد الحفظ."))) return;

            if (grid.IsCurrentCellInEditMode && grid.CurrentRow == row) grid.CancelEdit();
            ApplyCheck(accountNodes[id], false);
            if (saved) removed.Add(id);
            UpdateStatus();
        }

        private bool Confirm(string message) =>
            MessageBox.Show(this, message, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading) == DialogResult.Yes;

        private static decimal? Money(object value) =>
            MoneyText.TryParse(Convert.ToString(value), out decimal amount) ? amount : (decimal?)null;

        private void SetEditableCells(DataGridViewRow row)
        {
            var id = (long)row.Tag;
            originals.TryGetValue(id, out var original);
            bool editable = original == null ? canAdd : canEdit;
            bool positive = Money(row.Cells[Amount].Value) > 0;
            bool isFixed = !Equals(row.Cells[Fixed].Value, false);
            bool schedule = editable && positive && !isFixed;
            SetEditable(row.Cells[Amount], editable);
            SetEditable(row.Cells[Fixed], editable && (positive || original?.Automatic == true));
            SetEditable(row.Cells[Reduction], schedule);
            SetEditable(row.Cells[Days], schedule);
            SetEditable(row.Cells[Start], schedule);
            SetEditable(row.Cells[Notes], editable && (positive || original != null));
        }

        private static void SetEditable(DataGridViewCell cell, bool editable)
        {
            cell.ReadOnly = !editable;
            cell.Style.BackColor = editable ? Color.Empty : Color.FromArgb(227, 232, 238);
            cell.Style.SelectionBackColor = editable ? Color.Empty : Color.FromArgb(210, 218, 228);
        }

        private void CellChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (updating || e.RowIndex < 0 || !(grid.Rows[e.RowIndex].Tag is long id)) return;
            var row = grid.Rows[e.RowIndex];
            updating = true;
            try
            {
                decimal? amount = Money(row.Cells[Amount].Value);
                bool exhausted = originals.TryGetValue(id, out var original) && original.Automatic && original.Amount == 0 && amount == 0;
                if (e.ColumnIndex == Amount && !(amount > 0) && !exhausted)
                {
                    row.Cells[Fixed].Value = true;
                    if (original == null) row.Cells[Notes].Value = null;
                }
                if (Equals(row.Cells[Fixed].Value, true))
                    foreach (int column in new[] { Reduction, Days, Start }) row.Cells[column].Value = null;
                SetEditableCells(row);
            }
            finally { updating = false; }
            TrackChange(row);
        }

        private void ShowEditor(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewDateTimeInputEditingControl calendar)
            {
                calendar.ValueChanged -= CalendarChanged;
                calendar.ValueChanged += CalendarChanged;
            }
            if (!(e.Control is TextBox editor)) return;
            editor.TextChanged -= EditorTextChanged;
            editor.TextChanged += EditorTextChanged;
            NativeAmountHint.Attach(editor, null, () => grid.CurrentCell?.ColumnIndex == Amount || grid.CurrentCell?.ColumnIndex == Reduction);
        }

        private void EditorTextChanged(object sender, EventArgs e)
        {
            if (updating || !grid.IsCurrentCellInEditMode || !(grid.CurrentRow?.Tag is long)) return;
            TrackChange(grid.CurrentRow, grid.CurrentCell.ColumnIndex, ((TextBox)sender).Text);
        }

        private void CalendarChanged(object sender, EventArgs e)
        {
            if (updating || !grid.IsCurrentCellInEditMode || grid.CurrentCell?.ColumnIndex != Start) return;
            TrackChange(grid.CurrentRow, Start, ((DataGridViewDateTimeInputEditingControl)sender).ValueObject);
        }

        private void ValidateCell(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (updating || !grid.IsCurrentCellDirty || e.RowIndex < 0) return;
            var row = grid.Rows[e.RowIndex];
            string value = Convert.ToString(e.FormattedValue).Trim();
            string error = null;
            if (value.Length > 0 && (e.ColumnIndex == Amount || e.ColumnIndex == Reduction))
            {
                decimal? number = Money(value);
                if (!number.HasValue || number < 0) error = "أدخل مبلغاً صالحاً.";
                else if (e.ColumnIndex == Reduction && (number == 0 || number > Money(row.Cells[Amount].Value)))
                    error = "مبلغ التقليص يجب أن يكون أكبر من صفر ولا يتجاوز مبلغ التسقيف.";
            }
            if (value.Length > 0 && e.ColumnIndex == Days && !PositiveDays(value, out _))
                error = "أدخل عدداً صحيحاً موجباً لأيام التقليص.";
            e.Cancel = error != null;
            row.Cells[e.ColumnIndex].ErrorText = error ?? "";
            if (error != null) ShowError(error);
        }

        private static bool PositiveDays(string text, out int days) =>
            int.TryParse(NumberBox.Normalize(text), NumberStyles.None, CultureInfo.InvariantCulture, out days) && days > 0;

        private string ReadRow(DataGridViewRow row, out AccountCeilingRecord record, int editorColumn = -1, object editorValue = null)
        {
            var id = (long)row.Tag;
            object Value(int column) => column == editorColumn ? editorValue : row.Cells[column].Value;
            originals.TryGetValue(id, out var original);
            record = null;
            string amountText = Convert.ToString(Value(Amount));
            if (string.IsNullOrWhiteSpace(amountText) && original == null) return null;
            if (!MoneyText.TryParse(amountText, out var amount)) return "أدخل مبلغ تسقيف صالحاً.";
            record = original?.Copy() ?? new AccountCeilingRecord { AccountId = id };
            record.Amount = amount;
            record.Notes = Convert.ToString(Value(Notes)) ?? "";
            record.Automatic = Equals(Value(Fixed), false);
            // Opening an old negative fixed ceiling must not create a pending edit.
            if (amount < 0 && (original?.Amount != amount || record.Automatic || record.Notes != (original.Notes ?? "")))
                return "أدخل مبلغ تسقيف صالحاً.";
            record.ReductionAmount = null;
            record.ReductionDays = null;
            record.StartDate = null;
            if (!record.Automatic) return null;
            record.ReductionAmount = Money(Value(Reduction));
            if (!(record.ReductionAmount > 0)) return "أدخل مبلغ التقليص.";
            if (!PositiveDays(Convert.ToString(Value(Days)), out int days)) return "أدخل عدداً صحيحاً موجباً لأيام التقليص.";
            record.ReductionDays = days;
            if (!BusinessDate.TryRead(Value(Start), out var start)) return "حدد تاريخ بدء التقليص.";
            record.StartDate = start.Date;
            try { AccountCeilingStore.Validate(record, original); return null; }
            catch (InvalidOperationException error) { return error.Message; }
        }

        private void TrackChange(DataGridViewRow row, int editorColumn = -1, object editorValue = null)
        {
            if (!(row.Tag is long id) || !selected.ContainsKey(id)) return;
            string error = ReadRow(row, out var record, editorColumn, editorValue);
            originals.TryGetValue(id, out var before);
            bool different = record != null && (before == null || before.Amount != record.Amount || before.Automatic != record.Automatic
                || before.ReductionAmount != record.ReductionAmount || before.ReductionDays != record.ReductionDays
                || before.StartDate != record.StartDate || (before.Notes ?? "") != record.Notes);
            if (different || error != null) changed.Add(id); else changed.Remove(id);
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            save.Enabled = changed.Count + removed.Count > 0;
            status.ForeColor = PetroXBrand.Navy;
            int edits = changed.Count(originals.ContainsKey);
            status.Text = save.Enabled ? $"عند الحفظ   •   إضافة {changed.Count - edits}   •   تعديل {edits}   •   حذف {removed.Count}" : "";
        }

        private void ShowError(string message)
        {
            status.ForeColor = Color.Firebrick;
            status.Text = message;
        }

        private void SaveChanges(object sender, EventArgs e)
        {
            if (!grid.EndEdit()) return;
            var edits = removed.ToDictionary(id => id, id => (AccountCeilingRecord)null);
            foreach (long id in changed)
            {
                var row = selected[id];
                string error = ReadRow(row, out var record);
                if (error != null)
                {
                    grid.FirstDisplayedScrollingRowIndex = row.Index;
                    ShowError(Convert.ToString(row.Cells[Account].Value) + " — " + error);
                    return;
                }
                if (record != null) edits.Add(id, record);
            }
            if (edits.Count == 0) return;
            if (removed.Count > 0 && !dataAcess.BranchPermissions.Check("frm_AccountsCeiling", "Delete")) return;
            if (changed.Any(id => originals.ContainsKey(id)) && !dataAcess.BranchPermissions.Check("frm_AccountsCeiling", "Edit")) return;
            if (changed.Any(id => !originals.ContainsKey(id)) && !dataAcess.BranchPermissions.Check("frm_AccountsCeiling", "Add")) return;
            if (removed.Count > 0 && !Confirm($"هل تريد حفظ التغييرات وحذف سجلات التسقيف المحددة من قاعدة البيانات (العدد {removed.Count})؟"))
                return;
            try
            {
                AccountCeilingStore.SaveBatch(originals, edits);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                treeIcons?.Dispose();
                removeIcon?.Dispose();
                disabledRemoveIcon?.Dispose();
            }
        }
    }
}
