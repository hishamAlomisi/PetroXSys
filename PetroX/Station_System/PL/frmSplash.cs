using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Station_System.BL;
using dataAcess;
using DataSettings = dataAcess.Properties.Settings;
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
            dataAcess.Properties.Settings.Default.databaseType = "backUp";
            dataAcess.Properties.Settings.Default.Save();
            if (!PetroXBrand.IsDesignMode(this))
			{
				dataAcess.Properties.Settings.Default.ourKey = "HGSSALSE";
				dataAcess.Properties.Settings.Default.databaseType = "backUp";

                dataAcess.Properties.Settings.Default.Save();
				layoutSettings.checkTableLay(this);
			}
		}

		private async Task<Form> PrepareStartupAsync()
		{
			if (!registeryClass.checkActivity()) return new frmActiveSys();
			registeryClass.initalSystemValues();
			if (DataSettings.Default.database == "master")
			{
				if (DataSettings.Default.readyx == "false")
				{
					if (DataSettings.Default.server.StartsWith("."))
					{
						DataSettings.Default.server = Environment.MachineName + DataSettings.Default.server.Replace(".", "");
						registeryClass.setRegistingValue("server", DataSettings.Default.server);
						DataSettings.Default.Save();
					}
					if (await dataAccessLayer.databaseConnection() && await dataBase.specialAutoNewDatabase())
						return null; // The first-time database setup restarts the application.
				}
				return new frmFirstSettings();
			}
			if (!await dataBase.initailAllData()) return new frmFirstSettings();
			string warning = await Task.Run(cls_newTables.create2);
			if (warning != null) MessageBox.Show(this, warning);
			await Task.Run(() => AccountCeilingStore.ApplyDueReductions());
			return new frm_login();
		}

		private void frmSplash_Load(object sender, EventArgs e)
		{
		}

		private async void frmSplash_Shown(object sender, EventArgs e)
		{
			if (PetroXBrand.IsDesignMode(this)) return;
			Form next;
			using (dataAcess.Presentation.OperationProgress.UseEmbeddedIndicator(this))
			{
				circularProgress1.Start();
				timer1.Start();
				Refresh();
				try { next = await PrepareStartupAsync(); }
				catch (Exception error)
				{
					msg.errorMsg(error.Message);
					next = new frmFirstSettings();
				}
				circularProgress1.Stop();
				timer1.Stop();
			}
			using (next)
			{
				if (next == null || IsDisposed || Disposing) return;
				Hide();
				try { next.ShowDialog(); }
				catch (Exception error)
				{
					msg.errorMsg(error.Message);
					using var settings = new frmFirstSettings();
					settings.ShowDialog();
				}
			}
			Close();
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
