using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Station_System.BL;
using dataAcess;
using dataAcess.Properties;
using dataAcess.classes;
using dataAcess.forms;

namespace Station_System.PL
{
	public partial class frm_login : dataAcess.BaseForm
	{
		private readonly bool initializeData;
		private cls_login BL;

		private cls_encryption enc = new cls_encryption();

		private DialogResult d;

		private string userN;

		private IContainer components;

		private TextBox txt_password;

		private ComboBox cmb_username;

		private Label label1;

		private Label label2;

		private PetroXButton button1;

		private PetroXButton button2;

		private PictureBox pictureBox1;

		private Label lblDatabse;

		private TableLayoutPanel tableLayoutPanel1;

		private TableLayoutPanel tableLayoutPanel4;

		private TableLayoutPanel tableLayoutPanel2;

		private Panel groupBox1;

		private Label petroxTitle;

		private Button petroxClose;

		private Button petroxMinimize;

		public frm_login() : this(true)
		{
		}

		internal frm_login(bool initializeData)
		{
			this.initializeData = initializeData;
			InitializeComponent();
			if (initializeData && !PetroXBrand.IsDesignMode(this))
			{
				layoutSettings.checkTableLay(this);
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				var catalog = (cmb_username.DataSource as DataTable) ?? (cmb_username.DataSource as DataView)?.Table;
				var user = LoginUserCatalog.Find(catalog, cmb_username.Text);
				if (user == null)
				{
					MessageBox.Show("اسم المستخدم أو رقم المستخدم غير صحيح", "تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
					FocusUsername();
					return;
				}
				string userName = Convert.ToString(user["userName"]);
				DataTable dataTable = new DataTable();
				dataTable = ((txt_password.Text != "") ? BL.login(userName, enc.getPWD(txt_password.Text)) : BL.login(userName, "0"));
				if (dataTable.Columns.Count <= 2)
				{
					MessageBox.Show("يوجد خطأ في عملية تسجيل الدخول\nراجع مدير النظام لحل المشكلة\n" + ((dataTable.Rows.Count > 0) ? dataTable.Rows[0][0] : ""), "تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
					return;
				}
				if (dataTable.Rows.Count <= 0)
				{
					MessageBox.Show("كلمة المرور غير صحيحة", "تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
					FocusPassword();
					return;
				}
				else if (!dataTable.Rows[0]["userstate"].ToString().Equals("ممكن"))
				{
					MessageBox.Show("هذا الحساب محجوب يرجى مراجعة مدير النظام", "لايمكن تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
					FocusUsername();
					return;
				}
				LoginBranch loginBranch = UserBranchesRepository.ResolveLogin(Convert.ToInt64(dataTable.Rows[0]["ID"]), SelectedLoginBranch());
				if (!dataTable.Rows[0]["UserPassword"].ToString().Equals("0") || (!(txt_password.Text == "") && !(txt_password.Text == "0")))
				{
					ShowAuthenticatedForm(dataTable.Rows[0], userName, loginBranch, () => new frm_container());
				}
				else if (dataTable.Rows[0]["UserPassword"].ToString().Equals("0") && txt_password.Text.Trim() == "")
				{
					if (MessageBox.Show("?يجب عليك تعيين كلمة مرور.. هل تريد تعيين كلمة مرور", "تسجيل الدخول لأول مرة", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading) == DialogResult.Yes)
					{
						ShowAuthenticatedForm(dataTable.Rows[0], userName, loginBranch, () => new newPassword());
					}
				}
				else
				{
					MessageBox.Show("كلمة المرور غير صحيحة", "تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
					FocusPassword();
				}
				FocusPassword();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
		}

		private long SelectedLoginBranch()
		{
			if (loginView?.cmb_branch.SelectedValue is long branchID) return branchID;
			throw new InvalidOperationException("اختر الفرع لتسجيل الدخول. إن كانت القائمة فارغة، شغّل تحديث البيانات من شاشة الإعداد الأولي.");
		}

		private void ShowAuthenticatedForm(DataRow user, string userName, LoginBranch branch, Func<Form> createForm)
		{
			RememberLoginUser(userName);
			cmb_username.Text = userName;
			try
			{
				clsSettings.userID = user["ID"].ToString();
				clsSettings.userName = user["UserName"].ToString();
				clsSettings.userGroupName = Convert.ToString(cmb_username.SelectedValue);
				clsSettings.per_groupName = user["per_groupName"].ToString();
				Program.groupUser_id = dataTypes.getInt(user["UserGroupID"].ToString());
				Program.Perm_groupID = user.Table.Columns.Contains("gu_id") ? dataTypes.getInt(user["gu_id"].ToString()) : 0;
				clsSettings.SetLoginBranch(branch.ID, branch.Name, branch.AccountID);
				try { ReportHeaderSettingsRepository.RefreshCache(); }
				catch (Exception error)
				{
					ReportHeaderCache.MarkUnavailable();
					System.Diagnostics.Trace.TraceError("تعذر تحميل ترويسات التقارير: " + error);
				}
				BranchPermissions.Start(Program.Perm_groupID);
				initialClass.initalData();
				using Form form = createForm();
				Hide();
				form.ShowDialog();
				Close();
			}
			finally
			{
				BranchPermissions.Clear();
				clsSettings.ClearLoginBranch();
				clsSettings.userID = "0";
				clsSettings.userName = "";
				clsSettings.userGroupName = "";
				clsSettings.per_groupName = "";
				clsSettings.FoundName = "";
				clsSettings.DefaultFundID = null;
				Program.groupUser_id = 0;
				Program.Perm_groupID = 0;
			}
		}

		private static void RememberLoginUser(string name)
		{
			dataAcess.Properties.Settings.Default.currentUser = name;
			registeryClass.setRegistingValue("currentUser", name);
			dataAcess.Properties.Settings.Default.Save();
		}

		private void cmb_username_Enter(object sender, EventArgs e)
		{
			cmb_username.BackColor = Color.LightGreen;
		}

		private void cmb_username_Leave(object sender, EventArgs e)
		{
			cmb_username.BackColor = Color.White;
		}

		private void cmb_username_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void frm_login_Load(object sender, EventArgs e)
		{
			if (initializeData && !PetroXBrand.IsDesignMode(this))
			{
				start();
			}
		}

		public void get_users()
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = BL.get_users2();
				if (dataTable.Columns.Contains("err") || !dataTable.Columns.Contains("userName"))
				{
					MessageBox.Show(dataTable.Rows[0][0].ToString());
					Form form = new frmConnectDataBase();
					Hide();
					form.ShowDialog();
					Close();
					return;
				}
				cmb_username.DataSource = dataTable;
				cmb_username.DisplayMember = "userName";
				cmb_username.ValueMember = "usergroupName";
				userN = dataAcess.Properties.Settings.Default.currentUser;
				if (userN != "")
				{
					cmb_username.Text = userN;
				}
			}
			catch
			{
			}
		}

		private void pictureBox1_Click(object sender, EventArgs e)
		{
		}

		private void start()
		{
			try
			{
				lblDatabse.Text = "قاعدة البيانات: " + dataAcess.Properties.Settings.Default.database + " -> " + dataAcess.Properties.Settings.Default.server;
				BL = new cls_login();
				get_users();
				LoadLoginBranches();
			}
			catch (Exception error)
			{
				MessageBox.Show(error.Message, "تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void LoadLoginBranches()
		{
			loginView.cmb_branch.ItemsSource = UserBranchesRepository.LoginChoices().DefaultView;
			loginView.cmb_branch.SelectedIndex = 0;
			loginView.cmb_branch.IsEnabled = true;
		}

		private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
		{
		}

		private void txt_password_Enter(object sender, EventArgs e)
		{
			txt_password.BackColor = Color.LightGreen;
		}

		private void txt_password_Leave(object sender, EventArgs e)
		{
			txt_password.BackColor = Color.White;
		}

		private void txt_password_TextChanged(object sender, EventArgs e)
		{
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
			this.txt_password = new System.Windows.Forms.TextBox();
			this.cmb_username = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.button1 = new Station_System.PL.PetroXButton();
			this.button2 = new Station_System.PL.PetroXButton();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.lblDatabse = new System.Windows.Forms.Label();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.groupBox1 = new System.Windows.Forms.Panel();
			this.petroxTitle = new System.Windows.Forms.Label();
			this.petroxClose = new System.Windows.Forms.Button();
			this.petroxMinimize = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel4.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			this.txt_password.Name = "txt_password";
			this.txt_password.Font = Station_System.PetroXTypography.Create(11f);
			this.txt_password.Location = new System.Drawing.Point(3, 91);
			this.txt_password.Size = new System.Drawing.Size(261, 30);
			this.txt_password.TabIndex = 1;
			this.txt_password.UseSystemPasswordChar = true;
			this.txt_password.Enter += new System.EventHandler(txt_password_Enter);
			this.txt_password.Leave += new System.EventHandler(txt_password_Leave);
			this.cmb_username.Name = "cmb_username";
			this.cmb_username.Font = Station_System.PetroXTypography.Create(11f);
			this.cmb_username.Location = new System.Drawing.Point(3, 24);
			this.cmb_username.Size = new System.Drawing.Size(261, 27);
			this.cmb_username.FormattingEnabled = true;
			this.cmb_username.TabIndex = 0;
			this.cmb_username.SelectedIndexChanged += new System.EventHandler(cmb_username_SelectedIndexChanged);
			this.cmb_username.Enter += new System.EventHandler(cmb_username_Enter);
			this.cmb_username.Leave += new System.EventHandler(cmb_username_Leave);
			this.label1.Name = "label1";
			this.label1.Text = "اسم المستخدم";
			this.label1.Font = Station_System.PetroXTypography.Create(10.5f, System.Drawing.FontStyle.Bold);
			this.label1.ForeColor = Station_System.PetroXBrand.Navy;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Location = new System.Drawing.Point(3, 0);
			this.label1.Size = new System.Drawing.Size(261, 26);
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label2.Name = "label2";
			this.label2.Text = "كلمة المرور";
			this.label2.Font = Station_System.PetroXTypography.Create(10.5f, System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = Station_System.PetroXBrand.Navy;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Location = new System.Drawing.Point(3, 63);
			this.label2.Size = new System.Drawing.Size(261, 26);
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.button1.Name = "button1";
			this.button1.Text = "دخول";
			this.button1.Primary = true;
			this.button1.BackColor = System.Drawing.Color.Transparent;
			this.button1.Dock = System.Windows.Forms.DockStyle.None;
			this.button1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.button1.Location = new System.Drawing.Point(479, 390);
			this.button1.Size = new System.Drawing.Size(261, 43);
			this.button1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 9);
			this.button1.TabIndex = 2;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.Name = "button2";
			this.button2.Text = "إغلاق";
			this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button2.BackColor = System.Drawing.Color.Transparent;
			this.button2.Dock = System.Windows.Forms.DockStyle.None;
			this.button2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.button2.Location = new System.Drawing.Point(479, 442);
			this.button2.Size = new System.Drawing.Size(261, 42);
			this.button2.Margin = new System.Windows.Forms.Padding(0);
			this.button2.TabIndex = 3;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pictureBox1.Margin = new System.Windows.Forms.Padding(0);
			this.pictureBox1.Image = Station_System.PetroXBrand.LoginBackground;
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.Size = new System.Drawing.Size(784, 522);
			this.pictureBox1.TabStop = false;
			this.pictureBox1.Controls.Add(this.button1);
			this.pictureBox1.Controls.Add(this.button2);
			this.pictureBox1.Controls.Add(this.tableLayoutPanel2);
			this.pictureBox1.Controls.Add(this.lblDatabse);
			this.pictureBox1.Click += new System.EventHandler(pictureBox1_Click);
			this.lblDatabse.Name = "lblDatabse";
			this.lblDatabse.Text = "قاعدة البيانات";
			this.lblDatabse.Font = Station_System.PetroXTypography.Create(7f);
			this.lblDatabse.ForeColor = Station_System.PetroXBrand.Navy;
			this.lblDatabse.BackColor = System.Drawing.Color.Transparent;
			this.lblDatabse.Location = new System.Drawing.Point(457, 504);
			this.lblDatabse.Size = new System.Drawing.Size(313, 15);
			this.lblDatabse.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel4, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.pictureBox1, 0, 1);
			this.tableLayoutPanel4.Name = "tableLayoutPanel4";
			this.tableLayoutPanel4.BackColor = Station_System.PetroXBrand.Navy;
			this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutPanel4.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
			this.tableLayoutPanel4.ColumnCount = 3;
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 42f));
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 42f));
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel4.RowCount = 1;
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel4.Controls.Add(this.petroxClose, 0, 0);
			this.tableLayoutPanel4.Controls.Add(this.petroxMinimize, 1, 0);
			this.tableLayoutPanel4.Controls.Add(this.petroxTitle, 2, 0);
			this.tableLayoutPanel4.MouseDown += new System.Windows.Forms.MouseEventHandler(PetroXTitle_MouseDown);
			this.petroxTitle.Name = "petroxTitle";
			this.petroxTitle.Text = "تسجيل الدخول إلى النظام   PetroX";
			this.petroxTitle.ForeColor = System.Drawing.Color.White;
			this.petroxTitle.Font = Station_System.PetroXTypography.Create(12f, System.Drawing.FontStyle.Bold);
			this.petroxTitle.Dock = System.Windows.Forms.DockStyle.Fill;
			this.petroxTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.petroxTitle.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.petroxTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(PetroXTitle_MouseDown);
			this.petroxClose.Name = "petroxClose";
			this.petroxClose.Text = "×";
			this.petroxClose.ForeColor = System.Drawing.Color.White;
			this.petroxClose.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
			this.petroxClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.petroxClose.FlatAppearance.BorderSize = 0;
			this.petroxClose.Dock = System.Windows.Forms.DockStyle.Fill;
			this.petroxClose.Margin = new System.Windows.Forms.Padding(0);
			this.petroxClose.TabStop = false;
			this.petroxClose.Click += new System.EventHandler(button2_Click);
			this.petroxMinimize.Name = "petroxMinimize";
			this.petroxMinimize.Text = "−";
			this.petroxMinimize.ForeColor = System.Drawing.Color.White;
			this.petroxMinimize.Font = new System.Drawing.Font("Segoe UI", 15f, System.Drawing.FontStyle.Bold);
			this.petroxMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.petroxMinimize.FlatAppearance.BorderSize = 0;
			this.petroxMinimize.Dock = System.Windows.Forms.DockStyle.Fill;
			this.petroxMinimize.Margin = new System.Windows.Forms.Padding(0);
			this.petroxMinimize.TabStop = false;
			this.petroxMinimize.Click += new System.EventHandler(PetroXMinimize_Click);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(476, 254);
			this.tableLayoutPanel2.Size = new System.Drawing.Size(270, 126);
			this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutPanel2.ColumnCount = 1;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.RowCount = 1;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Controls.Add(this.groupBox1, 0, 0);
			this.tableLayoutPanel2.Paint += new System.Windows.Forms.PaintEventHandler(tableLayoutPanel2_Paint);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.BackColor = System.Drawing.Color.Transparent;
			this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox1.Margin = new System.Windows.Forms.Padding(0);
			this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.cmb_username);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.txt_password);
			base.AcceptButton = this.button1;
			base.CancelButton = this.button2;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			base.ClientSize = new System.Drawing.Size(784, 560);
			base.Controls.Add(this.tableLayoutPanel1);
			this.Font = Station_System.PetroXTypography.Create(9f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Icon = Station_System.PetroXBrand.Icon;
			base.MaximizeBox = false;
			base.MinimizeBox = true;
			base.Name = "frm_login";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "PetroX — تسجيل الدخول";
			base.TopMost = true;
			base.Load += new System.EventHandler(frm_login_Load);
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel4.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			base.ResumeLayout(false);
			InstallLoginView();
		}

		internal void ApplyCredentialSpacing(DisplayPreferences preferences)
		{
			if (loginView != null) return;
			if (tableLayoutPanel2?.Parent == null) return;
			float scale = DeviceDpi / 96f;
			int Pixels(int value) => (int)Math.Round(value * scale, MidpointRounding.AwayFromZero);
			// The original password caption began at 63 logical pixels.
			int previousGap = Math.Max(0, Pixels(63) - cmb_username.Bottom);
			int gap = (previousGap + 1) / 2 +
				Pixels(Math.Max(preferences.ComboBox.MarginBottom, preferences.Label.MarginBottom)) +
				Pixels(Math.Max(preferences.TextBox.MarginTop, preferences.Label.MarginTop));
			label2.Top = cmb_username.Bottom + gap;
			txt_password.Top = label2.Top + Pixels(28);
			tableLayoutPanel2.Height = txt_password.Bottom;
			tableLayoutPanel2.Top = Math.Max(0, button1.Top - Pixels(10) - tableLayoutPanel2.Height);
		}

		protected override void OnLoad(EventArgs e)
		{
			ApplyCredentialSpacing(PetroXDisplay.Current);
			base.OnLoad(e);
		}

		private void PetroXMinimize_Click(object sender, EventArgs e)
		{
			base.WindowState = FormWindowState.Minimized;
		}

		private void PetroXTitle_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				ReleaseCapture();
				SendMessage(base.Handle, 161, new IntPtr(2), IntPtr.Zero);
			}
		}

		[DllImport("user32.dll")]
		private static extern bool ReleaseCapture();

		[DllImport("user32.dll")]
		private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);
	}
}
