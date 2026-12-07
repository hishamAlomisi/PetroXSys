using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_ExchangeDefrent : dataAcess.BaseForm
	{
		private sealed class ExchangeRequest
		{
			internal string DateFilter;

			internal string BranchValue;

			internal string GroupId;

			internal string CustomersFather;

			internal string SuppliersFather;

			internal string ExistingAccounts;

			internal int BranchIndex;

			internal bool BranchEnabled;

			internal bool PreparePermissions;

			internal double PreviousTotalD;

			internal double PreviousTotalTies;
		}

		private sealed class ExchangeSnapshot : IDisposable
		{
			internal DataTable Table;

			internal double MadenD;

			internal double DaenD;

			internal double TotalD;

			internal double TotalTies;

			internal bool SendEnabled;

			internal bool HasPostingAccount;

			internal bool HasPostableDetails;

			internal string Accounts;

			internal string GeneralAccounts;

			internal string PostingAccount;

			public void Dispose()
			{
				if (Table != null)
				{
					Table.Dispose();
				}
			}
		}

		private sealed class ExchangeReadBuilder : IDisposable
		{
			private readonly FinancialReportReadSession session;

			private readonly ExchangeRequest input;

			private readonly List<DataTable> tables = new List<DataTable>();

			private string list;

			private string acco;

			private string accountsList;

			private string accounts;

			private DataTable dtx;

			private DataTable dtsd;

			internal ExchangeReadBuilder(FinancialReportReadSession session, ExchangeRequest input)
			{
				this.session = session;
				this.input = input;
			}

			private DataTable GetTable(string query)
			{
				DataTable table = session.GetTable(query);
				tables.Add(table);
				return table;
			}

			public void Dispose()
			{
				foreach (DataTable table in tables)
				{
					table.Dispose();
				}
			}

			internal string HeadquartersFilter()
			{
				DataTable table = GetTable("select convert(varchar,id) as sho_type from tblUserGroup where userGroupName<>'مدراء النظام'");
				StringBuilder stringBuilder = new StringBuilder("0");
				foreach (DataRow row in table.Rows)
				{
					stringBuilder.Append(',').Append(row[0].ToString());
				}
				string text = get_Spacial_DeffrentAccount(stringBuilder.ToString());
				return " and vewEx_Deff.parentID in(select parentID from vewMain where AccountID not in(" + text + ") union all select CAST(775288883 AS bigint)) ";
			}

			public string get_accountsList(string gID)
			{
				list = "";
				DataTable dataTable = new DataTable();
				dataTable = GetTable("select accountgroupID from tbl_users_accounts where usergroupID=" + gID);
				if (dataTable.Rows.Count <= 0)
				{
					list = "77528883";
				}
				else
				{
					string text = dataTable.Rows[0][0].ToString();
					dataTable = new DataTable();
					dataTable = GetTable("select accountslist from tblAccountsGroups where id=" + text);
					if (dataTable.Rows.Count <= 0)
					{
						list = "77528883";
					}
					else if (!(dataTable.Rows[0]["accountslist"].ToString() != "") || !(dataTable.Rows[0]["accountslist"].ToString() != " "))
					{
						list = "77528883";
					}
					else
					{
						list = dataTable.Rows[0][0].ToString();
					}
				}
				dtx = new DataTable();
				dtx = GetTable("select accountID from tbl_Accounts_permessions where groupID=" + gID);
				if (dtx.Rows.Count > 0)
				{
					if (list == "")
					{
						list = "775288883";
					}
					for (int i = 0; i < dtx.Rows.Count; i++)
					{
						list = list + "," + dtx.Rows[i][0].ToString();
					}
				}
				return list;
			}

			public string getsList_OFAccount(string branchID, string where)
			{
				acco = "";
				acco = get_accountsList(branchID);
				if (acco == "")
				{
					accountsList = "";
				}
				else
				{
					accountsList = "," + acco;
				}
				DataTable dataTable = new DataTable();
				dataTable = GetTable("select DISTINCT tblAccounts.id,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + branchID + " ");
				DataTable dataTable2 = new DataTable();
				dataTable2 = GetTable("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + branchID + " and accountnumber like '" + input.CustomersFather + "%' and accountnumber<>" + input.CustomersFather);
				if (dataTable2.Rows.Count > 0)
				{
					dataTable.Merge(GetTable("select  tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[0][0].ToString() + "%'  and accountnumber<>" + dataTable2.Rows[0][0].ToString()));
				}
				dataTable2 = new DataTable();
				dataTable2 = GetTable("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + branchID + " and accountnumber like '" + input.SuppliersFather + "%' and accountnumber<>" + input.SuppliersFather);
				if (dataTable2.Rows.Count > 0)
				{
					dataTable.Merge(GetTable("select DISTINCT tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[0][0].ToString() + "%'  and accountnumber<>" + dataTable2.Rows[0][0].ToString()));
				}
				accounts = " and " + where + " in(";
				if (dataTable.Rows.Count > 0)
				{
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						if (dataTable.Rows[i][0].ToString() != "" && dataTable.Rows[i][0].ToString() != " ")
						{
							accounts += dataTable.Rows[i][0].ToString();
							if (i + 1 < dataTable.Rows.Count)
							{
								accounts += ",";
							}
						}
					}
					accounts = accounts + accountsList + ") ";
				}
				else if (accountsList == "")
				{
					accounts = " and " + where + " in(556633,7744555) ";
				}
				else
				{
					accounts = " and " + where + " in(" + acco + ") ";
				}
				accounts = accounts.Replace(", ", ",");
				accounts = accounts.Replace(" ,", ",");
				accounts = accounts.Replace(",,", ",");
				accounts = accounts.Replace(",)", ")");
				return accounts;
			}

			public string get_Spacial_Deffrent_accountsList(string gID)
			{
				list = "";
				DataTable dataTable = new DataTable();
				dataTable = GetTable("select accountgroupID from tbl_users_accounts where usergroupID in(" + gID + ")");
				if (dataTable.Rows.Count <= 0)
				{
					list = "77528883";
				}
				else
				{
					list = "77528883";
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						string text = dataTable.Rows[i][0].ToString();
						dtsd = new DataTable();
						dtsd = GetTable("select accountslist from tblAccountsGroups where id=" + text);
						if (dtsd.Rows.Count > 0 && dtsd.Rows[0]["accountslist"].ToString() != "" && dtsd.Rows[0]["accountslist"].ToString() != " " && dtsd.Rows[0]["accountslist"].ToString() != "0" && dtsd.Rows[0]["accountslist"].ToString() != "775288883")
						{
							list = list + "," + dtsd.Rows[0][0].ToString();
						}
					}
				}
				dtx = new DataTable();
				dtx = GetTable("select tbl_Accounts_permessions.accountID from tbl_Accounts_permessions,tblAccounts where tblAccounts.id=tbl_Accounts_permessions.accountId and tblAccounts.accounttype<>'رئيسي' and tbl_Accounts_permessions.groupID in(" + gID + ")");
				if (dtx.Rows.Count > 0)
				{
					if (list == "")
					{
						list = "775288883";
					}
					for (int j = 0; j < dtx.Rows.Count; j++)
					{
						list = list + "," + dtx.Rows[j][0].ToString();
					}
				}
				return list;
			}

			public string get_Spacial_DeffrentAccount(string branchID)
			{
				acco = "";
				acco = get_Spacial_Deffrent_accountsList(branchID);
				if (acco == "")
				{
					accountsList = "";
				}
				else
				{
					accountsList = "," + acco;
				}
				DataTable dataTable = new DataTable();
				dataTable = GetTable("select DISTINCT tblAccounts.id,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tblAccounts.accounttype<>'رئيسي' and tbl_Accounts_permessions.groupId in(" + branchID + ") ");
				DataTable dataTable2 = new DataTable();
				dataTable2 = GetTable("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId in(" + branchID + ") and accountnumber like '" + input.CustomersFather + "%' and accountnumber<>" + input.CustomersFather);
				if (dataTable2.Rows.Count > 0)
				{
					for (int i = 0; i < dataTable2.Rows.Count; i++)
					{
						dataTable.Merge(GetTable("select  tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[i][0].ToString() + "%' and tblAccounts.accounttype<>'رئيسي' and accountnumber<>" + dataTable2.Rows[i][0].ToString()));
					}
				}
				dataTable2 = new DataTable();
				dataTable2 = GetTable("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId in(" + branchID + ") and accountnumber like '" + input.SuppliersFather + "%' and accountnumber<>" + input.SuppliersFather);
				if (dataTable2.Rows.Count > 0)
				{
					for (int j = 0; j < dataTable2.Rows.Count; j++)
					{
						dataTable.Merge(GetTable("select DISTINCT tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[j][0].ToString() + "%' and tblAccounts.accounttype<>'رئيسي' and accountnumber<>" + dataTable2.Rows[j][0].ToString()));
					}
				}
				accounts = "";
				if (dataTable.Rows.Count > 0)
				{
					for (int k = 0; k < dataTable.Rows.Count; k++)
					{
						accounts += dataTable.Rows[k][0].ToString();
						if (k + 1 < dataTable.Rows.Count)
						{
							accounts += ",";
						}
					}
					accounts += accountsList;
				}
				else if (accountsList == "")
				{
					accounts = "556633,7744555";
				}
				else
				{
					accounts = acco;
				}
				return accounts;
			}
		}

		private readonly CancellationTokenSource exchangeLifetimeCancellation = new CancellationTokenSource();

		private CancellationTokenSource exchangeOperationCancellation;

		private readonly Dictionary<Control, bool> exchangeBusyControls = new Dictionary<Control, bool>();

		private bool isExchangeLoading;

		private bool exchangeBranchesInitialized;

		private bool bindingExchangeBranches;

		private bool exchangeReportValid;

		private bool branchSelectionAllowed;

		private bool exchangeSendEnabled;

		private bool exchangeClosing;

		private bool exchangeHasPostableDetails;

		private string exchangeLoadedIdentity;

		private string exchangeLoadedPermissionIdentity;

		private string exchangeShowText;

		private Label exchangeLoadStatus;

		private Task exchangeActiveLoad = Task.FromResult(0);

		private int exchangeCleanupStarted;

		private int normal;

		private cls_getAccounts exchangePostingHelper;

		private string date_type;

		private double totalTies;

		private double totalD;

		private double madenD;

		private double daenD;

		private string accounts;

		private cls_login bl1 = new cls_login();

		private DataTable dtg = new DataTable();

		private Cls_Permissions per = new Cls_Permissions();


		private string GeneralAccounts;

		private string acco_List;

		private string Quiery;

		private DataTable dtBranches = new DataTable();

		private int checkSend = 1;

		private int z;

		private IContainer components;

		private DataGridView dgv_ExchangeDefferent;

		private ComboBoxEx cmb_showType;

		private DateTimePicker dtp_selected;

		private Button btn_show;

		private Button button1;

		private BalloonTip ballon;

		private Button btn_sendDef;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		private TableLayoutPanel tableLayoutPanel1;

		private ComboBoxEx cmb_branches_Deff;

		private Label label16;

		private Label label1;

		private DateTimePicker send_dtp;

		private cls_getAccounts bl
		{
			get
			{
				if (exchangePostingHelper == null)
				{
					exchangePostingHelper = new cls_getAccounts();
				}
				return exchangePostingHelper;
			}
		}

		public frm_ExchangeDefrent()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			InitializeExchangeLoadingUI();
		}

		public frm_ExchangeDefrent(int count)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			InitializeExchangeLoadingUI();
			normal = count;
		}

		private void btn_sendDef_Click(object sender, EventArgs e)
		{
			if (!EnsurePostingReady())
			{
				return;
			}
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (bl1.checkLoc("insert", send_dtp.Value.Date.ToString("M/d/yyyy"), ""))
			{
				if (Station_System.Properties.Settings.Default.CurrencyDeffAccountID == "" || Station_System.Properties.Settings.Default.CurrencyDeffAccountID == string.Empty)
				{
					MessageBox.Show("يجب عليك تحديد حساب فارق الترحيل قبل ترحيل الفوارق", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					insertDeff();
				}
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		private async void button2_Click(object sender, EventArgs e)
		{
			if (exchangeClosing || base.IsDisposed || base.Disposing)
			{
				return;
			}
			if (isExchangeLoading)
			{
				if (exchangeOperationCancellation != null)
				{
					exchangeOperationCancellation.Cancel();
				}
				return;
			}
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				await RefreshExchangeAsync();
			}
		}

		private void button6_Click(object sender, EventArgs e)
		{
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!bindingExchangeBranches)
			{
				MarkExchangeDirty();
			}
		}

		private void cmb_showType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void dgv_ExchangeDefferent_Paint(object sender, PaintEventArgs e)
		{
			if (exchangeClosing)
			{
				return;
			}
			try
			{
				int num = 0;
				string[] array = new string[6] { " المبلغ", "المقابل التاريخي", "المقابل الحالي", "الفــارق", "fffffff", "" };
				int num2 = 2;
				while (num2 < 9)
				{
					Rectangle cellDisplayRectangle = dgv_ExchangeDefferent.GetCellDisplayRectangle(num2, -1, cutOverflow: true);
					int num3 = dgv_ExchangeDefferent.GetCellDisplayRectangle(num2 + 1, -1, cutOverflow: true).Width;
					cellDisplayRectangle.X++;
					cellDisplayRectangle.Y++;
					cellDisplayRectangle.Width = cellDisplayRectangle.Width + num3 - 2;
					cellDisplayRectangle.Height = cellDisplayRectangle.Height / 2 - 2;
					using (SolidBrush brush = new SolidBrush(dgv_ExchangeDefferent.ColumnHeadersDefaultCellStyle.BackColor))
					{
						e.Graphics.FillRectangle(brush, cellDisplayRectangle);
					}
					using (StringFormat format = new StringFormat
					{
						Alignment = StringAlignment.Center,
						LineAlignment = StringAlignment.Center
					})
					{
						using (SolidBrush brush2 = new SolidBrush(dgv_ExchangeDefferent.ColumnHeadersDefaultCellStyle.ForeColor))
						{
							e.Graphics.DrawString(array[num], dgv_ExchangeDefferent.ColumnHeadersDefaultCellStyle.Font, brush2, cellDisplayRectangle, format);
						}
					}
					num2 += 2;
					num++;
				}
			}
			catch
			{
			}
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		private void frm_ExchangeDefrent_Activated(object sender, EventArgs e)
		{
		}

		private void frm_ExchangeDefrent_FormClosing(object sender, FormClosingEventArgs e)
		{
			exchangeClosing = true;
			if (exchangeOperationCancellation != null)
			{
				exchangeOperationCancellation.Cancel();
			}
			if (Interlocked.CompareExchange(ref exchangeCleanupStarted, 0, 0) == 0)
			{
				exchangeLifetimeCancellation.Cancel();
			}
		}

		private void frm_ExchangeDefrent_GiveFeedback(object sender, GiveFeedbackEventArgs e)
		{
		}

		private void frm_ExchangeDefrent_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			send_dtp.Format = DateTimePickerFormat.Custom;
			send_dtp.CustomFormat = "dd/MM/yyyy";
			InitializeShowTypes();
			branchSelectionAllowed = clsSettings.userGroupName.Contains("مدراء النظام");
			cmb_branches_Deff.Enabled = branchSelectionAllowed;
		}

		private async void frm_ExchangeDefrent_Shown(object sender, EventArgs e)
		{
			bool loaded = await RefreshExchangeAsync(loadRecords: normal > 0);
			if (normal > 0 && loaded && EnsurePostingReady() && MessageBox.Show("سيتم ترحيل الفوارق \n هل ترغب بالمتابعة ؟", "ترحيل فوارق صرف العملات", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				insertDeff();
				Program.DeffRef = 10;
				Close();
			}
		}

		public void get_first()
		{
			if (!exchangeClosing && !isExchangeLoading && !base.IsDisposed && !base.Disposing)
			{
				InitializeShowTypes();
				DataTable branches = FinancialReportDataLoader.RunAsync("فروع فروق العملة", ReadExchangeBranches, exchangeLifetimeCancellation.Token).GetAwaiter().GetResult();
				BindExchangeBranches(branches);
			}
		}

		public void get_showType()
		{
			try
			{
				date_type = "thedate<='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'";
			}
			catch
			{
			}
		}

		public void getValues()
		{
			LoadExchangeSynchronously(preparePermissions: true);
		}

		public void getValues_Ex()
		{
			LoadExchangeSynchronously(preparePermissions: false);
		}

		public void insertDeff()
		{
			if (!EnsurePostingReady())
			{
				return;
			}
			if (dtg.Rows.Count <= 0)
			{
				MessageBox.Show("لاتوجد اي فوارق لترحيلها", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (checkSend > 0)
			{
				MessageBox.Show("هناك تغيير في اختيار الفرع\n\nاضغط على زر عرض قبل الضغط على رز ترحيل الفوارق", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (cmb_branches_Deff.SelectedIndex > 0)
			{
				MessageBox.Show("يرجى التأكد اذا كانت هناك فوارق في فرع المركز الرئيسي وترحيلها\n قبل ترحيل فوارق اي فرع", "يرجى الانتباه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			if (MessageBox.Show("هل ترغب في ترحيل قيد الفوارق لـ" + cmb_branches_Deff.Text, "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
			{
				try
                {
                    string date = send_dtp.Value.Date.ToString("M/d/yyyy");
                    string time = DateTime.Now.ToString();
                    string year = DateTime.Now.Year.ToString();
                    string[] header = { clsSettings.userID, date, "قيد فوارق صرف العملات", "0", time, year };
                    string rounded = "ROUND(CONVERT(float," + totalTies.ToString(CultureInfo.InvariantCulture) + "),3)";
                    string plan = totalTies == 0 ? "" : AccountCeilingPosting.ProposedLine(
                        Convert.ToInt64(Station_System.Properties.Settings.Default.CurrencyDeffAccountID).ToString(), rounded, rounded);
                    AccountCeilingPosting.Execute(0,(db,tx) =>
                    {
                        bl.AddEdite_MixesTies(header, "insert", "قيد مزدوج", tx);
                        string entry = bl.AddEdite_MixesTies(null, "get_maxEntryID", "قيد مزدوج", tx);
                        void Post(string amount,string equivalent,string currency,string account)
                        {
                            string[] line = { clsSettings.userID,date,"ترحيل قيد فوارق",entry,time,year,"Deff",amount,equivalent,currency,account,"ترحيل قيد فوارق" };
                            bl.AddEdite_MixesT(line,"قيد مزدوج",tx);
                        }
                        for (int i=0; i<dgv_ExchangeDefferent.Rows.Count-3; i++)
                        {
                            var cells=dgv_ExchangeDefferent.Rows[i].Cells;
                            double difference=Convert.ToDouble(cells[8].Value)-Convert.ToDouble(cells[7].Value);
                            Post("0",difference.ToString(),cells["currencyid"].Value.ToString(),cells[9].Value.ToString());
                        }
                        if (totalTies != 0) Post(totalTies.ToString(),totalTies.ToString(),"1",Station_System.Properties.Settings.Default.CurrencyDeffAccountID);
                        return entry;
                    },plan);
                    getValues();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

		public int terheel(int cx)
		{
			if (isExchangeLoading)
			{
				return 0;
			}
			try
			{
				z = 0;
				if (cx > 0)
				{
					getValues();
					if (!EnsurePostingReady())
					{
						return 0;
					}
					if (MessageBox.Show("سيتم ترحيل الفوارق \n هل ترغب بالمتابعة ؟", "ترحيل فوارق صرف العملات", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						insertDeff();
						z = 10;
					}
				}
			}
			catch
			{
				z = 0;
			}
			return z;
		}

		private void dtp_selected_ValueChanged_1(object sender, EventArgs e)
		{
			if (!exchangeClosing && !base.IsDisposed && !base.Disposing)
			{
				if (!NativeFieldPin.IsPinned(send_dtp)) send_dtp.Value = dtp_selected.Value;
				MarkExchangeDirty();
			}
		}

		private void InitializeExchangeLoadingUI()
		{
			exchangeShowText = btn_show.Text;
			exchangeLoadStatus = new Label
			{
				Name = "exchangeLoadStatus",
				AutoSize = true,
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleRight,
				ForeColor = Color.DarkSlateGray,
				Margin = new System.Windows.Forms.Padding(3, 3, 3, 3),
				Visible = false
			};
			tableLayoutPanel1.SuspendLayout();
			tableLayoutPanel1.RowCount = 3;
			tableLayoutPanel1.RowStyles.Insert(1, new RowStyle(SizeType.AutoSize));
			tableLayoutPanel1.SetRow(dgv_ExchangeDefferent, 2);
			tableLayoutPanel1.Controls.Add(exchangeLoadStatus, 0, 1);
			tableLayoutPanel1.ResumeLayout();
			base.Disposed += ExchangeDisposed;
		}

		private void ExchangeDisposed(object sender, EventArgs e)
		{
			exchangeClosing = true;
			if (Interlocked.Exchange(ref exchangeCleanupStarted, 1) != 0)
			{
				return;
			}
			exchangeLifetimeCancellation.Cancel();
			Task task = exchangeActiveLoad;
			if (task.IsCompleted)
			{
				exchangeLifetimeCancellation.Dispose();
				return;
			}
			task.ContinueWith(delegate
			{
				exchangeLifetimeCancellation.Dispose();
			}, TaskScheduler.Default);
		}

		private void InitializeShowTypes()
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add("toDay", "حتى يوم");
			cmb_showType.DataSource = dataTable;
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
		}

		private static DataTable ReadExchangeBranches(FinancialReportReadSession session)
		{
			DataTable dataTable = new DataTable();
			try
			{
				dataTable.Columns.Add("sho_type");
				dataTable.Columns.Add("sho_diplay");
				dataTable.Rows.Add("all", "<كافة الفروع>");
				using (DataTable table = session.GetTable("select convert(varchar,id) as sho_type,case when userGroupName='مدراء النظام' then 'المركز الرئيسي' else userGroupName end as sho_diplay from tblUserGroup where userGroupName='مدراء النظام'"))
				{
					dataTable.Merge(table);
				}
				if (dataTable.Rows.Count >= 2)
				{
					dataTable.Rows[0][0] = dataTable.Rows[1][0];
				}
				using (DataTable table2 = session.GetTable("select convert(varchar,id) as sho_type,case when userGroupName='مدراء النظام' then 'المركز الرئيسي' else userGroupName end as sho_diplay from tblUserGroup where userGroupName<>'مدراء النظام'"))
				{
					dataTable.Merge(table2);
				}
				dataTable.Rows.RemoveAt(0);
				return dataTable;
			}
			catch
			{
				dataTable.Dispose();
				throw;
			}
		}

		private void BindExchangeBranches(DataTable branches)
		{
			if (exchangeClosing || base.IsDisposed || base.Disposing)
			{
				branches.Dispose();
				return;
			}
			bindingExchangeBranches = true;
			try
			{
				DataTable dataTable = cmb_branches_Deff.DataSource as DataTable;
				cmb_branches_Deff.DataSource = branches;
				if (exchangeClosing || base.IsDisposed || base.Disposing)
				{
					branches.Dispose();
					return;
				}
				cmb_branches_Deff.DisplayMember = "sho_diplay";
				cmb_branches_Deff.ValueMember = "sho_type";
				branchSelectionAllowed = clsSettings.userGroupName.Contains("مدراء النظام");
				if (!branchSelectionAllowed)
				{
					cmb_branches_Deff.Text = clsSettings.userGroupName;
				}
				cmb_branches_Deff.Enabled = !isExchangeLoading && branchSelectionAllowed;
				if (isExchangeLoading)
				{
					exchangeBusyControls[cmb_branches_Deff] = branchSelectionAllowed;
				}
				exchangeBranchesInitialized = true;
				if (dataTable != null && dataTable != branches)
				{
					dataTable.Dispose();
				}
			}
			finally
			{
				bindingExchangeBranches = false;
			}
			MarkExchangeDirty();
		}

		private void MarkExchangeDirty()
		{
			checkSend = Math.Max(1, checkSend);
			exchangeReportValid = false;
			if (!exchangeClosing && !base.IsDisposed && !base.Disposing)
			{
				btn_sendDef.Enabled = false;
			}
		}

		private ExchangeRequest CaptureExchangeRequest(bool preparePermissions)
		{
			bool flag = (isExchangeLoading ? branchSelectionAllowed : cmb_branches_Deff.Enabled);
			return new ExchangeRequest
			{
				DateFilter = "thedate<='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'",
				BranchIndex = cmb_branches_Deff.SelectedIndex,
				BranchValue = Convert.ToString(cmb_branches_Deff.SelectedValue),
				BranchEnabled = flag,
				GroupId = (flag ? Convert.ToString(cmb_branches_Deff.SelectedValue) : Program.groupUser_id.ToString()),
				CustomersFather = Station_System.Properties.Settings.Default.cusomersFather,
				SuppliersFather = Station_System.Properties.Settings.Default.mordenID,
				ExistingAccounts = accounts,
				PreparePermissions = preparePermissions,
				PreviousTotalD = totalD,
				PreviousTotalTies = totalTies
			};
		}

		private static string ExchangeIdentity(ExchangeRequest request)
		{
			return request.DateFilter + "|" + ExchangePermissionIdentity(request);
		}

		private static string ExchangePermissionIdentity(ExchangeRequest request)
		{
			return request.BranchIndex + "|" + request.BranchValue + "|" + request.BranchEnabled + "|" + request.GroupId + "|" + request.CustomersFather + "|" + request.SuppliersFather;
		}

		private bool EnsurePostingReady()
		{
			if (exchangeClosing || isExchangeLoading || !exchangeReportValid || checkSend > 0 || base.IsDisposed || base.Disposing || exchangeLoadedIdentity != ExchangeIdentity(CaptureExchangeRequest(preparePermissions: true)))
			{
				MarkExchangeDirty();
				return false;
			}
			return exchangeHasPostableDetails;
		}

		private void SetExchangeBusy(bool busy, string message)
		{
			isExchangeLoading = busy;
			if (exchangeClosing || base.IsDisposed || base.Disposing)
			{
				return;
			}
			if (busy)
			{
				exchangeBusyControls.Clear();
				Control[] array = new Control[5] { cmb_branches_Deff, cmb_showType, dtp_selected, send_dtp, btn_sendDef };
				foreach (Control control in array)
				{
					exchangeBusyControls.Add(control, control.Enabled);
					control.Enabled = false;
					if (exchangeClosing || base.IsDisposed || base.Disposing)
					{
						return;
					}
				}
				btn_show.Text = "إلغاء التحميل";
				exchangeLoadStatus.Text = message;
				exchangeLoadStatus.Visible = true;
			}
			else
			{
				foreach (KeyValuePair<Control, bool> exchangeBusyControl in exchangeBusyControls)
				{
					exchangeBusyControl.Key.Enabled = exchangeBusyControl.Value;
					if (exchangeClosing || base.IsDisposed || base.Disposing)
					{
						return;
					}
				}
				exchangeBusyControls.Clear();
				btn_sendDef.Enabled = exchangeReportValid && exchangeSendEnabled && exchangeHasPostableDetails;
				btn_show.Text = exchangeShowText;
			}
			base.UseWaitCursor = busy;
		}

		private async Task<bool> RefreshExchangeAsync(bool loadRecords = true)
		{
			if (exchangeClosing || isExchangeLoading || base.IsDisposed || base.Disposing || exchangeLifetimeCancellation.IsCancellationRequested)
			{
				return false;
			}
			MarkExchangeDirty();
			if (exchangeClosing || base.IsDisposed || base.Disposing || exchangeLifetimeCancellation.IsCancellationRequested)
			{
				return false;
			}
			bool loaded = false;
			Exception failure = null;
			CancellationTokenSource operation = CancellationTokenSource.CreateLinkedTokenSource(exchangeLifetimeCancellation.Token);
			try
			{
				exchangeOperationCancellation = operation;
				SetExchangeBusy(busy: true, loadRecords ? "جار\u064d تحميل فروق العملة..." : "جار\u064d تحميل الفروع...");
				try
				{
					Progress<FinancialReportLoadProgress> progress = new Progress<FinancialReportLoadProgress>(delegate(FinancialReportLoadProgress value)
					{
						if (!exchangeClosing && !base.IsDisposed && !base.Disposing && isExchangeLoading && exchangeOperationCancellation == operation)
						{
							exchangeLoadStatus.Text = value.Message + " (" + value.ElapsedSeconds + " ثانية)";
						}
					});
					if (!exchangeBranchesInitialized)
					{
						DataTable branches = await (Task<DataTable>)(exchangeActiveLoad = FinancialReportDataLoader.RunAsync("فروع فروق العملة", ReadExchangeBranches, operation.Token, progress));
						if (exchangeClosing || base.IsDisposed || base.Disposing || operation.IsCancellationRequested)
						{
							branches.Dispose();
							return false;
						}
						BindExchangeBranches(branches);
						if (exchangeClosing || base.IsDisposed || base.Disposing)
						{
							return false;
						}
					}
					if (!loadRecords)
					{
						exchangeLoadStatus.Visible = false;
						return false;
					}
					ExchangeRequest request = CaptureExchangeRequest(preparePermissions: true);
					using (ExchangeSnapshot snapshot = await (Task<ExchangeSnapshot>)(exchangeActiveLoad = FinancialReportDataLoader.RunAsync("فروق صرف العملات", (FinancialReportReadSession session) => BuildExchangeSnapshot(session, request), operation.Token, progress)))
					{
						if (exchangeClosing || base.IsDisposed || base.Disposing || operation.IsCancellationRequested)
						{
							return false;
						}
						if (ExchangeIdentity(request) != ExchangeIdentity(CaptureExchangeRequest(preparePermissions: true)))
						{
							return false;
						}
						PublishExchangeSnapshot(snapshot, request);
						if (exchangeClosing || base.IsDisposed || base.Disposing)
						{
							return false;
						}
					}
					exchangeLoadStatus.Visible = false;
					loaded = true;
				}
				catch (OperationCanceledException)
				{
					if (!exchangeClosing && !base.IsDisposed && !base.Disposing)
					{
						exchangeLoadStatus.Text = "أ\u064fلغي التحميل. اضغط عرض لتحديث الفوارق قبل الترحيل.";
					}
				}
				catch (Exception ex2)
				{
					Exception error = ex2;
					if (!exchangeClosing && !base.IsDisposed && !base.Disposing)
					{
						exchangeLoadStatus.Text = ExchangeFailureStatus(error);
						failure = error;
					}
				}
				finally
				{
					exchangeOperationCancellation = null;
					isExchangeLoading = false;
					if (!exchangeClosing && !base.IsDisposed && !base.Disposing)
					{
						SetExchangeBusy(busy: false, null);
					}
				}
			}
			finally
			{
				if (operation != null)
				{
					((IDisposable)operation).Dispose();
				}
			}
			if (failure != null && !exchangeClosing && !base.IsDisposed && !base.Disposing)
			{
				MessageBox.Show(failure.Message + "\nبقيت النتائج السابقة معروضة.", "فروق صرف العملات", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			return loaded;
		}

		private static string ExchangeFailureStatus(Exception error)
		{
			if (error is FinancialReportLoadException ex)
			{
				return (ex.IsTimeout ? "انتهت مهلة تحميل الفوارق." : "تعذر تحميل الفوارق.") + " المرجع: " + ex.ReferenceId + ". اضغط عرض لإعادة المحاولة قبل الترحيل.";
			}
			return "تعذر تحديث الفوارق. اضغط عرض لإعادة المحاولة قبل الترحيل.";
		}

		private void LoadExchangeSynchronously(bool preparePermissions)
		{
			if (exchangeClosing || isExchangeLoading || base.IsDisposed || base.Disposing || exchangeLifetimeCancellation.IsCancellationRequested)
			{
				return;
			}
			MarkExchangeDirty();
			try
			{
				if (!exchangeBranchesInitialized && preparePermissions)
				{
					get_first();
				}
				ExchangeRequest request = CaptureExchangeRequest(preparePermissions);
				using (ExchangeSnapshot snapshot = ((Task<ExchangeSnapshot>)(exchangeActiveLoad = FinancialReportDataLoader.RunAsync("فروق صرف العملات", (FinancialReportReadSession session) => BuildExchangeSnapshot(session, request), exchangeLifetimeCancellation.Token))).GetAwaiter().GetResult())
				{
					PublishExchangeSnapshot(snapshot, request);
				}
				if (!exchangeClosing && !base.IsDisposed && !base.Disposing)
				{
					exchangeLoadStatus.Visible = false;
					btn_sendDef.Enabled = exchangeReportValid && exchangeSendEnabled && exchangeHasPostableDetails;
				}
			}
			catch (OperationCanceledException)
			{
				MarkExchangeDirty();
			}
			catch (Exception ex2)
			{
				MarkExchangeDirty();
				if (!exchangeClosing && !base.IsDisposed && !base.Disposing)
				{
					exchangeLoadStatus.Visible = true;
					exchangeLoadStatus.Text = ExchangeFailureStatus(ex2);
					MessageBox.Show(ex2.Message + "\nبقيت النتائج السابقة معروضة.", "فروق صرف العملات", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}

		private static ExchangeSnapshot BuildExchangeSnapshot(FinancialReportReadSession session, ExchangeRequest input)
		{
			using (ExchangeReadBuilder exchangeReadBuilder = new ExchangeReadBuilder(session, input))
			{
				string text = input.ExistingAccounts;
				string text2 = "";
				string postingAccount = null;
				bool hasPostingAccount = false;
				if (input.PreparePermissions)
				{
					text = " ";
					if (input.BranchIndex >= 0)
					{
						using (DataTable dataTable = session.GetTable("select DISTINCT tblAccounts.id,tbl_Accounts_permessions.fathernumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + input.GroupId + " and tbl_Accounts_permessions.fatherNumber='4126' "))
						{
							postingAccount = ((dataTable.Rows.Count == 0) ? "" : dataTable.Rows[0][0].ToString());
						}
						hasPostingAccount = true;
						text = exchangeReadBuilder.getsList_OFAccount(input.GroupId, "accountid");
					}
					if (input.BranchIndex == 0)
					{
						text2 = exchangeReadBuilder.HeadquartersFilter();
						text = text2;
					}
				}
				string query = " select currencyname as [العملة], case when sum(amount)<0 then round(abs(sum(amount)),2) else 0 end as maden, case when sum(amount)>0 then round(sum(amount),2) else 0 end as daen, case when sum(mcamount)<0 then round(abs(sum(mcamount)),2) else 0 end as mcmaden, case when sum(mcamount)>0 then round(sum(mcamount),2) else 0 end as mcdaen, case when sum(exchangeamount)<0 then round(abs(sum(exchangeamount)),2) else 0 end as Exmaden, case when sum(exchangeamount)>0 then round(sum(exchangeamount),2) else 0 end as Exdaen, case when sum(defferent)<0 then round(abs(sum(defferent)),2) else 0 end as defmaden, case when sum(defferent)>0 then round(sum(defferent),2) else 0 end as defdaen, accountid as [رقم الحساب], accountname as [اسم الحساب],vewEx_Deff.currencyid from vewEx_Deff,tblaccounts,tblcurrencies where tblaccounts.id=vewEx_Deff.accountid and tblcurrencies.id=vewEx_Deff.currencyid and mcamount<>amount  and " + input.DateFilter + text + " group by accountid,accountname,currencyname,vewEx_Deff.currencyid";
				using (DataTable dataTable2 = session.GetTable(query))
				{
					ExchangeSnapshot exchangeSnapshot = ProjectExchangeRows(dataTable2, input.PreviousTotalD, input.PreviousTotalTies, session.CancellationToken);
					exchangeSnapshot.Accounts = text;
					exchangeSnapshot.GeneralAccounts = text2;
					exchangeSnapshot.PostingAccount = postingAccount;
					exchangeSnapshot.HasPostingAccount = hasPostingAccount;
					return exchangeSnapshot;
				}
			}
		}

		private static string FormatExchangeNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		private static ExchangeSnapshot ProjectExchangeRows(DataTable dataTable, double previousTotalD, double previousTotalTies, CancellationToken token)
		{
			ExchangeSnapshot exchangeSnapshot = new ExchangeSnapshot
			{
				TotalD = previousTotalD,
				TotalTies = previousTotalTies
			};
			try
			{
				token.ThrowIfCancellationRequested();
				exchangeSnapshot.HasPostableDetails = HasExchangePostableDetails(dataTable);
				exchangeSnapshot.Table = new DataTable();
				exchangeSnapshot.Table.Columns.Add("العملة");
				exchangeSnapshot.Table.Columns.Add("عـ1 \n مدين");
				exchangeSnapshot.Table.Columns.Add("عـ1 \n دائن");
				exchangeSnapshot.Table.Columns.Add("عـ2 \n مدين");
				exchangeSnapshot.Table.Columns.Add("عـ2 \n دائن");
				exchangeSnapshot.Table.Columns.Add("عـ3 \n مدين");
				exchangeSnapshot.Table.Columns.Add("عـ3 \n دائن");
				exchangeSnapshot.Table.Columns.Add("عـ4 \n مدين");
				exchangeSnapshot.Table.Columns.Add("عـ4 \n دائن");
				exchangeSnapshot.Table.Columns.Add("رقم الحساب");
				exchangeSnapshot.Table.Columns.Add("اسم الحساب");
				exchangeSnapshot.Table.Columns.Add("currencyid");
				if (dataTable.Rows.Count <= 0)
				{
					exchangeSnapshot.DaenD = 0.0;
					exchangeSnapshot.MadenD = 0.0;
					exchangeSnapshot.SendEnabled = false;
					dataAcess.Presentation.GridSummaryRows.Mark(exchangeSnapshot.Table.Rows.Add());
					for (int i = 1; i < exchangeSnapshot.Table.Columns.Count - 1; i++)
					{
						exchangeSnapshot.Table.Rows[0][i] = "0";
					}
				}
				else
				{
					exchangeSnapshot.DaenD = 0.0;
					exchangeSnapshot.MadenD = 0.0;
					exchangeSnapshot.Table.Clear();
					for (int j = 0; j < dataTable.Rows.Count; j++)
					{
						token.ThrowIfCancellationRequested();
						if (!dataTable.Rows[j][8].ToString().Equals("0") || !dataTable.Rows[j][7].ToString().Equals("0"))
						{
							exchangeSnapshot.Table.Rows.Add();
							for (int k = 0; k < dataTable.Columns.Count; k++)
							{
								exchangeSnapshot.Table.Rows[j][k] = dataTable.Rows[j][k];
							}
							exchangeSnapshot.DaenD += Convert.ToDouble(dataTable.Rows[j][8].ToString());
							exchangeSnapshot.MadenD += Convert.ToDouble(dataTable.Rows[j][7].ToString());
						}
						else
						{
							dataTable.Rows.Remove(dataTable.Rows[j]);
							j--;
						}
					}
				}
				if (exchangeSnapshot.Table.Rows.Count > 0)
				{
					dataAcess.Presentation.GridSummaryRows.Mark(exchangeSnapshot.Table.Rows.Add());
					exchangeSnapshot.SendEnabled = true;
					exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][7] = FormatExchangeNumber(exchangeSnapshot.MadenD);
					exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][8] = FormatExchangeNumber(exchangeSnapshot.DaenD);
					exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][10] = "الاجمــــــالي";
					exchangeSnapshot.TotalD = exchangeSnapshot.DaenD - exchangeSnapshot.MadenD;
					dataAcess.Presentation.GridSummaryRows.Mark(exchangeSnapshot.Table.Rows.Add());
					exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][10] = "الرصـــــيد";
					if (exchangeSnapshot.TotalD > 0.0)
					{
						exchangeSnapshot.TotalTies = -1.0 * exchangeSnapshot.TotalD;
						exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][8] = FormatExchangeNumber(exchangeSnapshot.TotalD);
						exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][7] = "0";
					}
					else if (exchangeSnapshot.TotalD >= 0.0)
					{
						exchangeSnapshot.TotalTies = 0.0;
						exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][8] = "0";
						exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][7] = "0";
					}
					else
					{
						exchangeSnapshot.TotalTies = -1.0 * exchangeSnapshot.TotalD;
						exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][8] = "0";
						exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][7] = FormatExchangeNumber(-1.0 * exchangeSnapshot.TotalD);
					}
				}
				else
				{
					exchangeSnapshot.Table.Clear();
					dataAcess.Presentation.GridSummaryRows.Mark(exchangeSnapshot.Table.Rows.Add());
					for (int l = 1; l < exchangeSnapshot.Table.Columns.Count - 1; l++)
					{
						exchangeSnapshot.Table.Rows[0][l] = "0";
					}
					exchangeSnapshot.SendEnabled = false;
					dataAcess.Presentation.GridSummaryRows.Mark(exchangeSnapshot.Table.Rows.Add());
					exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][8] = "0";
					exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][7] = "0";
					exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][10] = "الاجمــــالي";
					dataAcess.Presentation.GridSummaryRows.Mark(exchangeSnapshot.Table.Rows.Add());
					exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][10] = "الرصـــــيد";
					exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][8] = "0";
					exchangeSnapshot.Table.Rows[exchangeSnapshot.Table.Rows.Count - 1][7] = "0";
				}
				token.ThrowIfCancellationRequested();
				return exchangeSnapshot;
			}
			catch
			{
				exchangeSnapshot.Dispose();
				throw;
			}
		}

		private void PublishExchangeSnapshot(ExchangeSnapshot snapshot, ExchangeRequest request)
		{
			if (exchangeClosing || base.IsDisposed || base.Disposing)
			{
				return;
			}
			DataTable dataTable = dtg;
			string currencyDeffAccountID = Station_System.Properties.Settings.Default.CurrencyDeffAccountID;
			dgv_ExchangeDefferent.SuspendLayout();
			try
			{
				dtg = snapshot.Table;
				ApplyExchangeGridStyles();
				if (exchangeClosing || base.IsDisposed || base.Disposing)
				{
					dtg = dataTable;
					return;
				}
				if (snapshot.HasPostingAccount)
				{
					Station_System.Properties.Settings.Default.CurrencyDeffAccountID = snapshot.PostingAccount;
					Station_System.Properties.Settings.Default.Save();
				}
				madenD = snapshot.MadenD;
				daenD = snapshot.DaenD;
				totalD = snapshot.TotalD;
				totalTies = snapshot.TotalTies;
				accounts = snapshot.Accounts;
				GeneralAccounts = snapshot.GeneralAccounts;
				date_type = request.DateFilter;
				exchangeSendEnabled = snapshot.SendEnabled;
				exchangeHasPostableDetails = snapshot.HasPostableDetails;
				exchangeLoadedIdentity = ExchangeIdentity(request);
				exchangeReportValid = request.PreparePermissions || exchangeLoadedPermissionIdentity == ExchangePermissionIdentity(request);
				if (request.PreparePermissions)
				{
					exchangeLoadedPermissionIdentity = ExchangePermissionIdentity(request);
				}
				checkSend = ((!exchangeReportValid) ? Math.Max(1, checkSend) : 0);
				snapshot.Table = null;
				if (dataTable != null && dataTable != dtg)
				{
					dataTable.Dispose();
				}
			}
			catch
			{
				dtg = dataTable;
				if (exchangeClosing || base.IsDisposed || base.Disposing)
				{
					throw;
				}
				try
				{
					if (dataTable != null && dataTable.Columns.Count == 12 && dataTable.Rows.Count > 0)
					{
						ApplyExchangeGridStyles();
					}
					else
					{
						dgv_ExchangeDefferent.DataSource = dataTable;
					}
				}
				finally
				{
					Station_System.Properties.Settings.Default.CurrencyDeffAccountID = currencyDeffAccountID;
					MarkExchangeDirty();
				}
				throw;
			}
			finally
			{
				if (!exchangeClosing && !base.IsDisposed && !base.Disposing)
				{
					dgv_ExchangeDefferent.ResumeLayout();
				}
			}
		}

		private static bool HasExchangePostableDetails(DataTable raw)
		{
			foreach (DataRow row in raw.Rows)
			{
				if (!row[8].ToString().Equals("0") || !row[7].ToString().Equals("0"))
				{
					return true;
				}
			}
			return false;
		}

		private void ApplyExchangeGridStyles()
		{
			if (exchangeClosing || base.IsDisposed || base.Disposing)
			{
				return;
			}
			dgv_ExchangeDefferent.DataSource = dtg;
			if (exchangeClosing || base.IsDisposed || base.Disposing)
			{
				return;
			}
			dgv_ExchangeDefferent.Columns["currencyid"].Visible = false;
			dgv_ExchangeDefferent.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgv_ExchangeDefferent.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dgv_ExchangeDefferent.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;
			dgv_ExchangeDefferent.Rows[dgv_ExchangeDefferent.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Black;
			dgv_ExchangeDefferent.Rows[dgv_ExchangeDefferent.Rows.Count - 2].DefaultCellStyle.ForeColor = Color.White;
			dgv_ExchangeDefferent.Rows[dgv_ExchangeDefferent.Rows.Count - 3].DefaultCellStyle.BackColor = Color.LightSkyBlue;
			for (int i = 0; i < 10; i++)
			{
				if (exchangeClosing || base.IsDisposed || base.Disposing)
				{
					return;
				}
				dgv_ExchangeDefferent.Columns[i].Width = 100;
			}
			if (!exchangeClosing && !base.IsDisposed && !base.Disposing)
			{
				dgv_ExchangeDefferent.Columns[10].Width = 300;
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
			this.dgv_ExchangeDefferent = new System.Windows.Forms.DataGridView();
			this.button1 = new System.Windows.Forms.Button();
			this.btn_sendDef = new System.Windows.Forms.Button();
			this.btn_show = new System.Windows.Forms.Button();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.cmb_branches_Deff = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label1 = new System.Windows.Forms.Label();
			this.label16 = new System.Windows.Forms.Label();
			this.send_dtp = new System.Windows.Forms.DateTimePicker();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_ExchangeDefferent).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			dataGridViewCellStyle.NullValue = null;
			this.dgv_ExchangeDefferent.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_ExchangeDefferent.BackgroundColor = System.Drawing.Color.Azure;
			this.dgv_ExchangeDefferent.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.NullValue = null;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_ExchangeDefferent.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_ExchangeDefferent.ColumnHeadersHeight = 52;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_ExchangeDefferent.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_ExchangeDefferent.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_ExchangeDefferent.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_ExchangeDefferent.EnableHeadersVisualStyles = false;
			this.dgv_ExchangeDefferent.Location = new System.Drawing.Point(3, 264);
			this.dgv_ExchangeDefferent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_ExchangeDefferent.Name = "dgv_ExchangeDefferent";
			this.dgv_ExchangeDefferent.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_ExchangeDefferent.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			this.dgv_ExchangeDefferent.RowHeadersVisible = false;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_ExchangeDefferent.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_ExchangeDefferent.Size = new System.Drawing.Size(1490, 199);
			this.dgv_ExchangeDefferent.TabIndex = 212;
			this.dgv_ExchangeDefferent.Paint += new System.Windows.Forms.PaintEventHandler(dgv_ExchangeDefferent_Paint);
			this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button1.Image = Station_System.Properties.Resources.Exit;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(14, 121);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(203, 39);
			this.button1.TabIndex = 553;
			this.button1.Text = "خـــروج";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.btn_sendDef.Enabled = false;
			this.btn_sendDef.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btn_sendDef.Image = Station_System.Properties.Resources.Sync1;
			this.btn_sendDef.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_sendDef.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_sendDef.Location = new System.Drawing.Point(235, 121);
			this.btn_sendDef.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_sendDef.Name = "btn_sendDef";
			this.btn_sendDef.Size = new System.Drawing.Size(285, 39);
			this.btn_sendDef.TabIndex = 11;
			this.btn_sendDef.Text = "تـــــرحــيل قيــــد الفــــوارق";
			this.btn_sendDef.UseVisualStyleBackColor = true;
			this.btn_sendDef.Click += new System.EventHandler(btn_sendDef_Click);
			this.btn_show.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btn_show.Image = Station_System.Properties.Resources.Sync1;
			this.btn_show.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_show.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_show.Location = new System.Drawing.Point(14, 21);
			this.btn_show.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_show.Name = "btn_show";
			this.btn_show.Size = new System.Drawing.Size(203, 71);
			this.btn_show.TabIndex = 11;
			this.btn_show.Text = "عـــــــــــرض";
			this.btn_show.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_show.UseVisualStyleBackColor = true;
			this.btn_show.Click += new System.EventHandler(button2_Click);
			this.cmb_showType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showType.Enabled = false;
			this.cmb_showType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.ItemHeight = 19;
			this.cmb_showType.Location = new System.Drawing.Point(412, 28);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(108, 25);
			this.cmb_showType.TabIndex = 1014;
			this.cmb_showType.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged);
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected.Location = new System.Drawing.Point(235, 29);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(171, 24);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.ValueChanged += new System.EventHandler(dtp_selected_ValueChanged_1);
			this.groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Location = new System.Drawing.Point(476, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 0, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(545, 254);
			this.groupBox4.TabIndex = 276;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.cmb_branches_Deff);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Controls.Add(this.label16);
			this.groupBox3.Controls.Add(this.button1);
			this.groupBox3.Controls.Add(this.cmb_showType);
			this.groupBox3.Controls.Add(this.send_dtp);
			this.groupBox3.Controls.Add(this.dtp_selected);
			this.groupBox3.Controls.Add(this.btn_sendDef);
			this.groupBox3.Controls.Add(this.btn_show);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(5, 72);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(534, 176);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.cmb_branches_Deff.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_branches_Deff.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_branches_Deff.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_branches_Deff.DisplayMember = "Text";
			this.cmb_branches_Deff.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_branches_Deff.Enabled = false;
			this.cmb_branches_Deff.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_branches_Deff.FocusHighlightEnabled = true;
			this.cmb_branches_Deff.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_branches_Deff.ForeColor = System.Drawing.Color.Black;
			this.cmb_branches_Deff.FormattingEnabled = true;
			this.cmb_branches_Deff.ItemHeight = 19;
			this.cmb_branches_Deff.Location = new System.Drawing.Point(235, 59);
			this.cmb_branches_Deff.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branches_Deff.Name = "cmb_branches_Deff";
			this.cmb_branches_Deff.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branches_Deff.Size = new System.Drawing.Size(171, 25);
			this.cmb_branches_Deff.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branches_Deff.TabIndex = 1018;
			this.cmb_branches_Deff.SelectedIndexChanged += new System.EventHandler(cmb_branch_SelectedIndexChanged);
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(412, 93);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(81, 17);
			this.label1.TabIndex = 1019;
			this.label1.Text = "تاريخ الترحيل";
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = System.Drawing.Color.Black;
			this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label16.Location = new System.Drawing.Point(413, 64);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(36, 17);
			this.label16.TabIndex = 1019;
			this.label16.Text = "الفرع";
			this.send_dtp.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.send_dtp.Location = new System.Drawing.Point(235, 89);
			this.send_dtp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.send_dtp.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.send_dtp.Name = "send_dtp";
			this.send_dtp.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.send_dtp.Size = new System.Drawing.Size(171, 24);
			this.send_dtp.TabIndex = 99;
			this.send_dtp.ValueChanged += new System.EventHandler(dtp_selected_ValueChanged);
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 17);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(541, 35);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx2.Style.BackgroundImageAlpha = 30;
			this.panelEx2.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 255;
			this.panelEx2.Style.UseMnemonic = false;
			this.panelEx2.TabIndex = 237;
			this.panelEx2.Text = "فــــــــــــوارق صراف العملات";
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_ExchangeDefferent, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox4, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 467);
			this.tableLayoutPanel1.TabIndex = 277;
			base.AcceptButton = this.btn_show;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.Azure;
			base.ClientSize = new System.Drawing.Size(1496, 467);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_ExchangeDefrent";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "فوارق صرف العملات";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.Activated += new System.EventHandler(frm_ExchangeDefrent_Activated);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_ExchangeDefrent_FormClosing);
			base.Load += new System.EventHandler(frm_ExchangeDefrent_Load);
			base.Shown += new System.EventHandler(frm_ExchangeDefrent_Shown);
			base.GiveFeedback += new System.Windows.Forms.GiveFeedbackEventHandler(frm_ExchangeDefrent_GiveFeedback);
			((System.ComponentModel.ISupportInitialize)this.dgv_ExchangeDefferent).EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
