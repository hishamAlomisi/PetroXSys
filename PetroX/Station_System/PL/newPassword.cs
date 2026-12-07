using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class newPassword : dataAcess.BaseForm
	{
		private cls_login bl = new cls_login();

		private int userID;

		private string res;

		private string UserName;

		private string groupid;

		private string groupName;

		private cls_encryption enc = new cls_encryption();

		private IContainer components;

		private TextBox txt_newPassword;

		private Label label1;

		private TextBox txt_com_password;

		private Label label2;

		private Button btn_close;

		private Button btn_accept;

		public newPassword()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		public newPassword(int userid, string userName, string gropid1, string gName)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			userID = userid;
			UserName = userName;
			groupid = gropid1;
			groupName = gName;
		}

		private void btn_accept_Click(object sender, EventArgs e)
		{
			if (!(txt_newPassword.Text != "") || !(txt_com_password.Text != ""))
			{
				MessageBox.Show("لايمكن وضع قيم فارغة", "تعيين كلمة مرور", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (!txt_newPassword.Text.Equals(txt_com_password.Text))
			{
				MessageBox.Show("كلمة المرور غير متطابقة", "تعيين كلمة مرور", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(txt_com_password);
				return;
			}
			res = bl.updatePassword(enc.getPWD(txt_newPassword.Text), userID);
			if (dataTypes.getInt(res) <= -1)
			{
				MessageBox.Show("خطأ في تعيين كلمة المرور", "تعيين كلمة مرور", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			clsSettings.userID = "0";
			Program.groupUser_id = 0;
			MessageBox.Show("تمت العملية بنجاح", "تعيين كلمة مرور", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			clsSettings.userID = userID.ToString();
			Program.groupUser_id = dataTypes.getInt(groupid);
			clsSettings.userName = UserName;
			clsSettings.userGroupName = groupName;
			Form form = new frm_container();
			Hide();
			form.ShowDialog();
			Close();
		}

		private void btn_close_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void newPassword_Load(object sender, EventArgs e)
		{
			dataAcess.Presentation.NativeInputState.Focus(txt_newPassword);
		}

		private void txt_newPassword_Enter(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.SpringGreen;
		}

		private void txt_newPassword_Leave(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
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
			this.txt_newPassword = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.txt_com_password = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.btn_close = new System.Windows.Forms.Button();
			this.btn_accept = new System.Windows.Forms.Button();
			base.SuspendLayout();
			this.txt_newPassword.Location = new System.Drawing.Point(150, 11);
			this.txt_newPassword.Margin = new System.Windows.Forms.Padding(2);
			this.txt_newPassword.Name = "txt_newPassword";
			this.txt_newPassword.PasswordChar = '*';
			this.txt_newPassword.Size = new System.Drawing.Size(212, 24);
			this.txt_newPassword.TabIndex = 0;
			this.txt_newPassword.Enter += new System.EventHandler(txt_newPassword_Enter);
			this.txt_newPassword.Leave += new System.EventHandler(txt_newPassword_Leave);
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(7, 14);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(143, 17);
			this.label1.TabIndex = 1;
			this.label1.Text = "كلمة المرور الجديدة: ";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.txt_com_password.Location = new System.Drawing.Point(150, 34);
			this.txt_com_password.Margin = new System.Windows.Forms.Padding(2);
			this.txt_com_password.Name = "txt_com_password";
			this.txt_com_password.PasswordChar = '*';
			this.txt_com_password.Size = new System.Drawing.Size(213, 24);
			this.txt_com_password.TabIndex = 1;
			this.txt_com_password.Enter += new System.EventHandler(txt_newPassword_Enter);
			this.txt_com_password.Leave += new System.EventHandler(txt_newPassword_Leave);
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(11, 37);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(137, 17);
			this.label2.TabIndex = 1;
			this.label2.Text = "تأكيــــد كلمة المرور:";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btn_close.Image = Station_System.Properties.Resources.Delete;
			this.btn_close.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_close.Location = new System.Drawing.Point(262, 63);
			this.btn_close.Margin = new System.Windows.Forms.Padding(2);
			this.btn_close.Name = "btn_close";
			this.btn_close.Size = new System.Drawing.Size(101, 38);
			this.btn_close.TabIndex = 3;
			this.btn_close.Text = "الغاء الأمر";
			this.btn_close.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_close.UseVisualStyleBackColor = true;
			this.btn_close.Click += new System.EventHandler(btn_close_Click);
			this.btn_accept.Image = Station_System.Properties.Resources.OK1;
			this.btn_accept.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_accept.Location = new System.Drawing.Point(150, 63);
			this.btn_accept.Margin = new System.Windows.Forms.Padding(2);
			this.btn_accept.Name = "btn_accept";
			this.btn_accept.Size = new System.Drawing.Size(108, 38);
			this.btn_accept.TabIndex = 2;
			this.btn_accept.Text = "موافق";
			this.btn_accept.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_accept.UseVisualStyleBackColor = true;
			this.btn_accept.Click += new System.EventHandler(btn_accept_Click);
			base.AcceptButton = this.btn_accept;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(372, 115);
			base.ControlBox = false;
			base.Controls.Add(this.btn_close);
			base.Controls.Add(this.btn_accept);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.txt_com_password);
			base.Controls.Add(this.txt_newPassword);
			this.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Margin = new System.Windows.Forms.Padding(2);
			base.Name = "newPassword";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "تعيين كلمةمرور جديدة";
			base.Load += new System.EventHandler(newPassword_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
