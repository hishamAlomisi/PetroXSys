using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using Station_System.BL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;
using dataAcess.Presentation;

namespace Station_System.PL
{
	public class frm_ProfessorNoteBook : dataAcess.BaseForm
	{
		private const string AccountQuery = "select * from tblaccounts where accounttype<>'رئيسي' ";
		private const string CurrencyQuery = "select convert(varchar,id) as id,currencyName as [اسم العملة] from tblCurrencies";
		private readonly Font summaryFont = new Font("Segoe UI", 8f, FontStyle.Bold);
		private ReadRequest openingRead;
		private ReadRequest accountRead;
		private ReadRequest reportRead;
		private Task lookupsLoad;
		private (SqlConnection Connection, long BranchId, string UserId)? lookupSession;
		private bool accountListReady;
		private bool refreshingAccountList;
		private bool summaryStylesPending;
		private bool closing;

		private static (SqlConnection Connection, long BranchId, string UserId) CurrentSession =>
			(dataAccessLayer.con, clsSettings.BranchID, clsSettings.userID);

		private bool LookupsReady => lookupSession == CurrentSession;
		private bool AccountSelectionReady => LookupsReady && accountListReady && accountRead == null;

		private sealed class ProfessorPrintRow : Cls_AccountReports
		{
			public long? accountID { get; set; }
		}

		private sealed class ReadRequest
		{
			private readonly CancellationTokenSource cancellation = new CancellationTokenSource();
			private Task cancellationTask;

			internal (SqlConnection Connection, long BranchId, string UserId) Session { get; } = CurrentSession;
			internal CancellationToken Token => cancellation.Token;
			internal bool SameSession => Session == CurrentSession;

			internal void CheckSession()
			{
				Token.ThrowIfCancellationRequested();
				if (!SameSession) throw new OperationCanceledException(Token);
			}

			internal void Cancel()
			{
				// SqlCommand.Cancel may have to wait for the provider, so keep it off the UI thread.
				cancellationTask ??= Task.Run(() =>
				{
					try { cancellation.Cancel(); }
					catch (AggregateException) { }
				});
			}

			internal async Task ReleaseAsync()
			{
				try
				{
					if (cancellationTask != null) await cancellationTask.ConfigureAwait(false);
				}
				finally { cancellation.Dispose(); }
			}
		}

		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dt = new DataTable();

		private DataTable dtAccounts;

		private DataTable dtCurrency = new DataTable();

		private DataTable dtCurrency2 = new DataTable();

		private int columns;

		private Cls_Permissions per = new Cls_Permissions();

		private string users2 = " ";

		private cls_login bl1 = new cls_login();

		private string ExchangePrice;

		private DataTable dtSort = new DataTable();

		private string selectdoctype;

		private string selectdocid;

		private string accountid;

		private string currency_select = "0";

		private DataTable ta = new DataTable();

		private ReportDataSource rs = new ReportDataSource();

		private CultureInfo culturex = new CultureInfo("ar-EG");

		private string RPT;

		private object ob;

		private DataTable dtTest = new DataTable();

		private (string AccountId, string AccountName, string Details) rptTitle;

		private IContainer components;

		private BalloonTip ballon;

		private SuperTabControl superTabControl1;

		private SuperTabControlPanel superTabControlPanel1;

		private DateTimePicker dtp_selected;

		private Label label1;

		private Label label3;

		private Button button2;

		private Button button6;

		private Button button7;

		private Button button8;

		private SuperTabItem superTabItem1;

		private ComboBoxEx cmb_currency;

		private ComboBoxEx cmb_showAccountType;

		private ComboBoxEx cmb_showType;

		private DateTimePicker dtp_selected2;

		private ListBox lb_accounts;

		private TextBox cmb_accounts;

		private ContextMenuStrip m;

		private ToolStripMenuItem copy;

		private ToolStripMenuItem setcolor;

		private ToolStripSeparator toolStripSeparator1;

		private ToolStripMenuItem sum;

		private ToolStripSeparator toolStripSeparator2;

		private ToolStripMenuItem rowIndex;

		private ToolStripMenuItem colIndex;

		private GroupBox groupBox1;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		private TableLayoutPanel tableLayoutPanel1;

		private ComboBoxEx cmb_branch;

		private Label label16;

		private DataGridViewX dgv_currency;

		private CheckBox chk_onaccount;

		private Label label2;

		public frm_ProfessorNoteBook()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.ConfigureReport(this, RefreshOpenReport, dgv_currency);
			AccountDirectoryUpdates.Watch(this, RefreshAccountList);
			dgv_currency.Scroll += (s, e) => QueueSummaryStyles();
			dgv_currency.SizeChanged += (s, e) => QueueSummaryStyles();
			dgv_currency.VisibleChanged += (s, e) => QueueSummaryStyles();
			dgv_currency.Sorted += (s, e) => QueueSummaryStyles();
			layoutSettings.checkTableLay(this);
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button3_Click_1(object sender, EventArgs e)
		{
			int count = dgv_currency.Rows.Count;
		}

		private void button4_Click(object sender, EventArgs e)
		{
			int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_currency.Rows.Count > 1 && cellCount > 0)
			{
				dgv_currency.CurrentRow.Index.Equals(dgv_currency.Rows.Count - 1);
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_currency.Rows.Count > 1)
			{
				printSelected(0);
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_currency.Rows.Count > 1 && cellCount > 0 && !dgv_currency.CurrentRow.Index.Equals(dgv_currency.Rows.Count - 1))
			{
				printSelected(1);
			}
		}

		private void button8_Click(object sender, EventArgs e)
		{
			getReport();
		}

		private void button9_Click(object sender, EventArgs e)
		{
			selectdoctype = "0";
			selectdocid = "0";
			if (dgv_currency.GetCellCount(DataGridViewElementStates.Selected) <= 0 || dgv_currency.CurrentRow.Index.Equals(dgv_currency.Rows.Count - 1))
			{
				selectdoctype = "0";
				selectdocid = "0";
				return;
			}
			try
			{
			}
			catch
			{
				selectdoctype = "0";
				selectdocid = "0";
			}
			if (selectdocid != "0" && selectdoctype != "0")
			{
				if (selectdoctype.Contains("شراء عملة"))
				{
					frm_container.get_container.شراءالعملاتToolStripMenuItem_Click(frm_container.get_container.شراءالعملاتToolStripMenuItem, e);
				}
				else if (selectdoctype.Contains("بيع عملة"))
				{
					frm_container.get_container.بيعالعملاتToolStripMenuItem_Click(frm_container.get_container.بيعالعملاتToolStripMenuItem, e);
				}
				else if (selectdoctype.Contains("قيد بسيط"))
				{
					frm_container.get_container.القيودالبسيطةToolStripMenuItem_Click(frm_container.get_container.القيودالبسيطةToolStripMenuItem, e);
				}
				else if (selectdoctype.Contains("قيد مزدوج"))
				{
					frm_container.get_container.القيودالمزدوجةToolStripMenuItem_Click(frm_container.get_container.القيودالمزدوجةToolStripMenuItem, e);
				}
				else if (selectdoctype.Contains("قبض عملاء"))
				{
					frm_container.get_container.سندقبضعملاءToolStripMenuItem_Click(frm_container.get_container.سندقبضعملاءToolStripMenuItem, e);
					frm_RecivingFound.get_frm_RecivingFound.refresh();
				}
				else if (selectdoctype.Contains("صرف عملاء"))
				{
					frm_container.get_container.سندصرفعملاءToolStripMenuItem_Click(frm_container.get_container.سندصرفعملاءToolStripMenuItem, e);
					frm_SpeandingFound.get_frm_SpeandingFound.refresh();
				}
			}
		}

