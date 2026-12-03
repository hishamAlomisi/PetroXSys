using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using dataAcess;

namespace forms
{
	public class frm_databaseBackUp : BaseForm
	{
		private string Path;

		private IContainer components;

		private ProgressBar progressBar1;

		private Label lbl_percent;

		private Label label1;

		private Timer timer1;

		public frm_databaseBackUp(string pathe)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			Path = pathe;
		}

		private void frm_databaseBackUp_Load(object sender, EventArgs e)
		{
			progressBar1.Value = 0;
			try
			{
				label1.Text = Path;
				timer1.Start();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void progressBar1_Click(object sender, EventArgs e)
		{
		}

		private void progressBar1_ParentChanged(object sender, EventArgs e)
		{
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			progressBar1.Invoke((MethodInvoker)delegate
			{
				if (progressBar1.Value >= progressBar1.Maximum)
				{
					timer1.Stop();
					Close();
				}
				else
				{
					progressBar1.Value += 10;
					progressBar1.Update();
				}
				lbl_percent.Invoke((MethodInvoker)delegate
				{
					lbl_percent.Text = progressBar1.Value + "%";
				});
			});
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
			this.progressBar1 = new System.Windows.Forms.ProgressBar();
			this.lbl_percent = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			base.SuspendLayout();
			this.progressBar1.Location = new System.Drawing.Point(12, 36);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new System.Drawing.Size(456, 23);
			this.progressBar1.TabIndex = 0;
			this.progressBar1.Click += new System.EventHandler(progressBar1_Click);
			this.progressBar1.ParentChanged += new System.EventHandler(progressBar1_ParentChanged);
			this.lbl_percent.AutoSize = true;
			this.lbl_percent.Location = new System.Drawing.Point(480, 39);
			this.lbl_percent.Name = "lbl_percent";
			this.lbl_percent.Size = new System.Drawing.Size(30, 17);
			this.lbl_percent.TabIndex = 1;
			this.lbl_percent.Text = "0%";
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(201, 5);
			this.label1.Name = "label1";
			this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.label1.Size = new System.Drawing.Size(264, 17);
			this.label1.TabIndex = 1;
			this.label1.Text = "جاري انشاء نسخة احتياطية لقاعدة البيانات...";
			this.timer1.Tick += new System.EventHandler(timer1_Tick);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(519, 68);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.lbl_percent);
			base.Controls.Add(this.progressBar1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Name = "frm_databaseBackUp";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "frm_databaseBackUp";
			base.Load += new System.EventHandler(frm_databaseBackUp_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
