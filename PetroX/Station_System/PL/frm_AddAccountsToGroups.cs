using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_AddAccountsToGroups : dataAcess.BaseForm
	{
		private string groupID;

		private object senderObject;

		private TreeNode tree;

		private int check;

		private DataTable dtContent;

		private DataTable dtList;

		private DataTable AccountsDetails;

		private string accountsListValues;

		private string idx;

		private int z;

		private string accountsList = "";

		private cls_login bl1 = new cls_login();

		private string result;

		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dts = new DataTable();

		private DataTable dtRows = new DataTable();

		private int RowsCount = 1;

		private int index;

		private string SelectaccountName;

		private string selectaccountId;

		private string selectaccountNumber;

		private TreeViewEventArgs ts;

		private string[] array1;

		private IContainer components;

		private Label label2;

		private Button btn_save;

		private Button button5;

		private TextBox txt_searsh;

		private DataGridView dgv_accounts;

		private Button button2;

		private SuperTabItem superTabItem1;

		private SuperTabItem superTabItem2;

		private SuperTabControlPanel superTabControlPanel2;

		private TreeView treeView1;

		private Label label1;

		private DataGridViewTextBoxColumn id;

		private DataGridViewTextBoxColumn accountnumber;

		private DataGridViewTextBoxColumn accountnames;

		private ImageList imageList1;

		private Label label3;

		private Button btn_Remove;

		private TableLayoutPanel tableLayoutPanel3;

		private TableLayoutPanel tableLayoutPanel1;

		private TableLayoutPanel tableLayoutPanel2;

		private GroupBox groupBox3;

		private GroupBox groupBox2;

		private PanelEx panelEx2;

		private TableLayoutPanel tableLayoutPanel4;

		private Button add;

		public frm_AddAccountsToGroups(string acconame)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			groupID = acconame;
		}

		public frm_AddAccountsToGroups(string acconame, object sender)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			groupID = acconame;
			senderObject = sender;
		}

		public void reff()
		{
			getDeffAcounts();
			get_infotest();
			getContaintAccounts();
			treeView1.Nodes[0].Expand();
			tree = treeView1.Nodes[0];
			accountsListValues = "0";
			txt_searsh.Text = "";
			dgv_accounts.ClearSelection();
			btn_Remove.Enabled = false;
		}

		private void frm_AddAccountsToGroups_Shown(object sender, EventArgs e)
		{
			getDeffAcounts();
			reff();
			RowsCount = dgv_accounts.Rows.Count;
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
				if (treeNode2.Checked && treeNode2.ImageIndex == 1)
				{
					selectaccountNumber = treeNode2.Text.Substring(treeNode2.Text.IndexOf("(") + 1, treeNode2.Text.Length - treeNode2.Text.IndexOf("(") - 2);
					SelectaccountName = treeNode2.Text.Substring(0, treeNode2.Text.IndexOf("("));
					selectaccountId = treeNode2.Name;
					dgv_accounts.Rows.Add();
					dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[0].Value = selectaccountId;
					dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[1].Value = selectaccountNumber;
					dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[2].Value = SelectaccountName;
				}
				else
				{
					if (treeNode2.Checked || treeNode2.ImageIndex != 1)
					{
						continue;
					}
					for (int i = 0; i < dgv_accounts.Rows.Count - 1; i++)
					{
						if (dgv_accounts.Rows[i].Cells[0].Value.ToString().Equals(treeNode2.Name))
						{
							dgv_accounts.Rows.Remove(dgv_accounts.Rows[i]);
							i--;
							dgv_accounts.Refresh();
						}
					}
				}
			}
		}

		private void CheckAllChildSelectedNodes(TreeNode treeNode, string[] accountid)
		{
			try
			{
				foreach (object node in treeNode.Nodes)
				{
					TreeNode treeNode2 = (TreeNode)node;
					if (treeNode2.Nodes.Count > 0)
					{
						CheckAllChildSelectedNodes(treeNode2, accountid);
					}
					else if (accountid.Contains(treeNode2.Name.ToString()) && treeNode2.ImageIndex == 1)
					{
						treeNode2.Checked = true;
						check++;
						selectaccountNumber = treeNode2.Text.Substring(treeNode2.Text.IndexOf("(") + 1, treeNode2.Text.Length - treeNode2.Text.IndexOf("(") - 2);
						SelectaccountName = treeNode2.Text.Substring(0, treeNode2.Text.IndexOf("("));
						selectaccountId = treeNode2.Name;
						dgv_accounts.Rows.Add();
						dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[0].Value = selectaccountId;
						dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[1].Value = selectaccountNumber;
						dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[2].Value = SelectaccountName;
						treeView1.Nodes[0].Checked = true;
						if (treeNode2.Parent != null)
						{
							TreeNode treeNode3 = treeNode2;
							while (treeNode3.Parent != null)
							{
								treeNode3.Parent.Checked = treeNode2.Checked;
								treeNode3 = treeNode3.Parent;
							}
						}
					}
					else if (!accountid.Contains(treeNode2.Name.ToString()) && treeNode2.ImageIndex == 1)
					{
						treeNode2.Checked = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void getP()
		{
			try
			{
				_ = txt_searsh.Text != "";
			}
			catch
			{
			}
		}

		private void searsh()
		{
			try
			{
				if (!(txt_searsh.Text != ""))
				{
					return;
				}
				AccountsDetails = new DataTable();
				AccountsDetails = Requests.getData("select id from tblaccounts where accountname like '%" + txt_searsh.Text + "%'");
				if (AccountsDetails.Rows.Count > 0)
				{
					idx = AccountsDetails.Rows[0][0].ToString();
				}
				else
				{
					idx = "0";
				}
				string value = idx;
				treeView1.Refresh();
				for (int i = 0; i < tree.Nodes.Count; i++)
				{
					z = 0;
					if (tree.Nodes[i].Name.Equals(value))
					{
						treeView1.SelectedNode = tree.Nodes[i];
						break;
					}
					if (tree.Nodes[i].Nodes.Count <= 0)
					{
						continue;
					}
					foreach (object node in tree.Nodes[i].Nodes)
					{
						TreeNode treeNode = (TreeNode)node;
						if (treeNode.Name.Equals(value))
						{
							treeNode.Parent.Expand();
							treeView1.SelectedNode = treeNode;
							z++;
							break;
						}
						if (treeNode.Nodes.Count <= 0)
						{
							continue;
						}
						foreach (object node2 in treeNode.Nodes)
						{
							TreeNode treeNode2 = (TreeNode)node2;
							if (treeNode2.Name.Equals(value))
							{
								treeNode2.Parent.Parent.Expand();
								treeNode2.Parent.Expand();
								treeView1.SelectedNode = treeNode2;
								z++;
								break;
							}
							if (treeNode2.Nodes.Count <= 0)
							{
								continue;
							}
							foreach (object node3 in treeNode2.Nodes)
							{
								TreeNode treeNode3 = (TreeNode)node3;
								if (treeNode3.Name.Equals(value))
								{
									treeNode3.Parent.Parent.Parent.Expand();
									treeNode3.Parent.Expand();
									treeView1.SelectedNode = treeNode3;
									z++;
									break;
								}
								if (treeNode3.Nodes.Count <= 0)
								{
									continue;
								}
								foreach (object node4 in treeNode3.Nodes)
								{
									TreeNode treeNode4 = (TreeNode)node4;
									if (treeNode4.Name.Equals(value))
									{
										treeNode4.Parent.Parent.Parent.Expand();
										treeNode4.Parent.Expand();
										treeView1.SelectedNode = treeNode4;
										z++;
										break;
									}
								}
								if (z != 0)
								{
									break;
								}
								treeNode3.Collapse();
							}
							if (z != 0)
							{
								break;
							}
							treeNode2.Collapse();
						}
						if (z != 0)
						{
							break;
						}
						treeNode.Collapse();
					}
					if (z != 0)
					{
						break;
					}
					tree.Nodes[i].Collapse();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void removeRows()
		{
			do
			{
				foreach (object item in (IEnumerable)dgv_accounts.Rows)
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)item;
					try
					{
						dgv_accounts.Rows.Remove(dataGridViewRow);
					}
					catch (Exception)
					{
					}
				}
			}
			while (dgv_accounts.Rows.Count > 1);
		}

		private void getDeffAcounts()
		{
			accountsList = "";
			AccountsDetails = new DataTable();
			AccountsDetails = Requests.getData("select usergroupID from tbl_users_accounts where accountgroupID=" + groupID);
			if (AccountsDetails.Rows.Count > 0)
			{
				accountsList = bl1.get_deffrentAccount(AccountsDetails.Rows[0][0].ToString());
			}
			else
			{
				accountsList = bl1.get_deffrentAccount("77528888");
			}
		}

		public void getContaintAccounts()
		{
			try
			{
				removeRows();
				dtContent = new DataTable();
				dtList = new DataTable();
				AccountsDetails = new DataTable();
				dtList = Requests.getData("select accountslist,AccountsGroupName from tblAccountsGroups where id=" + groupID);
				if (dtList.Rows.Count > 0)
				{
					label1.Text = "الحسابات الموجودة ظمن مجموعة:" + dtList.Rows[0][1].ToString();
					if (!dtList.Rows[0][0].ToString().Equals("0") && !dtList.Rows[0][0].ToString().Equals("775288883"))
					{
						dtContent = Requests.getData("select value from fn_split('" + dtList.Rows[0][0].ToString() + "',',')");
					}
					else
					{
						dtContent = new DataTable();
					}
				}
				if (dtContent.Rows.Count > 0)
				{
					array1 = new string[dtContent.Rows.Count];
					for (int i = 0; i < dtContent.Rows.Count; i++)
					{
						array1[i] = dtContent.Rows[i][0].ToString();
					}
					checkContaint(array1);
				}
				dgv_accounts.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message + "getContaintAccounts ");
			}
		}

		public void Save()
		{
			try
			{
				accountsListValues = "775288883";
				if (dgv_accounts.Rows.Count > 1)
				{
					for (int i = 0; i < dgv_accounts.Rows.Count - 1; i++)
					{
						accountsListValues = accountsListValues + "," + dgv_accounts.Rows[i].Cells[0].Value.ToString();
					}
				}
				result = Program.dal.ExecuteCommandCustom("update tblAccountsGroups set accountslist='" + accountsListValues + "' where tblAccountsGroups.id=" + groupID, dataAcess.ReferenceKind.Permissions);
				if (result.Equals("1"))
				{
					reff();
					MessageBox.Show("تمت العملية بنجاح", "حفظ التعديلات", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					RowsCount = dgv_accounts.Rows.Count;
				}
				else
				{
					MessageBox.Show("خطأ في الحفظ", "حفظ التعديلات", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("هل تريد حفظ التغييرات ؟", "تنبية!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				Save();
			}
		}

		private void addNode(TreeNode nod1, DataTable dt)
		{
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				TreeNode treeNode = new TreeNode(dt.Rows[i]["accountname"].ToString() + "(" + dt.Rows[i]["accountnumber"].ToString() + ")");
				treeNode.Name = dt.Rows[i]["id"].ToString();
				if (dt.Rows[i]["accounttype"].ToString().Equals("فرعي"))
				{
					treeNode.ImageIndex = 1;
				}
				else
				{
					treeNode.ImageIndex = 0;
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
				nod1.Nodes.Add(treeNode);
			}
		}

		public void get_infotest()
		{
			if (accountsList != "" && accountsList != string.Empty && accountsList != " ")
			{
				accountsList = " where id not in(" + accountsList + ") ";
			}
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select * from tblaccounts " + accountsList);
			dtRows = Requests.getData("select * from tblaccounts " + accountsList);
			treeView1.Nodes.Clear();
			TreeNode treeNode = new TreeNode("شجرة الحسابات");
			treeNode.Name = "0";
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				if (!(dataTable.Rows[i]["fathernumber"].ToString() == "0"))
				{
					continue;
				}
				TreeNode treeNode2 = new TreeNode(dataTable.Rows[i]["accountname"].ToString() + "(" + dataTable.Rows[i]["accountnumber"].ToString() + ")");
				treeNode2.Name = dataTable.Rows[i]["id"].ToString();
				if (dataTable.Rows[i]["accounttype"].ToString().Equals("فرعي"))
				{
					treeNode2.ImageIndex = 1;
				}
				else
				{
					treeNode2.ImageIndex = 0;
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
			treeView1.Nodes.Add(treeNode);
		}

		private void frm_AddAccountsToGroups_Load(object sender, EventArgs e)
		{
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
		}

		private void txt_searsh_Enter(object sender, EventArgs e)
		{
			txt_searsh.BackColor = Color.DarkTurquoise;
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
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
					index = dgv_accounts.CurrentRow.Index;
					btn_Remove.Enabled = true;
				}
				else
				{
					btn_Remove.Enabled = true;
					index = 775288883;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void dgv_accounts_SelectionChanged(object sender, EventArgs e)
		{
			select();
		}

		private void txt_searsh_TextChanged(object sender, EventArgs e)
		{
			if (txt_searsh.Text == "")
			{
				button2.Enabled = false;
			}
			else
			{
				button2.Enabled = true;
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			searsh();
		}

		private void txt_searsh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				searsh();
			}
		}

		private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
		{
			treeView1.SelectedNode.SelectedImageIndex = treeView1.SelectedNode.ImageIndex;
		}

		private void checkContaint(string[] accountid)
		{
			try
			{
				check = 0;
				for (int i = 0; i < treeView1.Nodes.Count; i++)
				{
					TreeNode treeNode = treeView1.Nodes[i];
					if (treeNode.Nodes.Count > 0)
					{
						CheckAllChildSelectedNodes(treeNode, accountid);
					}
				}
				if (check == 0)
				{
					treeView1.Nodes[0].Checked = false;
				}
				else
				{
					treeView1.Nodes[0].Checked = true;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void addNode(TreeViewEventArgs e)
		{
			if (e.Node.Nodes.Count > 0)
			{
				CheckAllChildNodes(e.Node, e.Node.Checked);
			}
			else if (e.Node.Checked && e.Node.ImageIndex == 1)
			{
				selectaccountNumber = e.Node.Text.Substring(e.Node.Text.IndexOf("(") + 1, e.Node.Text.Length - e.Node.Text.IndexOf("(") - 2);
				SelectaccountName = e.Node.Text.Substring(0, e.Node.Text.IndexOf("("));
				selectaccountId = e.Node.Name;
				dgv_accounts.Rows.Add();
				dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[0].Value = selectaccountId;
				dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[1].Value = selectaccountNumber;
				dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[2].Value = SelectaccountName;
			}
			else if (!e.Node.Checked && e.Node.ImageIndex == 1)
			{
				for (int i = 0; i < dgv_accounts.Rows.Count - 1; i++)
				{
					if (dgv_accounts.Rows[i].Cells[0].Value.ToString().Equals(e.Node.Name))
					{
						dgv_accounts.Rows.Remove(dgv_accounts.Rows[i]);
						i--;
						dgv_accounts.Refresh();
					}
				}
			}
			if (e.Node.Parent != null)
			{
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
			dgv_accounts.ClearSelection();
		}

		private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
		{
			if (e.Action != TreeViewAction.Unknown)
			{
				ts = e;
				if (e.Node.Nodes.Count > 0)
				{
					CheckAllChildNodes(e.Node, e.Node.Checked);
				}
				else if (e.Node.Checked && e.Node.ImageIndex == 1)
				{
					selectaccountNumber = e.Node.Text.Substring(e.Node.Text.IndexOf("(") + 1, e.Node.Text.Length - e.Node.Text.IndexOf("(") - 2);
					SelectaccountName = e.Node.Text.Substring(0, e.Node.Text.IndexOf("("));
					selectaccountId = e.Node.Name;
					dgv_accounts.Rows.Add();
					dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[0].Value = selectaccountId;
					dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[1].Value = selectaccountNumber;
					dgv_accounts.Rows[dgv_accounts.Rows.Count - 2].Cells[2].Value = SelectaccountName;
				}
				else if (!e.Node.Checked && e.Node.ImageIndex == 1)
				{
					for (int i = 0; i < dgv_accounts.Rows.Count - 1; i++)
					{
						if (dgv_accounts.Rows[i].Cells[0].Value.ToString().Equals(e.Node.Name))
						{
							dgv_accounts.Rows.Remove(dgv_accounts.Rows[i]);
							i--;
							dgv_accounts.Refresh();
						}
					}
				}
			}
			if (e.Node.Parent != null)
			{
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
			dgv_accounts.ClearSelection();
			RowsCount = 1850;
		}

		private void btnAddto_Click(object sender, EventArgs e)
		{
		}

		private void add_Click(object sender, EventArgs e)
		{
		}

		private void button5_Click_1(object sender, EventArgs e)
		{
			Close();
		}

		private void btnRemove_Click(object sender, EventArgs e)
		{
		}

		private void button1_Click_1(object sender, EventArgs e)
		{
			try
			{
				if (index != 775288883)
				{
					dgv_accounts.Rows.Remove(dgv_accounts.Rows[index]);
					dgv_accounts.Refresh();
					dgv_accounts.ClearSelection();
					RowsCount = 1850;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void frm_AddAccountsToGroups_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (RowsCount != dgv_accounts.Rows.Count && MessageBox.Show("هل تريد حفظ التغييرات ؟", "تنبية!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				Save();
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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_AddAccountsToGroups));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.label2 = new System.Windows.Forms.Label();
			this.btn_save = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.treeView1 = new System.Windows.Forms.TreeView();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.txt_searsh = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.dgv_accounts = new System.Windows.Forms.DataGridView();
			this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.accountnumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.accountnames = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.button2 = new System.Windows.Forms.Button();
			this.btn_Remove = new System.Windows.Forms.Button();
			this.superTabItem1 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabItem2 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControlPanel2 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
			this.add = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.dgv_accounts).BeginInit();
			this.groupBox2.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			this.tableLayoutPanel3.SuspendLayout();
			this.tableLayoutPanel4.SuspendLayout();
			base.SuspendLayout();
			this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(332, 44);
			this.label2.Name = "label2";
			this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.label2.Size = new System.Drawing.Size(87, 18);
			this.label2.TabIndex = 102;
			this.label2.Text = "كلمة البحث";
			this.btn_save.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_save.Image = Station_System.Properties.Resources.Save1;
			this.btn_save.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_save.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_save.Location = new System.Drawing.Point(304, 4);
			this.btn_save.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_save.Name = "btn_save";
			this.btn_save.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.btn_save.Size = new System.Drawing.Size(129, 39);
			this.btn_save.TabIndex = 5;
			this.btn_save.Text = "حـــفظ التعديلات";
			this.btn_save.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_save.UseVisualStyleBackColor = true;
			this.btn_save.Click += new System.EventHandler(btn_add_Click);
			this.button5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(3, 4);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.button5.Size = new System.Drawing.Size(150, 39);
			this.button5.TabIndex = 7;
			this.button5.Text = "خــــــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click_1);
			this.treeView1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.treeView1.CheckBoxes = true;
			this.treeView1.HideSelection = false;
			this.treeView1.ImageIndex = 0;
			this.treeView1.ImageList = this.imageList1;
			this.treeView1.Indent = 21;
			this.treeView1.ItemHeight = 24;
			this.treeView1.Location = new System.Drawing.Point(3, 83);
			this.treeView1.Name = "treeView1";
			this.treeView1.RightToLeftLayout = true;
			this.treeView1.SelectedImageIndex = 0;
			this.treeView1.Size = new System.Drawing.Size(457, 261);
			this.treeView1.TabIndex = 103;
			this.treeView1.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(treeView1_AfterCheck);
			this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(treeView1_AfterSelect);
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "folder.ico");
			this.imageList1.Images.SetKeyName(1, "folder-hd-png-wallpaper-folder-hd-2-by-jackxan-512.png");
			this.txt_searsh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.txt_searsh.Location = new System.Drawing.Point(114, 41);
			this.txt_searsh.Name = "txt_searsh";
			this.txt_searsh.Size = new System.Drawing.Size(215, 26);
			this.txt_searsh.TabIndex = 0;
			this.txt_searsh.TextChanged += new System.EventHandler(txt_searsh_TextChanged);
			this.txt_searsh.Enter += new System.EventHandler(txt_searsh_Enter);
			this.txt_searsh.KeyDown += new System.Windows.Forms.KeyEventHandler(txt_searsh_KeyDown);
			this.txt_searsh.Leave += new System.EventHandler(txt_searsh_Leave);
			this.label3.BackColor = System.Drawing.SystemColors.Control;
			this.label3.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.label3.Font = new System.Drawing.Font("Tahoma", 7.5f);
			this.label3.Location = new System.Drawing.Point(3, 359);
			this.label3.Name = "label3";
			this.label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.label3.Size = new System.Drawing.Size(457, 74);
			this.label3.TabIndex = 102;
			this.label3.Text = "ملاحظة:\r\nيمكنك اضافة او ازالة الحساب من المجموعة بتحديد او الغاء تحديد الحساب  في الشجرة اعلاه ثم الضغط على زر حفظ التعديلات";
			this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.label1.BackColor = System.Drawing.SystemColors.Control;
			this.label1.Font = new System.Drawing.Font("Tahoma", 7.5f);
			this.label1.Location = new System.Drawing.Point(6, 18);
			this.label1.Name = "label1";
			this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.label1.Size = new System.Drawing.Size(426, 26);
			this.label1.TabIndex = 102;
			this.label1.Text = "الحسابات الموجودة ظمن مجموعة";
			dataGridViewCellStyle.NullValue = null;
			this.dgv_accounts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_accounts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.dgv_accounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgv_accounts.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_accounts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_accounts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_accounts.ColumnHeadersHeight = 33;
			this.dgv_accounts.Columns.AddRange(this.id, this.accountnumber, this.accountnames);
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_accounts.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_accounts.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_accounts.EnableHeadersVisualStyles = false;
			this.dgv_accounts.Location = new System.Drawing.Point(6, 51);
			this.dgv_accounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_accounts.Name = "dgv_accounts";
			this.dgv_accounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.dgv_accounts.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.DarkTurquoise;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_accounts.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_accounts.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_accounts.RowTemplate.ReadOnly = true;
			this.dgv_accounts.Size = new System.Drawing.Size(423, 379);
			this.dgv_accounts.TabIndex = 3;
			this.dgv_accounts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_LockProsess_CellClick);
			this.dgv_accounts.SelectionChanged += new System.EventHandler(dgv_accounts_SelectionChanged);
			this.id.HeaderText = "id";
			this.id.Name = "id";
			this.id.Visible = false;
			this.accountnumber.HeaderText = "رقم الحساب";
			this.accountnumber.Name = "accountnumber";
			this.accountnames.HeaderText = "اسم الحساب";
			this.accountnames.Name = "accountnames";
			this.button2.Enabled = false;
			this.button2.Font = new System.Drawing.Font("Tahoma", 6.5f, System.Drawing.FontStyle.Bold);
			this.button2.Image = Station_System.Properties.Resources.Zoom;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(6, 39);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.button2.Size = new System.Drawing.Size(102, 37);
			this.button2.TabIndex = 1;
			this.button2.Text = "بحــــــث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.btn_Remove.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.btn_Remove.Enabled = false;
			this.btn_Remove.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_Remove.Image = Station_System.Properties.Resources.Erase1;
			this.btn_Remove.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_Remove.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_Remove.Location = new System.Drawing.Point(169, 4);
			this.btn_Remove.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_Remove.Name = "btn_Remove";
			this.btn_Remove.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.btn_Remove.Size = new System.Drawing.Size(129, 39);
			this.btn_Remove.TabIndex = 7;
			this.btn_Remove.Text = "ازالة من القائمة";
			this.btn_Remove.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_Remove.UseVisualStyleBackColor = true;
			this.btn_Remove.Click += new System.EventHandler(button1_Click_1);
			this.superTabItem1.GlobalItem = false;
			this.superTabItem1.Name = "superTabItem1";
			this.superTabItem1.Text = "رصيد الحساب";
			this.superTabItem2.GlobalItem = false;
			this.superTabItem2.Name = "superTabItem2";
			this.superTabItem2.Text = "superTabItem2";
			this.superTabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel2.Location = new System.Drawing.Point(0, 0);
			this.superTabControlPanel2.Name = "superTabControlPanel2";
			this.superTabControlPanel2.Size = new System.Drawing.Size(693, 173);
			this.superTabControlPanel2.TabIndex = 2;
			this.superTabControlPanel2.TabItem = this.superTabItem2;
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.label3);
			this.groupBox2.Controls.Add(this.treeView1);
			this.groupBox2.Controls.Add(this.txt_searsh);
			this.groupBox2.Controls.Add(this.button2);
			this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox2.Location = new System.Drawing.Point(502, 3);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(463, 436);
			this.groupBox2.TabIndex = 104;
			this.groupBox2.TabStop = false;
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Controls.Add(this.dgv_accounts);
			this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox3.Location = new System.Drawing.Point(3, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(436, 436);
			this.groupBox3.TabIndex = 105;
			this.groupBox3.TabStop = false;
			this.tableLayoutPanel1.ColumnCount = 3;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.45041f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.88843f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.45454f));
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox3, 2, 0);
			this.tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel4, 1, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 59);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 84.65909f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.34091f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(968, 523);
			this.tableLayoutPanel1.TabIndex = 106;
			this.tableLayoutPanel2.ColumnCount = 3;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 166f));
			this.tableLayoutPanel2.Controls.Add(this.btn_save, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.btn_Remove, 1, 0);
			this.tableLayoutPanel2.Controls.Add(this.button5, 2, 0);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 445);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 1;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 75f));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(436, 75);
			this.tableLayoutPanel2.TabIndex = 107;
			this.tableLayoutPanel3.ColumnCount = 1;
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel3.Controls.Add(this.panelEx2, 0, 0);
			this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel1, 0, 1);
			this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel3.Name = "tableLayoutPanel3";
			this.tableLayoutPanel3.RowCount = 2;
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel3.Size = new System.Drawing.Size(974, 585);
			this.tableLayoutPanel3.TabIndex = 107;
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(3, 4);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(968, 48);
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
			this.panelEx2.TabIndex = 238;
			this.panelEx2.Text = "اضافة وازالة الحسابات من المجموعات";
			this.tableLayoutPanel4.ColumnCount = 1;
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel4.Controls.Add(this.add, 0, 1);
			this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel4.Location = new System.Drawing.Point(445, 3);
			this.tableLayoutPanel4.Name = "tableLayoutPanel4";
			this.tableLayoutPanel4.RowCount = 3;
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35f));
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30f));
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35f));
			this.tableLayoutPanel4.Size = new System.Drawing.Size(51, 436);
			this.tableLayoutPanel4.TabIndex = 108;
			this.add.Dock = System.Windows.Forms.DockStyle.Fill;
			this.add.Location = new System.Drawing.Point(3, 155);
			this.add.Name = "add";
			this.add.Size = new System.Drawing.Size(45, 124);
			this.add.TabIndex = 0;
			this.add.Text = ">>";
			this.add.UseVisualStyleBackColor = true;
			this.add.Click += new System.EventHandler(add_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(974, 585);
			base.Controls.Add(this.tableLayoutPanel3);
			this.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "frm_AddAccountsToGroups";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "اضافة حساب الى مجموعة";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_AddAccountsToGroups_FormClosing);
			base.Load += new System.EventHandler(frm_AddAccountsToGroups_Load);
			base.Shown += new System.EventHandler(frm_AddAccountsToGroups_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_accounts).EndInit();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel3.ResumeLayout(false);
			this.tableLayoutPanel4.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
