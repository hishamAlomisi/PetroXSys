using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.PL
{
	public class frm_connectionMessage : dataAcess.BaseForm
	{
		private IContainer components;

		private Button button1;

		private Label label1;

		public frm_connectionMessage(string msg)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			label1.Text = msg;
		}

		private void frm_connectionMessage_Load(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
			Application.Restart();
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
			this.button1 = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			base.SuspendLayout();
			this.button1.Location = new System.Drawing.Point(221, 103);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 33);
			this.button1.TabIndex = 0;
			this.button1.Text = "ok";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(21, 45);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(42, 17);
			this.label1.TabIndex = 1;
			this.label1.Text = "label1";
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(526, 148);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.button1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "frm_connectionMessage";
			this.Text = "frm_connectionMessage";
			base.Load += new System.EventHandler(frm_connectionMessage_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
