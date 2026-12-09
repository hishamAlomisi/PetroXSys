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
	public class frm_AccountsCeiling : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dt = new DataTable();

		private string result;

		private string pro_id;

		private string colName;

		private string cellsValue;

		private string cellsNewValues;

		private int rowIndex;

		private Cls_Permissions per = new Cls_Permissions();

		private int click = 1;

		private int clickSecond;

		private IContainer components;

		private DataGridView dgv_currency;

		private Button button5;

		private Button button1;

		private Button btn_delete;

		private Button btn_update;

		private TextBoxX txt_notes;

		private ComboBoxEx cmb_Accounts;

		private BalloonTip ballon;

		private TextBoxX txt_Amount;

		private Label label2;

		private ComboBoxEx cmb_AccountsGroups;

		private Button btn_add;

		private DateTimePicker dtp_date;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		private GroupBox groupBox5;

		private Label label4;

		private Label label7;

		private Label label1;

		private Label label3;

		private TableLayoutPanel tableLayoutPanel1;

		public frm_AccountsCeiling()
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
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				refresh();
				txt_notes.Text = "";
				cmb_AccountsGroups.Text = "";
				dgv_currency.ClearSelection();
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
				dgv_currency.DataSource = Requests.getData("select * from vewAccountsCeiling where EXISTS (SELECT 1 FROM dbo.tblAccountsSlating s WHERE s.id=vewAccountsCeiling.id"
					+ AccountVisibility.And("s.accountid") + ") order by id");
				dgv_currency.Columns[0].Visible = false;
				txt_notes.Text = "";
				dgv_currency.ClearSelection();
				pro_id = "";
				txt_Amount.Text = "";
				cmb_Accounts.Text = "";
				cmb_AccountsGroups.Text = "";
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
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			DataTable dataTable = new DataTable();
			dataTable = ReferenceData.Accounts("accounttype='فرعي'");
			cmb_Accounts.DataSource = dataTable;
			cmb_Accounts.DisplayMember = "accountname";
			cmb_Accounts.ValueMember = "id";
			cmb_Accounts.Text = "";
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select * from tblAccountsGroups ");
			cmb_AccountsGroups.DataSource = dataTable2;
			cmb_AccountsGroups.DisplayMember = "accountsgroupname";
			cmb_AccountsGroups.ValueMember = "id";
			cmb_AccountsGroups.Text = "";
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
				pro_id = "";
				if (dgv_currency.CurrentRow.Cells[0].Value.ToString() != "")
				{
					pro_id = dgv_currency.CurrentRow.Cells[0].Value.ToString();
					cmb_AccountsGroups.Text = dgv_currency.CurrentRow.Cells[1].Value.ToString();
					cmb_Accounts.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
					txt_Amount.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
					txt_notes.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
				}
				else
				{
					using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
					cmb_AccountsGroups.Text = "";
					cmb_Accounts.Text = "";
					txt_Amount.Text = "";
					txt_notes.Text = "";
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
				if (cmb_Accounts.SelectedIndex > -1 && cmb_AccountsGroups.SelectedIndex > -1)
				{
					if (!bl.checkAccountProteced(cmb_Accounts))
					{
						return;
					}
					DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
					if (!pro_id.Equals(""))
					{
						if (dialogResult == DialogResult.Yes)
						{
							string query = "update tblAccountsSlating set accountsgroupid=" + cmb_AccountsGroups.SelectedValue.ToString() + ",amount=convert(float," + txt_Amount.Text + "),notes='" + txt_notes.Text + "',userid=" + clsSettings.userID + ",entertime='" + DateTime.Now.ToString() + "',accountid=" + cmb_Accounts.SelectedValue.ToString() + " where id=" + pro_id;
							result = Program.dal.ExecuteCommandCustom(query);
							getColumnsName();
							rowIndex = dgv_currency.CurrentRow.Index;
							if (Convert.ToInt32(result) > 0)
							{
								MessageBox.Show("تمت العملية بنجــــــاح", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								refresh();
								getNewValue();
								Program.dal.insertAll_intoHistory(dgv_currency.Rows[rowIndex].Cells[0].Value.ToString(), "تعديل", "تسقيف الحسابات", colName, cellsValue, cellsNewValues, dtp_date.Value.Date.ToString("M/d/yyyy"), clsSettings.userID.ToString(), DateTime.Now.ToString());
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
				else
				{
					MessageBox.Show("خطأ في اختيار الحساب او المجموعة", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_Accounts);
				}
			}
			catch
			{
			}
		}

		public void getColumnsName()
		{
			colName = dgv_currency.Columns[0].HeaderText.ToString();
			cellsValue = dgv_currency.CurrentRow.Cells[0].Value.ToString();
			cellsNewValues = "";
			for (int i = 1; i < dgv_currency.Columns.Count; i++)
			{
				colName = colName + "," + dgv_currency.Columns[i].HeaderText.ToString();
				cellsValue = cellsValue + "," + dgv_currency.CurrentRow.Cells[i].Value;
			}
		}

		public void getNewValue()
		{
			cellsNewValues = dgv_currency.Rows[rowIndex].Cells[0].Value.ToString();
			for (int i = 1; i < dgv_currency.Columns.Count; i++)
			{
				cellsNewValues = cellsNewValues + "," + dgv_currency.Rows[rowIndex].Cells[i].Value;
			}
		}

		private void btn_delete_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes && !pro_id.Equals(""))
			{
				result = Program.dal.ExecuteCommandCustom("delete from tblAccountsSlating where id=" + pro_id);
				getColumnsName();
				Program.dal.insertAll_intoHistory(dgv_currency.CurrentRow.Cells[0].Value.ToString(), "حذف", "تسقيف الحسابات", colName, cellsValue, cellsNewValues, dtp_date.Value.Date.ToString("M/d/yyyy"), clsSettings.userID.ToString(), DateTime.Now.ToString());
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
			if (!cmb_Accounts.Text.Equals(""))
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
			dtp_date.Format = DateTimePickerFormat.Custom;
			dtp_date.CustomFormat = "dd/MM/yyyy";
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
			get_accounts();
		}

		private void button2_Click(object sender, EventArgs e)
		{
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

		public void add()
		{
			try
			{
				if (cmb_Accounts.SelectedIndex > -1 && cmb_AccountsGroups.SelectedIndex > -1)
				{
					if (!bl.checkAccountProteced(cmb_Accounts))
					{
						return;
					}
					if (txt_Amount.Text != "" && cmb_Accounts.Text != "" && cmb_AccountsGroups.Text != "")
					{
						string query = "insert into tblAccountsSlating (AccountsGroupID,Amount,Notes,UserID,EnterTime,AccountID) values(" + cmb_AccountsGroups.SelectedValue.ToString() + ",convert(float," + txt_Amount.Text + "),'" + txt_notes.Text + "'," + clsSettings.userID + ",'" + DateTime.Now.ToString() + "'," + cmb_Accounts.SelectedValue.ToString() + ")";
						result = Program.dal.ExecuteCommandCustom(query);
						if (Convert.ToInt16(result) > 0)
						{
							MessageBox.Show("تمت العملية بنجاح", "اضافة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							refresh();
						}
						else
						{
							MessageBox.Show("error");
						}
					}
					else
					{
						MessageBox.Show("يجب تعبئة كافة الحقول", "اضافة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
				else
				{
					MessageBox.Show("خطأ في اختيار اسم الحساب او اسم المجموعة", "اضافة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_Accounts);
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
				add();
			}
		}

		private void cmb_Accounts_MouseDoubleClick(object sender, MouseEventArgs e)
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_AccountsCeiling));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dtp_date = new System.Windows.Forms.DateTimePicker();
			this.btn_add = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_Amount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_AccountsGroups = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_Accounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_update = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.groupBox5 = new System.Windows.Forms.GroupBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox5.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			resources.ApplyResources(this.dtp_date, "dtp_date");
			this.dtp_date.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_date.Name = "dtp_date";
			resources.ApplyResources(this.btn_add, "btn_add");
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.Name = "btn_add";
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			resources.ApplyResources(this.label2, "label2");
			this.label2.ForeColor = System.Drawing.Color.Black;
			this.label2.Name = "label2";
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_notes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_notes.FocusHighlightEnabled = true;
			resources.ApplyResources(this.txt_notes, "txt_notes");
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.txt_Amount.AutoSelectAll = true;
			this.txt_Amount.BackColor = System.Drawing.Color.White;
			this.txt_Amount.Border.Class = "TextBoxBorder";
			this.txt_Amount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_Amount.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_Amount.FocusHighlightEnabled = true;
			resources.ApplyResources(this.txt_Amount, "txt_Amount");
			this.txt_Amount.Name = "txt_Amount";
			this.txt_Amount.PreventEnterBeep = true;
			this.txt_Amount.TextChanged += new System.EventHandler(txtFoundAmount_TextChanged);
			this.txt_Amount.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_Amount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_Amount.Leave += new System.EventHandler(text_leav);
			this.cmb_AccountsGroups.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_AccountsGroups.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_AccountsGroups.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_AccountsGroups.DisplayMember = "Text";
			this.cmb_AccountsGroups.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_AccountsGroups.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_AccountsGroups.FocusHighlightEnabled = true;
			this.cmb_AccountsGroups.FormattingEnabled = true;
			resources.ApplyResources(this.cmb_AccountsGroups, "cmb_AccountsGroups");
			this.cmb_AccountsGroups.Name = "cmb_AccountsGroups";
			this.cmb_AccountsGroups.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_AccountsGroups.SelectedIndexChanged += new System.EventHandler(cmb_account2_SelectedIndexChanged);
			this.cmb_AccountsGroups.TextChanged += new System.EventHandler(cmb_account2_TextChanged);
			this.cmb_Accounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_Accounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_Accounts.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_Accounts.DisplayMember = "Text";
			this.cmb_Accounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_Accounts.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_Accounts.FocusHighlightEnabled = true;
			this.cmb_Accounts.FormattingEnabled = true;
			resources.ApplyResources(this.cmb_Accounts, "cmb_Accounts");
			this.cmb_Accounts.Name = "cmb_Accounts";
			this.cmb_Accounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_Accounts.SelectedIndexChanged += new System.EventHandler(cmb_account2_SelectedIndexChanged);
			this.cmb_Accounts.TextChanged += new System.EventHandler(cmb_account2_TextChanged);
			this.cmb_Accounts.Click += new System.EventHandler(cmb_Accounts_Click);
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
			resources.ApplyResources(this.button1, "button1");
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.Name = "button1";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgv_currency.BackgroundColor = System.Drawing.SystemColors.Control;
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
			this.groupBox3.Controls.Add(this.dtp_date);
			this.groupBox3.Controls.Add(this.cmb_AccountsGroups);
			this.groupBox3.Controls.Add(this.txt_notes);
			this.groupBox3.Controls.Add(this.label4);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Controls.Add(this.label3);
			this.groupBox3.Controls.Add(this.label2);
			this.groupBox3.Controls.Add(this.cmb_Accounts);
			this.groupBox3.Controls.Add(this.txt_Amount);
			resources.ApplyResources(this.groupBox3, "groupBox3");
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.TabStop = false;
			resources.ApplyResources(this.label4, "label4");
			this.label4.ForeColor = System.Drawing.Color.Black;
			this.label4.Name = "label4";
			resources.ApplyResources(this.label7, "label7");
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.Name = "label7";
			resources.ApplyResources(this.label1, "label1");
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.Name = "label1";
			resources.ApplyResources(this.label3, "label3");
			this.label3.ForeColor = System.Drawing.Color.Black;
			this.label3.Name = "label3";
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
			this.groupBox5.Controls.Add(this.button1);
			this.groupBox5.Controls.Add(this.btn_delete);
			this.groupBox5.Controls.Add(this.button5);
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
			base.Name = "frm_AccountsCeiling";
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
