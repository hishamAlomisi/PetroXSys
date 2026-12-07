using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using DevComponents.DotNetBar.Metro.ColorTables;
using dataAcess.Properties;

namespace dataAcess.forms
{
	public class frmActiveSys : BaseForm
	{
		private bool dragging;

		private bool isActive;

		private int xOffset;

		private int yOffset;

		private IContainer components;

		private StyleManager styleManager1;

		private MaskedTextBoxAdv txtActiveKey;

		private TableLayoutPanel tableLayoutPanel1;

		private ButtonX btnActive;

		private ButtonX buttonX2;

		private PictureBox pictureBox1;

		private TableLayoutPanel tableLayoutPanel2;

		private Label label1;

		private Label label2;

		private Label label3;

		private Label lblContact;

		private Label label5;

		private Label label6;

		public frmActiveSys(bool isActive = false)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			this.isActive = isActive;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
		}

		private void frmActiveSys_Load(object sender, EventArgs e)
		{
		}

		private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
		{
			dragging = true;
			xOffset = Cursor.Position.X - base.Location.X;
			yOffset = Cursor.Position.Y - base.Location.Y;
		}

		private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
		{
			if (dragging)
			{
				base.Location = new Point(Cursor.Position.X - xOffset, Cursor.Position.Y - yOffset);
				Update();
			}
		}

		private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
		{
			dragging = false;
		}

		private void buttonX2_Click(object sender, EventArgs e)
		{
			if (isActive)
			{
				Close();
			}
			else if (msg.questionMsg("هل ترغب في اغلاق البرنامج؟"))
			{
				Application.Exit();
			}
		}

		private void activeSystem()
		{
			if (txtActiveKey.Text.Trim() == string.Empty)
			{
				msg.errorMsg("يجب ادخال رمز التفعيل");
				return;
			}
			DateTime dateTime = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", events.cultureInfo);
			string pWD = registeryClass.getPWD(dateTime.Date.ToString("dd/MM/yyyy"));
			if (!txtActiveKey.Text.Contains("$"))
			{
				msg.errorMsg("رمز التفعيل الذي ادخلته غير صحيح");
				dataAcess.Presentation.NativeInputState.Focus(txtActiveKey);
				return;
			}
			string decPWD = registeryClass.getDecPWD(txtActiveKey.Text.Substring(0, txtActiveKey.Text.IndexOf("$")));
			string text = txtActiveKey.Text.Substring(txtActiveKey.Text.IndexOf("$") + 1);
			if (!decPWD.Contains("#"))
			{
				msg.errorMsg("رمز التفعيل الذي ادخلته غير صحيح");
				dataAcess.Presentation.NativeInputState.Focus(txtActiveKey);
				return;
			}
			string text2 = decPWD;
			string text3 = registeryClass.getPWD(text2.Substring(text2.IndexOf("#") + 1)).Trim();
			string registingValue = registeryClass.getRegistingValue("privateKey", autoEncript: false);
			if (registingValue != null && registingValue == registeryClass.getPWD(txtActiveKey.Text.Trim()))
			{
				msg.errorMsg("رمز التفعيل الذي ادخلته منتهي الصلاحية ولايمكنك استخدامه مرة اخرى");
				dataAcess.Presentation.NativeInputState.Focus(txtActiveKey);
				return;
			}
			if (text3 + "$" + text != pWD + "$" + Settings.Default.ourKey)
			{
				msg.errorMsg("رمز التفعيل الذي ادخلته غير صحيح");
				dataAcess.Presentation.NativeInputState.Focus(txtActiveKey);
				return;
			}
			string value = decPWD.Substring(0, decPWD.IndexOf("#"));
			registeryClass.setRegistingValue("privateKey", txtActiveKey.Text.Trim());
			registeryClass.setRegistingValue("enabled", "true");
			registeryClass.setRegistingValue("lastDate", dateTime.Date.ToString("dd/MM/yyyy"));
			registeryClass.setRegistingValue("daysCount", dataTypes.getDouble(value).ToString());
			msg.infMsg("لقد تم تفعيل البرنامج بنجاح\n\nـــــــــــــــــــــــــــــــــــــــــــــــــ\nنشكركم على حسن تفهمكم\nـــــــــــــــــــــــــــــــــــــــــــــــــــــ\n\nخبراء سوفت للبرمجيات", "تهانينا");
			Application.Restart();
		}

