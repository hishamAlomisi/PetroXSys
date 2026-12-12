using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Windows.Forms;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;
using dataAcess.Properties;

namespace Station_System.PL
{
	public class frm_databaseBackUp : dataAcess.BaseForm
	{
		private string Path;

		private bool isstart;

		private bool sendEmail;

		private bool canceld;

		private string result;

		private string mgg;

		private cls_encryption enc = new cls_encryption();

		private IContainer components;

		private ProgressBar progressBar1;

		private Label label1;

		private Timer timer1;

		private BackgroundWorker backgroundWorker1;

		private IDisposable workerProgress;

		private TableLayoutPanel tableLayoutPanel1;

		private Button button1;

		public frm_databaseBackUp(string pathe)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			Path = pathe;
			isstart = false;
			sendEmail = false;
			canceld = false;
			backgroundWorker1.Disposed += dodd;
			backgroundWorker1.RunWorkerAsync();
		}

		private void createBackup(string path)
		{
			try
			{
				if (!path.Contains("جاري انشاء"))
				{
					canceld = false;
					isstart = false;
					result = Program.dal.ExecuteCommandCustom("use master; backup database " + dataAcess.Properties.Settings.Default.database + " to Disk='" + path + ".bak';");
					object[] array = new object[13]
					{
						"use ",
						dataAcess.Properties.Settings.Default.database,
						";insert into tblBackups values('",
						path,
						".bak','",
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null
					};
					array[5] = BusinessDate.SqlText(DateTime.Now);
					array[6] = "','";
					array[7] = dataAcess.Properties.Settings.Default.database;
					array[8] = "',";
					array[9] = clsSettings.userID;
					array[10] = ",'";
					array[11] = BusinessDate.SqlTimestamp(DateTime.Now);
					array[12] = "')";
					result = Program.dal.ExecuteCommandCustom(string.Concat(array));
					isstart = true;
				}
			}
			catch (Exception ex)
			{
				isstart = false;
				MessageBox.Show(ex.Message + "\n___________________\n" + ex.StackTrace, "نسخ احتياطي", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
			}
			finally
			{
				sendEmail = false;
				backgroundWorker1.Dispose();
			}
		}

		private void frm_databaseBackUp_Load(object sender, EventArgs e)
		{
			if (backgroundWorker1.IsBusy)
				workerProgress = dataAcess.Presentation.OperationProgress.Begin(this, label1.Text);
		}

		public void email_send(string backup_path)
		{
			try
			{
				sendEmail = true;
				isstart = false;
				canceld = false;
				SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
				smtpClient.EnableSsl = true;
				smtpClient.Credentials = new NetworkCredential(Station_System.Properties.Settings.Default.SenderEmail, enc.getPWD(Station_System.Properties.Settings.Default.senderPWD));
				Attachment attachment = new Attachment(backup_path, "application/octet-stream");
				ContentDisposition contentDisposition = attachment.ContentDisposition;
				contentDisposition.CreationDate = File.GetCreationTime(backup_path);
				contentDisposition.ModificationDate = File.GetLastWriteTime(backup_path);
				contentDisposition.ReadDate = File.GetLastAccessTime(backup_path);
				smtpClient.Timeout = 1000000;
				MailMessage mailMessage = new MailMessage(Station_System.Properties.Settings.Default.SenderEmail, Station_System.Properties.Settings.Default.ReciverEmal)
				{
					Subject = "نسخة احتياطية من قاعدة البيانات (" + dataAcess.Properties.Settings.Default.arabicName + ")",
					Body = "نسخة احتياطية من قاعدة البيانات"
				};
				mailMessage.Attachments.Add(attachment);
				smtpClient.Send(mailMessage);
				isstart = true;
			}
			catch (Exception ex)
			{
				isstart = false;
				MessageBox.Show(ex.Message + "\n___________________\n" + ex.StackTrace, "نسخ احتياطي", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
			}
			finally
			{
				sendEmail = true;
				backgroundWorker1.Dispose();
			}
		}

		private void progressBar1_Click(object sender, EventArgs e)
		{
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
		}

		private void progressBar1_ParentChanged(object sender, EventArgs e)
		{
		}

		private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
		{
			if (sendEmail)
			{
				email_send(Path + ".bak");
			}
			else
			{
				createBackup(Path);
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("هل ترغب في الغاء عملية النسخ الاحتياطي؟", "تنبيه!!", MessageBoxButtons.YesNo, MessageBoxIcon.Hand) == DialogResult.Yes)
			{
				canceld = true;
				backgroundWorker1.Dispose();
			}
		}

		private void dodd(object sender, EventArgs e)
		{
			if (canceld)
			{
				Close();
			}
		}

		private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
		{
		}

		private void send()
		{
			if (Program.dal.CheckNet())
			{
				sendEmail = true;
				backgroundWorker1.RunWorkerAsync();
				workerProgress = dataAcess.Presentation.OperationProgress.Begin(this, "جاري إرسال النسخة الاحتياطية ...");
			}
			else if (MessageBox.Show("لايوجد اتصال بالأنترنت", "خطأ", MessageBoxButtons.RetryCancel, MessageBoxIcon.Hand) == DialogResult.Retry)
			{
				send();
			}
			else
			{
				Close();
			}
		}

		private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			workerProgress?.Dispose();
			workerProgress = null;
			if (!isstart)
			{
				if (sendEmail)
				{
					if (MessageBox.Show("تمت انشاء نسخة احتياطية محلية\n___________________\nولكن لم يتم ارسال النسخة الى البريد الالكتروني\n ربما قد يكون هناك مشكلة في الاتصال بشبكة الانترنت او ان الانترنت ضعيف\n_________\n\nاضغط على Retry لاعادة المحاولة", "نسخ احتياطي", MessageBoxButtons.RetryCancel, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading) == DialogResult.Retry)
					{
						send();
						return;
					}
				}
				else if (!Path.Contains("جاري انشاء"))
				{
					MessageBox.Show("يوجد خطأ في عملية النسخ الاحتياطي", "نسخ احتياطي", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
				}
				Close();
			}
			else
			{
				if (sendEmail)
				{
					mgg = "تم ارسال نسخة احتياطية الى البريد الالكتروني";
				}
				else
				{
					mgg = "تمت العملية بنجاح";
				}
				MessageBox.Show(mgg, "نسخ احتياطي", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
				if (Station_System.Properties.Settings.Default.SenderEmail.Trim() != "" && Station_System.Properties.Settings.Default.senderPWD.Trim() != "" && Station_System.Properties.Settings.Default.ReciverEmal.Trim() != "" && !sendEmail && MessageBox.Show("هل ترغب في ارسال النسخة الاحتياطية الى البريد الالكتروني؟\n\n " + Station_System.Properties.Settings.Default.ReciverEmal, "نسخ احتياطي", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading) == DialogResult.Yes)
				{
					label1.Text = "جاري ارسال النسخة الاحتياطية الى البريد الالكتروني ...";
					send();
				}
				else
				{
					Close();
				}
			}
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
			this.components = new System.ComponentModel.Container();
			this.progressBar1 = new System.Windows.Forms.ProgressBar();
			this.label1 = new System.Windows.Forms.Label();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.button1 = new System.Windows.Forms.Button();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.progressBar1.Location = new System.Drawing.Point(25, 35);
			this.progressBar1.Margin = new System.Windows.Forms.Padding(20, 3, 20, 3);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new System.Drawing.Size(349, 23);
			this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
			this.progressBar1.TabIndex = 0;
			this.progressBar1.Click += new System.EventHandler(progressBar1_Click);
			this.progressBar1.ParentChanged += new System.EventHandler(progressBar1_ParentChanged);
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Right;
			this.label1.Location = new System.Drawing.Point(110, 15);
			this.label1.Margin = new System.Windows.Forms.Padding(3, 0, 20, 0);
			this.label1.Name = "label1";
			this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.label1.Size = new System.Drawing.Size(264, 17);
			this.label1.TabIndex = 1;
			this.label1.Text = "جاري انشاء نسخة احتياطية لقاعدة البيانات...";
			this.timer1.Tick += new System.EventHandler(timer1_Tick);
			this.backgroundWorker1.WorkerSupportsCancellation = true;
			this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(backgroundWorker1_DoWork);
			this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(backgroundWorker1_ProgressChanged);
			this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(backgroundWorker1_RunWorkerCompleted);
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.Controls.Add(this.progressBar1, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.button1, 1, 1);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(5, 15, 5, 0);
			this.tableLayoutPanel1.RowCount = 3;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(460, 81);
			this.tableLayoutPanel1.TabIndex = 2;
			this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.button1.Location = new System.Drawing.Point(397, 35);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(55, 23);
			this.button1.TabIndex = 2;
			this.button1.Text = "الغاء";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(460, 81);
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Name = "frm_databaseBackUp";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "frm_databaseBackUp";
			base.Load += new System.EventHandler(frm_databaseBackUp_Load);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