		private void checkBoxX1_CheckedChanged(object sender, EventArgs e)
		{
			CheckBoxX checkBoxX = (CheckBoxX)sender;
			if (checkBoxX.Checked)
			{
				checkBoxX.TextColor = Color.Black;
			}
			else if (!checkBoxX.Checked)
			{
				checkBoxX.TextColor = Color.DarkGray;
			}
		}

		private void cmb_accounts_DoubleClick(object sender, EventArgs e)
		{
			new frm_SearshAccount(cmb_accounts.Text, sender).ShowDialog();
		}

		private void cmb_accounts_Enter(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.Moccasin;
		}

		private void cmb_accounts_Enter_1(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.Moccasin;
			lb_accounts.BackColor = Color.Moccasin;
		}

		private void cmb_accounts_Enter_3(object sender, EventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			textBox.BackColor = Color.Moccasin;
			textBox.SelectAll();
			lb_accounts.BackColor = Color.Moccasin;
			lb_accounts.SelectedItems.Clear();
			accountid = "0";
		}

		private void cmb_accounts_KeyDown_2(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Down)
			{
				if (!AccountSelectionReady || lb_accounts.Items.Count == 0)
				{
					e.SuppressKeyPress = true;
					return;
				}
				if (e.KeyCode == Keys.Down)
				{
					SendKeys.Send("{Enter}");
				}
				dataAcess.Presentation.NativeInputState.Focus(lb_accounts);
				lb_accounts.SetSelected(0, value: true);
				if (lb_accounts.SelectedIndex > -1)
				{
					accountid = lb_accounts.SelectedValue.ToString();
				}
				else
				{
					accountid = "0";
				}
			}
		}

		private void cmb_accounts_TextChanged_1(object sender, EventArgs e)
		{
			if (refreshingAccountList || !LookupsReady || closing || !chk_onaccount.Checked || !NativeInputState.Focused(cmb_accounts)) return;
			SearchAccounts(cmb_accounts.Text);
		}

		private async void SearchAccounts(string text)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			string pattern = text.Length == 0 ? null : AccountTypingSearch.NameLikePattern(text);
			var request = new ReadRequest();
			accountRead?.Cancel();
			accountRead = request;
			accountListReady = false;
			UpdateAccountControls();
			lb_accounts.ClearSelected();
			accountid = "0";
			DataTable rows = null;
			try
			{
				if (pattern != null) await Task.Delay(150, request.Token);
				if (!CanPublish(accountRead, request)) return;
				rows = await Task.Run(() => ReadAccountsAsync(request, pattern), request.Token);
				if (!CanPublish(accountRead, request) || !chk_onaccount.Checked || cmb_accounts.Text != text) return;
				BindAccounts(rows);
				rows = null;
				lb_accounts.ClearSelected();
				accountListReady = true;
			}
			catch (Exception)
			{
				// The account field stays available for another search.
			}
			finally
			{
				rows?.Dispose();
				if (ReferenceEquals(accountRead, request))
				{
					accountRead = null;
					if (!closing && !IsDisposed && !Disposing) UpdateAccountControls();
				}
				await request.ReleaseAsync();
			}
		}

		private void cmb_AccountsType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			if (cmb_showAccountType.SelectedIndex == 2)
			{
				cmb_currency.DataSource = dtCurrency;
				cmb_currency.DisplayMember = "اسم العملة";
				cmb_currency.ValueMember = "id";
			}
			else
			{
				cmb_currency.DataSource = dtCurrency2;
				cmb_currency.DisplayMember = "اسم العملة";
				cmb_currency.ValueMember = "id";
			}
		}

		private void cmb_AccountsType_SelectedValueChanged_1(object sender, EventArgs e)
		{
			items();
		}

		private void cmb_OneCurrency_Leave(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.White;
		}

		private void cmb_showAccountType_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				getReport();
			}
		}

		private void cmb_showAccountType_SelectedValueChanged(object sender, EventArgs e)
		{
			string mode = Convert.ToString(cmb_showAccountType.SelectedValue);
			if (string.IsNullOrEmpty(mode)) return;
			if (mode == "AllAccounts")
			{
				cmb_currency.Enabled = true;
				return;
			}
			if (cmb_currency.Items.Count > 0) cmb_currency.SelectedIndex = 0;
			cmb_currency.Enabled = false;
		}

		private void cmb_showType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			string mode = Convert.ToString(cmb_showType.SelectedValue);
			if (string.IsNullOrEmpty(mode)) return;
			if (mode == "between")
			{
				dtp_selected2.Visible = true;
				dtp_selected.Format = DateTimePickerFormat.Custom;
				dtp_selected.CustomFormat = "dd/MM/yyyy";
			}
			else if (mode != "OneMounth")
			{
				dtp_selected.Format = DateTimePickerFormat.Custom;
				dtp_selected.CustomFormat = "dd/MM/yyyy";
				dtp_selected2.Visible = false;
			}
			else
			{
				dtp_selected2.Visible = false;
				dtp_selected.Format = DateTimePickerFormat.Custom;
				dtp_selected.CustomFormat = " MM)MMM(yyyy";
			}
		}

		private void cmb_sorting_CheckedChanged(object sender, EventArgs e)
		{
			CheckBoxX checkBoxX = (CheckBoxX)sender;
			if (checkBoxX.Checked)
			{
				checkBoxX.TextColor = Color.Black;
			}
			else if (!checkBoxX.Checked)
			{
				checkBoxX.TextColor = Color.DarkGray;
			}
		}

		private void dgv_currency_KeyDown(object sender, KeyEventArgs e)
		{
			if ((e.KeyCode == Keys.Space || e.KeyCode == Keys.D) && dgv_currency.CurrentRow != null)
			{
				if (dgv_currency.CurrentRow.DefaultCellStyle.BackColor == Color.Yellow)
				{
					dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.White;
				}
				else
				{
					dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.Yellow;
				}
			}
		}

		private void dgv_currency_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right && dgv_currency.CurrentCell != null)
			{
				columns = 77528;
				if ((dgv_currency.CurrentCell.ColumnIndex < 2 && dgv_currency.CurrentCell.ColumnIndex > -1) || dgv_currency.Columns[dgv_currency.CurrentCell.ColumnIndex].HeaderText.Contains("المقابل مدين") || dgv_currency.Columns[dgv_currency.CurrentCell.ColumnIndex].HeaderText.Contains("المقابل دائن"))
				{
					columns = dgv_currency.CurrentCell.ColumnIndex;
				}
				if (dgv_currency.GetCellCount(DataGridViewElementStates.Selected) > 0)
				{
					Program.dal.ContextMenu(dgv_currency, columns, e.X, e.Y);
				}
			}
		}

		public void dgvColumnsResize()
		{
			try
			{
				dgv_currency.Columns[0].Width = 110;
				dgv_currency.Columns[1].Width = 110;
				dgv_currency.Columns[2].Width = 90;
				dgv_currency.Columns[3].Width = 200;
				dgv_currency.Columns[4].Width = 130;
				dgv_currency.Columns[5].Width = 130;
			}
			catch
			{
			}
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
			if (!(cmb_showType.Text != "خلال شهر"))
			{
				object[] array = new object[11]
				{
					cmb_showAccountType.Text,
					" بـالـ",
					cmb_currency.Text,
					" ",
					cmb_showType.Text,
					" (",
					dtp_selected.Value.Date.ToString("MMM", culturex),
					")",
					dtp_selected.Value.Date.Month,
					" سنة ",
					dtp_selected.Value.Date.ToString("yyyy", culturex)
				};
			}
		}

		private void dtp_selected2_Enter(object sender, EventArgs e)
		{
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		private void frm_ProfessorNoteBook_Activated(object sender, EventArgs e)
		{
		}

		private void frm_ProfessorNoteBook_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_ProfessorNoteBook_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
		}

		private void frm_ProfessorNoteBook_Shown(object sender, EventArgs e)
		{
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
			dgv_currency.ClearSelection();
			getReport();
		}

		private bool CanPublish(ReadRequest pending, ReadRequest request) =>
			ReferenceEquals(pending, request) && !closing && !IsDisposed && !Disposing &&
			request.SameSession && !request.Token.IsCancellationRequested;

		private static DataTable CheckTable(DataTable table, params string[] requiredColumns)
		{
			foreach (string column in requiredColumns)
			{
				if (table.Columns.Contains(column)) continue;
				string message = table.Columns.Contains("error") && table.Rows.Count > 0
					? Convert.ToString(table.Rows[0]["error"]) : "لم تكتمل بيانات تقرير دفتر الأستاذ العام.";
				table.Dispose();
				throw new InvalidOperationException(message);
			}
			return table;
		}

		private static async Task<DataTable> ReadAccountsAsync(ReadRequest request, string pattern = null)
		{
			using var references = BranchDataScope.UseReferenceData();
			request.CheckSession();
			string filter = AccountVisibility.And("id");
			request.CheckSession();
			DataTable table = pattern == null
				? await Requests.ReadOpeningRecordsAsync(AccountQuery + filter, request.Token).ConfigureAwait(false)
				: await Requests.ReadOpeningRecordsAsync(AccountQuery + " and accountname like @name " + filter,
					request.Token, new SqlParameter("@name", pattern)).ConfigureAwait(false);
			return CheckTable(table, "id", "accountname");
		}

		private async Task LoadLookupsAsync()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			var request = new ReadRequest();
			openingRead = request;
			DataTable accounts = null, currencies = null;
			try
			{
				var lookups = await Task.Run(async () =>
				{
					using var references = BranchDataScope.UseReferenceData();
					request.CheckSession();
					string permissionFilter = AccountVisibility.And("accountID");
					DataTable accountRows = await ReadAccountsAsync(request).ConfigureAwait(false);
					try
					{
						request.CheckSession();
						DataTable currencyRows = CheckTable(await Requests.ReadOpeningRecordsAsync(CurrencyQuery, request.Token)
							.ConfigureAwait(false), "id", "اسم العملة");
						return (Accounts: accountRows, Currencies: currencyRows, PermissionFilter: permissionFilter);
					}
					catch { accountRows.Dispose(); throw; }
				}, request.Token);
				accounts = lookups.Accounts;
				currencies = lookups.Currencies;
				if (!CanPublish(openingRead, request)) return;
				BindAccounts(accounts);
				accounts = null;
				if (chk_onaccount.Checked) lb_accounts.ClearSelected();
				BindLookups(currencies);
				currencies = null;
				users2 = lookups.PermissionFilter;
				lookupSession = request.Session;
				accountListReady = true;
				UpdateAccountControls();
			}
			finally
			{
				accounts?.Dispose();
				currencies?.Dispose();
				if (ReferenceEquals(openingRead, request)) openingRead = null;
				await request.ReleaseAsync();
			}
		}

		private void BindAccounts(DataTable accounts)
		{
			lb_accounts.BeginUpdate();
			try
			{
				lb_accounts.DisplayMember = "accountname";
				lb_accounts.ValueMember = "id";
				lb_accounts.DataSource = accounts;
			}
			finally { lb_accounts.EndUpdate(); }
			dtAccounts?.Dispose();
			dtAccounts = accounts;
		}

		private void BindLookups(DataTable currencies)
		{
			var currencyOptions = new DataTable();
			currencyOptions.Columns.Add("id");
			currencyOptions.Columns.Add("اسم العملة");
			currencyOptions.Rows.Add("0", "<<كـافة العملات>>");
			currencyOptions.Merge(currencies);
			dtCurrency.Dispose();
			dtCurrency2.Dispose();
			dtCurrency = currencies;
			dtCurrency2 = currencyOptions;
			cmb_currency.DisplayMember = "اسم العملة";
			cmb_currency.ValueMember = "id";
			cmb_currency.DataSource = dtCurrency2;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "OneDay";
			dataTable.Rows[0]["sho_diplay"] = "خلال يوم";
			dataTable.Rows.Add();
			dataTable.Rows[1]["sho_type"] = "toDay";
			dataTable.Rows[1]["sho_diplay"] = "حتى يوم";
			dataTable.Rows.Add();
			dataTable.Rows[2]["sho_type"] = "between";
			dataTable.Rows[2]["sho_diplay"] = "خلال الفترة من";
			dataTable.Rows.Add();
			dataTable.Rows[3]["sho_type"] = "OneMounth";
			dataTable.Rows[3]["sho_diplay"] = "خلال شهر";
			dataTable.Rows.Add();
			dataTable.Rows[4]["sho_type"] = "Oneyear";
			dataTable.Rows[4]["sho_diplay"] = "خلال سنة ";
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
			cmb_showType.DataSource = dataTable;
			items();
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "AllAccounts";
			dataTable2.Rows[0]["sho_diplay"] = "كشف تفصيلي";
			cmb_showAccountType.DisplayMember = "sho_diplay";
			cmb_showAccountType.ValueMember = "sho_type";
			cmb_showAccountType.DataSource = dataTable2;
		}

		public void get_selectAllAccountToOneCurrency()
		{
			try
			{
				if (cmb_currency.SelectedIndex >= 0)
				{
					ExchangePrice = "1";
					ExchangePrice = Requests.getData("select exchangeprice from tblcurrencies where id=" + cmb_currency.SelectedValue.ToString()).Rows[0][0].ToString();
				}
			}
			catch
			{
			}
		}

		public void get_selectCurrency()
		{
			try
			{
				if (cmb_currency.SelectedValue.ToString() != "0")
				{
					currency_select = "currencyid=" + cmb_currency.SelectedValue.ToString() + " and ";
				}
				else
				{
					currency_select = "";
				}
			}
			catch
			{
			}
		}

		private bool TryGetReportFilters(out (string Currency, string Date, string Account) filters,
			out (string AccountId, string AccountName, string Details) title)
		{
			filters = default;
			title = default;
			string currency = "", account = users2, selectedAccountId = null, selectedAccountName = null;
			if (chk_onaccount.Checked)
			{
				if (!AccountSelectionReady || lb_accounts.SelectedIndex < 0)
				{
					cls_Messages.Error_M("يجب اختيار الحساب بشكل صحيح");
					NativeInputState.Focus(cmb_accounts);
					return false;
				}
				selectedAccountId = Convert.ToString(lb_accounts.SelectedValue, CultureInfo.InvariantCulture);
				selectedAccountName = lb_accounts.Text;
				account = " and accountID in(" + selectedAccountId + ") ";
			}
			string details = " كافة العملات";
			if (cmb_currency.SelectedIndex > 0)
			{
				currency = " and currencyID=" + cmb_currency.SelectedValue;
				details = " بـ " + cmb_currency.Text;
			}

			DateTime date = dtp_selected.Value.Date;
			string mode = Convert.ToString(cmb_showType.SelectedValue);
			switch (mode)
			{
				case "toDay":
					details += " حتى تاريخ " + BusinessDate.Display(date);
					break;
				case "OneDay":
					details += " خلال تاريخ " + BusinessDate.Display(date);
					break;
				case "between":
					DateTime end = dtp_selected2.Value.Date;
					details += " خلال الفترة من " + BusinessDate.Display(date) + " الى " + BusinessDate.Display(end);
					break;
				case "OneMounth":
					details += " خلال شهر " + date.ToString("yyyy/MM", CultureInfo.InvariantCulture);
					break;
				case "Oneyear":
					details += " خلال سنة " + date.Year.ToString(CultureInfo.InvariantCulture);
					break;
				default:
					return false;
			}
			string dateFilter = " and " + ReportDateRange.ForMode(mode, date, dtp_selected2.Value).Predicate("thed") + " ";
			filters = (currency, dateFilter, account);
			title = (selectedAccountId, selectedAccountName, details);
			return true;
		}

		private void RefreshOpenReport()
		{
			if (!chk_onaccount.Checked || (AccountSelectionReady && lb_accounts.SelectedIndex >= 0)) getReport();
		}

		public async void getReport()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			if (closing || IsDisposed || Disposing) return;
			using var branchScope = BranchRecordScreen.Use(this);
			var request = new ReadRequest();
			reportRead?.Cancel();
			reportRead = request;
			UseWaitCursor = true;
			DataTable rows = null;
			Exception failure = null;
			try
			{
				if (!LookupsReady)
				{
					UpdateAccountControls();
					if (openingRead != null && !openingRead.SameSession)
					{
						openingRead.Cancel();
						lookupsLoad = null;
					}
					Task load = lookupsLoad ?? (lookupsLoad = LoadLookupsAsync());
					try { await load; }
					finally { if (ReferenceEquals(lookupsLoad, load)) lookupsLoad = null; }
				}
				if (!CanPublish(reportRead, request) || !LookupsReady ||
					!TryGetReportFilters(out var filters, out var title)) return;
				rows = await FinancialReportDataLoader.RunAsync("دفتر الأستاذ العام",
					session => ReadReport(session, filters), request.Token, commandTimeoutSeconds: 30);
				if (!CanPublish(reportRead, request) || ReportAccountRemoved(title)) return;

				var previous = dtTest;
				var rowSizing = dgv_currency.AutoSizeRowsMode;
				var headerSizing = dgv_currency.ColumnHeadersHeightSizeMode;
				dgv_currency.SuspendLayout();
				try
				{
					dgv_currency.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
					dgv_currency.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
					dgv_currency.DataSource = rows;
					dtTest = rows;
					rows = null;
					rptTitle = title;
					previous.Dispose();
					resizeColumns();
					dgv_currency.ClearSelection();
				}
				finally
				{
					dgv_currency.AutoSizeRowsMode = rowSizing;
					dgv_currency.ColumnHeadersHeightSizeMode = headerSizing;
					dgv_currency.ResumeLayout();
				}
				StyleVisibleSummaries();
			}
			catch (Exception error)
			{
				if (CanPublish(reportRead, request)) failure = error;
			}
			finally
			{
				rows?.Dispose();
				if (ReferenceEquals(reportRead, request))
				{
					reportRead = null;
					if (!closing && !IsDisposed && !Disposing) UseWaitCursor = false;
				}
				await request.ReleaseAsync();
			}
			if (failure != null && !closing && !IsDisposed && !Disposing && request.SameSession)
				cls_Messages.Error_M(failure.Message);
		}

		private static DataTable ReadReport(FinancialReportReadSession session, (string Currency, string Date, string Account) filters)
		{
			DataTable table = CheckTable(new salsePoints_databaseTables().ReadProfessor(session, filters.Currency, filters.Date, filters.Account),
				"accountID", "currencyID", "thenumber");
			try
			{
				DataColumn accountColumn = table.Columns["accountID"];
				foreach (DataRow row in table.Rows)
				{
					session.CancellationToken.ThrowIfCancellationRequested();
					if (row[accountColumn] is string code && (code == "-" || code == "+"))
						GridSummaryRows.Mark(row);
				}
				return table;
			}
			catch { table.Dispose(); throw; }
		}

		private void QueueSummaryStyles()
		{
			if (summaryStylesPending || closing || !dgv_currency.IsHandleCreated || dgv_currency.Disposing ||
				!dgv_currency.Visible || dgv_currency.DataSource == null) return;
			summaryStylesPending = true;
			dgv_currency.BeginInvoke(new Action(() =>
			{
				summaryStylesPending = false;
				StyleVisibleSummaries();
			}));
		}

		private void StyleVisibleSummaries()
		{
			if (closing || dgv_currency.IsDisposed || !dgv_currency.Visible ||
				!(dgv_currency.DataSource is DataTable table)) return;
			var view = table.DefaultView;
			var padding = new System.Windows.Forms.Padding(0, 4, 0, 10);
			int first = dgv_currency.FirstDisplayedScrollingRowIndex;
			int end = Math.Min(Math.Min(view.Count, dgv_currency.Rows.Count - 1),
				first + dgv_currency.DisplayedRowCount(true));
			for (int index = first; index >= 0 && index < end; index++)
			{
				DataRow row = view[index].Row;
				if (!GridSummaryRows.Contains(row)) continue;
				DataGridViewCellStyle style = dgv_currency.Rows[index].DefaultCellStyle;
				if (style.BackColor.IsEmpty)
					style.BackColor = Convert.ToString(row["accountID"]) == "-" ? Color.Moccasin : Color.LightGreen;
				if (style.Padding != padding) style.Padding = padding;
				if (!ReferenceEquals(style.Font, summaryFont)) style.Font = summaryFont;
			}
		}

		private void resizeColumns()
		{
			if (dgv_currency.Columns.Count > 1)
			{
				dgv_currency.Columns[5].Visible = false;
				dgv_currency.Columns["currencyID"].Visible = false;
				dgv_currency.Columns["accountID"].Visible = false;
				dgv_currency.Columns["thenumber"].Visible = false;
				dgv_currency.Columns[0].Width = 90;
				dgv_currency.Columns[1].Width = 120;
				dgv_currency.Columns[2].Width = 160;
				dgv_currency.Columns[3].Width = 90;
				dgv_currency.Columns[4].Width = 200;
				dgv_currency.Columns[6].Width = 120;
				dgv_currency.Columns[7].Width = 120;
				dgv_currency.Columns[8].Width = 90;
			}
		}

		public void items()
		{
			try
			{
				cmb_showType.Enabled = true;
			}
			catch
			{
			}
		}

		private void RefreshAccountList()
		{
			if (!LookupsReady) return;
			accountRead?.Cancel();
			accountRead = null;
			string previous = Convert.ToString(lb_accounts.SelectedValue);
			bool editingSearch = chk_onaccount.Checked && (previous.Length == 0 || cmb_accounts.Text != lb_accounts.Text);
			DataTable catalog = ReferenceData.Accounts("accounttype<>'رئيسي'", AccountVisibility.Report);
			if (editingSearch && !string.IsNullOrWhiteSpace(cmb_accounts.Text))
			{
				var matches = catalog.Clone();
				foreach (DataRow row in catalog.Rows)
					if (AccountTypingSearch.Matches(Convert.ToString(row["accountname"]), Convert.ToString(row["accountnumber"]), cmb_accounts.Text))
						matches.ImportRow(row);
				catalog = matches;
			}
			refreshingAccountList = true;
			try
			{
				BindAccounts(catalog);
				lb_accounts.ClearSelected();
				var selected = catalog.AsEnumerable().FirstOrDefault(row => Convert.ToString(row["id"]) == previous);
				if (selected != null) lb_accounts.SelectedValue = selected["id"];
				accountid = selected == null ? "0" : previous;
				if (!editingSearch && chk_onaccount.Checked) cmb_accounts.Text = selected == null ? "" : Convert.ToString(selected["accountname"]);
			}
			finally { refreshingAccountList = false; }
			accountListReady = true;
			UpdateAccountControls();
			if (ReportAccountRemoved(rptTitle))
			{
				dgv_currency.DataSource = null;
				dtTest.Dispose();
				dtTest = new DataTable();
				rptTitle = default;
			}
		}

		private static bool ReportAccountRemoved((string AccountId, string AccountName, string Details) title) =>
			title.AccountId != null && string.IsNullOrEmpty(AccountDirectoryUpdates.CurrentName(title.AccountId, title.AccountName));

		private void lb_accounts_Click(object sender, EventArgs e)
		{
			if (!AccountSelectionReady) return;
			try
			{
				if (lb_accounts.SelectedItems.Count <= 0)
				{
					accountid = "0";
					return;
				}
				cmb_accounts.Text = lb_accounts.GetItemText(lb_accounts.Items[lb_accounts.SelectedIndex]);
				accountid = lb_accounts.SelectedValue.ToString();
			}
			catch
			{
			}
		}

		private void lb_accounts_DoubleClick(object sender, EventArgs e)
		{
			if (!AccountSelectionReady) return;
			ob = cmb_accounts;
			if (lb_accounts.SelectedIndex > -1)
			{
				new frm_SearshAccount(lb_accounts.GetItemText(lb_accounts.SelectedItem), ob).ShowDialog();
			}
		}

		private void lb_accounts_Enter(object sender, EventArgs e)
		{
			((ListBox)sender).BackColor = Color.Moccasin;
		}

		private void lb_accounts_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (!AccountSelectionReady)
				{
					e.SuppressKeyPress = true;
					return;
				}
				if (lb_accounts.SelectedIndex > -1)
				{
					accountid = lb_accounts.SelectedValue.ToString();
					return;
				}
				MessageBox.Show("يجب اختيار حساب", "كشف حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				accountid = "0";
				dataAcess.Presentation.NativeInputState.Focus(cmb_accounts);
				if (dgv_currency.DataSource == null)
				{
					dgv_currency.Rows.Clear();
					dgv_currency.Refresh();
				}
			}
		}

		private void lb_accounts_Leave(object sender, EventArgs e)
		{
			((ListBox)sender).BackColor = Color.White;
		}

		public void printSelected(int type)
		{
			try
			{
				var heading = rptTitle;
				string CurrentTitle()
				{
					string name = AccountDirectoryUpdates.CurrentName(heading.AccountId, heading.AccountName);
					return "تقرير حسابات دفتر الاستاذ" + (string.IsNullOrEmpty(name) ? "" : " لحساب " + name) + heading.Details;
				}
				string title = CurrentTitle();
				int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
				ListBox listBox = new ListBox();
				int num = 0;
				int num2;
				if (cellCount <= 0 || type <= 0)
				{
					num2 = dgv_currency.Rows.Count - 1;
				}
				else
				{
					for (int num3 = cellCount - 1; num3 >= 0; num3--)
					{
						for (int i = 0; i < listBox.Items.Count; i++)
						{
							if (listBox.Items[i].Equals(dgv_currency.SelectedCells[num3].RowIndex.ToString()))
							{
								num++;
							}
						}
						if (num <= 0)
						{
							listBox.Items.Add(dgv_currency.SelectedCells[num3].RowIndex.ToString());
						}
						else
						{
							num = 0;
						}
					}
					num2 = listBox.Items.Count;
				}
				var list = new List<ProfessorPrintRow>();
				for (int j = 0; j < num2; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					var row = dgv_currency.Rows[index];
					var record = row.DataBoundItem as DataRowView;
					string accountKey = Convert.ToString(record?["accountID"], CultureInfo.InvariantCulture);
					var cls_AccountReports = new ProfessorPrintRow
					{
						accountID = long.TryParse(accountKey, NumberStyles.Integer, CultureInfo.InvariantCulture, out long id) && id > 0 ? id : (long?)null,
						maden = row.Cells["مدين"].Value.ToString(),
						daen = row.Cells["دائن"].Value.ToString(),
						currency = row.Cells["العملة"].Value.ToString(),
						accountname = row.Cells["اسم الحساب"].Value.ToString(),
						notes = row.Cells["نوع المستند"].Value.ToString(),
						date = Convert.ToString(row.Cells["التاريخ"].FormattedValue),
						username = clsSettings.userName,
						statue = row.Cells["رقم المستند"].Value.ToString(),
						total = row.Cells["رقم القيد"].Value.ToString()
					};
					cls_AccountReports.time = DateTime.Now.ToString("T");
					cls_AccountReports.type = title;
					cls_AccountReports.ExchangeNameA = Program.dal.ExchangeNameA;
					cls_AccountReports.ExchangeNameE = Program.dal.ExchangeNameE;
					cls_AccountReports.AddressA = Program.dal.AddressA;
					cls_AccountReports.AddressE = Program.dal.AddressE;
					cls_AccountReports.Tell = Program.dal.Tell;
					list.Add(cls_AccountReports);
				}
				RPT = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".ProfessorRpt.rdlc";
				rs.Name = "DataSet1";
				rs.Value = list;
				if (!Station_System.Properties.Settings.Default.showDoc)
				{
					new Cls_print().PrintWithoutShow(RPT, rs);
					return;
				}
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = RPT;
				DisplayNumbers.SetPrintAccountText(frm_ShowReport.reportViewer1.LocalReport, "type", CurrentTitle);
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}



		private void text_leav(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
		}

		private void txt_amount_KeyPress(object sender, KeyPressEventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			if (char.IsControl(e.KeyChar))
			{
				return;
			}
			if (char.IsDigit(e.KeyChar) || e.KeyChar == '.')
			{
				if (e.KeyChar != '.' || !textBox.Text.Contains("."))
				{
					ballon.CloseBalloon();
					return;
				}
				e.Handled = true;
				ballon.SetBalloonCaption(textBox, "لايمكن تكرار الفاصلة العشرية");
				ballon.SetBalloonText(textBox, "ارقام فقط");
				ballon.ShowBalloon(textBox);
				dataAcess.Presentation.NativeInputState.Focus(textBox);
			}
			else
			{
				e.Handled = true;
				ballon.SetBalloonCaption(textBox, "ارقام فقط !!");
				ballon.SetBalloonText(textBox, "لايمكن اضافة حروف في هذا الحقل");
				ballon.ShowBalloon(textBox);
				dataAcess.Presentation.NativeInputState.Focus(textBox);
			}
		}

		private void chk_onaccount_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_onaccount.Checked)
			{
				chk_onaccount.ForeColor = Color.Black;
			}
			else
			{
				chk_onaccount.ForeColor = Color.Gray;
				accountRead?.Cancel();
				accountRead = null;
			}
			UpdateAccountControls();
			lb_accounts.ClearSelected();
			lb_accounts.SelectedIndex = -1;
			if (cmb_accounts.Enabled)
			{
				NativeInputState.Focus(cmb_accounts);
				if (!accountListReady) SearchAccounts(cmb_accounts.Text);
			}
		}

		private void UpdateAccountControls()
		{
			cmb_accounts.Enabled = chk_onaccount.Checked && LookupsReady;
			lb_accounts.Enabled = chk_onaccount.Checked && AccountSelectionReady;
		}

		private void CancelPendingReads()
		{
			if (closing) return;
			closing = true;
			openingRead?.Cancel();
			accountRead?.Cancel();
			reportRead?.Cancel();
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			CancelPendingReads();
			base.OnFormClosed(e);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				CancelPendingReads();
				components?.Dispose();
			}
			base.Dispose(disposing);
			if (disposing)
			{
				summaryFont?.Dispose();
				dtAccounts?.Dispose();
				dtCurrency?.Dispose();
				dtCurrency2?.Dispose();
				dtTest?.Dispose();
			}
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_ProfessorNoteBook));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.superTabControl1 = new DevComponents.DotNetBar.SuperTabControl();
			this.superTabControlPanel1 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.chk_onaccount = new System.Windows.Forms.CheckBox();
			this.cmb_accounts = new System.Windows.Forms.TextBox();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label16 = new System.Windows.Forms.Label();
			this.lb_accounts = new System.Windows.Forms.ListBox();
			this.dtp_selected2 = new System.Windows.Forms.DateTimePicker();
			this.button6 = new System.Windows.Forms.Button();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button8 = new System.Windows.Forms.Button();
			this.cmb_showAccountType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button7 = new System.Windows.Forms.Button();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button2 = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.superTabItem1 = new DevComponents.DotNetBar.SuperTabItem();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.m = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.copy = new System.Windows.Forms.ToolStripMenuItem();
			this.setcolor = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.sum = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
			this.rowIndex = new System.Windows.Forms.ToolStripMenuItem();
			this.colIndex = new System.Windows.Forms.ToolStripMenuItem();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgv_currency = new DevComponents.DotNetBar.Controls.DataGridViewX();
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).BeginInit();
			this.superTabControl1.SuspendLayout();
			this.superTabControlPanel1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.m.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			base.SuspendLayout();
			this.superTabControl1.ControlBox.CloseBox.Name = "";
			this.superTabControl1.ControlBox.MenuBox.Name = "";
			this.superTabControl1.ControlBox.Name = "";
			this.superTabControl1.ControlBox.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[2]
			{
				this.superTabControl1.ControlBox.CloseBox,
				this.superTabControl1.ControlBox.MenuBox
			});
			this.superTabControl1.Controls.Add(this.superTabControlPanel1);
			this.superTabControl1.Location = new System.Drawing.Point(4, 11);
			this.superTabControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.superTabControl1.Name = "superTabControl1";
			this.superTabControl1.ReorderTabsEnabled = true;
			this.superTabControl1.SelectedTabFont = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.superTabControl1.SelectedTabIndex = 0;
			this.superTabControl1.Size = new System.Drawing.Size(568, 206);
			this.superTabControl1.TabFont = new System.Drawing.Font("Tahoma", 8f);
			this.superTabControl1.TabIndex = 248;
			this.superTabControl1.Tabs.AddRange(new DevComponents.DotNetBar.BaseItem[1] { this.superTabItem1 });
			this.superTabControl1.Text = "superTabControl1";
			this.superTabControl1.TextAlignment = DevComponents.DotNetBar.eItemAlignment.Far;
			this.superTabControlPanel1.Controls.Add(this.groupBox1);
			this.superTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel1.Location = new System.Drawing.Point(0, 25);
			this.superTabControlPanel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.superTabControlPanel1.Name = "superTabControlPanel1";
			this.superTabControlPanel1.Size = new System.Drawing.Size(568, 181);
			this.superTabControlPanel1.TabIndex = 1;
			this.superTabControlPanel1.TabItem = this.superTabItem1;
			this.groupBox1.BackColor = Station_System.Properties.Settings.Default.backColor;
			this.groupBox1.Controls.Add(this.chk_onaccount);
			this.groupBox1.Controls.Add(this.cmb_accounts);
			this.groupBox1.Controls.Add(this.cmb_branch);
			this.groupBox1.Controls.Add(this.label16);
			this.groupBox1.Controls.Add(this.lb_accounts);
			this.groupBox1.Controls.Add(this.dtp_selected2);
			this.groupBox1.Controls.Add(this.button6);
			this.groupBox1.Controls.Add(this.cmb_currency);
			this.groupBox1.Controls.Add(this.button8);
			this.groupBox1.Controls.Add(this.cmb_showAccountType);
			this.groupBox1.Controls.Add(this.button7);
			this.groupBox1.Controls.Add(this.cmb_showType);
			this.groupBox1.Controls.Add(this.button2);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.dtp_selected);
			this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox1.Location = new System.Drawing.Point(0, 0);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox1.Size = new System.Drawing.Size(568, 181);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.chk_onaccount.AutoSize = true;
			this.chk_onaccount.Font = new System.Drawing.Font("Segoe UI", 7f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_onaccount.ForeColor = System.Drawing.Color.Gray;
			this.chk_onaccount.Location = new System.Drawing.Point(196, 21);
			this.chk_onaccount.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.chk_onaccount.Name = "chk_onaccount";
			this.chk_onaccount.Size = new System.Drawing.Size(72, 16);
			this.chk_onaccount.TabIndex = 1026;
			this.chk_onaccount.Text = "حساب واحد";
			this.chk_onaccount.UseVisualStyleBackColor = true;
			this.chk_onaccount.CheckedChanged += new System.EventHandler(chk_onaccount_CheckedChanged);
			this.cmb_accounts.Enabled = false;
			this.cmb_accounts.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_accounts.Location = new System.Drawing.Point(9, 19);
			this.cmb_accounts.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.cmb_accounts.Name = "cmb_accounts";
			this.cmb_accounts.Size = new System.Drawing.Size(185, 20);
			this.cmb_accounts.TabIndex = 1025;
			this.cmb_accounts.TextChanged += new System.EventHandler(cmb_accounts_TextChanged_1);
			this.cmb_accounts.DoubleClick += new System.EventHandler(cmb_accounts_DoubleClick);
			this.cmb_accounts.Enter += new System.EventHandler(cmb_accounts_Enter_3);
			this.cmb_accounts.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown_2);
			this.cmb_branch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_branch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_branch.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_branch.DisplayMember = "Text";
			this.cmb_branch.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_branch.Enabled = false;
			this.cmb_branch.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_branch.FocusHighlightEnabled = true;
			this.cmb_branch.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_branch.ForeColor = System.Drawing.Color.Black;
			this.cmb_branch.FormattingEnabled = true;
			this.cmb_branch.ItemHeight = 19;
			this.cmb_branch.Location = new System.Drawing.Point(275, 40);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch.Size = new System.Drawing.Size(220, 25);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1016;
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = System.Drawing.Color.Black;
			this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label16.Location = new System.Drawing.Point(498, 43);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(34, 13);
			this.label16.TabIndex = 1017;
			this.label16.Text = "الفـرع";
			this.lb_accounts.Enabled = false;
			this.lb_accounts.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lb_accounts.FormattingEnabled = true;
			this.lb_accounts.Location = new System.Drawing.Point(9, 40);
			this.lb_accounts.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.lb_accounts.Name = "lb_accounts";
			this.lb_accounts.ScrollAlwaysVisible = true;
			this.lb_accounts.Size = new System.Drawing.Size(185, 134);
			this.lb_accounts.TabIndex = 1019;
			this.lb_accounts.Click += new System.EventHandler(lb_accounts_Click);
			this.lb_accounts.DoubleClick += new System.EventHandler(lb_accounts_DoubleClick);
			this.lb_accounts.Enter += new System.EventHandler(lb_accounts_Enter);
			this.lb_accounts.KeyDown += new System.Windows.Forms.KeyEventHandler(lb_accounts_KeyDown);
			this.lb_accounts.Leave += new System.EventHandler(lb_accounts_Leave);
			this.dtp_selected2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected2.Location = new System.Drawing.Point(275, 82);
			this.dtp_selected2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.dtp_selected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected2.Name = "dtp_selected2";
			this.dtp_selected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected2.Size = new System.Drawing.Size(109, 20);
			this.dtp_selected2.TabIndex = 1015;
			this.dtp_selected2.Visible = false;
			this.dtp_selected2.Enter += new System.EventHandler(dtp_selected2_Enter);
			this.dtp_selected2.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button6.Image = (System.Drawing.Image)resources.GetObject("button6.Image");
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(310, 109);
			this.button6.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(98, 32);
			this.button6.TabIndex = 77;
			this.button6.Text = "طباعة الكل";
			this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(button6_Click);
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmb_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency.FocusHighlightEnabled = true;
			this.cmb_currency.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 15;
			this.cmb_currency.Location = new System.Drawing.Point(387, 82);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.Size = new System.Drawing.Size(109, 21);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 1014;
			this.cmb_currency.SelectedIndexChanged += new System.EventHandler(cmb_AccountsType_SelectedIndexChanged_1);
			this.cmb_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button8.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button8.Image = Station_System.Properties.Resources.Sync1;
			this.button8.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button8.Location = new System.Drawing.Point(408, 109);
			this.button8.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(87, 32);
			this.button8.TabIndex = 11;
			this.button8.Text = "تحــــديث";
			this.button8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button8.UseVisualStyleBackColor = true;
			this.button8.Click += new System.EventHandler(button8_Click);
			this.cmb_showAccountType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showAccountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_showAccountType.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.cmb_showAccountType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_showAccountType.FocusHighlightEnabled = true;
			this.cmb_showAccountType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_showAccountType.FormattingEnabled = true;
			this.cmb_showAccountType.ItemHeight = 19;
			this.cmb_showAccountType.Location = new System.Drawing.Point(275, 19);
			this.cmb_showAccountType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.cmb_showAccountType.Name = "cmb_showAccountType";
			this.cmb_showAccountType.PopupCloseButtonVisible = false;
			this.cmb_showAccountType.PreservePopupSize = false;
			this.cmb_showAccountType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_showAccountType.Size = new System.Drawing.Size(220, 25);
			this.cmb_showAccountType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_showAccountType.TabIndex = 1014;
			this.cmb_showAccountType.SelectedIndexChanged += new System.EventHandler(cmb_AccountsType_SelectedIndexChanged_1);
			this.cmb_showAccountType.SelectedValueChanged += new System.EventHandler(cmb_showAccountType_SelectedValueChanged);
			this.cmb_showAccountType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button7.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button7.Image = (System.Drawing.Image)resources.GetObject("button7.Image");
			this.button7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button7.Location = new System.Drawing.Point(201, 109);
			this.button7.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(110, 32);
			this.button7.TabIndex = 88;
			this.button7.Text = "طباعة المحدد";
			this.button7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button7.UseVisualStyleBackColor = true;
			this.button7.Click += new System.EventHandler(button7_Click);
			this.cmb_showType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showType.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmb_showType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_showType.FocusHighlightEnabled = true;
			this.cmb_showType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.ItemHeight = 15;
			this.cmb_showType.Location = new System.Drawing.Point(387, 61);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(109, 21);
			this.cmb_showType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_showType.TabIndex = 1014;
			this.cmb_showType.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged_1);
			this.cmb_showType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button2.Image = Station_System.Properties.Resources.Exit;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(201, 141);
			this.button2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(294, 32);
			this.button2.TabIndex = 553;
			this.button2.Text = "خـــروج";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = System.Drawing.Color.Black;
			this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label2.Location = new System.Drawing.Point(498, 66);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(33, 13);
			this.label2.TabIndex = 212;
			this.label2.Text = "الفترة";
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = System.Drawing.Color.Black;
			this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label3.Location = new System.Drawing.Point(498, 85);
			this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(42, 13);
			this.label3.TabIndex = 212;
			this.label3.Text = "العمــلة";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(498, 22);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(65, 13);
			this.label1.TabIndex = 1011;
			this.label1.Text = "نــوع الكشف";
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected.Location = new System.Drawing.Point(275, 62);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(109, 20);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.ValueChanged += new System.EventHandler(dtp_selected_ValueChanged);
			this.dtp_selected.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.superTabItem1.AttachedControl = this.superTabControlPanel1;
			this.superTabItem1.GlobalItem = false;
			this.superTabItem1.Name = "superTabItem1";
			this.superTabItem1.Text = "تفاصيل التقرير";
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.m.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.m.ImageScalingSize = new System.Drawing.Size(22, 22);
			this.m.Items.AddRange(new System.Windows.Forms.ToolStripItem[7] { this.copy, this.setcolor, this.toolStripSeparator1, this.sum, this.toolStripSeparator2, this.rowIndex, this.colIndex });
			this.m.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Table;
			this.m.Name = "m";
			this.m.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
			this.m.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.m.Size = new System.Drawing.Size(261, 136);
			this.copy.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.copy.Name = "copy";
			this.copy.ShortcutKeyDisplayString = "Ctrl + C";
			this.copy.ShortcutKeys = System.Windows.Forms.Keys.C | System.Windows.Forms.Keys.Control;
			this.copy.Size = new System.Drawing.Size(260, 22);
			this.copy.Text = "نســــــخ";
			this.setcolor.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.setcolor.Name = "setcolor";
			this.setcolor.ShortcutKeyDisplayString = "Space  or  Ctrl+D";
			this.setcolor.Size = new System.Drawing.Size(260, 22);
			this.setcolor.Text = "وضع علامة للصف";
			this.toolStripSeparator1.AutoSize = false;
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new System.Drawing.Size(257, 6);
			this.sum.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.sum.Name = "sum";
			this.sum.ShortcutKeyDisplayString = "Ctrl+S";
			this.sum.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
			this.sum.Size = new System.Drawing.Size(260, 22);
			this.sum.Text = "اجمالي المحــــــدد";
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new System.Drawing.Size(257, 6);
			this.rowIndex.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.rowIndex.Name = "rowIndex";
			this.rowIndex.Size = new System.Drawing.Size(260, 22);
			this.rowIndex.Text = "عرض رقم الصـــــف";
			this.colIndex.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.colIndex.Name = "colIndex";
			this.colIndex.Size = new System.Drawing.Size(260, 22);
			this.colIndex.Text = "عرض رقم العمــــود";
			this.groupBox3.BackColor = Station_System.Properties.Settings.Default.backColor;
			this.groupBox3.Controls.Add(this.superTabControl1);
			this.groupBox3.Location = new System.Drawing.Point(697, 34);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox3.Size = new System.Drawing.Size(583, 228);
			this.groupBox3.TabIndex = 256;
			this.groupBox3.TabStop = false;
			this.panelEx2.CanvasColor = System.Drawing.Color.FromArgb(191, 219, 255);
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx2, 2);
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 2);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(1278, 28);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.Alpha = 170;
			this.panelEx2.Style.BackColor1.Color = System.Drawing.Color.FromArgb(191, 219, 255);
			this.panelEx2.Style.BackColor2.Color = System.Drawing.Color.FromArgb(191, 219, 255);
			this.panelEx2.Style.BackgroundImageAlpha = 30;
			this.panelEx2.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx2.Style.ForeColor.Color = System.Drawing.Color.Navy;
			this.panelEx2.Style.GradientAngle = 255;
			this.panelEx2.Style.UseMnemonic = false;
			this.panelEx2.TabIndex = 237;
			this.panelEx2.Text = "تقرير دفتر الاستاذ العام";
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.Azure;
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox3, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.panelEx2, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1282, 473);
			this.tableLayoutPanel1.TabIndex = 1016;
			this.dgv_currency.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgv_currency.BackgroundColor = System.Drawing.Color.Azure;
			this.dgv_currency.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.RaisedVertical;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 7, 0, 7);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
			this.dgv_currency.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv_currency.Location = new System.Drawing.Point(3, 34);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
			this.dgv_currency.RowHeadersVisible = false;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dgv_currency.RowTemplate.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
			this.dgv_currency.RowTemplate.Height = 26;
			this.dgv_currency.Size = new System.Drawing.Size(689, 437);
			this.dgv_currency.TabIndex = 1029;
			this.dgv_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(dgv_currency_KeyDown);
			this.dgv_currency.MouseClick += new System.Windows.Forms.MouseEventHandler(dgv_currency_MouseClick);
			base.AcceptButton = this.button8;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button2;
			base.ClientSize = new System.Drawing.Size(1282, 473);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			base.Name = "frm_ProfessorNoteBook";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "تقرير دفتر الاستاذ العام";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.Activated += new System.EventHandler(frm_ProfessorNoteBook_Activated);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_ProfessorNoteBook_FormClosing);
			base.Load += new System.EventHandler(frm_ProfessorNoteBook_Load);
			base.Shown += new System.EventHandler(frm_ProfessorNoteBook_Shown);
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).EndInit();
			this.superTabControl1.ResumeLayout(false);
			this.superTabControlPanel1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.m.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			base.ResumeLayout(false);
		}
	}
}