		private void buttonX1_Click(object sender, EventArgs e)
		{
			activeSystem();
		}

		private void frmActiveSys_Shown(object sender, EventArgs e)
		{
			btnActive.Enabled = false;
			dataAcess.Presentation.NativeInputState.Focus(txtActiveKey);
			lblContact.Text += Settings.Default.ourContact;
		}

		private void txtActiveKey_TextChanged(object sender, EventArgs e)
		{
			btnActive.Enabled = txtActiveKey.Text.Trim() != string.Empty;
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
			this.components = new System.ComponentModel.Container();
			this.styleManager1 = new DevComponents.DotNetBar.StyleManager(this.components);
			this.txtActiveKey = new DevComponents.DotNetBar.Controls.MaskedTextBoxAdv();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.btnActive = new DevComponents.DotNetBar.ButtonX();
			this.buttonX2 = new DevComponents.DotNetBar.ButtonX();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.lblContact = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			this.tableLayoutPanel2.SuspendLayout();
			base.SuspendLayout();
			this.styleManager1.ManagerStyle = DevComponents.DotNetBar.eStyle.Office2010Blue;
			this.styleManager1.MetroColorParameters = new DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters(System.Drawing.Color.White, System.Drawing.Color.FromArgb(43, 87, 154));
			this.txtActiveKey.BackgroundStyle.Class = "TextBoxBorder";
			this.txtActiveKey.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txtActiveKey.ButtonClear.Visible = true;
			this.tableLayoutPanel1.SetColumnSpan(this.txtActiveKey, 2);
			this.txtActiveKey.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtActiveKey.FocusHighlightColor = System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtActiveKey.FocusHighlightEnabled = true;
			this.txtActiveKey.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.txtActiveKey.Location = new System.Drawing.Point(15, 319);
			this.txtActiveKey.Margin = new System.Windows.Forms.Padding(15, 3, 15, 3);
			this.txtActiveKey.Name = "txtActiveKey";
			this.txtActiveKey.Padding = new System.Windows.Forms.Padding(3);
			this.txtActiveKey.ResetOnSpace = false;
			this.txtActiveKey.Size = new System.Drawing.Size(395, 25);
			this.txtActiveKey.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.txtActiveKey.TabIndex = 4;
			this.txtActiveKey.Text = "";
			this.txtActiveKey.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtActiveKey.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludePrompt;
			this.txtActiveKey.UseSystemPasswordChar = true;
			this.txtActiveKey.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty;
			this.txtActiveKey.WatermarkText = "رمز التفعيل";
			this.txtActiveKey.TextChanged += new System.EventHandler(txtActiveKey_TextChanged);
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.Controls.Add(this.txtActiveKey, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.btnActive, 0, 3);
			this.tableLayoutPanel1.Controls.Add(this.buttonX2, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.pictureBox1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 4;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 26.36364f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 73.63636f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(425, 390);
			this.tableLayoutPanel1.TabIndex = 5;
			this.btnActive.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnActive.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnActive.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnActive.Enabled = false;
			this.btnActive.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.btnActive.Location = new System.Drawing.Point(116, 350);
			this.btnActive.Name = "btnActive";
			this.btnActive.Size = new System.Drawing.Size(95, 37);
			this.btnActive.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnActive.TabIndex = 5;
			this.btnActive.Text = "تفعــيل";
			this.btnActive.Click += new System.EventHandler(buttonX1_Click);
			this.buttonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.buttonX2.Location = new System.Drawing.Point(15, 350);
			this.buttonX2.Margin = new System.Windows.Forms.Padding(3, 3, 15, 3);
			this.buttonX2.Name = "buttonX2";
			this.buttonX2.Size = new System.Drawing.Size(95, 34);
			this.buttonX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX2.TabIndex = 5;
			this.buttonX2.Text = "اغـــلاق";
			this.buttonX2.Click += new System.EventHandler(buttonX2_Click);
			this.tableLayoutPanel1.SetColumnSpan(this.pictureBox1, 2);
			this.pictureBox1.Location = new System.Drawing.Point(3, 3);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(419, 77);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 6;
			this.pictureBox1.TabStop = false;
			this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(pictureBox1_MouseDown);
			this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(pictureBox1_MouseMove);
			this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(pictureBox1_MouseUp);
			this.tableLayoutPanel2.ColumnCount = 1;
			this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel2, 2);
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.label2, 0, 1);
			this.tableLayoutPanel2.Controls.Add(this.label3, 0, 2);
			this.tableLayoutPanel2.Controls.Add(this.lblContact, 0, 3);
			this.tableLayoutPanel2.Controls.Add(this.label5, 0, 4);
			this.tableLayoutPanel2.Controls.Add(this.label6, 0, 5);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 86);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 6;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(419, 227);
			this.tableLayoutPanel2.TabIndex = 7;
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("PT Bold Heading", 10f);
			this.label1.Location = new System.Drawing.Point(3, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(413, 25);
			this.label1.TabIndex = 0;
			this.label1.Text = "شركة خبراء سوفت ترحب بكم وتشكركم على استخدام انظمتها وبرامجها";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("PT Bold Heading", 8f);
			this.label2.ForeColor = System.Drawing.Color.Maroon;
			this.label2.Location = new System.Drawing.Point(3, 40);
			this.label2.Margin = new System.Windows.Forms.Padding(3, 15, 3, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(413, 19);
			this.label2.TabIndex = 0;
			this.label2.Text = "- يجب عليك الحصول على رمز التفعيل لترخيص عمل الى البرنامج على هذا الجهاز";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("PT Bold Heading", 8f);
			this.label3.Location = new System.Drawing.Point(3, 64);
			this.label3.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(413, 19);
			this.label3.TabIndex = 0;
			this.label3.Text = "- يمكنك الحصول على رمز التفعيل بالتواصل مع إدارة شركة خبراء سوفت";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblContact.AutoSize = true;
			this.lblContact.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblContact.Font = new System.Drawing.Font("PT Bold Heading", 8f);
			this.lblContact.Location = new System.Drawing.Point(3, 88);
			this.lblContact.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
			this.lblContact.Name = "lblContact";
			this.lblContact.Size = new System.Drawing.Size(413, 19);
			this.lblContact.TabIndex = 0;
			this.lblContact.Text = "- التواصل بالارقام التالية : ";
			this.lblContact.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("PT Bold Heading", 8f);
			this.label5.Location = new System.Drawing.Point(3, 112);
			this.label5.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(413, 19);
			this.label5.TabIndex = 0;
			this.label5.Text = "- او زيارة مقر الشركة : صنعاء - شارع الاربعين - تقاطع شارع الاصبحي";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.label6.Font = new System.Drawing.Font("PT Bold Heading", 8f);
			this.label6.Location = new System.Drawing.Point(3, 208);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(413, 19);
			this.label6.TabIndex = 0;
			this.label6.Text = "عند حصولك على رمز التفعيل قم بإدخالة في مربع النص اسفل واضغط على زر تفعيــل";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.SystemColors.Control;
			base.ClientSize = new System.Drawing.Size(425, 390);
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmActiveSys";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "تسجيل الدخول";
			base.Load += new System.EventHandler(frmActiveSys_Load);
			base.Shown += new System.EventHandler(frmActiveSys_Shown);
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel2.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
