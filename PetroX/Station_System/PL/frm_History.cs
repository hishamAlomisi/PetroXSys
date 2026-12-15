using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using dataAcess.Presentation;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_History : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		// SQL Server 2008 compatible. Normalize the historical audit text to style 112 before
		// validation so one malformed timestamp cannot prevent other history rows from loading.
		private const string EntryDaySource = @"
			CROSS APPLY (SELECT REPLACE(LTRIM(RTRIM(CONVERT(varchar(60), tblhistory.EnterTime,126))), 'T',' ') AS stamp) h
			CROSS APPLY (SELECT REPLACE(REPLACE(LEFT(h.stamp,CHARINDEX(' ',h.stamp+' ')-1),'/','.'),'-','.') AS token) t
			CROSS APPLY (SELECT PARSENAME(t.token,3) AS a, PARSENAME(t.token,2) AS b, PARSENAME(t.token,1) AS c) p
			CROSS APPLY (SELECT CASE WHEN LEN(p.a)=4 THEN p.a+RIGHT('0'+p.b,2)+RIGHT('0'+p.c,2)
				WHEN LEN(p.c)=4 AND RIGHT(h.stamp,2) IN ('AM','PM') THEN p.c+RIGHT('0'+p.a,2)+RIGHT('0'+p.b,2)
				WHEN LEN(p.c)=4 THEN p.c+RIGHT('0'+p.b,2)+RIGHT('0'+p.a,2)
				WHEN LEN(t.token)=8 THEN t.token END AS compact) ymd
			CROSS APPLY (SELECT CONVERT(date,CASE WHEN ymd.compact NOT LIKE '%[^0-9]%' AND ISDATE(ymd.compact)=1
				THEN ymd.compact END,112) AS Value) entryDay ";

		private string date_type;

		private cls_login bl1 = new cls_login();


		private string docs;

		private DataTable dtx = new DataTable();

		private string doc;

		private string user;

		private string process;

		private string date;

		private readonly OpeningRecords detailRecords;
		private DataGridViewRow detailRow;
		private Font detailFont;
		private bool bindingHistory;
		private bool hasDetailSelection;

		private IContainer components;

		private Button button1;

		private Button button2;

		private DateTimePicker dtp_selected2;

		private ComboBoxEx cmb_processType;

		private ComboBoxEx cmb_showType;

		private DateTimePicker dtp_selected;

		private DataGridView dgv_history;

		private Button button6;

		private Button button7;

		private Label lblTo;

		private CheckBoxX chk_Doc;

		private CheckBoxX chk_process;

		private CheckBoxX chk_date;

		private ComboBoxEx cmb_Documents;

		private ComboBoxEx cmb_users;

		private CheckBoxX chk_user;

		private DataGridView dgv_HistoryDetails;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		private TableLayoutPanel tableLayoutPanel1;

		private PanelEx panelEx1;

		public frm_History()
		{
			detailRecords = new OpeningRecords(System.Windows.Threading.Dispatcher.CurrentDispatcher, this);
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.SetReportAction(this, () => "Refresh");
			dataAcess.Presentation.BranchRecordScreen.Configure(this, get_Histories, dgv_history);
			layoutSettings.checkTableLay(this);
		}

		public void get_accounts2() => _ = RunReportAsync(LoadFiltersAsync);

		private async Task LoadFiltersAsync(CancellationToken token)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("id");
			dataTable.Columns.Add("اسم العملة");
			dataTable.Rows.Add();
			dataTable.Rows[0]["id"] = "حذف";
			dataTable.Rows[0]["اسم العملة"] = "حذف";
			dataTable.Rows.Add();
			dataTable.Rows[1]["id"] = "تعديل";
			dataTable.Rows[1]["اسم العملة"] = "تعديل";
			cmb_processType.DataSource = dataTable;
			cmb_processType.DisplayMember = "اسم العملة";
			cmb_processType.ValueMember = "id";
			cmb_processType.Text = "";
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "OneDay";
			dataTable2.Rows[0]["sho_diplay"] = "خلال يوم";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["sho_type"] = "toDay";
			dataTable2.Rows[1]["sho_diplay"] = "حتى يوم";
			dataTable2.Rows.Add();
			dataTable2.Rows[2]["sho_type"] = "between";
			dataTable2.Rows[2]["sho_diplay"] = "خلال الفترة من";
			dataTable2.Rows.Add();
			dataTable2.Rows[3]["sho_type"] = "OneMounth";
			dataTable2.Rows[3]["sho_diplay"] = "خلال شهر ";
			dataTable2.Rows.Add();
			dataTable2.Rows[4]["sho_type"] = "Oneyear";
			dataTable2.Rows[4]["sho_diplay"] = "خلال سنة ";
			cmb_showType.DataSource = dataTable2;
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
			cmb_users.DataSource = await ReadReportAsync("select id ,username from tblusers", token);
			cmb_users.DisplayMember = "username";
			cmb_users.ValueMember = "id";
			cmb_users.Text = "";
			bl1.getDocuments(cmb_Documents);
			cmb_Documents.Text = "";
			cmb_processType.Text = "";
		}

		private void btn_allAccounts_Click(object sender, EventArgs e)
		{
		}

		private void btn_OneAccount_Click(object sender, EventArgs e)
		{
		}

		private void btn_totales_Click(object sender, EventArgs e)
		{
		}

		private void btn_details_Click(object sender, EventArgs e)
		{
		}

		private void frm_History_Load(object sender, EventArgs e)
		{
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
		}

		public void get_Doucment()
		{
			if (cmb_Documents.SelectedValue.ToString().Equals("AllDocs"))
			{
				docs = "";
			}
			else
			{
				docs = "  doctype='" + cmb_Documents.SelectedValue.ToString() + "' and ";
			}
		}

		public void get_showType()
		{
			try
			{
				string mode = Convert.ToString(cmb_showType.SelectedValue);
				if (string.IsNullOrEmpty(mode)) { date_type = "1=0"; return; }
				if (mode == "between") dtp_selected2.Visible = true;
				date_type = ReportDateRange.ForMode(mode, dtp_selected.Value, dtp_selected2.Value).Predicate("entryDay.Value");
			}
			catch
			{
			}
		}

		public void get_selectCurrency()
		{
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
			get_Histories();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void cmb_accountsGroup_KeyDown(object sender, KeyEventArgs e)
		{
		}

		private void cmb_Accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_Accounts_TextChanged(object sender, EventArgs e)
		{
		}

		private void frm_History_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void chk_totales_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_process.Checked)
			{
				chk_process.TextColor = Color.Black;
				cmb_processType.Enabled = true;
				process = " and type='" + cmb_processType.Text + "'";
			}
			else if (!chk_process.Checked)
			{
				cmb_processType.Enabled = false;
				process = "";
				cmb_processType.Text = "";
				chk_process.TextColor = Color.DarkGray;
			}
		}

		private void chk_Doc_CheckedChanged(object sender, EventArgs e)
		{
			if (!chk_Doc.Checked)
			{
				if (!chk_Doc.Checked)
				{
					cmb_Documents.Enabled = false;
					cmb_Documents.Text = "";
					doc = "";
					chk_Doc.TextColor = Color.DarkGray;
				}
				return;
			}
			chk_Doc.TextColor = Color.Black;
			cmb_Documents.Enabled = true;
			if (!(cmb_Documents.Text != ""))
			{
				doc = " and doctype='k'";
			}
			else if (cmb_Documents.SelectedValue.ToString().Equals(dataAcess.EntryDocumentTypes.AllDocuments, StringComparison.OrdinalIgnoreCase))
			{
				doc = "";
			}
			else
			{
				doc = " and doctype='" + cmb_Documents.SelectedValue.ToString() + "'";
			}
		}

		private void chk_user_CheckedChanged(object sender, EventArgs e)
		{
			if (!chk_user.Checked)
			{
				if (!chk_user.Checked)
				{
					cmb_users.Enabled = false;
					cmb_users.Text = "";
					user = "";
					chk_user.TextColor = Color.DarkGray;
				}
			}
			else
			{
				chk_user.TextColor = Color.Black;
				cmb_users.Enabled = true;
				if (cmb_users.Text != "")
				{
					user = " and tblhistory.userid=" + cmb_users.SelectedValue.ToString();
				}
				else
				{
					user = " and tblhistory.userid=0";
				}
			}
		}

		private void chk_date_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_date.Checked)
			{
				chk_date.TextColor = Color.Black;
				cmb_showType.Enabled = true;
				dtp_selected.Enabled = true;
				dtp_selected2.Enabled = true;
				date = " and " + date_type;
			}
			else if (!chk_date.Checked)
			{
				date = "";
				cmb_showType.Enabled = false;
				dtp_selected.Enabled = false;
				dtp_selected2.Enabled = false;
				chk_date.TextColor = Color.DarkGray;
			}
		}

		private void cmb_users_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		public void get_Histories() => _ = RunReportAsync(LoadHistoriesAsync);

		private async Task LoadHistoriesAsync(CancellationToken token)
		{
			using var branchScope = BranchRecordScreen.Use(this, includeBranchColumns: true);
			checkItems();
			var rows = await ReadReportAsync("select tblhistory.id,docid,columnsname,Description,DescriptionNew,optype as [نوع العملية],doctype as [نوع المستند],thedate as [تاريخ العملية], username as [اسم المستخدم] from tblhistory JOIN tblusers ON tblusers.id=tblhistory.userid " + (chk_date.Checked ? EntryDaySource : "") + " where 1=1 " + doc + user + process + date + " order by tblhistory.id", token);
			bindingHistory = true;
			try
			{
				dgv_history.DataSource = rows;
				for (int i = 0; i < 5; i++) dgv_history.Columns[i].Visible = false;
				dgv_history.ClearSelection();
			}
			finally { bindingHistory = false; }
			await LoadSelectionAsync();
		}

		public void checkItems()
		{
			get_showType();
			if (chk_process.Checked)
			{
				process = " and optype='" + cmb_processType.Text + "'";
			}
			else if (!chk_process.Checked)
			{
				process = "";
			}
			if (chk_Doc.Checked)
			{
				if (cmb_Documents.Text != "")
				{
					if (cmb_Documents.SelectedValue.ToString().Equals(dataAcess.EntryDocumentTypes.AllDocuments, StringComparison.OrdinalIgnoreCase))
					{
						doc = "";
					}
					else
					{
						doc = " and doctype='" + cmb_Documents.SelectedValue.ToString() + "'";
					}
				}
				else
				{
					doc = " and doctype='k'";
				}
			}
			else if (!chk_Doc.Checked)
			{
				doc = "";
			}
			if (chk_user.Checked)
			{
				if (cmb_users.Text != "")
				{
					user = " and tblhistory.userid=" + cmb_users.SelectedValue.ToString();
				}
				else
				{
					user = " and tblhistory.userid=0";
				}
			}
			else if (!chk_user.Checked)
			{
				user = "";
			}
			if (chk_date.Checked)
			{
				date = " and " + date_type;
			}
			else if (!chk_date.Checked)
			{
				date = "";
			}
		}

		public void select() => _ = LoadSelectionAsync();

		private async Task LoadSelectionAsync()
		{
			if (bindingHistory || Disposing || IsDisposed) return;
			var row = dgv_history.CurrentRow;
			if (row?.IsNewRow != false || dgv_history.GetCellCount(DataGridViewElementStates.Selected) == 0) row = null;
			if (hasDetailSelection && ReferenceEquals(row, detailRow)) return;
			detailRow = row;
			hasDetailSelection = true;
			string fields = row == null ? null : Convert.ToString(row.Cells[2].Value);
			string before = row == null ? null : Convert.ToString(row.Cells[3].Value);
			string after = row == null ? null : Convert.ToString(row.Cells[4].Value);
			try
			{
				await detailRecords.LoadAsync(token => ReadDetailsAsync(fields, before, after, token), BindDetails);
			}
			catch (Exception error)
			{
				hasDetailSelection = false;
				if (!IsDisposed && !Disposing) msg.errorMsg(error.Message);
			}
		}

		private static async Task<DataTable> ReadDetailsAsync(string fields, string before, string after, CancellationToken token)
		{
			bool showChange = fields == null || !string.IsNullOrEmpty(after);
			const string split = " from fn_split(@value,'$')";
			string columns = "select value as [الحقل],'' as [القيمة]" + (showChange ? ",'' as [القيمة الجديدة]" : "");
			Task<DataTable> ReadValues(string projection, string value) => ReadReportAsync(projection + split, token,
				false, new SqlParameter("@value", SqlDbType.NVarChar, -1) { Value = value });
			var details = await ReadValues(columns, fields ?? "null").ConfigureAwait(false);
			if (fields == null) return details;
			using var oldValues = await ReadValues("select value", before).ConfigureAwait(false);
			using var newValues = showChange ? await ReadValues("select value", after).ConfigureAwait(false) : null;
			for (int i = 0; i < details.Rows.Count; i++)
			{
				if (i < oldValues.Rows.Count) details.Rows[i][1] = oldValues.Rows[i][0];
				if (newValues != null && i < newValues.Rows.Count) details.Rows[i][2] = newValues.Rows[i][0];
			}
			return details;
		}

		private void BindDetails(DataTable details)
		{
			dgv_HistoryDetails.DataSource = details;
			detailFont ??= new Font("Tahoma", 11f, FontStyle.Bold);
			dgv_HistoryDetails.Columns[0].DefaultCellStyle.Font = detailFont;
			dgv_HistoryDetails.Columns[0].Width = 180;
			for (int column = 1; column < details.Columns.Count; column++)
				dgv_HistoryDetails.Columns[column].Width = Math.Max(2, (dgv_HistoryDetails.Width - 185) / 2);
			if (details.Columns.Count > 2)
			{
				for (int i = 0; i < details.Rows.Count; i++)
				{
					if (Equals(details.Rows[i][1], details.Rows[i][2])) continue;
					var style = dgv_HistoryDetails.Rows[i].DefaultCellStyle;
					style.ForeColor = Color.Red;
					style.Font = detailFont;
				}
			}
			dgv_HistoryDetails.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		}

		private void dgv_history_Click(object sender, EventArgs e)
		{
			select();
		}

		private void dgv_history_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_history_SelectionChanged(object sender, EventArgs e)
		{
			select();
		}

		private async void frm_History_Shown(object sender, EventArgs e)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("الحقل");
			dataTable.Columns.Add("القيمة");
			dataTable.Columns.Add("القيمة الجديدة");
			dgv_HistoryDetails.DataSource = dataTable;
			dgv_HistoryDetails.Columns[0].Width = 180;
			dgv_HistoryDetails.Columns[1].Width = (dgv_HistoryDetails.Size.Width - 185) / 2;
			dgv_HistoryDetails.Columns[2].Width = (dgv_HistoryDetails.Size.Width - 185) / 2;
			await RunReportAsync(async token =>
			{
				await LoadFiltersAsync(token);
				await LoadHistoriesAsync(token);
			});
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				detailRecords?.Cancel();
				detailFont?.Dispose();
				components?.Dispose();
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
			this.button6 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.cmb_users = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_Documents = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.chk_process = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.chk_user = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.chk_date = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.chk_Doc = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.lblTo = new System.Windows.Forms.Label();
			this.dtp_selected2 = new System.Windows.Forms.DateTimePicker();
			this.cmb_processType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.dgv_HistoryDetails = new System.Windows.Forms.DataGridView();
			this.dgv_history = new System.Windows.Forms.DataGridView();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			((System.ComponentModel.ISupportInitialize)this.dgv_HistoryDetails).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dgv_history).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button6.Image = Station_System.Properties.Resources.Save1;
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(356, 209);
			this.button6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(114, 39);
			this.button6.TabIndex = 554;
			this.button6.Text = "طباعة الكل";
			this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button6.UseVisualStyleBackColor = true;
			this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Exit;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(5, 209);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(96, 39);
			this.button1.TabIndex = 553;
			this.button1.Text = "خـــروج";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Sync1;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(478, 209);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 39);
			this.button2.TabIndex = 11;
			this.button2.Text = "تحــــديث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button7.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button7.Image = Station_System.Properties.Resources.No1;
			this.button7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button7.Location = new System.Drawing.Point(236, 209);
			this.button7.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(114, 39);
			this.button7.TabIndex = 555;
			this.button7.Text = "طباعة المحدد";
			this.button7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button7.UseVisualStyleBackColor = true;
			this.cmb_users.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_users.Enabled = false;
			this.cmb_users.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_users.FocusHighlightEnabled = true;
			this.cmb_users.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_users.FormattingEnabled = true;
			this.cmb_users.ItemHeight = 19;
			this.cmb_users.Location = new System.Drawing.Point(19, 36);
			this.cmb_users.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_users.Name = "cmb_users";
			this.cmb_users.Size = new System.Drawing.Size(215, 25);
			this.cmb_users.TabIndex = 1022;
			this.cmb_users.SelectedIndexChanged += new System.EventHandler(cmb_users_SelectedIndexChanged);
			this.cmb_Documents.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_Documents.Enabled = false;
			this.cmb_Documents.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_Documents.FocusHighlightEnabled = true;
			this.cmb_Documents.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_Documents.FormattingEnabled = true;
			this.cmb_Documents.ItemHeight = 19;
			this.cmb_Documents.Location = new System.Drawing.Point(250, 36);
			this.cmb_Documents.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_Documents.Name = "cmb_Documents";
			this.cmb_Documents.Size = new System.Drawing.Size(171, 25);
			this.cmb_Documents.TabIndex = 1022;
			this.chk_process.AutoSize = true;
			this.chk_process.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_process.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_process.Location = new System.Drawing.Point(467, 14);
			this.chk_process.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_process.Name = "chk_process";
			this.chk_process.Size = new System.Drawing.Size(89, 20);
			this.chk_process.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_process.TabIndex = 1021;
			this.chk_process.Text = "نوع العملية";
			this.chk_process.TextColor = System.Drawing.Color.DarkGray;
			this.chk_process.CheckedChanged += new System.EventHandler(chk_totales_CheckedChanged);
			this.chk_user.AutoSize = true;
			this.chk_user.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_user.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_user.Location = new System.Drawing.Point(147, 14);
			this.chk_user.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_user.Name = "chk_user";
			this.chk_user.Size = new System.Drawing.Size(87, 20);
			this.chk_user.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_user.TabIndex = 1021;
			this.chk_user.Text = "المستخدم";
			this.chk_user.TextColor = System.Drawing.Color.DarkGray;
			this.chk_user.CheckedChanged += new System.EventHandler(chk_user_CheckedChanged);
			this.chk_date.AutoSize = true;
			this.chk_date.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_date.Checked = true;
			this.chk_date.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chk_date.CheckValue = "Y";
			this.chk_date.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_date.Location = new System.Drawing.Point(495, 71);
			this.chk_date.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_date.Name = "chk_date";
			this.chk_date.Size = new System.Drawing.Size(61, 20);
			this.chk_date.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_date.TabIndex = 1021;
			this.chk_date.Text = "التاريخ";
			this.chk_date.TextColor = System.Drawing.Color.Black;
			this.chk_date.CheckedChanged += new System.EventHandler(chk_date_CheckedChanged);
			this.chk_Doc.AutoSize = true;
			this.chk_Doc.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_Doc.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_Doc.Location = new System.Drawing.Point(324, 14);
			this.chk_Doc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_Doc.Name = "chk_Doc";
			this.chk_Doc.Size = new System.Drawing.Size(97, 20);
			this.chk_Doc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_Doc.TabIndex = 1021;
			this.chk_Doc.Text = "نوع المستند";
			this.chk_Doc.TextColor = System.Drawing.Color.DarkGray;
			this.chk_Doc.CheckedChanged += new System.EventHandler(chk_Doc_CheckedChanged);
			this.lblTo.AutoSize = true;
			this.lblTo.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblTo.ForeColor = System.Drawing.Color.Black;
			this.lblTo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.lblTo.Location = new System.Drawing.Point(195, 94);
			this.lblTo.Name = "lblTo";
			this.lblTo.Size = new System.Drawing.Size(45, 17);
			this.lblTo.TabIndex = 1019;
			this.lblTo.Text = "الــــى";
			this.lblTo.Visible = false;
			this.dtp_selected2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected2.Location = new System.Drawing.Point(19, 90);
			this.dtp_selected2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected2.Name = "dtp_selected2";
			this.dtp_selected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected2.Size = new System.Drawing.Size(170, 24);
			this.dtp_selected2.TabIndex = 1015;
			this.dtp_selected2.Visible = false;
			this.dtp_selected2.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_processType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_processType.Enabled = false;
			this.cmb_processType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_processType.FocusHighlightEnabled = true;
			this.cmb_processType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_processType.FormattingEnabled = true;
			this.cmb_processType.ItemHeight = 19;
			this.cmb_processType.Location = new System.Drawing.Point(445, 36);
			this.cmb_processType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_processType.Name = "cmb_processType";
			this.cmb_processType.Size = new System.Drawing.Size(111, 25);
			this.cmb_processType.TabIndex = 1014;
			this.cmb_processType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.cmb_showType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_showType.FocusHighlightEnabled = true;
			this.cmb_showType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.ItemHeight = 19;
			this.cmb_showType.Location = new System.Drawing.Point(445, 91);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(111, 25);
			this.cmb_showType.TabIndex = 1014;
			this.cmb_showType.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged);
			this.cmb_showType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected.Location = new System.Drawing.Point(250, 91);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(171, 24);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accountsGroup_KeyDown);
			dataGridViewCellStyle.NullValue = null;
			this.dgv_HistoryDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_HistoryDetails.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_HistoryDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.NullValue = null;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_HistoryDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_HistoryDetails.ColumnHeadersHeight = 33;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_HistoryDetails.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_HistoryDetails.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_HistoryDetails.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_HistoryDetails.EnableHeadersVisualStyles = false;
			this.dgv_HistoryDetails.Location = new System.Drawing.Point(3, 272);
			this.dgv_HistoryDetails.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_HistoryDetails.Name = "dgv_HistoryDetails";
			this.dgv_HistoryDetails.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(3, 56, 148);
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_HistoryDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			this.dgv_HistoryDetails.RowHeadersVisible = false;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_HistoryDetails.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_HistoryDetails.Size = new System.Drawing.Size(742, 363);
			this.dgv_HistoryDetails.TabIndex = 212;
			dataGridViewCellStyle6.NullValue = null;
			this.dgv_history.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
			this.dgv_history.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgv_history.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_history.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle7.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle7.Font = new System.Drawing.Font("Tahoma", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle7.NullValue = null;
			dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_history.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
			this.dgv_history.ColumnHeadersHeight = 33;
			dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle8.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle8.NullValue = null;
			dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_history.DefaultCellStyle = dataGridViewCellStyle8;
			this.dgv_history.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_history.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_history.EnableHeadersVisualStyles = false;
			this.dgv_history.Location = new System.Drawing.Point(751, 272);
			this.dgv_history.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_history.Name = "dgv_history";
			this.dgv_history.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(3, 56, 148);
			dataGridViewCellStyle9.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_history.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
			dataGridViewCellStyle10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle10.NullValue = null;
			this.dgv_history.RowsDefaultCellStyle = dataGridViewCellStyle10;
			this.dgv_history.Size = new System.Drawing.Size(742, 363);
			this.dgv_history.TabIndex = 212;
			this.dgv_history.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_history_CellContentClick);
			this.dgv_history.SelectionChanged += new System.EventHandler(dgv_history_SelectionChanged);
			this.dgv_history.Click += new System.EventHandler(dgv_history_Click);
			this.groupBox4.Controls.Add(this.button6);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.button1);
			this.groupBox4.Controls.Add(this.button2);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Controls.Add(this.button7);
			this.groupBox4.Dock = System.Windows.Forms.DockStyle.Left;
			this.groupBox4.Location = new System.Drawing.Point(901, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(593, 262);
			this.groupBox4.TabIndex = 1033;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.chk_date);
			this.groupBox3.Controls.Add(this.chk_process);
			this.groupBox3.Controls.Add(this.cmb_Documents);
			this.groupBox3.Controls.Add(this.cmb_showType);
			this.groupBox3.Controls.Add(this.lblTo);
			this.groupBox3.Controls.Add(this.dtp_selected);
			this.groupBox3.Controls.Add(this.cmb_users);
			this.groupBox3.Controls.Add(this.dtp_selected2);
			this.groupBox3.Controls.Add(this.chk_Doc);
			this.groupBox3.Controls.Add(this.chk_user);
			this.groupBox3.Controls.Add(this.cmb_processType);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(5, 65);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(573, 135);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(589, 34);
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
			this.panelEx2.Text = "سجـــــــــــل المحفوظـــــــــات";
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_HistoryDetails, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.panelEx1, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.groupBox4, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.dgv_history, 0, 1);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 639);
			this.tableLayoutPanel1.TabIndex = 1034;
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.panelEx1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx1.Location = new System.Drawing.Point(2, 234);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(744, 31);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.Color = System.Drawing.Color.Maroon;
			this.panelEx1.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx1.Style.BackgroundImageAlpha = 20;
			this.panelEx1.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 255;
			this.panelEx1.Style.UseMnemonic = false;
			this.panelEx1.TabIndex = 1039;
			this.panelEx1.Text = "التفــــــــــــــــــــــــــــــاصيل";
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(1496, 639);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_History";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "محفوظات العمليات";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_History_FormClosing);
			base.Load += new System.EventHandler(frm_History_Load);
			base.Shown += new System.EventHandler(frm_History_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_HistoryDetails).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dgv_history).EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
