using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_ChangePassword : dataAcess.BaseForm
	{
		private cls_login bl = new cls_login();

		private string res;

		private string oldPass;

		private cls_encryption enc = new cls_encryption();

		private IContainer components;

		private TextBox txt_frm_ChangePassword;

		private Label label1;

		private TextBox txt_com_password;

		private Label label2;

		private Button btn_close;

		private Button btn_accept;

		private TextBox txt_oldPass;

		private Label label3;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		public frm_ChangePassword()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void btn_accept_Click(object sender, EventArgs e)
		{
			if (!(txt_frm_ChangePassword.Text != "") || !(txt_com_password.Text != ""))
			{
				MessageBox.Show("لايمكن وضع قيم فارغة", "تعيين كلمة مرور", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (!txt_frm_ChangePassword.Text.Equals(txt_com_password.Text))
			{
				MessageBox.Show("كلمة المرور غير متطابقة", "تعيين كلمة مرور", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(txt_com_password);
				return;
			}
			if (!oldPass.Equals(enc.getPWD(txt_oldPass.Text)))
			{
				MessageBox.Show("كلمة المرور القديمة غير صحيحة", "تعيين كلمة مرور", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(txt_oldPass);
				return;
			}
			res = bl.updatePassword(enc.getPWD(txt_frm_ChangePassword.Text), dataTypes.getInt(clsSettings.userID));
			if (Convert.ToInt16(res) > -1)
			{
				MessageBox.Show("تمت العملية بنجاح", "تعيين كلمة مرور", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				Close();
			}
			else
			{
				MessageBox.Show("خطأ في تعيين كلمة المرور", "تعيين كلمة مرور", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void btn_close_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void frm_ChangePassword_Load(object sender, EventArgs e)
		{
		}

		private void frm_ChangePassword_Shown(object sender, EventArgs e)
		{
			try
			{
				oldPass = Requests.getData("select userpassword from tblusers where id='" + clsSettings.userID + "'").Rows[0][0].ToString();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_ChangePassword));
			this.txt_frm_ChangePassword = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.txt_com_password = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.btn_close = new System.Windows.Forms.Button();
			this.btn_accept = new System.Windows.Forms.Button();
			this.txt_oldPass = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			base.SuspendLayout();
			resources.ApplyResources(this.txt_frm_ChangePassword, "txt_frm_ChangePassword");
			this.txt_frm_ChangePassword.Name = "txt_frm_ChangePassword";
			resources.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			resources.ApplyResources(this.txt_com_password, "txt_com_password");
			this.txt_com_password.Name = "txt_com_password";
			resources.ApplyResources(this.label2, "label2");
			this.label2.Name = "label2";
			this.btn_close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			resources.ApplyResources(this.btn_close, "btn_close");
			this.btn_close.Image = Station_System.Properties.Resources.Delete;
			this.btn_close.Name = "btn_close";
			this.btn_close.UseVisualStyleBackColor = true;
			this.btn_close.Click += new System.EventHandler(btn_close_Click);
			resources.ApplyResources(this.btn_accept, "btn_accept");
			this.btn_accept.Image = Station_System.Properties.Resources.OK1;
			this.btn_accept.Name = "btn_accept";
			this.btn_accept.UseVisualStyleBackColor = true;
			this.btn_accept.Click += new System.EventHandler(btn_accept_Click);
			resources.ApplyResources(this.txt_oldPass, "txt_oldPass");
			this.txt_oldPass.Name = "txt_oldPass";
			resources.ApplyResources(this.label3, "label3");
			this.label3.Name = "label3";
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			resources.ApplyResources(this.groupBox4, "groupBox4");
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.TabStop = false;
			resources.ApplyResources(this.groupBox3, "groupBox3");
			this.groupBox3.Controls.Add(this.txt_com_password);
			this.groupBox3.Controls.Add(this.btn_close);
			this.groupBox3.Controls.Add(this.btn_accept);
			this.groupBox3.Controls.Add(this.txt_frm_ChangePassword);
			this.groupBox3.Controls.Add(this.txt_oldPass);
			this.groupBox3.Controls.Add(this.label2);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Controls.Add(this.label3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.TabStop = false;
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
			base.AcceptButton = this.btn_accept;
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ControlBox = false;
			base.Controls.Add(this.groupBox4);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Name = "frm_ChangePassword";
			base.Load += new System.EventHandler(frm_ChangePassword_Load);
			base.Shown += new System.EventHandler(frm_ChangePassword_Shown);
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
