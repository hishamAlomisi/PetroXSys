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

namespace Station_System.PL
{
	public class frm_FoundAmounts : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private ReportDataSource rs = new ReportDataSource();

		private DataTable dt = new DataTable();

		private double process_id;

		private string date_type;

		private string doc;

		private string curr;

		private string found;

		private string bydate;

		private string coldate;

		private string bydoc;

		private string coldoc;

		private string byfound;

		private string colfound;

		private Cls_Permissions per = new Cls_Permissions();

		private IContainer components;

		private Button button5;

		private Button button4;

		private Button button1;

		private Button button3;

		private ComboBoxEx cmbFounds;

		private Label label2;

		private Label label5;

		private ComboBoxEx cmb_Currency;

		private BalloonTip ballon;

		private Label label1;

		private ComboBoxEx cmbDocuments;

		private DateTimePicker dtp_selected2;

		private ComboBox cmb_showType;

		private DateTimePicker dtp_selected;

		private CheckBoxX chk_byDate;

		private CheckBoxX chk_byDoc;

		private CheckBoxX chk_byCurrency;

		private CheckBoxX chk_byfound;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		private TableLayoutPanel tableLayoutPanel1;

		private DataGridViewX dgv_info;

		public frm_FoundAmounts()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.ConfigureReport(this, refresh, dgv_info);
			layoutSettings.checkTableLay(this);
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button4_Click(object sender, EventArgs e)
		{
			int cellCount = dgv_info.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_info.Rows.Count > 1 && cellCount > 0 && !dgv_info.CurrentRow.Index.Equals(dgv_info.Rows.Count - 1))
			{
				printSelected(1);
			}
		}

		public void printSelected(int type)
		{
			try
			{
				int cellCount = dgv_info.GetCellCount(DataGridViewElementStates.Selected);
				ListBox listBox = new ListBox();
				int num = 0;
				int num3;
				if (cellCount > 0 && type > 0)
				{
					for (int num2 = cellCount - 1; num2 >= 0; num2--)
					{
						for (int i = 0; i < listBox.Items.Count; i++)
						{
							if (listBox.Items[i].Equals(dgv_info.SelectedCells[num2].RowIndex.ToString()))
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
							listBox.Items.Add(dgv_info.SelectedCells[num2].RowIndex.ToString());
						}
					}
					num3 = listBox.Items.Count;
				}
				else
				{
					num3 = dgv_info.Rows.Count - 1;
				}
				List<Cls_SendData_ToReports> list = new List<Cls_SendData_ToReports>();
				list.Clear();
				new frm_ShowReport();
				for (int j = 0; j < num3; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					Cls_SendData_ToReports cls_SendData_ToReports = new Cls_SendData_ToReports();
					cls_SendData_ToReports.param1 = dgv_info.Rows[index].Cells["وارد"].Value.ToString();
					cls_SendData_ToReports.param2 = dgv_info.Rows[index].Cells["منصرف"].Value.ToString();
					cls_SendData_ToReports.param3 = dgv_info.Rows[index].Cells["العملة"].Value.ToString();
					cls_SendData_ToReports.param4 = dgv_info.Rows[index].Cells["الصندوق"].Value.ToString();
					cls_SendData_ToReports.param5 = dgv_info.Rows[index].Cells["المستند"].Value.ToString();
					cls_SendData_ToReports.param6 = dgv_info.Rows[index].Cells["رقمه"].Value.ToString();
					cls_SendData_ToReports.param7 = dgv_info.Rows[index].Cells["التاريخ"].Value.ToString();
					cls_SendData_ToReports.param8 = dgv_info.Rows[index].Cells["ملاحظات"].Value.ToString();
					cls_SendData_ToReports.username = clsSettings.userName;
					cls_SendData_ToReports.time = DateTime.Now.ToString("dd/MM/yyyy");
					cls_SendData_ToReports.type = "نقدية " + cmbFounds.Text + " بـ" + cmbDocuments.Text + " بـ" + cmb_Currency.Text + " " + cmb_showType.Text + " " + dtp_selected.Value.Date.ToString("d");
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
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".DocumentsAmountRpt.rdlc";
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			printSelected(0);
		}

		public void get_currency_accounts()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			dataTable2 = bl.get_currences("sp_get_currency", "null");
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("id");
			dataTable3.Columns.Add("اسم العملة");
			dataTable3.Rows.Add();
			dataTable3.Rows[0]["id"] = 0;
			dataTable3.Rows[0]["اسم العملة"] = "<<كـافة العملات>>";
			for (int i = 0; i < dataTable2.Rows.Count; i++)
			{
				dataTable3.Rows.Add();
				dataTable3.Rows[i + 1]["id"] = dataTable2.Rows[i]["id"].ToString();
				dataTable3.Rows[i + 1]["اسم العملة"] = dataTable2.Rows[i]["اسم العملة"].ToString();
			}
			cmb_Currency.DataSource = dataTable3;
			cmb_Currency.DisplayMember = "اسم العملة";
			cmb_Currency.ValueMember = "id";
			DataTable dataTable4 = new DataTable();
			dataTable4 = ReferenceData.Funds();
			dataTable.Columns.Add("id");
			dataTable.Columns.Add("accountname");
			dataTable.Rows.Add();
			dataTable.Rows[0]["id"] = 0;
			dataTable.Rows[0]["accountname"] = "<<كـافة الصناديق>>";
			for (int j = 0; j < dataTable4.Rows.Count; j++)
			{
				dataTable.Rows.Add();
				dataTable.Rows[j + 1]["id"] = dataTable4.Rows[j]["id"].ToString();
				dataTable.Rows[j + 1]["accountname"] = dataTable4.Rows[j]["accountname"].ToString();
			}
			cmbFounds.DataSource = dataTable;
			cmbFounds.DisplayMember = "accountname";
			cmbFounds.ValueMember = "id";
			new cls_login().getDocuments(cmbDocuments);
			DataTable dataTable5 = new DataTable();
			dataTable5.Columns.Add("sho_type");
			dataTable5.Columns.Add("sho_diplay");
			dataTable5.Rows.Add();
			dataTable5.Rows[0]["sho_type"] = "toDay";
			dataTable5.Rows[0]["sho_diplay"] = "حتى يوم";
			dataTable5.Rows.Add();
			dataTable5.Rows[1]["sho_type"] = "OneDay";
			dataTable5.Rows[1]["sho_diplay"] = "خلال يوم";
			dataTable5.Rows.Add();
			dataTable5.Rows[2]["sho_type"] = "between";
			dataTable5.Rows[2]["sho_diplay"] = "خلال الفترة من";
			dataTable5.Rows.Add();
			dataTable5.Rows[3]["sho_type"] = "OneMounth";
			dataTable5.Rows[3]["sho_diplay"] = "خلال شهر ";
			dataTable5.Rows.Add();
			dataTable5.Rows[4]["sho_type"] = "Oneyear";
			dataTable5.Rows[4]["sho_diplay"] = "خلال سنة ";
			cmb_showType.DataSource = dataTable5;
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
		}

		private void frm_buy_currencies_Load(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				if (!chk_byCurrency.Checked && !chk_byDate.Checked && !chk_byDoc.Checked && !chk_byfound.Checked)
				{
					refresh();
				}
				else
				{
					ref_groupby();
				}
			}
			catch
			{
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
		}

		public void get_OneShowType()
		{
			date_type = "";
			try
			{
				if (cmb_showType.SelectedValue.ToString() == "toDay")
				{
					date_type = "thedate<='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneDay")
				{
					date_type = "thedate='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "between")
				{
					dtp_selected2.Visible = true;
					date_type = "thedate between '" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "' and '" + dtp_selected2.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneMounth")
				{
					date_type = "month(thedate)='" + dtp_selected.Value.Date.Month + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "Oneyear")
				{
					date_type = "year(thedate)='" + dtp_selected.Value.Date.Year + "'";
				}
			}
			catch
			{
			}
		}

		public void get_select()
		{
			if (cmbDocuments.SelectedValue.ToString().Equals("AllDocs"))
			{
				doc = "";
			}
			else
			{
				doc = " and doctype like '%" + cmbDocuments.SelectedValue.ToString() + "%'";
			}
			if (cmbFounds.SelectedValue.ToString().Equals("0"))
			{
				found = "";
			}
			else
			{
				found = " and accountid='" + cmbFounds.SelectedValue.ToString() + "'";
			}
			if (cmb_Currency.SelectedValue.ToString().Equals("0"))
			{
				curr = "";
			}
			else
			{
				curr = " and currencyid='" + cmb_Currency.SelectedValue.ToString() + "'";
			}
		}

		public void refresh()
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				get_OneShowType();
				get_select();
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData("select case when maden<>'0' then CONVERT(varchar(64), (CAST(abs(maden) AS decimal(38,18)))) else '' end as [وارد],case when daen<>'0' then CONVERT(varchar(64), (CAST(abs(daen) AS decimal(38,18)))) else '' end as [منصرف],\r\n               currencyname as [العملة],accountname as [الصندوق],doctype as [المستند],convert(varchar,docid) as [رقمه],convert(varchar,thedate,103) as [التاريخ],\r\nnotes as [ملاحظات] from vewFoundAmount where " + date_type + doc + found + curr + AccountVisibility.And("vewFoundAmount.accountid") + " and (maden+daen)<>0 ");
				DataTable dataTable2 = new DataTable();
				dataTable2 = Requests.getData("select CONVERT(varchar(64), (CAST(abs(sum(maden)) AS decimal(38,18)))) as [وارد],CONVERT(varchar(64), (CAST(abs(sum(daen)) AS decimal(38,18)))) as [منصرف],\r\n               currencyname as [العملة],'اجمالي' as [الصندوق],'' as [المستند],'' as [رقمه],'' as [التاريخ],'الاجمالي بالـ'+\r\ncurrencyname as [ملاحظات] from vewFoundAmount where " + date_type + doc + found + curr + AccountVisibility.And("vewFoundAmount.accountid") + " group by currencyName having (sum(maden)+sum(daen))<>0 ");
				DataTable dataTable3 = new DataTable();
				dataTable3 = Requests.getData("select case when (sum(daen)-sum(maden))<0 then CONVERT(varchar(64), (CAST(abs((sum(daen)-sum(maden))) AS decimal(38,18)))) else '' end as [وارد],case when (sum(daen)-sum(maden))>0 then CONVERT(varchar(64), (CAST(abs((sum(daen)-sum(maden))) AS decimal(38,18))))else '' end as [منصرف],\r\n               currencyname as [العملة],'الرصيد' as [الصندوق],'' as [المستند],'' as [رقمه],'' as [التاريخ],'الرصيد بالـ'+\r\ncurrencyname as [ملاحظات] from vewFoundAmount where " + date_type + doc + found + curr + AccountVisibility.And("vewFoundAmount.accountid") + " group by currencyName having (sum(daen)-sum(maden))<>0 ");
				if (dataTable.Rows.Count > 0)
				{
					dataAcess.Presentation.GridSummaryRows.MergeSummaries(dataTable,dataTable2);
					dataAcess.Presentation.GridSummaryRows.MergeSummaries(dataTable,dataTable3);
				}
				dgv_info.DataSource = dataTable;
				dgv_info.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dgv_info.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dgv_info.Columns[7].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
				dgv_info.Columns[0].Width = 150;
				dgv_info.Columns[1].Width = 150;
				dgv_info.Columns[3].Width = 170;
				dgv_info.Columns[4].Width = 170;
				dgv_info.Columns[7].Width = 500;
				if (dgv_info.Rows.Count > 1 && dgv_info.Rows.Count > dataTable2.Rows.Count + 1)
				{
					for (int i = 0; i < dataTable2.Rows.Count; i++)
					{
						dgv_info.Rows[dgv_info.Rows.Count - (2 + i + dataTable3.Rows.Count)].DefaultCellStyle.BackColor = Color.Black;
						dgv_info.Rows[dgv_info.Rows.Count - (2 + i + dataTable3.Rows.Count)].DefaultCellStyle.ForeColor = Color.White;
						dgv_info.Rows[dgv_info.Rows.Count - (2 + i + dataTable3.Rows.Count)].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
					}
					if (dataTable3.Rows.Count > 0)
					{
						for (int j = 0; j < dataTable3.Rows.Count; j++)
						{
							dgv_info.Rows[dgv_info.Rows.Count - (2 + j)].DefaultCellStyle.BackColor = Color.LightSkyBlue;
							dgv_info.Rows[dgv_info.Rows.Count - (2 + j)].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
						}
					}
				}
				dgv_info.ClearSelection();
			}
			catch (Exception ex)
			{
				cls_Messages.Error_M(ex.Message + "\n\n" + ex.StackTrace);
			}
		}

		public void ref_groupby()
		{
			try
			{
				get_OneShowType();
				get_select();
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData("select case when sum(maden)<>0 then CONVERT(varchar(64), (CAST(abs(sum(maden)) AS decimal(38,18)))) else '' end as [وارد],case when sum(daen)<>0 then CONVERT(varchar(64), (CAST(abs(sum(daen)) AS decimal(38,18)))) else '' end as [منصرف],\r\n               currencyname as [العملة]" + colfound + coldoc + coldate + "\r\nfrom vewFoundAmount where " + date_type + doc + found + curr + AccountVisibility.And("vewFoundAmount.accountid") + " group by currencyname " + byfound + bydoc + bydate);
				dgv_info.DataSource = dataTable;
				dgv_info.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dgv_info.ClearSelection();
			}
			catch
			{
			}
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			refresh();
		}

		public void get_accounts()
		{
		}

		private void cmb_show_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		public void select()
		{
			try
			{
				if (!dgv_info.CurrentRow.Cells[0].Value.ToString().Equals(""))
				{
					process_id = Convert.ToInt32(dgv_info.CurrentRow.Cells[0].Value.ToString());
					cmbFounds.Text = dgv_info.CurrentRow.Cells[2].Value.ToString();
					cmb_Currency.Text = dgv_info.CurrentRow.Cells[3].Value.ToString();
					cmbDocuments.Text = dgv_info.CurrentRow.Cells[1].Value.ToString();
				}
				else
				{
					process_id = 0.0;
					using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
					cmbFounds.Text = "";
					cmb_Currency.Text = "";
				}
			}
			catch
			{
			}
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void btn_delete_Click(object sender, EventArgs e)
		{
		}

		public void tooltipShow(object text)
		{
		}

		private void txt_amount_TextChanged(object sender, EventArgs e)
		{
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
			ballon.CloseBalloon();
		}

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
		}

		private void text_leav(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
			ballon.CloseBalloon();
		}

		private void txt_price_Enter(object sender, EventArgs e)
		{
		}

		private void frm_sell_currencies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_DocumentsFound_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_account2_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void frm_DocumentsFound_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			get_currency_accounts();
			get_accounts();
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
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

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void frm_DocumentsFound_Shown(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData("select case when maden<>'0' then convert(varchar,maden) else ' ' end as [وارد],case when daen<>'0' then convert(varchar,daen) else ' ' end as [منصرف],\r\n               currencyname as [العملة],accountname as [الصندوق],doctype as [المستند],docid as [رقمه],thedate as [التاريخ],\r\nnotes as [ملاحظات] from vewFoundAmount where accountid='0'");
				dgv_info.DataSource = dataTable;
			}
			catch
			{
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void dgv_info_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				int count = dgv_info.Rows.Count;
			}
			catch
			{
			}
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
		}

		private void dtp_selected2_ValueChanged(object sender, EventArgs e)
		{
		}

		private void chk_byfound_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_byfound.Checked)
			{
				chk_byfound.TextColor = Color.White;
				colfound = ",accountname as [الصندوق]";
				byfound = ",accountname";
			}
			else if (!chk_byfound.Checked)
			{
				colfound = "";
				byfound = "";
				chk_byfound.TextColor = Color.DarkGray;
			}
		}

		private void chk_byCurrency_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_byCurrency.Checked)
			{
				chk_byCurrency.TextColor = Color.White;
			}
			else if (!chk_byCurrency.Checked)
			{
				chk_byCurrency.TextColor = Color.DarkGray;
			}
		}

		private void chk_byDoc_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_byDoc.Checked)
			{
				chk_byDoc.TextColor = Color.White;
				coldoc = ",doctype as [المستند]";
				bydoc = ",doctype";
			}
			else if (!chk_byDoc.Checked)
			{
				chk_byDoc.TextColor = Color.DarkGray;
				coldoc = "";
				bydoc = "";
			}
		}

		private void chk_byDate_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_byDate.Checked)
			{
				chk_byDate.TextColor = Color.White;
				coldate = ",thedate as [التاريخ]";
				bydate = ",thedate";
			}
			else if (!chk_byDate.Checked)
			{
				chk_byDate.TextColor = Color.DarkGray;
				coldate = "";
				bydate = "";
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_FoundAmounts));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.chk_byDate = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.chk_byDoc = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.chk_byCurrency = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.chk_byfound = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.dtp_selected2 = new System.Windows.Forms.DateTimePicker();
			this.cmb_showType = new System.Windows.Forms.ComboBox();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.label5 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.cmb_Currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbDocuments = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbFounds = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button5 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgv_info = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_info).BeginInit();
			base.SuspendLayout();
			this.chk_byDate.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_byDate.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_byDate.Location = new System.Drawing.Point(183, 123);
			this.chk_byDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_byDate.Name = "chk_byDate";
			this.chk_byDate.Size = new System.Drawing.Size(117, 28);
			this.chk_byDate.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_byDate.TabIndex = 1022;
			this.chk_byDate.Text = "تجميع بالتاريخ";
			this.chk_byDate.TextColor = System.Drawing.Color.DarkGray;
			this.chk_byDate.CheckedChanged += new System.EventHandler(chk_byDate_CheckedChanged);
			this.chk_byDoc.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_byDoc.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_byDoc.Location = new System.Drawing.Point(183, 87);
			this.chk_byDoc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_byDoc.Name = "chk_byDoc";
			this.chk_byDoc.Size = new System.Drawing.Size(117, 28);
			this.chk_byDoc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_byDoc.TabIndex = 1021;
			this.chk_byDoc.Text = "تجميع بالمستند";
			this.chk_byDoc.TextColor = System.Drawing.Color.DarkGray;
			this.chk_byDoc.CheckedChanged += new System.EventHandler(chk_byDoc_CheckedChanged);
			this.chk_byCurrency.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_byCurrency.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_byCurrency.Location = new System.Drawing.Point(183, 54);
			this.chk_byCurrency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_byCurrency.Name = "chk_byCurrency";
			this.chk_byCurrency.Size = new System.Drawing.Size(117, 28);
			this.chk_byCurrency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_byCurrency.TabIndex = 1020;
			this.chk_byCurrency.Text = "تجميع بالعملة";
			this.chk_byCurrency.TextColor = System.Drawing.Color.DarkGray;
			this.chk_byCurrency.CheckedChanged += new System.EventHandler(chk_byCurrency_CheckedChanged);
			this.chk_byfound.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_byfound.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_byfound.Location = new System.Drawing.Point(183, 22);
			this.chk_byfound.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_byfound.Name = "chk_byfound";
			this.chk_byfound.Size = new System.Drawing.Size(117, 28);
			this.chk_byfound.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_byfound.TabIndex = 1019;
			this.chk_byfound.Text = "تجميع بالصندوق";
			this.chk_byfound.TextColor = System.Drawing.Color.DarkGray;
			this.chk_byfound.CheckedChanged += new System.EventHandler(chk_byfound_CheckedChanged);
			this.dtp_selected2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected2.Location = new System.Drawing.Point(318, 157);
			this.dtp_selected2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected2.Name = "dtp_selected2";
			this.dtp_selected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected2.Size = new System.Drawing.Size(150, 24);
			this.dtp_selected2.TabIndex = 1018;
			this.dtp_selected2.Visible = false;
			this.dtp_selected2.ValueChanged += new System.EventHandler(dtp_selected2_ValueChanged);
			this.cmb_showType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_showType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.cmb_showType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.Location = new System.Drawing.Point(474, 125);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(108, 24);
			this.cmb_showType.TabIndex = 3;
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected.Location = new System.Drawing.Point(318, 125);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(150, 24);
			this.dtp_selected.TabIndex = 1016;
			this.dtp_selected.ValueChanged += new System.EventHandler(dtp_selected_ValueChanged);
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = System.Drawing.Color.Black;
			this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label5.Location = new System.Drawing.Point(586, 62);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(44, 17);
			this.label5.TabIndex = 101;
			this.label5.Text = "العملة";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(586, 93);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(57, 17);
			this.label1.TabIndex = 1011;
			this.label1.Text = "المستند";
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = System.Drawing.Color.Black;
			this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label2.Location = new System.Drawing.Point(584, 29);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(57, 17);
			this.label2.TabIndex = 1011;
			this.label2.Text = "الصندوق";
			this.cmb_Currency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_Currency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_Currency.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_Currency.DisplayMember = "Text";
			this.cmb_Currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_Currency.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_Currency.FormattingEnabled = true;
			this.cmb_Currency.ItemHeight = 22;
			this.cmb_Currency.Location = new System.Drawing.Point(318, 58);
			this.cmb_Currency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_Currency.Name = "cmb_Currency";
			this.cmb_Currency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_Currency.Size = new System.Drawing.Size(263, 28);
			this.cmb_Currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_Currency.TabIndex = 1;
			this.cmb_Currency.SelectedIndexChanged += new System.EventHandler(cmb_account2_SelectedIndexChanged);
			this.cmb_Currency.TextChanged += new System.EventHandler(cmb_account2_TextChanged);
			this.cmbDocuments.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmbDocuments.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbDocuments.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmbDocuments.DisplayMember = "Text";
			this.cmbDocuments.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbDocuments.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbDocuments.FormattingEnabled = true;
			this.cmbDocuments.ItemHeight = 22;
			this.cmbDocuments.Location = new System.Drawing.Point(318, 91);
			this.cmbDocuments.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmbDocuments.Name = "cmbDocuments";
			this.cmbDocuments.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmbDocuments.Size = new System.Drawing.Size(263, 28);
			this.cmbDocuments.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbDocuments.TabIndex = 2;
			this.cmbDocuments.SelectedIndexChanged += new System.EventHandler(cmb_accounts_SelectedIndexChanged);
			this.cmbDocuments.TextChanged += new System.EventHandler(cmb_accounts_TextChanged);
			this.cmbFounds.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmbFounds.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbFounds.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmbFounds.DisplayMember = "Text";
			this.cmbFounds.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbFounds.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbFounds.FormattingEnabled = true;
			this.cmbFounds.ItemHeight = 22;
			this.cmbFounds.Location = new System.Drawing.Point(318, 25);
			this.cmbFounds.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmbFounds.Name = "cmbFounds";
			this.cmbFounds.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmbFounds.Size = new System.Drawing.Size(263, 28);
			this.cmbFounds.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbFounds.TabIndex = 0;
			this.cmbFounds.SelectedIndexChanged += new System.EventHandler(cmb_accounts_SelectedIndexChanged);
			this.cmbFounds.TextChanged += new System.EventHandler(cmb_accounts_TextChanged);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(14, 144);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(126, 39);
			this.button5.TabIndex = 553;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.button3.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button3.Image = (System.Drawing.Image)resources.GetObject("button3.Image");
			this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button3.Location = new System.Drawing.Point(14, 60);
			this.button3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(126, 39);
			this.button3.TabIndex = 77;
			this.button3.Text = "طباعة الكل";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click);
			this.button4.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button4.Image = (System.Drawing.Image)resources.GetObject("button4.Image");
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(14, 102);
			this.button4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(126, 39);
			this.button4.TabIndex = 88;
			this.button4.Text = "طباعة المحدد";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(14, 18);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(126, 39);
			this.button1.TabIndex = 11;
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
			this.groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Location = new System.Drawing.Point(415, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 0, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(667, 283);
			this.groupBox4.TabIndex = 277;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.button5);
			this.groupBox3.Controls.Add(this.chk_byDate);
			this.groupBox3.Controls.Add(this.button3);
			this.groupBox3.Controls.Add(this.button4);
			this.groupBox3.Controls.Add(this.dtp_selected2);
			this.groupBox3.Controls.Add(this.button1);
			this.groupBox3.Controls.Add(this.chk_byDoc);
			this.groupBox3.Controls.Add(this.cmbFounds);
			this.groupBox3.Controls.Add(this.chk_byCurrency);
			this.groupBox3.Controls.Add(this.chk_byfound);
			this.groupBox3.Controls.Add(this.cmbDocuments);
			this.groupBox3.Controls.Add(this.cmb_Currency);
			this.groupBox3.Controls.Add(this.label2);
			this.groupBox3.Controls.Add(this.cmb_showType);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Controls.Add(this.dtp_selected);
			this.groupBox3.Controls.Add(this.label5);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(5, 72);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(648, 200);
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
			this.panelEx2.Size = new System.Drawing.Size(663, 35);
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
			this.panelEx2.Text = "نقدية الصندوق";
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_info, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox4, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 445);
			this.tableLayoutPanel1.TabIndex = 278;
			this.dgv_info.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgv_info.BackgroundColor = System.Drawing.Color.Azure;
			this.dgv_info.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			this.dgv_info.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 7, 0, 7);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_info.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_info.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_info.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_info.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_info.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_info.EnableHeadersVisualStyles = false;
			this.dgv_info.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv_info.Location = new System.Drawing.Point(3, 292);
			this.dgv_info.Name = "dgv_info";
			this.dgv_info.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.dgv_info.RowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_info.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dgv_info.RowTemplate.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
			this.dgv_info.RowTemplate.Height = 26;
			this.dgv_info.Size = new System.Drawing.Size(1490, 150);
			this.dgv_info.TabIndex = 1030;
			this.dgv_info.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_info.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellContentClick);
			base.AcceptButton = this.button1;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1496, 445);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_FoundAmounts";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "نقدية الصندوق";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_DocumentsFound_FormClosing);
			base.Load += new System.EventHandler(frm_DocumentsFound_Load);
			base.Shown += new System.EventHandler(frm_DocumentsFound_Shown);
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgv_info).EndInit();
			base.ResumeLayout(false);
		}
	}
}
