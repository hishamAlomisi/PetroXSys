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

namespace Station_System.PL
{
	public class frm_CurrenciesExchDeffReport : dataAcess.BaseForm
	{
		private SqlDataAdapter DataAdapter;

		private cls_getAccounts bl = new cls_getAccounts();

		private ReportDataSource rs = new ReportDataSource();

		private DataTable dt = new DataTable();

		private DataTable dtAccounts;

		private string accounts = "";

		private string group;

		private string dat;

		private string amount;

		private string group2;

		private Cls_Permissions per = new Cls_Permissions();

		private cls_login bl1 = new cls_login();

		private string select_report = "";

		private string totales = "";

		private string noDetails = "";

		private double daen;

		private double maden;

		private string date_type;

		private double totals;

		private DataTable ta = new DataTable();

		private string users;

		private IContainer components;

		private DataGridView dgv_currency;

		private Button button5;

		private Button button4;

		private Button button1;

		private Button button3;

		private BalloonTip ballon;

		private ComboBox cmb_statue;

		private DateTimePicker dtp_OneSelected2;

		private DateTimePicker dtp_OneSelected;

		private CheckBoxX chk_bydetails;

		private CheckBoxX cmb_NoPrevAmount;

		private CheckedListBox lb_accounts;

		private CheckBoxX Chk_totalbyDay;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		private ComboBoxEx cmb_OneShowType;

		private TableLayoutPanel tableLayoutPanel1;

		private ComboBoxEx cmb_branch;

		private Label label16;

		public frm_CurrenciesExchDeffReport()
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
			int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_currency.Rows.Count > 1 && cellCount > 0 && !dgv_currency.CurrentRow.Index.Equals(dgv_currency.Rows.Count - 1))
			{
				printSelectedONE(1);
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			printSelectedONE(0);
		}

