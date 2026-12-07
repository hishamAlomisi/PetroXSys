using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using DevComponents.Editors;
using Microsoft.Reporting.WinForms;
using Station_System.BL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;

namespace Station_System.PL
{
	public class frm_SpeandingFound : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private static frm_SpeandingFound frms;

		private string printsCounts;

		private int p;

		private ReportDataSource rs = new ReportDataSource();

		private DataTable dt = new DataTable();

		private cls_login bl1 = new cls_login();

		private string result;

		private double process_id;

		private DataTable dtCheckAmount;

		private bool ckeck;

		private int selected;

		private string s;

		private string dateType;

		private string usersType;

		private string where;

		private string accID;

		private DataTable dtFonds = new DataTable();

		private DataTable dtBrokens = new DataTable();

		private int test;

		private DataTable dtsd;

		private DataTable dtsd2;

		private CultureInfo culturez = new CultureInfo("en-US");

		private string colName;

		private string cellsValue;

		private string cellsNewValues;

		private int rowIndex;

		private string rowsIndex;

		private Cls_Permissions per = new Cls_Permissions();

		private string users;

		private string accounts;

		private int click = 1;

		private int clickSecond;

		private string senderNumber = "0";

		private DataTable dtFromAccounts = new DataTable();

		private DataTable dtRows = new DataTable();

		private string currentTime = "";

		private IContainer components;

		private Button button5;

		private Button button1;

		private Button button3;

		private Button btn_delete;

		private Button button2;

		private Button btn_update;

		private Button btn_add;

		private TextBoxX txt_notes;

		private TextBoxX txt_from_acco_id;

		private TextBoxX txt_number;

		private TextBoxX txt_amount;

		private ComboBoxEx cmb_from_account;

		private ComboBoxEx cmb_currency;

		private DateTimePicker dtp2;

		private ComboBoxEx cmb_show;

		private DateTimePicker dtp_date;

		private TextBoxX txt_to_acco_id;

		private ComboBoxEx cmb_to_account;

		private BalloonTip ballon;

		private TextBoxX textBoxX1;

		private ComboBoxEx cmbPayMethod;

		private ComboBoxEx comboBoxEx2;

		private ComboItem comboItem1;

		private ComboItem comboItem2;

		private ComboBoxEx cmb_monawlat;

		private Button button4;

		private ButtonX buttonUser;

		private ComboBoxEx cmb_branch;

		private DataGridViewX dgv_currency;

		private TableLayoutPanel tableLayoutPanel2;

		private GroupBox groupBox5;

		private PanelEx panelEx1;

		private Label label2;

		private Label label3;

		private Label label4;

		private Label label5;

		private Label label6;

		private Label label7;

		private Label label8;

		private Label label9;

		private Label label12;

		private Label label13;

		private Label label23;

		private Label label24;

		private GroupBox groupBox6;

		public static frm_SpeandingFound get_frm_SpeandingFound
		{
			get
			{
				if (frms == null)
				{
					frms = new frm_SpeandingFound();
					frms.FormClosed += frm_formclosed;
				}
				return frms;
			}
		}

