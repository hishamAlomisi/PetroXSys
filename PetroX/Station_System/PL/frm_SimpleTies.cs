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
using Microsoft.Reporting.WinForms;
using Station_System.BL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;

namespace Station_System.PL
{
	public class frm_SimpleTies : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private ReportDataSource rs = new ReportDataSource();

		private string printsCounts;

		private int p;

		private DataTable dt = new DataTable();

		private string result;

		private double process_id;

		private DataTable dtCheckAmount;

		private bool ckeck;

		private DataTable dtsd;

		private string Ser = "SELECT     dbo.tblSimpleTies.ID, dbo.tblSimpleTies.TheNumber AS الرقم,Round(dbo.tblSimpleTies.Amount,3) AS المبلغ, dbo.tblCurrencies.CurrencyName AS العملة,                        dbo.tblAccounts.AccountName AS [من حساب], tblAccounts_1.AccountName AS [إلى حساب], convert(varchar,convert(datetime,dbo.tblSimpleTies.TheDate),103)   AS التاريخ, dbo.tblSimpleTies.Notes AS ملاحظات, dbo.tblUsers.UserName AS المستخدم, dbo.tblSimpleTies.Prints AS الطبعات,                        dbo.tblSimpleTies.EnterTime AS [وقت الإدخال],tblSimpleTies.entryid AS [رقم العملية] FROM         dbo.tblSimpleTies INNER JOIN                       dbo.tblCurrencies ON dbo.tblSimpleTies.CurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblAccounts ON dbo.tblSimpleTies.FromAccountID = dbo.tblAccounts.ID INNER JOIN                       dbo.tblAccounts tblAccounts_1 ON dbo.tblSimpleTies.ToAccountID = tblAccounts_1.ID INNER JOIN                       dbo.tblUsers ON dbo.tblSimpleTies.UserID = dbo.tblUsers.ID                                                             order by  dbo.tblSimpleTies.ID  ";

		private string s;

		private CultureInfo culturez = new CultureInfo("en-US");

		private int rowIndex;

		private string rowsIndex;

		private string colName;

		private string cellsValue;

		private string cellsNewValues;

		private DataTable dtsd2;

		private Cls_Permissions per = new Cls_Permissions();

		private int x;

		private string ss = "";

		private int click = 1;

		private int clickSecond;

		private int columns = 77528;

		private string senderNumber = "0";

		private string currentTime = "";

		private DataTable dtFromAccounts = new DataTable();

		private DataTable dtToAccounts = new DataTable();

		private DataTable dtRows = new DataTable();

		private IContainer components;

		private Button button5;

		private Button btn_PrintDoc;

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

		private OpenFileDialog openFileDialog1;

		private ButtonX buttonUser;

		private Button button4;

		private DataGridViewX dgv_currency;

		private TableLayoutPanel tableLayoutPanel2;

		private GroupBox groupBox5;

		private PanelEx panelEx1;

		private Label label4;

		private Label label5;

		private Label label8;

		private Label label15;

		private Label label17;

		private Label label23;

		private Label label24;

		private GroupBox groupBox6;

