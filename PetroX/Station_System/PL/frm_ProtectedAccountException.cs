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
	public class frm_ProtectedAccountException : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dt = new DataTable();

		private string result;

		private string proc_id;

		private int x;

		private Cls_Permissions per = new Cls_Permissions();

		private IContainer components;

		private DataGridView dgv_currency;

		private Button button5;

		private Button button1;

		private Button btn_delete;

		private Button btn_update;

		private TextBoxX txt_notes;

		private BalloonTip ballon;

		private Button btn_add;

		private ComboBoxEx cmb_UserStatu;

		private ComboBoxEx cmb_UserGroup;

		private ComboBoxEx cmb_users;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private Label label7;

		private Label label9;

		private Label label3;

		private Label label11;

		private PanelEx panelEx2;

		private GroupBox groupBox5;

		private TableLayoutPanel tableLayoutPanel1;

		public frm_ProtectedAccountException()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, refresh, dgv_currency);
			layoutSettings.checkTableLay(this);
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button4_Click(object sender, EventArgs e)
		{
		}

		private void button3_Click(object sender, EventArgs e)
		{
		}

		private void frm_buy_currencies_Load(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				refresh();
				txt_notes.Text = "";
			}
			catch
			{
			}
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
		}

		public void refresh()
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true);
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				dgv_currency.DataSource = Requests.getData("select * from vewProtectedAccountsExceptions");
				dgv_currency.Columns[4].Width = 200;
				txt_notes.Text = "";
				cmb_UserStatu.Text = "";
				cmb_users.Text = "";
				cmb_UserGroup.Text = "";
				dgv_currency.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
			dataAcess.Presentation.NativeInputState.Focus(cmb_users);
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			refresh();
		}

		public void select()
		{
			try
			{
				if (dgv_currency.CurrentRow.Index != dgv_currency.Rows.Count - 1)
				{
					proc_id = dgv_currency.CurrentRow.Cells[0].Value.ToString();
					cmb_users.Text = dgv_currency.CurrentRow.Cells[1].Value.ToString();
					cmb_UserGroup.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
					cmb_UserStatu.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
					txt_notes.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
				}
				else
				{
					proc_id = "";
					cmb_users.Text = "";
					txt_notes.Text = "";
					cmb_UserGroup.Text = "";
					cmb_UserStatu.Text = "";
					btn_delete.Enabled = false;
					btn_update.Enabled = false;
				}
			}
			catch
			{
			}
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (x == 0)
			{
				select();
				x = 1;
			}
		}

		public void edit()
		{
			try
			{
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (!proc_id.Equals(""))
				{
					if (dialogResult == DialogResult.Yes)
					{
						result = Program.dal.ExecuteCommandCustom("update tblProtectedAccountsExceptions set authuserid=" + cmb_users.SelectedValue.ToString() + ",pername='" + cmb_UserStatu.SelectedValue.ToString() + "',Accountsgroupid=" + cmb_UserGroup.SelectedValue.ToString() + ",notes='" + txt_notes.Text + "',entertime='" + BusinessDate.SqlTimestamp(DateTime.Now) + "' where id=" + proc_id + "  ", dataAcess.ReferenceKind.Permissions);
						if (Convert.ToInt32(result) > 0)
						{
							MessageBox.Show("تمت العملية بنجــــــاح", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							refresh();
						}
						else
						{
							MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
				}
				else
				{
					MessageBox.Show("يجب اختيار سجل اولا\u064b", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btn_delete_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes && !proc_id.Equals(""))
			{
				result = Program.dal.ExecuteCommandCustom("delete from tblProtectedAccountsExceptions where id=" + proc_id + " ", dataAcess.ReferenceKind.Permissions);
				if (result != "-1" && result != "0")
				{
					MessageBox.Show("  تمت العملية بنجاح", "حذف", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					refresh();
				}
				else
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", " حذف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}

		public void tooltipShow(object text)
		{
			CurrencyInfo currency = new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);
			TextBox textBox = (TextBox)text;
			try
			{
				if (textBox.Text != "")
				{
					ToWord toWord = new ToWord(Convert.ToDecimal(textBox.Text), currency);
					ballon.SetBalloonCaption(textBox, toWord.ConvertToArabic().ToString());
					ballon.SetBalloonText(textBox, $"{Convert.ToDouble(textBox.Text):n0}");
					ballon.ShowBalloon(textBox);
				}
				else
				{
					ballon.CloseBalloon();
				}
			}
			catch
			{
			}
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

		private void frm_SimpleTies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
		}

		public void get_info()
		{
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select * from tblAccountsGroups ");
			cmb_UserGroup.DataSource = dataTable;
			cmb_UserGroup.DisplayMember = "accountsgroupname";
			cmb_UserGroup.ValueMember = "id";
			cmb_UserGroup.Text = "";
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select * from tblusers ");
			cmb_users.DataSource = dataTable2;
			cmb_users.DisplayMember = "username";
			cmb_users.ValueMember = "id";
			cmb_users.Text = "";
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("id");
			dataTable3.Columns.Add("statu");
			dataTable3.Rows.Add();
			dataTable3.Rows[0]["id"] = "AllProcess";
			dataTable3.Rows[0]["statu"] = "مسموح بكافة العمليات";
			dataTable3.Rows.Add();
			dataTable3.Rows[1]["id"] = "cmb_to_account";
			dataTable3.Rows[1]["statu"] = "مسموح بالعمليات الدائنة";
			dataTable3.Rows.Add();
			dataTable3.Rows[2]["id"] = "cmb_from_account";
			dataTable3.Rows[2]["statu"] = "مسموح بالعمليات المدينة";
			dataTable3.Rows.Add();
			dataTable3.Rows[3]["id"] = "ShowAccounts";
			dataTable3.Rows[3]["statu"] = "استعراض كشف الحساب";
			cmb_UserStatu.DataSource = dataTable3;
			cmb_UserStatu.DisplayMember = "statu";
			cmb_UserStatu.ValueMember = "id";
		}

		private void frm_SimpleTies_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void frm_SimpleTies_Shown(object sender, EventArgs e)
		{
			get_info();
			refresh();
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void txt_invenAmount_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_from_account_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
			if (x == 1)
			{
				select();
			}
		}

		private void dgv_currency_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_currency_CellLeave(object sender, DataGridViewCellEventArgs e)
		{
		}

		public void AddException()
		{
			try
			{
				if (cmb_users.SelectedIndex > -1 && cmb_UserGroup.SelectedIndex > -1 && cmb_UserStatu.SelectedIndex > -1)
				{
					string query = string.Concat("insert into tblProtectedAccountsExceptions (AuthUserid,pername,AccountsGroupID,Notes,UserID,EnterTime) values(", cmb_users.SelectedValue, ",'", cmb_UserStatu.SelectedValue.ToString(), "','", cmb_UserGroup.SelectedValue.ToString(), "','", txt_notes.Text, "','", clsSettings.userID, "','", BusinessDate.SqlTimestamp(DateTime.Now), "')");
					result = Program.dal.ExecuteCommandCustom(query, dataAcess.ReferenceKind.Permissions);
					if (Convert.ToInt16(result) > 0)
					{
						refresh();
					}
					else
					{
						MessageBox.Show("خطأ في الاضافة");
					}
				}
				else
				{
					MessageBox.Show("يجب تعبئة الحقول بشكل صحيح", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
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
				AddException();
			}
		}

		private void groupBox3_Enter(object sender, EventArgs e)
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
			this.cmb_UserStatu = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_users = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_UserGroup = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_add = new System.Windows.Forms.Button();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.btn_update = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label7 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.groupBox5 = new System.Windows.Forms.GroupBox();
			this.label3 = new System.Windows.Forms.Label();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox5.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.cmb_UserStatu.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_UserStatu.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_UserStatu.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_UserStatu.DisplayMember = "Text";
			this.cmb_UserStatu.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_UserStatu.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_UserStatu.FocusHighlightEnabled = true;
			this.cmb_UserStatu.FormattingEnabled = true;
			this.cmb_UserStatu.ItemHeight = 22;
			this.cmb_UserStatu.Location = new System.Drawing.Point(435, 101);
			this.cmb_UserStatu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_UserStatu.Name = "cmb_UserStatu";
			this.cmb_UserStatu.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_UserStatu.Size = new System.Drawing.Size(304, 28);
			this.cmb_UserStatu.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_UserStatu.TabIndex = 2;
			this.cmb_users.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_users.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_users.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_users.DisplayMember = "Text";
			this.cmb_users.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_users.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_users.FocusHighlightEnabled = true;
			this.cmb_users.FormattingEnabled = true;
			this.cmb_users.ItemHeight = 22;
			this.cmb_users.Location = new System.Drawing.Point(435, 28);
			this.cmb_users.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_users.Name = "cmb_users";
			this.cmb_users.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_users.Size = new System.Drawing.Size(304, 28);
			this.cmb_users.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_users.TabIndex = 0;
			this.cmb_UserGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_UserGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_UserGroup.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_UserGroup.DisplayMember = "Text";
			this.cmb_UserGroup.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_UserGroup.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_UserGroup.FocusHighlightEnabled = true;
			this.cmb_UserGroup.FormattingEnabled = true;
			this.cmb_UserGroup.ItemHeight = 22;
			this.cmb_UserGroup.Location = new System.Drawing.Point(435, 65);
			this.cmb_UserGroup.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_UserGroup.Name = "cmb_UserGroup";
			this.cmb_UserGroup.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_UserGroup.Size = new System.Drawing.Size(304, 28);
			this.cmb_UserGroup.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_UserGroup.TabIndex = 1;
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(602, 20);
			this.btn_add.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(138, 46);
			this.btn_add.TabIndex = 4;
			this.btn_add.Text = "اضــــافة";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_notes.Location = new System.Drawing.Point(9, 27);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_notes.Multiline = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Size = new System.Drawing.Size(321, 102);
			this.txt_notes.TabIndex = 3;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(449, 20);
			this.btn_update.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(144, 46);
			this.btn_update.TabIndex = 9;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(8, 20);
			this.button5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(144, 46);
			this.button5.TabIndex = 553;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(299, 20);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(141, 46);
			this.btn_delete.TabIndex = 10;
			this.btn_delete.Text = "حـــــــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(161, 20);
			this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(129, 46);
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
			this.dgv_currency.Location = new System.Drawing.Point(4, 324);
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
			this.dgv_currency.Size = new System.Drawing.Size(2023, 692);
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
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Controls.Add(this.groupBox5);
			this.groupBox4.Location = new System.Drawing.Point(1175, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Size = new System.Drawing.Size(853, 313);
			this.groupBox4.TabIndex = 262;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.cmb_UserStatu);
			this.groupBox3.Controls.Add(this.txt_notes);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.cmb_users);
			this.groupBox3.Controls.Add(this.cmb_UserGroup);
			this.groupBox3.Controls.Add(this.label9);
			this.groupBox3.Controls.Add(this.label3);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(6, 74);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(833, 144);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.groupBox3.Enter += new System.EventHandler(groupBox3_Enter);
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(745, 70);
			this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(65, 17);
			this.label7.TabIndex = 101;
			this.label7.Text = "المجموعة";
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label9.ForeColor = System.Drawing.Color.Black;
			this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label9.Location = new System.Drawing.Point(745, 108);
			this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(58, 17);
			this.label9.TabIndex = 101;
			this.label9.Text = "الصلاحية";
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label11.ForeColor = System.Drawing.Color.Black;
			this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label11.Location = new System.Drawing.Point(745, 34);
			this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(70, 17);
			this.label11.TabIndex = 101;
			this.label11.Text = "المستخدم";
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(3, 23);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(847, 40);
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
			this.panelEx2.Text = "استثناء الحسابات المحمية بمجموعات";
			this.groupBox5.Controls.Add(this.btn_add);
			this.groupBox5.Controls.Add(this.button5);
			this.groupBox5.Controls.Add(this.button1);
			this.groupBox5.Controls.Add(this.btn_delete);
			this.groupBox5.Controls.Add(this.btn_update);
			this.groupBox5.Location = new System.Drawing.Point(7, 222);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.Size = new System.Drawing.Size(745, 74);
			this.groupBox5.TabIndex = 6;
			this.groupBox5.TabStop = false;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label3.ForeColor = System.Drawing.Color.Black;
			this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label3.Location = new System.Drawing.Point(338, 31);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(59, 17);
			this.label3.TabIndex = 101;
			this.label3.Text = "ملاحظات";
			this.tableLayoutPanel1.BackColor = Station_System.Properties.Settings.Default.backColor;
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(2031, 1021);
			this.tableLayoutPanel1.TabIndex = 263;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(2031, 1021);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			base.Name = "frm_ProtectedAccountException";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "استثناء الحسابات المحمية بمجموعات";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_SimpleTies_FormClosing);
			base.Load += new System.EventHandler(frm_SimpleTies_Load);
			base.Shown += new System.EventHandler(frm_SimpleTies_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox5.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
