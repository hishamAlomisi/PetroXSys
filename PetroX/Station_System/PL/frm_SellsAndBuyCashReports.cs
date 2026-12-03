using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_SellsAndBuyCashReports : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private string date_type;

		private Cls_Permissions per = new Cls_Permissions();

		private string currency_select;

		private string select_report;

		private string totales;

		private string vewname;

		private string select_account;

		private DataTable dt = new DataTable();

		private DataTable dt3 = new DataTable();

		private IContainer components;

		private BalloonTip ballon;

		private Button button1;

		private Button button2;

		private DateTimePicker dtp_selected2;

		private ComboBoxEx cmb_currency;

		private ComboBoxEx cmb_showType;

		private ComboBoxEx cmb_ProcessType;

		private DateTimePicker dtp_selected;

		private DataGridView dgv_currency;

		private ButtonX btn_details;

		private ButtonX btn_totales;

		private Button button6;

		private Button button7;

		private Label lblTo;

		private Line line1;

		private GroupBox groupBox4;

		private GroupBox groupBox1;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		private TableLayoutPanel tableLayoutPanel1;

		public frm_SellsAndBuyCashReports()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		public void get_accounts2()
		{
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
			DataTable dataTable4 = new DataTable();
			dataTable4.Columns.Add("sho_type");
			dataTable4.Columns.Add("sho_diplay");
			dataTable4.Rows.Add();
			dataTable4.Rows[0]["sho_type"] = "buys";
			dataTable4.Rows[0]["sho_diplay"] = " شـراء";
			dataTable4.Rows.Add();
			dataTable4.Rows[1]["sho_type"] = "sells";
			dataTable4.Rows[1]["sho_diplay"] = "بيــع";
			cmb_ProcessType.DataSource = dataTable4;
			cmb_ProcessType.DisplayMember = "sho_diplay";
			cmb_ProcessType.ValueMember = "sho_type";
		}

		private void btn_allAccounts_Click(object sender, EventArgs e)
		{
		}

		private void btn_OneAccount_Click(object sender, EventArgs e)
		{
		}

		private void btn_totales_Click(object sender, EventArgs e)
		{
			btn_totales.Checked = true;
			btn_details.Checked = false;
		}

		private void btn_details_Click(object sender, EventArgs e)
		{
			btn_totales.Checked = false;
			btn_details.Checked = true;
		}

		private void frm_SellsAndBuyCashReports_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			get_accounts2();
		}

		public void get_showType()
		{
			try
			{
				if (cmb_showType.SelectedValue.ToString() == "toDay")
				{
					date_type = "[التاريخ]<='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneDay")
				{
					date_type = "[التاريخ]='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "between")
				{
					dtp_selected2.Visible = true;
					date_type = "[التاريخ] between '" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "' and '" + dtp_selected2.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneMounth")
				{
					date_type = "month([التاريخ])='" + dtp_selected.Value.Date.Month + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "Oneyear")
				{
					date_type = "year([التاريخ])='" + dtp_selected.Value.Date.Year + "'";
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
					currency_select = " العملة='" + cmb_currency.Text + "' and ";
				}
			}
			catch
			{
			}
		}

		public void select_vewname()
		{
			if (cmb_ProcessType.SelectedValue.ToString() == "buys")
			{
				vewname = "vewBuyCurrenciesCash";
			}
			else if (cmb_ProcessType.SelectedValue.ToString() == "sells")
			{
				vewname = "vewSellCurrenciesCash";
			}
		}

		public void chose_account()
		{
			select_account = "";
		}

		public void sellsAndBuys_Reports()
		{
			try
			{
				dt.Clear();
				new DataTable();
				select_vewname();
				get_selectCurrency();
				get_showType();
				chose_account();
				if (btn_details.Checked)
				{
					select_report = "select [اسم العميل],CONVERT(varchar(64), (CAST(abs(المبلغ) AS decimal(38,18)))) as [المبلغ],العملة as [العملة],CONVERT(varchar(64), (CAST(abs(القيمة) AS decimal(38,18)))) as [القيمة],[عملة القيمة] as [ع.القيمة],السعر as [السعر],convert(varchar(15),التاريخ,111) as [التاريخ],ملاحظات as [ملاحظــات] from " + vewname + " where " + select_account + " " + currency_select + " " + date_type + " order by id";
					totales = "select '  الأجمــــالي ' as [اسم العميل],CONVERT(varchar(64), (CAST(abs(sum(convert(float,المبلغ))) AS decimal(38,18)))) as [المبلغ],العملة as [العملة],CONVERT(varchar(64), (CAST(abs(sum(convert(float,القيمة))) AS decimal(38,18)))) as [القيمة] ,' ' \r\nas [ع.القيمة],ROUND((sum(convert(float,القيمة)) /sum(convert(float,المبلغ))), 3)  as [السعر],' ' as [التاريخ],'' as [ملاحظــات] from  " + vewname + " where " + select_account + " " + currency_select + " " + date_type + " group by العملة ";
				}
				else if (btn_totales.Checked)
				{
					select_report = "select [اسم العميل],CONVERT(varchar(64), (CAST(abs(sum(convert(float,المبلغ))) AS decimal(38,18)))) as [المبلغ],العملة as [العملة],CONVERT(varchar(64), (CAST(abs(sum(convert(float,القيمة))) AS decimal(38,18)))) as [القيمة],[عملة القيمة] as [ع.القيمة],ROUND((sum(convert(float,القيمة)) /sum(convert(float,المبلغ))), 3) as [السعر] from " + vewname + " where " + select_account + " " + currency_select + " " + date_type + " group by [اسم العميل],[العملة],[عملة القيمة] ";
					totales = "select '  الأجمــــالي ' as [اسم العميل],CONVERT(varchar(64), (CAST(abs(sum(convert(float,المبلغ))) AS decimal(38,18)))) as [المبلغ],العملة as [العملة],CONVERT(varchar(64), (CAST(abs(sum(convert(float,القيمة))) AS decimal(38,18)))) as [القيمة] ,' ' \r\nas [ع.القيمة],ROUND((sum(convert(float,القيمة)) /sum(convert(float,المبلغ))), 3)  as [السعر] from  " + vewname + " where " + select_account + " " + currency_select + " " + date_type + " group by العملة ";
				}
				dt = Requests.getData(select_report);
				dt3 = Requests.getData(totales);
				if (dt3.Rows.Count > 0)
				{
					dataAcess.Presentation.GridSummaryRows.Mark(dt.Rows.Add());
					for (int i = 0; i < dt.Columns.Count; i++)
					{
						dt.Rows[dt.Rows.Count - 1][i] = dt3.Rows[dt3.Rows.Count - 1][i];
					}
				}
				if (dt.Rows.Count > 0)
				{
					dgv_currency.DataSource = null;
					dgv_currency.DataSource = dt;
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_currency.Columns[0].Width = 200;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightSkyBlue;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
				}
				else
				{
					dt.Clear();
					dgv_currency.DataSource = dt;
				}
				dgv_currency.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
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
			sellsAndBuys_Reports();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void cmb_accountsGroup_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				sellsAndBuys_Reports();
			}
		}

		private void cmb_Accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_Accounts_TextChanged(object sender, EventArgs e)
		{
		}

		private void frm_SellsAndBuyCashReports_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void dgv_currency_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
		}

		private void dgv_currency_ColumnSortModeChanged(object sender, DataGridViewColumnEventArgs e)
		{
		}

		private void dgv_currency_Sorted(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
		{
		}

		private void dgv_currency_RowEnter(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_SellsAndBuyCashReports));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.button1 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.button6 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.line1 = new DevComponents.DotNetBar.Controls.Line();
			this.lblTo = new System.Windows.Forms.Label();
			this.btn_details = new DevComponents.DotNetBar.ButtonX();
			this.btn_totales = new DevComponents.DotNetBar.ButtonX();
			this.dtp_selected2 = new System.Windows.Forms.DateTimePicker();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_ProcessType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Exit;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(14, 21);
			this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(147, 46);
			this.button1.TabIndex = 553;
			this.button1.Text = "خــــروج";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button7.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button7.Image = (System.Drawing.Image)resources.GetObject("button7.Image");
			this.button7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button7.Location = new System.Drawing.Point(333, 21);
			this.button7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(147, 46);
			this.button7.TabIndex = 555;
			this.button7.Text = "طباعة المحدد";
			this.button7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button7.UseVisualStyleBackColor = true;
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button6.Image = (System.Drawing.Image)resources.GetObject("button6.Image");
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(484, 21);
			this.button6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(147, 46);
			this.button6.TabIndex = 554;
			this.button6.Text = "طباعة الكل";
			this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button6.UseVisualStyleBackColor = true;
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Sync1;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(635, 21);
			this.button2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(132, 46);
			this.button2.TabIndex = 11;
			this.button2.Text = "تحــــديث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.line1.ForeColor = System.Drawing.SystemColors.Highlight;
			this.line1.Location = new System.Drawing.Point(20, 62);
			this.line1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.line1.Name = "line1";
			this.line1.Size = new System.Drawing.Size(750, 15);
			this.line1.TabIndex = 1020;
			this.line1.Text = "line1";
			this.lblTo.AutoSize = true;
			this.lblTo.Font = new System.Drawing.Font("Tahoma", 8f);
			this.lblTo.ForeColor = System.Drawing.Color.Black;
			this.lblTo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.lblTo.Location = new System.Drawing.Point(95, 112);
			this.lblTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblTo.Name = "lblTo";
			this.lblTo.Size = new System.Drawing.Size(50, 19);
			this.lblTo.TabIndex = 1019;
			this.lblTo.Text = "الــــى";
			this.lblTo.Visible = false;
			this.btn_details.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_details.BackColor = System.Drawing.Color.LightSlateGray;
			this.btn_details.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
			this.btn_details.Location = new System.Drawing.Point(514, 79);
			this.btn_details.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_details.Name = "btn_details";
			this.btn_details.Size = new System.Drawing.Size(256, 36);
			this.btn_details.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
			this.btn_details.TabIndex = 1017;
			this.btn_details.Text = "تفصـــيلي";
			this.btn_details.Click += new System.EventHandler(btn_details_Click);
			this.btn_totales.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_totales.BackColor = System.Drawing.Color.LightSlateGray;
			this.btn_totales.Checked = true;
			this.btn_totales.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
			this.btn_totales.Location = new System.Drawing.Point(514, 25);
			this.btn_totales.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_totales.Name = "btn_totales";
			this.btn_totales.Size = new System.Drawing.Size(256, 36);
			this.btn_totales.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
			this.btn_totales.TabIndex = 1016;
			this.btn_totales.Text = "إجمـــالي";
			this.btn_totales.Click += new System.EventHandler(btn_totales_Click);
			this.dtp_selected2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp_selected2.Location = new System.Drawing.Point(20, 136);
			this.dtp_selected2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dtp_selected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected2.Name = "dtp_selected2";
			this.dtp_selected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected2.Size = new System.Drawing.Size(212, 27);
			this.dtp_selected2.TabIndex = 1015;
			this.dtp_selected2.Visible = false;
			this.dtp_selected2.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency.FocusHighlightEnabled = true;
			this.cmb_currency.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 22;
			this.cmb_currency.Location = new System.Drawing.Point(22, 33);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.Size = new System.Drawing.Size(212, 28);
			this.cmb_currency.TabIndex = 1014;
			this.cmb_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_showType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_showType.FocusHighlightEnabled = true;
			this.cmb_showType.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.ItemHeight = 22;
			this.cmb_showType.Location = new System.Drawing.Point(257, 79);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(224, 28);
			this.cmb_showType.TabIndex = 1014;
			this.cmb_showType.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged);
			this.cmb_showType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_ProcessType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_ProcessType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_ProcessType.FocusHighlightEnabled = true;
			this.cmb_ProcessType.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_ProcessType.FormattingEnabled = true;
			this.cmb_ProcessType.ItemHeight = 22;
			this.cmb_ProcessType.Location = new System.Drawing.Point(257, 33);
			this.cmb_ProcessType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_ProcessType.Name = "cmb_ProcessType";
			this.cmb_ProcessType.Size = new System.Drawing.Size(224, 28);
			this.cmb_ProcessType.TabIndex = 1014;
			this.cmb_ProcessType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp_selected.Location = new System.Drawing.Point(22, 79);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(212, 27);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.ValueChanged += new System.EventHandler(dtp_selected_ValueChanged);
			this.dtp_selected.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.dgv_currency.AllowUserToDeleteRows = false;
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
			this.dgv_currency.Location = new System.Drawing.Point(4, 381);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(3, 56, 148);
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_currency.RowTemplate.ReadOnly = true;
			this.dgv_currency.Size = new System.Drawing.Size(1680, 347);
			this.dgv_currency.TabIndex = 212;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgv_currency_ColumnHeaderMouseClick);
			this.dgv_currency.ColumnSortModeChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(dgv_currency_ColumnSortModeChanged);
			this.dgv_currency.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_RowEnter);
			this.dgv_currency.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(dgv_currency_SortCompare);
			this.dgv_currency.Sorted += new System.EventHandler(dgv_currency_Sorted);
			this.groupBox4.Controls.Add(this.groupBox1);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Location = new System.Drawing.Point(866, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.groupBox4.Size = new System.Drawing.Size(819, 370);
			this.groupBox4.TabIndex = 278;
			this.groupBox4.TabStop = false;
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Controls.Add(this.button7);
			this.groupBox1.Controls.Add(this.button2);
			this.groupBox1.Controls.Add(this.button6);
			this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox1.Location = new System.Drawing.Point(6, 275);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(797, 77);
			this.groupBox1.TabIndex = 241;
			this.groupBox1.TabStop = false;
			this.groupBox3.Controls.Add(this.dtp_selected2);
			this.groupBox3.Controls.Add(this.lblTo);
			this.groupBox3.Controls.Add(this.line1);
			this.groupBox3.Controls.Add(this.dtp_selected);
			this.groupBox3.Controls.Add(this.cmb_ProcessType);
			this.groupBox3.Controls.Add(this.btn_details);
			this.groupBox3.Controls.Add(this.cmb_showType);
			this.groupBox3.Controls.Add(this.btn_totales);
			this.groupBox3.Controls.Add(this.cmb_currency);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(6, 85);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(797, 177);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(3, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(813, 41);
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
			this.panelEx2.Text = "تقـــــرير البيــــع والشـــــراء النــــقدي";
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox4, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1688, 733);
			this.tableLayoutPanel1.TabIndex = 279;
			base.AcceptButton = this.button2;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button1;
			base.ClientSize = new System.Drawing.Size(1688, 733);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			base.Name = "frm_SellsAndBuyCashReports";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "تقرير بيع وشراء العملات النقدية";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_SellsAndBuyCashReports_FormClosing);
			base.Load += new System.EventHandler(frm_SellsAndBuyCashReports_Load);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
