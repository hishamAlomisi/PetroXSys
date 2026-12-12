using System;
using System.ComponentModel;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using dataAcess.Properties;

namespace dataAcess.forms
{
	public class frm_connectServer : BaseForm
	{
		private bool results;

		private string resul;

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

		public frm_connectServer()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private async void button1_Click(object sender, EventArgs e)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			results = false;
			string text = "";
			try
			{
				if (!getDatabases())
				{
					MessageBox.Show(resul + "\n خطأ في عملية الاتصال بالسيرفر", "اعدادات السيرفر", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				Settings.Default.server = cmb_server.Text;
				Settings.Default.password = txt_password.Text;
				registeryClass.setRegistingValue("server", cmb_server.Text);
				registeryClass.setRegistingValue("password", txt_password.Text);
				if (cmb_auth.SelectedIndex == 0)
				{
					text = string.Concat(new string[4] { "false;User ID=", txt_user.Text, ";password=", txt_password.Text });
				}
				else if (cmb_auth.SelectedIndex == 1)
				{
					text = "true";
				}
				Settings.Default.databaseAuth = text;
				Settings.Default.databaseUser = txt_user.Text;
				Settings.Default.Save();
				registeryClass.setRegistingValue("databaseAuth", text);
				registeryClass.setRegistingValue("databaseUser", txt_user.Text);
				registeryClass.initalSystemValues();
				await dataBase.initailAllData();
				msg.infMsg("تمت العملية بنجاح", "اعدادات السيرفر");
				Close();
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message + "\n On Connection");
			}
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
			if (dt.Rows.Count <= 0)
			{
				GetDataSources();
				cmb_server.Text = Settings.Default.server;
			}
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
		}

		private void frm_coonectionSetting2_Shown(object sender, EventArgs e)
		{
			cmb_server.Text = Settings.Default.server;
			if (Settings.Default.server.StartsWith("."))
			{
				cmb_server.Text = Environment.MachineName + Settings.Default.server.Replace(".", "");
				Settings.Default.server = cmb_server.Text;
				Settings.Default.Save();
			}
		}

		private bool getDatabases()
		{
			bool result;
			try
			{
				if (cmb_server.Text == "")
				{
					msg.errorMsg("يجب تحديد السرفر اولا\u064b");
					return false;
				}
				string text = "true;";
				if (cmb_auth.SelectedIndex == 0)
				{
					if (txt_user.Text.Trim() == "")
					{
						msg.errorMsg("يجب ادخال اسم المستخدم اولا\u064b");
						dataAcess.Presentation.NativeInputState.Focus(txt_user);
						return false;
					}
					if (txt_password.Text.Trim() == "")
					{
						msg.errorMsg("يجب ادخال كلمة المرور اولا\u064b");
						dataAcess.Presentation.NativeInputState.Focus(txt_password);
						return false;
					}
					text = "false;User ID=" + txt_user.Text + ";password=" + txt_password.Text + ";";
				}
				SqlConnection sqlConnection = new SqlConnection("Data Source=" + cmb_server.Text + ";Integrated Security=" + text);
				sqlConnection.Open();
				result = sqlConnection.State == ConnectionState.Open;
			}
			catch (Exception ex)
			{
				resul = ex.Message;
				MessageBox.Show(ex.Message + "\n\n getDatabases()");
				result = false;
			}
			return result;
		}

		private void GetDataSources()
		{
			try
			{
				DataTable dataSources = SqlDataSourceEnumerator.Instance.GetDataSources();
				dt.Columns.Add("InstanceName");
				string machineName = Environment.MachineName;
				foreach (object row in dataSources.Rows)
				{
					DataRow dataRow = (DataRow)row;
					if (dataRow["InstanceName"].ToString() == "")
					{
						dt.Rows.Add("(local)");
						dt.Rows.Add(machineName);
					}
					else
					{
						dt.Rows.Add(machineName + "\\" + dataRow["InstanceName"].ToString());
					}
				}
				cmb_server.DataSource = dt;
				cmb_server.DisplayMember = "InstanceName";
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message + "\n\n getDatasource");
			}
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
			base.SuspendLayout();
			this.txt_password.Location = new System.Drawing.Point(122, 93);
			this.txt_password.Name = "txt_password";
			this.txt_password.PasswordChar = '*';
			this.txt_password.Size = new System.Drawing.Size(297, 24);
			this.txt_password.TabIndex = 4;
			this.cmb_server.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_server.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.RecentlyUsedList;
			this.cmb_server.FormattingEnabled = true;
			this.cmb_server.Location = new System.Drawing.Point(122, 12);
			this.cmb_server.Name = "cmb_server";
			this.cmb_server.Size = new System.Drawing.Size(296, 24);
			this.cmb_server.TabIndex = 0;
			this.cmb_server.DropDown += new System.EventHandler(cmb_server_DropDown);
			this.cmb_server.SelectedIndexChanged += new System.EventHandler(cmb_server_SelectedIndexChanged);
			this.cmb_server.SelectedValueChanged += new System.EventHandler(cmb_server_SelectedValueChanged);
			this.cmb_server.DragDrop += new System.Windows.Forms.DragEventHandler(cmb_server_DragDrop);
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(20, 15);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(93, 17);
			this.label1.TabIndex = 5;
			this.label1.Text = "اسم السيرفر";
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(32, 97);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(81, 17);
			this.label2.TabIndex = 6;
			this.label2.Text = "كلمة المرور";
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.Location = new System.Drawing.Point(200, 123);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(106, 39);
			this.button1.TabIndex = 2;
			this.button1.Text = "موافق";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.Location = new System.Drawing.Point(312, 123);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(106, 39);
			this.button2.TabIndex = 3;
			this.button2.Text = "الغاء الأمر";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.cmb_auth.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.RecentlyUsedList;
			this.cmb_auth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_auth.FormattingEnabled = true;
			this.cmb_auth.Items.AddRange(new object[2] { "حماية نظام قواعد البيانات", "حماية نظام التشغيل" });
			this.cmb_auth.Location = new System.Drawing.Point(122, 39);
			this.cmb_auth.Name = "cmb_auth";
			this.cmb_auth.Size = new System.Drawing.Size(296, 24);
			this.cmb_auth.TabIndex = 1;
			this.cmb_auth.SelectedIndexChanged += new System.EventHandler(cmb_auth_SelectedIndexChanged);
			this.txt_user.Location = new System.Drawing.Point(122, 67);
			this.txt_user.Name = "txt_user";
			this.txt_user.Size = new System.Drawing.Size(297, 24);
			this.txt_user.TabIndex = 3;
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(30, 42);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(83, 17);
			this.label4.TabIndex = 9;
			this.label4.Text = "نوع الحماية";
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(5, 70);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(108, 17);
			this.label5.TabIndex = 10;
			this.label5.Text = "اسم المستخدم";
			base.AcceptButton = this.button1;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.button2;
			base.ClientSize = new System.Drawing.Size(431, 171);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.txt_user);
			base.Controls.Add(this.cmb_auth);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.cmb_server);
			base.Controls.Add(this.txt_password);
			this.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "frm_coonectionSetting2";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "الاتصال بالسيرفر";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_coonectionSetting2_FormClosing);
			base.Load += new System.EventHandler(frm_coonectionSetting2_Load);
			base.Shown += new System.EventHandler(frm_coonectionSetting2_Shown);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
