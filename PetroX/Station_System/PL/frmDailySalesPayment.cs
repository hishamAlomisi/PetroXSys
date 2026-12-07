using dataAcess.Presentation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using dataAcess;

namespace Station_System.PL
{
	public class frmDailySalesPayment : dataAcess.BaseForm
	{
		private const string DeleteColumnName = "deletePaymentColumn";

		private DailySalesPaymentPlan workingPlan;

		private List<DailySalesPaymentAccount> cashAccounts;

		private List<DailySalesPaymentAccount> bankAccounts;

		private List<DailySalesPaymentAccount> creditAccounts;

		private List<DailySalesPaymentAccount> differenceAccounts;

		private DataTable cashRows;

		private DataTable bankRows;

		private DataTable creditRows;

		private bool initializing;

		private bool updatingTotals;

		private TextBox editingAmount;

		private ComboBox editingAccount;

		private DataGridView editingGrid;

		private IContainer components = null;

		private TableLayoutPanel layoutRoot;

		private TableLayoutPanel panelHeader;

		private Label labelTitle;

		private Label labelInvoiceTotal;

		private TextBox txtInvoiceTotal;

		private Label labelEntryHint;

		private TableLayoutPanel layoutBody;

		private TableLayoutPanel layoutSummary;

		private TableLayoutPanel cardInvoice;

		private TableLayoutPanel cardCash;

		private TableLayoutPanel cardBank;

		private TableLayoutPanel cardCredit;

		private TableLayoutPanel cardRemaining;

		private Label labelInvoiceCaption;

		private Label labelCashCaption;

		private Label labelBankCaption;

		private Label labelCreditCaption;

		private Label labelRemainingCaption;

		private Label labelInvoiceValue;

		private Label labelCashValue;

		private Label labelBankValue;

		private Label labelCreditValue;

		private Label labelRemainingValue;

		private System.Windows.Forms.TabControl paymentTabs;

		private TabPage tabCash;

		private TabPage tabBank;

		private TabPage tabCredit;

		private DataGridView dgvCash;

		private DataGridView dgvBank;

		private DataGridView dgvCredit;

		private DataGridViewComboBoxColumn cashAccountColumn;

		private DataGridViewTextBoxColumn cashAmountColumn;

		private DataGridViewTextBoxColumn cashNoteColumn;

		private DataGridViewComboBoxColumn bankAccountColumn;

		private DataGridViewTextBoxColumn bankAmountColumn;

		private DataGridViewTextBoxColumn bankNoteColumn;

		private DataGridViewComboBoxColumn creditAccountColumn;

		private DataGridViewTextBoxColumn creditAmountColumn;

		private DataGridViewTextBoxColumn creditNoteColumn;

		private TableLayoutPanel panelBottom;

		private Label labelBottomRemainingCaption;

		private Label labelBottomRemainingValue;

		private Label labelDifferenceAccount;

		private ComboBoxEx cmbDifferenceAccount;

		private TextBox txtShortageDescription;

		private Label labelShortageDescription;

		private Label labelValidation;

		private Button btnSave;

		private Button btnCancel;

		public DailySalesPaymentPlan PaymentPlan { get; private set; }

		public Action<long?> DifferenceAccountChanged { get; set; }

		public DailySalesPaymentSuggestionContext PaymentSuggestions { get; set; }

		internal string ShortageDescription => workingPlan?.Remaining > 0m
			? txtShortageDescription.Text.Trim() : string.Empty;

		internal string AmountHintCurrency { get; set; }

		public frmDailySalesPayment()
		{
			InitializeComponent();
			LoadPaymentData(new DailySalesPaymentPlan(), null, null, null, null);
		}

		public frmDailySalesPayment(DailySalesPaymentPlan plan, IEnumerable<DailySalesPaymentAccount> cash, IEnumerable<DailySalesPaymentAccount> bank, IEnumerable<DailySalesPaymentAccount> credit, IEnumerable<DailySalesPaymentAccount> difference)
		{
			InitializeComponent();
			LoadPaymentData(plan ?? new DailySalesPaymentPlan(), cash, bank, credit, difference);
		}

		private static List<DailySalesPaymentAccount> CopyAccounts(IEnumerable<DailySalesPaymentAccount> source)
		{
			return (from a in source ?? Enumerable.Empty<DailySalesPaymentAccount>()
				where a != null
				group a by a.Id into g
				select g.First()).OrderBy((DailySalesPaymentAccount a) => a.Name, StringComparer.CurrentCulture).ThenBy((DailySalesPaymentAccount a) => a.Number, StringComparer.Ordinal).ToList();
		}

