using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using Station_System.BL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;
using dataAcess.queries;

namespace Station_System.PL
{
	public class frm_ConstLocks : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private cls_login bl1 = new cls_login();

		private string date_type;

		private DataTable dts = new DataTable();

		private DataTable dtRows = new DataTable();

		private string[] accos;

		private TreeNode tree;

		private string accounts;

		private string select_report;

		private ReportDataSource rs = new ReportDataSource();

		private string result;

		private string Entryid;

		private double daen;

		private double maden;

		private int count;

		private ToolStripMenuItem t = new ToolStripMenuItem();

		private frm_ExchangeDefrent frm_ExchangeDefrent;

		private Cls_Permissions per = new Cls_Permissions();

		private int click = 1;

		private int clickSecond;

		private string date_type2;

		private StringBuilder allQuery = new StringBuilder();

		private int counter;

		private DataTable MyDatatable = new DataTable();

		private double totals;

		private IContainer components;

		private DataGridView dgv_ExchangeDefferent;

		private DateTimePicker dtp_selected;

		private Button btn_showR;

		private Button button6;

		private Button button1;

		private BalloonTip ballon;

		private TreeView treeView1;

		private ImageList imageList1;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private Label label7;

		private Label label11;

		private PanelEx panelEx2;

		private Button button7;

		private Button button8;

		private ComboBoxEx cmbAccounts;

		private ComboBoxEx cmb_showType;

		private Button btn_lock;

		private Button button2;

		private TableLayoutPanel tableLayoutPanel1;

		private ComboBoxEx cmb_branch;

		private Label label16;

		private Label label1;

		private DateTimePicker send_dtp;

