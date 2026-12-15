using System;
using System.ComponentModel;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using dataAcess.Properties;

namespace dataAcess.forms
{
	public class frmConnectDataBase : BaseForm
	{
		internal bool ReturnToSetup { get; set; }

		private bool results;

		private string resul;

		private bool findingServers;

		private string test = "";

		private SqlConnection sqlConnections;


		private DataTable dt = new DataTable();

		private DataTable dtDataBase = new DataTable();

		private IContainer components;

		private TextBox txt_password;

		private ComboBox cmb_server;

		private Label label1;

		private Label label2;

		private Button button1;

		private Button button2;

		private ComboBox cmb_auth;

		private TextBox txt_user;

		private Label label4;

		private Label label5;

		private ComboBox cmbDatabase;

		private Label label3;

		private TableLayoutPanel tableLayoutPanel1;

		private Panel panel1;

		private TableLayoutPanel tblButtons;

		private CircularProgress circularProgress1;

		private Panel panel2;

		private CircularProgress circularProgress2;

		public frmConnectDataBase()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private async void button1_Click(object sender, EventArgs e)
		{
			await getDatabases();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void cmb_auth_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmb_auth.SelectedIndex == 0)
			{
				txt_user.Enabled = true;
			}
			else
			{
				txt_user.Enabled = false;
			}
		}

		private void cmb_database_DropDown(object sender, EventArgs e)
		{
		}

		private void cmb_database_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_server_DragDrop(object sender, DragEventArgs e)
		{
		}

		private void cmb_server_DropDown(object sender, EventArgs e)
		{
			GetDataSources();
		}

		private void cmb_server_SelectedIndexChanged(object sender, EventArgs e)
		{
			dtDataBase.Rows.Clear();
		}

		private void cmb_server_SelectedValueChanged(object sender, EventArgs e)
		{
			dtDataBase.Rows.Clear();
		}

		private void frm_coonectionSetting2_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_coonectionSetting2_Load(object sender, EventArgs e)
		{
		}

		private void frm_coonectionSetting2_Shown(object sender, EventArgs e)
		{
			txt_password.Text = Settings.Default.password;
			if (Settings.Default.databaseAuth.Contains("false"))
			{
				cmb_auth.SelectedIndex = 0;
			}
			else if (Settings.Default.databaseAuth.Contains("true"))
			{
				cmb_auth.SelectedIndex = 1;
			}
			txt_user.Text = Settings.Default.databaseUser;
			cmbDatabase.Text = Settings.Default.database;
			if (Settings.Default.server.StartsWith("."))
			{
				Settings.Default.server = Environment.MachineName + Settings.Default.server.Replace(".", "");
				Settings.Default.Save();
			}
			cmb_server.Text = Settings.Default.server;
		}

		private async Task getDatabases()
		{
			try
			{
				if (cmb_server.Text.Trim() == "")
				{
					msg.errorMsg("يجب تحديد السرفر اولا\u064b");
					dataAcess.Presentation.NativeInputState.Focus(cmb_server);
					return;
				}
				if (cmbDatabase.Text.Trim() == "")
				{
					msg.errorMsg("يجب تحديد قاعدة البيانات اولا\u064b");
					dataAcess.Presentation.NativeInputState.Focus(cmbDatabase);
					return;
				}
				test = "true;";
				if (cmb_auth.SelectedIndex == 0)
				{
					if (txt_user.Text.Trim() == "")
					{
						msg.errorMsg("يجب ادخال اسم المستخدم اولا\u064b");
						dataAcess.Presentation.NativeInputState.Focus(txt_user);
						return;
					}
					if (txt_password.Text.Trim() == "")
					{
						msg.errorMsg("يجب ادخال كلمة المرور اولا\u064b");
						dataAcess.Presentation.NativeInputState.Focus(txt_password);
						return;
					}
					test = "false;User ID=" + txt_user.Text + ";password=" + txt_password.Text + ";";
				}
				sqlConnections = new SqlConnection("Data Source=" + cmb_server.Text + ";Initial Catalog=" + cmbDatabase.Text + ";Integrated Security=" + test);
				tblButtons.Visible = false;
				circularProgress1.Visible = true;
				circularProgress1.Start();
				using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري الاتصال بقاعدة البيانات ...");
				await connectDataBase();
			}
			catch (Exception ex)
			{
				if (IsDisposed || Disposing) return;
				resul = ex.Message;
				MessageBox.Show(ex.Message + "\n\n getDatabases()");
			}
		}

