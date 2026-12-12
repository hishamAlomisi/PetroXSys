using System;
using System.ComponentModel;
using System.Drawing;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using PetroX.Database;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using dataAcess.Properties;

namespace dataAcess.forms
{
	public class frmFirstSettings : BaseForm
	{
		private IContainer components;

		private PanelEx panelEx1;

		private ButtonX btnServer;

		private ButtonX checkConn;

		private ButtonX btnNewDB;

		private ButtonX btnConnectDb;

		private ButtonX btnRestoreDb;

		private ButtonX buttonX6;

		private DatabaseConnectionActions tableLayoutPanel1;
		private ButtonX btnUpdateDatabase, btnStart;
		private Label status;
		private string verifiedConnection;
		private int probeVersion;
		private bool updating;

		private ButtonX buttonX2;

		public frmFirstSettings()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			if (!registeryClass.checkActivity())
			{
				showActive();
			}
		}

		private void buttonX6_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}

		private void showActive()
		{
			Form form = new frmActiveSys();
			Hide();
			form.ShowDialog();
			Close();
		}

		private static string ConnectionString(string catalog)
		{
			var settings = Settings.Default;
			if (string.IsNullOrWhiteSpace(settings.server) || string.IsNullOrWhiteSpace(catalog)) return null;
			var builder = new SqlConnectionStringBuilder {
				DataSource = settings.server.Trim(), InitialCatalog = catalog.Trim(),
				ApplicationName = "PetroX Database Setup", ConnectTimeout = 8,
				IntegratedSecurity = !(settings.databaseAuth ?? "").TrimStart().StartsWith("false", StringComparison.OrdinalIgnoreCase)
			};
			if (!builder.IntegratedSecurity)
			{
				builder.UserID = settings.databaseUser;
				builder.Password = settings.password;
			}
			return builder.ConnectionString;
		}

		private void ResetVerification()
		{
			probeVersion++;
			verifiedConnection = null;
			btnUpdateDatabase.Enabled = btnStart.Enabled = false;
		}

		private async Task CheckAsync(bool checkServer)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			ResetVerification();
			int version = probeVersion;
			bool server = false, valid = false;
			string explanation = "اختر قاعدة بيانات PetroX للمتابعة.";
			string connectionString = null;
			status.Text = "جارٍ التحقق من الاتصال…";
			try
			{
				connectionString = ConnectionString(Settings.Default.database);
				if (connectionString != null)
				{
					using (var connection = new SqlConnection(connectionString))
					{
						await connection.OpenAsync();
						server = true;
						using (var command = new SqlCommand(SchemaMigrationRunner.CheckTarget, connection))
							valid = Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
					}
				}
			}
			catch (SqlException) { explanation = "تعذر الاتصال بقاعدة البيانات المحددة."; }
			catch (InvalidOperationException) { explanation = "تحقق من إعدادات الاتصال."; }
			catch (ArgumentException) { explanation = "تحقق من إعدادات الاتصال."; }
			if (checkServer && !server && version == probeVersion && !IsDisposed)
			{
				try
				{
					using (var connection = new SqlConnection(ConnectionString("master")))
					{
						await connection.OpenAsync();
						server = true;
					}
				}
				catch (SqlException) { explanation = "تعذر الاتصال بالخادم."; }
				catch (InvalidOperationException) { explanation = "تحقق من إعدادات الخادم."; }
				catch (ArgumentException) { explanation = "تحقق من إعدادات الاتصال."; }
			}
			if (IsDisposed || Disposing || version != probeVersion) return;
			verifiedConnection = valid ? connectionString : null;
			btnNewDB.Enabled = btnConnectDb.Enabled = btnRestoreDb.Enabled = server;
			btnUpdateDatabase.Enabled = btnStart.Enabled = valid;
			status.Text = valid ? "متصل بقاعدة البيانات " + Settings.Default.database :
				(server ? "تم الاتصال بالخادم. " : "") + explanation;
		}

		protected override async void OnShown(EventArgs e)
		{
			base.OnShown(e);
			tableLayoutPanel1.FitButtons();
			await CheckAsync(false);
		}

		private async void buttonX1_Click(object sender, EventArgs e)
		{
			ResetVerification();
			using (var dialog = new frm_connectServer()) dialog.ShowDialog(this);
			await CheckAsync(true);
		}

		private async void checkConn_Click(object sender, EventArgs e) { await CheckAsync(true); }

		private async void btnNewDB_Click(object sender, EventArgs e)
		{
			ResetVerification();
			if (Settings.Default.databaseType == "backUp") await dataBase.specialNewDatabase();
			else dataBase.createNewDataBase();
			if (!IsDisposed) await CheckAsync(true);
		}

		private async void btnConnectDb_Click(object sender, EventArgs e)
		{
			ResetVerification();
			using (var dialog = new frmConnectDataBase { ReturnToSetup = true }) dialog.ShowDialog(this);
			await CheckAsync(true);
		}

		private async void btnRestoreDb_Click(object sender, EventArgs e)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
			ResetVerification();
			dataBase.restorDataBase();
			if (!IsDisposed) await CheckAsync(true);
		}

		private async void UpdateDatabase_Click(object sender, EventArgs e)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
			if (updating || verifiedConnection == null) return;
			string target = verifiedConnection;
			if (target != ConnectionString(Settings.Default.database)) { await CheckAsync(false); return; }
			ResetVerification();
			updating = true;
			tableLayoutPanel1.Enabled = buttonX2.Enabled = false;
			UseWaitCursor = true;
			string result;
			var progress = new Progress<string>(key => { if (updating && !IsDisposed) status.Text = "جارٍ فحص " + key; });
			try
			{
				using (var connection = new SqlConnection(target))
				{
					int count = await DatabaseUpdate.ApplyAsync(connection, progress);
					result = DatabaseUpdate.ResultMessage(count);
				}
				if (!IsDisposed && !Disposing)
					MessageBox.Show(this, result, btnUpdateDatabase.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				result = "توقف تحديث قاعدة البيانات.";
				MessageBox.Show(this, ex.Message, result, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				updating = false;
				tableLayoutPanel1.Enabled = buttonX2.Enabled = true;
				UseWaitCursor = false;
			}
			await CheckAsync(false);
			if (!IsDisposed && verifiedConnection != null) status.Text = result;
		}

		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			if (updating && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
			base.OnFormClosing(e);
		}

		private void buttonX2_Click(object sender, EventArgs e) { Application.Exit(); }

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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dataAcess.forms.frmFirstSettings));
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.btnServer = new DevComponents.DotNetBar.ButtonX();
			this.checkConn = new DevComponents.DotNetBar.ButtonX();
			this.btnNewDB = new DevComponents.DotNetBar.ButtonX();
			this.btnConnectDb = new DevComponents.DotNetBar.ButtonX();
			this.btnRestoreDb = new DevComponents.DotNetBar.ButtonX();
			this.buttonX6 = new DevComponents.DotNetBar.ButtonX();
			this.tableLayoutPanel1 = new DatabaseConnectionActions();
			this.buttonX2 = new DevComponents.DotNetBar.ButtonX();
			this.panelEx1.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.panelEx1.Controls.Add(this.buttonX2);
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx1.Location = new System.Drawing.Point(0, 0);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(388, 58);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 90;
			this.panelEx1.TabIndex = 0;
			this.panelEx1.Text = "اعدادات الاتصال بقاعدة البيانات";
			this.btnServer.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnServer.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnServer.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnServer.Location = new System.Drawing.Point(208, 165);
			this.btnServer.Name = "btnServer";
			this.btnServer.Size = new System.Drawing.Size(161, 46);
			this.btnServer.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnServer.TabIndex = 4;
			this.btnServer.Text = "ضبط اعدادات السيرفر";
			this.btnServer.Click += new System.EventHandler(buttonX1_Click);
			this.checkConn.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.checkConn.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.checkConn.Dock = System.Windows.Forms.DockStyle.Top;
			this.checkConn.Location = new System.Drawing.Point(20, 165);
			this.checkConn.Name = "checkConn";
			this.checkConn.Size = new System.Drawing.Size(182, 46);
			this.checkConn.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.checkConn.TabIndex = 4;
			this.checkConn.Text = "فحص الاتصال بالسيرفر";
			this.checkConn.Click += new System.EventHandler(checkConn_Click);
			this.btnNewDB.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnNewDB.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnNewDB.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNewDB.Enabled = false;
			this.btnNewDB.Location = new System.Drawing.Point(208, 235);
			this.btnNewDB.Name = "btnNewDB";
			this.btnNewDB.Size = new System.Drawing.Size(161, 46);
			this.btnNewDB.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnNewDB.TabIndex = 4;
			this.btnNewDB.Text = "انشاء قاعدة بيانات جديدة";
			this.btnNewDB.Click += new System.EventHandler(btnNewDB_Click);
			this.btnConnectDb.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnConnectDb.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnConnectDb.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnConnectDb.Enabled = false;
			this.btnConnectDb.Location = new System.Drawing.Point(20, 235);
			this.btnConnectDb.Name = "btnConnectDb";
			this.btnConnectDb.Size = new System.Drawing.Size(182, 46);
			this.btnConnectDb.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnConnectDb.TabIndex = 4;
			this.btnConnectDb.Text = "الاتصال بقاعدة بيانات";
			this.btnConnectDb.Click += new System.EventHandler(btnConnectDb_Click);
			this.btnRestoreDb.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnRestoreDb.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnRestoreDb.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnRestoreDb.Enabled = false;
			this.btnRestoreDb.Location = new System.Drawing.Point(208, 287);
			this.btnRestoreDb.Name = "btnRestoreDb";
			this.btnRestoreDb.Size = new System.Drawing.Size(161, 46);
			this.btnRestoreDb.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnRestoreDb.TabIndex = 4;
			this.btnRestoreDb.Text = "استعادة نسخة احتياطية";
			this.btnRestoreDb.Click += new System.EventHandler(btnRestoreDb_Click);
			this.buttonX6.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX6.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX6.Dock = System.Windows.Forms.DockStyle.Top;
			this.buttonX6.Location = new System.Drawing.Point(20, 287);
			this.buttonX6.Name = "buttonX6";
			this.buttonX6.Size = new System.Drawing.Size(182, 46);
			this.buttonX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX6.TabIndex = 4;
			this.buttonX6.Text = "اغـــلاق البرنامج";
			this.buttonX6.Click += new System.EventHandler(buttonX6_Click);
			this.btnUpdateDatabase = new ButtonX { Name = "btnUpdateDatabase", Text = "تحديث قاعدة البيانات", Enabled = false };
			this.btnUpdateDatabase.Click += UpdateDatabase_Click;
			this.btnStart = new ButtonX { Name = "btnStartPetroX", Text = "تشغيل البرنامج", Enabled = false };
			this.btnStart.Click += delegate { Application.Restart(); };
			var actions = new[] { btnServer, checkConn, btnNewDB, btnConnectDb, btnRestoreDb, btnUpdateDatabase, btnStart, buttonX6 };
			for (int i = 0; i < actions.Length; i++)
			{
				actions[i].TabIndex = i;
				actions[i].Dock = DockStyle.Fill;
				actions[i].AccessibleRole = AccessibleRole.PushButton;
				tableLayoutPanel1.Controls.Add(actions[i], i % 2, 1 + i / 2);
			}
			status = new Label { Name = "databaseStatus", AutoSize = true, Dock = DockStyle.Fill, Visible = false,
				TextAlign = ContentAlignment.MiddleCenter, Padding = new System.Windows.Forms.Padding(4), UseMnemonic = false };
			status.TextChanged += delegate {
				status.Visible = !string.IsNullOrEmpty(status.Text);
				tableLayoutPanel1.FitButtons();
			};
			tableLayoutPanel1.Controls.Add(status, 0, 5);
			tableLayoutPanel1.SetColumnSpan(status, 2);
			tableLayoutPanel1.Name = "connectionActions";
			this.buttonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX2.Dock = System.Windows.Forms.DockStyle.Left;
			this.buttonX2.Image = (System.Drawing.Image)resources.GetObject("buttonX2.Image");
			this.buttonX2.Location = new System.Drawing.Point(0, 0);
			this.buttonX2.Name = "buttonX2";
			this.buttonX2.Size = new System.Drawing.Size(46, 58);
			this.buttonX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX2.TabIndex = 0;
			this.buttonX2.Click += new System.EventHandler(buttonX2_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(524, 360);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Controls.Add(this.panelEx1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmFirstSettings";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "frmFirstSettings";
			this.panelEx1.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