		private void LoadPaymentData(DailySalesPaymentPlan plan, IEnumerable<DailySalesPaymentAccount> cash, IEnumerable<DailySalesPaymentAccount> bank, IEnumerable<DailySalesPaymentAccount> credit, IEnumerable<DailySalesPaymentAccount> difference)
		{
			initializing = true;
			try
			{
				workingPlan = plan.Clone();
				cashAccounts = CopyAccounts(cash);
				bankAccounts = CopyAccounts(bank);
				creditAccounts = CopyAccounts(credit);
				differenceAccounts = CopyAccounts(difference);
				cashRows = CreateRows(DailySalesPaymentKind.Cash);
				bankRows = CreateRows(DailySalesPaymentKind.Bank);
				creditRows = CreateRows(DailySalesPaymentKind.Credit);
				BindGrid(dgvCash, cashAccountColumn, cashRows, cashAccounts);
				BindGrid(dgvBank, bankAccountColumn, bankRows, bankAccounts);
				BindGrid(dgvCredit, creditAccountColumn, creditRows, creditAccounts);
				cmbDifferenceAccount.DisplayMember = "DisplayName";
				cmbDifferenceAccount.ValueMember = "Id";
				cmbDifferenceAccount.DataSource = differenceAccounts;
				cmbDifferenceAccount.SelectedIndex = -1;
				if (workingPlan.DifferenceAccountId.HasValue)
				{
					cmbDifferenceAccount.SelectedValue = workingPlan.DifferenceAccountId.Value;
				}
				txtInvoiceTotal.Text = Money(workingPlan.InvoiceTotal);
				labelInvoiceValue.Text = Money(workingPlan.InvoiceTotal);
				txtShortageDescription.Text = workingPlan.ShortageDescription ?? string.Empty;
			}
			finally
			{
				initializing = false;
			}
			UpdateTotals();
		}

		private DataTable CreateRows(DailySalesPaymentKind kind)
		{
			DataTable dataTable = new DataTable(kind.ToString());
			dataTable.Columns.Add("AccountId", typeof(long));
			dataTable.Columns.Add("Amount", typeof(decimal));
			dataTable.Columns.Add("Note", typeof(string));
			foreach (DailySalesPaymentLine item in workingPlan.Lines.Where((DailySalesPaymentLine l) => l.Kind == kind))
			{
				dataTable.Rows.Add(item.AccountId, item.Amount, item.Note);
			}
			dataTable.RowChanged += PaymentRowChanged;
			dataTable.RowDeleted += PaymentRowChanged;
			return dataTable;
		}

		private void BindGrid(DataGridView grid, DataGridViewComboBoxColumn accountsColumn, DataTable rows, List<DailySalesPaymentAccount> accounts)
		{
			accountsColumn.DisplayMember = "DisplayName";
			accountsColumn.ValueMember = "Id";
			accountsColumn.DataSource = accounts;
			grid.AutoGenerateColumns = false;
			grid.DataSource = rows;
		}

		private static string Money(decimal amount)
		{
			return dataAcess.DisplayNumbers.Format(amount);
		}

		private static bool TryMoney(string text, out decimal amount)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text2 = (text ?? string.Empty).Trim();
			foreach (char c in text2)
			{
				if (c >= '٠' && c <= '٩')
				{
					stringBuilder.Append((char)(48 + c - 1632));
					continue;
				}
				if (c >= '۰' && c <= '۹')
				{
					stringBuilder.Append((char)(48 + c - 1776));
					continue;
				}
				switch (c)
				{
				case '٫':
					stringBuilder.Append('.');
					break;
				case '٬':
					stringBuilder.Append(',');
					break;
				default:
					stringBuilder.Append(c);
					break;
				}
			}
			return decimal.TryParse(stringBuilder.ToString(), NumberStyles.Number, CultureInfo.CurrentCulture, out amount) || decimal.TryParse(stringBuilder.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
		}

		private List<DailySalesPaymentAccount> AccountsFor(DataGridView grid)
		{
			return (grid == dgvCash) ? cashAccounts : ((grid == dgvBank) ? bankAccounts : creditAccounts);
		}

		private bool TryResolveAccount(DataGridView grid, object input, out long? accountId)
		{
			accountId = null;
			string text = Convert.ToString(input, CultureInfo.CurrentCulture)?.Trim();
			if (string.IsNullOrEmpty(text))
				return true;
			var accounts = AccountsFor(grid);
			var fullMatch = accounts.FirstOrDefault(account =>
				string.Equals(account.DisplayName, text, StringComparison.CurrentCultureIgnoreCase) ||
				string.Equals(account.Number, text, StringComparison.Ordinal));
			if (fullMatch != null)
			{
				accountId = fullMatch.Id;
				return true;
			}
			var nameMatches = accounts.Where(account =>
				string.Equals(account.Name, text, StringComparison.CurrentCultureIgnoreCase)).Take(2).ToArray();
			if (nameMatches.Length != 1)
				return false;
			accountId = nameMatches[0].Id;
			return true;
		}