		public frm_ConstLocks()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void addNode(TreeNode nod1, DataTable dt)
		{
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				TreeNode treeNode = new TreeNode(dt.Rows[i]["accountname"].ToString() + "(" + dt.Rows[i]["accountnumber"].ToString() + ")")
				{
					Name = dt.Rows[i]["accountnumber"].ToString()
				};
				if (!dt.Rows[i]["accounttype"].ToString().Equals("فرعي"))
				{
					treeNode.ImageIndex = 0;
				}
				else
				{
					treeNode.ImageIndex = 1;
				}
				dts = new DataTable();
				DataRow[] array = dtRows.Select("fathernumber='" + dt.Rows[i]["accountnumber"].ToString() + "'");
				if (array.Length != 0)
				{
					dts = array.CopyToDataTable();
					if (dts.Rows.Count > 0)
					{
						addNode(treeNode, dts);
					}
				}
				if (!dt.Rows[i]["accounttype"].ToString().Equals("فرعي"))
				{
					nod1.Nodes.Add(treeNode);
				}
				else if (accos.Contains(dt.Rows[i]["id"].ToString()))
				{
					nod1.Nodes.Add(treeNode);
				}
			}
		}

		private void btn_sendDef_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (cmbAccounts.SelectedIndex < 0)
			{
				MessageBox.Show("يجب تحديد حساب الأقفال", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				if (!bl1.checkLoc("insert", send_dtp.Value.Date.ToString("M/d/yyyy"), ""))
				{
					return;
				}
				if (dgv_ExchangeDefferent.Rows.Count <= 3)
				{
					MessageBox.Show("لايمكن اقفال الحسابات بدون بيانات", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (!tree.Nodes[0].Checked && !tree.Nodes[1].Checked)
				{
					if (tree.Nodes[2].Checked || tree.Nodes[3].Checked)
					{
						sendLocks();
					}
					else
					{
						MessageBox.Show("يجب تحديد الحسابات في شجرة الحسابات", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
				else if (MessageBox.Show("سيتم اقفال حسابات تنتمي الى الميزانية العمومية\n \n هل ترغب بالمتــابعة؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					sendLocks();
				}
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			select_r();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			int cellCount = dgv_ExchangeDefferent.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_ExchangeDefferent.Rows.Count > 1 && cellCount > 0 && !dgv_ExchangeDefferent.CurrentRow.Index.Equals(dgv_ExchangeDefferent.Rows.Count - 1))
			{
				printSelected(1);
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				printSelected(0);
			}
		}

		private void button7_Click_1(object sender, EventArgs e)
		{
		}

		private void button8_Click(object sender, EventArgs e)
		{
		}

		private void CheckAllChildNodes(TreeNode treeNode)
		{
			foreach (object node in treeNode.Nodes)
			{
				TreeNode treeNode2 = (TreeNode)node;
				if (treeNode2.Checked)
				{
					accounts = accounts + "," + treeNode2.Name.ToString();
				}
				if (treeNode2.Nodes.Count > 0)
				{
					CheckAllChildNodes(treeNode2);
				}
			}
		}

		private void CheckAllChildNodes(TreeNode treeNode, bool nodeChecked)
		{
			foreach (object node in treeNode.Nodes)
			{
				TreeNode treeNode2 = (TreeNode)node;
				treeNode2.Checked = nodeChecked;
				if (treeNode2.Nodes.Count > 0)
				{
					CheckAllChildNodes(treeNode2, nodeChecked);
				}
			}
		}

		public void Checked_Accounts()
		{
			accounts = "0";
			for (int i = 0; i < tree.Nodes.Count; i++)
			{
				if (tree.Nodes[i].Checked)
				{
					accounts = accounts + "," + tree.Nodes[i].Name.ToString();
					CheckAllChildNodes(tree.Nodes[i]);
				}
			}
		}

		private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
		{
			get_info();
		}

		private void cmb_level_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_showType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmbAccounts_Click(object sender, EventArgs e)
		{
			try
			{
				if (click != 2 || clickSecond != Convert.ToInt16(DateTime.Now.Second))
				{
					click = 2;
					clickSecond = Convert.ToInt16(DateTime.Now.Second);
				}
				else
				{
					click = 1;
					new frm_SearshAccount(((ComboBox)sender).Text, sender).ShowDialog();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void cmbAccounts_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		public void Deff(int c)
		{
			try
			{
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
				toolStripMenuItem.Text = "فوارق صرف العملات";
				if (frm_container.get_container.customTabControl1.Tabs.Count > 0 && frm_container.get_container.customTabControl1.Tabs.IndexOf("فوارق صرف العملات") >= 0)
				{
					frm_container.get_container.customTabControl1.OpenForm(frm_container.get_container, toolStripMenuItem);
				}
				else
				{
					frm_container.get_container.customTabControl1.OpenForm(frm_container.get_container, toolStripMenuItem, new frm_ExchangeDefrent(c));
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void dgv_ExchangeDefferent_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_ExchangeDefferent_Paint(object sender, PaintEventArgs e)
		{
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
			if (!NativeFieldPin.IsPinned(send_dtp)) send_dtp.Value = dtp_selected.Value;
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		private void frm_ConstLocks_Activated(object sender, EventArgs e)
		{
		}

		private void frm_ConstLocks_Deactivate(object sender, EventArgs e)
		{
		}

		private void frm_ConstLocks_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_ConstLocks_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			send_dtp.Format = DateTimePickerFormat.Custom;
			send_dtp.CustomFormat = "dd/MM/yyyy";
			get_first();
			if (!clsSettings.userGroupName.Contains("مدراء النظام"))
			{
				cmb_branch.Text = clsSettings.userGroupName;
				cmb_branch.Enabled = false;
			}
			else
			{
				cmb_branch.Enabled = true;
			}
			get_info();
		}

		private void frm_ConstLocks_Shown(object sender, EventArgs e)
		{
			select_r(" and accountID=9988998899888 ");
		}

		public void get_first()
		{
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			send_dtp.Format = DateTimePickerFormat.Custom;
			send_dtp.CustomFormat = "dd/MM/yyyy";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "toDay";
			dataTable.Rows[0]["sho_diplay"] = "حتى يوم";
			cmb_showType.DataSource = dataTable;
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select * from tblaccounts where accountname='حساب الأرباح والخسائر'");
			cmbAccounts.DataSource = dataTable2;
			cmbAccounts.DisplayMember = "accountname";
			cmbAccounts.ValueMember = "id";
			bl1.getBranches(cmb_branch);
		}

		public void get_info()
		{
			try
			{
				gets();
				DataTable dataTable = new DataTable();
				dataTable = bl.get_accounts("sp_getaccount");
				dtRows = bl.get_accounts("sp_getaccount");
				treeView1.Nodes.Clear();
				TreeNode treeNode = new TreeNode("شجرة الحسابات")
				{
					Name = "0"
				};
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (!(dataTable.Rows[i]["fathernumber"].ToString() == "0"))
					{
						continue;
					}
					TreeNode treeNode2 = new TreeNode(dataTable.Rows[i]["accountname"].ToString() + "(" + dataTable.Rows[i]["accountnumber"].ToString() + ")")
					{
						Name = dataTable.Rows[i]["accountnumber"].ToString()
					};
					if (!dataTable.Rows[i]["accounttype"].ToString().Equals("فرعي"))
					{
						treeNode2.ImageIndex = 0;
					}
					else
					{
						treeNode2.ImageIndex = 1;
					}
					dts = new DataTable();
					DataRow[] array = dtRows.Select("fathernumber ='" + dataTable.Rows[i]["accountnumber"].ToString() + "'");
					if (array.Length != 0)
					{
						dts = array.CopyToDataTable();
						if (dts.Rows.Count > 0)
						{
							addNode(treeNode2, dts);
						}
					}
					treeNode.Nodes.Add(treeNode2);
				}
				if (treeView1.Nodes.Count <= 0)
				{
					treeView1.Nodes.Add(treeNode);
				}
				else
				{
					treeView1.Nodes[0].Remove();
					treeView1.Nodes.Add(treeNode);
				}
				tree = treeView1.Nodes[0];
				treeView1.Nodes[0].Expand();
				for (int j = 2; j < 4; j++)
				{
					tree.Nodes[j].Checked = true;
					CheckAllChildNodes(tree.Nodes[j], tree.Nodes[j].Checked);
				}
			}
			catch
			{
			}
		}

		public void get_showType()
		{
			try
			{
				Checked_Accounts();
				string[] array = new string[5] { "thed<='", null, null, null, null };
				array[1] = dtp_selected.Value.Date.ToString("M/d/yyyy");
				array[2] = "' and accountnumber in(";
				array[3] = accounts;
				array[4] = ")";
				date_type = string.Concat(array);
				string[] array2 = new string[5] { " and v.thed<='", null, null, null, null };
				array2[1] = dtp_selected.Value.Date.ToString("M/d/yyyy");
				array2[2] = "' and v.accountnumber in(";
				array2[3] = accounts;
				array2[4] = ")";
				date_type2 = string.Concat(array2);
			}
			catch
			{
			}
		}

		private void gets()
		{
			try
			{
				getUsers3();
				if (cmb_branch.SelectedIndex == 1)
				{
					accounts = getBranchesAccounts();
				}
				dtRows = new DataTable();
				if (!(accounts != "") || !(accounts != " "))
				{
					dtRows = Requests.getData("select id from tblAccounts where accounttype<>'رئيسي'");
				}
				else
				{
					dtRows = Requests.getData("select value as [القيمة] from fn_split('" + accounts + "',',')");
				}
				if (dtRows.Rows.Count > 0)
				{
					accos = new string[dtRows.Rows.Count];
					for (int i = 0; i < dtRows.Rows.Count; i++)
					{
						accos[i] = dtRows.Rows[i][0].ToString();
					}
				}
			}
			catch
			{
			}
		}

		private void getUsers3()
		{
			accounts = " ";
			if (cmb_branch.SelectedIndex < 0)
			{
				accounts = " ";
			}
			else if (cmb_branch.Enabled)
			{
				if (cmb_branch.SelectedIndex == 0)
				{
					accounts = " ";
				}
				else
				{
					accounts = bl1.getsList_OFAcc(cmb_branch.SelectedValue.ToString());
				}
			}
			else if (cmb_branch.SelectedIndex > 0)
			{
				accounts = bl1.getsList_OFAcc(Program.groupUser_id.ToString());
			}
		}

		private string getBranchesAccounts()
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData("select convert(varchar,id) as sho_type from tblUserGroup where userGroupName<>'مدراء النظام'");
				string text = "0";
				if (dataTable.Rows.Count > 0)
				{
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						text = text + "," + dataTable.Rows[i][0].ToString();
					}
				}
				string text2 = bl1.get_Spacial_DeffrentAccount(text);
				string query = "select id from tblaccounts where id not in(" + text2 + ") and accounttype<>'رئيسي'";
				dataTable = new DataTable();
				dataTable = Requests.getData(query);
				query = "775288883";
				if (dataTable.Rows.Count > 0)
				{
					for (int j = 0; j < dataTable.Rows.Count; j++)
					{
						query = query + "," + dataTable.Rows[j][0].ToString();
					}
				}
				return query;
			}
			catch
			{
				return "";
			}
		}

		public int getValues()
		{
			DataTable dataTable = new DataTable();
			try
			{
				count = 0;
				get_showType();
				dataTable.Columns.Add("العملة");
				dataTable.Columns.Add("عـ1 \n مدين");
				dataTable.Columns.Add("عـ1 \n دائن");
				dataTable.Columns.Add("عـ2 \n مدين");
				dataTable.Columns.Add("عـ2 \n دائن");
				dataTable.Columns.Add("عـ3 \n مدين");
				dataTable.Columns.Add("عـ3 \n دائن");
				dataTable.Columns.Add("عـ4 \n مدين");
				dataTable.Columns.Add("عـ4 \n دائن");
				dataTable.Columns.Add("رقم الحساب");
				dataTable.Columns.Add("اسم الحساب");
				string query = " select currencyname as [العملة], case when sum(amount)<0 then abs(sum(amount)) else 0 end as maden, case when sum(amount)>0 then sum(amount) else 0 end as daen, case when sum(mcamount)<0 then abs(sum(mcamount)) else 0 end as mcmaden, case when sum(mcamount)>0 then sum(mcamount) else 0 end as mcdaen, case when sum(exchangeamount)<0 then abs(sum(exchangeamount)) else 0 end as Exmaden, case when sum(exchangeamount)>0 then sum(exchangeamount) else 0 end as Exdaen, case when sum(defferent)<0 then abs(sum(defferent)) else 0 end as defmaden, case when sum(defferent)>0 then sum(defferent) else 0 end as defdaen, accountid as [رقم الحساب], accountname as [اسم الحساب] from vewDefferentExchanges,tblaccounts,tblcurrencies where tblaccounts.id=vewDefferentExchanges.accountid and tblcurrencies.id=vewDefferentExchanges.currencyid and mcamount<>amount and thedate<='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "' group by accountid,accountname,currencyname";
				DataTable dataTable2 = new DataTable();
				dataTable2 = Requests.getData(query);
				if (dataTable2.Rows.Count > 0)
				{
					dataTable.Clear();
					for (int i = 0; i < dataTable2.Rows.Count; i++)
					{
						if (!dataTable2.Rows[i][8].ToString().Equals("0") || !dataTable2.Rows[i][7].ToString().Equals("0"))
						{
							count++;
							dataTable.Rows.Add();
							for (int j = 0; j < dataTable2.Columns.Count; j++)
							{
								dataTable.Rows[i][j] = dataTable2.Rows[i][j];
							}
						}
						else
						{
							dataTable2.Rows.Remove(dataTable2.Rows[i]);
							i--;
						}
					}
				}
			}
			catch
			{
			}
			return count;
		}

		private void groupBox3_Enter(object sender, EventArgs e)
		{
		}

		private void groupBox4_Enter(object sender, EventArgs e)
		{
		}

		private bool setLock()
		{
			if (cmbAccounts.SelectedIndex < 0)
			{
				msg.errorMsg("يجب تحديد حساب الاقفال بشكل صحيح");
				dataAcess.Presentation.NativeInputState.Focus(cmbAccounts);
				return false;
			}
			var plan = new StringBuilder();
			allQuery.Clear();
			allQuery.AppendLine(insertQuery.q1_declareAll());
			allQuery.AppendLine(insertQuery.q2_insertEntries("قيد مزدوج", send_dtp.Value.Date, "قيد اقفال الى حساب " + cmbAccounts.Text));
			allQuery.AppendLine(insertQuery.q6_insertOther("update tblEntries set EntryNumber=@EntryID,DocNumber=@EntryID,DocID=@EntryID where id=@EntryID;"));
			for (int i = 0; i < dgv_ExchangeDefferent.Rows.Count - 1; i++)
			{
				if (dgv_ExchangeDefferent.Rows[i].Cells[0].FormattedValue != null)
				{
					if (dgv_ExchangeDefferent.Rows[i].Cells["Coltypes"].FormattedValue.ToString() == "1")
					{
						plan.Append(AccountCeilingPosting.Line(Convert.ToInt64(dgv_ExchangeDefferent.Rows[i].Cells["accountID"].Value), Convert.ToDecimal(dataTypes.getDouble(dgv_ExchangeDefferent.Rows[i].Cells["amount"].FormattedValue.ToString())), Convert.ToDecimal(dataTypes.getDouble(dgv_ExchangeDefferent.Rows[i].Cells["MCamount"].FormattedValue.ToString()))));
						allQuery.AppendLine("insert into tblEntriesDetails values(@EntryID,convert(float," + dataTypes.getDouble(dgv_ExchangeDefferent.Rows[i].Cells["amount"].FormattedValue.ToString()) + ")," + dgv_ExchangeDefferent.Rows[i].Cells["currencyid"].FormattedValue.ToString() + ",convert(float," + dataTypes.getDouble(dgv_ExchangeDefferent.Rows[i].Cells["MCamount"].FormattedValue.ToString()) + ")," + dgv_ExchangeDefferent.Rows[i].Cells["accountID"].FormattedValue.ToString() + ",'قيد اقفال الى حساب " + cmbAccounts.Text + "',0," + clsSettings.userID + ",'" + DateTime.Now.ToString() + "');");
					}
					else if (dgv_ExchangeDefferent.Rows[i].Cells["Coltypes"].FormattedValue.ToString() == "2" && dataTypes.getDouble(dgv_ExchangeDefferent.Rows[i].Cells["MCamount"].FormattedValue.ToString()) != 0.0)
					{
						plan.Append(AccountCeilingPosting.Line(Convert.ToInt64(cmbAccounts.SelectedValue), Convert.ToDecimal(dataTypes.getDouble(dgv_ExchangeDefferent.Rows[i].Cells["MCamount"].FormattedValue.ToString())), Convert.ToDecimal(dataTypes.getDouble(dgv_ExchangeDefferent.Rows[i].Cells["MCamount"].FormattedValue.ToString()))));
						allQuery.AppendLine(string.Concat("insert into tblEntriesDetails values(@EntryID,convert(float,", dataTypes.getDouble(dgv_ExchangeDefferent.Rows[i].Cells["MCamount"].FormattedValue.ToString()), "),1,convert(float,", dataTypes.getDouble(dgv_ExchangeDefferent.Rows[i].Cells["MCamount"].FormattedValue.ToString()), "),", cmbAccounts.SelectedValue, ",'قيد اقفال الحسابات',0,", clsSettings.userID, ",'", DateTime.Now.ToString(), "');"));
					}
				}
			}
			allQuery.AppendLine(insertQuery.q7_end());
			if (allQuery.ToString().Trim() != "")
			{
				string text = AccountCeilingPosting.RunBatch(allQuery.ToString(), 0, plan.ToString());
				if (text == "ok")
				{
					return true;
				}
				msg.errorMsg(text);
			}
			return false;
		}

		public void insertlock()
		{
			try
			{
				if (setLock())
				{
					MessageBox.Show("تمت العملية بنجاح", "اقفال الحسابات", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					if (MessageBox.Show(" هل ترغب في اقفال كافة العمليات التي تمت قبل تاريخ :" + dtp_selected.Text + "م", "الاقفالات", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						object[] array = new object[9] { "insert into tblLockProsesses values('", null, null, null, null, null, null, null, null };
						array[1] = send_dtp.Value.Date.ToString("M/d/yyyy");
						array[2] = "','قيد اقفال الى حساب ";
						array[3] = cmbAccounts.Text;
						array[4] = "',";
						array[5] = clsSettings.userID;
						array[6] = ",'";
						array[7] = DateTime.Now.ToString();
						array[8] = "')";
						result = Program.dal.ExecuteCommandCustom(string.Concat(array));
						MessageBox.Show("تمت العملية بنجاح", "اقفال العمليات", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					Program.DeffRef = 0;
				}
				select_r();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		public void printSelected(int type)
		{
			try
			{
				int cellCount = dgv_ExchangeDefferent.GetCellCount(DataGridViewElementStates.Selected);
				ListBox listBox = new ListBox();
				int num = 0;
				int num2;
				if (cellCount <= 0 || type <= 0)
				{
					num2 = dgv_ExchangeDefferent.Rows.Count - 1;
				}
				else
				{
					for (int num3 = cellCount - 1; num3 >= 0; num3--)
					{
						for (int i = 0; i < listBox.Items.Count; i++)
						{
							if (listBox.Items[i].Equals(dgv_ExchangeDefferent.SelectedCells[num3].RowIndex.ToString()))
							{
								num++;
							}
						}
						if (num <= 0)
						{
							listBox.Items.Add(dgv_ExchangeDefferent.SelectedCells[num3].RowIndex.ToString());
						}
						else
						{
							num = 0;
						}
					}
					num2 = listBox.Items.Count;
				}
				List<Cls_AccountReports> list = new List<Cls_AccountReports>();
				list.Clear();
				new frm_ShowReport();
				for (int j = 0; j < num2; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					list.Add(new Cls_AccountReports
					{
						maden = dgv_ExchangeDefferent.Rows[index].Cells[0].Value.ToString(),
						daen = dgv_ExchangeDefferent.Rows[index].Cells[1].Value.ToString(),
						currency = dgv_ExchangeDefferent.Rows[index].Cells[2].Value.ToString(),
						accountname = dgv_ExchangeDefferent.Rows[index].Cells[3].Value.ToString(),
						notes = dgv_ExchangeDefferent.Rows[index].Cells[4].Value.ToString(),
						date = dgv_ExchangeDefferent.Rows[index].Cells[5].Value.ToString(),
						username = clsSettings.userName,
						time = send_dtp.Value.Date.ToString("dd/MM/yyyy"),
						type = "كشف اقفال الحسابات",
						ExchangeNameA = Program.dal.ExchangeNameA,
						ExchangeNameE = Program.dal.ExchangeNameE,
						AddressA = Program.dal.AddressA,
						AddressE = Program.dal.AddressE,
						Tell = Program.dal.Tell
					});
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllAccountReport.rdlc";
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void select_r(string accountID = "")
		{
			try
			{
				daen = 0.0;
				maden = 0.0;
				totals = 0.0;
				get_showType();
				MyDatatable.Clear();
				date_type += accountID;
				select_report = "select Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as مدين,\r\nCase When sum(MCAmount) > 0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as دائن,\r\ncurrency as العملة, accountname as [اسم الحساب],\r\nCase When sum(MCAmount) < 0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل مدين]\r\n, Case When sum(MCAmount) > 0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل دائن],\r\n\r\nconvert(varchar, accountID) as accountID, convert(varchar, currencyid) as currencyid\r\n, -1 * sum(amount) as amount, -1 * sum(MCamount) as MCamount, '1' as Coltypes from vewMain where " + date_type + " group by currency,accountname,accountId,currencyid having SUM(MCAmount)<>0\r\nunion all\r\nselect '' as مدين,\r\n '' as دائن,\r\n'' as العملة, 'الاجمالي' as [اسم الحساب],\r\nCONVERT(varchar(64), (CAST(abs(sum(case when MCamount<0 then MCamount else 0 end)) AS decimal(38,18)))) as [المقابل مدين]\r\n,CONVERT(varchar(64), (CAST(abs(sum(case when MCamount>0 then MCamount else 0 end)) AS decimal(38,18)))) as [المقابل دائن],\r\n0 as accountID,1 as currencyid,-1*sum(MCamount) as amount, -1*sum(MCamount) as MCamount,'0' as Coltypes from (\r\nselect  \r\nsum(MCAmount) as MCAmount,\r\naccountID from vewMain  where " + date_type + " group by accountID having sum(mcamount)<>0 \r\n) as tab \r\nunion all\r\nselect  '' as مدين,\r\n '' as دائن,\r\n'' as العملة, 'الرصيد' as [اسم الحساب],\r\n Case When sum(MCAmount) < 0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18)))) else '' end as [المقابل مدين]\r\n, Case When sum(MCAmount) > 0 then  CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18)))) else '' end as [المقابل دائن],\r\n\r\n0 as accountID, 0 as currencyid\r\n, sum(amount) as amount, sum(MCamount) as MCamount, '2' as Coltypes from vewMain  where " + date_type + " ";
				MyDatatable = Requests.getData(select_report);
				if (MyDatatable.Columns.Contains("Coltypes"))
					foreach (DataRow row in MyDatatable.Rows)
						if (row["Coltypes"].ToString() == "0" || row["Coltypes"].ToString() == "2") dataAcess.Presentation.GridSummaryRows.Mark(row);
				new DataTable();
				new DataTable();
				btn_lock.Enabled = false;
				dgv_ExchangeDefferent.DataSource = MyDatatable;
				if (dgv_ExchangeDefferent.Columns.Count > 1)
				{
					dgv_ExchangeDefferent.Columns["accountID"].Visible = false;
					dgv_ExchangeDefferent.Columns["currencyid"].Visible = false;
					dgv_ExchangeDefferent.Columns["amount"].Visible = false;
					dgv_ExchangeDefferent.Columns["MCamount"].Visible = false;
					dgv_ExchangeDefferent.Columns["Coltypes"].Visible = false;
					dgv_ExchangeDefferent.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_ExchangeDefferent.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_ExchangeDefferent.Columns[3].Width = 250;
					dgv_ExchangeDefferent.Columns[4].Width = 110;
					dgv_ExchangeDefferent.Columns[5].Width = 110;
				}
				if (dgv_ExchangeDefferent.Rows.Count <= 1)
				{
					return;
				}
				if (dgv_ExchangeDefferent.Rows.Count > 2)
				{
					btn_lock.Enabled = true;
				}
				for (int i = 0; i < dgv_ExchangeDefferent.Rows.Count - 1; i++)
				{
					if (dgv_ExchangeDefferent.Rows[i].Cells["Coltypes"].FormattedValue != null)
					{
						if (dgv_ExchangeDefferent.Rows[i].Cells["Coltypes"].FormattedValue.ToString() == "0")
						{
							dgv_ExchangeDefferent.Rows[i].DefaultCellStyle.BackColor = Color.Black;
							dgv_ExchangeDefferent.Rows[i].DefaultCellStyle.ForeColor = Color.White;
							dgv_ExchangeDefferent.Rows[i].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
						}
						else if (dgv_ExchangeDefferent.Rows[i].Cells["Coltypes"].FormattedValue.ToString() == "2")
						{
							dgv_ExchangeDefferent.Rows[i].DefaultCellStyle.BackColor = Color.LightSkyBlue;
							dgv_ExchangeDefferent.Rows[i].DefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void sendLocks()
		{
			if (cmbAccounts.SelectedIndex <= -1 || !(cmbAccounts.Text.Trim() != ""))
			{
				MessageBox.Show("يجب تحديد الحساب بشكل صحيح", "ترحيل الارباح والخسائر", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmbAccounts);
			}
			else if (bl.checkAccountProteced(cmbAccounts) && MessageBox.Show(" هل ترغب في اقفال حسابات " + cmb_branch.Text + " الى حساب " + cmbAccounts.Text, "الاقفالات", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				insertlock();
			}
		}

		public void setTotal(string enID, int rowIndex)
		{
			try
			{
				string[] array = new string[12]
				{
					clsSettings.userID.ToString(),
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				DateTime now = DateTime.Now;
				array[1] = send_dtp.Value.Date.ToString("M/d/yyyy");
				array[2] = "قيد اقفال ارباح وخسائر " + cmb_branch.Text;
				array[3] = enID;
				array[4] = DateTime.Now.ToString();
				array[5] = DateTime.Now.Year.ToString();
				array[6] = "Deff";
				array[7] = MyDatatable.Rows[rowIndex]["amount"].ToString();
				array[8] = MyDatatable.Rows[rowIndex]["MCamount"].ToString();
				array[9] = MyDatatable.Rows[rowIndex]["currencyid"].ToString();
				array[10] = cmbAccounts.SelectedValue.ToString();
				array[11] = "قيد اقفال";
				result = bl.AddEdite_MixesT(array, "قيد مزدوج");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message + " in setTotal function");
			}
		}

		private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
		{
			if (e.Action != TreeViewAction.Unknown && e.Node.Nodes.Count > 0)
			{
				CheckAllChildNodes(e.Node, e.Node.Checked);
			}
			if (e.Node.Parent == null)
			{
				return;
			}
			TreeNode node = e.Node;
			while (node.Parent != null)
			{
				if (node.Checked)
				{
					node.Parent.Checked = true;
				}
				node = node.Parent;
			}
		}

		private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
		{
		}

		private void button8_Click_1(object sender, EventArgs e)
		{
			frm_container.get_container.فوارقصرفالعملاتToolStripMenuItem_Click(frm_container.get_container.فوارقصرفالعملاتToolStripMenuItem, e);
		}

		private void button7_Click_2(object sender, EventArgs e)
		{
			frm_container.get_container.قيودالاقفالToolStripMenuItem_Click_1(frm_container.get_container.قيودالاقفالToolStripMenuItem, e);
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_ConstLocks));
			this.dgv_ExchangeDefferent = new System.Windows.Forms.DataGridView();
			this.button6 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.btn_showR = new System.Windows.Forms.Button();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.treeView1 = new System.Windows.Forms.TreeView();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.button2 = new System.Windows.Forms.Button();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label16 = new System.Windows.Forms.Label();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbAccounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label7 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.btn_lock = new System.Windows.Forms.Button();
			this.send_dtp = new System.Windows.Forms.DateTimePicker();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.button7 = new System.Windows.Forms.Button();
			this.button8 = new System.Windows.Forms.Button();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_ExchangeDefferent).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			dataGridViewCellStyle.NullValue = null;
			this.dgv_ExchangeDefferent.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_ExchangeDefferent.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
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
			this.dgv_ExchangeDefferent.ColumnHeadersHeight = 45;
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
			this.dgv_ExchangeDefferent.Location = new System.Drawing.Point(3, 308);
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
			this.dgv_ExchangeDefferent.Size = new System.Drawing.Size(1350, 206);
			this.dgv_ExchangeDefferent.TabIndex = 212;
			this.dgv_ExchangeDefferent.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_ExchangeDefferent_CellContentClick);
			this.dgv_ExchangeDefferent.Paint += new System.Windows.Forms.PaintEventHandler(dgv_ExchangeDefferent_Paint);
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button6.Image = Station_System.Properties.Resources.Print1;
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(844, 243);
			this.button6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(160, 47);
			this.button6.TabIndex = 554;
			this.button6.Text = "طبــــاعة المحدد";
			this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(button6_Click);
			this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Exit;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(457, 243);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(190, 47);
			this.button1.TabIndex = 553;
			this.button1.Text = "خـــروج";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.btn_showR.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_showR.Image = Station_System.Properties.Resources.Sync1;
			this.btn_showR.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_showR.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_showR.Location = new System.Drawing.Point(844, 191);
			this.btn_showR.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_showR.Name = "btn_showR";
			this.btn_showR.Size = new System.Drawing.Size(160, 47);
			this.btn_showR.TabIndex = 11;
			this.btn_showR.Text = "تحــــــديث";
			this.btn_showR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_showR.UseVisualStyleBackColor = true;
			this.btn_showR.Click += new System.EventHandler(button2_Click);
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp_selected.Location = new System.Drawing.Point(210, 47);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(125, 24);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.ValueChanged += new System.EventHandler(dtp_selected_ValueChanged);
			this.treeView1.CheckBoxes = true;
			this.treeView1.ImageIndex = 0;
			this.treeView1.ImageList = this.imageList1;
			this.treeView1.Location = new System.Drawing.Point(5, 74);
			this.treeView1.Name = "treeView1";
			this.treeView1.SelectedImageIndex = 0;
			this.treeView1.Size = new System.Drawing.Size(447, 217);
			this.treeView1.TabIndex = 266;
			this.treeView1.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(treeView1_AfterCheck);
			this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(treeView1_AfterSelect);
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "folder.ico");
			this.imageList1.Images.SetKeyName(1, "folder-hd-png-wallpaper-folder-hd-2-by-jackxan-512.png");
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.groupBox4.Controls.Add(this.button2);
			this.groupBox4.Controls.Add(this.button6);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.treeView1);
			this.groupBox4.Controls.Add(this.button1);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Controls.Add(this.btn_showR);
			this.groupBox4.Controls.Add(this.button7);
			this.groupBox4.Controls.Add(this.button8);
			this.groupBox4.Location = new System.Drawing.Point(2, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 0, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(1013, 298);
			this.groupBox4.TabIndex = 273;
			this.groupBox4.TabStop = false;
			this.groupBox4.Enter += new System.EventHandler(groupBox4_Enter);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Print1;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(649, 243);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(194, 47);
			this.button2.TabIndex = 554;
			this.button2.Text = "طبـــاعـــة الكل";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button7_Click);
			this.groupBox3.Controls.Add(this.cmb_branch);
			this.groupBox3.Controls.Add(this.label16);
			this.groupBox3.Controls.Add(this.cmb_showType);
			this.groupBox3.Controls.Add(this.cmbAccounts);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Controls.Add(this.btn_lock);
			this.groupBox3.Controls.Add(this.send_dtp);
			this.groupBox3.Controls.Add(this.dtp_selected);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(457, 66);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(544, 115);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.groupBox3.Enter += new System.EventHandler(groupBox3_Enter);
			this.cmb_branch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_branch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_branch.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_branch.DisplayMember = "Text";
			this.cmb_branch.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_branch.Enabled = false;
			this.cmb_branch.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_branch.FocusHighlightEnabled = true;
			this.cmb_branch.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_branch.ForeColor = System.Drawing.Color.Black;
			this.cmb_branch.FormattingEnabled = true;
			this.cmb_branch.ItemHeight = 19;
			this.cmb_branch.Location = new System.Drawing.Point(210, 17);
			this.cmb_branch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch.Size = new System.Drawing.Size(249, 25);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1026;
			this.cmb_branch.SelectedIndexChanged += new System.EventHandler(cmb_branch_SelectedIndexChanged);
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = System.Drawing.Color.Black;
			this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label16.Location = new System.Drawing.Point(462, 20);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(36, 17);
			this.label16.TabIndex = 1027;
			this.label16.Text = "الفرع";
			this.cmb_showType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_showType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_showType.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_showType.DisplayMember = "Text";
			this.cmb_showType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_showType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_showType.FocusHighlightEnabled = true;
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.ItemHeight = 22;
			this.cmb_showType.Location = new System.Drawing.Point(341, 46);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_showType.Size = new System.Drawing.Size(118, 28);
			this.cmb_showType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_showType.TabIndex = 1023;
			this.cmbAccounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbAccounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbAccounts.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmbAccounts.DisplayMember = "Text";
			this.cmbAccounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbAccounts.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmbAccounts.FocusHighlightEnabled = true;
			this.cmbAccounts.FormattingEnabled = true;
			this.cmbAccounts.ItemHeight = 22;
			this.cmbAccounts.Location = new System.Drawing.Point(210, 79);
			this.cmbAccounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmbAccounts.Name = "cmbAccounts";
			this.cmbAccounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmbAccounts.Size = new System.Drawing.Size(249, 28);
			this.cmbAccounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbAccounts.TabIndex = 1023;
			this.cmbAccounts.Click += new System.EventHandler(cmbAccounts_Click);
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(461, 87);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(79, 14);
			this.label7.TabIndex = 101;
			this.label7.Text = "حساب الأقفال";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(139, 87);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(66, 14);
			this.label1.TabIndex = 101;
			this.label1.Text = "تاريخ الأقفال";
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label11.ForeColor = System.Drawing.Color.Black;
			this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label11.Location = new System.Drawing.Point(462, 50);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(34, 14);
			this.label11.TabIndex = 101;
			this.label11.Text = "الفترة";
			this.btn_lock.BackColor = System.Drawing.SystemColors.ControlLight;
			this.btn_lock.Enabled = false;
			this.btn_lock.Font = new System.Drawing.Font("Tahoma", 10f);
			this.btn_lock.ForeColor = System.Drawing.SystemColors.ControlText;
			this.btn_lock.Image = Station_System.Properties.Resources.Unlock;
			this.btn_lock.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_lock.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_lock.Location = new System.Drawing.Point(5, 17);
			this.btn_lock.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_lock.Name = "btn_lock";
			this.btn_lock.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
			this.btn_lock.Size = new System.Drawing.Size(200, 60);
			this.btn_lock.TabIndex = 11;
			this.btn_lock.Text = "إقـفــــــــال";
			this.btn_lock.UseVisualStyleBackColor = false;
			this.btn_lock.Click += new System.EventHandler(btn_sendDef_Click);
			this.send_dtp.Font = new System.Drawing.Font("Tahoma", 8f);
			this.send_dtp.Location = new System.Drawing.Point(6, 81);
			this.send_dtp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.send_dtp.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.send_dtp.Name = "send_dtp";
			this.send_dtp.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.send_dtp.Size = new System.Drawing.Size(125, 24);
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
			this.panelEx2.Size = new System.Drawing.Size(1009, 43);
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
			this.panelEx2.Text = "قيـــــــــــــــود الإقفــــــــال";
			this.button7.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button7.Image = Station_System.Properties.Resources.Dollar;
			this.button7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button7.Location = new System.Drawing.Point(457, 191);
			this.button7.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(190, 47);
			this.button7.TabIndex = 11;
			this.button7.Text = "حساب الأرباح والخسائر";
			this.button7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button7.UseVisualStyleBackColor = true;
			this.button7.Click += new System.EventHandler(button7_Click_2);
			this.button8.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button8.Image = Station_System.Properties.Resources.Back;
			this.button8.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button8.Location = new System.Drawing.Point(649, 191);
			this.button8.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(194, 47);
			this.button8.TabIndex = 11;
			this.button8.Text = "فوارق صرف العملات";
			this.button8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button8.UseVisualStyleBackColor = true;
			this.button8.Click += new System.EventHandler(button8_Click_1);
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1356, 518);
			this.tableLayoutPanel1.TabIndex = 274;
			base.AcceptButton = this.btn_showR;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(1356, 518);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_ConstLocks";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "قيود الإقفال";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.Activated += new System.EventHandler(frm_ConstLocks_Activated);
			base.Deactivate += new System.EventHandler(frm_ConstLocks_Deactivate);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_ConstLocks_FormClosing);
			base.Load += new System.EventHandler(frm_ConstLocks_Load);
			base.Shown += new System.EventHandler(frm_ConstLocks_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_ExchangeDefferent).EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
