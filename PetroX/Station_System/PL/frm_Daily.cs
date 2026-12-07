using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using Station_System.BL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;
using dataAcess.classes;

namespace Station_System.PL
{
	public class frm_Daily : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private string date_type;

		private string accountsList;

		private DataTable dtAccounts = new DataTable();

		private Cls_Permissions per = new Cls_Permissions();

		private string docs;

		private string currency_select;

		private string select_report;

		private string totales;

		private string select_account;

		private DataTable dtx = new DataTable();

		private double daen;

		private double maden;

		private double total;

		private string totals2;

		private string str_maden;

		private string str_daen;

		private string str_mcmaden;

		private string str_mcdaen;

		private DataTable dt2 = new DataTable();

		private ReportDataSource rs = new ReportDataSource();

		private string accounts;

		private string users;

		private cls_login bl1 = new cls_login();

		private IContainer components;

		private BalloonTip ballon;

		private Button button1;

		private Button button2;

		private ButtonX btn_allAccounts;

		private DateTimePicker dtp_selected2;

		private ComboBoxEx cmb_currency;

		private ComboBoxEx cmb_branch;

		private ComboBoxEx cmb_showType;

		private ComboBoxEx cmb_Documents;

		private DateTimePicker dtp_selected;

		private ButtonX btn_OneAccount;

		private TextBoxX txt_accountID;

		private ComboBoxEx cmb_Accounts;

		private Button button6;

		private Button button7;

		private Label lblTo;

		private CheckBoxX chk_totales;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		private GroupBox groupBox1;

		private TableLayoutPanel tableLayoutPanel1;

		private DataGridViewX dgv_currency;

		public frm_Daily()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		public void get_selected_accounts2()
		{
			DataTable dataTable = new DataTable();
			accountsList = "";
			if (cmb_branch.SelectedIndex > 0)
			{
				accountsList = " id in(" + accounts + ")";
			}
			DataRow[] array = dtAccounts.Select(accountsList);
			if (array.Length != 0)
			{
				dataTable = array.CopyToDataTable();
			}
			cmb_Accounts.DataSource = null;
			if (dataTable.Rows.Count > 0)
			{
				cmb_Accounts.DataSource = dataTable;
				cmb_Accounts.DisplayMember = dataTable.Columns[2].ToString();
				cmb_Accounts.ValueMember = dataTable.Columns[0].ToString();
				txt_accountID.Text = dtAccounts.Rows[0][3].ToString();
			}
		}

