using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_getContent : dataAcess.BaseForm
	{
		private DataTable dtvalues = new DataTable();

		private string result;

		private DataTable dt5s = new DataTable();

		private int row_index;

		private int row_index_dgv2;

		private int account_id;

		private IContainer components;

		private BalloonTip ballon;

		private DataGridView dgv_users;

		private TableLayoutPanel tableLayoutPanel2;

		private TableLayoutPanel tableLayoutPanel4;

		private TableLayoutPanel tableLayoutPanel1;

		private PanelEx panelEx3;

		private TableLayoutPanel tableLayoutPanel3;

		private Button button1;

		private Button btn_lock;

		private Button btn_showR;

		private TableLayoutPanel tableLayoutPanel5;

		private DataGridView dataGridView1;

		private TableLayoutPanel tableLayoutPanel6;

		private Button button2;

		private Button button3;

		private TextBox textBox1;

		private Button button4;

		private ImageList imageList1;

		public frm_getContent()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void frm_getContent_Load(object sender, EventArgs e)
		{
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

		private void button2_Click(object sender, EventArgs e)
		{
			try
			{
				if (dgv_users.Rows.Count > 1)
				{
					for (int i = 0; i < dgv_users.Rows.Count - 1; i++)
					{
						Program.dal.ExecuteCommandCustom(string.Concat("insert into tblpermissions (objectname,thevalues,valuearabic,objectarabic,thecode,images) values('", dgv_users.Rows[i].Cells[0].Value.ToString(), "','", dgv_users.Rows[i].Cells[1].Value.ToString(), "','", dgv_users.Rows[i].Cells[2].Value.ToString(), "','", dgv_users.Rows[i].Cells[3].Value.ToString(), "','", dgv_users.Rows[i].Cells[4].Value.ToString(), "','", dgv_users.Rows[i].Cells[5].Value, "')"));
					}
					MessageBox.Show("تمت العملية بنجاح");
				}
			}
			catch
			{
			}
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

		private void frm_getContent_Shown(object sender, EventArgs e)
		{
		}

		private void frm_getContent_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			List<string> formNames = getFormNames();
			for (int i = 0; i < formNames.Count; i++)
			{
				if (i != 4 && i != 39)
				{
					dt5s.Merge(getFormsItems(formNames[i].ToString()));
				}
			}
			dgv_users.DataSource = dt5s;
			MessageBox.Show("done");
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
			dgv_users.Rows.Remove(dgv_users.Rows[row_index]);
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

		private void dgv_groups_CellClick(object sender, DataGridViewCellEventArgs e)
		{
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

		private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
		{
		}

		private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
		{
		}

		private void dgv_users_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			row_index = e.RowIndex;
			if (e.Button == MouseButtons.Right)
			{
				dgv_users.Rows.Remove(dgv_users.Rows[e.RowIndex]);
			}
		}

		private void dgv_users_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		private void dgv_users_KeyDown(object sender, KeyEventArgs e)
		{
		}

		private void button2_Click_1(object sender, EventArgs e)
		{
			dataGridView1.DataSource = Requests.getData("select id,accountname from tblaccounts");
		}

		private void button3_Click(object sender, EventArgs e)
		{
			try
			{
				if (account_id > 0 && textBox1.Text != "")
				{
					result = Program.dal.ExecuteCommandCustom("update tblaccounts set id=" + textBox1.Text + " where id=" + account_id);
					if (result == "1") dataAcess.classes.initialClass.RefreshAccounts();
					dataGridView1.DataSource = Requests.getData("select id,accountname from tblaccounts");
				}
			}
			catch
			{
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			account_id = 0;
			if (e.RowIndex < dataGridView1.Rows.Count - 1)
			{
				row_index_dgv2 = e.RowIndex;
				account_id = Convert.ToInt16(dataGridView1.Rows[row_index_dgv2].Cells[0].Value.ToString());
				textBox1.Text = dataGridView1.Rows[row_index_dgv2].Cells[0].Value.ToString();
			}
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
				dataTable.Columns.Add();
				foreach (object item in form.Controls.OfType<MenuStrip>().ElementAt(0).Items)
				{
					ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)item;
					for (int num = 0; num < toolStripMenuItem.DropDownItems.Count; num++)
					{
						if (!toolStripMenuItem.DropDownItems[num].Text.Equals(""))
						{
							dataTable.Rows.Add(form.Name, toolStripMenuItem.DropDownItems[num].Name, toolStripMenuItem.DropDownItems[num].Text, form.Text, toolStripMenuItem.DropDownItems[num].GetType(), "");
						}
					}
				}
				IEnumerable<Control> enumerable = form.Controls.Cast<Control>();
				Type types = typeof(DateTimePicker);
				IEnumerable<Control> source = from c in enumerable.SelectMany((Control ctrl) => GetAll(ctrl, types)).Concat(enumerable)
					where c.GetType() == types
					select c;
				if (source.Count() > 0)
				{
					for (int num2 = 0; num2 < source.Count(); num2++)
					{
						string name = source.ElementAt(num2).Name;
						string text = source.ElementAt(num2).Text;
						string text2 = source.ElementAt(num2).GetType().ToString();
						if (name.Equals("dtp_date"))
						{
							dataTable.Rows.Add(form.Name, name, "استخدام تاريخ مختلف", form.Text, text2, "");
						}
					}
				}
			}
			catch
			{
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
				dataTable.Columns.Add();
				IEnumerable<MenuStrip> source = form.Controls.OfType<MenuStrip>();
				if (source.Count() > 0)
				{
					for (int num = 0; num < source.ElementAt(0).Items.Count; num++)
					{
						string name = source.ElementAt(0).Items[num].Name;
						string text = source.ElementAt(0).Items[num].Text;
						string text2 = source.ElementAt(0).Items[num].GetType().ToString();
						dataTable.Rows.Add(form.Name, name, text, form.Text, text2, "");
					}
				}
				IEnumerable<Control> enumerable = form.Controls.Cast<Control>();
				Type types2 = typeof(DateTimePicker);
				IEnumerable<Control> source2 = from c in enumerable.SelectMany((Control ctrl) => GetAll(ctrl, types2)).Concat(enumerable)
					where c.GetType() == types2
					select c;
				if (source2.Count() > 0)
				{
					for (int num2 = 0; num2 < source2.Count(); num2++)
					{
						string name2 = source2.ElementAt(num2).Name;
						string text3 = source2.ElementAt(num2).Text;
						string text4 = source2.ElementAt(num2).GetType().ToString();
						if (name2.Equals("dtp_date"))
						{
							dataTable.Rows.Add(form.Name, name2, "استخدام تاريخ مختلف", form.Text, text4, "");
						}
					}
				}
			}
			catch
			{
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
		}

		private void dgv_groups_SelectionChanged(object sender, EventArgs e)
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_getContent));
			this.dgv_users = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
			this.button1 = new System.Windows.Forms.Button();
			this.btn_lock = new System.Windows.Forms.Button();
			this.btn_showR = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.panelEx3 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			((System.ComponentModel.ISupportInitialize)this.dgv_users).BeginInit();
			this.tableLayoutPanel2.SuspendLayout();
			this.tableLayoutPanel4.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel3.SuspendLayout();
			this.tableLayoutPanel5.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			this.tableLayoutPanel6.SuspendLayout();
			base.SuspendLayout();
			dataGridViewCellStyle.NullValue = null;
			this.dgv_users.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_users.BackgroundColor = System.Drawing.Color.Azure;
			this.dgv_users.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.NullValue = null;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_users.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_users.ColumnHeadersHeight = 33;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_users.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_users.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_users.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
			this.dgv_users.EnableHeadersVisualStyles = false;
			this.dgv_users.Location = new System.Drawing.Point(3, 4);
			this.dgv_users.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_users.Name = "dgv_users";
			this.dgv_users.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_users.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_users.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_users.Size = new System.Drawing.Size(896, 483);
			this.dgv_users.TabIndex = 212;
			this.dgv_users.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgv_users_RowHeaderMouseClick);
			this.dgv_users.Paint += new System.Windows.Forms.PaintEventHandler(dgv_ExchangeDefferent_Paint);
			this.dgv_users.KeyDown += new System.Windows.Forms.KeyEventHandler(dgv_users_KeyDown);
			this.dgv_users.KeyPress += new System.Windows.Forms.KeyPressEventHandler(dgv_users_KeyPress);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.tableLayoutPanel2.ColumnCount = 1;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel4, 0, 0);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 1;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(1364, 651);
			this.tableLayoutPanel2.TabIndex = 267;
			this.tableLayoutPanel4.ColumnCount = 2;
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66.66666f));
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel1, 0, 1);
			this.tableLayoutPanel4.Controls.Add(this.panelEx3, 0, 0);
			this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel5, 1, 1);
			this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel4.Location = new System.Drawing.Point(2, 3);
			this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel4.Name = "tableLayoutPanel4";
			this.tableLayoutPanel4.RowCount = 2;
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.006042f));
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 91.99396f));
			this.tableLayoutPanel4.Size = new System.Drawing.Size(1360, 645);
			this.tableLayoutPanel4.TabIndex = 268;
			this.tableLayoutPanel4.Paint += new System.Windows.Forms.PaintEventHandler(tableLayoutPanel4_Paint);
			this.tableLayoutPanel1.ColumnCount = 3;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_users, 2, 0);
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 2, 1);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(456, 54);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 83.51246f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.48754f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(902, 588);
			this.tableLayoutPanel1.TabIndex = 283;
			this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(tableLayoutPanel1_Paint);
			this.tableLayoutPanel3.ColumnCount = 4;
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240f));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 196f));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16f));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16f));
			this.tableLayoutPanel3.Controls.Add(this.button1, 2, 0);
			this.tableLayoutPanel3.Controls.Add(this.btn_lock, 1, 0);
			this.tableLayoutPanel3.Controls.Add(this.btn_showR, 0, 0);
			this.tableLayoutPanel3.Controls.Add(this.button4, 3, 0);
			this.tableLayoutPanel3.Location = new System.Drawing.Point(144, 494);
			this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel3.Name = "tableLayoutPanel3";
			this.tableLayoutPanel3.RowCount = 1;
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel3.Size = new System.Drawing.Size(756, 44);
			this.tableLayoutPanel3.TabIndex = 283;
			this.button1.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Exit;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(199, 4);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(154, 36);
			this.button1.TabIndex = 553;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.btn_lock.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.btn_lock.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_lock.Image = Station_System.Properties.Resources.Save1;
			this.btn_lock.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_lock.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_lock.Location = new System.Drawing.Point(384, 4);
			this.btn_lock.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_lock.Name = "btn_lock";
			this.btn_lock.Size = new System.Drawing.Size(185, 36);
			this.btn_lock.TabIndex = 11;
			this.btn_lock.Text = "حذف";
			this.btn_lock.UseVisualStyleBackColor = true;
			this.btn_lock.Click += new System.EventHandler(btn_sendDef_Click);
			this.btn_showR.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.btn_showR.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_showR.Image = Station_System.Properties.Resources.Sync1;
			this.btn_showR.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_showR.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_showR.Location = new System.Drawing.Point(599, 4);
			this.btn_showR.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_showR.Name = "btn_showR";
			this.btn_showR.Size = new System.Drawing.Size(154, 36);
			this.btn_showR.TabIndex = 11;
			this.btn_showR.Text = "اضافة";
			this.btn_showR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_showR.UseVisualStyleBackColor = true;
			this.btn_showR.Click += new System.EventHandler(button2_Click);
			this.button4.Location = new System.Drawing.Point(12, 3);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(181, 38);
			this.button4.TabIndex = 554;
			this.button4.Text = "خروج";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click);
			this.panelEx3.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx3.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx3.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx3.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx3.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.panelEx3.Location = new System.Drawing.Point(456, 3);
			this.panelEx3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx3.Name = "panelEx3";
			this.panelEx3.Size = new System.Drawing.Size(902, 29);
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
			this.tableLayoutPanel5.ColumnCount = 1;
			this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel5.Controls.Add(this.dataGridView1, 0, 0);
			this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel6, 0, 1);
			this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel5.Location = new System.Drawing.Point(3, 54);
			this.tableLayoutPanel5.Name = "tableLayoutPanel5";
			this.tableLayoutPanel5.RowCount = 2;
			this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 91.75258f));
			this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.247422f));
			this.tableLayoutPanel5.Size = new System.Drawing.Size(448, 588);
			this.tableLayoutPanel5.TabIndex = 284;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dataGridView1.Location = new System.Drawing.Point(3, 3);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowTemplate.Height = 26;
			this.dataGridView1.Size = new System.Drawing.Size(442, 533);
			this.dataGridView1.TabIndex = 0;
			this.dataGridView1.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dataGridView1_RowHeaderMouseClick);
			this.tableLayoutPanel6.ColumnCount = 3;
			this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36.99187f));
			this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 63.00813f));
			this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 198f));
			this.tableLayoutPanel6.Controls.Add(this.button2, 0, 0);
			this.tableLayoutPanel6.Controls.Add(this.button3, 1, 0);
			this.tableLayoutPanel6.Controls.Add(this.textBox1, 2, 0);
			this.tableLayoutPanel6.Location = new System.Drawing.Point(7, 542);
			this.tableLayoutPanel6.Name = "tableLayoutPanel6";
			this.tableLayoutPanel6.RowCount = 1;
			this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37f));
			this.tableLayoutPanel6.Size = new System.Drawing.Size(438, 37);
			this.tableLayoutPanel6.TabIndex = 1;
			this.button2.Location = new System.Drawing.Point(360, 3);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(75, 23);
			this.button2.TabIndex = 0;
			this.button2.Text = "تحديث";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click_1);
			this.button3.Location = new System.Drawing.Point(272, 3);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(75, 23);
			this.button3.TabIndex = 1;
			this.button3.Text = "حفظ";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click);
			this.textBox1.Location = new System.Drawing.Point(96, 3);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(100, 24);
			this.textBox1.TabIndex = 2;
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
			base.AcceptButton = this.btn_showR;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.Azure;
			base.ClientSize = new System.Drawing.Size(1364, 651);
			base.Controls.Add(this.tableLayoutPanel2);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_getContent";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "ادارة الصلاحيات";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_getContent_FormClosing);
			base.Load += new System.EventHandler(frm_getContent_Load);
			base.Shown += new System.EventHandler(frm_getContent_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_users).EndInit();
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel4.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel3.ResumeLayout(false);
			this.tableLayoutPanel5.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			this.tableLayoutPanel6.ResumeLayout(false);
			this.tableLayoutPanel6.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
