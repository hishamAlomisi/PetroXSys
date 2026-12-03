using System;
using WinPadding = System.Windows.Forms.Padding;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using dataAcess.Presentation;
using dataAcess.Properties;
using dataAcess.Reports;
using dataAcess.classes;
using dataAcess.models;

namespace dataAcess.forms
{
	public class frmAccountsReports : BaseForm
	{
		private string thedatess = "";

		private string accountIDD = "";

		private string docType = "DECLARE @DocType nvarchar(50) = null;";

		private string currencys = "DECLARE @CurrencyID bigint = null;";

		private string theType = "";

		private string hasAccouts = "0";

		private DataTable dtLbxAccounts = new DataTable();

		private DataTable dtAllAccounts = new DataTable();

		private DataTable dtCurrencies2 = new DataTable();

		private DataTable dtCurrencies1 = new DataTable();

		private DataTable dtAllCurrencies = new DataTable();

		private accountsTreeViewClass treeClass;

		private string query;

		private string title;

		private string where1;

		private string where = "";

		private DataTable dtRows = new DataTable();

		private string currency = "";

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private accountModel model;

		private string docID = "0";

		private bool isClicked;

		private bool showEradatChecked;

		private DataTable dtAllSelectedAccounts = new DataTable();

		private string selectedAccounts = "0";

		private ReportDataSource rs = new ReportDataSource();

		private IContainer components;

		private TableLayoutPanel tableLayoutPanel1;

		private PanelEx panelEx1;

		private ButtonX btnClose;

		private ButtonX buttonX5;

		private OpenFileDialog openFileDialog1;

		private DataGridViewX dgv;

		private ButtonX btnPrintAll1;

		private ButtonX btnRefersh;

		private TreeView treeVew;

		private ImageList imageList1;

		private SuperTabControl superTabControl1;

		private SuperTabControlPanel superTabControlPanel2;

		private TableLayoutPanel tableLayoutPanel3;

		private ComboBoxEx cmbCurrency2;

		private CheckBox chkInvoiceDetails;

		private ButtonX btnRefresh2;

		private ButtonX btnPrintAll2;

		private ButtonX btnPrintOne2;

		private ButtonX btnEditDoc;

		private ButtonX btnEditDoc2;

		private ButtonX buttonX6;

		private ComboBoxEx cmbShowType2;

		private TextBox txtAccountName;

		private DateTimePicker dtp_2;

		private ListBox lbxAccounts;

		private CheckBox chkWithoutBackAmount;

		private CheckBox chkWithDetials;

		private bool singleBalanceManuallyDisabled;

		private DateTimePicker dtpTo_2;

		private ComboBoxEx cmbDoc;

		private SuperTabItem superTabItem2;

		private SuperTabControlPanel superTabControlPanel1;

		private TableLayoutPanel tableLayoutPanel2;

		private ComboBoxEx cmbBranch1;

		private ComboBoxEx cmbRptType1;

		private ComboBoxEx cmbShowType1;

		private ComboBoxEx cmbAccountType;

		private ComboBoxEx cmbCurrency1;

		private CheckBox chkShowEradatDetails;

		private CheckBox chkHideEradat;

		private Label label14;

		private DateTimePicker dtp_1;

		private DateTimePicker dtpTo_1;

		private ButtonX btnPrintOne1;

		private SuperTabItem superTabItem1;

		private CheckBox chkHideZero;

		public frmAccountsReports()
		{
			InitializeComponent();
			treeClass = new accountsTreeViewClass(ref treeVew, isCheckBoxes: true);
			layoutSettings.checkTableLay(this);
			events.addFocus(cmbBranch1, autoComplate: false);
			events.addFocus(cmbRptType1, autoComplate: false);
			events.addFocus(cmbShowType1, autoComplate: false);
			events.addFocus(cmbCurrency1, autoComplate: false);
			events.addFocus(cmbDoc, autoComplate: false);
			events.addFocus(cmbShowType2, autoComplate: false);
			events.addFocus(cmbAccountType, autoComplate: false);
			events.addFocus(txtAccountName);
			initalData();
		}

		private void BindDocumentTypes(DataTable fundInventoryTypes)
		{
			// Use the values written to tblEntries.DocType, including entries opened from report commands.
			var names = new List<string> {
				"قبض عملاء", "صرف عملاء", "سند قبض متعدد", "قيد بسيط", "قيد مزدوج", "رصيد افتتاحي",
				"شراء العملات", "بيع العملات", "شراء عملة", "بيع عملة",
				"عمليات البيع اليومية", "فاتورة مرتجع مبيعات", "فاتورة مشتريات مشتقات",
				"فاتورة مشتريات", "فاتورة توريد مشتقات", "تسوية المخزون",
				"فارق تغيير اسعار البيع", "رصيد افتتاحي مشتقات نفطية"
			};

			// Fund stocktakes are posted by the database's installed sp_AddFundInventory.
			var stocktakeTypes = fundInventoryTypes.Columns.Contains("DocType")
				? fundInventoryTypes.Rows.Cast<DataRow>().Select(row => Convert.ToString(row["DocType"]))
					.Where(name => !string.IsNullOrWhiteSpace(name))
				: Enumerable.Empty<string>();
			names.AddRange(stocktakeTypes.DefaultIfEmpty("جرد الصندوق"));

			var choices = new DataTable();
			choices.Columns.Add("theValue");
			choices.Columns.Add("theText");
			choices.Rows.Add("", "<كافة المستندات>");
			foreach (string name in names.Distinct(StringComparer.Ordinal)) choices.Rows.Add(name, name);
			cmbDoc.DisplayMember = "theText";
			cmbDoc.ValueMember = "theValue";
			cmbDoc.DataSource = choices;
			cmbDoc.SelectedIndex = 0;
		}

