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
	public class frm_UsersGroups : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private static frm_UsersGroups frms;

		private DataTable dt = new DataTable();

		private string result;

		private string proc_id;

		private Cls_Permissions per = new Cls_Permissions();

		private string results;

		public int frm_typeAdd;

		private DataTable AccountsDetails = new DataTable();

		private IContainer components;

		private DataGridView dgv_currency;

		private Button button5;

		private Button button1;

		private Button btn_delete;

		private Button btn_update;

		private BalloonTip ballon;

		private Button btn_add;

		private GroupBox groupBox4;

		private GroupBox groupBox1;

		private GroupBox groupBox3;

		private Label label7;

		private Label label5;

		private PanelEx pnl_header;

		private TableLayoutPanel tableLayoutPanel1;

		public TextBoxX txt_notes;

		public TextBoxX txt_Group;

		public static frm_UsersGroups get_frm_UsersGroups
		{
			get
			{
				if (frms == null)
				{
					frms = new frm_UsersGroups();
					frms.FormClosed += frm_formclosed;
				}
				return frms;
			}
		}

		public frm_UsersGroups()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, refresh, dgv_currency);
			layoutSettings.checkTableLay(this);
			InitializeForOpening(() => frms = this);
		}

		private void insertRols(string gr_id)
		{
			new DataTable();
			if (Requests.getData("select * from tblRols where GroupID=" + gr_id).Rows.Count > 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select id from tblpermissions");
			if (dataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					results = Program.dal.ExecuteCommandCustom("insert into tblRols (PermissionID,GroupID,RolStatu) values(" + dataTable.Rows[i][0].ToString() + "," + gr_id + ",1)", dataAcess.ReferenceKind.Permissions);
				}
			}
			if (results.Length <= 4)
			{
				MessageBox.Show("تمت العملية بنجاح", "حفظ الصلاحيات", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show("خطأ في القيود المفروضة", "حفظ الصلاحيات", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}

		public void addGroup()
		{
			try
			{
				if (!(txt_Group.Text != ""))
				{
					return;
				}
				AccountsDetails = new DataTable();
				AccountsDetails = Requests.getData("select * from tbl_PermissionsGroup where groupName='" + txt_Group.Text + "'");
				if (AccountsDetails.Rows.Count > 0)
				{
					MessageBox.Show("لايمكنك اضافة مجموعة باسم موجود مسبقا\u064b", "اضافة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				string query = string.Concat(new object[9]
				{
					"insert into tbl_PermissionsGroup (groupName,Notes,UserID,EnterTime) values('",
					txt_Group.Text,
					"','",
					txt_notes.Text,
					"',",
					clsSettings.userID,
					",'",
					BusinessDate.SqlTimestamp(DateTime.Now),
					"')"
				});
				result = Program.dal.ExecuteCommandCustom(query, dataAcess.ReferenceKind.Permissions);
				if (result.Length > 2)
				{
					MessageBox.Show("خطأ في القيود المفروضة", "اضافة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				AccountsDetails = new DataTable();
				AccountsDetails = Requests.getData("select top 1 id from tbl_PermissionsGroup where groupName='" + txt_Group.Text + "' order by id desc");
				if (AccountsDetails.Rows.Count > 0)
				{
					insertRols(AccountsDetails.Rows[0][0].ToString());
				}
				MessageBox.Show("تمت العملية بنجاح", "اضافة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (frm_typeAdd == 101)
				{
					frm_typeAdd = 0;
					Close();
				}
				refresh();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				addGroup();
			}
		}

		private void btn_delete_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes || proc_id.Equals(""))
				{
					return;
				}
				if (proc_id.Equals("1"))
				{
					MessageBox.Show("لايمكن حذف مجموعة خاصة بالنظام ...\n تاكد من المدخلات وحاول مجددا\u064b", " حذف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				if (Requests.getData("select * from tbl_PermissionsGroup_users where groupID=" + proc_id).Rows.Count > 0)
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n لايمكن حذف مجموعة تحتوي على مستخدمين", " حذف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				result = Program.dal.ExecuteCommandCustom(string.Concat(new string[3] { "delete from tbl_PermissionsGroup where id=", proc_id, " and id<>1 ; " }), dataAcess.ReferenceKind.Permissions);
				if (result.Length <= 2)
				{
					result = Program.dal.ExecuteCommandCustom(string.Concat(new string[3] { "delete from tblRols where GroupID=", proc_id, " " }), dataAcess.ReferenceKind.Permissions);
					MessageBox.Show(" تمت العملية بنجاح", "حذف", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					refresh();
				}
				else
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b\n\n" + result, " حذف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				edit();
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				refresh();
				txt_notes.Text = "";
				txt_Group.Text = "";
			}
			catch
			{
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
		}

		private void button3_Click(object sender, EventArgs e)
		{
		}

		private void button4_Click(object sender, EventArgs e)
		{
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void cmb_account2_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_from_account_SelectedIndexChanged(object sender, EventArgs e)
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

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void dgv_currency_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void dgv_currency_CellLeave(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			refresh();
		}

		public void edit()
		{
			try
			{
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (proc_id.Equals(""))
				{
					MessageBox.Show("يجب اختيار سجل اولا\u064b", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					if (dialogResult != DialogResult.Yes)
					{
						return;
					}
					if (!proc_id.Equals("1"))
					{
						AccountsDetails = new DataTable();
						AccountsDetails = Requests.getData("select * from tbl_PermissionsGroup where groupName='" + txt_Group.Text + "' and id<>" + proc_id);
						if (AccountsDetails.Rows.Count > 0)
						{
							MessageBox.Show("لايمكنك اضافة مجموعة باسم موجود مسبقا\u064b", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							return;
						}
						result = Program.dal.ExecuteCommandCustom(string.Concat(new object[9]
						{
							"update tbl_PermissionsGroup set groupName='",
							txt_Group.Text,
							"',notes='",
							txt_notes.Text,
							"',userid=",
							clsSettings.userID,
							" where id=",
							proc_id,
							" and id<>1"
						}), dataAcess.ReferenceKind.Permissions);
						if (result.Length > 2)
						{
							MessageBox.Show("خطأ في القيود المفروضة", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							return;
						}
						insertRols(proc_id);
						MessageBox.Show("تمت العملية بنجاح", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						MessageBox.Show("لايمكن تعديل مجموعة خاصة بالنظام ...\n تاكد من المدخلات وحاول مجددا\u064b", " تعديل", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
			catch
			{
			}
		}

		private void frm_buy_currencies_Load(object sender, EventArgs e)
		{
		}

		private static void frm_formclosed(object sender, FormClosedEventArgs e)
		{
			frms = null;
		}

		private void frm_sell_currencies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_SimpleTies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_SimpleTies_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
		}

		private void frm_SimpleTies_Shown(object sender, EventArgs e)
		{
			get_accounts();
			refresh();
		}

		public void get_accounts()
		{
		}

		public void refresh()
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true);
			try
			{
				dgv_currency.DataSource = Requests.getData("SELECT dbo.tbl_PermissionsGroup.ID, dbo.tbl_PermissionsGroup.groupName AS [اسم المجموعة], dbo.tbl_PermissionsGroup.Notes AS ملاحظات, tblUsers_UserID.UserName AS المستخدم, \r\n               dbo.tbl_PermissionsGroup.EnterTime AS [وقت الإدخال]\r\nFROM  dbo.tbl_PermissionsGroup INNER JOIN\r\n               dbo.tblUsers AS tblUsers_UserID ON dbo.tbl_PermissionsGroup.UserID = tblUsers_UserID.ID");
				dgv_currency.Columns[0].Visible = false;
				txt_notes.Text = "";
				txt_Group.Text = "";
				dgv_currency.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
		}

		public void select()
		{
			try
			{
				if (dgv_currency.CurrentRow.Cells[0].Value.ToString() == "")
				{
					proc_id = "";
					txt_Group.Text = "";
					txt_notes.Text = "";
					btn_delete.Enabled = false;
					btn_update.Enabled = false;
				}
				else
				{
					proc_id = dgv_currency.CurrentRow.Cells[0].Value.ToString();
					txt_Group.Text = dgv_currency.CurrentRow.Cells[1].Value.ToString();
					txt_notes.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
				}
			}
			catch
			{
			}
		}

		private void text_leav(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
			ballon.CloseBalloon();
		}

		public void tooltipShow(object text)
		{
			CurrencyInfo currency = new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);
			TextBox textBox = (TextBox)text;
			try
			{
				if (textBox.Text == "")
				{
					ballon.CloseBalloon();
					return;
				}
				ToWord toWord = new ToWord(Convert.ToDecimal(textBox.Text), currency);
				ballon.SetBalloonCaption(textBox, toWord.ConvertToArabic().ToString());
				ballon.SetBalloonText(textBox, $"{Convert.ToDouble(textBox.Text):n0}");
				ballon.ShowBalloon(textBox);
			}
			catch
			{
			}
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

		private void txt_amount_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		private void txt_amount_TextChanged(object sender, EventArgs e)
		{
		}

		private void txt_invenAmount_TextChanged(object sender, EventArgs e)
		{
		}

		private void txt_price_Enter(object sender, EventArgs e)
		{
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
		}

		private void txtFoundAmount_TextChanged(object sender, EventArgs e)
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
			this.btn_add = new System.Windows.Forms.Button();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_Group = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.btn_update = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label7 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.pnl_header = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(436, 21);
			this.btn_add.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(107, 39);
			this.btn_add.TabIndex = 2;
			this.btn_add.Text = "اضــــافة";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.txt_notes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_notes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_notes.FocusHighlightEnabled = true;
			this.txt_notes.Location = new System.Drawing.Point(7, 60);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_notes.Multiline = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Size = new System.Drawing.Size(445, 58);
			this.txt_notes.TabIndex = 1;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.txt_Group.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.txt_Group.AutoSelectAll = true;
			this.txt_Group.BackColor = System.Drawing.Color.White;
			this.txt_Group.Border.Class = "TextBoxBorder";
			this.txt_Group.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_Group.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_Group.FocusHighlightEnabled = true;
			this.txt_Group.Location = new System.Drawing.Point(115, 27);
			this.txt_Group.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_Group.Multiline = true;
			this.txt_Group.Name = "txt_Group";
			this.txt_Group.PreventEnterBeep = true;
			this.txt_Group.Size = new System.Drawing.Size(337, 26);
			this.txt_Group.TabIndex = 0;
			this.txt_Group.TextChanged += new System.EventHandler(txtFoundAmount_TextChanged);
			this.txt_Group.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_Group.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_Group.Leave += new System.EventHandler(text_leav);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(322, 21);
			this.btn_update.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(112, 39);
			this.btn_update.TabIndex = 3;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(7, 21);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(96, 39);
			this.button5.TabIndex = 9;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(209, 21);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(110, 39);
			this.btn_delete.TabIndex = 4;
			this.btn_delete.Text = "حـــــــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(107, 21);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 39);
			this.button1.TabIndex = 5;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
			this.dgv_currency.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.ColumnHeadersHeight = 25;
			this.dgv_currency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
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
			this.dgv_currency.Location = new System.Drawing.Point(3, 281);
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
			this.dgv_currency.Size = new System.Drawing.Size(1490, 153);
			this.dgv_currency.TabIndex = 212;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellContentClick);
			this.dgv_currency.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellEnter);
			this.dgv_currency.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellLeave);
			this.dgv_currency.SelectionChanged += new System.EventHandler(dgv_currency_SelectionChanged);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.groupBox4.Controls.Add(this.groupBox1);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.pnl_header);
			this.groupBox4.Location = new System.Drawing.Point(921, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 0, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(573, 271);
			this.groupBox4.TabIndex = 279;
			this.groupBox4.TabStop = false;
			this.groupBox1.Controls.Add(this.btn_add);
			this.groupBox1.Controls.Add(this.btn_delete);
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Controls.Add(this.button5);
			this.groupBox1.Controls.Add(this.btn_update);
			this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox1.Location = new System.Drawing.Point(14, 189);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(548, 67);
			this.groupBox1.TabIndex = 1022;
			this.groupBox1.TabStop = false;
			this.groupBox3.Controls.Add(this.txt_notes);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.label5);
			this.groupBox3.Controls.Add(this.txt_Group);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(17, 57);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(548, 129);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.label7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(458, 62);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(83, 14);
			this.label7.TabIndex = 112;
			this.label7.Text = "وصف المجموعة";
			this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label5.ForeColor = System.Drawing.Color.Black;
			this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label5.Location = new System.Drawing.Point(458, 34);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(81, 14);
			this.label5.TabIndex = 112;
			this.label5.Text = "اسم المجموعة";
			this.pnl_header.CanvasColor = System.Drawing.SystemColors.Control;
			this.pnl_header.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.pnl_header.DisabledBackColor = System.Drawing.Color.Empty;
			this.pnl_header.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnl_header.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.pnl_header.Location = new System.Drawing.Point(2, 17);
			this.pnl_header.Margin = new System.Windows.Forms.Padding(0);
			this.pnl_header.Name = "pnl_header";
			this.pnl_header.Size = new System.Drawing.Size(569, 35);
			this.pnl_header.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.pnl_header.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.pnl_header.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.pnl_header.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.pnl_header.Style.BackgroundImageAlpha = 30;
			this.pnl_header.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.pnl_header.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.pnl_header.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.pnl_header.Style.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.pnl_header.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.pnl_header.Style.GradientAngle = 255;
			this.pnl_header.Style.UseMnemonic = false;
			this.pnl_header.TabIndex = 237;
			this.pnl_header.Text = "مجموعات المستخدمين";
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 438);
			this.tableLayoutPanel1.TabIndex = 280;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1496, 438);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_UsersGroups";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "ادارة مجموعات المستخدمين";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_SimpleTies_FormClosing);
			base.Load += new System.EventHandler(frm_SimpleTies_Load);
			base.Shown += new System.EventHandler(frm_SimpleTies_Shown);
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
