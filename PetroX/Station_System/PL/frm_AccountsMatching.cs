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
	public class frm_AccountsMatching : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dt = new DataTable();

		private string result;

		private double process_id;

		private string s;

		private Cls_Permissions per = new Cls_Permissions();

		private int click = 1;

		private int clickSecond;

		private IContainer components;

		private DataGridView dgv_currency;

		private Button button5;

		private Button button1;

		private Button btn_delete;

		private Button button2;

		private Button btn_update;

		private TextBoxX txt_notes;

		private TextBoxX txt_number;

		private ComboBoxEx cmb_currency;

		private DateTimePicker dtp2;

		private ComboBoxEx cmb_show;

		private DateTimePicker dtp_Matching;

		private ComboBoxEx cmb_Accounts;

		private BalloonTip ballon;

		private TextBoxX txt_Amount;

		private ComboBoxEx cmb_statue;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private Label label7;

		private Label label8;

		private Label label9;

		private Label label10;

		private Label label11;

		private PanelEx panelEx2;

		private GroupBox groupBox5;

		private TableLayoutPanel tableLayoutPanel1;

		public frm_AccountsMatching()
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

		public void get_currency_accounts()
		{
			new DataTable();
			dt = bl.get_currences("sp_get_currency", "null");
			cmb_currency.DataSource = dt;
			cmb_currency.DisplayMember = dt.Columns[1].ToString();
			cmb_currency.ValueMember = dt.Columns[0].ToString();
			cmb_currency.Text = "";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "datetime";
			dataTable.Rows[0]["sho_diplay"] = "عرض حسب تاريخ محدد";
			dataTable.Rows.Add();
			dataTable.Rows[1]["sho_type"] = "null";
			dataTable.Rows[1]["sho_diplay"] = "كافة السجلات";
			cmb_show.DataSource = dataTable;
			cmb_show.DisplayMember = "sho_diplay";
			cmb_show.ValueMember = "sho_type";
		}

		private void frm_buy_currencies_Load(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				s = cmb_show.SelectedValue.ToString();
				refresh();
				txt_notes.Text = "";
				txt_number.Text = "";
				cmb_Accounts.Text = "";
				txt_Amount.Text = "";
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
				if (cmb_show.SelectedValue.ToString().Equals("null"))
				{
					dgv_currency.DataSource = Requests.getData("select * from viewConfiguring where 1=1" + " AND EXISTS (SELECT 1 FROM dbo.tblConforming c WHERE c.id=viewConfiguring.id" + AccountVisibility.And("c.accountid") + ")" + " order by id");
					dgv_currency.Columns[0].Visible = false;
				}
				else
				{
					dgv_currency.DataSource = Requests.getData("select * from viewConfiguring where التاريخ='" + dtp2.Value.Date.ToString("M/d/yyyy") + "'" + " AND EXISTS (SELECT 1 FROM dbo.tblConforming c WHERE c.id=viewConfiguring.id" + AccountVisibility.And("c.accountid") + ")" + " order by id");
					dgv_currency.Columns[0].Visible = false;
				}
				txt_notes.Text = "";
				txt_number.Text = "";
				cmb_Accounts.Text = "";
				txt_Amount.Text = "";
				cmb_Accounts.SelectedIndex = -1;
				cmb_currency.SelectedIndex = -1;
				cmb_currency.Text = "العملة";
				s = cmb_show.SelectedValue.ToString();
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
			s = "not";
			refresh();
		}

		public void get_accounts()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			DataTable dataTable = new DataTable();
			dataTable = ReferenceData.Accounts("accounttype='فرعي'");
			cmb_Accounts.DataSource = dataTable;
			cmb_Accounts.DisplayMember = dataTable.Columns[2].ToString();
			cmb_Accounts.ValueMember = dataTable.Columns[0].ToString();
			cmb_Accounts.Text = "";
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "daen";
			dataTable2.Rows[0]["sho_diplay"] = "له";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["sho_type"] = "maden";
			dataTable2.Rows[1]["sho_diplay"] = "عليه";
			dataTable2.Rows.Add();
			dataTable2.Rows[2]["sho_type"] = "zero";
			dataTable2.Rows[2]["sho_diplay"] = "صفر";
			cmb_statue.DataSource = dataTable2;
			cmb_statue.DisplayMember = "sho_diplay";
			cmb_statue.ValueMember = "sho_type";
		}

		private void cmb_show_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				s = cmb_show.SelectedValue.ToString();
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
					process_id = Convert.ToInt32(dgv_currency.CurrentRow.Cells[0].Value.ToString());
					txt_number.Text = dgv_currency.CurrentRow.Cells[0].Value.ToString();
					cmb_Accounts.Text = dgv_currency.CurrentRow.Cells[1].Value.ToString();
					txt_Amount.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
					cmb_currency.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
					cmb_statue.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
					txt_notes.Text = dgv_currency.CurrentRow.Cells[6].Value.ToString();
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
				}
				else
				{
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
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (txt_number.Text != "")
				{
					if (dialogResult == DialogResult.Yes)
					{
						result = Program.dal.ExecuteCommandCustom("update tblConforming set accountid='" + cmb_Accounts.SelectedValue.ToString() + "',balance='" + txt_Amount.Text + "',Currencyid='" + cmb_currency.SelectedValue.ToString() + "',state='" + cmb_statue.Text + "',notes='" + txt_notes.Text + "',userid='" + clsSettings.userID + "',entertime='" + DateTime.Now.ToString() + "',thedate='" + dtp_Matching.Value.Date.ToString("M/d/yyyy") + "' where id='" + process_id + "'");
						if (Convert.ToInt32(result) > 0)
						{
							MessageBox.Show("تمت العملية بنجــــــاح", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							s = "not";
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
			else if (bl.checkAccountProteced(cmb_Accounts) && MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes && txt_number.Text != "")
			{
				result = Program.dal.ExecuteCommandCustom("delete from tblConforming where id='" + process_id + "'");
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

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!cmb_currency.Text.Equals("") && !cmb_Accounts.Text.Equals(""))
			{
				try
				{
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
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
			else if (cmb_Accounts.SelectedIndex > -1 && cmb_currency.SelectedIndex > -1)
			{
				if (bl.checkAccountProteced(cmb_Accounts))
				{
					if (!(DateTime.Now.Date.ToString("M/d/yyyy") != dtp_Matching.Value.Date.ToString("M/d/yyyy")))
					{
						edit();
					}
					else if (MessageBox.Show("انت على وشك الاضافة بتاريخ مختلف \n هل تريد المتابعة ؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						edit();
					}
				}
			}
			else
			{
				MessageBox.Show("يجب اختيار الحساب والعملة بشكل صحيح ", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_Accounts);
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

		private void cmb_account2_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void frm_SimpleTies_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_Matching.Format = DateTimePickerFormat.Custom;
			dtp_Matching.CustomFormat = "dd/MM/yyyy";
			dtp2.Format = DateTimePickerFormat.Custom;
			dtp2.CustomFormat = "dd/MM/yyyy";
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

		private void frm_SimpleTies_Shown(object sender, EventArgs e)
		{
			get_currency_accounts();
			get_accounts();
			s = "not";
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

		private void cmb_Accounts_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		private void groupBox3_Enter(object sender, EventArgs e)
		{
		}

		private void txt_notes_TextChanged(object sender, EventArgs e)
		{
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dtp_Matching = new System.Windows.Forms.DateTimePicker();
			this.dtp2 = new System.Windows.Forms.DateTimePicker();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_number = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_Amount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_Accounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_show = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_update = new System.Windows.Forms.Button();
			this.cmb_statue = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button2 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label7 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.groupBox5 = new System.Windows.Forms.GroupBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox5.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.dtp_Matching.Location = new System.Drawing.Point(457, 61);
			this.dtp_Matching.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_Matching.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_Matching.Name = "dtp_Matching";
			this.dtp_Matching.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_Matching.Size = new System.Drawing.Size(173, 24);
			this.dtp_Matching.TabIndex = 5;
			this.dtp_Matching.ValueChanged += new System.EventHandler(dtp2_ValueChanged);
			this.dtp2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp2.Location = new System.Drawing.Point(33, 23);
			this.dtp2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp2.Name = "dtp2";
			this.dtp2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp2.Size = new System.Drawing.Size(102, 24);
			this.dtp2.TabIndex = 99;
			this.dtp2.ValueChanged += new System.EventHandler(dtp2_ValueChanged);
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_notes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_notes.FocusHighlightEnabled = true;
			this.txt_notes.Location = new System.Drawing.Point(9, 59);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_notes.Multiline = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Size = new System.Drawing.Size(369, 26);
			this.txt_notes.TabIndex = 4;
			this.txt_notes.TextChanged += new System.EventHandler(txt_notes_TextChanged);
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.txt_number.Border.Class = "TextBoxBorder";
			this.txt_number.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_number.Enabled = false;
			this.txt_number.Location = new System.Drawing.Point(478, 45);
			this.txt_number.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_number.Multiline = true;
			this.txt_number.Name = "txt_number";
			this.txt_number.PreventEnterBeep = true;
			this.txt_number.Size = new System.Drawing.Size(108, 26);
			this.txt_number.TabIndex = 27;
			this.txt_number.TabStop = false;
			this.txt_number.Visible = false;
			this.txt_number.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_Amount.AutoSelectAll = true;
			this.txt_Amount.BackColor = System.Drawing.Color.White;
			this.txt_Amount.Border.Class = "TextBoxBorder";
			this.txt_Amount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_Amount.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_Amount.FocusHighlightEnabled = true;
			this.txt_Amount.Location = new System.Drawing.Point(272, 26);
			this.txt_Amount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_Amount.Multiline = true;
			this.txt_Amount.Name = "txt_Amount";
			this.txt_Amount.PreventEnterBeep = true;
			this.txt_Amount.Size = new System.Drawing.Size(106, 26);
			this.txt_Amount.TabIndex = 1;
			this.txt_Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_Amount.TextChanged += new System.EventHandler(txtFoundAmount_TextChanged);
			this.txt_Amount.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_Amount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_Amount.Leave += new System.EventHandler(text_leav);
			this.cmb_Accounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_Accounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_Accounts.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_Accounts.DisplayMember = "Text";
			this.cmb_Accounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_Accounts.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_Accounts.FocusHighlightEnabled = true;
			this.cmb_Accounts.FormattingEnabled = true;
			this.cmb_Accounts.ItemHeight = 19;
			this.cmb_Accounts.Location = new System.Drawing.Point(457, 27);
			this.cmb_Accounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_Accounts.Name = "cmb_Accounts";
			this.cmb_Accounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_Accounts.Size = new System.Drawing.Size(173, 25);
			this.cmb_Accounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_Accounts.TabIndex = 0;
			this.cmb_Accounts.SelectedIndexChanged += new System.EventHandler(cmb_account2_SelectedIndexChanged);
			this.cmb_Accounts.TextChanged += new System.EventHandler(cmb_account2_TextChanged);
			this.cmb_Accounts.Click += new System.EventHandler(cmb_Accounts_Click);
			this.cmb_show.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_show.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_show.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_show.DisplayMember = "Text";
			this.cmb_show.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_show.Font = new System.Drawing.Font("Tahoma", 8f);
			this.cmb_show.FormattingEnabled = true;
			this.cmb_show.ItemHeight = 22;
			this.cmb_show.Location = new System.Drawing.Point(9, 23);
			this.cmb_show.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_show.Name = "cmb_show";
			this.cmb_show.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_show.Size = new System.Drawing.Size(125, 28);
			this.cmb_show.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_show.TabIndex = 122;
			this.cmb_show.SelectedIndexChanged += new System.EventHandler(cmb_show_SelectedIndexChanged);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(569, 17);
			this.btn_update.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(112, 39);
			this.btn_update.TabIndex = 6;
			this.btn_update.Text = "حفظ";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.cmb_statue.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_statue.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_statue.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_statue.DisplayMember = "Text";
			this.cmb_statue.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_statue.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_statue.FocusHighlightEnabled = true;
			this.cmb_statue.FormattingEnabled = true;
			this.cmb_statue.ItemHeight = 19;
			this.cmb_statue.Location = new System.Drawing.Point(9, 25);
			this.cmb_statue.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_statue.Name = "cmb_statue";
			this.cmb_statue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_statue.Size = new System.Drawing.Size(93, 25);
			this.cmb_statue.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_statue.TabIndex = 3;
			this.cmb_statue.SelectedIndexChanged += new System.EventHandler(cmb_currency_SelectedIndexChanged);
			this.cmb_currency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_currency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_currency.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_currency.DisplayMember = "Text";
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency.FocusHighlightEnabled = true;
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 19;
			this.cmb_currency.Location = new System.Drawing.Point(171, 26);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_currency.Size = new System.Drawing.Size(100, 25);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 2;
			this.cmb_currency.Text = "العملة";
			this.cmb_currency.SelectedIndexChanged += new System.EventHandler(cmb_currency_SelectedIndexChanged);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Zoom;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(250, 17);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(98, 39);
			this.button2.TabIndex = 9;
			this.button2.Text = "بحــــث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(148, 17);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(96, 39);
			this.button5.TabIndex = 12;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(457, 17);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(110, 39);
			this.btn_delete.TabIndex = 7;
			this.btn_delete.Text = "حـــــــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(354, 17);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 39);
			this.button1.TabIndex = 8;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
			this.dgv_currency.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.ColumnHeadersHeight = 25;
			this.dgv_currency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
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
			this.dgv_currency.Location = new System.Drawing.Point(3, 254);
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
			this.dgv_currency.Size = new System.Drawing.Size(1490, 147);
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
			this.groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Controls.Add(this.groupBox5);
			this.groupBox4.Controls.Add(this.txt_number);
			this.groupBox4.Location = new System.Drawing.Point(397, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(703, 244);
			this.groupBox4.TabIndex = 261;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.dtp_Matching);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.txt_notes);
			this.groupBox3.Controls.Add(this.label8);
			this.groupBox3.Controls.Add(this.label9);
			this.groupBox3.Controls.Add(this.label10);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Controls.Add(this.cmb_Accounts);
			this.groupBox3.Controls.Add(this.txt_Amount);
			this.groupBox3.Controls.Add(this.cmb_currency);
			this.groupBox3.Controls.Add(this.cmb_statue);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(5, 65);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(687, 99);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.groupBox3.Enter += new System.EventHandler(groupBox3_Enter);
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(634, 65);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(36, 14);
			this.label7.TabIndex = 101;
			this.label7.Text = "التاريخ";
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label8.ForeColor = System.Drawing.Color.Black;
			this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label8.Location = new System.Drawing.Point(382, 65);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(73, 14);
			this.label8.TabIndex = 101;
			this.label8.Text = "ملاحظـــــــات";
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label9.ForeColor = System.Drawing.Color.Black;
			this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label9.Location = new System.Drawing.Point(105, 31);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(64, 14);
			this.label9.TabIndex = 101;
			this.label9.Text = "حالة الرصيد";
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label10.ForeColor = System.Drawing.Color.Black;
			this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label10.Location = new System.Drawing.Point(382, 31);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(38, 14);
			this.label10.TabIndex = 101;
			this.label10.Text = "الرصيد";
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label11.ForeColor = System.Drawing.Color.Black;
			this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label11.Location = new System.Drawing.Point(632, 31);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(48, 14);
			this.label11.TabIndex = 101;
			this.label11.Text = "الحساب";
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(699, 34);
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
			this.panelEx2.Text = "مطابقة الأرصدة";
			this.groupBox5.Controls.Add(this.dtp2);
			this.groupBox5.Controls.Add(this.btn_delete);
			this.groupBox5.Controls.Add(this.button1);
			this.groupBox5.Controls.Add(this.btn_update);
			this.groupBox5.Controls.Add(this.button5);
			this.groupBox5.Controls.Add(this.button2);
			this.groupBox5.Controls.Add(this.cmb_show);
			this.groupBox5.Location = new System.Drawing.Point(5, 169);
			this.groupBox5.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox5.Size = new System.Drawing.Size(687, 62);
			this.groupBox5.TabIndex = 6;
			this.groupBox5.TabStop = false;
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 405);
			this.tableLayoutPanel1.TabIndex = 262;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1496, 405);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_AccountsMatching";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "مطابقة الأرصدة";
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
