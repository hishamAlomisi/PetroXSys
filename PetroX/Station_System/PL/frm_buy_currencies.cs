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
	public class frm_buy_currencies : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private string senderNumber = "0";

		private double senderAmount;

		private string senderCurrency = "";

		private string senderAccount = "";

		private ReportDataSource rs = new ReportDataSource();

		private string printsCounts;

		private int p;

		private DataTable dt = new DataTable();

		private Cls_Permissions per = new Cls_Permissions();

		private cls_login bl1 = new cls_login();

		private string result;

		private string Notes;

		private double process_id;

		private string Deffaccount = "";

		private bool def;

		private double price;

		private double amount;

		private string s;

		private DataTable dtSearsh = new DataTable();

		private string dateType;

		private string usersType;

		private int x;

		private CultureInfo culturez = new CultureInfo("en-US");

		private int rowIndex;

		private string colName;

		private string cellsValue;

		private string cellsNewValues;

		private string rowsIndex;

		private double MaxPrice;

		private double MinPrice;

		private DataTable dtsd;

		private DataTable dtsd2;

		private string ss = "";

		private DataTable dtF = new DataTable();

		private string Ser;

		private int click = 1;

		private int clickSecond;

		private int columns = 77528;

		private string users = "";

		private string accounts = "";

		private IContainer components;

		private DataGridView dgv_currency;

		private Button button5;

		private Button button4;

		private Button button1;

		private Button btn_PrintAll;

		private Button btn_delete;

		private Button button2;

		private Button btn_update;

		private Button btn_add;

		private Label label11;

		private Label label10;

		private Label label9;

		private TextBoxX txt_totalAmount;

		private TextBoxX txt_notes;

		private TextBoxX txt_acco_id;

		private TextBoxX txt_becos;

		private TextBoxX txt_number;

		private ComboBoxEx cmb_currency2;

		private ComboBoxEx cmb_types;

		private ComboBoxEx cmb_sorce;

		private ComboBoxEx cmb_customer;

		private Label label6;

		private Label label5;

		private Label label7;

		private Label label2;

		private DateTimePicker dtp2;

		private ComboBoxEx cmb_show;

		private Button btn_PrentDoc;

		private Label label13;

		private Label label12;

		private DateTimePicker dtp_date;

		private BalloonTip ballon;

		private PanelEx panelEx4;

		private ButtonX buttonUser;

		private GroupBox groupBox1;

		private GroupBox groupBox2;

		private GroupBox groupBox3;

		private GroupBox groupBox4;

		private TableLayoutPanel tableLayoutPanel1;

		private ComboBoxEx cmb_branch;

		private Label label16;

		public TextBoxX txt_price;

		public TextBoxX txt_amount;

		public ComboBoxEx cmb_accounts;

		public ComboBoxEx cmb_currency;

		public frm_buy_currencies()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		public frm_buy_currencies(string theNumber)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			senderNumber = theNumber;
		}

		public frm_buy_currencies(string currencyName, double amounts, string accountName)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			senderAmount = amounts;
			senderCurrency = currencyName;
			senderAccount = accountName;
			if (senderAmount != 0.0 && senderCurrency != "")
			{
				txt_amount.Text = senderAmount.ToString();
				cmb_currency.Text = senderCurrency;
				cmb_accounts.Text = senderAccount;
				dataAcess.Presentation.NativeInputState.Focus(txt_price);
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		public void prints()
		{
			try
			{
				List<Cls_PassDataToReport> list = new List<Cls_PassDataToReport>();
				list.Clear();
				ToWord toWord = new ToWord(dataAcess.DisplayNumbers.ReadAmount(dgv_currency.CurrentRow.Cells[2].Value), Program.dal.Currencys(dgv_currency.CurrentRow.Cells[3].Value.ToString()));
				ToWord toWord2 = new ToWord(dataAcess.DisplayNumbers.ReadAmount(dgv_currency.CurrentRow.Cells[5].Value), Program.dal.Currencys(dgv_currency.CurrentRow.Cells[6].Value.ToString()));
				Cls_PassDataToReport cls_PassDataToReport = new Cls_PassDataToReport();
				cls_PassDataToReport.number = dgv_currency.CurrentRow.Cells[16].Value.ToString();
				cls_PassDataToReport.amount = FormatNumber(Convert.ToDouble(dgv_currency.CurrentRow.Cells[2].Value.ToString()));
				cls_PassDataToReport.currency = dgv_currency.CurrentRow.Cells[3].Value.ToString();
				cls_PassDataToReport.accountname = dgv_currency.CurrentRow.Cells[4].Value.ToString();
				cls_PassDataToReport.accountname2 = dgv_currency.CurrentRow.Cells[4].Value.ToString();
				cls_PassDataToReport.mcamount = FormatNumber(Convert.ToDouble(dgv_currency.CurrentRow.Cells[5].Value.ToString()));
				cls_PassDataToReport.currency2 = dgv_currency.CurrentRow.Cells[6].Value.ToString();
				cls_PassDataToReport.notes = dgv_currency.CurrentRow.Cells[8].Value.ToString();
				cls_PassDataToReport.price = " شراء " + dgv_currency.CurrentRow.Cells[2].Value.ToString() + dgv_currency.CurrentRow.Cells[3].Value.ToString() + " بسعر " + dgv_currency.CurrentRow.Cells[10].Value.ToString();
				cls_PassDataToReport.date = dgv_currency.CurrentRow.Cells[7].Value.ToString();
				cls_PassDataToReport.username = dgv_currency.CurrentRow.Cells[11].Value.ToString();
				cls_PassDataToReport.det1 = "نود إشعاركم اننا قد خصمنا من حسابكم لدينا ";
				cls_PassDataToReport.det2 = "نود إشعاركم اننا قد اضفنا الى حسابكم لدينا ";
				cls_PassDataToReport.stringAmount = toWord.ConvertToArabic().ToString();
				cls_PassDataToReport.stringAmount2 = toWord2.ConvertToArabic().ToString();
				cls_PassDataToReport.time = dgv_currency.CurrentRow.Cells[13].Value.ToString();
				cls_PassDataToReport.type = "سند أشعار شراء ";
				cls_PassDataToReport.ExchangeNameA = Program.dal.ExchangeNameA;
				cls_PassDataToReport.ExchangeNameE = Program.dal.ExchangeNameE;
				cls_PassDataToReport.AddressA = Program.dal.AddressA;
				cls_PassDataToReport.AddressE = Program.dal.AddressE;
				cls_PassDataToReport.Tell = Program.dal.Tell;
				cls_PassDataToReport.prints = printsCounts;
				Cls_PassDataToReport item = cls_PassDataToReport;
				list.Add(item);
				rs.Name = "DataSet1";
				rs.Value = list;
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".BuyCurrencyRpt.rdlc";
				p++;
				result = Program.dal.ExecuteCommandCustom("update tblBuyCurrencies set prints='" + p + "' where id ='" + dgv_currency.CurrentRow.Cells[0].Value.ToString() + "'");
				frm_ShowReport.ShowDialog();
				s = cmb_show.SelectedValue.ToString();
				getColumnsName();
				Program.dal.insertAll_intoHistory(dgv_currency.CurrentRow.Cells[0].Value.ToString(), "طباعة", "شراء عملة", colName, cellsValue, cellsNewValues, dtp_date.Value.Date.ToString("M/d/yyyy"), clsSettings.userID.ToString(), DateTime.Now.ToString());
				refresh();
			}
			catch
			{
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (process_id != 0.0)
			{
				p = 0;
				if (dgv_currency.CurrentRow.Cells[12].Value.ToString().Equals(""))
				{
					return;
				}
				printsCounts = dgv_currency.CurrentRow.Cells[12].Value.ToString();
				if (printsCounts.Equals("null"))
				{
					p = 0;
					printsCounts = "";
					prints();
					return;
				}
				p = Convert.ToInt32(dgv_currency.CurrentRow.Cells[12].Value.ToString());
				if (p > 0 && MessageBox.Show("لقد قمت بطباعة هذا السند من قبل \n هل تريد طباعة نسخة مكررة؟", "طباعة سند شراء", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					printsCounts = "نسخة مكررة";
					prints();
				}
			}
			else
			{
				MessageBox.Show("قم بتحديد صف لطباعته");
			}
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

		private void getaccounts()
		{
			DataTable dataTable = new DataTable();
			if (!cmb_branch.Enabled)
			{
				string lst = bl1.get_accountsList(Program.groupUser_id.ToString());
				dataTable = bl.getselect_Accounts("", lst);
			}
			else if (cmb_branch.SelectedIndex == 0)
			{
				string lst2 = "";
				dataTable = bl.getselect_Accounts("", lst2);
			}
			else
			{
				dataTable = Requests.getData("select * from tblAccounts where accountType<>'رئيسي' " + accounts);
				DataTable dataTable2 = new DataTable();
				dataTable2 = Requests.getData("select DISTINCT tblAccounts.id,tbl_Accounts_permessions.fathernumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + cmb_branch.SelectedValue?.ToString() + " and tbl_Accounts_permessions.fatherNumber='4123' ");
				if (dataTable2.Rows.Count > 0)
				{
					Deffaccount = dataTable2.Rows[0][0].ToString();
				}
				else
				{
					Deffaccount = "";
				}
			}
			cmb_accounts.DataSource = dataTable;
			cmb_accounts.DisplayMember = dataTable.Columns[2].ToString();
			cmb_accounts.ValueMember = dataTable.Columns[0].ToString();
			cmb_accounts.Text = clsSettings.FoundName;
			txt_acco_id.Text = "";
		}

		public void get_currency_accounts()
		{
			DataTable dataTable = new DataTable();
			dt = ReferenceData.Read(ReferenceKind.Currencies, "select * from tblCurrencies");
			dataTable = bl.get_currences("sp_get_currency", "null");
			cmb_currency.DataSource = dt;
			cmb_currency.DisplayMember = dt.Columns[1].ToString();
			cmb_currency.ValueMember = dt.Columns[0].ToString();
			cmb_currency2.DataSource = dataTable;
			cmb_currency2.DisplayMember = dataTable.Columns[1].ToString();
			cmb_currency2.ValueMember = dataTable.Columns[0].ToString();
			cmb_currency2.SelectedIndex = 0;
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "datetime";
			dataTable2.Rows[0]["sho_diplay"] = "حسب تاريخ";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["sho_type"] = "null";
			dataTable2.Rows[1]["sho_diplay"] = "كافة السجلات";
			cmb_show.DataSource = dataTable2;
			cmb_show.DisplayMember = "sho_diplay";
			cmb_show.ValueMember = "sho_type";
			bl1.getBranches(cmb_branch);
		}

		private void frm_buy_currencies_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			x = 0;
			try
			{
				dtp_date.Format = DateTimePickerFormat.Custom;
				dtp_date.CustomFormat = "dd/MM/yyyy";
				dtp2.Format = DateTimePickerFormat.Custom;
				dtp2.CustomFormat = "dd/MM/yyyy";
				get_currency_accounts();
				if (clsSettings.userGroupName.Contains("مدراء النظام"))
				{
					cmb_branch.Enabled = true;
				}
				else
				{
					cmb_branch.Text = clsSettings.userGroupName;
					cmb_branch.Enabled = false;
				}
				getaccounts();
				if (Station_System.Properties.Settings.Default.BuyCurrDeff == string.Empty)
				{
					MessageBox.Show("يجب عليك تعيين حسابات الفوارق لهذا الفرع", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
				}
			}
			catch
			{
			}
		}

		private void cmb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
			cmb_accounts_TextChanged(sender, e);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				s = cmb_show.SelectedValue.ToString();
				refresh();
				dataAcess.Presentation.NativeInputState.Focus(txt_amount);
				x = 0;
			}
			catch
			{
			}
		}

		public void add_new()
		{
			try
			{
				dtsd = new DataTable();
				dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.Date.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
				if (dtsd.Rows.Count <= 0)
				{
					if (cmb_currency2.Text == "" || cmb_currency2.SelectedIndex < 0)
					{
						cls_Messages.Error_M("يجب تحديد عملة المقابل");
						dataAcess.Presentation.NativeInputState.Focus(cmb_currency2);
					}
					else if (txt_amount.Text != "" && txt_price.Text != "" && txt_totalAmount.Text != "" && cmb_accounts.Text != "" && cmb_currency.Text != "" && cmb_accounts.SelectedIndex >= 0 && cmb_currency.SelectedIndex >= 0 && cmb_currency2.SelectedIndex >= 0)
					{
						Notes = "شراء " + txt_amount.Text + " " + cmb_currency.Text + " بسعر " + txt_price.Text + " ويقابلها " + txt_totalAmount.Text + " " + cmb_currency2.Text + "/" + txt_notes.Text;
						string[] parameters = new string[19]
						{
							clsSettings.userID.ToString(),
							dtp_date.Value.Date.ToString("M/d/yyyy"),
							txt_notes.Text,
							"1",
							DateTime.Now.ToString(),
							DateTime.Now.Year.ToString(),
							txt_amount.Text,
							cmb_currency.SelectedValue.ToString(),
							cmb_currency2.SelectedValue.ToString(),
							txt_totalAmount.Text,
							cmb_customer.Text,
							txt_price.Text,
							txt_becos.Text,
							cmb_sorce.Text,
							cmb_accounts.SelectedValue.ToString(),
							cmb_accounts.Text,
							"buy",
							Notes,
							Deffaccount
						};
						try { result = bl.AddSellBuy2(parameters); }
						catch (Exception ex) { MessageBox.Show(ex.Message); return; }
						if (Convert.ToInt32(result) > 0)
						{
							s = cmb_show.SelectedValue.ToString();
							refresh();
							x = 0;
						}
						else
						{
							MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "شراء عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
					else
					{
						MessageBox.Show("يجب تعبئة كافة الحقول", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
				else
				{
					MessageBox.Show(" لايمكن الاضافة بهذا التاريخ بسبب قيود اقفال العمليات  ", "شراء علمة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch
			{
			}
		}

		private bool getDeffAccount()
		{
			def = false;
			if (!cmb_branch.Enabled || cmb_branch.SelectedIndex == 0)
			{
				Deffaccount = Station_System.Properties.Settings.Default.BuyCurrDeff;
			}
			if (Deffaccount != "" && Deffaccount != string.Empty && Deffaccount != " ")
			{
				def = true;
			}
			else
			{
				MessageBox.Show("يجب عليك تعيين حسابات الفوارق لهذا الفرع", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
				def = false;
			}
			return def;
		}

		private void nBill()
		{
			if (Deffaccount == string.Empty || Deffaccount == "" || Deffaccount == " ")
			{
				MessageBox.Show("يجب عليك تعيين حساب الفوارق لهذا الفرع", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
			}
			else
			{
				add_new();
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (txt_price.Text != "")
			{
				if (Convert.ToDouble(txt_price.Text) > MaxPrice || Convert.ToDouble(txt_price.Text) < MinPrice)
				{
					MessageBox.Show("يجب ان يكون سعر التحويل في المدى المحدد بين ادنى سعر واعلى سعر", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(txt_price);
				}
				else if (cmb_accounts.SelectedIndex <= -1)
				{
					MessageBox.Show("اسم الحساب هذا غير صحيح", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_accounts);
				}
				else
				{
					if (!bl.checkAccountProteced(cmb_accounts))
					{
						return;
					}
					if (cmb_currency.SelectedIndex <= -1 || cmb_currency2.SelectedIndex <= -1)
					{
						MessageBox.Show("خطأ في اختيار عملة", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						dataAcess.Presentation.NativeInputState.Focus(cmb_currency);
					}
					else if (DateTime.Now.Date.ToString("M/d/yyyy") != dtp_date.Value.Date.ToString("M/d/yyyy"))
					{
						if (MessageBox.Show("انت على وشك الاضافة بتاريخ مختلف \n هل تريد المتابعة ؟", "عملية شراء", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
						{
							if (cmb_currency.SelectedValue.ToString() == cmb_currency2.SelectedValue.ToString())
							{
								MessageBox.Show("لايمكن ان تتساوى العملة وعملة القيمة", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							}
							else if (getDeffAccount())
							{
								nBill();
							}
						}
					}
					else if (cmb_currency.SelectedValue.ToString() == cmb_currency2.SelectedValue.ToString())
					{
						MessageBox.Show("لايمكن ان تتساوى العملة وعملة القيمة", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (getDeffAccount())
					{
						nBill();
					}
				}
			}
			else
			{
				MessageBox.Show("يجب ادخال سعر التحويل", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(txt_price);
			}
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
			if (txt_amount.Text != "" && txt_price.Text != "")
			{
				try
				{
					amount = Convert.ToDouble(txt_amount.Text);
					price = Convert.ToDouble(txt_price.Text);
					txt_totalAmount.Text = (amount * price).ToString();
				}
				catch
				{
				}
			}
		}

		public DataTable gets()
		{
			try
			{
				string query = "SELECT     dbo.tblBuyCurrencies.ID, dbo.tblBuyCurrencies.TheNumber AS الرقم,round(dbo.tblBuyCurrencies.SourceAmount,3) AS المبلغ,                dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ],round( dbo.tblBuyCurrencies.TargetAmount,3) AS القيمة, tblCurrencies_1.CurrencyName AS [عملة القيمة], convert(varchar,convert(datetime,dbo.tblBuyCurrencies.TheDate),103) AS التاريخ, dbo.tblBuyCurrencies.Notes AS ملاحظات,                       dbo.tblBuyCurrencies.CashCustomerName AS [اسم زبون النقد],round( dbo.tblBuyCurrencies.price,3) AS السعر, dbo.tblUsers.UserName AS المستخدم, dbo.tblBuyCurrencies.Prints AS الطبعات, dbo.tblBuyCurrencies.EnterTime AS [وقت الإدخال], dbo.tblBuyCurrencies.Purpose AS الغرض, dbo.tblBuyCurrencies.Source AS المصدر ,dbo.tblBuyCurrencies.entryid AS [رقم السند]  FROM         dbo.tblBuyCurrencies INNER JOIN                       dbo.tblAccounts ON dbo.tblBuyCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN                                 dbo.tblCurrencies ON dbo.tblBuyCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblBuyCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN          \r\ndbo.tblUsers ON dbo.tblBuyCurrencies.UserID = dbo.tblUsers.ID\r\nwhere dbo.tblBuyCurrencies.entryid=" + process_id;
				dtsd = new DataTable();
				dtsd = Requests.getData(query);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return dtsd;
		}

		public void sum()
		{
			columns = 77528;
			if ((dgv_currency.CurrentCell.ColumnIndex == 2 || dgv_currency.CurrentCell.ColumnIndex == 5 || dgv_currency.CurrentCell.ColumnIndex == 10) && dgv_currency.GetCellCount(DataGridViewElementStates.Selected) > 0)
			{
				columns = dgv_currency.CurrentCell.ColumnIndex;
				Program.dal.sumCells(dgv_currency.CurrentCell.ColumnIndex, dgv_currency);
			}
		}

		private void showType()
		{
			dateType = " ";
			usersType = " ";
			if (buttonUser.Checked)
			{
				usersType = " and tblBuyCurrencies.userid=" + clsSettings.userID + " ";
			}
			if (s == "update")
			{
				dateType = " and tblBuyCurrencies.TheDate ='" + dtp_date.Value.Date.ToString("M/d/yyyy") + "'";
			}
			else if (cmb_show.SelectedIndex == 0)
			{
				dateType = " and tblBuyCurrencies.TheDate ='" + dtp2.Value.Date.ToString("M/d/yyyy") + "'";
			}
		}

		public void refresh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				showType();
				dgv_currency.DataSource = Requests.getData("SELECT  dbo.tblBuyCurrencies.ID, dbo.tblBuyCurrencies.TheNumber AS الرقم,Round(dbo.tblBuyCurrencies.SourceAmount,3) AS المبلغ,                dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ],Round( dbo.tblBuyCurrencies.TargetAmount,3) AS القيمة, tblCurrencies_1.CurrencyName AS [عملة القيمة],convert(varchar,convert(datetime,dbo.tblBuyCurrencies.TheDate),103) AS التاريخ, dbo.tblBuyCurrencies.Notes AS ملاحظات,                       dbo.tblBuyCurrencies.CashCustomerName AS [اسم زبون النقد], dbo.tblBuyCurrencies.price AS السعر, dbo.tblUsers.UserName AS المستخدم, dbo.tblBuyCurrencies.Prints AS الطبعات, dbo.tblBuyCurrencies.EnterTime AS [وقت الإدخال], dbo.tblBuyCurrencies.Purpose AS الغرض, dbo.tblBuyCurrencies.Source AS المصدر ,dbo.tblBuyCurrencies.entryid AS [رقم السند]  FROM         dbo.tblBuyCurrencies INNER JOIN                       dbo.tblAccounts ON dbo.tblBuyCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN                                 dbo.tblCurrencies ON dbo.tblBuyCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblBuyCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN           \r\ndbo.tblUsers ON dbo.tblBuyCurrencies.UserID = dbo.tblUsers.ID where dbo.tblBuyCurrencies.ID<>0 " + dateType + usersType + users + " order by  dbo.tblBuyCurrencies.ID");
				dgv_currency.Columns[0].Visible = false;
				txt_amount.Text = "";
				txt_becos.Text = "";
				txt_price.Text = "";
				txt_notes.Text = "";
				cmb_currency.SelectedIndex = 0;
				txt_totalAmount.Text = "";
				cmb_accounts.Text = clsSettings.FoundName;
				txt_acco_id.Text = "";
				s = cmb_show.SelectedValue.ToString();
				dgv_currency.ClearSelection();
				dgv_currency.CurrentCell = null;
				button4.Enabled = false;
				if (dgv_currency.Rows.Count > 0)
				{
					dgv_currency.Columns[1].Width = 60;
					dgv_currency.Columns[2].Width = 100;
					dgv_currency.Columns[3].Width = 100;
					dgv_currency.Columns[4].Width = 200;
					dgv_currency.Columns[5].Width = 150;
					dgv_currency.Columns[6].Width = 100;
					dgv_currency.Columns[7].Width = 110;
					dgv_currency.Columns[8].Width = 220;
					dgv_currency.Columns[9].Width = 120;
					dgv_currency.Columns[10].Width = 60;
					dgv_currency.Columns[11].Width = 110;
					dgv_currency.Columns[12].Width = 70;
					dgv_currency.Columns[13].Width = 120;
					dgv_currency.Columns[14].Width = 65;
					dgv_currency.Columns[15].Width = 100;
					dgv_currency.Columns[16].Width = 100;
				}
				if (dgv_currency.Rows.Count > 1)
				{
					btn_PrintAll.Enabled = true;
				}
				else
				{
					btn_PrintAll.Enabled = false;
				}
				cmb_currency.SelectedIndex = 0;
				cmb_currency2.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			try
			{
				s = cmb_show.SelectedValue.ToString();
				refresh();
			}
			catch
			{
			}
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				if (x == 0)
				{
					x = 1;
				}
			}
			catch
			{
			}
		}

		public void edit()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (txt_number.Text != null)
				{
					if (dialogResult != DialogResult.Yes)
					{
						return;
					}
					if (cmb_currency2.Text == "" || cmb_currency2.SelectedIndex < 0)
					{
						cls_Messages.Error_M("يجب تحديد عملة المقابل");
						dataAcess.Presentation.NativeInputState.Focus(cmb_currency2);
						return;
					}
					if (txt_amount.Text != "" && txt_price.Text != "" && txt_totalAmount.Text != "" && cmb_accounts.Text != "" && cmb_currency.Text != "" && cmb_accounts.SelectedIndex >= 0 && cmb_currency.SelectedIndex >= 0 && cmb_currency2.SelectedIndex >= 0)
					{
						Notes = "شراء " + txt_amount.Text + " " + cmb_currency.Text + " بسعر " + txt_price.Text + " ويقابلها " + txt_totalAmount.Text + " " + cmb_currency2.Text + "/" + txt_notes.Text;
						string[] parameters = new string[20]
						{
							clsSettings.userID.ToString(),
							dtp_date.Value.Date.ToString("M/d/yyyy"),
							txt_notes.Text,
							"1",
							DateTime.Now.ToString(),
							DateTime.Now.Year.ToString(),
							txt_amount.Text,
							cmb_currency.SelectedValue.ToString(),
							cmb_currency2.SelectedValue.ToString(),
							txt_number.Text,
							cmb_customer.Text,
							txt_price.Text,
							txt_becos.Text,
							cmb_sorce.Text,
							cmb_accounts.SelectedValue.ToString(),
							cmb_accounts.Text,
							txt_totalAmount.Text,
							"buy",
							Notes,
							Deffaccount
						};
						try { result = bl.update_SellBuycurrency2(parameters); }
						catch (Exception ex) { MessageBox.Show(ex.Message); return; }
						getColumnsName();
						rowIndex = dgv_currency.CurrentRow.Index;
					}
					if (Convert.ToInt32(result) > 0)
					{
						getNewValue();
						Program.dal.insertAll_intoHistory(rowsIndex, "تعديل", "شراء عملة", colName, cellsValue, cellsNewValues, DateTime.Now.ToString("M/d/yyyy", culturez), clsSettings.userID.ToString(), DateTime.Now.ToString());
						MessageBox.Show("تمت العملية بنجــــــاح", "تعديل عملية شراء", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						process_id = 0.0;
						txt_number.Text = "";
						txt_amount.Text = "";
						cmb_currency.Text = "";
						cmb_accounts.Text = clsSettings.FoundName;
						txt_totalAmount.Text = "";
						cmb_currency2.SelectedIndex = 0;
						txt_notes.Text = "";
						cmb_customer.Text = "";
						txt_price.Text = "";
					}
					else
					{
						MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل عملية شراء", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
				else
				{
					MessageBox.Show("يجب   اختيار سجل اولا\u064b", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch
			{
			}
		}

		public void getColumnsName()
		{
			colName = dgv_currency.Columns[1].HeaderText.ToString();
			cellsValue = dgv_currency.CurrentRow.Cells[1].Value.ToString();
			cellsNewValues = "";
			for (int i = 2; i < dgv_currency.Columns.Count; i++)
			{
				colName = colName + "," + dgv_currency.Columns[i].HeaderText.ToString();
				cellsValue = cellsValue + "," + dgv_currency.CurrentRow.Cells[i].Value;
			}
		}

		public void del()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].Cells[16].Value.ToString().Equals(txt_number.Text))
					{
						dgv_currency.Rows.Remove(dgv_currency.Rows[i]);
						process_id = 0.0;
						txt_number.Text = "";
						txt_amount.Text = "";
						cmb_currency.Text = "";
						cmb_accounts.Text = clsSettings.FoundName;
						txt_totalAmount.Text = "";
						cmb_currency2.SelectedIndex = 0;
						txt_notes.Text = "";
						cmb_customer.Text = "";
						txt_price.Text = "";
					}
				}
				dgv_currency.Refresh();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void getNewValue()
		{
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].Cells[16].Value.ToString().Equals(txt_number.Text))
					{
						dtsd = new DataTable();
						dtsd = gets();
						rowsIndex = dgv_currency.Rows[i].Cells[0].Value.ToString();
						cellsNewValues = dgv_currency.Rows[i].Cells[1].Value.ToString();
						for (int j = 2; j < dgv_currency.Columns.Count; j++)
						{
							dgv_currency.Rows[i].Cells[j].Value = dtsd.Rows[0][j];
							cellsNewValues = cellsNewValues + "," + dtsd.Rows[0][j];
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btn_delete_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			try
			{
				if (process_id != 0.0)
				{
					if (!bl.checkAccountProteced(cmb_accounts))
					{
						return;
					}
					dtsd = new DataTable();
					dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dgv_currency.CurrentRow.Cells[7].Value?.ToString() + "' ORDER BY tblLockProsesses. id DESC");
					if (dtsd.Rows.Count <= 0)
					{
						if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف عملية الشراء", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes && process_id != 0.0)
						{
							result = bl.deleted(process_id.ToString(), "buy");
							getColumnsName();
							Program.dal.insertAll_intoHistory(dgv_currency.CurrentRow.Cells[0].Value.ToString(), "حذف", "شراء عملة", colName, cellsValue, cellsNewValues, DateTime.Now.ToString("M/d/yyyy", culturez), clsSettings.userID.ToString(), DateTime.Now.ToString());
							if (result != "-1" && result != "0")
							{
								del();
								MessageBox.Show("تمت العملية بنجاح", " عملية الحذف", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								process_id = 0.0;
							}
							else
							{
								MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "شراء عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							}
						}
					}
					else
					{
						MessageBox.Show(" لايمكن الحذف بسبب قيود اقفال العمليات  ", "حذف عملية شراء", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
				else
				{
					MessageBox.Show("يجب تحديد سجل لحذفه", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void tooltipShow(object text)
		{
			TextBox textBox = (TextBox)text;
			try
			{
				if (textBox.Text != "")
				{
					ToWord toWord = new ToWord(Convert.ToDecimal(textBox.Text), Program.dal.Currencys(cmb_currency.Text));
					ballon.SetBalloonCaption(textBox, toWord.ConvertToArabic().ToString());
					ballon.SetBalloonText(textBox, $"{Convert.ToDouble(textBox.Text):n0}");
					ballon.ShowBalloon(textBox);
				}
				else
				{
					ballon.CloseBalloon();
				}
			}
			catch
			{
			}
		}

		private void txt_amount_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (!txt_amount.Text.Equals("") && dataAcess.Presentation.NativeInputState.Focused(txt_amount))
				{
					tooltipShow(txt_amount);
				}
				else
				{
					ballon.CloseBalloon();
				}
				if (txt_amount.Text != "" && txt_price.Text != "")
				{
					amount = Convert.ToDouble(txt_amount.Text);
					price = Convert.ToDouble(txt_price.Text);
					txt_totalAmount.Text = (amount * price).ToString();
				}
			}
			catch
			{
			}
		}

		private void txt_amount_Enter(object sender, EventArgs e)
		{
			txt_amount_TextChanged(sender, e);
			TextBox textBox = (TextBox)sender;
			if (textBox.Text != "")
			{
				textBox.SelectAll();
			}
			textBox.BackColor = Color.LightGreen;
		}

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					if (dt.Rows[i][0].ToString() == cmb_currency.SelectedValue.ToString())
					{
						txt_price.Text = dt.Rows[i]["BuyPrice"].ToString();
						MaxPrice = Convert.ToDouble(dt.Rows[i]["maxPrice"].ToString());
						MinPrice = Convert.ToDouble(dt.Rows[i]["MinPrice"].ToString());
					}
				}
			}
			catch
			{
			}
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (txt_price.Text != "")
			{
				if (Convert.ToDouble(txt_price.Text) > MaxPrice || Convert.ToDouble(txt_price.Text) < MinPrice)
				{
					MessageBox.Show("يجب ان يكون سعر التحويل في المدى المحدد بين ادنى سعر واعلى سعر", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(txt_price);
				}
				else if (process_id == 0.0)
				{
					MessageBox.Show("يجب تحديد سجل لتعديله", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (cmb_accounts.SelectedIndex <= -1)
				{
					MessageBox.Show("اسم الحساب هذا غير صحيح", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_accounts);
				}
				else
				{
					if (!bl.checkAccountProteced(cmb_accounts))
					{
						return;
					}
					if (cmb_currency.SelectedIndex <= -1 || cmb_currency2.SelectedIndex <= -1)
					{
						MessageBox.Show("خطأ في اختيار عملة", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						dataAcess.Presentation.NativeInputState.Focus(cmb_currency);
						return;
					}
					dtsd = new DataTable();
					dtsd2 = new DataTable();
					dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dgv_currency.CurrentRow.Cells[7].Value?.ToString() + "' ORDER BY tblLockProsesses. id DESC");
					dtsd2 = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
					if (dtsd.Rows.Count > 0 || dtsd2.Rows.Count > 0)
					{
						MessageBox.Show(" لايمكن اتمام عملية التعديل بسبب قيود اقفال العمليات  ", "تعديل عملية شراء", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (events.DetectDateTimeFormat(dgv_currency.CurrentRow.Cells[7].Value, culturez).ToString("M/d/yyyy") != dtp_date.Value.ToString("M/d/yyyy"))
					{
						if (MessageBox.Show("انت على وشك الاضافة بتاريخ مختلف \n هل تريد المتابعة ؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
						{
							return;
						}
						if (cmb_currency.SelectedValue.ToString() == cmb_currency2.SelectedValue.ToString())
						{
							MessageBox.Show("لايمكن ان تتساوى العملة وعملة القيمة", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							return;
						}
						new DataTable();
						if (Requests.getData("select * from viewConfiguring where entryid>='" + process_id + "' and الحساب like '%" + dgv_currency.CurrentRow.Cells[4].Value.ToString() + "%'").Rows.Count > 0)
						{
							MessageBox.Show("لايمكن تعديل العملية بسبب قيود المطابقة", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else if (getDeffAccount())
						{
							edit();
						}
					}
					else if (cmb_currency.SelectedValue.ToString() == cmb_currency2.SelectedValue.ToString())
					{
						MessageBox.Show("لايمكن ان تتساوى العملة وعملة القيمة", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						new DataTable();
						if (Requests.getData("select * from viewConfiguring where entryid>='" + process_id + "' and الحساب like '%" + dgv_currency.CurrentRow.Cells[4].Value.ToString() + "%' and العملة='" + dgv_currency.CurrentRow.Cells[3].Value.ToString() + "'").Rows.Count > 0)
						{
							MessageBox.Show("لايمكن تعديل العملية بسبب قيود المطابقة", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else if (getDeffAccount())
						{
							edit();
						}
					}
				}
			}
			else
			{
				MessageBox.Show("يجب ادخال سعر التحويل", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(txt_price);
			}
		}

		private void text_leav(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
			ballon.CloseBalloon();
		}

		private void txt_price_Enter(object sender, EventArgs e)
		{
			txt_amount_Enter(sender, e);
			try
			{
				if (txt_price.Text == "1" || txt_price.Text == "")
				{
					for (int i = 0; i < dt.Rows.Count; i++)
					{
						if (dt.Rows[i][0].ToString() == cmb_currency.SelectedValue.ToString())
						{
							txt_price.Text = dt.Rows[i][3].ToString();
						}
					}
				}
				txt_price.SelectAll();
			}
			catch
			{
			}
		}

		private void cmb_show_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmb_show_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			try
			{
				s = cmb_show.SelectedValue.ToString();
			}
			catch
			{
			}
		}

		private void frm_buy_currencies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (cmb_accounts.Text != "")
				{
					txt_acco_id.Text = bl.search_accounts(cmb_accounts.Text).Rows[0][1].ToString();
				}
				if (cmb_accounts.SelectedIndex < 0)
				{
					txt_acco_id.Text = "";
				}
			}
			catch
			{
			}
		}

		private void cmb_accounts_Enter(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			comboBox.BackColor = Color.LightGreen;
		}

		private void cmb_currency_Leave(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.White;
		}

		private void txt_amount_KeyPress(object sender, KeyPressEventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			if (!char.IsControl(e.KeyChar))
			{
				if (char.IsDigit(e.KeyChar) || e.KeyChar == '.')
				{
					ballon.CloseBalloon();
					return;
				}
				e.Handled = true;
				ballon.SetBalloonCaption(textBox, "ارقام فقط !!");
				ballon.SetBalloonText(textBox, "لايمكن اضافة حروف في هذا الحقل");
				ballon.ShowBalloon(textBox);
				dataAcess.Presentation.NativeInputState.Focus(textBox);
			}
		}

		private void panel1_MouseEnter(object sender, EventArgs e)
		{
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
		}

		private void select()
		{
			process_id = 0.0;
			int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_currency.Rows.Count > 1 && cellCount > 0)
			{
				if (dgv_currency.CurrentCell.RowIndex < dgv_currency.Rows.Count - 1 && dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells[0].Value != null)
				{
					try
					{
						if (cellCount > 0)
						{
							button4.Enabled = true;
							if (cellCount == 1)
							{
								btn_PrentDoc.Enabled = true;
							}
							else
							{
								btn_PrentDoc.Enabled = false;
							}
						}
						else
						{
							button4.Enabled = false;
							btn_PrentDoc.Enabled = false;
						}
						process_id = Convert.ToDouble(dgv_currency.CurrentRow.Cells[16].Value.ToString());
						txt_number.Text = process_id.ToString();
						txt_amount.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
						cmb_currency.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
						cmb_accounts.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
						txt_totalAmount.Text = dgv_currency.CurrentRow.Cells[5].Value.ToString();
						cmb_currency2.Text = dgv_currency.CurrentRow.Cells[6].Value.ToString();
						dtp_date.Value = events.DetectDateTimeFormat(dgv_currency.CurrentRow.Cells[7].Value, culturez);
						rowIndex = dgv_currency.CurrentRow.Index;
						txt_notes.Text = dgv_currency.CurrentRow.Cells[8].Value.ToString();
						cmb_customer.Text = dgv_currency.CurrentRow.Cells[9].Value.ToString();
						txt_price.Text = dgv_currency.CurrentRow.Cells[10].Value.ToString();
						btn_delete.Enabled = true;
						btn_update.Enabled = true;
						return;
					}
					catch (Exception ex)
					{
						cls_Messages.Error_M(ex.Message);
						process_id = 0.0;
						return;
					}
				}
				process_id = 0.0;
				using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
				txt_number.Text = "";
				txt_amount.Text = "";
				cmb_currency.Text = "";
				cmb_accounts.Text = clsSettings.FoundName;
				txt_totalAmount.Text = "";
				cmb_currency2.SelectedIndex = 0;
				txt_notes.Text = "";
				cmb_customer.Text = "";
				txt_price.Text = "";
				btn_PrentDoc.Enabled = false;
				button4.Enabled = false;
				btn_delete.Enabled = false;
				btn_update.Enabled = false;
			}
			else
			{
				process_id = 0.0;
				using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
				txt_number.Text = "";
				txt_amount.Text = "";
				cmb_currency.Text = "";
				cmb_accounts.Text = clsSettings.FoundName;
				txt_totalAmount.Text = "";
				cmb_currency2.SelectedIndex = 0;
				txt_notes.Text = "";
				cmb_customer.Text = "";
				txt_price.Text = "";
				btn_PrentDoc.Enabled = false;
				button4.Enabled = false;
				btn_delete.Enabled = false;
				btn_update.Enabled = false;
			}
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
			select();
		}

		private void frm_buy_currencies_Shown(object sender, EventArgs e)
		{
			try
			{
				refresh();
				Ser = "SELECT  dbo.tblBuyCurrencies.ID, dbo.tblBuyCurrencies.TheNumber AS الرقم,Round(dbo.tblBuyCurrencies.SourceAmount,3) AS المبلغ,                dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ],Round( dbo.tblBuyCurrencies.TargetAmount,3) AS القيمة, tblCurrencies_1.CurrencyName AS [عملة القيمة], convert(varchar,convert(datetime,dbo.tblBuyCurrencies.TheDate),103) AS التاريخ, dbo.tblBuyCurrencies.Notes AS ملاحظات,                       dbo.tblBuyCurrencies.CashCustomerName AS [اسم زبون النقد], dbo.tblBuyCurrencies.price AS السعر, dbo.tblUsers.UserName AS المستخدم, dbo.tblBuyCurrencies.Prints AS الطبعات, dbo.tblBuyCurrencies.EnterTime AS [وقت الإدخال], dbo.tblBuyCurrencies.Purpose AS الغرض, dbo.tblBuyCurrencies.Source AS المصدر ,dbo.tblBuyCurrencies.entryid AS [رقم السند]  FROM         dbo.tblBuyCurrencies INNER JOIN                       dbo.tblAccounts ON dbo.tblBuyCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN                                 dbo.tblCurrencies ON dbo.tblBuyCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblBuyCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN           \r\ndbo.tblUsers ON dbo.tblBuyCurrencies.UserID = dbo.tblUsers.ID where  dbo.tblBuyCurrencies.ID<>0 " + users + " order by  dbo.tblBuyCurrencies.ID";
				dataAcess.Presentation.NativeInputState.Focus(txt_amount);
				if (ss.Contains("شراء عملة"))
				{
					get_select();
				}
				dataAcess.Presentation.NativeInputState.Focus(txt_amount);
				if (senderAmount != 0.0 && senderCurrency != "")
				{
					txt_amount.Text = senderAmount.ToString();
					cmb_currency.Text = senderCurrency;
					cmb_accounts.Text = senderAccount;
					dataAcess.Presentation.NativeInputState.Focus(txt_price);
				}
				else if (senderNumber != "" && senderNumber != "0")
				{
					get_select();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void printSelected(int type)
		{
			try
			{
				int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
				ListBox listBox = new ListBox();
				int num = 0;
				int num3;
				if (cellCount > 0 && type > 0)
				{
					for (int num2 = cellCount - 1; num2 >= 0; num2--)
					{
						for (int i = 0; i < listBox.Items.Count; i++)
						{
							if (listBox.Items[i].Equals(dgv_currency.SelectedCells[num2].RowIndex.ToString()))
							{
								num++;
							}
						}
						if (num > 0)
						{
							num = 0;
						}
						else
						{
							listBox.Items.Add(dgv_currency.SelectedCells[num2].RowIndex.ToString());
						}
					}
					num3 = listBox.Items.Count;
				}
				else
				{
					num3 = dgv_currency.Rows.Count - 1;
				}
				List<Cls_AllBuySellReport> list = new List<Cls_AllBuySellReport>();
				list.Clear();
				for (int j = 0; j < num3; j++)
				{
					num = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					Cls_AllBuySellReport item = new Cls_AllBuySellReport
					{
						number = dgv_currency.Rows[num].Cells[1].Value.ToString(),
						amount = FormatNumber(Convert.ToDouble(dgv_currency.Rows[num].Cells[2].Value.ToString())),
						currency = dgv_currency.Rows[num].Cells[3].Value.ToString(),
						accountname = dgv_currency.Rows[num].Cells[4].Value.ToString(),
						accountname2 = dgv_currency.Rows[num].Cells[4].Value.ToString(),
						mcamount = FormatNumber(Convert.ToDouble(dgv_currency.Rows[num].Cells[5].Value.ToString())),
						currency2 = dgv_currency.Rows[num].Cells[6].Value.ToString(),
						notes = dgv_currency.Rows[num].Cells[8].Value.ToString(),
						price = dgv_currency.Rows[num].Cells[10].Value.ToString(),
						date = dgv_currency.Rows[num].Cells[7].Value.ToString(),
						username = dgv_currency.Rows[num].Cells[11].Value.ToString(),
						time = dgv_currency.Rows[num].Cells[13].Value.ToString(),
						type = "تقرير الشراء",
						ExchangeNameA = Program.dal.ExchangeNameA,
						ExchangeNameE = Program.dal.ExchangeNameE,
						AddressA = Program.dal.AddressA,
						AddressE = Program.dal.AddressE,
						Tell = Program.dal.Tell
					};
					list.Add(item);
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllBuySellReport.rdlc";
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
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

		public void get_select()
		{
			try
			{
				string query = "SELECT dbo.tblBuyCurrencies.ID, dbo.tblBuyCurrencies.TheNumber AS الرقم,dbo.tblBuyCurrencies.SourceAmount AS المبلغ,                dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ], FLOOR(dbo.tblBuyCurrencies.TargetAmount) AS القيمة, tblCurrencies_1.CurrencyName AS [عملة القيمة], convert(varchar,convert(datetime,dbo.tblBuyCurrencies.TheDate),103) AS التاريخ, dbo.tblBuyCurrencies.Notes AS ملاحظات,                       dbo.tblBuyCurrencies.CashCustomerName AS [اسم زبون النقد], dbo.tblBuyCurrencies.price AS السعر, dbo.tblUsers.UserName AS المستخدم, dbo.tblBuyCurrencies.Prints AS الطبعات, dbo.tblBuyCurrencies.EnterTime AS [وقت الإدخال], dbo.tblBuyCurrencies.Purpose AS الغرض, dbo.tblBuyCurrencies.Source AS المصدر ,dbo.tblBuyCurrencies.entryid AS [رقم السند]  FROM         dbo.tblBuyCurrencies INNER JOIN                       dbo.tblAccounts ON dbo.tblBuyCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN                                 dbo.tblCurrencies ON dbo.tblBuyCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblBuyCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN\r\ndbo.tblUsers ON dbo.tblBuyCurrencies.UserID = dbo.tblUsers.ID where tblBuyCurrencies.ID";
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData(query);
				dgv_currency.DataSource = dataTable;
				txt_amount.Text = "";
				txt_becos.Text = "";
				txt_price.Text = "";
				txt_number.Text = "";
				txt_notes.Text = "";
				txt_totalAmount.Text = "";
				dgv_currency.Columns[0].Visible = false;
				dgv_currency.ClearSelection();
				dgv_currency.Rows[0].Selected = true;
				button4.Enabled = false;
				dgv_currency.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dgv_currency.Rows[0].Cells["العملة"]);
				if (dgv_currency.Rows.Count > 1)
				{
					x = 1;
					btn_PrintAll.Enabled = true;
				}
				else
				{
					btn_PrintAll.Enabled = false;
				}
				select();
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
		}

		private void frm_buy_currencies_Activated(object sender, EventArgs e)
		{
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

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void cmb_accounts_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		private void cmb_accounts_Click(object sender, EventArgs e)
		{
			try
			{
				if (click == 2 && clickSecond == Convert.ToInt16(DateTime.Now.Second))
				{
					click = 1;
					new frm_SearshAccount(((ComboBox)sender).Text, sender).ShowDialog();
				}
				else
				{
					click = 2;
					clickSecond = Convert.ToInt16(DateTime.Now.Second);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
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

		private void groupBox2_Enter(object sender, EventArgs e)
		{
		}

		private void groupBox3_Enter(object sender, EventArgs e)
		{
		}

		private void groupBox4_Enter(object sender, EventArgs e)
		{
		}

		private void dtp_date_ValueChanged(object sender, EventArgs e)
		{
		}

		private void getUsers()
		{
			accounts = "";
			users = "";
			if (cmb_branch.SelectedIndex >= 0)
			{
				if (cmb_branch.Enabled)
				{
					if (cmb_branch.SelectedIndex == 0)
					{
						users = "";
					}
					else
					{
						users = bl1.getsList_OFAcc(cmb_branch.SelectedValue.ToString());
					}
				}
				else if (cmb_branch.SelectedIndex > 0)
				{
					users = bl1.getsList_OFAcc(Program.groupUser_id.ToString());
				}
			}
			else
			{
				users = "775288883";
			}
			if (users != "" && users != string.Empty)
			{
				accounts = " and id in(" + users + ") ";
				users = " and tblAccounts.ID in(" + users + ") ";
			}
		}

		private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
		{
			getUsers();
			if (cmb_branch.SelectedIndex >= 0 && cmb_branch.Enabled)
			{
				getaccounts();
			}
		}

		private void label16_Click(object sender, EventArgs e)
		{
		}

		private void dgv_currency_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				columns = 77528;
				if (dgv_currency.CurrentCell.ColumnIndex == 2 || dgv_currency.CurrentCell.ColumnIndex == 5 || dgv_currency.CurrentCell.ColumnIndex == 10)
				{
					columns = dgv_currency.CurrentCell.ColumnIndex;
				}
				if (dgv_currency.GetCellCount(DataGridViewElementStates.Selected) > 0)
				{
					Program.dal.ContextMenu(dgv_currency, columns, e.X, e.Y);
				}
			}
		}

		private void txt_totalAmount_TextChanged(object sender, EventArgs e)
		{
			if (txt_totalAmount.Text != "" && txt_totalAmount.BackColor == Color.LightGreen && txt_amount.Text != "")
			{
				txt_price.Text = (Convert.ToDouble(txt_totalAmount.Text) / Convert.ToDouble(txt_amount.Text)).ToString();
			}
		}

		private void txt_totalAmount_KeyUp(object sender, KeyEventArgs e)
		{
		}

		private void txt_totalAmount_Enter(object sender, EventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			if (textBox.Text != "")
			{
				textBox.SelectAll();
			}
			textBox.BackColor = Color.LightGreen;
		}

		private void txt_acco_id_Enter(object sender, EventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			if (textBox.Text != "")
			{
				textBox.SelectAll();
			}
			textBox.BackColor = Color.LightGreen;
		}

		private void button7_Click_1(object sender, EventArgs e)
		{
		}

		private void buttonUser_Click(object sender, EventArgs e)
		{
			if (buttonUser.Checked)
			{
				buttonUser.Checked = false;
			}
			else
			{
				buttonUser.Checked = true;
			}
			refresh();
		}

		private void cmb_currency_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmb_customer_SelectedValueChanged(object sender, EventArgs e)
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.panelEx4 = new DevComponents.DotNetBar.PanelEx();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label16 = new System.Windows.Forms.Label();
			this.buttonUser = new DevComponents.DotNetBar.ButtonX();
			this.dtp_date = new System.Windows.Forms.DateTimePicker();
			this.dtp2 = new System.Windows.Forms.DateTimePicker();
			this.label2 = new System.Windows.Forms.Label();
			this.txt_totalAmount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.label9 = new System.Windows.Forms.Label();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.label10 = new System.Windows.Forms.Label();
			this.txt_acco_id = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.label13 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.txt_price = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_becos = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_number = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.label7 = new System.Windows.Forms.Label();
			this.txt_amount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_currency2 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_accounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_types = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label5 = new System.Windows.Forms.Label();
			this.cmb_sorce = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label6 = new System.Windows.Forms.Label();
			this.cmb_customer = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_add = new System.Windows.Forms.Button();
			this.cmb_show = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_update = new System.Windows.Forms.Button();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button2 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.btn_PrentDoc = new System.Windows.Forms.Button();
			this.btn_PrintAll = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.panelEx4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox4.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.panelEx4.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx4.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx4.Controls.Add(this.cmb_branch);
			this.panelEx4.Controls.Add(this.label16);
			this.panelEx4.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx4.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx4.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx4.Location = new System.Drawing.Point(2, 15);
			this.panelEx4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.panelEx4.Name = "panelEx4";
			this.panelEx4.Size = new System.Drawing.Size(778, 28);
			this.panelEx4.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx4.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx4.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx4.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx4.Style.BackgroundImageAlpha = 30;
			this.panelEx4.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx4.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx4.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx4.Style.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx4.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx4.Style.GradientAngle = 255;
			this.panelEx4.Style.UseMnemonic = false;
			this.panelEx4.TabIndex = 237;
			this.panelEx4.Text = "شــــــــــــــــــــــراء العمـــــــــلات";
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
			this.cmb_branch.ItemHeight = 22;
			this.cmb_branch.Location = new System.Drawing.Point(14, 2);
			this.cmb_branch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch.Size = new System.Drawing.Size(110, 28);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1016;
			this.cmb_branch.SelectedIndexChanged += new System.EventHandler(cmb_branch_SelectedIndexChanged);
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = System.Drawing.Color.White;
			this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label16.Location = new System.Drawing.Point(130, 6);
			this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(31, 13);
			this.label16.TabIndex = 1017;
			this.label16.Text = "الفرع";
			this.label16.Click += new System.EventHandler(label16_Click);
			this.buttonUser.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonUser.BackColor = System.Drawing.Color.Salmon;
			this.buttonUser.Checked = true;
			this.buttonUser.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
			this.buttonUser.Font = new System.Drawing.Font("Tahoma", 7f);
			this.buttonUser.Location = new System.Drawing.Point(458, 55);
			this.buttonUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.buttonUser.Name = "buttonUser";
			this.buttonUser.Size = new System.Drawing.Size(92, 19);
			this.buttonUser.Style = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.buttonUser.SymbolColor = System.Drawing.Color.FromArgb(255, 192, 128);
			this.buttonUser.TabIndex = 554;
			this.buttonUser.Text = "عرض بالمستخدم";
			this.buttonUser.Click += new System.EventHandler(buttonUser_Click);
			this.dtp_date.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_date.Location = new System.Drawing.Point(7, 18);
			this.dtp_date.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.dtp_date.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_date.Name = "dtp_date";
			this.dtp_date.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_date.Size = new System.Drawing.Size(106, 23);
			this.dtp_date.TabIndex = 7;
			this.dtp_date.ValueChanged += new System.EventHandler(dtp_date_ValueChanged);
			this.dtp2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp2.Location = new System.Drawing.Point(554, 55);
			this.dtp2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.dtp2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp2.Name = "dtp2";
			this.dtp2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp2.Size = new System.Drawing.Size(95, 20);
			this.dtp2.TabIndex = 99;
			this.dtp2.ValueChanged += new System.EventHandler(dtp2_ValueChanged);
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label2.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label2.Location = new System.Drawing.Point(302, 22);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(69, 13);
			this.label2.TabIndex = 205;
			this.label2.Text = "اسم الحساب";
			this.txt_totalAmount.Border.Class = "TextBoxBorder";
			this.txt_totalAmount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_totalAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_totalAmount.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.txt_totalAmount.Location = new System.Drawing.Point(8, 65);
			this.txt_totalAmount.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.txt_totalAmount.Multiline = true;
			this.txt_totalAmount.Name = "txt_totalAmount";
			this.txt_totalAmount.PreventEnterBeep = true;
			this.txt_totalAmount.Size = new System.Drawing.Size(276, 23);
			this.txt_totalAmount.TabIndex = 3;
			this.txt_totalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_totalAmount.TextChanged += new System.EventHandler(txt_totalAmount_TextChanged);
			this.txt_totalAmount.Enter += new System.EventHandler(txt_totalAmount_Enter);
			this.txt_totalAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_totalAmount.KeyUp += new System.Windows.Forms.KeyEventHandler(txt_totalAmount_KeyUp);
			this.txt_totalAmount.Leave += new System.EventHandler(text_leav);
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label9.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label9.Location = new System.Drawing.Point(100, 46);
			this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(63, 13);
			this.label9.TabIndex = 204;
			this.label9.Text = "عملة القيمة";
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_notes.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_notes.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.txt_notes.Location = new System.Drawing.Point(8, 41);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.txt_notes.Multiline = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Size = new System.Drawing.Size(293, 23);
			this.txt_notes.TabIndex = 8;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label10.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label10.Location = new System.Drawing.Point(286, 69);
			this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(45, 13);
			this.label10.TabIndex = 203;
			this.label10.Text = "القيمـــة";
			this.txt_acco_id.Border.Class = "TextBoxBorder";
			this.txt_acco_id.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_acco_id.Location = new System.Drawing.Point(1265, 10);
			this.txt_acco_id.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.txt_acco_id.Multiline = true;
			this.txt_acco_id.Name = "txt_acco_id";
			this.txt_acco_id.PreventEnterBeep = true;
			this.txt_acco_id.Size = new System.Drawing.Size(89, 21);
			this.txt_acco_id.TabIndex = 5;
			this.txt_acco_id.TabStop = false;
			this.txt_acco_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_acco_id.Visible = false;
			this.txt_acco_id.Enter += new System.EventHandler(txt_acco_id_Enter);
			this.txt_acco_id.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_acco_id.Leave += new System.EventHandler(text_leav);
			this.label13.AutoSize = true;
			this.label13.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label13.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label13.Location = new System.Drawing.Point(286, 22);
			this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(34, 13);
			this.label13.TabIndex = 200;
			this.label13.Text = "المبلغ";
			this.label12.AutoSize = true;
			this.label12.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label12.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label12.Location = new System.Drawing.Point(100, 23);
			this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(36, 13);
			this.label12.TabIndex = 201;
			this.label12.Text = "العملة";
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label11.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label11.Location = new System.Drawing.Point(286, 44);
			this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(65, 13);
			this.label11.TabIndex = 202;
			this.label11.Text = "سعر التحويل";
			this.txt_price.Border.Class = "TextBoxBorder";
			this.txt_price.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_price.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_price.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.txt_price.Location = new System.Drawing.Point(170, 41);
			this.txt_price.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.txt_price.Multiline = true;
			this.txt_price.Name = "txt_price";
			this.txt_price.PreventEnterBeep = true;
			this.txt_price.Size = new System.Drawing.Size(114, 23);
			this.txt_price.TabIndex = 2;
			this.txt_price.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_price.TextChanged += new System.EventHandler(txt_price_TextChanged);
			this.txt_price.Enter += new System.EventHandler(txt_price_Enter);
			this.txt_price.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_price.Leave += new System.EventHandler(text_leav);
			this.txt_becos.Border.Class = "TextBoxBorder";
			this.txt_becos.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_becos.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_becos.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.txt_becos.Location = new System.Drawing.Point(7, 65);
			this.txt_becos.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.txt_becos.Name = "txt_becos";
			this.txt_becos.PreventEnterBeep = true;
			this.txt_becos.Size = new System.Drawing.Size(106, 23);
			this.txt_becos.TabIndex = 10;
			this.txt_becos.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_becos.Leave += new System.EventHandler(text_leav);
			this.txt_number.Border.Class = "TextBoxBorder";
			this.txt_number.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_number.Location = new System.Drawing.Point(1265, 37);
			this.txt_number.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.txt_number.Multiline = true;
			this.txt_number.Name = "txt_number";
			this.txt_number.PreventEnterBeep = true;
			this.txt_number.Size = new System.Drawing.Size(89, 21);
			this.txt_number.TabIndex = 27;
			this.txt_number.TabStop = false;
			this.txt_number.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_number.Visible = false;
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label7.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(116, 69);
			this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(37, 13);
			this.label7.TabIndex = 211;
			this.label7.Text = "الغرض";
			this.txt_amount.BackColor = System.Drawing.Color.White;
			this.txt_amount.Border.Class = "RibbonGalleryContainer";
			this.txt_amount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_amount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_amount.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.txt_amount.Location = new System.Drawing.Point(169, 18);
			this.txt_amount.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.txt_amount.Multiline = true;
			this.txt_amount.Name = "txt_amount";
			this.txt_amount.PreventEnterBeep = true;
			this.txt_amount.Size = new System.Drawing.Size(115, 23);
			this.txt_amount.TabIndex = 0;
			this.txt_amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_amount.TextChanged += new System.EventHandler(txt_amount_TextChanged);
			this.txt_amount.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_amount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_amount.Leave += new System.EventHandler(text_leav);
			this.cmb_currency2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_currency2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_currency2.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_currency2.DisplayMember = "Text";
			this.cmb_currency2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency2.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency2.FocusHighlightEnabled = true;
			this.cmb_currency2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_currency2.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.cmb_currency2.FormattingEnabled = true;
			this.cmb_currency2.ItemHeight = 22;
			this.cmb_currency2.Location = new System.Drawing.Point(8, 41);
			this.cmb_currency2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.cmb_currency2.Name = "cmb_currency2";
			this.cmb_currency2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_currency2.Size = new System.Drawing.Size(90, 28);
			this.cmb_currency2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency2.TabIndex = 4;
			this.cmb_currency2.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_currency2.Leave += new System.EventHandler(cmb_currency_Leave);
			this.cmb_accounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_accounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_accounts.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_accounts.DisplayMember = "Text";
			this.cmb_accounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_accounts.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_accounts.FocusHighlightEnabled = true;
			this.cmb_accounts.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_accounts.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.cmb_accounts.FormattingEnabled = true;
			this.cmb_accounts.ItemHeight = 22;
			this.cmb_accounts.Location = new System.Drawing.Point(116, 18);
			this.cmb_accounts.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.cmb_accounts.Name = "cmb_accounts";
			this.cmb_accounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_accounts.Size = new System.Drawing.Size(185, 28);
			this.cmb_accounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_accounts.TabIndex = 6;
			this.cmb_accounts.SelectedIndexChanged += new System.EventHandler(cmb_accounts_SelectedIndexChanged);
			this.cmb_accounts.TextChanged += new System.EventHandler(cmb_accounts_TextChanged);
			this.cmb_accounts.Click += new System.EventHandler(cmb_accounts_Click);
			this.cmb_accounts.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_accounts.Leave += new System.EventHandler(cmb_currency_Leave);
			this.cmb_types.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_types.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_types.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_types.DisplayMember = "Text";
			this.cmb_types.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_types.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_types.FocusHighlightEnabled = true;
			this.cmb_types.FormattingEnabled = true;
			this.cmb_types.ItemHeight = 15;
			this.cmb_types.Location = new System.Drawing.Point(1265, 63);
			this.cmb_types.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.cmb_types.Name = "cmb_types";
			this.cmb_types.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_types.Size = new System.Drawing.Size(90, 21);
			this.cmb_types.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_types.TabIndex = 12;
			this.cmb_types.TabStop = false;
			this.cmb_types.Visible = false;
			this.cmb_types.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_types.Leave += new System.EventHandler(cmb_currency_Leave);
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label5.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label5.Location = new System.Drawing.Point(302, 69);
			this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(76, 13);
			this.label5.TabIndex = 208;
			this.label5.Text = "اســم الزبـــون ";
			this.cmb_sorce.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_sorce.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_sorce.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_sorce.DisplayMember = "Text";
			this.cmb_sorce.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_sorce.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_sorce.FocusHighlightEnabled = true;
			this.cmb_sorce.FormattingEnabled = true;
			this.cmb_sorce.ItemHeight = 15;
			this.cmb_sorce.Location = new System.Drawing.Point(1265, 88);
			this.cmb_sorce.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.cmb_sorce.Name = "cmb_sorce";
			this.cmb_sorce.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_sorce.Size = new System.Drawing.Size(90, 21);
			this.cmb_sorce.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_sorce.TabIndex = 11;
			this.cmb_sorce.TabStop = false;
			this.cmb_sorce.Visible = false;
			this.cmb_sorce.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_sorce.Leave += new System.EventHandler(cmb_currency_Leave);
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label6.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label6.Location = new System.Drawing.Point(302, 44);
			this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(70, 13);
			this.label6.TabIndex = 208;
			this.label6.Text = "الملاحظـــــات";
			this.cmb_customer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_customer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_customer.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_customer.DisplayMember = "Text";
			this.cmb_customer.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_customer.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_customer.FocusHighlightEnabled = true;
			this.cmb_customer.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_customer.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.cmb_customer.FormattingEnabled = true;
			this.cmb_customer.ItemHeight = 22;
			this.cmb_customer.Location = new System.Drawing.Point(157, 65);
			this.cmb_customer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.cmb_customer.Name = "cmb_customer";
			this.cmb_customer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_customer.Size = new System.Drawing.Size(144, 28);
			this.cmb_customer.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_customer.TabIndex = 9;
			this.cmb_customer.SelectedValueChanged += new System.EventHandler(cmb_customer_SelectedValueChanged);
			this.cmb_customer.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_customer.Leave += new System.EventHandler(cmb_currency_Leave);
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(654, 14);
			this.btn_add.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(94, 31);
			this.btn_add.TabIndex = 33;
			this.btn_add.Text = "اضــــافة";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.cmb_show.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_show.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_show.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_show.DisplayMember = "Text";
			this.cmb_show.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_show.Font = new System.Drawing.Font("Tahoma", 8f);
			this.cmb_show.FormattingEnabled = true;
			this.cmb_show.ItemHeight = 20;
			this.cmb_show.Location = new System.Drawing.Point(654, 55);
			this.cmb_show.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.cmb_show.Name = "cmb_show";
			this.cmb_show.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_show.Size = new System.Drawing.Size(96, 26);
			this.cmb_show.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_show.TabIndex = 122;
			this.cmb_show.SelectedIndexChanged += new System.EventHandler(cmb_show_SelectedIndexChanged);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(554, 14);
			this.btn_update.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(94, 31);
			this.btn_update.TabIndex = 25;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.cmb_currency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_currency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_currency.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_currency.DisplayMember = "Text";
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency.FocusHighlightEnabled = true;
			this.cmb_currency.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_currency.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 22;
			this.cmb_currency.Location = new System.Drawing.Point(8, 18);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_currency.Size = new System.Drawing.Size(90, 28);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 1;
			this.cmb_currency.SelectedIndexChanged += new System.EventHandler(cmb_currency_SelectedIndexChanged);
			this.cmb_currency.SelectedValueChanged += new System.EventHandler(cmb_currency_SelectedValueChanged);
			this.cmb_currency.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_currency.Leave += new System.EventHandler(cmb_currency_Leave);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Zoom;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(85, 14);
			this.button2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(79, 31);
			this.button2.TabIndex = 66;
			this.button2.Text = "بحــــث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(4, 14);
			this.button5.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(79, 31);
			this.button5.TabIndex = 553;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_delete.Image = Station_System.Properties.Resources.Erase1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(458, 14);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(92, 31);
			this.btn_delete.TabIndex = 44;
			this.btn_delete.Text = "حــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.btn_PrentDoc.Enabled = false;
			this.btn_PrentDoc.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_PrentDoc.Image = Station_System.Properties.Resources.Print1;
			this.btn_PrentDoc.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_PrentDoc.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_PrentDoc.Location = new System.Drawing.Point(358, 14);
			this.btn_PrentDoc.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.btn_PrentDoc.Name = "btn_PrentDoc";
			this.btn_PrentDoc.Size = new System.Drawing.Size(95, 31);
			this.btn_PrentDoc.TabIndex = 99;
			this.btn_PrentDoc.Text = "طباعة السند";
			this.btn_PrentDoc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_PrentDoc.UseVisualStyleBackColor = true;
			this.btn_PrentDoc.Click += new System.EventHandler(button4_Click);
			this.btn_PrintAll.Enabled = false;
			this.btn_PrintAll.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_PrintAll.Image = Station_System.Properties.Resources.Print1;
			this.btn_PrintAll.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_PrintAll.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_PrintAll.Location = new System.Drawing.Point(263, 14);
			this.btn_PrintAll.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.btn_PrintAll.Name = "btn_PrintAll";
			this.btn_PrintAll.Size = new System.Drawing.Size(92, 31);
			this.btn_PrintAll.TabIndex = 77;
			this.btn_PrintAll.Text = "طباعة الكل";
			this.btn_PrintAll.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_PrintAll.UseVisualStyleBackColor = true;
			this.btn_PrintAll.Click += new System.EventHandler(button3_Click);
			this.button4.Enabled = false;
			this.button4.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button4.Image = Station_System.Properties.Resources.Print1;
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(166, 14);
			this.button4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(95, 31);
			this.button4.TabIndex = 88;
			this.button4.Text = "طباعة المحدد";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click_1);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(4, 47);
			this.button1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(449, 28);
			this.button1.TabIndex = 55;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 7, 0, 7);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_currency.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
			this.dgv_currency.Location = new System.Drawing.Point(2, 246);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_currency.Size = new System.Drawing.Size(1278, 189);
			this.dgv_currency.TabIndex = 212;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellContentClick);
			this.dgv_currency.SelectionChanged += new System.EventHandler(dgv_currency_SelectionChanged);
			this.dgv_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(dgv_currency_KeyDown);
			this.dgv_currency.MouseClick += new System.Windows.Forms.MouseEventHandler(dgv_currency_MouseClick);
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowBalloonOnFocus = true;
			this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox1.Controls.Add(this.groupBox3);
			this.groupBox1.Controls.Add(this.groupBox2);
			this.groupBox1.Controls.Add(this.panelEx4);
			this.groupBox1.Controls.Add(this.groupBox4);
			this.groupBox1.Location = new System.Drawing.Point(250, 2);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox1.Size = new System.Drawing.Size(782, 240);
			this.groupBox1.TabIndex = 244;
			this.groupBox1.TabStop = false;
			this.groupBox3.Controls.Add(this.dtp_date);
			this.groupBox3.Controls.Add(this.cmb_accounts);
			this.groupBox3.Controls.Add(this.label2);
			this.groupBox3.Controls.Add(this.label5);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.txt_becos);
			this.groupBox3.Controls.Add(this.txt_notes);
			this.groupBox3.Controls.Add(this.label6);
			this.groupBox3.Controls.Add(this.cmb_customer);
			this.groupBox3.Location = new System.Drawing.Point(10, 57);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox3.Size = new System.Drawing.Size(386, 97);
			this.groupBox3.TabIndex = 213;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "بيانات الشراء";
			this.groupBox3.Enter += new System.EventHandler(groupBox3_Enter);
			this.groupBox2.Controls.Add(this.txt_amount);
			this.groupBox2.Controls.Add(this.label12);
			this.groupBox2.Controls.Add(this.cmb_currency);
			this.groupBox2.Controls.Add(this.label13);
			this.groupBox2.Controls.Add(this.label11);
			this.groupBox2.Controls.Add(this.label9);
			this.groupBox2.Controls.Add(this.txt_price);
			this.groupBox2.Controls.Add(this.cmb_currency2);
			this.groupBox2.Controls.Add(this.txt_totalAmount);
			this.groupBox2.Controls.Add(this.label10);
			this.groupBox2.Location = new System.Drawing.Point(406, 56);
			this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox2.Size = new System.Drawing.Size(368, 98);
			this.groupBox2.TabIndex = 212;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "بيانات المبلغ";
			this.groupBox2.Enter += new System.EventHandler(groupBox2_Enter);
			this.groupBox4.Controls.Add(this.buttonUser);
			this.groupBox4.Controls.Add(this.btn_update);
			this.groupBox4.Controls.Add(this.btn_PrentDoc);
			this.groupBox4.Controls.Add(this.dtp2);
			this.groupBox4.Controls.Add(this.btn_delete);
			this.groupBox4.Controls.Add(this.btn_add);
			this.groupBox4.Controls.Add(this.button4);
			this.groupBox4.Controls.Add(this.btn_PrintAll);
			this.groupBox4.Controls.Add(this.button2);
			this.groupBox4.Controls.Add(this.button5);
			this.groupBox4.Controls.Add(this.button1);
			this.groupBox4.Controls.Add(this.cmb_show);
			this.groupBox4.Location = new System.Drawing.Point(10, 152);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.groupBox4.Size = new System.Drawing.Size(766, 82);
			this.groupBox4.TabIndex = 214;
			this.groupBox4.TabStop = false;
			this.groupBox4.Enter += new System.EventHandler(groupBox4_Enter);
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1282, 437);
			this.tableLayoutPanel1.TabIndex = 245;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1282, 437);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Controls.Add(this.txt_acco_id);
			base.Controls.Add(this.txt_number);
			base.Controls.Add(this.cmb_sorce);
			base.Controls.Add(this.cmb_types);
			base.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
			base.Name = "frm_buy_currencies";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "شراء العملات";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.Activated += new System.EventHandler(frm_buy_currencies_Activated);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_buy_currencies_FormClosing);
			base.Load += new System.EventHandler(frm_buy_currencies_Load);
			base.Shown += new System.EventHandler(frm_buy_currencies_Shown);
			this.panelEx4.ResumeLayout(false);
			this.panelEx4.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.groupBox4.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
