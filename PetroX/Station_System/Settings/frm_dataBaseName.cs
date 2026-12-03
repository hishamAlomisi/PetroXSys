using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using dataAcess;
using dataAcess.Properties;

namespace Station_System.Settings
{
	public class frm_dataBaseName : dataAcess.BaseForm
	{
		private IContainer components;

		private Label label1;

		private TextBox textBox1;

		private Button button1;

		public frm_dataBaseName()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void frm_dataBaseName_Load(object sender, EventArgs e)
		{
			textBox1.Text = dataAcess.Properties.Settings.Default.server + "\\" + dataAcess.Properties.Settings.Default.database;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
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
			this.label1 = new System.Windows.Forms.Label();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(7, 17);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(137, 17);
			this.label1.TabIndex = 0;
			this.label1.Text = "مسار قاعدة البيانات";
			this.textBox1.Enabled = false;
			this.textBox1.Location = new System.Drawing.Point(10, 43);
			this.textBox1.Name = "textBox1";
			this.textBox1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.textBox1.Size = new System.Drawing.Size(407, 24);
			this.textBox1.TabIndex = 1;
			this.button1.Location = new System.Drawing.Point(185, 91);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(94, 35);
			this.button1.TabIndex = 2;
			this.button1.Text = "انهاء";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(431, 138);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "frm_dataBaseName";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "اسم قاعدة البيانات";
			base.Load += new System.EventHandler(frm_dataBaseName_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
