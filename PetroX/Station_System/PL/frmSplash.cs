using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Station_System.BL;
using dataAcess;
using dataAcess.Properties;
using dataAcess.forms;

namespace Station_System.PL
{
	public class frmSplash : dataAcess.BaseForm
	{
		private string tec = "جاري تهيئة البيانات";

		private string tec2 = "";

		private IContainer components;

		private PetroXLoadingBar circularProgress1;

		private BackgroundWorker backgroundWorker1;

		private Label label1;

		private Timer timer1;

		public frmSplash()
		{
			InitializeComponent();
			if (!PetroXBrand.IsDesignMode(this))
			{
				dataAcess.Properties.Settings.Default.ourKey = "HGSSALSE";
				dataAcess.Properties.Settings.Default.Save();
				layoutSettings.checkTableLay(this);
			}
		}

		private void showActive()
		{
			Form form = new frmActiveSys();
			Hide();
			form.ShowDialog();
			Close();
		}

		private async void checkData()
		{
			try
			{
				if (!registeryClass.checkActivity())
				{
					showActive();
					return;
				}
				registeryClass.initalSystemValues();
				if (dataAcess.Properties.Settings.Default.database == "master" && dataAcess.Properties.Settings.Default.readyx == "false")
				{
					if (dataAcess.Properties.Settings.Default.server.StartsWith("."))
					{
						dataAcess.Properties.Settings.Default.server = Environment.MachineName + dataAcess.Properties.Settings.Default.server.Replace(".", "");
						registeryClass.setRegistingValue("server", dataAcess.Properties.Settings.Default.server);
						dataAcess.Properties.Settings.Default.Save();
					}
					if (await dataAccessLayer.databaseConnection())
					{
						dataBase.specialAutoNewDatabase();
						return;
					}
					Form form = new frmFirstSettings();
					Hide();
					form.ShowDialog();
					Close();
				}
				else if (dataAcess.Properties.Settings.Default.database == "master")
				{
					Form form2 = new frmFirstSettings();
					Hide();
					form2.ShowDialog();
					Close();
				}
				else if (!(await dataBase.initailAllData()))
				{
					Form form3 = new frmFirstSettings();
					Hide();
					form3.ShowDialog();
					Close();
				}
				else
				{
					cls_newTables.create2();
					Form form4 = new frm_login();
					Hide();
					form4.ShowDialog();
					Close();
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				msg.errorMsg(ex2.Message);
				Form form5 = new frmFirstSettings();
				Hide();
				form5.ShowDialog();
				Close();
			}
		}

		private void frmSplash_Load(object sender, EventArgs e)
		{
		}

		private void frmSplash_Shown(object sender, EventArgs e)
		{
			if (!PetroXBrand.IsDesignMode(this))
			{
				circularProgress1.Start();
				checkData();
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
		}

		private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
		{
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			if (tec2 == ".....")
			{
				tec2 = "";
			}
			label1.Text = tec + tec2;
			tec2 += ".";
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
			this.circularProgress1 = new Station_System.PL.PetroXLoadingBar();
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.label1 = new System.Windows.Forms.Label();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			base.SuspendLayout();
			this.circularProgress1.Name = "circularProgress1";
			this.circularProgress1.Location = new System.Drawing.Point(573, 400);
			this.circularProgress1.Size = new System.Drawing.Size(298, 32);
			this.circularProgress1.TabStop = false;
			this.backgroundWorker1.WorkerReportsProgress = true;
			this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(backgroundWorker1_DoWork);
			this.label1.Name = "label1";
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.ForeColor = Station_System.PetroXBrand.Navy;
			this.label1.Font = new System.Drawing.Font("Tahoma", 15f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(560, 339);
			this.label1.Size = new System.Drawing.Size(325, 44);
			this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.label1.Text = "جاري تهيئة البيانات ...";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.timer1.Enabled = true;
			this.timer1.Interval = 800;
			this.timer1.Tick += new System.EventHandler(timer1_Tick);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.BackgroundImage = Station_System.PetroXBrand.SplashBackground;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			base.ClientSize = new System.Drawing.Size(922, 614);
			base.Controls.Add(this.circularProgress1);
			base.Controls.Add(this.label1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Icon = Station_System.PetroXBrand.Icon;
			base.Name = "frmSplash";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "PetroX";
			base.Load += new System.EventHandler(frmSplash_Load);
			base.Shown += new System.EventHandler(frmSplash_Shown);
			base.ResumeLayout(false);
		}
	}
}