		private static string TabName(DailySalesPaymentKind kind)
		{
			object result;
			switch (kind)
			{
			default:
				result = "الآجل";
				break;
			case DailySalesPaymentKind.Bank:
				result = "المحافظ والبنوك";
				break;
			case DailySalesPaymentKind.Cash:
				result = "النقد";
				break;
			}
			return (string)result;
		}

		private string ReadRows(DataTable table, DataGridView grid, DailySalesPaymentKind kind, bool previewEdit)
		{
			string result = string.Empty;
			foreach (DataRow row in table.Rows)
			{
				if (row.RowState == DataRowState.Deleted)
				{
					continue;
				}
				object obj = row["AccountId"];
				object obj2 = row["Amount"];
				string note = Convert.ToString(row["Note"], CultureInfo.CurrentCulture);
				DataRowView dataRowView = ((grid.CurrentRow == null) ? null : (grid.CurrentRow.DataBoundItem as DataRowView));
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
					workingPlan.Lines.Add(new DailySalesPaymentLine(Convert.ToInt64(obj, CultureInfo.InvariantCulture), num, kind, note));
				}
			}
			return result;
		}

		private string RebuildWorkingPlan(bool previewEdit)
		{
			workingPlan.Lines.Clear();
			string[] source = new string[3]
			{
				ReadRows(cashRows, dgvCash, DailySalesPaymentKind.Cash, previewEdit),
				ReadRows(bankRows, dgvBank, DailySalesPaymentKind.Bank, previewEdit),
				ReadRows(creditRows, dgvCredit, DailySalesPaymentKind.Credit, previewEdit)
			};
			return source.FirstOrDefault((string s) => !string.IsNullOrEmpty(s)) ?? string.Empty;
		}

