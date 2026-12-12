using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using dataAcess.classes;

namespace dataAcess.forms
{
	public class frmAccounts : BaseForm
	{
		private string parentAccount;

		private string theType = "";

		private string hasAccouts = "0";

		private accountsTreeViewClass treeClass;

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private accountModel model;

		private string accountID = "0";

		private string AllQuery = "";

		private DataTable dtGridData = new DataTable();

		private bool isClicked;

		private IContainer components;

		private TableLayoutPanel tableLayoutPanel1;

		private Label label1;

		private Label label3;

		private Label label4;

		private Label label6;

		private PanelEx panelEx1;

		private ButtonX btnClose;

		private ButtonX buttonX5;

		private ButtonX btnDelete;

		private Label label10;

		private OpenFileDialog openFileDialog1;

		private DataGridViewX dgv;

		private ComboBoxEx cmbParentAccount;

		private TextBox txtAccountName;

		private ComboBoxEx cmbAccountType;

		private Label label11;

		private Label label12;

		private TextBox txtAccountNumber;

		private TextBox txtTradingName;

		private ComboBoxEx cmbReferences;

		private ComboBoxEx cmbBranch;

		private TextBox txtNote;

		private Label label7;

		private TextBox txtPhone;

		private ButtonX btnAdd;

		private ButtonX btnEdit;

		private ButtonX btnSearch;

		private ButtonX btnPrint;

		private ButtonX btnRefersh;

		private Label label8;

		private TreeView treeView1;

		private ImageList imageList1;

		private Line line1;

