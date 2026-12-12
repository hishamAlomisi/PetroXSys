using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_permissions : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private Cls_Permissions per = new Cls_Permissions();

		private int CheckCount;

		private DataTable dtvalues = new DataTable();

		private string select_report;

		private string perid;

		private string statu;

		private string results;

		private string groupid;

		private IContainer components;

		private DataGridView dgv_groups;

		private Button btn_showR;

		private BalloonTip ballon;

		private Button btn_lock;

		private TreeView treeView1;

		private ImageList imageList1;

		private DataGridView dgv_users;

		private Button button1;

		private TextBox txt_searsh;

		private PictureBox pictureBox1;

		private TableLayoutPanel tableLayoutPanel3;

		private TableLayoutPanel tableLayoutPanel2;

		private TableLayoutPanel tableLayoutPanel4;

		private TableLayoutPanel tableLayoutPanel1;

		private PanelEx panelEx2;

		private PanelEx panelEx1;

		private PanelEx panelEx3;

		private TableLayoutPanel tableLayoutPanel5;

		public frm_permissions()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			ApplyPermissionsSplitLayout();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, () => txt_searsh_TextChanged(txt_searsh, EventArgs.Empty), dgv_groups);
		}

		private void ApplyPermissionsSplitLayout()
		{
			tableLayoutPanel2.SuspendLayout();
			tableLayoutPanel4.SuspendLayout();
			tableLayoutPanel1.SuspendLayout();
			// In this RTL screen column 0 is the right side, while column 2 is the left tree.
			tableLayoutPanel2.ColumnStyles[0] = new ColumnStyle(SizeType.Percent, 40f);
			tableLayoutPanel2.ColumnStyles[1] = new ColumnStyle(SizeType.Percent, 1f);
			tableLayoutPanel2.ColumnStyles[2] = new ColumnStyle(SizeType.Percent, 59f);
			treeView1.Margin = System.Windows.Forms.Padding.Empty;

			int scale = Math.Max(1, (int)Math.Round(DeviceDpi / 96d));
			panelEx3.Text = "إدارة الصلاحيات";
			panelEx3.Dock = DockStyle.Fill;
			panelEx1.Visible = panelEx2.Visible = false;

			// Build the right column as a compact title and fields card above two side-by-side grids.
			var rightLayout = new TableLayoutPanel { Name = "permissionsRightLayout", Dock = DockStyle.Fill, Margin = System.Windows.Forms.Padding.Empty, ColumnCount = 1, RowCount = 2, BackColor = BackColor };
			rightLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100 * scale));
			rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			var fieldsBox = new Panel { Name = "permissionsFieldsBox", Dock = DockStyle.Fill, Margin = new System.Windows.Forms.Padding(2), Padding = new System.Windows.Forms.Padding(5), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(239, 245, 254) };
			var fieldsLayout = new TableLayoutPanel { Name = "permissionsFieldsLayout", Dock = DockStyle.Fill, Margin = System.Windows.Forms.Padding.Empty, ColumnCount = 1, RowCount = 2, BackColor = fieldsBox.BackColor };
			fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38 * scale));
			fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			tableLayoutPanel5.Dock = DockStyle.Fill;
			tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(1);
			tableLayoutPanel3.Dock = DockStyle.Fill;
			tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(1);
			fieldsLayout.Controls.Add(tableLayoutPanel5, 0, 0);
			fieldsLayout.Controls.Add(tableLayoutPanel3, 0, 1);
			fieldsBox.Controls.Add(fieldsLayout);
			rightLayout.Controls.Add(fieldsBox, 0, 0);
			rightLayout.Controls.Add(tableLayoutPanel1, 0, 1);
			rightLayout.SetColumnSpan(fieldsBox, 1);
			rightLayout.SetColumnSpan(tableLayoutPanel1, 1);

			// The group grid is the narrow right-hand portion; its users grid fills the remaining width.
			tableLayoutPanel1.Controls.Clear();
			tableLayoutPanel1.ColumnCount = 3;
			tableLayoutPanel1.ColumnStyles.Clear();
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29f));
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1f));
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70f));
			tableLayoutPanel1.RowCount = 1;
			tableLayoutPanel1.RowStyles.Clear();
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			tableLayoutPanel1.Dock = DockStyle.Fill;
			tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 6, 2, 2);
			tableLayoutPanel1.Controls.Add(dgv_groups, 0, 0);
			tableLayoutPanel1.Controls.Add(dgv_users, 2, 0);
			dgv_groups.Dock = dgv_users.Dock = DockStyle.Fill;
			dgv_groups.Margin = dgv_users.Margin = System.Windows.Forms.Padding.Empty;
			dgv_groups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgv_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			if (dgv_groups.Columns.Count > 0) dgv_groups.Columns[0].FillWeight = 100f;
			if (dgv_users.Columns.Count > 0) dgv_users.Columns[0].FillWeight = dgv_users.Columns.Count > 2 ? 65f : 100f;
			if (dgv_users.Columns.Count > 2) dgv_users.Columns[2].FillWeight = 35f;

			tableLayoutPanel4.Controls.Clear();
			tableLayoutPanel4.RowCount = 2;
			tableLayoutPanel4.RowStyles.Clear();
			tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 38 * scale));
			tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			tableLayoutPanel4.Controls.Add(panelEx3, 0, 0);
			tableLayoutPanel4.Controls.Add(rightLayout, 0, 1);
			tableLayoutPanel4.Dock = DockStyle.Fill;
			panelEx3.Style.Alignment = StringAlignment.Center;
			panelEx3.Style.BackColor1.Color = Color.FromArgb(8, 31, 76);
			panelEx3.Style.BackColor2.Color = Color.FromArgb(8, 31, 76);
			panelEx3.Style.ForeColor.Color = Color.White;
			panelEx3.Style.Border = eBorderType.SingleLine;
			panelEx3.Style.BorderColor.Color = Color.FromArgb(73, 147, 221);
			panelEx3.Font = new Font("Tahoma", 10f, FontStyle.Bold);
			tableLayoutPanel4.ResumeLayout(true);
			tableLayoutPanel1.ResumeLayout(true);
			tableLayoutPanel2.ResumeLayout(true);
		}

		public void first()
		{
			new DataTable();
			DataTable dataTable = new DataTable();
			int num = 0;
			try
			{
				dataTable = Requests.getData("select p1.objectname ,p1.objectarabic from tblpermissions p1 \r\n where (select p2.id from tblpermissions p2 where p2.valueArabic = p1.objectArabic and p2.objectArabic = 'الصفحة الرئيسية')> 0\r\n or p1.objectArabic = 'الصفحة الرئيسية'\r\n\r\n group by p1.objectname, p1.objectarabic\r\n order by MAX(id)");
				if (dataTable.Rows.Count > 0)
				{
					TreeNode treeNode = new TreeNode("كـــــــــــافة الصلاحـــــيات");
					treeNode.Name = "الصلاحيات";
					treeView1.Nodes.Clear();
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						treeNode.Nodes.Add(dataTable.Rows[i][1].ToString());
						treeNode.Nodes[num].Name = dataTable.Rows[i][0].ToString();
						if (treeNode.Nodes[num].Text.Equals(""))
						{
							treeNode.Nodes[num].Remove();
							num--;
						}
						num++;
					}
					treeView1.Nodes.Add(treeNode);
					DataTable dataTable2 = new DataTable();
					new DataTable();
					for (int j = 0; j < treeView1.Nodes[0].Nodes.Count; j++)
					{
						dataTable2 = new DataTable();
						dataTable2 = Requests.getData("select id,valueArabic,images,case when (select p2.id from tblpermissions p2 where p2.valueArabic=p1.objectArabic and p2.objectArabic='الصفحة الرئيسية')>0 then \r\n(select p2.id from tblpermissions p2 where p2.valueArabic=p1.objectArabic and p2.objectArabic='الصفحة الرئيسية')\r\nelse p1.ID end as pp\r\n from tblpermissions p1 where ((select p2.id from tblpermissions p2 where p2.valueArabic=p1.objectArabic and p2.objectArabic='الصفحة الرئيسية')>0\r\n or (select count(p2.objectArabic) from tblpermissions p2 where p1.valueArabic=p2.objectArabic)<=0) and objectname='" + treeView1.Nodes[0].Nodes[j].Name.ToString() + "'");
						if (dataTable2.Rows.Count > 0)
						{
							for (int k = 0; k < dataTable2.Rows.Count; k++)
							{
								TreeNode node = new TreeNode(dataTable2.Rows[k][1].ToString());
								treeView1.Nodes[0].Nodes[j].Nodes.Add(node);
								treeView1.Nodes[0].Nodes[j].Nodes[k].ImageIndex = Convert.ToInt32(dataTable2.Rows[k][2].ToString());
								treeView1.Nodes[0].Nodes[j].Nodes[k].Name = dataTable2.Rows[k][0].ToString();
							}
							treeView1.Nodes[0].Nodes[j].Tag = dataTable2.Rows[0]["pp"].ToString();
						}
					}
				}
				if (treeView1.Nodes.Count == 0)
				{
					treeView1.Nodes.Clear();
					return;
				}
				treeView1.Nodes[0].Expand();
				getInit("");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void frm_permissions_Load(object sender, EventArgs e)
		{
			btn_lock.Enabled = false;
			Action chooseBranches = dataAcess.Presentation.BranchRecordScreen.SelectorFor(this);
			if (chooseBranches == null) return;
			const string caption = "اختيار الفروع";
			var selector = new ButtonX
			{
				Name = "selectRecordBranches", AccessibleName = caption, Tooltip = caption,
				Anchor = AnchorStyles.Top | AnchorStyles.Left, Symbol = "\uf0e8", SymbolSize = 14,
				Location = new Point(6, Math.Max(0, (panelEx3.ClientSize.Height - 27) / 2)),
				Size = new Size(29, 27)
			};
			selector.Click += (source, args) => chooseBranches();
			panelEx3.Controls.Add(selector);
			selector.BringToFront();
		}

		public TreeNode addNode(string nodeName, string nodid, string[] nodevalue, string[] nodes, int[] images)
		{
			TreeNode treeNode = new TreeNode(nodeName);
			treeNode.Name = nodid;
			TreeNode treeNode2 = new TreeNode(nodes[0]);
			treeNode2.Name = nodevalue[0];
			treeNode2.ImageIndex = images[0];
			treeNode.Nodes.Add(treeNode2);
			for (int i = 1; i < nodes.Length; i++)
			{
				treeNode2 = new TreeNode(nodes[i]);
				treeNode2.Name = nodevalue[i];
				treeNode2.ImageIndex = images[i];
				treeNode.Nodes.Add(treeNode2);
			}
			return treeNode;
		}

		public void get_info(string groupID)
		{
			try
			{
				if (groupID == "null")
				{
					treeView1.Nodes[0].Checked = false;
					for (int i = 0; i < treeView1.Nodes[0].Nodes.Count; i++)
					{
						CheckCount = 0;
						for (int j = 0; j < treeView1.Nodes[0].Nodes[i].Nodes.Count; j++)
						{
							treeView1.Nodes[0].Nodes[i].Nodes[j].Checked = false;
						}
						treeView1.Nodes[0].Nodes[i].Checked = false;
					}
					return;
				}
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData("select permissionID,rolstatu from tblrols where  groupID=" + groupID + " ");
				for (int k = 0; k < treeView1.Nodes[0].Nodes.Count; k++)
				{
					CheckCount = 0;
					for (int l = 0; l < treeView1.Nodes[0].Nodes[k].Nodes.Count; l++)
					{
						for (int m = 0; m < dataTable.Rows.Count; m++)
						{
							if (dataTable.Rows[m]["permissionID"].ToString().Equals(treeView1.Nodes[0].Nodes[k].Nodes[l].Name.ToString()))
							{
								if (dataTable.Rows[m]["rolstatu"].ToString().Equals("1"))
								{
									treeView1.Nodes[0].Nodes[k].Nodes[l].Checked = true;
									CheckCount++;
								}
								else
								{
									treeView1.Nodes[0].Nodes[k].Nodes[l].Checked = false;
								}
							}
						}
					}
					if (CheckCount > 0)
					{
						treeView1.Nodes[0].Nodes[k].Checked = true;
					}
					else
					{
						treeView1.Nodes[0].Nodes[k].Checked = false;
					}
				}
			}
			catch
			{
			}
		}

		public void getInit(string where)
		{
			using var scope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true);
			try
			{
				DataTable dataTable = new DataTable();
				select_report = "select groupName as [اسم المجموعة],id from tbl_PermissionsGroup where groupName<>'مدراء النظام' " + where;
				dataTable = Requests.getData(select_report);
				dgv_groups.DataSource = dataTable;
				dgv_groups.DefaultCellStyle.Font = new Font("Tahoma", 8.5f, FontStyle.Bold);
				dgv_groups.Columns[0].Width = 450;
				dgv_groups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
				dgv_groups.Columns[1].Visible = false;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			getInit("");
			first();
		}

		private void button6_Click(object sender, EventArgs e)
		{
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void cmb_showType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void frm_permissions_Shown(object sender, EventArgs e)
		{
			first();
		}

		private void frm_permissions_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		public IEnumerable<Control> GetAll(Control control, Type type)
		{
			IEnumerable<Control> enumerable = control.Controls.Cast<Control>();
			return from c in enumerable.SelectMany((Control ctrl) => GetAll(ctrl, type)).Concat(enumerable)
				where c.GetType() == type
				select c;
		}

		private void dgv_ExchangeDefferent_Paint(object sender, PaintEventArgs e)
		{
		}

		private void btn_sendDef_Click(object sender, EventArgs e)
		{
			try
			{
				Button button = (Button)sender;
				if (button.Tag != null && button.Tag.ToString().Contains("false"))
				{
					MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				for (int i = 0; i < treeView1.Nodes[0].Nodes.Count; i++)
				{
					perid = "";
					statu = "";
					results = "";
					if (treeView1.Nodes[0].Nodes[i].Tag != null && treeView1.Nodes[0].Nodes[i].Tag.ToString() != "" && !treeView1.Nodes[0].Nodes[i].Text.Contains("الصفحة الرئيسية"))
					{
						perid = treeView1.Nodes[0].Nodes[i].Tag.ToString();
						if (treeView1.Nodes[0].Nodes[i].Checked)
						{
							statu = "1";
						}
						else
						{
							statu = "0";
						}
						string query = "update tblRols set rolstatu=" + statu + " where permissionID=" + perid + " and groupid=" + groupid;
						results = Program.dal.ExecuteCommandCustom(query, dataAcess.ReferenceKind.Permissions);
					}
					for (int j = 0; j < treeView1.Nodes[0].Nodes[i].Nodes.Count; j++)
					{
						perid = "";
						statu = "";
						results = "";
						perid = treeView1.Nodes[0].Nodes[i].Nodes[j].Name;
						if (treeView1.Nodes[0].Nodes[i].Nodes[j].Checked)
						{
							statu = "1";
						}
						else
						{
							statu = "0";
						}
						string query2 = "update tblRols set rolstatu=" + statu + " where permissionID=" + perid + " and groupid=" + groupid;
						results = Program.dal.ExecuteCommandCustom(query2, dataAcess.ReferenceKind.Permissions);
					}
				}
				if (Convert.ToInt32(results) > 0)
				{
					MessageBox.Show("تمت العملية بنجاح", "حفظ الصلاحيات", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					MessageBox.Show("خطأ في القيود المفروضة", "حفظ الصلاحيات", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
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

		public void getSelect()
		{
			int cellCount = dgv_groups.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_groups.CurrentRow != null && !dgv_groups.CurrentRow.Index.Equals(dgv_groups.Rows.Count - 1) && dgv_groups.Rows.Count > 1 && cellCount > 0)
			{
				try
				{
					DataTable dataTable = new DataTable();
					dataTable = Requests.getData("select us.username as [المستخدمين الموجودين في المجموعة],us.id,UserGroupName as [مجموعة المستخدمين] from tblusers us left join tblUserGroup on us.UserGroupID=tblUserGroup.ID join tbl_PermissionsGroup_users gu on gu.userID=us.ID where gu.groupID = " + dgv_groups.CurrentRow.Cells[1].Value);
					dgv_users.DataSource = dataTable;
					dgv_users.DefaultCellStyle.Font = new Font("Tahoma", 8.5f, FontStyle.Bold);
					dgv_users.Columns[0].Width = 450;
					dgv_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
					dgv_users.Columns[1].Visible = false;
					if (dgv_users.Columns.Count > 2)
					{
						dgv_users.Columns[0].FillWeight = 65f;
						dgv_users.Columns[2].FillWeight = 35f;
					}
					get_info(dgv_groups.CurrentRow.Cells[1].Value.ToString());
					groupid = dgv_groups.CurrentRow.Cells[1].Value.ToString();
					btn_lock.Enabled = true;
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
					return;
				}
			}
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select us.username as [المستخدمين الموجودين في المجموعة],us.id from tblusers us,tbl_PermissionsGroup_users gu\r\n where gu.userID = us.ID and gu.groupID = 0");
			dgv_users.DataSource = dataTable2;
			dgv_users.Columns[0].Width = 450;
			dgv_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgv_users.Columns[1].Visible = false;
			get_info("null");
			btn_lock.Enabled = false;
		}

		private void dgv_groups_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			getSelect();
		}

		public List<string> getFormNames()
		{
			List<string> list = new List<string>();
			Type[] types = typeof(frm_container).Assembly.GetTypes();
			foreach (Type type in types)
			{
				if (type.BaseType == typeof(Form))
				{
					list.Add(type.Name);
				}
			}
			return list;
		}

		private ToolStripItem[] GetAllChildren(ToolStripItem item)
		{
			List<ToolStripItem> list = new List<ToolStripItem> { item };
			if (item is ToolStripMenuItem)
			{
				foreach (ToolStripItem dropDownItem in ((ToolStripMenuItem)item).DropDownItems)
				{
					list.AddRange(GetAllChildren(dropDownItem));
				}
			}
			else if (item is ToolStripSplitButton)
			{
				foreach (ToolStripItem dropDownItem2 in ((ToolStripSplitButton)item).DropDownItems)
				{
					list.AddRange(GetAllChildren(dropDownItem2));
				}
			}
			else if (item is ToolStripDropDownButton)
			{
				foreach (ToolStripItem dropDownItem3 in ((ToolStripDropDownButton)item).DropDownItems)
				{
					list.AddRange(GetAllChildren(dropDownItem3));
				}
			}
			return list.ToArray();
		}

		public DataTable getFormsItems2(string formName)
		{
			DataTable dataTable = new DataTable();
			try
			{
				Form form = (Form)Activator.CreateInstance((from a in Assembly.GetExecutingAssembly().GetTypes()
					where a.BaseType == typeof(Form) && a.GetTypeInfo().Name == formName
					select a).FirstOrDefault());
				dataTable.Columns.Add();
				dataTable.Columns.Add();
				dataTable.Columns.Add();
				dataTable.Columns.Add();
				dataTable.Columns.Add();
				IEnumerable<Control> enumerable = form.Controls.Cast<Control>();
				Type types = typeof(DateTimePicker);
				IEnumerable<Control> source = from c in enumerable.SelectMany((Control ctrl) => GetAll(ctrl, types)).Concat(enumerable)
					where c.GetType() == types
					select c;
				if (source.Count() > 0)
				{
					for (int num = 0; num < source.Count(); num++)
					{
						string name = source.ElementAt(num).Name;
						string text = source.ElementAt(num).Text;
						string text2 = source.ElementAt(num).GetType().ToString();
						if (name.Equals("dtp_date"))
						{
							dataTable.Rows.Add(form.Name, name, "استخدام تاريخ مختلف", form.Text, text2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return dataTable;
		}

		public DataTable getFormsItems(string formName)
		{
			DataTable dataTable = new DataTable();
			try
			{
				Form form = (Form)Activator.CreateInstance((from a in Assembly.GetExecutingAssembly().GetTypes()
					where a.BaseType == typeof(Form) && a.GetTypeInfo().Name == formName
					select a).FirstOrDefault());
				dataTable.Columns.Add();
				dataTable.Columns.Add();
				dataTable.Columns.Add();
				dataTable.Columns.Add();
				dataTable.Columns.Add();
				IEnumerable<MenuStrip> source = form.Controls.OfType<MenuStrip>();
				if (source.Count() > 0)
				{
					for (int num = 0; num < source.ElementAt(0).Items.Count; num++)
					{
						string name = source.ElementAt(0).Items[num].Name;
						string text = source.ElementAt(0).Items[num].Text;
						string text2 = source.ElementAt(0).Items[num].GetType().ToString();
						dataTable.Rows.Add(form.Name, name, text, form.Text, text2);
					}
				}
				IEnumerable<Control> enumerable = form.Controls.Cast<Control>();
				Type types = typeof(Button);
				IEnumerable<Control> source2 = from c in enumerable.SelectMany((Control ctrl) => GetAll(ctrl, types)).Concat(enumerable)
					where c.GetType() == types
					select c;
				if (source2.Count() > 0)
				{
					for (int num2 = 0; num2 < source2.Count(); num2++)
					{
						string name2 = source2.ElementAt(num2).Name;
						string text3 = source2.ElementAt(num2).Text;
						string text4 = source2.ElementAt(num2).GetType().ToString();
						dataTable.Rows.Add(form.Name, name2, text3, form.Text, text4);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return dataTable;
		}

		private void CheckedOrUnCheckedNodes(TreeNode parentNode, TreeNodeCollection nodes)
		{
			if (nodes.Count <= 0)
			{
				return;
			}
			foreach (object node in nodes)
			{
				TreeNode treeNode = (TreeNode)node;
				treeNode.Checked = parentNode.Checked;
				CheckedOrUnCheckedNodes(parentNode, treeNode.Nodes);
			}
		}

		private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
		{
			if (e.Action != TreeViewAction.Unknown)
			{
				if (e.Node.IsExpanded)
				{
					e.Node.Collapse();
				}
				else
				{
					e.Node.Expand();
				}
			}
		}

		private void txt_searsh_TextChanged(object sender, EventArgs e)
		{
			if (txt_searsh.Text != "")
			{
				getInit(" and groupName like '%" + txt_searsh.Text + "%'");
			}
			else
			{
				getInit("");
			}
		}

		private void dgv_groups_SelectionChanged(object sender, EventArgs e)
		{
			getSelect();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_permissions));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dgv_groups = new System.Windows.Forms.DataGridView();
			this.button1 = new System.Windows.Forms.Button();
			this.btn_lock = new System.Windows.Forms.Button();
			this.btn_showR = new System.Windows.Forms.Button();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.txt_searsh = new System.Windows.Forms.TextBox();
			this.treeView1 = new System.Windows.Forms.TreeView();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.dgv_users = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.panelEx3 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_groups).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dgv_users).BeginInit();
			this.tableLayoutPanel3.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			this.tableLayoutPanel4.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel5.SuspendLayout();
			base.SuspendLayout();
			dataGridViewCellStyle.NullValue = null;
			this.dgv_groups.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_groups.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_groups.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.NullValue = null;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_groups.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_groups.ColumnHeadersHeight = 33;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_groups.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_groups.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_groups.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_groups.EnableHeadersVisualStyles = false;
			this.dgv_groups.Location = new System.Drawing.Point(480, 114);
			this.dgv_groups.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_groups.Name = "dgv_groups";
			this.dgv_groups.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_groups.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			this.dgv_groups.RowHeadersVisible = false;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_groups.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_groups.Size = new System.Drawing.Size(468, 239);
			this.dgv_groups.TabIndex = 212;
			this.dgv_groups.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_groups_CellClick);
			this.dgv_groups.SelectionChanged += new System.EventHandler(dgv_groups_SelectionChanged);
			this.dgv_groups.Paint += new System.Windows.Forms.PaintEventHandler(dgv_ExchangeDefferent_Paint);
			this.button1.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Exit;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(3, 4);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(109, 36);
			this.button1.TabIndex = 553;
			this.button1.Text = "خـــروج";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.btn_lock.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.btn_lock.Enabled = false;
			this.btn_lock.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_lock.Image = Station_System.Properties.Resources.Save1;
			this.btn_lock.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_lock.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_lock.Location = new System.Drawing.Point(143, 4);
			this.btn_lock.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_lock.Name = "btn_lock";
			this.btn_lock.Size = new System.Drawing.Size(185, 36);
			this.btn_lock.TabIndex = 11;
			this.btn_lock.Text = "حفـــــــــــــــظ";
			this.btn_lock.UseVisualStyleBackColor = true;
			this.btn_lock.Click += new System.EventHandler(btn_sendDef_Click);
			this.btn_showR.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.btn_showR.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_showR.Image = Station_System.Properties.Resources.Sync1;
			this.btn_showR.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_showR.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_showR.Location = new System.Drawing.Point(358, 4);
			this.btn_showR.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_showR.Name = "btn_showR";
			this.btn_showR.Size = new System.Drawing.Size(109, 36);
			this.btn_showR.TabIndex = 11;
			this.btn_showR.Text = "تحـــــــديث";
			this.btn_showR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_showR.UseVisualStyleBackColor = true;
			this.btn_showR.Click += new System.EventHandler(button2_Click);
			this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pictureBox1.Image = Station_System.Properties.Resources.Zoom;
			this.pictureBox1.Location = new System.Drawing.Point(3, 28);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(62, 36);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.pictureBox1.TabIndex = 274;
			this.pictureBox1.TabStop = false;
			this.txt_searsh.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.txt_searsh.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.txt_searsh.Location = new System.Drawing.Point(69, 28);
			this.txt_searsh.Margin = new System.Windows.Forms.Padding(8, 3, 1, 3);
			this.txt_searsh.Multiline = true;
			this.txt_searsh.Name = "txt_searsh";
			this.txt_searsh.Size = new System.Drawing.Size(391, 36);
			this.txt_searsh.TabIndex = 273;
			this.txt_searsh.TextChanged += new System.EventHandler(txt_searsh_TextChanged);
			this.treeView1.CheckBoxes = true;
			this.treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.treeView1.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Bold);
			this.treeView1.ImageIndex = 0;
			this.treeView1.ImageList = this.imageList1;
			this.treeView1.Indent = 21;
			this.treeView1.ItemHeight = 28;
			this.treeView1.LabelEdit = true;
			this.treeView1.Location = new System.Drawing.Point(3, 28);
			this.treeView1.Margin = new System.Windows.Forms.Padding(3, 28, 3, 3);
			this.treeView1.Name = "treeView1";
			this.treeView1.SelectedImageIndex = 0;
			this.treeView1.Size = new System.Drawing.Size(386, 620);
			this.treeView1.TabIndex = 266;
			this.treeView1.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(treeView1_AfterCheck);
			this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(treeView1_AfterSelect);
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "folder.ico");
			this.imageList1.Images.SetKeyName(1, "Add.bmp");
			this.imageList1.Images.SetKeyName(2, "Delete.bmp");
			this.imageList1.Images.SetKeyName(3, "Save.bmp");
			this.imageList1.Images.SetKeyName(4, "Calendar.bmp");
			this.imageList1.Images.SetKeyName(5, "Print.bmp");
			this.imageList1.Images.SetKeyName(6, "Blue pin.bmp");
			this.imageList1.Images.SetKeyName(7, "Find.bmp");
			this.imageList1.Images.SetKeyName(8, "Wrench.bmp");
			dataGridViewCellStyle6.NullValue = null;
			this.dgv_users.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
			this.dgv_users.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_users.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle7.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle7.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle7.NullValue = null;
			dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_users.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
			this.dgv_users.ColumnHeadersHeight = 33;
			dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle8.NullValue = null;
			dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_users.DefaultCellStyle = dataGridViewCellStyle8;
			this.dgv_users.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_users.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_users.EnableHeadersVisualStyles = false;
			this.dgv_users.Location = new System.Drawing.Point(3, 114);
			this.dgv_users.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_users.Name = "dgv_users";
			this.dgv_users.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle9.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle9.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_users.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
			this.dgv_users.RowHeadersVisible = false;
			dataGridViewCellStyle10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle10.NullValue = null;
			this.dgv_users.RowsDefaultCellStyle = dataGridViewCellStyle10;
			this.dgv_users.Size = new System.Drawing.Size(471, 239);
			this.dgv_users.TabIndex = 212;
			this.dgv_users.Paint += new System.Windows.Forms.PaintEventHandler(dgv_ExchangeDefferent_Paint);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.tableLayoutPanel3.ColumnCount = 3;
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240f));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16f));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16f));
			this.tableLayoutPanel3.Controls.Add(this.button1, 2, 0);
			this.tableLayoutPanel3.Controls.Add(this.btn_lock, 1, 0);
			this.tableLayoutPanel3.Controls.Add(this.btn_showR, 0, 0);
			this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Top;
			this.tableLayoutPanel3.Location = new System.Drawing.Point(479, 360);
			this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel3.Name = "tableLayoutPanel3";
			this.tableLayoutPanel3.RowCount = 1;
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel3.Size = new System.Drawing.Size(470, 44);
			this.tableLayoutPanel3.TabIndex = 283;
			this.tableLayoutPanel2.ColumnCount = 3;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70.30965f));
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1.004022f));
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28.68633f));
			this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel4, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.treeView1, 2, 0);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 1;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(1364, 651);
			this.tableLayoutPanel2.TabIndex = 267;
			this.tableLayoutPanel4.ColumnCount = 1;
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel1, 0, 1);
			this.tableLayoutPanel4.Controls.Add(this.panelEx3, 0, 0);
			this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel4.Location = new System.Drawing.Point(407, 3);
			this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel4.Name = "tableLayoutPanel4";
			this.tableLayoutPanel4.RowCount = 3;
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.58455f));
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 64.16965f));
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30.2458f));
			this.tableLayoutPanel4.Size = new System.Drawing.Size(955, 645);
			this.tableLayoutPanel4.TabIndex = 268;
			this.tableLayoutPanel1.ColumnCount = 3;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 49.87795f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.12205f));
			this.tableLayoutPanel1.Controls.Add(this.panelEx2, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 3);
			this.tableLayoutPanel1.Controls.Add(this.dgv_groups, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.dgv_users, 2, 2);
			this.tableLayoutPanel1.Controls.Add(this.panelEx1, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel5, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(2, 39);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 4;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18.10324f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.097281f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60.79663f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.00284f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(951, 407);
			this.tableLayoutPanel1.TabIndex = 283;
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 7f);
			this.panelEx2.Location = new System.Drawing.Point(479, 78);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(470, 29);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.Color = System.Drawing.Color.Maroon;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx2.Style.BackgroundImageAlpha = 70;
			this.panelEx2.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.Font = new System.Drawing.Font("Tahoma", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 255;
			this.panelEx2.Style.UseMnemonic = false;
			this.panelEx2.TabIndex = 269;
			this.panelEx2.Text = "قائمة مجموعات المستخدمين";
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.panelEx1.Font = new System.Drawing.Font("Tahoma", 7f);
			this.panelEx1.Location = new System.Drawing.Point(2, 78);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(473, 29);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.Color = System.Drawing.Color.Maroon;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx1.Style.BackgroundImageAlpha = 70;
			this.panelEx1.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.Font = new System.Drawing.Font("Tahoma", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 255;
			this.panelEx1.Style.UseMnemonic = false;
			this.panelEx1.TabIndex = 269;
			this.panelEx1.Text = "قائمة المستخدمين المتواجدين ضمن المجموعات";
			this.panelEx3.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx3.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx3.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx3.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx3.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.panelEx3.Location = new System.Drawing.Point(2, 3);
			this.panelEx3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx3.Name = "panelEx3";
			this.panelEx3.Size = new System.Drawing.Size(951, 29);
			this.panelEx3.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx3.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx3.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx3.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx3.Style.BackgroundImageAlpha = 30;
			this.panelEx3.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx3.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx3.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx3.Style.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx3.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx3.Style.GradientAngle = 255;
			this.panelEx3.Style.UseMnemonic = false;
			this.panelEx3.TabIndex = 269;
			this.panelEx3.Text = "إدارة الصلاحيـــــــــــــــــات والمستخدمين";
			this.tableLayoutPanel5.ColumnCount = 2;
			this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel5.Controls.Add(this.txt_searsh, 0, 0);
			this.tableLayoutPanel5.Controls.Add(this.pictureBox1, 1, 0);
			this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel5.Location = new System.Drawing.Point(480, 3);
			this.tableLayoutPanel5.Name = "tableLayoutPanel5";
			this.tableLayoutPanel5.RowCount = 1;
			this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel5.Size = new System.Drawing.Size(468, 67);
			this.tableLayoutPanel5.TabIndex = 284;
			base.AcceptButton = this.btn_showR;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(1364, 651);
			base.Controls.Add(this.tableLayoutPanel2);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_permissions";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "ادارة الصلاحيات";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_permissions_FormClosing);
			base.Load += new System.EventHandler(frm_permissions_Load);
			base.Shown += new System.EventHandler(frm_permissions_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_groups).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dgv_users).EndInit();
			this.tableLayoutPanel3.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel4.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel5.ResumeLayout(false);
			this.tableLayoutPanel5.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
