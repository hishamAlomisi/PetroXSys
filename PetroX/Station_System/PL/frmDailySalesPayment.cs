using dataAcess.Presentation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.PL
{
	public class frmDailySalesPayment : dataAcess.BaseForm
	{
		private const string DeleteColumnName = "deletePaymentColumn";

		private DailySalesPaymentPlan workingPlan;

		private DataGridView[] paymentGrids;

		private bool initializing;

		private bool updatingTotals;

		private TextBox editingAmount;

		private PaymentNoteSuggestions noteSuggestions;

		private ComboBox editingAccount;

		private DataGridView editingGrid;

		private TableLayoutPanel layoutRoot;

		private TableLayoutPanel panelHeader;

		private Label labelTitle;

		private Label labelInvoiceTotal;

		private TextBox txtInvoiceTotal;

		private Label labelEntryHint;

		private TableLayoutPanel layoutBody;

		private TableLayoutPanel layoutSummary;

		private TableLayoutPanel cardInvoice;

		private TableLayoutPanel cardReceipt;

		private TableLayoutPanel cardCash;

		private TableLayoutPanel cardBank;

		private TableLayoutPanel cardCredit;

		private TableLayoutPanel cardRemaining;

		private Label labelInvoiceCaption;

		private Label labelReceiptCaption;

		private Label labelCashCaption;

		private Label labelBankCaption;

		private Label labelCreditCaption;

		private Label labelRemainingCaption;

		private Label labelInvoiceValue;

		private Label labelReceiptValue;

		private Label labelCashValue;

		private Label labelBankValue;

		private Label labelCreditValue;

		private Label labelRemainingValue;

		private System.Windows.Forms.TabControl paymentTabs;

		private DataGridView dgvCash;

		private DataGridView dgvBank;

		private DataGridView dgvCredit;

		private DataGridView dgvReceipt;

		private DataGridView dgvOther;

		private TableLayoutPanel panelBottom;

		private Label labelBottomRemainingCaption;

		private Label labelBottomRemainingValue;

		private Label labelValidation;

		private Button btnSave;

		private Button btnCancel;

		public DailySalesPaymentPlan PaymentPlan { get; private set; }

		public DailySalesPaymentSuggestionContext PaymentSuggestions { get; set; }

		internal string AmountHintCurrency { get; set; }

		public frmDailySalesPayment()
			: this(new DailySalesPaymentPlan(), null, null, null, null, null)
		{
		}

		public frmDailySalesPayment(DailySalesPaymentPlan plan, IEnumerable<DailySalesPaymentAccount> cash,
			IEnumerable<DailySalesPaymentAccount> bank, IEnumerable<DailySalesPaymentAccount> credit,
			IEnumerable<DailySalesPaymentAccount> difference) : this(plan, cash, bank, credit, difference, difference)
		{
		}

		public frmDailySalesPayment(DailySalesPaymentPlan plan, IEnumerable<DailySalesPaymentAccount> cash,
			IEnumerable<DailySalesPaymentAccount> bank, IEnumerable<DailySalesPaymentAccount> credit,
			IEnumerable<DailySalesPaymentAccount> receipts, IEnumerable<DailySalesPaymentAccount> other)
		{
			InitializeComponent();
			LoadPaymentData(plan ?? new DailySalesPaymentPlan(), cash, bank, credit, receipts, other);
		}

		private static List<DailySalesPaymentAccount> CopyAccounts(IEnumerable<DailySalesPaymentAccount> source)
		{
			return (from a in source ?? Enumerable.Empty<DailySalesPaymentAccount>()
				where a != null
				group a by a.Id into g
				select g.First()).OrderBy((DailySalesPaymentAccount a) => a.Name, StringComparer.CurrentCulture).ThenBy((DailySalesPaymentAccount a) => a.Number, StringComparer.Ordinal).ToList();
		}

		private void LoadPaymentData(DailySalesPaymentPlan plan, IEnumerable<DailySalesPaymentAccount> cash,
			IEnumerable<DailySalesPaymentAccount> bank, IEnumerable<DailySalesPaymentAccount> credit,
			IEnumerable<DailySalesPaymentAccount> receipts, IEnumerable<DailySalesPaymentAccount> other)
		{
			initializing = true;
			try
			{
				workingPlan = plan.Clone();
				BindGrid(dgvCash, cash);
				BindGrid(dgvBank, bank);
				BindGrid(dgvCredit, credit);
				BindGrid(dgvReceipt, receipts);
				BindGrid(dgvOther, other);
				txtInvoiceTotal.Text = Money(workingPlan.InvoiceTotal);
				labelInvoiceValue.Text = Money(workingPlan.InvoiceTotal);
			}
			finally
			{
				initializing = false;
			}
			UpdateTotals();
		}

		private DataTable CreateRows(DailySalesPaymentKind kind, IEnumerable<DailySalesPaymentAccount> accounts)
		{
			DataTable dataTable = new DataTable(kind.ToString());
			dataTable.Columns.Add("AccountId", typeof(long));
			dataTable.Columns.Add("Amount", typeof(decimal));
			dataTable.Columns.Add("Note", typeof(string));
			dataTable.Columns.Add("SuggestedPrefix", typeof(string));
			foreach (DailySalesPaymentLine item in workingPlan.Lines.Where((DailySalesPaymentLine l) => l.Kind == kind))
			{
				dataTable.Rows.Add(item.AccountId, item.Amount, item.Note, item.SuggestedPrefix);
			}
			if (kind == DailySalesPaymentKind.Cash || kind == DailySalesPaymentKind.Bank)
            {
                var existing = new HashSet<long>(dataTable.AsEnumerable().Select(row => row.Field<long>("AccountId")));
                foreach (var account in accounts.Where(account => !existing.Contains(account.Id)))
                    dataTable.Rows.Add(account.Id, DBNull.Value, DBNull.Value, DBNull.Value);
            }
            dataTable.RowChanged += PaymentRowChanged;
			dataTable.RowDeleted += PaymentRowChanged;
			return dataTable;
		}

		private void BindGrid(DataGridView grid, IEnumerable<DailySalesPaymentAccount> accounts)
		{
			var accountsColumn = (DataGridViewComboBoxColumn)grid.Columns[0];
			accountsColumn.DisplayMember = "DisplayName";
			accountsColumn.ValueMember = "Id";
			var choices = CopyAccounts(accounts);
			((PaymentGrid)grid).AvailableIds = new HashSet<long>(choices.Select(account => account.Id));
			accountsColumn.DataSource = choices;
			grid.DataSource = CreateRows((DailySalesPaymentKind)grid.Tag, choices);
		}

		internal void ShowSavedAccountNames(IEnumerable<DailySalesPaymentAccount> accounts)
		{
			var storedIds = new HashSet<long>(workingPlan.Lines.Select(line => line.AccountId));
			var names = accounts.Where(account => storedIds.Contains(account.Id)).GroupBy(account => account.Id)
				.ToDictionary(group => group.Key, group => group.First().DisplayName);
			foreach (PaymentGrid grid in paymentGrids)
				grid.SavedAccountNames = names;
		}

		private static string Money(decimal amount)
		{
			return dataAcess.DisplayNumbers.Format(amount);
		}

		private static bool TryMoney(string text, out decimal amount)
		{
			string normalized = NumberBox.Normalize((text ?? string.Empty).Trim());
			if (NumberBox.CanEdit(normalized))
				return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
			return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.CurrentCulture, out amount);
		}

		private static List<DailySalesPaymentAccount> AccountsFor(DataGridView grid)
		{
			return (List<DailySalesPaymentAccount>)((DataGridViewComboBoxColumn)grid.Columns[0]).DataSource;
		}

		private bool TryResolveAccount(DataGridView grid, object input, out long? accountId)
		{
			accountId = null;
			string text = Convert.ToString(input, CultureInfo.CurrentCulture)?.Trim();
			if (string.IsNullOrEmpty(text))
				return true;
			var accounts = AccountsFor(grid);
			if (grid == editingGrid && grid.CurrentCell?.ColumnIndex == 0 &&
				editingAccount?.SelectedItem is DailySalesPaymentAccount selected &&
				string.Equals(selected.DisplayName, text, StringComparison.CurrentCultureIgnoreCase))
			{
				accountId = selected.Id;
				return true;
			}
			var matches = accounts.Where(account =>
				string.Equals(account.DisplayName, text, StringComparison.CurrentCultureIgnoreCase) ||
				string.Equals(account.Number, text, StringComparison.Ordinal) ||
				string.Equals(account.Name, text, StringComparison.CurrentCultureIgnoreCase)).Take(2).ToArray();
			if (matches.Length != 1)
				return false;
			accountId = matches[0].Id;
			return true;
		}

		private static string TabName(DailySalesPaymentKind kind)
		{
			switch (kind)
			{
			case DailySalesPaymentKind.Cash:
				return "نقد";
			case DailySalesPaymentKind.Bank:
				return "محافظ وبنوك";
			case DailySalesPaymentKind.Credit:
				return "آجل";
			case DailySalesPaymentKind.Receipt:
				return "قبوضات نقدية";
			case DailySalesPaymentKind.Other:
				return "حسابات أخرى";
			default:
				throw new ArgumentOutOfRangeException(nameof(kind));
			}
		}

		private string ReadRows(DataTable table, DataGridView grid, DailySalesPaymentKind kind, bool previewEdit)
		{
			string result = string.Empty;
			// The newly added row is still detached while its last amount is being typed.
			var dataRowView = grid.CurrentRow?.DataBoundItem as DataRowView;
			IEnumerable<DataRow> rows = table.AsEnumerable();
			if (previewEdit && dataRowView?.Row.RowState == DataRowState.Detached)
				rows = rows.Concat(new[] { dataRowView.Row });
			foreach (DataRow row in rows)
			{
				if (row.RowState == DataRowState.Deleted)
				{
					continue;
				}
				object obj = row["AccountId"];
				object obj2 = row["Amount"];
				string note = Convert.ToString(row["Note"], CultureInfo.CurrentCulture);
				if (previewEdit && grid == editingGrid && grid.IsCurrentCellInEditMode && grid.CurrentCell?.ColumnIndex == 0 &&
					dataRowView?.Row == row && editingAccount != null)
				{
					if (!TryResolveAccount(grid, editingAccount.Text, out var accountId))
					{
						result = "اختر حسابًا من القائمة في " + TabName(kind) + ".";
						continue;
					}
					obj = accountId.HasValue ? (object)accountId.Value : DBNull.Value;
				}
				if (previewEdit && grid == editingGrid && grid.IsCurrentCellInEditMode && grid.CurrentCell != null && grid.CurrentCell.ColumnIndex == 2 && dataRowView != null && dataRowView.Row == row && grid.EditingControl is TextBox)
				{
					note = ((TextBox)grid.EditingControl).Text;
				}
				if (previewEdit && grid == editingGrid && editingAmount != null && grid.IsCurrentCellInEditMode && grid.CurrentCell != null && grid.CurrentCell.ColumnIndex == 1 && dataRowView != null && dataRowView.Row == row)
				{
					if (string.IsNullOrWhiteSpace(editingAmount.Text))
					{
						obj2 = DBNull.Value;
					}
					else
					{
						if (!TryMoney(editingAmount.Text, out var amount))
						{
							result = "أدخل مبلغا\u064b صحيحا\u064b في " + TabName(kind) + ".";
							continue;
						}
						obj2 = DailySalesPaymentPlan.Round(amount);
					}
				}
				if ((kind == DailySalesPaymentKind.Cash || kind == DailySalesPaymentKind.Bank) && obj2 == DBNull.Value)
                    continue;
                bool flag = obj != DBNull.Value;
				bool flag2 = obj2 != DBNull.Value;
				if (!flag && !flag2 && string.IsNullOrWhiteSpace(note))
				{
					continue;
				}
				if (!flag || !flag2)
				{
					result = "أكمل الحساب والمبلغ لكل صف في " + TabName(kind) + ".";
					continue;
				}
				decimal num = Convert.ToDecimal(obj2, CultureInfo.InvariantCulture);
				if (num <= 0m)
				{
					result = "يجب أن يكون المبلغ أكبر من صفر في " + TabName(kind) + ".";
				}
				else
				{
					string suggestedPrefix = Convert.ToString(row["SuggestedPrefix"]);
					workingPlan.Lines.Add(new DailySalesPaymentLine(Convert.ToInt64(obj, CultureInfo.InvariantCulture),
						num, kind, note, note.StartsWith(suggestedPrefix, StringComparison.Ordinal) ? suggestedPrefix : ""));
				}
			}
			return result;
		}

		private string RebuildWorkingPlan(bool previewEdit)
		{
			workingPlan.Lines.Clear();
			string firstError = string.Empty;
			foreach (var grid in paymentGrids)
			{
				string error = ReadRows((DataTable)grid.DataSource, grid, (DailySalesPaymentKind)grid.Tag, previewEdit);
				if (firstError.Length == 0) firstError = error;
			}
			return firstError;
		}

		private string ValidateAccounts()
		{
			return workingPlan.Validate(AccountsFor(dgvCash), AccountsFor(dgvBank), AccountsFor(dgvCredit),
				AccountsFor(dgvReceipt), AccountsFor(dgvOther));
		}

		private void UpdateTotals()
		{
			if (initializing || updatingTotals || workingPlan == null)
			{
				return;
			}
			updatingTotals = true;
			try
			{
				string text = RebuildWorkingPlan(previewEdit: true);
				decimal remaining = workingPlan.Remaining;
				labelReceiptValue.Text = Money(workingPlan.ReceiptTotal);
				labelCashValue.Text = Money(workingPlan.CashTotal);
				labelBankValue.Text = Money(workingPlan.BankTotal);
				labelCreditValue.Text = Money(workingPlan.CreditTotal);
				labelRemainingValue.Text = Money(Math.Abs(remaining));
				labelBottomRemainingValue.Text = Money(Math.Abs(remaining));
				string text2 = remaining > 0m ? "المتبقي للتوزيع" : remaining < 0m ? "زيادة في التوزيع" : "متطابق";
				labelRemainingCaption.Text = text2;
				labelBottomRemainingCaption.Text = text2;
				Color foreColor = ((remaining == 0m) ? Color.FromArgb(37, 116, 86) : Color.FromArgb(145, 95, 27));
				labelRemainingValue.ForeColor = foreColor;
				labelBottomRemainingValue.ForeColor = foreColor;
				if (string.IsNullOrEmpty(text))
				{
					text = ValidateAccounts();
				}
				SetValidation(text);
			}
			catch (OverflowException)
			{
				SetValidation("المبالغ أكبر من النطاق المسموح. راجع المبالغ المدخلة.");
			}
			catch (FormatException)
			{
				SetValidation("أدخل مبالغ صحيحة وأكمل اختيار الحسابات.");
			}
			finally
			{
				updatingTotals = false;
			}
		}

		private void SetValidation(string message)
		{
			labelValidation.Text = message ?? string.Empty;
			btnSave.Enabled = string.IsNullOrEmpty(message);
		}

		private void PaymentRowChanged(object sender, DataRowChangeEventArgs e)
		{
			UpdateTotals();
		}

		private void PaymentGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			UpdateTotals();
		}

		private void PaymentGrid_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
		{
			UpdateTotals();
		}

		private void PaymentGrid_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
		{
			DataGridView dataGridView = (DataGridView)sender;
			if (e.RowIndex < 0 || dataGridView.Rows[e.RowIndex].IsNewRow)
			{
				return;
			}
			if (e.ColumnIndex == 0)
			{
				e.Cancel = !TryResolveAccount(dataGridView, e.FormattedValue, out _);
				string message = e.Cancel ? "اختر حسابًا من القائمة." : string.Empty;
				dataGridView.Rows[e.RowIndex].ErrorText = message;
				if (e.Cancel) SetValidation(message);
				return;
			}
			if (e.ColumnIndex != 1) return;
			string value = Convert.ToString(e.FormattedValue, CultureInfo.CurrentCulture);
			if (!string.IsNullOrWhiteSpace(value))
			{
				if (!TryMoney(value, out var amount) || amount <= 0m)
				{
					e.Cancel = true;
					dataGridView.Rows[e.RowIndex].ErrorText = "أدخل مبلغا\u064b صحيحا\u064b أكبر من صفر.";
					SetValidation(dataGridView.Rows[e.RowIndex].ErrorText);
				}
				else
				{
					dataGridView.Rows[e.RowIndex].ErrorText = string.Empty;
				}
			}
		}

		private void PaymentGrid_CellParsing(object sender, DataGridViewCellParsingEventArgs e)
		{
			var grid = (DataGridView)sender;
			if (e.ColumnIndex == 2 && noteSuggestions != null && grid == editingGrid &&
				grid.Rows[e.RowIndex].DataBoundItem is DataRowView row)
			{
				string prefix = noteSuggestions.SuggestedPrefix ?? "";
				string note = Convert.ToString(e.Value);
				row["SuggestedPrefix"] = note.StartsWith(prefix, StringComparison.Ordinal) ? prefix : "";
			}
			if (e.ColumnIndex == 0 && TryResolveAccount((DataGridView)sender, e.Value, out var accountId))
			{
				e.Value = accountId.HasValue ? (object)accountId.Value : DBNull.Value;
				e.ParsingApplied = true;
				return;
			}
			if (e.ColumnIndex == 1 && e.Value != null && e.Value != DBNull.Value && TryMoney(Convert.ToString(e.Value, CultureInfo.CurrentCulture), out var amount) && amount > 0m)
			{
				e.Value = DailySalesPaymentPlan.Round(amount);
				e.ParsingApplied = true;
			}
		}

		private void PaymentGrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
		{
			e.ThrowException = false;
			SetValidation("اختر حسابا\u064b من القائمة وأدخل مبلغا\u064b صحيحا\u064b أكبر من صفر.");
		}

		private void PaymentGrid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			DetachPaymentEditor();
			editingGrid = (DataGridView)sender;
			TextBox textEditor = e.Control as TextBox;
			if (textEditor != null)
			{
				textEditor.AutoCompleteMode = AutoCompleteMode.None;
				textEditor.AutoCompleteSource = AutoCompleteSource.None;
				textEditor.AutoCompleteCustomSource = null;
				textEditor.RightToLeft = RightToLeft.Yes;
			}
			if (editingGrid.CurrentCell != null && editingGrid.CurrentCell.ColumnIndex == 2)
			{
				if (textEditor != null && editingGrid.Tag is DailySalesPaymentKind kind &&
					editingGrid.CurrentRow?.DataBoundItem is DataRowView row)
				{
					decimal amount = row["Amount"] is decimal value ? value : 0m;
					var context = PaymentSuggestions ?? new DailySalesPaymentSuggestionContext(null, AmountHintCurrency);
					noteSuggestions = new PaymentNoteSuggestions(editingGrid, textEditor, context, kind, amount,
						Convert.ToString(row["SuggestedPrefix"]));
				}
				return;
			}
			if (editingGrid.CurrentCell != null && editingGrid.CurrentCell.ColumnIndex == 1)
			{
				editingAmount = e.Control as TextBox;
				if (editingAmount != null)
				{
					editingAmount.RightToLeft = RightToLeft.No;
					editingAmount.TextChanged += AmountEditor_TextChanged;
					editingAmount.KeyPress += AmountEditor_KeyPress;
				}
				return;
			}
			editingAccount = e.Control as ComboBox;
			if (editingAccount != null)
			{
				editingAccount.AutoCompleteMode = AutoCompleteMode.None;
				editingAccount.AutoCompleteSource = AutoCompleteSource.None;
				editingAccount.DropDownStyle = ComboBoxStyle.DropDown;
				RecordAccountSuggestions.Attach(editingAccount, "اسم الحساب");
				editingAccount.TextUpdate += AccountEditor_TextUpdate;
				editingAccount.SelectedIndexChanged += AccountEditor_SelectedIndexChanged;
			}
		}

		private void DetachPaymentEditor()
		{
			noteSuggestions?.Dispose();
			noteSuggestions = null;
			if (editingAmount != null)
			{
				editingAmount.TextChanged -= AmountEditor_TextChanged;
				editingAmount.KeyPress -= AmountEditor_KeyPress;
				editingAmount = null;
			}
			if (editingAccount != null)
			{
				editingAccount.TextUpdate -= AccountEditor_TextUpdate;
				editingAccount.SelectedIndexChanged -= AccountEditor_SelectedIndexChanged;
				RecordAccountSuggestions.CloseFor(editingAccount);
				editingAccount = null;
			}
			editingGrid = null;
		}

		private void PaymentGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			if (sender == editingGrid) DetachPaymentEditor();
			UpdateTotals();
		}

		private void AmountEditor_TextChanged(object sender, EventArgs e)
		{
			UpdateTotals();
		}

		private void AccountEditor_TextUpdate(object sender, EventArgs e)
		{
			if (sender is IDataGridViewEditingControl editor && editingGrid?.IsCurrentCellInEditMode == true)
			{
				editor.EditingControlValueChanged = true;
				editingGrid.NotifyCurrentCellDirty(true);
			}
			UpdateTotals();
		}

		private void AccountEditor_SelectedIndexChanged(object sender, EventArgs e)
		{
			UpdateTotals();
		}

		private void AmountEditor_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',' && e.KeyChar != '٫' && e.KeyChar != '٬')
			{
				e.Handled = true;
			}
		}

		private static int PaymentPixels(int value)
		{
            return Math.Max(1, (int)Math.Round(value * PetroXDpi.ScaleFactor * PetroXDisplay.Current.ScreenDesignPercent / 100f));
		}

		private static Rectangle AccountSearchBounds(Rectangle cell)
		{
			int size = Math.Max(1, Math.Min(PaymentPixels(17), cell.Height - 4));
			return new Rectangle(cell.Left + PaymentPixels(8), cell.Top + (cell.Height - size) / 2, size, size);
		}

		private void PaymentGrid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
		{
			var grid = (DataGridView)sender;
			if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
			bool search = e.ColumnIndex == 0;
			bool delete = grid.Columns[e.ColumnIndex].Name == DeleteColumnName;
			if (!search && !delete) return;
			int size = Math.Max(1, Math.Min(PaymentPixels(17), e.CellBounds.Height - 4));
			int top = e.CellBounds.Top + (e.CellBounds.Height - size) / 2;
			if (delete)
			{
				e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border |
					DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Focus);
				if (!grid.Rows[e.RowIndex].IsNewRow)
					PetroXIcons.Draw(e.Graphics, new Rectangle(e.CellBounds.Left + (e.CellBounds.Width - size) / 2,
						top, size, size), Color.FromArgb(154, 51, 68), "delete");
			}
			else
			{
				e.Paint(e.ClipBounds, DataGridViewPaintParts.All);
				PetroXIcons.Draw(e.Graphics, AccountSearchBounds(e.CellBounds),
					Color.FromArgb(39, 107, 125), "search");
			}
			e.Handled = true;
		}

		private void PaymentGrid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			var grid = (DataGridView)sender;
			if (e.RowIndex >= 0 && e.ColumnIndex == 0 && e.Button == MouseButtons.Left &&
				grid.CurrentCell?.RowIndex == e.RowIndex && grid.CurrentCell.ColumnIndex == 0 &&
				!AccountSearchBounds(new Rectangle(Point.Empty, grid.CurrentCell.Size)).Contains(e.X, e.Y))
			{
				grid.BeginEdit(selectAll: true);
			}
		}

		private void OpenAccountSearch(DataGridView grid, int rowIndex)
		{
			if (editingAccount != null) RecordAccountSuggestions.CloseFor(editingAccount);
			using (var dialog = new AccountSearchDialog(AccountsFor(grid)))
			{
				if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedAccount == null)
					return;

				var accountCell = grid.Rows[rowIndex].Cells[0];
				long id = dialog.SelectedAccount.Id;
				if (grid.IsCurrentCellInEditMode && grid.CurrentCell != accountCell && !grid.EndEdit())
				{
					// Keep a different invalid draft available for correction without losing this selection.
					if (!accountCell.OwningRow.IsNewRow) accountCell.Value = id;
					UpdateTotals();
					return;
				}

				grid.CurrentCell = GridNavigation.VisibleCell(accountCell);
				if (grid.CurrentCell != accountCell) return;
				if (accountCell.OwningRow.IsNewRow && !grid.BeginEdit(selectAll: false)) return;
				if (grid.EditingControl is ComboBox combo)
				{
					// A typed draft can still have the old account selected in the native ComboBox.
					// Re-selecting that account must replace the draft before the grid validates it.
					combo.SelectedIndex = -1;
					combo.SelectedValue = id;
					combo.Text = dialog.SelectedAccount.DisplayName;
					AccountEditor_TextUpdate(combo, EventArgs.Empty);
					if (!grid.EndEdit()) return;
				}
				else accountCell.Value = id;

				grid.CurrentCell = GridNavigation.VisibleCell(grid.Rows[rowIndex].Cells[1]);
				if (grid.CurrentCell != null) grid.BeginEdit(selectAll: true);
				UpdateTotals();
			}
		}

		private void PaymentGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			var grid = (DataGridView)sender;
			if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= grid.RowCount ||
				grid.Columns[e.ColumnIndex].Name != DeleteColumnName || grid.Rows[e.RowIndex].IsNewRow)
				return;
			if (grid.Rows[e.RowIndex].DataBoundItem is DataRowView row)
			{
				row.Delete();
				UpdateTotals();
			}
		}

		private sealed class PaymentGrid : DataGridView
		{
			private readonly Action<DataGridView, int> openAccountSearch;
			internal HashSet<long> AvailableIds { get; set; }
			internal Dictionary<long, string> SavedAccountNames { get; set; }

			internal PaymentGrid(Action<DataGridView, int> openAccountSearch)
			{
				this.openAccountSearch = openAccountSearch;
			}

			protected override void OnCellEnter(DataGridViewCellEventArgs e)
			{
				base.OnCellEnter(e);
				if (e.ColumnIndex != 2 || e.RowIndex < 0 || !IsHandleCreated) return;
				var note = Rows[e.RowIndex].Cells[e.ColumnIndex];
				BeginInvoke(new Action(() =>
				{
					if (!IsDisposed && ContainsFocus && CurrentCell == note && !IsCurrentCellInEditMode)
						BeginEdit(selectAll: false);
				}));
			}

			protected override void OnMouseDown(MouseEventArgs e)
			{
				if (e.Button == MouseButtons.Left)
				{
					var hit = HitTest(e.X, e.Y);
					if (hit.Type == DataGridViewHitTestType.Cell && hit.ColumnIndex == 0 &&
						AccountSearchBounds(GetCellDisplayRectangle(hit.ColumnIndex, hit.RowIndex, false)).Contains(e.Location))
					{
						openAccountSearch(this, hit.RowIndex);
						return;
					}
					if (hit.Type == DataGridViewHitTestType.Cell && Columns[hit.ColumnIndex].Name == DeleteColumnName)
					{
						if (Rows[hit.RowIndex].IsNewRow) return;
						// Allow discarding an invalid draft in the row being removed.
						if (IsCurrentCellInEditMode && CurrentCell.RowIndex == hit.RowIndex) CancelEdit();
						OnCellContentClick(new DataGridViewCellEventArgs(hit.ColumnIndex, hit.RowIndex));
						return;
					}
				}
				base.OnMouseDown(e);
			}
		}

		private sealed class PaymentAccountCell : DataGridViewComboBoxCell
		{
			protected override object GetFormattedValue(object value, int rowIndex, ref DataGridViewCellStyle cellStyle,
				TypeConverter valueTypeConverter, TypeConverter formattedValueTypeConverter, DataGridViewDataErrorContexts context)
			{
				// Keep a previously posted row identifiable if its account is now restricted.
				if (value is long id && DataGridView is PaymentGrid grid && grid.AvailableIds?.Contains(id) == false)
				{
					string name = null;
					grid.SavedAccountNames?.TryGetValue(id, out name);
					return (name ?? "حساب رقم " + id.ToString(CultureInfo.InvariantCulture)) + " (غير متاح)";
				}
				return base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter, formattedValueTypeConverter, context);
			}
		}

		private sealed class PaymentAmountCell : DataGridViewTextBoxCell
		{
			public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle cellStyle)
			{
				base.InitializeEditingControl(rowIndex, DisplayNumbers.EditorText(Value, "Amount") ?? initialFormattedValue, cellStyle);
			}
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (!ValidateChildren())
				{
					return;
				}
				foreach (var grid in paymentGrids)
				{
					if (!grid.EndEdit())
					{
						return;
					}
					BindingContext[grid.DataSource].EndCurrentEdit();
				}
				string text = RebuildWorkingPlan(previewEdit: false);
				if (string.IsNullOrEmpty(text))
				{
					text = ValidateAccounts();
				}
				SetValidation(text);
				if (string.IsNullOrEmpty(text))
				{
					PaymentPlan = workingPlan.Clone();
                    DialogSizeStore.Save(this);
					base.DialogResult = DialogResult.OK;
					Close();
				}
			}
			catch (OverflowException)
			{
				SetValidation("المبالغ أكبر من النطاق المسموح. راجع المبالغ المدخلة.");
			}
			catch (FormatException)
			{
				SetValidation("أدخل مبالغ صحيحة وأكمل اختيار الحسابات.");
			}
		}

		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			if (base.DialogResult != DialogResult.OK)
			{
				PaymentPlan = null;
			}
			base.OnFormClosing(e);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				initializing = true;
				if (paymentGrids != null)
					foreach (var grid in paymentGrids)
						if (!grid.IsDisposed && grid.IsCurrentCellInEditMode) grid.CancelEdit();
				DetachPaymentEditor();
			}
			base.Dispose(disposing);
		}

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);
            if (DialogSizeStore.Restore(this)) return;
			// Use the available monitor height for the longest saved tab before scrolling its records.
			int rowsHeight = paymentGrids.Max(grid => grid.ColumnHeadersHeight +
				Math.Max(grid.Rows.GetRowsHeight(DataGridViewElementStates.Visible),
					(((DataTable)grid.DataSource).Rows.Count + 1) * grid.RowTemplate.Height));
			int extra = Math.Max(rowsHeight - dgvCash.ClientSize.Height,
				layoutSummary.PreferredSize.Height - layoutSummary.Parent.ClientSize.Height);
			if (extra > 0)
				PetroXDpi.SetDialogClientSize(this, new Size(ClientSize.Width, ClientSize.Height + extra),
					PetroXDpi.DialogWorkArea(this));
		}

		private void ConfigurePaymentLayout()
		{
			layoutRoot.RowStyles[0].SizeType=SizeType.AutoSize;
			layoutRoot.RowStyles[2].SizeType=SizeType.AutoSize;
			layoutRoot.MinimumSize=new Size(640,350);
			AutoScroll=true;
			panelHeader.AutoSize=panelBottom.AutoSize=true;
			panelHeader.AutoSizeMode=panelBottom.AutoSizeMode=AutoSizeMode.GrowAndShrink;
			panelHeader.ColumnCount=3;
			panelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
			panelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			panelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			panelHeader.RowCount=2;
			panelHeader.Controls.Add(labelTitle,0,0);
			panelHeader.SetColumnSpan(labelTitle,3);
			panelHeader.Controls.Add(labelEntryHint,0,1);
			panelHeader.Controls.Add(txtInvoiceTotal,1,1);
			panelHeader.Controls.Add(labelInvoiceTotal,2,1);
			txtInvoiceTotal.Anchor=AnchorStyles.Left|AnchorStyles.Right;
			txtInvoiceTotal.MinimumSize=new Size(130,0);
			txtInvoiceTotal.TextAlign=HorizontalAlignment.Center;

			panelBottom.ColumnCount = 3;
			panelBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
			panelBottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			panelBottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			panelBottom.RowCount = 2;
			panelBottom.Controls.Add(labelValidation, 0, 0);
			panelBottom.Controls.Add(labelBottomRemainingValue, 1, 0);
			panelBottom.Controls.Add(labelBottomRemainingCaption, 2, 0);
			var buttons=new FlowLayoutPanel { AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,
				FlowDirection=FlowDirection.RightToLeft,WrapContents=false,Anchor=AnchorStyles.Right,Margin=System.Windows.Forms.Padding.Empty };
			btnSave.AutoSize=btnCancel.AutoSize=true;
			btnSave.Padding=btnCancel.Padding=new System.Windows.Forms.Padding(10,3,10,3);
			buttons.Controls.Add(btnSave);
			buttons.Controls.Add(btnCancel);
			panelBottom.Controls.Add(buttons,0,1);
			panelBottom.SetColumnSpan(buttons,3);
			foreach(var label in new[]{labelTitle,labelEntryHint,labelInvoiceTotal,
				labelBottomRemainingValue,labelBottomRemainingCaption,labelValidation})
			{
				label.AutoSize=true;
				label.Dock=DockStyle.Fill;
				label.Margin=new System.Windows.Forms.Padding(4,3,4,3);
			}
			labelBottomRemainingValue.TextAlign=ContentAlignment.MiddleCenter;

			// Each card measures both lines. Excess cards scroll inside the totals column.
			var totalsScroll=new Panel {AutoScroll=true,Dock=DockStyle.Fill,Margin=new System.Windows.Forms.Padding(0,0,8,0)};
			layoutBody.Controls.Add(totalsScroll,0,0);
			layoutBody.Controls.Add(paymentTabs,1,0);
			totalsScroll.Controls.Add(layoutSummary);
			layoutSummary.Dock=DockStyle.Top;
			layoutSummary.AutoSize=true;
			layoutSummary.AutoSizeMode=AutoSizeMode.GrowAndShrink;
			layoutSummary.Margin=System.Windows.Forms.Padding.Empty;
			var cards = new[] { cardInvoice, cardReceipt, cardCash, cardBank, cardCredit, cardRemaining };
			var captions = new[] { labelInvoiceCaption, labelReceiptCaption, labelCashCaption, labelBankCaption, labelCreditCaption, labelRemainingCaption };
			var values = new[] { labelInvoiceValue, labelReceiptValue, labelCashValue, labelBankValue, labelCreditValue, labelRemainingValue };
			layoutSummary.RowCount = cards.Length;
			for(int i=0;i<cards.Length;i++)
			{
				var card=cards[i];
				card.AutoSize=true;
				card.AutoSizeMode=AutoSizeMode.GrowAndShrink;
				card.ColumnCount=1;
				card.RowCount=2;
				card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
				card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
				card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
				captions[i].AutoSize=values[i].AutoSize=true;
				captions[i].Dock=values[i].Dock=DockStyle.Fill;
				card.Controls.Add(captions[i],0,0);
				card.Controls.Add(values[i],0,1);
				layoutSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
				layoutSummary.Controls.Add(card, 0, i);
				captions[i].TextChanged+=PaymentMetricsChanged;
				values[i].TextChanged+=PaymentMetricsChanged;
				captions[i].FontChanged+=PaymentMetricsChanged;
				values[i].FontChanged+=PaymentMetricsChanged;
			}
			PaymentMetricsChanged(this,EventArgs.Empty);

			paymentTabs.Multiline = true;
			paymentTabs.SizeMode = TabSizeMode.Fixed;
			paymentTabs.HandleCreated += PaymentTabsMetricsChanged;
			paymentTabs.FontChanged += PaymentTabsMetricsChanged;
			PaymentTabsMetricsChanged(paymentTabs, EventArgs.Empty);
		}

		private DataGridView AddPaymentTab(DailySalesPaymentKind kind)
		{
			string suffix = kind.ToString();
			string prefix = suffix.ToLowerInvariant();
			var page = new TabPage(TabName(kind)) { Name = "tab" + suffix, Padding = new Padding(6), BackColor = Color.White };
			var grid = new PaymentGrid(OpenAccountSearch)
			{
				Name = "dgv" + suffix, Tag = kind, Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes,
				AutoGenerateColumns = false, AllowUserToAddRows = true, AllowUserToDeleteRows = true,
				AllowUserToOrderColumns = false, RowHeadersWidth = 30, BackgroundColor = Color.White,
				BorderStyle = BorderStyle.None, GridColor = Color.FromArgb(212, 225, 233),
				SelectionMode = DataGridViewSelectionMode.CellSelect, EnableHeadersVisualStyles = false,
				ColumnHeadersHeight = 34
			};
			grid.RowTemplate.Height = 31;
			grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
			{
				BackColor = Color.FromArgb(31, 106, 125), ForeColor = Color.White,
				SelectionBackColor = Color.FromArgb(31, 106, 125), SelectionForeColor = Color.White,
				Font = new Font("Segoe UI", 10f, FontStyle.Bold), Alignment = DataGridViewContentAlignment.MiddleCenter
			};
			grid.DefaultCellStyle = new DataGridViewCellStyle
			{
				BackColor = Color.White, ForeColor = Color.FromArgb(35, 55, 74),
				SelectionBackColor = Color.FromArgb(216, 238, 242), SelectionForeColor = Color.FromArgb(26, 82, 102),
				Font = new Font("Segoe UI", 10f)
			};
			grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 251);
			// Keep the account and amount at their original 1100-pixel dialog widths.
			// The note is the only fill column, including when the user resizes the window.
			var account = new DataGridViewComboBoxColumn
			{
				CellTemplate = new PaymentAccountCell(), Name = prefix + "AccountColumn", HeaderText = "اسم الحساب",
				DataPropertyName = "AccountId", ValueType = typeof(long), FlatStyle = FlatStyle.Flat,
				DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing, AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
				MinimumWidth = PaymentPixels(150), Width = LogicalToDeviceUnits(293)
			};
			account.DefaultCellStyle.Padding = new Padding(PaymentPixels(29), 0, 0, 0);
			var amount = new DataGridViewTextBoxColumn
			{
				CellTemplate = new PaymentAmountCell(), Name = prefix + "AmountColumn", HeaderText = "المبلغ", DataPropertyName = "Amount", ValueType = typeof(decimal),
				AutoSizeMode = DataGridViewAutoSizeColumnMode.None, MinimumWidth = PaymentPixels(80), Width = LogicalToDeviceUnits(178)
			};
			amount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			var note = new DataGridViewTextBoxColumn
			{
				Name = prefix + "NoteColumn", HeaderText = "البيان", DataPropertyName = "Note", ValueType = typeof(string),
				AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = PaymentPixels(115)
			};
			note.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			note.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
			grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
			var delete = new DataGridViewButtonColumn
			{
				Name = DeleteColumnName, HeaderText = "حذف", ToolTipText = "حذف صف الدفع", Text = "حذف صف الدفع",
				UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader,
				SortMode = DataGridViewColumnSortMode.NotSortable, MinimumWidth = PaymentPixels(38), Resizable = DataGridViewTriState.False
			};
			grid.Columns.AddRange(account, amount, note, delete);
			grid.CellValueChanged += PaymentGrid_CellValueChanged;
			grid.RowsRemoved += PaymentGrid_RowsRemoved;
			grid.CellValidating += PaymentGrid_CellValidating;
			grid.CellParsing += PaymentGrid_CellParsing;
			grid.CellFormatting += (sender, e) =>
			{
				if (e.ColumnIndex == amount.Index && e.Value is decimal value)
				{
					e.Value = Money(value);
					e.FormattingApplied = true;
				}
			};
			grid.DataError += PaymentGrid_DataError;
			grid.EditingControlShowing += PaymentGrid_EditingControlShowing;
			grid.CellPainting += PaymentGrid_CellPainting;
			grid.CellMouseClick += PaymentGrid_CellMouseClick;
			grid.CellContentClick += PaymentGrid_CellContentClick;
			grid.CellEndEdit += PaymentGrid_CellEndEdit;
			page.Controls.Add(grid);
			paymentTabs.TabPages.Add(page);
			return grid;
		}

		private void PaymentTabsMetricsChanged(object sender, EventArgs e)
		{
			if (paymentTabs.TabCount == 0) return;
			const TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.RightToLeft;
			int textWidth = paymentTabs.TabPages.Cast<TabPage>().Max(page =>
				TextRenderer.MeasureText(page.Text, paymentTabs.Font, new Size(int.MaxValue, int.MaxValue), flags).Width);
			paymentTabs.ItemSize = new Size(textWidth + PaymentPixels(24), paymentTabs.Font.Height + PaymentPixels(12));
		}

		private void PaymentMetricsChanged(object sender,EventArgs e)
		{
			int width=new[]{labelInvoiceCaption,labelReceiptCaption,labelCashCaption,labelBankCaption,labelCreditCaption,labelRemainingCaption,
				labelInvoiceValue,labelReceiptValue,labelCashValue,labelBankValue,labelCreditValue,labelRemainingValue}
				.Max(label=>TextRenderer.MeasureText(label.Text,label.Font).Width+label.Margin.Horizontal);
			layoutBody.ColumnStyles[0].Width=Math.Max(166*DeviceDpi/96,width+cardRemaining.Padding.Horizontal+
				SystemInformation.VerticalScrollBarWidth+16);
			txtInvoiceTotal.Width=Math.Max(txtInvoiceTotal.MinimumSize.Width,
				TextRenderer.MeasureText(txtInvoiceTotal.Text,txtInvoiceTotal.Font).Width+18);
		}

		private void InitializeComponent()
		{
			this.layoutRoot = new System.Windows.Forms.TableLayoutPanel();
			this.panelHeader = new System.Windows.Forms.TableLayoutPanel();
			this.labelTitle = new System.Windows.Forms.Label();
			this.labelInvoiceTotal = new System.Windows.Forms.Label();
			this.txtInvoiceTotal = new System.Windows.Forms.TextBox();
			this.labelEntryHint = new System.Windows.Forms.Label();
			this.layoutBody = new System.Windows.Forms.TableLayoutPanel();
			this.layoutSummary = new System.Windows.Forms.TableLayoutPanel();
			this.cardInvoice = new System.Windows.Forms.TableLayoutPanel();
			this.cardCash = new System.Windows.Forms.TableLayoutPanel();
			this.cardBank = new System.Windows.Forms.TableLayoutPanel();
			this.cardCredit = new System.Windows.Forms.TableLayoutPanel();
			this.cardRemaining = new System.Windows.Forms.TableLayoutPanel();
			this.labelInvoiceCaption = new System.Windows.Forms.Label();
			this.labelCashCaption = new System.Windows.Forms.Label();
			this.labelBankCaption = new System.Windows.Forms.Label();
			this.labelCreditCaption = new System.Windows.Forms.Label();
			this.labelRemainingCaption = new System.Windows.Forms.Label();
			this.labelInvoiceValue = new System.Windows.Forms.Label();
			this.labelCashValue = new System.Windows.Forms.Label();
			this.labelBankValue = new System.Windows.Forms.Label();
			this.labelCreditValue = new System.Windows.Forms.Label();
			this.labelRemainingValue = new System.Windows.Forms.Label();
			this.paymentTabs = new System.Windows.Forms.TabControl();
			this.cardReceipt = new TableLayoutPanel();
			this.labelReceiptCaption = new Label();
			this.labelReceiptValue = new Label();
			this.panelBottom = new System.Windows.Forms.TableLayoutPanel();
			this.labelBottomRemainingCaption = new System.Windows.Forms.Label();
			this.labelBottomRemainingValue = new System.Windows.Forms.Label();
			this.labelValidation = new System.Windows.Forms.Label();
			this.btnSave = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.layoutRoot.SuspendLayout();
			this.panelHeader.SuspendLayout();
			this.layoutBody.SuspendLayout();
			this.layoutSummary.SuspendLayout();
			this.cardInvoice.SuspendLayout();
			this.cardCash.SuspendLayout();
			this.cardBank.SuspendLayout();
			this.cardCredit.SuspendLayout();
			this.cardRemaining.SuspendLayout();
			this.paymentTabs.SuspendLayout();
			this.panelBottom.SuspendLayout();
			base.SuspendLayout();
			this.layoutRoot.ColumnCount = 1;
			this.layoutRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.layoutRoot.RowCount = 3;
			this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70f));
			this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this.layoutRoot.Dock = System.Windows.Forms.DockStyle.Fill;
			this.layoutRoot.Size = new System.Drawing.Size(1265, 700);
			this.layoutRoot.Padding = new System.Windows.Forms.Padding(12);
			this.layoutRoot.Margin = new System.Windows.Forms.Padding(0);
			this.layoutRoot.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.layoutRoot.Name = "layoutRoot";
			this.layoutRoot.Controls.Add(this.panelHeader, 0, 0);
			this.layoutRoot.Controls.Add(this.layoutBody, 0, 1);
			this.layoutRoot.Controls.Add(this.panelBottom, 0, 2);
			this.panelHeader.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelHeader.Size = new System.Drawing.Size(876, 64);
			this.panelHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
			this.panelHeader.Name = "panelHeader";



			this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
			this.labelTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelTitle.Text = "توزيع تحصيل الفاتورة";
			this.labelTitle.Name = "labelTitle";



			this.labelInvoiceTotal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.labelInvoiceTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelInvoiceTotal.Text = "إجمالي الفاتورة";
			this.labelInvoiceTotal.Name = "labelInvoiceTotal";



			this.txtInvoiceTotal.ReadOnly = true;
			this.txtInvoiceTotal.TabStop = false;
			this.txtInvoiceTotal.BackColor = System.Drawing.Color.White;
			this.txtInvoiceTotal.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
			this.txtInvoiceTotal.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.txtInvoiceTotal.Text = "0";
			this.txtInvoiceTotal.Name = "txtInvoiceTotal";



			this.labelEntryHint.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.labelEntryHint.ForeColor = System.Drawing.Color.FromArgb(86, 110, 132);
			this.labelEntryHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.labelEntryHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelEntryHint.Text = "وزّع إجمالي الفاتورة والقبوضات حتى يصبح المتبقي صفراً.";
			this.labelEntryHint.Name = "labelEntryHint";
			this.layoutBody.ColumnCount = 2;
			this.layoutBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 184f));
			this.layoutBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.layoutBody.RowCount = 1;
			this.layoutBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.layoutBody.Dock = System.Windows.Forms.DockStyle.Fill;
			this.layoutBody.Size = new System.Drawing.Size(876, 338);
			this.layoutBody.Margin = new System.Windows.Forms.Padding(0);
			this.layoutBody.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.layoutBody.Name = "layoutBody";


			this.layoutSummary.ColumnCount = 1;
			this.layoutSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.layoutSummary.Dock = System.Windows.Forms.DockStyle.Fill;
			this.layoutSummary.Size = new System.Drawing.Size(176, 338);
			this.layoutSummary.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
			this.layoutSummary.Name = "layoutSummary";
			this.cardInvoice.Dock = System.Windows.Forms.DockStyle.Fill;
			this.cardInvoice.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
			this.cardInvoice.Padding = new System.Windows.Forms.Padding(8, 3, 8, 4);
			this.cardInvoice.BackColor = System.Drawing.Color.FromArgb(233, 244, 239);
			this.cardInvoice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.cardInvoice.Name = "cardInvoice";


			this.cardReceipt.Dock = DockStyle.Fill;
			this.cardReceipt.Margin = this.cardInvoice.Margin;
			this.cardReceipt.Padding = this.cardInvoice.Padding;
			this.cardReceipt.BackColor = Color.FromArgb(227, 242, 250);
			this.cardReceipt.BorderStyle = BorderStyle.FixedSingle;
			this.cardReceipt.Name = "cardReceipt";
			this.cardCash.Dock = System.Windows.Forms.DockStyle.Fill;
			this.cardCash.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
			this.cardCash.Padding = new System.Windows.Forms.Padding(8, 3, 8, 4);
			this.cardCash.BackColor = System.Drawing.Color.FromArgb(235, 245, 249);
			this.cardCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.cardCash.Name = "cardCash";


			this.cardBank.Dock = System.Windows.Forms.DockStyle.Fill;
			this.cardBank.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
			this.cardBank.Padding = new System.Windows.Forms.Padding(8, 3, 8, 4);
			this.cardBank.BackColor = System.Drawing.Color.FromArgb(240, 237, 249);
			this.cardBank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.cardBank.Name = "cardBank";


			this.cardCredit.Dock = System.Windows.Forms.DockStyle.Fill;
			this.cardCredit.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
			this.cardCredit.Padding = new System.Windows.Forms.Padding(8, 3, 8, 4);
			this.cardCredit.BackColor = System.Drawing.Color.FromArgb(235, 244, 239);
			this.cardCredit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.cardCredit.Name = "cardCredit";


			this.cardRemaining.Dock = System.Windows.Forms.DockStyle.Fill;
			this.cardRemaining.Margin = new System.Windows.Forms.Padding(0);
			this.cardRemaining.Padding = new System.Windows.Forms.Padding(8, 3, 8, 4);
			this.cardRemaining.BackColor = System.Drawing.Color.FromArgb(255, 246, 230);
			this.cardRemaining.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.cardRemaining.Name = "cardRemaining";


			this.labelInvoiceCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.labelInvoiceCaption.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.labelInvoiceCaption.Text = "إجمالي الفاتورة";
			this.labelInvoiceCaption.Name = "labelInvoiceCaption";


			labelReceiptCaption.TextAlign = labelInvoiceCaption.TextAlign;
			labelReceiptCaption.Font = labelInvoiceCaption.Font;
			labelReceiptCaption.Text = "إجمالي القبوضات";
			labelReceiptCaption.Name = "labelReceiptCaption";
			this.labelCashCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.labelCashCaption.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.labelCashCaption.Text = "إجمالي النقد";
			this.labelCashCaption.Name = "labelCashCaption";


			this.labelBankCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.labelBankCaption.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.labelBankCaption.Text = "إجمالي المحافظ والبنوك";
			this.labelBankCaption.Name = "labelBankCaption";


			this.labelCreditCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.labelCreditCaption.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.labelCreditCaption.Text = "إجمالي الآجل";
			this.labelCreditCaption.Name = "labelCreditCaption";


			this.labelRemainingCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.labelRemainingCaption.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.labelRemainingCaption.Text = "المتبقي";
			this.labelRemainingCaption.Name = "labelRemainingCaption";


			this.labelInvoiceValue.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
			this.labelInvoiceValue.ForeColor = System.Drawing.Color.FromArgb(37, 103, 78);
			this.labelInvoiceValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelInvoiceValue.Text = "0";
			this.labelInvoiceValue.Name = "labelInvoiceValue";


			labelReceiptValue.Font = labelInvoiceValue.Font;
			labelReceiptValue.TextAlign = labelInvoiceValue.TextAlign;
			labelReceiptValue.ForeColor = Color.FromArgb(31, 88, 134);
			labelReceiptValue.Text = "0";
			labelReceiptValue.Name = "labelReceiptValue";
			this.labelCashValue.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
			this.labelCashValue.ForeColor = System.Drawing.Color.FromArgb(35, 101, 127);
			this.labelCashValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelCashValue.Text = "0";
			this.labelCashValue.Name = "labelCashValue";


			this.labelBankValue.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
			this.labelBankValue.ForeColor = System.Drawing.Color.FromArgb(93, 77, 144);
			this.labelBankValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelBankValue.Text = "0";
			this.labelBankValue.Name = "labelBankValue";


			this.labelCreditValue.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
			this.labelCreditValue.ForeColor = System.Drawing.Color.FromArgb(37, 103, 78);
			this.labelCreditValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelCreditValue.Text = "0";
			this.labelCreditValue.Name = "labelCreditValue";


			this.labelRemainingValue.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
			this.labelRemainingValue.ForeColor = System.Drawing.Color.FromArgb(145, 95, 27);
			this.labelRemainingValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelRemainingValue.Text = "0";
			this.labelRemainingValue.Name = "labelRemainingValue";
			this.paymentTabs.Dock = System.Windows.Forms.DockStyle.Fill;
			this.paymentTabs.Margin = new System.Windows.Forms.Padding(0);
			this.paymentTabs.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.paymentTabs.RightToLeftLayout = true;
			this.paymentTabs.Font = new System.Drawing.Font("Segoe UI", 10f);
			this.paymentTabs.Name = "paymentTabs";
			dgvCash = AddPaymentTab(DailySalesPaymentKind.Cash);
			dgvBank = AddPaymentTab(DailySalesPaymentKind.Bank);
			dgvCredit = AddPaymentTab(DailySalesPaymentKind.Credit);
			dgvReceipt = AddPaymentTab(DailySalesPaymentKind.Receipt);
			dgvOther = AddPaymentTab(DailySalesPaymentKind.Other);
			paymentGrids = new[] { dgvCash, dgvBank, dgvCredit, dgvReceipt, dgvOther };
			this.panelBottom.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelBottom.Size = new System.Drawing.Size(876, 101);
			this.panelBottom.Margin = new System.Windows.Forms.Padding(0, 7, 0, 0);
			this.panelBottom.Name = "panelBottom";



			this.labelBottomRemainingCaption.Text = "المتبقي";
			this.labelBottomRemainingCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.labelBottomRemainingCaption.Name = "labelBottomRemainingCaption";



			this.labelBottomRemainingValue.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
			this.labelBottomRemainingValue.Text = "0";
			this.labelBottomRemainingValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelBottomRemainingValue.Name = "labelBottomRemainingValue";



			this.labelValidation.ForeColor = System.Drawing.Color.FromArgb(153, 72, 49);
			this.labelValidation.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.labelValidation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelValidation.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.labelValidation.Name = "labelValidation";



			this.btnSave.Text = "حفظ التوزيع";
			this.btnSave.BackColor = System.Drawing.Color.FromArgb(23, 120, 129);
			this.btnSave.ForeColor = System.Drawing.Color.White;
			this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSave.FlatAppearance.BorderSize = 0;
			this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
			this.btnSave.Enabled = false;
			this.btnSave.Name = "btnSave";



			this.btnCancel.Text = "إلغاء";
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.CausesValidation = false;
			this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(195, 211, 220);
			this.btnCancel.Name = "btnCancel";
			this.btnSave.Click += new System.EventHandler(btnSave_Click);
			base.AcceptButton = this.btnSave;
			base.CancelButton = this.btnCancel;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			base.ClientSize = new System.Drawing.Size(1265, 700);
			this.Font = new System.Drawing.Font("Segoe UI", 9.5f);
			this.ForeColor = System.Drawing.Color.FromArgb(35, 55, 74);
			this.BackColor = System.Drawing.Color.FromArgb(238, 243, 247);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.ShowInTaskbar = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "توزيع تحصيل الفاتورة";
			base.Name = "frmDailySalesPayment";
			ConfigurePaymentLayout();
			base.Controls.Add(this.layoutRoot);
			this.layoutRoot.ResumeLayout(false);
			this.panelHeader.ResumeLayout(false);
			this.panelHeader.PerformLayout();
			this.layoutBody.ResumeLayout(false);
			this.layoutSummary.ResumeLayout(false);
			this.cardInvoice.ResumeLayout(false);
			this.cardCash.ResumeLayout(false);
			this.cardBank.ResumeLayout(false);
			this.cardCredit.ResumeLayout(false);
			this.cardRemaining.ResumeLayout(false);
			this.paymentTabs.ResumeLayout(false);
			this.panelBottom.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