		public void printSelectedONE(int type)
		{
			try
			{
				string type2 = ((!chk_bydetails.Checked) ? "تقرير فوارق صرف العملات" : ("تقرير فوارق صرف العملات(" + chk_bydetails.Text + ")"));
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
				for (int j = 0; j < num3; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					Cls_AccountReports item = new Cls_AccountReports
					{
						maden = dgv_currency.Rows[index].Cells[0].Value.ToString(),
						daen = dgv_currency.Rows[index].Cells[1].Value.ToString(),
						total = dgv_currency.Rows[index].Cells[2].Value.ToString(),
						statue = dgv_currency.Rows[index].Cells[3].Value.ToString(),
						currency = dgv_currency.Rows[index].Cells[4].Value.ToString(),
						notes = dgv_currency.Rows[index].Cells[8].Value.ToString(),
						accountname = dgv_currency.Rows[index].Cells[6].Value.ToString(),
						date = dgv_currency.Rows[index].Cells[5].Value.ToString(),
						username = clsSettings.userName,
						time = DateTime.Now.ToString("dd/MM/yyyy"),
						type = type2,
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
				if (chk_bydetails.Checked)
				{
					frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AccountReport.rdlc";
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

		public void get_accounts2()
		{
			try
			{
				getUsers();
				dtAccounts = new DataTable();
				dtAccounts = Requests.getData("select * from tblaccounts where accountnumber like '412%'  and accountnumber <>'412' " + users);
				lb_accounts.Items.Clear();
				lb_accounts.DisplayMember = "Text";
				lb_accounts.ValueMember = "Value";
				for (int i = 0; i < dtAccounts.Rows.Count; i++)
				{
					lb_accounts.Items.Insert(i, new lb_acc
					{
						Text = dtAccounts.Rows[i]["accountname"].ToString(),
						Value = dtAccounts.Rows[i]["id"].ToString()
					});
				}
				for (int j = 0; j < lb_accounts.Items.Count; j++)
				{
					lb_accounts.SetItemCheckState(j, CheckState.Checked);
				}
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
				dataTable.Rows[3]["sho_diplay"] = "خلال شهر ";
				dataTable.Rows.Add();
				dataTable.Rows[4]["sho_type"] = "Oneyear";
				dataTable.Rows[4]["sho_diplay"] = "خلال سنة ";
				cmb_OneShowType.DataSource = dataTable;
				cmb_OneShowType.DisplayMember = "sho_diplay";
				cmb_OneShowType.ValueMember = "sho_type";
			}
			catch
			{
			}
		}

		public void get_accounts()
		{
			try
			{
				for (int i = 0; i < lb_accounts.Items.Count; i++)
				{
					if (lb_accounts.GetItemCheckState(i) == CheckState.Checked)
					{
						CheckBox checkBox = (CheckBox)lb_accounts.Items[i];
						accounts.Equals("");
					}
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

		public void select_OneByCurrencyReports()
		{
			try
			{
				totals = 0.0;
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				get_OneShowType();
				get();
				select_report = "select Case When MCAmount<0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as مدين,Case When MCAmount>0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as دائن,' 'as الرصيد,' 'as حالته,currency as العملة,thed as التاريخ,doctype as المستند,docid as رقمه ,notes as البيان from vewMain where  " + accounts + date_type;
				totales = "select Case When MCAmount < 0 then abs(Amount) else 0 end as مدين,Case When MCAmount > 0 then abs(Amount) else 0 end as دائن  from vewMain where " + accounts + date_type + "  ";
				noDetails = "select amount ,currency as العملة,thed as التاريخ,doctype as المستند,docid as رقمه ,notes as البيان from vewMain where  " + accounts + date_type;
				dataTable = Requests.getData(select_report);
				dataTable3 = Requests.getData(noDetails);
				for (int i = 0; i < dataTable3.Rows.Count; i++)
				{
					totals += Convert.ToDouble(dataTable3.Rows[i][0].ToString());
					if (totals > 0.0)
					{
						dataTable.Rows[i][2] = FormatNumber(totals);
						dataTable.Rows[i][3] = "له";
					}
					else if (totals < 0.0)
					{
						dataTable.Rows[i][2] = FormatNumber(-1.0 * totals);
						dataTable.Rows[i][3] = "عليه";
					}
					else
					{
						dataTable.Rows[i][2] = "0";
						dataTable.Rows[i][3] = "صفر";
					}
				}
				dataTable2 = Requests.getData(totales);
				if (dataTable.Rows.Count > 0)
				{
					for (int j = 0; j < dataTable2.Rows.Count; j++)
					{
						maden += Convert.ToDouble(dataTable2.Rows[j][0].ToString());
						daen += Convert.ToDouble(dataTable2.Rows[j][1].ToString());
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][8] = "الاجمالــــــــــــــــــــي";
					if (totals < 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = FormatNumber(-1.0 * totals);
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "عليه";
					}
					else if (totals > 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = FormatNumber(totals);
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "له";
					}
					else
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "0";
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "صفر";
					}
					dataTable.Rows[dataTable.Rows.Count - 1][4] = dataTable.Rows[0][4].ToString();
					dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(maden);
					dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen);
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][3] = dataTable.Rows[0][3].ToString();
					if (daen - maden > 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصــــــــــــــيد لكم";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen - maden);
					}
					else if (daen - maden < 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصــــــــــــــيد عليكم";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(-1.0 * (daen - maden));
						dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
					}
					else
					{
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصــــــــــــــيد ";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
					}
					dgv_currency.DataSource = null;
					dgv_currency.DataSource = dataTable;
					dgv_currency.Columns[0].Width = 100;
					dgv_currency.Columns[1].Width = 100;
					dgv_currency.Columns[2].Width = 100;
					dgv_currency.Columns[3].Width = 70;
					dgv_currency.Columns[4].Width = 70;
					dgv_currency.Columns[5].Width = 80;
					dgv_currency.Columns[6].Width = 70;
					dgv_currency.Columns[7].Width = 70;
					if (chk_bydetails.Checked)
					{
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[2], true);
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], true);
					}
					else if (!chk_bydetails.Checked)
					{
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[2], false);
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], false);
					}
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = Color.Black;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.White;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightSkyBlue;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_currency.Columns[8].Width = 400;
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[4], false);
				}
				else if (dataTable.Rows.Count == 0)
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