		public frm_SpeandingFound()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			selected = 0;
			frms = this;
		}

		public frm_SpeandingFound(string theNumber)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			senderNumber = theNumber;
		}

		public void add_new()
		{
			try
			{
				if (!(txt_amount.Text != "") || !(txt_to_acco_id.Text != "") || !(txt_from_acco_id.Text != "") || !(cmb_from_account.Text != "") || !(cmb_currency.Text != "") || cmb_from_account.SelectedIndex <= -1 || cmb_to_account.SelectedIndex <= -1 || cmb_currency.SelectedIndex <= -1)
				{
					MessageBox.Show("يجب تعبئة كافة الحقول", "سند صرف عملاء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					if (((txt_number.Text != "" || txt_number.Text.Length != 0) && MessageBox.Show("انت على وشك اضافة سند قد يكون مكرر\nهل ترغب بالمتابعة على اية حال؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No))
					{
						return;
					}
					currentTime = "";
					string[] array = new string[14]
					{
						clsSettings.userID.ToString(),
						dtp_date.Value.Date.ToString("M/d/yyyy"),
						txt_notes.Text,
						"insert",
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null
					};
					currentTime = DateTime.Now.ToString();
					array[4] = currentTime;
					array[5] = DateTime.Now.Year.ToString();
					array[6] = txt_amount.Text;
					array[7] = cmb_currency.SelectedValue.ToString();
					array[8] = txt_from_acco_id.Text;
					array[9] = cmb_from_account.Text;
					array[10] = txt_to_acco_id.Text;
					array[11] = cmb_to_account.Text;
					array[12] = "0";
					array[13] = cmb_monawlat.Text;
					try { result = bl.AddEdite_Found(array, "sp_AddSpeandingFound"); }
					catch (Exception ex) { MessageBox.Show(ex.Message); return; }
					if (Convert.ToInt32(result) > 0)
					{
						try
						{
							currentTime = " where tblSpending.EnterTime like '%" + currentTime + "%' ";
							s = "not";
							refresh();
							return;
						}
						finally
						{
							if (Station_System.Properties.Settings.Default.AutoPrint && dtRows.Rows.Count > 0)
							{
								print_fun(dtRows.Rows.Count - 1);
							}
						}
					}
					MessageBox.Show(result, " صرف عملاء", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch
			{
				MessageBox.Show(result, "سند صرف ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (cmb_monawlat.Text.Length > 2000)
			{
				MessageBox.Show("لايمكن ان يحتوي حقل المناولة على اكثر من 2000 حرفا\u064b", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_monawlat);
			}
			else if (cmb_to_account.SelectedIndex <= -1)
			{
				MessageBox.Show("اسم الحساب هذا غير صحيح", "سند صرف ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_to_account);
			}
			else
			{
				if (!bl.checkAccountProteced(cmb_to_account))
				{
					return;
				}
				if (cmb_from_account.SelectedIndex <= -1)
				{
					MessageBox.Show("اسم الحساب هذا غير صحيح", "سند صرف ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_from_account);
				}
				else
				{
					if (!bl.checkAccountProteced(cmb_from_account))
					{
						return;
					}
					if (cmb_currency.SelectedIndex <= -1)
					{
						MessageBox.Show("خطأ في اختيار عملة", "سند صرف ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						dataAcess.Presentation.NativeInputState.Focus(cmb_currency);
						return;
					}
					dtsd2 = new DataTable();
					dtsd2 = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
					if (dtsd2.Rows.Count > 0 && dtsd2.Columns.Count > 1)
					{
						MessageBox.Show(" لايمكن الاضافة بهذا التاريخ بسبب قيود اقفال العمليات  ", "سند صرف ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (DateTime.Now.Date.ToString("M/d/yyyy") == dtp_date.Value.Date.ToString("M/d/yyyy"))
					{
						add_new();
					}
					else if (MessageBox.Show("انت على وشك الاضافة بتاريخ مختلف \n هل تريد المتابعة ؟", " صرف عملاء", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						add_new();
					}
				}
			}
		}

		private void btn_delete_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				if (!bl.checkAccountProteced(cmb_to_account) || !bl.checkAccountProteced(cmb_from_account))
				{
					return;
				}
				dtsd = new DataTable();
				dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dgv_currency.CurrentRow.Cells[7].Value?.ToString() + "' ORDER BY tblLockProsesses. id DESC");
				if (dtsd.Rows.Count > 0 && dtsd.Columns.Count > 1)
				{
					MessageBox.Show(" لايمكن الحذف بسبب قيود اقفال العمليات  ", "سند صرف ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف سند صرف ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes && process_id != 0.0)
				{
					result = bl.deleted(process_id.ToString(), "speanding");
					getColumnsName();
					string docid = dgv_currency.CurrentRow.Cells[0].Value.ToString();
					string columnsName = colName;
					string description = cellsValue;
					string descriptionNew = cellsNewValues;
					string thedate = dtp_date.Value.Date.ToString("M/d/yyyy");
					string userid = clsSettings.userID.ToString();
					DateTime now = DateTime.Now;
					Program.dal.insertAll_intoHistory(docid, "حذف", "سند صرف عملاء", columnsName, description, descriptionNew, thedate, userid, now.ToString());
					if (!(result != "-1") || !(result != "0"))
					{
						MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "سند صرف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					del();
					MessageBox.Show("  تمت العملية بنجاح", "سند صرف ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					clrar();
				}
			}
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (cmb_monawlat.Text.Length > 2000)
			{
				MessageBox.Show("لايمكن ان يحتوي حقل المناولة على اكثر من 2000 حرفا\u064b", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_monawlat);
			}
			else if (cmb_to_account.SelectedIndex <= -1)
			{
				MessageBox.Show("اسم الحساب هذا غير صحيح", "سند صرف ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_to_account);
			}
			else
			{
				if (!bl.checkAccountProteced(cmb_to_account))
				{
					return;
				}
				if (cmb_from_account.SelectedIndex <= -1)
				{
					MessageBox.Show("اسم الحساب هذا غير صحيح", "سند صرف ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_from_account);
				}
				else
				{
					if (!bl.checkAccountProteced(cmb_from_account))
					{
						return;
					}
					if (cmb_currency.SelectedIndex <= -1)
					{
						MessageBox.Show("خطأ في اختيار عملة", "سند صرف ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						dataAcess.Presentation.NativeInputState.Focus(cmb_currency);
						return;
					}
					dtsd = new DataTable();
					dtsd2 = new DataTable();
					dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dgv_currency.CurrentRow.Cells[7].Value?.ToString() + "' ORDER BY tblLockProsesses. id DESC");
					dtsd2 = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
					if ((dtsd.Rows.Count > 0 && dtsd.Columns.Count > 1) || (dtsd2.Rows.Count > 0 && dtsd2.Columns.Count > 1))
					{
						MessageBox.Show(" لايمكن اتمام عملية التعديل بسبب قيود اقفال العمليات  ", "تعديل سند صرف عملاء", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (events.DetectDateTimeFormat(dgv_currency.CurrentRow.Cells[7].Value, culturez).ToString("M/d/yyyy") == dtp_date.Value.Date.ToString("M/d/yyyy"))
					{
						edit();
					}
					else if (MessageBox.Show("انت على وشك الاضافة بتاريخ مختلف \n هل تريد المتابعة ؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						edit();
					}
				}
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				currentTime = "";
				s = cmb_show.SelectedValue.ToString();
				refresh();
			}
			catch
			{
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			string searsh = "SELECT     dbo.tblSpending.entryid AS الرقم, dbo.tblSpending.ThePay AS الدفع,round( dbo.tblSpending.PayAmount,3) AS [مبلغ الدفع],                        dbo.tblCurrencies.CurrencyName AS [عملة الدفع],Round( dbo.tblSpending.AccountAmount,3) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب],                        dbo.tblAccounts.AccountName AS [اسم الحساب],convert(varchar,convert(datetime,dbo.tblSpending.TheDate),103)  AS التاريخ, dbo.tblSpending.Notes AS ملاحظات,                        dbo.tblSpending.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblSpending.ChequeNumber AS [رقم الشيك],                         dbo.tblSpending.ChequeDate AS [تاريخ الشيك], dbo.tblSpending.ChequeBank AS [اسم البنك], dbo.tblUsers.UserName AS المستخدم,                        dbo.tblSpending.Prints AS الطبعات, dbo.tblSpending.EnterTime AS [وقت الإدخال] FROM         dbo.tblSpending INNER JOIN                       dbo.tblCurrencies ON dbo.tblSpending.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSpending.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN                       dbo.tblAccounts ON dbo.tblSpending.FromAccountID = dbo.tblAccounts.ID INNER JOIN                       dbo.tblAccounts tblAccounts_1 ON dbo.tblSpending.ToAccountID = tblAccounts_1.ID INNER JOIN                       dbo.tblUsers ON dbo.tblSpending.UserID = dbo.tblUsers.ID where tblSpending.id<> " + users + " order by tblSpending.id";
			new frm_Searsh(dgv_currency, searsh, Text).ShowDialog();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (dtRows.Rows.Count > 0 && dgv_currency.CurrentCell.RowIndex < dgv_currency.Rows.Count - 1)
			{
				print_fun(dgv_currency.CurrentCell.RowIndex);
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void buttonUser_Click(object sender, EventArgs e)
		{
			ButtonX buttonX = (ButtonX)sender;
			if (buttonX.Tag != null && buttonX.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", buttonX.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			currentTime = "";
			if (!buttonUser.Checked)
			{
				buttonUser.Checked = true;
			}
			else
			{
				buttonUser.Checked = false;
			}
			refresh();
		}


		private void cmb_account2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmb_to_account.SelectedIndex > -1)
			{
				txt_to_acco_id.Text = cmb_to_account.SelectedValue.ToString();
			}
		}

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
			try
			{
				txt_to_acco_id.Text = "";
				if (cmb_to_account.SelectedIndex >= 0)
				{
					txt_to_acco_id.Text = cmb_to_account.SelectedValue.ToString();
				}
			}
			catch
			{
			}
		}

		private void cmb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmb_from_account.SelectedIndex > -1)
			{
				txt_from_acco_id.Text = cmb_from_account.SelectedValue.ToString();
			}
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
			txt_from_acco_id.Text = "";
			if (cmb_from_account.SelectedIndex >= 0)
			{
				txt_from_acco_id.Text = cmb_from_account.SelectedValue.ToString();
			}
		}

		private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
		{
			getUsers();
			if (cmb_branch.SelectedIndex >= 0)
			{
				get_SelectBranch_accounts();
			}
		}

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_currency_SelectedValueChanged(object sender, EventArgs e)
		{
			if (cmb_currency.SelectedIndex >= 0 && test > 0)
			{
				getBrocks();
			}
		}

		private void cmb_from_account_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		private void cmb_show_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				s = cmb_show.SelectedValue.ToString();
			}
			catch
			{
			}
		}

		private void cmb_to_account_Click(object sender, EventArgs e)
		{
			try
			{
				if (click != 2 || clickSecond != Convert.ToInt16(DateTime.Now.Second))
				{
					click = 2;
					clickSecond = Convert.ToInt16(DateTime.Now.Second);
				}
				else
				{
					click = 1;
					new frm_SearshAccount(((ComboBox)sender).Text, sender).ShowDialog();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void cmb_to_account_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		public void del()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].Cells[0].Value.ToString().Equals(txt_number.Text))
					{
						dgv_currency.Rows.Remove(dgv_currency.Rows[i]);
						process_id = 0.0;
						txt_number.Text = "";
						txt_amount.Text = "";
						cmb_currency.Text = "";
						cmb_from_account.Text = "";
						cmb_to_account.Text = clsSettings.FoundName;
					}
				}
				dgv_currency.Refresh();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (selected == 0)
			{
				select();
				selected++;
			}
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			currentTime = "";
			s = "not";
			refresh();
		}

		public void edit()
		{
			try
			{
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (txt_number.Text == null)
				{
					MessageBox.Show("يجب   اختيار سجل اولا\u064b", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (dialogResult == DialogResult.Yes && txt_amount.Text != "" && txt_to_acco_id.Text != "" && txt_from_acco_id.Text != "" && cmb_from_account.Text != "" && cmb_currency.Text != "" && cmb_from_account.SelectedIndex > -1 && cmb_to_account.SelectedIndex > -1 && cmb_currency.SelectedIndex > -1)
				{
					string[] parameters = new string[14]
					{
						clsSettings.userID.ToString(),
						dtp_date.Value.Date.ToString("M/d/yyyy"),
						txt_notes.Text,
						"update",
						DateTime.Now.ToString(),
						DateTime.Now.Year.ToString(),
						txt_amount.Text,
						cmb_currency.SelectedValue.ToString(),
						txt_from_acco_id.Text,
						cmb_from_account.Text,
						txt_to_acco_id.Text,
						cmb_to_account.Text,
						txt_number.Text,
						cmb_monawlat.Text
					};
					try { result = bl.AddEdite_Found(parameters, "sp_AddSpeandingFound"); }
					catch (Exception ex) { MessageBox.Show(ex.Message); return; }
					getColumnsName();
					rowIndex = dgv_currency.CurrentRow.Index;
					if (Convert.ToInt32(result) <= 0)
					{
						MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل سند صرف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					getNewValue();
					string docid = rowsIndex;
					string columnsName = colName;
					string description = cellsValue;
					string descriptionNew = cellsNewValues;
					string thedate = DateTime.Now.ToString("M/d/yyyy", culturez);
					string userid = clsSettings.userID.ToString();
					DateTime now = DateTime.Now;
					Program.dal.insertAll_intoHistory(docid, "تعديل", "سند صرف عملاء", columnsName, description, descriptionNew, thedate, userid, now.ToString());
					MessageBox.Show("تمت العملية بنجــــــاح", "تعديل سند صرف عملاء", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					clrar();
				}
			}
			catch
			{
			}
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		private void frm_buy_currencies_Load(object sender, EventArgs e)
		{
		}

		private static void frm_formclosed(object sender, FormClosedEventArgs e)
		{
			frms = null;
		}

		private void frm_sell_currencies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_SpeandingFound_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_SpeandingFound_Load(object sender, EventArgs e)
		{
			accounts = "";
			users = "";
			applayPermissions.getFormPermission(this);
			dtp_date.Format = DateTimePickerFormat.Custom;
			dtp_date.CustomFormat = "dd/MM/yyyy";
			test = 0;
			dtp2.Format = DateTimePickerFormat.Custom;
			dtp2.CustomFormat = "dd/MM/yyyy";
			get_currency_accounts();
			get_accounts();
			s = "not";
			if (!clsSettings.userGroupName.Contains("مدراء النظام"))
			{
				cmb_branch.Text = clsSettings.userGroupName;
				cmb_branch.Enabled = false;
			}
			else
			{
				cmb_branch.Enabled = true;
			}
			getUsers();
			if (cmb_branch.SelectedIndex >= 0)
			{
				get_SelectBranch_accounts();
			}
			refresh();
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
			clrar();
		}

		private void frm_SpeandingFound_Shown(object sender, EventArgs e)
		{
			cmbPayMethod.Text = cmbPayMethod.Items[0].ToString();
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
			dgv_currency.ClearSelection();
			if (senderNumber != "" && senderNumber != "0")
			{
				refresh();
			}
			clrar();
		}

		public void get_accounts()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			dtFromAccounts = bl.getBranch_Accounts("");
			cmb_from_account.DataSource = dtFromAccounts;
			cmb_from_account.DisplayMember = dtFromAccounts.Columns[2].ToString();
			cmb_from_account.ValueMember = dtFromAccounts.Columns[0].ToString();
			dtBrokens.Clear();
			dtBrokens = bl.getBranch_Accounts("and accountnumber like '" + accID + "%' and accountnumber<>'" + accID + "'");
			dtFonds = new DataTable();
			ComboBox comboBox = new ComboBox();
			cls_gets.getFounds(comboBox, Program.groupUser_id.ToString());
			dtFonds = (DataTable)comboBox.DataSource;
			cmb_to_account.DataSource = dtFonds;
			cmb_to_account.DisplayMember = dtFonds.Columns[2].ToString();
			cmb_to_account.ValueMember = dtFonds.Columns[0].ToString();
			cmb_to_account.Text = clsSettings.FoundName;
			cmb_monawlat.Text = "";
			cmb_from_account.SelectedIndex = -1;
			cmb_from_account.Text = "";
		}

		public void get_currency_accounts()
		{
			new DataTable();
			dt = bl.get_currences("sp_get_currency", "null");
			cmb_currency.DataSource = dt;
			cmb_currency.DisplayMember = dt.Columns[1].ToString();
			cmb_currency.ValueMember = dt.Columns[0].ToString();
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "datetime";
			dataTable.Rows[0]["sho_diplay"] = "حسب تاريخ";
			dataTable.Rows.Add();
			dataTable.Rows[1]["sho_type"] = "null";
			dataTable.Rows[1]["sho_diplay"] = "كافة السجلات";
			cmb_show.DataSource = dataTable;
			cmb_show.DisplayMember = "sho_diplay";
			cmb_show.ValueMember = "sho_type";
			bl1.getBranches(cmb_branch);
			test++;
		}

		public void get_SelectBranch_accounts()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				accID = "";
				accID = Station_System.Properties.Settings.Default.brockID;
				new DataTable();
				dtFromAccounts = new DataTable();
				cmb_to_account.DataSource = null;
				cmb_from_account.DataSource = null;
				dtFonds = new DataTable();
				dtBrokens.Clear();
				if (cmb_branch.SelectedIndex != 0)
				{
					string lst = bl1.get_accountsList(cmb_branch.SelectedValue.ToString());
					ComboBox comboBox = new ComboBox();
					cls_gets.getFounds(comboBox, cmb_branch.SelectedValue.ToString());
					dtFonds = (DataTable)comboBox.DataSource;
					dtFromAccounts = Requests.getData("select * from tblAccounts where accountType<>'رئيسي' " + accounts);
					dtBrokens = bl.getselect_Accounts("and accountnumber like '" + accID + "%' and accountnumber<>'" + accID + "'", lst);
				}
				else
				{
					string lst2 = "";
					ComboBox comboBox2 = new ComboBox();
					cls_gets.getFounds(comboBox2, "1");
					dtFonds = (DataTable)comboBox2.DataSource;
					dtFromAccounts = bl.getselect_Accounts("", lst2);
					dtBrokens = bl.getselect_Accounts("and accountnumber like '" + accID + "%' and accountnumber<>'" + accID + "'", lst2);
				}
				cmb_to_account.DataSource = dtFonds;
				cmb_to_account.DisplayMember = dtFonds.Columns[2].ToString();
				cmb_to_account.ValueMember = dtFonds.Columns[0].ToString();
				cmb_to_account.Text = clsSettings.FoundName;
				if (cmb_currency.SelectedIndex >= 0 && test > 0)
				{
					getBrocks();
				}
				cmb_from_account.DataSource = dtFromAccounts;
				cmb_from_account.DisplayMember = dtFromAccounts.Columns[2].ToString();
				cmb_from_account.ValueMember = dtFromAccounts.Columns[0].ToString();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void getBrocks()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			accID = "";
			if (Convert.ToInt32(cmb_currency.SelectedValue.ToString()) > 4)
			{
				cmb_to_account.DataSource = dtBrokens;
			}
			else
			{
				cmb_to_account.DataSource = dtFonds;
			}
			cmb_to_account.DisplayMember = "accountName";
			cmb_to_account.ValueMember = "id";
		}

		public void getColumnsName()
		{
			colName = dgv_currency.Columns[0].HeaderText.ToString();
			cellsValue = dgv_currency.CurrentRow.Cells[0].Value.ToString();
			cellsNewValues = "";
			for (int i = 1; i < dgv_currency.Columns.Count; i++)
			{
				colName = colName + "$" + dgv_currency.Columns[i].HeaderText.ToString();
				cellsValue = cellsValue + "$" + dgv_currency.CurrentRow.Cells[i].Value;
			}
		}

		public void getColumnsName2(int rowIndex)
		{
			colName = dgv_currency.Columns[0].HeaderText.ToString();
			cellsValue = dgv_currency.Rows[rowIndex].Cells[0].Value.ToString();
			cellsNewValues = "";
			for (int i = 1; i < dgv_currency.Columns.Count; i++)
			{
				colName = colName + "," + dgv_currency.Columns[i].HeaderText.ToString();
				cellsValue = cellsValue + "," + dgv_currency.Rows[rowIndex].Cells[i].Value;
			}
		}

		public void getNewValue()
		{
			if (dgv_currency.GetCellCount(DataGridViewElementStates.Selected) <= 0 || dgv_currency.CurrentRow.Index == dgv_currency.Rows.Count - 1)
			{
				return;
			}
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].Cells[0].Value.ToString().Equals(txt_number.Text))
					{
						dtsd = new DataTable();
						dtsd = gets();
						rowsIndex = dgv_currency.Rows[i].Cells[0].Value.ToString();
						cellsNewValues = dgv_currency.Rows[i].Cells[0].Value.ToString();
						for (int j = 1; j < dgv_currency.Columns.Count; j++)
						{
							dgv_currency.Rows[i].Cells[j].Value = dtsd.Rows[0][j];
							cellsNewValues = cellsNewValues + "$" + dtsd.Rows[0][j];
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public DataTable gets()
		{
			try
			{
				string query = "SELECT     dbo.tblSpending.entryid AS الرقم, dbo.tblSpending.ThePay AS الدفع,round( dbo.tblSpending.PayAmount,3) AS [مبلغ الدفع],                        dbo.tblCurrencies.CurrencyName AS [عملة الدفع],Round( dbo.tblSpending.AccountAmount,3) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب],                        dbo.tblAccounts.AccountName AS [اسم الحساب], convert(varchar,convert(datetime,dbo.tblSpending.TheDate),103)  AS التاريخ, dbo.tblSpending.Notes AS ملاحظات,                        dbo.tblSpending.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblSpending.ChequeNumber AS [رقم الشيك],                         dbo.tblSpending.ChequeDate AS [تاريخ الشيك], dbo.tblSpending.ChequeBank AS [اسم البنك], dbo.tblUsers.UserName AS المستخدم,                        dbo.tblSpending.Prints AS الطبعات, dbo.tblSpending.EnterTime AS [وقت الإدخال] FROM         dbo.tblSpending INNER JOIN                       dbo.tblCurrencies ON dbo.tblSpending.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSpending.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN                       dbo.tblAccounts ON dbo.tblSpending.FromAccountID = dbo.tblAccounts.ID INNER JOIN                       dbo.tblAccounts tblAccounts_1 ON dbo.tblSpending.ToAccountID = tblAccounts_1.ID INNER JOIN                       dbo.tblUsers ON dbo.tblSpending.UserID = dbo.tblUsers.ID where dbo.tblSpending.entryid=" + process_id;
				dtsd = new DataTable();
				dtsd = Requests.getData(query);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return dtsd;
		}

		private void getUsers()
		{
			accounts = "";
			users = "";
			if (cmb_branch.SelectedIndex < 0)
			{
				users = "775288883";
			}
			else if (cmb_branch.Enabled)
			{
				if (cmb_branch.SelectedIndex != 0)
				{
					users = bl1.getsList_OFAcc(cmb_branch.SelectedValue.ToString());
				}
				else
				{
					users = "";
				}
			}
			else if (cmb_branch.SelectedIndex > 0)
			{
				users = bl1.getsList_OFAcc(Program.groupUser_id.ToString());
			}
			if (users != "" && users != string.Empty)
			{
				accounts = " and id in(" + users + ") ";
				users = " and (tblSpending.ToAccountID in(" + users + ") or tblSpending.FromAccountID in(" + users + "))";
			}
		}

		private void label1_Click(object sender, EventArgs e)
		{
		}

		private void label4_Click(object sender, EventArgs e)
		{
		}

		private void label5_Click(object sender, EventArgs e)
		{
		}

		private void panelEx1_Click(object sender, EventArgs e)
		{
		}

		private void print_fun(int rowIndex)
		{
			if ((button4.Tag != null && button4.Tag.ToString().Contains("false")) || rowIndex < 0)
			{
				return;
			}
			process_id = Convert.ToDouble(dtRows.Rows[rowIndex][0].ToString());
			txt_number.Text = process_id.ToString();
			if (process_id == 0.0)
			{
				MessageBox.Show("قم بتحديد صف لطباعته");
				return;
			}
			p = 0;
			if (dtRows.Rows[rowIndex][15].ToString().Equals(""))
			{
				return;
			}
			printsCounts = dtRows.Rows[rowIndex][15].ToString();
			if (printsCounts.Equals("null") || printsCounts.Equals("0"))
			{
				p = 0;
				printsCounts = "";
				prints(rowIndex);
				return;
			}
			p = Convert.ToInt32(dtRows.Rows[rowIndex][15].ToString());
			if (p > 0 && MessageBox.Show("لقد قمت بطباعة هذا السند من قبل \n هل تريد طباعة نسخة مكررة؟", "طباعة سند صرف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				printsCounts = "نسخة مكررة" + p;
				prints(rowIndex);
			}
		}

		public void prints(int rowIndex)
		{
			try
			{
				List<Cls_PassDataToReport> list = new List<Cls_PassDataToReport>();
				list.Clear();
				ToWord toWord = new ToWord(dataAcess.DisplayNumbers.ReadAmount(dtRows.Rows[rowIndex][2]), Program.dal.Currencys(dtRows.Rows[rowIndex][3].ToString()));
				list.Add(new Cls_PassDataToReport
				{
					number = dtRows.Rows[rowIndex][0].ToString(),
					amount = FormatNumber(Convert.ToDouble(dtRows.Rows[rowIndex][2].ToString())),
					currency = dtRows.Rows[rowIndex][3].ToString(),
					accountname = dtRows.Rows[rowIndex][6].ToString(),
					accountname2 = dtRows.Rows[rowIndex][9].ToString(),
					notes = dtRows.Rows[rowIndex][8].ToString(),
					date = dtRows.Rows[rowIndex][7].ToString(),
					username = dtRows.Rows[rowIndex][14].ToString(),
					det1 = "اصرفوا لـلأخ:",
					det2 = "صرف من حسابه لدينا ",
					stringAmount = toWord.ConvertToArabic().ToString(),
					time = dtRows.Rows[rowIndex][16].ToString(),
					type = "سند صرف عملاء نقدا\u064b",
					ExchangeNameA = Program.dal.ExchangeNameA,
					ExchangeNameE = Program.dal.ExchangeNameE,
					AddressA = Program.dal.AddressA,
					AddressE = Program.dal.AddressE,
					Tell = Program.dal.Tell,
					prints = printsCounts
				});
				rs.Name = "DataSet1";
				rs.Value = list;
				if (Station_System.Properties.Settings.Default.bondsRptSmall)
				{
					Cls_print.prints(rs, "Station_System." + Station_System.Properties.Settings.Default.RptName + ".SpindingRpt_Small.rdlc");
				}
				else
				{
					Cls_print.prints(rs, "Station_System." + Station_System.Properties.Settings.Default.RptName + ".SpindingRpt.rdlc");
				}
				p++;
				result = Program.dal.ExecuteCommandCustom("update tblSpending set prints=" + p + " where entryID ='" + dtRows.Rows[rowIndex][0].ToString() + "'");
				s = cmb_show.SelectedValue.ToString();
				getColumnsName2(rowIndex);
				dtRows.Rows[rowIndex][15] = p.ToString();
				string docid = dtRows.Rows[rowIndex][0].ToString();
				string columnsName = colName;
				string description = cellsValue;
				string descriptionNew = cellsNewValues;
				string thedate = dtp_date.Value.Date.ToString("M/d/yyyy");
				string userid = clsSettings.userID.ToString();
				DateTime now = DateTime.Now;
				Program.dal.insertAll_intoHistory(docid, "طباعة", "سند صرف عملاء", columnsName, description, descriptionNew, thedate, userid, now.ToString());
				clrar();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void resizeColumns()
		{
			if (dgv_currency.Columns.Count > 2)
			{
				dgv_currency.Columns[0].Visible = false;
				dgv_currency.Columns[2].Width = 140;
				dgv_currency.Columns[3].Width = 110;
				dgv_currency.Columns[4].Width = 140;
				dgv_currency.Columns[5].Width = 130;
				dgv_currency.Columns[6].Width = 200;
				dgv_currency.Columns[7].Width = 120;
				dgv_currency.Columns[8].Width = 220;
				dgv_currency.Columns[9].Width = 140;
				dgv_currency.Columns[10].Width = 140;
				dgv_currency.Columns[11].Width = 120;
				dgv_currency.Columns[12].Width = 130;
				dgv_currency.Columns[16].Width = 200;
			}
		}

		private string getLast()
		{
			return "SELECT   dbo.tblSpending.entryid AS الرقم, dbo.tblSpending.ThePay AS الدفع,round(dbo.tblSpending.PayAmount,3) AS [مبلغ الدفع],    \r\n\r\n                    dbo.tblCurrencies.CurrencyName AS [عملة الدفع],Round( dbo.tblSpending.AccountAmount,3) AS [مبلغ الحساب], \r\n                    tblCurrencies_1.CurrencyName AS [عملة الحساب],dbo.tblAccounts.AccountName AS [اسم الحساب],convert(varchar,convert(datetime,dbo.tblSpending.TheDate),103)  AS التاريخ, dbo.tblSpending.Notes AS ملاحظات, dbo.tblSpending.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblSpending.ChequeNumber AS [رقم الشيك],   dbo.tblSpending.ChequeBank AS [اسم البنك], dbo.tblUsers.UserName AS المستخدم,  dbo.tblSpending.Prints AS الطبعات, dbo.tblSpending.EnterTime AS [وقت الإدخال] FROM         dbo.tblSpending INNER JOIN                       dbo.tblCurrencies ON dbo.tblSpending.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN tblCurrencies tblCurrencies_1 ON dbo.tblSpending.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN                    \r\n   dbo.tblAccounts ON dbo.tblSpending.FromAccountID = dbo.tblAccounts.ID INNER JOIN      dbo.tblAccounts tblAccounts_1 ON dbo.tblSpending.ToAccountID = tblAccounts_1.ID INNER JOIN    dbo.tblUsers ON dbo.tblSpending.UserID = dbo.tblUsers.ID " + currentTime + " order by tblSpending.id";
		}

		public void refresh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				showType();
				where = usersType + dateType + users;
				string query = "SELECT   dbo.tblSpending.entryid AS الرقم, dbo.tblSpending.ThePay AS الدفع,round( dbo.tblSpending.PayAmount,3) AS [مبلغ الدفع],  dbo.tblCurrencies.CurrencyName AS [عملة الدفع],Round( dbo.tblSpending.AccountAmount,3) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب],                        dbo.tblAccounts.AccountName AS [اسم الحساب],convert(varchar,convert(datetime,dbo.tblSpending.TheDate),103)  AS التاريخ, dbo.tblSpending.Notes AS ملاحظات, dbo.tblSpending.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblSpending.ChequeNumber AS [رقم الشيك],                         dbo.tblSpending.ChequeDate AS [تاريخ الشيك], dbo.tblSpending.ChequeBank AS [اسم البنك], dbo.tblUsers.UserName AS المستخدم,                        dbo.tblSpending.Prints AS الطبعات, dbo.tblSpending.EnterTime AS [وقت الإدخال] FROM   dbo.tblSpending INNER JOIN                       dbo.tblCurrencies ON dbo.tblSpending.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSpending.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN                       dbo.tblAccounts ON dbo.tblSpending.FromAccountID = dbo.tblAccounts.ID INNER JOIN                       dbo.tblAccounts tblAccounts_1 ON dbo.tblSpending.ToAccountID = tblAccounts_1.ID INNER JOIN                       dbo.tblUsers ON dbo.tblSpending.UserID = dbo.tblUsers.ID  where tblSpending.id<>0 " + where + "  order by tblSpending.id";
				if (currentTime != "")
				{
					if (dtRows.Columns.Count > 2)
					{
						dtRows.Merge(Requests.getData(getLast()));
					}
					else
					{
						dtRows = Requests.getData(getLast());
					}
				}
				else
				{
					dtRows.Clear();
					dtRows = Requests.getData(query);
				}
				dgv_currency.DataSource = dtRows;
				resizeColumns();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			finally
			{
				dgv_currency.ClearSelection();
			}
		}

		private void clrar()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			button4.Enabled = false;
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
			txt_amount.Text = "";
			txt_from_acco_id.Text = "";
			txt_notes.Text = "";
			txt_number.Text = "";
			cmb_monawlat.Text = "";
			cmb_from_account.SelectedIndex = -1;
			cmb_currency.SelectedIndex = -1;
			txt_from_acco_id.Text = "";
			cmb_from_account.Text = "";
			cmb_to_account.Text = clsSettings.FoundName;
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
		}

		public void select()
		{
			try
			{
				if (dtRows.Rows.Count <= 0 || dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells[0].Value == null)
				{
					clrar();
					return;
				}
				if (dgv_currency.CurrentCell.RowIndex >= dgv_currency.Rows.Count - 1 || dgv_currency.CurrentCell.RowIndex < 0)
				{
					clrar();
					return;
				}
				dtp_date.Value = events.DetectDateTimeFormat(dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells[7].Value.ToString(), culturez);
				process_id = Convert.ToDouble(dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells[0].Value.ToString());
				txt_number.Text = process_id.ToString();
				button4.Enabled = true;
				txt_amount.Text = dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells[2].Value.ToString();
				cmb_currency.Text = dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells[3].Value.ToString();
				cmb_from_account.Text = dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells[6].Value.ToString();
				cmb_to_account.Text = dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells[10].Value.ToString();
				txt_notes.Text = dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells[8].Value.ToString();
				cmb_monawlat.Text = dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells[9].Value.ToString();
				btn_delete.Enabled = true;
				btn_update.Enabled = true;
			}
			catch (Exception ex)
			{
				cls_Messages.Error_M(ex.Message + "\n on select fun\n" + ex.InnerException.Message + "\n" + ex.InnerException);
			}
		}

		private void showType()
		{
			dateType = " ";
			usersType = " ";
			if (buttonUser.Checked)
			{
				usersType = " and tblSpending.userid=" + clsSettings.userID + " ";
			}
			if (cmb_show.SelectedIndex == 0)
			{
				dateType = " and tblSpending.TheDate='" + dtp2.Value.Date.ToString("M/d/yyyy") + "' ";
			}
		}

		private void text_leav(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
			ballon.RemoveAll();
			ballon.CloseBalloon();
		}

		public void tooltipShow(object text)
		{
			ballon.RemoveAll();
			TextBox textBox = (TextBox)text;
			try
			{
				if (textBox.Text == "")
				{
					ballon.CloseBalloon();
					return;
				}
				ToWord toWord = new ToWord(Convert.ToDecimal(textBox.Text), Program.dal.Currencys(cmb_currency.Text));
				ballon.SetBalloonCaption(textBox, toWord.ConvertToArabic().ToString());
				ballon.SetBalloonText(textBox, $"{Convert.ToDouble(textBox.Text):n0}");
				ballon.ShowBalloon(textBox);
			}
			catch
			{
			}
		}

		private void txt_amount_Enter(object sender, EventArgs e)
		{
			if (!(txt_amount.Text != "") || !(txt_amount.BackColor == Color.LightGreen))
			{
				ballon.RemoveAll();
				ballon.CloseBalloon();
			}
			else
			{
				txt_amount_TextChanged(sender, e);
			}
			TextBox textBox = (TextBox)sender;
			if (textBox.Text != "")
			{
				textBox.SelectAll();
			}
			textBox.BackColor = Color.LightGreen;
		}

		private void txt_amount_KeyPress(object sender, KeyPressEventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			ballon.RemoveAll();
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

		private void txt_amount_TextChanged(object sender, EventArgs e)
		{
			if (!(txt_amount.Text != "") || !dataAcess.Presentation.NativeInputState.Focused(txt_amount))
			{
				ballon.RemoveAll();
				ballon.CloseBalloon();
			}
			else
			{
				tooltipShow(txt_amount);
			}
		}

		private void txt_price_Enter(object sender, EventArgs e)
		{
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
		}

		private void txt_to_acco_id_TextChanged(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
			if (selected > 0 && dgv_currency.SelectedCells.Count > 0 && dtRows.Rows.Count > 0 && dgv_currency.CurrentCell != null && dgv_currency.CurrentCell.RowIndex >= 0)
			{
				select();
			}
			else
			{
				clrar();
			}
		}

		private void txt_number_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_from_account_Enter(object sender, EventArgs e)
		{
		}

		private void cmb_from_account_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
		}

		private void cmb_from_account_KeyDown(object sender, KeyEventArgs e)
		{
		}

		private void cmb_from_account_Leave(object sender, EventArgs e)
		{
		}

		private void frm_SpeandingFound_LocationChanged(object sender, EventArgs e)
		{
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_SpeandingFound));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.buttonUser = new DevComponents.DotNetBar.ButtonX();
			this.dtp_date = new System.Windows.Forms.DateTimePicker();
			this.dtp2 = new System.Windows.Forms.DateTimePicker();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_to_acco_id = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_from_acco_id = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.textBoxX1 = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_number = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_amount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_to_account = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_from_account = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_add = new System.Windows.Forms.Button();
			this.cmb_show = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_update = new System.Windows.Forms.Button();
			this.comboBoxEx2 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbPayMethod = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.comboItem1 = new DevComponents.Editors.ComboItem();
			this.comboItem2 = new DevComponents.Editors.ComboItem();
			this.cmb_monawlat = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button2 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dgv_currency = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.groupBox5 = new System.Windows.Forms.GroupBox();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.label13 = new System.Windows.Forms.Label();
			this.label23 = new System.Windows.Forms.Label();
			this.label24 = new System.Windows.Forms.Label();
			this.groupBox6 = new System.Windows.Forms.GroupBox();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.tableLayoutPanel2.SuspendLayout();
			base.SuspendLayout();
			this.buttonUser.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonUser.BackColor = System.Drawing.Color.Salmon;
			this.buttonUser.Checked = true;
			this.buttonUser.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
			this.buttonUser.Dock = System.Windows.Forms.DockStyle.Top;
			this.buttonUser.Font = new System.Drawing.Font("Tahoma", 7f);
			this.buttonUser.Location = new System.Drawing.Point(647, 216);
			this.buttonUser.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.buttonUser.Name = "buttonUser";
			this.buttonUser.Size = new System.Drawing.Size(80, 32);
			this.buttonUser.Style = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.buttonUser.SymbolColor = System.Drawing.Color.FromArgb(255, 192, 128);
			this.buttonUser.TabIndex = 23;
			this.buttonUser.Text = "عرض بالمستخدم";
			this.buttonUser.Click += new System.EventHandler(buttonUser_Click);
			this.dtp_date.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp_date.Font = new System.Drawing.Font("Tahoma", 9f);
			this.dtp_date.Location = new System.Drawing.Point(480, 69);
			this.dtp_date.Margin = new System.Windows.Forms.Padding(1, 1, 0, 0);
			this.dtp_date.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_date.Name = "dtp_date";
			this.dtp_date.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_date.Size = new System.Drawing.Size(86, 22);
			this.dtp_date.TabIndex = 8;
			this.dtp2.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp2.Location = new System.Drawing.Point(728, 216);
			this.dtp2.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.dtp2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp2.Name = "dtp2";
			this.dtp2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp2.Size = new System.Drawing.Size(74, 20);
			this.dtp2.TabIndex = 22;
			this.dtp2.ValueChanged += new System.EventHandler(dtp2_ValueChanged);
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.tableLayoutPanel2.SetColumnSpan(this.txt_notes, 7);
			this.txt_notes.Dock = System.Windows.Forms.DockStyle.Top;
			this.txt_notes.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_notes.Location = new System.Drawing.Point(292, 155);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
			this.txt_notes.Multiline = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Size = new System.Drawing.Size(607, 23);
			this.txt_notes.TabIndex = 6;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.txt_to_acco_id.Border.Class = "TextBoxBorder";
			this.txt_to_acco_id.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_to_acco_id.Location = new System.Drawing.Point(954, 182);
			this.txt_to_acco_id.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.txt_to_acco_id.Multiline = true;
			this.txt_to_acco_id.Name = "txt_to_acco_id";
			this.txt_to_acco_id.PreventEnterBeep = true;
			this.txt_to_acco_id.Size = new System.Drawing.Size(34, 21);
			this.txt_to_acco_id.TabIndex = 10;
			this.txt_to_acco_id.TabStop = false;
			this.txt_to_acco_id.Visible = false;
			this.txt_to_acco_id.TextChanged += new System.EventHandler(txt_to_acco_id_TextChanged);
			this.txt_to_acco_id.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_to_acco_id.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_to_acco_id.Leave += new System.EventHandler(text_leav);
			this.txt_from_acco_id.Border.Class = "TextBoxBorder";
			this.txt_from_acco_id.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_from_acco_id.Location = new System.Drawing.Point(954, 218);
			this.txt_from_acco_id.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.txt_from_acco_id.Multiline = true;
			this.txt_from_acco_id.Name = "txt_from_acco_id";
			this.txt_from_acco_id.PreventEnterBeep = true;
			this.txt_from_acco_id.Size = new System.Drawing.Size(34, 21);
			this.txt_from_acco_id.TabIndex = 9;
			this.txt_from_acco_id.TabStop = false;
			this.txt_from_acco_id.Visible = false;
			this.txt_from_acco_id.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_from_acco_id.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_from_acco_id.Leave += new System.EventHandler(text_leav);
			this.textBoxX1.Border.Class = "TextBoxBorder";
			this.textBoxX1.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.textBoxX1.Dock = System.Windows.Forms.DockStyle.Top;
			this.textBoxX1.Enabled = false;
			this.textBoxX1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.textBoxX1.Location = new System.Drawing.Point(292, 69);
			this.textBoxX1.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
			this.textBoxX1.Name = "textBoxX1";
			this.textBoxX1.PreventEnterBeep = true;
			this.textBoxX1.Size = new System.Drawing.Size(118, 23);
			this.textBoxX1.TabIndex = 10;
			this.textBoxX1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBoxX1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_number.Border.Class = "TextBoxBorder";
			this.txt_number.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_number.Dock = System.Windows.Forms.DockStyle.Top;
			this.txt_number.Enabled = false;
			this.txt_number.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_number.Location = new System.Drawing.Point(292, 40);
			this.txt_number.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.txt_number.Name = "txt_number";
			this.txt_number.PreventEnterBeep = true;
			this.txt_number.Size = new System.Drawing.Size(117, 23);
			this.txt_number.TabIndex = 27;
			this.txt_number.TabStop = false;
			this.txt_number.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_number.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_amount.AutoSelectAll = true;
			this.txt_amount.BackColor = System.Drawing.Color.White;
			this.txt_amount.Border.Class = "TextBoxBorder";
			this.txt_amount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_amount.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txt_amount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txt_amount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_amount.Location = new System.Drawing.Point(802, 40);
			this.txt_amount.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.txt_amount.Name = "txt_amount";
			this.txt_amount.PreventEnterBeep = true;
			this.txt_amount.Size = new System.Drawing.Size(96, 23);
			this.txt_amount.TabIndex = 1;
			this.txt_amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_amount.TextChanged += new System.EventHandler(txt_amount_TextChanged);
			this.txt_amount.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_amount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_amount.Leave += new System.EventHandler(text_leav);
			this.cmb_to_account.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_to_account.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel2.SetColumnSpan(this.cmb_to_account, 3);
			this.cmb_to_account.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_to_account.DisplayMember = "Text";
			this.cmb_to_account.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_to_account.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_to_account.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_to_account.FocusHighlightEnabled = true;
			this.cmb_to_account.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_to_account.FormattingEnabled = true;
			this.cmb_to_account.ItemHeight = 18;
			this.cmb_to_account.Location = new System.Drawing.Point(646, 69);
			this.cmb_to_account.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
			this.cmb_to_account.Name = "cmb_to_account";
			this.cmb_to_account.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_to_account.Size = new System.Drawing.Size(253, 24);
			this.cmb_to_account.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_to_account.TabIndex = 3;
			this.cmb_to_account.SelectedIndexChanged += new System.EventHandler(cmb_account2_SelectedIndexChanged);
			this.cmb_to_account.TextChanged += new System.EventHandler(cmb_account2_TextChanged);
			this.cmb_to_account.Click += new System.EventHandler(cmb_to_account_Click);
			this.cmb_to_account.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(cmb_to_account_MouseDoubleClick);
			this.cmb_from_account.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_from_account.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel2.SetColumnSpan(this.cmb_from_account, 3);
			this.cmb_from_account.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_from_account.DisplayMember = "Text";
			this.cmb_from_account.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_from_account.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_from_account.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_from_account.FocusHighlightEnabled = true;
			this.cmb_from_account.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_from_account.FormattingEnabled = true;
			this.cmb_from_account.ItemHeight = 18;
			this.cmb_from_account.Location = new System.Drawing.Point(646, 95);
			this.cmb_from_account.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
			this.cmb_from_account.Name = "cmb_from_account";
			this.cmb_from_account.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_from_account.Size = new System.Drawing.Size(253, 24);
			this.cmb_from_account.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_from_account.TabIndex = 4;
			this.cmb_from_account.SelectedIndexChanged += new System.EventHandler(cmb_accounts_SelectedIndexChanged);
			this.cmb_from_account.TextChanged += new System.EventHandler(cmb_accounts_TextChanged);
			this.cmb_from_account.Click += new System.EventHandler(cmb_to_account_Click);
			this.cmb_from_account.Enter += new System.EventHandler(cmb_from_account_Enter);
			this.cmb_from_account.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_from_account_KeyDown);
			this.cmb_from_account.Leave += new System.EventHandler(cmb_from_account_Leave);
			this.cmb_from_account.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(cmb_from_account_MouseDoubleClick);
			this.cmb_from_account.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(cmb_from_account_PreviewKeyDown);
			this.btn_add.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(803, 180);
			this.btn_add.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(96, 35);
			this.btn_add.TabIndex = 13;
			this.btn_add.Text = "اضــــافة";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.cmb_show.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_show.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_show.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_show.DisplayMember = "Text";
			this.cmb_show.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_show.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_show.Font = new System.Drawing.Font("Tahoma", 8f);
			this.cmb_show.FormattingEnabled = true;
			this.cmb_show.ItemHeight = 22;
			this.cmb_show.Location = new System.Drawing.Point(803, 216);
			this.cmb_show.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.cmb_show.Name = "cmb_show";
			this.cmb_show.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_show.Size = new System.Drawing.Size(96, 28);
			this.cmb_show.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_show.TabIndex = 21;
			this.cmb_show.SelectedIndexChanged += new System.EventHandler(cmb_show_SelectedIndexChanged);
			this.btn_update.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(728, 180);
			this.btn_update.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(74, 35);
			this.btn_update.TabIndex = 14;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.comboBoxEx2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.comboBoxEx2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel2.SetColumnSpan(this.comboBoxEx2, 3);
			this.comboBoxEx2.DisabledBackColor = System.Drawing.Color.White;
			this.comboBoxEx2.DisplayMember = "Text";
			this.comboBoxEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.comboBoxEx2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.comboBoxEx2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBoxEx2.Enabled = false;
			this.comboBoxEx2.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.comboBoxEx2.FocusHighlightEnabled = true;
			this.comboBoxEx2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.comboBoxEx2.FormattingEnabled = true;
			this.comboBoxEx2.ItemHeight = 22;
			this.comboBoxEx2.Location = new System.Drawing.Point(292, 95);
			this.comboBoxEx2.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
			this.comboBoxEx2.Name = "comboBoxEx2";
			this.comboBoxEx2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.comboBoxEx2.Size = new System.Drawing.Size(275, 28);
			this.comboBoxEx2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.comboBoxEx2.TabIndex = 11;
			this.comboBoxEx2.SelectedIndexChanged += new System.EventHandler(cmb_currency_SelectedIndexChanged);
			this.cmbPayMethod.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbPayMethod.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbPayMethod.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmbPayMethod.DisplayMember = "Text";
			this.cmbPayMethod.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbPayMethod.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbPayMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbPayMethod.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmbPayMethod.FocusHighlightEnabled = true;
			this.cmbPayMethod.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbPayMethod.FormattingEnabled = true;
			this.cmbPayMethod.ItemHeight = 22;
			this.cmbPayMethod.Items.AddRange(new object[2] { this.comboItem1, this.comboItem2 });
			this.cmbPayMethod.Location = new System.Drawing.Point(480, 40);
			this.cmbPayMethod.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.cmbPayMethod.Name = "cmbPayMethod";
			this.cmbPayMethod.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmbPayMethod.Size = new System.Drawing.Size(86, 28);
			this.cmbPayMethod.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbPayMethod.TabIndex = 9;
			this.cmbPayMethod.SelectedIndexChanged += new System.EventHandler(cmb_currency_SelectedIndexChanged);
			this.comboItem1.Text = "نقــدا\u064b";
			this.comboItem1.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem2.Text = "شيك";
			this.comboItem2.TextAlignment = System.Drawing.StringAlignment.Far;
			this.cmb_monawlat.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_monawlat.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel2.SetColumnSpan(this.cmb_monawlat, 3);
			this.cmb_monawlat.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_monawlat.DisplayMember = "Text";
			this.cmb_monawlat.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_monawlat.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_monawlat.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_monawlat.FocusHighlightEnabled = true;
			this.cmb_monawlat.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_monawlat.FormattingEnabled = true;
			this.cmb_monawlat.ItemHeight = 22;
			this.cmb_monawlat.Location = new System.Drawing.Point(646, 125);
			this.cmb_monawlat.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
			this.cmb_monawlat.Name = "cmb_monawlat";
			this.cmb_monawlat.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_monawlat.Size = new System.Drawing.Size(253, 28);
			this.cmb_monawlat.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_monawlat.TabIndex = 5;
			this.cmb_monawlat.SelectedIndexChanged += new System.EventHandler(cmb_currency_SelectedIndexChanged);
			this.cmb_currency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_currency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_currency.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_currency.DisplayMember = "Text";
			this.cmb_currency.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency.FocusHighlightEnabled = true;
			this.cmb_currency.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 22;
			this.cmb_currency.Location = new System.Drawing.Point(646, 40);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_currency.Size = new System.Drawing.Size(80, 28);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 2;
			this.cmb_currency.SelectedValueChanged += new System.EventHandler(cmb_currency_SelectedValueChanged);
			this.button2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Zoom;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(568, 180);
			this.button2.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(78, 35);
			this.button2.TabIndex = 18;
			this.button2.Text = "بحــــث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Dock = System.Windows.Forms.DockStyle.None;
			this.button5.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(293, 180);
			this.button5.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.button5.Name = "button5";
			this.tableLayoutPanel2.SetRowSpan(this.button5, 2);
			this.button5.Size = new System.Drawing.Size(117, 71);
			this.button5.TabIndex = 19;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.btn_delete.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(647, 180);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(80, 35);
			this.btn_delete.TabIndex = 15;
			this.btn_delete.Text = "حـــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.tableLayoutPanel2.SetColumnSpan(this.button3, 2);
			this.button3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.button3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button3.Image = (System.Drawing.Image)resources.GetObject("button3.Image");
			this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button3.Location = new System.Drawing.Point(411, 180);
			this.button3.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(156, 35);
			this.button3.TabIndex = 17;
			this.button3.Text = "طباعة الكل";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click);
			this.tableLayoutPanel2.SetColumnSpan(this.button4, 2);
			this.button4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.button4.Enabled = false;
			this.button4.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button4.Image = (System.Drawing.Image)resources.GetObject("button4.Image");
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(411, 216);
			this.button4.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(156, 35);
			this.button4.TabIndex = 16;
			this.button4.Text = "طباعة السند";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click);
			this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(568, 216);
			this.button1.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(78, 35);
			this.button1.TabIndex = 20;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.cmb_branch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_branch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel2.SetColumnSpan(this.cmb_branch, 3);
			this.cmb_branch.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_branch.DisplayMember = "Text";
			this.cmb_branch.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_branch.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_branch.Enabled = false;
			this.cmb_branch.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_branch.FocusHighlightEnabled = true;
			this.cmb_branch.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_branch.ForeColor = System.Drawing.Color.Black;
			this.cmb_branch.FormattingEnabled = true;
			this.cmb_branch.ItemHeight = 22;
			this.cmb_branch.Location = new System.Drawing.Point(292, 125);
			this.cmb_branch.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch.Size = new System.Drawing.Size(275, 28);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1016;
			this.cmb_branch.SelectedIndexChanged += new System.EventHandler(cmb_branch_SelectedIndexChanged);
			this.dgv_currency.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgv_currency.BackgroundColor = System.Drawing.Color.Azure;
			this.dgv_currency.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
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
			this.tableLayoutPanel2.SetColumnSpan(this.dgv_currency, 10);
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
			this.dgv_currency.Location = new System.Drawing.Point(2, 251);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(2, 0, 2, 2);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dgv_currency.RowTemplate.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
			this.dgv_currency.RowTemplate.Height = 26;
			this.dgv_currency.Size = new System.Drawing.Size(1278, 255);
			this.dgv_currency.TabIndex = 1030;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellContentClick);
			this.dgv_currency.SelectionChanged += new System.EventHandler(dgv_currency_SelectionChanged);
			this.tableLayoutPanel2.ColumnCount = 10;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel2.Controls.Add(this.cmb_currency, 4, 1);
			this.tableLayoutPanel2.Controls.Add(this.txt_amount, 2, 1);
			this.tableLayoutPanel2.Controls.Add(this.cmb_branch, 6, 4);
			this.tableLayoutPanel2.Controls.Add(this.dtp_date, 6, 2);
			this.tableLayoutPanel2.Controls.Add(this.txt_from_acco_id, 1, 7);
			this.tableLayoutPanel2.Controls.Add(this.textBoxX1, 8, 2);
			this.tableLayoutPanel2.Controls.Add(this.cmb_monawlat, 2, 4);
			this.tableLayoutPanel2.Controls.Add(this.cmb_from_account, 2, 3);
			this.tableLayoutPanel2.Controls.Add(this.txt_number, 8, 1);
			this.tableLayoutPanel2.Controls.Add(this.txt_to_acco_id, 1, 6);
			this.tableLayoutPanel2.Controls.Add(this.cmb_to_account, 2, 2);
			this.tableLayoutPanel2.Controls.Add(this.button1, 5, 7);
			this.tableLayoutPanel2.Controls.Add(this.txt_notes, 2, 5);
			this.tableLayoutPanel2.Controls.Add(this.buttonUser, 4, 7);
			this.tableLayoutPanel2.Controls.Add(this.comboBoxEx2, 6, 3);
			this.tableLayoutPanel2.Controls.Add(this.button5, 8, 6);
			this.tableLayoutPanel2.Controls.Add(this.button4, 6, 7);
			this.tableLayoutPanel2.Controls.Add(this.cmbPayMethod, 6, 1);
			this.tableLayoutPanel2.Controls.Add(this.dtp2, 3, 7);
			this.tableLayoutPanel2.Controls.Add(this.button3, 6, 6);
			this.tableLayoutPanel2.Controls.Add(this.dgv_currency, 0, 8);
			this.tableLayoutPanel2.Controls.Add(this.button2, 5, 6);
			this.tableLayoutPanel2.Controls.Add(this.groupBox5, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.btn_delete, 4, 6);
			this.tableLayoutPanel2.Controls.Add(this.btn_update, 3, 6);
			this.tableLayoutPanel2.Controls.Add(this.btn_add, 2, 6);
			this.tableLayoutPanel2.Controls.Add(this.panelEx1, 1, 0);
			this.tableLayoutPanel2.Controls.Add(this.cmb_show, 2, 7);
			this.tableLayoutPanel2.Controls.Add(this.label2, 7, 2);
			this.tableLayoutPanel2.Controls.Add(this.label3, 1, 5);
			this.tableLayoutPanel2.Controls.Add(this.label4, 7, 1);
			this.tableLayoutPanel2.Controls.Add(this.label5, 1, 2);
			this.tableLayoutPanel2.Controls.Add(this.label6, 5, 4);
			this.tableLayoutPanel2.Controls.Add(this.label7, 5, 2);
			this.tableLayoutPanel2.Controls.Add(this.label8, 5, 3);
			this.tableLayoutPanel2.Controls.Add(this.label9, 1, 4);
			this.tableLayoutPanel2.Controls.Add(this.label12, 3, 1);
			this.tableLayoutPanel2.Controls.Add(this.label13, 1, 1);
			this.tableLayoutPanel2.Controls.Add(this.label23, 5, 1);
			this.tableLayoutPanel2.Controls.Add(this.label24, 1, 3);
			this.tableLayoutPanel2.Controls.Add(this.groupBox6, 9, 0);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 9;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(1282, 508);
			this.tableLayoutPanel2.TabIndex = 278;
			this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox5.Location = new System.Drawing.Point(990, 0);
			this.groupBox5.Margin = new System.Windows.Forms.Padding(0);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.Padding = new System.Windows.Forms.Padding(0);
			this.tableLayoutPanel2.SetRowSpan(this.groupBox5, 8);
			this.groupBox5.Size = new System.Drawing.Size(292, 251);
			this.groupBox5.TabIndex = 242;
			this.groupBox5.TabStop = false;
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.tableLayoutPanel2.SetColumnSpan(this.panelEx1, 8);
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx1.Location = new System.Drawing.Point(294, 6);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(2, 6, 2, 2);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(694, 28);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx1.Style.BackgroundImageAlpha = 30;
			this.panelEx1.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 255;
			this.panelEx1.Style.UseMnemonic = false;
			this.panelEx1.TabIndex = 237;
			this.panelEx1.Text = "سند صرف عملاء";
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label2.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label2.Location = new System.Drawing.Point(412, 68);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(66, 26);
			this.label2.TabIndex = 205;
			this.label2.Text = "رقم الشيك:";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label3.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label3.Location = new System.Drawing.Point(901, 154);
			this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(87, 25);
			this.label3.TabIndex = 205;
			this.label3.Text = "ملاحظـــــات:";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label4.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label4.Location = new System.Drawing.Point(410, 40);
			this.label4.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(69, 28);
			this.label4.TabIndex = 208;
			this.label4.Text = "رقم السند:";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label5.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label5.Location = new System.Drawing.Point(901, 68);
			this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(87, 26);
			this.label5.TabIndex = 202;
			this.label5.Text = "صندق الصرف:";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label6.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label6.Location = new System.Drawing.Point(569, 124);
			this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(75, 30);
			this.label6.TabIndex = 205;
			this.label6.Text = "الفـــرع:";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label7.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(569, 68);
			this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(75, 26);
			this.label7.TabIndex = 205;
			this.label7.Text = "التـــاريخ:";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label8.AutoSize = true;
			this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label8.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label8.Location = new System.Drawing.Point(569, 94);
			this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(75, 30);
			this.label8.TabIndex = 205;
			this.label8.Text = "حساب البنك:";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label9.AutoSize = true;
			this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label9.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label9.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label9.Location = new System.Drawing.Point(901, 124);
			this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(87, 30);
			this.label9.TabIndex = 205;
			this.label9.Text = "منــــــــــاولة:";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label12.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label12.Location = new System.Drawing.Point(727, 40);
			this.label12.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(74, 28);
			this.label12.TabIndex = 201;
			this.label12.Text = "العملة:";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label13.AutoSize = true;
			this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label13.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label13.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label13.Location = new System.Drawing.Point(899, 40);
			this.label13.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(90, 28);
			this.label13.TabIndex = 200;
			this.label13.Text = "المبلــــــــغ:";
			this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label23.AutoSize = true;
			this.label23.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label23.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label23.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label23.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label23.Location = new System.Drawing.Point(567, 40);
			this.label23.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.label23.Name = "label23";
			this.label23.Size = new System.Drawing.Size(78, 28);
			this.label23.TabIndex = 208;
			this.label23.Text = "نوع الدفع:";
			this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label24.AutoSize = true;
			this.label24.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label24.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label24.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label24.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label24.Location = new System.Drawing.Point(901, 94);
			this.label24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label24.Name = "label24";
			this.label24.Size = new System.Drawing.Size(87, 30);
			this.label24.TabIndex = 203;
			this.label24.Text = "من حساب مدين:";
			this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.groupBox6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox6.Location = new System.Drawing.Point(0, 0);
			this.groupBox6.Margin = new System.Windows.Forms.Padding(0);
			this.groupBox6.Name = "groupBox6";
			this.groupBox6.Padding = new System.Windows.Forms.Padding(0);
			this.tableLayoutPanel2.SetRowSpan(this.groupBox6, 8);
			this.groupBox6.Size = new System.Drawing.Size(292, 251);
			this.groupBox6.TabIndex = 242;
			this.groupBox6.TabStop = false;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1282, 508);
			base.Controls.Add(this.tableLayoutPanel2);
			base.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			base.Name = "frm_SpeandingFound";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "سند صرف عملاء";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_SpeandingFound_FormClosing);
			base.Load += new System.EventHandler(frm_SpeandingFound_Load);
			base.Shown += new System.EventHandler(frm_SpeandingFound_Shown);
			base.LocationChanged += new System.EventHandler(frm_SpeandingFound_LocationChanged);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel2.PerformLayout();
			ConfigureResponsiveLayout();
			base.ResumeLayout(false);
		}

		private void ConfigureResponsiveLayout()
		{
			// Four legacy field pairs in one row exceed the tab width with
			// larger fonts. Two pairs per row keep each original editor reachable.
			var fields = new TableLayoutPanel
			{
				Name = "spendingFields", Tag = "PetroX.MenuFields", ColumnCount = 2, RowCount = 7,
				Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
				RightToLeft = RightToLeft.Yes, Margin = System.Windows.Forms.Padding.Empty,
				Padding = System.Windows.Forms.Padding.Empty
			};
			fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
			fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
			for (int row = 0; row < 7; row++) fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));

			Control[] captions = { label13, label12, label23, label4, label5, label7, label2, label24, label8, label9, label6 };
			Control[] editors = { txt_amount, cmb_currency, cmbPayMethod, txt_number, cmb_to_account, dtp_date,
				textBoxX1, cmb_from_account, comboBoxEx2, cmb_monawlat, cmb_branch };
			for (int index = 0; index < editors.Length; index++)
			{
				var field = new PetroXLabeledField(captions[index], new[] { editors[index] }, true)
				{
					Name = "field_" + editors[index].Name, Dock = DockStyle.Top, MinimumSize = Size.Empty
				};
				fields.Controls.Add(field, index % 2, index / 2);
			}
			var notes = new PetroXLabeledField(label3, new[] { txt_notes }, true)
			{
				Name = "field_" + txt_notes.Name, Dock = DockStyle.Top, MinimumSize = Size.Empty
			};
			fields.Controls.Add(notes, 0, 6); fields.SetColumnSpan(notes, 2);

			var actions = SpendingFlow("spendingActions", btn_add, btn_update, btn_delete, button2, button3, button5);
			var filters = SpendingFlow("spendingFilters", cmb_show, dtp2, buttonUser, button1, button4);
			cmb_show.Width = 200; dtp2.Width = 150;
			// Keep the original hidden identifiers and decorative spacer controls
			// alive while the measured layout takes over their empty space.
			var retained = new Panel { Name = "spendingRetainedControls", Visible = false, Size = Size.Empty };
			retained.Controls.Add(txt_from_acco_id); retained.Controls.Add(txt_to_acco_id);
			retained.Controls.Add(groupBox5); retained.Controls.Add(groupBox6);

			tableLayoutPanel2.Controls.Clear(); tableLayoutPanel2.ColumnStyles.Clear(); tableLayoutPanel2.RowStyles.Clear();
			tableLayoutPanel2.ColumnCount = 1; tableLayoutPanel2.RowCount = 5;
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
			for (int row = 0; row < 5; row++) tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanel2.Controls.Add(panelEx1, 0, 0); tableLayoutPanel2.SetColumnSpan(panelEx1, 1);
			tableLayoutPanel2.Controls.Add(fields, 0, 1);
			tableLayoutPanel2.Controls.Add(actions, 0, 2);
			tableLayoutPanel2.Controls.Add(filters, 0, 3);
			tableLayoutPanel2.Controls.Add(retained, 0, 4);
			panelEx1.Dock = DockStyle.Top; panelEx1.Margin = System.Windows.Forms.Padding.Empty;
			PetroXMenuLayout.InstallLegacy(this, tableLayoutPanel2, dgv_currency, 1180);
		}

		private static FlowLayoutPanel SpendingFlow(string name, params Control[] controls)
		{
			var flow = new FlowLayoutPanel
			{
				Name = name, Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
				WrapContents = true, FlowDirection = FlowDirection.RightToLeft, RightToLeft = RightToLeft.No,
				Margin = System.Windows.Forms.Padding.Empty, Padding = System.Windows.Forms.Padding.Empty
			};
			foreach (Control control in controls)
			{
				control.Dock = DockStyle.None; control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
				control.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1); flow.Controls.Add(control);
			}
			return flow;
		}
	}
}