		private async Task connectDataBase()
		{
			try
			{
				await sqlConnections.OpenAsync();
				if (sqlConnections.State == ConnectionState.Open)
				{
					cmbDatabase.Invoke((MethodInvoker)delegate
					{
						registeryClass.setRegistingValue("database", cmbDatabase.Text);
					});
					cmb_server.Invoke((MethodInvoker)delegate
					{
						registeryClass.setRegistingValue("server", cmb_server.Text);
					});
					txt_password.Invoke((MethodInvoker)delegate
					{
						registeryClass.setRegistingValue("password", txt_password.Text);
					});
					txt_user.Invoke((MethodInvoker)delegate
					{
						registeryClass.setRegistingValue("databaseUser", txt_user.Text);
					});
					registeryClass.setRegistingValue("databaseAuth", test);
					registeryClass.initalSystemValues();
                    sqlConnections.Close();
                    if (ReturnToSetup)
                    {
                        Invoke((MethodInvoker)delegate { DialogResult = DialogResult.OK; });
                        return;
                    }
					await dataBase.initailAllData();
					msg.infMsg("تمت العملية بنجاح", "اعدادات السيرفر");
					Application.Restart();
				}
				else
				{
					tblButtons.Invoke((MethodInvoker)delegate
					{
						tblButtons.Visible = true;
						circularProgress1.Visible = false;
						circularProgress1.Stop();
					});
					MessageBox.Show(resul + "\n خطأ في عملية الاتصال بالسيرفر", "اعدادات السيرفر", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				if (IsDisposed || Disposing) return;
				Exception ex2 = ex;
				tblButtons.Invoke((MethodInvoker)delegate
				{
					tblButtons.Visible = true;
					circularProgress1.Visible = false;
					circularProgress1.Stop();
				});
				MessageBox.Show(ex2.Message + "\n خطأ في عملية الاتصال بالسيرفر", "اعدادات السيرفر", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private async void GetDataSources()
		{
			if (findingServers || dt.Rows.Count != 0) return;
			findingServers = true;
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري البحث عن الخوادم ...");
			try
			{
				if (dt.Columns.Count == 0) dt.Columns.Add("InstanceName");
				circularProgress2.Start();
				circularProgress2.Visible = true;
				cmb_server.Visible = false;
				using var sources = await Task.Run(() => SqlDataSourceEnumerator.Instance.GetDataSources());
				if (IsDisposed || Disposing) return;
				foreach (DataRow row in sources.Rows)
				{
					string instance = Convert.ToString(row["InstanceName"]);
					if (instance.Length == 0)
					{
						dt.Rows.Add("(local)");
						dt.Rows.Add(Environment.MachineName);
					}
					else dt.Rows.Add(Environment.MachineName + "\\" + instance);
				}
				cmb_server.DataSource = dt;
				cmb_server.DisplayMember = "InstanceName";
			}
			catch (Exception error)
			{
				if (!IsDisposed && !Disposing) msg.errorMsg(error.Message);
			}
			finally
			{
				findingServers = false;
				if (!IsDisposed && !Disposing)
				{
					circularProgress2.Stop();
					circularProgress2.Visible = false;
					cmb_server.Visible = true;
				}
			}
		}

		private void getDatabases1()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			string text = "";
			try
			{
				if (cmb_server.Text != "")
				{
					dtDataBase = new DataTable();
					cmbDatabase.DataSource = null;
					if (cmb_auth.SelectedIndex == 0)
					{
						text = "false;User ID=" + txt_user.Text + ";password=" + txt_password.Text + ";";
					}
					else if (cmb_auth.SelectedIndex == 1)
					{
						text = "true;";
					}
					SqlConnection selectConnection = new SqlConnection("Data Source=" + cmb_server.Text + ";Integrated Security=" + text);
					new SqlDataAdapter("SELECT name from master.dbo.sysdatabases", selectConnection).Fill(dtDataBase);
					cmbDatabase.DataSource = dtDataBase;
					cmbDatabase.DisplayMember = "name";
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message + "\n\n getDatabases()");
			}
		}

		private void cmbDatabase_DropDown(object sender, EventArgs e)
		{
			getDatabases1();
			cmbDatabase.Text = Settings.Default.database;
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
			this.txt_password = new System.Windows.Forms.TextBox();
			this.cmb_server = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.cmb_auth = new System.Windows.Forms.ComboBox();
			this.txt_user = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.cmbDatabase = new System.Windows.Forms.ComboBox();
			this.label3 = new System.Windows.Forms.Label();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.panel1 = new System.Windows.Forms.Panel();
			this.tblButtons = new System.Windows.Forms.TableLayoutPanel();
			this.circularProgress1 = new DevComponents.DotNetBar.Controls.CircularProgress();
			this.panel2 = new System.Windows.Forms.Panel();
			this.circularProgress2 = new DevComponents.DotNetBar.Controls.CircularProgress();
			this.tableLayoutPanel1.SuspendLayout();
			this.panel1.SuspendLayout();
			this.tblButtons.SuspendLayout();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutPanel1.SetColumnSpan(this.txt_password, 2);
			this.txt_password.Dock = System.Windows.Forms.DockStyle.Top;
			this.txt_password.Location = new System.Drawing.Point(3, 84);
			this.txt_password.Name = "txt_password";
			this.txt_password.PasswordChar = '*';
			this.txt_password.Size = new System.Drawing.Size(332, 20);
			this.txt_password.TabIndex = 4;
			this.cmb_server.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_server.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.RecentlyUsedList;
			this.cmb_server.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_server.FormattingEnabled = true;
			this.cmb_server.Location = new System.Drawing.Point(0, 0);
			this.cmb_server.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
			this.cmb_server.Name = "cmb_server";
			this.cmb_server.Size = new System.Drawing.Size(332, 21);
			this.cmb_server.TabIndex = 0;
			this.cmb_server.DropDown += new System.EventHandler(cmb_server_DropDown);
			this.cmb_server.SelectedIndexChanged += new System.EventHandler(cmb_server_SelectedIndexChanged);
			this.cmb_server.SelectedValueChanged += new System.EventHandler(cmb_server_SelectedValueChanged);
			this.cmb_server.DragDrop += new System.Windows.Forms.DragEventHandler(cmb_server_DragDrop);
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Location = new System.Drawing.Point(341, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(87, 28);
			this.label1.TabIndex = 5;
			this.label1.Text = "اسم السيرفر";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Location = new System.Drawing.Point(341, 81);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(87, 26);
			this.label2.TabIndex = 6;
			this.label2.Text = "كلمة المرور";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.Dock = System.Windows.Forms.DockStyle.Top;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.Location = new System.Drawing.Point(169, 3);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(160, 38);
			this.button1.TabIndex = 2;
			this.button1.Text = "موافق";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button2.Dock = System.Windows.Forms.DockStyle.Top;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.Location = new System.Drawing.Point(3, 3);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(160, 38);
			this.button2.TabIndex = 3;
			this.button2.Text = "الغاء الأمر";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.cmb_auth.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.RecentlyUsedList;
			this.tableLayoutPanel1.SetColumnSpan(this.cmb_auth, 2);
			this.cmb_auth.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_auth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_auth.FormattingEnabled = true;
			this.cmb_auth.Items.AddRange(new object[2] { "حماية نظام قواعد البيانات", "حماية نظام التشغيل" });
			this.cmb_auth.Location = new System.Drawing.Point(3, 31);
			this.cmb_auth.Name = "cmb_auth";
			this.cmb_auth.Size = new System.Drawing.Size(332, 21);
			this.cmb_auth.TabIndex = 1;
			this.cmb_auth.SelectedIndexChanged += new System.EventHandler(cmb_auth_SelectedIndexChanged);
			this.tableLayoutPanel1.SetColumnSpan(this.txt_user, 2);
			this.txt_user.Dock = System.Windows.Forms.DockStyle.Top;
			this.txt_user.Location = new System.Drawing.Point(3, 58);
			this.txt_user.Name = "txt_user";
			this.txt_user.Size = new System.Drawing.Size(332, 20);
			this.txt_user.TabIndex = 3;
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Location = new System.Drawing.Point(341, 28);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(87, 27);
			this.label4.TabIndex = 9;
			this.label4.Text = "نوع الحماية";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Location = new System.Drawing.Point(341, 55);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(87, 26);
			this.label5.TabIndex = 10;
			this.label5.Text = "اسم المستخدم";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbDatabase.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbDatabase.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.RecentlyUsedList;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbDatabase, 2);
			this.cmbDatabase.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbDatabase.FormattingEnabled = true;
			this.cmbDatabase.Location = new System.Drawing.Point(3, 110);
			this.cmbDatabase.Name = "cmbDatabase";
			this.cmbDatabase.Size = new System.Drawing.Size(332, 21);
			this.cmbDatabase.TabIndex = 0;
			this.cmbDatabase.DropDown += new System.EventHandler(cmbDatabase_DropDown);
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Location = new System.Drawing.Point(341, 107);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(87, 27);
			this.label3.TabIndex = 5;
			this.label3.Text = "قاعدة البيانات";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.ColumnCount = 3;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.txt_user, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.label5, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.cmbDatabase, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.label3, 0, 4);
			this.tableLayoutPanel1.Controls.Add(this.label2, 0, 3);
			this.tableLayoutPanel1.Controls.Add(this.txt_password, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.label4, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmb_auth, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 6;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(431, 211);
			this.tableLayoutPanel1.TabIndex = 11;
			this.tableLayoutPanel1.SetColumnSpan(this.panel1, 2);
			this.panel1.Controls.Add(this.tblButtons);
			this.panel1.Controls.Add(this.circularProgress1);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(3, 137);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(332, 44);
			this.panel1.TabIndex = 12;
			this.tblButtons.ColumnCount = 2;
			this.tblButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tblButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tblButtons.Controls.Add(this.button1, 0, 0);
			this.tblButtons.Controls.Add(this.button2, 1, 0);
			this.tblButtons.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tblButtons.Location = new System.Drawing.Point(0, 0);
			this.tblButtons.Name = "tblButtons";
			this.tblButtons.RowCount = 1;
			this.tblButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tblButtons.Size = new System.Drawing.Size(332, 44);
			this.tblButtons.TabIndex = 13;
			this.circularProgress1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.circularProgress1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.circularProgress1.Location = new System.Drawing.Point(0, 0);
			this.circularProgress1.Name = "circularProgress1";
			this.circularProgress1.Size = new System.Drawing.Size(332, 44);
			this.circularProgress1.Style = DevComponents.DotNetBar.eDotNetBarStyle.OfficeXP;
			this.circularProgress1.TabIndex = 13;
			this.circularProgress1.Visible = false;
			this.panel2.CausesValidation = false;
			this.tableLayoutPanel1.SetColumnSpan(this.panel2, 2);
			this.panel2.Controls.Add(this.cmb_server);
			this.panel2.Controls.Add(this.circularProgress2);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new System.Drawing.Point(3, 3);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(332, 22);
			this.panel2.TabIndex = 13;
			this.circularProgress2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.circularProgress2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.circularProgress2.Location = new System.Drawing.Point(0, 0);
			this.circularProgress2.Name = "circularProgress2";
			this.circularProgress2.Size = new System.Drawing.Size(332, 22);
			this.circularProgress2.Style = DevComponents.DotNetBar.eDotNetBarStyle.OfficeXP;
			this.circularProgress2.TabIndex = 0;
			this.circularProgress2.Visible = false;
			base.AcceptButton = this.button1;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.button2;
			base.ClientSize = new System.Drawing.Size(431, 211);
			base.Controls.Add(this.tableLayoutPanel1);
			this.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "frmConnectDataBase";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "الاتصال بالسيرفر";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_coonectionSetting2_FormClosing);
			base.Load += new System.EventHandler(frm_coonectionSetting2_Load);
			base.Shown += new System.EventHandler(frm_coonectionSetting2_Shown);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.tblButtons.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