		private long? SelectedDifferenceAccount()
		{
			return (!(cmbDifferenceAccount.SelectedItem is DailySalesPaymentAccount dailySalesPaymentAccount)) ? ((long?)null) : new long?(dailySalesPaymentAccount.Id);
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
				labelCashValue.Text = Money(workingPlan.CashTotal);
				labelBankValue.Text = Money(workingPlan.BankTotal);
				labelCreditValue.Text = Money(workingPlan.CreditTotal);
				labelRemainingValue.Text = Money(Math.Abs(remaining));
				labelBottomRemainingValue.Text = Money(Math.Abs(remaining));
				string text2 = ((remaining > 0m) ? "المتبقي / عجز" : ((remaining < 0m) ? "الزيادة" : "متطابق"));
				labelRemainingCaption.Text = text2;
				labelBottomRemainingCaption.Text = text2;
				Color foreColor = ((remaining == 0m) ? Color.FromArgb(37, 116, 86) : Color.FromArgb(145, 95, 27));
				labelRemainingValue.ForeColor = foreColor;
				labelBottomRemainingValue.ForeColor = foreColor;
				cmbDifferenceAccount.Enabled = remaining != 0m;
				labelDifferenceAccount.Text = remaining > 0m ? "حساب العجز" :
					remaining < 0m ? "حساب الزيادة" : "حساب الزيادة / العجز";
				bool hasShortage = remaining > 0m;
				txtShortageDescription.Enabled = hasShortage && cmbDifferenceAccount.Enabled;
				txtShortageDescription.Visible = labelShortageDescription.Visible = hasShortage;
				workingPlan.DifferenceAccountId = SelectedDifferenceAccount();
				if (string.IsNullOrEmpty(text))
				{
					text = workingPlan.Validate(cashAccounts, bankAccounts, creditAccounts, differenceAccounts);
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
				if (textEditor != null && PaymentSuggestions != null && editingGrid.CurrentRow != null)
				{
					decimal amount;
					if (TryMoney(Convert.ToString(editingGrid.CurrentRow.Cells[1].Value, CultureInfo.CurrentCulture), out amount))
					{
						AutoCompleteStringCollection suggestions = new AutoCompleteStringCollection();
						suggestions.AddRange(PaymentSuggestions.GetSuggestions(amount).ToArray());
						if (suggestions.Count > 0)
						{
							textEditor.AutoCompleteCustomSource = suggestions;
							textEditor.AutoCompleteSource = AutoCompleteSource.CustomSource;
							textEditor.AutoCompleteMode = AutoCompleteMode.Suggest;
						}
					}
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

			internal PaymentGrid(Action<DataGridView, int> openAccountSearch)
			{
				this.openAccountSearch = openAccountSearch;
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

		private void cmbDifferenceAccount_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!initializing)
			{
				UpdateTotals();
				DifferenceAccountChanged?.Invoke(SelectedDifferenceAccount());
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
				DataGridView[] array = new DataGridView[3] { dgvCash, dgvBank, dgvCredit };
				foreach (DataGridView dataGridView in array)
				{
					if (!dataGridView.EndEdit())
					{
						return;
					}
				}
				DataTable[] array2 = new DataTable[3] { cashRows, bankRows, creditRows };
				foreach (DataTable dataSource in array2)
				{
					BindingContext[dataSource].EndCurrentEdit();
				}
				string text = RebuildWorkingPlan(previewEdit: false);
				workingPlan.DifferenceAccountId = SelectedDifferenceAccount();
				if (string.IsNullOrEmpty(text))
				{
					text = workingPlan.Validate(cashAccounts, bankAccounts, creditAccounts, differenceAccounts);
				}
				SetValidation(text);
				if (string.IsNullOrEmpty(text))
				{
					workingPlan.ShortageDescription = ShortageDescription;
					PaymentPlan = workingPlan.Clone();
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
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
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

			panelBottom.ColumnCount=4;
			panelBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
			for(int i=0;i<3;i++) panelBottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			panelBottom.RowCount=4;
			panelBottom.Controls.Add(cmbDifferenceAccount,0,0);
			panelBottom.Controls.Add(labelDifferenceAccount,1,0);
			panelBottom.Controls.Add(labelBottomRemainingValue,2,0);
			panelBottom.Controls.Add(labelBottomRemainingCaption,3,0);
			panelBottom.Controls.Add(txtShortageDescription,0,1);
			panelBottom.Controls.Add(labelShortageDescription,1,1);
			panelBottom.Controls.Add(labelValidation,0,2);
			panelBottom.SetColumnSpan(labelValidation,4);
			cmbDifferenceAccount.Anchor=AnchorStyles.Left|AnchorStyles.Right;
			txtShortageDescription.Anchor=AnchorStyles.Left|AnchorStyles.Right;
			var buttons=new FlowLayoutPanel { AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,
				FlowDirection=FlowDirection.RightToLeft,WrapContents=false,Anchor=AnchorStyles.Right,Margin=System.Windows.Forms.Padding.Empty };
			btnSave.AutoSize=btnCancel.AutoSize=true;
			btnSave.Padding=btnCancel.Padding=new System.Windows.Forms.Padding(10,3,10,3);
			buttons.Controls.Add(btnSave);
			buttons.Controls.Add(btnCancel);
			panelBottom.Controls.Add(buttons,0,3);
			panelBottom.SetColumnSpan(buttons,4);
			foreach(var label in new[]{labelTitle,labelEntryHint,labelInvoiceTotal,labelDifferenceAccount,labelShortageDescription,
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
			var cards=new[]{cardInvoice,cardCash,cardBank,cardCredit,cardRemaining};
			var captions=new[]{labelInvoiceCaption,labelCashCaption,labelBankCaption,labelCreditCaption,labelRemainingCaption};
			var values=new[]{labelInvoiceValue,labelCashValue,labelBankValue,labelCreditValue,labelRemainingValue};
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
				layoutSummary.RowStyles[i].SizeType=SizeType.AutoSize;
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
			foreach (var grid in new[] { dgvCash, dgvBank, dgvCredit })
			{
				var account = (DataGridViewComboBoxColumn)grid.Columns[0];
				account.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
				account.MinimumWidth = PaymentPixels(150);
				account.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(PaymentPixels(29), 0, 0, 0);
				grid.Columns[1].MinimumWidth = PaymentPixels(80);
				grid.Columns[2].MinimumWidth = PaymentPixels(115);
				var delete = new DataGridViewButtonColumn
				{
					Name = DeleteColumnName,
					HeaderText = "حذف",
					ToolTipText = "حذف صف الدفع",
					Text = "حذف صف الدفع",
					UseColumnTextForButtonValue = true,
					AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader,
					SortMode = DataGridViewColumnSortMode.NotSortable,
					MinimumWidth = PaymentPixels(38),
					Resizable = DataGridViewTriState.False
				};
				grid.Columns.Add(delete);
				grid.CellContentClick += PaymentGrid_CellContentClick;
				grid.CellEndEdit += PaymentGrid_CellEndEdit;
			}
			txtShortageDescription.FontChanged += (s,e) => MeasureShortageDescription();
			MeasureShortageDescription();
		}

		private void PaymentTabsMetricsChanged(object sender, EventArgs e)
		{
			if (paymentTabs.TabCount == 0) return;
			const TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.RightToLeft;
			int textWidth = paymentTabs.TabPages.Cast<TabPage>().Max(page =>
				TextRenderer.MeasureText(page.Text, paymentTabs.Font, new Size(int.MaxValue, int.MaxValue), flags).Width);
			paymentTabs.ItemSize = new Size(textWidth + PaymentPixels(24), paymentTabs.Font.Height + PaymentPixels(12));
		}

		private void MeasureShortageDescription()
		{
			txtShortageDescription.Height = txtShortageDescription.Font.Height * 2 + PaymentPixels(8);
		}

		private void PaymentMetricsChanged(object sender,EventArgs e)
		{
			int width=new[]{labelInvoiceCaption,labelCashCaption,labelBankCaption,labelCreditCaption,labelRemainingCaption,
				labelInvoiceValue,labelCashValue,labelBankValue,labelCreditValue,labelRemainingValue}
				.Max(label=>TextRenderer.MeasureText(label.Text,label.Font).Width+label.Margin.Horizontal);
			layoutBody.ColumnStyles[0].Width=Math.Max(166*DeviceDpi/96,width+cardRemaining.Padding.Horizontal+
				SystemInformation.VerticalScrollBarWidth+16);
			txtInvoiceTotal.Width=Math.Max(txtInvoiceTotal.MinimumSize.Width,
				TextRenderer.MeasureText(txtInvoiceTotal.Text,txtInvoiceTotal.Font).Width+18);
		}

		private void InitializeComponent()
		{
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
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
			this.tabCash = new System.Windows.Forms.TabPage();
			this.tabBank = new System.Windows.Forms.TabPage();
			this.tabCredit = new System.Windows.Forms.TabPage();
			this.dgvCash = new PaymentGrid(OpenAccountSearch);
			this.dgvBank = new PaymentGrid(OpenAccountSearch);
			this.dgvCredit = new PaymentGrid(OpenAccountSearch);
			this.cashAccountColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.cashAmountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.cashNoteColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.bankAccountColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.bankAmountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.bankNoteColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.creditAccountColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.creditAmountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.creditNoteColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.panelBottom = new System.Windows.Forms.TableLayoutPanel();
			this.labelShortageDescription = new Label
			{
				Name = "labelShortageDescription",
				Text = "بيان العجز",
				TextAlign = ContentAlignment.MiddleLeft,
				RightToLeft = RightToLeft.Yes
			};
			this.txtShortageDescription = new TextBox
			{
				Name = "txtShortageDescription",
				AccessibleName = "بيان العجز",
				RightToLeft = RightToLeft.Yes,
				Multiline = true,
				ScrollBars = ScrollBars.Vertical
			};
			this.labelBottomRemainingCaption = new System.Windows.Forms.Label();
			this.labelBottomRemainingValue = new System.Windows.Forms.Label();
			this.labelDifferenceAccount = new System.Windows.Forms.Label();
			this.cmbDifferenceAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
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
			this.tabCash.SuspendLayout();
			this.tabBank.SuspendLayout();
			this.tabCredit.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvCash).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dgvBank).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dgvCredit).BeginInit();
			this.panelBottom.SuspendLayout();
			base.SuspendLayout();
			this.layoutRoot.ColumnCount = 1;
			this.layoutRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.layoutRoot.RowCount = 3;
			this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70f));
			this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
			this.layoutRoot.Dock = System.Windows.Forms.DockStyle.Fill;
			this.layoutRoot.Size = new System.Drawing.Size(1100, 540);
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
			this.txtInvoiceTotal.Text = "0.00";
			this.txtInvoiceTotal.Name = "txtInvoiceTotal";



			this.labelEntryHint.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.labelEntryHint.ForeColor = System.Drawing.Color.FromArgb(86, 110, 132);
			this.labelEntryHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.labelEntryHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelEntryHint.Text = "أدخل الحساب والمبلغ والبيان. اكتب «مقابل» لاقتراح بيان البيع.";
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
			this.layoutSummary.RowCount = 5;
			this.layoutSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
			this.layoutSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
			this.layoutSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
			this.layoutSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
			this.layoutSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
			this.layoutSummary.Dock = System.Windows.Forms.DockStyle.Fill;
			this.layoutSummary.Size = new System.Drawing.Size(176, 338);
			this.layoutSummary.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
			this.layoutSummary.Name = "layoutSummary";
			this.layoutSummary.Controls.Add(this.cardInvoice, 0, 0);
			this.layoutSummary.Controls.Add(this.cardCash, 0, 1);
			this.layoutSummary.Controls.Add(this.cardBank, 0, 2);
			this.layoutSummary.Controls.Add(this.cardCredit, 0, 3);
			this.layoutSummary.Controls.Add(this.cardRemaining, 0, 4);
			this.cardInvoice.Dock = System.Windows.Forms.DockStyle.Fill;
			this.cardInvoice.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
			this.cardInvoice.Padding = new System.Windows.Forms.Padding(8, 3, 8, 4);
			this.cardInvoice.BackColor = System.Drawing.Color.FromArgb(233, 244, 239);
			this.cardInvoice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.cardInvoice.Name = "cardInvoice";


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
			this.labelInvoiceValue.Text = "0.00";
			this.labelInvoiceValue.Name = "labelInvoiceValue";


			this.labelCashValue.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
			this.labelCashValue.ForeColor = System.Drawing.Color.FromArgb(35, 101, 127);
			this.labelCashValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelCashValue.Text = "0.00";
			this.labelCashValue.Name = "labelCashValue";


			this.labelBankValue.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
			this.labelBankValue.ForeColor = System.Drawing.Color.FromArgb(93, 77, 144);
			this.labelBankValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelBankValue.Text = "0.00";
			this.labelBankValue.Name = "labelBankValue";


			this.labelCreditValue.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
			this.labelCreditValue.ForeColor = System.Drawing.Color.FromArgb(37, 103, 78);
			this.labelCreditValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelCreditValue.Text = "0.00";
			this.labelCreditValue.Name = "labelCreditValue";


			this.labelRemainingValue.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
			this.labelRemainingValue.ForeColor = System.Drawing.Color.FromArgb(145, 95, 27);
			this.labelRemainingValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelRemainingValue.Text = "0.00";
			this.labelRemainingValue.Name = "labelRemainingValue";
			this.paymentTabs.Dock = System.Windows.Forms.DockStyle.Fill;
			this.paymentTabs.Margin = new System.Windows.Forms.Padding(0);
			this.paymentTabs.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.paymentTabs.RightToLeftLayout = true;
			this.paymentTabs.Font = new System.Drawing.Font("Segoe UI", 10f);
			this.paymentTabs.Name = "paymentTabs";
			this.paymentTabs.Controls.Add(this.tabCash);
			this.paymentTabs.Controls.Add(this.tabBank);
			this.paymentTabs.Controls.Add(this.tabCredit);
			this.tabCash.Text = "نقد";
			this.tabCash.Padding = new System.Windows.Forms.Padding(6);
			this.tabCash.BackColor = System.Drawing.Color.White;
			this.tabCash.Name = "tabCash";
			this.tabCash.Controls.Add(this.dgvCash);
			this.tabBank.Text = "محافظ وبنوك";
			this.tabBank.Padding = new System.Windows.Forms.Padding(6);
			this.tabBank.BackColor = System.Drawing.Color.White;
			this.tabBank.Name = "tabBank";
			this.tabBank.Controls.Add(this.dgvBank);
			this.tabCredit.Text = "آجل";
			this.tabCredit.Padding = new System.Windows.Forms.Padding(6);
			this.tabCredit.BackColor = System.Drawing.Color.White;
			this.tabCredit.Name = "tabCredit";
			this.tabCredit.Controls.Add(this.dgvCredit);
			dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(31, 106, 125);
			dataGridViewCellStyle.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(31, 106, 125);
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
			dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(35, 55, 74);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(216, 238, 242);
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(26, 82, 102);
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10f);
			dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(245, 248, 251);
			this.dgvCash.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvCash.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.dgvCash.AutoGenerateColumns = false;
			this.dgvCash.AllowUserToAddRows = true;
			this.dgvCash.AllowUserToDeleteRows = true;
			this.dgvCash.AllowUserToOrderColumns = false;
			this.dgvCash.RowHeadersWidth = 30;
			this.dgvCash.RowTemplate.Height = 31;
			this.dgvCash.BackgroundColor = System.Drawing.Color.White;
			this.dgvCash.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.dgvCash.GridColor = System.Drawing.Color.FromArgb(212, 225, 233);
			this.dgvCash.EnableHeadersVisualStyles = false;
			this.dgvCash.ColumnHeadersHeight = 34;
			this.dgvCash.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgvCash.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgvCash.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgvCash.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.dgvCash.Columns.AddRange(this.cashAccountColumn, this.cashAmountColumn, this.cashNoteColumn);
			this.dgvCash.Name = "dgvCash";
			this.dgvBank.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvBank.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.dgvBank.AutoGenerateColumns = false;
			this.dgvBank.AllowUserToAddRows = true;
			this.dgvBank.AllowUserToDeleteRows = true;
			this.dgvBank.AllowUserToOrderColumns = false;
			this.dgvBank.RowHeadersWidth = 30;
			this.dgvBank.RowTemplate.Height = 31;
			this.dgvBank.BackgroundColor = System.Drawing.Color.White;
			this.dgvBank.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.dgvBank.GridColor = System.Drawing.Color.FromArgb(212, 225, 233);
			this.dgvBank.EnableHeadersVisualStyles = false;
			this.dgvBank.ColumnHeadersHeight = 34;
			this.dgvBank.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgvBank.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgvBank.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgvBank.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.dgvBank.Columns.AddRange(this.bankAccountColumn, this.bankAmountColumn, this.bankNoteColumn);
			this.dgvBank.Name = "dgvBank";
			this.dgvCredit.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvCredit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.dgvCredit.AutoGenerateColumns = false;
			this.dgvCredit.AllowUserToAddRows = true;
			this.dgvCredit.AllowUserToDeleteRows = true;
			this.dgvCredit.AllowUserToOrderColumns = false;
			this.dgvCredit.RowHeadersWidth = 30;
			this.dgvCredit.RowTemplate.Height = 31;
			this.dgvCredit.BackgroundColor = System.Drawing.Color.White;
			this.dgvCredit.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.dgvCredit.GridColor = System.Drawing.Color.FromArgb(212, 225, 233);
			this.dgvCredit.EnableHeadersVisualStyles = false;
			this.dgvCredit.ColumnHeadersHeight = 34;
			this.dgvCredit.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgvCredit.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgvCredit.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgvCredit.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.dgvCredit.Columns.AddRange(this.creditAccountColumn, this.creditAmountColumn, this.creditNoteColumn);
			this.dgvCredit.Name = "dgvCredit";
			this.cashAccountColumn.Name = "cashAccountColumn";
			this.cashAccountColumn.HeaderText = "اسم الحساب";
			this.cashAccountColumn.DataPropertyName = "AccountId";
			this.cashAccountColumn.ValueType = typeof(long);
			this.cashAccountColumn.FillWeight = 42f;
			this.cashAccountColumn.MinimumWidth = 260;
			this.cashAccountColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.cashAccountColumn.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(40, 0, 0, 0);
			this.cashAmountColumn.Name = "cashAmountColumn";
			this.cashAmountColumn.HeaderText = "المبلغ";
			this.cashAmountColumn.DataPropertyName = "Amount";
			this.cashAmountColumn.ValueType = typeof(decimal);
			this.cashAmountColumn.FillWeight = 16f;
			this.cashAmountColumn.MinimumWidth = 140;
			this.cashAmountColumn.DefaultCellStyle.Format = "#,0.00##";
			this.cashAmountColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.cashNoteColumn.Name = "cashNoteColumn";
			this.cashNoteColumn.HeaderText = "البيان";
			this.cashNoteColumn.DataPropertyName = "Note";
			this.cashNoteColumn.ValueType = typeof(string);
			this.cashNoteColumn.FillWeight = 42f;
			this.cashNoteColumn.MinimumWidth = 260;
			this.cashNoteColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			this.bankAccountColumn.Name = "bankAccountColumn";
			this.bankAccountColumn.HeaderText = "اسم الحساب";
			this.bankAccountColumn.DataPropertyName = "AccountId";
			this.bankAccountColumn.ValueType = typeof(long);
			this.bankAccountColumn.FillWeight = 42f;
			this.bankAccountColumn.MinimumWidth = 260;
			this.bankAccountColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.bankAccountColumn.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(40, 0, 0, 0);
			this.bankAmountColumn.Name = "bankAmountColumn";
			this.bankAmountColumn.HeaderText = "المبلغ";
			this.bankAmountColumn.DataPropertyName = "Amount";
			this.bankAmountColumn.ValueType = typeof(decimal);
			this.bankAmountColumn.FillWeight = 16f;
			this.bankAmountColumn.MinimumWidth = 140;
			this.bankAmountColumn.DefaultCellStyle.Format = "#,0.00##";
			this.bankAmountColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.bankNoteColumn.Name = "bankNoteColumn";
			this.bankNoteColumn.HeaderText = "البيان";
			this.bankNoteColumn.DataPropertyName = "Note";
			this.bankNoteColumn.ValueType = typeof(string);
			this.bankNoteColumn.FillWeight = 42f;
			this.bankNoteColumn.MinimumWidth = 260;
			this.bankNoteColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			this.creditAccountColumn.Name = "creditAccountColumn";
			this.creditAccountColumn.HeaderText = "اسم الحساب";
			this.creditAccountColumn.DataPropertyName = "AccountId";
			this.creditAccountColumn.ValueType = typeof(long);
			this.creditAccountColumn.FillWeight = 42f;
			this.creditAccountColumn.MinimumWidth = 260;
			this.creditAccountColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.creditAccountColumn.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(40, 0, 0, 0);
			this.creditAmountColumn.Name = "creditAmountColumn";
			this.creditAmountColumn.HeaderText = "المبلغ";
			this.creditAmountColumn.DataPropertyName = "Amount";
			this.creditAmountColumn.ValueType = typeof(decimal);
			this.creditAmountColumn.FillWeight = 16f;
			this.creditAmountColumn.MinimumWidth = 140;
			this.creditAmountColumn.DefaultCellStyle.Format = "#,0.00##";
			this.creditAmountColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.creditNoteColumn.Name = "creditNoteColumn";
			this.creditNoteColumn.HeaderText = "البيان";
			this.creditNoteColumn.DataPropertyName = "Note";
			this.creditNoteColumn.ValueType = typeof(string);
			this.creditNoteColumn.FillWeight = 42f;
			this.creditNoteColumn.MinimumWidth = 260;
			this.creditNoteColumn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			this.dgvCash.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvBank.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvCredit.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.panelBottom.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelBottom.Size = new System.Drawing.Size(876, 101);
			this.panelBottom.Margin = new System.Windows.Forms.Padding(0, 7, 0, 0);
			this.panelBottom.Name = "panelBottom";



			this.labelBottomRemainingCaption.Text = "المتبقي";
			this.labelBottomRemainingCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.labelBottomRemainingCaption.Name = "labelBottomRemainingCaption";



			this.labelBottomRemainingValue.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
			this.labelBottomRemainingValue.Text = "0.00";
			this.labelBottomRemainingValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelBottomRemainingValue.Name = "labelBottomRemainingValue";



			this.labelDifferenceAccount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.labelDifferenceAccount.Text = "حساب الزيادة / العجز";
			this.labelDifferenceAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelDifferenceAccount.Name = "labelDifferenceAccount";



			this.cmbDifferenceAccount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmbDifferenceAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbDifferenceAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbDifferenceAccount.FormattingEnabled = true;
			this.cmbDifferenceAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbDifferenceAccount.Name = "cmbDifferenceAccount";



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
			this.dgvCash.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(PaymentGrid_CellValueChanged);
			this.dgvBank.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(PaymentGrid_CellValueChanged);
			this.dgvCredit.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(PaymentGrid_CellValueChanged);
			this.dgvCash.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(PaymentGrid_RowsRemoved);
			this.dgvBank.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(PaymentGrid_RowsRemoved);
			this.dgvCredit.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(PaymentGrid_RowsRemoved);
			this.dgvCash.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(PaymentGrid_CellValidating);
			this.dgvBank.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(PaymentGrid_CellValidating);
			this.dgvCredit.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(PaymentGrid_CellValidating);
			this.dgvCash.CellParsing += new System.Windows.Forms.DataGridViewCellParsingEventHandler(PaymentGrid_CellParsing);
			this.dgvBank.CellParsing += new System.Windows.Forms.DataGridViewCellParsingEventHandler(PaymentGrid_CellParsing);
			this.dgvCredit.CellParsing += new System.Windows.Forms.DataGridViewCellParsingEventHandler(PaymentGrid_CellParsing);
			this.dgvCash.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(PaymentGrid_DataError);
			this.dgvBank.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(PaymentGrid_DataError);
			this.dgvCredit.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(PaymentGrid_DataError);
			this.dgvCash.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(PaymentGrid_EditingControlShowing);
			this.dgvBank.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(PaymentGrid_EditingControlShowing);
			this.dgvCredit.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(PaymentGrid_EditingControlShowing);
			this.dgvCash.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(PaymentGrid_CellPainting);
			this.dgvBank.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(PaymentGrid_CellPainting);
			this.dgvCredit.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(PaymentGrid_CellPainting);
			this.dgvCash.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(PaymentGrid_CellMouseClick);
			this.dgvBank.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(PaymentGrid_CellMouseClick);
			this.dgvCredit.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(PaymentGrid_CellMouseClick);
			this.cmbDifferenceAccount.SelectedIndexChanged += new System.EventHandler(cmbDifferenceAccount_SelectedIndexChanged);
			this.btnSave.Click += new System.EventHandler(btnSave_Click);
			base.AcceptButton = this.btnSave;
			base.CancelButton = this.btnCancel;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			base.ClientSize = new System.Drawing.Size(1100, 540);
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
			this.tabCash.ResumeLayout(false);
			this.tabBank.ResumeLayout(false);
			this.tabCredit.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgvCash).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dgvBank).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dgvCredit).EndInit();
			this.panelBottom.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
