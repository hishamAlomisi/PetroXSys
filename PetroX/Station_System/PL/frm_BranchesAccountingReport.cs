using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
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
	public class frm_BranchesAccountingReport : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private string ss;

		private string allBranchesAccounts;

		private DataTable dt = new DataTable();

		private DataTable dtCategories = new DataTable();

		private DataTable dtaccounts = new DataTable();

		private string[] tablesArray = new string[9];

		private string selectIF;

		private string ends;

		private string docType;

		private string Eartype;

		private string bransh;

		private string account;

		private string product;

		private string category;

		private double quintity1;

		private double quintity2;

		private DataTable dtCurrency = new DataTable();

		private DataTable dtCurrency2 = new DataTable();

		private string entryID;

		private int columns;

		private Cls_Permissions per = new Cls_Permissions();

		private string users1;

		private string groupID;

		private string q1;

		private string q2;

		private string q3;

		private string branchesQuery;

		private string users = " ";

		private string users2 = " ";

		private cls_login bl1 = new cls_login();

		private string branchAccounts = "";

		private string select_report = "";

		private string totales = "";

		private string noDetails = "";

		private double daen;

		private double maden;

		private string ExchangePrice;

		private string firstSelect;

		private string AccountsException;

		private int counter;

		private DataTable dtSort = new DataTable();

		private string otherAccountsRpt;

		private string otherAccountsTotal;

		private string hideEradat;

		private string date_type;

		private double totals;

		private string Conf;

		private string docs = "";

		private string selectdoctype;

		private string selectdocid;

		private string accountid;

		private string currency_select = "0";

		private DataTable ta = new DataTable();

		private string result;

		private string Confamount;

		private string Currencyid;

		private ReportDataSource rs = new ReportDataSource();

		private CultureInfo culturex = new CultureInfo("ar-EG");

		private IContainer components;

		private Button button5;

		private Button button4;

		private Button button1;

		private Button button3;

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

		private SuperTabControlPanel superTabControlPanel2;

		private SuperTabItem superTabItem2;

		private CheckBoxX chk_showMasrofat;

		private ComboBoxEx cmb_madenDain;

		private ComboBoxEx cmb_currency;

		private ComboBoxEx cmb_showAccountType;

		private ComboBoxEx cmb_AccountsType;

		private ComboBoxEx cmb_showType;

		private DateTimePicker dtp_selected2;

		private ComboBoxEx cmb_statue;

		private DateTimePicker dtp_OneSelected2;

		private ComboBoxEx cmb_OneShowType;

		private DateTimePicker dtp_OneSelected;

		private ComboBoxEx cmb_Doc;

		private ComboBoxEx cmb_OneCurrency;

		private ContextMenuStrip m;

		private ToolStripMenuItem copy;

		private ToolStripMenuItem setcolor;

		private ToolStripSeparator toolStripSeparator1;

		private ToolStripMenuItem sum;

		private ToolStripSeparator toolStripSeparator2;

		private ToolStripMenuItem rowIndex;

		private ToolStripMenuItem colIndex;

		private GroupBox groupBox1;

		private GroupBox groupBox2;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		private CheckBoxX cmb_sorting;

		private DataGridView dgv_currency;

		private TableLayoutPanel tableLayoutPanel1;

		private CheckBoxX chk_hideEradat;

		private ComboBoxEx cmb_branch;

		private Label label16;

		private ComboBoxEx cmb_branch2;

		private CheckBoxX chk_justbranches;

		private ComboBoxEx cmb_RptType;

		private ComboBoxEx cmb_accounts;

		private ComboBoxEx cmb_categores;

		private ComboBoxEx cmb_products;

		private ComboBoxEx cmb_ears;

		public frm_BranchesAccountingReport()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button4_Click(object sender, EventArgs e)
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
				printSelectedONE(1);
			}
		}

		public void general()
		{
			ss = "";
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select tblAccounts.id,tblAccounts.accountnumber ,accountName,fathernumber,accountreference from tblAccounts where tblAccounts.accountName like ''%h%''");
			if (dataTable2.Rows[0]["fathernumber"].ToString() == "0" && dataTable2.Rows[0]["accountreference"].ToString() == "حساب الأرباح والخسائر")
			{
				ss = "vewMain.accountnumber in(" + dataTable2.Rows[0]["accountnumber"].ToString();
				dataTable = Requests.getData("select * from tblaccounts where fathernumber=" + dataTable2.Rows[0]["accountnumber"]);
				if (dataTable.Rows.Count > 0)
				{
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						ss = ss + "," + dataTable.Rows[i]["accountnumber"].ToString();
						dataTable2 = Requests.getData("select * from tblaccounts where fathernumber=" + dataTable.Rows[i]["accountnumber"]);
						if (dataTable2.Rows.Count <= 0)
						{
							continue;
						}
						for (int j = 0; j < dataTable2.Rows.Count; j++)
						{
							ss = ss + "," + dataTable2.Rows[j]["accountnumber"].ToString();
							dataTable = Requests.getData("select * from tblaccounts where fathernumber=" + dataTable2.Rows[j]["accountnumber"]);
							if (dataTable.Rows.Count > 0)
							{
								for (int k = 0; k < dataTable.Rows.Count; k++)
								{
									ss = ss + "," + dataTable.Rows[k]["accountnumber"].ToString();
								}
							}
						}
					}
				}
				ss += ")";
			}
			else
			{
				ss = "";
			}
		}

		private void getbranchesQuery()
		{
			users1 = " ";
			if (cmb_branch.Items.Count > 0)
			{
				users1 = "999778,888888";
				q2 = "";
				q1 = "";
				allBranchesAccounts = "77528883";
				groupID = cmb_branch.SelectedValue.ToString();
				q1 = "exec('declare @tabl table(value varchar(50),gropID varchar(50))\r\ndeclare @tabl2 table(value varchar(50),gropID2 varchar(50))";
				for (int i = 1; i < cmb_branch.Items.Count; i++)
				{
					cmb_branch.SelectedIndex = i;
					users1 = "";
					users1 = bl1.getsList_OFAcc(cmb_branch.SelectedValue.ToString());
					groupID = cmb_branch.SelectedValue.ToString();
					allBranchesAccounts = allBranchesAccounts + "," + users1;
					q2 = q2 + "insert into @tabl2\r\nselect value,''" + cmb_branch.Text + "'' as gropID2 from fn_split(''" + users1 + "'', '','')\r\n";
				}
				cmb_branch.SelectedIndex = 0;
				if (!cmb_branch.Enabled)
				{
					cmb_branch.Text = clsSettings.userGroupName;
				}
				q3 = "insert into @tabl\r\nselect DISTINCT tt2.value,tt2.gropID2 from @tabl2 tt2\r\n";
				branchesQuery = q1 + q2 + q3;
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			general();
			cmb_statue.Text = ss;
		}

		public void getAcclountsList()
		{
			DataRow[] array = dtaccounts.Select("id>-1 " + users2 + " or id=0 ");
			if (array.Length != 0)
			{
				cmb_accounts.DataSource = array.CopyToDataTable();
				cmb_accounts.DisplayMember = "accountName";
				cmb_accounts.ValueMember = "id";
				return;
			}
			array = dtaccounts.Select("id=0");
			if (array.Length != 0)
			{
				cmb_accounts.DataSource = array.CopyToDataTable();
				cmb_accounts.DisplayMember = "accountName";
				cmb_accounts.ValueMember = "id";
			}
		}

		public void get_accounts2()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("id", typeof(int));
			dataTable.Columns.Add("accountName");
			dataTable.Rows.Add();
			dataTable.Rows[0]["id"] = 0;
			dataTable.Rows[0]["accountName"] = "<<كافة الحسابات>>";
			dataTable.Merge(Requests.getData("select  convert(int,id) as id,accountName from tblaccounts where fatherNumber in('" + Station_System.Properties.Settings.Default.brockID + "','" + Station_System.Properties.Settings.Default.storageID + "')"));
			cmb_accounts.DataSource = dataTable;
			cmb_accounts.DisplayMember = "accountName";
			cmb_accounts.ValueMember = "id";
			dtaccounts.Columns.Add("id", typeof(int));
			dtaccounts.Columns.Add("accountName");
			dtaccounts.Rows.Add();
			dtaccounts.Rows[0]["id"] = 0;
			dtaccounts.Rows[0]["accountName"] = "<<كافة الحسابات>>";
			dtaccounts.Merge(Requests.getData("select convert(int,id) as id,accountName from tblaccounts where fatherNumber in('" + Station_System.Properties.Settings.Default.brockID + "','" + Station_System.Properties.Settings.Default.storageID + "')"));
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select * from tblCurrencies where id>4");
			cmb_OneCurrency.DataSource = dataTable2;
			cmb_OneCurrency.DisplayMember = "currencyName";
			cmb_OneCurrency.ValueMember = "id";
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
			dataTable3.Rows[3]["sho_diplay"] = "خلال شهر";
			dataTable3.Rows.Add();
			dataTable3.Rows[4]["sho_type"] = "Oneyear";
			dataTable3.Rows[4]["sho_diplay"] = "خلال سنة ";
			cmb_OneShowType.DataSource = dataTable3;
			cmb_OneShowType.DisplayMember = "sho_diplay";
			cmb_OneShowType.ValueMember = "sho_type";
			tablesArray[0] = "tbl_GoldsStorage";
			tablesArray[1] = "tbl_BuysGolds";
			tablesArray[2] = "tbl_importGolds";
			tablesArray[3] = "tbl_importGolds";
			tablesArray[4] = "tbl_Export_brocken";
			tablesArray[5] = "tbl_Salse";
			tablesArray[6] = "tbl_Salse";
			tablesArray[7] = "tbl_firstAmountGold";
			tablesArray[8] = "tbl_importGolds";
			DataTable dataTable4 = new DataTable();
			dataTable4.Columns.Add("sho_type");
			dataTable4.Columns.Add("sho_diplay");
			dataTable4.Rows.Add();
			dataTable4.Rows[0]["sho_type"] = "AllDocs";
			dataTable4.Rows[0]["sho_diplay"] = "<<كافة المستندات>>";
			dataTable4.Rows.Add();
			dataTable4.Rows[1]["sho_type"] = "buyGoldType";
			dataTable4.Rows[1]["sho_diplay"] = "المشتريات";
			dataTable4.Rows.Add();
			dataTable4.Rows[2]["sho_type"] = "import_GoldType";
			dataTable4.Rows[2]["sho_diplay"] = "التوريدات نقدا\u064b";
			dataTable4.Rows.Add();
			dataTable4.Rows[3]["sho_type"] = "import_GoldType_ajel";
			dataTable4.Rows[3]["sho_diplay"] = "التوريدات آجل";
			dataTable4.Rows.Add();
			dataTable4.Rows[4]["sho_type"] = "Export_brockenType";
			dataTable4.Rows[4]["sho_diplay"] = "التصدير";
			dataTable4.Rows.Add();
			dataTable4.Rows[5]["sho_type"] = "SalseType";
			dataTable4.Rows[5]["sho_diplay"] = "المبيعات نقدا\u064b";
			dataTable4.Rows.Add();
			dataTable4.Rows[6]["sho_type"] = "SalseAjelType";
			dataTable4.Rows[6]["sho_diplay"] = "المبيعات آجل";
			dataTable4.Rows.Add();
			dataTable4.Rows[7]["sho_type"] = "firstAmountType";
			dataTable4.Rows[7]["sho_diplay"] = "رصيد افتتاحي اول المدة";
			dataTable4.Rows.Add();
			dataTable4.Rows[8]["sho_type"] = "import_GoldTypeFromBrock";
			dataTable4.Rows[8]["sho_diplay"] = "كسر الى جديد";
			cmb_Doc.DataSource = dataTable4;
			cmb_Doc.DisplayMember = "sho_diplay";
			cmb_Doc.ValueMember = "sho_type";
			DataTable dataTable5 = new DataTable();
			dataTable5.Columns.Add("sho_type");
			dataTable5.Columns.Add("sho_diplay");
			dataTable5.Rows.Add();
			dataTable5.Rows[0]["sho_type"] = "all";
			dataTable5.Rows[0]["sho_diplay"] = "<<كافة العيارات>>";
			dataTable5.Rows.Add();
			dataTable5.Rows.Add();
			dataTable5.Rows[1]["sho_type"] = "عيار18";
			dataTable5.Rows[1]["sho_diplay"] = "عيار18";
			dataTable5.Rows.Add();
			dataTable5.Rows[2]["sho_type"] = "عيار21";
			dataTable5.Rows[2]["sho_diplay"] = "عيار21";
			dataTable5.Rows.Add();
			dataTable5.Rows[3]["sho_type"] = "عيار24";
			dataTable5.Rows[3]["sho_diplay"] = "عيار24";
			cmb_ears.DataSource = dataTable5;
			cmb_ears.DisplayMember = "sho_diplay";
			cmb_ears.ValueMember = "sho_type";
			DataTable dataTable6 = new DataTable();
			dataTable6.Columns.Add("id");
			dataTable6.Columns.Add("productName");
			dataTable6.Columns.Add("fatherID");
			dataTable6.Rows.Add();
			dataTable6.Rows[0]["id"] = "0";
			dataTable6.Rows[0]["productName"] = "<<كافة المنتجات>>";
			dataTable6.Rows[0]["fatherID"] = "0";
			dataTable6.Merge(Requests.getData("select convert(varchar,id) as id,productName,convert(varchar,fatherID) as fatherID from tbl_products"));
			cmb_categores.DataSource = dataTable6;
			cmb_categores.DisplayMember = "productName";
			cmb_categores.ValueMember = "id";
			dtCategories.Columns.Add("id");
			dtCategories.Columns.Add("productName");
			dtCategories.Columns.Add("fatherID");
			dtCategories.Rows.Add();
			dtCategories.Rows[0]["id"] = "0";
			dtCategories.Rows[0]["productName"] = "<<كافة المنتجات>>";
			dtCategories.Rows[0]["fatherID"] = "0";
			dtCategories.Merge(Requests.getData("select convert(varchar,id) as id,productName,convert(varchar,fatherID) as fatherID from tbl_products"));
			DataTable dataTable7 = new DataTable();
			dataTable7.Columns.Add("id");
			dataTable7.Columns.Add("fatherName");
			dataTable7.Rows.Add();
			dataTable7.Rows[0]["id"] = "0";
			dataTable7.Rows[0]["fatherName"] = "<<كافة الاصناف>>";
			dataTable7.Merge(Requests.getData("select convert(varchar,id) as id,fatherName from tbl_fatherProducts"));
			cmb_products.DataSource = dataTable7;
			cmb_products.DisplayMember = "fatherName";
			cmb_products.ValueMember = "id";
			DataTable dataTable8 = new DataTable();
			dataTable8.Columns.Add("id");
			dataTable8.Columns.Add("rpttype");
			dataTable8.Rows.Add();
			dataTable8.Rows[0]["id"] = "0";
			dataTable8.Rows[0]["rpttype"] = "تقرير إجمالي";
			dataTable8.Rows.Add();
			dataTable8.Rows[1]["id"] = "1";
			dataTable8.Rows[1]["rpttype"] = "تقرير تفصيلي";
			dataTable8.Rows.Add();
			dataTable8.Rows[2]["id"] = "2";
			dataTable8.Rows[2]["rpttype"] = "تقرير المنتجات المتوفرة";
			dataTable8.Rows.Add();
			dataTable8.Rows[3]["id"] = "3";
			dataTable8.Rows[3]["rpttype"] = "تقرير المنتجات التي تم بيعها";
			cmb_RptType.DataSource = dataTable8;
			cmb_RptType.DisplayMember = "rpttype";
			cmb_RptType.ValueMember = "id";
			bl1.getBranches(cmb_branch);
			bl1.getBranches(cmb_branch2);
			getDocs();
		}

		private void cmb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void getDocs()
		{
			ends = "";
			docType = "";
			for (int i = 1; i < cmb_Doc.Items.Count; i++)
			{
				cmb_Doc.SelectedIndex = i;
				docType = docType + "case when tbl_bills.BillType='" + cmb_Doc.SelectedValue.ToString() + "' then '" + cmb_Doc.Text + "' else ";
				ends += " end";
			}
			docType = docType + "' '" + ends;
			cmb_Doc.SelectedIndex = 0;
		}

		public void get_showType2()
		{
			try
			{
				date_type = "";
				if (cmb_OneShowType.Enabled)
				{
					if (cmb_OneShowType.SelectedValue.ToString() == "toDay")
					{
						date_type = " and BillDate<='" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "' ";
					}
					else if (cmb_OneShowType.SelectedValue.ToString() == "OneDay")
					{
						date_type = " and BillDate='" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "' ";
					}
					else if (cmb_OneShowType.SelectedValue.ToString() == "between")
					{
						dtp_OneSelected2.Visible = true;
						date_type = " and BillDate between '" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "' and '" + dtp_OneSelected2.Value.Date.ToString("M/d/yyyy") + "' ";
					}
					else if (cmb_OneShowType.SelectedValue.ToString() == "OneMounth")
					{
						date_type = " and month(BillDate)='" + dtp_OneSelected.Value.Date.Month + "' ";
					}
					else if (cmb_OneShowType.SelectedValue.ToString() == "Oneyear")
					{
						date_type = " and year(BillDate)='" + dtp_OneSelected.Value.Date.Year + "' ";
					}
				}
			}
			catch
			{
			}
		}

		private void getStatments()
		{
			selectIF = "";
			docs = "";
			Eartype = "";
			bransh = "";
			account = "";
			product = "";
			category = "";
			if (cmb_Doc.SelectedIndex > 0)
			{
				docs = " and tbl_bills.BillType='" + cmb_Doc.SelectedValue.ToString() + "'";
			}
			if (cmb_ears.SelectedIndex > 0)
			{
				Eartype = " and earType like '%" + cmb_ears.Text + "%'";
			}
			if (cmb_branch2.SelectedIndex > 0)
			{
				bransh = " and tbl_bills.account2 in(" + branchAccounts + ")";
			}
			if (cmb_accounts.SelectedIndex > 0)
			{
				account = " and tblaccounts.id=" + cmb_accounts.SelectedValue?.ToString() + " ";
			}
			if (cmb_products.SelectedIndex > 0)
			{
				product = " and tbl_products.fatherID=" + cmb_products.SelectedValue;
			}
			if (cmb_categores.SelectedIndex > 0)
			{
				category = " and tbl_products.id=" + cmb_categores.SelectedValue;
			}
			category = category + date_type + Eartype;
			selectIF = docs + bransh + account + product + category;
		}

		private void getStatments2()
		{
			selectIF = "";
			Eartype = "";
			bransh = "";
			account = "";
			product = "";
			category = "";
			if (cmb_ears.SelectedIndex > 0)
			{
				Eartype = " and tbl_GoldsStorage.earType like '%" + cmb_ears.Text + "%'";
			}
			if (cmb_branch2.SelectedIndex > 0)
			{
				bransh = " and tbl_GoldsStorage.storageID in(" + branchAccounts + ")";
			}
			if (cmb_accounts.SelectedIndex > 0)
			{
				account = " and tblaccounts.id=" + cmb_accounts.SelectedValue?.ToString() + " ";
			}
			if (cmb_products.SelectedIndex > 0)
			{
				product = " and tbl_products.fatherID=" + cmb_products.SelectedValue;
			}
			if (cmb_categores.SelectedIndex > 0)
			{
				category = " and tbl_products.id=" + cmb_categores.SelectedValue;
			}
			category += date_type;
			selectIF = Eartype + bransh + account + product + category;
		}

		private void getTotalesRpt()
		{
			try
			{
				getStatments();
				daen = 0.0;
				maden = 0.0;
				totals = 0.0;
				DataTable dataTable = new DataTable();
				if (cmb_Doc.SelectedIndex == 0)
				{
					select_report = "select sum(wazn) as [اجمالي الوزن],sum(quintity) as [اجمالي العدد],tblAccounts.accountName as[الحساب] from tbl_GoldsStorage,tbl_bills,tbl_products,tblAccounts where tbl_bills.id=tbl_GoldsStorage.BillID and tblAccounts.id=tbl_bills.account2 and tbl_products.id=tbl_GoldsStorage.productID  " + bransh + account + product + category + " group by tblAccounts.accountName ";
					dataTable = Requests.getData(select_report);
					select_report = "select sum(wazn) as [اجمالي الوزن],sum(quintity) as [اجمالي العدد],tblAccounts.accountName as[الحساب] from tbl_GoldsStorageIN,tbl_bills,tbl_products,tblAccounts where tbl_bills.id=tbl_GoldsStorageIN.BillID and tblAccounts.id=tbl_bills.account2 and tbl_products.id=tbl_GoldsStorageIN.productID  " + bransh + account + product + category + " group by tblAccounts.accountName ";
					DataTable dataTable2 = new DataTable();
					dataTable2 = Requests.getData(select_report);
					if (dataTable.Rows.Count > 0 && dataTable2.Rows.Count > 0)
					{
						for (int i = 0; i < dataTable.Rows.Count; i++)
						{
							for (int j = 0; j < dataTable2.Rows.Count; j++)
							{
								if (dataTable.Rows[i][2].ToString().Equals(dataTable2.Rows[j][2].ToString()))
								{
									dataTable.Rows[i][0] = (Convert.ToDouble(dataTable.Rows[i][0].ToString()) - Convert.ToDouble(dataTable2.Rows[j][0].ToString())).ToString();
									dataTable.Rows[i][1] = (Convert.ToDouble(dataTable.Rows[i][1].ToString()) - Convert.ToDouble(dataTable2.Rows[j][1].ToString())).ToString();
								}
							}
						}
					}
				}
				for (int k = 0; k < dataTable.Rows.Count; k++)
				{
					if (Convert.ToDouble(dataTable.Rows[k][0].ToString()) == 0.0)
					{
						dataTable.Rows.Remove(dataTable.Rows[k]);
						if (k - 1 > -1)
						{
							k--;
						}
					}
					else
					{
						daen += Convert.ToDouble(dataTable.Rows[k][0].ToString());
						dataTable.Rows[k][0] = FormatNumber(Convert.ToDouble(dataTable.Rows[k][0].ToString()));
						maden += Convert.ToDouble(dataTable.Rows[k][1].ToString());
					}
				}
				dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add(FormatNumber(daen), maden, "الأجمــــــالي"));
				dgv_currency.DataSource = dataTable;
				dgv_currency.Columns["الحساب"].Width = 300;
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Black;
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.ForeColor = Color.White;
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void getDetailsRpt()
		{
			getStatments();
			string[] source = new string[3] { "4", "5", "6" };
			DataTable dataTable = new DataTable();
			daen = 0.0;
			maden = 0.0;
			totals = 0.0;
			quintity1 = 0.0;
			quintity2 = 0.0;
			if (cmb_Doc.SelectedIndex > 0)
			{
				select_report = "select sum(wazn) as [اجمالي الوزن],sum(quintity) as [اجمالي العدد],tblAccounts.accountName as[الحساب]," + docType + " as [نوع المستند],'" + cmb_Doc.SelectedIndex + "' as color from " + tablesArray[cmb_Doc.SelectedIndex] + ",tbl_bills,tbl_products,tblAccounts where tbl_bills.id=" + tablesArray[cmb_Doc.SelectedIndex] + ".BillID and tblAccounts.id=tbl_bills.account2 and tbl_products.id=" + tablesArray[cmb_Doc.SelectedIndex] + ".productID " + selectIF + " group by tblAccounts.accountName,tbl_bills.BillType ";
				dataTable = Requests.getData(select_report);
			}
			else
			{
				select_report = "select sum(wazn) as [اجمالي الوزن],sum(quintity) as [اجمالي العدد],tblAccounts.accountName as[الحساب]," + docType + " as [نوع المستند],'0' as color from tbl_GoldsStorage,tbl_bills,tbl_products,tblAccounts where tbl_bills.id=tbl_GoldsStorage.BillID and tblAccounts.id=tbl_bills.account2 and tbl_products.id=tbl_GoldsStorage.productID  " + bransh + account + product + category + "  group by tblAccounts.accountName,tbl_bills.BillType ";
				dataTable = Requests.getData(select_report);
				select_report = "select sum(wazn) as [اجمالي الوزن],sum(quintity) as [اجمالي العدد],tblAccounts.accountName as[الحساب]," + docType + " as [نوع المستند],'4' as color from tbl_GoldsStorageIN,tbl_bills,tbl_products,tblAccounts where tbl_bills.id=tbl_GoldsStorageIN.BillID and tblAccounts.id=tbl_bills.account2 and tbl_products.id=tbl_GoldsStorageIN.productID  " + bransh + account + product + category + "  group by tblAccounts.accountName,tbl_bills.BillType ";
				dataTable.Merge(Requests.getData(select_report));
				daen = 0.0;
				maden = 0.0;
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					string value = dataTable.Rows[i]["color"].ToString();
					if (source.Contains(value))
					{
						maden += Convert.ToDouble(dataTable.Rows[i][0].ToString());
						dataTable.Rows[i][0] = FormatNumber(Convert.ToDouble(dataTable.Rows[i][0].ToString()));
						quintity2 += Convert.ToDouble(dataTable.Rows[i][1].ToString());
					}
					else
					{
						daen += Convert.ToDouble(dataTable.Rows[i][0].ToString());
						dataTable.Rows[i][0] = FormatNumber(Convert.ToDouble(dataTable.Rows[i][0].ToString()));
						quintity1 += Convert.ToDouble(dataTable.Rows[i][1].ToString());
					}
				}
			}
			dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add(FormatNumber(daen), quintity1, "اجمالي الدخل", "-", "0"));
			dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add(FormatNumber(maden), quintity2, "اجمالي الخرج", "-", "0"));
			dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add(FormatNumber(daen - maden), quintity1 - quintity2, "الاجمالي الصافي", "-", "0"));
			dgv_currency.DataSource = dataTable;
			dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns["color"], false);
			dgv_currency.Columns["الحساب"].Width = 300;
			if (dgv_currency.Rows.Count > 1)
			{
				for (int j = 0; j < dgv_currency.Rows.Count - 2; j++)
				{
					string value2 = dgv_currency.Rows[j].Cells["color"].Value.ToString();
					if (source.Contains(value2))
					{
						dgv_currency.Rows[j].DefaultCellStyle.BackColor = Color.LightPink;
					}
				}
			}
			if (cmb_Doc.SelectedIndex > 0)
			{
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Black;
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.ForeColor = Color.White;
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
				return;
			}
			dgv_currency.Rows[dgv_currency.Rows.Count - 4].DefaultCellStyle.BackColor = Color.Black;
			dgv_currency.Rows[dgv_currency.Rows.Count - 4].DefaultCellStyle.ForeColor = Color.White;
			dgv_currency.Rows[dgv_currency.Rows.Count - 4].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
			dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = Color.Black;
			dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.White;
			dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
			dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightGreen;
			dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
		}

		private void getCategories(string stat)
		{
			getStatments2();
			DataTable dataTable = new DataTable();
			daen = 0.0;
			maden = 0.0;
			totals = 0.0;
			select_report = "select CONVERT(varchar(64), (CAST(wazn AS decimal(38,18)))) as [الوزن],quintity as [العدد],productName as [اسم المنتج],tbl_GoldsStorage.barcode as [الباركود],tblAccounts.accountName as[حساب المخزون] from tbl_GoldsStorage,tbl_products,tblAccounts where  tblAccounts.id=tbl_GoldsStorage.storageID and tbl_products.id=tbl_GoldsStorage.productID  " + selectIF + " and statue=" + stat + " order by tblAccounts.accountName,productName";
			dataTable = Requests.getData(select_report);
			if (dataTable.Rows.Count > 0)
			{
				select_report = "select CONVERT(varchar(64), (CAST(sum(wazn) AS decimal(38,18)))) as [الوزن],sum(quintity) as [العدد],'-' as [اسم المنتج],'-' as [الباركود],'الاجمــــالي' as[حساب المخزون] from tbl_GoldsStorage,tbl_products,tblAccounts where  tblAccounts.id=tbl_GoldsStorage.storageID and tbl_products.id=tbl_GoldsStorage.productID  " + selectIF + " and statue=" + stat;
				dataTable.Merge(Requests.getData(select_report));
			}
			dgv_currency.DataSource = dataTable;
			dgv_currency.Columns["حساب المخزون"].Width = 300;
			dgv_currency.Columns["اسم المنتج"].Width = 250;
			if (dgv_currency.Rows.Count > 1)
			{
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Black;
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.ForeColor = Color.White;
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			get_showType2();
			if (cmb_RptType.SelectedIndex == 0)
			{
				getTotalesRpt();
			}
			else if (cmb_RptType.SelectedIndex == 1)
			{
				getDetailsRpt();
			}
			else if (cmb_RptType.SelectedIndex == 2)
			{
				getCategories("0");
			}
			else if (cmb_RptType.SelectedIndex == 3)
			{
				getCategories("1");
			}
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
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
			dtCurrency2.Rows.Add();
			dtCurrency2.Rows[dtCurrency2.Rows.Count - 1]["id"] = "77528";
			dtCurrency2.Rows[dtCurrency2.Rows.Count - 1]["اسم العملة"] = "كافة العملات النقدية فقط";
			dtCurrency2.Rows.Add();
			dtCurrency2.Rows[dtCurrency2.Rows.Count - 1]["id"] = "775289";
			dtCurrency2.Rows[dtCurrency2.Rows.Count - 1]["اسم العملة"] = "العملات الغير النقدية فقط";
			cmb_currency.DataSource = dtCurrency2;
			cmb_currency.DisplayMember = "اسم العملة";
			cmb_currency.ValueMember = "id";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "toDay";
			dataTable.Rows[0]["sho_diplay"] = "حتى يوم";
			dataTable.Rows.Add();
			dataTable.Rows[1]["sho_type"] = "OneDay";
			dataTable.Rows[1]["sho_diplay"] = "خلال يوم";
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
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "All";
			dataTable2.Rows[0]["sho_diplay"] = "الدائنون والمدينون";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["sho_type"] = "Maden";
			dataTable2.Rows[1]["sho_diplay"] = "المدينون ";
			dataTable2.Rows.Add();
			dataTable2.Rows[2]["sho_type"] = "dain";
			dataTable2.Rows[2]["sho_diplay"] = "الدائنون  ";
			cmb_madenDain.DataSource = dataTable2;
			cmb_madenDain.DisplayMember = "sho_diplay";
			cmb_madenDain.ValueMember = "sho_type";
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("sho_type");
			dataTable3.Columns.Add("sho_diplay");
			dataTable3.Rows.Add();
			dataTable3.Rows[0]["sho_type"] = "AllAmount";
			dataTable3.Rows[0]["sho_diplay"] = "كافة الحسابات";
			dataTable3.Rows.Add();
			dataTable3.Rows[1]["sho_type"] = "movesAmount";
			dataTable3.Rows[1]["sho_diplay"] = "المتحركة ارصدتهم ";
			dataTable3.Rows.Add();
			dataTable3.Rows[2]["sho_type"] = "stoppedAmount";
			dataTable3.Rows[2]["sho_diplay"] = "الراكدة ارصدتهم  ";
			cmb_AccountsType.DataSource = dataTable3;
			cmb_AccountsType.DisplayMember = "sho_diplay";
			cmb_AccountsType.ValueMember = "sho_type";
			items();
			DataTable dataTable4 = new DataTable();
			dataTable4.Columns.Add("sho_type");
			dataTable4.Columns.Add("sho_diplay");
			dataTable4.Rows.Add();
			dataTable4.Rows[0]["sho_type"] = "AllAccounts";
			dataTable4.Rows[0]["sho_diplay"] = "كشف كافة الحسابات";
			dataTable4.Rows.Add();
			dataTable4.Rows[1]["sho_type"] = "TotalAmount";
			dataTable4.Rows[1]["sho_diplay"] = "كشف بإجمالي كافة العملات";
			dataTable4.Rows.Add();
			dataTable4.Rows[2]["sho_type"] = "AllbyOneCurrency";
			dataTable4.Rows[2]["sho_diplay"] = "كشف كافة الحسابات محول الى عملة واحده";
			dataTable4.Rows.Add();
			dataTable4.Rows[3]["sho_type"] = "ByAllCurrencies";
			dataTable4.Rows[3]["sho_diplay"] = "كشف كافة الحسابات باليمني والسعودي والدولار والذهب";
			cmb_showAccountType.DataSource = dataTable4;
			cmb_showAccountType.DisplayMember = "sho_diplay";
			cmb_showAccountType.ValueMember = "sho_type";
		}

		private void cmb_show_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
				if (Conf.Equals("yes") && cellCount > 0 && !dgv_currency.CurrentRow.Cells[9].Value.Equals(""))
				{
					entryID = dgv_currency.CurrentRow.Cells[9].Value.ToString();
					Confamount = dgv_currency.CurrentRow.Cells[2].Value.ToString();
					Currencyid = dgv_currency.CurrentRow.Cells[10].Value.ToString();
				}
			}
			catch
			{
			}
		}

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void text_leav(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
		}

		private void txt_price_Enter(object sender, EventArgs e)
		{
		}

		private void frm_sell_currencies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_BranchesAccountingReport_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
		}

		public void getsm()
		{
			columns = 77528;
			if (((dgv_currency.CurrentCell.ColumnIndex < 2 && dgv_currency.CurrentCell.ColumnIndex > -1) || dgv_currency.Columns[dgv_currency.CurrentCell.ColumnIndex].HeaderText.Contains("المقابل مدين") || dgv_currency.Columns[dgv_currency.CurrentCell.ColumnIndex].HeaderText.Contains("المقابل دائن")) && dgv_currency.GetCellCount(DataGridViewElementStates.Selected) > 0)
			{
				columns = dgv_currency.CurrentCell.ColumnIndex;
				Program.dal.sumCells(columns, dgv_currency);
			}
		}

		private void frm_BranchesAccountingReport_Load(object sender, EventArgs e)
		{
			Conf = "no";
			applayPermissions.getFormPermission(this);
		}

		private void getUsers()
		{
			users = " ";
			if (cmb_branch.SelectedIndex >= 0)
			{
				if (cmb_branch.Enabled)
				{
					if (cmb_branch.SelectedIndex == 0)
					{
						users = " ";
					}
					else
					{
						users = bl1.getsList_OFAccount(cmb_branch.SelectedValue.ToString(), "accountId");
					}
				}
				else if (cmb_branch.SelectedIndex > 0)
				{
					users = bl1.getsList_OFAccount(Program.groupUser_id.ToString(), "accountId");
				}
			}
			else
			{
				users = " ";
			}
		}

		private void getUsers2()
		{
			users2 = " ";
			if (cmb_branch2.SelectedIndex >= 0)
			{
				if (cmb_branch2.Enabled)
				{
					if (cmb_branch2.SelectedIndex == 0)
					{
						users2 = " ";
						return;
					}
					users2 = bl1.getsList_OFAccount(cmb_branch2.SelectedValue.ToString(), "id");
					branchAccounts = bl1.getsList_OFAcc(cmb_branch2.SelectedValue.ToString());
				}
				else if (cmb_branch2.SelectedIndex > 0)
				{
					users2 = bl1.getsList_OFAccount(Program.groupUser_id.ToString(), "id");
					branchAccounts = bl1.getsList_OFAcc(Program.groupUser_id.ToString());
				}
			}
			else
			{
				users2 = " ";
			}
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

		private void bunifuCheckbox1_OnChange(object sender, EventArgs e)
		{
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

		public void items()
		{
			try
			{
				if (cmb_AccountsType.SelectedValue.ToString() == "AllAmount")
				{
					cmb_showType.Text = "حتى يوم";
					cmb_showType.SelectedValue = "ToDay";
					cmb_showType.Enabled = false;
				}
				else
				{
					cmb_showType.Text = "خلال يوم";
					cmb_showType.SelectedValue = "OneDay";
					cmb_showType.Enabled = false;
					cmb_showType.Enabled = true;
				}
			}
			catch
			{
			}
		}

		private void cmb_AccountsType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		public void statue()
		{
			try
			{
				CultureInfo cultureInfo = new CultureInfo("ar-EG");
				dtp_OneSelected.Value.Date.ToString("MMM yyyy", cultureInfo);
				if (dtp_selected2.Visible)
				{
					cmb_statue.Text = cmb_showAccountType.Text + " بـالـ" + cmb_currency.Text + " " + cmb_showType.Text + " " + dtp_selected.Text + " الى " + dtp_selected2.Text;
				}
				else
				{
					cmb_statue.Text = cmb_showAccountType.Text + " بـالـ" + cmb_currency.Text + " " + cmb_showType.Text + " " + dtp_selected.Text;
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

		private void cmb_showType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_madenDain_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_currency_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		private void cmb_AccountsType_SelectedIndexChanged_2(object sender, EventArgs e)
		{
		}

		private void comboBoxEx1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_AccountsType_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmb_AccountsType_SelectedValueChanged_1(object sender, EventArgs e)
		{
			items();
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

		public void select_ByAllCurrenciesReports()
		{
			try
			{
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				get_showType();
				get_selectCurrency();
				date_type = date_type + hideEradat + users;
				if (!chk_showMasrofat.Checked)
				{
					select_report = "SELECT CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب دائـــن],tt.gropID as [اسم الفرع] \r\n                                                               \r\n                                                 FROM   vewMain,@tabl tt where vewMain.accountID=tt.value and\r\n " + currency_select + " ref<>''حساب الأرباح والخسائر'' and " + AccountsException + date_type + " GROUP BY tt.gropID";
					noDetails = "SELECT CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب دائـــن],fathername+''(''+tt.gropID+'')'' as [اسم الفرع]\r\n                                                               \r\n                                                 FROM    vewMain,@tabl tt where vewMain.accountID=tt.value and " + currency_select + " ref=''حساب الأرباح والخسائر'' and " + AccountsException + date_type + " GROUP BY tt.gropID,fatherName";
					otherAccountsRpt = "SELECT CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب دائـــن],accountName+''(لاتنتمي لأي فرع)'' as [اسم الفرع]\r\n                                                               \r\n                                                 FROM    vewMain where accountId Not in(" + allBranchesAccounts + ") and " + currency_select + " " + AccountsException + date_type + " GROUP BY accountName";
					otherAccountsRpt = branchesQuery + otherAccountsRpt + "')";
					select_report = branchesQuery + select_report + "')";
					noDetails = branchesQuery + noDetails + "')";
					dataTable = Requests.getData(select_report);
					if (!chk_justbranches.Checked)
					{
						dataTable.Merge(Requests.getData(otherAccountsRpt));
					}
					dataTable2 = Requests.getData(noDetails);
					if (dataTable2.Rows.Count > 0)
					{
						dataTable.Merge(dataTable2);
					}
				}
				else if (chk_showMasrofat.Checked)
				{
					select_report = "SELECT CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب دائـــن],tt.gropID as [اسم الفرع] \r\n                                                               \r\n                                                 FROM   vewMain,@tabl tt where vewMain.accountID=tt.value and\r\n " + currency_select + " " + AccountsException + date_type + " GROUP BY tt.gropID";
					otherAccountsRpt = "SELECT CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار دائـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب مديـــن], \r\n                                                               CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب دائـــن],accountName+''(لاتنتمي لأي فرع)'' as [اسم الفرع]\r\n                                                               \r\n                                                 FROM    vewMain where accountId Not in(" + allBranchesAccounts + ") and " + currency_select + " " + AccountsException + date_type + " GROUP BY accountName";
					otherAccountsRpt = branchesQuery + otherAccountsRpt + "')";
					select_report = branchesQuery + select_report + "')";
					dataTable = Requests.getData(select_report);
					if (!chk_justbranches.Checked)
					{
						dataTable.Merge(Requests.getData(otherAccountsRpt));
					}
				}
				if (dataTable.Rows.Count > 0)
				{
					int num = dataTable.Rows.Count;
					for (int i = 0; i < num; i++)
					{
						if ((dataTable.Rows[i][0].Equals(" ") || dataTable.Rows[i][0].Equals("0")) && (dataTable.Rows[i][1].Equals(" ") || dataTable.Rows[i][1].Equals("0")) && (dataTable.Rows[i][2].Equals(" ") || dataTable.Rows[i][2].Equals("0")) && (dataTable.Rows[i][3].Equals(" ") || dataTable.Rows[i][3].Equals("0")) && (dataTable.Rows[i][4].Equals(" ") || dataTable.Rows[i][4].Equals("0")) && (dataTable.Rows[i][5].Equals(" ") || dataTable.Rows[i][5].Equals("0")) && (dataTable.Rows[i][6].Equals(" ") || dataTable.Rows[i][6].Equals("0")) && (dataTable.Rows[i][7].Equals(" ") || dataTable.Rows[i][7].Equals("0")))
						{
							dataTable.Rows.Remove(dataTable.Rows[i]);
							num--;
							i--;
						}
					}
					CultureInfo provider = new CultureInfo("en-US");
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][8] = "الإجمــــــــــــــــــــالي";
					for (int j = 0; j < 8; j++)
					{
						maden = 0.0;
						for (int k = 0; k < dataTable.Rows.Count - 1; k++)
						{
							if (!dataTable.Rows[k][j].Equals(" "))
							{
								maden += double.Parse(dataTable.Rows[k][j].ToString(), provider);
							}
						}
						dataTable.Rows[dataTable.Rows.Count - 1][j] = FormatNumber(maden);
					}
					dgv_currency.DataSource = null;
					dgv_currency.DataSource = dataTable;
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightSkyBlue;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					if (dgv_currency.Columns.Count > 7)
					{
						dgv_currency.Columns[0].Width = 100;
						dgv_currency.Columns[1].Width = 100;
						dgv_currency.Columns[2].Width = 100;
						dgv_currency.Columns[3].Width = 100;
						dgv_currency.Columns[4].Width = 100;
						dgv_currency.Columns[5].Width = 100;
						dgv_currency.Columns[6].Width = 100;
						dgv_currency.Columns[7].Width = 100;
						dgv_currency.Columns[8].Width = 300;
					}
				}
				else
				{
					dataTable.Clear();
					dgv_currency.DataSource = dataTable;
				}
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

		public void select_AllbyOneCurrencyReports()
		{
			try
			{
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				new DataTable();
				get_showType();
				ExchangePrice = "1";
				get_selectAllAccountToOneCurrency();
				select_report = "";
				date_type = date_type + hideEradat + users;
				if (cmb_madenDain.SelectedValue.ToString() == "All")
				{
					select_report = "select   Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل مدين],Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل دائن],tt.gropID as [اسم الفرع] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + AccountsException + date_type + "  group by tt.gropID";
					otherAccountsRpt = "select   Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل مدين],Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل دائن],accountName+''(لاينتمي لأي فرع)'' as [اسم الفرع] from vewMain where accountID not in(" + allBranchesAccounts + ") and  " + AccountsException + date_type + "  group by accountName";
					otherAccountsTotal = "select   Case When sum(MCAmount)<0 then abs(sum(MCAmount))  else 0 end as مدين,Case When sum(MCAmount)>0 then abs(sum(MCAmount))  else 0 end as دائن from vewMain where accountID not in(" + allBranchesAccounts + ") and " + AccountsException + date_type + " group by accountName ";
					totales = "select   Case When sum(MCAmount)<0 then abs(sum(MCAmount))  else 0 end as مدين,Case When sum(MCAmount)>0 then abs(sum(MCAmount))  else 0 end as دائن from vewMain,@tabl tt where vewMain.accountID=tt.value and " + AccountsException + date_type + " group by tt.gropID ";
				}
				else if (cmb_madenDain.SelectedValue.ToString() == "Maden")
				{
					select_report = "select  Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل مدين],'' ''as [المقابل دائن],tt.gropID as [اسم الفرع] from vewMain,@tabl tt where vewMain.accountID=tt.value and " + AccountsException + date_type + "  group by tt.gropID";
					totales = "select   Case When sum(MCAmount)<0 then abs(sum(MCAmount))  else 0 end as مدين,0 as دائن from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + AccountsException + date_type + " group by tt.gropID ";
					otherAccountsRpt = "select   Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل مدين],'' '' as [المقابل دائن],accountName+''(لاينتمي لأي فرع)'' as [اسم الفرع] from vewMain where accountID not in(" + allBranchesAccounts + ") and  " + AccountsException + date_type + "  group by accountName";
					otherAccountsTotal = "select   Case When sum(MCAmount)<0 then abs(sum(MCAmount))  else 0 end as مدين,0 as دائن from vewMain where accountID not in(" + allBranchesAccounts + ") and " + AccountsException + date_type + " group by accountName ";
				}
				else if (cmb_madenDain.SelectedValue.ToString() == "dain")
				{
					select_report = "select  '' '' as [المقابل مدين],Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل دائن],tt.gropID as [اسم الفرع] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + AccountsException + date_type + "  group by tt.gropID";
					totales = "select  0 as مدين,Case When sum(MCAmount)>0 then abs(sum(MCAmount))  else 0 end as دائن from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + AccountsException + date_type + "  group by tt.gropID";
					otherAccountsRpt = "select   '' '' as [المقابل مدين],Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل دائن],accountName+''(لاينتمي لأي فرع)'' as [اسم الفرع] from vewMain where accountID not in(" + allBranchesAccounts + ") and  " + AccountsException + date_type + "  group by accountName";
					otherAccountsTotal = "select  0 as مدين,Case When sum(MCAmount)>0 then abs(sum(MCAmount))  else 0 end as دائن from vewMain where accountID not in(" + allBranchesAccounts + ") and " + AccountsException + date_type + " group by accountName ";
				}
				select_report = branchesQuery + select_report + "')";
				otherAccountsRpt = branchesQuery + otherAccountsRpt + "')";
				otherAccountsTotal = branchesQuery + otherAccountsTotal + "')";
				totales = branchesQuery + totales + "')";
				dataTable = Requests.getData(select_report);
				dtSort = new DataTable();
				dataTable2 = Requests.getData(totales);
				if (!chk_justbranches.Checked)
				{
					dataTable.Merge(Requests.getData(otherAccountsRpt));
					dataTable2.Merge(Requests.getData(otherAccountsTotal));
				}
				if (dataTable.Rows.Count > 0)
				{
					for (int i = 0; i < dataTable.Columns.Count; i++)
					{
						if (dataTable.Columns[i].ColumnName.Equals("المقابل مدين") || dataTable.Columns[i].ColumnName.Equals("المقابل دائن"))
						{
							dtSort.Columns.Add(dataTable.Columns[i].ColumnName, totals.GetType());
						}
						else
						{
							dtSort.Columns.Add(dataTable.Columns[i].ColumnName, dataTable.Columns[i].DataType);
						}
					}
					int num = dataTable.Rows.Count;
					for (int j = 0; j < num; j++)
					{
						if (dataTable.Rows[j][0].Equals(" ") && dataTable.Rows[j][1].Equals(" "))
						{
							dataTable.Rows.Remove(dataTable.Rows[j]);
							num--;
							j--;
						}
						else if (dataTable.Rows[j][0].Equals("0") || dataTable.Rows[j][1].Equals("0"))
						{
							dataTable.Rows.Remove(dataTable.Rows[j]);
							num--;
							j--;
						}
					}
					CultureInfo provider = new CultureInfo("en-US");
					for (int k = 0; k < dataTable.Rows.Count; k++)
					{
						if (!dataTable.Rows[k][0].Equals(" "))
						{
							maden += double.Parse(dataTable.Rows[k][0].ToString(), provider);
						}
						if (!dataTable.Rows[k][1].Equals(" "))
						{
							daen += double.Parse(dataTable.Rows[k][1].ToString(), provider);
						}
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][2] = "الاجمالـــــــــي";
					dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(maden);
					dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen);
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					if (daen - maden > 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصــــــــــــــيد لكم";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen - maden);
					}
					else if (daen - maden < 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصــــــــــــــيد عليكم";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(-1.0 * (daen - maden));
						dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
					}
					else
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصــــــــــــــيد";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
					}
					dgv_currency.DataSource = null;
					if (cmb_sorting.Checked)
					{
						for (int l = 0; l < dataTable.Rows.Count; l++)
						{
							dataAcess.Presentation.GridSummaryRows.CopyFlag(dataTable.Rows[l],dtSort.Rows.Add());
							if (dataTable.Rows[l][0].ToString() != " ")
							{
								totals = double.Parse(dataTable.Rows[l][0].ToString(), provider);
								dtSort.Rows[l][0] = totals;
							}
							if (dataTable.Rows[l][1].ToString() != " ")
							{
								totals = double.Parse(dataTable.Rows[l][1].ToString(), provider);
								dtSort.Rows[l][1] = totals;
							}
							dtSort.Rows[l][2] = dataTable.Rows[l][2];
						}
						dgv_currency.DataSource = dtSort;
					}
					else
					{
						dgv_currency.DataSource = dataTable;
					}
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_currency.Columns[0].Width = 130;
					dgv_currency.Columns[1].Width = 130;
					dgv_currency.Columns[2].Width = 200;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = Color.Black;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.White;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightSkyBlue;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
				}
				else if (dataTable.Rows.Count == 0)
				{
					MessageBox.Show("null");
					dataTable.Clear();
					dgv_currency.DataSource = dataTable;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void select_TotalReports()
		{
			try
			{
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				new DataTable();
				new DataTable();
				get_showType();
				get_selectCurrency();
				date_type = date_type + hideEradat + users;
				if (cmb_madenDain.SelectedValue.ToString() == "All")
				{
					select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' '' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' '' end as دائن,currency as العملة,''h'' as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' '' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' '' end as [المقابل دائن] from vewMain where  " + currency_select + AccountsException + date_type + "  group by currency";
					totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' '' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' '' end as دائن,currency as العملة,''h'' as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCamount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCamount))  else 0 end as [المقابل دائن] from vewMain where  " + currency_select + AccountsException + date_type + "  group by currency";
				}
				else if (cmb_madenDain.SelectedValue.ToString() == "Maden")
				{
					select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' '' end as مدين,'' ''as دائن,currency as العملة,''h'' as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' '' end as [المقابل مدين],'' ''as [المقابل دائن] from vewMain where  " + currency_select + AccountsException + date_type + "  group by currency";
					totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' '' end as مدين,'' ''as دائن,currency as العملة,''h'' as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCamount))  else 0 end as [المقابل مدين], 0 as [المقابل دائن] from vewMain where " + currency_select + AccountsException + date_type + "  group by currency";
				}
				else if (cmb_madenDain.SelectedValue.ToString() == "dain")
				{
					select_report = "select '' '' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' '' end as دائن,currency as العملة,''h'' as [اسم الفرع],'' '' as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' '' end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + date_type + "  group by currency";
					totales = "select '' '' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' '' end as دائن,currency as العملة,''h'' as [اسم الفرع],0  as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCamount))  else 0 end as [المقابل دائن] from vewMain where  " + currency_select + AccountsException + date_type + "  group by currency";
				}
				select_report = branchesQuery + select_report + "')";
				totales = branchesQuery + totales + "')";
				dataTable = Requests.getData(select_report);
				Requests.getData(totales);
				if (dataTable.Rows.Count > 0)
				{
					int num = dataTable.Rows.Count;
					for (int i = 0; i < num; i++)
					{
						if (dataTable.Rows[i][0].Equals(" ") && dataTable.Rows[i][1].Equals(" "))
						{
							dataTable.Rows.Remove(dataTable.Rows[i]);
							num--;
							i--;
						}
						else if (dataTable.Rows[i][0].Equals("0") || dataTable.Rows[i][1].Equals("0"))
						{
							dataTable.Rows.Remove(dataTable.Rows[i]);
							num--;
							i--;
						}
					}
					CultureInfo provider = new CultureInfo("en-US");
					for (int j = 0; j < dataTable.Rows.Count; j++)
					{
						if (!dataTable.Rows[j][4].Equals(" "))
						{
							maden += double.Parse(dataTable.Rows[j][4].ToString(), provider);
						}
						if (!dataTable.Rows[j][5].Equals(" "))
						{
							daen += double.Parse(dataTable.Rows[j][5].ToString(), provider);
						}
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][2] = "الاجمالـــــــــي";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = FormatNumber(maden);
					dataTable.Rows[dataTable.Rows.Count - 1][5] = FormatNumber(daen);
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصـــــــيد";
					if (daen - maden > 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
						dataTable.Rows[dataTable.Rows.Count - 1][5] = FormatNumber(daen - maden);
					}
					else if (daen - maden < 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][4] = FormatNumber(-1.0 * (daen - maden));
						dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					}
					else
					{
						dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
						dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					}
					dgv_currency.DataSource = null;
					dgv_currency.DataSource = dataTable;
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], false);
					dgvColumnsResize();
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.DefaultCellStyle.BackColor = Color.White;
					if (dgv_currency.Rows.Count > 2)
					{
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightSkyBlue;
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = Color.Black;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.White;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					}
					else
					{
						dgv_currency.Refresh();
					}
				}
				else if (dataTable.Rows.Count == 0)
				{
					dataTable.Clear();
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][2] = "الاجمالـــــــــي";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "0";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "0";
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصـــــــيد";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					dgv_currency.DataSource = dataTable;
					if (dgv_currency.Rows.Count > 2)
					{
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightSkyBlue;
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = Color.Black;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.White;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message + " in get_totalReport() function");
			}
		}

		public void setAccountsException()
		{
			if (Program.groupUser_id != 1)
			{
				AccountsException = " accountid not in(" + bl.AccountsException + ") and ";
			}
			else
			{
				AccountsException = "";
			}
		}

		private void getByBranches()
		{
			date_type = date_type + hideEradat + users;
			if (chk_showMasrofat.Checked)
			{
				if (cmb_madenDain.SelectedValue.ToString() == "All")
				{
					select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,tt.gropID order by tt.gropID,currency";
					otherAccountsRpt = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountName order by accountName,currency";
					totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + date_type + "   group by currency,tt.gropID order by tt.gropID,currency";
					otherAccountsTotal = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "   group by currency,accountName order by accountName,currency";
				}
				else if (cmb_madenDain.SelectedValue.ToString() == "Maden")
				{
					select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,tt.gropID as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],'''' as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,tt.gropID order by tt.gropID,currency";
					otherAccountsRpt = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountName order by accountName,currency";
					totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,tt.gropID as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCamount))  else 0 end as [المقابل مدين],0 as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,tt.gropID order by tt.gropID,currency";
					otherAccountsTotal = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "   group by currency,accountName order by accountName,currency";
				}
				else if (cmb_madenDain.SelectedValue.ToString() == "dain")
				{
					select_report = "select '''' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الفرع],'''' as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,tt.gropID order by tt.gropID,currency";
					totales = "select '''' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الفرع],0  as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCamount))  else 0 end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,tt.gropID order by tt.gropID,currency";
					otherAccountsRpt = "select '''' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountName order by accountName,currency";
					otherAccountsTotal = "select '''' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "   group by currency,accountName order by accountName,currency";
				}
			}
			else if (!chk_showMasrofat.Checked)
			{
				if (cmb_madenDain.SelectedValue.ToString() == "All")
				{
					select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + "  " + date_type + " and ref<>''حساب الأرباح والخسائر''  group by currency,tt.gropID order by tt.gropID,currency";
					noDetails = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,fathername+''(''+tt.gropID+'')'' as [اسم الفرع]  ,Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + "  " + date_type + " and ref=''حساب الأرباح والخسائر''  group by currency ,tt.gropID,fathername order by fathername,currency";
					totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCamount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCamount))  else 0 end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + "  " + date_type + "  group by currency,tt.gropID order by tt.gropID,currency";
					otherAccountsRpt = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountName order by accountName,currency";
					otherAccountsTotal = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "   group by currency,accountName order by accountName,currency";
				}
				else if (cmb_madenDain.SelectedValue.ToString() == "Maden")
				{
					select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,tt.gropID as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],'''' as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + date_type + " and ref<>''حساب الأرباح والخسائر'' group by currency,tt.gropID order by tt.gropID,currency";
					noDetails = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,fathername+''(''+tt.gropID+'')'' as [اسم الفرع]  ,Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '''' end as [المقابل مدين], '''' as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + firstSelect + " ref=''حساب الأرباح والخسائر'' and " + date_type + "   group by currency ,tt.gropID,fathername order by fathername,currency";
					totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,tt.gropID as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCamount))  else 0 end as [المقابل مدين],0 as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,tt.gropID order by tt.gropID,currency";
					otherAccountsRpt = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountName order by accountName,currency";
					otherAccountsTotal = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "   group by currency,accountName order by accountName,currency";
				}
				else if (cmb_madenDain.SelectedValue.ToString() == "dain")
				{
					select_report = "select '''' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الفرع],'''' as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + date_type + " and ref<>''حساب الأرباح والخسائر''  group by currency,tt.gropID order by tt.gropID,currency";
					noDetails = "select '''' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,fathername+''(''+tt.gropID+'')'' as [اسم الفرع]  ,'''' as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + firstSelect + " ref=''حساب الأرباح والخسائر'' and " + date_type + "   group by currency ,tt.gropID,fathername order by fathername,currency";
					totales = "select '''' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الفرع],0  as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCamount))  else 0 end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,tt.gropID order by tt.gropID,currency";
					otherAccountsRpt = "select '''' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountName order by accountName,currency";
					otherAccountsTotal = "select '''' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,accountName+''(لاتنتمي لاي فرع)'' as [اسم الفرع],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain where accountID not in(" + allBranchesAccounts + ") and " + currency_select + AccountsException + firstSelect + date_type + "   group by currency,accountName order by accountName,currency";
				}
			}
			select_report = branchesQuery + select_report + "')";
			otherAccountsRpt = branchesQuery + otherAccountsRpt + "')";
			otherAccountsTotal = branchesQuery + otherAccountsTotal + "')";
			noDetails = branchesQuery + noDetails + "')";
			totales = branchesQuery + totales + "')";
		}

		public void select_reports()
		{
			try
			{
				totales = "";
				daen = 0.0;
				maden = 0.0;
				double num = 0.0;
				double num2 = 0.0;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				get_showType();
				get_selectCurrency();
				getByBranches();
				dataTable = Requests.getData(select_report);
				dataTable2 = Requests.getData(totales);
				if (!chk_justbranches.Checked)
				{
					dataTable.Merge(Requests.getData(otherAccountsRpt));
					dataTable2.Merge(Requests.getData(otherAccountsTotal));
				}
				dtSort = new DataTable();
				if (dataTable.Rows.Count > 0)
				{
					for (int i = 0; i < dataTable.Columns.Count; i++)
					{
						if (dataTable.Columns[i].ColumnName.Equals("مدين") || dataTable.Columns[i].ColumnName.Equals("دائن") || dataTable.Columns[i].ColumnName.Equals("المقابل مدين") || dataTable.Columns[i].ColumnName.Equals("المقابل دائن"))
						{
							dtSort.Columns.Add(dataTable.Columns[i].ColumnName, totals.GetType());
						}
						else
						{
							dtSort.Columns.Add(dataTable.Columns[i].ColumnName, dataTable.Columns[i].DataType);
						}
					}
					if (!chk_showMasrofat.Checked)
					{
						dataTable3 = Requests.getData(noDetails);
						if (dataTable3.Rows.Count > 0)
						{
							for (int j = 0; j < dataTable3.Rows.Count; j++)
							{
								dataTable.Rows.Add();
								for (int k = 0; k < dataTable.Columns.Count; k++)
								{
									dataTable.Rows[dataTable.Rows.Count - 1][k] = dataTable3.Rows[j][k];
								}
							}
						}
					}
					int count = dataTable.Rows.Count;
					counter = dataTable.Rows.Count;
					for (int l = 0; l < dataTable.Rows.Count; l++)
					{
						if (dataTable.Rows[l][0].Equals("") && dataTable.Rows[l][1].Equals(""))
						{
							dataTable.Rows.Remove(dataTable.Rows[l]);
							l--;
							counter--;
						}
						else if (dataTable.Rows[l][0].Equals("0") && dataTable.Rows[l][1].Equals("0"))
						{
							dataTable.Rows.Remove(dataTable.Rows[l]);
							l--;
							counter--;
						}
					}
					CultureInfo provider = new CultureInfo("en-US");
					for (int m = 0; m < dataTable.Rows.Count; m++)
					{
						dataAcess.Presentation.GridSummaryRows.CopyFlag(dataTable.Rows[m],dtSort.Rows.Add());
						for (int n = 0; n < dataTable.Columns.Count; n++)
						{
							if (dataTable.Columns[n].ColumnName.Equals("مدين") || dataTable.Columns[n].ColumnName.Equals("دائن") || dataTable.Columns[n].ColumnName.Equals("المقابل مدين") || dataTable.Columns[n].ColumnName.Equals("المقابل دائن"))
							{
								if (!dataTable.Rows[m][n].ToString().Equals(""))
								{
									totals = double.Parse(dataTable.Rows[m][n].ToString(), provider);
									dtSort.Rows[m][n] = totals;
								}
							}
							else
							{
								dtSort.Rows[m][n] = dataTable.Rows[m][n];
							}
						}
						if (!dataTable.Rows[m][4].Equals(""))
						{
							maden += double.Parse(dataTable.Rows[m][4].ToString(), provider);
							num += double.Parse(dataTable.Rows[m][0].ToString(), provider);
						}
						if (!dataTable.Rows[m][5].Equals(""))
						{
							daen += double.Parse(dataTable.Rows[m][5].ToString(), provider);
							num2 += double.Parse(dataTable.Rows[m][1].ToString(), provider);
						}
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][3] = "الاجمالـــــــــي";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = FormatNumber(maden);
					dataTable.Rows[dataTable.Rows.Count - 1][5] = FormatNumber(daen);
					dataAcess.Presentation.GridSummaryRows.Mark(dtSort.Rows.Add());
					dtSort.Rows[dtSort.Rows.Count - 1][3] = "الاجمالـــــــــي";
					dtSort.Rows[dtSort.Rows.Count - 1][4] = maden;
					dtSort.Rows[dtSort.Rows.Count - 1][5] = daen;
					if (cmb_currency.SelectedIndex > 0)
					{
						dtSort.Rows[dtSort.Rows.Count - 1][0] = num;
						dtSort.Rows[dtSort.Rows.Count - 1][1] = num2;
						dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(num);
						dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(num2);
					}
					counter++;
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataAcess.Presentation.GridSummaryRows.Mark(dtSort.Rows.Add());
					dtSort.Rows[dtSort.Rows.Count - 1][3] = "الاجمالـــــــــي";
					counter++;
					dataTable.Rows[dataTable.Rows.Count - 1][3] = "الرصـــــــيد";
					if (daen - maden > 0.0)
					{
						dtSort.Rows[dtSort.Rows.Count - 1][4] = 0;
						dtSort.Rows[dtSort.Rows.Count - 1][5] = daen - maden;
						dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
						dataTable.Rows[dataTable.Rows.Count - 1][5] = FormatNumber(daen - maden);
						if (cmb_currency.SelectedIndex > 0)
						{
							dtSort.Rows[dtSort.Rows.Count - 1][0] = 0;
							dtSort.Rows[dtSort.Rows.Count - 1][1] = num2 - num;
							dataTable.Rows[dataTable.Rows.Count - 1][0] = "";
							dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(num2 - num);
						}
					}
					else if (daen - maden < 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][4] = FormatNumber(-1.0 * (daen - maden));
						dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
						dtSort.Rows[dtSort.Rows.Count - 1][5] = 0;
						dtSort.Rows[dtSort.Rows.Count - 1][4] = -1.0 * (daen - maden);
						if (cmb_currency.SelectedIndex > 0)
						{
							dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(-1.0 * (num2 - num));
							dataTable.Rows[dataTable.Rows.Count - 1][1] = "";
							dtSort.Rows[dtSort.Rows.Count - 1][1] = 0;
							dtSort.Rows[dtSort.Rows.Count - 1][0] = -1.0 * (num2 - num);
						}
					}
					else
					{
						dtSort.Rows[dtSort.Rows.Count - 1][5] = 0;
						dtSort.Rows[dtSort.Rows.Count - 1][4] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
						dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					}
					dgv_currency.DataSource = null;
					if (cmb_sorting.Checked)
					{
						dgv_currency.DataSource = dtSort;
					}
					else
					{
						dgv_currency.DataSource = dataTable;
					}
					if (dgv_currency.Rows.Count > 2)
					{
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightSkyBlue;
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = Color.Black;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.White;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					}
					dgv_currency.DefaultCellStyle.BackColor = Color.White;
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], true);
					dgvColumnsResize();
				}
				else
				{
					dataTable.Clear();
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][3] = "الاجمالـــــــــي";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "0";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "0";
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][3] = "الرصـــــــيد";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					dgv_currency.DataSource = dataTable;
					if (dgv_currency.Rows.Count > 2)
					{
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightSkyBlue;
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = Color.Black;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.White;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void getReport()
		{
			try
			{
				CultureInfo cultureInfo = new CultureInfo("ar-EG");
				dtp_selected.Value.ToString("MMM yyyy", cultureInfo);
				statue();
				if (cmb_showType.SelectedValue.ToString().Equals("OneMounth"))
				{
					cmb_statue.Text = cmb_showAccountType.Text + " بـالـ" + cmb_currency.Text + " " + cmb_showType.Text + " (" + dtp_selected.Value.Date.ToString("MMM", culturex) + ")" + dtp_selected.Value.Date.Month + " سنة " + dtp_selected.Value.Date.ToString("yyyy", culturex);
				}
				else if (cmb_showType.SelectedValue.ToString().Equals("Oneyear"))
				{
					cmb_statue.Text = cmb_showAccountType.Text + " بـالـ" + cmb_currency.Text + " " + cmb_showType.Text + " " + dtp_selected.Value.Year;
				}
				if (chk_hideEradat.Checked)
				{
					hideEradat = " and (vewMain.accountNumber not like''3%'' and vewMain.accountNumber not like''4%'') ";
				}
				else
				{
					hideEradat = " ";
				}
				setAccountsException();
				dgv_currency.DefaultCellStyle.BackColor = Color.White;
				if (cmb_showAccountType.SelectedValue.ToString() == "AllAccounts")
				{
					select_reports();
				}
				else if (cmb_showAccountType.SelectedValue.ToString() == "TotalAmount")
				{
					select_TotalReports();
				}
				else if (cmb_showAccountType.SelectedValue.ToString() == "AllbyOneCurrency")
				{
					select_AllbyOneCurrencyReports();
				}
				else if (cmb_showAccountType.SelectedValue.ToString() == "ByAllCurrencies")
				{
					select_ByAllCurrenciesReports();
				}
				dgv_currency.ClearSelection();
			}
			catch
			{
			}
		}

		public void hid()
		{
			if (!Station_System.Properties.Settings.Default.Rpt_hide)
			{
				return;
			}
			for (int i = 0; i < dgv_currency.Columns.Count; i++)
			{
				if (dgv_currency.Columns[i].HeaderText == "المقابل مدين")
				{
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[i], false);
				}
				else if (dgv_currency.Columns[i].HeaderText == "المقابل دائن")
				{
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[i], false);
				}
			}
		}

		private void button8_Click(object sender, EventArgs e)
		{
			firstSelect = "";
			getReport();
			hid();
		}

		public void Doc()
		{
			if (cmb_Doc.SelectedValue.ToString().Equals("AllDocs"))
			{
				docs = "";
			}
			else
			{
				docs = "and docType=''" + cmb_Doc.SelectedValue.ToString() + "''";
			}
		}

		private void cmb_showType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			if (cmb_showType.SelectedValue.ToString() == "between")
			{
				dtp_selected2.Visible = true;
				dtp_selected.Format = DateTimePickerFormat.Custom;
				dtp_selected.CustomFormat = "dd/MM/yyyy";
			}
			else if (cmb_showType.SelectedValue.ToString() == "OneMounth")
			{
				dtp_selected2.Visible = false;
				dtp_selected.Format = DateTimePickerFormat.Custom;
				dtp_selected.CustomFormat = " MM)MMM(yyyy";
			}
			else
			{
				dtp_selected.Format = DateTimePickerFormat.Custom;
				dtp_selected.CustomFormat = "dd/MM/yyyy";
				dtp_selected2.Visible = false;
			}
			statue();
		}

		public void get_selectCurrency()
		{
			try
			{
				if (cmb_currency.SelectedValue.ToString() == "0")
				{
					currency_select = "";
				}
				else if (cmb_currency.SelectedValue.ToString() == "77528")
				{
					currency_select = " currencyid<5 and ";
				}
				else if (cmb_currency.SelectedValue.ToString() == "775289")
				{
					currency_select = " currencyid>4 and ";
				}
				else
				{
					currency_select = " currencyid=" + cmb_currency.SelectedValue.ToString() + " and ";
				}
			}
			catch
			{
			}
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

		public void get_OneShowType()
		{
			try
			{
				if (cmb_OneShowType.SelectedValue.ToString() == "toDay")
				{
					date_type = "thed<=''" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "''";
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "OneDay")
				{
					date_type = "thed=''" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "''";
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "between")
				{
					dtp_selected2.Visible = true;
					date_type = "thed between ''" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "'' and ''" + dtp_OneSelected2.Value.Date.ToString("M/d/yyyy") + "''";
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "OneMounth")
				{
					date_type = " month(thed)=''" + dtp_OneSelected.Value.Date.Month + "''";
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "Oneyear")
				{
					date_type = "year(thed)=''" + dtp_OneSelected.Value.Date.Year + "''";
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
				date_type = "";
				if (cmb_showType.SelectedValue.ToString() == "toDay")
				{
					date_type = " thed<=''" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'' ";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneDay")
				{
					date_type = " thed=''" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'' ";
				}
				else if (cmb_showType.SelectedValue.ToString() == "between")
				{
					dtp_selected2.Visible = true;
					date_type = " thed between ''" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'' and ''" + dtp_selected2.Value.Date.ToString("M/d/yyyy") + "'' ";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneMounth")
				{
					date_type = " month(thed)=''" + dtp_selected.Value.Date.Month + "'' ";
				}
				else if (cmb_showType.SelectedValue.ToString() == "Oneyear")
				{
					date_type = " year(thed)=''" + dtp_selected.Value.Date.Year + "'' ";
				}
			}
			catch
			{
			}
		}

		private void cmb_showType_SelectedValueChanged(object sender, EventArgs e)
		{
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

		private void cmb_showAccountType_SelectedValueChanged(object sender, EventArgs e)
		{
			statue();
			if (cmb_showAccountType.SelectedValue.ToString() == "AllAccounts" || cmb_showAccountType.SelectedValue.ToString() == "ByAllCurrencies")
			{
				chk_showMasrofat.Visible = true;
			}
			else
			{
				chk_showMasrofat.Visible = false;
			}
			if (cmb_showAccountType.SelectedValue.ToString() == "ByAllCurrencies")
			{
				cmb_currency.SelectedIndex = 0;
				cmb_madenDain.SelectedIndex = 0;
				cmb_currency.Enabled = false;
				cmb_madenDain.Enabled = false;
			}
			else
			{
				cmb_currency.Enabled = true;
				cmb_madenDain.Enabled = true;
			}
		}

		private void cmb_currency_SelectedValueChanged(object sender, EventArgs e)
		{
			statue();
		}

		private void cmb_accounts_TextChanged_1(object sender, EventArgs e)
		{
		}

		private void cmb_OneShowType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_OneCurrency_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmb_OneShowType_SelectedValueChanged(object sender, EventArgs e)
		{
			if (cmb_OneShowType.SelectedValue.ToString() == "between")
			{
				dtp_selected2.Visible = true;
			}
			else
			{
				dtp_selected2.Visible = false;
			}
		}

		private void superTabItem2_Click(object sender, EventArgs e)
		{
			getUsers2();
			try
			{
			}
			catch
			{
			}
		}

		private void superTabItem1_Click(object sender, EventArgs e)
		{
			statue();
		}

		private void cmb_OneCurrency_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (cmb_OneCurrency.SelectedValue.ToString() == "0")
				{
					cmb_OneShowType.Enabled = false;
					cmb_OneShowType.Text = "حتى يوم";
					cmb_OneShowType.SelectedValue = "toDay";
				}
				else
				{
					cmb_OneShowType.Enabled = true;
				}
				if (cmb_OneCurrency.SelectedValue.ToString() != "0" && cmb_OneCurrency.SelectedValue.ToString() != "10")
				{
					chk_bydetails_CheckedChanged(sender, e);
					cmb_NoPrevAmount_CheckedChanged(sender, e);
				}
				else
				{
					cmb_NoPrevAmount_CheckedChanged(sender, e);
					chk_bydetails_CheckedChanged(sender, e);
				}
			}
			catch
			{
			}
		}

		private void lb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_OneShowType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			if (cmb_OneShowType.SelectedValue.ToString() == "between")
			{
				dtp_OneSelected2.Visible = true;
				dtp_OneSelected.Format = DateTimePickerFormat.Custom;
				dtp_OneSelected.CustomFormat = "dd/MM/yyyy";
			}
			else if (cmb_OneShowType.SelectedValue.ToString() == "OneMounth")
			{
				dtp_OneSelected.Format = DateTimePickerFormat.Custom;
				dtp_OneSelected.CustomFormat = " MM)MMM(yyyy";
			}
			else
			{
				dtp_OneSelected2.Visible = false;
				dtp_OneSelected.Format = DateTimePickerFormat.Custom;
				dtp_OneSelected.CustomFormat = "dd/MM/yyyy";
			}
		}

		private void cmb_doc_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_KeyDown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
		}

		private void cmb_showAccountType_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				firstSelect = "";
				getReport();
			}
		}

		private void lb_accounts_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		private void chk_bydetails_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void dgv_currency_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Space && e.KeyCode != Keys.D)
			{
				if ((e.KeyCode == Keys.Control) | (e.KeyCode == Keys.S))
				{
					getsm();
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

		private void cmb_NoPrevAmount_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_Leave(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_Enter(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.LightSkyBlue;
		}

		private void cmb_accounts_Enter_1(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.LightSkyBlue;
		}

		private void cmb_OneCurrency_Leave(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.White;
		}

		private void lb_accounts_Enter(object sender, EventArgs e)
		{
			((ListBox)sender).BackColor = Color.LightSkyBlue;
		}

		private void lb_accounts_Leave(object sender, EventArgs e)
		{
			((ListBox)sender).BackColor = Color.White;
		}

		private void lb_accounts_KeyDown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
		}

		private void cmb_accounts_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		private void txt_from_acco_number_TextChanged(object sender, EventArgs e)
		{
		}

		public void insert_Conf()
		{
			try
			{
				CultureInfo provider = new CultureInfo("en-US");
				double num = double.Parse(Confamount, provider);
				result = Program.dal.ExecuteCommandCustom("insert into tblConforming values(''" + entryID + "'',''" + accountid + "'',''" + num + "'',''" + Currencyid + "'',''" + dgv_currency.CurrentRow.Cells[3].Value.ToString() + "'' ,''" + DateTime.Now.ToString("M/d/yyyy") + "'',''" + Program.Confi_notes + "''," + clsSettings.userID + ",''" + DateTime.Now.ToString() + "'' )");
				if (result.Equals("1"))
				{
					Program.Confi_notes = "";
					Program.NotesDone = 0;
					dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.LightGreen;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btn_Confi_Click(object sender, EventArgs e)
		{
		}

		private void button3_Click_1(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (dgv_currency.Rows.Count > 1)
			{
				printSelectedONE(0);
			}
		}

		private void dtp_OneSelected_ValueChanged(object sender, EventArgs e)
		{
			_ = cmb_OneShowType.Text == "خلال شهر";
		}

		private void dtp_OneSelected2_ValueChanged(object sender, EventArgs e)
		{
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
			if (cmb_showType.Text == "خلال شهر")
			{
				cmb_statue.Text = cmb_showAccountType.Text + " بـالـ" + cmb_currency.Text + " " + cmb_showType.Text + " (" + dtp_selected.Value.Date.ToString("MMM", culturex) + ")" + dtp_selected.Value.Date.Month + " سنة " + dtp_selected.Value.Date.ToString("yyyy", culturex);
			}
			else
			{
				statue();
			}
		}

		private void dtp_selected2_ValueChanged(object sender, EventArgs e)
		{
			statue();
		}

		private void frm_BranchesAccountingReport_Shown(object sender, EventArgs e)
		{
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			dtp_OneSelected2.Format = DateTimePickerFormat.Custom;
			dtp_OneSelected2.CustomFormat = "dd/MM/yyyy";
			dtp_OneSelected.Format = DateTimePickerFormat.Custom;
			dtp_OneSelected.CustomFormat = "dd/MM/yyyy";
			get_accounts2();
			get_accounts();
			Conf = "no";
			firstSelect = " accountid=99999 and ";
			dgv_currency.ClearSelection();
			if (clsSettings.userGroupName.Contains("مدراء النظام"))
			{
				cmb_branch.Enabled = true;
				cmb_branch2.Enabled = true;
			}
			else
			{
				cmb_branch.Text = clsSettings.userGroupName;
				cmb_branch.Enabled = false;
				cmb_branch2.Text = clsSettings.userGroupName;
				cmb_branch2.Enabled = false;
			}
			getbranchesQuery();
			getReport();
			hid();
			getUsers();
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
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				if (cmb_showAccountType.SelectedValue.ToString() == "AllAccounts" || cmb_showAccountType.SelectedValue.ToString() == "TotalAmount")
				{
					for (int j = 0; j < num3; j++)
					{
						int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
						Cls_AccountReports item = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index].Cells["مدين"].Value.ToString(),
							daen = dgv_currency.Rows[index].Cells["دائن"].Value.ToString(),
							currency = dgv_currency.Rows[index].Cells["العملة"].Value.ToString(),
							accountname = dgv_currency.Rows[index].Cells["اسم الفرع"].Value.ToString(),
							notes = dgv_currency.Rows[index].Cells["المقابل مدين"].Value.ToString(),
							date = dgv_currency.Rows[index].Cells["المقابل دائن"].Value.ToString(),
							username = clsSettings.userName,
							time = DateTime.Now.ToString("T"),
							type = cmb_statue.Text,
							ExchangeNameA = Program.dal.ExchangeNameA,
							ExchangeNameE = Program.dal.ExchangeNameE,
							AddressA = Program.dal.AddressA,
							AddressE = Program.dal.AddressE,
							Tell = Program.dal.Tell
						};
						list.Add(item);
					}
					if (cmb_showAccountType.SelectedValue.ToString() == "TotalAmount")
					{
						frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AccountReportByTotal.rdlc";
					}
					else
					{
						frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllAccountReport.rdlc";
					}
				}
				else if (cmb_showAccountType.SelectedValue.ToString() == "AllbyOneCurrency")
				{
					for (int k = 0; k < num3; k++)
					{
						int index2 = ((cellCount <= 0 || type <= 0) ? k : Convert.ToInt32(listBox.Items[k]));
						Cls_AccountReports item2 = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index2].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[index2].Cells[1].Value.ToString(),
							currency = "يمني",
							accountname = dgv_currency.Rows[index2].Cells[2].Value.ToString(),
							notes = dgv_currency.Rows[index2].Cells[0].Value.ToString(),
							date = dgv_currency.Rows[index2].Cells[1].Value.ToString(),
							username = clsSettings.userName,
							time = DateTime.Now.ToString("dd/MM/yyyy"),
							type = cmb_statue.Text,
							ExchangeNameA = Program.dal.ExchangeNameA,
							ExchangeNameE = Program.dal.ExchangeNameE,
							AddressA = Program.dal.AddressA,
							AddressE = Program.dal.AddressE,
							Tell = Program.dal.Tell
						};
						list.Add(item2);
					}
					frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllAccountReport.rdlc";
				}
				else if (cmb_showAccountType.SelectedValue.ToString() == "ByAllCurrencies")
				{
					for (int l = 0; l < num3; l++)
					{
						int index3 = ((cellCount <= 0 || type <= 0) ? l : Convert.ToInt32(listBox.Items[l]));
						Cls_AccountReports item3 = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index3].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[index3].Cells[1].Value.ToString(),
							total = dgv_currency.Rows[index3].Cells[2].Value.ToString(),
							statue = dgv_currency.Rows[index3].Cells[3].Value.ToString(),
							currency = dgv_currency.Rows[index3].Cells[4].Value.ToString(),
							notes = dgv_currency.Rows[index3].Cells[5].Value.ToString(),
							accountname = dgv_currency.Rows[index3].Cells[6].Value.ToString(),
							username = clsSettings.userName,
							time = DateTime.Now.ToString("dd/MM/yyyy"),
							type = cmb_statue.Text,
							ExchangeNameA = Program.dal.ExchangeNameA,
							ExchangeNameE = Program.dal.ExchangeNameE,
							AddressA = Program.dal.AddressA,
							AddressE = Program.dal.AddressE,
							Tell = Program.dal.Tell
						};
						list.Add(item3);
					}
					frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllAccountByAllCurrencyReport.rdlc";
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void printSelectedONE(int type)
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
				if (cmb_OneCurrency.SelectedValue.ToString() == "10")
				{
					for (int j = 0; j < num3; j++)
					{
						int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
						Cls_AccountReports item = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[index].Cells[1].Value.ToString(),
							currency = dgv_currency.Rows[index].Cells[2].Value.ToString(),
							notes = dgv_currency.Rows[index].Cells[6].Value.ToString(),
							accountname = dgv_currency.Rows[index].Cells[4].Value.ToString(),
							date = dgv_currency.Rows[index].Cells[3].Value.ToString(),
							username = clsSettings.userName,
							time = DateTime.Now.ToString("dd/MM/yyyy"),
							type = cmb_statue.Text,
							ExchangeNameA = Program.dal.ExchangeNameA,
							ExchangeNameE = Program.dal.ExchangeNameE,
							AddressA = Program.dal.AddressA,
							AddressE = Program.dal.AddressE,
							Tell = Program.dal.Tell
						};
						list.Add(item);
					}
				}
				else if (cmb_OneCurrency.SelectedValue.ToString() == "0")
				{
					for (int k = 0; k < num3; k++)
					{
						int index2 = ((cellCount <= 0 || type <= 0) ? k : Convert.ToInt32(listBox.Items[k]));
						Cls_AccountReports item2 = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index2].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[index2].Cells[1].Value.ToString(),
							currency = dgv_currency.Rows[index2].Cells[2].Value.ToString(),
							accountname = dgv_currency.Rows[index2].Cells[3].Value.ToString(),
							notes = dgv_currency.Rows[index2].Cells[4].Value.ToString(),
							date = dgv_currency.Rows[index2].Cells[5].Value.ToString(),
							username = clsSettings.userName,
							time = DateTime.Now.ToString("dd/MM/yyyy"),
							type = cmb_statue.Text,
							ExchangeNameA = Program.dal.ExchangeNameA,
							ExchangeNameE = Program.dal.ExchangeNameE,
							AddressA = Program.dal.AddressA,
							AddressE = Program.dal.AddressE,
							Tell = Program.dal.Tell
						};
						list.Add(item2);
					}
				}
				else
				{
					for (int l = 0; l < num3; l++)
					{
						int index3 = ((cellCount <= 0 || type <= 0) ? l : Convert.ToInt32(listBox.Items[l]));
						Cls_AccountReports item3 = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index3].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[index3].Cells[1].Value.ToString(),
							total = dgv_currency.Rows[index3].Cells[2].Value.ToString(),
							statue = dgv_currency.Rows[index3].Cells[3].Value.ToString(),
							currency = dgv_currency.Rows[index3].Cells[4].Value.ToString(),
							notes = dgv_currency.Rows[index3].Cells[8].Value.ToString(),
							accountname = dgv_currency.Rows[index3].Cells[6].Value.ToString(),
							date = dgv_currency.Rows[index3].Cells[5].Value.ToString(),
							username = clsSettings.userName,
							time = DateTime.Now.ToString("dd/MM/yyyy"),
							type = cmb_statue.Text,
							ExchangeNameA = Program.dal.ExchangeNameA,
							ExchangeNameE = Program.dal.ExchangeNameE,
							AddressA = Program.dal.AddressA,
							AddressE = Program.dal.AddressE,
							Tell = Program.dal.Tell
						};
						list.Add(item3);
					}
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				if (cmb_OneCurrency.SelectedValue.ToString() == "0")
				{
					frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AccountReportByTotal.rdlc";
				}
				else
				{
					frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AccountReportNotDetails.rdlc";
				}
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
				return;
			}
			dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_currency.Rows.Count > 1)
			{
				printSelected(0);
			}
		}

		private void lb_accounts_Click(object sender, EventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		private void cmb_accounts_Enter_2(object sender, EventArgs e)
		{
		}

		private void cmb_RptType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmb_RptType.SelectedIndex == 2 || cmb_RptType.SelectedIndex == 3)
			{
				cmb_Doc.SelectedIndex = 0;
				cmb_Doc.Enabled = false;
				cmb_OneShowType.SelectedIndex = 0;
				cmb_OneShowType.Enabled = false;
				dtp_OneSelected.Enabled = false;
			}
			else
			{
				cmb_OneShowType.Enabled = true;
				dtp_OneSelected.Enabled = true;
				cmb_Doc.SelectedIndex = 0;
				cmb_Doc.Enabled = false;
			}
		}

		private void cmb_products_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_Leave_1(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_Enter_3(object sender, EventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			textBox.BackColor = Color.LightSkyBlue;
			textBox.SelectAll();
			accountid = "0";
		}

		private void cmb_accounts_KeyDown_2(object sender, KeyEventArgs e)
		{
			if ((e.KeyCode == Keys.Return || e.KeyCode == Keys.Down) && e.KeyCode == Keys.Down)
			{
				SendKeys.Send("{Enter}");
			}
		}

		private void cmb_accounts_Click(object sender, EventArgs e)
		{
		}

		private void button9_Click(object sender, EventArgs e)
		{
			selectdoctype = "0";
			selectdocid = "0";
			if (dgv_currency.GetCellCount(DataGridViewElementStates.Selected) > 0 && !dgv_currency.CurrentRow.Index.Equals(dgv_currency.Rows.Count - 1))
			{
				try
				{
					if (cmb_OneCurrency.SelectedValue.ToString() == "10")
					{
						selectdoctype = dgv_currency.CurrentRow.Cells[4].Value.ToString();
						selectdocid = dgv_currency.CurrentRow.Cells[5].Value.ToString();
					}
					else if (cmb_OneCurrency.SelectedValue.ToString() == "0")
					{
						selectdoctype = "0";
						selectdocid = "0";
					}
					else
					{
						selectdoctype = dgv_currency.CurrentRow.Cells[6].Value.ToString();
						selectdocid = dgv_currency.CurrentRow.Cells[7].Value.ToString();
					}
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
				}
			}
			else
			{
				selectdoctype = "0";
				selectdocid = "0";
			}
		}

		private void frm_BranchesAccountingReport_Activated(object sender, EventArgs e)
		{
		}

		private void cmb_products_SelectedValueChanged(object sender, EventArgs e)
		{
			DataRow[] array = ((cmb_products.SelectedIndex > 0) ? dtCategories.Select("fatherID in('0','" + cmb_products.SelectedValue.ToString() + "')") : ((cmb_products.SelectedIndex != 0) ? dtCategories.Select("fatherID='0'") : dtCategories.Select()));
			if (array.Length != 0)
			{
				cmb_categores.DataSource = array.CopyToDataTable();
				cmb_categores.DisplayMember = "productName";
				cmb_categores.ValueMember = "id";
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

		private void cmb_sorting_CheckedChanged(object sender, EventArgs e)
		{
			if (cmb_sorting.Checked)
			{
				cmb_sorting.TextColor = Color.Black;
			}
			else if (!cmb_sorting.Checked)
			{
				cmb_sorting.TextColor = Color.DarkGray;
			}
		}

		private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
		{
		}

		private void dgv_currency_Sorted(object sender, EventArgs e)
		{
		}

		private void dgv_currency_ColumnSortModeChanged(object sender, DataGridViewColumnEventArgs e)
		{
		}

		private void dgv_currency_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
		{
		}

		private void lb_accounts_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmb_branch2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmb_branch2.SelectedIndex > 0)
			{
				getUsers2();
				getAcclountsList();
			}
			else if (cmb_branch2.SelectedIndex == 0)
			{
				DataRow[] array = dtaccounts.Select();
				if (array.Length != 0)
				{
					cmb_accounts.DataSource = array.CopyToDataTable();
					cmb_accounts.DisplayMember = "accountName";
					cmb_accounts.ValueMember = "id";
				}
			}
		}

		private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
		{
			getUsers();
		}

		private void lb_accounts_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		private void dtp_selected2_Enter(object sender, EventArgs e)
		{
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
		}

		private void dtp_OneSelected2_Enter(object sender, EventArgs e)
		{
			dtp_OneSelected2.Format = DateTimePickerFormat.Custom;
			dtp_OneSelected2.CustomFormat = "dd/MM/yyyy";
		}

		private void lb_accounts_DoubleClick(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_DoubleClick(object sender, EventArgs e)
		{
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_BranchesAccountingReport));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.cmb_statue = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.superTabControl1 = new DevComponents.DotNetBar.SuperTabControl();
			this.superTabControlPanel1 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label16 = new System.Windows.Forms.Label();
			this.dtp_selected2 = new System.Windows.Forms.DateTimePicker();
			this.button6 = new System.Windows.Forms.Button();
			this.chk_justbranches = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button8 = new System.Windows.Forms.Button();
			this.cmb_showAccountType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button7 = new System.Windows.Forms.Button();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button2 = new System.Windows.Forms.Button();
			this.cmb_AccountsType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label3 = new System.Windows.Forms.Label();
			this.cmb_madenDain = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label1 = new System.Windows.Forms.Label();
			this.chk_hideEradat = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.chk_showMasrofat = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.superTabItem1 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControlPanel2 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.cmb_RptType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_accounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_branch2 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_OneCurrency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button1 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.dtp_OneSelected2 = new System.Windows.Forms.DateTimePicker();
			this.cmb_OneShowType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_categores = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_products = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_ears = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_Doc = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dtp_OneSelected = new System.Windows.Forms.DateTimePicker();
			this.superTabItem2 = new DevComponents.DotNetBar.SuperTabItem();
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
			this.cmb_sorting = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).BeginInit();
			this.superTabControl1.SuspendLayout();
			this.superTabControlPanel1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.superTabControlPanel2.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.m.SuspendLayout();
			this.groupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.cmb_statue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_statue.Enabled = false;
			this.cmb_statue.Font = new System.Drawing.Font("Tahoma", 9f);
			this.cmb_statue.FormattingEnabled = true;
			this.cmb_statue.Location = new System.Drawing.Point(16, 61);
			this.cmb_statue.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_statue.Name = "cmb_statue";
			this.cmb_statue.Size = new System.Drawing.Size(845, 26);
			this.cmb_statue.TabIndex = 252;
			this.superTabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.superTabControl1.ControlBox.CloseBox.Name = "";
			this.superTabControl1.ControlBox.MenuBox.Name = "";
			this.superTabControl1.ControlBox.Name = "";
			this.superTabControl1.ControlBox.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[2]
			{
				this.superTabControl1.ControlBox.CloseBox,
				this.superTabControl1.ControlBox.MenuBox
			});
			this.superTabControl1.Controls.Add(this.superTabControlPanel2);
			this.superTabControl1.Controls.Add(this.superTabControlPanel1);
			this.superTabControl1.Location = new System.Drawing.Point(16, 90);
			this.superTabControl1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.superTabControl1.Name = "superTabControl1";
			this.superTabControl1.ReorderTabsEnabled = true;
			this.superTabControl1.SelectedTabFont = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.superTabControl1.SelectedTabIndex = 0;
			this.superTabControl1.Size = new System.Drawing.Size(845, 210);
			this.superTabControl1.TabFont = new System.Drawing.Font("Tahoma", 8f);
			this.superTabControl1.TabIndex = 248;
			this.superTabControl1.Tabs.AddRange(new DevComponents.DotNetBar.BaseItem[2] { this.superTabItem1, this.superTabItem2 });
			this.superTabControl1.Text = "superTabControl1";
			this.superTabControl1.TextAlignment = DevComponents.DotNetBar.eItemAlignment.Far;
			this.superTabControlPanel1.Controls.Add(this.groupBox1);
			this.superTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel1.Location = new System.Drawing.Point(0, 30);
			this.superTabControlPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.superTabControlPanel1.Name = "superTabControlPanel1";
			this.superTabControlPanel1.Size = new System.Drawing.Size(845, 180);
			this.superTabControlPanel1.TabIndex = 1;
			this.superTabControlPanel1.TabItem = this.superTabItem1;
			this.groupBox1.BackColor = Station_System.Properties.Settings.Default.backColor;
			this.groupBox1.Controls.Add(this.cmb_branch);
			this.groupBox1.Controls.Add(this.label16);
			this.groupBox1.Controls.Add(this.dtp_selected2);
			this.groupBox1.Controls.Add(this.button6);
			this.groupBox1.Controls.Add(this.chk_justbranches);
			this.groupBox1.Controls.Add(this.cmb_currency);
			this.groupBox1.Controls.Add(this.button8);
			this.groupBox1.Controls.Add(this.cmb_showAccountType);
			this.groupBox1.Controls.Add(this.button7);
			this.groupBox1.Controls.Add(this.cmb_showType);
			this.groupBox1.Controls.Add(this.button2);
			this.groupBox1.Controls.Add(this.cmb_AccountsType);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.cmb_madenDain);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.chk_hideEradat);
			this.groupBox1.Controls.Add(this.chk_showMasrofat);
			this.groupBox1.Controls.Add(this.dtp_selected);
			this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox1.Location = new System.Drawing.Point(0, 0);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(845, 180);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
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
			this.cmb_branch.Location = new System.Drawing.Point(586, 38);
			this.cmb_branch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch.Size = new System.Drawing.Size(244, 25);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1016;
			this.cmb_branch.SelectedIndexChanged += new System.EventHandler(cmb_branch_SelectedIndexChanged);
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = System.Drawing.Color.Black;
			this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label16.Location = new System.Drawing.Point(762, 14);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(68, 17);
			this.label16.TabIndex = 1017;
			this.label16.Text = "الفــــــــرع";
			this.dtp_selected2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected2.Location = new System.Drawing.Point(14, 95);
			this.dtp_selected2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.dtp_selected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected2.Name = "dtp_selected2";
			this.dtp_selected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected2.Size = new System.Drawing.Size(213, 24);
			this.dtp_selected2.TabIndex = 1015;
			this.dtp_selected2.Visible = false;
			this.dtp_selected2.ValueChanged += new System.EventHandler(dtp_selected2_ValueChanged);
			this.dtp_selected2.Enter += new System.EventHandler(dtp_selected2_Enter);
			this.dtp_selected2.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button6.Image = (System.Drawing.Image)resources.GetObject("button6.Image");
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(605, 133);
			this.button6.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(114, 39);
			this.button6.TabIndex = 77;
			this.button6.Text = "طباعة الكل";
			this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(button6_Click);
			this.chk_justbranches.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_justbranches.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_justbranches.Location = new System.Drawing.Point(76, 97);
			this.chk_justbranches.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.chk_justbranches.Name = "chk_justbranches";
			this.chk_justbranches.Size = new System.Drawing.Size(299, 29);
			this.chk_justbranches.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_justbranches.TabIndex = 1013;
			this.chk_justbranches.Text = "اخفاء الحسابات التي لاتنتمي للفروع";
			this.chk_justbranches.TextColor = System.Drawing.Color.Gray;
			this.chk_justbranches.CheckedChanged += new System.EventHandler(checkBoxX1_CheckedChanged);
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmb_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency.FocusHighlightEnabled = true;
			this.cmb_currency.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 19;
			this.cmb_currency.Location = new System.Drawing.Point(14, 35);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.Size = new System.Drawing.Size(213, 25);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 1014;
			this.cmb_currency.SelectedIndexChanged += new System.EventHandler(cmb_AccountsType_SelectedIndexChanged_1);
			this.cmb_currency.SelectedValueChanged += new System.EventHandler(cmb_currency_SelectedValueChanged);
			this.cmb_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button8.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button8.Image = Station_System.Properties.Resources.Sync1;
			this.button8.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button8.Location = new System.Drawing.Point(723, 133);
			this.button8.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(114, 39);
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
			this.cmb_showAccountType.ItemHeight = 22;
			this.cmb_showAccountType.Location = new System.Drawing.Point(244, 35);
			this.cmb_showAccountType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_showAccountType.Name = "cmb_showAccountType";
			this.cmb_showAccountType.PopupCloseButtonVisible = false;
			this.cmb_showAccountType.PreservePopupSize = false;
			this.cmb_showAccountType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_showAccountType.Size = new System.Drawing.Size(321, 28);
			this.cmb_showAccountType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_showAccountType.TabIndex = 1014;
			this.cmb_showAccountType.SelectedIndexChanged += new System.EventHandler(cmb_AccountsType_SelectedIndexChanged_1);
			this.cmb_showAccountType.SelectedValueChanged += new System.EventHandler(cmb_showAccountType_SelectedValueChanged);
			this.cmb_showAccountType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button7.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button7.Image = (System.Drawing.Image)resources.GetObject("button7.Image");
			this.button7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button7.Location = new System.Drawing.Point(488, 133);
			this.button7.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(114, 39);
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
			this.cmb_showType.ItemHeight = 19;
			this.cmb_showType.Location = new System.Drawing.Point(244, 66);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(130, 25);
			this.cmb_showType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_showType.TabIndex = 1014;
			this.cmb_showType.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged_1);
			this.cmb_showType.SelectedValueChanged += new System.EventHandler(cmb_showType_SelectedValueChanged);
			this.cmb_showType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button2.Image = Station_System.Properties.Resources.Exit;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(370, 133);
			this.button2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(114, 39);
			this.button2.TabIndex = 553;
			this.button2.Text = "خـــروج";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.cmb_AccountsType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_AccountsType.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmb_AccountsType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_AccountsType.FocusHighlightEnabled = true;
			this.cmb_AccountsType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_AccountsType.FormattingEnabled = true;
			this.cmb_AccountsType.ItemHeight = 19;
			this.cmb_AccountsType.Location = new System.Drawing.Point(377, 66);
			this.cmb_AccountsType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_AccountsType.Name = "cmb_AccountsType";
			this.cmb_AccountsType.Size = new System.Drawing.Size(188, 25);
			this.cmb_AccountsType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_AccountsType.TabIndex = 1014;
			this.cmb_AccountsType.SelectedValueChanged += new System.EventHandler(cmb_AccountsType_SelectedValueChanged_1);
			this.cmb_AccountsType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = System.Drawing.Color.Black;
			this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label3.Location = new System.Drawing.Point(183, 14);
			this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(44, 17);
			this.label3.TabIndex = 212;
			this.label3.Text = "العملة";
			this.cmb_madenDain.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_madenDain.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_madenDain.FocusHighlightEnabled = true;
			this.cmb_madenDain.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_madenDain.ItemHeight = 19;
			this.cmb_madenDain.Location = new System.Drawing.Point(689, 66);
			this.cmb_madenDain.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_madenDain.Name = "cmb_madenDain";
			this.cmb_madenDain.Size = new System.Drawing.Size(141, 25);
			this.cmb_madenDain.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_madenDain.TabIndex = 1014;
			this.cmb_madenDain.SelectedIndexChanged += new System.EventHandler(cmb_AccountsType_SelectedIndexChanged_1);
			this.cmb_madenDain.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(433, 14);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(132, 17);
			this.label1.TabIndex = 1011;
			this.label1.Text = "نـــــــــــــــوع الكشف";
			this.chk_hideEradat.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_hideEradat.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_hideEradat.Location = new System.Drawing.Point(377, 98);
			this.chk_hideEradat.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.chk_hideEradat.Name = "chk_hideEradat";
			this.chk_hideEradat.Size = new System.Drawing.Size(186, 29);
			this.chk_hideEradat.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_hideEradat.TabIndex = 1013;
			this.chk_hideEradat.Text = "اخفاء المصروفات والايرادات";
			this.chk_hideEradat.TextColor = System.Drawing.Color.Gray;
			this.chk_hideEradat.CheckedChanged += new System.EventHandler(checkBoxX1_CheckedChanged);
			this.chk_showMasrofat.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_showMasrofat.Checked = true;
			this.chk_showMasrofat.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chk_showMasrofat.CheckValue = "Y";
			this.chk_showMasrofat.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_showMasrofat.Location = new System.Drawing.Point(547, 96);
			this.chk_showMasrofat.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.chk_showMasrofat.Name = "chk_showMasrofat";
			this.chk_showMasrofat.Size = new System.Drawing.Size(284, 29);
			this.chk_showMasrofat.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_showMasrofat.TabIndex = 1013;
			this.chk_showMasrofat.Text = " عرض تفاصيل المصروفات والايرادات والفوارق \r\n";
			this.chk_showMasrofat.TextColor = System.Drawing.Color.Gray;
			this.chk_showMasrofat.CheckedChanged += new System.EventHandler(checkBoxX1_CheckedChanged);
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected.Location = new System.Drawing.Point(14, 66);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(213, 24);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.ValueChanged += new System.EventHandler(dtp_selected_ValueChanged);
			this.dtp_selected.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.superTabItem1.AttachedControl = this.superTabControlPanel1;
			this.superTabItem1.GlobalItem = false;
			this.superTabItem1.Name = "superTabItem1";
			this.superTabItem1.Text = "كافة حسابات الفروع";
			this.superTabItem1.Click += new System.EventHandler(superTabItem1_Click);
			this.superTabControlPanel2.Controls.Add(this.groupBox2);
			this.superTabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel2.Location = new System.Drawing.Point(0, 30);
			this.superTabControlPanel2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.superTabControlPanel2.Name = "superTabControlPanel2";
			this.superTabControlPanel2.Size = new System.Drawing.Size(845, 180);
			this.superTabControlPanel2.TabIndex = 0;
			this.superTabControlPanel2.TabItem = this.superTabItem2;
			this.groupBox2.BackColor = Station_System.Properties.Settings.Default.backColor;
			this.groupBox2.Controls.Add(this.cmb_RptType);
			this.groupBox2.Controls.Add(this.cmb_accounts);
			this.groupBox2.Controls.Add(this.cmb_branch2);
			this.groupBox2.Controls.Add(this.cmb_OneCurrency);
			this.groupBox2.Controls.Add(this.button1);
			this.groupBox2.Controls.Add(this.button4);
			this.groupBox2.Controls.Add(this.button3);
			this.groupBox2.Controls.Add(this.button5);
			this.groupBox2.Controls.Add(this.dtp_OneSelected2);
			this.groupBox2.Controls.Add(this.cmb_OneShowType);
			this.groupBox2.Controls.Add(this.cmb_categores);
			this.groupBox2.Controls.Add(this.cmb_products);
			this.groupBox2.Controls.Add(this.cmb_ears);
			this.groupBox2.Controls.Add(this.cmb_Doc);
			this.groupBox2.Controls.Add(this.dtp_OneSelected);
			this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox2.Location = new System.Drawing.Point(0, 0);
			this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Size = new System.Drawing.Size(845, 180);
			this.groupBox2.TabIndex = 0;
			this.groupBox2.TabStop = false;
			this.cmb_RptType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_RptType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_RptType.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_RptType.DisplayMember = "Text";
			this.cmb_RptType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_RptType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_RptType.FocusHighlightEnabled = true;
			this.cmb_RptType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_RptType.ForeColor = System.Drawing.Color.Black;
			this.cmb_RptType.FormattingEnabled = true;
			this.cmb_RptType.ItemHeight = 19;
			this.cmb_RptType.Location = new System.Drawing.Point(665, 30);
			this.cmb_RptType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_RptType.Name = "cmb_RptType";
			this.cmb_RptType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_RptType.Size = new System.Drawing.Size(170, 25);
			this.cmb_RptType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_RptType.TabIndex = 1026;
			this.cmb_RptType.SelectedIndexChanged += new System.EventHandler(cmb_RptType_SelectedIndexChanged);
			this.cmb_accounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_accounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_accounts.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_accounts.DisplayMember = "Text";
			this.cmb_accounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_accounts.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_accounts.FocusHighlightEnabled = true;
			this.cmb_accounts.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_accounts.ForeColor = System.Drawing.Color.Black;
			this.cmb_accounts.FormattingEnabled = true;
			this.cmb_accounts.ItemHeight = 19;
			this.cmb_accounts.Location = new System.Drawing.Point(68, 30);
			this.cmb_accounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_accounts.Name = "cmb_accounts";
			this.cmb_accounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_accounts.Size = new System.Drawing.Size(168, 25);
			this.cmb_accounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_accounts.TabIndex = 1026;
			this.cmb_branch2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_branch2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_branch2.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_branch2.DisplayMember = "Text";
			this.cmb_branch2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_branch2.Enabled = false;
			this.cmb_branch2.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_branch2.FocusHighlightEnabled = true;
			this.cmb_branch2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_branch2.ForeColor = System.Drawing.Color.Black;
			this.cmb_branch2.FormattingEnabled = true;
			this.cmb_branch2.ItemHeight = 19;
			this.cmb_branch2.Location = new System.Drawing.Point(242, 30);
			this.cmb_branch2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branch2.Name = "cmb_branch2";
			this.cmb_branch2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch2.Size = new System.Drawing.Size(174, 25);
			this.cmb_branch2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch2.TabIndex = 1026;
			this.cmb_branch2.SelectedIndexChanged += new System.EventHandler(cmb_branch2_SelectedIndexChanged);
			this.cmb_OneCurrency.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_OneCurrency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_OneCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_OneCurrency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_OneCurrency.FocusHighlightEnabled = true;
			this.cmb_OneCurrency.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_OneCurrency.FormattingEnabled = true;
			this.cmb_OneCurrency.ItemHeight = 19;
			this.cmb_OneCurrency.Location = new System.Drawing.Point(665, 62);
			this.cmb_OneCurrency.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_OneCurrency.Name = "cmb_OneCurrency";
			this.cmb_OneCurrency.Size = new System.Drawing.Size(170, 25);
			this.cmb_OneCurrency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_OneCurrency.TabIndex = 1015;
			this.cmb_OneCurrency.SelectedIndexChanged += new System.EventHandler(cmb_OneCurrency_SelectedIndexChanged);
			this.cmb_OneCurrency.SelectedValueChanged += new System.EventHandler(cmb_OneCurrency_SelectedValueChanged);
			this.cmb_OneCurrency.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_OneCurrency.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.cmb_OneCurrency.Leave += new System.EventHandler(cmb_OneCurrency_Leave);
			this.button1.Font = new System.Drawing.Font("Tahoma", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(754, 134);
			this.button1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(86, 39);
			this.button1.TabIndex = 11;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button4.Font = new System.Drawing.Font("Tahoma", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button4.Image = (System.Drawing.Image)resources.GetObject("button4.Image");
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(527, 134);
			this.button4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(114, 39);
			this.button4.TabIndex = 88;
			this.button4.Text = "طباعة المحدد";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click);
			this.button3.Font = new System.Drawing.Font("Tahoma", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button3.Image = (System.Drawing.Image)resources.GetObject("button3.Image");
			this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button3.Location = new System.Drawing.Point(643, 134);
			this.button3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(109, 39);
			this.button3.TabIndex = 77;
			this.button3.Text = "طباعة الكل";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click_1);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(415, 134);
			this.button5.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(110, 39);
			this.button5.TabIndex = 553;
			this.button5.Text = "خروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.dtp_OneSelected2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_OneSelected2.Location = new System.Drawing.Point(68, 125);
			this.dtp_OneSelected2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.dtp_OneSelected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_OneSelected2.Name = "dtp_OneSelected2";
			this.dtp_OneSelected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_OneSelected2.Size = new System.Drawing.Size(167, 24);
			this.dtp_OneSelected2.TabIndex = 1018;
			this.dtp_OneSelected2.Visible = false;
			this.dtp_OneSelected2.ValueChanged += new System.EventHandler(dtp_OneSelected2_ValueChanged);
			this.dtp_OneSelected2.Enter += new System.EventHandler(dtp_OneSelected2_Enter);
			this.dtp_OneSelected2.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.cmb_OneShowType.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_OneShowType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_OneShowType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_OneShowType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_OneShowType.FocusHighlightEnabled = true;
			this.cmb_OneShowType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_OneShowType.FormattingEnabled = true;
			this.cmb_OneShowType.ItemHeight = 19;
			this.cmb_OneShowType.Location = new System.Drawing.Point(242, 93);
			this.cmb_OneShowType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_OneShowType.Name = "cmb_OneShowType";
			this.cmb_OneShowType.Size = new System.Drawing.Size(174, 25);
			this.cmb_OneShowType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_OneShowType.TabIndex = 1017;
			this.cmb_OneShowType.SelectedIndexChanged += new System.EventHandler(cmb_OneShowType_SelectedIndexChanged_1);
			this.cmb_OneShowType.SelectedValueChanged += new System.EventHandler(cmb_OneShowType_SelectedValueChanged);
			this.cmb_OneShowType.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_OneShowType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.cmb_OneShowType.Leave += new System.EventHandler(cmb_OneCurrency_Leave);
			this.cmb_categores.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_categores.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_categores.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_categores.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_categores.FocusHighlightEnabled = true;
			this.cmb_categores.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_categores.FormattingEnabled = true;
			this.cmb_categores.ItemHeight = 19;
			this.cmb_categores.Location = new System.Drawing.Point(68, 62);
			this.cmb_categores.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_categores.Name = "cmb_categores";
			this.cmb_categores.Size = new System.Drawing.Size(168, 25);
			this.cmb_categores.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_categores.TabIndex = 1015;
			this.cmb_categores.SelectedIndexChanged += new System.EventHandler(cmb_doc_SelectedIndexChanged);
			this.cmb_categores.SelectedValueChanged += new System.EventHandler(cmb_OneCurrency_SelectedValueChanged);
			this.cmb_categores.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_categores.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.cmb_categores.Leave += new System.EventHandler(cmb_OneCurrency_Leave);
			this.cmb_products.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_products.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_products.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_products.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_products.FocusHighlightEnabled = true;
			this.cmb_products.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_products.FormattingEnabled = true;
			this.cmb_products.ItemHeight = 19;
			this.cmb_products.Location = new System.Drawing.Point(242, 62);
			this.cmb_products.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_products.Name = "cmb_products";
			this.cmb_products.Size = new System.Drawing.Size(174, 25);
			this.cmb_products.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_products.TabIndex = 1015;
			this.cmb_products.SelectedIndexChanged += new System.EventHandler(cmb_products_SelectedIndexChanged);
			this.cmb_products.SelectedValueChanged += new System.EventHandler(cmb_products_SelectedValueChanged);
			this.cmb_products.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_products.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.cmb_products.Leave += new System.EventHandler(cmb_OneCurrency_Leave);
			this.cmb_ears.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_ears.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_ears.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_ears.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_ears.FocusHighlightEnabled = true;
			this.cmb_ears.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_ears.FormattingEnabled = true;
			this.cmb_ears.ItemHeight = 19;
			this.cmb_ears.Location = new System.Drawing.Point(486, 62);
			this.cmb_ears.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_ears.Name = "cmb_ears";
			this.cmb_ears.Size = new System.Drawing.Size(174, 25);
			this.cmb_ears.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_ears.TabIndex = 1015;
			this.cmb_ears.SelectedIndexChanged += new System.EventHandler(cmb_doc_SelectedIndexChanged);
			this.cmb_ears.SelectedValueChanged += new System.EventHandler(cmb_OneCurrency_SelectedValueChanged);
			this.cmb_ears.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_ears.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.cmb_ears.Leave += new System.EventHandler(cmb_OneCurrency_Leave);
			this.cmb_Doc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_Doc.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_Doc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_Doc.Enabled = false;
			this.cmb_Doc.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_Doc.FocusHighlightEnabled = true;
			this.cmb_Doc.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_Doc.FormattingEnabled = true;
			this.cmb_Doc.ItemHeight = 19;
			this.cmb_Doc.Location = new System.Drawing.Point(486, 30);
			this.cmb_Doc.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_Doc.Name = "cmb_Doc";
			this.cmb_Doc.Size = new System.Drawing.Size(174, 25);
			this.cmb_Doc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_Doc.TabIndex = 1015;
			this.cmb_Doc.SelectedIndexChanged += new System.EventHandler(cmb_doc_SelectedIndexChanged);
			this.cmb_Doc.SelectedValueChanged += new System.EventHandler(cmb_OneCurrency_SelectedValueChanged);
			this.cmb_Doc.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_Doc.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.cmb_Doc.Leave += new System.EventHandler(cmb_OneCurrency_Leave);
			this.dtp_OneSelected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_OneSelected.Location = new System.Drawing.Point(68, 94);
			this.dtp_OneSelected.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.dtp_OneSelected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_OneSelected.Name = "dtp_OneSelected";
			this.dtp_OneSelected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_OneSelected.Size = new System.Drawing.Size(167, 24);
			this.dtp_OneSelected.TabIndex = 1016;
			this.dtp_OneSelected.ValueChanged += new System.EventHandler(dtp_OneSelected_ValueChanged);
			this.dtp_OneSelected.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.superTabItem2.AttachedControl = this.superTabControlPanel2;
			this.superTabItem2.GlobalItem = false;
			this.superTabItem2.Name = "superTabItem2";
			this.superTabItem2.Text = "تقارير البضاعة";
			this.superTabItem2.Visible = false;
			this.superTabItem2.Click += new System.EventHandler(superTabItem2_Click);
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
			this.m.Size = new System.Drawing.Size(317, 146);
			this.copy.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.copy.Name = "copy";
			this.copy.ShortcutKeyDisplayString = "Ctrl + C";
			this.copy.ShortcutKeys = System.Windows.Forms.Keys.C | System.Windows.Forms.Keys.Control;
			this.copy.Size = new System.Drawing.Size(316, 24);
			this.copy.Text = "نســــــخ";
			this.setcolor.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.setcolor.Name = "setcolor";
			this.setcolor.ShortcutKeyDisplayString = "Space  or  Ctrl+D";
			this.setcolor.Size = new System.Drawing.Size(316, 24);
			this.setcolor.Text = "وضع علامة للصف";
			this.toolStripSeparator1.AutoSize = false;
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new System.Drawing.Size(313, 6);
			this.sum.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.sum.Name = "sum";
			this.sum.ShortcutKeyDisplayString = "Ctrl+S";
			this.sum.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
			this.sum.Size = new System.Drawing.Size(316, 24);
			this.sum.Text = "اجمالي المحــــــدد";
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new System.Drawing.Size(313, 6);
			this.rowIndex.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.rowIndex.Name = "rowIndex";
			this.rowIndex.Size = new System.Drawing.Size(316, 24);
			this.rowIndex.Text = "عرض رقم الصـــــف";
			this.colIndex.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.colIndex.Name = "colIndex";
			this.colIndex.Size = new System.Drawing.Size(316, 24);
			this.colIndex.Text = "عرض رقم العمــــود";
			this.groupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox3.BackColor = Station_System.Properties.Settings.Default.backColor;
			this.groupBox3.Controls.Add(this.cmb_sorting);
			this.groupBox3.Controls.Add(this.panelEx2);
			this.groupBox3.Controls.Add(this.superTabControl1);
			this.groupBox3.Controls.Add(this.cmb_statue);
			this.groupBox3.Location = new System.Drawing.Point(310, 3);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(877, 346);
			this.groupBox3.TabIndex = 256;
			this.groupBox3.TabStop = false;
			this.cmb_sorting.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_sorting.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.cmb_sorting.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_sorting.Location = new System.Drawing.Point(660, 303);
			this.cmb_sorting.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_sorting.Name = "cmb_sorting";
			this.cmb_sorting.Size = new System.Drawing.Size(191, 29);
			this.cmb_sorting.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_sorting.TabIndex = 1014;
			this.cmb_sorting.Text = "السماح بالفرز والترتيب";
			this.cmb_sorting.TextColor = System.Drawing.Color.Gray;
			this.cmb_sorting.CheckedChanged += new System.EventHandler(cmb_sorting_CheckedChanged);
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(873, 34);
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
			this.panelEx2.TabIndex = 256;
			this.panelEx2.Text = "كشف حساب الفروع";
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.ColumnHeadersHeight = 35;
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
			this.dgv_currency.Location = new System.Drawing.Point(2, 355);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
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
			this.dgv_currency.Size = new System.Drawing.Size(1492, 224);
			this.dgv_currency.TabIndex = 1015;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.ColumnSortModeChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(dgv_currency_ColumnSortModeChanged);
			this.dgv_currency.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(dgv_currency_SortCompare);
			this.dgv_currency.Sorted += new System.EventHandler(dgv_currency_Sorted);
			this.dgv_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(dgv_currency_KeyDown);
			this.dgv_currency.MouseClick += new System.Windows.Forms.MouseEventHandler(dgv_currency_MouseClick);
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox3, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 582);
			this.tableLayoutPanel1.TabIndex = 1016;
			this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(tableLayoutPanel1_Paint);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1496, 582);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			base.Name = "frm_BranchesAccountingReport";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "تقرير كشف حساب تجميع حسب الفروع";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.Activated += new System.EventHandler(frm_BranchesAccountingReport_Activated);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_BranchesAccountingReport_FormClosing);
			base.Load += new System.EventHandler(frm_BranchesAccountingReport_Load);
			base.Shown += new System.EventHandler(frm_BranchesAccountingReport_Shown);
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).EndInit();
			this.superTabControl1.ResumeLayout(false);
			this.superTabControlPanel1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.superTabControlPanel2.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.m.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