		public frmAccounts()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, referesh, dgv);
			Presentation.AccountDirectoryUpdates.Watch(this, () =>
			{
				isClicked = false;
				if (treeClass != null) Presentation.AccountDirectoryUpdates.RefreshTree(treeView1, treeClass.getTreeNode);
				var existing = dtGridData.AsEnumerable().FirstOrDefault(row => Convert.ToString(row["رقم"]) == accountID);
				bool followName = existing != null && txtAccountName.Text == Convert.ToString(existing["اسم الحساب"]);
				LoadAccountRecords();
				var selected = dtGridData.AsEnumerable().FirstOrDefault(row => Convert.ToString(row["رقم"]) == accountID);
				if (selected != null && followName) txtAccountName.Text = Convert.ToString(selected["اسم الحساب"]);
				if (existing != null && selected == null) clear();
			});
			layoutSettings.checkTableLay(this);
			InitializeForOpening(InitializeOpeningData);
		}

		private void InitializeOpeningData()
		{
			treeClass = new accountsTreeViewClass(ref treeView1);
			events.addFocus(cmbParentAccount);
			events.addFocus(cmbAccountType);
			events.addFocus(cmbReferences);
			events.addFocus(txtAccountName);
			events.addFocus(txtAccountNumber);
			events.addFocus(txtNote);
			events.addFocus(txtPhone);
			events.addFocus(txtTradingName);
			initalData();
		}

		private void initalData()
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("theText");
			dataTable.Columns.Add("theValue");
			dataTable.Rows.Add("فرعي", "فرعي");
			dataTable.Rows.Add("رئيسي", "رئيسي");
			cmbAccountType.DataSource = dataTable;
			cmbAccountType.DisplayMember = "theText";
			cmbAccountType.ValueMember = "theValue";
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("theText");
			dataTable2.Columns.Add("theValue");
			dataTable2.Rows.Add("الميزانية العمومية", "الميزانية العمومية");
			dataTable2.Rows.Add("حساب الأرباح والخسائر", "حساب الأرباح والخسائر");
			cmbReferences.DataSource = dataTable2;
			cmbReferences.DisplayMember = "theText";
			cmbReferences.ValueMember = "theValue";
			parentAccount = "";
		}

		private void refereshParentsAccount()
		{
			cmbParentAccount.DataSource = ReferenceData.Accounts("accountType='رئيسي' and accountNumber<>0");
			cmbParentAccount.DisplayMember = "accountName";
			cmbParentAccount.ValueMember = "accountNumber";
			cmbParentAccount.Text = parentAccount;
			if (treeClass != null)
			{
				treeClass.getTreeNode();
			}
			getAccountNumber();
		}

		private void buttonX4_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void panelEx1_MouseDown(object sender, MouseEventArgs e)
		{
			dragging = true;
			xOffset = Cursor.Position.X - base.Location.X;
			yOffset = Cursor.Position.Y - base.Location.Y;
		}

		private void panelEx1_MouseMove(object sender, MouseEventArgs e)
		{
			if (dragging)
			{
				base.Location = new Point(Cursor.Position.X - xOffset, Cursor.Position.Y - yOffset);
				Update();
			}
		}

		private void panelEx1_MouseUp(object sender, MouseEventArgs e)
		{
			dragging = false;
		}

		private void frmAccounts_Load(object sender, EventArgs e)
		{
			referesh();
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
		}

		private bool checkValues(bool isEdit = false)
		{
			if (isEdit)
			{
				if (accountID == "" || accountID == "0")
				{
					msg.errorMsg("يجب تحديد سجل بشكل صحيح");
					return false;
				}
				if (theType == "system")
				{
					msg.errorMsg("لايمكنك تعديل او حذف حساب تابع للنظام");
					return false;
				}
				if (hasAccouts != "0")
				{
					msg.errorMsg("لا يمكن تعديل حساب رئيسي يحتوي على حسابات فرعية");
					return false;
				}
			}
			if (!events.checkNumberTextbox(ref txtAccountNumber, "الحساب الأب بشكل صحيح"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbParentAccount, "الحساب الاب"))
			{
				return false;
			}
			if (!events.checkTextbox(ref txtAccountName, "اسم الحساب"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbAccountType, "نوع الحساب"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbReferences, "الحساب الختامي"))
			{
				return false;
			}
			if (!isEdit)
			{
				getAccountNumber();
			}
			model = new accountModel
			{
				accountName = txtAccountName.Text.Trim(),
				accountNumber = txtAccountNumber.Text.Trim(),
				accountType = cmbAccountType.SelectedValue.ToString(),
				fatherNumber = cmbParentAccount.SelectedValue.ToString(),
				note = txtNote.Text.Trim(),
				phone = txtPhone.Text.Trim(),
				AccountReference = cmbReferences.SelectedValue.ToString(),
				tradingName = txtTradingName.Text.Trim()
			};
			if (isEdit)
			{
				model.id = accountID;
			}
			return true;
		}

		private void referesh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			refereshParentsAccount();
			LoadAccountRecords();
			isClicked = false;
			clear();
		}

		private void LoadAccountRecords()
		{
			using (dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true))
				dtGridData = AccountVisibility.Filter(Requests.getData(accountModel.DirectoryQuery), "رقم");
			dgv.DataSource = dtGridData;
			if (dgv.Columns.Count > 1)
			{
				DataGridViewColumn dataGridViewColumn = dgv.Columns[1];
				int num = (dgv.Columns[2].Width = 250);
				dataGridViewColumn.Width = num;
				dgv.Columns["hasAccouts"].Visible = false;
			}
		}

		private void clear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			theType = "";
			accountID = "0";
			hasAccouts = "0";
			txtAccountName.Clear();
			txtAccountNumber.Clear();
			txtNote.Clear();
			txtPhone.Clear();
			txtTradingName.Clear();
			ButtonX buttonX = btnDelete;
			bool enabled = (btnEdit.Enabled = false);
			buttonX.Enabled = enabled;
			dataAcess.Presentation.NativeInputState.Focus(txtAccountName);
		}

		private void dgvSelection()
		{
			int rowIndex = dgv.CurrentCell.RowIndex;
			if (dgv.Rows.Count > 1 && rowIndex < dgv.Rows.Count - 1 && rowIndex >= 0)
			{
				accountID = dgv.Rows[rowIndex].Cells["رقم"].FormattedValue.ToString();
				cmbParentAccount.Text = dgv.Rows[rowIndex].Cells["الحساب الاب"].FormattedValue.ToString();
				txtAccountName.Text = dgv.Rows[rowIndex].Cells["اسم الحساب"].FormattedValue.ToString();
				txtTradingName.Text = dgv.Rows[rowIndex].Cells["الاسم التجاري"].FormattedValue.ToString();
				cmbAccountType.Text = dgv.Rows[rowIndex].Cells["نوع الحساب"].FormattedValue.ToString();
				txtAccountNumber.Text = dgv.Rows[rowIndex].Cells["رقم الحساب"].FormattedValue.ToString();
				cmbReferences.Text = dgv.Rows[rowIndex].Cells["الحساب الختامي"].FormattedValue.ToString();
				txtPhone.Text = dgv.Rows[rowIndex].Cells["التلفون"].FormattedValue.ToString();
				txtNote.Text = dgv.Rows[rowIndex].Cells["ملاحظات"].FormattedValue.ToString();
				theType = dgv.Rows[rowIndex].Cells["النوع"].FormattedValue.ToString();
				hasAccouts = dgv.Rows[rowIndex].Cells["hasAccouts"].FormattedValue.ToString();
				ButtonX buttonX = btnDelete;
				bool enabled = (btnEdit.Enabled = true);
				buttonX.Enabled = enabled;
			}
			else
			{
				clear();
			}
		}

		private void frmAccounts_Shown(object sender, EventArgs e)
		{
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			if (checkValues())
			{
				parentAccount = cmbParentAccount.Text;
				if (Requests.insertDataModel(model, "accountName"))
				{
					initialClass.AccountDirectorySaved(this);
					referesh();
				}
			}
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			if (checkValues(isEdit: true))
			{
				parentAccount = cmbParentAccount.Text;
				if (Requests.editAllDataModel(model, new string[1] { "id" }, new string[1] { accountID }, "accountName"))
				{
					initialClass.AccountDirectorySaved(this);
					referesh();
				}
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (accountID == "" || accountID == "0")
			{
				msg.errorMsg("يجب تحديد سجل لحذفه");
			}
			else if (theType == "system")
			{
				msg.errorMsg("لايمكنك تعديل او حذف حساب تابع للنظام");
			}
			else if (hasAccouts != "0")
			{
				msg.errorMsg("لا يمكن حذف حساب رئيسي يحتوي على حسابات فرعية");
			}
			else if (Requests.deleteWithParam(accountModel.tableName, new string[1] { "id" }, new string[1] { accountID }))
			{
				initialClass.AccountDirectorySaved(this);
				referesh();
			}
		}

		private void btnRefersh_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			initialClass.RefreshAccounts();
			parentAccount = "";
			referesh();
			for (int i = 0; i < dgv.Columns.Count; i++)
			{
				dgv.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
			}
		}

		private void dataGridViewX1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			checkSelect();
		}

		private void checkSelect()
		{
			if (!isClicked)
			{
				dgvSelection();
				isClicked = true;
			}
			if (dgv.Rows.Count > 1 && dgv.CurrentCell.RowIndex < dgv.Rows.Count - 1)
			{
				getSelectedRow(treeView1.Nodes, dgv.Rows[dgv.CurrentCell.RowIndex].Cells[0].FormattedValue.ToString());
			}
		}

		private void dgv_SelectionChanged(object sender, EventArgs e)
		{
			if (isClicked)
			{
				dgvSelection();
			}
		}

		private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
		{
		}

		private void getAccountNumber()
		{
			if (cmbParentAccount.SelectedIndex >= 0 && cmbParentAccount.Text.Trim() != "")
			{
				DataTable data = Requests.getData("select (select case when count(a.accountNumber)>0 then convert(varchar,Max(convert(decimal,a.accountNumber))+1) else case when len(f.accountNumber)>=3 then convert(varchar,f.accountNumber)+'01' else convert(varchar,f.accountNumber)+'1' end end from tblaccounts as a where a.fatherNumber=f.accountNumber)  from tblaccounts as f where f.accountNumber='" + cmbParentAccount.SelectedValue?.ToString() + "'");
				txtAccountNumber.Text = ((data.Rows.Count > 0) ? data.Rows[0][0].ToString() : "");
			}
			else
			{
				txtAccountNumber.Text = "";
			}
		}

		private void cmbParentAccount_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (dataAcess.Presentation.NativeInputState.Focused(cmbParentAccount))
			{
				getAccountNumber();
			}
		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true);
			new frmSearch(accountModel.DirectoryQuery.Replace("a.id as [رقم]", "convert(varchar,a.id) as [رقم]") + AccountVisibility.And("a.id"), ref dgv).Show();
		}

		private void cmbParentAccount_Leave(object sender, EventArgs e)
		{
			getAccountNumber();
		}

		private void getSelectedRow(TreeNodeCollection nodes, string accountID)
		{
			foreach (object node in nodes)
			{
				TreeNode treeNode = (TreeNode)node;
				if (treeNode.Tag != null)
				{
					if (treeNode.Tag.ToString() == accountID)
					{
						NodeExpand(treeNode);
						treeView1.SelectedNode = treeNode;
					}
					else
					{
						treeNode.Collapse();
					}
				}
				getSelectedRow(treeNode.Nodes, accountID);
			}
		}

		private void NodeExpand(TreeNode nodeExpand)
		{
			while (nodeExpand != null)
			{
				nodeExpand.Expand();
				nodeExpand = nodeExpand.Parent;
			}
		}

		private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
		{
		}

		private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
		{
			if (dgv.Rows.Count <= 1)
			{
				return;
			}
			if (!isClicked)
			{
				checkSelect();
			}
			TreeView treeView = (TreeView)sender;
			TreeNode nod = treeView.SelectedNode;
			if (nod.Tag != null && nod.ToString() != "")
			{
				int index = dtGridData.Rows.IndexOf((from DataRow row in dtGridData.Rows
					where row[0].ToString() == nod.Tag.ToString()
					select row).Last());
				dgv.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dgv.Rows[index].Cells[2]);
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dataAcess.forms.frmAccounts));
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgv = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.label1 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.buttonX5 = new DevComponents.DotNetBar.ButtonX();
			this.label10 = new System.Windows.Forms.Label();
			this.cmbParentAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txtAccountName = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.cmbAccountType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label11 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.txtAccountNumber = new System.Windows.Forms.TextBox();
			this.txtTradingName = new System.Windows.Forms.TextBox();
			this.cmbReferences = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txtNote = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.txtPhone = new System.Windows.Forms.TextBox();
			this.btnDelete = new DevComponents.DotNetBar.ButtonX();
			this.btnAdd = new DevComponents.DotNetBar.ButtonX();
			this.cmbBranch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label8 = new System.Windows.Forms.Label();
			this.btnEdit = new DevComponents.DotNetBar.ButtonX();
			this.btnSearch = new DevComponents.DotNetBar.ButtonX();
			this.btnPrint = new DevComponents.DotNetBar.ButtonX();
			this.btnRefersh = new DevComponents.DotNetBar.ButtonX();
			this.btnClose = new DevComponents.DotNetBar.ButtonX();
			this.treeView1 = new System.Windows.Forms.TreeView();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.line1 = new DevComponents.DotNetBar.Controls.Line();
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv).BeginInit();
			this.panelEx1.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.ColumnCount = 10;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv, 1, 9);
			this.tableLayoutPanel1.Controls.Add(this.label1, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.label3, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.label6, 5, 3);
			this.tableLayoutPanel1.Controls.Add(this.panelEx1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.label10, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbParentAccount, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.txtAccountName, 2, 2);
			this.tableLayoutPanel1.Controls.Add(this.label4, 5, 2);
			this.tableLayoutPanel1.Controls.Add(this.cmbAccountType, 2, 3);
			this.tableLayoutPanel1.Controls.Add(this.label11, 1, 7);
			this.tableLayoutPanel1.Controls.Add(this.label12, 5, 1);
			this.tableLayoutPanel1.Controls.Add(this.txtAccountNumber, 6, 1);
			this.tableLayoutPanel1.Controls.Add(this.txtTradingName, 6, 2);
			this.tableLayoutPanel1.Controls.Add(this.cmbReferences, 6, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtNote, 2, 7);
			this.tableLayoutPanel1.Controls.Add(this.label7, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.txtPhone, 2, 5);
			this.tableLayoutPanel1.Controls.Add(this.btnDelete, 3, 8);
			this.tableLayoutPanel1.Controls.Add(this.btnAdd, 2, 8);
			this.tableLayoutPanel1.Controls.Add(this.cmbBranch, 6, 5);
			this.tableLayoutPanel1.Controls.Add(this.label8, 5, 5);
			this.tableLayoutPanel1.Controls.Add(this.btnEdit, 4, 8);
			this.tableLayoutPanel1.Controls.Add(this.btnSearch, 5, 8);
			this.tableLayoutPanel1.Controls.Add(this.btnPrint, 6, 8);
			this.tableLayoutPanel1.Controls.Add(this.btnRefersh, 7, 8);
			this.tableLayoutPanel1.Controls.Add(this.btnClose, 8, 8);
			this.tableLayoutPanel1.Controls.Add(this.treeView1, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.line1, 9, 1);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.tableLayoutPanel1.RowCount = 10;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1217, 368);
			this.tableLayoutPanel1.TabIndex = 0;
			this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(tableLayoutPanel1_Paint);
			this.dgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
			this.dgv.BackgroundColor = System.Drawing.Color.White;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv.ColumnHeadersHeight = 29;
			this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.tableLayoutPanel1.SetColumnSpan(this.dgv, 9);
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv.Location = new System.Drawing.Point(3, 191);
			this.dgv.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgv.Name = "dgv";
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv.RowHeadersVisible = false;
			this.dgv.RowTemplate.ReadOnly = true;
			this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.dgv.Size = new System.Drawing.Size(842, 174);
			this.dgv.TabIndex = 15;
			this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridViewX1_CellClick);
			this.dgv.SelectionChanged += new System.EventHandler(dgv_SelectionChanged);
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label1.Location = new System.Drawing.Point(776, 63);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(69, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "اسم الحساب";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label3.Location = new System.Drawing.Point(776, 86);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(69, 23);
			this.label3.TabIndex = 0;
			this.label3.Text = "نوع الحساب";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label6.Location = new System.Drawing.Point(427, 86);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(97, 23);
			this.label6.TabIndex = 0;
			this.label6.Text = "الحساب الختامي";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx1, 10);
			this.panelEx1.Controls.Add(this.buttonX5);
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx1.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx1.Location = new System.Drawing.Point(0, 0);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(1217, 39);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 90;
			this.panelEx1.TabIndex = 1031;
			this.panelEx1.Text = "شاشة الحسابات";
			this.panelEx1.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseDown);
			this.panelEx1.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseMove);
			this.panelEx1.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseUp);
			this.buttonX5.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX5.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX5.Dock = System.Windows.Forms.DockStyle.Left;
			this.buttonX5.Image = (System.Drawing.Image)resources.GetObject("buttonX5.Image");
			this.buttonX5.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX5.ImageTextSpacing = 5;
			this.buttonX5.Location = new System.Drawing.Point(0, 0);
			this.buttonX5.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.buttonX5.Name = "buttonX5";
			this.buttonX5.Size = new System.Drawing.Size(36, 39);
			this.buttonX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX5.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX5.TabIndex = 3;
			this.buttonX5.Click += new System.EventHandler(buttonX4_Click);
			this.label10.AutoSize = true;
			this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label10.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new System.Drawing.Point(776, 39);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(69, 24);
			this.label10.TabIndex = 0;
			this.label10.Text = "الحساب الاب";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbParentAccount, 3);
			this.cmbParentAccount.DisplayMember = "Text";
			this.cmbParentAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbParentAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbParentAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbParentAccount.FormattingEnabled = true;
			this.cmbParentAccount.ItemHeight = 16;
			this.cmbParentAccount.Location = new System.Drawing.Point(527, 41);
			this.cmbParentAccount.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.cmbParentAccount.Name = "cmbParentAccount";
			this.cmbParentAccount.Size = new System.Drawing.Size(246, 22);
			this.cmbParentAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbParentAccount.TabIndex = 0;
			this.cmbParentAccount.SelectedIndexChanged += new System.EventHandler(cmbParentAccount_SelectedIndexChanged);
			this.cmbParentAccount.Leave += new System.EventHandler(cmbParentAccount_Leave);
			this.tableLayoutPanel1.SetColumnSpan(this.txtAccountName, 3);
			this.txtAccountName.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAccountName.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtAccountName.Location = new System.Drawing.Point(527, 64);
			this.txtAccountName.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txtAccountName.Name = "txtAccountName";
			this.txtAccountName.Size = new System.Drawing.Size(246, 22);
			this.txtAccountName.TabIndex = 1;
			this.txtAccountName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label4.Location = new System.Drawing.Point(427, 63);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(97, 23);
			this.label4.TabIndex = 0;
			this.label4.Text = "الاسم التجاري";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbAccountType, 3);
			this.cmbAccountType.DisplayMember = "Text";
			this.cmbAccountType.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbAccountType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbAccountType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbAccountType.FormattingEnabled = true;
			this.cmbAccountType.ItemHeight = 16;
			this.cmbAccountType.Location = new System.Drawing.Point(527, 87);
			this.cmbAccountType.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.cmbAccountType.Name = "cmbAccountType";
			this.cmbAccountType.Size = new System.Drawing.Size(246, 22);
			this.cmbAccountType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbAccountType.TabIndex = 3;
			this.label11.AutoSize = true;
			this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label11.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label11.Location = new System.Drawing.Point(776, 133);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(69, 23);
			this.label11.TabIndex = 0;
			this.label11.Text = "ملاحظات";
			this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label12.Location = new System.Drawing.Point(427, 39);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(97, 24);
			this.label12.TabIndex = 0;
			this.label12.Text = "رقم الحساب";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtAccountNumber, 3);
			this.txtAccountNumber.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAccountNumber.Enabled = false;
			this.txtAccountNumber.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtAccountNumber.Location = new System.Drawing.Point(147, 41);
			this.txtAccountNumber.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
			this.txtAccountNumber.Name = "txtAccountNumber";
			this.txtAccountNumber.Size = new System.Drawing.Size(277, 22);
			this.txtAccountNumber.TabIndex = 1;
			this.txtAccountNumber.TabStop = false;
			this.txtAccountNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.tableLayoutPanel1.SetColumnSpan(this.txtTradingName, 3);
			this.txtTradingName.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtTradingName.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtTradingName.Location = new System.Drawing.Point(147, 64);
			this.txtTradingName.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.txtTradingName.Name = "txtTradingName";
			this.txtTradingName.Size = new System.Drawing.Size(277, 22);
			this.txtTradingName.TabIndex = 2;
			this.txtTradingName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbReferences, 3);
			this.cmbReferences.DisplayMember = "Text";
			this.cmbReferences.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbReferences.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbReferences.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbReferences.FormattingEnabled = true;
			this.cmbReferences.ItemHeight = 16;
			this.cmbReferences.Location = new System.Drawing.Point(147, 87);
			this.cmbReferences.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.cmbReferences.Name = "cmbReferences";
			this.cmbReferences.Size = new System.Drawing.Size(277, 22);
			this.cmbReferences.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbReferences.TabIndex = 4;
			this.tableLayoutPanel1.SetColumnSpan(this.txtNote, 7);
			this.txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtNote.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtNote.Location = new System.Drawing.Point(147, 134);
			this.txtNote.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.txtNote.Name = "txtNote";
			this.txtNote.Size = new System.Drawing.Size(626, 22);
			this.txtNote.TabIndex = 7;
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label7.Location = new System.Drawing.Point(776, 109);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(69, 23);
			this.label7.TabIndex = 0;
			this.label7.Text = "رقم التلفون";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtPhone, 3);
			this.txtPhone.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPhone.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtPhone.Location = new System.Drawing.Point(527, 110);
			this.txtPhone.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txtPhone.Name = "txtPhone";
			this.txtPhone.Size = new System.Drawing.Size(246, 22);
			this.txtPhone.TabIndex = 5;
			this.txtPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.btnDelete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnDelete.Enabled = false;
			this.btnDelete.Image = (System.Drawing.Image)resources.GetObject("btnDelete.Image");
			this.btnDelete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnDelete.ImageTextSpacing = 5;
			this.btnDelete.Location = new System.Drawing.Point(619, 159);
			this.btnDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(76, 29);
			this.btnDelete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnDelete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnDelete.TabIndex = 9;
			this.btnDelete.Text = "حذف";
			this.btnDelete.Click += new System.EventHandler(btnDelete_Click);
			this.btnAdd.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnAdd.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnAdd.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnAdd.Image = (System.Drawing.Image)resources.GetObject("btnAdd.Image");
			this.btnAdd.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnAdd.ImageTextSpacing = 5;
			this.btnAdd.Location = new System.Drawing.Point(697, 159);
			this.btnAdd.Margin = new System.Windows.Forms.Padding(0, 3, 1, 3);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(76, 29);
			this.btnAdd.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnAdd.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnAdd.TabIndex = 8;
			this.btnAdd.Text = "اضافة";
			this.btnAdd.Click += new System.EventHandler(btnAdd_Click);
			this.tableLayoutPanel1.SetColumnSpan(this.cmbBranch, 3);
			this.cmbBranch.DisplayMember = "Text";
			this.cmbBranch.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbBranch.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbBranch.FormattingEnabled = true;
			this.cmbBranch.ItemHeight = 16;
			this.cmbBranch.Location = new System.Drawing.Point(147, 110);
			this.cmbBranch.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.cmbBranch.Enabled = false;
			this.cmbBranch.Name = "cmbBranch";
			this.cmbBranch.Size = new System.Drawing.Size(277, 22);
			this.cmbBranch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbBranch.TabIndex = 6;
			this.label8.AutoSize = true;
			this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label8.Location = new System.Drawing.Point(427, 109);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(97, 23);
			this.label8.TabIndex = 0;
			this.label8.Text = "الفرع";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnEdit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnEdit.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnEdit.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnEdit.Enabled = false;
			this.btnEdit.Image = (System.Drawing.Image)resources.GetObject("btnEdit.Image");
			this.btnEdit.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnEdit.ImageTextSpacing = 5;
			this.btnEdit.Location = new System.Drawing.Point(528, 159);
			this.btnEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnEdit.Name = "btnEdit";
			this.btnEdit.Size = new System.Drawing.Size(89, 29);
			this.btnEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnEdit.TabIndex = 10;
			this.btnEdit.Text = "تعديل";
			this.btnEdit.Click += new System.EventHandler(btnEdit_Click);
			this.btnSearch.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnSearch.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnSearch.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnSearch.Image = (System.Drawing.Image)resources.GetObject("btnSearch.Image");
			this.btnSearch.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnSearch.ImageTextSpacing = 5;
			this.btnSearch.Location = new System.Drawing.Point(425, 159);
			this.btnSearch.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(101, 29);
			this.btnSearch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnSearch.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnSearch.TabIndex = 11;
			this.btnSearch.Text = "بحث";
			this.btnSearch.Click += new System.EventHandler(btnSearch_Click);
			this.btnPrint.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPrint.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPrint.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPrint.Image = (System.Drawing.Image)resources.GetObject("btnPrint.Image");
			this.btnPrint.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPrint.ImageTextSpacing = 5;
			this.btnPrint.Location = new System.Drawing.Point(324, 159);
			this.btnPrint.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPrint.Name = "btnPrint";
			this.btnPrint.Size = new System.Drawing.Size(99, 29);
			this.btnPrint.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPrint.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPrint.TabIndex = 12;
			this.btnPrint.Text = "طباعة الكشف";
			this.btnRefersh.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnRefersh.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnRefersh.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnRefersh.Image = (System.Drawing.Image)resources.GetObject("btnRefersh.Image");
			this.btnRefersh.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnRefersh.ImageTextSpacing = 5;
			this.btnRefersh.Location = new System.Drawing.Point(246, 159);
			this.btnRefersh.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnRefersh.Name = "btnRefersh";
			this.btnRefersh.Size = new System.Drawing.Size(76, 29);
			this.btnRefersh.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnRefersh.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnRefersh.TabIndex = 13;
			this.btnRefersh.Text = "تحديث";
			this.btnRefersh.Click += new System.EventHandler(btnRefersh_Click);
			this.btnClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnClose.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnClose.Image = (System.Drawing.Image)resources.GetObject("btnClose.Image");
			this.btnClose.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnClose.ImageTextSpacing = 5;
			this.btnClose.Location = new System.Drawing.Point(147, 159);
			this.btnClose.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(97, 29);
			this.btnClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnClose.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnClose.TabIndex = 14;
			this.btnClose.Text = "خــــروج";
			this.btnClose.Click += new System.EventHandler(btnClose_Click);
			this.treeView1.BackColor = System.Drawing.Color.White;
			this.treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.treeView1.Font = new System.Drawing.Font("Tahoma", 9f);
			this.treeView1.FullRowSelect = true;
			this.treeView1.HideSelection = false;
			this.treeView1.HotTracking = true;
			this.treeView1.ImageIndex = 0;
			this.treeView1.ImageList = this.imageList1;
			this.treeView1.Indent = 19;
			this.treeView1.ItemHeight = 22;
			this.treeView1.Location = new System.Drawing.Point(848, 41);
			this.treeView1.Margin = new System.Windows.Forms.Padding(0, 2, 0, 1);
			this.treeView1.Name = "treeView1";
			this.treeView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.treeView1.RightToLeftLayout = true;
			this.tableLayoutPanel1.SetRowSpan(this.treeView1, 9);
			this.treeView1.SelectedImageIndex = 0;
			this.treeView1.Size = new System.Drawing.Size(369, 326);
			this.treeView1.TabIndex = 208;
			this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(treeView1_AfterSelect);
			this.treeView1.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(treeView1_NodeMouseClick);
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "floder.png");
			this.imageList1.Images.SetKeyName(1, "account.png");
			this.line1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.line1.LineAlignment = DevComponents.DotNetBar.eItemAlignment.Far;
			this.line1.Location = new System.Drawing.Point(1, 39);
			this.line1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
			this.line1.Name = "line1";
			this.tableLayoutPanel1.SetRowSpan(this.line1, 8);
			this.line1.Size = new System.Drawing.Size(143, 152);
			this.line1.TabIndex = 1032;
			this.line1.Text = "line1";
			this.line1.Thickness = 2;
			this.line1.VerticalLine = true;
			this.openFileDialog1.FileName = "openFileDialog1";
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1217, 368);
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmAccounts";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "شاشة العملات";
			base.Shown += new System.EventHandler(frmAccounts_Shown);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv).EndInit();
			this.panelEx1.ResumeLayout(false);
			ConfigureResponsiveColumns();
			base.ResumeLayout(false);
		}

		private void ConfigureResponsiveColumns()
		{
			tableLayoutPanel1.Tag = "PetroX.MenuFields";
			tableLayoutPanel1.ColumnStyles.Clear();
			foreach (float width in new[] { 25f, 8f, 29.5f / 3, 29.5f / 3, 29.5f / 3, 8f, 29.5f / 3, 29.5f / 3, 29.5f / 3 })
				tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0));
			var actions = new FlowLayoutPanel
			{
				Name = "accountActions", Dock = DockStyle.Top, AutoSize = true,
				AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true,
				FlowDirection = FlowDirection.RightToLeft, Margin = System.Windows.Forms.Padding.Empty, Padding = System.Windows.Forms.Padding.Empty
			};
			foreach (Control button in new Control[] { btnAdd, btnDelete, btnEdit, btnSearch, btnPrint, btnRefersh, btnClose })
			{
				tableLayoutPanel1.Controls.Remove(button);
				button.Dock = DockStyle.None;
				button.Anchor = AnchorStyles.Top | AnchorStyles.Left;
				actions.Controls.Add(button);
			}
			tableLayoutPanel1.Controls.Add(actions, 1, 8);
			tableLayoutPanel1.SetColumnSpan(actions, 8);
			line1.Visible = false;
			treeView1.MinimumSize = new Size(0, 150);
		}
	}
}
