using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.PL
{
	public class frm_sendToEmail : dataAcess.BaseForm
	{
		private string back_path;

		private bool result;

		private int x;

		private IContainer components;

		private Label label3;

		private TextBox txt_to_email;

		private BackgroundWorker backgroundWorker1;

		private IDisposable workerProgress;

		private ProgressBar progressBar1;

		private Button btn_click;

		private Label lbl_progress;

		public frm_sendToEmail()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		public frm_sendToEmail(string path)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			back_path = path;
		}

		private void frm_sendToEmail_Load(object sender, EventArgs e)
		{
			txt_to_email.Text = "ameer77528@gmail.com";
			label3.Text = "hisham77528@gmail.com";
		}

		private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
		{
			email_send(back_path);
		}

		private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			workerProgress?.Dispose();
			workerProgress = null;
			progressBar1.Visible = false;
			lbl_progress.Enabled = false;
			lbl_progress.Text = "";
			btn_click.Enabled = true;
			if (result)
			{
				MessageBox.Show("تمت العملية بنجاح");
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (x == 0)
			{
				send();
				x++;
			}
			else if (MessageBox.Show("لقد قمت بارسال نسخة منذ لحظات\n هل ترغب في ارسال النسخة مرة\u064b اخرى ؟", "نسخ احتياطي", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				send();
			}
		}

		public void email_send(string backup_path)
		{
			try
			{
				SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
				smtpClient.EnableSsl = true;
				smtpClient.Credentials = new NetworkCredential(label3.Text, "775288883hisham");
				MailMessage mailMessage = new MailMessage(label3.Text, txt_to_email.Text)
				{
					Subject = "نسخة احتياطية من قاعدة البيانات",
					Body = "نسخة احتياطية من قاعدة البيانات"
				};
				mailMessage.Attachments.Add(new Attachment(backup_path));
				smtpClient.Send(mailMessage);
				result = true;
			}
			catch (Exception ex)
			{
				result = false;
				MessageBox.Show(ex.Message);
			}
			finally
			{
				backgroundWorker1.Dispose();
			}
		}

		private void send()
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				back_path = openFileDialog.FileName;
				progressBar1.Visible = true;
				lbl_progress.Enabled = true;
				lbl_progress.Text = "جاري ارسال النسخة الاحتياطية الى الايميل .....";
				btn_click.Enabled = false;
				backgroundWorker1.RunWorkerAsync();
				workerProgress = dataAcess.Presentation.OperationProgress.Begin(this, "جاري إرسال النسخة الاحتياطية ...");
			}
		}

		private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
		{
			progressBar1.Value = e.ProgressPercentage;
			lbl_progress.Text = progressBar1.Value + "%";
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing) workerProgress?.Dispose();
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.label3 = new System.Windows.Forms.Label();
			this.txt_to_email = new System.Windows.Forms.TextBox();
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.progressBar1 = new System.Windows.Forms.ProgressBar();
			this.btn_click = new System.Windows.Forms.Button();
			this.lbl_progress = new System.Windows.Forms.Label();
			base.SuspendLayout();
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(177, 62);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(42, 17);
			this.label3.TabIndex = 0;
			this.label3.Text = "label1";
			this.txt_to_email.Location = new System.Drawing.Point(145, 94);
			this.txt_to_email.Name = "txt_to_email";
			this.txt_to_email.Size = new System.Drawing.Size(100, 24);
			this.txt_to_email.TabIndex = 1;
			this.backgroundWorker1.WorkerReportsProgress = true;
			this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(backgroundWorker1_DoWork);
			this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(backgroundWorker1_ProgressChanged);
			this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(backgroundWorker1_RunWorkerCompleted);
			this.progressBar1.Location = new System.Drawing.Point(87, 233);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new System.Drawing.Size(391, 23);
			this.progressBar1.TabIndex = 2;
			this.btn_click.Location = new System.Drawing.Point(213, 289);
			this.btn_click.Name = "btn_click";
			this.btn_click.Size = new System.Drawing.Size(75, 23);
			this.btn_click.TabIndex = 3;
			this.btn_click.Text = "button1";
			this.btn_click.UseVisualStyleBackColor = true;
			this.btn_click.Click += new System.EventHandler(button1_Click);
			this.lbl_progress.AutoSize = true;
			this.lbl_progress.Location = new System.Drawing.Point(84, 213);
			this.lbl_progress.Name = "lbl_progress";
			this.lbl_progress.Size = new System.Drawing.Size(42, 17);
			this.lbl_progress.TabIndex = 0;
			this.lbl_progress.Text = "label1";
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(543, 385);
			base.Controls.Add(this.btn_click);
			base.Controls.Add(this.progressBar1);
			base.Controls.Add(this.txt_to_email);
			base.Controls.Add(this.lbl_progress);
			base.Controls.Add(this.label3);
			base.Name = "frm_sendToEmail";
			this.Text = "frm_sendToEmail";
			base.Load += new System.EventHandler(frm_sendToEmail_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