		public frm_SimpleTies()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		public frm_SimpleTies(string theNumber)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			senderNumber = theNumber;
		}

		public void add_new()
		{
			try
			{
				if ((txt_number.Text != "" || txt_number.Text.Length != 0) && MessageBox.Show("انت على وشك اضافة سند قد يكون مكرر\nهل ترغب بالمتابعة على اية حال؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
				{
					return;
				}
				if (!(txt_amount.Text != "") || !(cmb_to_account.Text != "") || !(cmb_from_account.Text != "") || !(cmb_currency.Text != ""))
				{
					MessageBox.Show("يجب تعبئة كافة الحقول", "قيد بسيط ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					string[] array = new string[13]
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
						null
					};
					currentTime = DateTime.Now.ToString();
					array[4] = currentTime;
					array[5] = DateTime.Now.Year.ToString();
					array[6] = txt_amount.Text;
					array[7] = cmb_currency.SelectedValue.ToString();
					array[8] = cmb_from_account.SelectedValue.ToString();
					array[9] = cmb_from_account.Text;
					array[10] = cmb_to_account.SelectedValue.ToString();
					array[11] = cmb_to_account.Text;
					array[12] = "0";
					try { result = bl.AddEdite_simpleties(array); }
					catch (Exception ex) { MessageBox.Show(ex.Message); return; }
					if (Convert.ToInt32(result) <= 0)
					{
						MessageBox.Show(result, " قيد بسيط", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					currentTime = " where tblSimpleTies.EnterTime like '%" + currentTime + "%' ";
					s = cmb_show.SelectedValue.ToString();
					refresh();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			if (cmb_to_account.SelectedIndex <= -1)
			{
				MessageBox.Show("اسم الحساب هذا غير صحيح", "قيد بسيط ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_to_account);
			}
			else if (cmb_from_account.SelectedIndex <= -1)
			{
				MessageBox.Show("اسم الحساب هذا غير صحيح", "قيد بسيط ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_from_account);
			}
			else
			{
				if (!bl.checkAccountProteced(cmb_from_account) || !bl.checkAccountProteced(cmb_to_account))
				{
					return;
				}
				if (cmb_currency.SelectedIndex <= -1)
				{
					MessageBox.Show("خطأ في اختيار عملة", "قيد بسيط ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_currency);
					return;
				}
				dtsd = new DataTable();
				dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.Date.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
				if (dtsd.Rows.Count > 0 && dtsd.Columns.Count > 1)
				{
					MessageBox.Show(" لايمكن الاضافة بهذا التاريخ بسبب قيود اقفال العمليات  ", " قيد بسيط", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (DateTime.Now.Date.ToString("M/d/yyyy") == dtp_date.Value.Date.ToString("M/d/yyyy"))
				{
					add_new();
				}
				else if (MessageBox.Show("انت على وشك الاضافة بتاريخ مختلف \n هل تريد المتابعة ؟", " قيد بسيط", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					add_new();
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
				if (!bl.checkAccountProteced(cmb_from_account) || !bl.checkAccountProteced(cmb_to_account))
				{
					return;
				}
				dtsd = new DataTable();
				dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dgv_currency.CurrentRow.Cells[6].Value?.ToString() + "' ORDER BY tblLockProsesses. id DESC");
				if (dtsd.Rows.Count > 0 && dtsd.Columns.Count > 1)
				{
					MessageBox.Show(" لايمكن اتمام عملية الحذف بسبب قيود اقفال العمليات  ", "حذف ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف قيد بسيط ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
					{
						return;
					}
					if (process_id == 0.0)
					{
						MessageBox.Show("يجب تحديد سجل لحذفه", "قيد بسيط ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					result = bl.deleted(process_id.ToString(), "simpleTies");
					getColumnsName();
					string docid = dgv_currency.CurrentRow.Cells[0].Value.ToString();
					string columnsName = colName;
					string description = cellsValue;
					string descriptionNew = cellsNewValues;
					string thedate = DateTime.Now.ToString("M/d/yyyy", culturez);
					string userid = clsSettings.userID.ToString();
					DateTime now = DateTime.Now;
					Program.dal.insertAll_intoHistory(docid, "حذف", "قيد بسيط", columnsName, description, descriptionNew, thedate, userid, now.ToString());
					if (!(result != "-1") || !(result != "0"))
					{
						MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", " قيد بسيط", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					del();
					MessageBox.Show("تمت العملية بنجاح", " عملية الحذف", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					clear();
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
			else if (process_id == 0.0)
			{
				MessageBox.Show("يجب تحديد سجل لتعديله", "قيد بسيط ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (cmb_to_account.SelectedIndex <= -1)
			{
				MessageBox.Show("اسم الحساب هذا غير صحيح", "قيد بسيط ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_to_account);
			}
			else if (cmb_from_account.SelectedIndex <= -1)
			{
				MessageBox.Show("اسم الحساب هذا غير صحيح", "قيد بسيط ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_from_account);
			}
			else
			{
				if (!bl.checkAccountProteced(cmb_from_account) || !bl.checkAccountProteced(cmb_to_account))
				{
					return;
				}
				if (cmb_currency.SelectedIndex <= -1)
				{
					MessageBox.Show("خطأ في اختيار عملة", "قيد بسيط ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_currency);
					return;
				}
				dtsd = new DataTable();
				dtsd2 = new DataTable();
				dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dgv_currency.CurrentRow.Cells[6].Value?.ToString() + "' ORDER BY tblLockProsesses. id DESC");
				dtsd2 = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
				if ((dtsd.Rows.Count > 0 && dtsd.Columns.Count > 1) || (dtsd2.Rows.Count > 0 && dtsd2.Columns.Count > 1))
				{
					MessageBox.Show(" لايمكن اتمام عملية التعديل بسبب قيود اقفال العمليات  ", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (events.DetectDateTimeFormat(dgv_currency.CurrentRow.Cells[6].Value, culturez).ToString("M/d/yyyy") == dtp_date.Value.ToString("M/d/yyyy"))
				{
					edit();
				}
				else if (MessageBox.Show("انت على وشك الاضافة بتاريخ مختلف \n هل تريد المتابعة ؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					edit();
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
			}
			else
			{
				new frm_Searsh(dgv_currency, Ser, Text).ShowDialog();
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				printSelected(0);
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (process_id == 0.0)
			{
				MessageBox.Show("قم بتحديد صف لطباعته");
				return;
			}
			p = 0;
			if (dgv_currency.CurrentRow.Cells[9].Value.ToString().Equals(""))
			{
				return;
			}
			printsCounts = dgv_currency.CurrentRow.Cells[9].Value.ToString();
			if (printsCounts.Equals("null"))
			{
				p = 0;
				printsCounts = "";
				print();
				return;
			}
			p = Convert.ToInt32(dgv_currency.CurrentRow.Cells[9].Value.ToString());
			if (p > 0 && MessageBox.Show("لقد قمت بطباعة هذا السند من قبل \n هل تريد طباعة نسخة مكررة؟", "طباعة سند قيد بسيط", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				printsCounts = "نسخة مكررة";
				print();
			}
		}

		private void button4_Click_1(object sender, EventArgs e)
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

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void button8_Click(object sender, EventArgs e)
		{
		}

		private void buttonUser_Click(object sender, EventArgs e)
		{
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
			cmb_account2_TextChanged(sender, e);
		}

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
			txt_to_acco_id.Text = "";
			if (cmb_to_account.SelectedIndex >= 0)
			{
				txt_to_acco_id.Text = cmb_to_account.SelectedValue.ToString();
			}
		}

		private void cmb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
			txt_from_acco_id.Text = "";
			if (cmb_from_account.SelectedIndex >= 0)
			{
				txt_from_acco_id.Text = cmb_from_account.SelectedValue.ToString();
			}
		}

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_from_account_Click(object sender, EventArgs e)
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

		private void cmb_from_account_Enter(object sender, EventArgs e)
		{
		}

		private void cmb_from_account_Leave(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.White;
		}

		private void cmb_from_account_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			new frm_SearshAccount(((ComboBox)sender).Text, sender).ShowDialog();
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

		private void cmb_to_account_MouseDoubleClick(object sender, MouseEventArgs e)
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

		public void del()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].Cells[11].Value.ToString().Equals(txt_number.Text))
					{
						dgv_currency.Rows.Remove(dgv_currency.Rows[i]);
						process_id = 0.0;
						txt_number.Text = "";
						txt_amount.Text = "";
						cmb_currency.Text = "";
						txt_notes.Text = "";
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
			if (x == 0)
			{
				select();
				x = 1;
			}
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_currency_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Space && e.KeyCode != Keys.D)
			{
				if ((e.KeyCode == Keys.Control) | (e.KeyCode == Keys.S))
				{
					sum();
				}
			}
			else if (dgv_currency.CurrentRow.DefaultCellStyle.BackColor == Color.Yellow)
			{
				dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.White;
			}
			else
			{
				dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.Yellow;
			}
		}

		private void dgv_currency_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				columns = 77528;
				if (dgv_currency.CurrentCell.ColumnIndex == 2)
				{
					columns = dgv_currency.CurrentCell.ColumnIndex;
				}
				if (dgv_currency.GetCellCount(DataGridViewElementStates.Selected) > 0)
				{
					Program.dal.ContextMenu(dgv_currency, columns, e.X, e.Y);
				}
			}
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
			if (x == 1)
			{
				select();
			}
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			currentTime = "";
			s = cmb_show.SelectedValue.ToString();
			refresh();
		}

		public void edit()
		{
			rowIndex = 0;
			try
			{
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (txt_number.Text == null)
				{
					MessageBox.Show("يجب   اختيار سجل اولا\u064b", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (dialogResult == DialogResult.Yes && txt_amount.Text != "" && cmb_to_account.Text != "" && cmb_from_account.Text != "" && cmb_currency.Text != "")
				{
					string[] parameters = new string[13]
					{
						clsSettings.userID.ToString(),
						dtp_date.Value.Date.ToString("M/d/yyyy"),
						txt_notes.Text,
						"update",
						DateTime.Now.ToString(),
						DateTime.Now.Year.ToString(),
						txt_amount.Text,
						cmb_currency.SelectedValue.ToString(),
						cmb_from_account.SelectedValue.ToString(),
						cmb_from_account.Text,
						cmb_to_account.SelectedValue.ToString(),
						cmb_to_account.Text,
						txt_number.Text
					};
					try { result = bl.AddEdite_simpleties(parameters); }
					catch (Exception ex) { MessageBox.Show(ex.Message); return; }
					getColumnsName();
					rowIndex = dgv_currency.CurrentRow.Index;
					if (Convert.ToInt32(result) <= 0)
					{
						MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل عملية بيع", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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
					Program.dal.insertAll_intoHistory(docid, "تعديل", "قيد بسيط", columnsName, description, descriptionNew, thedate, userid, now.ToString());
					MessageBox.Show("تمت العملية بنجــــــاح", "تعديل  ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					clear();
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

		private void frm_sell_currencies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_SimpleTies_Activated(object sender, EventArgs e)
		{
		}

		private void frm_SimpleTies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_SimpleTies_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_date.Format = DateTimePickerFormat.Custom;
			dtp_date.CustomFormat = "dd/MM/yyyy";
			dtp2.Format = DateTimePickerFormat.Custom;
			dtp2.CustomFormat = "dd/MM/yyyy";
			get_currency_accounts();
			get_accounts();
			s = "not";
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
		}

		private void frm_SimpleTies_Shown(object sender, EventArgs e)
		{
			refresh();
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
		}

		public void get_accounts()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			dtFromAccounts = bl.GetLeafAccounts("", AccountVisibility.Debit);
			cmb_from_account.DataSource = dtFromAccounts;
			cmb_from_account.DisplayMember = dtFromAccounts.Columns[2].ToString();
			cmb_from_account.ValueMember = dtFromAccounts.Columns[0].ToString();
			cmb_from_account.Text = "";
			txt_from_acco_id.Text = "";
			dtToAccounts = bl.GetLeafAccounts("", AccountVisibility.Credit);
			cmb_to_account.DataSource = dtToAccounts;
			cmb_to_account.DisplayMember = dtToAccounts.Columns[2].ToString();
			cmb_to_account.ValueMember = dtToAccounts.Columns[0].ToString();
			cmb_to_account.Text = "";
			txt_to_acco_id.Text = "";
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
		}

		public void get_select()
		{
		}

		public void getColumnsName()
		{
			colName = dgv_currency.Columns[1].HeaderText.ToString();
			cellsValue = dgv_currency.CurrentRow.Cells[1].Value.ToString();
			cellsNewValues = "";
			for (int i = 2; i < dgv_currency.Columns.Count; i++)
			{
				colName = colName + "$" + dgv_currency.Columns[i].HeaderText.ToString();
				cellsValue = cellsValue + "$" + dgv_currency.CurrentRow.Cells[i].Value;
			}
		}

		public void getNewValue()
		{
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].Cells[11].Value.ToString().Equals(txt_number.Text))
					{
						dtsd = new DataTable();
						dtsd = gets();
						rowsIndex = dgv_currency.Rows[i].Cells[0].Value.ToString();
						cellsNewValues = dgv_currency.Rows[i].Cells[1].Value.ToString();
						for (int j = 2; j < dgv_currency.Columns.Count; j++)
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
				string query = "SELECT     dbo.tblSimpleTies.ID, dbo.tblSimpleTies.TheNumber AS الرقم, Round(dbo.tblSimpleTies.Amount,3) AS المبلغ, dbo.tblCurrencies.CurrencyName AS العملة,                        dbo.tblAccounts.AccountName AS [من حساب], tblAccounts_1.AccountName AS [إلى حساب], convert(varchar,convert(datetime,dbo.tblSimpleTies.TheDate),103)                        AS التاريخ, dbo.tblSimpleTies.Notes AS ملاحظات, dbo.tblUsers.UserName AS المستخدم, dbo.tblSimpleTies.Prints AS الطبعات,                        dbo.tblSimpleTies.EnterTime AS [وقت الإدخال],tblSimpleTies.entryid AS [رقم العملية] FROM         dbo.tblSimpleTies INNER JOIN                       dbo.tblCurrencies ON dbo.tblSimpleTies.CurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblAccounts ON dbo.tblSimpleTies.FromAccountID = dbo.tblAccounts.ID INNER JOIN                       dbo.tblAccounts tblAccounts_1 ON dbo.tblSimpleTies.ToAccountID = tblAccounts_1.ID INNER JOIN                       dbo.tblUsers ON dbo.tblSimpleTies.UserID = dbo.tblUsers.ID where dbo.tblSimpleTies.entryid=" + process_id;
				dtsd = new DataTable();
				dtsd = Requests.getData(query);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return dtsd;
		}

		private void groupBox1_Enter(object sender, EventArgs e)
		{
		}

		private void groupBox3_Enter(object sender, EventArgs e)
		{
		}

		private void groupBox4_Enter(object sender, EventArgs e)
		{
		}

		private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
		{
		}

		public void print()
		{
			try
			{
				List<Cls_PassDataToReport> list = new List<Cls_PassDataToReport>();
				list.Clear();
				ToWord toWord = new ToWord(dataAcess.DisplayNumbers.ReadAmount(dgv_currency.CurrentRow.Cells[2].Value), Program.dal.Currencys(dgv_currency.CurrentRow.Cells[3].Value.ToString()));
				ToWord toWord2 = new ToWord(dataAcess.DisplayNumbers.ReadAmount(dgv_currency.CurrentRow.Cells[2].Value), Program.dal.Currencys(dgv_currency.CurrentRow.Cells[3].Value.ToString()));
				list.Add(new Cls_PassDataToReport
				{
					number = dgv_currency.CurrentRow.Cells[11].Value.ToString(),
					amount = FormatNumber(Convert.ToDouble(dgv_currency.CurrentRow.Cells[2].Value.ToString())),
					currency = dgv_currency.CurrentRow.Cells[3].Value.ToString(),
					currency2 = dgv_currency.CurrentRow.Cells[3].Value.ToString(),
					accountname = dgv_currency.CurrentRow.Cells[4].Value.ToString(),
					mcamount = dgv_currency.CurrentRow.Cells[2].Value.ToString(),
					notes = dgv_currency.CurrentRow.Cells[7].Value.ToString(),
					price = "سند قيد بسيط",
					accountname2 = dgv_currency.CurrentRow.Cells[5].Value.ToString(),
					date = dgv_currency.CurrentRow.Cells[6].Value.ToString(),
					username = dgv_currency.CurrentRow.Cells[8].Value.ToString(),
					det1 = "نود إشعاركم اننا قد خصمنا من حسابكم لدينا ",
					det2 = "نود إشعاركم اننا قد اضفنا الى حسابكم لدينا ",
					time = dgv_currency.CurrentRow.Cells[10].Value.ToString(),
					type = "سند قيد بسيط",
					stringAmount = toWord.ConvertToArabic().ToString(),
					stringAmount2 = toWord2.ConvertToArabic().ToString(),
					ExchangeNameA = Program.dal.ExchangeNameA,
					ExchangeNameE = Program.dal.ExchangeNameE,
					AddressA = Program.dal.AddressA,
					AddressE = Program.dal.AddressE,
					Tell = Program.dal.Tell,
					prints = printsCounts
				});
				rs.Name = "DataSet1";
				rs.Value = list;
				if (!Station_System.Properties.Settings.Default.showDoc)
				{
					Cls_print cls_print = new Cls_print();
					p++;
					result = Program.dal.ExecuteCommandCustom("update tblSimpleties set prints='" + p + "' where id ='" + dgv_currency.CurrentRow.Cells[0].Value.ToString() + "'");
					cls_print.PrintWithoutShow("Station_System." + Station_System.Properties.Settings.Default.RptName + ".BuyCurrencyRpt.rdlc", rs);
				}
				else
				{
					frm_ShowReport frm_ShowReport = new frm_ShowReport();
					frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
					frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
					frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".BuyCurrencyRpt.rdlc";
					p++;
					result = Program.dal.ExecuteCommandCustom("update tblSimpleties set prints='" + p + "' where id ='" + dgv_currency.CurrentRow.Cells[0].Value.ToString() + "'");
					frm_ShowReport.ShowDialog();
				}
				s = cmb_show.SelectedValue.ToString();
				getColumnsName();
				string docid = dgv_currency.CurrentRow.Cells[0].Value.ToString();
				string columnsName = colName;
				string description = cellsValue;
				string descriptionNew = cellsNewValues;
				string thedate = DateTime.Now.ToString("M/d/yyyy", culturez);
				string userid = clsSettings.userID.ToString();
				DateTime now = DateTime.Now;
				Program.dal.insertAll_intoHistory(docid, "طباعة", "قيد بسيط", columnsName, description, descriptionNew, thedate, userid, now.ToString());
				refresh();
			}
			catch
			{
			}
		}

		public void printAll()
		{
			try
			{
				List<Cls_AllBuySellReport> list = new List<Cls_AllBuySellReport>();
				list.Clear();
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					list.Add(new Cls_AllBuySellReport
					{
						number = dgv_currency.Rows[i].Cells[11].Value.ToString(),
						amount = FormatNumber(Convert.ToDouble(dgv_currency.Rows[i].Cells[2].Value.ToString())),
						currency = dgv_currency.Rows[i].Cells[3].Value.ToString(),
						currency2 = dgv_currency.Rows[i].Cells[3].Value.ToString(),
						accountname = dgv_currency.Rows[i].Cells[4].Value.ToString(),
						mcamount = dgv_currency.Rows[i].Cells[2].Value.ToString(),
						notes = dgv_currency.Rows[i].Cells[7].Value.ToString(),
						price = dgv_currency.Rows[i].Cells[8].Value.ToString(),
						accountname2 = dgv_currency.Rows[i].Cells[5].Value.ToString(),
						date = dgv_currency.Rows[i].Cells[6].Value.ToString(),
						username = clsSettings.userName,
						time = dgv_currency.Rows[i].Cells[10].Value.ToString(),
						type = "القيود البسيطة",
						ExchangeNameA = Program.dal.ExchangeNameA,
						ExchangeNameE = Program.dal.ExchangeNameE,
						AddressA = Program.dal.AddressA,
						AddressE = Program.dal.AddressE,
						Tell = Program.dal.Tell
					});
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllSimpleTiesReport.rdlc";
				frm_ShowReport.ShowDialog();
			}
			catch
			{
			}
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
				List<Cls_AllBuySellReport> list = new List<Cls_AllBuySellReport>();
				list.Clear();
				new frm_ShowReport();
				for (int j = 0; j < num2; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					list.Add(new Cls_AllBuySellReport
					{
						number = dgv_currency.Rows[index].Cells[11].Value.ToString(),
						amount = FormatNumber(Convert.ToDouble(dgv_currency.Rows[index].Cells[2].Value.ToString())),
						currency = dgv_currency.Rows[index].Cells[3].Value.ToString(),
						currency2 = dgv_currency.Rows[index].Cells[3].Value.ToString(),
						accountname = dgv_currency.Rows[index].Cells[4].Value.ToString(),
						mcamount = dgv_currency.Rows[index].Cells[2].Value.ToString(),
						notes = dgv_currency.Rows[index].Cells[7].Value.ToString(),
						price = dgv_currency.Rows[index].Cells[8].Value.ToString(),
						accountname2 = dgv_currency.Rows[index].Cells[5].Value.ToString(),
						date = dgv_currency.Rows[index].Cells[6].Value.ToString(),
						username = clsSettings.userName,
						time = DateTime.Now.ToString("T"),
						type = "القيود البسيطة",
						ExchangeNameA = Program.dal.ExchangeNameA,
						ExchangeNameE = Program.dal.ExchangeNameE,
						AddressA = Program.dal.AddressA,
						AddressE = Program.dal.AddressE,
						Tell = Program.dal.Tell
					});
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllSimpleTiesReport.rdlc";
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private string getLast()
		{
			return "SELECT     dbo.tblSimpleTies.ID, dbo.tblSimpleTies.TheNumber AS الرقم,  Round(dbo.tblSimpleTies.Amount ,3) AS  المبلغ, dbo.tblCurrencies.CurrencyName AS العملة, \r\n                      dbo.tblAccounts.AccountName AS [من حساب], tblAccounts_1.AccountName AS [إلى حساب], convert(varchar,convert(datetime,dbo.tblSimpleTies.TheDate),103)\r\n                      AS التاريخ, dbo.tblSimpleTies.Notes AS ملاحظات, dbo.tblUsers.UserName AS المستخدم, dbo.tblSimpleTies.Prints AS الطبعات, \r\n                      dbo.tblSimpleTies.EnterTime AS [وقت الإدخال],tblSimpleTies.entryid AS [رقم العملية]\r\nFROM         dbo.tblSimpleTies INNER JOIN\r\n                      dbo.tblCurrencies ON dbo.tblSimpleTies.CurrencyID = dbo.tblCurrencies.ID INNER JOIN\r\n                      dbo.tblAccounts ON dbo.tblSimpleTies.FromAccountID = dbo.tblAccounts.ID INNER JOIN\r\n                      dbo.tblAccounts tblAccounts_1 ON dbo.tblSimpleTies.ToAccountID = tblAccounts_1.ID INNER JOIN\r\n                      dbo.tblUsers ON dbo.tblSimpleTies.UserID = dbo.tblUsers.ID " + currentTime + "\r\norder by  dbo.tblSimpleTies.ID";
		}

		private void getshow()
		{
			s = "";
			if (buttonUser.Checked)
			{
				s = " and tblSimpleTies.userid=" + clsSettings.userID + " ";
			}
			if (cmb_show.SelectedIndex == 0)
			{
				s = s + " and tblSimpleTies.thedate='" + dtp2.Value.Date.ToString("M/d/yyyy") + "' ";
			}
		}

		public void refresh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				getshow();
				string query = "SELECT  dbo.tblSimpleTies.ID, dbo.tblSimpleTies.TheNumber AS الرقم,  Round(dbo.tblSimpleTies.Amount ,3) AS  المبلغ, dbo.tblCurrencies.CurrencyName AS العملة, \r\n                      dbo.tblAccounts.AccountName AS [من حساب], tblAccounts_1.AccountName AS [إلى حساب],convert(varchar,convert(datetime,dbo.tblSimpleTies.TheDate),103)\r\n                      AS التاريخ, dbo.tblSimpleTies.Notes AS ملاحظات, dbo.tblUsers.UserName AS المستخدم, dbo.tblSimpleTies.Prints AS الطبعات, \r\n                      dbo.tblSimpleTies.EnterTime AS [وقت الإدخال],tblSimpleTies.entryid AS [رقم العملية]\r\nFROM         dbo.tblSimpleTies INNER JOIN\r\n                      dbo.tblCurrencies ON dbo.tblSimpleTies.CurrencyID = dbo.tblCurrencies.ID INNER JOIN\r\n                      dbo.tblAccounts ON dbo.tblSimpleTies.FromAccountID = dbo.tblAccounts.ID INNER JOIN\r\n                      dbo.tblAccounts tblAccounts_1 ON dbo.tblSimpleTies.ToAccountID = tblAccounts_1.ID INNER JOIN\r\n                      dbo.tblUsers ON dbo.tblSimpleTies.UserID = dbo.tblUsers.ID where tblSimpleTies.id<>0 " + s + "\r\norder by  dbo.tblSimpleTies.ID";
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
				dgv_currency.Columns[0].Visible = false;
				get_accounts();
				dataAcess.Presentation.NativeInputState.Focus(txt_amount);
				s = cmb_show.SelectedValue.ToString();
				dgv_currency.ClearSelection();
				clear();
				if (dgv_currency.Rows.Count > 0)
				{
					dgv_currency.Columns[1].Width = 70;
					dgv_currency.Columns[2].Width = 110;
					dgv_currency.Columns[3].Width = 110;
					dgv_currency.Columns[4].Width = 210;
					dgv_currency.Columns[5].Width = 210;
					dgv_currency.Columns[6].Width = 110;
					dgv_currency.Columns[7].Width = 230;
					dgv_currency.Columns[8].Width = 120;
					dgv_currency.Columns[9].Width = 80;
					dgv_currency.Columns[10].Width = 170;
					dgv_currency.Columns[11].Width = 140;
				}
				if (dgv_currency.Rows.Count <= 1)
				{
					button3.Enabled = false;
				}
				else
				{
					button3.Enabled = true;
				}
				btn_delete.Enabled = false;
				btn_update.Enabled = false;
				dataAcess.Presentation.NativeInputState.Focus(txt_amount);
				cmb_currency.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void clear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			txt_amount.Text = "";
			txt_number.Text = "";
			txt_notes.Text = "";
			cmb_to_account.SelectedIndex = -1;
			cmb_from_account.SelectedIndex = -1;
			cmb_currency.SelectedIndex = -1;
			process_id = 0.0;
			btn_PrintDoc.Enabled = false;
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
			txt_from_acco_id.Text = "";
			txt_from_acco_id.Text = "";
		}

		public void select()
		{
			try
			{
				process_id = 0.0;
				int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
				if (dgv_currency.Rows.Count <= 1 || cellCount <= 0 || dgv_currency.CurrentRow.Index == dgv_currency.Rows.Count - 1)
				{
					clear();
				}
				else if (dgv_currency.CurrentRow.Cells[0].Value.ToString() != "")
				{
					process_id = Convert.ToDouble(dgv_currency.CurrentRow.Cells[11].Value.ToString());
					txt_number.Text = process_id.ToString();
					txt_amount.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
					cmb_currency.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
					cmb_from_account.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
					cmb_to_account.Text = dgv_currency.CurrentRow.Cells[5].Value.ToString();
					dtp_date.Value = events.DetectDateTimeFormat(dgv_currency.CurrentRow.Cells[6].Value, culturez);
					txt_notes.Text = dgv_currency.CurrentRow.Cells[7].Value.ToString();
					btn_PrintDoc.Enabled = true;
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
				}
			}
			catch
			{
			}
		}

		public void sum()
		{
			columns = 77528;
			if (dgv_currency.CurrentCell.ColumnIndex == 2 && dgv_currency.GetCellCount(DataGridViewElementStates.Selected) > 0)
			{
				columns = dgv_currency.CurrentCell.ColumnIndex;
				Program.dal.sumCells(dgv_currency.CurrentCell.ColumnIndex, dgv_currency);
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
			TextBox textBox = (TextBox)text;
			try
			{
				ballon.RemoveAll();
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

		private void txt_amount_EnabledChanged(object sender, EventArgs e)
		{
		}

		private void txt_amount_Enter(object sender, EventArgs e)
		{
			if (txt_amount.Text.Equals("") || !dataAcess.Presentation.NativeInputState.Focused(txt_amount))
			{
				ballon.RemoveAll();
				ballon.CloseBalloon();
			}
			else
			{
				tooltipShow(txt_amount);
			}
			TextBox textBox = (TextBox)sender;
			if (textBox.Text != "")
			{
				textBox.SelectAll();
			}
			textBox.BackColor = Color.LightGreen;
		}

		private void txt_amount_Enter_1(object sender, EventArgs e)
		{
			if (txt_amount.Text.Equals(""))
			{
				ballon.RemoveAll();
				ballon.CloseBalloon();
			}
			else if (dataAcess.Presentation.NativeInputState.Focused(txt_amount))
			{
				tooltipShow(txt_amount);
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
			if (txt_amount.Text.Equals("") || !dataAcess.Presentation.NativeInputState.Focused(txt_amount))
			{
				ballon.RemoveAll();
				ballon.CloseBalloon();
			}
			else
			{
				tooltipShow(txt_amount);
			}
		}

		private void cmb_from_account_Enter_1(object sender, EventArgs e)
		{
		}

		private void cmb_from_account_Leave_1(object sender, EventArgs e)
		{
		}

		private void ls_Leave(object sender, EventArgs e)
		{
		}

		private void cmb_from_account_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
		}

		private void cmb_from_account_KeyDown(object sender, KeyEventArgs e)
		{
		}

		private void cmb_to_account_Enter(object sender, EventArgs e)
		{
		}

		private void cmb_to_account_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
		}

		private void cmb_to_account_KeyDown(object sender, KeyEventArgs e)
		{
		}

		private void cmb_to_account_Leave(object sender, EventArgs e)
		{
		}

		private void txt_notes_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && !dataAcess.Presentation.NativeInputState.Focused(btn_add))
			{
				btn_add.PerformClick();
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.buttonUser = new DevComponents.DotNetBar.ButtonX();
			this.dtp_date = new System.Windows.Forms.DateTimePicker();
			this.dtp2 = new System.Windows.Forms.DateTimePicker();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_to_acco_id = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_from_acco_id = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_number = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_amount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_to_account = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_from_account = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_add = new System.Windows.Forms.Button();
			this.cmb_show = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_update = new System.Windows.Forms.Button();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button2 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.btn_PrintDoc = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.button4 = new System.Windows.Forms.Button();
			this.dgv_currency = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.groupBox5 = new System.Windows.Forms.GroupBox();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label15 = new System.Windows.Forms.Label();
			this.label17 = new System.Windows.Forms.Label();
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
			this.buttonUser.Location = new System.Drawing.Point(681, 149);
			this.buttonUser.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.buttonUser.Name = "buttonUser";
			this.buttonUser.Size = new System.Drawing.Size(90, 22);
			this.buttonUser.Style = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.buttonUser.SymbolColor = System.Drawing.Color.FromArgb(255, 192, 128);
			this.buttonUser.TabIndex = 1012;
			this.buttonUser.Text = "عرض بالمستخدم";
			this.buttonUser.Click += new System.EventHandler(buttonUser_Click);
			this.dtp_date.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp_date.Font = new System.Drawing.Font("Tahoma", 9f);
			this.dtp_date.Location = new System.Drawing.Point(503, 38);
			this.dtp_date.Margin = new System.Windows.Forms.Padding(0, 4, 1, 0);
			this.dtp_date.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_date.Name = "dtp_date";
			this.dtp_date.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_date.Size = new System.Drawing.Size(100, 22);
			this.dtp_date.TabIndex = 7;
			this.dtp2.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp2.Font = new System.Drawing.Font("Tahoma", 9f);
			this.dtp2.Location = new System.Drawing.Point(772, 149);
			this.dtp2.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.dtp2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp2.Name = "dtp2";
			this.dtp2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp2.Size = new System.Drawing.Size(77, 22);
			this.dtp2.TabIndex = 99;
			this.dtp2.ValueChanged += new System.EventHandler(dtp2_ValueChanged);
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.tableLayoutPanel2.SetColumnSpan(this.txt_notes, 3);
			this.txt_notes.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txt_notes.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txt_notes.Location = new System.Drawing.Point(320, 63);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.txt_notes.Multiline = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.tableLayoutPanel2.SetRowSpan(this.txt_notes, 2);
			this.txt_notes.Size = new System.Drawing.Size(283, 49);
			this.txt_notes.TabIndex = 6;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.KeyDown += new System.Windows.Forms.KeyEventHandler(txt_notes_KeyDown);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.txt_to_acco_id.Border.Class = "TextBoxBorder";
			this.txt_to_acco_id.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_to_acco_id.Location = new System.Drawing.Point(975, 151);
			this.txt_to_acco_id.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.txt_to_acco_id.Multiline = true;
			this.txt_to_acco_id.Name = "txt_to_acco_id";
			this.txt_to_acco_id.PreventEnterBeep = true;
			this.txt_to_acco_id.Size = new System.Drawing.Size(35, 17);
			this.txt_to_acco_id.TabIndex = 4;
			this.txt_to_acco_id.TabStop = false;
			this.txt_to_acco_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_to_acco_id.Visible = false;
			this.txt_to_acco_id.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_to_acco_id.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_to_acco_id.Leave += new System.EventHandler(text_leav);
			this.txt_from_acco_id.Border.Class = "TextBoxBorder";
			this.txt_from_acco_id.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_from_acco_id.Location = new System.Drawing.Point(986, 115);
			this.txt_from_acco_id.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.txt_from_acco_id.Multiline = true;
			this.txt_from_acco_id.Name = "txt_from_acco_id";
			this.txt_from_acco_id.PreventEnterBeep = true;
			this.txt_from_acco_id.Size = new System.Drawing.Size(24, 13);
			this.txt_from_acco_id.TabIndex = 2;
			this.txt_from_acco_id.TabStop = false;
			this.txt_from_acco_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_from_acco_id.Visible = false;
			this.txt_from_acco_id.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_from_acco_id.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_from_acco_id.Leave += new System.EventHandler(text_leav);
			this.txt_number.Border.Class = "TextBoxBorder";
			this.txt_number.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_number.Dock = System.Windows.Forms.DockStyle.Top;
			this.txt_number.Enabled = false;
			this.txt_number.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txt_number.Location = new System.Drawing.Point(320, 38);
			this.txt_number.Margin = new System.Windows.Forms.Padding(0, 4, 1, 0);
			this.txt_number.Multiline = true;
			this.txt_number.Name = "txt_number";
			this.txt_number.PreventEnterBeep = true;
			this.txt_number.Size = new System.Drawing.Size(124, 21);
			this.txt_number.TabIndex = 27;
			this.txt_number.TabStop = false;
			this.txt_number.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_number.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_amount.AutoSelectAll = true;
			this.txt_amount.BackColor = System.Drawing.Color.White;
			this.txt_amount.Border.Class = "TextBoxBorder";
			this.txt_amount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_amount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txt_amount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txt_amount.Location = new System.Drawing.Point(850, 38);
			this.txt_amount.Margin = new System.Windows.Forms.Padding(0, 4, 1, 0);
			this.txt_amount.Multiline = true;
			this.txt_amount.Name = "txt_amount";
			this.txt_amount.PreventEnterBeep = true;
			this.txt_amount.Size = new System.Drawing.Size(97, 21);
			this.txt_amount.TabIndex = 1;
			this.txt_amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_amount.EnabledChanged += new System.EventHandler(txt_amount_EnabledChanged);
			this.txt_amount.TextChanged += new System.EventHandler(txt_amount_TextChanged);
			this.txt_amount.Enter += new System.EventHandler(txt_amount_Enter_1);
			this.txt_amount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_amount.Leave += new System.EventHandler(text_leav);
			this.cmb_to_account.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_to_account.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel2.SetColumnSpan(this.cmb_to_account, 3);
			this.cmb_to_account.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_to_account.DisplayMember = "Text";
			this.cmb_to_account.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_to_account.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_to_account.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_to_account.FocusHighlightEnabled = true;
			this.cmb_to_account.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmb_to_account.FormattingEnabled = true;
			this.cmb_to_account.ItemHeight = 18;
			this.cmb_to_account.Location = new System.Drawing.Point(681, 88);
			this.cmb_to_account.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.cmb_to_account.Name = "cmb_to_account";
			this.cmb_to_account.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_to_account.Size = new System.Drawing.Size(266, 24);
			this.cmb_to_account.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_to_account.TabIndex = 4;
			this.cmb_to_account.SelectedIndexChanged += new System.EventHandler(cmb_account2_SelectedIndexChanged);
			this.cmb_to_account.TextChanged += new System.EventHandler(cmb_account2_TextChanged);
			this.cmb_to_account.Click += new System.EventHandler(cmb_from_account_Click);
			this.cmb_to_account.Enter += new System.EventHandler(cmb_to_account_Enter);
			this.cmb_to_account.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_to_account_KeyDown);
			this.cmb_to_account.Leave += new System.EventHandler(cmb_to_account_Leave);
			this.cmb_to_account.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(cmb_to_account_MouseDoubleClick);
			this.cmb_to_account.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(cmb_to_account_PreviewKeyDown);
			this.cmb_from_account.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_from_account.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel2.SetColumnSpan(this.cmb_from_account, 3);
			this.cmb_from_account.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_from_account.DisplayMember = "Text";
			this.cmb_from_account.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_from_account.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_from_account.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_from_account.FocusHighlightEnabled = true;
			this.cmb_from_account.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmb_from_account.FormattingEnabled = true;
			this.cmb_from_account.ItemHeight = 18;
			this.cmb_from_account.Location = new System.Drawing.Point(681, 63);
			this.cmb_from_account.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.cmb_from_account.Name = "cmb_from_account";
			this.cmb_from_account.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_from_account.Size = new System.Drawing.Size(266, 24);
			this.cmb_from_account.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_from_account.TabIndex = 3;
			this.cmb_from_account.SelectedIndexChanged += new System.EventHandler(cmb_accounts_SelectedIndexChanged);
			this.cmb_from_account.TextChanged += new System.EventHandler(cmb_accounts_TextChanged);
			this.cmb_from_account.Click += new System.EventHandler(cmb_from_account_Click);
			this.cmb_from_account.Enter += new System.EventHandler(cmb_from_account_Enter_1);
			this.cmb_from_account.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_from_account_KeyDown);
			this.cmb_from_account.Leave += new System.EventHandler(cmb_from_account_Leave_1);
			this.cmb_from_account.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(cmb_from_account_MouseDoubleClick);
			this.cmb_from_account.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(cmb_from_account_PreviewKeyDown);
			this.btn_add.Dock = System.Windows.Forms.DockStyle.Top;
			this.btn_add.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(850, 113);
			this.btn_add.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(97, 35);
			this.btn_add.TabIndex = 9;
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
			this.cmb_show.Font = new System.Drawing.Font("Tahoma", 9f);
			this.cmb_show.FormattingEnabled = true;
			this.cmb_show.ItemHeight = 17;
			this.cmb_show.Location = new System.Drawing.Point(850, 149);
			this.cmb_show.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.cmb_show.Name = "cmb_show";
			this.cmb_show.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_show.Size = new System.Drawing.Size(97, 23);
			this.cmb_show.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_show.TabIndex = 122;
			this.cmb_show.SelectedIndexChanged += new System.EventHandler(cmb_show_SelectedIndexChanged);
			this.btn_update.Dock = System.Windows.Forms.DockStyle.Top;
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(772, 113);
			this.btn_update.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(77, 35);
			this.btn_update.TabIndex = 10;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.cmb_currency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_currency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_currency.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_currency.DisplayMember = "Text";
			this.cmb_currency.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency.FocusHighlightEnabled = true;
			this.cmb_currency.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 18;
			this.cmb_currency.Location = new System.Drawing.Point(681, 38);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(0, 4, 1, 0);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_currency.Size = new System.Drawing.Size(90, 24);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 2;
			this.cmb_currency.SelectedIndexChanged += new System.EventHandler(cmb_currency_SelectedIndexChanged);
			this.button2.Dock = System.Windows.Forms.DockStyle.Top;
			this.button2.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.button2.Image = Station_System.Properties.Resources.Zoom;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(604, 113);
			this.button2.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(76, 35);
			this.button2.TabIndex = 66;
			this.button2.Text = "بحــــث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Dock = System.Windows.Forms.DockStyle.Top;
			this.button5.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(320, 149);
			this.button5.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(124, 35);
			this.button5.TabIndex = 553;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.btn_delete.Dock = System.Windows.Forms.DockStyle.Top;
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.btn_delete.Image = Station_System.Properties.Resources.Erase1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(681, 113);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(90, 35);
			this.btn_delete.TabIndex = 11;
			this.btn_delete.Text = "حـــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.tableLayoutPanel2.SetColumnSpan(this.button3, 2);
			this.button3.Dock = System.Windows.Forms.DockStyle.Top;
			this.button3.Enabled = false;
			this.button3.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.button3.Image = Station_System.Properties.Resources.Print1;
			this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button3.Location = new System.Drawing.Point(445, 113);
			this.button3.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(158, 35);
			this.button3.TabIndex = 77;
			this.button3.Text = "طباعة الكل";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click);
			this.tableLayoutPanel2.SetColumnSpan(this.btn_PrintDoc, 2);
			this.btn_PrintDoc.Dock = System.Windows.Forms.DockStyle.Top;
			this.btn_PrintDoc.Enabled = false;
			this.btn_PrintDoc.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.btn_PrintDoc.Image = Station_System.Properties.Resources.Print1;
			this.btn_PrintDoc.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_PrintDoc.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_PrintDoc.Location = new System.Drawing.Point(445, 149);
			this.btn_PrintDoc.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.btn_PrintDoc.Name = "btn_PrintDoc";
			this.btn_PrintDoc.Size = new System.Drawing.Size(158, 35);
			this.btn_PrintDoc.TabIndex = 88;
			this.btn_PrintDoc.Text = "طباعة السند";
			this.btn_PrintDoc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_PrintDoc.UseVisualStyleBackColor = true;
			this.btn_PrintDoc.Click += new System.EventHandler(button4_Click);
			this.button1.Dock = System.Windows.Forms.DockStyle.Top;
			this.button1.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(604, 149);
			this.button1.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(76, 35);
			this.button1.TabIndex = 11;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowBalloonOnFocus = true;
			this.openFileDialog1.FileName = "openFileDialog1";
			this.openFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(openFileDialog1_FileOk);
			this.button4.Dock = System.Windows.Forms.DockStyle.Top;
			this.button4.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.button4.Image = Station_System.Properties.Resources.Print1;
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(320, 113);
			this.button4.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(124, 35);
			this.button4.TabIndex = 1014;
			this.button4.Text = "طباعة المحدد";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click_1);
			this.dgv_currency.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgv_currency.BackgroundColor = System.Drawing.Color.Azure;
			this.dgv_currency.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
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
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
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
			this.dgv_currency.Location = new System.Drawing.Point(2, 186);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(2);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dgv_currency.RowTemplate.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
			this.dgv_currency.RowTemplate.Height = 26;
			this.dgv_currency.Size = new System.Drawing.Size(1326, 281);
			this.dgv_currency.TabIndex = 1031;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellContentClick);
			this.dgv_currency.SelectionChanged += new System.EventHandler(dgv_currency_SelectionChanged);
			this.dgv_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(dgv_currency_KeyDown);
			this.dgv_currency.MouseClick += new System.Windows.Forms.MouseEventHandler(dgv_currency_MouseClick);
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
			this.tableLayoutPanel2.Controls.Add(this.txt_from_acco_id, 1, 4);
			this.tableLayoutPanel2.Controls.Add(this.txt_to_acco_id, 1, 5);
			this.tableLayoutPanel2.Controls.Add(this.dgv_currency, 0, 6);
			this.tableLayoutPanel2.Controls.Add(this.dtp_date, 6, 1);
			this.tableLayoutPanel2.Controls.Add(this.buttonUser, 4, 5);
			this.tableLayoutPanel2.Controls.Add(this.button1, 5, 5);
			this.tableLayoutPanel2.Controls.Add(this.dtp2, 3, 5);
			this.tableLayoutPanel2.Controls.Add(this.cmb_show, 2, 5);
			this.tableLayoutPanel2.Controls.Add(this.txt_amount, 2, 1);
			this.tableLayoutPanel2.Controls.Add(this.txt_notes, 6, 2);
			this.tableLayoutPanel2.Controls.Add(this.txt_number, 8, 1);
			this.tableLayoutPanel2.Controls.Add(this.cmb_to_account, 2, 3);
			this.tableLayoutPanel2.Controls.Add(this.cmb_from_account, 2, 2);
			this.tableLayoutPanel2.Controls.Add(this.cmb_currency, 4, 1);
			this.tableLayoutPanel2.Controls.Add(this.btn_delete, 4, 4);
			this.tableLayoutPanel2.Controls.Add(this.btn_update, 3, 4);
			this.tableLayoutPanel2.Controls.Add(this.btn_add, 2, 4);
			this.tableLayoutPanel2.Controls.Add(this.groupBox5, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.panelEx1, 1, 0);
			this.tableLayoutPanel2.Controls.Add(this.label4, 7, 1);
			this.tableLayoutPanel2.Controls.Add(this.label5, 1, 2);
			this.tableLayoutPanel2.Controls.Add(this.label8, 5, 2);
			this.tableLayoutPanel2.Controls.Add(this.label15, 3, 1);
			this.tableLayoutPanel2.Controls.Add(this.label17, 1, 1);
			this.tableLayoutPanel2.Controls.Add(this.label23, 5, 1);
			this.tableLayoutPanel2.Controls.Add(this.label24, 1, 3);
			this.tableLayoutPanel2.Controls.Add(this.groupBox6, 9, 0);
			this.tableLayoutPanel2.Controls.Add(this.button3, 6, 4);
			this.tableLayoutPanel2.Controls.Add(this.button2, 5, 4);
			this.tableLayoutPanel2.Controls.Add(this.btn_PrintDoc, 6, 5);
			this.tableLayoutPanel2.Controls.Add(this.button4, 8, 4);
			this.tableLayoutPanel2.Controls.Add(this.button5, 8, 5);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 7;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 15f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 15f));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(1330, 469);
			this.tableLayoutPanel2.TabIndex = 279;
			this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox5.Location = new System.Drawing.Point(1012, 0);
			this.groupBox5.Margin = new System.Windows.Forms.Padding(0);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.Padding = new System.Windows.Forms.Padding(0);
			this.tableLayoutPanel2.SetRowSpan(this.groupBox5, 6);
			this.groupBox5.Size = new System.Drawing.Size(318, 184);
			this.groupBox5.TabIndex = 242;
			this.groupBox5.TabStop = false;
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.tableLayoutPanel2.SetColumnSpan(this.panelEx1, 8);
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx1.Location = new System.Drawing.Point(321, 6);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(2, 6, 2, 2);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(689, 26);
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
			this.panelEx1.Text = "قيـــــد بسيــــط";
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label4.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label4.Location = new System.Drawing.Point(444, 38);
			this.label4.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(57, 24);
			this.label4.TabIndex = 208;
			this.label4.Text = "رقم السند:";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label5.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label5.Location = new System.Drawing.Point(949, 62);
			this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(61, 25);
			this.label5.TabIndex = 202;
			this.label5.Text = "من حسـاب:";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label8.AutoSize = true;
			this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label8.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label8.Location = new System.Drawing.Point(605, 62);
			this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(73, 25);
			this.label8.TabIndex = 205;
			this.label8.Text = "ملاحظات:";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label15.AutoSize = true;
			this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label15.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label15.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label15.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label15.Location = new System.Drawing.Point(771, 38);
			this.label15.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(77, 24);
			this.label15.TabIndex = 201;
			this.label15.Text = "العملة:";
			this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label17.AutoSize = true;
			this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label17.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label17.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label17.Location = new System.Drawing.Point(947, 38);
			this.label17.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(64, 24);
			this.label17.TabIndex = 200;
			this.label17.Text = "المبلــــــــغ:";
			this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label23.AutoSize = true;
			this.label23.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label23.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label23.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label23.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label23.Location = new System.Drawing.Point(603, 38);
			this.label23.Margin = new System.Windows.Forms.Padding(1, 4, 0, 0);
			this.label23.Name = "label23";
			this.label23.Size = new System.Drawing.Size(76, 24);
			this.label23.TabIndex = 208;
			this.label23.Text = "التـــاريخ:";
			this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label24.AutoSize = true;
			this.label24.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label24.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label24.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label24.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label24.Location = new System.Drawing.Point(949, 87);
			this.label24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label24.Name = "label24";
			this.label24.Size = new System.Drawing.Size(61, 25);
			this.label24.TabIndex = 203;
			this.label24.Text = "الى حساب:";
			this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.groupBox6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox6.Location = new System.Drawing.Point(0, 0);
			this.groupBox6.Margin = new System.Windows.Forms.Padding(0);
			this.groupBox6.Name = "groupBox6";
			this.groupBox6.Padding = new System.Windows.Forms.Padding(0);
			this.tableLayoutPanel2.SetRowSpan(this.groupBox6, 6);
			this.groupBox6.Size = new System.Drawing.Size(319, 184);
			this.groupBox6.TabIndex = 242;
			this.groupBox6.TabStop = false;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1330, 469);
			base.Controls.Add(this.tableLayoutPanel2);
			this.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			base.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			base.Name = "frm_SimpleTies";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "القيود البسطة";
			base.Activated += new System.EventHandler(frm_SimpleTies_Activated);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_SimpleTies_FormClosing);
			base.Load += new System.EventHandler(frm_SimpleTies_Load);
			base.Shown += new System.EventHandler(frm_SimpleTies_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel2.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
