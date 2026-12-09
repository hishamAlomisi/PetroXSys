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
	public class frm_DocumentFound : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dt = new DataTable();

		private cls_login bl1 = new cls_login();

		private string result;

		private double process_id;

		private Cls_Permissions per = new Cls_Permissions();

		private IContainer components;

		private DataGridView dgv_info;

		private Button button5;

		private Button button1;

		private Button btn_delete;

		private Button button2;

		private Button btn_update;

		private Button btn_add;

		private TextBoxX txt_notes;

		private ComboBoxEx cmbFounds;

		private Label label6;

		private Label label2;

		private Label label5;

		private ComboBoxEx cmbUsers;

		private BalloonTip ballon;

		private Label label1;

		private ComboBoxEx cmbDocuments;

		private GroupBox groupBox4;

		private GroupBox groupBox1;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		private TableLayoutPanel tableLayoutPanel1;

		public frm_DocumentFound()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, refresh, dgv_info);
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

		public void get_currency_accounts()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			DataTable dataTable = new DataTable();
			dt = Requests.getData("select * from tblusers");
			cmbUsers.DataSource = dt;
			cmbUsers.DisplayMember = "username";
			cmbUsers.ValueMember = "id";
			dataTable = ReferenceData.Funds();
			cmbFounds.DataSource = dataTable;
			cmbFounds.DisplayMember = "accountname";
			cmbFounds.ValueMember = "id";
			cmbFounds.Text = "";
			cmbUsers.Text = "";
			bl1.getDocuments(cmbDocuments);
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
				refresh();
			}
			catch
			{
			}
		}

		public void del()
		{
			try
			{
				string[] array = new string[4]
				{
					cmbUsers.SelectedValue.ToString(),
					cmbFounds.SelectedValue.ToString(),
					cmbDocuments.Text,
					txt_notes.Text
				};
				result = bl.AddDoucumentsFounds(array, "del", process_id.ToString());
			}
			catch
			{
			}
		}

		public void update()
		{
			try
			{
				string[] array = new string[4]
				{
					cmbUsers.SelectedValue.ToString(),
					cmbFounds.SelectedValue.ToString(),
					cmbDocuments.Text,
					txt_notes.Text
				};
				result = bl.AddDoucumentsFounds(array, "update", process_id.ToString());
			}
			catch
			{
			}
		}

		public void add_new()
		{
			try
			{
				string[] array = new string[4]
				{
					cmbUsers.SelectedValue.ToString(),
					cmbFounds.SelectedValue.ToString(),
					cmbDocuments.Text,
					txt_notes.Text
				};
				result = bl.AddDoucumentsFounds(array, "insert", "0");
				if (Convert.ToInt16(result) > 0)
				{
					refresh();
				}
				else
				{
					MessageBox.Show(result);
				}
			}
			catch
			{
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
				add_new();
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
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData("select * from vewDocuments order by id");
				dgv_info.DataSource = dataTable;
				dgv_info.Columns[0].Visible = false;
				cmbFounds.Text = "";
				cmbUsers.Text = "";
				dgv_info.ClearSelection();
				btn_update.Enabled = false;
				btn_delete.Enabled = false;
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
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
					cmbFounds.Text = dgv_info.CurrentRow.Cells[2].Value.ToString();
					cmbUsers.Text = dgv_info.CurrentRow.Cells[3].Value.ToString();
					txt_notes.Text = dgv_info.CurrentRow.Cells[4].Value.ToString();
					cmbDocuments.Text = dgv_info.CurrentRow.Cells[1].Value.ToString();
				}
				else
				{
					btn_delete.Enabled = false;
					btn_update.Enabled = false;
					process_id = 0.0;
					using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
					cmbFounds.Text = "";
					cmbUsers.Text = "";
					txt_notes.Text = "";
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
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (cmbUsers.Text != null)
				{
					if (dialogResult == DialogResult.Yes)
					{
						if (cmbUsers.Text != "" && cmbFounds.Text != "" && cmbDocuments.Text != "")
						{
							update();
						}
						if (Convert.ToInt32(result) > 0)
						{
							MessageBox.Show("تمت العملية بنجــــــاح", "تعديل  ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							refresh();
						}
						else
						{
							MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل  ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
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
			else if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف عملية الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes && process_id != 0.0)
			{
				del();
				if (result != "-1" && result != "0")
				{
					MessageBox.Show("  تمت العملية بنجاح", " حذف صندوق ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					refresh();
				}
				else
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "حذف ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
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

		private void frm_DocumentFound_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		private void cmb_account2_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void frm_DocumentFound_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			get_currency_accounts();
			get_accounts();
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

		private void frm_DocumentFound_Shown(object sender, EventArgs e)
		{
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
			this.label5 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmbUsers = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbDocuments = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbFounds = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label6 = new System.Windows.Forms.Label();
			this.btn_add = new System.Windows.Forms.Button();
			this.btn_update = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dgv_info = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_info).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = System.Drawing.Color.Black;
			this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label5.Location = new System.Drawing.Point(688, 81);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(70, 17);
			this.label5.TabIndex = 101;
			this.label5.Text = "المستخدم";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(688, 24);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(57, 17);
			this.label1.TabIndex = 1011;
			this.label1.Text = "المستند";
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = System.Drawing.Color.Black;
			this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label2.Location = new System.Drawing.Point(688, 53);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(57, 17);
			this.label2.TabIndex = 1011;
			this.label2.Text = "الصندوق";
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_notes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_notes.FocusHighlightEnabled = true;
			this.txt_notes.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_notes.ForeColor = System.Drawing.Color.Black;
			this.txt_notes.Location = new System.Drawing.Point(15, 18);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_notes.Multiline = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Size = new System.Drawing.Size(258, 80);
			this.txt_notes.TabIndex = 4;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.cmbUsers.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmbUsers.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbUsers.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmbUsers.DisplayMember = "Text";
			this.cmbUsers.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbUsers.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmbUsers.FocusHighlightEnabled = true;
			this.cmbUsers.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbUsers.ForeColor = System.Drawing.Color.Black;
			this.cmbUsers.FormattingEnabled = true;
			this.cmbUsers.ItemHeight = 22;
			this.cmbUsers.Location = new System.Drawing.Point(357, 77);
			this.cmbUsers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmbUsers.Name = "cmbUsers";
			this.cmbUsers.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmbUsers.Size = new System.Drawing.Size(327, 28);
			this.cmbUsers.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbUsers.TabIndex = 2;
			this.cmbUsers.SelectedIndexChanged += new System.EventHandler(cmb_account2_SelectedIndexChanged);
			this.cmbUsers.TextChanged += new System.EventHandler(cmb_account2_TextChanged);
			this.cmbDocuments.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmbDocuments.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbDocuments.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmbDocuments.DisplayMember = "Text";
			this.cmbDocuments.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbDocuments.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmbDocuments.FocusHighlightEnabled = true;
			this.cmbDocuments.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbDocuments.ForeColor = System.Drawing.Color.Black;
			this.cmbDocuments.FormattingEnabled = true;
			this.cmbDocuments.ItemHeight = 22;
			this.cmbDocuments.Location = new System.Drawing.Point(357, 21);
			this.cmbDocuments.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmbDocuments.Name = "cmbDocuments";
			this.cmbDocuments.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmbDocuments.Size = new System.Drawing.Size(327, 28);
			this.cmbDocuments.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbDocuments.TabIndex = 0;
			this.cmbDocuments.SelectedIndexChanged += new System.EventHandler(cmb_accounts_SelectedIndexChanged);
			this.cmbDocuments.TextChanged += new System.EventHandler(cmb_accounts_TextChanged);
			this.cmbFounds.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmbFounds.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbFounds.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmbFounds.DisplayMember = "Text";
			this.cmbFounds.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbFounds.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmbFounds.FocusHighlightEnabled = true;
			this.cmbFounds.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbFounds.ForeColor = System.Drawing.Color.Black;
			this.cmbFounds.FormattingEnabled = true;
			this.cmbFounds.ItemHeight = 22;
			this.cmbFounds.Location = new System.Drawing.Point(357, 48);
			this.cmbFounds.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmbFounds.Name = "cmbFounds";
			this.cmbFounds.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmbFounds.Size = new System.Drawing.Size(327, 28);
			this.cmbFounds.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbFounds.TabIndex = 1;
			this.cmbFounds.SelectedIndexChanged += new System.EventHandler(cmb_accounts_SelectedIndexChanged);
			this.cmbFounds.TextChanged += new System.EventHandler(cmb_accounts_TextChanged);
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = System.Drawing.Color.Black;
			this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label6.Location = new System.Drawing.Point(279, 21);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(68, 17);
			this.label6.TabIndex = 112;
			this.label6.Text = "الملاحظات";
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(661, 16);
			this.btn_add.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(107, 39);
			this.btn_add.TabIndex = 5;
			this.btn_add.Text = "اضــــافة";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(538, 16);
			this.btn_update.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(112, 39);
			this.btn_update.TabIndex = 9;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Zoom;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(195, 16);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(98, 39);
			this.button2.TabIndex = 66;
			this.button2.Text = "بحــــث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(9, 16);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(180, 39);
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
			this.btn_delete.Location = new System.Drawing.Point(416, 16);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(110, 39);
			this.btn_delete.TabIndex = 10;
			this.btn_delete.Text = "حـــــــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(304, 16);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 39);
			this.button1.TabIndex = 11;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			dataGridViewCellStyle.NullValue = null;
			this.dgv_info.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_info.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
			this.dgv_info.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_info.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_info.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_info.ColumnHeadersHeight = 25;
			this.dgv_info.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_info.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_info.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_info.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_info.EnableHeadersVisualStyles = false;
			this.dgv_info.Location = new System.Drawing.Point(3, 285);
			this.dgv_info.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_info.Name = "dgv_info";
			this.dgv_info.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(3, 56, 148);
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_info.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_info.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_info.Size = new System.Drawing.Size(1490, 306);
			this.dgv_info.TabIndex = 212;
			this.dgv_info.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_info.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellContentClick);
			this.dgv_info.SelectionChanged += new System.EventHandler(dgv_info_SelectionChanged);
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
			this.groupBox4.Location = new System.Drawing.Point(340, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 0, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(817, 275);
			this.groupBox4.TabIndex = 274;
			this.groupBox4.TabStop = false;
			this.groupBox1.Controls.Add(this.btn_add);
			this.groupBox1.Controls.Add(this.btn_update);
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Controls.Add(this.button2);
			this.groupBox1.Controls.Add(this.button5);
			this.groupBox1.Controls.Add(this.btn_delete);
			this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox1.Location = new System.Drawing.Point(16, 186);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(779, 69);
			this.groupBox1.TabIndex = 558;
			this.groupBox1.TabStop = false;
			this.groupBox3.Controls.Add(this.txt_notes);
			this.groupBox3.Controls.Add(this.label5);
			this.groupBox3.Controls.Add(this.label6);
			this.groupBox3.Controls.Add(this.cmbUsers);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Controls.Add(this.cmbFounds);
			this.groupBox3.Controls.Add(this.label2);
			this.groupBox3.Controls.Add(this.cmbDocuments);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(16, 66);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(779, 112);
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
			this.panelEx2.Size = new System.Drawing.Size(813, 43);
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
			this.panelEx2.Text = "دلـــــيل الصنــــــاديق";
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 595);
			this.tableLayoutPanel1.TabIndex = 275;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1496, 595);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_DocumentFound";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "دليل الصناديق";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_DocumentFound_FormClosing);
			base.Load += new System.EventHandler(frm_DocumentFound_Load);
			base.Shown += new System.EventHandler(frm_DocumentFound_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_info).EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
