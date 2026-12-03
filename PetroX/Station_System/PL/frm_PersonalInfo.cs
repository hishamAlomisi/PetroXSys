using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using DevComponents.Editors;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_PersonalInfo : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dt = new DataTable();

		private Cls_Permissions per = new Cls_Permissions();

		private string result;

		private double process_id;

		private DataTable dtsd;

		private string rowsIndex;

		private int x;

		private string colName;

		private string cellsValue;

		private string cellsNewValues;

		private CultureInfo culturez = new CultureInfo("en-US");

		private IContainer components;

		private DataGridView dgv_currency;

		private Button button5;

		private Button button4;

		private Button button1;

		private Button button3;

		private Button btn_delete;

		private Button button2;

		private Button btn_update;

		private Button btn_add;

		private TextBoxX txt_Tell;

		private TextBoxX txt_name;

		private ComboBoxEx cmb_cardtype;

		private ComboBoxEx cmb_country;

		private ComboBoxEx cmb_type;

		private DateTimePicker dtp_product;

		private BalloonTip ballon;

		private TextBoxX txt_fax;

		private TextBoxX txt_phone;

		private TextBoxX txt_notes;

		private TextBoxX txt_Address;

		private TextBoxX txt_identfy;

		private TextBoxX txt_cardID;

		private ComboBoxEx cmb_ProduceTarget;

		private ComboBoxEx cmb_nationality;

		private ComboBoxEx cmb_styeType;

		private ComboItem comboItem2;

		private ComboItem comboItem3;

		private ComboItem comboItem4;

		private ComboItem comboItem5;

		private ComboItem comboItem1;

		private ComboItem comboItem6;

		private ComboItem comboItem7;

		private ComboItem comboItem8;

		private ComboItem comboItem9;

		private ComboItem comboItem10;

		private GroupBox groupBox4;

		private GroupBox groupBox2;

		private Label label17;

		private Label label32;

		private Label label31;

		private Label label30;

		private Label label18;

		private GroupBox groupBox3;

		private Label label19;

		private Label label20;

		private Label label25;

		private Label label28;

		private Label label26;

		private Label label21;

		private TextBoxX txt_Email;

		private GroupBox groupBox1;

		private Label label22;

		private Label label23;

		private Label label29;

		private Label label24;

		private Label label27;

		private PanelEx panelEx2;

		private GroupBox groupBox5;

		private TableLayoutPanel tableLayoutPanel1;

		public frm_PersonalInfo()
		{
			InitializeComponent();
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
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		public void get_Details()
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "general";
			dataTable.Rows[0]["sho_diplay"] = "عـــام";
			dataTable.Rows.Add();
			dataTable.Rows[1]["sho_type"] = "account";
			dataTable.Rows[1]["sho_diplay"] = "حســـاب";
			dataTable.Rows.Add();
			dataTable.Rows[2]["sho_type"] = "recive";
			dataTable.Rows[2]["sho_diplay"] = "مستلم";
			cmb_type.DataSource = dataTable;
			cmb_type.DisplayMember = "sho_diplay";
			cmb_type.ValueMember = "sho_type";
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "stay";
			dataTable2.Rows[0]["sho_diplay"] = "مقــيم";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["sho_type"] = "notstay";
			dataTable2.Rows[1]["sho_diplay"] = "غير مقيم";
			cmb_styeType.DataSource = dataTable2;
			cmb_styeType.DisplayMember = "sho_diplay";
			cmb_styeType.ValueMember = "sho_type";
		}

		private void frm_PersonalInfo_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_product.Format = DateTimePickerFormat.Custom;
			dtp_product.CustomFormat = "dd/MM/yyyy";
			x = 0;
			refresh();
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

		public void add_new()
		{
			try
			{
				if (txt_name.Text != "" && txt_Tell.Text != "" && cmb_type.Text != "")
				{
					string[] parameters = new string[17];
					result = bl.AddSellBuy(parameters);
					if (Convert.ToInt32(result) <= 0)
					{
						MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "المعلومات الشخصية", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
				else
				{
					MessageBox.Show("يجب تعبئة كافة الحقول", "عملية الشراء ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch
			{
			}
		}

		public DataTable gets()
		{
			try
			{
				string query = "  SELECT * from vewPersonalInformation where id=" + rowsIndex;
				dtsd = new DataTable();
				dtsd = Requests.getData(query);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return dtsd;
		}

		public void getNewValue()
		{
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].Cells[0].Value.ToString().Equals(rowsIndex))
					{
						dtsd = new DataTable();
						dtsd = gets();
						cellsNewValues = dgv_currency.Rows[i].Cells[0].Value.ToString();
						for (int j = 1; j < dgv_currency.Columns.Count; j++)
						{
							dgv_currency.Rows[i].Cells[j].Value = dtsd.Rows[0][j];
							cellsNewValues = cellsNewValues + "," + dtsd.Rows[0][j];
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void Edit()
		{
			try
			{
				if (txt_name.Text != "" && txt_cardID.Text != "" && cmb_cardtype.Text != "" && cmb_styeType.Text != "" && cmb_type.Text != "")
				{
					getColumnsName();
					string text = ",cardnumber='" + txt_cardID.Text + "',cardtype='" + cmb_cardtype.Text + "',cardsource='" + cmb_ProduceTarget.Text + "',carddate='" + dtp_product.Value.Date.ToString("M/d/yyyy") + "',nationality='" + cmb_nationality.Text + "',identifier='" + txt_identfy.Text + "',notes='" + txt_notes.Text + "',entertime='" + DateTime.Now.ToString() + "',resident='" + cmb_styeType.Text + "',country='" + cmb_country.Text + "' where id=" + process_id;
					if (Program.dal.ExecuteCommandCustom("update tblPersonalInformation set thetype='" + cmb_type.Text + "',thename='" + txt_name.Text + "',mobile='" + txt_Tell.Text + "',phone='" + txt_phone.Text + "',fax='" + txt_fax.Text + "',address='" + txt_Address.Text + "',email='" + txt_Email.Text + "'" + text) != "0")
					{
						getNewValue();
						Program.dal.insertAll_intoHistory(rowsIndex, "تعديل", "معلومات شخصية", colName, cellsValue, cellsNewValues, DateTime.Now.ToString("M/d/yyyy", culturez), clsSettings.userID.ToString(), DateTime.Now.ToString());
						MessageBox.Show("تمت العملية بنجــــــاح", "تعديل معلومات شخصية", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						clear();
					}
				}
				else
				{
					MessageBox.Show("يجب تعبئة الحقول الفارغة", "خطأ في الاضافة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void insertNew()
		{
			try
			{
				if (txt_name.Text != "" && txt_cardID.Text != "" && cmb_cardtype.Text != "" && cmb_styeType.Text != "" && cmb_type.Text != "")
				{
					string text = ",'" + txt_cardID.Text + "','" + cmb_cardtype.Text + "','" + cmb_ProduceTarget.Text + "','" + dtp_product.Value.Date.ToString("M/d/yyyy") + "','" + cmb_nationality.Text + "','" + txt_identfy.Text + "','" + txt_notes.Text + "','" + clsSettings.userID + "','" + DateTime.Now.ToString() + "','" + cmb_styeType.Text + "','" + cmb_country.Text + "'";
					if (Program.dal.ExecuteCommandCustom("insert into tblPersonalInformation values('" + cmb_type.Text + "','" + txt_name.Text + "','" + txt_Tell.Text + "','" + txt_phone.Text + "','" + txt_fax.Text + "','" + txt_Address.Text + "','" + txt_Email.Text + "'" + text + ")") != "0")
					{
						MessageBox.Show("تمت العملية بنجاح");
						refresh();
					}
				}
				else
				{
					MessageBox.Show("يجب تعبئة الحقول الفارغة", "خطأ في الاضافة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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
				insertNew();
			}
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
		}

		public void refresh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				dgv_currency.DataSource = Requests.getData("select * from vewPersonalInformation order by id");
				dgv_currency.Columns[0].Visible = false;
				dgv_currency.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			clear();
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			refresh();
		}

		public void select()
		{
			try
			{
				if (x != 0)
				{
					int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
					if (dgv_currency.Rows.Count > 1 && cellCount > 0 && dgv_currency.CurrentRow.Index != dgv_currency.Rows.Count - 1)
					{
						x = 1;
						rowsIndex = dgv_currency.CurrentRow.Cells[0].Value.ToString();
						process_id = Convert.ToDouble(dgv_currency.CurrentRow.Cells[0].Value.ToString());
						cmb_type.Text = dgv_currency.CurrentRow.Cells[1].Value.ToString();
						txt_name.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
						txt_Tell.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
						txt_phone.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
						txt_fax.Text = dgv_currency.CurrentRow.Cells[5].Value.ToString();
						txt_Address.Text = dgv_currency.CurrentRow.Cells[6].Value.ToString();
						txt_Email.Text = dgv_currency.CurrentRow.Cells[7].Value.ToString();
						cmb_nationality.Text = dgv_currency.CurrentRow.Cells[8].Value.ToString();
						txt_notes.Text = dgv_currency.CurrentRow.Cells[9].Value.ToString();
						txt_cardID.Text = dgv_currency.CurrentRow.Cells[10].Value.ToString();
						cmb_cardtype.Text = dgv_currency.CurrentRow.Cells[11].Value.ToString();
						cmb_ProduceTarget.Text = dgv_currency.CurrentRow.Cells[12].Value.ToString();
						dtp_product.Value = events.DetectDateTimeFormat(dgv_currency.CurrentRow.Cells[13].Value, culturez);
						txt_identfy.Text = dgv_currency.CurrentRow.Cells[14].Value.ToString();
						cmb_styeType.Text = dgv_currency.CurrentRow.Cells[17].Value.ToString();
						cmb_country.Text = dgv_currency.CurrentRow.Cells[18].Value.ToString();
						btn_delete.Enabled = true;
						btn_update.Enabled = true;
					}
					else
					{
						clear();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void clear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			dgv_currency.ClearSelection();
			txt_name.Text = "";
			txt_Tell.Text = "";
			txt_phone.Text = "";
			txt_fax.Text = "";
			txt_Address.Text = "";
			txt_Email.Text = "";
			cmb_nationality.Text = "";
			txt_notes.Text = "";
			txt_cardID.Text = "";
			cmb_cardtype.Text = "";
			cmb_ProduceTarget.Text = "";
			txt_identfy.Text = "";
			cmb_styeType.Text = "";
			cmb_country.Text = "";
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			x = 1;
			select();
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

		private void btn_delete_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes && process_id != 0.0)
			{
				result = Program.dal.ExecuteCommandCustom("delete from tblPersonalInformation where id=" + process_id);
				getColumnsName();
				Program.dal.insertAll_intoHistory(dgv_currency.CurrentRow.Cells[0].Value.ToString(), "حذف", "المعلومات الشخصية", colName, cellsValue, cellsNewValues, DateTime.Now.ToString("M/d/yyyy", culturez), clsSettings.userID.ToString(), DateTime.Now.ToString());
				if (result != "-1" && result != "0")
				{
					MessageBox.Show("  تمت العملية بنجاح", "حذف ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					refresh();
				}
				else
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "المعلومات الشخصية", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}

		public void tooltipShow(object text)
		{
		}

		private void txt_amount_Enter(object sender, EventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			if (textBox.Text != "")
			{
				textBox.SelectAll();
			}
			textBox.BackColor = Color.LightGreen;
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
				return;
			}
			DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (process_id > 0.0)
			{
				if (dialogResult == DialogResult.Yes)
				{
					Edit();
				}
			}
			else
			{
				MessageBox.Show("لايمكن التعديل");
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

		private void cmb_show_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmb_show_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		private void frm_PersonalInfo_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void cmb_accounts_Enter(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			comboBox.BackColor = Color.LightGreen;
		}

		private void cmb_currency_Leave(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.White;
		}

		private void txt_amount_KeyPress(object sender, KeyPressEventArgs e)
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

		private void panel1_MouseEnter(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
			select();
		}

		private void frm_PersonalInfo_Shown(object sender, EventArgs e)
		{
			get_Details();
			dgv_currency.ClearSelection();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_PersonalInfo));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dtp_product = new System.Windows.Forms.DateTimePicker();
			this.txt_fax = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_phone = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_Tell = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_Address = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_identfy = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_name = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_cardID = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_ProduceTarget = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_cardtype = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.comboItem2 = new DevComponents.Editors.ComboItem();
			this.comboItem3 = new DevComponents.Editors.ComboItem();
			this.comboItem4 = new DevComponents.Editors.ComboItem();
			this.comboItem5 = new DevComponents.Editors.ComboItem();
			this.cmb_nationality = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.comboItem1 = new DevComponents.Editors.ComboItem();
			this.cmb_styeType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_country = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.comboItem6 = new DevComponents.Editors.ComboItem();
			this.comboItem7 = new DevComponents.Editors.ComboItem();
			this.comboItem8 = new DevComponents.Editors.ComboItem();
			this.comboItem9 = new DevComponents.Editors.ComboItem();
			this.comboItem10 = new DevComponents.Editors.ComboItem();
			this.btn_add = new System.Windows.Forms.Button();
			this.btn_update = new System.Windows.Forms.Button();
			this.cmb_type = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button2 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.label17 = new System.Windows.Forms.Label();
			this.label32 = new System.Windows.Forms.Label();
			this.label31 = new System.Windows.Forms.Label();
			this.label30 = new System.Windows.Forms.Label();
			this.label18 = new System.Windows.Forms.Label();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label19 = new System.Windows.Forms.Label();
			this.label20 = new System.Windows.Forms.Label();
			this.label25 = new System.Windows.Forms.Label();
			this.label28 = new System.Windows.Forms.Label();
			this.label26 = new System.Windows.Forms.Label();
			this.label21 = new System.Windows.Forms.Label();
			this.txt_Email = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.label22 = new System.Windows.Forms.Label();
			this.label23 = new System.Windows.Forms.Label();
			this.label29 = new System.Windows.Forms.Label();
			this.label24 = new System.Windows.Forms.Label();
			this.label27 = new System.Windows.Forms.Label();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.groupBox5 = new System.Windows.Forms.GroupBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox5.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.dtp_product.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.dtp_product.Location = new System.Drawing.Point(5, 43);
			this.dtp_product.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_product.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_product.Name = "dtp_product";
			this.dtp_product.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_product.Size = new System.Drawing.Size(142, 24);
			this.dtp_product.TabIndex = 17;
			this.dtp_product.ValueChanged += new System.EventHandler(dtp2_ValueChanged);
			this.txt_fax.Border.Class = "TextBoxBorder";
			this.txt_fax.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_fax.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_fax.FocusHighlightEnabled = true;
			this.txt_fax.Location = new System.Drawing.Point(272, 117);
			this.txt_fax.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_fax.Multiline = true;
			this.txt_fax.Name = "txt_fax";
			this.txt_fax.PreventEnterBeep = true;
			this.txt_fax.Size = new System.Drawing.Size(144, 26);
			this.txt_fax.TabIndex = 5;
			this.txt_fax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_fax.Leave += new System.EventHandler(text_leav);
			this.txt_phone.Border.Class = "TextBoxBorder";
			this.txt_phone.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_phone.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_phone.FocusHighlightEnabled = true;
			this.txt_phone.Location = new System.Drawing.Point(8, 86);
			this.txt_phone.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_phone.Multiline = true;
			this.txt_phone.Name = "txt_phone";
			this.txt_phone.PreventEnterBeep = true;
			this.txt_phone.Size = new System.Drawing.Size(162, 26);
			this.txt_phone.TabIndex = 4;
			this.txt_phone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_phone.Leave += new System.EventHandler(text_leav);
			this.txt_Tell.Border.Class = "TextBoxBorder";
			this.txt_Tell.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_Tell.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_Tell.FocusHighlightEnabled = true;
			this.txt_Tell.Location = new System.Drawing.Point(272, 86);
			this.txt_Tell.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_Tell.Multiline = true;
			this.txt_Tell.Name = "txt_Tell";
			this.txt_Tell.PreventEnterBeep = true;
			this.txt_Tell.Size = new System.Drawing.Size(144, 26);
			this.txt_Tell.TabIndex = 3;
			this.txt_Tell.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_Tell.Leave += new System.EventHandler(text_leav);
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_notes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_notes.FocusHighlightEnabled = true;
			this.txt_notes.Location = new System.Drawing.Point(5, 76);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_notes.Multiline = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Size = new System.Drawing.Size(911, 26);
			this.txt_notes.TabIndex = 18;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.txt_Address.Border.Class = "TextBoxBorder";
			this.txt_Address.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_Address.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_Address.FocusHighlightEnabled = true;
			this.txt_Address.Location = new System.Drawing.Point(5, 86);
			this.txt_Address.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_Address.Multiline = true;
			this.txt_Address.Name = "txt_Address";
			this.txt_Address.PreventEnterBeep = true;
			this.txt_Address.Size = new System.Drawing.Size(341, 26);
			this.txt_Address.TabIndex = 11;
			this.txt_Address.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_Address.Leave += new System.EventHandler(text_leav);
			this.txt_identfy.Border.Class = "TextBoxBorder";
			this.txt_identfy.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_identfy.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_identfy.FocusHighlightEnabled = true;
			this.txt_identfy.Location = new System.Drawing.Point(5, 117);
			this.txt_identfy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_identfy.Multiline = true;
			this.txt_identfy.Name = "txt_identfy";
			this.txt_identfy.PreventEnterBeep = true;
			this.txt_identfy.Size = new System.Drawing.Size(341, 26);
			this.txt_identfy.TabIndex = 12;
			this.txt_identfy.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_identfy.Leave += new System.EventHandler(text_leav);
			this.txt_name.Border.Class = "TextBoxBorder";
			this.txt_name.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_name.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_name.FocusHighlightEnabled = true;
			this.txt_name.Location = new System.Drawing.Point(8, 56);
			this.txt_name.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_name.Multiline = true;
			this.txt_name.Name = "txt_name";
			this.txt_name.PreventEnterBeep = true;
			this.txt_name.Size = new System.Drawing.Size(408, 26);
			this.txt_name.TabIndex = 2;
			this.txt_name.TextChanged += new System.EventHandler(txt_price_TextChanged);
			this.txt_name.Enter += new System.EventHandler(txt_price_Enter);
			this.txt_name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_name.Leave += new System.EventHandler(text_leav);
			this.txt_cardID.Border.Class = "TextBoxBorder";
			this.txt_cardID.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_cardID.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_cardID.FocusHighlightEnabled = true;
			this.txt_cardID.Location = new System.Drawing.Point(741, 43);
			this.txt_cardID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_cardID.Name = "txt_cardID";
			this.txt_cardID.PreventEnterBeep = true;
			this.txt_cardID.Size = new System.Drawing.Size(173, 24);
			this.txt_cardID.TabIndex = 14;
			this.txt_cardID.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_cardID.Leave += new System.EventHandler(text_leav);
			this.cmb_ProduceTarget.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_ProduceTarget.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_ProduceTarget.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_ProduceTarget.DisplayMember = "Text";
			this.cmb_ProduceTarget.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_ProduceTarget.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_ProduceTarget.FocusHighlightEnabled = true;
			this.cmb_ProduceTarget.FormattingEnabled = true;
			this.cmb_ProduceTarget.ItemHeight = 25;
			this.cmb_ProduceTarget.Location = new System.Drawing.Point(236, 43);
			this.cmb_ProduceTarget.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_ProduceTarget.Name = "cmb_ProduceTarget";
			this.cmb_ProduceTarget.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_ProduceTarget.Size = new System.Drawing.Size(163, 31);
			this.cmb_ProduceTarget.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_ProduceTarget.TabIndex = 16;
			this.cmb_ProduceTarget.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_ProduceTarget.Leave += new System.EventHandler(cmb_currency_Leave);
			this.cmb_cardtype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_cardtype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_cardtype.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_cardtype.DisplayMember = "Text";
			this.cmb_cardtype.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_cardtype.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_cardtype.FocusHighlightEnabled = true;
			this.cmb_cardtype.FormattingEnabled = true;
			this.cmb_cardtype.ItemHeight = 25;
			this.cmb_cardtype.Items.AddRange(new object[4] { this.comboItem2, this.comboItem3, this.comboItem4, this.comboItem5 });
			this.cmb_cardtype.Location = new System.Drawing.Point(499, 43);
			this.cmb_cardtype.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_cardtype.Name = "cmb_cardtype";
			this.cmb_cardtype.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_cardtype.Size = new System.Drawing.Size(172, 31);
			this.cmb_cardtype.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_cardtype.TabIndex = 15;
			this.cmb_cardtype.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_cardtype.Leave += new System.EventHandler(cmb_currency_Leave);
			this.comboItem2.Text = "شخصية";
			this.comboItem2.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem3.Text = "عسكرية";
			this.comboItem3.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem4.Text = "عائلية";
			this.comboItem4.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem5.Text = "جواز سفر";
			this.comboItem5.TextAlignment = System.Drawing.StringAlignment.Far;
			this.cmb_nationality.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_nationality.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_nationality.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_nationality.DisplayMember = "Text";
			this.cmb_nationality.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_nationality.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_nationality.FocusHighlightEnabled = true;
			this.cmb_nationality.FormattingEnabled = true;
			this.cmb_nationality.ItemHeight = 25;
			this.cmb_nationality.Items.AddRange(new object[1] { this.comboItem1 });
			this.cmb_nationality.Location = new System.Drawing.Point(199, 27);
			this.cmb_nationality.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_nationality.Name = "cmb_nationality";
			this.cmb_nationality.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_nationality.Size = new System.Drawing.Size(148, 31);
			this.cmb_nationality.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_nationality.TabIndex = 8;
			this.cmb_nationality.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_nationality.Leave += new System.EventHandler(cmb_currency_Leave);
			this.comboItem1.Text = "يمني";
			this.cmb_styeType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_styeType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_styeType.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_styeType.DisplayMember = "Text";
			this.cmb_styeType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_styeType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_styeType.FocusHighlightEnabled = true;
			this.cmb_styeType.FormattingEnabled = true;
			this.cmb_styeType.ItemHeight = 25;
			this.cmb_styeType.Location = new System.Drawing.Point(5, 56);
			this.cmb_styeType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_styeType.Name = "cmb_styeType";
			this.cmb_styeType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_styeType.Size = new System.Drawing.Size(342, 31);
			this.cmb_styeType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_styeType.TabIndex = 10;
			this.cmb_styeType.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_styeType.Leave += new System.EventHandler(cmb_currency_Leave);
			this.cmb_country.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_country.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_country.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_country.DisplayMember = "Text";
			this.cmb_country.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_country.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_country.FocusHighlightEnabled = true;
			this.cmb_country.FormattingEnabled = true;
			this.cmb_country.ItemHeight = 25;
			this.cmb_country.Items.AddRange(new object[5] { this.comboItem6, this.comboItem7, this.comboItem8, this.comboItem9, this.comboItem10 });
			this.cmb_country.Location = new System.Drawing.Point(5, 27);
			this.cmb_country.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_country.Name = "cmb_country";
			this.cmb_country.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_country.Size = new System.Drawing.Size(142, 31);
			this.cmb_country.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_country.TabIndex = 9;
			this.cmb_country.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_country.Leave += new System.EventHandler(cmb_currency_Leave);
			this.comboItem6.ImagePosition = System.Windows.Forms.HorizontalAlignment.Right;
			this.comboItem6.Text = "اليمن";
			this.comboItem6.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem7.Text = "الكويت";
			this.comboItem7.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem8.Text = "السعودية";
			this.comboItem8.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem9.Text = "الامارات";
			this.comboItem9.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem10.Text = "العراق";
			this.comboItem10.TextAlignment = System.Drawing.StringAlignment.Far;
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(868, 17);
			this.btn_add.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(107, 39);
			this.btn_add.TabIndex = 20;
			this.btn_add.Text = "اضــــافة";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(753, 17);
			this.btn_update.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(112, 39);
			this.btn_update.TabIndex = 21;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.cmb_type.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_type.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_type.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_type.DisplayMember = "Text";
			this.cmb_type.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_type.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_type.FocusHighlightEnabled = true;
			this.cmb_type.FormattingEnabled = true;
			this.cmb_type.ItemHeight = 25;
			this.cmb_type.Location = new System.Drawing.Point(241, 27);
			this.cmb_type.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_type.Name = "cmb_type";
			this.cmb_type.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_type.Size = new System.Drawing.Size(176, 31);
			this.cmb_type.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_type.TabIndex = 1;
			this.cmb_type.SelectedIndexChanged += new System.EventHandler(cmb_currency_SelectedIndexChanged);
			this.cmb_type.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_type.Leave += new System.EventHandler(cmb_currency_Leave);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Zoom;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(436, 17);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(98, 39);
			this.button2.TabIndex = 24;
			this.button2.Text = "بحــــث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(-1, 17);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(175, 39);
			this.button5.TabIndex = 28;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(640, 17);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(110, 39);
			this.btn_delete.TabIndex = 22;
			this.btn_delete.Text = "حـــــــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.button3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button3.Image = Station_System.Properties.Resources.Print1;
			this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button3.Location = new System.Drawing.Point(319, 17);
			this.button3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(114, 39);
			this.button3.TabIndex = 25;
			this.button3.Text = "طباعة الكل";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click);
			this.button4.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button4.Image = (System.Drawing.Image)resources.GetObject("button4.Image");
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(177, 17);
			this.button4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(139, 39);
			this.button4.TabIndex = 26;
			this.button4.Text = "طباعة المحدد";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(537, 17);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 39);
			this.button1.TabIndex = 23;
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
			this.dgv_currency.Location = new System.Drawing.Point(3, 435);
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
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_currency.Size = new System.Drawing.Size(1490, 174);
			this.dgv_currency.TabIndex = 212;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.SelectionChanged += new System.EventHandler(dgv_currency_SelectionChanged);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowBalloonOnFocus = true;
			this.groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox4.Controls.Add(this.groupBox2);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.groupBox1);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Controls.Add(this.groupBox5);
			this.groupBox4.Location = new System.Drawing.Point(242, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(1013, 425);
			this.groupBox4.TabIndex = 260;
			this.groupBox4.TabStop = false;
			this.groupBox2.Controls.Add(this.dtp_product);
			this.groupBox2.Controls.Add(this.label17);
			this.groupBox2.Controls.Add(this.txt_notes);
			this.groupBox2.Controls.Add(this.label32);
			this.groupBox2.Controls.Add(this.label31);
			this.groupBox2.Controls.Add(this.label30);
			this.groupBox2.Controls.Add(this.label18);
			this.groupBox2.Controls.Add(this.cmb_cardtype);
			this.groupBox2.Controls.Add(this.txt_cardID);
			this.groupBox2.Controls.Add(this.cmb_ProduceTarget);
			this.groupBox2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox2.Location = new System.Drawing.Point(12, 225);
			this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Size = new System.Drawing.Size(985, 123);
			this.groupBox2.TabIndex = 13;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "الهـــــــــوية الشخصية";
			this.label17.AutoSize = true;
			this.label17.ForeColor = System.Drawing.Color.Black;
			this.label17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label17.Location = new System.Drawing.Point(917, 45);
			this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(66, 17);
			this.label17.TabIndex = 22;
			this.label17.Text = "رقم الهوية";
			this.label32.AutoSize = true;
			this.label32.ForeColor = System.Drawing.Color.Black;
			this.label32.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label32.Location = new System.Drawing.Point(917, 81);
			this.label32.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label32.Name = "label32";
			this.label32.Size = new System.Drawing.Size(59, 17);
			this.label32.TabIndex = 23;
			this.label32.Text = "ملاحظات";
			this.label31.AutoSize = true;
			this.label31.ForeColor = System.Drawing.Color.Black;
			this.label31.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label31.Location = new System.Drawing.Point(151, 46);
			this.label31.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label31.Name = "label31";
			this.label31.Size = new System.Drawing.Size(78, 17);
			this.label31.TabIndex = 23;
			this.label31.Text = "تاريخ الاصدار";
			this.label30.AutoSize = true;
			this.label30.ForeColor = System.Drawing.Color.Black;
			this.label30.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label30.Location = new System.Drawing.Point(402, 45);
			this.label30.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label30.Name = "label30";
			this.label30.Size = new System.Drawing.Size(76, 17);
			this.label30.TabIndex = 23;
			this.label30.Text = "جهة الاصدار";
			this.label18.AutoSize = true;
			this.label18.ForeColor = System.Drawing.Color.Black;
			this.label18.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label18.Location = new System.Drawing.Point(674, 45);
			this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(63, 17);
			this.label18.TabIndex = 23;
			this.label18.Text = "نوع الهوية";
			this.groupBox3.Controls.Add(this.label19);
			this.groupBox3.Controls.Add(this.txt_fax);
			this.groupBox3.Controls.Add(this.label20);
			this.groupBox3.Controls.Add(this.txt_phone);
			this.groupBox3.Controls.Add(this.label25);
			this.groupBox3.Controls.Add(this.label28);
			this.groupBox3.Controls.Add(this.label26);
			this.groupBox3.Controls.Add(this.label21);
			this.groupBox3.Controls.Add(this.cmb_type);
			this.groupBox3.Controls.Add(this.txt_Tell);
			this.groupBox3.Controls.Add(this.txt_Email);
			this.groupBox3.Controls.Add(this.txt_name);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(512, 66);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(485, 152);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "البيانات الشخصية";
			this.label19.AutoSize = true;
			this.label19.ForeColor = System.Drawing.Color.Black;
			this.label19.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label19.Location = new System.Drawing.Point(418, 29);
			this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(34, 17);
			this.label19.TabIndex = 16;
			this.label19.Text = "النوع";
			this.label20.AutoSize = true;
			this.label20.ForeColor = System.Drawing.Color.Black;
			this.label20.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label20.Location = new System.Drawing.Point(419, 62);
			this.label20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(44, 17);
			this.label20.TabIndex = 17;
			this.label20.Text = "الاسم";
			this.label25.AutoSize = true;
			this.label25.ForeColor = System.Drawing.Color.Black;
			this.label25.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label25.Location = new System.Drawing.Point(173, 91);
			this.label25.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label25.Name = "label25";
			this.label25.Size = new System.Drawing.Size(66, 17);
			this.label25.TabIndex = 18;
			this.label25.Text = "هاتـــــــف";
			this.label28.AutoSize = true;
			this.label28.ForeColor = System.Drawing.Color.Black;
			this.label28.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label28.Location = new System.Drawing.Point(173, 120);
			this.label28.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label28.Name = "label28";
			this.label28.Size = new System.Drawing.Size(100, 17);
			this.label28.TabIndex = 18;
			this.label28.Text = "البريد الالكتروني";
			this.label26.AutoSize = true;
			this.label26.ForeColor = System.Drawing.Color.Black;
			this.label26.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label26.Location = new System.Drawing.Point(421, 120);
			this.label26.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label26.Name = "label26";
			this.label26.Size = new System.Drawing.Size(43, 17);
			this.label26.TabIndex = 18;
			this.label26.Text = "فاكس";
			this.label21.AutoSize = true;
			this.label21.ForeColor = System.Drawing.Color.Black;
			this.label21.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label21.Location = new System.Drawing.Point(419, 93);
			this.label21.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label21.Name = "label21";
			this.label21.Size = new System.Drawing.Size(36, 17);
			this.label21.TabIndex = 18;
			this.label21.Text = "سيار";
			this.txt_Email.Border.Class = "TextBoxBorder";
			this.txt_Email.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_Email.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_Email.FocusHighlightEnabled = true;
			this.txt_Email.Location = new System.Drawing.Point(8, 117);
			this.txt_Email.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_Email.Multiline = true;
			this.txt_Email.Name = "txt_Email";
			this.txt_Email.PreventEnterBeep = true;
			this.txt_Email.Size = new System.Drawing.Size(162, 26);
			this.txt_Email.TabIndex = 6;
			this.groupBox1.Controls.Add(this.label22);
			this.groupBox1.Controls.Add(this.label23);
			this.groupBox1.Controls.Add(this.label29);
			this.groupBox1.Controls.Add(this.label24);
			this.groupBox1.Controls.Add(this.cmb_country);
			this.groupBox1.Controls.Add(this.txt_identfy);
			this.groupBox1.Controls.Add(this.txt_Address);
			this.groupBox1.Controls.Add(this.label27);
			this.groupBox1.Controls.Add(this.cmb_styeType);
			this.groupBox1.Controls.Add(this.cmb_nationality);
			this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox1.Location = new System.Drawing.Point(12, 70);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(429, 152);
			this.groupBox1.TabIndex = 7;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "الجنسية والاقامة";
			this.label22.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label22.AutoSize = true;
			this.label22.ForeColor = System.Drawing.Color.Black;
			this.label22.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label22.Location = new System.Drawing.Point(152, 32);
			this.label22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label22.Name = "label22";
			this.label22.Size = new System.Drawing.Size(33, 17);
			this.label22.TabIndex = 19;
			this.label22.Text = "البلد";
			this.label23.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label23.AutoSize = true;
			this.label23.ForeColor = System.Drawing.Color.Black;
			this.label23.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label23.Location = new System.Drawing.Point(351, 64);
			this.label23.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label23.Name = "label23";
			this.label23.Size = new System.Drawing.Size(67, 17);
			this.label23.TabIndex = 20;
			this.label23.Text = "نوع الاقامة";
			this.label29.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label29.AutoSize = true;
			this.label29.ForeColor = System.Drawing.Color.Black;
			this.label29.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label29.Location = new System.Drawing.Point(351, 120);
			this.label29.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label29.Name = "label29";
			this.label29.Size = new System.Drawing.Size(49, 17);
			this.label29.TabIndex = 21;
			this.label29.Text = "المعرف";
			this.label24.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label24.AutoSize = true;
			this.label24.ForeColor = System.Drawing.Color.Black;
			this.label24.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label24.Location = new System.Drawing.Point(351, 93);
			this.label24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label24.Name = "label24";
			this.label24.Size = new System.Drawing.Size(45, 17);
			this.label24.TabIndex = 21;
			this.label24.Text = "العنوان";
			this.label27.AutoSize = true;
			this.label27.ForeColor = System.Drawing.Color.Black;
			this.label27.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label27.Location = new System.Drawing.Point(351, 31);
			this.label27.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label27.Name = "label27";
			this.label27.Size = new System.Drawing.Size(58, 17);
			this.label27.TabIndex = 18;
			this.label27.Text = "الجنسية";
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(1009, 34);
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
			this.panelEx2.Text = "المعلومات الشخصية";
			this.groupBox5.Controls.Add(this.button4);
			this.groupBox5.Controls.Add(this.button1);
			this.groupBox5.Controls.Add(this.button3);
			this.groupBox5.Controls.Add(this.btn_delete);
			this.groupBox5.Controls.Add(this.button5);
			this.groupBox5.Controls.Add(this.button2);
			this.groupBox5.Controls.Add(this.btn_update);
			this.groupBox5.Controls.Add(this.btn_add);
			this.groupBox5.Location = new System.Drawing.Point(12, 353);
			this.groupBox5.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox5.Size = new System.Drawing.Size(985, 62);
			this.groupBox5.TabIndex = 19;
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 613);
			this.tableLayoutPanel1.TabIndex = 261;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1496, 613);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_PersonalInfo";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "معلومات شخصية";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_PersonalInfo_FormClosing);
			base.Load += new System.EventHandler(frm_PersonalInfo_Load);
			base.Shown += new System.EventHandler(frm_PersonalInfo_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox5.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			ConfigureResponsiveFields();
			base.ResumeLayout(false);
		}

		private void ConfigureResponsiveFields()
		{
			var location = CreatePersonalFieldTable("personalLocationFields", 5);
			groupBox1.Controls.Clear();
			AddIdentityField(location, cmb_country, label22, 0, 0);
			AddIdentityField(location, cmb_nationality, label27, 0, 1);
			AddIdentityField(location, cmb_styeType, label23, 0, 2);
			AddIdentityField(location, txt_Address, label24, 0, 3);
			AddIdentityField(location, txt_identfy, label29, 0, 4);
			groupBox1.Controls.Add(location);

			var contact = CreatePersonalFieldTable("personalContactFields", 6);
			groupBox3.Controls.Clear();
			AddIdentityField(contact, cmb_type, label19, 0, 0);
			AddIdentityField(contact, txt_name, label20, 0, 1);
			AddIdentityField(contact, txt_phone, label25, 0, 2);
			AddIdentityField(contact, txt_Tell, label21, 0, 3);
			AddIdentityField(contact, txt_Email, label28, 0, 4);
			AddIdentityField(contact, txt_fax, label26, 0, 5);
			groupBox3.Controls.Add(contact);

			var identity = new TableLayoutPanel
			{
				Name = "personalIdentityFields", Tag = "PetroX.MenuFields", Dock = DockStyle.Top,
				ColumnCount = 4, RowCount = 3, Margin = System.Windows.Forms.Padding.Empty, Padding = System.Windows.Forms.Padding.Empty,
				RightToLeft = RightToLeft.No
			};
			foreach (float width in new[] { 42f, 8f, 42f, 8f }) identity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
			for (int row = 0; row < 3; row++) identity.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			groupBox2.Controls.Clear();
			AddIdentityField(identity, dtp_product, label31, 0, 0);
			AddIdentityField(identity, txt_cardID, label17, 2, 0);
			AddIdentityField(identity, cmb_ProduceTarget, label30, 0, 1);
			AddIdentityField(identity, cmb_cardtype, label18, 2, 1);
			AddIdentityField(identity, txt_notes, label32, 0, 2);
			identity.SetColumnSpan(txt_notes, 3);
			identity.SetColumn(label32, 3);
			groupBox2.Controls.Add(identity);

			var actions = new PetroXMenuLayout.MenuActionFlowPanel
			{
				Name = "personalActions", Dock = DockStyle.Top, AutoSize = true,
				AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true,
				FlowDirection = FlowDirection.LeftToRight, Margin = System.Windows.Forms.Padding.Empty, Padding = System.Windows.Forms.Padding.Empty
			};
			foreach (Control button in groupBox5.Controls.Cast<Control>().OrderBy(button => button.Left).ToArray())
			{
				groupBox5.Controls.Remove(button); button.Dock = DockStyle.None;
				button.Anchor = AnchorStyles.Top | AnchorStyles.Left; actions.Controls.Add(button);
			}
			groupBox5.Controls.Add(actions);

			var header = tableLayoutPanel1;
			header.Controls.Clear();
			header.ColumnCount = 2; header.RowCount = 4;
			header.ColumnStyles.Clear(); header.RowStyles.Clear();
			header.Margin = System.Windows.Forms.Padding.Empty; header.Padding = System.Windows.Forms.Padding.Empty;
			header.RightToLeft = RightToLeft.No;
			header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
			header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
			for (int row = 0; row < 4; row++) header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			groupBox4.Controls.Clear();
			header.Controls.Add(panelEx2, 0, 0); header.SetColumnSpan(panelEx2, 2);
			header.Controls.Add(groupBox1, 0, 1); header.Controls.Add(groupBox3, 1, 1);
			header.Controls.Add(groupBox2, 0, 2); header.SetColumnSpan(groupBox2, 2);
			header.Controls.Add(groupBox5, 0, 3); header.SetColumnSpan(groupBox5, 2);
			panelEx2.Dock = DockStyle.Top;
			foreach (GroupBox group in new[] { groupBox1, groupBox2, groupBox3, groupBox5 })
			{
				group.Dock = DockStyle.Top; group.AutoSize = true; group.AutoSizeMode = AutoSizeMode.GrowAndShrink;
				group.MinimumSize = Size.Empty; group.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			}
			PetroXMenuLayout.Install(this, header, dgv_currency, 1120);
		}

		private static TableLayoutPanel CreatePersonalFieldTable(string name, int rows)
		{
			var table = new TableLayoutPanel
			{
				Name = name, Tag = "PetroX.MenuFields", Dock = DockStyle.Top,
				ColumnCount = 2, RowCount = rows, Margin = System.Windows.Forms.Padding.Empty,
				Padding = System.Windows.Forms.Padding.Empty, RightToLeft = RightToLeft.No
			};
			table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80));
			table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
			for (int row = 0; row < rows; row++) table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			return table;
		}

		private static void AddIdentityField(TableLayoutPanel table, Control input, Label caption, int column, int row)
		{
			input.Dock = DockStyle.Top; input.Margin = new System.Windows.Forms.Padding(1);
			caption.Dock = DockStyle.Fill; caption.AutoSize = false; caption.Margin = new System.Windows.Forms.Padding(1);
			table.Controls.Add(input, column, row); table.Controls.Add(caption, column + 1, row);
		}
	}
}