		public void get_accounts2()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			string groupAccount = initialClass.getGroupAccount("tblaccounts.", withAnd: true, madenType: false, daenType: false, ShowAccounts: true);
			dtAccounts = Requests.getData("select * from tblaccounts where accounttype<>'رئيسي' " + groupAccount);
			cmb_Accounts.DataSource = dtAccounts;
			cmb_Accounts.DisplayMember = dtAccounts.Columns[2].ToString();
			cmb_Accounts.ValueMember = dtAccounts.Columns[0].ToString();
			txt_accountID.Text = dtAccounts.Rows[0][3].ToString();
			DataTable dataTable = new DataTable();
			dataTable = bl.get_currences("sp_get_currency", "null");
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("id");
			dataTable2.Columns.Add("اسم العملة");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["id"] = 0;
			dataTable2.Rows[0]["اسم العملة"] = "<<كـافة العملات>>";
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				dataTable2.Rows.Add();
				dataTable2.Rows[i + 1]["id"] = dataTable.Rows[i]["id"].ToString();
				dataTable2.Rows[i + 1]["اسم العملة"] = dataTable.Rows[i]["اسم العملة"].ToString();
			}
			cmb_currency.DataSource = dataTable2;
			cmb_currency.DisplayMember = "اسم العملة";
			cmb_currency.ValueMember = "id";
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("sho_type");
			dataTable3.Columns.Add("sho_diplay");
			dataTable3.Rows.Add();
			dataTable3.Rows[0]["sho_type"] = "toDay";
			dataTable3.Rows[0]["sho_diplay"] = "حتى يوم";
			dataTable3.Rows.Add();
			dataTable3.Rows[1]["sho_type"] = "OneDay";
			dataTable3.Rows[1]["sho_diplay"] = "خلال يوم";
			dataTable3.Rows.Add();
			dataTable3.Rows[2]["sho_type"] = "between";
			dataTable3.Rows[2]["sho_diplay"] = "خلال الفترة من";
			dataTable3.Rows.Add();
			dataTable3.Rows[3]["sho_type"] = "OneMounth";
			dataTable3.Rows[3]["sho_diplay"] = "خلال شهر ";
			dataTable3.Rows.Add();
			dataTable3.Rows[4]["sho_type"] = "Oneyear";
			dataTable3.Rows[4]["sho_diplay"] = "خلال سنة ";
			cmb_showType.DataSource = dataTable3;
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
			bl1.getBranches(cmb_branch);
			bl1.getDocuments(cmb_Documents);
		}

		private void btn_allAccounts_Click(object sender, EventArgs e)
		{
			btn_allAccounts.Checked = true;
			if (btn_allAccounts.Checked)
			{
				dataAcess.Presentation.NativeInputState.Focus(cmb_branch);
				btn_OneAccount.Checked = false;
				cmb_Accounts.Enabled = false;
				cmb_Accounts.Visible = false;
				txt_accountID.Enabled = false;
				txt_accountID.Visible = false;
				cmb_branch.Enabled = true;
				cmb_branch.Visible = true;
			}
		}

		private void btn_OneAccount_Click(object sender, EventArgs e)
		{
			btn_OneAccount.Checked = true;
			if (btn_OneAccount.Checked)
			{
				btn_allAccounts.Checked = false;
				cmb_Accounts.Enabled = true;
				cmb_Accounts.Visible = true;
				txt_accountID.Enabled = true;
				txt_accountID.Visible = true;
				cmb_branch.Enabled = false;
				cmb_branch.Visible = false;
				dataAcess.Presentation.NativeInputState.Focus(txt_accountID);
			}
		}

		private void btn_totales_Click(object sender, EventArgs e)
		{
		}

		private void btn_details_Click(object sender, EventArgs e)
		{
		}

		private void frm_Daily_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			get_accounts2();
			cmb_Accounts.Text = "";
			if (clsSettings.userGroupName.Contains("مدراء النظام"))
			{
				cmb_branch.Enabled = true;
				return;
			}
			cmb_branch.Text = clsSettings.userGroupName;
			cmb_branch.Enabled = false;
		}

		public void get_Doucment()
		{
			if (cmb_Documents.SelectedValue.ToString().Equals("AllDocs"))
			{
				docs = "";
			}
			else
			{
				docs = "  doctype like '%" + cmb_Documents.SelectedValue.ToString().Trim() + "%' and ";
			}
		}

		public void get_showType()
		{
			try
			{
				if (cmb_showType.SelectedValue.ToString() == "toDay")
				{
					date_type = " thedate<='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneDay")
				{
					date_type = " thedate='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "between")
				{
					dtp_selected2.Visible = true;
					date_type = " thedate between '" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "' and '" + dtp_selected2.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneMounth")
				{
					date_type = " month(thedate)='" + dtp_selected.Value.Date.Month + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "Oneyear")
				{
					date_type = " year(thedate)='" + dtp_selected.Value.Date.Year + "'";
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
				if (cmb_currency.SelectedValue.ToString() == "0")
				{
					currency_select = "";
				}
				else
				{
					currency_select = " currencyid=" + cmb_currency.SelectedValue.ToString() + " and  ";
				}
			}
			catch
			{
			}
		}

		public void select_vewname()
		{
		}

		public void chose_account()
		{
			string groupAccount = initialClass.getGroupAccount("account", withAnd: true, madenType: false, daenType: false, ShowAccounts: true);
			if (btn_allAccounts.Checked)
			{
				if (cmb_branch.SelectedIndex > 0)
				{
					select_account = " accountid in(" + accounts + ") " + groupAccount + " and ";
				}
				else if (cmb_branch.SelectedIndex == 0)
				{
					select_account = "";
				}
			}
			else if (btn_OneAccount.Checked)
			{
				if (cmb_Accounts.SelectedIndex > -1)
				{
					select_account = "  accountid=" + cmb_Accounts.SelectedValue.ToString() + groupAccount + " and ";
				}
				else
				{
					select_account = "  accountid=0 " + groupAccount + " and ";
				}
			}
		}

		public void sellsAndBuys_Reports()
		{
			try
			{
				string groupAccount = initialClass.getGroupAccount("tblaccounts.", withAnd: true, madenType: false, daenType: false, ShowAccounts: true);
				DataTable dataTable = new DataTable();
				select_vewname();
				get_selectCurrency();
				get_showType();
				chose_account();
				get_Doucment();
				select_report = string.Concat(" select case when sum(maden)<> 0 then CONVERT(varchar(64), (CAST(abs(sum(maden)) AS decimal(38,18))))\r\n else ' ' end as مدين, case when sum(daen)<>0 then CONVERT(varchar(64), (CAST(abs(sum(daen)) AS decimal(38,18)))) else ' ' end  as دائن,tblCurrencies.currencyname as العملة ,accountname as [اسم الحساب],\r\n case when sum(mcmaden)<>0 then CONVERT(varchar(64), (CAST(abs(sum(mcmaden)) AS decimal(38,18)))) else ' ' end as [المقابل مدين] ,\r\n case when sum(mcdaen)<>0 then CONVERT(varchar(64), (CAST(abs(sum(mcdaen)) AS decimal(38,18)))) else ' ' end as [المقابل دائن] \r\nfrom vewDaily,tblaccounts,tblCurrencies where ", currency_select, docs, select_account, " tblaccounts.id=vewDaily.accountid and tblCurrencies.id=vewDaily.currencyid " + groupAccount + " and ", date_type, " group by currencyname,accountname ");
				totales = " select 0  as مدين, 0 as دائن,' ' as العملة ,' الإجمـــــــالي' as [اسم الحساب], sum(mcmaden) as [المقابل مدين] , sum(mcdaen) as [المقابل دائن] \r\nfrom vewDaily where " + currency_select + docs + select_account + date_type + " ";
				dtx = Requests.getData(select_report);
				maden = 0.0;
				daen = 0.0;
				total = 0.0;
				dataTable = Requests.getData(totales);
				if (dataTable.Rows.Count > 0)
				{
					maden = Convert.ToDouble(dataTable.Rows[0][4].ToString());
					daen = Convert.ToDouble(dataTable.Rows[0][5].ToString());
					total = daen - maden;
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						dataAcess.Presentation.GridSummaryRows.Mark(dtx.Rows.Add());
						for (int j = 0; j < dataTable.Columns.Count; j++)
						{
							if (j > 3)
							{
								dtx.Rows[dtx.Rows.Count - 1][j] = $"{Convert.ToDouble(dataTable.Rows[i][j].ToString()):n0}";
							}
							else
							{
								dtx.Rows[dtx.Rows.Count - 1][j] = dataTable.Rows[i][j].ToString();
							}
						}
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dtx.Rows.Add());
					dtx.Rows[dtx.Rows.Count - 1][3] = "الرصــــــيد";
					if (total > 0.0)
					{
						dtx.Rows[dtx.Rows.Count - 1][5] = $"{total:n0}";
						dtx.Rows[dtx.Rows.Count - 1][4] = "0";
					}
					else if (total < 0.0)
					{
						dtx.Rows[dtx.Rows.Count - 1][5] = "0";
						dtx.Rows[dtx.Rows.Count - 1][4] = $"{-1.0 * total:n0}";
					}
					else
					{
						dtx.Rows[dtx.Rows.Count - 1][5] = "0";
						dtx.Rows[dtx.Rows.Count - 1][4] = "0";
					}
				}
				if (dtx.Rows.Count > 0)
				{
					dgv_currency.DataSource = null;
					dgv_currency.DataSource = dtx;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = Color.LightSkyBlue;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Black;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.ForeColor = Color.White;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[3].Width = 200;
				}
				else
				{
					dtx.Clear();
					dgv_currency.DataSource = dtx;
				}
			}
			catch
			{
				dtx.Clear();
				dgv_currency.DataSource = dtx;
			}
		}

		public void Details()
		{
			dt2 = new DataTable();
			try
			{
				select_vewname();
				get_selectCurrency();
				get_showType();
				chose_account();
				get_Doucment();
				select_report = "select * from vewDetailsDaily where " + currency_select + docs + select_account + date_type + " order by thedate,[رقم المستند] ";
				totales = " select 0  as مدين, 0 as دائن,' ' as العملة ,' الإجمـــــــالي' as [اسم الحساب], sum(mcmaden) as [المقابل مدين] , sum(mcdaen) as [المقابل دائن] \r\nfrom vewDaily where " + currency_select + docs + select_account + date_type + " ";
				str_maden = "''";
				str_daen = "''";
				str_mcmaden = "''";
				str_mcdaen = "''";
				if (cmb_currency.SelectedIndex > 0)
				{
					str_maden = "CONVERT(varchar(64), (CAST(abs(sum(maden)) AS decimal(38,18))))";
					str_daen = "CONVERT(varchar(64), (CAST(abs(sum(daen)) AS decimal(38,18))))";
					str_mcmaden = "Case When (sum(daen)-sum(maden))<0 then CONVERT(varchar(64), (CAST(abs(sum(daen)-sum(maden)) AS decimal(38,18)))) else '' end";
					str_mcdaen = "Case When (sum(daen)-sum(maden))>0 then CONVERT(varchar(64), (CAST(abs(sum(daen)-sum(maden)) AS decimal(38,18)))) else '' end";
				}
				totales = " select " + str_maden + " as مدين," + str_daen + " as دائن,' ' as العملة ,' الإجمـــــــالي' as [اسم الحساب],'' as [المستند],sum(accountid) as [رقم المستند],'' as [البيان], CONVERT(varchar(64), (CAST(abs(sum(mcmaden)) AS decimal(38,18)))) as [المقابل مدين] , CONVERT(varchar(64), (CAST(abs(sum(mcdaen)) AS decimal(38,18)))) as [المقابل دائن],max(thedate) as [TheDate],sum(AccountID) as[AccountID],sum(currencyid) as [CurrencyID],'' as [DocType]\r\nfrom vewDaily where " + currency_select + docs + select_account + date_type + " ";
				totals2 = " select " + str_mcmaden + " as مدين," + str_mcdaen + " as دائن,' ' as العملة ,' الرصيـــــد' as [اسم الحساب],'' as [المستند],sum(accountid) as [رقم المستند],'' as [البيان], Case When (sum(mcdaen)-sum(mcmaden))<0 then CONVERT(varchar(64), (CAST(abs(sum(mcdaen)-sum(mcmaden)) AS decimal(38,18)))) else '' end as [المقابل مدين] ,Case When (sum(mcdaen)-sum(mcmaden))>0 then CONVERT(varchar(64), (CAST(abs(sum(mcdaen)-sum(mcmaden)) AS decimal(38,18)))) else '' end as [المقابل دائن],max(thedate) as [TheDate],sum(accountid) as[AccountID],sum(currencyid) as [CurrencyID],'' as [DocType]\r\nfrom vewDaily where " + currency_select + docs + select_account + date_type + " ";
				dt2 = Requests.getData(select_report);
				maden = 0.0;
				daen = 0.0;
				total = 0.0;
				dgv_currency.DataSource = null;
				if (dt2.Rows.Count > 0)
				{
					dataAcess.Presentation.GridSummaryRows.MergeSummaries(dt2,Requests.getData(totales));
					dataAcess.Presentation.GridSummaryRows.MergeSummaries(dt2,Requests.getData(totals2));
					dgv_currency.DataSource = dt2;
					if (dgv_currency.Rows.Count > 2)
					{
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = Color.LightSkyBlue;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Black;
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.ForeColor = Color.White;
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
						dt2.Rows[dt2.Rows.Count - 1][5] = "0";
						dt2.Rows[dt2.Rows.Count - 2][5] = "0";
					}
					dgv_currency.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				}
				else
				{
					dt2.Clear();
					dgv_currency.DataSource = dt2;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				dt2.Clear();
				dgv_currency.DataSource = dt2;
				dgv_currency.Columns[9].Visible = false;
				dgv_currency.Columns[10].Visible = false;
				dgv_currency.Columns[11].Visible = false;
				dgv_currency.Columns[12].Visible = false;
			}
		}

		private void cmb_showType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmb_showType.SelectedValue.ToString() == "between")
			{
				dtp_selected2.Visible = true;
				lblTo.Visible = true;
			}
			else
			{
				lblTo.Visible = false;
				dtp_selected2.Visible = false;
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			getDetails();
		}

		private void getDetails()
		{
			if (chk_totales.Checked)
			{
				if (btn_OneAccount.Checked)
				{
					if (cmb_Accounts.SelectedIndex > -1 && bl.checkAccountProteced(cmb_Accounts))
					{
						sellsAndBuys_Reports();
					}
				}
				else
				{
					sellsAndBuys_Reports();
				}
			}
			else if (!chk_totales.Checked)
			{
				if (btn_OneAccount.Checked)
				{
					if (cmb_Accounts.SelectedIndex > -1 && bl.checkAccountProteced(cmb_Accounts))
					{
						Details();
					}
				}
				else
				{
					Details();
				}
			}
			resizeColumns_test();
		}

		private void resizeColumns_test()
		{
			if (dgv_currency.Columns.Count > 2)
			{
				if (dgv_currency.Columns.Count > 12)
				{
					dgv_currency.Columns[9].Visible = false;
					dgv_currency.Columns[10].Visible = false;
					dgv_currency.Columns[11].Visible = false;
					dgv_currency.Columns[12].Visible = false;
				}
				if (dgv_currency.Columns.Contains("المستند"))
				{
					dgv_currency.Columns["المستند"].Width = 170;
					dgv_currency.Columns["المستند"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
				}
				if (dgv_currency.Columns.Contains("اسم الحساب"))
				{
					dgv_currency.Columns["اسم الحساب"].Width = 200;
					dgv_currency.Columns["اسم الحساب"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
				}
				if (dgv_currency.Columns.Contains("البيان"))
				{
					dgv_currency.Columns["البيان"].Width = 500;
					dgv_currency.Columns["البيان"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
				}
				if (dgv_currency.Columns.Contains("مدين"))
				{
					dgv_currency.Columns["مدين"].Width = 150;
				}
				if (dgv_currency.Columns.Contains("المقابل مدين"))
				{
					dgv_currency.Columns["المقابل مدين"].Width = 150;
				}
				if (dgv_currency.Columns.Contains("المقابل دائن"))
				{
					dgv_currency.Columns["المقابل دائن"].Width = 150;
				}
				if (dgv_currency.Columns.Contains("دائن"))
				{
					dgv_currency.Columns["دائن"].Width = 150;
				}
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void cmb_accountsGroup_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				getDetails();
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
				List<Cls_AccountReports> list = new List<Cls_AccountReports>();
				list.Clear();
				new frm_ShowReport();
				for (int j = 0; j < num3; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					Cls_AccountReports cls_AccountReports = new Cls_AccountReports();
					cls_AccountReports.maden = dgv_currency.Rows[index].Cells["مدين"].Value.ToString();
					cls_AccountReports.daen = dgv_currency.Rows[index].Cells["دائن"].Value.ToString();
					cls_AccountReports.currency = dgv_currency.Rows[index].Cells["العملة"].Value.ToString();
					cls_AccountReports.accountname = dgv_currency.Rows[index].Cells["اسم الحساب"].Value.ToString();
					cls_AccountReports.notes = dgv_currency.Rows[index].Cells["المقابل مدين"].Value.ToString();
					cls_AccountReports.date = dgv_currency.Rows[index].Cells["المقابل دائن"].Value.ToString();
					cls_AccountReports.username = clsSettings.userName;
					cls_AccountReports.time = DateTime.Now.ToString("dd/MM/yyyy");
					cls_AccountReports.type = "كشف اليومية بـ" + cmb_currency.Text + " " + cmb_showType.Text + " " + dtp_selected.Value.Date.ToString("d") + " (" + cmb_Documents.Text + ") ";
					cls_AccountReports.ExchangeNameA = Program.dal.ExchangeNameA;
					cls_AccountReports.ExchangeNameE = Program.dal.ExchangeNameE;
					cls_AccountReports.AddressA = Program.dal.AddressA;
					cls_AccountReports.AddressE = Program.dal.AddressE;
					cls_AccountReports.Tell = Program.dal.Tell;
					Cls_AccountReports item = cls_AccountReports;
					list.Add(item);
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllAccountReport.rdlc";
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void button6_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (chk_totales.Checked)
			{
				printSelected(0);
			}
			else
			{
				printSelected2(0);
			}
		}

		public void printSelected2(int type)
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
				List<Cls_SendData_ToReports> list = new List<Cls_SendData_ToReports>();
				list.Clear();
				new frm_ShowReport();
				for (int j = 0; j < num3; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					Cls_SendData_ToReports cls_SendData_ToReports = new Cls_SendData_ToReports();
					cls_SendData_ToReports.param1 = dgv_currency.Rows[index].Cells["مدين"].Value.ToString();
					cls_SendData_ToReports.param2 = dgv_currency.Rows[index].Cells["دائن"].Value.ToString();
					cls_SendData_ToReports.param3 = dgv_currency.Rows[index].Cells["العملة"].Value.ToString();
					cls_SendData_ToReports.param4 = dgv_currency.Rows[index].Cells["اسم الحساب"].Value.ToString();
					cls_SendData_ToReports.param5 = dgv_currency.Rows[index].Cells["المستند"].Value.ToString();
					cls_SendData_ToReports.param6 = dgv_currency.Rows[index].Cells["رقم المستند"].Value.ToString();
					cls_SendData_ToReports.param7 = dgv_currency.Rows[index].Cells["البيان"].Value.ToString();
					cls_SendData_ToReports.param8 = dgv_currency.Rows[index].Cells["المقابل مدين"].Value.ToString();
					cls_SendData_ToReports.param9 = dgv_currency.Rows[index].Cells["المقابل دائن"].Value.ToString();
					cls_SendData_ToReports.username = clsSettings.userName;
					cls_SendData_ToReports.time = DateTime.Now.ToString("dd/MM/yyyy");
					cls_SendData_ToReports.type = "كشف اليومية بـ" + cmb_currency.Text + " " + cmb_showType.Text + " " + dtp_selected.Value.Date.ToString("d") + " (" + cmb_Documents.Text + ") ";
					cls_SendData_ToReports.ExchangeNameA = Program.dal.ExchangeNameA;
					cls_SendData_ToReports.ExchangeNameE = Program.dal.ExchangeNameE;
					cls_SendData_ToReports.AddressA = Program.dal.AddressA;
					cls_SendData_ToReports.AddressE = Program.dal.AddressE;
					cls_SendData_ToReports.Tell = Program.dal.Tell;
					Cls_SendData_ToReports item = cls_SendData_ToReports;
					list.Add(item);
				}
				rs.Name = "DataSet2";
				rs.Value = list;
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".DialyDetailsRpt.rdlc";
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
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
				if (chk_totales.Checked)
				{
					printSelected(1);
				}
				else
				{
					printSelected2(1);
				}
			}
		}

		private void cmb_accountsGroup_SelectedIndexChanged(object sender, EventArgs e)
		{
			getUsers();
			get_selected_accounts2();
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
				accounts = users;
			}
		}

		private void frm_Daily_Shown(object sender, EventArgs e)
		{
			getDetails();
		}

		private void cmb_Accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = new DataTable();
				if (cmb_Accounts.Text != "")
				{
					dataTable = bl.search_accounts(cmb_Accounts.Text);
					txt_accountID.Text = dataTable.Rows[0]["accountnumber"].ToString();
				}
			}
			catch
			{
			}
		}

		private void cmb_Accounts_TextChanged(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = new DataTable();
				if (cmb_Accounts.Text != "")
				{
					dataTable = bl.search_accounts(cmb_Accounts.Text);
					txt_accountID.Text = dataTable.Rows[0]["accountnumber"].ToString();
				}
				else
				{
					txt_accountID.Text = "";
				}
			}
			catch
			{
			}
		}

		private void frm_Daily_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void chk_totales_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_totales.Checked)
			{
				chk_totales.TextColor = Color.Black;
			}
			else if (!chk_totales.Checked)
			{
				chk_totales.TextColor = Color.DarkGray;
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
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.button6 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.chk_totales = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.lblTo = new System.Windows.Forms.Label();
			this.txt_accountID = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.btn_OneAccount = new DevComponents.DotNetBar.ButtonX();
			this.btn_allAccounts = new DevComponents.DotNetBar.ButtonX();
			this.dtp_selected2 = new System.Windows.Forms.DateTimePicker();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_Accounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_Documents = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgv_currency = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.groupBox4.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			base.SuspendLayout();
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.button6.Font = new System.Drawing.Font("Tahoma", 6.5f);
			this.button6.Image = Station_System.Properties.Resources.Print1;
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(542, 16);
			this.button6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(114, 39);
			this.button6.TabIndex = 554;
			this.button6.Text = "طباعة الكل";
			this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(button6_Click);
			this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button1.Font = new System.Drawing.Font("Tahoma", 6.5f);
			this.button1.Image = Station_System.Properties.Resources.Exit;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(10, 16);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(160, 39);
			this.button1.TabIndex = 553;
			this.button1.Text = "خـــروج";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.Font = new System.Drawing.Font("Tahoma", 6.5f);
			this.button2.Image = Station_System.Properties.Resources.Sync1;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(664, 16);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 39);
			this.button2.TabIndex = 11;
			this.button2.Text = "تحــــديث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button7.Font = new System.Drawing.Font("Tahoma", 6.5f);
			this.button7.Image = Station_System.Properties.Resources.Print1;
			this.button7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button7.Location = new System.Drawing.Point(421, 16);
			this.button7.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(114, 39);
			this.button7.TabIndex = 555;
			this.button7.Text = "طباعة المحدد";
			this.button7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button7.UseVisualStyleBackColor = true;
			this.button7.Click += new System.EventHandler(button7_Click);
			this.chk_totales.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_totales.Checked = true;
			this.chk_totales.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chk_totales.CheckValue = "Y";
			this.chk_totales.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 178);
			this.chk_totales.Location = new System.Drawing.Point(565, 60);
			this.chk_totales.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_totales.Name = "chk_totales";
			this.chk_totales.Size = new System.Drawing.Size(197, 28);
			this.chk_totales.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_totales.TabIndex = 1021;
			this.chk_totales.Text = "عرض مختصر لدفتر اليومية";
			this.chk_totales.TextColor = System.Drawing.Color.Black;
			this.chk_totales.CheckedChanged += new System.EventHandler(chk_totales_CheckedChanged);
			this.lblTo.AutoSize = true;
			this.lblTo.Font = new System.Drawing.Font("Tahoma", 8f);
			this.lblTo.ForeColor = System.Drawing.Color.Black;
			this.lblTo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.lblTo.Location = new System.Drawing.Point(72, 81);
			this.lblTo.Name = "lblTo";
			this.lblTo.Size = new System.Drawing.Size(45, 17);
			this.lblTo.TabIndex = 1019;
			this.lblTo.Text = "الــــى";
			this.lblTo.Visible = false;
			this.txt_accountID.Border.Class = "TextBoxBorder";
			this.txt_accountID.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_accountID.Enabled = false;
			this.txt_accountID.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold);
			this.txt_accountID.Location = new System.Drawing.Point(410, 24);
			this.txt_accountID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_accountID.Name = "txt_accountID";
			this.txt_accountID.PreventEnterBeep = true;
			this.txt_accountID.ReadOnly = true;
			this.txt_accountID.Size = new System.Drawing.Size(89, 24);
			this.txt_accountID.TabIndex = 1018;
			this.txt_accountID.Visible = false;
			this.txt_accountID.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.btn_OneAccount.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_OneAccount.BackColor = System.Drawing.Color.LightSlateGray;
			this.btn_OneAccount.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
			this.btn_OneAccount.Location = new System.Drawing.Point(513, 21);
			this.btn_OneAccount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_OneAccount.Name = "btn_OneAccount";
			this.btn_OneAccount.Size = new System.Drawing.Size(121, 30);
			this.btn_OneAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
			this.btn_OneAccount.TabIndex = 1017;
			this.btn_OneAccount.Text = "حســـاب واحد";
			this.btn_OneAccount.Click += new System.EventHandler(btn_OneAccount_Click);
			this.btn_allAccounts.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_allAccounts.BackColor = System.Drawing.Color.LightSlateGray;
			this.btn_allAccounts.Checked = true;
			this.btn_allAccounts.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
			this.btn_allAccounts.Location = new System.Drawing.Point(642, 21);
			this.btn_allAccounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_allAccounts.Name = "btn_allAccounts";
			this.btn_allAccounts.Size = new System.Drawing.Size(121, 30);
			this.btn_allAccounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
			this.btn_allAccounts.TabIndex = 1016;
			this.btn_allAccounts.Text = "كافة الحسابات";
			this.btn_allAccounts.Click += new System.EventHandler(btn_allAccounts_Click);
			this.dtp_selected2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp_selected2.Location = new System.Drawing.Point(10, 99);
			this.dtp_selected2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected2.Name = "dtp_selected2";
			this.dtp_selected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected2.Size = new System.Drawing.Size(160, 24);
			this.dtp_selected2.TabIndex = 1015;
			this.dtp_selected2.Visible = false;
			this.dtp_selected2.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 19;
			this.cmb_currency.Location = new System.Drawing.Point(10, 24);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.Size = new System.Drawing.Size(160, 25);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 1014;
			this.cmb_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_branch.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_branch.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_branch.FormattingEnabled = true;
			this.cmb_branch.ItemHeight = 19;
			this.cmb_branch.Location = new System.Drawing.Point(179, 24);
			this.cmb_branch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.Size = new System.Drawing.Size(322, 25);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1014;
			this.cmb_branch.SelectedIndexChanged += new System.EventHandler(cmb_accountsGroup_SelectedIndexChanged);
			this.cmb_branch.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_showType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showType.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.ItemHeight = 19;
			this.cmb_showType.Location = new System.Drawing.Point(179, 56);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(100, 25);
			this.cmb_showType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_showType.TabIndex = 1014;
			this.cmb_showType.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged);
			this.cmb_showType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_Accounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_Accounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_Accounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_Accounts.Enabled = false;
			this.cmb_Accounts.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_Accounts.FormattingEnabled = true;
			this.cmb_Accounts.ItemHeight = 19;
			this.cmb_Accounts.Location = new System.Drawing.Point(180, 24);
			this.cmb_Accounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_Accounts.Name = "cmb_Accounts";
			this.cmb_Accounts.Size = new System.Drawing.Size(227, 25);
			this.cmb_Accounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_Accounts.TabIndex = 1014;
			this.cmb_Accounts.Visible = false;
			this.cmb_Accounts.SelectedIndexChanged += new System.EventHandler(cmb_Accounts_SelectedIndexChanged);
			this.cmb_Accounts.TextChanged += new System.EventHandler(cmb_Accounts_TextChanged);
			this.cmb_Accounts.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_Documents.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_Documents.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_Documents.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_Documents.FormattingEnabled = true;
			this.cmb_Documents.ItemHeight = 19;
			this.cmb_Documents.Location = new System.Drawing.Point(285, 56);
			this.cmb_Documents.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_Documents.Name = "cmb_Documents";
			this.cmb_Documents.Size = new System.Drawing.Size(215, 25);
			this.cmb_Documents.Style = DevComponents.DotNetBar.eDotNetBarStyle.Office2010;
			this.cmb_Documents.TabIndex = 1014;
			this.cmb_Documents.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp_selected.Location = new System.Drawing.Point(10, 57);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(160, 24);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox4.BackColor = System.Drawing.Color.Azure;
			this.groupBox4.Controls.Add(this.groupBox1);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Location = new System.Drawing.Point(351, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 0, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(795, 261);
			this.groupBox4.TabIndex = 276;
			this.groupBox4.TabStop = false;
			this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox1.Controls.Add(this.button6);
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Controls.Add(this.button2);
			this.groupBox1.Controls.Add(this.button7);
			this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox1.Location = new System.Drawing.Point(12, 186);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(772, 67);
			this.groupBox1.TabIndex = 1022;
			this.groupBox1.TabStop = false;
			this.groupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox3.Controls.Add(this.chk_totales);
			this.groupBox3.Controls.Add(this.cmb_branch);
			this.groupBox3.Controls.Add(this.cmb_Accounts);
			this.groupBox3.Controls.Add(this.lblTo);
			this.groupBox3.Controls.Add(this.btn_allAccounts);
			this.groupBox3.Controls.Add(this.dtp_selected2);
			this.groupBox3.Controls.Add(this.txt_accountID);
			this.groupBox3.Controls.Add(this.dtp_selected);
			this.groupBox3.Controls.Add(this.cmb_showType);
			this.groupBox3.Controls.Add(this.cmb_Documents);
			this.groupBox3.Controls.Add(this.cmb_currency);
			this.groupBox3.Controls.Add(this.btn_OneAccount);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(12, 57);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(772, 128);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 17);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(791, 35);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx2.Style.BackgroundImageAlpha = 30;
			this.panelEx2.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 255;
			this.panelEx2.Style.UseMnemonic = false;
			this.panelEx2.TabIndex = 237;
			this.panelEx2.Text = "اليـــــــــــــــومية";
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox4, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 467);
			this.tableLayoutPanel1.TabIndex = 277;
			this.dgv_currency.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgv_currency.BackgroundColor = System.Drawing.SystemColors.Control;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_currency.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
			this.dgv_currency.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv_currency.Location = new System.Drawing.Point(3, 270);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f);
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.RowTemplate.Height = 26;
			this.dgv_currency.Size = new System.Drawing.Size(1490, 194);
			this.dgv_currency.TabIndex = 1022;
			base.AcceptButton = this.button2;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(1496, 467);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_Daily";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "العمليات اليومية";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_Daily_FormClosing);
			base.Load += new System.EventHandler(frm_Daily_Load);
			base.Shown += new System.EventHandler(frm_Daily_Shown);
			this.groupBox4.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			base.ResumeLayout(false);
		}
	}
}
