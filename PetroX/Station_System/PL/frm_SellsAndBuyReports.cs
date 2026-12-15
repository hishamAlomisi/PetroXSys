using System;
using System.Threading.Tasks;
using System.Threading;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_SellsAndBuyReports : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private string date_type;


		private string currency_select;

		private string select_report;

		private string totales;

		private string vewname;

		private string select_account;

		private DataTable dt = new DataTable();

		private DataTable dt3 = new DataTable();

		private int click = 1;

		private int clickSecond;

		private IContainer components;

		private BalloonTip ballon;

		private Button button1;

		private Button button2;

		private ButtonX btn_allAccounts;

		private DateTimePicker dtp_selected2;

		private ComboBoxEx cmb_currency;

		private ComboBoxEx cmb_accountsGroup;

		private ComboBoxEx cmb_showType;

		private ComboBoxEx cmb_ProcessType;

		private DateTimePicker dtp_selected;

		private DataGridView dgv_currency;

		private ButtonX btn_details;

		private ButtonX btn_totales;

		private ButtonX btn_OneAccount;

		private TextBoxX txt_accountID;

		private ComboBoxEx cmb_Accounts;

		private Button button6;

		private Button button7;

		private GroupBox groupBox4;

		private GroupBox groupBox1;

		private GroupBox groupBox3;

		private Label lblTo;

		private PanelEx panelEx2;

		private TableLayoutPanel tableLayoutPanel1;

		public frm_SellsAndBuyReports()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.ConfigureReport(this, sellsAndBuys_Reports, dgv_currency);
			layoutSettings.checkTableLay(this);
		}

		public void get_accounts2()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			DataTable dataTable = new DataTable();
			dataTable = AccountListSource.Read(() => bl.get_accounts("GetAllAccounts"));
			cmb_Accounts.DataSource = dataTable;
			cmb_Accounts.DisplayMember = dataTable.Columns[2].ToString();
			cmb_Accounts.ValueMember = dataTable.Columns[0].ToString();
			txt_accountID.Text = dataTable.Rows[0][3].ToString();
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
			cmb_currency.DataSource = dataTable3;
			cmb_currency.DisplayMember = "اسم العملة";
			cmb_currency.ValueMember = "id";
			DataTable dataTable4 = new DataTable();
			dataTable4.Columns.Add("sho_type");
			dataTable4.Columns.Add("sho_diplay");
			dataTable4.Rows.Add();
			dataTable4.Rows[0]["sho_type"] = "toDay";
			dataTable4.Rows[0]["sho_diplay"] = "حتى يوم";
			dataTable4.Rows.Add();
			dataTable4.Rows[1]["sho_type"] = "OneDay";
			dataTable4.Rows[1]["sho_diplay"] = "خلال يوم";
			dataTable4.Rows.Add();
			dataTable4.Rows[2]["sho_type"] = "between";
			dataTable4.Rows[2]["sho_diplay"] = "خلال الفترة من";
			dataTable4.Rows.Add();
			dataTable4.Rows[3]["sho_type"] = "OneMounth";
			dataTable4.Rows[3]["sho_diplay"] = "خلال شهر ";
			dataTable4.Rows.Add();
			dataTable4.Rows[4]["sho_type"] = "Oneyear";
			dataTable4.Rows[4]["sho_diplay"] = "خلال سنة ";
			cmb_showType.DataSource = dataTable4;
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
			DataTable dataTable5 = new DataTable();
			dataTable5.Columns.Add("sho_type");
			dataTable5.Columns.Add("sho_diplay");
			dataTable5.Rows.Add();
			dataTable5.Rows[0]["sho_type"] = "AllDocs";
			dataTable5.Rows[0]["sho_diplay"] = " <<كافة الحسابات>>";
			dataTable5.Merge(Requests.getData("select convert(varchar,id) as sho_type ,accountsgroupname as sho_diplay from tblAccountsGroups"));
			cmb_accountsGroup.DataSource = dataTable5;
			cmb_accountsGroup.DisplayMember = "sho_diplay";
			cmb_accountsGroup.ValueMember = "sho_type";
			DataTable dataTable6 = new DataTable();
			dataTable6.Columns.Add("sho_type");
			dataTable6.Columns.Add("sho_diplay");
			dataTable6.Rows.Add();
			dataTable6.Rows[0]["sho_type"] = "buys";
			dataTable6.Rows[0]["sho_diplay"] = " شـراء";
			dataTable6.Rows.Add();
			dataTable6.Rows[1]["sho_type"] = "sells";
			dataTable6.Rows[1]["sho_diplay"] = "بيــع";
			cmb_ProcessType.DataSource = dataTable6;
			cmb_ProcessType.DisplayMember = "sho_diplay";
			cmb_ProcessType.ValueMember = "sho_type";
		}

		private void btn_allAccounts_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Accounts")) return;
			btn_allAccounts.Checked = true;
			if (btn_allAccounts.Checked)
			{
				dataAcess.Presentation.NativeInputState.Focus(cmb_accountsGroup);
				btn_OneAccount.Checked = false;
				cmb_Accounts.Enabled = false;
				cmb_Accounts.Visible = false;
				txt_accountID.Enabled = false;
				txt_accountID.Visible = false;
				cmb_accountsGroup.Enabled = true;
				cmb_accountsGroup.Visible = true;
			}
		}

		private void btn_OneAccount_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Account")) return;
			btn_OneAccount.Checked = true;
			if (btn_OneAccount.Checked)
			{
				btn_allAccounts.Checked = false;
				cmb_Accounts.Enabled = true;
				cmb_Accounts.Visible = true;
				txt_accountID.Enabled = true;
				txt_accountID.Visible = true;
				cmb_accountsGroup.Enabled = false;
				cmb_accountsGroup.Visible = false;
				dataAcess.Presentation.NativeInputState.Focus(txt_accountID);
			}
		}

		private void btn_totales_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Total")) return;
			btn_totales.Checked = true;
			btn_details.Checked = false;
		}

		private void btn_details_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Detail")) return;
			btn_totales.Checked = false;
			btn_details.Checked = true;
		}

		private void frm_SellsAndBuyReports_Load(object sender, EventArgs e)
		{
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			get_accounts2();
			cmb_Accounts.Text = "";
		}

		public void get_showType()
		{
			try
			{
				string mode = Convert.ToString(cmb_showType.SelectedValue);
				if (string.IsNullOrEmpty(mode)) { date_type = "1=0"; return; }
				if (mode == "between") dtp_selected2.Visible = true;
				date_type = ReportDateRange.ForMode(mode, dtp_selected.Value, dtp_selected2.Value).Predicate(dataTypes.StoredDateSql("thed", 101));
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
					currency_select = "currencyid=" + cmb_currency.SelectedValue.ToString() + " and ";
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

		public void select_vewname()
		{
			if (cmb_ProcessType.SelectedValue.ToString() == "buys")
			{
				vewname = "vewbuys";
			}
			else if (cmb_ProcessType.SelectedValue.ToString() == "sells")
			{
				vewname = "vewsells";
			}
		}

		public void chose_account() => _ = RunReportAsync(ChooseAccountAsync);

		private async Task ChooseAccountAsync(CancellationToken token)
		{
			if (btn_allAccounts.Checked)
			{
				if (cmb_accountsGroup.SelectedIndex > 0)
				{
					DataTable dataTable = new DataTable();
					dataTable = await ReadReportAsync("select accountslist from tblAccountsGroups where id=" + cmb_accountsGroup.SelectedValue, token);
					select_account = "  accountid in(" + dataTable.Rows[0][0].ToString() + ") and ";
				}
				else if (cmb_accountsGroup.SelectedIndex == 0)
				{
					select_account = "";
				}
			}
			else if (btn_OneAccount.Checked)
			{
				select_account = "accountid=" + cmb_Accounts.SelectedValue.ToString() + " and ";
			}
		}

		public void sellsAndBuys_Reports() => _ = RunReportAsync(LoadReportAsync);

		private async Task LoadReportAsync(CancellationToken token)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			try
			{
				dt.Clear();
				new DataTable();
				select_vewname();
				get_selectCurrency();
				get_showType();
				await ChooseAccountAsync(token);
				if (btn_details.Checked)
				{
					select_report = "select accountname as [حساب المبلغ],CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18)))) as [المبلغ],currency as [العملة],CONVERT(varchar(64), (CAST(abs(mcamount) AS decimal(38,18)))) as [القيمة],mccurrency as [ع.القيمة],price as [السعر],thed as [التاريخ],notes as [ملاحظــات] from " + vewname + " where " + select_account + " " + currency_select + " " + date_type + " order by thed";
					totales = "select '  الأجمــــالي ' as [حساب المبلغ],CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as [المبلغ],currency as [العملة],CONVERT(varchar(64), (CAST(abs(sum(mcamount)) AS decimal(38,18)))) as [القيمة],mccurrency as [ع.القيمة],ROUND((sum(mcamount) /sum(amount)), 3)  as [السعر],' ' as [التاريخ],'' as [ملاحظــات] from " + vewname + " where " + select_account + " " + currency_select + " " + date_type + " group by currency,mccurrency ";
				}
				else if (btn_totales.Checked)
				{
					select_report = "select accountname as [حساب المبلغ],CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as [المبلغ],currency as [العملة],CONVERT(varchar(64), (CAST(abs(sum(mcamount)) AS decimal(38,18)))) as [القيمة],mccurrency as [ع.القيمة],ROUND((sum(mcamount) /sum(amount)), 3) as [السعر] from " + vewname + " where " + select_account + " " + currency_select + " " + date_type + " group by currency,mccurrency,accountname ";
					totales = "select '  الأجمــــالي ' as [حساب المبلغ],CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as [المبلغ],currency as [العملة],CONVERT(varchar(64), (CAST(abs(sum(mcamount)) AS decimal(38,18)))) as [القيمة],mccurrency as [ع.القيمة],ROUND((sum(mcamount) /sum(amount)), 3)  as [السعر] from " + vewname + " where " + select_account + " " + currency_select + " " + date_type + " group by currency,mccurrency ";
				}
				dt = await ReadReportAsync(select_report, token);
				dt3 = await ReadReportAsync(totales, token);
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
			catch (Exception ex) when (!token.IsCancellationRequested)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void cmb_showType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (Convert.ToString(cmb_showType.SelectedValue) == "between")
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
			if (!dataAcess.BranchPermissions.Check(this, "Refresh")) return;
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
				e.SuppressKeyPress = true;
				button2.PerformClick();
			}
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

		private void frm_SellsAndBuyReports_FormClosing(object sender, FormClosingEventArgs e)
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

		private void cmb_Accounts_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		private void button6_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "PrintAll")) return;
		}

		private void cmb_Accounts_Click(object sender, EventArgs e)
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_SellsAndBuyReports));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.button6 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.lblTo = new System.Windows.Forms.Label();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.cmb_ProcessType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_OneAccount = new DevComponents.DotNetBar.ButtonX();
			this.btn_details = new DevComponents.DotNetBar.ButtonX();
			this.btn_allAccounts = new DevComponents.DotNetBar.ButtonX();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dtp_selected2 = new System.Windows.Forms.DateTimePicker();
			this.cmb_accountsGroup = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_Accounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_totales = new DevComponents.DotNetBar.ButtonX();
			this.txt_accountID = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.groupBox4.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox4.Controls.Add(this.groupBox1);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Location = new System.Drawing.Point(351, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 0, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(795, 261);
			this.groupBox4.TabIndex = 277;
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
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button6.Image = (System.Drawing.Image)resources.GetObject("button6.Image");
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(538, 21);
			this.button6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(114, 39);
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
			this.button1.Location = new System.Drawing.Point(13, 21);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(84, 39);
			this.button1.TabIndex = 553;
			this.button1.Text = "خـــروج";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Sync1;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(660, 21);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 39);
			this.button2.TabIndex = 11;
			this.button2.Text = "تحــــديث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button7.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button7.Image = (System.Drawing.Image)resources.GetObject("button7.Image");
			this.button7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button7.Location = new System.Drawing.Point(417, 21);
			this.button7.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(114, 39);
			this.button7.TabIndex = 555;
			this.button7.Text = "طباعة المحدد";
			this.button7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button7.UseVisualStyleBackColor = true;
			this.groupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox3.Controls.Add(this.lblTo);
			this.groupBox3.Controls.Add(this.dtp_selected);
			this.groupBox3.Controls.Add(this.cmb_ProcessType);
			this.groupBox3.Controls.Add(this.btn_OneAccount);
			this.groupBox3.Controls.Add(this.btn_details);
			this.groupBox3.Controls.Add(this.btn_allAccounts);
			this.groupBox3.Controls.Add(this.cmb_showType);
			this.groupBox3.Controls.Add(this.cmb_currency);
			this.groupBox3.Controls.Add(this.dtp_selected2);
			this.groupBox3.Controls.Add(this.cmb_accountsGroup);
			this.groupBox3.Controls.Add(this.cmb_Accounts);
			this.groupBox3.Controls.Add(this.btn_totales);
			this.groupBox3.Controls.Add(this.txt_accountID);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(12, 57);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(772, 128);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.lblTo.AutoSize = true;
			this.lblTo.Font = new System.Drawing.Font("Tahoma", 8f);
			this.lblTo.ForeColor = System.Drawing.Color.Black;
			this.lblTo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.lblTo.Location = new System.Drawing.Point(71, 85);
			this.lblTo.Name = "lblTo";
			this.lblTo.Size = new System.Drawing.Size(45, 17);
			this.lblTo.TabIndex = 1019;
			this.lblTo.Text = "الــــى";
			this.lblTo.Visible = false;
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected.Location = new System.Drawing.Point(5, 59);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(160, 24);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_ProcessType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_ProcessType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_ProcessType.FormattingEnabled = true;
			this.cmb_ProcessType.ItemHeight = 19;
			this.cmb_ProcessType.Location = new System.Drawing.Point(327, 60);
			this.cmb_ProcessType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_ProcessType.Name = "cmb_ProcessType";
			this.cmb_ProcessType.Size = new System.Drawing.Size(171, 25);
			this.cmb_ProcessType.TabIndex = 1014;
			this.cmb_ProcessType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.btn_OneAccount.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_OneAccount.BackColor = System.Drawing.Color.LightSlateGray;
			this.btn_OneAccount.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
			this.btn_OneAccount.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btn_OneAccount.Location = new System.Drawing.Point(511, 19);
			this.btn_OneAccount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_OneAccount.Name = "btn_OneAccount";
			this.btn_OneAccount.Size = new System.Drawing.Size(121, 30);
			this.btn_OneAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
			this.btn_OneAccount.TabIndex = 1017;
			this.btn_OneAccount.Text = "حســـاب واحد";
			this.btn_OneAccount.Click += new System.EventHandler(btn_OneAccount_Click);
			this.btn_details.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_details.BackColor = System.Drawing.Color.LightSlateGray;
			this.btn_details.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
			this.btn_details.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btn_details.Location = new System.Drawing.Point(511, 58);
			this.btn_details.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_details.Name = "btn_details";
			this.btn_details.Size = new System.Drawing.Size(121, 30);
			this.btn_details.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
			this.btn_details.TabIndex = 1017;
			this.btn_details.Text = "تفصـــيلي";
			this.btn_details.Click += new System.EventHandler(btn_details_Click);
			this.btn_allAccounts.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_allAccounts.BackColor = System.Drawing.Color.LightSlateGray;
			this.btn_allAccounts.Checked = true;
			this.btn_allAccounts.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
			this.btn_allAccounts.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btn_allAccounts.Location = new System.Drawing.Point(640, 19);
			this.btn_allAccounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_allAccounts.Name = "btn_allAccounts";
			this.btn_allAccounts.Size = new System.Drawing.Size(121, 30);
			this.btn_allAccounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
			this.btn_allAccounts.TabIndex = 1016;
			this.btn_allAccounts.Text = "مجموعة الحسابات";
			this.btn_allAccounts.Click += new System.EventHandler(btn_allAccounts_Click);
			this.cmb_showType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.ItemHeight = 19;
			this.cmb_showType.Location = new System.Drawing.Point(178, 60);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(130, 25);
			this.cmb_showType.TabIndex = 1014;
			this.cmb_showType.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged);
			this.cmb_showType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 19;
			this.cmb_currency.Location = new System.Drawing.Point(5, 22);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.Size = new System.Drawing.Size(160, 25);
			this.cmb_currency.TabIndex = 1014;
			this.cmb_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.dtp_selected2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp_selected2.Location = new System.Drawing.Point(5, 105);
			this.dtp_selected2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected2.Name = "dtp_selected2";
			this.dtp_selected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected2.Size = new System.Drawing.Size(160, 24);
			this.dtp_selected2.TabIndex = 1015;
			this.dtp_selected2.Visible = false;
			this.dtp_selected2.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_accountsGroup.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_accountsGroup.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_accountsGroup.FormattingEnabled = true;
			this.cmb_accountsGroup.ItemHeight = 19;
			this.cmb_accountsGroup.Location = new System.Drawing.Point(178, 22);
			this.cmb_accountsGroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_accountsGroup.Name = "cmb_accountsGroup";
			this.cmb_accountsGroup.Size = new System.Drawing.Size(319, 25);
			this.cmb_accountsGroup.TabIndex = 1014;
			this.cmb_accountsGroup.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_Accounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_Accounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_Accounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_Accounts.Enabled = false;
			this.cmb_Accounts.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_Accounts.FormattingEnabled = true;
			this.cmb_Accounts.ItemHeight = 19;
			this.cmb_Accounts.Location = new System.Drawing.Point(178, 21);
			this.cmb_Accounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_Accounts.Name = "cmb_Accounts";
			this.cmb_Accounts.Size = new System.Drawing.Size(231, 25);
			this.cmb_Accounts.TabIndex = 1014;
			this.cmb_Accounts.Visible = false;
			this.cmb_Accounts.SelectedIndexChanged += new System.EventHandler(cmb_Accounts_SelectedIndexChanged);
			this.cmb_Accounts.TextChanged += new System.EventHandler(cmb_Accounts_TextChanged);
			this.cmb_Accounts.Click += new System.EventHandler(cmb_Accounts_Click);
			this.cmb_Accounts.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.btn_totales.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_totales.BackColor = System.Drawing.Color.LightSlateGray;
			this.btn_totales.Checked = true;
			this.btn_totales.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
			this.btn_totales.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btn_totales.Location = new System.Drawing.Point(639, 58);
			this.btn_totales.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_totales.Name = "btn_totales";
			this.btn_totales.Size = new System.Drawing.Size(121, 30);
			this.btn_totales.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
			this.btn_totales.TabIndex = 1016;
			this.btn_totales.Text = "إجمـــالي";
			this.btn_totales.Click += new System.EventHandler(btn_totales_Click);
			this.txt_accountID.Border.Class = "TextBoxBorder";
			this.txt_accountID.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_accountID.Enabled = false;
			this.txt_accountID.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_accountID.Location = new System.Drawing.Point(411, 21);
			this.txt_accountID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_accountID.Name = "txt_accountID";
			this.txt_accountID.PreventEnterBeep = true;
			this.txt_accountID.ReadOnly = true;
			this.txt_accountID.Size = new System.Drawing.Size(86, 24);
			this.txt_accountID.TabIndex = 1018;
			this.txt_accountID.Visible = false;
			this.txt_accountID.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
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
			this.panelEx2.Text = "تقـــــرير البيــــع والشـــــراء";
			this.dgv_currency.AllowUserToDeleteRows = false;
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
			this.dgv_currency.Location = new System.Drawing.Point(3, 271);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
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
			this.dgv_currency.Size = new System.Drawing.Size(1490, 585);
			this.dgv_currency.TabIndex = 212;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgv_currency_ColumnHeaderMouseClick);
			this.dgv_currency.ColumnSortModeChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(dgv_currency_ColumnSortModeChanged);
			this.dgv_currency.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_RowEnter);
			this.dgv_currency.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(dgv_currency_SortCompare);
			this.dgv_currency.Sorted += new System.EventHandler(dgv_currency_Sorted);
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 860);
			this.tableLayoutPanel1.TabIndex = 287;
			base.AcceptButton = this.button2;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(1496, 860);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_SellsAndBuyReports";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "تقرير البيع والشراء";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_SellsAndBuyReports_FormClosing);
			base.Load += new System.EventHandler(frm_SellsAndBuyReports_Load);
			this.groupBox4.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
