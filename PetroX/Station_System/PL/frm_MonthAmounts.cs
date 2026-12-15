using System;
using System.Threading.Tasks;
using System.Threading;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_MonthAmounts : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private string date_type;


		private IContainer components;

		private DataGridView dgv_currency;

		private DateTimePicker dtp_selected;

		private Button button2;

		private Button button6;

		private Button button1;

		private BalloonTip ballon;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private ComboBoxEx cmb_level;

		private Label label7;

		private Label label11;

		private PanelEx panelEx2;

		private TableLayoutPanel tableLayoutPanel1;

		public frm_MonthAmounts()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.ConfigureReport(this, styles, dgv_currency);
			layoutSettings.checkTableLay(this);
		}

		public void get_first()
		{
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "yyyy";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "AllLevels";
			dataTable.Rows[0]["sho_diplay"] = "كـافـة المستويـات";
			dataTable.Rows.Add();
			dataTable.Rows[1]["sho_type"] = "1";
			dataTable.Rows[1]["sho_diplay"] = "المستـــــوى الأول";
			dataTable.Rows.Add();
			dataTable.Rows[2]["sho_type"] = "2";
			dataTable.Rows[2]["sho_diplay"] = "المستـــوى الثاني";
			dataTable.Rows.Add();
			dataTable.Rows[3]["sho_type"] = "3";
			dataTable.Rows[3]["sho_diplay"] = "المستـــوى الثالث";
			cmb_level.DataSource = dataTable;
			cmb_level.DisplayMember = "sho_diplay";
			cmb_level.ValueMember = "sho_type";
		}

		public void get_showType()
		{
			try
			{
				date_type = "year(thed)='" + dtp_selected.Value.Date.Year + "'";
			}
			catch
			{
			}
		}

		private void frm_MonthAmounts_Load(object sender, EventArgs e)
		{
			ConfigureYearPicker();
			get_first();
			ConfigureYearPicker();
		}

		public void get_levels()
		{
			try
			{
			}
			catch
			{
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Refresh")) return;
			styles();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "PrintAll")) return;
		}

		public void styles() => _ = RunReportAsync(LoadReportAsync);

		private async Task LoadReportAsync(CancellationToken token)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			try
			{
				string selectedYear = dtp_selected.Value.Year.ToString(CultureInfo.InvariantCulture);
				var dataTable = await Task.Run(async () =>
				{
					string monthsSql = "\r\nselect case when sum([1])<>0 then CONVERT(varchar(64), (CAST(sum([1]) AS decimal(38,18)))) else '' end as 'يناير',\r\n case when sum([2])<>0 then CONVERT(varchar(64), (CAST(sum([2]) AS decimal(38,18)))) else '' end as 'فبراير',\r\ncase when sum([3])<>0 then CONVERT(varchar(64), (CAST(sum([3]) AS decimal(38,18)))) else '' end as 'مارس',\r\ncase when sum([4])<>0 then CONVERT(varchar(64), (CAST(sum([4]) AS decimal(38,18)))) else '' end as 'أبريل',\r\ncase when sum([5])<>0 then CONVERT(varchar(64), (CAST(sum([5]) AS decimal(38,18)))) else '' end as 'مايو',\r\ncase when sum([6])<>0 then CONVERT(varchar(64), (CAST(sum([6]) AS decimal(38,18)))) else '' end as 'يونيو',\r\ncase when sum([7])<>0 then CONVERT(varchar(64), (CAST(sum([7]) AS decimal(38,18)))) else '' end as 'يوليو',\r\ncase when sum([8])<>0 then CONVERT(varchar(64), (CAST(sum([8]) AS decimal(38,18)))) else '' end as 'اغسطس',\r\ncase when sum([9])<>0 then CONVERT(varchar(64), (CAST(sum([9]) AS decimal(38,18)))) else '' end as 'سبتمبر',\r\ncase when sum([10])<>0 then CONVERT(varchar(64), (CAST(sum([10]) AS decimal(38,18)))) else '' end as 'اكتوبر',\r\ncase when sum([11])<>0 then CONVERT(varchar(64), (CAST(sum([11]) AS decimal(38,18)))) else '' end as 'نوفمبر',\r\ncase when sum([12])<>0 then CONVERT(varchar(64), (CAST(sum([12]) AS decimal(38,18)))) else '' end as 'ديسمبر',\r\n'' as [رصيد سابق],\r\n \r\n [العملة],\r\n [رقم الحساب],\r\n[اسم الحساب]\r\n\r\nfrom vewMonthAmounts\r\n \r\nwhere theyear=" + selectedYear + " AND EXISTS (SELECT 1 FROM dbo.tblAccounts a WHERE a.accountnumber=vewMonthAmounts.[رقم الحساب]" + AccountVisibility.And("a.id") + ") group by [العملة],\r\n [رقم الحساب],\r\n[اسم الحساب]\r\norder by  [رقم الحساب]\r\n\r\n\r\n\r\n";
					string totalsSql = "select  CONVERT(varchar(64), (CAST(sum(amount) AS decimal(38,18)))) as [vdd],\r\ncurrencyName as [العملة],\r\naccountnumber as [رقم الحساب]\r\n\r\nfrom tblaccounts,tblEntries,tblentriesdetails,tblcurrencies\r\n where tblaccounts.id=tblentriesdetails.accountid and tblEntries.debited=1 and  tblEntries.id=tblentriesdetails.parentid and tblcurrencies.id=tblentriesdetails.currencyId\r\nand convert(float,tblEntries.theyear)<" + selectedYear + AccountVisibility.And("tblentriesdetails.accountid") + "\r\ngroup by accountnumber,currencyName\r\n\r\n";
					var months = await ReadReportAsync(monthsSql, token).ConfigureAwait(false);
					using var totals = await ReadReportAsync(totalsSql, token).ConfigureAwait(false);
					var amounts = new System.Collections.Generic.Dictionary<(string, string), string>();
					foreach (DataRow row in totals.Rows) amounts[(row[1].ToString(), row[2].ToString())] = row[0].ToString();
					foreach (DataRow row in months.Rows)
						if (amounts.TryGetValue((row[13].ToString(), row[14].ToString()), out var total)) row[12] = total;
					return months;
				}, token);
				token.ThrowIfCancellationRequested();
				dgv_currency.DataSource = dataTable;
				if (dgv_currency.Columns.Count > 0)
				{
					for (int k = 0; k < dgv_currency.Columns.Count - 1; k++)
					{
						dgv_currency.Columns[k].Width = 90;
					}
					dgv_currency.Columns[dgv_currency.Columns.Count - 1].Width = 180;
				}
			}
			catch (Exception ex) when (!token.IsCancellationRequested)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void cmb_showType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void frm_MonthAmounts_Shown(object sender, EventArgs e)
		{
			ConfigureYearPicker();
		}

		private void ConfigureYearPicker()
		{
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "yyyy";
			dtp_selected.ShowUpDown = true;
		}

		private void frm_MonthAmounts_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void dgv_currency_Paint(object sender, PaintEventArgs e)
		{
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.button6 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.cmb_level = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label7 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_currency.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.NullValue = null;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.ColumnHeadersHeight = 50;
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
			this.dgv_currency.Location = new System.Drawing.Point(3, 234);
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
			this.dgv_currency.RowHeadersVisible = false;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_currency.Size = new System.Drawing.Size(1490, 248);
			this.dgv_currency.TabIndex = 212;
			this.dgv_currency.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(dgv_currency_CellPainting);
			this.dgv_currency.ColumnWidthChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(dgv_currency_ColumnWidthChanged);
			this.dgv_currency.Scroll += new System.Windows.Forms.ScrollEventHandler(dgv_currency_Scroll);
			this.dgv_currency.Paint += new System.Windows.Forms.PaintEventHandler(dgv_currency_Paint);
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button6.Image = Station_System.Properties.Resources.Print1;
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(180, 163);
			this.button6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(145, 39);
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
			this.button1.Location = new System.Drawing.Point(5, 163);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(111, 39);
			this.button1.TabIndex = 553;
			this.button1.Text = "خـــروج";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Sync1;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(350, 163);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(118, 39);
			this.button2.TabIndex = 11;
			this.button2.Text = "تحـــــــديث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.dtp_selected.Location = new System.Drawing.Point(175, 17);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(202, 24);
			this.dtp_selected.TabIndex = 99;
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Controls.Add(this.button6);
			this.groupBox4.Controls.Add(this.button1);
			this.groupBox4.Controls.Add(this.button2);
			this.groupBox4.Location = new System.Drawing.Point(1010, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(484, 224);
			this.groupBox4.TabIndex = 269;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.cmb_level);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Controls.Add(this.dtp_selected);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(5, 65);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(468, 92);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.cmb_level.DisplayMember = "Text";
			this.cmb_level.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_level.FormattingEnabled = true;
			this.cmb_level.ItemHeight = 19;
			this.cmb_level.Location = new System.Drawing.Point(175, 51);
			this.cmb_level.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_level.Name = "cmb_level";
			this.cmb_level.Size = new System.Drawing.Size(202, 25);
			this.cmb_level.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_level.TabIndex = 1023;
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(383, 56);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(78, 14);
			this.label7.TabIndex = 101;
			this.label7.Text = "الفئــــــــــــــــة";
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label11.ForeColor = System.Drawing.Color.Black;
			this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label11.Location = new System.Drawing.Point(381, 19);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(69, 14);
			this.label11.TabIndex = 101;
			this.label11.Text = "خـــــلال عام";
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(480, 34);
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
			this.panelEx2.Text = "تقرير الأرصدة الشهرية للحسابات";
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 486);
			this.tableLayoutPanel1.TabIndex = 277;
			base.AcceptButton = this.button2;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(1496, 486);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_MonthAmounts";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "تقرير الأرصدة الشهرية للحسابات";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_MonthAmounts_FormClosing);
			base.Load += new System.EventHandler(frm_MonthAmounts_Load);
			base.Shown += new System.EventHandler(frm_MonthAmounts_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