		public void NoPrevAmount_OneByCurrencyReports()
		{
			try
			{
				totals = 0.0;
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				new DataTable();
				get_OneShowType();
				get();
				if (Chk_totalbyDay.Checked)
				{
					dat = " convert(varchar,thed)  ";
					group = " group by thed, currency ";
					amount = "sum(amount) as amount";
					group2 = "group by thed, currency";
				}
				else
				{
					group = "group by currency ";
					dat = "' '";
					group2 = "";
					amount = "amount";
				}
				int num;
				if (cmb_OneShowType.SelectedValue.ToString() == "OneMounth")
				{
					DataAdapter = new SqlDataAdapter("select Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as الرصيد,Case When sum(Amount)>0 then 'لــه' else ' عليه ' end as حالته,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'رصيـــــد سابــــق' as البيان from vewMain where  " + accounts + "   month(thed)<'" + dtp_OneSelected.Value.Date.Month + "' group by currency ", dataAccessLayer.con);
					DataAdapter.Fill(dataTable);
					totales = "select Case When MCAmount < 0 then abs(Amount) else 0 end as مدين,Case When MCAmount > 0 then abs(Amount) else 0 end as دائن  from vewMain where " + accounts + "   month(thed)<='" + dtp_OneSelected.Value.Date.Month + "' ";
					DataAdapter = new SqlDataAdapter("select sum(amount) as amount,currency as العملة," + dat + " as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where  " + accounts + "   month(thed)<'" + dtp_OneSelected.Value.Date.Month + "' " + group + " ", dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					DataAdapter = new SqlDataAdapter("select " + amount + " , currency as العملة," + dat + " as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where  " + accounts + "   month(thed)='" + dtp_OneSelected.Value.Date.Month + "' " + group2, dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					num = ((dataTable.Rows.Count > 0) ? 1 : 0);
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "Oneyear")
				{
					DataAdapter = new SqlDataAdapter("select Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as الرصيد,Case When sum(Amount)>0 then 'لــه' else ' عليه ' end as حالته,curreny as العملة,'' as التاريخ,' ' as المستند,' ' as رقمه ,'رصيـــــد سابــــق' as البيان from vewMain where  " + accounts + "  year(thed)<'" + dtp_OneSelected.Value.Date.Year + "' group by currency ", dataAccessLayer.con);
					DataAdapter.Fill(dataTable);
					totales = "select Case When MCAmount < 0 then abs(Amount) else 0 end as مدين,Case When MCAmount > 0 then abs(Amount) else 0 end as دائن  from vewMain where " + accounts + "    year(thed)<='" + dtp_OneSelected.Value.Date.Year + "' ";
					DataAdapter = new SqlDataAdapter("select sum(amount) as amount ,currency as العملة," + dat + " as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where " + accounts + "   year(thed)<'" + dtp_OneSelected.Value.Date.Year + "' " + group, dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					DataAdapter = new SqlDataAdapter("select " + amount + " , currency as العملة," + dat + " as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where " + accounts + "   year(thed)='" + dtp_OneSelected.Value.Date.Year + "' " + group2, dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					num = ((dataTable.Rows.Count > 0) ? 1 : 0);
				}
				else
				{
					DataAdapter = new SqlDataAdapter("select Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as الرصيد,Case When sum(Amount)>0 then 'لــه' else ' عليه ' end as حالته,currency as العملة,'' as التاريخ,' ' as المستند,' ' as رقمه ,'رصيـــــد سابــــق' as البيان from vewMain where  " + accounts + "   thed<'" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "' group by currency ", dataAccessLayer.con);
					DataAdapter.Fill(dataTable);
					if (cmb_OneShowType.SelectedValue.ToString().Equals("between"))
					{
						totales = "select Case When MCAmount < 0 then abs(Amount) else 0 end as مدين,Case When MCAmount > 0 then abs(Amount) else 0 end as دائن  from vewMain where " + accounts + "   thed <='" + dtp_OneSelected2.Value.Date.ToString("M/d/yyyy") + "' ";
					}
					else
					{
						totales = "select Case When MCAmount < 0 then abs(Amount) else 0 end as مدين,Case When MCAmount > 0 then abs(Amount) else 0 end as دائن  from vewMain where " + accounts + "   thed<='" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "' ";
					}
					DataAdapter = new SqlDataAdapter("select sum(amount) as amount ,currency as العملة," + dat + " as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where  " + accounts + "   thed<'" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "' " + group, dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					DataAdapter = new SqlDataAdapter("select " + amount + " , currency as العملة," + dat + " as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where  " + accounts + "   " + date_type + " " + group2, dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					num = ((dataTable.Rows.Count > 0) ? 1 : 0);
				}
				if (Chk_totalbyDay.Checked)
				{
					DataAdapter = new SqlDataAdapter("select Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,' 'as الرصيد,' 'as حالته,' ' as العملة,thed as التاريخ,' ' as المستند,' ' as رقمه ,' ' as البيان from vewMain where  " + accounts + "   " + date_type + " group by thed", dataAccessLayer.con);
					DataAdapter.Fill(dataTable);
				}
				else
				{
					DataAdapter = new SqlDataAdapter("select Case When MCAmount<0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as مدين,Case When MCAmount>0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as دائن,' 'as الرصيد,' 'as حالته,' ' as العملة,thed as التاريخ,doctype as المستند,docid as رقمه ,notes as البيان from vewMain where  " + accounts + "   " + date_type, dataAccessLayer.con);
					DataAdapter.Fill(dataTable);
				}
				totals = 0.0;
				if (dataTable3.Rows.Count > 0 && dataTable.Rows.Count > 0)
				{
					for (int i = 0; i < dataTable3.Rows.Count; i++)
					{
						totals += Convert.ToDouble(dataTable3.Rows[i][0].ToString());
						if (totals > 0.0)
						{
							dataTable.Rows[i][2] = FormatNumber(totals);
							dataTable.Rows[i][3] = "له";
						}
						else if (totals < 0.0)
						{
							dataTable.Rows[i][2] = FormatNumber(-1.0 * totals);
							dataTable.Rows[i][3] = "عليه";
						}
						else
						{
							dataTable.Rows[i][2] = "0";
							dataTable.Rows[i][3] = "صفر";
						}
						num++;
					}
				}
				dataTable2 = Requests.getData(totales);
				if (dataTable.Rows.Count > 0)
				{
					for (int j = 0; j < dataTable2.Rows.Count; j++)
					{
						maden += Convert.ToDouble(dataTable2.Rows[j][0].ToString());
						daen += Convert.ToDouble(dataTable2.Rows[j][1].ToString());
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][8] = "الاجمالــــــــــــــــــــي";
					if (totals < 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = FormatNumber(-1.0 * totals);
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "عليه";
					}
					else if (totals > 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = FormatNumber(totals);
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "له";
					}
					else
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "0";
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "صفر";
					}
					dataTable.Rows[dataTable.Rows.Count - 1][4] = dataTable.Rows[0][4].ToString();
					dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(maden);
					dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen);
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][3] = dataTable.Rows[0][3].ToString();
					if (daen - maden > 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصــــــــــــــيد لكم";
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "له";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen - maden);
					}
					else if (daen - maden < 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصــــــــــــــيد عليكم";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(-1.0 * (daen - maden));
						dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "عليه";
					}
					else
					{
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصــــــــــــــيد ";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "صغر";
					}
					dgv_currency.DataSource = null;
					dgv_currency.DataSource = dataTable;
					dgv_currency.Columns[0].Width = 100;
					dgv_currency.Columns[1].Width = 100;
					dgv_currency.Columns[2].Width = 100;
					dgv_currency.Columns[3].Width = 70;
					dgv_currency.Columns[4].Width = 70;
					dgv_currency.Columns[5].Width = 80;
					dgv_currency.Columns[6].Width = 70;
					dgv_currency.Columns[7].Width = 70;
					if (chk_bydetails.Checked)
					{
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[2], true);
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], true);
					}
					else if (!chk_bydetails.Checked)
					{
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[2], false);
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], false);
					}
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = Color.Black;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.White;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightSkyBlue;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_currency.Columns[8].Width = 400;
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[4], false);
				}
				else if (dataTable.Rows.Count == 0)
				{
					dataTable.Clear();
					dgv_currency.DataSource = dataTable;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message + " in NoPrevAmount_OneByCurrencyReports() function");
			}
		}

		private void cmb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (lb_accounts.CheckedItems.Count > 0)
			{
				if (!cmb_NoPrevAmount.Checked && cmb_OneShowType.SelectedValue.ToString() != "toDay")
				{
					NoPrevAmount_OneByCurrencyReports();
				}
				else if (cmb_NoPrevAmount.Checked)
				{
					select_OneByCurrencyReports();
				}
				else
				{
					select_OneByCurrencyReports();
				}
			}
			else
			{
				dgv_currency.Rows.Clear();
				dgv_currency.Refresh();
			}
			onestatue();
		}

		public void get()
		{
			accounts = "";
			for (int i = 0; i < lb_accounts.Items.Count; i++)
			{
				if (lb_accounts.GetItemChecked(i))
				{
					if (accounts.Equals(""))
					{
						accounts = " accountid in(" + (lb_accounts.Items[i] as lb_acc).Value;
					}
					else
					{
						accounts = accounts + "," + (lb_accounts.Items[i] as lb_acc).Value;
					}
				}
			}
			accounts += ")  and ";
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
		}

		private void cmb_show_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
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

		private void frm_CurrenciesExchDeff_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
		}

		private void frm_CurrenciesExchDeff_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_OneSelected2.Format = DateTimePickerFormat.Custom;
			dtp_OneSelected2.CustomFormat = "dd/MM/yyyy";
			dtp_OneSelected.Format = DateTimePickerFormat.Custom;
			dtp_OneSelected.CustomFormat = "dd/MM/yyyy";
			bl1.getBranches(cmb_branch);
			if (clsSettings.userGroupName.Contains("مدراء النظام"))
			{
				cmb_branch.Enabled = true;
			}
			else
			{
				cmb_branch.Text = clsSettings.userGroupName;
				cmb_branch.Enabled = false;
			}
			get_accounts2();
			cmb_statue.Text = "تقرير فوارق صرف العملات";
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
		}

		public void items()
		{
		}

		private void cmb_AccountsType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		public void statue()
		{
		}

		public void onestatue()
		{
			try
			{
				cmb_statue.Text = "تقرير فوارق صرف العملات " + cmb_OneShowType.Text + " " + dtp_OneSelected.Value.Date.ToString("dd/MM/yyyy");
			}
			catch
			{
			}
		}

		private void cmb_AccountsType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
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
			}
			catch
			{
			}
		}

		private void button8_Click(object sender, EventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		private void cmb_showType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		public void get_selectCurrency()
		{
		}

		public void get_OneShowType()
		{
			try
			{
				if (cmb_OneShowType.SelectedValue.ToString() == "toDay")
				{
					date_type = "thed<='" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "OneDay")
				{
					date_type = "thed='" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "between")
				{
					date_type = "thed between '" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "' and '" + dtp_OneSelected2.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "OneMounth")
				{
					date_type = "month(thed)='" + dtp_OneSelected.Value.Date.Month + "'";
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "Oneyear")
				{
					date_type = "year(thed)='" + dtp_OneSelected.Value.Date.Year + "'";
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
			ta = bl.get_accounts("main");
			dgv_currency.DataSource = ta;
		}

		private void cmb_showAccountType_SelectedValueChanged(object sender, EventArgs e)
		{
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
			onestatue();
		}

		private void cmb_OneShowType_SelectedValueChanged(object sender, EventArgs e)
		{
			if (cmb_OneShowType.SelectedValue.ToString() == "between")
			{
				dtp_OneSelected2.Visible = true;
			}
			else
			{
				dtp_OneSelected2.Visible = false;
			}
			onestatue();
		}

		private void superTabItem2_Click(object sender, EventArgs e)
		{
		}

		private void superTabItem1_Click(object sender, EventArgs e)
		{
			statue();
		}

		private void cmb_OneCurrency_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void lb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_OneShowType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			if (cmb_OneShowType.SelectedValue.ToString() == "between")
			{
				dtp_OneSelected2.Visible = true;
			}
			else
			{
				dtp_OneSelected2.Visible = false;
			}
			onestatue();
		}

		private void cmb_doc_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_KeyDown(object sender, KeyEventArgs e)
		{
		}

		private void cmb_showAccountType_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				button8_Click(sender, e);
			}
		}

		private void lb_accounts_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		private void chk_bydetails_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_bydetails.Checked)
			{
				chk_bydetails.TextColor = Color.Black;
			}
			else if (!chk_bydetails.Checked)
			{
				chk_bydetails.TextColor = Color.DarkGray;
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

		private void cmb_NoPrevAmount_CheckedChanged(object sender, EventArgs e)
		{
			if (cmb_NoPrevAmount.Checked)
			{
				cmb_NoPrevAmount.TextColor = Color.Black;
			}
			else if (!cmb_NoPrevAmount.Checked)
			{
				cmb_NoPrevAmount.TextColor = Color.DarkGray;
			}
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
			lb_accounts.BackColor = Color.LightSkyBlue;
		}

		private void Chk_totalbyDay_CheckedChanged(object sender, EventArgs e)
		{
			if (Chk_totalbyDay.Checked)
			{
				Chk_totalbyDay.TextColor = Color.Black;
			}
			else if (!Chk_totalbyDay.Checked)
			{
				Chk_totalbyDay.TextColor = Color.DarkGray;
			}
		}

		private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
		{
			get_accounts2();
		}

		private void getUsers()
		{
			users = " ";
			if (cmb_branch.SelectedIndex < 0)
			{
				users = " ";
			}
			else if (!cmb_branch.Enabled)
			{
				users = bl1.getsList_OFAccount(Program.groupUser_id.ToString(), "id");
			}
			else if (cmb_branch.SelectedIndex == 0)
			{
				users = " ";
			}
			else
			{
				users = bl1.getsList_OFAccount(cmb_branch.SelectedValue.ToString(), "id");
			}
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
			if (e.KeyCode == Keys.Return)
			{
				get();
			}
		}

		private void cmb_accounts_KeyDown_1(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
		}

		private void txt_from_acco_number_TextChanged(object sender, EventArgs e)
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_CurrenciesExchDeffReport));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.lb_accounts = new System.Windows.Forms.CheckedListBox();
			this.cmb_statue = new System.Windows.Forms.ComboBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label16 = new System.Windows.Forms.Label();
			this.cmb_OneShowType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button5 = new System.Windows.Forms.Button();
			this.Chk_totalbyDay = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.button3 = new System.Windows.Forms.Button();
			this.dtp_OneSelected = new System.Windows.Forms.DateTimePicker();
			this.button4 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.cmb_NoPrevAmount = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.dtp_OneSelected2 = new System.Windows.Forms.DateTimePicker();
			this.chk_bydetails = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox4.Controls.Add(this.lb_accounts);
			this.groupBox4.Controls.Add(this.cmb_statue);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Location = new System.Drawing.Point(364, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 0, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(768, 325);
			this.groupBox4.TabIndex = 275;
			this.groupBox4.TabStop = false;
			this.lb_accounts.CheckOnClick = true;
			this.lb_accounts.FormattingEnabled = true;
			this.lb_accounts.Location = new System.Drawing.Point(9, 110);
			this.lb_accounts.Name = "lb_accounts";
			this.lb_accounts.Size = new System.Drawing.Size(305, 194);
			this.lb_accounts.TabIndex = 1022;
			this.cmb_statue.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.cmb_statue.Enabled = false;
			this.cmb_statue.Font = new System.Drawing.Font("Tahoma", 9f);
			this.cmb_statue.FormattingEnabled = true;
			this.cmb_statue.Location = new System.Drawing.Point(9, 70);
			this.cmb_statue.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_statue.Name = "cmb_statue";
			this.cmb_statue.Size = new System.Drawing.Size(752, 26);
			this.cmb_statue.TabIndex = 252;
			this.groupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox3.Controls.Add(this.cmb_branch);
			this.groupBox3.Controls.Add(this.label16);
			this.groupBox3.Controls.Add(this.cmb_OneShowType);
			this.groupBox3.Controls.Add(this.button5);
			this.groupBox3.Controls.Add(this.Chk_totalbyDay);
			this.groupBox3.Controls.Add(this.button3);
			this.groupBox3.Controls.Add(this.dtp_OneSelected);
			this.groupBox3.Controls.Add(this.button4);
			this.groupBox3.Controls.Add(this.button1);
			this.groupBox3.Controls.Add(this.cmb_NoPrevAmount);
			this.groupBox3.Controls.Add(this.dtp_OneSelected2);
			this.groupBox3.Controls.Add(this.chk_bydetails);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(321, 102);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(439, 202);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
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
			this.cmb_branch.Location = new System.Drawing.Point(11, 17);
			this.cmb_branch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch.Size = new System.Drawing.Size(279, 25);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1028;
			this.cmb_branch.SelectedIndexChanged += new System.EventHandler(cmb_branch_SelectedIndexChanged);
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = System.Drawing.Color.Black;
			this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label16.Location = new System.Drawing.Point(302, 20);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(88, 17);
			this.label16.TabIndex = 1029;
			this.label16.Text = "الفـــــــــــــرع";
			this.cmb_OneShowType.DisplayMember = "Text";
			this.cmb_OneShowType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_OneShowType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_OneShowType.FocusHighlightEnabled = true;
			this.cmb_OneShowType.FormattingEnabled = true;
			this.cmb_OneShowType.ItemHeight = 19;
			this.cmb_OneShowType.Location = new System.Drawing.Point(151, 50);
			this.cmb_OneShowType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_OneShowType.Name = "cmb_OneShowType";
			this.cmb_OneShowType.Size = new System.Drawing.Size(139, 25);
			this.cmb_OneShowType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_OneShowType.TabIndex = 1024;
			this.cmb_OneShowType.SelectedIndexChanged += new System.EventHandler(cmb_OneShowType_SelectedIndexChanged_1);
			this.cmb_OneShowType.SelectedValueChanged += new System.EventHandler(cmb_OneShowType_SelectedValueChanged);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(5, 154);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(99, 39);
			this.button5.TabIndex = 553;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.Chk_totalbyDay.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.Chk_totalbyDay.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.Chk_totalbyDay.Location = new System.Drawing.Point(316, 119);
			this.Chk_totalbyDay.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.Chk_totalbyDay.Name = "Chk_totalbyDay";
			this.Chk_totalbyDay.Size = new System.Drawing.Size(100, 28);
			this.Chk_totalbyDay.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.Chk_totalbyDay.TabIndex = 1023;
			this.Chk_totalbyDay.Text = "تجميع باليوم";
			this.Chk_totalbyDay.TextColor = System.Drawing.Color.DarkGray;
			this.Chk_totalbyDay.CheckedChanged += new System.EventHandler(Chk_totalbyDay_CheckedChanged);
			this.button3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button3.Image = (System.Drawing.Image)resources.GetObject("button3.Image");
			this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button3.Location = new System.Drawing.Point(226, 154);
			this.button3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(110, 39);
			this.button3.TabIndex = 77;
			this.button3.Text = "طباعة الكل";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click);
			this.dtp_OneSelected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_OneSelected.Location = new System.Drawing.Point(11, 50);
			this.dtp_OneSelected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_OneSelected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_OneSelected.Name = "dtp_OneSelected";
			this.dtp_OneSelected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_OneSelected.Size = new System.Drawing.Size(135, 24);
			this.dtp_OneSelected.TabIndex = 1016;
			this.dtp_OneSelected.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.button4.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button4.Image = (System.Drawing.Image)resources.GetObject("button4.Image");
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(107, 154);
			this.button4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(114, 39);
			this.button4.TabIndex = 88;
			this.button4.Text = "طباعة المحدد";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(340, 154);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(92, 39);
			this.button1.TabIndex = 11;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.cmb_NoPrevAmount.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.cmb_NoPrevAmount.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_NoPrevAmount.Location = new System.Drawing.Point(250, 83);
			this.cmb_NoPrevAmount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_NoPrevAmount.Name = "cmb_NoPrevAmount";
			this.cmb_NoPrevAmount.Size = new System.Drawing.Size(166, 28);
			this.cmb_NoPrevAmount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_NoPrevAmount.TabIndex = 1021;
			this.cmb_NoPrevAmount.Text = "بدون رصيد سابق";
			this.cmb_NoPrevAmount.TextColor = System.Drawing.Color.DarkGray;
			this.cmb_NoPrevAmount.CheckedChanged += new System.EventHandler(cmb_NoPrevAmount_CheckedChanged);
			this.dtp_OneSelected2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_OneSelected2.Location = new System.Drawing.Point(11, 82);
			this.dtp_OneSelected2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_OneSelected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_OneSelected2.Name = "dtp_OneSelected2";
			this.dtp_OneSelected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_OneSelected2.Size = new System.Drawing.Size(135, 24);
			this.dtp_OneSelected2.TabIndex = 1018;
			this.dtp_OneSelected2.Visible = false;
			this.dtp_OneSelected2.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.chk_bydetails.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_bydetails.Checked = true;
			this.chk_bydetails.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chk_bydetails.CheckValue = "Y";
			this.chk_bydetails.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_bydetails.Location = new System.Drawing.Point(277, 45);
			this.chk_bydetails.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_bydetails.Name = "chk_bydetails";
			this.chk_bydetails.Size = new System.Drawing.Size(139, 28);
			this.chk_bydetails.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_bydetails.TabIndex = 1020;
			this.chk_bydetails.Text = "مع رصيد تفصيلي";
			this.chk_bydetails.TextColor = System.Drawing.Color.Black;
			this.chk_bydetails.CheckedChanged += new System.EventHandler(chk_bydetails_CheckedChanged);
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 17);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(764, 35);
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
			this.panelEx2.Text = "تقرير حسابات الفوارق";
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.NullValue = null;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.ColumnHeadersHeight = 33;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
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
			this.dgv_currency.Location = new System.Drawing.Point(3, 335);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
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
			this.dgv_currency.Size = new System.Drawing.Size(1490, 196);
			this.dgv_currency.TabIndex = 212;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(dgv_currency_KeyDown);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 535);
			this.tableLayoutPanel1.TabIndex = 276;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1496, 535);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_CurrenciesExchDeffReport";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "تقرير حسابات الفوارق";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_CurrenciesExchDeff_FormClosing);
			base.Load += new System.EventHandler(frm_CurrenciesExchDeff_Load);
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
