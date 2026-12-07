using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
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
		private string date_type;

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

		private string AccountsException;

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

		private string accountID;

		private string rptTitle = "";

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
				if (lb_accounts.Items.Count == 0)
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
			if (!dataAcess.Presentation.NativeInputState.Focused(cmb_accounts))
			{
				return;
			}
			try
			{
				DataTable dataTable = new DataTable();
				if (cmb_accounts.Text == "")
				{
					dataTable = Requests.getData("select * from tblaccounts where accounttype<>'رئيسي' " + users2);
					lb_accounts.DataSource = dataTable;
					lb_accounts.DisplayMember = dataTable.Columns[2].ToString();
					lb_accounts.ValueMember = dataTable.Columns[0].ToString();
					lb_accounts.SelectedItems.Clear();
					accountid = "0";
				}
				else
				{
					dataTable = Requests.GetDataWithParameters("select * from tblaccounts where accountname like @name and accounttype<>'رئيسي' " + users2,
						new SqlParameter("@name", AccountTypingSearch.NameLikePattern(cmb_accounts.Text)));
					if (!dataTable.Columns.Contains("accountname")) return;
					lb_accounts.DataSource = dataTable;
					lb_accounts.DisplayMember = dataTable.Columns[2].ToString();
					lb_accounts.ValueMember = dataTable.Columns[0].ToString();
					lb_accounts.SelectedItems.Clear();
					accountid = "0";
				}
			}
			catch
			{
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
			if (cmb_showAccountType.SelectedValue.ToString() == "AllAccounts" && cmb_showAccountType.SelectedValue.ToString() != "ByAllCurrencies")
			{
				cmb_currency.Enabled = true;
				return;
			}
			cmb_currency.SelectedIndex = 0;
			cmb_currency.Enabled = false;
		}

		private void cmb_showType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			if (cmb_showType.SelectedValue.ToString() == "between")
			{
				dtp_selected2.Visible = true;
				dtp_selected.Format = DateTimePickerFormat.Custom;
				dtp_selected.CustomFormat = "dd/MM/yyyy";
			}
			else if (cmb_showType.SelectedValue.ToString() != "OneMounth")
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
			if (e.KeyCode == Keys.Space || e.KeyCode == Keys.D)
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
			if (e.Button == MouseButtons.Right)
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
			get_accounts2();
			get_accounts();
			dgv_currency.ClearSelection();
			if (!clsSettings.userGroupName.Contains("مدراء النظام"))
			{
				cmb_branch.Text = clsSettings.userGroupName;
				cmb_branch.Enabled = false;
			}
			else
			{
				cmb_branch.Enabled = true;
			}
			getUsers2();
			getReport();
		}

		public void get_accounts()
		{
			dtCurrency = Requests.getData("select convert(varchar,id) as id,currencyName as [اسم العملة] from tblCurrencies");
			dtCurrency2.Columns.Add("id");
			dtCurrency2.Columns.Add("اسم العملة");
			dtCurrency2.Rows.Add();
			dtCurrency2.Rows[0]["id"] = 0;
			dtCurrency2.Rows[0]["اسم العملة"] = "<<كـافة العملات>>";
			dtCurrency2.Merge(dtCurrency);
			cmb_currency.DataSource = dtCurrency2;
			cmb_currency.DisplayMember = "اسم العملة";
			cmb_currency.ValueMember = "id";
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
			cmb_showType.DataSource = dataTable;
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
			items();
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "AllAccounts";
			dataTable2.Rows[0]["sho_diplay"] = "كشف تفصيلي";
			cmb_showAccountType.DataSource = dataTable2;
			cmb_showAccountType.DisplayMember = "sho_diplay";
			cmb_showAccountType.ValueMember = "sho_type";
		}

		public void get_accounts2()
		{
			new DataTable();
			getAcclountsList();
			bl1.getBranches(cmb_branch);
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

		public void get_showType()
		{
			try
			{
				currency_select = "";
				rptTitle = "تقرير حسابات دفتر الاستاذ ";
				accountID = "";
				if (cmb_branch.SelectedIndex > 0)
				{
					accountID = users2;
				}
				if (chk_onaccount.Checked)
				{
					if (lb_accounts.SelectedIndex < 0)
					{
						cls_Messages.Error_M("يجب اختيار الحساب بشكل صحيح");
						dataAcess.Presentation.NativeInputState.Focus(cmb_accounts);
						return;
					}
					accountID = " and accountID in(" + lb_accounts.SelectedValue.ToString() + ") ";
					rptTitle = rptTitle + " لحساب " + lb_accounts.Text;
				}
				if (cmb_currency.SelectedIndex > 0)
				{
					currency_select = " and currencyID=" + cmb_currency.SelectedValue;
					rptTitle = rptTitle + "بـ " + cmb_currency.Text;
				}
				else
				{
					rptTitle += " كافة العملات";
				}
				if (cmb_showType.SelectedValue.ToString() == "toDay")
				{
					DateTime date = dtp_selected.Value.Date;
					date_type = " and convert(varchar,thed,103)<='" + date.ToString("dd/MM/yyyy") + "' ";
					rptTitle = rptTitle + " حتى تاريخ " + date.ToString("yyyy/MM/dd");
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneDay")
				{
					DateTime date2 = dtp_selected.Value.Date;
					date_type = " and convert(varchar,thed,103)='" + date2.ToString("dd/MM/yyyy") + "' ";
					rptTitle = rptTitle + " خلال تاريخ " + date2.ToString("yyyy/MM/dd");
				}
				else if (cmb_showType.SelectedValue.ToString() == "between")
				{
					dtp_selected2.Visible = true;
					string[] array = new string[5] { " and convert(varchar,thed,103) between '", null, null, null, null };
					array[1] = dtp_selected.Value.Date.ToString("dd/MM/yyyy");
					array[2] = "' and '";
					array[3] = dtp_selected2.Value.Date.ToString("dd/MM/yyyy");
					array[4] = "' ";
					date_type = string.Concat(array);
					rptTitle = rptTitle + " خلال الفترة من " + dtp_selected.Value.Date.ToString("yyyy/MM/dd") + " الى " + dtp_selected2.Value.Date.ToString("yyyy/MM/dd");
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneMounth")
				{
					DateTime date3 = dtp_selected.Value.Date;
					date_type = " and month(thed)='" + date3.Month + "' ";
					rptTitle = rptTitle + " خلال شهر " + date3.ToString("yyyy/MM");
				}
				else if (cmb_showType.SelectedValue.ToString() == "Oneyear")
				{
					DateTime date4 = dtp_selected.Value.Date;
					date_type = " and year(thed)='" + date4.Year + "' ";
					rptTitle = rptTitle + " خلال سنة " + date4.ToString("yyyy");
				}
				rptTitle = rptTitle + " " + cmb_branch.Text;
			}
			catch
			{
			}
		}

		public void getAcclountsList()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			dtAccounts = new DataTable();
			dtAccounts = Requests.getData("select * from tblaccounts where accounttype<>'رئيسي' " + users2.Replace("accountID", "id"));
			lb_accounts.DataSource = dtAccounts;
			lb_accounts.DisplayMember = "accountname";
			lb_accounts.ValueMember = "id";
			cmb_accounts.Text = "";
		}

		public void getReport()
		{
			try
			{
				get_showType();
				salsePoints_databaseTables salsePoints_databaseTables = new salsePoints_databaseTables();
				dtTest = Requests.getData(salsePoints_databaseTables.pro1(currency_select, date_type, accountID));
				if ((dtTest.Rows.Count <= 0 && dtTest.Columns.Count <= 0) || dtTest.Columns.Count == 1)
				{
					Program.dal.ExecuteCommandWithoutTransaction(salsePoints_databaseTables.checkserver());
					dtTest = Requests.getData(salsePoints_databaseTables.pro1(currency_select, date_type, accountID));
				}
				if (dtTest.Columns.Contains("accountID"))
					foreach (DataRow row in dtTest.Rows)
						if (row["accountID"].ToString() == "-" || row["accountID"].ToString() == "+") dataAcess.Presentation.GridSummaryRows.Mark(row);
				dgv_currency.DataSource = dtTest;
				resizeColumns();
				if (dgv_currency.Rows.Count > 1)
				{
					for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
					{
						if (dgv_currency.Rows[i].Cells["accountID"].Value != null && dgv_currency.Rows[i].Cells["accountID"].Value.ToString().Contains("-"))
						{
							dgv_currency.Rows[i].DefaultCellStyle.BackColor = Color.Moccasin;
							dgv_currency.Rows[i].DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 4, 0, 10);
							dgv_currency.Rows[i].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
						}
						else if (dgv_currency.Rows[i].Cells["accountID"].Value != null && dgv_currency.Rows[i].Cells["accountID"].Value.ToString().Contains("+"))
						{
							dgv_currency.Rows[i].DefaultCellStyle.BackColor = Color.LightGreen;
							dgv_currency.Rows[i].DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 4, 0, 10);
							dgv_currency.Rows[i].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
						}
					}
				}
				dgv_currency.ClearSelection();
			}
			catch (Exception ex)
			{
				cls_Messages.Error_M(ex.Message);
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

		private void lb_accounts_Click(object sender, EventArgs e)
		{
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
				if (lb_accounts.SelectedIndex > -1)
				{
					accountid = lb_accounts.SelectedValue.ToString();
					return;
				}
				MessageBox.Show("يجب اختيار حساب", "كشف حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				accountid = "0";
				dataAcess.Presentation.NativeInputState.Focus(cmb_accounts);
				dgv_currency.Rows.Clear();
				dgv_currency.Refresh();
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
				List<Cls_AccountReports> list = new List<Cls_AccountReports>();
				list.Clear();
				for (int j = 0; j < num2; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					Cls_AccountReports cls_AccountReports = new Cls_AccountReports
					{
						maden = dgv_currency.Rows[index].Cells["مدين"].Value.ToString(),
						daen = dgv_currency.Rows[index].Cells["دائن"].Value.ToString(),
						currency = dgv_currency.Rows[index].Cells["العملة"].Value.ToString(),
						accountname = dgv_currency.Rows[index].Cells["اسم الحساب"].Value.ToString(),
						notes = dgv_currency.Rows[index].Cells["نوع المستند"].Value.ToString(),
						date = dgv_currency.Rows[index].Cells["التاريخ"].Value.ToString(),
						username = clsSettings.userName,
						statue = dgv_currency.Rows[index].Cells["رقم المستند"].Value.ToString(),
						total = dgv_currency.Rows[index].Cells["رقم القيد"].Value.ToString()
					};
					cls_AccountReports.time = DateTime.Now.ToString("T");
					cls_AccountReports.type = rptTitle;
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
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void setAccountsException()
		{
			if (Program.groupUser_id == 1)
			{
				AccountsException = "";
			}
			else
			{
				AccountsException = " accountid not in(" + bl.AccountsException + ") and ";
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
				dataAcess.Presentation.NativeInputState.Focus(cmb_accounts);
			}
			else
			{
				chk_onaccount.ForeColor = Color.Gray;
			}
			cmb_accounts.Enabled = chk_onaccount.Checked;
			lb_accounts.Enabled = chk_onaccount.Checked;
			lb_accounts.ClearSelected();
			lb_accounts.SelectedIndex = -1;
		}

		private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
		{
			getUsers2();
			if (cmb_branch.Enabled)
			{
				getAcclountsList();
			}
		}

		private void getUsers2()
		{
			users2 = " ";
			if (cmb_branch.SelectedIndex < 0)
			{
				users2 = " ";
			}
			else if (cmb_branch.Enabled)
			{
				if (cmb_branch.SelectedIndex == 0)
				{
					users2 = " ";
				}
				else
				{
					users2 = bl1.getsList_OFAccount(cmb_branch.SelectedValue.ToString(), "accountID");
				}
			}
			else if (cmb_branch.SelectedIndex > 0)
			{
				users2 = bl1.getsList_OFAccount(Program.groupUser_id.ToString(), "accountID");
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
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
			this.cmb_branch.SelectedIndexChanged += new System.EventHandler(cmb_branch_SelectedIndexChanged);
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
