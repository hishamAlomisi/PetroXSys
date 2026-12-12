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
	public class frm_AccountsGroups : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private static frm_AccountsGroups frms;

		public int frm_typeAdd;

		private DataTable dt = new DataTable();

		private string result;

		private string proc_id;

		private int x;

		private DataTable AccountsDetails = new DataTable();

		private Cls_Permissions per = new Cls_Permissions();

		private IContainer components;

		private DataGridView dgv_currency;

		private Button button5;

		private Button button1;

		private Button btn_delete;

		private Button btn_update;

		private BalloonTip ballon;

		private Button btn_add;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private Label label2;

		private Label label5;

		private PanelEx panelEx2;

		private GroupBox groupBox5;

		private TableLayoutPanel tableLayoutPanel1;

		public Button button4;

		public TextBoxX txt_notes;

		public TextBoxX txt_Group;

		public static frm_AccountsGroups get_frm_AccountsGroups
		{
			get
			{
				if (frms == null)
				{
					frms = new frm_AccountsGroups();
					frms.FormClosed += frm_formclosed;
				}
				return frms;
			}
		}

		public frm_AccountsGroups()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, refresh, dgv_currency);
			layoutSettings.checkTableLay(this);
			InitializeForOpening(() => frms = this);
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
				AccountsDetails = Requests.getData("select * from tblAccountsGroups where accountsGroupName='" + txt_Group.Text + "'");
				if (AccountsDetails.Rows.Count > 0)
				{
					MessageBox.Show("لايمكنك اضافة مجموعة باسم موجود مسبقا\u064b", "اضافة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				string query = string.Concat(new object[9]
				{
					"insert into tblAccountsGroups (AccountsGroupName,Notes,AccountsList,TheType,UserID,EnterTime) values('",
					txt_Group.Text,
					"','",
					txt_notes.Text,
					"',' ','مستخدم','",
					clsSettings.userID,
					"','",
					BusinessDate.SqlTimestamp(DateTime.Now),
					"')"
				});
				result = Program.dal.ExecuteCommandCustom(query, dataAcess.ReferenceKind.Permissions);
				if (Convert.ToInt16(result) <= 0)
				{
					MessageBox.Show("خطأ في الاضافة");
					return;
				}
				if (frm_typeAdd != 101)
				{
					refresh();
					return;
				}
				MessageBox.Show("تمت الاضافة بنجاح", "اضافة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				frm_typeAdd = 0;
				Close();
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
				AccountsDetails = new DataTable();
				AccountsDetails = Requests.getData("select * from tbl_users_accounts where accountgroupID=" + proc_id);
				if (AccountsDetails.Rows.Count > 0)
				{
					MessageBox.Show("لايمكنك حذف مجموعة مرتبطة بفرع", " حذف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				result = Program.dal.ExecuteCommandCustom("delete from tblAccountsGroups where id=" + proc_id + " and thetype<>'نظام'", dataAcess.ReferenceKind.Permissions);
				if (result != "1")
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", " حذف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				MessageBox.Show(result + "  تمت العملية بنجاح", "حذف", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				refresh();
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
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (proc_id == "")
			{
				MessageBox.Show("خطأ في اختيار الحساب");
			}
			else
			{
				new frm_AddAccountsToGroups(proc_id).ShowDialog();
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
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
			x = 1;
			select();
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_currency_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_currency_CellLeave(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
			select();
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			refresh();
		}

		public void edit()
		{
			try
			{
				if (txt_Group.Text == "")
				{
					MessageBox.Show("يجب كتابة اسم المجموعة", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (proc_id.Equals(""))
				{
					MessageBox.Show("يجب   اختيار سجل اولا\u064b", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					if (dialogResult != DialogResult.Yes)
					{
						return;
					}
					AccountsDetails = new DataTable();
					AccountsDetails = Requests.getData("select * from tblAccountsGroups where accountsGroupName='" + txt_Group.Text + "' and id<>" + proc_id);
					if (AccountsDetails.Rows.Count > 0)
					{
						MessageBox.Show("لايمكنك اضافة مجموعة باسم موجود مسبقأ", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						dataAcess.Presentation.NativeInputState.Focus(txt_Group);
						return;
					}
					result = Program.dal.ExecuteCommandCustom(string.Concat(new object[9]
					{
						"update tblAccountsGroups set accountsgroupname='",
						txt_Group.Text,
						"',notes='",
						txt_notes.Text,
						"',userid='",
						clsSettings.userID,
						"' where id=",
						proc_id,
						" and thetype<>'نظام'"
					}), dataAcess.ReferenceKind.Permissions);
					if (Convert.ToInt32(result) <= 0)
					{
						MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					MessageBox.Show("تمت العملية بنجــــــاح", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					refresh();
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
			proc_id = "";
			x = 0;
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
				dgv_currency.DataSource = Requests.getData("select * from vewAccountsGroups order by id ");
				dgv_currency.Columns[0].Visible = false;
				dgv_currency.Columns[3].Visible = false;
				txt_notes.Text = "";
				txt_Group.Text = "";
				dgv_currency.ClearSelection();
				button4.Enabled = false;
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
				if (x > 0)
				{
					if (dgv_currency.CurrentRow.Index <= -1 || dgv_currency.CurrentRow.Index == dgv_currency.Rows.Count)
					{
						proc_id = "";
						txt_Group.Text = "";
						txt_notes.Text = "";
						button4.Enabled = false;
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
						button4.Enabled = true;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_AccountsGroups));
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
			this.button4 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.groupBox5 = new System.Windows.Forms.GroupBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox5.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			resources.ApplyResources(this.btn_add, "btn_add");
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.Name = "btn_add";
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			resources.ApplyResources(this.txt_notes, "txt_notes");
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.txt_Group.AutoSelectAll = true;
			this.txt_Group.BackColor = System.Drawing.Color.White;
			this.txt_Group.Border.Class = "TextBoxBorder";
			this.txt_Group.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			resources.ApplyResources(this.txt_Group, "txt_Group");
			this.txt_Group.Name = "txt_Group";
			this.txt_Group.PreventEnterBeep = true;
			this.txt_Group.TextChanged += new System.EventHandler(txtFoundAmount_TextChanged);
			this.txt_Group.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_Group.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_Group.Leave += new System.EventHandler(text_leav);
			resources.ApplyResources(this.btn_update, "btn_update");
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.Name = "btn_update";
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			resources.ApplyResources(this.button5, "button5");
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.Name = "button5";
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			resources.ApplyResources(this.btn_delete, "btn_delete");
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			resources.ApplyResources(this.button4, "button4");
			this.button4.Image = Station_System.Properties.Resources.OK1;
			this.button4.Name = "button4";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click);
			resources.ApplyResources(this.button1, "button1");
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.Name = "button1";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
			this.dgv_currency.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			resources.ApplyResources(this.dgv_currency, "dgv_currency");
			this.dgv_currency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_currency.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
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
			resources.ApplyResources(this.groupBox4, "groupBox4");
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Controls.Add(this.groupBox5);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.label2);
			this.groupBox3.Controls.Add(this.txt_notes);
			this.groupBox3.Controls.Add(this.label5);
			this.groupBox3.Controls.Add(this.txt_Group);
			resources.ApplyResources(this.groupBox3, "groupBox3");
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.TabStop = false;
			resources.ApplyResources(this.label2, "label2");
			this.label2.ForeColor = System.Drawing.Color.Black;
			this.label2.Name = "label2";
			resources.ApplyResources(this.label5, "label5");
			this.label5.ForeColor = System.Drawing.Color.Black;
			this.label5.Name = "label5";
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			resources.ApplyResources(this.panelEx2, "panelEx2");
			this.panelEx2.Name = "panelEx2";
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
			this.groupBox5.Controls.Add(this.btn_add);
			this.groupBox5.Controls.Add(this.btn_delete);
			this.groupBox5.Controls.Add(this.button4);
			this.groupBox5.Controls.Add(this.button5);
			this.groupBox5.Controls.Add(this.button1);
			this.groupBox5.Controls.Add(this.btn_update);
			resources.ApplyResources(this.groupBox5, "groupBox5");
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.TabStop = false;
			resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox4, 0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			base.AcceptButton = this.btn_add;
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "frm_AccountsGroups";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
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
