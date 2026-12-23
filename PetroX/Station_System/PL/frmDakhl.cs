using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;
using dataAcess.forms;

namespace Station_System.PL
{
	public class frmDakhl : dataAcess.BaseForm
	{
		public static class myPrinters
		{
			[DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
			public static extern bool SetDefaultPrinter(string Name);
		}

		private float parentFont;

		private float chilFont;

		private PrinterSettings settings = new PrinterSettings();

		private string defaultPrinterName;

		private IContainer components;

		private Button button5;

		private PanelEx panelEx4;

		private Button button8;

		private ComboBox comboBox1;

		private Button button1;

		private Label label1;

		private CheckBox chkShowDoc;

		private Label label2;

		private ComboBox cmb_colors;

		private TableLayoutPanel tableLayoutPanel4;

		private CheckBox chk_outclish;

		private CheckBox chk_hid;

		private CheckBox AutoPrint;

		private CheckBox smallBill;

		private Button button2;

		private CheckBox update_price;

		private CheckBox chk_bondsRpt;

		private Label label3;

		private TextBox txt_width;

		private Label label4;

		private TextBox txt_hieght;

		private CheckBox chk_billSize;

		private Label label5;

		private TextBox txt_email;

		private CheckBox chkDash;

		private Label label6;

		private Label label7;

		private TextBox ParentButtons_Fontsize;

		private TextBox ChildButtons_Fontsize;

		public frmDakhl()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void frmDakhl_Shown(object sender, EventArgs e)
		{
			getP();
		}

		public void getP()
		{
			try
			{
				foreach (object installedPrinter in PrinterSettings.InstalledPrinters)
				{
					string item = (string)installedPrinter;
					comboBox1.Items.Add(item);
				}
				ChildButtons_Fontsize.Text = Station_System.Properties.Settings.Default.ChildButtons_Fontsize.ToString();
				ParentButtons_Fontsize.Text = Station_System.Properties.Settings.Default.ParentButtons_Fontsize.ToString();
				parentFont = Station_System.Properties.Settings.Default.ParentButtons_Fontsize;
				chilFont = Station_System.Properties.Settings.Default.ChildButtons_Fontsize;
				chkDash.Checked = Station_System.Properties.Settings.Default.AutoDashBoard;
				txt_email.Text = Station_System.Properties.Settings.Default.ReciverEmal;
				txt_hieght.Text = Station_System.Properties.Settings.Default.smallBillHeight;
				txt_width.Text = Station_System.Properties.Settings.Default.smallBillWidth;
				defaultPrinterName = Station_System.Properties.Settings.Default.DefaultPrinter;
				comboBox1.Text = defaultPrinterName;
				chk_billSize.Checked = Station_System.Properties.Settings.Default.chk_billSize;
				chk_hid.Checked = Station_System.Properties.Settings.Default.Rpt_hide;
				if (Station_System.Properties.Settings.Default.showDoc)
				{
					chkShowDoc.Checked = true;
				}
				else
				{
					chkShowDoc.Checked = false;
				}
				chk_bondsRpt.Checked = Station_System.Properties.Settings.Default.bondsRptSmall;
				update_price.Checked = Station_System.Properties.Settings.Default.updateSalse_price;
				if (Station_System.Properties.Settings.Default.backColor == Color.Azure)
				{
					cmb_colors.Text = "الافتراضي";
				}
				else
				{
					cmb_colors.Text = Station_System.Properties.Settings.Default.backColor.Name;
				}
				if (Station_System.Properties.Settings.Default.RptName == "Report")
				{
					chk_outclish.Checked = false;
				}
				else
				{
					chk_outclish.Checked = true;
				}
				if (Station_System.Properties.Settings.Default.Billreports.Contains("Small_Bills"))
				{
					smallBill.Checked = true;
				}
				else
				{
					smallBill.Checked = false;
				}
				AutoPrint.Checked = Station_System.Properties.Settings.Default.AutoPrint;
			}
			catch (Exception)
			{
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
		}

		private void frmDakhl_Load(object sender, EventArgs e)
		{
			cmb_colors.Items.Add("الافتراضي");
			new ArrayList();
			PropertyInfo[] properties = typeof(Color).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public);
			foreach (_PropertyInfo propertyInfo in properties)
			{
				cmb_colors.Items.Add(propertyInfo.Name);
			}
		}

		private void dgv_LockProsess_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_LockProsess_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button8_Click(object sender, EventArgs e)
		{
			getP();
		}

