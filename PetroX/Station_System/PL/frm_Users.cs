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
	public class frm_Users : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dt = new DataTable();

		private string result;

		private string proc_id;

		private string gu_id;

		private Cls_Permissions per = new Cls_Permissions();

		private IContainer components;

		private DataGridView dgv_currency;

		private Button button5;

		private Button btn_DelPass;

		private Button button1;

		private Button btn_delete;

		private Button button2;

		private Button btn_update;

		private TextBoxX txt_notes;

		private BalloonTip ballon;

		private TextBoxX txt_UserName;

		private Button btn_add;

		private ComboBoxEx cmb_UserStatu;

		private ComboBoxEx cmb_UserGroup;

		private GroupBox groupBox4;

		private GroupBox groupBox1;

		private GroupBox groupBox3;

		private Label label8;

		private Label label7;

		private Label label5;

		private Label label4;

		private PanelEx pnl_header;

		private TableLayoutPanel tableLayoutPanel1;

		private Label label1;

		private ComboBoxEx cmb_PermGroup;

		public frm_Users()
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
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			try
			{
				DialogResult dialogResult = MessageBox.Show("سيتم تصفير كلمة المرور لهذا الحساب  \n هل انت متأكد؟", "حذف كلمة المرور", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (!proc_id.Equals(""))
				{
					if (dialogResult == DialogResult.Yes)
					{
						result = Program.dal.ExecuteCommandCustom("update tblusers set userpassword='0' where id=" + proc_id + " ", dataAcess.ReferenceKind.Permissions);
						if (Convert.ToInt32(result) > 0)
						{
							MessageBox.Show("تمت العملية بنجــــــاح", "حذف كلمة المرور", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							refresh();
							btn_DelPass.Enabled = false;
						}
						else
						{
							MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "حذف كلمة المرور", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
				}
				else
				{
					MessageBox.Show("يجب   اختيار سجل اولا\u064b", "حذف كلمة المرور", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch
			{
			}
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
				txt_UserName.Text = "";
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
			try
			{
				dgv_currency.DataSource = Requests.getData(@"SELECT v.ID, v.[اسم المستخدم], g.UserGroupName AS [مجموعة المستخدمين], v.[مجموعة الصلاحيات],
       v.[حالة المستخدم], v.[ملاحظات], v.[المستخدم], v.[وقت الإدخال], v.gu_id, u.UserGroupID
FROM dbo.vewUsers v JOIN dbo.tblUsers u ON u.ID=v.ID JOIN dbo.tblUserGroup g ON g.ID=u.UserGroupID");
				dgv_currency.Columns["UserGroupID"].Visible = false;
				dgv_currency.Columns[0].Visible = false;
				dgv_currency.Columns["gu_id"].Visible = false;
				txt_notes.Text = "";
				txt_UserName.Text = "";
				cmb_UserGroup.Text = "";
				dgv_currency.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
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
				if (dgv_currency.CurrentRow.Cells[0].Value.ToString() != "")
				{
					proc_id = dgv_currency.CurrentRow.Cells[0].Value.ToString();
					txt_UserName.Text = dgv_currency.CurrentRow.Cells[1].Value.ToString();
					cmb_UserGroup.SelectedValue = dgv_currency.CurrentRow.Cells["UserGroupID"].Value;
					cmb_PermGroup.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
					cmb_UserStatu.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
					txt_notes.Text = dgv_currency.CurrentRow.Cells[5].Value.ToString();
					gu_id = dgv_currency.CurrentRow.Cells[8].Value.ToString();
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
					btn_DelPass.Enabled = true;
				}
				else
				{
					gu_id = "";
					proc_id = "";
					txt_UserName.Text = "";
					cmb_PermGroup.Text = "";
					txt_notes.Text = "";
					cmb_UserGroup.Text = "";
					btn_DelPass.Enabled = false;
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
			select();
		}

		public void edit()
		{
			try
			{
				if (txt_UserName.Text == "" || cmb_PermGroup.SelectedIndex < 0 || gu_id == "" || cmb_UserGroup.SelectedIndex < 0)
				{
					MessageBox.Show("يجب تعبئة كافة الحقول", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (!proc_id.Equals(""))
				{
					if (dialogResult != DialogResult.Yes)
					{
						return;
					}
					new DataTable();
					if (Requests.getData("select * from tblusers where username='" + txt_UserName.Text + "' and id<>" + proc_id).Rows.Count > 0)
					{
						cls_Messages.Error_M("لايمكن تكرار اسم المستخدم لمستخدم آخر");
						return;
					}
					result = Program.dal.ExecuteCommandCustom("update tblusers set username='" + txt_UserName.Text + "',notes='" + txt_notes.Text + "',userstate='" + cmb_UserStatu.Text + "',usergroupid=" + cmb_UserGroup.SelectedValue.ToString() + ",userid=" + clsSettings.userID + " where id=" + proc_id + ";\r\n                                update tbl_PermissionsGroup_users set groupID=" + cmb_PermGroup.SelectedValue.ToString() + "\r\nwhere userID=" + proc_id + " and id=" + gu_id + ";", dataAcess.ReferenceKind.Permissions);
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
				else
				{
					MessageBox.Show("يجب   اختيار سجل اولا\u064b", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch
			{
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
				if (!(clsSettings.userID.ToString() != proc_id))
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b\n\n" + proc_id, " حذف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				result = Program.dal.ExecuteCommandCustom("delete from tblusers where id=" + proc_id + "; ", dataAcess.ReferenceKind.Permissions);
				if (result != "" && result.Length <= 2)
				{
					result = Program.dal.ExecuteCommandCustom("delete from tbl_PermissionsGroup_users where id=" + gu_id + " and userID=" + proc_id + "; ", dataAcess.ReferenceKind.Permissions);
					MessageBox.Show("  تمت العملية بنجاح", "حذف", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					refresh();
				}
				else
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b\n\n" + result, " حذف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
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

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
		}

		public void get_info()
		{
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select id,usergroupname from tblusergroup order by id");
			cmb_UserGroup.DataSource = dataTable;
			cmb_UserGroup.DisplayMember = "usergroupname";
			cmb_UserGroup.ValueMember = "id";
			cmb_UserGroup.Text = "";
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select * from tbl_PermissionsGroup ");
			cmb_PermGroup.DataSource = dataTable2;
			cmb_PermGroup.DisplayMember = "groupName";
			cmb_PermGroup.ValueMember = "id";
			cmb_PermGroup.Text = "";
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("id");
			dataTable3.Columns.Add("statu");
			dataTable3.Rows.Add();
			dataTable3.Rows[0]["id"] = "open";
			dataTable3.Rows[0]["statu"] = "ممكن";
			dataTable3.Rows.Add();
			dataTable3.Rows[1]["id"] = "block";
			dataTable3.Rows[1]["statu"] = "محجوب";
			cmb_UserStatu.DataSource = dataTable3;
			cmb_UserStatu.DisplayMember = "statu";
			cmb_UserStatu.ValueMember = "id";
		}

		private void frm_SimpleTies_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
		}

		private void txt_amount_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void frm_SimpleTies_Shown(object sender, EventArgs e)
		{
			get_info();
			get_accounts();
			refresh();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void txtFoundAmount_TextChanged(object sender, EventArgs e)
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
		}

		private void dgv_currency_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void dgv_currency_CellLeave(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		public void addUser()
		{
			try
			{
				if (txt_UserName.Text != "" && cmb_PermGroup.SelectedIndex >= 0 && cmb_UserGroup.SelectedIndex >= 0)
				{
					new DataTable();
					if (Requests.getData("select * from tblusers where username='" + txt_UserName.Text + "'").Rows.Count > 0)
					{
						cls_Messages.Error_M("لايمكن تكرار اسم المستخدم لمستخدم آخر");
						return;
					}
					string query = string.Concat("insert into tblusers (UserName,UserGroupID,UserState,Notes,UserPassword,UserID,EnterTime) values('", txt_UserName.Text, "',", cmb_UserGroup.SelectedValue.ToString(), ",'", cmb_UserStatu.Text, "','", txt_notes.Text, "','0',", clsSettings.userID, ",'", DateTime.Now.ToString(), "');\r\ninsert into tbl_PermissionsGroup_users (groupID,userID) values(", cmb_PermGroup.SelectedValue, ",(select top 1 id from tblusers where UserName='", txt_UserName.Text, "' and UserGroupID=", cmb_UserGroup.SelectedValue.ToString(), " order by id desc));\r\n                        ");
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
					MessageBox.Show("يجب تعبئة كافة الحقول");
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
				addUser();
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.cmb_UserStatu = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_UserGroup = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_add = new System.Windows.Forms.Button();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_UserName = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.btn_update = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.btn_DelPass = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label8 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.pnl_header = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.cmb_PermGroup = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label1 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.cmb_UserStatu.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_UserStatu.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_UserStatu.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_UserStatu.DisplayMember = "Text";
			this.cmb_UserStatu.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_UserStatu.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_UserStatu.FocusHighlightEnabled = true;
			this.cmb_UserStatu.FormattingEnabled = true;
			this.cmb_UserStatu.ItemHeight = 22;
			this.cmb_UserStatu.Location = new System.Drawing.Point(511, 91);
			this.cmb_UserStatu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_UserStatu.Name = "cmb_UserStatu";
			this.cmb_UserStatu.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_UserStatu.Size = new System.Drawing.Size(267, 28);
			this.cmb_UserStatu.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_UserStatu.TabIndex = 2;
			this.cmb_UserGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_UserGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_UserGroup.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_UserGroup.DisplayMember = "Text";
			this.cmb_UserGroup.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_UserGroup.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_UserGroup.FocusHighlightEnabled = true;
			this.cmb_UserGroup.FormattingEnabled = true;
			this.cmb_UserGroup.ItemHeight = 22;
			this.cmb_UserGroup.Location = new System.Drawing.Point(511, 59);
			this.cmb_UserGroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_UserGroup.Name = "cmb_UserGroup";
			this.cmb_UserGroup.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_UserGroup.Size = new System.Drawing.Size(267, 28);
			this.cmb_UserGroup.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_UserGroup.TabIndex = 1;
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(772, 21);
			this.btn_add.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(107, 39);
			this.btn_add.TabIndex = 4;
			this.btn_add.Text = "اضــــافة";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_notes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_notes.FocusHighlightEnabled = true;
			this.txt_notes.Location = new System.Drawing.Point(5, 59);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_notes.Multiline = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Size = new System.Drawing.Size(389, 54);
			this.txt_notes.TabIndex = 3;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.txt_UserName.AutoSelectAll = true;
			this.txt_UserName.BackColor = System.Drawing.Color.White;
			this.txt_UserName.Border.Class = "TextBoxBorder";
			this.txt_UserName.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_UserName.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_UserName.FocusHighlightEnabled = true;
			this.txt_UserName.Location = new System.Drawing.Point(511, 27);
			this.txt_UserName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_UserName.Multiline = true;
			this.txt_UserName.Name = "txt_UserName";
			this.txt_UserName.PreventEnterBeep = true;
			this.txt_UserName.Size = new System.Drawing.Size(266, 26);
			this.txt_UserName.TabIndex = 0;
			this.txt_UserName.TextChanged += new System.EventHandler(txtFoundAmount_TextChanged);
			this.txt_UserName.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_UserName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_UserName.Leave += new System.EventHandler(text_leav);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(657, 21);
			this.btn_update.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(112, 39);
			this.btn_update.TabIndex = 5;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Zoom;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(340, 21);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(98, 39);
			this.button2.TabIndex = 8;
			this.button2.Text = "بحــــث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(5, 21);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(96, 39);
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
			this.btn_delete.Location = new System.Drawing.Point(544, 21);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(110, 39);
			this.btn_delete.TabIndex = 6;
			this.btn_delete.Text = "حـــــــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.btn_DelPass.Enabled = false;
			this.btn_DelPass.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_DelPass.Image = Station_System.Properties.Resources.New;
			this.btn_DelPass.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_DelPass.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_DelPass.Location = new System.Drawing.Point(106, 21);
			this.btn_DelPass.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_DelPass.Name = "btn_DelPass";
			this.btn_DelPass.Size = new System.Drawing.Size(229, 39);
			this.btn_DelPass.TabIndex = 10;
			this.btn_DelPass.Text = "اعادة تصفير كلمة المرور";
			this.btn_DelPass.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_DelPass.UseVisualStyleBackColor = true;
			this.btn_DelPass.Click += new System.EventHandler(button4_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(442, 21);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 39);
			this.button1.TabIndex = 7;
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
			this.dgv_currency.Size = new System.Drawing.Size(1490, 69);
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
			this.groupBox4.Location = new System.Drawing.Point(595, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 0, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(899, 271);
			this.groupBox4.TabIndex = 278;
			this.groupBox4.TabStop = false;
			this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox1.Controls.Add(this.btn_add);
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Controls.Add(this.btn_delete);
			this.groupBox1.Controls.Add(this.button2);
			this.groupBox1.Controls.Add(this.button5);
			this.groupBox1.Controls.Add(this.btn_update);
			this.groupBox1.Controls.Add(this.btn_DelPass);
			this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox1.Location = new System.Drawing.Point(5, 191);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(885, 67);
			this.groupBox1.TabIndex = 1022;
			this.groupBox1.TabStop = false;
			this.groupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox3.Controls.Add(this.cmb_UserStatu);
			this.groupBox3.Controls.Add(this.txt_notes);
			this.groupBox3.Controls.Add(this.label8);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.label5);
			this.groupBox3.Controls.Add(this.label4);
			this.groupBox3.Controls.Add(this.cmb_PermGroup);
			this.groupBox3.Controls.Add(this.cmb_UserGroup);
			this.groupBox3.Controls.Add(this.txt_UserName);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(5, 57);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(885, 129);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label8.ForeColor = System.Drawing.Color.Black;
			this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label8.Location = new System.Drawing.Point(782, 95);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(85, 14);
			this.label8.TabIndex = 112;
			this.label8.Text = "حالة المستخدم";
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(782, 64);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(31, 14);
			this.label7.TabIndex = 112;
			this.label7.Text = "الفرع";
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label5.ForeColor = System.Drawing.Color.Black;
			this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label5.Location = new System.Drawing.Point(782, 27);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(86, 14);
			this.label5.TabIndex = 112;
			this.label5.Text = "اسم المستخدم";
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label4.ForeColor = System.Drawing.Color.Black;
			this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label4.Location = new System.Drawing.Point(400, 64);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(79, 14);
			this.label4.TabIndex = 112;
			this.label4.Text = "ملاحـــــــــظات";
			this.pnl_header.CanvasColor = System.Drawing.SystemColors.Control;
			this.pnl_header.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.pnl_header.DisabledBackColor = System.Drawing.Color.Empty;
			this.pnl_header.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnl_header.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.pnl_header.Location = new System.Drawing.Point(2, 17);
			this.pnl_header.Margin = new System.Windows.Forms.Padding(0);
			this.pnl_header.Name = "pnl_header";
			this.pnl_header.Size = new System.Drawing.Size(895, 35);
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
			this.pnl_header.Text = "دليـــل المستخدمــين";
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 354);
			this.tableLayoutPanel1.TabIndex = 279;
			this.cmb_PermGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_PermGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_PermGroup.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_PermGroup.DisplayMember = "Text";
			this.cmb_PermGroup.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_PermGroup.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_PermGroup.FocusHighlightEnabled = true;
			this.cmb_PermGroup.FormattingEnabled = true;
			this.cmb_PermGroup.ItemHeight = 22;
			this.cmb_PermGroup.Location = new System.Drawing.Point(5, 25);
			this.cmb_PermGroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_PermGroup.Name = "cmb_PermGroup";
			this.cmb_PermGroup.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_PermGroup.Size = new System.Drawing.Size(389, 28);
			this.cmb_PermGroup.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_PermGroup.TabIndex = 1;
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(398, 27);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(101, 14);
			this.label1.TabIndex = 112;
			this.label1.Text = "مجموعة الصلاحيات";
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1496, 354);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_Users";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "ادارة المستخدمين";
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
