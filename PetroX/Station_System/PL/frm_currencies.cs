using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_currencies : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private string curr_id;

		private static frm_currencies frms;

		private Cls_Permissions per = new Cls_Permissions();

		private string currency_id;

		private string result;

		private IContainer components;

		private Button button5;

		private Button button1;

		private Button btn_delete;

		private Button btn_update;

		private Button btn_add;

		private TextBox txt_c_english_symble;

		private Label label3;

		private TextBox txt_c_name;

		private TextBox txt_c_mac_price;

		private TextBox txt_c_bay_sell;

		private TextBox txt_c_sell_price;

		private TextBox txt_c_min_price;

		private TextBox txt_c_max_price;

		private TextBox txt_c_arabic_symble;

		private Label label13;

		private Label label12;

		private Label label11;

		private Label label10;

		private Label label9;

		private Label label8;

		private Label label7;

		private DataGridView dgv_currency;

		private BalloonTip ballon;

		private GroupBox groupBox1;

		private GroupBox groupBox3;

		private GroupBox groupBox2;

		private GroupBox groupBox4;

		private PanelEx panelEx2;

		private GroupBox groupBox5;

		private TableLayoutPanel tableLayoutPanel1;

		public static frm_currencies get_currencies
		{
			get
			{
				if (frms == null)
				{
					frms = new frm_currencies();
					frms.FormClosed += frm_formclosed;
				}
				return frms;
			}
		}

		private static void frm_formclosed(object sender, FormClosedEventArgs e)
		{
			frms = null;
		}

		public frm_currencies()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, get_info, dgv_currency);
			layoutSettings.checkTableLay(this);
			InitializeForOpening(() => { if (frms == null) frms = this; });
		}

		private void maskedTextBoxAdv7_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
		{
		}

		private void maskedTextBoxAdv6_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
		{
		}

		private void maskedTextBoxAdv5_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
		{
		}

		private void maskedTextBoxAdv4_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
		{
		}

		private void maskedTextBoxAdv3_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
		{
		}

		private void maskedTextBoxAdv2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
		{
		}

		private void maskedTextBoxAdv1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
		{
		}

		private void panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		private void frm_currencies_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
		}

		public void get_info()
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = bl.get_currences("sp_get_currency", "null");
				if (dataTable.Rows.Count > 0) currency_id = dataTable.Rows[dataTable.Rows.Count - 1][0].ToString();
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					for (int j = 2; j < 7; j++)
					{
						double a = Convert.ToDouble(dataTable.Rows[i][j].ToString());
						dataTable.Rows[i][j] = Math.Round(a);
					}
				}
				using (dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true))
					dgv_currency.DataSource = Requests.getData(@"SELECT c.ID, c.CurrencyName AS [اسم العملة], c.ExchangePrice AS [سعر التحويل],
    c.BuyPrice AS [سعر الشراء], c.SellPrice AS [سعر البيع], c.MinPrice AS [أدنى سعر], c.MaxPrice AS [أعلى سعر],
    c.ArabicCode AS [الرمز العربي], c.EnglishCode AS [الرمز الأجنبي], editor.UserName AS المستخدم,
    CONVERT(varchar(10), c.EnterTime, 111) AS [وقت الإدخال]
FROM dbo.tblCurrencies AS c LEFT JOIN dbo.tblUsers AS editor ON c.UserID = editor.ID");
				dgv_currency.EnableHeadersVisualStyles = false;
				dgv_currency.Columns[0].Visible = false;
				dgv_currency.ClearSelection();
			}
			catch
			{
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			get_info();
			clear();
			txt_c_name.ReadOnly = false;
			dataAcess.Presentation.NativeInputState.Focus(txt_c_name);
		}

		public void select_dgv_currency()
		{
			try
			{
				if (Convert.ToInt32(dgv_currency.CurrentRow.Cells[0].Value.ToString()) > 5)
				{
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
					txt_c_name.ReadOnly = false;
				}
				else
				{
					btn_delete.Enabled = false;
					btn_update.Enabled = true;
					txt_c_name.ReadOnly = true;
				}
				txt_c_name.Text = dgv_currency.CurrentRow.Cells[1].Value.ToString();
				txt_c_mac_price.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
				txt_c_bay_sell.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
				txt_c_sell_price.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
				txt_c_min_price.Text = dgv_currency.CurrentRow.Cells[5].Value.ToString();
				txt_c_max_price.Text = dgv_currency.CurrentRow.Cells[6].Value.ToString();
				txt_c_arabic_symble.Text = dgv_currency.CurrentRow.Cells[7].Value.ToString();
				txt_c_english_symble.Text = dgv_currency.CurrentRow.Cells[8].Value.ToString();
				curr_id = dgv_currency.CurrentRow.Cells[0].Value.ToString();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void clear()
		{
			txt_c_mac_price.Text = "";
			txt_c_max_price.Text = "";
			txt_c_min_price.Text = "";
			txt_c_name.Text = "";
			txt_c_sell_price.Text = "";
			txt_c_arabic_symble.Text = "";
			txt_c_bay_sell.Text = "";
			txt_c_english_symble.Text = "";
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			try
			{
				if (txt_c_name.Text != "" && txt_c_mac_price.Text != "" && txt_c_min_price.Text != "" && txt_c_max_price.Text != "" && txt_c_sell_price.Text != "" && txt_c_bay_sell.Text != "")
				{
					if (Convert.ToDouble(txt_c_mac_price.Text) >= Convert.ToDouble(txt_c_min_price.Text) && Convert.ToDouble(txt_c_mac_price.Text) <= Convert.ToDouble(txt_c_max_price.Text))
					{
						string[] array = new string[11]
						{
							(Convert.ToDouble(4) + 1.0).ToString(),
							txt_c_name.Text,
							txt_c_mac_price.Text,
							txt_c_bay_sell.Text,
							txt_c_sell_price.Text,
							txt_c_min_price.Text,
							txt_c_max_price.Text,
							txt_c_arabic_symble.Text,
							txt_c_english_symble.Text,
							null,
							BusinessDate.SqlTimestamp(DateTime.Now)
						};
						array[9] = clsSettings.userID.ToString();
						if (bl.add_new_currency(array, "sp_AddNewCurrency") == "1")
						{
							MessageBox.Show("  تمت العملية بنجاح", "اضافة عملة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							get_info();
							clear();
							dataAcess.Presentation.NativeInputState.Focus(txt_c_name);
						}
						else
						{
							MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "اضافة عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
					else
					{
						MessageBox.Show("يجب ان يكون سعر التحويل في المدى بين اعلى سعر وادنى سعر", "اضافة عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
				else
				{
					MessageBox.Show("يجب تعبئة كافة الحقول", "اضافة عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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
				return;
			}
			DialogResult dialogResult = MessageBox.Show("سيتم حذف العملة نهائيا\u064b\n هل انت متأكد؟", "حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dgv_currency.CurrentRow.Cells[0].Value.ToString() == null)
			{
				MessageBox.Show("يجب   اختيار عملة اولا\u064b", "حذف عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (dialogResult == DialogResult.Yes)
			{
				result = bl.deleted(dgv_currency.CurrentRow.Cells[0].Value.ToString(), "currency");
				if (result == "1")
				{
					MessageBox.Show("  تمت العملية بنجاح", "حذف عملة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					get_info();
					clear();
					dataAcess.Presentation.NativeInputState.Focus(txt_c_name);
				}
				else
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "حذف عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			DialogResult dialogResult = MessageBox.Show("سيتم تعديل بيانات العملة \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dgv_currency.CurrentRow.Cells[0].Value.ToString() == null)
			{
				MessageBox.Show("يجب   اختيار عملة اولا\u064b", "تعديل عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			curr_id = dgv_currency.CurrentRow.Cells[0].Value.ToString();
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			if (!(txt_c_name.Text != "") || !(txt_c_mac_price.Text != "") || !(txt_c_min_price.Text != "") || !(txt_c_max_price.Text != "") || !(txt_c_sell_price.Text != "") || !(txt_c_bay_sell.Text != ""))
			{
				MessageBox.Show("يجب تعبئة كافة الحقول", "اضافة عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (Convert.ToDouble(txt_c_mac_price.Text) < Convert.ToDouble(txt_c_min_price.Text) || Convert.ToDouble(txt_c_mac_price.Text) > Convert.ToDouble(txt_c_max_price.Text))
			{
				MessageBox.Show("يجب ان يكون سعر التحويل في المدى بين اعلى سعر وادنى سعر", "اضافة عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(txt_c_mac_price);
				return;
			}
			string[] array = new string[11]
			{
				curr_id,
				txt_c_name.Text,
				txt_c_mac_price.Text,
				txt_c_bay_sell.Text,
				txt_c_sell_price.Text,
				txt_c_min_price.Text,
				txt_c_max_price.Text,
				txt_c_arabic_symble.Text,
				txt_c_english_symble.Text,
				null,
				BusinessDate.SqlTimestamp(DateTime.Now)
			};
			array[9] = clsSettings.userID.ToString();
			result = bl.add_new_currency(array, "sp_edite_currency");
			if (result != "0" && result != "-1")
			{
				MessageBox.Show("تمت العملية بنجاح", "تعديل عملة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				get_info();
				clear();
				dataAcess.Presentation.NativeInputState.Focus(txt_c_name);
			}
			else
			{
				MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			select_dgv_currency();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			MessageBox.Show(result, "تعديل عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}

		private void txt_c_name_Enter(object sender, EventArgs e)
		{
			try
			{
				TextBox textBox = (TextBox)sender;
				if (textBox.Text != "")
				{
					textBox.Select();
					textBox.SelectAll();
				}
				textBox.BackColor = Color.SpringGreen;
			}
			catch
			{
			}
		}

		private void frm_currencies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
			select_dgv_currency();
		}

		private void dgv_currency_CellClick_1(object sender, DataGridViewCellEventArgs e)
		{
			select_dgv_currency();
		}

		private void frm_currencies_Shown(object sender, EventArgs e)
		{
			get_info();
		}

		private void txt_c_mac_price_KeyPress(object sender, KeyPressEventArgs e)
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

		private void label7_Click(object sender, EventArgs e)
		{
		}

		private void label3_Click(object sender, EventArgs e)
		{
		}

		private void groupBox3_Enter(object sender, EventArgs e)
		{
		}

		private void groupBox2_Enter(object sender, EventArgs e)
		{
		}

		private void label13_Click(object sender, EventArgs e)
		{
		}

		private void txt_c_name_Leave(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
		}

		private void groupBox4_Enter(object sender, EventArgs e)
		{
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_currencies));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.txt_c_name = new System.Windows.Forms.TextBox();
			this.label13 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.txt_c_arabic_symble = new System.Windows.Forms.TextBox();
			this.txt_c_english_symble = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.txt_c_sell_price = new System.Windows.Forms.TextBox();
			this.txt_c_bay_sell = new System.Windows.Forms.TextBox();
			this.label11 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.txt_c_mac_price = new System.Windows.Forms.TextBox();
			this.label12 = new System.Windows.Forms.Label();
			this.txt_c_min_price = new System.Windows.Forms.TextBox();
			this.label9 = new System.Windows.Forms.Label();
			this.txt_c_max_price = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.button5 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.btn_update = new System.Windows.Forms.Button();
			this.btn_add = new System.Windows.Forms.Button();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.groupBox5 = new System.Windows.Forms.GroupBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox3.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox4.SuspendLayout();
			this.groupBox5.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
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
			this.dgv_currency.RowHeadersVisible = false;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick_1);
			this.dgv_currency.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellContentClick);
			this.dgv_currency.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick_1);
			this.groupBox3.Controls.Add(this.txt_c_name);
			this.groupBox3.Controls.Add(this.label13);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.txt_c_arabic_symble);
			this.groupBox3.Controls.Add(this.txt_c_english_symble);
			this.groupBox3.Controls.Add(this.label3);
			resources.ApplyResources(this.groupBox3, "groupBox3");
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.TabStop = false;
			this.groupBox3.Enter += new System.EventHandler(groupBox3_Enter);
			resources.ApplyResources(this.txt_c_name, "txt_c_name");
			this.txt_c_name.Name = "txt_c_name";
			this.txt_c_name.Enter += new System.EventHandler(txt_c_name_Enter);
			this.txt_c_name.Leave += new System.EventHandler(txt_c_name_Leave);
			resources.ApplyResources(this.label13, "label13");
			this.label13.ForeColor = System.Drawing.Color.Black;
			this.label13.Name = "label13";
			this.label13.Click += new System.EventHandler(label13_Click);
			resources.ApplyResources(this.label7, "label7");
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.Name = "label7";
			this.label7.Click += new System.EventHandler(label7_Click);
			resources.ApplyResources(this.txt_c_arabic_symble, "txt_c_arabic_symble");
			this.txt_c_arabic_symble.Name = "txt_c_arabic_symble";
			this.txt_c_arabic_symble.TabStop = false;
			this.txt_c_arabic_symble.Enter += new System.EventHandler(txt_c_name_Enter);
			this.txt_c_arabic_symble.Leave += new System.EventHandler(txt_c_name_Leave);
			resources.ApplyResources(this.txt_c_english_symble, "txt_c_english_symble");
			this.txt_c_english_symble.Name = "txt_c_english_symble";
			this.txt_c_english_symble.TabStop = false;
			this.txt_c_english_symble.Enter += new System.EventHandler(txt_c_name_Enter);
			this.txt_c_english_symble.Leave += new System.EventHandler(txt_c_name_Leave);
			resources.ApplyResources(this.label3, "label3");
			this.label3.ForeColor = System.Drawing.Color.Black;
			this.label3.Name = "label3";
			this.label3.Click += new System.EventHandler(label3_Click);
			this.groupBox2.Controls.Add(this.txt_c_sell_price);
			this.groupBox2.Controls.Add(this.txt_c_bay_sell);
			this.groupBox2.Controls.Add(this.label11);
			this.groupBox2.Controls.Add(this.label10);
			resources.ApplyResources(this.groupBox2, "groupBox2");
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.TabStop = false;
			this.groupBox2.Enter += new System.EventHandler(groupBox2_Enter);
			resources.ApplyResources(this.txt_c_sell_price, "txt_c_sell_price");
			this.txt_c_sell_price.Name = "txt_c_sell_price";
			this.txt_c_sell_price.Enter += new System.EventHandler(txt_c_name_Enter);
			this.txt_c_sell_price.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_c_mac_price_KeyPress);
			this.txt_c_sell_price.Leave += new System.EventHandler(txt_c_name_Leave);
			resources.ApplyResources(this.txt_c_bay_sell, "txt_c_bay_sell");
			this.txt_c_bay_sell.Name = "txt_c_bay_sell";
			this.txt_c_bay_sell.Enter += new System.EventHandler(txt_c_name_Enter);
			this.txt_c_bay_sell.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_c_mac_price_KeyPress);
			this.txt_c_bay_sell.Leave += new System.EventHandler(txt_c_name_Leave);
			resources.ApplyResources(this.label11, "label11");
			this.label11.ForeColor = System.Drawing.Color.Black;
			this.label11.Name = "label11";
			resources.ApplyResources(this.label10, "label10");
			this.label10.ForeColor = System.Drawing.Color.Black;
			this.label10.Name = "label10";
			this.groupBox1.Controls.Add(this.txt_c_mac_price);
			this.groupBox1.Controls.Add(this.label12);
			this.groupBox1.Controls.Add(this.txt_c_min_price);
			this.groupBox1.Controls.Add(this.label9);
			this.groupBox1.Controls.Add(this.txt_c_max_price);
			this.groupBox1.Controls.Add(this.label8);
			resources.ApplyResources(this.groupBox1, "groupBox1");
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.TabStop = false;
			resources.ApplyResources(this.txt_c_mac_price, "txt_c_mac_price");
			this.txt_c_mac_price.Name = "txt_c_mac_price";
			this.txt_c_mac_price.Enter += new System.EventHandler(txt_c_name_Enter);
			this.txt_c_mac_price.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_c_mac_price_KeyPress);
			this.txt_c_mac_price.Leave += new System.EventHandler(txt_c_name_Leave);
			resources.ApplyResources(this.label12, "label12");
			this.label12.ForeColor = System.Drawing.Color.Black;
			this.label12.Name = "label12";
			resources.ApplyResources(this.txt_c_min_price, "txt_c_min_price");
			this.txt_c_min_price.Name = "txt_c_min_price";
			this.txt_c_min_price.Enter += new System.EventHandler(txt_c_name_Enter);
			this.txt_c_min_price.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_c_mac_price_KeyPress);
			this.txt_c_min_price.Leave += new System.EventHandler(txt_c_name_Leave);
			resources.ApplyResources(this.label9, "label9");
			this.label9.ForeColor = System.Drawing.Color.Black;
			this.label9.Name = "label9";
			resources.ApplyResources(this.txt_c_max_price, "txt_c_max_price");
			this.txt_c_max_price.Name = "txt_c_max_price";
			this.txt_c_max_price.Enter += new System.EventHandler(txt_c_name_Enter);
			this.txt_c_max_price.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_c_mac_price_KeyPress);
			this.txt_c_max_price.Leave += new System.EventHandler(txt_c_name_Leave);
			resources.ApplyResources(this.label8, "label8");
			this.label8.ForeColor = System.Drawing.Color.Black;
			this.label8.Name = "label8";
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			resources.ApplyResources(this.button5, "button5");
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.Name = "button5";
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			resources.ApplyResources(this.button1, "button1");
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.Name = "button1";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			resources.ApplyResources(this.btn_delete, "btn_delete");
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			resources.ApplyResources(this.btn_update, "btn_update");
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.Name = "btn_update";
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			resources.ApplyResources(this.btn_add, "btn_add");
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.Name = "btn_add";
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowBalloonOnFocus = true;
			resources.ApplyResources(this.groupBox4, "groupBox4");
			this.groupBox4.Controls.Add(this.groupBox2);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.groupBox1);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Controls.Add(this.groupBox5);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.TabStop = false;
			this.groupBox4.Enter += new System.EventHandler(groupBox4_Enter);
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
			this.groupBox5.Controls.Add(this.button5);
			this.groupBox5.Controls.Add(this.btn_delete);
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
			base.Name = "frm_currencies";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_currencies_FormClosing);
			base.Load += new System.EventHandler(frm_currencies_Load);
			base.Shown += new System.EventHandler(frm_currencies_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox4.ResumeLayout(false);
			this.groupBox5.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