		private void button1_Click_1(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Save")) return;
			if (txt_width.Text.Trim() == "" || txt_hieght.Text.Trim() == "")
			{
				cls_Messages.Error_M("لايمكنك جعل الارتفاع او العرض فارغا\u064b");
				dataAcess.Presentation.NativeInputState.Focus(txt_width);
				return;
			}
			if (Convert.ToDouble(txt_width.Text) > 29.0 || Convert.ToDouble(txt_hieght.Text) > 29.0)
			{
				cls_Messages.Error_M("لايمكنك اضافة الارتفاع او العرض اكبر من 29");
				dataAcess.Presentation.NativeInputState.Focus(txt_width);
				return;
			}
			if (ChildButtons_Fontsize.Text.Trim() == "" || ChildButtons_Fontsize.Text.Trim() == "0")
			{
				cls_Messages.Error_M("لايمكن قبول حجم الخط هذا");
				dataAcess.Presentation.NativeInputState.Focus(ChildButtons_Fontsize);
				return;
			}
			if (ParentButtons_Fontsize.Text.Trim() == "" || ParentButtons_Fontsize.Text.Trim() == "0")
			{
				cls_Messages.Error_M("لايمكن قبول حجم الخط هذا");
				dataAcess.Presentation.NativeInputState.Focus(ParentButtons_Fontsize);
				return;
			}
			if (double.Parse(ParentButtons_Fontsize.Text.Trim()) <= double.Parse(ChildButtons_Fontsize.Text.Trim()))
			{
				cls_Messages.Error_M("لايمكن ان يكون حجم خط الازرار الفرعية اكبر من خط الازرار الرئيسية");
				dataAcess.Presentation.NativeInputState.Focus(ParentButtons_Fontsize);
				return;
			}
			try
			{
				OperationHistory.SavePreferences(Station_System.Properties.Settings.Default, "الإعدادات المحلية", () =>
				{
					Station_System.Properties.Settings.Default.ParentButtons_Fontsize = (float)Convert.ToDouble(ParentButtons_Fontsize.Text);
					Station_System.Properties.Settings.Default.ChildButtons_Fontsize = (float)Convert.ToDouble(ChildButtons_Fontsize.Text);
					Station_System.Properties.Settings.Default.chk_billSize = chk_billSize.Checked;
					Station_System.Properties.Settings.Default.smallBillHeight = txt_hieght.Text;
					Station_System.Properties.Settings.Default.smallBillWidth = txt_width.Text;
					Station_System.Properties.Settings.Default.bondsRptSmall = chk_bondsRpt.Checked;
					Station_System.Properties.Settings.Default.showDoc = chkShowDoc.Checked;
					Station_System.Properties.Settings.Default.updateSalse_price = update_price.Checked;
					Station_System.Properties.Settings.Default.AutoPrint = AutoPrint.Checked;
					Station_System.Properties.Settings.Default.ReciverEmal = txt_email.Text;
					if (smallBill.Checked)
					{
						Station_System.Properties.Settings.Default.Billreports = "Small_Bills";
					}
					else
					{
						Station_System.Properties.Settings.Default.Billreports = "FullBills";
					}
					Station_System.Properties.Settings.Default.DefaultPrinter = comboBox1.Text;
					Station_System.Properties.Settings.Default.Rpt_hide = chk_hid.Checked;
					if (cmb_colors.SelectedIndex > 0)
					{
						Station_System.Properties.Settings.Default.backColor = (Color)new ColorConverter().ConvertFromString(cmb_colors.Text);
					}
					else
					{
						Station_System.Properties.Settings.Default.backColor = Color.Azure;
					}
					if (!chk_outclish.Checked)
					{
						Station_System.Properties.Settings.Default.RptName = "Report";
					}
					else if (chk_outclish.Checked)
					{
						Station_System.Properties.Settings.Default.RptName = "Report_withoutClish";
					}
				},
				("ParentButtons_Fontsize", "خط الأزرار الرئيسية", false),
				("ChildButtons_Fontsize", "خط الأزرار الفرعية", false),
				("chk_billSize", "حجم الفاتورة", false),
				("smallBillHeight", "ارتفاع الفاتورة", false),
				("smallBillWidth", "عرض الفاتورة", false),
				("bondsRptSmall", "السندات المصغرة", false),
				("showDoc", "عرض المستند", false),
				("updateSalse_price", "تحديث سعر البيع", false),
				("AutoPrint", "الطباعة التلقائية", false),
				("ReciverEmal", "بريد المستلم", true),
				("Billreports", "تقرير الفاتورة", false),
				("DefaultPrinter", "الطابعة الافتراضية", false),
				("Rpt_hide", "إخفاء التقرير", false),
				("backColor", "لون الخلفية", false),
				("RptName", "نموذج الطباعة", false));
			}
			catch (Exception ex) { MessageBox.Show(ex.Message); return; }
			myPrinters.SetDefaultPrinter(comboBox1.Text);
			msg.infMsg();
			defaultPrinterName = Station_System.Properties.Settings.Default.DefaultPrinter;
			comboBox1.Text = defaultPrinterName;
		}

