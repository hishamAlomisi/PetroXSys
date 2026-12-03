using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using dataAcess;
using dataAcess.Properties;

namespace Station_System.Settings
{
	public class frm_RestoreData : dataAcess.BaseForm
	{
		private SqlConnection con = new SqlConnection("Data Source=" + dataAcess.Properties.Settings.Default.server + ";database=master;Integrated Security=" + dataAcess.Properties.Settings.Default.databaseAuth);

		private SqlCommand cmd;

		private string result;

		private IContainer components;

		private TextBox txt_pathe;

		private Button btn_Brows;

		private Button button2;

		private Button btn_Create;

		private Label label1;

		private OpenFileDialog openFileDialog1;

		public frm_RestoreData()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{
			if (!txt_pathe.Text.Equals(""))
			{
				btn_Create.Enabled = true;
			}
			else
			{
				btn_Create.Enabled = false;
			}
		}

		private void btn_Brows_Click(object sender, EventArgs e)
		{
			if (openFileDialog1.ShowDialog() == DialogResult.OK)
			{
				txt_pathe.Text = openFileDialog1.FileName;
			}
		}

		private void btn_Create_Click(object sender, EventArgs e)
		{
			try
			{
				cmd = new SqlCommand("ALTER Database " + dataAcess.Properties.Settings.Default.database + " SET OFFLINE WITH ROLLBACK IMMEDIATE; Restore Database " + dataAcess.Properties.Settings.Default.database + " from disk='" + openFileDialog1.FileName + "'", con);
				con.Open();
				result = cmd.ExecuteNonQuery().ToString();
				con.Close();
				MessageBox.Show(" تمت العملية بنجاح", "استعادة نسخة احتياطية لقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				Application.Restart();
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
			this.txt_pathe = new System.Windows.Forms.TextBox();
			this.btn_Brows = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.btn_Create = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			base.SuspendLayout();
			this.txt_pathe.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.txt_pathe.Location = new System.Drawing.Point(126, 71);
			this.txt_pathe.Name = "txt_pathe";
			this.txt_pathe.ReadOnly = true;
			this.txt_pathe.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.txt_pathe.Size = new System.Drawing.Size(473, 24);
			this.txt_pathe.TabIndex = 0;
			this.txt_pathe.TextChanged += new System.EventHandler(textBox1_TextChanged);
			this.btn_Brows.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.btn_Brows.Location = new System.Drawing.Point(605, 71);
			this.btn_Brows.Name = "btn_Brows";
			this.btn_Brows.Size = new System.Drawing.Size(86, 24);
			this.btn_Brows.TabIndex = 1;
			this.btn_Brows.Text = "فتح";
			this.btn_Brows.UseVisualStyleBackColor = true;
			this.btn_Brows.Click += new System.EventHandler(btn_Brows_Click);
			this.button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.button2.Location = new System.Drawing.Point(593, 148);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(105, 33);
			this.button2.TabIndex = 1;
			this.button2.Text = "خروج";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button1_Click);
			this.btn_Create.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.btn_Create.Enabled = false;
			this.btn_Create.Location = new System.Drawing.Point(358, 148);
			this.btn_Create.Name = "btn_Create";
			this.btn_Create.Size = new System.Drawing.Size(229, 33);
			this.btn_Create.TabIndex = 1;
			this.btn_Create.Text = "استعادة الان";
			this.btn_Create.UseVisualStyleBackColor = true;
			this.btn_Create.Click += new System.EventHandler(btn_Create_Click);
			this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(123, 34);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(234, 17);
			this.label1.TabIndex = 2;
			this.label1.Text = "قم بتحديد مسار النسخة الاحتياطية";
			this.openFileDialog1.FileName = "openFileDialog1";
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(760, 243);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.btn_Create);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.btn_Brows);
			base.Controls.Add(this.txt_pathe);
			this.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "frm_RestoreData";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "انشاء نسخة احتياطية";
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
