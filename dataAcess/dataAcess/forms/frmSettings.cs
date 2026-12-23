using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using dataAcess.Properties;

namespace dataAcess.forms
{
	public class frmSettings : BaseForm
	{
		private bool dragging;

		private int xOffset;

		private int yOffset;

		private string fileName;

		private string sourcePath;

		private string targetPath;

		private string fileN;

		private IContainer components;

		private TableLayoutPanel tableLayoutPanel1;

		private Label label1;

		private Label label3;

		private Label label4;

		private Label label6;

		private TextBox txtArabicAddress;

		private TextBox txtArabicName;

		private TextBox txtEnglishName;

		private TextBox txtEnglishAddress;

		private PanelEx panelEx1;

		private ButtonX buttonX4;

		private ButtonX buttonX5;

		private Label label9;

		private ButtonX btnSave;

		private ButtonX btn_lock;

		private TextBox txtPassword;

		private Label label10;

		private Label label2;

		private TextBox txtPath;

		private TextBox txtTell;

		private ButtonX btnChoosImg;

		private Label label5;

		private PictureBox pic;

		private OpenFileDialog openFileDialog1;

		public frmSettings()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			events.addFocus(txtPassword);
			events.addFocus(txtArabicName);
			events.addFocus(txtArabicAddress);
			events.addFocus(txtEnglishName);
			events.addFocus(txtEnglishAddress);
			events.addFocus(txtTell);
		}

		private void buttonX4_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void panelEx1_MouseDown(object sender, MouseEventArgs e)
		{
			dragging = true;
			xOffset = Cursor.Position.X - base.Location.X;
			yOffset = Cursor.Position.Y - base.Location.Y;
		}

		private void panelEx1_MouseMove(object sender, MouseEventArgs e)
		{
			if (dragging)
			{
				base.Location = new Point(Cursor.Position.X - xOffset, Cursor.Position.Y - yOffset);
				Update();
			}
		}

		private void panelEx1_MouseUp(object sender, MouseEventArgs e)
		{
			dragging = false;
		}