		private void groupBox2_Enter(object sender, EventArgs e)
		{
		}

		private void cmb_colors_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmb_colors.SelectedIndex > 0)
			{
				BackColor = (Color)new ColorConverter().ConvertFromString(cmb_colors.Text);
			}
			else if (cmb_colors.SelectedIndex == 0)
			{
				BackColor = Color.Azure;
			}
		}

		private void cmb_colors_DrawItem(object sender, DrawItemEventArgs e)
		{
			e.DrawBackground();
			ComboBox combo = (ComboBox)sender;
			if (e.Index >= 0)
			{
				string text = combo.Items[e.Index].ToString();
				int margin = Math.Max(3, (int)Math.Ceiling(4 * e.Graphics.DpiX / 96f));
				int swatchWidth = Math.Min(e.Bounds.Width / 3, Math.Max(20, e.Bounds.Height * 2));
				Rectangle swatch = new Rectangle(e.Bounds.Right - swatchWidth - margin, e.Bounds.Y + margin,
					swatchWidth, Math.Max(1, e.Bounds.Height - margin * 2));
				Rectangle textBounds = new Rectangle(e.Bounds.X + margin, e.Bounds.Y, Math.Max(1, swatch.Left - e.Bounds.X - margin * 2), e.Bounds.Height);
				Color foreground = (e.State & DrawItemState.Selected) != 0 ? SystemColors.HighlightText : combo.ForeColor;
				TextRenderer.DrawText(e.Graphics, text, combo.Font, textBounds, foreground, TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
				using (Brush brush = new SolidBrush(Color.FromName(text))) e.Graphics.FillRectangle(brush, swatch);
			}
			e.DrawFocusRectangle();
		}

		private void groupBox1_Enter(object sender, EventArgs e)
		{
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Server")) return;
			new frm_connectServer().ShowDialog();
		}

		private void txt_hieght_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsNumber(e.KeyChar) && e.KeyChar != '.')
			{
				e.Handled = true;
			}
		}

		private void chk_billSize_CheckedChanged(object sender, EventArgs e)
		{
			txt_hieght.Enabled = chk_billSize.Checked;
			txt_width.Enabled = chk_billSize.Checked;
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
			this.button5 = new System.Windows.Forms.Button();
			this.panelEx4 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
			this.txt_email = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.button2 = new System.Windows.Forms.Button();
			this.cmb_colors = new System.Windows.Forms.ComboBox();
			this.button8 = new System.Windows.Forms.Button();
			this.chk_billSize = new System.Windows.Forms.CheckBox();
			this.label2 = new System.Windows.Forms.Label();
			this.chk_bondsRpt = new System.Windows.Forms.CheckBox();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.smallBill = new System.Windows.Forms.CheckBox();
			this.AutoPrint = new System.Windows.Forms.CheckBox();
			this.txt_width = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.chkShowDoc = new System.Windows.Forms.CheckBox();
			this.chk_outclish = new System.Windows.Forms.CheckBox();
			this.txt_hieght = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.chk_hid = new System.Windows.Forms.CheckBox();
			this.update_price = new System.Windows.Forms.CheckBox();
			this.chkDash = new System.Windows.Forms.CheckBox();
			this.label6 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.ParentButtons_Fontsize = new System.Windows.Forms.TextBox();
			this.ChildButtons_Fontsize = new System.Windows.Forms.TextBox();
			this.tableLayoutPanel4.SuspendLayout();
			base.SuspendLayout();
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Dock = System.Windows.Forms.DockStyle.Top;
			this.button5.Font = new System.Drawing.Font("Tahoma", 6.5f, System.Drawing.FontStyle.Bold);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(297, 535);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.button5.Size = new System.Drawing.Size(164, 44);
			this.button5.TabIndex = 4;
			this.button5.Text = "خــــــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.panelEx4.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx4.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx4.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx4.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx4.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx4.Location = new System.Drawing.Point(0, 0);
			this.panelEx4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.panelEx4.Name = "panelEx4";
			this.panelEx4.Size = new System.Drawing.Size(924, 34);
			this.panelEx4.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx4.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx4.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx4.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx4.Style.BackgroundImageAlpha = 0;
			this.panelEx4.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx4.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx4.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx4.Style.Font = new System.Drawing.Font("Tahoma", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx4.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx4.Style.GradientAngle = 90;
			this.panelEx4.Style.UseMnemonic = false;
			this.panelEx4.TabIndex = 155;
			this.panelEx4.Text = "الأعدادات";
			this.tableLayoutPanel4.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel4.ColumnCount = 6;
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel4.Controls.Add(this.txt_email, 2, 14);
			this.tableLayoutPanel4.Controls.Add(this.button5, 4, 16);
			this.tableLayoutPanel4.Controls.Add(this.button1, 3, 16);
			this.tableLayoutPanel4.Controls.Add(this.label5, 1, 14);
			this.tableLayoutPanel4.Controls.Add(this.button2, 2, 16);
			this.tableLayoutPanel4.Controls.Add(this.cmb_colors, 2, 13);
			this.tableLayoutPanel4.Controls.Add(this.button8, 1, 16);
			this.tableLayoutPanel4.Controls.Add(this.chk_billSize, 1, 9);
			this.tableLayoutPanel4.Controls.Add(this.label2, 1, 13);
			this.tableLayoutPanel4.Controls.Add(this.chk_bondsRpt, 1, 7);
			this.tableLayoutPanel4.Controls.Add(this.comboBox1, 2, 12);
			this.tableLayoutPanel4.Controls.Add(this.label1, 1, 12);
			this.tableLayoutPanel4.Controls.Add(this.smallBill, 1, 5);
			this.tableLayoutPanel4.Controls.Add(this.AutoPrint, 1, 4);
			this.tableLayoutPanel4.Controls.Add(this.txt_width, 2, 11);
			this.tableLayoutPanel4.Controls.Add(this.label3, 1, 11);
			this.tableLayoutPanel4.Controls.Add(this.chkShowDoc, 1, 1);
			this.tableLayoutPanel4.Controls.Add(this.chk_outclish, 1, 2);
			this.tableLayoutPanel4.Controls.Add(this.txt_hieght, 2, 10);
			this.tableLayoutPanel4.Controls.Add(this.label4, 1, 10);
			this.tableLayoutPanel4.Controls.Add(this.chk_hid, 1, 3);
			this.tableLayoutPanel4.Controls.Add(this.update_price, 1, 6);
			this.tableLayoutPanel4.Controls.Add(this.chkDash, 1, 8);
			this.tableLayoutPanel4.Controls.Add(this.label6, 4, 10);
			this.tableLayoutPanel4.Controls.Add(this.label7, 4, 11);
			this.tableLayoutPanel4.Controls.Add(this.ParentButtons_Fontsize, 5, 10);
			this.tableLayoutPanel4.Controls.Add(this.ChildButtons_Fontsize, 5, 11);
			this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 34);
			this.tableLayoutPanel4.Name = "tableLayoutPanel4";
			this.tableLayoutPanel4.RowCount = 17;
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.Size = new System.Drawing.Size(924, 583);
			this.tableLayoutPanel4.TabIndex = 17;
			this.tableLayoutPanel4.SetColumnSpan(this.txt_email, 2);
			this.txt_email.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txt_email.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Bold);
			this.txt_email.Location = new System.Drawing.Point(467, 353);
			this.txt_email.Name = "txt_email";
			this.txt_email.Size = new System.Drawing.Size(281, 24);
			this.txt_email.TabIndex = 16;
			this.txt_email.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.button1.Dock = System.Windows.Forms.DockStyle.Top;
			this.button1.Font = new System.Drawing.Font("Tahoma", 6.5f, System.Drawing.FontStyle.Bold);
			this.button1.Image = Station_System.Properties.Resources.Save1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(467, 535);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(130, 44);
			this.button1.TabIndex = 12;
			this.button1.Text = "حفــظ";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click_1);
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Tahoma", 9f);
			this.label5.Location = new System.Drawing.Point(754, 355);
			this.label5.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(147, 25);
			this.label5.TabIndex = 15;
			this.label5.Text = "بريد النسخ الاحتياطي:";
			this.label5.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.button2.Dock = System.Windows.Forms.DockStyle.Top;
			this.button2.Font = new System.Drawing.Font("Tahoma", 6.5f, System.Drawing.FontStyle.Bold);
			this.button2.Image = Station_System.Properties.Resources.Settings_24x24;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(603, 535);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(145, 44);
			this.button2.TabIndex = 12;
			this.button2.Text = "اعدادات السيرفر";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.tableLayoutPanel4.SetColumnSpan(this.cmb_colors, 2);
			this.cmb_colors.Dock = System.Windows.Forms.DockStyle.Fill;
			this.cmb_colors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_colors.FormattingEnabled = true;
			this.cmb_colors.Location = new System.Drawing.Point(467, 326);
			this.cmb_colors.Name = "cmb_colors";
			this.cmb_colors.Size = new System.Drawing.Size(281, 22);
			this.cmb_colors.TabIndex = 13;
			this.cmb_colors.DrawItem += new System.Windows.Forms.DrawItemEventHandler(cmb_colors_DrawItem);
			this.cmb_colors.SelectedIndexChanged += new System.EventHandler(cmb_colors_SelectedIndexChanged);
			this.button8.Dock = System.Windows.Forms.DockStyle.Top;
			this.button8.Font = new System.Drawing.Font("Tahoma", 6.5f, System.Drawing.FontStyle.Bold);
			this.button8.Image = Station_System.Properties.Resources.Sync1;
			this.button8.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button8.Location = new System.Drawing.Point(754, 535);
			this.button8.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(147, 44);
			this.button8.TabIndex = 12;
			this.button8.Text = "تحــــديث";
			this.button8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button8.UseVisualStyleBackColor = true;
			this.button8.Click += new System.EventHandler(button8_Click);
			this.chk_billSize.AutoSize = true;
			this.tableLayoutPanel4.SetColumnSpan(this.chk_billSize, 3);
			this.chk_billSize.Font = new System.Drawing.Font("Tahoma", 9f);
			this.chk_billSize.Location = new System.Drawing.Point(779, 215);
			this.chk_billSize.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.chk_billSize.Name = "chk_billSize";
			this.chk_billSize.Size = new System.Drawing.Size(120, 18);
			this.chk_billSize.TabIndex = 18;
			this.chk_billSize.Text = "تحديد ابعاد الفواتير:";
			this.chk_billSize.UseVisualStyleBackColor = true;
			this.chk_billSize.CheckedChanged += new System.EventHandler(chk_billSize_CheckedChanged);
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Tahoma", 9f);
			this.label2.Location = new System.Drawing.Point(754, 328);
			this.label2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(147, 22);
			this.label2.TabIndex = 15;
			this.label2.Text = "لون النوافذ";
			this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.chk_bondsRpt.AutoSize = true;
			this.tableLayoutPanel4.SetColumnSpan(this.chk_bondsRpt, 3);
			this.chk_bondsRpt.Dock = System.Windows.Forms.DockStyle.Fill;
			this.chk_bondsRpt.Font = new System.Drawing.Font("Tahoma", 9f);
			this.chk_bondsRpt.Location = new System.Drawing.Point(469, 167);
			this.chk_bondsRpt.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.chk_bondsRpt.Name = "chk_bondsRpt";
			this.chk_bondsRpt.Size = new System.Drawing.Size(430, 18);
			this.chk_bondsRpt.TabIndex = 18;
			this.chk_bondsRpt.Text = "طباعة سندات الصرف والقبض صغيرة";
			this.chk_bondsRpt.UseVisualStyleBackColor = true;
			this.tableLayoutPanel4.SetColumnSpan(this.comboBox1, 2);
			this.comboBox1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new System.Drawing.Point(467, 299);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(281, 22);
			this.comboBox1.TabIndex = 13;
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Tahoma", 9f);
			this.label1.Location = new System.Drawing.Point(754, 301);
			this.label1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(147, 22);
			this.label1.TabIndex = 15;
			this.label1.Text = "الطابعة الأفتراضية";
			this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.smallBill.AutoSize = true;
			this.smallBill.Checked = true;
			this.smallBill.CheckState = System.Windows.Forms.CheckState.Checked;
			this.tableLayoutPanel4.SetColumnSpan(this.smallBill, 3);
			this.smallBill.Dock = System.Windows.Forms.DockStyle.Top;
			this.smallBill.Font = new System.Drawing.Font("Tahoma", 9f);
			this.smallBill.Location = new System.Drawing.Point(469, 119);
			this.smallBill.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.smallBill.Name = "smallBill";
			this.smallBill.Size = new System.Drawing.Size(430, 18);
			this.smallBill.TabIndex = 16;
			this.smallBill.Text = "طباعة فاتورة المبيعات كفاتورة كاشير صغيرة";
			this.smallBill.UseVisualStyleBackColor = true;
			this.AutoPrint.AutoSize = true;
			this.AutoPrint.Checked = true;
			this.AutoPrint.CheckState = System.Windows.Forms.CheckState.Checked;
			this.tableLayoutPanel4.SetColumnSpan(this.AutoPrint, 3);
			this.AutoPrint.Dock = System.Windows.Forms.DockStyle.Top;
			this.AutoPrint.Font = new System.Drawing.Font("Tahoma", 9f);
			this.AutoPrint.Location = new System.Drawing.Point(469, 95);
			this.AutoPrint.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.AutoPrint.Name = "AutoPrint";
			this.AutoPrint.Size = new System.Drawing.Size(430, 18);
			this.AutoPrint.TabIndex = 15;
			this.AutoPrint.Text = "طباعة المستندات تلقائيا\u064b بعد الاضافة";
			this.AutoPrint.UseVisualStyleBackColor = true;
			this.tableLayoutPanel4.SetColumnSpan(this.txt_width, 2);
			this.txt_width.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txt_width.Enabled = false;
			this.txt_width.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Bold);
			this.txt_width.Location = new System.Drawing.Point(467, 269);
			this.txt_width.Name = "txt_width";
			this.txt_width.Size = new System.Drawing.Size(281, 24);
			this.txt_width.TabIndex = 16;
			this.txt_width.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_width.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_hieght_KeyPress);
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Tahoma", 9f);
			this.label3.Location = new System.Drawing.Point(754, 271);
			this.label3.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(147, 25);
			this.label3.TabIndex = 15;
			this.label3.Text = "عرض الفاتورة الصغيرة:";
			this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.chkShowDoc.AutoSize = true;
			this.chkShowDoc.Checked = true;
			this.chkShowDoc.CheckState = System.Windows.Forms.CheckState.Checked;
			this.tableLayoutPanel4.SetColumnSpan(this.chkShowDoc, 3);
			this.chkShowDoc.Dock = System.Windows.Forms.DockStyle.Top;
			this.chkShowDoc.Font = new System.Drawing.Font("Tahoma", 9f);
			this.chkShowDoc.Location = new System.Drawing.Point(469, 23);
			this.chkShowDoc.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.chkShowDoc.Name = "chkShowDoc";
			this.chkShowDoc.Size = new System.Drawing.Size(430, 18);
			this.chkShowDoc.TabIndex = 14;
			this.chkShowDoc.Text = "معاينة المستند قبل الطباعة";
			this.chkShowDoc.UseVisualStyleBackColor = true;
			this.chk_outclish.AutoSize = true;
			this.tableLayoutPanel4.SetColumnSpan(this.chk_outclish, 3);
			this.chk_outclish.Dock = System.Windows.Forms.DockStyle.Top;
			this.chk_outclish.Font = new System.Drawing.Font("Tahoma", 9f);
			this.chk_outclish.Location = new System.Drawing.Point(469, 47);
			this.chk_outclish.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.chk_outclish.Name = "chk_outclish";
			this.chk_outclish.Size = new System.Drawing.Size(430, 18);
			this.chk_outclish.TabIndex = 14;
			this.chk_outclish.Text = "الطباعة بدون كليشة";
			this.chk_outclish.UseVisualStyleBackColor = true;
			this.tableLayoutPanel4.SetColumnSpan(this.txt_hieght, 2);
			this.txt_hieght.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txt_hieght.Enabled = false;
			this.txt_hieght.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Bold);
			this.txt_hieght.Location = new System.Drawing.Point(467, 239);
			this.txt_hieght.Name = "txt_hieght";
			this.txt_hieght.Size = new System.Drawing.Size(281, 24);
			this.txt_hieght.TabIndex = 16;
			this.txt_hieght.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_hieght.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_hieght_KeyPress);
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Tahoma", 9f);
			this.label4.Location = new System.Drawing.Point(754, 241);
			this.label4.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(147, 25);
			this.label4.TabIndex = 15;
			this.label4.Text = "ارتفاع الفاتورة الصغيره:";
			this.label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.chk_hid.AutoSize = true;
			this.tableLayoutPanel4.SetColumnSpan(this.chk_hid, 3);
			this.chk_hid.Dock = System.Windows.Forms.DockStyle.Top;
			this.chk_hid.Font = new System.Drawing.Font("Tahoma", 9f);
			this.chk_hid.Location = new System.Drawing.Point(469, 71);
			this.chk_hid.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.chk_hid.Name = "chk_hid";
			this.chk_hid.Size = new System.Drawing.Size(430, 18);
			this.chk_hid.TabIndex = 14;
			this.chk_hid.Text = "اخفاء المقابل دائن والمقابل مدين من كشف الحساب";
			this.chk_hid.UseVisualStyleBackColor = true;
			this.update_price.AutoSize = true;
			this.update_price.Checked = true;
			this.update_price.CheckState = System.Windows.Forms.CheckState.Checked;
			this.tableLayoutPanel4.SetColumnSpan(this.update_price, 3);
			this.update_price.Dock = System.Windows.Forms.DockStyle.Top;
			this.update_price.Font = new System.Drawing.Font("Tahoma", 9f);
			this.update_price.Location = new System.Drawing.Point(469, 143);
			this.update_price.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.update_price.Name = "update_price";
			this.update_price.Size = new System.Drawing.Size(430, 18);
			this.update_price.TabIndex = 15;
			this.update_price.Text = "تعديل سعر البيع تلقائيا\u064b اثناء عملية البيع";
			this.update_price.UseVisualStyleBackColor = true;
			this.chkDash.AutoSize = true;
			this.tableLayoutPanel4.SetColumnSpan(this.chkDash, 3);
			this.chkDash.Dock = System.Windows.Forms.DockStyle.Fill;
			this.chkDash.Font = new System.Drawing.Font("Tahoma", 9f);
			this.chkDash.Location = new System.Drawing.Point(469, 191);
			this.chkDash.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.chkDash.Name = "chkDash";
			this.chkDash.Size = new System.Drawing.Size(430, 18);
			this.chkDash.TabIndex = 18;
			this.chkDash.Text = "عرض الاحصائيات في الشاشة الرئيسية";
			this.chkDash.UseVisualStyleBackColor = true;
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Tahoma", 9f);
			this.label6.Location = new System.Drawing.Point(297, 241);
			this.label6.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(164, 25);
			this.label6.TabIndex = 15;
			this.label6.Text = "حجم خط الازرار الرئيسية:";
			this.label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Tahoma", 9f);
			this.label7.Location = new System.Drawing.Point(297, 271);
			this.label7.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(164, 25);
			this.label7.TabIndex = 15;
			this.label7.Text = "حجم خط الازرار الفرعية:";
			this.label7.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.ParentButtons_Fontsize.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Bold);
			this.ParentButtons_Fontsize.Location = new System.Drawing.Point(132, 239);
			this.ParentButtons_Fontsize.Name = "ParentButtons_Fontsize";
			this.ParentButtons_Fontsize.Size = new System.Drawing.Size(159, 24);
			this.ParentButtons_Fontsize.TabIndex = 16;
			this.ParentButtons_Fontsize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.ParentButtons_Fontsize.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_hieght_KeyPress);
			this.ChildButtons_Fontsize.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Bold);
			this.ChildButtons_Fontsize.Location = new System.Drawing.Point(132, 269);
			this.ChildButtons_Fontsize.Name = "ChildButtons_Fontsize";
			this.ChildButtons_Fontsize.Size = new System.Drawing.Size(159, 24);
			this.ChildButtons_Fontsize.TabIndex = 16;
			this.ChildButtons_Fontsize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.ChildButtons_Fontsize.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_hieght_KeyPress);
			base.AcceptButton = this.button8;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(924, 617);
			base.Controls.Add(this.tableLayoutPanel4);
			base.Controls.Add(this.panelEx4);
			this.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "frmDakhl";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "شاشة الاعدادات";
			base.Load += new System.EventHandler(frmDakhl_Load);
			base.Shown += new System.EventHandler(frmDakhl_Shown);
			this.tableLayoutPanel4.ResumeLayout(false);
			this.tableLayoutPanel4.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