		private void initalData()
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("theValue");
				dataTable.Columns.Add("theText");
				dataTable.Rows.Add("1", "كشف كافة الحسابات");
				dataTable.Rows.Add("2", "كشف اجمالي كافة الحسابات");
				dataTable.Rows.Add("3", "كشف كافة الحسابات محول الى عملة واحدة");
				cmbRptType1.DataSource = dataTable;
				cmbRptType1.DisplayMember = "theText";
				cmbRptType1.ValueMember = "theValue";
				DataTable dataTable2 = new DataTable();
				dataTable2.Columns.Add("theValue");
				dataTable2.Columns.Add("theText");
				dataTable2.Rows.Add("vewMain2.theDate<=", "حتى يوم");
				dataTable2.Rows.Add("vewMain2.theDate=", "خلال يوم");
				dataTable2.Rows.Add("between", "خلال الفترة من");
				dataTable2.Rows.Add("month(vewMain2.theDate)=", "خلال شهر");
				dataTable2.Rows.Add("year(vewMain2.theDate)=", "خلال سنة");
				cmbShowType1.DataSource = dataTable2;
				cmbShowType1.DisplayMember = "theText";
				cmbShowType1.ValueMember = "theValue";
				cmbShowType2.DataSource = myData.cloneDataTable(dataTable2);
				cmbShowType2.DisplayMember = "theText";
				cmbShowType2.ValueMember = "theValue";
				cmbShowType2.Text = "حتى يوم";
				DataTable dataTable3 = new DataTable();
				dataTable3.Columns.Add("theValue");
				dataTable3.Columns.Add("theText");
				dataTable3.Rows.Add("having SUM(mcAmount)<>0", "الدائنون والمدينون");
				dataTable3.Rows.Add("having sum(mcAmount)>0", "الدائنون فقط");
				dataTable3.Rows.Add("having sum(mcAmount)<0", "المدينون فقط");
				cmbAccountType.DataSource = dataTable3;
				cmbAccountType.DisplayMember = "theText";
				cmbAccountType.ValueMember = "theValue";
				DataTable dataTable4 = new DataTable();
				dataTable4.Columns.Add("id");
				dataTable4.Columns.Add("branchName");
				dataTable4.Rows.Add("0", "<كافة الفروع>");
				dataTable4.Merge(Requests.getData("select convert(varchar,id) as id,branchName from tblbranches2"));
				cmbBranch1.DataSource = dataTable4;
				cmbBranch1.DisplayMember = "branchName";
				cmbBranch1.ValueMember = "id";
				dtCurrencies1.Columns.Add("id");
				dtCurrencies1.Columns.Add("currencyName");
				dtCurrencies1.Columns.Add("exchangePrice");
				dtCurrencies1.Rows.Add("0", "<كافة العملات>", "0");
				dtCurrencies2 = myData.cloneDataTable(dtCurrencies1);
				dtAllCurrencies = Requests.getData("select convert(varchar,id) as id,currencyName,convert(varchar,exchangePrice) as exchangePrice from tblCurrencies");
				dtCurrencies1.Merge(myData.cloneDataTable(dtAllCurrencies));
				cmbCurrency1.DataSource = dtCurrencies1;
				cmbCurrency1.DisplayMember = "currencyName";
				cmbCurrency1.ValueMember = "id";
				dtCurrencies2.Rows[0]["currencyName"] = " < اجمالي كافة العملات>";
				dtCurrencies2.Rows.Add("20", "<تفصيلي كافة العملات>", "0");
				dtCurrencies2.Merge(myData.cloneDataTable(dtAllCurrencies));
				cmbCurrency2.DataSource = dtCurrencies2;
				cmbCurrency2.DisplayMember = "currencyName";
				cmbCurrency2.ValueMember = "id";
				BindDocumentTypes(Requests.getData(
					"SELECT DISTINCT e.DocType FROM dbo.tblFundsInventory f INNER JOIN dbo.tblEntries e ON e.ID = f.EntryID " +
					"WHERE e.DocType IS NOT NULL ORDER BY e.DocType"));
				dtAllAccounts = Requests.getData(stringClass.getAccountsQuery2((cmbBranch1.SelectedIndex >= 0) ? cmbBranch1.SelectedValue.ToString() : "0", filterAccount: true));
				dtLbxAccounts = myData.cloneDataTable(dtAllAccounts, "accountType='فرعي'");
				dtAllSelectedAccounts = myData.cloneDataTable(dtLbxAccounts);
				lbxAccounts.DataSource = myData.cloneDataTable(dtLbxAccounts);
				lbxAccounts.DisplayMember = "accountName";
				lbxAccounts.ValueMember = "id";
			}
			catch (Exception ex)
			{
				msg.infMsg(ex.Message);
			}
		}

		private string getShowType1()
		{
			string text = "";
			text += getSelectedAccounts("accountID");
			title = cmbShowType1.Text + " ";
			if (cmbShowType1.SelectedIndex >= 0)
			{
				if (cmbShowType1.SelectedValue.ToString() == "between")
				{
					text = text + " and theDate between " + dataTypes.dataBaseDateFormat(dtp_1.Value) + " and " + dataTypes.dataBaseDateFormat(dtpTo_1.Value) + " ";
					title = title + dtp_1.Value.Date.ToString("dd/MM/yyyy") + " الى " + dtpTo_1.Value.Date.ToString("dd/MM/yyyy");
				}
				else
				{
					text = text + " and " + cmbShowType1.SelectedValue.ToString() + ((cmbShowType1.SelectedIndex == 3) ? dtp_1.Value.Date.Month.ToString() : ((cmbShowType1.SelectedIndex == 4) ? dtp_1.Value.Date.ToString("yyyy") : (dataTypes.dataBaseDateFormat(dtp_1.Value) ?? "")));
					title = title + " " + ((cmbShowType1.SelectedIndex == 3) ? dtp_1.Value.Date.ToString("MM/yyyy", CultureInfo.InvariantCulture) : ((cmbShowType1.SelectedIndex == 4) ? dtp_1.Value.Date.ToString("yyyy", CultureInfo.InvariantCulture) : dtp_1.Value.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)));
				}
			}
			if (cmbCurrency1.SelectedIndex > 0 && cmbRptType1.SelectedIndex != 2)
			{
				text = text + " and currencyID=" + cmbCurrency1.SelectedValue;
			}
			if (chkHideEradat.Checked && chkHideEradat.Enabled)
			{
				text += " and (accountNumber not like '3%' and accountNumber not like '4%')";
			}
			title = title + " " + cmbCurrency1.Text;
			return text;
		}

		private string getEradat()
		{
			string result = "";
			string groupAccount = initialClass.getGroupAccount("Account", withAnd: true, madenType: false, daenType: false, ShowAccounts: true);
			if (cmbRptType1.SelectedIndex == 0)
			{
				result = string.Concat("select CASE WHEN SUM(amount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(amount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [دائن],currency as[العملة],case when substring(accountNumber,1,1)='3' then 'المصروفات' else case when substring(accountNumber,1,1)='4' then 'الايرادات' else '' end end  as[الحساب],CASE WHEN SUM(mcAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل مدين],\r\n                    CASE WHEN SUM(mcAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل دائن] from vewMain2 where substring(accountNumber,1,1) in('3','4') " + groupAccount + " ", getShowType1(), " group by currency,substring(accountNumber,1,1)  ", (!(cmbAccountType.SelectedValue.ToString() == "having SUM(amount)<>0")) ? cmbAccountType.SelectedValue : ((chkHideZero.Checked && chkHideZero.Enabled) ? "having SUM(amount)<>0" : ""));
			}
			else if (cmbRptType1.SelectedIndex == 2)
			{
				result = string.Concat("select CASE WHEN SUM(exchangeAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(exchangeAmount)/", dtCurrencies1.Rows[cmbCurrency1.SelectedIndex]["exchangePrice"], ") AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(exchangeAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(exchangeAmount)/", dtCurrencies1.Rows[cmbCurrency1.SelectedIndex]["exchangePrice"], ") AS decimal(38,18)))) ELSE '' END as [دائن],'", cmbCurrency1.Text, "' as[العملة],case when substring(accountNumber,1,1)='3' then 'المصروفات' else case when substring(accountNumber,1,1)='4' then 'الايرادات' else '' end end  as[الحساب] from vewMain2 where  substring(accountNumber,1,1) in('3','4')  " + groupAccount + " ", getShowType1(), " group by substring(accountNumber,1,1)  ", (!(cmbAccountType.SelectedValue.ToString() == "having SUM(amount)<>0")) ? cmbAccountType.SelectedValue : ((chkHideZero.Checked && chkHideZero.Enabled) ? "having SUM(amount)<>0" : ""));
			}
			return result;
		}

		private void getAllAccountReport()
		{
			try
			{
				string groupAccount = initialClass.getGroupAccount("Account", withAnd: true, madenType: false, daenType: false, ShowAccounts: true);
				query = "";
				if (cmbRptType1.SelectedIndex == 2 && cmbCurrency1.SelectedIndex == 0)
				{
					msg.warningMsg("يجب تحديد العملة");
					cmbCurrency1.Focus();
					return;
				}
				if (cmbRptType1.SelectedIndex == 0)
				{
					query = string.Concat("select CASE WHEN SUM(amount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(amount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [دائن],currency as[العملة],accountName as[الحساب],CASE WHEN SUM(mcAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل مدين],\r\n                    CASE WHEN SUM(mcAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل دائن] from vewMain2 where currencyID<>0 " + groupAccount + " ", getShowType1(), (!chkShowEradatDetails.Checked || !chkShowEradatDetails.Enabled) ? " and (accountNumber not like '3%' and accountNumber not like '4%') " : "", " group by currency,accountName ", (!(cmbAccountType.SelectedValue.ToString() == "having SUM(mcAmount)<>0")) ? cmbAccountType.SelectedValue : (chkHideZero.Checked ? "having SUM(mcAmount)<>0" : ""));
				}
				else if (cmbRptType1.SelectedIndex == 1)
				{
					query = string.Concat("select CASE WHEN SUM(amount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(amount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [دائن],currency as[العملة],CASE WHEN SUM(mcAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل مدين],\r\n                    CASE WHEN SUM(mcAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل دائن] from vewMain2 where currencyID<>0 " + groupAccount + " ", getShowType1(), " group by currency ", (!(cmbAccountType.SelectedValue.ToString() == "having SUM(mcAmount)<>0")) ? cmbAccountType.SelectedValue : (chkHideZero.Checked ? "having SUM(mcAmount)<>0" : ""));
				}
				else if (cmbRptType1.SelectedIndex == 2)
				{
					query = string.Concat("select CASE WHEN SUM(exchangeAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(exchangeAmount)/", dtCurrencies1.Rows[cmbCurrency1.SelectedIndex]["exchangePrice"], ") AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(exchangeAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(exchangeAmount)/", dtCurrencies1.Rows[cmbCurrency1.SelectedIndex]["exchangePrice"], ") AS decimal(38,18)))) ELSE '' END as [دائن],'", cmbCurrency1.Text, "' as[العملة],accountName as[الحساب] from vewMain2 where currencyID<>0 " + groupAccount + " ", getShowType1(), (!chkShowEradatDetails.Checked || !chkShowEradatDetails.Enabled) ? " and (accountNumber not like '3%' and accountNumber not like '4%') " : "", " group by accountName ", (!(cmbAccountType.SelectedValue.ToString() == "having SUM(mcAmount)<>0")) ? cmbAccountType.SelectedValue : (chkHideZero.Checked ? "having SUM(mcAmount)<>0" : ""));
				}
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData(query);
				if ((!chkShowEradatDetails.Checked || !chkShowEradatDetails.Enabled) && cmbRptType1.SelectedIndex != 1 && getEradat().Trim() != "")
				{
					dataTable.Merge(Requests.getData(getEradat()));
				}
				dgv.DataSource = null;
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if ((dataTable.Rows[i][0].ToString().Trim() == "" || dataTable.Rows[i][0].ToString().Trim() == "0") && (dataTable.Rows[i][1].ToString().Trim() == "" || dataTable.Rows[i][1].ToString().Trim() == "0"))
					{
						dataTable.Rows.Remove(dataTable.Rows[i]);
						i--;
					}
				}
				dgv.DataSource = dataTable;
				ButtonX buttonX = btnPrintAll1;
				bool enabled = (btnPrintOne1.Enabled = dgv.Rows.Count > 1);
				buttonX.Enabled = enabled;
				getTotal();
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
			}
		}

		private string getDayValue(int val)
		{
			if (val.ToString().Length < 2)
			{
				return "0" + val;
			}
			return val.ToString();
		}

		private string getShowType2()
		{
			where1 = "";
			string text = " where vewMain2.accountID=" + lbxAccounts.SelectedValue;
			where1 = " where vewMain2.accountID=" + lbxAccounts.SelectedValue;
			accountIDD = lbxAccounts.SelectedValue.ToString();
			title = "كشف حساب " + lbxAccounts.Text + " ";
			title = title + cmbShowType2.Text + " ";
			if (cmbShowType2.SelectedIndex >= 0)
			{
				if (cmbShowType2.SelectedValue.ToString() == "between")
				{
					thedatess = "\r\nDECLARE @DateFrom date = '" + dtp_2.Value.Year + getDayValue(dtp_2.Value.Month) + getDayValue(dtp_2.Value.Day) + "';     \r\nDECLARE @DateTo   date = '" + dtpTo_2.Value.Year + getDayValue(dtpTo_2.Value.Month) + getDayValue(dtpTo_2.Value.Day) + "'; ";
					where1 = where1 + " and vewMain2.theDate<" + dataTypes.dataBaseDateFormat(dtp_2.Value) + " ";
					text = text + " and convert(datetime,vewMain2.theDate) between " + dataTypes.dataBaseDateFormat(dtp_2.Value) + " and " + dataTypes.dataBaseDateFormat(dtpTo_2.Value) + " ";
					title = title + dtp_2.Value.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) + " الى " + dtpTo_2.Value.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
				}
				else
				{
					if (cmbShowType2.SelectedIndex == 3)
					{
						thedatess = "\r\nDECLARE @DateFrom date = '" + dtp_2.Value.Year + getDayValue(dtp_2.Value.Month) + "01';     \r\nDECLARE @DateTo   date = '" + dtp_2.Value.Year + getDayValue(dtp_2.Value.Month) + getDayValue(GetLastDateOfMonth(dtp_2.Value)) + "'; ";
						where1 = where1 + " and month(convert(datetime,vewMain2.theDate))<" + dtp_2.Value.Date.Month + " ";
					}
					else if (cmbShowType2.SelectedIndex == 4)
					{
						thedatess = "\r\nDECLARE @DateFrom date = '" + dtp_2.Value.Year + "0101';     \r\nDECLARE @DateTo   date = '" + dtpTo_2.Value.Year + "1231'; ";
						where1 = where1 + " and year(convert(datetime,vewMain2.theDate))<" + dtp_2.Value.Date.ToString("yyyy") + " ";
					}
					else
					{
						thedatess = "\r\nDECLARE @DateFrom date = '20000101';     \r\nDECLARE @DateTo   date = '" + dtp_2.Value.Year + getDayValue(dtp_2.Value.Month) + getDayValue(dtp_2.Value.Day) + "'; ";
						where1 = where1 + " and vewMain2.theDate<" + dataTypes.dataBaseDateFormat(dtp_2.Value) + " ";
					}
					text = text + " and " + cmbShowType2.SelectedValue.ToString() + ((cmbShowType2.SelectedIndex == 3) ? dtp_2.Value.Date.Month.ToString() : ((cmbShowType2.SelectedIndex == 4) ? dtp_2.Value.Date.ToString("yyyy") : (dataTypes.dataBaseDateFormat(dtp_2.Value) ?? "")));
					title = title + " " + ((cmbShowType2.SelectedIndex == 3) ? dtp_2.Value.Date.ToString("MM/yyyy", CultureInfo.InvariantCulture) : ((cmbShowType2.SelectedIndex == 4) ? dtp_2.Value.Date.ToString("yyyy", CultureInfo.InvariantCulture) : dtp_2.Value.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)));
				}
				if (cmbShowType2.SelectedIndex == 0)
				{
					thedatess = "\r\nDECLARE @DateFrom date = '20100101';     \r\nDECLARE @DateTo   date = '" + dtp_2.Value.Year + getDayValue(dtp_2.Value.Month) + getDayValue(dtp_2.Value.Day) + "'; ";
				}
				else if (cmbShowType2.SelectedIndex == 1)
				{
					thedatess = "\r\nDECLARE @DateFrom date = '" + dtp_2.Value.Year + getDayValue(dtp_2.Value.Month) + getDayValue(dtp_2.Value.Day) + "';     \r\nDECLARE @DateTo   date = '" + dtp_2.Value.Year + getDayValue(dtp_2.Value.Month) + getDayValue(dtp_2.Value.Day) + "'; ";
				}
			}
			string selectedDocument = Convert.ToString(cmbDoc.SelectedValue);
			string documentSql = string.IsNullOrEmpty(selectedDocument) ? "NULL" : "N'" + selectedDocument.Replace("'", "''") + "'";
			docType = "DECLARE @DocType nvarchar(50) = " + documentSql + ";";
			if (!string.IsNullOrEmpty(selectedDocument))
			{
				string condition = " and vewMain2.docType=" + documentSql + " ";
				text += condition;
				where1 += condition;
			}
			currencys = "DECLARE @CurrencyID bigint = null;";
			if (cmbCurrency2.SelectedIndex > 1)
			{
				currencys = "DECLARE @CurrencyID bigint = " + cmbCurrency2.SelectedValue?.ToString() + ";";
				text = string.Concat(text, " and vewMain2.currencyID=", cmbCurrency2.SelectedValue, " ");
				where1 = string.Concat(where1, " and vewMain2.currencyID=", cmbCurrency2.SelectedValue, " ");
			}
			title = title + " " + cmbCurrency2.Text;
			return text;
		}

		public static int GetLastDateOfMonth(DateTime date)
		{
			return DateTime.DaysInMonth(date.Year, date.Month);
		}

		private string getInvoiceDetails()
		{
			if (!chkInvoiceDetails.Checked || Settings.Default.ourKey == "HGSHOTEL")
			{
				return "replace(replace(notes,'/',' '),'  ',' ')";
			}
			return "replace(replace(notes,'/',' '),'  ',' ')+ \r\ncase when doctype like 'فاتورة مشتريات%' then (SELECT Char(10)+'-' +CONVERT(varchar(64), (CAST(abs(sum(quitity)) AS decimal(38,18))))+' لتر '+ materialName +' من سعر '+convert(varchar,price)\r\n    FROM tblMaterials ,tblStation_EntriesDetails\r\n    where tblStation_EntriesDetails.materialID=tblMaterials.id and EntryID=vewMain2.parentID\r\n    group by materialName,price\r\n    FOR XML PATH('')) else case when doctype='عمليات البيع اليومية' then (SELECT Char(10)+'-' +CONVERT(varchar(64), (CAST(abs(sum(deff)) AS decimal(38,18))))+' لتر '+ materialName +' من سعر '+convert(varchar,price)\r\n    FROM tblMaterials ,tblStation_DailySalse,tblStation_Entries\r\n    where tblStation_DailySalse.materialID=tblMaterials.id and tblStation_DailySalse.st_entryID=tblStation_Entries.id and tblStation_Entries.EntryID=vewMain2.parentID\r\n    group by materialName,price\r\n    FOR XML PATH(''))  else case when doctype='فاتورة توريد مشتقات' then (SELECT Char(10)+'-' +CONVERT(varchar(64), (CAST(abs(sum(quitity)) AS decimal(38,18))))+' لتر '+ materialName +' من سعر '+convert(varchar,price)\r\n    FROM tblMaterials ,tblStation_EntriesDetails\r\n    where tblStation_EntriesDetails.materialID=tblMaterials.id and EntryID=tblEntries.parentID\r\n    group by materialName,price\r\n    FOR XML PATH('')) else '' end end end";
		}

		private void AllcurrenciesDetailsWithBackAmount()
		{
			if (chkWithDetials.Checked)
			{
				query = "select [مدين],[دائن],\r\ncase when[البيان] = 'رصيد سابق' then case when[مدين] <> '' then[مدين] else [دائن]\r\n        end else CONVERT(varchar(64), (CAST(abs( (select sum(m.amount) from vewMain2 as m where m.accountID=ta.accountID and m.currencyID=ta.currencyID and m.rowNumber<=ta.rowNumber ) ) AS decimal(38,18)))) end as [الرصيد],\r\n                    case when(convert(float, replace(case when[البيان]= 'رصيد سابق' then case when[مدين]<>'' then '-'+[مدين] else [دائن] end else  (select convert(varchar, sum(m.amount)) from vewMain2 as m where m.accountID=ta.accountID and m.currencyID=ta.currencyID and m.rowNumber<=ta.rowNumber ) end,',','')))<0 then 'عليه' else\r\n                    case when(convert(float, replace(case when[البيان]= 'رصيد سابق' then case when[مدين]<>'' then '-'+[مدين] else [دائن] end else (select convert(varchar, sum(m.amount)) from vewMain2 as m where m.accountID=ta.accountID and m.currencyID=ta.currencyID and m.rowNumber<=ta.rowNumber )end,',','')))>0 then 'له' else 'صفر' end end as [حالته]\r\n,[العملة],[العملية],[رقمها],[التاريخ],[البيان],currencyID from\r\n(select* from (select CASE WHEN sum(amount) < 0 THEN CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN sum(amount) > 0 THEN CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) ELSE '' END as [دائن],\r\n                    currency as[العملة],0  as rowNumber,\r\n                    '' as[العملية],\r\n                    '' as[رقمها],\r\n                    '' as [التاريخ],accountID,\r\n                    'رصيد سابق' as[البيان],currencyID\r\nfrom vewMain2 " + where1 + "  group by currencyID,currency,accountID having sum(amount)<>0\r\nUNION ALL\r\nselect  CASE WHEN amount< 0 THEN CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN amount > 0 THEN CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18)))) ELSE '' END as [دائن]\r\n                    ,\r\n                    currency as[العملة],rowNumber,\r\n                    doctype as[العملية],\r\n                    convert(varchar, docId) as[رقمها],\r\n                    convert(varchar, thedate,103) as [التاريخ],accountID,\r\n                    " + getInvoiceDetails() + " as[البيان],currencyID\r\nfrom vewMain2 " + where + " ) as cc\r\n                     ) as ta order by  currencyID,rowNumber,[التاريخ];\r\n                     \r\n                  \r\n                     ";
			}
			else
			{
				query = "select * from (select  CASE WHEN sum(amount) < 0 THEN CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN sum(amount) > 0 THEN CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) ELSE '' END as [دائن]\r\n                    ,currency as[العملة],\r\n                    '' as[العملية],\r\n                    '' as[رقمها],\r\n                    '' as [التاريخ],\r\n                    'رصيد سابق' as[البيان],currencyID\r\n                     from vewMain2 " + where1 + "  group by currencyID,currency having sum(amount)<>0                   \r\nUNION ALL\r\nselect  CASE WHEN amount < 0 THEN CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN amount > 0 THEN CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18)))) ELSE '' END as [دائن]\r\n                    ,currency as[العملة],\r\n                    doctype as[العملية],\r\n                    convert(varchar,docId) as[رقمها],\r\n                    convert(varchar,thedate,103) as [التاريخ],\r\n                    " + getInvoiceDetails() + " as[البيان],currencyID\r\n                     from vewMain2 " + where + ") as cc\r\n                     order by currencyID,[التاريخ],[رقمها]";
			}
			dgv.DataSource = null;
			dtRows = Requests.getData(query);
			MarkStatementSummaries(dtRows);
			ButtonX buttonX = btnPrintAll2;
			bool enabled = (btnPrintOne2.Enabled = dgv.Rows.Count > 1);
			buttonX.Enabled = enabled;
			dgv.DataSource = dtRows;
			if (dgv.Columns.Contains("البيان"))
			{
				dgv.Columns["البيان"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dgv.Columns["البيان"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}
			if (dgv.Columns.Contains("currencyID"))
			{
				dgv.Columns["currencyID"].Visible = false;
			}
			getOneAccountTotal();
			ButtonX buttonX2 = btnPrintAll2;
			enabled = (btnPrintOne2.Enabled = dgv.Rows.Count > 1);
			buttonX2.Enabled = enabled;
		}

		public string getStringReport()
		{
			return "\r\nSET NOCOUNT ON;\r\n\r\nSET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON;\r\nSET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET QUOTED_IDENTIFIER ON;\r\nSET NUMERIC_ROUNDABORT OFF;\r\nDECLARE @AccountID bigint = " + accountIDD + ";        \r\n" + currencys + "  \r\n" + thedatess + "\r\nDECLARE @WithoutLastBalance bit = " + (chkWithoutBackAmount.Checked ? "1" : "0") + ";\r\nDECLARE @ShowBalance bit = " + (chkWithDetials.Checked ? "1" : "0") + ";            -- 1 أو NULL: حساب وعرض الرصيد وحالته؛ 0: حركات الفترة فقط دون حسابهما\r\n" + docType + "\r\n\r\nDECLARE @ShowInvoiceDetails bit = " + (chkInvoiceDetails.Checked ? 1 : 0) + ";\r\nDECLARE @UserID bigint = NULL;            -- نفس نطاق المستخدم في شاشة EBS\r\nDECLARE @FiscalYear varchar(50) = NULL;   -- مثل '2026'؛ يطابق TheYear النصي في الفترة فقط\r\nDECLARE @Side tinyint = 0;                -- 0: الكل، 1: مدين، 2: دائن\r\nDECLARE @IncludeConformingNotes bit = 1;\r\nDECLARE @RoundDigits int = 2;             -- مطابق لإعداد EBS؛ NULL: مقارنة المطابقة دون تقريب\r\nDECLARE @DateToExclusive datetime;\r\n-- BEGIN QUERY BODY: التطبيق يمرر المعاملات أعلاه بأسماء وأنواع صريحة.\r\nIF (@DateFrom IS NOT NULL AND @DateTo IS NOT NULL AND @DateFrom > @DateTo)\r\n   OR @DateFrom < CONVERT(date,'17530101') OR @DateTo >= CONVERT(date,'99991231')\r\n   OR (@Side IS NOT NULL AND @Side NOT IN (0,1,2))\r\n   OR (ISNULL(@ShowBalance,1)=1 AND @RoundDigits IS NOT NULL AND @RoundDigits NOT BETWEEN 0 AND 15)\r\nBEGIN\r\n    RAISERROR(N'راجع الفترة والجانب ومعاملات التقريب.',16,1);\r\n    RETURN;\r\nEND;\r\nSET @DateToExclusive = DATEADD(day,1,CONVERT(datetime,@DateTo));\r\n-- مسار الحركات دون الرصيد الجاري: يعرض الرصيد السابق عند طلبه، دون حساب عمود الرصيد أو المطابقة.\r\n-- Format amounts in a separate materialized table to avoid SQL error 8632.\r\nCREATE TABLE #EbsFmt5\r\n(\r\n    Value decimal(38,4) NOT NULL PRIMARY KEY,\r\n    Grouped varchar(60) NULL,\r\n    Decimals varchar(4) NULL,\r\n    DisplayValue varchar(80) NULL\r\n);\r\n-- Stage invoice lines independently so the balance query remains simple (SQL Server 2008 R2).\r\nCREATE TABLE #EbsInvoiceTargets\r\n(\r\n    EntryID bigint NOT NULL PRIMARY KEY,\r\n    InvoiceKind tinyint NOT NULL\r\n);\r\nCREATE TABLE #EbsInvoiceLines\r\n(\r\n    LineID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,\r\n    EntryID bigint NOT NULL,\r\n    LineText nvarchar(max) NOT NULL\r\n);\r\nCREATE TABLE #EbsInvoiceDetails\r\n(\r\n    EntryID bigint NOT NULL PRIMARY KEY,\r\n    Details nvarchar(max) NULL\r\n);\r\nDECLARE @CommaPos int, @TrimStep int;\r\nIF @ShowBalance=0\r\nBEGIN\r\n    SELECT d.AccountID, d.CurrencyID, e.TheDate, e.ID AS EntryID, d.ID AS DetailID,\r\n           v.Amount, CONVERT(nvarchar(150),c.CurrencyName) AS CurrencyName,\r\n           CONVERT(nvarchar(50),e.DocType) AS DocType, e.DocID,\r\n           CONVERT(nvarchar(max),d.Notes) AS Notes\r\n    INTO #EbsMovements\r\n    FROM dbo.tblEntriesDetails d\r\n    JOIN dbo.tblEntries e ON e.ID=d.ParentID\r\n    JOIN dbo.tblAccounts a ON a.ID=d.AccountID\r\n    JOIN dbo.tblCurrencies c ON c.ID=d.CurrencyID\r\n    CROSS APPLY(SELECT CONVERT(decimal(38,4),d.Amount) AS Amount) AS v\r\n    WHERE (@AccountID IS NULL OR d.AccountID=@AccountID)\r\n      AND (@CurrencyID IS NULL OR d.CurrencyID=@CurrencyID)\r\n      AND e.Debited=1\r\n      AND (@DateFrom IS NULL OR e.TheDate>=@DateFrom)\r\n      AND (@DateTo IS NULL OR e.TheDate<@DateToExclusive)\r\n      AND v.Amount<>0\r\n      AND (@DocType IS NULL OR e.DocType=@DocType)\r\n      AND (@UserID IS NULL OR e.UserID=@UserID)\r\n      AND (@FiscalYear IS NULL OR e.TheYear=@FiscalYear)\r\n      AND (@Side IS NULL OR @Side=0 OR (@Side=1 AND v.Amount<0) OR (@Side=2 AND v.Amount>0))\r\n    OPTION(RECOMPILE);\r\n-- الرصيد السابق مستقل عن @ShowBalance ويظهر عند @WithoutLastBalance=0.\r\n-- استخدام نفس نطاق الرصيد السابق في مسار حساب الرصيد؛ لا يتأثر بمرشح @Side.\r\nIF (@WithoutLastBalance IS NULL OR @WithoutLastBalance=0) AND @DateFrom IS NOT NULL\r\nBEGIN\r\n    INSERT #EbsMovements(AccountID,CurrencyID,TheDate,EntryID,DetailID,Amount,CurrencyName,DocType,DocID,Notes)\r\n    SELECT op.AccountID,op.CurrencyID,CONVERT(datetime,'17530101'),CONVERT(bigint,0),CONVERT(bigint,0),\r\n           op.Amount,CONVERT(nvarchar(150),c.CurrencyName),N'',NULL,N'رصيد سابق'\r\n    FROM\r\n    (\r\n        SELECT d.AccountID,d.CurrencyID,SUM(CONVERT(decimal(38,4),d.Amount)) AS Amount\r\n        FROM dbo.tblEntriesDetails d\r\n        JOIN dbo.tblEntries e ON e.ID=d.ParentID\r\n        LEFT JOIN dbo.tblAccounts a ON a.ID=d.AccountID\r\n        LEFT JOIN dbo.tblCurrencies c ON c.ID=d.CurrencyID\r\n        WHERE (@AccountID IS NULL OR d.AccountID=@AccountID)\r\n          AND (@CurrencyID IS NULL OR d.CurrencyID=@CurrencyID)\r\n          AND e.Debited=1 AND e.TheDate<@DateFrom\r\n          AND (@DocType IS NULL OR e.DocType=@DocType)\r\n          AND (@UserID IS NULL OR e.UserID=@UserID)\r\n          AND (@AccountID IS NOT NULL OR a.ID IS NOT NULL)\r\n          AND (@CurrencyID IS NOT NULL OR c.ID IS NOT NULL)\r\n          AND d.Amount IS NOT NULL\r\n        GROUP BY d.AccountID,d.CurrencyID\r\n    ) op\r\n    JOIN dbo.tblCurrencies c ON c.ID=op.CurrencyID\r\n    WHERE op.Amount<>0\r\n      AND (@AccountID IS NULL OR EXISTS(SELECT 1 FROM dbo.tblAccounts WHERE ID=@AccountID))\r\n      AND (@CurrencyID IS NULL OR EXISTS(SELECT 1 FROM dbo.tblCurrencies WHERE ID=@CurrencyID))\r\n    OPTION(RECOMPILE);\r\nEND;\r\n-- إجماليات الحركات الظاهرة لكل عملة (دون خلط العملات).\r\nSELECT CurrencyID,\r\n       SUM(CASE WHEN Amount<0 THEN ABS(Amount) ELSE CONVERT(decimal(38,4),0) END) AS TotalDebit,\r\n       SUM(CASE WHEN Amount>0 THEN Amount ELSE CONVERT(decimal(38,4),0) END) AS TotalCredit\r\nINTO #EbsCurrencyTotals\r\nFROM #EbsMovements\r\nGROUP BY CurrencyID;\r\nINSERT #EbsFmt5(Value)\r\nSELECT Value FROM\r\n(\r\n    SELECT ABS(Amount) AS Value FROM #EbsMovements\r\n    UNION\r\n    SELECT TotalDebit FROM #EbsCurrencyTotals\r\n    UNION\r\n    SELECT TotalCredit FROM #EbsCurrencyTotals\r\n    UNION\r\n    SELECT ABS(TotalCredit-TotalDebit) FROM #EbsCurrencyTotals\r\n) fmt;\r\n-- Formatting runs in separate simple statements; no nested expression expansion.\r\nUPDATE #EbsFmt5\r\nSET Grouped = REVERSE(LEFT(CONVERT(varchar(60), Value), CHARINDEX('.', CONVERT(varchar(60), Value))-1)),\r\n    Decimals = RIGHT(CONVERT(varchar(60), Value),4);\r\nSET @CommaPos = 4;\r\nWHILE @CommaPos <= 44\r\nBEGIN\r\n    UPDATE #EbsFmt5 SET Grouped = STUFF(Grouped,@CommaPos,0,',')\r\n    WHERE LEN(Grouped) >= @CommaPos;\r\n    SET @CommaPos = @CommaPos + 4;\r\nEND;\r\nSET @TrimStep = 0;\r\nWHILE @TrimStep < 4\r\nBEGIN\r\n    UPDATE #EbsFmt5 SET Decimals = LEFT(Decimals,LEN(Decimals)-1)\r\n    WHERE RIGHT(Decimals,1)='0';\r\n    SET @TrimStep = @TrimStep + 1;\r\nEND;\r\nUPDATE #EbsFmt5\r\nSET DisplayValue = CASE WHEN Value=0 THEN ''\r\n     ELSE REVERSE(Grouped)+CASE WHEN Decimals='' THEN '' ELSE '.'+Decimals END END;\r\nIF ISNULL(@ShowInvoiceDetails,0)=1\r\nBEGIN\r\n    INSERT #EbsInvoiceTargets(EntryID,InvoiceKind)\r\n    SELECT DISTINCT q.EntryID,\r\n           CASE WHEN q.DocType LIKE N'فاتورة مشتريات%' THEN 1\r\n                WHEN q.DocType=N'عمليات البيع اليومية' THEN 2\r\n                WHEN q.DocType=N'فاتورة توريد مشتقات' THEN 3 END\r\n    FROM #EbsMovements AS q\r\n    WHERE q.EntryID IS NOT NULL\r\n      AND (q.DocType LIKE N'فاتورة مشتريات%'\r\n        OR q.DocType=N'عمليات البيع اليومية'\r\n        OR q.DocType=N'فاتورة توريد مشتقات');\r\n    -- فواتير المشتريات وفواتير توريد المشتقات\r\n    INSERT #EbsInvoiceLines(EntryID,LineText)\r\n    SELECT t.EntryID,\r\n           NCHAR(10)+N'-'+CONVERT(varchar(64), CAST(ABS(SUM(sd.quitity)) AS decimal(38,18)))\r\n           +N' لتر '+CONVERT(nvarchar(max),m.materialName)\r\n           +N' من سعر '+CONVERT(nvarchar(60),sd.price)\r\n    FROM #EbsInvoiceTargets t\r\n    JOIN dbo.tblStation_EntriesDetails sd ON sd.EntryID=t.EntryID\r\n    JOIN dbo.tblMaterials m ON m.id=sd.materialID\r\n    WHERE t.InvoiceKind IN (1,3)\r\n    GROUP BY t.EntryID,m.materialName,sd.price;\r\n    -- عمليات البيع اليومية\r\n    INSERT #EbsInvoiceLines(EntryID,LineText)\r\n    SELECT t.EntryID,\r\n           NCHAR(10)+N'-'+CONVERT(varchar(64), CAST(ABS(SUM(ds.deff)) AS decimal(38,18)))\r\n           +N' لتر '+CONVERT(nvarchar(max),m.materialName)\r\n           +N' من سعر '+CONVERT(nvarchar(60),ds.price)\r\n    FROM #EbsInvoiceTargets t\r\n    JOIN dbo.tblStation_Entries se ON se.EntryID=t.EntryID\r\n    JOIN dbo.tblStation_DailySalse ds ON ds.st_entryID=se.id\r\n    JOIN dbo.tblMaterials m ON m.id=ds.materialID\r\n    WHERE t.InvoiceKind=2\r\n    GROUP BY t.EntryID,m.materialName,ds.price;\r\n    -- FOR XML PATH(TYPE) يحفظ الأحرف مثل & و < داخل أسماء المواد.\r\n    INSERT #EbsInvoiceDetails(EntryID,Details)\r\n    SELECT t.EntryID,\r\n           (SELECT ln.LineText AS [text()]\r\n            FROM #EbsInvoiceLines ln\r\n            WHERE ln.EntryID=t.EntryID\r\n            ORDER BY ln.LineID\r\n            FOR XML PATH(''),TYPE).value('.','nvarchar(max)')\r\n    FROM #EbsInvoiceTargets t\r\n    WHERE EXISTS (SELECT 1 FROM #EbsInvoiceLines ln WHERE ln.EntryID=t.EntryID);\r\nEND;\r\n-- تحويل الأعمدة غير النصية إلى نص في المخرجات فقط، لتظهر خلايا الملخص '' وليس NULL.\r\nSELECT CASE WHEN m.Amount<0 THEN f.DisplayValue ELSE '' END AS [مدين],\r\n       CASE WHEN m.Amount>0 THEN f.DisplayValue ELSE '' END AS [دائن],\r\n       m.CurrencyName AS [العملة],m.DocType AS [العملية],\r\n       ISNULL(CONVERT(nvarchar(30),m.DocID),N'') AS [رقمها],\r\n       ISNULL(CONVERT(nvarchar(23),m.TheDate,103),N'') AS [التاريخ],\r\n       ISNULL(CASE WHEN ISNULL(@ShowInvoiceDetails,0)=1 AND inv.EntryID IS NOT NULL\r\n            THEN COALESCE(m.Notes,N'')+COALESCE(inv.Details,N'')\r\n            ELSE m.Notes END,N'') AS [البيان],\r\n       ISNULL(m.CurrencyName,N'') AS [Currency],\r\n       N'0' AS [Conf],\r\n       CASE WHEN m.EntryID=0 AND m.DetailID=0 AND m.TheDate=CONVERT(datetime,'17530101') THEN N'' ELSE ISNULL(CONVERT(nvarchar(30),m.EntryID),N'') END AS [EntryID],\r\n       m.CurrencyID AS SortCurrencyID,CONVERT(tinyint,0) AS SortKind,\r\n       m.AccountID AS SortAccountID,m.TheDate AS SortDate,m.EntryID AS SortEntryID,m.DetailID AS SortDetailID\r\nINTO #EbsDisplayMain\r\nFROM #EbsMovements m\r\nLEFT JOIN #EbsInvoiceDetails inv ON inv.EntryID=m.EntryID\r\nJOIN #EbsFmt5 f ON f.Value=ABS(m.Amount)\r\nOPTION(RECOMPILE);\r\nSELECT [مدين],[دائن],[العملة],[العملية],[رقمها],[التاريخ],[البيان],[Currency],[Conf],[EntryID]\r\nFROM\r\n(\r\n    SELECT [مدين],[دائن],[العملة],[العملية],[رقمها],[التاريخ],[البيان],[Currency],[Conf],[EntryID],\r\n           SortCurrencyID,SortKind,SortAccountID,SortDate,SortEntryID,SortDetailID\r\n    FROM #EbsDisplayMain\r\n    UNION ALL\r\n    SELECT CASE WHEN t.TotalDebit=0 THEN '' ELSE debitFmt.DisplayValue END,\r\n           CASE WHEN t.TotalCredit=0 THEN '' ELSE creditFmt.DisplayValue END,\r\n           N'الاجمالي',N'',N'',N'',N'',ISNULL(CONVERT(nvarchar(150),c.CurrencyName),N''),N'',N'',\r\n           t.CurrencyID,CONVERT(tinyint,1),CONVERT(bigint,0),CONVERT(datetime,'17530101'),CONVERT(bigint,0),CONVERT(bigint,0)\r\n    FROM #EbsCurrencyTotals t\r\n    JOIN #EbsFmt5 debitFmt ON debitFmt.Value=t.TotalDebit\r\n    JOIN #EbsFmt5 creditFmt ON creditFmt.Value=t.TotalCredit\r\n    JOIN dbo.tblCurrencies c ON c.ID=t.CurrencyID\r\n    UNION ALL\r\n    SELECT CASE WHEN t.TotalDebit>t.TotalCredit THEN diffFmt.DisplayValue ELSE '' END,\r\n           CASE WHEN t.TotalCredit>t.TotalDebit THEN diffFmt.DisplayValue ELSE '' END,\r\n           N'الرصيد',N'',N'',N'',N'',ISNULL(CONVERT(nvarchar(150),c.CurrencyName),N''),N'',N'',\r\n           t.CurrencyID,CONVERT(tinyint,2),CONVERT(bigint,0),CONVERT(datetime,'17530101'),CONVERT(bigint,0),CONVERT(bigint,0)\r\n    FROM #EbsCurrencyTotals t\r\n    JOIN #EbsFmt5 diffFmt ON diffFmt.Value=ABS(t.TotalCredit-t.TotalDebit)\r\n    JOIN dbo.tblCurrencies c ON c.ID=t.CurrencyID\r\n) result\r\nORDER BY SortCurrencyID,SortKind,SortAccountID,SortDate,SortEntryID,SortDetailID\r\nOPTION(RECOMPILE);\r\nDROP TABLE #EbsDisplayMain;\r\nDROP TABLE #EbsCurrencyTotals;\r\nDROP TABLE #EbsInvoiceDetails;\r\nDROP TABLE #EbsInvoiceLines;\r\nDROP TABLE #EbsInvoiceTargets;\r\nDROP TABLE #EbsFmt5;\r\nDROP TABLE #EbsMovements;\r\nRETURN;\r\nEND;\r\nDECLARE @RoundPower float = POWER(CONVERT(float,10),ISNULL(@RoundDigits,0));\r\nDECLARE @ScopeExists bit;\r\nSET @ScopeExists=CASE\r\n    WHEN (@AccountID IS NULL OR EXISTS(SELECT 1 FROM dbo.tblAccounts WHERE ID=@AccountID))\r\n     AND (@CurrencyID IS NULL OR EXISTS(SELECT 1 FROM dbo.tblCurrencies WHERE ID=@CurrencyID))\r\n    THEN 1 ELSE 0 END;\r\nCREATE TABLE #EbsStatementRows5\r\n(\r\n    AccountID bigint NOT NULL,CurrencyID bigint NOT NULL,\r\n    RowKind tinyint NOT NULL,DetailID bigint NOT NULL,EntryID bigint NOT NULL,\r\n    TheDate datetime NULL,Amount decimal(38,4) NOT NULL,\r\n    DocType nvarchar(50) COLLATE DATABASE_DEFAULT NULL,DocID bigint NULL,\r\n    Notes nvarchar(max) COLLATE DATABASE_DEFAULT NULL,\r\n    BalanceConforming decimal(38,6) NULL\r\n);\r\nBEGIN TRY\r\nCREATE TABLE #EbsStatementConforming5\r\n(\r\n    AccountID bigint NOT NULL,CurrencyID bigint NOT NULL,EntryID bigint NOT NULL,\r\n    Balance decimal(38,6) NULL\r\n);\r\nIF (@IncludeConformingNotes IS NULL OR @IncludeConformingNotes=1)\r\n   AND OBJECT_ID('dbo.tblConforming','U') IS NOT NULL\r\n   AND COL_LENGTH('dbo.tblConforming','ID') IS NOT NULL\r\n   AND COL_LENGTH('dbo.tblConforming','AccountID') IS NOT NULL\r\n   AND COL_LENGTH('dbo.tblConforming','CurrencyID') IS NOT NULL\r\n   AND COL_LENGTH('dbo.tblConforming','EntryID') IS NOT NULL\r\n   AND COL_LENGTH('dbo.tblConforming','Balance') IS NOT NULL\r\nBEGIN\r\n    DECLARE @ConformingSql nvarchar(max)=N'\r\n    ;WITH Latest AS\r\n    (\r\n        SELECT AccountID,CurrencyID,EntryID,Balance,\r\n               ROW_NUMBER() OVER(PARTITION BY AccountID,CurrencyID,EntryID ORDER BY ID DESC) AS rn\r\n        FROM dbo.tblConforming\r\n        WHERE (@AccountID IS NULL OR AccountID=@AccountID)\r\n          AND (@CurrencyID IS NULL OR CurrencyID=@CurrencyID)\r\n          AND AccountID IS NOT NULL AND CurrencyID IS NOT NULL AND EntryID IS NOT NULL\r\n    )\r\n    INSERT #EbsStatementConforming5(AccountID,CurrencyID,EntryID,Balance)\r\n    SELECT AccountID,CurrencyID,EntryID,CONVERT(decimal(38,6),Balance)\r\n    FROM Latest WHERE rn=1\r\n    OPTION(RECOMPILE);';\r\n    EXEC sys.sp_executesql @ConformingSql,N'@AccountID bigint,@CurrencyID bigint',\r\n         @AccountID=@AccountID,@CurrencyID=@CurrencyID;\r\nEND;\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_Conforming\r\nON #EbsStatementConforming5(AccountID,CurrencyID,EntryID);\r\n;WITH Opening AS\r\n(\r\n    -- تحويل كل مبلغ قبل SUM يجعل الرصيد السابق يستخدم دقة الحركات نفسها.\r\n    SELECT d.AccountID,d.CurrencyID,SUM(v.Amount) AS Amount\r\n    FROM dbo.tblEntriesDetails AS d\r\n    JOIN dbo.tblEntries AS e ON e.ID = d.ParentID\r\n    CROSS APPLY(SELECT CONVERT(decimal(38,4),d.Amount) AS Amount) AS v\r\n    LEFT JOIN dbo.tblAccounts AS a ON a.ID=d.AccountID\r\n    LEFT JOIN dbo.tblCurrencies AS c ON c.ID=d.CurrencyID\r\n    WHERE (@WithoutLastBalance IS NULL OR @WithoutLastBalance = 0)\r\n      AND @DateFrom IS NOT NULL\r\n      AND (@AccountID IS NULL OR d.AccountID = @AccountID)\r\n      AND (@CurrencyID IS NULL OR d.CurrencyID = @CurrencyID)\r\n      AND e.Debited = 1 AND e.TheDate < @DateFrom\r\n      AND (@DocType IS NULL OR e.DocType = @DocType)\r\n      AND (@UserID IS NULL OR e.UserID = @UserID)\r\n      -- تحفظ وجود الحساب والعملة حتى مع القيود الخارجية غير الموثوقة.\r\n      AND @ScopeExists=1\r\n      AND (@AccountID IS NOT NULL OR a.ID IS NOT NULL)\r\n      AND (@CurrencyID IS NOT NULL OR c.ID IS NOT NULL)\r\n      AND v.Amount IS NOT NULL\r\n    GROUP BY d.AccountID,d.CurrencyID\r\n)\r\nINSERT #EbsStatementRows5\r\n  (AccountID,CurrencyID,RowKind,DetailID,EntryID,TheDate,Amount,DocType,DocID,Notes,BalanceConforming)\r\nSELECT AccountID,CurrencyID,0,0,0,CONVERT(datetime,'17530101'),Amount,'',0,N'رصيد سابق',0\r\nFROM Opening WHERE Amount<>0\r\nUNION ALL\r\nSELECT d.AccountID,d.CurrencyID,1,d.ID,e.ID,e.TheDate,v.Amount,e.DocType,e.DocID,\r\n       CONVERT(nvarchar(max),d.Notes),cf.Balance\r\nFROM dbo.tblEntriesDetails d\r\nJOIN dbo.tblEntries e ON e.ID=d.ParentID\r\nCROSS APPLY(SELECT CONVERT(decimal(38,4),d.Amount) AS Amount) AS v\r\nLEFT JOIN dbo.tblAccounts a ON a.ID=d.AccountID\r\nLEFT JOIN dbo.tblCurrencies c ON c.ID=d.CurrencyID\r\nLEFT JOIN #EbsStatementConforming5 cf ON cf.EntryID=e.ID AND cf.AccountID=d.AccountID AND cf.CurrencyID=d.CurrencyID\r\nWHERE (@AccountID IS NULL OR d.AccountID=@AccountID)\r\n  AND (@CurrencyID IS NULL OR d.CurrencyID=@CurrencyID)\r\n  AND e.Debited=1\r\n  AND (@DateFrom IS NULL OR e.TheDate>=@DateFrom)\r\n  AND (@DateTo IS NULL OR e.TheDate<@DateToExclusive)\r\n  AND v.Amount<>0\r\n  AND (@DocType IS NULL OR e.DocType=@DocType)\r\n  AND (@UserID IS NULL OR e.UserID=@UserID)\r\n  AND (@FiscalYear IS NULL OR e.TheYear=@FiscalYear)\r\n  AND (@Side IS NULL OR @Side=0 OR (@Side=1 AND v.Amount<0) OR (@Side=2 AND v.Amount>0))\r\n  AND @ScopeExists=1\r\n  AND (@AccountID IS NOT NULL OR a.ID IS NOT NULL)\r\n  AND (@CurrencyID IS NOT NULL OR c.ID IS NOT NULL)\r\nOPTION(RECOMPILE);\r\nIF ISNULL(@ShowInvoiceDetails,0)=1\r\nBEGIN\r\n    INSERT #EbsInvoiceTargets(EntryID,InvoiceKind)\r\n    SELECT DISTINCT q.EntryID,\r\n           CASE WHEN q.DocType LIKE N'فاتورة مشتريات%' THEN 1\r\n                WHEN q.DocType=N'عمليات البيع اليومية' THEN 2\r\n                WHEN q.DocType=N'فاتورة توريد مشتقات' THEN 3 END\r\n    FROM #EbsStatementRows5 AS q\r\n    WHERE q.RowKind=1\r\n      AND (q.DocType LIKE N'فاتورة مشتريات%'\r\n        OR q.DocType=N'عمليات البيع اليومية'\r\n        OR q.DocType=N'فاتورة توريد مشتقات');\r\n    -- فواتير المشتريات وفواتير توريد المشتقات\r\n    INSERT #EbsInvoiceLines(EntryID,LineText)\r\n    SELECT t.EntryID,\r\n           NCHAR(10)+N'-'+CONVERT(varchar(64), CAST(ABS(SUM(sd.quitity)) AS decimal(38,18)))\r\n           +N' لتر '+CONVERT(nvarchar(max),m.materialName)\r\n           +N' من سعر '+CONVERT(nvarchar(60),sd.price)\r\n    FROM #EbsInvoiceTargets t\r\n    JOIN dbo.tblStation_EntriesDetails sd ON sd.EntryID=t.EntryID\r\n    JOIN dbo.tblMaterials m ON m.id=sd.materialID\r\n    WHERE t.InvoiceKind IN (1,3)\r\n    GROUP BY t.EntryID,m.materialName,sd.price;\r\n    -- عمليات البيع اليومية\r\n    INSERT #EbsInvoiceLines(EntryID,LineText)\r\n    SELECT t.EntryID,\r\n           NCHAR(10)+N'-'+CONVERT(varchar(64), CAST(ABS(SUM(ds.deff)) AS decimal(38,18)))\r\n           +N' لتر '+CONVERT(nvarchar(max),m.materialName)\r\n           +N' من سعر '+CONVERT(nvarchar(60),ds.price)\r\n    FROM #EbsInvoiceTargets t\r\n    JOIN dbo.tblStation_Entries se ON se.EntryID=t.EntryID\r\n    JOIN dbo.tblStation_DailySalse ds ON ds.st_entryID=se.id\r\n    JOIN dbo.tblMaterials m ON m.id=ds.materialID\r\n    WHERE t.InvoiceKind=2\r\n    GROUP BY t.EntryID,m.materialName,ds.price;\r\n    -- FOR XML PATH(TYPE) يحفظ الأحرف مثل & و < داخل أسماء المواد.\r\n    INSERT #EbsInvoiceDetails(EntryID,Details)\r\n    SELECT t.EntryID,\r\n           (SELECT ln.LineText AS [text()]\r\n            FROM #EbsInvoiceLines ln\r\n            WHERE ln.EntryID=t.EntryID\r\n            ORDER BY ln.LineID\r\n            FOR XML PATH(''),TYPE).value('.','nvarchar(max)')\r\n    FROM #EbsInvoiceTargets t\r\n    WHERE EXISTS (SELECT 1 FROM #EbsInvoiceLines ln WHERE ln.EntryID=t.EntryID);\r\nEND;\r\nDECLARE @BlockSize bigint = 32;\r\n;WITH Ordered AS\r\n(\r\n    SELECT ROW_NUMBER() OVER(PARTITION BY AccountID,CurrencyID ORDER BY RowKind,TheDate,EntryID,DetailID) AS RowNo,\r\n           DENSE_RANK() OVER(ORDER BY AccountID,CurrencyID) AS GroupNo,\r\n           AccountID,CurrencyID,\r\n           RowKind,DetailID,EntryID,TheDate,Amount,BalanceConforming,\r\n           CONVERT(decimal(38,0),ROUND(Amount,0,1))*CONVERT(decimal(5,0),10000)\r\n           + CONVERT(decimal(38,0),(Amount % 1)*10000) AS AmountUnits\r\n    FROM #EbsStatementRows5\r\n)\r\nSELECT AccountID,CurrencyID,GroupNo,RowNo,(RowNo-1)/@BlockSize AS BlockNo,\r\n       RowKind,DetailID,EntryID,TheDate,Amount,BalanceConforming,AmountUnits\r\nINTO #EbsStatementNumbers\r\nFROM Ordered\r\nOPTION(RECOMPILE,MAXDOP 1);\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_Number\r\nON #EbsStatementNumbers(GroupNo,RowNo) WITH(MAXDOP=1);\r\nCREATE NONCLUSTERED INDEX IX_EbsStatement_Block\r\nON #EbsStatementNumbers(GroupNo,BlockNo,RowNo) INCLUDE(AmountUnits) WITH(MAXDOP=1);\r\n-- فهرس منفصل يربط البيان بعد الحساب؛ لا يدخل نص البيان في فرز الرصيد.\r\nCREATE UNIQUE NONCLUSTERED INDEX IX_EbsStatement_Display\r\nON #EbsStatementRows5(AccountID,CurrencyID,RowKind,EntryID,DetailID) WITH(MAXDOP=1);\r\nSELECT GroupNo,BlockNo,SUM(AmountUnits) AS TotalUnits\r\nINTO #EbsStatementBlocks\r\nFROM #EbsStatementNumbers\r\nGROUP BY GroupNo,BlockNo\r\nOPTION(MAXDOP 1);\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_BlockTotal\r\nON #EbsStatementBlocks(GroupNo,BlockNo) WITH(MAXDOP=1);\r\n;WITH BlockCarry AS\r\n(\r\n    SELECT GroupNo,BlockNo,TotalUnits,CONVERT(decimal(38,0),0) AS PriorUnits\r\n    FROM #EbsStatementBlocks WHERE BlockNo=0\r\n    UNION ALL\r\n    SELECT b.GroupNo,b.BlockNo,b.TotalUnits,c.PriorUnits+c.TotalUnits\r\n    FROM BlockCarry c\r\n    JOIN #EbsStatementBlocks b ON b.GroupNo=c.GroupNo AND b.BlockNo=c.BlockNo+1\r\n)\r\nSELECT GroupNo,BlockNo,PriorUnits INTO #EbsStatementCarry\r\nFROM BlockCarry\r\nOPTION(MAXRECURSION 0,MAXDOP 1);\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_Carry\r\nON #EbsStatementCarry(GroupNo,BlockNo) WITH(MAXDOP=1);\r\n-- أقصى عدد صفوف في هذا الجمع 32 لكل حركة، مهما كبر حجم الكشف.\r\nSELECT n.GroupNo,n.RowNo,n.BlockNo,x.WithinUnits\r\nINTO #EbsStatementWithin\r\nFROM #EbsStatementNumbers n\r\nCROSS APPLY\r\n(\r\n    SELECT SUM(b.AmountUnits) AS WithinUnits\r\n    FROM\r\n    (\r\n        SELECT TOP(@BlockSize) p.AmountUnits\r\n        FROM #EbsStatementNumbers p\r\n        WHERE p.GroupNo=n.GroupNo AND p.BlockNo=n.BlockNo AND p.RowNo<=n.RowNo\r\n        ORDER BY p.RowNo DESC\r\n    ) b\r\n) x\r\nOPTION(RECOMPILE,MAXDOP 1);\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_Within\r\nON #EbsStatementWithin(GroupNo,RowNo) WITH(MAXDOP=1);\r\n-- اسم كل عملة يجلب مرة، ثم يعرض قبل التاريخ حتى عند تحديد مرشح العملة.\r\nSELECT n.CurrencyID,c.CurrencyName\r\nINTO #EbsStatementCurrencies\r\nFROM (SELECT CurrencyID FROM #EbsStatementNumbers GROUP BY CurrencyID) n\r\nJOIN dbo.tblCurrencies c ON c.ID=n.CurrencyID;\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_Currency ON #EbsStatementCurrencies(CurrencyID);\r\n;WITH Running AS\r\n(\r\n    SELECT n.*,nx.EntryID AS NextEntryID,\r\n           CONVERT(decimal(38,4),(c.PriorUnits+w.WithinUnits)*CONVERT(decimal(5,4),0.0001)) AS SignedBalance\r\n    FROM #EbsStatementNumbers n\r\n    JOIN #EbsStatementWithin w ON w.GroupNo=n.GroupNo AND w.RowNo=n.RowNo\r\n    JOIN #EbsStatementCarry c ON c.GroupNo=n.GroupNo AND c.BlockNo=n.BlockNo\r\n    LEFT JOIN #EbsStatementNumbers nx ON nx.GroupNo=n.GroupNo AND nx.RowNo=n.RowNo+1\r\n)\r\nSELECT * INTO #EbsRunning FROM Running OPTION(RECOMPILE,MAXDOP 1);\r\n-- إجماليات السجلات الظاهرة للعملة، بما فيها سطر الرصيد السابق إذا ظهر.\r\nSELECT CurrencyID,\r\n       SUM(CASE WHEN Amount<0 THEN ABS(Amount) ELSE CONVERT(decimal(38,4),0) END) AS TotalDebit,\r\n       SUM(CASE WHEN Amount>0 THEN Amount ELSE CONVERT(decimal(38,4),0) END) AS TotalCredit\r\nINTO #EbsCurrencyTotalsBalance\r\nFROM #EbsRunning\r\nGROUP BY CurrencyID;\r\nINSERT #EbsFmt5(Value)\r\nSELECT Value FROM\r\n(\r\n    SELECT ABS(Amount) AS Value FROM #EbsRunning\r\n    UNION\r\n    SELECT ABS(SignedBalance) FROM #EbsRunning\r\n    UNION\r\n    SELECT TotalDebit FROM #EbsCurrencyTotalsBalance\r\n    UNION\r\n    SELECT TotalCredit FROM #EbsCurrencyTotalsBalance\r\n    UNION\r\n    SELECT ABS(TotalCredit-TotalDebit) FROM #EbsCurrencyTotalsBalance\r\n) x;\r\n-- Formatting runs in separate simple statements; no nested expression expansion.\r\nUPDATE #EbsFmt5\r\nSET Grouped = REVERSE(LEFT(CONVERT(varchar(60), Value), CHARINDEX('.', CONVERT(varchar(60), Value))-1)),\r\n    Decimals = RIGHT(CONVERT(varchar(60), Value),4);\r\nSET @CommaPos = 4;\r\nWHILE @CommaPos <= 44\r\nBEGIN\r\n    UPDATE #EbsFmt5 SET Grouped = STUFF(Grouped,@CommaPos,0,',')\r\n    WHERE LEN(Grouped) >= @CommaPos;\r\n    SET @CommaPos = @CommaPos + 4;\r\nEND;\r\nSET @TrimStep = 0;\r\nWHILE @TrimStep < 4\r\nBEGIN\r\n    UPDATE #EbsFmt5 SET Decimals = LEFT(Decimals,LEN(Decimals)-1)\r\n    WHERE RIGHT(Decimals,1)='0';\r\n    SET @TrimStep = @TrimStep + 1;\r\nEND;\r\nUPDATE #EbsFmt5\r\nSET DisplayValue = CASE WHEN Value=0 THEN ''\r\n     ELSE REVERSE(Grouped)+CASE WHEN Decimals='' THEN '' ELSE '.'+Decimals END END;\r\nSELECT\r\n    r.CurrencyID AS SortCurrencyID, CONVERT(tinyint,0) AS SortKind, r.AccountID AS SortAccountID, r.RowNo AS SortRowNo,\r\n    CASE WHEN r.Amount<0 THEN fa.DisplayValue ELSE '' END AS [مدين],\r\n    CASE WHEN r.Amount>0 THEN fa.DisplayValue ELSE '' END AS [دائن],\r\n    CASE WHEN r.SignedBalance=0 THEN '' ELSE fb.DisplayValue END AS [الرصيد],\r\n    CASE WHEN r.SignedBalance>0 THEN N'له' WHEN r.SignedBalance<0 THEN N'عليه' ELSE N'صفر' END AS [حالته],\r\n    CONVERT(nvarchar(150),cx.CurrencyName) AS [العملة],\r\n    ISNULL(s.DocType,N'') AS [العملية],ISNULL(CONVERT(nvarchar(30),s.DocID),N'') AS [رقمها],\r\n    CASE WHEN r.RowKind=1 THEN ISNULL(CONVERT(nvarchar(23),r.TheDate,103),N'') ELSE N'' END AS [التاريخ],\r\n    ISNULL(CASE WHEN r.RowKind=0 THEN CONVERT(nvarchar(max),N'رصيد سابق')\r\n      WHEN cf.Balance IS NULL THEN\r\n        CASE WHEN ISNULL(@ShowInvoiceDetails,0)=1 AND inv.EntryID IS NOT NULL\r\n             THEN COALESCE(s.Notes,N'') ELSE s.Notes END\r\n      WHEN (@RoundDigits IS NULL AND cf.Balance=ABS(r.SignedBalance))\r\n        OR (@RoundDigits IS NOT NULL AND rounded.ConformingValue=rounded.StatementValue)\r\n        THEN N'الرصيد مطابق/'+COALESCE(s.Notes,N'')\r\n      ELSE N'خطأ في الرصيد المطابق/'+COALESCE(s.Notes,N'') END\r\n      + CASE WHEN ISNULL(@ShowInvoiceDetails,0)=1 THEN COALESCE(inv.Details,N'') ELSE N'' END,N'') AS [البيان],\r\n    ISNULL(CONVERT(nvarchar(150),cx.CurrencyName),N'') AS [Currency],\r\n    -- 0: لا توجد مطابقة لهذا السجل، 1: خطأ، 2: مطابق.\r\n    -- ت\u064fفحص المطابقة في آخر سطر تفصيلي للقيد وفق منطق البيان الأصلي.\r\n    CONVERT(nvarchar(1),\r\n      CASE WHEN cf.Balance IS NULL THEN 0\r\n           WHEN (@RoundDigits IS NULL AND cf.Balance=ABS(r.SignedBalance))\r\n             OR (@RoundDigits IS NOT NULL AND rounded.ConformingValue=rounded.StatementValue)\r\n           THEN 2 ELSE 1 END) AS [Conf],\r\n    CASE WHEN r.RowKind=1 THEN CONVERT(nvarchar(30),r.EntryID) ELSE N'' END AS [EntryID]\r\nINTO #EbsDisplayBalance\r\nFROM #EbsRunning r\r\nLEFT JOIN #EbsInvoiceDetails inv ON inv.EntryID=r.EntryID AND r.RowKind=1\r\nJOIN #EbsFmt5 fa ON fa.Value=ABS(r.Amount)\r\nJOIN #EbsFmt5 fb ON fb.Value=ABS(r.SignedBalance)\r\nJOIN #EbsStatementRows5 s ON s.AccountID=r.AccountID AND s.CurrencyID=r.CurrencyID AND s.RowKind=r.RowKind\r\n                       AND s.EntryID=r.EntryID AND s.DetailID=r.DetailID\r\nJOIN #EbsStatementCurrencies cx ON cx.CurrencyID=r.CurrencyID\r\nCROSS APPLY\r\n(\r\n    SELECT CASE WHEN r.RowKind=1\r\n       AND (r.NextEntryID<>r.EntryID OR (r.NextEntryID IS NULL AND r.RowNo>1))\r\n       THEN r.BalanceConforming END AS Balance\r\n) cf\r\nCROSS APPLY (SELECT CONVERT(float,cf.Balance) AS c,\r\n                    CONVERT(float,ABS(r.SignedBalance)) AS b) AS fv\r\nCROSS APPLY (SELECT ABS(fv.c)*@RoundPower AS c,\r\n                    fv.b*@RoundPower AS b) AS scaled\r\nCROSS APPLY (SELECT FLOOR(scaled.c) AS c,FLOOR(scaled.b) AS b) AS whole\r\nCROSS APPLY\r\n(\r\n    SELECT\r\n      CASE WHEN ABS(fv.c) >= 1.0E16 THEN fv.c ELSE SIGN(fv.c) *\r\n        (whole.c + CASE WHEN scaled.c-whole.c > 0.5E0\r\n            OR (scaled.c-whole.c = 0.5E0 AND whole.c-2.0E0*FLOOR(whole.c/2.0E0) = 1.0E0)\r\n            THEN 1.0E0 ELSE 0.0E0 END)/@RoundPower END AS ConformingValue,\r\n      CASE WHEN fv.b >= 1.0E16 THEN fv.b ELSE\r\n        (whole.b + CASE WHEN scaled.b-whole.b > 0.5E0\r\n            OR (scaled.b-whole.b = 0.5E0 AND whole.b-2.0E0*FLOOR(whole.b/2.0E0) = 1.0E0)\r\n            THEN 1.0E0 ELSE 0.0E0 END)/@RoundPower END AS StatementValue\r\n) AS rounded\r\nOPTION(RECOMPILE,MAXDOP 1);\r\nSELECT [مدين],[دائن],[الرصيد],[حالته],[العملة],[العملية],[رقمها],[التاريخ],[البيان],[Currency],[Conf],[EntryID]\r\nFROM\r\n(\r\n    SELECT [مدين],[دائن],[الرصيد],[حالته],[العملة],[العملية],[رقمها],[التاريخ],[البيان],[Currency],[Conf],[EntryID],\r\n           SortCurrencyID,SortKind,SortAccountID,SortRowNo\r\n    FROM #EbsDisplayBalance\r\n    UNION ALL\r\n    SELECT CASE WHEN t.TotalDebit=0 THEN '' ELSE debitFmt.DisplayValue END,\r\n           CASE WHEN t.TotalCredit=0 THEN '' ELSE creditFmt.DisplayValue END,\r\n           N'الاجمالي',N'',N'',N'',N'',N'',N'',ISNULL(CONVERT(nvarchar(150),cx.CurrencyName),N''),N'',N'',\r\n           t.CurrencyID,CONVERT(tinyint,1),CONVERT(bigint,0),CONVERT(bigint,0)\r\n    FROM #EbsCurrencyTotalsBalance t\r\n    JOIN #EbsFmt5 debitFmt ON debitFmt.Value=t.TotalDebit\r\n    JOIN #EbsFmt5 creditFmt ON creditFmt.Value=t.TotalCredit\r\n    JOIN #EbsStatementCurrencies cx ON cx.CurrencyID=t.CurrencyID\r\n    UNION ALL\r\n    SELECT CASE WHEN t.TotalDebit>t.TotalCredit THEN diffFmt.DisplayValue ELSE '' END,\r\n           CASE WHEN t.TotalCredit>t.TotalDebit THEN diffFmt.DisplayValue ELSE '' END,\r\n           N'الرصيد',CASE WHEN t.TotalCredit>t.TotalDebit THEN N'له' WHEN t.TotalDebit>t.TotalCredit THEN N'عليه' ELSE N'صفر' END,\r\n           N'',N'',N'',N'',N'',ISNULL(CONVERT(nvarchar(150),cx.CurrencyName),N''),N'',N'',\r\n           t.CurrencyID,CONVERT(tinyint,2),CONVERT(bigint,0),CONVERT(bigint,0)\r\n    FROM #EbsCurrencyTotalsBalance t\r\n    JOIN #EbsFmt5 diffFmt ON diffFmt.Value=ABS(t.TotalCredit-t.TotalDebit)\r\n    JOIN #EbsStatementCurrencies cx ON cx.CurrencyID=t.CurrencyID\r\n) result\r\nORDER BY SortCurrencyID,SortKind,SortAccountID,SortRowNo\r\nOPTION(RECOMPILE,MAXDOP 1);\r\nDROP TABLE #EbsDisplayBalance;\r\nDROP TABLE #EbsCurrencyTotalsBalance;\r\nDROP TABLE #EbsInvoiceDetails;\r\nDROP TABLE #EbsInvoiceLines;\r\nDROP TABLE #EbsInvoiceTargets;\r\nDROP TABLE #EbsFmt5;\r\nDROP TABLE #EbsRunning;\r\nDROP TABLE #EbsStatementRows5;\r\nDROP TABLE #EbsStatementConforming5;\r\nDROP TABLE #EbsStatementNumbers;\r\nDROP TABLE #EbsStatementBlocks;\r\nDROP TABLE #EbsStatementCarry;\r\nDROP TABLE #EbsStatementWithin;\r\nDROP TABLE #EbsStatementCurrencies;\r\nEND TRY\r\nBEGIN CATCH\r\n    IF OBJECT_ID('tempdb..#EbsInvoiceDetails') IS NOT NULL DROP TABLE #EbsInvoiceDetails;\r\n    IF OBJECT_ID('tempdb..#EbsInvoiceLines') IS NOT NULL DROP TABLE #EbsInvoiceLines;\r\n    IF OBJECT_ID('tempdb..#EbsInvoiceTargets') IS NOT NULL DROP TABLE #EbsInvoiceTargets;\r\n    IF OBJECT_ID('tempdb..#EbsDisplayBalance') IS NOT NULL DROP TABLE #EbsDisplayBalance;\r\n    IF OBJECT_ID('tempdb..#EbsCurrencyTotalsBalance') IS NOT NULL DROP TABLE #EbsCurrencyTotalsBalance;\r\n    IF OBJECT_ID('tempdb..#EbsFmt5') IS NOT NULL DROP TABLE #EbsFmt5;\r\n    IF OBJECT_ID('tempdb..#EbsRunning') IS NOT NULL DROP TABLE #EbsRunning;\r\n    IF OBJECT_ID('tempdb..#EbsStatementRows5') IS NOT NULL DROP TABLE #EbsStatementRows5;\r\n    IF OBJECT_ID('tempdb..#EbsStatementConforming5') IS NOT NULL DROP TABLE #EbsStatementConforming5;\r\n    IF OBJECT_ID('tempdb..#EbsStatementNumbers') IS NOT NULL DROP TABLE #EbsStatementNumbers;\r\n    IF OBJECT_ID('tempdb..#EbsStatementBlocks') IS NOT NULL DROP TABLE #EbsStatementBlocks;\r\n    IF OBJECT_ID('tempdb..#EbsStatementCarry') IS NOT NULL DROP TABLE #EbsStatementCarry;\r\n    IF OBJECT_ID('tempdb..#EbsStatementWithin') IS NOT NULL DROP TABLE #EbsStatementWithin;\r\n    IF OBJECT_ID('tempdb..#EbsStatementCurrencies') IS NOT NULL DROP TABLE #EbsStatementCurrencies;\r\n    DECLARE @ErrorText nvarchar(2048),@ErrorNumber int,@ErrorLine int;\r\n    SELECT @ErrorText=ERROR_MESSAGE(),@ErrorNumber=ERROR_NUMBER(),@ErrorLine=ERROR_LINE();\r\n    RAISERROR(N'%s (SQL error %d, line %d)',16,1,@ErrorText,@ErrorNumber,@ErrorLine);\r\n    RETURN;\r\nEND CATCH;\r\n\r\n\r\n\r\n";
		}

		private static void MarkStatementSummaries(DataTable table)
		{
			if (!table.Columns.Contains("البيان")) return;
			bool hasEntry = table.Columns.Contains("EntryID");
			foreach (DataRow row in table.Rows)
			{
				// The statement projection gives only real documents a date and entry number.
				bool noDate = table.Columns.Contains("التاريخ") && string.IsNullOrWhiteSpace(Convert.ToString(row["التاريخ"]));
				bool noEntry = hasEntry && string.IsNullOrWhiteSpace(Convert.ToString(row["EntryID"]));
				if (noDate && (noEntry || Convert.ToString(row["البيان"]).Trim() == "رصيد سابق"))
					dataAcess.Presentation.GridSummaryRows.Mark(row);
			}
		}

		private void gettotalColors()
		{
			int index = 2;
			bool flag = false;
			if (dgv.Rows.Count <= 1)
			{
				return;
			}
			if (dgv.Columns.Contains("الرصيد"))
			{
				index = dgv.Columns["الرصيد"].Index;
			}
			else if (dgv.Columns.Contains("العملة"))
			{
				index = dgv.Columns["العملة"].Index;
			}
			for (int num = dgv.Rows.Count - 1; num >= 0; num--)
			{
				if (dgv.Rows[num].Cells[index].Value != null && dgv.Rows[num].Cells[index].Value != DBNull.Value)
				{
					if (dgv.Rows[num].Cells[index].Value.ToString() == "الرصيد")
					{
						string text = "";
						if (dgv.Rows[num].Cells[0].Value != null && dgv.Rows[num].Cells[0].Value.ToString().Trim() != "")
						{
							flag = true;
							text = Convert.ToString(dgv.Rows[num].Cells[0].Value,System.Globalization.CultureInfo.InvariantCulture).Trim();
						}
						else if (dgv.Rows[num].Cells[1].Value != null && dgv.Rows[num].Cells[1].Value.ToString().Trim() != "")
						{
							flag = false;
							text = Convert.ToString(dgv.Rows[num].Cells[1].Value,System.Globalization.CultureInfo.InvariantCulture).Trim();
						}
						if (text != "")
						{
							ToWord toWord = new ToWord(DisplayNumbers.ReadAmount(text, System.Globalization.CultureInfo.InvariantCulture), currencyInf.Currencys(dgv.Rows[1].Cells["Currency"].ToString()));
							dgv.Rows[num].Cells["البيان"].Value = (flag ? "الرصيد عليكم " : "الرصيد لكم ") + toWord.ConvertToArabic();
						}
						dgv.Rows[num].DefaultCellStyle.BackColor = SystemColors.MenuBar;
						dgv.Rows[num].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
						dgv.Rows[num].Cells["conf"].Value = -1;
					}
					else
					{
						if (!(dgv.Rows[num].Cells[index].Value.ToString() == "الاجمالي"))
						{
							break;
						}
						dgv.Rows[num].DefaultCellStyle.BackColor = Color.Lavender;
						dgv.Rows[num].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
						dgv.Rows[num].Cells["conf"].Value = -1;
					}
				}
			}
			object obj = null;
			string text2 = "";
			if (!dgv.Columns.Contains("Conf"))
			{
				return;
			}
			for (int i = 0; i < dgv.Rows.Count - 1; i++)
			{
				obj = dgv.Rows[i].Cells["conf"].Value;
				text2 = "0";
				if (obj != null && obj != DBNull.Value)
				{
					text2 = obj.ToString();
					if (text2 == "2")
					{
						dgv.Rows[i].DefaultCellStyle.BackColor = Color.LightGreen;
					}
					else if (text2 == "1")
					{
						dgv.Rows[i].DefaultCellStyle.BackColor = Color.Red;
					}
				}
			}
		}

		private void getOneAccountReport()
		{
			where = getShowType2();
			string text = "";
			if (cmbCurrency2.SelectedIndex == 0)
			{
				query = "select CASE WHEN SUM(amount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(amount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [دائن],currency as[العملة],CASE WHEN SUM(mcAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل مدين],\r\n                    CASE WHEN SUM(mcAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل دائن] from vewMain2 " + where + "  group by currency having SUM(amount)<>0";
			}
			else
			{
				query = getStringReport();
			}
			dgv.DataSource = null;
			dtRows = Requests.getData(query);
			MarkStatementSummaries(dtRows);
			ButtonX buttonX = btnPrintAll2;
			bool enabled = (btnPrintOne2.Enabled = dgv.Rows.Count > 1);
			buttonX.Enabled = enabled;
			dgv.DataSource = dtRows;
			if (dgv.Columns.Contains("البيان"))
			{
				dgv.Columns["البيان"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dgv.Columns["البيان"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}
			if (dgv.Columns.Contains("Conf"))
			{
				dgv.Columns["Conf"].Visible = false;
				dgv.Columns["EntryID"].Visible = false;
				dgv.Columns["Currency"].Visible = false;
				gettotalColors();
			}
			else
			{
				getOneAccountTotal();
			}
			ButtonX buttonX2 = btnPrintAll2;
			enabled = (btnPrintOne2.Enabled = dgv.Rows.Count > 1);
			buttonX2.Enabled = enabled;
		}

		private void getTotal()
		{
			try
			{
				if (dgv.Rows.Count <= 1)
				{
					return;
				}
				if (cmbCurrency1.SelectedIndex > 0)
				{
					double num = (from DataGridViewRow row in dgv.Rows
						where row.Cells[0].FormattedValue.ToString() != "" && row.Cells[0].Value != null
						select dataTypes.getDouble(row.Cells[0].FormattedValue.ToString())).Sum();
					double num2 = (from DataGridViewRow row in dgv.Rows
						where row.Cells[1].FormattedValue.ToString() != "" && row.Cells[1].Value != null
						select dataTypes.getDouble(row.Cells[1].FormattedValue.ToString())).Sum();
					double num3 = 0.0;
					double num4 = 0.0;
					if (dgv.Columns.Contains("المقابل مدين"))
					{
						num3 = (from DataGridViewRow row in dgv.Rows
							where row.Cells["المقابل مدين"].FormattedValue.ToString() != "" && row.Cells["المقابل مدين"].Value != null
							select dataTypes.getDouble(row.Cells["المقابل مدين"].FormattedValue.ToString())).Sum();
						num4 = (from DataGridViewRow row in dgv.Rows
							where row.Cells["المقابل دائن"].FormattedValue.ToString() != "" && row.Cells["المقابل دائن"].Value != null
							select dataTypes.getDouble(row.Cells["المقابل دائن"].FormattedValue.ToString())).Sum();
					}
					DataTable dataTable = (DataTable)dgv.DataSource;
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][0] = dataTypes.FormatNumber(num);
					dataTable.Rows[dataTable.Rows.Count - 1][1] = dataTypes.FormatNumber(num2);
					dataTable.Rows[dataTable.Rows.Count - 1][2] = cmbCurrency1.Text;
					if (dgv.Columns.Contains("الحساب"))
					{
						dataTable.Rows[dataTable.Rows.Count - 1]["الحساب"] = "الاجمالي";
					}
					if (dgv.Columns.Contains("المقابل مدين"))
					{
						dataTable.Rows[dataTable.Rows.Count - 1]["المقابل مدين"] = dataTypes.FormatNumber(num3);
						dataTable.Rows[dataTable.Rows.Count - 1]["المقابل دائن"] = dataTypes.FormatNumber(num4);
					}
					dgv.Rows[dgv.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Lavender;
					dgv.Rows[dgv.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][0] = ((num2 - num < 0.0) ? dataTypes.FormatNumber(num2 - num) : "0");
					dataTable.Rows[dataTable.Rows.Count - 1][1] = ((num2 - num > 0.0) ? dataTypes.FormatNumber(num2 - num) : "0");
					dataTable.Rows[dataTable.Rows.Count - 1][2] = cmbCurrency1.Text;
					if (dgv.Columns.Contains("المقابل مدين"))
					{
						dataTable.Rows[dataTable.Rows.Count - 1]["المقابل مدين"] = ((num4 - num3 < 0.0) ? dataTypes.FormatNumber(num4 - num3) : "0");
						dataTable.Rows[dataTable.Rows.Count - 1]["المقابل دائن"] = ((num4 - num3 > 0.0) ? dataTypes.FormatNumber(num4 - num3) : "0");
					}
					dgv.Rows[dgv.Rows.Count - 2].DefaultCellStyle.BackColor = SystemColors.MenuBar;
					dgv.Rows[dgv.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
				}
				else if (dgv.Columns.Contains("المقابل مدين"))
				{
					double num5 = (from DataGridViewRow row in dgv.Rows
						where row.Cells["المقابل مدين"].FormattedValue.ToString() != "" && row.Cells["المقابل مدين"].Value != null
						select dataTypes.getDouble(row.Cells["المقابل مدين"].FormattedValue.ToString())).Sum();
					double num6 = (from DataGridViewRow row in dgv.Rows
						where row.Cells["المقابل دائن"].FormattedValue.ToString() != "" && row.Cells["المقابل دائن"].Value != null
						select dataTypes.getDouble(row.Cells["المقابل دائن"].FormattedValue.ToString())).Sum();
					DataTable dataTable2 = (DataTable)dgv.DataSource;
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable2.Rows.Add());
					int index = dataTable2.Rows.Count - 1;
					dataTable2.Rows[index]["الحساب"] = "الاجمالي";
					dataTable2.Rows[index]["المقابل مدين"] = dataTypes.FormatNumber(num5);
					dataTable2.Rows[index]["المقابل دائن"] = dataTypes.FormatNumber(num6);
					dgv.Rows[dgv.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Lavender;
					dgv.Rows[dgv.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable2.Rows.Add());
					index = dataTable2.Rows.Count - 1;
					dataTable2.Rows[index]["المقابل مدين"] = ((num6 - num5 < 0.0) ? dataTypes.FormatNumber(num6 - num5) : "0");
					dataTable2.Rows[index]["المقابل دائن"] = ((num6 - num5 > 0.0) ? dataTypes.FormatNumber(num6 - num5) : "0");
					dgv.Rows[dgv.Rows.Count - 2].DefaultCellStyle.BackColor = SystemColors.MenuBar;
					dgv.Rows[dgv.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
				}
			}
			catch
			{
			}
		}

		private void getOneAccountTotal()
		{
			try
			{
				if (dtRows.Rows.Count <= 0)
				{
					return;
				}
				if (dtRows.Columns.Contains("البيان"))
				{
					int i;
					for (i = 0; i < dtAllCurrencies.Rows.Count; i++)
					{
						if (dtRows.Select("[العملة]='" + dtAllCurrencies.Rows[i]["currencyName"].ToString() + "'").Length == 0)
						{
							continue;
						}
						double num = (from DataRow row in dtRows.Rows
							where row["مدين"].ToString() != "" && row["مدين"] != null && row["العملة"] != null && row["العملة"].ToString().Trim() == dtAllCurrencies.Rows[i]["currencyName"].ToString()
							select dataTypes.getDouble(row["مدين"].ToString())).Sum();
						double num2 = (from DataRow row in dtRows.Rows
							where row["دائن"].ToString() != "" && row["دائن"] != null && row["العملة"] != null && row["العملة"].ToString().Trim() == dtAllCurrencies.Rows[i]["currencyName"].ToString()
							select dataTypes.getDouble(row["دائن"].ToString())).Sum();
						int num3 = dtRows.Rows.IndexOf((from DataRow row in dtRows.Rows
							where row["العملة"] != null && row["العملة"].ToString().Trim() == dtAllCurrencies.Rows[i]["currencyName"].ToString()
							select row).Last());
						DataRow dataRow = dataAcess.Presentation.GridSummaryRows.Mark(dtRows.NewRow());
						dataRow[0] = dataTypes.FormatNumber(num);
						dataRow[1] = dataTypes.FormatNumber(num2);
						dataRow[2] = "الاجمالي";
						if (num3 + 1 < dtRows.Rows.Count)
						{
							dtRows.Rows.InsertAt(dataRow, num3 + 1);
							dgv.Rows[num3 + 1].DefaultCellStyle.BackColor = Color.Lavender;
							dgv.Rows[num3 + 1].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
						}
						else
						{
							dtRows.Rows.Add(dataRow);
							dgv.Rows[dtRows.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Lavender;
							dgv.Rows[dtRows.Rows.Count - 1].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
						}
						num3++;
						if (num2 - num != 0.0)
						{
							dataRow = dataAcess.Presentation.GridSummaryRows.Mark(dtRows.NewRow());
							dataRow[0] = ((num2 - num < 0.0) ? dataTypes.FormatNumber(Math.Abs(num2 - num)) : "");
							dataRow[1] = ((num2 - num > 0.0) ? dataTypes.FormatNumber(num2 - num) : "");
							ToWord toWord = new ToWord(Convert.ToDecimal(Math.Abs(num2 - num)), currencyInf.Currencys(dtAllCurrencies.Rows[i]["currencyName"].ToString()));
							dataRow["البيان"] = ((num2 - num < 0.0) ? "الرصيد عليكم " : "الرصيد لكم ") + toWord.ConvertToArabic();
							dataRow[2] = "الرصيد";
							if (dtRows.Columns.Contains("حالته"))
							{
								dataRow["حالته"] = ((num2 - num < 0.0) ? "عليه" : ((num2 - num > 0.0) ? "له" : "صفر"));
							}
							if (num3 + 1 < dtRows.Rows.Count)
							{
								dtRows.Rows.InsertAt(dataRow, num3 + 1);
								dgv.Rows[num3 + 1].DefaultCellStyle.BackColor = SystemColors.MenuBar;
								dgv.Rows[num3 + 1].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
							}
							else
							{
								dtRows.Rows.Add(dataRow);
								dgv.Rows[dtRows.Rows.Count - 1].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
								dgv.Rows[dtRows.Rows.Count - 1].DefaultCellStyle.BackColor = SystemColors.MenuBar;
							}
						}
					}
				}
				else if (dtRows.Columns.Contains("المقابل مدين"))
				{
					double num4 = (from DataRow row in dtRows.Rows
						where row["المقابل مدين"].ToString() != "" && row["المقابل مدين"] != null
						select dataTypes.getDouble(row["المقابل مدين"].ToString())).Sum();
					double num5 = (from DataRow row in dtRows.Rows
						where row["المقابل دائن"].ToString() != "" && row["المقابل دائن"] != null
						select dataTypes.getDouble(row["المقابل دائن"].ToString())).Sum();
					DataRow dataRow2 = dataAcess.Presentation.GridSummaryRows.Mark(dtRows.NewRow());
					dataRow2["المقابل مدين"] = dataTypes.FormatNumber(num4);
					dataRow2["المقابل دائن"] = dataTypes.FormatNumber(num5);
					dtRows.Rows.Add(dataRow2);
					dgv.Rows[dtRows.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Lavender;
					dgv.Rows[dtRows.Rows.Count - 1].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
					dataRow2 = dataAcess.Presentation.GridSummaryRows.Mark(dtRows.NewRow());
					dataRow2["المقابل مدين"] = ((num5 - num4 < 0.0) ? dataTypes.FormatNumber(Math.Abs(num5 - num4)) : "");
					dataRow2["المقابل دائن"] = ((num5 - num4 > 0.0) ? dataTypes.FormatNumber(num5 - num4) : "");
					dtRows.Rows.Add(dataRow2);
					dgv.Rows[dtRows.Rows.Count - 1].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
					dgv.Rows[dtRows.Rows.Count - 1].DefaultCellStyle.BackColor = SystemColors.MenuBar;
				}
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
			}
		}

		private void buttonX4_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void panelEx1_MouseDown(object sender, MouseEventArgs e)
		{
			dragging = true;
			xOffset = Cursor.Position.X - base.Location.X;
			yOffset = Cursor.Position.Y - base.Location.Y;
		}

		private void panelEx1_MouseMove(object sender, MouseEventArgs e)
		{
			if (dragging)
			{
				base.Location = new Point(Cursor.Position.X - xOffset, Cursor.Position.Y - yOffset);
				Update();
			}
		}

		private void panelEx1_MouseUp(object sender, MouseEventArgs e)
		{
			dragging = false;
		}

		private void frmAccountsReports_Load(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void dgvSelection()
		{
			int rowIndex = dgv.CurrentCell?.RowIndex ?? -1;
			if (superTabControl1.SelectedTabIndex != 1)
			{
				return;
			}
			ButtonX buttonX = btnEditDoc;
			bool enabled = (btnPrintOne2.Enabled = false);
			buttonX.Enabled = enabled;
			if (dgv.Rows.Count <= 1 || rowIndex >= dgv.Rows.Count - 1 || rowIndex < 0)
			{
				return;
			}
			docID = "0";
			ButtonX buttonX2 = btnEditDoc;
			btnPrintOne2.Enabled = true;
			buttonX2.Enabled = StatementDocuments.FromRow(dgv.Rows[rowIndex]) != null;
			btnEditDoc2.Enabled = btnEditDoc.Enabled;
			if (dgv.Columns.Contains("Conf") && dgv.Rows[rowIndex].Cells["Conf"].Value != DBNull.Value)
			{
				string text = dgv.Rows[rowIndex].Cells["Conf"].Value.ToString();
				if (text == "1")
				{
					msg.errorMsg("هناك خطأ في مطابقة المستند تم التعديل في وقت سابق لتاريخ المطابقة");
					btnEditDoc2.Text = "الغاء المطابقة";
					return;
				}
				if (text == "2")
				{
					btnEditDoc2.Text = "الغاء المطابقة";
				}
				else
				{
					btnEditDoc2.Text = "مطابقة";
				}
				if (text == "-1")
				{
					btnEditDoc2.Enabled = false;
				}
			}
			if (!dgv.Columns.Contains("الرصيد"))
			{
				btnEditDoc2.Text = "مطابقة";
				btnEditDoc2.Enabled = false;
			}
		}

		private void frmAccountsReports_Shown(object sender, EventArgs e)
		{
		}

		private void btnEditDoc_Click(object sender, EventArgs e)
		{
			if (superTabControl1.SelectedTabIndex != 1 || dgv.CurrentRow == null) return;
			try
			{
				if (!StatementDocuments.Open(dgv.CurrentRow))
					msg.errorMsg("تعذر فتح المستند المحدد. تحقق من نوع المستند وصلاحية عرضه.");
			}
			catch (Exception ex) { msg.errorMsg("تعذر فتح المستند المحدد: " + ex.Message); }
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
		}

		private void btnRefersh_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			getAllAccountReport();
			for (int i = 0; i < dgv.Columns.Count; i++)
			{
				dgv.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
			}
		}

		private void dataGridViewX1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (!isClicked)
			{
				dgvSelection();
				isClicked = true;
			}
		}

		private void dgv_SelectionChanged(object sender, EventArgs e)
		{
			if (isClicked)
			{
				dgvSelection();
			}
		}

		private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
		{
		}

		private void cmbParentAccount_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
		}

		private void chkHideEradat_CheckedChanged(object sender, EventArgs e)
		{
			CheckBox checkBox = (CheckBox)sender;
			CheckBox checkBox2 = checkBox;
			checkBox2.ForeColor = (checkBox2.Checked ? Color.Black : Color.DarkGray);
			if (checkBox == chkHideEradat)
			{
				if (checkBox.Checked)
				{
					showEradatChecked = chkShowEradatDetails.Checked;
					chkShowEradatDetails.Checked = false;
					chkShowEradatDetails.Enabled = false;
				}
				else
				{
					chkShowEradatDetails.Checked = showEradatChecked;
					chkShowEradatDetails.Enabled = true;
				}
			}
		}

		private void txtAccountName_TextChanged(object sender, EventArgs e)
		{
			if (!txtAccountName.Focused || dtAllSelectedAccounts == null) return;
			string query = txtAccountName.Text.Trim();
			var matches = dtAllSelectedAccounts.Clone();
			foreach (DataRow row in dtAllSelectedAccounts.Rows)
			{
				if (row.RowState != DataRowState.Deleted && AccountTypingSearch.Matches(Convert.ToString(row["accountName"]), null, query))
					matches.ImportRow(row);
			}
			lbxAccounts.DataSource = matches;
			lbxAccounts.DisplayMember = "accountName";
			lbxAccounts.ValueMember = "id";
		}

		private void cmbRptType1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbRptType1.SelectedIndex == 2 && cmbCurrency1.Items.Count > 1 && cmbCurrency1.SelectedIndex == 0)
			{
				cmbCurrency1.SelectedIndex = 1;
			}
		}

		private void cmbShowType1_SelectedIndexChanged(object sender, EventArgs e)
		{
			ComboBoxEx comboBoxEx = (ComboBoxEx)sender;
			dtp_1.CustomFormat = "dd/MM/yyyy";
			dtp_2.CustomFormat = "dd/MM/yyyy";
			if (comboBoxEx.SelectedIndex >= 0 && Convert.ToString(comboBoxEx.SelectedValue) == "between")
			{
				if (comboBoxEx.Name == "cmbShowType1")
				{
					dtpTo_1.Visible = true;
				}
				else
				{
					dtpTo_2.Visible = true;
				}
				return;
			}
			if (comboBoxEx.Name == "cmbShowType1")
			{
				dtpTo_1.Visible = false;
			}
			else
			{
				dtpTo_2.Visible = false;
			}
			if (comboBoxEx.SelectedIndex != 3)
			{
				if (comboBoxEx.SelectedIndex == 4)
				{
					if (comboBoxEx.Name == "cmbShowType1")
					{
						dtp_1.CustomFormat = "yyyy";
					}
					else
					{
						dtp_2.CustomFormat = "yyyy";
					}
				}
			}
			else if (comboBoxEx.Name == "cmbShowType1")
			{
				dtp_1.CustomFormat = "MM-yyyy";
			}
			else
			{
				dtp_2.CustomFormat = "MM-yyyy";
			}
		}

		private string getSelectedAccounts(string columnName)
		{
			return " and " + columnName + " in(" + treeClass.checkedAccounts + ") ";
		}

		private void superTabControl1_SelectedTabChanged(object sender, SuperTabStripSelectedTabChangedEventArgs e)
		{
			dgv.DataSource = null;
			if (superTabControl1.SelectedTabIndex == 1)
			{
				base.AcceptButton = btnRefresh2;
				getLstAccounts();
			}
			else
			{
				base.AcceptButton = btnRefersh;
			}
		}

		private void getLstAccounts()
		{
			if (selectedAccounts != getSelectedAccounts("id"))
			{
				selectedAccounts = getSelectedAccounts("id");
				dtAllSelectedAccounts = myData.cloneDataTable(dtLbxAccounts, selectedAccounts.Replace("and", "").Trim());
				if (dtAllSelectedAccounts.Rows.Count > 0)
				{
					lbxAccounts.DataSource = dtAllSelectedAccounts;
					lbxAccounts.DisplayMember = "accountName";
					lbxAccounts.ValueMember = "id";
				}
			}
		}

		private void txtAccountName_Enter(object sender, EventArgs e)
		{
			getLstAccounts();
		}

		private void lbxAccounts_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (lbxAccounts.Focused && lbxAccounts.SelectedIndex >= 0)
			{
				txtAccountName.Text = lbxAccounts.Text;
			}
		}

		private void buttonX2_Click(object sender, EventArgs e)
		{
			if (lbxAccounts.SelectedIndex < 0 || txtAccountName.Text.Trim() == "")
			{
				msg.errorMsg("يجب تحديد حساب اولا\u064b");
				txtAccountName.Focus();
				return;
			}
			if (cmbCurrency2.SelectedIndex < 0)
			{
				msg.errorMsg("يجب تحديد نوع التقرير اولا\u064b");
				cmbCurrency2.Focus();
				return;
			}
			if (!SuspendedAccounts.CanUse(lbxAccounts.SelectedValue)) { dgv.DataSource = null; return; }
			getOneAccountReport();
			for (int i = 0; i < dgv.Columns.Count; i++)
			{
				dgv.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
			}
		}

		private void txtAccountName_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyData == Keys.Down)
			{
				lbxAccounts.Focus();
			}
		}

		private void cmbBranch1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbBranch1.SelectedIndex >= 0)
			{
				treeClass.getTreeNode(cmbBranch1.SelectedValue.ToString());
				getLstAccounts();
			}
		}

		private void cmbCurrency2_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool detailMode = cmbCurrency2.SelectedIndex > 0;
			chkWithDetials.Enabled = detailMode;
			chkWithDetials.Checked = detailMode && !singleBalanceManuallyDisabled;
			chkInvoiceDetails.Enabled = detailMode;
			chkWithoutBackAmount.Enabled = detailMode;
			if (!detailMode) chkWithoutBackAmount.Checked = false;
			if (cmbShowType2.Items.Count > (detailMode ? 1 : 0)) cmbShowType2.SelectedIndex = detailMode ? 1 : 0;
		}

		private void chkWithDetials_CheckedChanged(object sender, EventArgs e)
		{
			CheckBox checkBox = (CheckBox)sender;
			CheckBox checkBox2 = checkBox;
			checkBox2.ForeColor = (checkBox2.Checked ? Color.Black : Color.DarkGray);
		}

		private void print(int type)
		{
			if (dgv.Rows.Count <= 1)
			{
				return;
			}
			int cellCount = dgv.GetCellCount(DataGridViewElementStates.Selected);
			ListBox listBox = new ListBox();
			int num = 0;
			int num2;
			if (cellCount <= 0 || type <= 0)
			{
				num2 = dgv.Rows.Count - 1;
			}
			else
			{
				for (int num3 = cellCount - 1; num3 >= 0; num3--)
				{
					for (int i = 0; i < listBox.Items.Count; i++)
					{
						if (listBox.Items[i].Equals(dgv.SelectedCells[num3].RowIndex.ToString()))
						{
							num++;
						}
					}
					if (num <= 0)
					{
						listBox.Items.Add(dgv.SelectedCells[num3].RowIndex.ToString());
					}
					else
					{
						num = 0;
					}
				}
				num2 = listBox.Items.Count;
			}
			List<allAccountsModel> list = new List<allAccountsModel>();
			for (int j = 0; j < num2; j++)
			{
				int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
				if (dgv.Columns.Count > 5)
				{
					list.Add(new allAccountsModel
					{
						maden = dgv.Rows[index].Cells[0].Value.ToString(),
						daen = dgv.Rows[index].Cells[1].Value.ToString(),
						currencyName = dgv.Rows[index].Cells[2].Value.ToString(),
						accountName = dgv.Rows[index].Cells[3].Value.ToString(),
						mcMden = dgv.Rows[index].Cells[4].Value.ToString(),
						mcDaen = dgv.Rows[index].Cells[5].Value.ToString(),
						title = DateTime.Now.ToString()
					});
				}
				else
				{
					list.Add(new allAccountsModel
					{
						maden = dgv.Rows[index].Cells[0].Value.ToString(),
						daen = dgv.Rows[index].Cells[1].Value.ToString(),
						currencyName = dgv.Rows[index].Cells[2].Value.ToString(),
						accountName = dgv.Rows[index].Cells[3].Value.ToString(),
						title = DateTime.Now.ToString()
					});
				}
			}
			rs.Value = list;
			rs.Name = "DataSet1";
			frmShowReport frmShowReport = new frmShowReport("تقرير كافة الحسابات " + title);
			frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
			frmShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
			if (dgv.Columns.Count > 5)
			{
				frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "dataAcess.Reports.rptAllAccounts.rdlc";
			}
			else
			{
				frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "dataAcess.Reports.rptAllAccountsByOneCurrency.rdlc";
			}
			frmShowReport.reportViewer1.LocalReport.Refresh();
			frmShowReport.Show();
		}

		private void printOneAccount(int type)
		{
			if (!SuspendedAccounts.CanUse(accountIDD)) return;
			if (dgv.Rows.Count <= 1)
			{
				return;
			}
			int cellCount = dgv.GetCellCount(DataGridViewElementStates.Selected);
			ListBox listBox = new ListBox();
			int num = 0;
			int num2;
			if (cellCount <= 0 || type <= 0)
			{
				num2 = dgv.Rows.Count - 1;
			}
			else
			{
				for (int num3 = cellCount - 1; num3 >= 0; num3--)
				{
					for (int i = 0; i < listBox.Items.Count; i++)
					{
						if (listBox.Items[i].Equals(dgv.SelectedCells[num3].RowIndex.ToString()))
						{
							num++;
						}
					}
					if (num <= 0)
					{
						listBox.Items.Add(dgv.SelectedCells[num3].RowIndex.ToString());
					}
					else
					{
						num = 0;
					}
				}
				num2 = listBox.Items.Count;
			}
			List<allAccountsModel> list = new List<allAccountsModel>();
			List<oneAccountModel> list2 = new List<oneAccountModel>();
			if (dgv.Columns.Count < 7)
			{
				for (int j = 0; j < num2; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					list.Add(new allAccountsModel
					{
						maden = dgv.Rows[index].Cells[0].Value.ToString(),
						daen = dgv.Rows[index].Cells[1].Value.ToString(),
						currencyName = dgv.Rows[index].Cells[2].Value.ToString(),
						mcMden = dgv.Rows[index].Cells[3].Value.ToString(),
						mcDaen = dgv.Rows[index].Cells[4].Value.ToString(),
						title = DateTime.Now.ToString()
					});
				}
			}
			else if (dgv.Columns.Count == 8 || dgv.Columns.Count == 7)
			{
				for (int k = 0; k < num2; k++)
				{
					int index2 = ((cellCount <= 0 || type <= 0) ? k : Convert.ToInt32(listBox.Items[k]));
					list2.Add(new oneAccountModel
					{
						maden = dgv.Rows[index2].Cells[0].Value.ToString(),
						daen = dgv.Rows[index2].Cells[1].Value.ToString(),
						currencyName = dgv.Rows[index2].Cells[2].Value.ToString(),
						processType = dgv.Rows[index2].Cells[3].Value.ToString(),
						processNumber = dgv.Rows[index2].Cells[4].Value.ToString(),
						thedate = dgv.Rows[index2].Cells[5].Value.ToString(),
						details = dgv.Rows[index2].Cells[6].Value.ToString(),
						title = DateTime.Now.ToString()
					});
				}
			}
			else if (dgv.Columns.Count > 8 || dgv.Columns.Count > 7)
			{
				for (int l = 0; l < num2; l++)
				{
					int index3 = ((cellCount <= 0 || type <= 0) ? l : Convert.ToInt32(listBox.Items[l]));
					list2.Add(new oneAccountModel
					{
						maden = dgv.Rows[index3].Cells[0].Value.ToString(),
						daen = dgv.Rows[index3].Cells[1].Value.ToString(),
						amount = dgv.Rows[index3].Cells[2].Value.ToString(),
						amountType = dgv.Rows[index3].Cells[3].Value.ToString(),
						currencyName = dgv.Rows[index3].Cells[4].Value.ToString(),
						processType = dgv.Rows[index3].Cells[5].Value.ToString(),
						processNumber = dgv.Rows[index3].Cells[6].Value.ToString(),
						thedate = dgv.Rows[index3].Cells[7].Value.ToString(),
						details = dgv.Rows[index3].Cells[8].Value.ToString(),
						title = DateTime.Now.ToString()
					});
				}
			}
			string text = "";
			if (dgv.Columns.Count < 7)
			{
				rs.Value = list;
				rs.Name = "DataSet1";
				text = "rptOneAccountTotal.rdlc";
			}
			else if (dgv.Columns.Count == 8 || dgv.Columns.Count == 7)
			{
				rs.Value = list2;
				rs.Name = "DataSet1";
				text = "rptOneDetails1.rdlc";
			}
			else if (dgv.Columns.Count > 8 || dgv.Columns.Count > 7)
			{
				rs.Value = list2;
				rs.Name = "DataSet1";
				text = "rptOneDetails2.rdlc";
			}
			frmShowReport frmShowReport = new frmShowReport(title);
			frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
			frmShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
			frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "dataAcess.Reports." + text;
			frmShowReport.reportViewer1.LocalReport.Refresh();
			frmShowReport.Show();
		}

		private void btnPrintOne1_Click(object sender, EventArgs e)
		{
			int cellCount = dgv.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv.Rows.Count > 1 && cellCount > 0 && !dgv.CurrentRow.Index.Equals(dgv.Rows.Count - 1))
			{
				print(1);
			}
		}

		private void btnPrintAll2_Click(object sender, EventArgs e)
		{
			printOneAccount(0);
		}

		private void btnPrintOne2_Click(object sender, EventArgs e)
		{
			int cellCount = dgv.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv.Rows.Count > 1 && cellCount > 0 && !dgv.CurrentRow.Index.Equals(dgv.Rows.Count - 1))
			{
				printOneAccount(1);
			}
		}

		private void frmAccountsReports_Load_1(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
		}

		private void btnPrintAll1_Click(object sender, EventArgs e)
		{
			print(0);
		}

		private void dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
		}

		private void btnEditDoc2_Click(object sender, EventArgs e)
		{
			if (dgv.CurrentCell.RowIndex < 0 || dgv.CurrentCell.RowIndex >= dgv.Rows.Count - 1 || !dgv.Columns.Contains("Conf") || dgv.Rows[dgv.CurrentCell.RowIndex].Cells["Conf"].Value == DBNull.Value)
			{
				return;
			}
			if (btnEditDoc2.Text == "مطابقة")
			{
				string text = Requests.SetData("insert into tblConforming values(" + dgv.Rows[dgv.CurrentCell.RowIndex].Cells["EntryID"].Value?.ToString() + "," + lbxAccounts.SelectedValue?.ToString() + "," + dgv.Rows[dgv.CurrentCell.RowIndex].Cells["الرصيد"].Value.ToString().Trim().Replace(",", "") + ",(select top 1 id from tblCurrencies where currencyName='" + dgv.Rows[dgv.CurrentCell.RowIndex].Cells["Currency"].Value.ToString() + "'),'" + dgv.Rows[dgv.CurrentCell.RowIndex].Cells["حالته"].Value.ToString() + "',(select top 1 thedate from tblentries as e,tblentriesdetails as ed where ed.parentid=e.id and ed.accountid=" + lbxAccounts.SelectedValue?.ToString() + " and ed.parentid=" + dgv.Rows[dgv.CurrentCell.RowIndex].Cells["EntryId"].Value.ToString() + " and e.doctype='" + dgv.Rows[dgv.CurrentCell.RowIndex].Cells["العملية"].Value.ToString() + "'),''," + clsSettings.userID + ",'" + DateTime.Now.ToString() + "')");
				if (text == "ok")
				{
					dgv.Rows[dgv.CurrentCell.RowIndex].Cells["Conf"].Value = "2";
					dgv.Rows[dgv.CurrentCell.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
					MessageBox.Show("تمت العملية بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					MessageBox.Show(text);
				}
				return;
			}
			DialogResult dialogResult = MessageBox.Show("هل انت متأكد من الغاء المطابقة؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
			if (dialogResult == DialogResult.Yes)
			{
				string text2 = Requests.SetData("delete from tblConforming where entryId=" + dgv.Rows[dgv.CurrentCell.RowIndex].Cells["EntryID"].Value?.ToString() + " and AccountID=" + lbxAccounts.SelectedValue);
				if (text2 == "ok")
				{
					string text3 = ((dgv.Rows[dgv.CurrentCell.RowIndex].Cells["البيان"].Value != null) ? dgv.Rows[dgv.CurrentCell.RowIndex].Cells["البيان"].Value.ToString() : "");
					dgv.Rows[dgv.CurrentCell.RowIndex].Cells["البيان"].Value = text3.Replace("خطأ في الرصيد المطابق/", "");
					dgv.Rows[dgv.CurrentCell.RowIndex].Cells["Conf"].Value = "0";
					dgv.Rows[dgv.CurrentCell.RowIndex].DefaultCellStyle.BackColor = Color.Empty;
					MessageBox.Show("تمت العملية بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					MessageBox.Show(text2);
				}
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dataAcess.forms.frmAccountsReports));
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgv = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.cmbBranch1 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.buttonX5 = new DevComponents.DotNetBar.ButtonX();
			this.superTabControl1 = new AccountStatementTabs();
			this.superTabControlPanel2 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
			this.cmbCurrency2 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.chkInvoiceDetails = new System.Windows.Forms.CheckBox();
			this.cmbShowType2 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txtAccountName = new System.Windows.Forms.TextBox();
			this.dtp_2 = new System.Windows.Forms.DateTimePicker();
			this.lbxAccounts = new System.Windows.Forms.ListBox();
			this.chkWithoutBackAmount = new System.Windows.Forms.CheckBox();
			this.chkWithDetials = new System.Windows.Forms.CheckBox();
			this.dtpTo_2 = new System.Windows.Forms.DateTimePicker();
			this.cmbDoc = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btnRefresh2 = new DevComponents.DotNetBar.ButtonX();
			this.btnPrintAll2 = new DevComponents.DotNetBar.ButtonX();
			this.btnEditDoc = new DevComponents.DotNetBar.ButtonX();
			this.btnEditDoc2 = new DevComponents.DotNetBar.ButtonX();
			this.btnPrintOne2 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX6 = new DevComponents.DotNetBar.ButtonX();
			this.superTabItem2 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControlPanel1 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.cmbRptType1 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbShowType1 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbAccountType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbCurrency1 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.chkShowEradatDetails = new System.Windows.Forms.CheckBox();
			this.chkHideEradat = new System.Windows.Forms.CheckBox();
			this.label14 = new System.Windows.Forms.Label();
			this.dtp_1 = new System.Windows.Forms.DateTimePicker();
			this.dtpTo_1 = new System.Windows.Forms.DateTimePicker();
			this.btnRefersh = new DevComponents.DotNetBar.ButtonX();
			this.btnPrintAll1 = new DevComponents.DotNetBar.ButtonX();
			this.btnPrintOne1 = new DevComponents.DotNetBar.ButtonX();
			this.btnClose = new DevComponents.DotNetBar.ButtonX();
			this.chkHideZero = new System.Windows.Forms.CheckBox();
			this.superTabItem1 = new DevComponents.DotNetBar.SuperTabItem();
			this.treeVew = new System.Windows.Forms.TreeView();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv).BeginInit();
			this.panelEx1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).BeginInit();
			this.superTabControl1.SuspendLayout();
			this.superTabControlPanel2.SuspendLayout();
			this.tableLayoutPanel3.SuspendLayout();
			this.superTabControlPanel1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.ColumnCount = 3;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.cmbBranch1, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.panelEx1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.superTabControl1, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.treeVew, 0, 2);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.tableLayoutPanel1.RowCount = 4;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1214, 519);
			this.tableLayoutPanel1.TabIndex = 0;
			this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(tableLayoutPanel1_Paint);
			this.dgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgv.BackgroundColor = System.Drawing.Color.White;
			this.dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.tableLayoutPanel1.SetColumnSpan(this.dgv, 2);
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv.Location = new System.Drawing.Point(3, 230);
			this.dgv.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgv.Name = "dgv";
			this.dgv.Size = new System.Drawing.Size(986, 286);
			this.dgv.TabIndex = 15;
			this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridViewX1_CellClick);
			this.dgv.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(dgv_CellFormatting);
			this.dgv.SelectionChanged += new System.EventHandler(dgv_SelectionChanged);
			this.cmbBranch1.DisplayMember = "Text";
			this.cmbBranch1.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbBranch1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbBranch1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbBranch1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.cmbBranch1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbBranch1.FormattingEnabled = true;
			this.cmbBranch1.ItemHeight = 16;
			this.cmbBranch1.Location = new System.Drawing.Point(992, 43);
			this.cmbBranch1.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
			this.cmbBranch1.Name = "cmbBranch1";
			this.cmbBranch1.Size = new System.Drawing.Size(222, 22);
			this.cmbBranch1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbBranch1.TabIndex = 0;
			this.cmbBranch1.SelectedIndexChanged += new System.EventHandler(cmbBranch1_SelectedIndexChanged);
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx1, 3);
			this.panelEx1.Controls.Add(this.buttonX5);
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx1.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx1.Location = new System.Drawing.Point(0, 0);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(1214, 39);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 90;
			this.panelEx1.TabIndex = 1031;
			this.panelEx1.Text = "شاشة كشف الحساب";
			this.panelEx1.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseDown);
			this.panelEx1.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseMove);
			this.panelEx1.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseUp);
			this.buttonX5.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX5.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX5.Dock = System.Windows.Forms.DockStyle.Left;
			this.buttonX5.Image = (System.Drawing.Image)resources.GetObject("buttonX5.Image");
			this.buttonX5.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX5.ImageTextSpacing = 5;
			this.buttonX5.Location = new System.Drawing.Point(0, 0);
			this.buttonX5.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.buttonX5.Name = "buttonX5";
			this.buttonX5.Size = new System.Drawing.Size(36, 39);
			this.buttonX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX5.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX5.TabIndex = 3;
			this.buttonX5.Click += new System.EventHandler(buttonX4_Click);
			this.superTabControl1.ControlBox.CloseBox.Name = "";
			this.superTabControl1.ControlBox.MenuBox.Name = "";
			this.superTabControl1.ControlBox.Name = "";
			this.superTabControl1.ControlBox.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[2]
			{
				this.superTabControl1.ControlBox.CloseBox,
				this.superTabControl1.ControlBox.MenuBox
			});
			this.superTabControl1.Controls.Add(this.superTabControlPanel1);
			this.superTabControl1.Controls.Add(this.superTabControlPanel2);
			this.superTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControl1.Location = new System.Drawing.Point(274, 42);
			this.superTabControl1.Name = "superTabControl1";
			this.superTabControl1.ReorderTabsEnabled = true;
			this.tableLayoutPanel1.SetRowSpan(this.superTabControl1, 2);
			this.superTabControl1.SelectedTabFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold);
			this.superTabControl1.SelectedTabIndex = 0;
			this.superTabControl1.Size = new System.Drawing.Size(715, 185);
			this.superTabControl1.TabFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.superTabControl1.TabIndex = 1;
			this.superTabControl1.Tabs.AddRange(new DevComponents.DotNetBar.BaseItem[2] { this.superTabItem1, this.superTabItem2 });
			this.superTabControl1.Text = "superTabControl1";
			this.superTabControl1.SelectedTabChanged += new System.EventHandler<DevComponents.DotNetBar.SuperTabStripSelectedTabChangedEventArgs>(superTabControl1_SelectedTabChanged);
			this.superTabControlPanel2.Controls.Add(this.tableLayoutPanel3);
			this.superTabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel2.Location = new System.Drawing.Point(0, 25);
			this.superTabControlPanel2.Name = "superTabControlPanel2";
			this.superTabControlPanel2.Size = new System.Drawing.Size(715, 160);
			this.superTabControlPanel2.TabIndex = 0;
			this.superTabControlPanel2.TabItem = this.superTabItem2;
			this.superTabControlPanel2.Visible = false;
			this.tableLayoutPanel3.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel3.ColumnCount = 6;
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel3.Controls.Add(this.cmbCurrency2, 0, 0);
			this.tableLayoutPanel3.Controls.Add(this.chkInvoiceDetails, 0, 3);
			this.tableLayoutPanel3.Controls.Add(this.cmbShowType2, 3, 1);
			this.tableLayoutPanel3.Controls.Add(this.txtAccountName, 5, 0);
			this.tableLayoutPanel3.Controls.Add(this.dtp_2, 4, 1);
			this.tableLayoutPanel3.Controls.Add(this.lbxAccounts, 5, 1);
			this.tableLayoutPanel3.Controls.Add(this.chkWithoutBackAmount, 0, 2);
			this.tableLayoutPanel3.Controls.Add(this.chkWithDetials, 0, 1);
			this.tableLayoutPanel3.Controls.Add(this.dtpTo_2, 4, 2);
			this.tableLayoutPanel3.Controls.Add(this.cmbDoc, 3, 0);
			this.tableLayoutPanel3.Controls.Add(this.btnRefresh2, 0, 5);
			this.tableLayoutPanel3.Controls.Add(this.btnPrintAll2, 1, 5);
			this.tableLayoutPanel3.Controls.Add(this.btnEditDoc, 3, 5);
			this.tableLayoutPanel3.Controls.Add(this.btnEditDoc2, 3, 4);
			this.tableLayoutPanel3.Controls.Add(this.btnPrintOne2, 2, 5);
			this.tableLayoutPanel3.Controls.Add(this.buttonX6, 4, 5);
			this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel3.Name = "tableLayoutPanel3";
			this.tableLayoutPanel3.RowCount = 6;
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel3.Size = new System.Drawing.Size(715, 160);
			this.tableLayoutPanel3.TabIndex = 0;
			this.tableLayoutPanel3.SetColumnSpan(this.cmbCurrency2, 3);
			this.cmbCurrency2.DisplayMember = "Text";
			this.cmbCurrency2.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbCurrency2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbCurrency2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbCurrency2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.cmbCurrency2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbCurrency2.FormattingEnabled = true;
			this.cmbCurrency2.ItemHeight = 16;
			this.cmbCurrency2.Location = new System.Drawing.Point(427, 2);
			this.cmbCurrency2.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.cmbCurrency2.Name = "cmbCurrency2";
			this.cmbCurrency2.Size = new System.Drawing.Size(288, 22);
			this.cmbCurrency2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbCurrency2.TabIndex = 0;
			this.cmbCurrency2.SelectedIndexChanged += new System.EventHandler(cmbCurrency2_SelectedIndexChanged);
			this.chkInvoiceDetails.AutoSize = true;
			this.tableLayoutPanel3.SetColumnSpan(this.chkInvoiceDetails, 2);
			this.chkInvoiceDetails.Dock = System.Windows.Forms.DockStyle.Fill;
			this.chkInvoiceDetails.ForeColor = System.Drawing.Color.DarkGray;
			this.chkInvoiceDetails.Location = new System.Drawing.Point(531, 79);
			this.chkInvoiceDetails.Name = "chkInvoiceDetails";
			this.chkInvoiceDetails.Size = new System.Drawing.Size(181, 17);
			this.chkInvoiceDetails.TabIndex = 1;
			this.chkInvoiceDetails.Text = "عرض تفاصيل الفواتير";
			this.chkInvoiceDetails.UseVisualStyleBackColor = true;
			this.chkInvoiceDetails.CheckedChanged += new System.EventHandler(chkWithDetials_CheckedChanged);
			this.cmbShowType2.DisplayMember = "Text";
			this.cmbShowType2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShowType2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.cmbShowType2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbShowType2.FormattingEnabled = true;
			this.cmbShowType2.ItemHeight = 16;
			this.cmbShowType2.Location = new System.Drawing.Point(327, 26);
			this.cmbShowType2.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.cmbShowType2.Name = "cmbShowType2";
			this.cmbShowType2.Size = new System.Drawing.Size(100, 22);
			this.cmbShowType2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShowType2.TabIndex = 0;
			this.cmbShowType2.SelectedIndexChanged += new System.EventHandler(cmbShowType1_SelectedIndexChanged);
			this.txtAccountName.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAccountName.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtAccountName.Location = new System.Drawing.Point(3, 2);
			this.txtAccountName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 0);
			this.txtAccountName.Name = "txtAccountName";
			this.txtAccountName.Size = new System.Drawing.Size(219, 22);
			this.txtAccountName.TabIndex = 1;
			this.txtAccountName.TabStop = false;
			this.txtAccountName.TextChanged += new System.EventHandler(txtAccountName_TextChanged);
			this.txtAccountName.Enter += new System.EventHandler(txtAccountName_Enter);
			this.txtAccountName.KeyDown += new System.Windows.Forms.KeyEventHandler(txtAccountName_KeyDown);
			this.dtp_2.CustomFormat = "dd/MM/yyyy";
			this.dtp_2.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp_2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp_2.Location = new System.Drawing.Point(228, 27);
			this.dtp_2.Name = "dtp_2";
			this.dtp_2.Size = new System.Drawing.Size(95, 20);
			this.dtp_2.TabIndex = 2;
			this.lbxAccounts.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lbxAccounts.FormattingEnabled = true;
			this.lbxAccounts.Location = new System.Drawing.Point(3, 27);
			this.lbxAccounts.Margin = new System.Windows.Forms.Padding(3, 3, 3, 1);
			this.lbxAccounts.Name = "lbxAccounts";
			this.tableLayoutPanel3.SetRowSpan(this.lbxAccounts, 5);
			this.lbxAccounts.Size = new System.Drawing.Size(219, 132);
			this.lbxAccounts.TabIndex = 15;
			this.lbxAccounts.SelectedIndexChanged += new System.EventHandler(lbxAccounts_SelectedIndexChanged);
			this.chkWithoutBackAmount.AutoSize = true;
			this.tableLayoutPanel3.SetColumnSpan(this.chkWithoutBackAmount, 2);
			this.chkWithoutBackAmount.Dock = System.Windows.Forms.DockStyle.Fill;
			this.chkWithoutBackAmount.Enabled = false;
			this.chkWithoutBackAmount.ForeColor = System.Drawing.Color.DarkGray;
			this.chkWithoutBackAmount.Location = new System.Drawing.Point(531, 53);
			this.chkWithoutBackAmount.Name = "chkWithoutBackAmount";
			this.chkWithoutBackAmount.Size = new System.Drawing.Size(181, 20);
			this.chkWithoutBackAmount.TabIndex = 1;
			this.chkWithoutBackAmount.Text = "بدون رصيد سابق";
			this.chkWithoutBackAmount.UseVisualStyleBackColor = true;
			this.chkWithoutBackAmount.CheckedChanged += new System.EventHandler(chkWithDetials_CheckedChanged);
			this.chkWithDetials.AutoSize = true;
			this.tableLayoutPanel3.SetColumnSpan(this.chkWithDetials, 2);
			this.chkWithDetials.Dock = System.Windows.Forms.DockStyle.Fill;
			this.chkWithDetials.ForeColor = System.Drawing.Color.DarkGray;
			this.chkWithDetials.Location = new System.Drawing.Point(531, 27);
			this.chkWithDetials.Name = "chkWithDetials";
			this.chkWithDetials.Size = new System.Drawing.Size(181, 20);
			this.chkWithDetials.TabIndex = 1;
			this.chkWithDetials.Text = "مع رصيد تفصيلي";
			this.chkWithDetials.UseVisualStyleBackColor = true;
			this.chkWithDetials.CheckedChanged += new System.EventHandler(chkWithDetials_CheckedChanged);
			this.chkWithDetials.Click += (s,e) => singleBalanceManuallyDisabled = !chkWithDetials.Checked;
			this.dtpTo_2.CustomFormat = "dd/MM/yyyy";
			this.dtpTo_2.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtpTo_2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpTo_2.Location = new System.Drawing.Point(228, 53);
			this.dtpTo_2.Name = "dtpTo_2";
			this.dtpTo_2.Size = new System.Drawing.Size(95, 20);
			this.dtpTo_2.TabIndex = 2;
			this.dtpTo_2.Visible = false;
			this.tableLayoutPanel3.SetColumnSpan(this.cmbDoc, 2);
			this.cmbDoc.DisplayMember = "Text";
			this.cmbDoc.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbDoc.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbDoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbDoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.cmbDoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbDoc.FormattingEnabled = true;
			this.cmbDoc.ItemHeight = 16;
			this.cmbDoc.Location = new System.Drawing.Point(225, 2);
			this.cmbDoc.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.cmbDoc.Name = "cmbDoc";
			this.cmbDoc.Size = new System.Drawing.Size(202, 22);
			this.cmbDoc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbDoc.TabIndex = 0;
			this.btnRefresh2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnRefresh2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnRefresh2.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnRefresh2.Image = (System.Drawing.Image)resources.GetObject("btnRefresh2.Image");
			this.btnRefresh2.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnRefresh2.ImageTextSpacing = 5;
			this.btnRefresh2.Location = new System.Drawing.Point(630, 128);
			this.btnRefresh2.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnRefresh2.Name = "btnRefresh2";
			this.btnRefresh2.Size = new System.Drawing.Size(84, 29);
			this.btnRefresh2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnRefresh2.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnRefresh2.TabIndex = 13;
			this.btnRefresh2.Text = "تحديث";
			this.btnRefresh2.Click += new System.EventHandler(buttonX2_Click);
			this.btnPrintAll2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPrintAll2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPrintAll2.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnPrintAll2.Image = (System.Drawing.Image)resources.GetObject("btnPrintAll2.Image");
			this.btnPrintAll2.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPrintAll2.ImageTextSpacing = 5;
			this.btnPrintAll2.Location = new System.Drawing.Point(529, 128);
			this.btnPrintAll2.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPrintAll2.Name = "btnPrintAll2";
			this.btnPrintAll2.Size = new System.Drawing.Size(99, 29);
			this.btnPrintAll2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPrintAll2.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPrintAll2.TabIndex = 12;
			this.btnPrintAll2.Text = "طباعة الكل";
			this.btnPrintAll2.Click += new System.EventHandler(btnPrintAll2_Click);
			this.btnEditDoc.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnEditDoc.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnEditDoc.Enabled = false;
			this.btnEditDoc.Image = (System.Drawing.Image)resources.GetObject("btnEditDoc.Image");
			this.btnEditDoc.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnEditDoc.ImageTextSpacing = 5;
			this.btnEditDoc.Location = new System.Drawing.Point(327, 128);
			this.btnEditDoc.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnEditDoc.Name = "btnEditDoc";
			this.btnEditDoc.Size = new System.Drawing.Size(99, 29);
			this.btnEditDoc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnEditDoc.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnEditDoc.TabIndex = 12;
			this.btnEditDoc.Text = "تعديل المستند";
			this.btnEditDoc.Click += new System.EventHandler(btnEditDoc_Click);
			this.btnEditDoc2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnEditDoc2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnEditDoc2.Enabled = false;
			this.btnEditDoc2.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnEditDoc2.ImageTextSpacing = 5;
			this.btnEditDoc2.Location = new System.Drawing.Point(327, 102);
			this.btnEditDoc2.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnEditDoc2.Name = "btnEditDoc2";
			this.btnEditDoc2.Size = new System.Drawing.Size(99, 20);
			this.btnEditDoc2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnEditDoc2.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnEditDoc2.TabIndex = 12;
			this.btnEditDoc2.Text = "مطابقة";
			this.btnEditDoc2.Click += new System.EventHandler(btnEditDoc2_Click);
			this.btnPrintOne2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPrintOne2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPrintOne2.Image = (System.Drawing.Image)resources.GetObject("btnPrintOne2.Image");
			this.btnPrintOne2.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPrintOne2.ImageTextSpacing = 5;
			this.btnPrintOne2.Location = new System.Drawing.Point(428, 128);
			this.btnPrintOne2.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPrintOne2.Name = "btnPrintOne2";
			this.btnPrintOne2.Size = new System.Drawing.Size(99, 29);
			this.btnPrintOne2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPrintOne2.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPrintOne2.TabIndex = 12;
			this.btnPrintOne2.Text = "طباعة المحدد";
			this.btnPrintOne2.Click += new System.EventHandler(btnPrintOne2_Click);
			this.buttonX6.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX6.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX6.Image = (System.Drawing.Image)resources.GetObject("buttonX6.Image");
			this.buttonX6.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX6.ImageTextSpacing = 5;
			this.buttonX6.Location = new System.Drawing.Point(228, 128);
			this.buttonX6.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.buttonX6.Name = "buttonX6";
			this.buttonX6.Size = new System.Drawing.Size(97, 29);
			this.buttonX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX6.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX6.TabIndex = 14;
			this.buttonX6.Text = "خــــروج";
			this.buttonX6.Click += new System.EventHandler(btnClose_Click);
			this.superTabItem2.AttachedControl = this.superTabControlPanel2;
			this.superTabItem2.GlobalItem = false;
			this.superTabItem2.Name = "superTabItem2";
			this.superTabItem2.Text = "حساب واحد";
			this.superTabControlPanel1.Controls.Add(this.tableLayoutPanel2);
			this.superTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel1.Location = new System.Drawing.Point(0, 25);
			this.superTabControlPanel1.Name = "superTabControlPanel1";
			this.superTabControlPanel1.Size = new System.Drawing.Size(715, 160);
			this.superTabControlPanel1.TabIndex = 1;
			this.superTabControlPanel1.TabItem = this.superTabItem1;
			this.tableLayoutPanel2.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel2.ColumnCount = 8;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Controls.Add(this.cmbRptType1, 1, 1);
			this.tableLayoutPanel2.Controls.Add(this.cmbShowType1, 6, 1);
			this.tableLayoutPanel2.Controls.Add(this.cmbAccountType, 1, 2);
			this.tableLayoutPanel2.Controls.Add(this.cmbCurrency1, 4, 1);
			this.tableLayoutPanel2.Controls.Add(this.chkShowEradatDetails, 1, 3);
			this.tableLayoutPanel2.Controls.Add(this.chkHideEradat, 4, 3);
			this.tableLayoutPanel2.Controls.Add(this.label14, 5, 1);
			this.tableLayoutPanel2.Controls.Add(this.dtp_1, 6, 2);
			this.tableLayoutPanel2.Controls.Add(this.dtpTo_1, 6, 3);
			this.tableLayoutPanel2.Controls.Add(this.btnRefersh, 0, 5);
			this.tableLayoutPanel2.Controls.Add(this.btnPrintAll1, 2, 5);
			this.tableLayoutPanel2.Controls.Add(this.btnPrintOne1, 3, 5);
			this.tableLayoutPanel2.Controls.Add(this.btnClose, 4, 5);
			this.tableLayoutPanel2.Controls.Add(this.chkHideZero, 1, 4);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 6;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 5f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.Size = new System.Drawing.Size(715, 160);
			this.tableLayoutPanel2.TabIndex = 0;
			this.tableLayoutPanel2.SetColumnSpan(this.cmbRptType1, 3);
			this.cmbRptType1.DisplayMember = "Text";
			this.cmbRptType1.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbRptType1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbRptType1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbRptType1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmbRptType1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbRptType1.FormattingEnabled = true;
			this.cmbRptType1.ItemHeight = 16;
			this.cmbRptType1.Location = new System.Drawing.Point(392, 7);
			this.cmbRptType1.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.cmbRptType1.Name = "cmbRptType1";
			this.cmbRptType1.Size = new System.Drawing.Size(276, 22);
			this.cmbRptType1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbRptType1.TabIndex = 0;
			this.cmbRptType1.SelectedIndexChanged += new System.EventHandler(cmbRptType1_SelectedIndexChanged);
			this.cmbShowType1.DisplayMember = "Text";
			this.cmbShowType1.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbShowType1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShowType1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbShowType1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmbShowType1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbShowType1.FormattingEnabled = true;
			this.cmbShowType1.ItemHeight = 16;
			this.cmbShowType1.Location = new System.Drawing.Point(58, 7);
			this.cmbShowType1.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.cmbShowType1.Name = "cmbShowType1";
			this.cmbShowType1.Size = new System.Drawing.Size(126, 22);
			this.cmbShowType1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShowType1.TabIndex = 0;
			this.cmbShowType1.SelectedIndexChanged += new System.EventHandler(cmbShowType1_SelectedIndexChanged);
			this.tableLayoutPanel2.SetColumnSpan(this.cmbAccountType, 2);
			this.cmbAccountType.DisplayMember = "Text";
			this.cmbAccountType.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbAccountType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbAccountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbAccountType.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmbAccountType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbAccountType.FormattingEnabled = true;
			this.cmbAccountType.ItemHeight = 16;
			this.cmbAccountType.Location = new System.Drawing.Point(511, 31);
			this.cmbAccountType.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.cmbAccountType.Name = "cmbAccountType";
			this.cmbAccountType.Size = new System.Drawing.Size(157, 22);
			this.cmbAccountType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbAccountType.TabIndex = 0;
			this.cmbCurrency1.DisplayMember = "Text";
			this.cmbCurrency1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbCurrency1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbCurrency1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmbCurrency1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbCurrency1.FormattingEnabled = true;
			this.cmbCurrency1.ItemHeight = 16;
			this.cmbCurrency1.Location = new System.Drawing.Point(224, 7);
			this.cmbCurrency1.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.cmbCurrency1.Name = "cmbCurrency1";
			this.cmbCurrency1.Size = new System.Drawing.Size(168, 22);
			this.cmbCurrency1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbCurrency1.TabIndex = 0;
			this.chkShowEradatDetails.AutoSize = true;
			this.chkShowEradatDetails.Checked = true;
			this.chkShowEradatDetails.CheckState = System.Windows.Forms.CheckState.Checked;
			this.tableLayoutPanel2.SetColumnSpan(this.chkShowEradatDetails, 3);
			this.chkShowEradatDetails.Dock = System.Windows.Forms.DockStyle.Top;
			this.chkShowEradatDetails.Location = new System.Drawing.Point(395, 58);
			this.chkShowEradatDetails.Name = "chkShowEradatDetails";
			this.chkShowEradatDetails.Size = new System.Drawing.Size(270, 17);
			this.chkShowEradatDetails.TabIndex = 1;
			this.chkShowEradatDetails.Text = "عرض تفاصيل المصروفات والايرادات والفوارق";
			this.chkShowEradatDetails.UseVisualStyleBackColor = true;
			this.chkHideEradat.AutoSize = true;
			this.chkHideEradat.ForeColor = System.Drawing.Color.DarkGray;
			this.chkHideEradat.Location = new System.Drawing.Point(242, 58);
			this.chkHideEradat.Name = "chkHideEradat";
			this.chkHideEradat.Size = new System.Drawing.Size(147, 17);
			this.chkHideEradat.TabIndex = 1;
			this.chkHideEradat.Text = "اخفاء المصروفات والايرادات";
			this.chkHideEradat.UseVisualStyleBackColor = true;
			this.chkHideEradat.CheckedChanged += new System.EventHandler(chkHideEradat_CheckedChanged);
			this.label14.AutoSize = true;
			this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label14.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new System.Drawing.Point(187, 5);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(34, 24);
			this.label14.TabIndex = 0;
			this.label14.Text = "الفترة";
			this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.dtp_1.CustomFormat = "dd/MM/yyyy";
			this.dtp_1.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp_1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp_1.Location = new System.Drawing.Point(61, 32);
			this.dtp_1.Name = "dtp_1";
			this.dtp_1.Size = new System.Drawing.Size(120, 20);
			this.dtp_1.TabIndex = 2;
			this.dtpTo_1.CustomFormat = "dd/MM/yyyy";
			this.dtpTo_1.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtpTo_1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpTo_1.Location = new System.Drawing.Point(61, 58);
			this.dtpTo_1.Name = "dtpTo_1";
			this.dtpTo_1.Size = new System.Drawing.Size(120, 20);
			this.dtpTo_1.TabIndex = 2;
			this.dtpTo_1.Visible = false;
			this.btnRefersh.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnRefersh.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel2.SetColumnSpan(this.btnRefersh, 2);
			this.btnRefersh.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnRefersh.Image = (System.Drawing.Image)resources.GetObject("btnRefersh.Image");
			this.btnRefersh.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnRefersh.ImageTextSpacing = 5;
			this.btnRefersh.Location = new System.Drawing.Point(622, 128);
			this.btnRefersh.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnRefersh.Name = "btnRefersh";
			this.btnRefersh.Size = new System.Drawing.Size(92, 29);
			this.btnRefersh.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnRefersh.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnRefersh.TabIndex = 13;
			this.btnRefersh.Text = "تحديث";
			this.btnRefersh.Click += new System.EventHandler(btnRefersh_Click);
			this.btnPrintAll1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPrintAll1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPrintAll1.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnPrintAll1.Image = (System.Drawing.Image)resources.GetObject("btnPrintAll1.Image");
			this.btnPrintAll1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPrintAll1.ImageTextSpacing = 5;
			this.btnPrintAll1.Location = new System.Drawing.Point(512, 128);
			this.btnPrintAll1.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPrintAll1.Name = "btnPrintAll1";
			this.btnPrintAll1.Size = new System.Drawing.Size(108, 29);
			this.btnPrintAll1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPrintAll1.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPrintAll1.TabIndex = 12;
			this.btnPrintAll1.Text = "طباعة الكل";
			this.btnPrintAll1.Click += new System.EventHandler(btnPrintAll1_Click);
			this.btnPrintOne1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPrintOne1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPrintOne1.Image = (System.Drawing.Image)resources.GetObject("btnPrintOne1.Image");
			this.btnPrintOne1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPrintOne1.ImageTextSpacing = 5;
			this.btnPrintOne1.Location = new System.Drawing.Point(393, 128);
			this.btnPrintOne1.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPrintOne1.Name = "btnPrintOne1";
			this.btnPrintOne1.Size = new System.Drawing.Size(117, 29);
			this.btnPrintOne1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPrintOne1.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPrintOne1.TabIndex = 12;
			this.btnPrintOne1.Text = "طباعة المحدد";
			this.btnPrintOne1.Click += new System.EventHandler(btnPrintOne1_Click);
			this.btnClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnClose.Image = (System.Drawing.Image)resources.GetObject("btnClose.Image");
			this.btnClose.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnClose.ImageTextSpacing = 5;
			this.btnClose.Location = new System.Drawing.Point(270, 128);
			this.btnClose.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(121, 29);
			this.btnClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnClose.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnClose.TabIndex = 14;
			this.btnClose.Text = "خــــروج";
			this.btnClose.Click += new System.EventHandler(btnClose_Click);
			this.chkHideZero.AutoSize = true;
			this.chkHideZero.BackColor = System.Drawing.Color.Lavender;
			this.chkHideZero.Checked = true;
			this.chkHideZero.CheckState = System.Windows.Forms.CheckState.Checked;
			this.tableLayoutPanel2.SetColumnSpan(this.chkHideZero, 3);
			this.chkHideZero.Dock = System.Windows.Forms.DockStyle.Top;
			this.chkHideZero.Location = new System.Drawing.Point(395, 84);
			this.chkHideZero.Name = "chkHideZero";
			this.chkHideZero.Size = new System.Drawing.Size(270, 17);
			this.chkHideZero.TabIndex = 1;
			this.chkHideZero.Text = "اخفاء القيم الحسابات الصفرية";
			this.chkHideZero.UseVisualStyleBackColor = false;
			this.superTabItem1.AttachedControl = this.superTabControlPanel1;
			this.superTabItem1.GlobalItem = false;
			this.superTabItem1.Name = "superTabItem1";
			this.superTabItem1.Text = "كافة الحسابات";
			this.treeVew.BackColor = System.Drawing.Color.White;
			this.treeVew.Dock = System.Windows.Forms.DockStyle.Fill;
			this.treeVew.Font = new System.Drawing.Font("Tahoma", 9f);
			this.treeVew.FullRowSelect = true;
			this.treeVew.HideSelection = false;
			this.treeVew.HotTracking = true;
			this.treeVew.ImageIndex = 0;
			this.treeVew.ImageList = this.imageList1;
			this.treeVew.Indent = 19;
			this.treeVew.ItemHeight = 22;
			this.treeVew.Location = new System.Drawing.Point(992, 67);
			this.treeVew.Margin = new System.Windows.Forms.Padding(0, 2, 0, 1);
			this.treeVew.Name = "treeVew";
			this.treeVew.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.tableLayoutPanel1.SetRowSpan(this.treeVew, 2);
			this.treeVew.SelectedImageIndex = 0;
			this.treeVew.Size = new System.Drawing.Size(222, 451);
			this.treeVew.TabIndex = 208;
			this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "floder.png");
			this.imageList1.Images.SetKeyName(1, "account.png");
			this.openFileDialog1.FileName = "openFileDialog1";
			base.AcceptButton = this.btnRefersh;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1214, 519);
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmAccountsReports";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "شاشة العملات";
			base.Load += new System.EventHandler(frmAccountsReports_Load_1);
			base.Shown += new System.EventHandler(frmAccountsReports_Shown);
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgv).EndInit();
			this.panelEx1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).EndInit();
			this.superTabControl1.ResumeLayout(false);
			this.superTabControlPanel2.ResumeLayout(false);
			this.tableLayoutPanel3.ResumeLayout(false);
			this.tableLayoutPanel3.PerformLayout();
			this.superTabControlPanel1.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel2.PerformLayout();
			base.ResumeLayout(false);
			InitializeResponsiveLayout();
		}

		private void InitializeResponsiveLayout()
		{
			ResetStatementTable(tableLayoutPanel2, 3, 4);
			tableLayoutPanel2.Controls.Add(cmbRptType1, 0, 0);
			tableLayoutPanel2.Controls.Add(cmbCurrency1, 1, 0);
			tableLayoutPanel2.Controls.Add(cmbAccountType, 2, 0);
			var period = StatementFlow("statementPeriod", label14, cmbShowType1, dtp_1, dtpTo_1);
			tableLayoutPanel2.Controls.Add(period, 0, 1); tableLayoutPanel2.SetColumnSpan(period, 3);
			var allOptions = StatementFlow("statementAllOptions", chkShowEradatDetails, chkHideEradat, chkHideZero);
			tableLayoutPanel2.Controls.Add(allOptions, 0, 2); tableLayoutPanel2.SetColumnSpan(allOptions, 3);
			var allActions = StatementFlow("statementAllActions", btnRefersh, btnPrintAll1, btnPrintOne1, btnClose);
			tableLayoutPanel2.Controls.Add(allActions, 0, 3); tableLayoutPanel2.SetColumnSpan(allActions, 3);

			ResetStatementTable(tableLayoutPanel3, 3, 5);
			tableLayoutPanel3.Controls.Add(cmbCurrency2, 0, 0);
			tableLayoutPanel3.Controls.Add(cmbDoc, 1, 0);
			tableLayoutPanel3.Controls.Add(txtAccountName, 2, 0);
			var options = StatementFlow("statementSingleOptions", chkWithDetials, chkWithoutBackAmount, chkInvoiceDetails);
			tableLayoutPanel3.Controls.Add(options, 0, 1); tableLayoutPanel3.SetColumnSpan(options, 2);
			var singleDates = StatementFlow("statementSingleDates", cmbShowType2, dtp_2, dtpTo_2);
			tableLayoutPanel3.Controls.Add(singleDates, 0, 2); tableLayoutPanel3.SetColumnSpan(singleDates, 2);
			tableLayoutPanel3.Layout += delegate
			{
				Control periodField = singleDates.Controls.Cast<Control>().FirstOrDefault(control => control.Name == "period_cmbShowType2");
				if (periodField == null || tableLayoutPanel3.ClientSize.Width <= 0) return;
				float share = Math.Max(2f / 3f, Math.Min(.85f, (periodField.GetPreferredSize(Size.Empty).Width + periodField.Margin.Horizontal + 2f) / tableLayoutPanel3.ClientSize.Width));
				float columnWidth = share * 50f;
				if (Math.Abs(tableLayoutPanel3.ColumnStyles[0].Width - columnWidth) < .01f) return;
				tableLayoutPanel3.ColumnStyles[0].Width = columnWidth; tableLayoutPanel3.ColumnStyles[1].Width = columnWidth;
				tableLayoutPanel3.ColumnStyles[2].Width = 100f - share * 100f;
			};
			tableLayoutPanel3.Controls.Add(lbxAccounts, 2, 1); tableLayoutPanel3.SetRowSpan(lbxAccounts, 3);
			lbxAccounts.Dock = DockStyle.Fill; lbxAccounts.MinimumSize = new Size(0, 82); lbxAccounts.Height = 82;
			var matching = StatementFlow("statementMatching", btnEditDoc2);
			tableLayoutPanel3.Controls.Add(matching, 0, 3); tableLayoutPanel3.SetColumnSpan(matching, 2);
			var singleActions = StatementFlow("statementSingleActions", btnRefresh2, btnPrintAll2, btnPrintOne2, btnEditDoc, buttonX6);
			tableLayoutPanel3.Controls.Add(singleActions, 0, 4); tableLayoutPanel3.SetColumnSpan(singleActions, 3);

			foreach (Control input in new Control[] { cmbCurrency1, cmbCurrency2, cmbRptType1, cmbAccountType, cmbDoc, txtAccountName, dtp_1, dtp_2, dtpTo_1, dtpTo_2 })
			{
				input.Dock = input.Parent is FlowLayoutPanel ? DockStyle.None : DockStyle.Top;
				input.Margin = new WinPadding(2, 1, 2, 1); input.MinimumSize = Size.Empty;
			}
			foreach (DateTimePicker date in new[] { dtp_1, dtp_2, dtpTo_1, dtpTo_2 })
			{
				date.Format = DateTimePickerFormat.Short; date.Width = 150;
			}
			superTabControl1.Dock = DockStyle.None;
			superTabControl1.Margin = WinPadding.Empty;
			superTabControl1.ControlBox.CloseBox.Visible = false;
			superTabControl1.ControlBox.MenuBox.Visible = false;
			panelEx1.Text = "كشف حساب";
			var header = new AccountStatementHeader(panelEx1, cmbBranch1, treeVew, superTabControl1, dgv);
			foreach (Control child in tableLayoutPanel1.Controls) { tableLayoutPanel1.SetColumnSpan(child, 1); tableLayoutPanel1.SetRowSpan(child, 1); }
			tableLayoutPanel1.Controls.Clear(); tableLayoutPanel1.ColumnStyles.Clear(); tableLayoutPanel1.RowStyles.Clear();
			tableLayoutPanel1.ColumnCount = 1; tableLayoutPanel1.RowCount = 1;
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			tableLayoutPanel1.Controls.Add(header, 0, 0);
			tableLayoutPanel1.Padding = WinPadding.Empty; tableLayoutPanel1.Margin = WinPadding.Empty;
			tableLayoutPanel1.Layout += delegate { header.PerformLayout(); };
			tableLayoutPanel2.SizeChanged += delegate { header.PerformLayout(); };
			tableLayoutPanel3.SizeChanged += delegate { header.PerformLayout(); };
			MinimumSize = Size.Empty; AutoScroll = false;
			PerformLayout();
		}

		private static void ResetStatementTable(TableLayoutPanel table, int columns, int rows)
		{
			foreach (Control child in table.Controls) { table.SetColumnSpan(child, 1); table.SetRowSpan(child, 1); }
			table.Controls.Clear(); table.ColumnStyles.Clear(); table.RowStyles.Clear();
			table.ColumnCount = columns; table.RowCount = rows; table.Dock = DockStyle.Top;
			table.AutoSize = true; table.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			table.Padding = WinPadding.Empty; table.Margin = WinPadding.Empty;
			for (int column = 0; column < columns; column++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
			for (int row = 0; row < rows; row++) table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		}

		private static FlowLayoutPanel StatementFlow(string name, params Control[] controls)
		{
			var flow = new StatementFlowPanel { Name = name, Dock = DockStyle.Top, AutoSize = true,
				AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, FlowDirection = FlowDirection.RightToLeft,
				RightToLeft = RightToLeft.No, Margin = WinPadding.Empty, Padding = WinPadding.Empty };
			foreach (Control control in controls)
			{
				control.Dock = DockStyle.None; control.Margin = new WinPadding(3, 1, 3, 1);
				control.Anchor = AnchorStyles.Top | AnchorStyles.Right; flow.Controls.Add(control);
			}
			return flow;
		}

		private sealed class StatementFlowPanel : FlowLayoutPanel
		{
			public override Size GetPreferredSize(Size proposedSize)
			{
				Size preferred = base.GetPreferredSize(proposedSize);
				int bottom = Controls.Cast<Control>().Where(child => child.Visible)
					.Select(child => child.Bottom + child.Margin.Bottom).DefaultIfEmpty(0).Max();
				preferred.Height = Math.Max(preferred.Height, bottom + Padding.Bottom);
				return preferred;
			}
		}

		private sealed class AccountStatementTabs : SuperTabControl
		{
			public override Size GetPreferredSize(Size proposedSize)
			{
				int width = Math.Max(1, proposedSize.Width > 0 ? proposedSize.Width : Width), height = 0;
				foreach (Control page in Controls)
					if (page is SuperTabControlPanel && (SelectedTab == null || page == SelectedTab.AttachedControl))
						foreach (Control editor in page.Controls)
							height = Math.Max(height, editor.GetPreferredSize(new Size(width, 0)).Height);
				return new Size(width, height + Math.Max(25, (TabFont ?? Font ?? SystemFonts.DefaultFont).Height + 12));
			}
		}

		private sealed class AccountStatementHeader : Panel
		{
			private readonly PanelEx title;
			private readonly ComboBoxEx branch;
			private readonly TreeView tree;
			private readonly SuperTabControl tabs;
			private readonly DataGridView grid;
			private bool arranging;
			private int TitleHeight { get { return Math.Max(title.MinimumSize.Height, Math.Max(title.Font.Height + 10, title.Controls.Cast<Control>().Select(child => child.MinimumSize.Height).DefaultIfEmpty(0).Max())); } }
			internal AccountStatementHeader(PanelEx title, ComboBoxEx branch, TreeView tree, SuperTabControl tabs, DataGridView grid)
			{
				Name = "accountStatementEditor"; Dock = DockStyle.Fill; RightToLeft = RightToLeft.No;
				Margin = WinPadding.Empty; Padding = WinPadding.Empty; Width = 1180;
				DoubleBuffered = true;
				this.title = title;
				title.SizeChanged += delegate { PerformLayout(); };
				this.branch = branch; this.tree = tree; this.tabs = tabs; this.grid = grid;
				foreach (Control child in new Control[] { title, branch, tree, tabs, grid })
				{
					child.Dock = DockStyle.None; child.Anchor = AnchorStyles.Top | AnchorStyles.Left;
					child.RightToLeft = RightToLeft.Yes; child.Margin = WinPadding.Empty; Controls.Add(child);
				}
			}
			public override Size GetPreferredSize(Size proposedSize)
			{
				int width = Math.Max(1, proposedSize.Width > 0 ? proposedSize.Width : Width);
				return new Size(width, TitleHeight + tabs.GetPreferredSize(new Size(width * 74 / 100, 0)).Height + 120);
			}
			protected override void OnLayout(LayoutEventArgs e)
			{
				base.OnLayout(e); if (arranging || title == null) return; arranging = true;
				try
				{
					int width = Math.Max(1, ClientSize.Width), height = Math.Max(1, ClientSize.Height), titleHeight = TitleHeight;
					int treeWidth = Math.Min(width * 38 / 100, Math.Max((int)Math.Round(220 * DeviceDpi / 96f), width * 24 / 100));
					int editorLeft = treeWidth + 4, editorWidth = Math.Max(1, width - editorLeft);
					title.SetBounds(0, 0, width, titleHeight);
					titleHeight = title.Bottom;
					int editorHeight = Math.Min(Math.Max(1, height - titleHeight), tabs.GetPreferredSize(new Size(editorWidth, 0)).Height);
					tabs.SetBounds(editorLeft, titleHeight, editorWidth, editorHeight);
					grid.SetBounds(editorLeft, tabs.Bottom, editorWidth, Math.Max(0, height - tabs.Bottom));
					branch.SetBounds(0, titleHeight, treeWidth, branch.PreferredHeight);
					tree.SetBounds(0, branch.Bottom + 1, treeWidth, Math.Max(1, height - branch.Bottom - 1));
				}
				finally { arranging = false; }
			}
		}
	}
}
