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
	public class frm_TrialBalance : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private string date_type;

		private Cls_Permissions per = new Cls_Permissions();

		private string masrofat;

		private string select_report;

		private string levels;

		private double val1;

		private double val2;

		private double val3;

		private double val4;

		private double val5;

		private double val6;

		private CultureInfo culturez = new CultureInfo("en-US");

		private ReportDataSource rs = new ReportDataSource();

		private IContainer components;

		private DateTimePicker dtp_selected;

		private Button button2;

		private Button button6;

		private Button button1;

		private BalloonTip ballon;

		private DateTimePicker dtp_selected2;

		private CheckBox chk_hedden;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private Label label11;

		private PanelEx panelEx2;

		private ComboBoxEx cmb_showType;

		private ComboBoxEx cmb_level;

		private Label label7;

		private TableLayoutPanel tableLayoutPanel1;

		private DataGridViewX dgv_currency;

		public frm_TrialBalance()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		public void get_first()
		{
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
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
			cmb_showType.DataSource = dataTable;
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "AllLevels";
			dataTable2.Rows[0]["sho_diplay"] = "كـافـة المستويـات";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["sho_type"] = "1";
			dataTable2.Rows[1]["sho_diplay"] = "المستـــــوى الأول";
			dataTable2.Rows.Add();
			dataTable2.Rows[2]["sho_type"] = "2";
			dataTable2.Rows[2]["sho_diplay"] = "المستـــوى الثاني";
			dataTable2.Rows.Add();
			dataTable2.Rows[3]["sho_type"] = "3";
			dataTable2.Rows[3]["sho_diplay"] = "المستـــوى الثالث";
			dataTable2.Rows.Add();
			dataTable2.Rows[4]["sho_type"] = "3";
			dataTable2.Rows[4]["sho_diplay"] = "المستـــوى الرابع";
			cmb_level.DataSource = dataTable2;
			cmb_level.DisplayMember = "sho_diplay";
			cmb_level.ValueMember = "sho_type";
		}

		public void get_showType()
		{
			try
			{
				if (cmb_showType.SelectedValue.ToString() == "toDay")
				{
					date_type = "thed<='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneDay")
				{
					date_type = "thed='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "between")
				{
					dtp_selected2.Visible = true;
					date_type = "thed between '" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "' and '" + dtp_selected2.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneMounth")
				{
					date_type = "month(thed)='" + dtp_selected.Value.Date.Month + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "Oneyear")
				{
					date_type = "year(thed)='" + dtp_selected.Value.Date.Year + "'";
				}
			}
			catch
			{
			}
		}

		private void frm_TrialBalance_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
			get_first();
		}

		public void get_levels()
		{
			try
			{
				if (cmb_level.SelectedValue.ToString() == "AllLevels")
				{
					levels = "";
				}
				else
				{
					levels = " and levels=" + cmb_level.SelectedValue.ToString();
				}
			}
			catch
			{
			}
		}

		public void general()
		{
			try
			{
				string text = "select case when a.accounttype<>'رئيسي' then case when (select abs(sum(v.mcamount)) from " + AccountVisibility.ReportSource("vewMain", "v") + " where  v.doctype like '%افتتاحي%' and v.mcamount<0 and v.accountNumber like ''+a.accountNumber+'%' )>0 then CONVERT(varchar(64), (CAST(abs((select abs(sum(v.mcamount)) from " + AccountVisibility.ReportSource("vewMain", "v") + " where  v.doctype like '%افتتاحي%' and v.mcamount<0 and v.accountNumber like ''+a.accountNumber+'%')) AS decimal(38,18)))) else '' end else '' end as [M1],\r\n case when a.accounttype<>'رئيسي' then case when (select abs(sum(v.mcamount)) from " + AccountVisibility.ReportSource("vewMain", "v") + " where  v.doctype like '%افتتاحي%' and v.mcamount>0 and v.accountNumber like ''+a.accountNumber+'%' )>0 then CONVERT(varchar(64), (CAST(abs((select abs(sum(v.mcamount)) from " + AccountVisibility.ReportSource("vewMain", "v") + " where   v.doctype like '%افتتاحي%' and v.mcamount>0 and v.accountNumber like ''+a.accountNumber+'%' )) AS decimal(38,18)))) else '' end else '' end  as [M2],\r\n case when a.accounttype<>'رئيسي' then case when (select abs(sum(v.mcamount)) from " + AccountVisibility.ReportSource("vewMain", "v") + " where  v.doctype not like '%افتتاحي%' and v.mcamount<0 and v.accountNumber like ''+a.accountNumber+'%' )>0 then CONVERT(varchar(64), (CAST(abs((select abs(sum(v.mcamount)) from " + AccountVisibility.ReportSource("vewMain", "v") + " where  v.doctype not like '%افتتاحي%' and v.mcamount<0 and v.accountNumber like ''+a.accountNumber+'%')) AS decimal(38,18)))) else '' end else '' end  as [M3],\r\n case when a.accounttype<>'رئيسي' then case when (select abs(sum(v.mcamount)) from " + AccountVisibility.ReportSource("vewMain", "v") + " where  v.doctype not like '%افتتاحي%' and v.mcamount>0 and v.accountNumber like ''+a.accountNumber+'%' )>0  then CONVERT(varchar(64), (CAST(abs((select abs(sum(v.mcamount)) from " + AccountVisibility.ReportSource("vewMain", "v") + " where v.doctype not like '%افتتاحي%' and v.mcamount>0 and v.accountNumber like ''+a.accountNumber+'%' )) AS decimal(38,18)))) else '' end else '' end  as [M4],\r\n\r\n case when a.accounttype<>'رئيسي' then case when (select sum(v.mcamount) from " + AccountVisibility.ReportSource("vewMain", "v") + " where v.accountNumber like ''+a.accountNumber+'%' )<0 then\r\nCONVERT(varchar(64), (CAST(abs((select abs(sum(v.mcamount)) from " + AccountVisibility.ReportSource("vewMain", "v") + " where  v.accountNumber like ''+a.accountNumber+'%' )) AS decimal(38,18)))) else '' end else '' end  as [MT],\r\n case when a.accounttype<>'رئيسي' then case when (select sum(v.mcamount) from " + AccountVisibility.ReportSource("vewMain", "v") + " where  v.accountNumber like ''+a.accountNumber+'%' )>0 then\r\nCONVERT(varchar(64), (CAST(abs((select abs(sum(v.mcamount)) from " + AccountVisibility.ReportSource("vewMain", "v") + " where v.accountNumber like ''+a.accountNumber+'%' )) AS decimal(38,18)))) else '' end else '' end  as [MTT],\r\na.accountnumber,a.accountname\r\n,case when LEN(a.accountnumber)=1 then 1   else\r\n case   when LEN(a.accountnumber)<>1 and a.accounttype='رئيسي'  then 2  else 3  end  end as levels\r\nfrom tblAccounts a \r\nwhere a.accountnumber<>'0' " + AccountVisibility.And("a.id") + "\r\n";
				val1 = (val2 = (val3 = (val4 = (val5 = (val6 = 0.0)))));
				get_levels();
				get_showType();
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("عـ1 \n مدين");
				dataTable.Columns.Add("عـ1 \n دائن");
				dataTable.Columns.Add("عـ2 \n مدين");
				dataTable.Columns.Add("عـ2 \n دائن");
				dataTable.Columns.Add("عـ3 \n مدين");
				dataTable.Columns.Add("عـ3 \n دائن");
				dataTable.Columns.Add("رقم الحساب");
				dataTable.Columns.Add("عـ3 \n اسم الحساب");
				dataTable.Columns.Add("المستوى");
				masrofat = "";
				new DataTable();
				DataTable dataTable2 = new DataTable();
				new DataTable();
				new DataTable();
				new DataTable();
				new DataTable();
				new DataTable();
				if (chk_hedden.Checked)
				{
					masrofat = " and (select count(v.mcamount) from " + AccountVisibility.ReportSource("vewMain", "v") + " where v.accountnumber like ''+a.accountnumber+'')>0 ";
				}
				if (cmb_level.SelectedIndex > 0 && cmb_level.SelectedIndex != 4)
				{
					select_report = text.Replace("case when a.accounttype<>'رئيسي' then", "").Replace("else '' end else '' end", "else '' end");
					select_report = select_report + " and LEN(a.accountnumber)=" + cmb_level.SelectedIndex + " and a.accounttype='رئيسي'";
				}
				else if (cmb_level.SelectedIndex == 4)
				{
					select_report = text;
					select_report += " and a.accounttype<>'رئيسي'";
				}
				else if (cmb_level.SelectedIndex == 0)
				{
					select_report = text;
				}
				select_report += masrofat;
				select_report += " group by a.accountname,a.accountnumber,accounttype,a.accountnumber\r\norder by a.accountnumber + '%'";
				dataTable2 = Requests.getData(select_report);
				if (dataTable2.Rows.Count > 0)
				{
					for (int i = 0; i < dataTable2.Rows.Count; i++)
					{
						dataTable.Rows.Add(dataTable2.Rows[i][0].ToString(), dataTable2.Rows[i][1].ToString(), dataTable2.Rows[i][2].ToString(), dataTable2.Rows[i][3].ToString(), dataTable2.Rows[i][4].ToString(), dataTable2.Rows[i][5].ToString(), dataTable2.Rows[i][6].ToString(), dataTable2.Rows[i][7].ToString(), dataTable2.Rows[i][8].ToString());
						if (dataTable2.Rows[i][0].ToString() != "")
						{
							val1 += double.Parse(dataTable2.Rows[i][0].ToString(), culturez);
						}
						if (dataTable2.Rows[i][1].ToString() != "")
						{
							val2 += double.Parse(dataTable2.Rows[i][1].ToString(), culturez);
						}
						if (dataTable2.Rows[i][2].ToString() != "")
						{
							val3 += double.Parse(dataTable2.Rows[i][2].ToString(), culturez);
						}
						if (dataTable2.Rows[i][3].ToString() != "")
						{
							val4 += double.Parse(dataTable2.Rows[i][3].ToString(), culturez);
						}
						if (dataTable2.Rows[i][4].ToString() != "")
						{
							val5 += double.Parse(dataTable2.Rows[i][4].ToString(), culturez);
						}
						if (dataTable2.Rows[i][5].ToString() != "")
						{
							val6 += double.Parse(dataTable2.Rows[i][5].ToString(), culturez);
						}
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add(FormatNumber(val1), FormatNumber(val2), FormatNumber(val3), FormatNumber(val4), FormatNumber(val5), FormatNumber(val6), 0, "الإجمــــــالي", "1"));
				}
				dgv_currency.DataSource = dataTable;
				dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dgv_currency.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dgv_currency.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;
				if (dgv_currency.Rows.Count > 1)
				{
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightGreen;
				}
				dgv_currency.Columns[0].Width = 120;
				dgv_currency.Columns[1].Width = 110;
				dgv_currency.Columns[2].Width = 110;
				dgv_currency.Columns[3].Width = 110;
				dgv_currency.Columns[4].Width = 110;
				dgv_currency.Columns[5].Width = 110;
				dgv_currency.Columns[6].Width = 100;
				dgv_currency.Columns[7].Width = 250;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message + " in GENERAL() FUNCTION");
			}
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		private void button2_Click(object sender, EventArgs e)
		{
			general();
			styles();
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
				List<Cls_SendData_ToReports> list = new List<Cls_SendData_ToReports>();
				list.Clear();
				new frm_ShowReport();
				for (int j = 0; j < num3; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					Cls_SendData_ToReports item = new Cls_SendData_ToReports
					{
						param1 = dgv_currency.Rows[index].Cells[0].Value.ToString(),
						param2 = dgv_currency.Rows[index].Cells[1].Value.ToString(),
						param3 = dgv_currency.Rows[index].Cells[2].Value.ToString(),
						param4 = dgv_currency.Rows[index].Cells[3].Value.ToString(),
						param5 = dgv_currency.Rows[index].Cells[4].Value.ToString(),
						param6 = dgv_currency.Rows[index].Cells[5].Value.ToString(),
						param7 = dgv_currency.Rows[index].Cells[6].Value.ToString(),
						param8 = dgv_currency.Rows[index].Cells[7].Value.ToString(),
						username = clsSettings.userName,
						time = DateTime.Now.ToString("dd/MM/yyyy"),
						type = "ميـــــزان المراجعة",
						ExchangeNameA = Program.dal.ExchangeNameA,
						ExchangeNameE = Program.dal.ExchangeNameE,
						AddressA = Program.dal.AddressA,
						AddressE = Program.dal.AddressE,
						Tell = Program.dal.Tell
					};
					list.Add(item);
				}
				rs.Name = "DataSet2";
				rs.Value = list;
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".MonthAmounts.rdlc";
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
			else
			{
				printSelected(0);
			}
		}

		public void styles()
		{
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].Cells[8].Value.ToString() == "1")
					{
						dgv_currency.Rows[i].DefaultCellStyle.Font = new Font("Tahoma", 8.25f, FontStyle.Bold);
					}
					else if (dgv_currency.Rows[i].Cells[8].Value.ToString() == "2")
					{
						dgv_currency.Rows[i].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					}
					else if (dgv_currency.Rows[i].Cells[4].Value.ToString() == "3")
					{
						dgv_currency.Rows[i].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Regular);
					}
				}
				dgv_currency.Columns[8].Visible = false;
			}
			catch
			{
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void cmb_showType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmb_showType.SelectedValue.ToString() == "between")
			{
				dtp_selected2.Visible = true;
			}
			else
			{
				dtp_selected2.Visible = false;
			}
		}

		private void frm_TrialBalance_Shown(object sender, EventArgs e)
		{
			general();
			styles();
		}

		private void frm_TrialBalance_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
		}

		private void panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_hedden.Checked)
			{
				chk_hedden.ForeColor = Color.Black;
			}
			else if (!chk_hedden.Checked)
			{
				chk_hedden.ForeColor = Color.DarkGray;
			}
		}

		private void dgv_currency_Paint(object sender, PaintEventArgs e)
		{
			dataAcess.Presentation.RecordGridHeader.PaintTrialBalance(dgv_currency, e.Graphics);
		}

		private void dgv_currency_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
		{
		}

		private void dgv_currency_Scroll(object sender, ScrollEventArgs e)
		{
		}

		private void dgv_currency_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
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
			this.chk_hedden = new System.Windows.Forms.CheckBox();
			this.dtp_selected2 = new System.Windows.Forms.DateTimePicker();
			this.button6 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_level = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label7 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgv_currency = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			base.SuspendLayout();
			this.chk_hedden.AutoSize = true;
			this.chk_hedden.ForeColor = System.Drawing.Color.DarkGray;
			this.chk_hedden.Location = new System.Drawing.Point(95, 59);
			this.chk_hedden.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_hedden.Name = "chk_hedden";
			this.chk_hedden.Size = new System.Drawing.Size(152, 21);
			this.chk_hedden.TabIndex = 1023;
			this.chk_hedden.Text = "إخفاء الأرصدة الصفرية";
			this.chk_hedden.UseVisualStyleBackColor = true;
			this.chk_hedden.CheckedChanged += new System.EventHandler(checkBox1_CheckedChanged);
			this.dtp_selected2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.dtp_selected2.Location = new System.Drawing.Point(5, 19);
			this.dtp_selected2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected2.Name = "dtp_selected2";
			this.dtp_selected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected2.Size = new System.Drawing.Size(119, 24);
			this.dtp_selected2.TabIndex = 1021;
			this.dtp_selected2.Visible = false;
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button6.Image = Station_System.Properties.Resources.Print1;
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(192, 163);
			this.button6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(131, 39);
			this.button6.TabIndex = 554;
			this.button6.Text = "طباعة الكل";
			this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(button6_Click);
			this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Exit;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(14, 163);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(124, 39);
			this.button1.TabIndex = 553;
			this.button1.Text = "خـــروج";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Sync1;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(361, 163);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(118, 39);
			this.button2.TabIndex = 11;
			this.button2.Text = "عـــــــــــرض";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.dtp_selected.Location = new System.Drawing.Point(130, 19);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(117, 24);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.ValueChanged += new System.EventHandler(dtp_selected_ValueChanged);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.groupBox4.BackColor = System.Drawing.Color.Azure;
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Controls.Add(this.button6);
			this.groupBox4.Controls.Add(this.button1);
			this.groupBox4.Controls.Add(this.button2);
			this.groupBox4.Location = new System.Drawing.Point(1000, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(494, 224);
			this.groupBox4.TabIndex = 268;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.chk_hedden);
			this.groupBox3.Controls.Add(this.cmb_showType);
			this.groupBox3.Controls.Add(this.cmb_level);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.dtp_selected2);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Controls.Add(this.dtp_selected);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(14, 65);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(468, 92);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.cmb_showType.DisplayMember = "Text";
			this.cmb_showType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.ItemHeight = 19;
			this.cmb_showType.Location = new System.Drawing.Point(251, 19);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(160, 25);
			this.cmb_showType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_showType.TabIndex = 1023;
			this.cmb_showType.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged);
			this.cmb_level.DisplayMember = "Text";
			this.cmb_level.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_level.FormattingEnabled = true;
			this.cmb_level.ItemHeight = 19;
			this.cmb_level.Location = new System.Drawing.Point(251, 56);
			this.cmb_level.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_level.Name = "cmb_level";
			this.cmb_level.Size = new System.Drawing.Size(160, 25);
			this.cmb_level.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_level.TabIndex = 1023;
			this.cmb_level.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged);
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(416, 61);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(30, 14);
			this.label7.TabIndex = 101;
			this.label7.Text = "الفئة";
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label11.ForeColor = System.Drawing.Color.Black;
			this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label11.Location = new System.Drawing.Point(417, 23);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(34, 14);
			this.label11.TabIndex = 101;
			this.label11.Text = "الفترة";
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(490, 34);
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
			this.panelEx2.Text = "ميزان المراجعة";
			this.tableLayoutPanel1.BackColor = System.Drawing.SystemColors.Control;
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 453);
			this.tableLayoutPanel1.TabIndex = 277;
			this.dgv_currency.BackgroundColor = System.Drawing.SystemColors.Control;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 12, 0, 12);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9.75f);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_currency.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
			this.dgv_currency.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv_currency.Location = new System.Drawing.Point(3, 233);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f);
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.RowTemplate.Height = 26;
			this.dgv_currency.Size = new System.Drawing.Size(1490, 217);
			this.dgv_currency.TabIndex = 555;
			this.dgv_currency.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(dgv_currency_CellPainting);
			this.dgv_currency.ColumnWidthChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(dgv_currency_ColumnWidthChanged);
			this.dgv_currency.Scroll += new System.Windows.Forms.ScrollEventHandler(dgv_currency_Scroll);
			this.dgv_currency.Paint += new System.Windows.Forms.PaintEventHandler(dgv_currency_Paint);
			base.AcceptButton = this.button2;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.SystemColors.Control;
			base.ClientSize = new System.Drawing.Size(1496, 453);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_TrialBalance";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "ميزان المراجعة";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_TrialBalance_FormClosing);
			base.Load += new System.EventHandler(frm_TrialBalance_Load);
			base.Shown += new System.EventHandler(frm_TrialBalance_Shown);
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			base.ResumeLayout(false);
		}
	}
}