		private void frmSettings_Load(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void buttonX2_Click(object sender, EventArgs e)
		{
			if (!events.checkTextbox(ref txtArabicName, "الاسم العربي") || !events.checkTextbox(ref txtEnglishName, "الاسم الانجليزي") || !events.checkTextbox(ref txtArabicAddress, "العنوان العربي") || !events.checkTextbox(ref txtEnglishAddress, "العنوان الانجليزي") || !events.checkTextbox(ref txtTell, "رقم التلفون"))
			{
				return;
			}
			if (pic.Image == null)
			{
				msg.errorMsg("يجب تحديد صورة");
				return;
			}
			try
			{
				OperationHistory.SavePreferences(Settings.Default, "بيانات المنشأة", () =>
				{
					Settings.Default.arabicAddress = txtArabicAddress.Text.Trim();
					Settings.Default.arabicName = txtArabicName.Text.Trim();
					Settings.Default.englishAddress = txtEnglishAddress.Text.Trim();
					Settings.Default.englishName = txtEnglishName.Text.Trim();
					Settings.Default.tell = txtTell.Text.Trim();
					if (sourcePath != "" && txtPath.Text != "")
					{
						string reportImage = Convert.ToBase64String(bmpToBytes((Bitmap)Image.FromFile(sourcePath)));
						Settings.Default.reportImage = reportImage;
					}
				},
				("arabicAddress", "العنوان العربي", true),
				("arabicName", "الاسم العربي", false),
				("englishAddress", "العنوان الإنجليزي", true),
				("englishName", "الاسم الإنجليزي", false),
				("tell", "الهاتف", true),
				("reportImage", "صورة التقرير", true));
			}
			catch (Exception ex) { MessageBox.Show(ex.Message); return; }
			TextBox textBox = txtPassword;
			bool enabled = (btn_lock.Enabled = false);
			textBox.Enabled = enabled;
			base.AcceptButton = btn_lock;
			ButtonX buttonX = btnChoosImg;
			TextBox textBox2 = txtArabicAddress;
			TextBox textBox3 = txtEnglishAddress;
			TextBox textBox4 = txtArabicName;
			TextBox textBox5 = txtEnglishName;
			TextBox textBox6 = txtTell;
			bool flag2 = (btnSave.Enabled = false);
			bool flag4 = (textBox6.Enabled = flag2);
			bool flag6 = (textBox5.Enabled = flag4);
			bool flag8 = (textBox4.Enabled = flag6);
			bool flag10 = (textBox3.Enabled = flag8);
			enabled = (textBox2.Enabled = flag10);
			buttonX.Enabled = enabled;
			registeryClass.setHeaderValues();
			msg.infMsg();
		}

		private void btn_lock_Click(object sender, EventArgs e)
		{
			if (txtPassword.Text.Trim() == "")
			{
				msg.errorMsg("يجب ادخال كلمة مرور الاعدادات");
				dataAcess.Presentation.NativeInputState.Focus(txtPassword);
				return;
			}
			string text = "SmKKmtC0l0CCbFZ7ZabLDg==" + registeryClass.getPWD(DateTime.Now.ToString("yyyy"));
			if (!txtPassword.Text.Trim().EndsWith(DateTime.Now.ToString("yyyy")))
			{
				msg.errorMsg("كلمة مرور الاعدادات غير صحيحة");
				dataAcess.Presentation.NativeInputState.Focus(txtPassword);
				return;
			}
			string text2 = txtPassword.Text.Trim().Replace(DateTime.Now.ToString("yyyy"), "");
			string plainText = txtPassword.Text.Trim().Replace(text2, "");
			if (registeryClass.getPWD(text2) + registeryClass.getPWD(plainText) == text)
			{
				TextBox textBox = txtPassword;
				bool enabled = (btn_lock.Enabled = false);
				textBox.Enabled = enabled;
				ButtonX buttonX = btnChoosImg;
				TextBox textBox2 = txtArabicAddress;
				TextBox textBox3 = txtEnglishAddress;
				TextBox textBox4 = txtArabicName;
				TextBox textBox5 = txtEnglishName;
				TextBox textBox6 = txtTell;
				bool flag2 = (btnSave.Enabled = true);
				bool flag4 = (textBox6.Enabled = flag2);
				bool flag6 = (textBox5.Enabled = flag4);
				bool flag8 = (textBox4.Enabled = flag6);
				bool flag10 = (textBox3.Enabled = flag8);
				enabled = (textBox2.Enabled = flag10);
				buttonX.Enabled = enabled;
				dataAcess.Presentation.NativeInputState.Focus(txtArabicName);
				base.AcceptButton = btnSave;
			}
			else
			{
				msg.errorMsg("كلمة مرور الاعدادات غير صحيحة");
				dataAcess.Presentation.NativeInputState.Focus(txtPassword);
			}
		}

		private byte[] bmpToBytes(Bitmap bitmap)
		{
			MemoryStream memoryStream = null;
			try
			{
				memoryStream = new MemoryStream();
				bitmap.Save(memoryStream, ImageFormat.Png);
				_ = new byte[(int)(IntPtr)memoryStream.Length];
				return memoryStream.ToArray();
			}
			catch (ArgumentNullException ex)
			{
				throw ex;
			}
			finally
			{
				memoryStream.Close();
			}
		}

		private Image getImage(byte[] byteArrayIn)
		{
			return Image.FromStream(new MemoryStream(byteArrayIn));
		}

		private void frmSettings_Shown(object sender, EventArgs e)
		{
			txtArabicAddress.Text = Settings.Default.arabicAddress;
			txtArabicName.Text = Settings.Default.arabicName;
			txtEnglishAddress.Text = Settings.Default.englishAddress;
			txtEnglishName.Text = Settings.Default.englishName;
			txtTell.Text = Settings.Default.tell;
			if (Settings.Default.reportImage.Trim() != "")
			{
				byte[] array = Convert.FromBase64String(Settings.Default.reportImage.Trim());
				if (array.Length != 0)
				{
					pic.Image = getImage(array);
				}
			}
		}

		private void btnChoosImg_Click(object sender, EventArgs e)
		{
			try
			{
				fileName = "";
				sourcePath = "";
				targetPath = "";
				if (openFileDialog1.ShowDialog() == DialogResult.OK)
				{
					fileName = openFileDialog1.SafeFileName;
					sourcePath = openFileDialog1.FileName;
					targetPath = Directory.GetCurrentDirectory() + "\\" + fileName;
					txtPath.Text = sourcePath;
					pic.Image = Image.FromFile(sourcePath);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dataAcess.forms.frmSettings));
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.label1 = new System.Windows.Forms.Label();
			this.btnSave = new DevComponents.DotNetBar.ButtonX();
			this.btn_lock = new DevComponents.DotNetBar.ButtonX();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.txtArabicAddress = new System.Windows.Forms.TextBox();
			this.txtEnglishName = new System.Windows.Forms.TextBox();
			this.txtEnglishAddress = new System.Windows.Forms.TextBox();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.buttonX5 = new DevComponents.DotNetBar.ButtonX();
			this.label9 = new System.Windows.Forms.Label();
			this.txtArabicName = new System.Windows.Forms.TextBox();
			this.txtPassword = new System.Windows.Forms.TextBox();
			this.label10 = new System.Windows.Forms.Label();
			this.buttonX4 = new DevComponents.DotNetBar.ButtonX();
			this.label2 = new System.Windows.Forms.Label();
			this.txtPath = new System.Windows.Forms.TextBox();
			this.txtTell = new System.Windows.Forms.TextBox();
			this.btnChoosImg = new DevComponents.DotNetBar.ButtonX();
			this.label5 = new System.Windows.Forms.Label();
			this.pic = new System.Windows.Forms.PictureBox();
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.tableLayoutPanel1.SuspendLayout();
			this.panelEx1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pic).BeginInit();
			base.SuspendLayout();
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.ColumnCount = 8;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.71114f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.09629f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.09629f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.09629f));
			this.tableLayoutPanel1.Controls.Add(this.label1, 0, 3);
			this.tableLayoutPanel1.Controls.Add(this.btnSave, 4, 8);
			this.tableLayoutPanel1.Controls.Add(this.btn_lock, 6, 1);
			this.tableLayoutPanel1.Controls.Add(this.label3, 0, 4);
			this.tableLayoutPanel1.Controls.Add(this.label4, 4, 3);
			this.tableLayoutPanel1.Controls.Add(this.label6, 4, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtArabicAddress, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtEnglishName, 5, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtEnglishAddress, 5, 4);
			this.tableLayoutPanel1.Controls.Add(this.panelEx1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.label9, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtArabicName, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtPassword, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.label10, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.buttonX4, 6, 8);
			this.tableLayoutPanel1.Controls.Add(this.label2, 0, 6);
			this.tableLayoutPanel1.Controls.Add(this.txtPath, 1, 6);
			this.tableLayoutPanel1.Controls.Add(this.txtTell, 5, 6);
			this.tableLayoutPanel1.Controls.Add(this.btnChoosImg, 3, 6);
			this.tableLayoutPanel1.Controls.Add(this.label5, 4, 6);
			this.tableLayoutPanel1.Controls.Add(this.pic, 1, 7);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 10;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(675, 368);
			this.tableLayoutPanel1.TabIndex = 0;
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(562, 80);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(110, 28);
			this.label1.TabIndex = 0;
			this.label1.Text = "الاسم العربي";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnSave.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnSave.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.btnSave, 2);
			this.btnSave.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnSave.Enabled = false;
			this.btnSave.Image = (System.Drawing.Image)resources.GetObject("btnSave.Image");
			this.btnSave.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnSave.ImageTextSpacing = 5;
			this.btnSave.Location = new System.Drawing.Point(143, 324);
			this.btnSave.Name = "btnSave";
			this.btnSave.Size = new System.Drawing.Size(160, 33);
			this.btnSave.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnSave.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnSave.TabIndex = 6;
			this.btnSave.Text = "حـــــــــفظ";
			this.btnSave.Click += new System.EventHandler(buttonX2_Click);
			this.btn_lock.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_lock.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.btn_lock, 2);
			this.btn_lock.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btn_lock.ImageTextSpacing = 5;
			this.btn_lock.Location = new System.Drawing.Point(7, 42);
			this.btn_lock.Name = "btn_lock";
			this.btn_lock.Size = new System.Drawing.Size(130, 22);
			this.btn_lock.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btn_lock.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btn_lock.TabIndex = 11;
			this.btn_lock.Text = "فتح الاعدادات";
			this.btn_lock.Click += new System.EventHandler(btn_lock_Click);
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.label3.Location = new System.Drawing.Point(562, 108);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(110, 28);
			this.label3.TabIndex = 0;
			this.label3.Text = "العنوان عربي";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(212, 80);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(91, 28);
			this.label4.TabIndex = 0;
			this.label4.Text = "الاسم الانجليزي";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.label6.Location = new System.Drawing.Point(212, 108);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(91, 28);
			this.label6.TabIndex = 0;
			this.label6.Text = "العنوان انجليزي";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtArabicAddress, 3);
			this.txtArabicAddress.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtArabicAddress.Enabled = false;
			this.txtArabicAddress.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtArabicAddress.Location = new System.Drawing.Point(308, 111);
			this.txtArabicAddress.Margin = new System.Windows.Forms.Padding(0, 3, 2, 3);
			this.txtArabicAddress.Name = "txtArabicAddress";
			this.txtArabicAddress.Size = new System.Drawing.Size(251, 22);
			this.txtArabicAddress.TabIndex = 1;
			this.tableLayoutPanel1.SetColumnSpan(this.txtEnglishName, 3);
			this.txtEnglishName.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtEnglishName.Enabled = false;
			this.txtEnglishName.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtEnglishName.Location = new System.Drawing.Point(2, 83);
			this.txtEnglishName.Margin = new System.Windows.Forms.Padding(0, 3, 2, 3);
			this.txtEnglishName.Name = "txtEnglishName";
			this.txtEnglishName.Size = new System.Drawing.Size(207, 22);
			this.txtEnglishName.TabIndex = 2;
			this.txtEnglishName.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.tableLayoutPanel1.SetColumnSpan(this.txtEnglishAddress, 3);
			this.txtEnglishAddress.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtEnglishAddress.Enabled = false;
			this.txtEnglishAddress.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtEnglishAddress.Location = new System.Drawing.Point(2, 111);
			this.txtEnglishAddress.Margin = new System.Windows.Forms.Padding(0, 3, 2, 3);
			this.txtEnglishAddress.Name = "txtEnglishAddress";
			this.txtEnglishAddress.Size = new System.Drawing.Size(207, 22);
			this.txtEnglishAddress.TabIndex = 3;
			this.txtEnglishAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx1, 8);
			this.panelEx1.Controls.Add(this.buttonX5);
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx1.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx1.Location = new System.Drawing.Point(0, 0);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(675, 39);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 90;
			this.panelEx1.TabIndex = 1031;
			this.panelEx1.Text = "شاشة الاعدادات";
			this.panelEx1.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseDown);
			this.panelEx1.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseMove);
			this.panelEx1.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseUp);
			this.buttonX5.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX5.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX5.Dock = System.Windows.Forms.DockStyle.Left;
			this.buttonX5.Image = (System.Drawing.Image)resources.GetObject("buttonX5.Image");
			this.buttonX5.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX5.ImageTextSpacing = 5;
			this.buttonX5.Location = new System.Drawing.Point(0, 0);
			this.buttonX5.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.buttonX5.Name = "buttonX5";
			this.buttonX5.Size = new System.Drawing.Size(36, 39);
			this.buttonX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX5.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX5.TabIndex = 3;
			this.buttonX5.Click += new System.EventHandler(buttonX4_Click);
			this.tableLayoutPanel1.SetColumnSpan(this.label9, 8);
			this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label9.Font = new System.Drawing.Font("Tahoma", 6f, System.Drawing.FontStyle.Bold);
			this.label9.ForeColor = System.Drawing.Color.Transparent;
			this.label9.Location = new System.Drawing.Point(0, 67);
			this.label9.Margin = new System.Windows.Forms.Padding(0);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(675, 13);
			this.label9.TabIndex = 0;
			this.label9.Text = ".";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtArabicName, 3);
			this.txtArabicName.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtArabicName.Enabled = false;
			this.txtArabicName.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtArabicName.Location = new System.Drawing.Point(308, 83);
			this.txtArabicName.Margin = new System.Windows.Forms.Padding(0, 3, 2, 3);
			this.txtArabicName.Name = "txtArabicName";
			this.txtArabicName.Size = new System.Drawing.Size(251, 22);
			this.txtArabicName.TabIndex = 0;
			this.tableLayoutPanel1.SetColumnSpan(this.txtPassword, 5);
			this.txtPassword.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPassword.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtPassword.Location = new System.Drawing.Point(142, 42);
			this.txtPassword.Margin = new System.Windows.Forms.Padding(0, 3, 2, 3);
			this.txtPassword.Name = "txtPassword";
			this.txtPassword.PasswordChar = '*';
			this.txtPassword.Size = new System.Drawing.Size(417, 22);
			this.txtPassword.TabIndex = 0;
			this.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label10.AutoSize = true;
			this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label10.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.label10.Location = new System.Drawing.Point(562, 39);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(110, 28);
			this.label10.TabIndex = 0;
			this.label10.Text = "كلمة مرور الاعدادات";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.buttonX4.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX4.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.buttonX4, 2);
			this.buttonX4.Dock = System.Windows.Forms.DockStyle.Top;
			this.buttonX4.Image = (System.Drawing.Image)resources.GetObject("buttonX4.Image");
			this.buttonX4.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX4.ImageTextSpacing = 5;
			this.buttonX4.Location = new System.Drawing.Point(3, 324);
			this.buttonX4.Name = "buttonX4";
			this.buttonX4.Size = new System.Drawing.Size(134, 33);
			this.buttonX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX4.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX4.TabIndex = 7;
			this.buttonX4.Text = "خــــروج";
			this.buttonX4.Click += new System.EventHandler(buttonX4_Click);
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(562, 136);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(110, 28);
			this.label2.TabIndex = 0;
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtPath, 2);
			this.txtPath.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPath.Enabled = false;
			this.txtPath.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtPath.Location = new System.Drawing.Point(377, 139);
			this.txtPath.Margin = new System.Windows.Forms.Padding(0, 3, 2, 3);
			this.txtPath.Name = "txtPath";
			this.txtPath.Size = new System.Drawing.Size(182, 22);
			this.txtPath.TabIndex = 1;
			this.txtPath.TabStop = false;
			this.txtPath.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.tableLayoutPanel1.SetColumnSpan(this.txtTell, 3);
			this.txtTell.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtTell.Enabled = false;
			this.txtTell.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtTell.Location = new System.Drawing.Point(2, 139);
			this.txtTell.Margin = new System.Windows.Forms.Padding(0, 3, 2, 3);
			this.txtTell.Name = "txtTell";
			this.txtTell.Size = new System.Drawing.Size(207, 22);
			this.txtTell.TabIndex = 4;
			this.txtTell.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.btnChoosImg.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnChoosImg.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnChoosImg.Enabled = false;
			this.btnChoosImg.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnChoosImg.ImageTextSpacing = 5;
			this.btnChoosImg.Location = new System.Drawing.Point(309, 139);
			this.btnChoosImg.Name = "btnChoosImg";
			this.btnChoosImg.Size = new System.Drawing.Size(63, 22);
			this.btnChoosImg.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnChoosImg.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnChoosImg.TabIndex = 5;
			this.btnChoosImg.Text = "اختيار صورة";
			this.btnChoosImg.Click += new System.EventHandler(btnChoosImg_Click);
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(212, 136);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(91, 28);
			this.label5.TabIndex = 0;
			this.label5.Text = "رقم التلفون";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.pic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.tableLayoutPanel1.SetColumnSpan(this.pic, 3);
			this.pic.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pic.Location = new System.Drawing.Point(309, 167);
			this.pic.Name = "pic";
			this.pic.Size = new System.Drawing.Size(247, 151);
			this.pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pic.TabIndex = 1032;
			this.pic.TabStop = false;
			this.openFileDialog1.FileName = "openFileDialog1";
			base.AcceptButton = this.btn_lock;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(675, 368);
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmSettings";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "شاشة العملات";
			base.Shown += new System.EventHandler(frmSettings_Shown);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			this.panelEx1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pic).EndInit();
			base.ResumeLayout(false);
		}
	}
}
