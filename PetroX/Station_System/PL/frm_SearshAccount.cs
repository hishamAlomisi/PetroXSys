using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_SearshAccount : dataAcess.BaseForm
	{
		private string accountName;

		private string SelectAccountName;

		private object senderObject;

		private string select_report;

		private string totales;

		private string accountid;

		private double daen;

		private double maden;

		private IContainer components;

		private Label label2;

		private DataGridView dgv_LockProsess;

		private Label label3;

		private Button btn_add;

		private Button button5;

		private PanelEx panelEx4;

		private GroupBox groupBox1;

		private TextBox txt_searsh;

		private DataGridView dgv_accounts;

		private Button button2;

		private SuperTabControl superTabControl1;

		private SuperTabControlPanel superTabControlPanel4;

		private DataGridView dgv_Accountinfo;

		private SuperTabItem superTabItem4;

		private SuperTabControlPanel superTabControlPanel3;

		private SuperTabItem superTabItem3;

		private SuperTabControlPanel superTabControlPanel1;

		private SuperTabItem superTabItem1;

		private SuperTabItem superTabItem2;

		private SuperTabControlPanel superTabControlPanel2;

		private TableLayoutPanel tableLayoutPanel1;

		private TableLayoutPanel tableLayoutPanel2;

		private GroupBox groupBox2;

		public frm_SearshAccount(string acconame)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			accountName = acconame;
		}

		public frm_SearshAccount(string acconame, object sender)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			accountName = acconame;
			senderObject = sender;
		}

		private void frm_SearshAccount_Shown(object sender, EventArgs e)
		{
			dataAcess.Presentation.AccountDirectoryUpdates.Watch(this, getP);
			getP();
		}

		public void getP()
		{
			try
			{
				if (txt_searsh.Text != "")
				{
					dgv_accounts.DataSource = Requests.GetDataWithParameters("select accountnumber as [رقم الحساب],accountname as [اسم الحساب] ,id from tblaccounts where accountname like @name" + AccountVisibility.And("id"), new System.Data.SqlClient.SqlParameter("@name", "%" + txt_searsh.Text + "%"));
					dgv_accounts.Columns[2].Visible = false;
					if (dgv_accounts.Rows.Count > 1)
					{
						accountid = dgv_accounts.Rows[0].Cells[2].Value.ToString();
						dgv_accounts.Rows[0].Cells[2].Selected = true;
						label3.Text = "تفاصيل حساب : " + dgv_accounts.Rows[0].Cells[1].Value.ToString();
						SelectAccountName = dgv_accounts.Rows[0].Cells[1].Value.ToString();
					}
					else
					{
						label3.Text = "تفاصيل حساب : ";
						accountid = "7775288883";
						SelectAccountName = "";
					}
					select_OneTotalReports();
				}
				else
				{
					dgv_accounts.DataSource = Requests.getData("select accountnumber as [رقم الحساب],accountname as [اسم الحساب] ,id from tblaccounts where accountname='000'" + AccountVisibility.And("id"));
					dgv_accounts.Columns[2].Visible = false;
					accountid = "775288883";
					label3.Text = "تفاصيل حساب : ";
					select_OneTotalReports();
					dgv_Accountinfo.DataSource = frm_PersonalInfo.ReadCards("select * from vewPersonalInformation where الاسم ='jhghgfg'");
					SelectAccountName = "";
				}
			}
			catch
			{
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			try
			{
				if (senderObject.GetType().Name.Equals("TextBox"))
				{
					((TextBox)senderObject).Text = SelectAccountName;
				}
				else
				{
					((ComboBox)senderObject).Text = SelectAccountName;
				}
				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void frm_SearshAccount_Load(object sender, EventArgs e)
		{
			dataAcess.Presentation.NativeInputState.Focus(txt_searsh);
			txt_searsh.Text = accountName;
		}

		private void dgv_LockProsess_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_LockProsess_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void txt_searsh_Enter(object sender, EventArgs e)
		{
			txt_searsh.BackColor = Color.DarkTurquoise;
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		public void select_OneTotalReports()
		{
			try
			{
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				new DataTable();
				new DataTable();
				select_report = "select Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,currency as العملة,'h' as [اسم الحساب],Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else ' ' end as [المقابل مدين],Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else ' ' end as [المقابل دائن] from vewMain where accountid=" + accountid + AccountVisibility.And("accountid") + "   group by currency,accountid";
				totales = "select Case When sum(MCAmount) < 0 then round(abs(sum(MCAmount)),3) else 0 end as مدين,Case When sum(MCAmount) > 0 then round(sum(MCAmount),3) else 0 end as دائن  from vewMain where accountid=" + accountid + AccountVisibility.And("accountid") + "   group by currency,accountid ";
				dgv_Accountinfo.DataSource = frm_PersonalInfo.ReadCards("select * from vewPersonalInformation where الاسم like '%" + txt_searsh.Text + "%'");
				dgv_Accountinfo.Columns[0].Visible = false;
				dataTable = Requests.getData(select_report);
				Requests.getData(totales);
				if (dataTable.Rows.Count > 0)
				{
					maden = 0.0;
					daen = 0.0;
					int num = dataTable.Rows.Count;
					for (int i = 0; i < num; i++)
					{
						if (dataTable.Rows[i][0].Equals(" ") && dataTable.Rows[i][1].Equals(" "))
						{
							dataTable.Rows.Remove(dataTable.Rows[i]);
							num--;
							i--;
						}
						else if (dataTable.Rows[i][0].Equals("0") || dataTable.Rows[i][1].Equals("0"))
						{
							dataTable.Rows.Remove(dataTable.Rows[i]);
							num--;
							i--;
						}
					}
					CultureInfo provider = new CultureInfo("en-US");
					for (int j = 0; j < dataTable.Rows.Count; j++)
					{
						if (!dataTable.Rows[j][4].Equals(" "))
						{
							maden += double.Parse(dataTable.Rows[j][4].ToString(), provider);
						}
						if (!dataTable.Rows[j][5].Equals(" "))
						{
							daen += double.Parse(dataTable.Rows[j][5].ToString(), provider);
						}
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][2] = "الاجمالـــــــــي";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = FormatNumber(maden);
					dataTable.Rows[dataTable.Rows.Count - 1][5] = FormatNumber(daen);
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					if (daen - maden > 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصيــــد لـــــه";
						dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
						dataTable.Rows[dataTable.Rows.Count - 1][5] = FormatNumber(daen - maden);
					}
					else if (daen - maden < 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصيــــد عليـــــه";
						dataTable.Rows[dataTable.Rows.Count - 1][4] = FormatNumber(-1.0 * (daen - maden));
						dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					}
					else
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصيــــد صفر";
						dataTable.Rows[dataTable.Rows.Count - 1][4] = "0";
						dataTable.Rows[dataTable.Rows.Count - 1][5] = "0";
					}
					dgv_LockProsess.DataSource = null;
					dgv_LockProsess.DataSource = dataTable;
				}
				else
				{
					dataTable.Clear();
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][2] = "الاجمالـــــــــي";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصيــــد ";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					dgv_LockProsess.DataSource = dataTable;
				}
				dgv_LockProsess.ClearSelection();
				dgv_LockProsess.Columns[3].Visible = false;
				dgv_LockProsess.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dgv_LockProsess.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dgv_LockProsess.Rows[dgv_LockProsess.Rows.Count - 2].DefaultCellStyle.BackColor = Color.LightSkyBlue;
				dgv_LockProsess.Rows[dgv_LockProsess.Rows.Count - 2].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
				dgv_LockProsess.Rows[dgv_LockProsess.Rows.Count - 3].DefaultCellStyle.BackColor = Color.Black;
				dgv_LockProsess.Rows[dgv_LockProsess.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.White;
				dgv_LockProsess.Rows[dgv_LockProsess.Rows.Count - 3].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
			}
			catch
			{
			}
		}

		private void txt_searsh_Leave(object sender, EventArgs e)
		{
			txt_searsh.BackColor = Color.White;
		}

		public void select()
		{
			try
			{
				if (dgv_accounts.GetCellCount(DataGridViewElementStates.Selected) != 0 && !dgv_accounts.CurrentRow.Index.Equals(dgv_accounts.Rows.Count - 1) && dgv_accounts.Rows.Count > 1)
				{
					accountid = dgv_accounts.CurrentRow.Cells[2].Value.ToString();
					label3.Text = "تفاصيل حساب : " + dgv_accounts.CurrentRow.Cells[1].Value.ToString();
					SelectAccountName = dgv_accounts.CurrentRow.Cells[1].Value.ToString();
					select_OneTotalReports();
				}
				else
				{
					accountid = "775288883";
					select_OneTotalReports();
					label3.Text = "تفاصيل حساب : ";
					SelectAccountName = "";
					dgv_Accountinfo.DataSource = frm_PersonalInfo.ReadCards("select * from vewPersonalInformation where الاسم ='jhghgfg'");
				}
			}
			catch
			{
			}
		}

		private void dgv_accounts_SelectionChanged(object sender, EventArgs e)
		{
			select();
		}

		private void txt_searsh_TextChanged(object sender, EventArgs e)
		{
		}

		private void button2_Click(object sender, EventArgs e)
		{
			getP();
		}

		private void txt_searsh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				getP();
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
			this.label2 = new System.Windows.Forms.Label();
			this.dgv_LockProsess = new System.Windows.Forms.DataGridView();
			this.label3 = new System.Windows.Forms.Label();
			this.btn_add = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.panelEx4 = new DevComponents.DotNetBar.PanelEx();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.superTabControl1 = new DevComponents.DotNetBar.SuperTabControl();
			this.superTabControlPanel3 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.superTabItem3 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControlPanel4 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.dgv_Accountinfo = new System.Windows.Forms.DataGridView();
			this.superTabItem4 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControlPanel1 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.superTabItem1 = new DevComponents.DotNetBar.SuperTabItem();
			this.txt_searsh = new System.Windows.Forms.TextBox();
			this.dgv_accounts = new System.Windows.Forms.DataGridView();
			this.button2 = new System.Windows.Forms.Button();
			this.superTabItem2 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControlPanel2 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_LockProsess).BeginInit();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).BeginInit();
			this.superTabControl1.SuspendLayout();
			this.superTabControlPanel3.SuspendLayout();
			this.superTabControlPanel4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_Accountinfo).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dgv_accounts).BeginInit();
			this.groupBox2.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			base.SuspendLayout();
			this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Tahoma", 9f);
			this.label2.Location = new System.Drawing.Point(611, 33);
			this.label2.Name = "label2";
			this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.label2.Size = new System.Drawing.Size(96, 22);
			this.label2.TabIndex = 102;
			this.label2.Text = "كلمة البحث";
			dataGridViewCellStyle.NullValue = null;
			this.dgv_LockProsess.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_LockProsess.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
			this.dgv_LockProsess.BackgroundColor = System.Drawing.SystemColors.Control;
			this.dgv_LockProsess.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.DarkTurquoise;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_LockProsess.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_LockProsess.ColumnHeadersHeight = 25;
			this.dgv_LockProsess.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_LockProsess.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_LockProsess.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_LockProsess.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_LockProsess.EnableHeadersVisualStyles = false;
			this.dgv_LockProsess.Location = new System.Drawing.Point(0, 0);
			this.dgv_LockProsess.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_LockProsess.Name = "dgv_LockProsess";
			this.dgv_LockProsess.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.dgv_LockProsess.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.DarkTurquoise;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_LockProsess.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_LockProsess.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_LockProsess.RowTemplate.ReadOnly = true;
			this.dgv_LockProsess.Size = new System.Drawing.Size(712, 157);
			this.dgv_LockProsess.TabIndex = 4;
			this.dgv_LockProsess.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_LockProsess_CellClick);
			this.dgv_LockProsess.SelectionChanged += new System.EventHandler(dgv_LockProsess_SelectionChanged);
			this.label3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.label3.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.label3.ForeColor = System.Drawing.Color.Black;
			this.label3.Location = new System.Drawing.Point(5, 245);
			this.label3.Name = "label3";
			this.label3.Padding = new System.Windows.Forms.Padding(0, 0, 33, 0);
			this.label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.label3.Size = new System.Drawing.Size(705, 27);
			this.label3.TabIndex = 102;
			this.label3.Text = "تفاصيل حساب:";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(561, 4);
			this.btn_add.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_add.Name = "btn_add";
			this.btn_add.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.btn_add.Size = new System.Drawing.Size(148, 35);
			this.btn_add.TabIndex = 5;
			this.btn_add.Text = "مـــــــوافق";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.button5.Anchor = System.Windows.Forms.AnchorStyles.Right;
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(3, 4);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.button5.Size = new System.Drawing.Size(145, 35);
			this.button5.TabIndex = 7;
			this.button5.Text = "خــــــــــــــــــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.panelEx4.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx4.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx4.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx4.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx4.Font = new System.Drawing.Font("Tahoma", 6.5f);
			this.panelEx4.Location = new System.Drawing.Point(0, 0);
			this.panelEx4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.panelEx4.Name = "panelEx4";
			this.panelEx4.Size = new System.Drawing.Size(741, 34);
			this.panelEx4.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx4.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx4.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx4.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx4.Style.BackgroundImageAlpha = 0;
			this.panelEx4.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx4.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx4.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx4.Style.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx4.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx4.Style.GradientAngle = 90;
			this.panelEx4.Style.UseMnemonic = false;
			this.panelEx4.TabIndex = 155;
			this.panelEx4.Text = "البحث عن حساب";
			this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.groupBox1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
			this.groupBox1.Controls.Add(this.tableLayoutPanel1);
			this.groupBox1.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.groupBox1.Location = new System.Drawing.Point(8, 39);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.groupBox1.Size = new System.Drawing.Size(724, 559);
			this.groupBox1.TabIndex = 12;
			this.groupBox1.TabStop = false;
			this.superTabControl1.ControlBox.CloseBox.Name = "";
			this.superTabControl1.ControlBox.MenuBox.Name = "";
			this.superTabControl1.ControlBox.Name = "";
			this.superTabControl1.ControlBox.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[2]
			{
				this.superTabControl1.ControlBox.CloseBox,
				this.superTabControl1.ControlBox.MenuBox
			});
			this.superTabControl1.Controls.Add(this.superTabControlPanel3);
			this.superTabControl1.Controls.Add(this.superTabControlPanel1);
			this.superTabControl1.Controls.Add(this.superTabControlPanel4);
			this.superTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControl1.Location = new System.Drawing.Point(3, 286);
			this.superTabControl1.Name = "superTabControl1";
			this.superTabControl1.ReorderTabsEnabled = true;
			this.superTabControl1.SelectedTabFont = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.superTabControl1.SelectedTabIndex = 0;
			this.superTabControl1.Size = new System.Drawing.Size(712, 193);
			this.superTabControl1.TabFont = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.superTabControl1.TabIndex = 103;
			this.superTabControl1.Tabs.AddRange(new DevComponents.DotNetBar.BaseItem[2] { this.superTabItem3, this.superTabItem4 });
			this.superTabControl1.Text = "superTabControl1";
			this.superTabControlPanel3.Controls.Add(this.dgv_LockProsess);
			this.superTabControlPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel3.Location = new System.Drawing.Point(0, 36);
			this.superTabControlPanel3.Name = "superTabControlPanel3";
			this.superTabControlPanel3.Size = new System.Drawing.Size(712, 157);
			this.superTabControlPanel3.TabIndex = 0;
			this.superTabControlPanel3.TabItem = this.superTabItem3;
			this.superTabItem3.AttachedControl = this.superTabControlPanel3;
			this.superTabItem3.GlobalItem = false;
			this.superTabItem3.Name = "superTabItem3";
			this.superTabItem3.Text = "رصيد الحساب";
			this.superTabControlPanel4.Controls.Add(this.dgv_Accountinfo);
			this.superTabControlPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel4.Location = new System.Drawing.Point(0, 32);
			this.superTabControlPanel4.Name = "superTabControlPanel4";
			this.superTabControlPanel4.Size = new System.Drawing.Size(498, 210);
			this.superTabControlPanel4.TabIndex = 0;
			this.superTabControlPanel4.TabItem = this.superTabItem4;
			dataGridViewCellStyle6.NullValue = null;
			this.dgv_Accountinfo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
			this.dgv_Accountinfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
			this.dgv_Accountinfo.BackgroundColor = System.Drawing.SystemColors.Control;
			this.dgv_Accountinfo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle7.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle7.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_Accountinfo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
			this.dgv_Accountinfo.ColumnHeadersHeight = 25;
			this.dgv_Accountinfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle8.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle8.NullValue = null;
			dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_Accountinfo.DefaultCellStyle = dataGridViewCellStyle8;
			this.dgv_Accountinfo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_Accountinfo.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_Accountinfo.EnableHeadersVisualStyles = false;
			this.dgv_Accountinfo.Location = new System.Drawing.Point(0, 0);
			this.dgv_Accountinfo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_Accountinfo.Name = "dgv_Accountinfo";
			this.dgv_Accountinfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.dgv_Accountinfo.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle9.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle9.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_Accountinfo.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
			dataGridViewCellStyle10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle10.NullValue = null;
			this.dgv_Accountinfo.RowsDefaultCellStyle = dataGridViewCellStyle10;
			this.dgv_Accountinfo.RowTemplate.ReadOnly = true;
			this.dgv_Accountinfo.Size = new System.Drawing.Size(498, 210);
			this.dgv_Accountinfo.TabIndex = 5;
			this.superTabItem4.AttachedControl = this.superTabControlPanel4;
			this.superTabItem4.GlobalItem = false;
			this.superTabItem4.Name = "superTabItem4";
			this.superTabItem4.Text = "معلومات الحساب";
			this.superTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel1.Location = new System.Drawing.Point(0, 0);
			this.superTabControlPanel1.Name = "superTabControlPanel1";
			this.superTabControlPanel1.Size = new System.Drawing.Size(712, 193);
			this.superTabControlPanel1.TabIndex = 1;
			this.superTabControlPanel1.TabItem = this.superTabItem1;
			this.superTabItem1.AttachedControl = this.superTabControlPanel1;
			this.superTabItem1.GlobalItem = false;
			this.superTabItem1.Name = "superTabItem1";
			this.superTabItem1.Text = "رصيد الحساب";
			this.txt_searsh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.txt_searsh.Location = new System.Drawing.Point(108, 28);
			this.txt_searsh.Name = "txt_searsh";
			this.txt_searsh.Size = new System.Drawing.Size(497, 29);
			this.txt_searsh.TabIndex = 0;
			this.txt_searsh.TextChanged += new System.EventHandler(txt_searsh_TextChanged);
			this.txt_searsh.Enter += new System.EventHandler(txt_searsh_Enter);
			this.txt_searsh.KeyDown += new System.Windows.Forms.KeyEventHandler(txt_searsh_KeyDown);
			this.txt_searsh.Leave += new System.EventHandler(txt_searsh_Leave);
			dataGridViewCellStyle11.NullValue = null;
			this.dgv_accounts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
			this.dgv_accounts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.dgv_accounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
			this.dgv_accounts.BackgroundColor = System.Drawing.SystemColors.Control;
			this.dgv_accounts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle12.BackColor = System.Drawing.Color.DarkTurquoise;
			dataGridViewCellStyle12.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_accounts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
			this.dgv_accounts.ColumnHeadersHeight = 25;
			this.dgv_accounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle13.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle13.NullValue = null;
			dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_accounts.DefaultCellStyle = dataGridViewCellStyle13;
			this.dgv_accounts.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_accounts.EnableHeadersVisualStyles = false;
			this.dgv_accounts.Location = new System.Drawing.Point(4, 62);
			this.dgv_accounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_accounts.Name = "dgv_accounts";
			this.dgv_accounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.dgv_accounts.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle14.BackColor = System.Drawing.Color.DarkTurquoise;
			dataGridViewCellStyle14.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_accounts.RowHeadersDefaultCellStyle = dataGridViewCellStyle14;
			dataGridViewCellStyle15.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle15.NullValue = null;
			this.dgv_accounts.RowsDefaultCellStyle = dataGridViewCellStyle15;
			this.dgv_accounts.RowTemplate.ReadOnly = true;
			this.dgv_accounts.Size = new System.Drawing.Size(706, 177);
			this.dgv_accounts.TabIndex = 3;
			this.dgv_accounts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_LockProsess_CellClick);
			this.dgv_accounts.SelectionChanged += new System.EventHandler(dgv_accounts_SelectionChanged);
			this.button2.Font = new System.Drawing.Font("Tahoma", 6.5f, System.Drawing.FontStyle.Bold);
			this.button2.Image = Station_System.Properties.Resources.Zoom;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(2, 23);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.button2.Size = new System.Drawing.Size(100, 36);
			this.button2.TabIndex = 1;
			this.button2.Text = "بحــــــث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.superTabItem2.GlobalItem = false;
			this.superTabItem2.Name = "superTabItem2";
			this.superTabItem2.Text = "superTabItem2";
			this.superTabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel2.Location = new System.Drawing.Point(0, 0);
			this.superTabControlPanel2.Name = "superTabControlPanel2";
			this.superTabControlPanel2.Size = new System.Drawing.Size(693, 173);
			this.superTabControlPanel2.TabIndex = 2;
			this.superTabControlPanel2.TabItem = this.superTabItem2;
			this.groupBox2.Controls.Add(this.txt_searsh);
			this.groupBox2.Controls.Add(this.button2);
			this.groupBox2.Controls.Add(this.label3);
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.dgv_accounts);
			this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox2.Location = new System.Drawing.Point(3, 3);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(712, 277);
			this.groupBox2.TabIndex = 104;
			this.groupBox2.TabStop = false;
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.superTabControl1, 0, 1);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 25);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 3;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 53.37608f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 37.53301f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(718, 531);
			this.tableLayoutPanel1.TabIndex = 105;
			this.tableLayoutPanel2.ColumnCount = 3;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 152f));
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel2.Controls.Add(this.btn_add, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.button5, 2, 0);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 485);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 1;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(712, 43);
			this.tableLayoutPanel2.TabIndex = 106;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(741, 609);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.panelEx4);
			this.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "frm_SearshAccount";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "البحث عن حساب";
			base.Load += new System.EventHandler(frm_SearshAccount_Load);
			base.Shown += new System.EventHandler(frm_SearshAccount_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_LockProsess).EndInit();
			this.groupBox1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).EndInit();
			this.superTabControl1.ResumeLayout(false);
			this.superTabControlPanel3.ResumeLayout(false);
			this.superTabControlPanel4.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgv_Accountinfo).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dgv_accounts).EndInit();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
