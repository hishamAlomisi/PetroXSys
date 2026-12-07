using System;
using WinPadding = System.Windows.Forms.Padding;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using Station_System.BL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;
using dataAcess.Presentation;

namespace Station_System.PL
{
	public class frm_AccountingReport : dataAcess.BaseForm
	{
		private SqlDataAdapter DataAdapter;

		private cls_getAccounts bl = new cls_getAccounts();

		private string ss;

		private DataTable dt = new DataTable();

		private DataTable dtAccounts;

		private DataTable dtCurrency = new DataTable();

		private DataTable dtCurrency2 = new DataTable();

		private string entryID;

		private int columns;

		private Cls_Permissions per = new Cls_Permissions();

		private string users1;

		private string users = " ";

		private string users2 = " ";

		private cls_login bl1 = new cls_login();

		private string select_report = "";

		private string totales = "";

		private string noDetails = "";

		private string noDetails2 = "";

		private double daen;

		private double maden;

		private string ExchangePrice;

		private string firstSelect;

		private string AccountsException;

		private int counter;

		private DataTable dtSort = new DataTable();

		private string branchesT;

		private string branchesT2;

		private string testbranc;

		private string currency_select2;

		private string select_report2;

		private string totales2;

		private string hideEradat;

		private string date_type;

		private double totals;

		private string Conf;

		private string docs = "";

		private ToWord toWord;

		private string accountid;

		private string currency_select = "0";

		private DataTable ta = new DataTable();

		private string result;

		private string Confamount;

		private string Currencyid;

		private ReportDataSource rs = new ReportDataSource();

		private CultureInfo culturex = new CultureInfo("ar-EG");

		private string groupID;

		private string q2;

		private string q3;

		private string q1;

		private string branchesQuery;

		private string allBranchesAccounts;

		private string exAccounts;

		private string RPT;

		private object ob;

		private string serchValue = "";

		private DataTable dtRows = new DataTable();

		private string[] accos;

		private DataTable dts = new DataTable();

		private TreeNode tree;

		private string changeNotes = "case when docType like 'فاتورة%' then notes+':'+(select char(10)+CONVERT(varchar,abs(vew_StorageRpt.Reallyquintity))+' '+vew_StorageRpt.UnitName_Arabic+' '+vew_StorageRpt.ProductName_Arabic FROM vew_StorageRpt where BillID=docid FOR XML PATH('')) else notes end ";

		private IContainer components;

		private Button button5;

		private Button button4;

		private Button button1;

		private Button button3;

		private TextBoxX txt_from_acco_number;

		private Label label2;

		private BalloonTip ballon;

		private SuperTabControl superTabControl1;

		private SuperTabControlPanel superTabControlPanel1;

		private DateTimePicker dtp_selected;

		private Label label1;

		private Label label3;

		private Button button2;

		private Button button6;

		private Button button7;

		private Button button8;

		private SuperTabItem superTabItem1;

		private SuperTabControlPanel superTabControlPanel2;

		private SuperTabItem superTabItem2;

		private CheckBoxX chk_showMasrofat;

		private ComboBoxEx cmb_madenDain;

		private ComboBoxEx cmb_currency;

		private ComboBoxEx cmb_showAccountType;

		private ComboBoxEx cmb_AccountsType;

		private ComboBoxEx cmb_showType;

		private DateTimePicker dtp_selected2;

		private ComboBoxEx cmb_statue;

		private DateTimePicker dtp_OneSelected2;

		private ComboBoxEx cmb_OneShowType;

		private DateTimePicker dtp_OneSelected;

		private ComboBoxEx cmb_doc;

		private ComboBoxEx cmb_OneCurrency;

		private ListBox lb_accounts;

		private CheckBoxX chk_bydetails;
		private bool singleBalanceManuallyDisabled;

		private CheckBoxX cmb_NoPrevAmount;

		private Button btn_Confi;

		private Button btn_update;

		private TextBox cmb_accounts;

		private ContextMenuStrip themenu;

		private ToolStripMenuItem copy;

		private ToolStripMenuItem setcolor;

		private ToolStripSeparator toolStripSeparator1;

		private ToolStripMenuItem sum;

		private ToolStripSeparator toolStripSeparator2;

		private ToolStripMenuItem rowIndex;

		private ToolStripMenuItem colIndex;

		private GroupBox groupBox1;

		private GroupBox groupBox2;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		private CheckBoxX cmb_sorting;

		private TableLayoutPanel tableLayoutPanel1;

		private CheckBoxX chk_hideEradat;

		private ComboBoxEx cmb_branch;

		private Label label16;

		private ComboBoxEx cmb_branch2;

		private CheckBoxX chk_Brances;

		private DataGridViewX dgv_currency;

		private TreeView treeView1;

		private ImageList imageList1;

		private ToolStripSeparator toolStripSeparator3;

		private ToolStripMenuItem update;

		private ToolStripMenuItem exchangeMoney;

		private CheckBoxX chk_notes;

		public frm_AccountingReport()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		// Keep the statement controls and their handlers, but let their rows and
		// action strips measure themselves inside the available main-tab width.
		private void InitializeResponsiveLayout()
		{
			var all = StatementTable("statementAllFields", 4, 25f, 25f, 25f, 25f);
			all.RowCount = 4;
			all.Controls.Add(StatementField(label16, cmb_branch), 0, 0);
			var type = StatementField(label1, cmb_showAccountType);
			all.Controls.Add(type, 1, 0); all.SetColumnSpan(type, 2);
			all.Controls.Add(StatementField(label3, cmb_currency), 3, 0);
			all.Controls.Add(cmb_madenDain, 0, 1);
			all.Controls.Add(cmb_AccountsType, 1, 1);
			var allDates = StatementFlow("statementAllDates", cmb_showType, dtp_selected, dtp_selected2);
			all.Controls.Add(allDates, 2, 1); all.SetColumnSpan(allDates, 2);
			var allOptions = StatementFlow("statementAllOptions", chk_showMasrofat, chk_hideEradat, chk_Brances);
			all.Controls.Add(allOptions, 0, 2); all.SetColumnSpan(allOptions, 4);
			var allActions = StatementFlow("statementAllActions", button8, button6, button7, button2);
			all.Controls.Add(allActions, 0, 3); all.SetColumnSpan(allActions, 4);
			groupBox1.Controls.Clear(); groupBox1.Controls.Add(all);

			var single = StatementTable("statementSingleFields", 2, 32f, 68f);
			single.RowCount = 2;
			var account = StatementTable("statementAccountChoices", 1, 100f);
			account.RowCount = 3;
			account.Controls.Add(StatementField(label2, cmb_accounts), 0, 0);
			account.Controls.Add(txt_from_acco_number, 0, 1);
			account.Controls.Add(lb_accounts, 0, 2);
			lb_accounts.Dock = DockStyle.Top;
			lb_accounts.Height = 82;
			lb_accounts.MinimumSize = new Size(0, 82);
			var filters = StatementTable("statementSingleFilters", 3, 33.34f, 33.33f, 33.33f);
			filters.RowCount = 4;
			filters.Controls.Add(cmb_branch2, 0, 0);
			filters.Controls.Add(cmb_OneCurrency, 1, 0);
			filters.Controls.Add(cmb_doc, 2, 0);
			filters.Controls.Add(cmb_OneShowType, 0, 1);
			filters.Controls.Add(dtp_OneSelected, 1, 1);
			filters.Controls.Add(dtp_OneSelected2, 2, 1);
			var singleOptions = StatementFlow("statementSingleOptions", chk_bydetails, cmb_NoPrevAmount, chk_notes);
			filters.Controls.Add(singleOptions, 0, 2); filters.SetColumnSpan(singleOptions, 3);
			var matching = StatementFlow("statementMatchingAction", btn_Confi);
			filters.Controls.Add(matching, 0, 3); filters.SetColumnSpan(matching, 3);
			single.Controls.Add(account, 0, 0);
			single.Controls.Add(filters, 1, 0);
			var singleActions = StatementFlow("statementSingleActions", button1, button3, button4, btn_update, button5);
			single.Controls.Add(singleActions, 0, 1); single.SetColumnSpan(singleActions, 2);
			groupBox2.Controls.Clear(); groupBox2.Controls.Add(single);

			var editor = StatementTable("statementEditorBody", 2, 74f, 26f);
			editor.RowCount = 1;
			treeView1.Dock = DockStyle.Fill;
			treeView1.MinimumSize = new Size(0, 82);
			treeView1.Height = 82;
			editor.Controls.Add(superTabControl1, 0, 0);
			editor.Controls.Add(treeView1, 1, 0);
			superTabControl1.Dock = DockStyle.Top;
			superTabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			superTabControl1.Margin = WinPadding.Empty;
			superTabControl1.ControlBox.CloseBox.Visible = false;
			superTabControl1.ControlBox.MenuBox.Visible = false;
			var top = StatementTable("statementEditor", 1, 100f);
			top.RowCount = 4;
			top.Controls.Add(panelEx2, 0, 0);
			top.Controls.Add(cmb_statue, 0, 1);
			top.Controls.Add(editor, 0, 2);
			top.Controls.Add(StatementFlow("statementSortOptions", cmb_sorting), 0, 3);
			groupBox3.Controls.Clear(); groupBox3.Controls.Add(top);
			groupBox3.Dock = DockStyle.Top;
			groupBox3.AutoSize = true;
			groupBox3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			groupBox3.MinimumSize = Size.Empty;
			panelEx2.Text = "كشف حساب";
			panelEx2.Dock = DockStyle.Top;
			panelEx2.Height = 26;
			label1.Text = "نوع الكشف"; label2.Text = "الحساب";
			label3.Text = "العملة"; label16.Text = "الفرع";
			txt_from_acco_number.Multiline = false;
			foreach (DateTimePicker date in new[] { dtp_selected, dtp_selected2, dtp_OneSelected, dtp_OneSelected2 })
			{
				date.Format = DateTimePickerFormat.Short;
				date.Dock = DockStyle.Top;
				date.Width = 150;
			}
			tableLayoutPanel1.RowCount = 2;
			PetroXMenuLayout.Install(this, tableLayoutPanel1, dgv_currency, 1230);
			foreach (GroupBox group in new[] { groupBox1, groupBox2, groupBox3 })
			{
				group.Text = string.Empty;
				group.Padding = new WinPadding(2);
				group.Margin = WinPadding.Empty;
				group.Dock = DockStyle.Top;
				group.AutoSize = true;
				group.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			}
			groupBox1.SizeChanged += delegate { superTabControl1.PerformLayout(); };
			groupBox2.SizeChanged += delegate { superTabControl1.PerformLayout(); };
			PerformLayout();
		}

		private static TableLayoutPanel StatementTable(string name, int columns, params float[] percentages)
		{
			var table = new TableLayoutPanel { Name = name, ColumnCount = columns, Dock = DockStyle.Top,
				AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = WinPadding.Empty,
				Padding = WinPadding.Empty, RightToLeft = RightToLeft.Yes };
			foreach (float percentage in percentages) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, percentage));
			return table;
		}

		private static Control StatementField(Label label, Control input)
		{
			var table = StatementTable("statementField_" + input.Name, 2, 30f, 70f);
			label.AutoSize = true; label.TextAlign = ContentAlignment.MiddleRight;
			label.Dock = DockStyle.Fill; label.Margin = new WinPadding(2, 1, 2, 1);
			input.Dock = DockStyle.Top; input.Margin = new WinPadding(2, 1, 2, 1);
			table.Controls.Add(label, 0, 0); table.Controls.Add(input, 1, 0);
			return table;
		}

		private static FlowLayoutPanel StatementFlow(string name, params Control[] controls)
		{
			var flow = new StatementFlowPanel { Name = name, Dock = DockStyle.Top, AutoSize = true,
				AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true,
				FlowDirection = FlowDirection.RightToLeft, RightToLeft = RightToLeft.No,
				Margin = WinPadding.Empty, Padding = WinPadding.Empty };
			foreach (Control control in controls)
			{
				control.Dock = DockStyle.None; control.Anchor = AnchorStyles.Top | AnchorStyles.Right;
				control.Margin = new WinPadding(3, 1, 3, 1);
				flow.Controls.Add(control);
			}
			return flow;
		}

		private sealed class StatementFlowPanel : FlowLayoutPanel
		{
			public override Size GetPreferredSize(Size proposedSize)
			{
				Size preferred = base.GetPreferredSize(proposedSize);
				int bottom = Controls.Cast<Control>().Where(child => child.Visible)
					.Select(child => child.Bottom + child.Margin.Bottom).DefaultIfEmpty(0).Max();
				preferred.Height = Math.Max(preferred.Height, bottom + Padding.Bottom);
				return preferred;
			}
		}

		private sealed class AccountStatementTabs : SuperTabControl
		{
			private bool measuring;
			public override Size GetPreferredSize(Size proposedSize)
			{
				int width = Math.Max(1, proposedSize.Width > 0 ? proposedSize.Width : Width);
				int contentHeight = 0, stripHeight = Math.Max(24, (TabFont ?? Font ?? SystemFonts.DefaultFont).Height + 12);
				foreach (Control page in Controls)
				{
					if (!(page is SuperTabControlPanel)) continue;
					if (SelectedTab != null && page != SelectedTab.AttachedControl) continue;
					stripHeight = Math.Max(stripHeight, page.Top);
					foreach (Control editor in page.Controls)
						contentHeight = Math.Max(contentHeight, editor.GetPreferredSize(new Size(width, 0)).Height);
				}
				return new Size(width, Math.Max(1, stripHeight + contentHeight));
			}
			protected override void OnLayout(LayoutEventArgs e)
			{
				base.OnLayout(e);
				if (measuring || Controls.Count == 0) return;
				measuring = true;
				try { Height = GetPreferredSize(new Size(Width, 0)).Height; }
				finally { measuring = false; }
			}
		}

		private void btn_Confi_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (!btn_Confi.Text.Equals("مطابقة"))
			{
				result = Requests.setDataWithTransaction("delete from tblConforming where entryid='" + entryID + "' ");
				if (result.ToLower().Contains("ok"))
				{
					dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.White;
					btn_Confi.Text = "مطابقة";
				}
			}
			else
			{
				new frm_ConfNotesMessagebox().ShowDialog();
				if (Program.NotesDone != 0)
				{
					insert_Conf();
				}
			}
		}

		private void bunifuCheckbox1_OnChange(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			getReports();
			if (dgv_currency.Rows.Count > 1 && dgv_currency.Columns.Contains("المستند"))
			{
				btn_update.Enabled = true;
			}
			else
			{
				btn_update.Enabled = false;
			}
		}

		private void resizeColumns_test()
		{
			hid();
			if (dgv_currency.Columns.Count > 2)
			{
				if (dgv_currency.Columns.Contains("التاريخ"))
				{
					dgv_currency.Columns["التاريخ"].Width = 100;
				}
				if (dgv_currency.Columns.Contains("المستند"))
				{
					dgv_currency.Columns["المستند"].Width = 150;
					dgv_currency.Columns["المستند"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
				}
				if (dgv_currency.Columns.Contains("البيان"))
				{
					dgv_currency.Columns["البيان"].Width = 500;
					dgv_currency.Columns["البيان"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
				}
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			general();
			cmb_statue.Text = ss;
		}

		private void button3_Click_1(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (dgv_currency.Rows.Count > 1)
			{
				printSelectedONE(0);
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_currency.Rows.Count > 1 && cellCount > 0 && !dgv_currency.CurrentRow.Index.Equals(dgv_currency.Rows.Count - 1))
			{
				printSelectedONE(1);
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_currency.Rows.Count > 1)
			{
				printSelected(0);
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_currency.Rows.Count > 1 && cellCount > 0 && !dgv_currency.CurrentRow.Index.Equals(dgv_currency.Rows.Count - 1))
			{
				printSelected(1);
			}
		}

		public void Checked_Accounts()
		{
			users = "0";
			for (int i = 0; i < tree.Nodes.Count; i++)
			{
				if (tree.Nodes[i].Checked)
				{
					users = users + "," + tree.Nodes[i].Name.ToString();
					CheckAllChildNodes(tree.Nodes[i]);
				}
			}
		}

		private void button8_Click(object sender, EventArgs e)
		{
			firstSelect = "";
			getReport();
			hid();
		}

		private void button9_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				Program.dal.openDocuments(dgv_currency, dgv_currency.CurrentCell.RowIndex);
			}
		}

		private void checkBoxX1_CheckedChanged(object sender, EventArgs e)
		{
			CheckBoxX checkBoxX = (CheckBoxX)sender;
			if (checkBoxX.Checked)
			{
				checkBoxX.TextColor = Color.Black;
			}
			else if (!checkBoxX.Checked)
			{
				checkBoxX.TextColor = Color.DarkGray;
			}
		}

		private void chk_bydetails_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_bydetails.Checked)
			{
				chk_bydetails.TextColor = Color.Black;
			}
			else if (!chk_bydetails.Checked)
			{
				chk_bydetails.TextColor = Color.DarkGray;
			}
		}

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_DoubleClick(object sender, EventArgs e)
		{
			new frm_SearshAccount(cmb_accounts.Text, sender).ShowDialog();
		}

		private void cmb_accounts_Enter(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.Moccasin;
		}

		private void cmb_accounts_Enter_1(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.Moccasin;
			lb_accounts.BackColor = Color.Moccasin;
		}

		private void cmb_accounts_Enter_2(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_Enter_3(object sender, EventArgs e)
		{
			serchValue = cmb_accounts.Text.Trim();
			if (superTabItem2.IsSelected)
			{
				getUsers2();
				if (cmb_branch2.Enabled)
				{
					getAcclountsList();
				}
			}
			TextBox textBox = (TextBox)sender;
			textBox.BackColor = Color.Moccasin;
			textBox.SelectAll();
			lb_accounts.BackColor = Color.Moccasin;
			lb_accounts.SelectedItems.Clear();
			accountid = "0";
			cmb_accounts.Text = serchValue;
		}

		private void cmb_accounts_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				getReports();
			}
		}

		private void cmb_accounts_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		private void cmb_accounts_KeyDown_2(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Down)
			{
				if (lb_accounts.Items.Count == 0)
				{
					e.SuppressKeyPress = true;
					return;
				}
				if (e.KeyCode == Keys.Down)
				{
					SendKeys.Send("{Enter}");
				}
				dataAcess.Presentation.NativeInputState.Focus(lb_accounts);
				lb_accounts.SetSelected(0, value: true);
				if (lb_accounts.SelectedIndex > -1)
				{
					accountid = lb_accounts.SelectedValue.ToString();
				}
				else
				{
					accountid = "0";
				}
			}
		}

		private void cmb_accounts_Leave(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_Leave_1(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
			txt_from_acco_number.Text = lb_accounts.SelectedValue.ToString();
		}

		private void cmb_accounts_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_TextChanged_1(object sender, EventArgs e)
		{
			if (!dataAcess.Presentation.NativeInputState.Focused(cmb_accounts))
			{
				return;
			}
			try
			{
				DataTable dataTable = new DataTable();
				if (cmb_accounts.Text == "")
				{
					txt_from_acco_number.Text = "";
					dataTable = Requests.getData("select * from tblaccounts where accounttype<>'رئيسي' " + users2);
					lb_accounts.DataSource = dataTable;
					lb_accounts.DisplayMember = dataTable.Columns[2].ToString();
					lb_accounts.ValueMember = dataTable.Columns[0].ToString();
					lb_accounts.SelectedItems.Clear();
					accountid = "0";
				}
				else
				{
					dataTable = Requests.GetDataWithParameters("select * from tblaccounts where accountname like @name and accounttype<>'رئيسي' " + users2,
						new SqlParameter("@name", AccountTypingSearch.NameLikePattern(cmb_accounts.Text)));
					if (!dataTable.Columns.Contains("accountnumber")) return;
					txt_from_acco_number.Text = dataTable.Rows.Count == 0 ? string.Empty : dataTable.Rows[0]["accountnumber"].ToString();
					lb_accounts.DataSource = dataTable;
					lb_accounts.DisplayMember = dataTable.Columns[2].ToString();
					lb_accounts.ValueMember = dataTable.Columns[0].ToString();
					lb_accounts.SelectedItems.Clear();
					accountid = "0";
					if (dataTable.Rows.Count > 0) onestatue();
				}
			}
			catch
			{
			}
		}

		private void cmb_AccountsType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_AccountsType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			if (cmb_showAccountType.SelectedIndex == 2)
			{
				cmb_currency.DataSource = dtCurrency;
				cmb_currency.DisplayMember = "اسم العملة";
				cmb_currency.ValueMember = "id";
			}
			else
			{
				cmb_currency.DataSource = dtCurrency2;
				cmb_currency.DisplayMember = "اسم العملة";
				cmb_currency.ValueMember = "id";
			}
		}

		private void cmb_AccountsType_SelectedIndexChanged_2(object sender, EventArgs e)
		{
		}

		private void cmb_AccountsType_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmb_AccountsType_SelectedValueChanged_1(object sender, EventArgs e)
		{
			items();
		}

		private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (dataAcess.Presentation.NativeInputState.Focused(cmb_branch))
			{
				get_info(cmb_branch);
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

		private void gets(ComboBoxEx types)
		{
			try
			{
				getUsers(types);
				if (types.SelectedIndex == 1)
				{
					users = getBranchesAccounts();
				}
				dtRows = new DataTable();
				if (!(users != "") || !(users != " "))
				{
					dtRows = Requests.getData("select id from tblAccounts where accounttype<>'رئيسي'");
				}
				else
				{
					dtRows = Requests.getData("select value as [القيمة] from fn_split('" + users + "',',')");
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

		public void get_info(ComboBoxEx types)
		{
			try
			{
				gets(types);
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
						Name = dataTable.Rows[i]["id"].ToString()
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
				for (int j = 0; j < 4; j++)
				{
					tree.Nodes[j].Checked = true;
					CheckAllChildNodes(tree.Nodes[j], tree.Nodes[j].Checked);
				}
			}
			catch
			{
			}
		}

		private void CheckAllChildNodes(TreeNode treeNode)
		{
			foreach (object node in treeNode.Nodes)
			{
				TreeNode treeNode2 = (TreeNode)node;
				if (treeNode2.Checked)
				{
					users = users + "," + treeNode2.Name.ToString();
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

		private void addNode(TreeNode nod1, DataTable dt)
		{
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				TreeNode treeNode = new TreeNode(dt.Rows[i]["accountname"].ToString() + "(" + dt.Rows[i]["accountnumber"].ToString() + ")")
				{
					Name = dt.Rows[i]["id"].ToString()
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

		private void cmb_branch2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (dataAcess.Presentation.NativeInputState.Focused(cmb_branch2) && cmb_branch2.Enabled)
			{
				get_info(cmb_branch2);
			}
			getUsers2();
			if (cmb_branch2.Enabled)
			{
				getAcclountsList();
			}
		}

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_currency_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		private void cmb_currency_SelectedValueChanged(object sender, EventArgs e)
		{
			statue();
		}

		private void cmb_doc_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_madenDain_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_NoPrevAmount_CheckedChanged(object sender, EventArgs e)
		{
			if (cmb_NoPrevAmount.Checked)
			{
				cmb_NoPrevAmount.TextColor = Color.Black;
			}
			else if (!cmb_NoPrevAmount.Checked)
			{
				cmb_NoPrevAmount.TextColor = Color.DarkGray;
			}
		}

		private void cmb_OneCurrency_Leave(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.White;
		}

		private void SetSingleBalanceOptions()
		{
			bool details = cmb_OneCurrency.SelectedIndex > 0;
			chk_bydetails.Enabled = details;
			chk_bydetails.Checked = details && !singleBalanceManuallyDisabled;
			cmb_NoPrevAmount.Enabled = details && cmb_OneCurrency.SelectedIndex > 1;
			if (!cmb_NoPrevAmount.Enabled) cmb_NoPrevAmount.Checked = false;
		}

		private void cmb_OneCurrency_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				onestatue();
				if (cmb_OneCurrency.SelectedValue.ToString() != "0")
				{
					if (cmb_OneCurrency.SelectedIndex == 1)
					{
						cmb_OneShowType.Text = "خلال يوم";
						dtp_OneSelected2.Visible = false;
					}
					cmb_OneShowType.Enabled = true;
				}
				else
				{
					cmb_OneShowType.Enabled = false;
					cmb_OneShowType.Text = "حتى يوم";
					cmb_OneShowType.SelectedValue = "toDay";
				}
				SetSingleBalanceOptions();
			}
			catch
			{
			}
		}

		private void cmb_OneCurrency_SelectedValueChanged(object sender, EventArgs e)
		{
			onestatue();
		}

		private void cmb_OneShowType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_OneShowType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			if (cmb_OneShowType.SelectedValue.ToString() == "between")
			{
				dtp_OneSelected2.Visible = true;
				dtp_OneSelected.Format = DateTimePickerFormat.Custom;
				dtp_OneSelected.CustomFormat = "dd/MM/yyyy";
			}
			else if (cmb_OneShowType.SelectedValue.ToString() != "OneMounth")
			{
				dtp_OneSelected2.Visible = false;
				dtp_OneSelected.Format = DateTimePickerFormat.Custom;
				dtp_OneSelected.CustomFormat = "dd/MM/yyyy";
			}
			else
			{
				dtp_OneSelected.Format = DateTimePickerFormat.Custom;
				dtp_OneSelected.CustomFormat = " MM)MMM(yyyy";
			}
			onestatue();
		}

		private void cmb_OneShowType_SelectedValueChanged(object sender, EventArgs e)
		{
			if (cmb_OneShowType.SelectedValue.ToString() != "between")
			{
				dtp_selected2.Visible = false;
			}
			else
			{
				dtp_selected2.Visible = true;
			}
			onestatue();
		}

		private void cmb_show_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_showAccountType_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				firstSelect = "";
				getReport();
			}
		}

		private void cmb_showAccountType_SelectedValueChanged(object sender, EventArgs e)
		{
			statue();
			if (cmb_showAccountType.SelectedValue.ToString() == "AllAccounts" || cmb_showAccountType.SelectedValue.ToString() == "ByAllCurrencies")
			{
				chk_showMasrofat.Visible = true;
			}
			else
			{
				chk_showMasrofat.Visible = false;
			}
			if (cmb_showAccountType.SelectedValue.ToString() != "ByAllCurrencies")
			{
				cmb_currency.Enabled = true;
				cmb_madenDain.Enabled = true;
				return;
			}
			cmb_currency.SelectedIndex = 0;
			cmb_madenDain.SelectedIndex = 0;
			cmb_currency.Enabled = false;
			cmb_madenDain.Enabled = false;
		}

		private void cmb_showType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_showType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			if (cmb_showType.SelectedValue.ToString() == "between")
			{
				dtp_selected2.Visible = true;
				dtp_selected.Format = DateTimePickerFormat.Custom;
				dtp_selected.CustomFormat = "dd/MM/yyyy";
			}
			else if (cmb_showType.SelectedValue.ToString() != "OneMounth")
			{
				dtp_selected.Format = DateTimePickerFormat.Custom;
				dtp_selected.CustomFormat = "dd/MM/yyyy";
				dtp_selected2.Visible = false;
			}
			else
			{
				dtp_selected2.Visible = false;
				dtp_selected.Format = DateTimePickerFormat.Custom;
				dtp_selected.CustomFormat = " MM)MMM(yyyy";
			}
			statue();
		}

		private void cmb_showType_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmb_sorting_CheckedChanged(object sender, EventArgs e)
		{
			CheckBoxX checkBoxX = (CheckBoxX)sender;
			if (checkBoxX.Checked)
			{
				checkBoxX.TextColor = Color.Black;
			}
			else if (!checkBoxX.Checked)
			{
				checkBoxX.TextColor = Color.DarkGray;
			}
		}

		private void comboBoxEx1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
				if (!Conf.Equals("yes"))
				{
					btn_Confi.Enabled = false;
				}
				else if (cellCount <= 0)
				{
					btn_Confi.Enabled = false;
				}
				else if (!dgv_currency.CurrentRow.Cells[9].Value.Equals(""))
				{
					entryID = dgv_currency.CurrentRow.Cells[9].Value.ToString();
					Confamount = dgv_currency.CurrentRow.Cells[2].Value.ToString();
					Currencyid = dgv_currency.CurrentRow.Cells[10].Value.ToString();
					if (dgv_currency.CurrentRow.DefaultCellStyle.BackColor == Color.Moccasin)
					{
						btn_Confi.Text = "الغاء المطابقة";
					}
					else if (dgv_currency.CurrentRow.DefaultCellStyle.BackColor != Color.Red)
					{
						btn_Confi.Text = "مطابقة";
					}
					else
					{
						btn_Confi.Text = "الغاء المطابقة";
						dgv_currency.ClearSelection();
						MessageBox.Show("رصيد المطابقة لايساوي الرصيد\n تأكد من رصيد المطابقة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					btn_Confi.Enabled = true;
				}
				if (dgv_currency.Rows.Count > 1 && dgv_currency.Columns.Contains("المستند") && dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells["المستند"].FormattedValue != null && dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].Cells["المستند"].FormattedValue.ToString().Trim().Length > 2 && dgv_currency.CurrentCell.RowIndex < dgv_currency.Rows.Count - 1)
				{
					btn_update.Enabled = true;
				}
				else
				{
					btn_update.Enabled = false;
				}
			}
			catch
			{
			}
		}

		private void dgv_currency_ColumnSortModeChanged(object sender, DataGridViewColumnEventArgs e)
		{
		}

		private void dgv_currency_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Space && e.KeyCode != Keys.D)
			{
				if (e.KeyCode == Keys.S)
				{
					getsm();
				}
			}
			else if (dgv_currency.CurrentRow.DefaultCellStyle.BackColor == Color.Yellow)
			{
				dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.White;
			}
			else
			{
				dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.Yellow;
			}
		}

		private void dgv_currency_MouseClick(object sender, MouseEventArgs e)
		{
			try
			{
				Program.dal.SelectedRowID = -1;
				if (e.Button != MouseButtons.Right)
				{
					return;
				}
				columns = 77528;
				Program.dal.SelectedRowID = dgv_currency.CurrentCell.RowIndex;
				if ((dgv_currency.CurrentCell.ColumnIndex < 2 && dgv_currency.CurrentCell.ColumnIndex > -1) || dgv_currency.Columns[dgv_currency.CurrentCell.ColumnIndex].HeaderText.Contains("المقابل مدين") || dgv_currency.Columns[dgv_currency.CurrentCell.ColumnIndex].HeaderText.Contains("المقابل دائن"))
				{
					columns = dgv_currency.CurrentCell.ColumnIndex;
				}
				if (dgv_currency.GetCellCount(DataGridViewElementStates.Selected) > 0)
				{
					Program.dal.ContextMenu(dgv_currency, columns, e.X, e.Y);
				}
				if (Program.dal.SelectedRowID < 0 || dgv_currency.Rows[Program.dal.SelectedRowID].DefaultCellStyle.BackColor == Color.Moccasin || dgv_currency.Rows[Program.dal.SelectedRowID].DefaultCellStyle.BackColor == Color.Black || dgv_currency.Rows[Program.dal.SelectedRowID].DefaultCellStyle.BackColor == SystemColors.Control || dgv_currency.CurrentCell.RowIndex == dgv_currency.Rows.Count - 1 || (dgv_currency.Rows[Program.dal.SelectedRowID].Cells[0].FormattedValue.ToString().Trim() == string.Empty && dgv_currency.Rows[Program.dal.SelectedRowID].Cells[1].FormattedValue.ToString().Trim() == string.Empty) || dgv_currency.Columns[0].HeaderText != "مدين" || dgv_currency.Columns[1].HeaderText != "دائن")
				{
					Program.dal.exchangeMoney.Visible = false;
					Program.dal.update.Visible = false;
					Program.dal.toolStripSeparator3.Visible = false;
				}
				else if (superTabControl1.SelectedTabIndex == 0)
				{
					Program.dal.exchangeMoney.Visible = true;
					Program.dal.update.Visible = false;
					Program.dal.toolStripSeparator3.Visible = true;
					if (dgv_currency.Rows[Program.dal.SelectedRowID].Cells["العملة"].FormattedValue.ToString().Trim() == string.Empty)
					{
						Program.dal.toolStripSeparator3.Visible = false;
						Program.dal.exchangeMoney.Visible = false;
					}
					else if (dgv_currency.Rows[Program.dal.SelectedRowID].Cells["العملة"].FormattedValue.ToString().Trim().Contains("يمني"))
					{
						Program.dal.toolStripSeparator3.Visible = false;
						Program.dal.exchangeMoney.Visible = false;
					}
				}
				else if (superTabControl1.SelectedTabIndex == 1 && dgv_currency.Columns.Contains("المستند"))
				{
					Program.dal.toolStripSeparator3.Visible = true;
					Program.dal.exchangeMoney.Visible = false;
					Program.dal.update.Visible = true;
				}
				else
				{
					Program.dal.exchangeMoney.Visible = false;
					Program.dal.update.Visible = false;
					Program.dal.toolStripSeparator3.Visible = false;
				}
			}
			catch
			{
				Program.dal.exchangeMoney.Visible = false;
				Program.dal.update.Visible = false;
				Program.dal.toolStripSeparator3.Visible = false;
			}
		}

		private void dgv_currency_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
		{
		}

		private void dgv_currency_Sorted(object sender, EventArgs e)
		{
		}

		public void dgvColumnsResize()
		{
			try
			{
				dgv_currency.Columns[0].Width = 110;
				dgv_currency.Columns[1].Width = 110;
				dgv_currency.Columns[2].Width = 90;
				dgv_currency.Columns[3].Width = 200;
				dgv_currency.Columns[4].Width = 130;
				dgv_currency.Columns[5].Width = 130;
			}
			catch
			{
			}
		}

		public void Doc()
		{
			if (cmb_doc.SelectedValue.ToString().Equals("AllDocs"))
			{
				docs = "";
			}
			else
			{
				docs = "and docType like '%" + cmb_doc.SelectedValue.ToString().Trim() + "%'";
			}
		}

		private void dtp_OneSelected_ValueChanged(object sender, EventArgs e)
		{
			if (cmb_OneShowType.Text != "خلال شهر")
			{
				onestatue();
			}
			else if (lb_accounts.SelectedItems.Count <= 0)
			{
				ComboBoxEx comboBoxEx = cmb_statue;
				object[] array = new object[10] { "كشف حساب  غير محدد بـالـ", cmb_OneCurrency.Text, " ", cmb_OneShowType.Text, " (", null, null, null, null, null };
				array[5] = dtp_OneSelected.Value.Date.ToString("MMM", culturex);
				array[6] = ")";
				array[7] = dtp_OneSelected.Value.Date.Month;
				array[8] = " سنة ";
				array[9] = dtp_OneSelected.Value.Date.ToString("yyyy", culturex);
				comboBoxEx.Text = string.Concat(array);
			}
			else
			{
				ComboBoxEx comboBoxEx2 = cmb_statue;
				object[] array2 = new object[12]
				{
					"كشف حساب ",
					lb_accounts.GetItemText(lb_accounts.Items[lb_accounts.SelectedIndex]),
					" بـالـ",
					cmb_OneCurrency.Text,
					" ",
					cmb_OneShowType.Text,
					" (",
					null,
					null,
					null,
					null,
					null
				};
				array2[7] = dtp_OneSelected.Value.Date.ToString("MMM", culturex);
				array2[8] = ")";
				array2[9] = dtp_OneSelected.Value.Date.Month;
				array2[10] = " سنة ";
				array2[11] = dtp_OneSelected.Value.Date.ToString("yyyy", culturex);
				comboBoxEx2.Text = string.Concat(array2);
			}
		}

		private void dtp_OneSelected2_Enter(object sender, EventArgs e)
		{
			dtp_OneSelected2.Format = DateTimePickerFormat.Custom;
			dtp_OneSelected2.CustomFormat = "dd/MM/yyyy";
		}

		private void dtp_OneSelected2_ValueChanged(object sender, EventArgs e)
		{
			onestatue();
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
			if (cmb_showType.Text != "خلال شهر")
			{
				statue();
				return;
			}
			ComboBoxEx comboBoxEx = cmb_statue;
			object[] array = new object[11]
			{
				cmb_showAccountType.Text, " بـالـ", cmb_currency.Text, " ", cmb_showType.Text, " (", null, null, null, null,
				null
			};
			array[6] = dtp_selected.Value.Date.ToString("MMM", culturex);
			array[7] = ")";
			array[8] = dtp_selected.Value.Date.Month;
			array[9] = " سنة ";
			array[10] = dtp_selected.Value.Date.ToString("yyyy", culturex);
			comboBoxEx.Text = string.Concat(array);
		}

		private void dtp_selected2_Enter(object sender, EventArgs e)
		{
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
		}

		private void dtp_selected2_ValueChanged(object sender, EventArgs e)
		{
			statue();
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		private void frm_AccountingReport_Activated(object sender, EventArgs e)
		{
		}

		private void frm_AccountingReport_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_AccountingReport_Load(object sender, EventArgs e)
		{
			Conf = "no";
			applayPermissions.getFormPermission(this);
			get_info(cmb_branch);
		}

		private void frm_AccountingReport_Shown(object sender, EventArgs e)
		{
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			dtp_OneSelected2.Format = DateTimePickerFormat.Custom;
			dtp_OneSelected2.CustomFormat = "dd/MM/yyyy";
			dtp_OneSelected.Format = DateTimePickerFormat.Custom;
			dtp_OneSelected.CustomFormat = "dd/MM/yyyy";
			get_accounts2();
			get_accounts();
			Conf = "no";
			firstSelect = " accountid=99999 and ";
			getReport();
			hid();
			dgv_currency.ClearSelection();
			if (!clsSettings.userName.Contains("مدير النظام"))
			{
				cmb_branch.Text = clsSettings.userGroupName;
				cmb_branch.Enabled = false;
				cmb_branch2.Text = clsSettings.userGroupName;
				cmb_branch2.Enabled = false;
			}
			else
			{
				cmb_branch.Enabled = true;
				cmb_branch2.Enabled = true;
			}
			getUsers(cmb_branch);
			getUsers2();
			getsss();
			getbranchesQuery();
		}

		private void frm_sell_currencies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		public void general()
		{
			ss = "";
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select tblAccounts.id,tblAccounts.accountnumber ,accountname,fathernumber,accountreference from tblAccounts where tblAccounts.accountname like '%" + cmb_accounts.Text + "%'");
			if (!(dataTable2.Rows[0]["fathernumber"].ToString() == "0") || !(dataTable2.Rows[0]["accountreference"].ToString() == "حساب الأرباح والخسائر"))
			{
				ss = "";
				return;
			}
			ss = "vewMain.accountnumber in(" + dataTable2.Rows[0]["accountnumber"].ToString();
			dataTable = Requests.getData("select * from tblaccounts where fathernumber=" + dataTable2.Rows[0]["accountnumber"]);
			if (dataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					ss = ss + "," + dataTable.Rows[i]["accountnumber"].ToString();
					dataTable2 = Requests.getData("select * from tblaccounts where fathernumber=" + dataTable.Rows[i]["accountnumber"]);
					if (dataTable2.Rows.Count <= 0)
					{
						continue;
					}
					for (int j = 0; j < dataTable2.Rows.Count; j++)
					{
						ss = ss + "," + dataTable2.Rows[j]["accountnumber"].ToString();
						dataTable = Requests.getData("select * from tblaccounts where fathernumber=" + dataTable2.Rows[j]["accountnumber"]);
						if (dataTable.Rows.Count > 0)
						{
							for (int k = 0; k < dataTable.Rows.Count; k++)
							{
								ss = ss + "," + dataTable.Rows[k]["accountnumber"].ToString();
							}
						}
					}
				}
			}
			ss += ")";
		}

		public void get()
		{
			try
			{
				Conf = "no";
				if (cmb_OneCurrency.SelectedValue.ToString() == "10")
				{
					select_OneReports();
				}
				else if (cmb_OneCurrency.SelectedValue.ToString() == "0")
				{
					select_OneTotalReports();
				}
				else if (cmb_NoPrevAmount.Checked)
				{
					select_OneByCurrencyReports();
				}
				else if (cmb_NoPrevAmount.Checked || !(cmb_OneShowType.SelectedValue.ToString() != "toDay"))
				{
					select_OneByCurrencyReports();
				}
				else if (cmb_OneShowType.SelectedValue.ToString().Equals("oneday"))
				{
					NoPrevAmount_OneByCurrencyReports();
				}
				else
				{
					test();
					Conf = "yes";
				}
				dgv_currency.ClearSelection();
			}
			catch
			{
			}
		}

		public void get_accounts()
		{
			txt_from_acco_number.Text = "";
			dtCurrency = Requests.getData("select convert(varchar,id) as id,currencyName as [اسم العملة] from tblCurrencies");
			dtCurrency2.Columns.Add("id");
			dtCurrency2.Columns.Add("اسم العملة");
			dtCurrency2.Rows.Add();
			dtCurrency2.Rows[0]["id"] = 0;
			dtCurrency2.Rows[0]["اسم العملة"] = "<<كـافة العملات>>";
			dtCurrency2.Merge(dtCurrency);
			dtCurrency2.Rows.Add();
			dtCurrency2.Rows[dtCurrency2.Rows.Count - 1]["id"] = "77528";
			dtCurrency2.Rows[dtCurrency2.Rows.Count - 1]["اسم العملة"] = "كافة العملات النقدية فقط";
			dtCurrency2.Rows.Add();
			dtCurrency2.Rows[dtCurrency2.Rows.Count - 1]["id"] = "775289";
			dtCurrency2.Rows[dtCurrency2.Rows.Count - 1]["اسم العملة"] = "العملات الغير النقدية فقط";
			cmb_currency.DataSource = dtCurrency2;
			cmb_currency.DisplayMember = "اسم العملة";
			cmb_currency.ValueMember = "id";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "toDay";
			dataTable.Rows[0]["sho_diplay"] = "حتى يوم";
			dataTable.Rows.Add();
			dataTable.Rows[1]["sho_type"] = "OneDay";
			dataTable.Rows[1]["sho_diplay"] = "خلال يوم";
			dataTable.Rows.Add();
			dataTable.Rows[2]["sho_type"] = "between";
			dataTable.Rows[2]["sho_diplay"] = "خلال الفترة من";
			dataTable.Rows.Add();
			dataTable.Rows[3]["sho_type"] = "OneMounth";
			dataTable.Rows[3]["sho_diplay"] = "خلال شهر";
			dataTable.Rows.Add();
			dataTable.Rows[4]["sho_type"] = "Oneyear";
			dataTable.Rows[4]["sho_diplay"] = "خلال سنة ";
			cmb_showType.DataSource = dataTable;
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "All";
			dataTable2.Rows[0]["sho_diplay"] = "الدائنون والمدينون";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["sho_type"] = "Maden";
			dataTable2.Rows[1]["sho_diplay"] = "المدينون ";
			dataTable2.Rows.Add();
			dataTable2.Rows[2]["sho_type"] = "dain";
			dataTable2.Rows[2]["sho_diplay"] = "الدائنون  ";
			cmb_madenDain.DataSource = dataTable2;
			cmb_madenDain.DisplayMember = "sho_diplay";
			cmb_madenDain.ValueMember = "sho_type";
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("sho_type");
			dataTable3.Columns.Add("sho_diplay");
			dataTable3.Rows.Add();
			dataTable3.Rows[0]["sho_type"] = "AllAmount";
			dataTable3.Rows[0]["sho_diplay"] = "كافة الحسابات";
			dataTable3.Rows.Add();
			dataTable3.Rows[1]["sho_type"] = "movesAmount";
			dataTable3.Rows[1]["sho_diplay"] = "المتحركة ارصدتهم ";
			dataTable3.Rows.Add();
			dataTable3.Rows[2]["sho_type"] = "stoppedAmount";
			dataTable3.Rows[2]["sho_diplay"] = "الراكدة ارصدتهم  ";
			cmb_AccountsType.DataSource = dataTable3;
			cmb_AccountsType.DisplayMember = "sho_diplay";
			cmb_AccountsType.ValueMember = "sho_type";
			items();
			DataTable dataTable4 = new DataTable();
			dataTable4.Columns.Add("sho_type");
			dataTable4.Columns.Add("sho_diplay");
			dataTable4.Rows.Add();
			dataTable4.Rows[0]["sho_type"] = "AllAccounts";
			dataTable4.Rows[0]["sho_diplay"] = "كشف كافة الحسابات";
			dataTable4.Rows.Add();
			dataTable4.Rows[1]["sho_type"] = "TotalAmount";
			dataTable4.Rows[1]["sho_diplay"] = "كشف بإجمالي كافة العملات";
			dataTable4.Rows.Add();
			dataTable4.Rows[2]["sho_type"] = "AllbyOneCurrency";
			dataTable4.Rows[2]["sho_diplay"] = "كشف كافة الحسابات محول الى عملة واحده";
			dataTable4.Rows.Add();
			dataTable4.Rows[3]["sho_type"] = "ByAllCurrencies";
			dataTable4.Rows[3]["sho_diplay"] = "كشف كافة الحسابات باليمني والسعودي والدولار";
			cmb_showAccountType.DataSource = dataTable4;
			cmb_showAccountType.DisplayMember = "sho_diplay";
			cmb_showAccountType.ValueMember = "sho_type";
		}

		public void get_accounts2()
		{
			new DataTable();
			getAcclountsList();
			DataTable dataTable = new DataTable();
			dataTable = bl.get_currences("sp_get_currency", "null");
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("id");
			dataTable2.Columns.Add("اسم العملة");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["id"] = 0;
			dataTable2.Rows[0]["اسم العملة"] = "<<كـافة العملات إجمالي>>";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["id"] = 10;
			dataTable2.Rows[1]["اسم العملة"] = "<<كـافة العملات تفصيلي>>";
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				dataTable2.Rows.Add();
				dataTable2.Rows[i + 2]["id"] = dataTable.Rows[i]["id"].ToString();
				dataTable2.Rows[i + 2]["اسم العملة"] = dataTable.Rows[i]["اسم العملة"].ToString();
			}
			cmb_OneCurrency.DataSource = dataTable2;
			cmb_OneCurrency.DisplayMember = "اسم العملة";
			cmb_OneCurrency.ValueMember = "id";
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("sho_type");
			dataTable3.Columns.Add("sho_diplay");
			dataTable3.Rows.Add();
			dataTable3.Rows[0]["sho_type"] = "toDay";
			dataTable3.Rows[0]["sho_diplay"] = "حتى يوم";
			dataTable3.Rows.Add();
			dataTable3.Rows[1]["sho_type"] = "OneDay";
			dataTable3.Rows[1]["sho_diplay"] = "خلال يوم";
			dataTable3.Rows.Add();
			dataTable3.Rows[2]["sho_type"] = "between";
			dataTable3.Rows[2]["sho_diplay"] = "خلال الفترة من";
			dataTable3.Rows.Add();
			dataTable3.Rows[3]["sho_type"] = "OneMounth";
			dataTable3.Rows[3]["sho_diplay"] = "خلال شهر";
			dataTable3.Rows.Add();
			dataTable3.Rows[4]["sho_type"] = "Oneyear";
			dataTable3.Rows[4]["sho_diplay"] = "خلال سنة ";
			cmb_OneShowType.DataSource = dataTable3;
			cmb_OneShowType.DisplayMember = "sho_diplay";
			cmb_OneShowType.ValueMember = "sho_type";
			bl1.getBranches(cmb_branch);
			bl1.getBranches(cmb_branch2);
			bl1.getDocuments(cmb_doc);
		}

		public void get_OneShowType()
		{
			try
			{
				if (cmb_OneShowType.SelectedValue.ToString() == "toDay")
				{
					date_type = "thed<='" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "OneDay")
				{
					date_type = "thed='" + dtp_OneSelected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "between")
				{
					dtp_selected2.Visible = true;
					string[] array = new string[5] { "thed between '", null, null, null, null };
					array[1] = dtp_OneSelected.Value.Date.ToString("M/d/yyyy");
					array[2] = "' and '";
					array[3] = dtp_OneSelected2.Value.Date.ToString("M/d/yyyy");
					array[4] = "'";
					date_type = string.Concat(array);
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "OneMounth")
				{
					date_type = " month(thed)='" + dtp_OneSelected.Value.Date.Month + "'";
				}
				else if (cmb_OneShowType.SelectedValue.ToString() == "Oneyear")
				{
					date_type = "year(thed)='" + dtp_OneSelected.Value.Date.Year + "'";
				}
			}
			catch
			{
			}
		}

		public void get_selectAllAccountToOneCurrency()
		{
			try
			{
				if (cmb_currency.SelectedIndex >= 0)
				{
					ExchangePrice = "1";
					ExchangePrice = Requests.getData("select exchangeprice from tblcurrencies where id=" + cmb_currency.SelectedValue.ToString()).Rows[0][0].ToString();
				}
			}
			catch
			{
			}
		}

		public void get_selectCurrency()
		{
			try
			{
				if (cmb_currency.SelectedValue.ToString() != "0")
				{
					currency_select = "currencyid=" + cmb_currency.SelectedValue.ToString() + " and ";
				}
				else
				{
					currency_select = "";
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
				if (cmb_showType.SelectedValue.ToString() == "toDay")
				{
					date_type = " thed<='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "' ";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneDay")
				{
					date_type = " thed='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "' ";
				}
				else if (cmb_showType.SelectedValue.ToString() == "between")
				{
					dtp_selected2.Visible = true;
					string[] array = new string[5] { " thed between '", null, null, null, null };
					array[1] = dtp_selected.Value.Date.ToString("M/d/yyyy");
					array[2] = "' and '";
					array[3] = dtp_selected2.Value.Date.ToString("M/d/yyyy");
					array[4] = "' ";
					date_type = string.Concat(array);
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneMounth")
				{
					date_type = " month(thed)='" + dtp_selected.Value.Date.Month + "' ";
				}
				else if (cmb_showType.SelectedValue.ToString() == "Oneyear")
				{
					date_type = " year(thed)='" + dtp_selected.Value.Date.Year + "' ";
				}
			}
			catch
			{
			}
		}

		public void get_showType2()
		{
			try
			{
				if (cmb_showType.SelectedValue.ToString() == "toDay")
				{
					date_type = " thed<=''" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'' ";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneDay")
				{
					date_type = " thed=''" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'' ";
				}
				else if (cmb_showType.SelectedValue.ToString() == "between")
				{
					dtp_selected2.Visible = true;
					string[] array = new string[5] { " thed between ''", null, null, null, null };
					array[1] = dtp_selected.Value.Date.ToString("M/d/yyyy");
					array[2] = "'' and ''";
					array[3] = dtp_selected2.Value.Date.ToString("M/d/yyyy");
					array[4] = "'' ";
					date_type = string.Concat(array);
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneMounth")
				{
					date_type = " month(thed)=''" + dtp_selected.Value.Date.Month + "'' ";
				}
				else if (cmb_showType.SelectedValue.ToString() == "Oneyear")
				{
					date_type = " year(thed)=''" + dtp_selected.Value.Date.Year + "'' ";
				}
				if (!chk_hideEradat.Checked)
				{
					hideEradat = " ";
				}
				else
				{
					hideEradat = " and (vewMain.accountNumber not like''3%'' and vewMain.accountNumber not like''4%'') ";
				}
			}
			catch
			{
			}
		}

		public void getAcclountsList()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			dtAccounts = new DataTable();
			dtAccounts = Requests.getData("select * from tblaccounts where accounttype<>'رئيسي' " + users2);
			lb_accounts.DataSource = dtAccounts;
			lb_accounts.DisplayMember = "accountname";
			lb_accounts.ValueMember = "id";
			cmb_accounts.Text = "";
			txt_from_acco_number.Text = "";
		}

		private void getbranchesQuery()
		{
			users1 = " ";
			if (cmb_branch.Items.Count > 0)
			{
				users1 = "999778,888888";
				q2 = "";
				q1 = "";
				allBranchesAccounts = "77528883";
				groupID = cmb_branch.SelectedValue.ToString();
				q1 = "exec('declare @tabl table(value varchar(50),gropID varchar(50)) declare @tabl2 table(value varchar(50),gropID2 varchar(50))";
				for (int i = 1; i < cmb_branch.Items.Count; i++)
				{
					cmb_branch.SelectedIndex = i;
					users1 = "";
					users1 = bl1.getsList_OFAcc(cmb_branch.SelectedValue.ToString());
					groupID = cmb_branch.SelectedValue.ToString();
					allBranchesAccounts = allBranchesAccounts + "," + users1;
					q2 = q2 + "insert into @tabl2 select value,''" + cmb_branch.Text + "'' as gropID2 from fn_split(''" + users1 + "'', '','') ";
				}
				cmb_branch.SelectedIndex = 0;
				if (!cmb_branch.Enabled)
				{
					cmb_branch.Text = clsSettings.userGroupName;
				}
				q3 = "insert into @tabl select DISTINCT tt2.value,tt2.gropID2 from @tabl2 tt2 ";
				branchesQuery = q1 + q2 + q3;
			}
		}

		private void getOtherRpt()
		{
			if (chk_showMasrofat.Checked)
			{
				if (chk_showMasrofat.Checked)
				{
					select_report2 = "SELECT CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب دائـــن],tt.gropID as [اسم الحساب]                                                                                                                   FROM   vewMain,@tabl tt where vewMain.accountID=tt.value and " + currency_select2 + " GROUP BY tt.gropID";
					select_report2 = branchesQuery + select_report2 + "')";
				}
			}
			else
			{
				select_report2 = "SELECT CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب دائـــن],tt.gropID as [اسم الحساب]                                                                                                                   FROM   vewMain,@tabl tt where vewMain.accountID=tt.value and ref<>''حساب الأرباح والخسائر'' and " + currency_select2 + " GROUP BY tt.gropID";
				noDetails2 = "SELECT CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [اليمني دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [السعودي دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الدولار دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE '' '' END AS [الذهب دائـــن],fathername+''(''+tt.gropID+'')'' as [اسم الحساب]                                                                                                                  FROM    vewMain,@tabl tt where vewMain.accountID=tt.value and ref=''حساب الأرباح والخسائر'' and " + currency_select2 + " GROUP BY tt.gropID,fatherName";
				select_report2 = branchesQuery + select_report2 + "')";
				noDetails2 = branchesQuery + noDetails2 + "')";
			}
		}

		public void getReport()
		{
			try
			{
				Checked_Accounts();
				users = " and accountid in(" + users + ") ";
				CultureInfo cultureInfo = new CultureInfo("ar-EG");
				dtp_selected.Value.ToString("MMM yyyy", cultureInfo);
				statue();
				if (cmb_showType.SelectedValue.ToString().Equals("OneMounth"))
				{
					ComboBoxEx comboBoxEx = cmb_statue;
					object[] array = new object[11]
					{
						cmb_showAccountType.Text, " بـالـ", cmb_currency.Text, " ", cmb_showType.Text, " (", null, null, null, null,
						null
					};
					array[6] = dtp_selected.Value.Date.ToString("MMM", culturex);
					array[7] = ")";
					array[8] = dtp_selected.Value.Date.Month;
					array[9] = " سنة ";
					array[10] = dtp_selected.Value.Date.ToString("yyyy", culturex);
					comboBoxEx.Text = string.Concat(array);
				}
				else if (cmb_showType.SelectedValue.ToString().Equals("Oneyear"))
				{
					ComboBoxEx comboBoxEx2 = cmb_statue;
					object[] array2 = new object[7] { cmb_showAccountType.Text, " بـالـ", cmb_currency.Text, " ", cmb_showType.Text, " ", null };
					array2[6] = dtp_selected.Value.Year;
					comboBoxEx2.Text = string.Concat(array2);
				}
				if (!chk_hideEradat.Checked)
				{
					hideEradat = " ";
				}
				else
				{
					hideEradat = " and (vewMain.accountNumber not like'3%' and vewMain.accountNumber not like'4%') ";
				}
				setAccountsException();
				dgv_currency.DefaultCellStyle.BackColor = Color.White;
				if (cmb_showAccountType.SelectedValue.ToString() == "AllAccounts")
				{
					select_reports();
				}
				else if (cmb_showAccountType.SelectedValue.ToString() == "TotalAmount")
				{
					select_TotalReports();
				}
				else if (cmb_showAccountType.SelectedValue.ToString() == "AllbyOneCurrency")
				{
					select_AllbyOneCurrencyReports();
				}
				else if (cmb_showAccountType.SelectedValue.ToString() == "ByAllCurrencies")
				{
					select_ByAllCurrenciesReports();
				}
				dgv_currency.ClearSelection();
			}
			catch
			{
			}
		}

		public void getReports()
		{
			try
			{
				if (lb_accounts.SelectedIndex <= -1)
				{
					MessageBox.Show("يجب اختيار حساب", "كشف حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					Conf = "no";
					firstSelect = " accountid=99999 and";
					getReport();
					dgv_currency.ClearSelection();
					dataAcess.Presentation.NativeInputState.Focus(cmb_accounts);
				}
				else if (bl.checkAccountProtecedReport(lb_accounts))
				{
					CultureInfo cultureInfo = new CultureInfo("ar-EG");
					dtp_OneSelected.Value.Date.ToString("MMM yyyy", cultureInfo);
					onestatue();
					if (cmb_OneShowType.SelectedValue.ToString().Equals("OneMounth"))
					{
						ComboBoxEx comboBoxEx = cmb_statue;
						object[] array = new object[12]
						{
							"كشف حساب ",
							lb_accounts.GetItemText(lb_accounts.Items[lb_accounts.SelectedIndex]),
							" بـالـ",
							cmb_OneCurrency.Text,
							" ",
							cmb_OneShowType.Text,
							" (",
							null,
							null,
							null,
							null,
							null
						};
						array[7] = dtp_OneSelected.Value.Date.ToString("MMM", cultureInfo);
						array[8] = ")";
						array[9] = dtp_OneSelected.Value.Date.Month;
						array[10] = " سنة ";
						array[11] = dtp_OneSelected.Value.Date.ToString("yyyy", cultureInfo);
						comboBoxEx.Text = string.Concat(array);
					}
					else if (cmb_OneShowType.SelectedValue.ToString().Equals("Oneyear"))
					{
						ComboBoxEx comboBoxEx2 = cmb_statue;
						string[] array2 = new string[8]
						{
							"كشف حساب ",
							lb_accounts.GetItemText(lb_accounts.Items[lb_accounts.SelectedIndex]),
							" بـالـ",
							cmb_OneCurrency.Text,
							" ",
							cmb_OneShowType.Text,
							" ",
							null
						};
						array2[7] = dtp_OneSelected.Value.Year.ToString("D");
						comboBoxEx2.Text = string.Concat(array2);
					}
					get();
				}
				resizeColumns_test();
			}
			catch
			{
			}
		}

		public void getsm()
		{
			columns = 77528;
			if (((dgv_currency.CurrentCell.ColumnIndex < 2 && dgv_currency.CurrentCell.ColumnIndex > -1) || dgv_currency.Columns[dgv_currency.CurrentCell.ColumnIndex].HeaderText.Contains("المقابل مدين") || dgv_currency.Columns[dgv_currency.CurrentCell.ColumnIndex].HeaderText.Contains("المقابل دائن")) && dgv_currency.GetCellCount(DataGridViewElementStates.Selected) > 0)
			{
				columns = dgv_currency.CurrentCell.ColumnIndex;
				Program.dal.sumCells(columns, dgv_currency);
			}
		}

		private void getsss()
		{
			exAccounts = "77528883";
			for (int i = 2; i < cmb_branch.Items.Count; i++)
			{
				cmb_branch.SelectedIndex = i;
				exAccounts = exAccounts + "," + bl1.getsList_OFAcc(cmb_branch.SelectedValue.ToString());
			}
			cmb_branch.SelectedIndex = 0;
		}

		private void getUsers(ComboBoxEx typess)
		{
			users = " ";
			if (typess.SelectedIndex < 0)
			{
				users = " ";
			}
			else if (typess.Enabled)
			{
				if (typess.SelectedIndex == 0)
				{
					users = " ";
				}
				else
				{
					users = bl1.getsList_OFAccount(typess.SelectedValue.ToString(), "accountId");
				}
			}
			else if (cmb_branch.SelectedIndex > 0)
			{
				users = bl1.getsList_OFAccount(Program.groupUser_id.ToString(), "accountId");
			}
		}

		private void getUsers2()
		{
			Checked_Accounts();
			users2 = users;
			users2 = " and id in(" + users2 + ") ";
		}

		public void hid()
		{
			if (!Station_System.Properties.Settings.Default.Rpt_hide)
			{
				return;
			}
			for (int i = 0; i < dgv_currency.Columns.Count; i++)
			{
				if (dgv_currency.Columns[i].HeaderText == "المقابل مدين")
				{
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[i], false);
				}
				else if (dgv_currency.Columns[i].HeaderText == "المقابل دائن")
				{
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[i], false);
				}
			}
		}

		public void insert_Conf()
		{
			try
			{
				CultureInfo provider = new CultureInfo("en-US");
				double num = double.Parse(Confamount, provider);
				object[] array = new object[19]
				{
					"insert into tblConforming values('",
					entryID,
					"','",
					accountid,
					"','",
					num.ToString(),
					"','",
					Currencyid,
					"','",
					dgv_currency.CurrentRow.Cells[3].Value.ToString(),
					"' ,'",
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				array[11] = DateTime.Now.ToString("M/d/yyyy");
				array[12] = "','";
				array[13] = Program.Confi_notes;
				array[14] = "',";
				array[15] = clsSettings.userID;
				array[16] = ",'";
				array[17] = DateTime.Now.ToString();
				array[18] = "' )";
				result = Requests.setDataWithTransaction(string.Concat(array));
				if (result.ToLower().Contains("ok"))
				{
					Program.Confi_notes = "";
					Program.NotesDone = 0;
					dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.Moccasin;
					btn_Confi.Text = "الغاء المطابقة";
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void items()
		{
			try
			{
				if (cmb_AccountsType.SelectedValue.ToString() != "AllAmount")
				{
					cmb_showType.Text = "خلال يوم";
					cmb_showType.SelectedValue = "OneDay";
					cmb_showType.Enabled = false;
					cmb_showType.Enabled = true;
				}
				else
				{
					cmb_showType.Text = "حتى يوم";
					cmb_showType.SelectedValue = "ToDay";
					cmb_showType.Enabled = false;
				}
			}
			catch
			{
			}
		}

		private void lb_accounts_Click(object sender, EventArgs e)
		{
			try
			{
				if (lb_accounts.SelectedItems.Count <= 0)
				{
					accountid = "0";
					return;
				}
				cmb_accounts.Text = lb_accounts.GetItemText(lb_accounts.Items[lb_accounts.SelectedIndex]);
				accountid = lb_accounts.SelectedValue.ToString();
			}
			catch
			{
			}
		}

		private void lb_accounts_DoubleClick(object sender, EventArgs e)
		{
			ob = cmb_accounts;
			if (lb_accounts.SelectedIndex > -1)
			{
				new frm_SearshAccount(lb_accounts.GetItemText(lb_accounts.SelectedItem), ob).ShowDialog();
			}
		}

		private void lb_accounts_Enter(object sender, EventArgs e)
		{
			((ListBox)sender).BackColor = Color.Moccasin;
		}

		private void lb_accounts_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (lb_accounts.SelectedIndex > -1)
				{
					accountid = lb_accounts.SelectedValue.ToString();
					getReports();
					return;
				}
				MessageBox.Show("يجب اختيار حساب", "كشف حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				accountid = "0";
				dataAcess.Presentation.NativeInputState.Focus(cmb_accounts);
				dgv_currency.Rows.Clear();
				dgv_currency.Refresh();
			}
		}

		private void lb_accounts_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		private void lb_accounts_Leave(object sender, EventArgs e)
		{
			((ListBox)sender).BackColor = Color.White;
		}

		private void lb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void lb_accounts_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			try
			{
				if (lb_accounts.SelectedItems.Count > 0)
				{
					accountid = lb_accounts.SelectedValue.ToString();
				}
				if (!dtp_OneSelected2.Visible)
				{
					cmb_statue.Text = "كشف حساب " + lb_accounts.GetItemText(lb_accounts.Items[lb_accounts.SelectedIndex]) + " بـالـ" + cmb_OneCurrency.Text + " " + cmb_OneShowType.Text + " " + dtp_OneSelected.Text;
				}
				else
				{
					cmb_statue.Text = "كشف حساب " + lb_accounts.GetItemText(lb_accounts.Items[lb_accounts.SelectedIndex]) + " بـالـ" + cmb_OneCurrency.Text + " " + cmb_OneShowType.Text + " " + dtp_OneSelected.Text + " الى " + dtp_OneSelected2.Text;
				}
			}
			catch
			{
			}
		}

		private void lb_accounts_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		public void NoPrevAmount_OneByCurrencyReports()
		{
			try
			{
				totals = 0.0;
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				new DataTable();
				get_OneShowType();
				Doc();
				int num;
				if (cmb_OneShowType.SelectedValue.ToString() == "OneMounth")
				{
					object[] array = new object[9]
					{
						"select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as الرصيد,Case When sum(Amount)>0 then 'لــه' else ' عليه ' end as حالته,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'رصيـــــد سابــــق' as البيان from vewMain where  vewMain.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and month(thed)<'",
						null,
						null
					};
					array[7] = dtp_OneSelected.Value.Date.Month;
					array[8] = "' group by currency";
					DataAdapter = new SqlDataAdapter(string.Concat(array), dataAccessLayer.con);
					DataAdapter.Fill(dataTable);
					object[] array2 = new object[9]
					{
						"select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن  from vewMain where accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and  month(thed)<='",
						null,
						null
					};
					array2[7] = dtp_OneSelected.Value.Date.Month;
					array2[8] = "' order by thed,parentID,EntryID   ";
					totales = string.Concat(array2);
					object[] array3 = new object[9]
					{
						"select sum(amount) as amount,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where  vewMain.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and month(thed)<'",
						null,
						null
					};
					array3[7] = dtp_OneSelected.Value.Date.Month;
					array3[8] = "' group by currency";
					DataAdapter = new SqlDataAdapter(string.Concat(array3), dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					object[] array4 = new object[9]
					{
						"select amount ,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where  vewMain.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and month(thed)='",
						null,
						null
					};
					array4[7] = dtp_OneSelected.Value.Date.Month;
					array4[8] = "' order by thed,parentID,EntryID  ";
					DataAdapter = new SqlDataAdapter(string.Concat(array4), dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					num = ((dataTable.Rows.Count > 0) ? 1 : 0);
				}
				else if (cmb_OneShowType.SelectedValue.ToString() != "Oneyear")
				{
					string[] array5 = new string[9]
					{
						"select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as الرصيد,Case When sum(Amount)>0 then 'لــه' else ' عليه ' end as حالته,currency as العملة,'' as التاريخ,' ' as المستند,' ' as رقمه ,'رصيـــــد سابــــق' as البيان from vewMain where  vewMain.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and thed<'",
						null,
						null
					};
					array5[7] = dtp_OneSelected.Value.Date.ToString("M/d/yyyy");
					array5[8] = "'  group by currency";
					DataAdapter = new SqlDataAdapter(string.Concat(array5), dataAccessLayer.con);
					DataAdapter.Fill(dataTable);
					if (cmb_OneShowType.SelectedValue.ToString() != "between")
					{
						string[] array6 = new string[9]
						{
							"select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن  from vewMain where accountid=",
							accountid,
							" ",
							docs,
							" and currencyid=",
							cmb_OneCurrency.SelectedValue.ToString(),
							" and  thed<='",
							null,
							null
						};
						array6[7] = dtp_OneSelected.Value.Date.ToString("M/d/yyyy");
						array6[8] = "' order by thed,parentID,EntryID   ";
						totales = string.Concat(array6);
					}
					else
					{
						string[] array7 = new string[9]
						{
							"select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن  from vewMain where accountid=",
							accountid,
							" ",
							docs,
							" and currencyid=",
							cmb_OneCurrency.SelectedValue.ToString(),
							" and  thed<='",
							null,
							null
						};
						array7[7] = dtp_OneSelected2.Value.Date.ToString("M/d/yyyy");
						array7[8] = "' order by thed,parentID,EntryID   ";
						totales = string.Concat(array7);
					}
					string[] array8 = new string[9]
					{
						"select sum(amount)as amount ,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where  vewMain.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and thed<'",
						null,
						null
					};
					array8[7] = dtp_OneSelected.Value.Date.ToString("M/d/yyyy");
					array8[8] = "' group by currency";
					DataAdapter = new SqlDataAdapter(string.Concat(array8), dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					DataAdapter = new SqlDataAdapter("select amount as amount ,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where  vewMain.accountid=" + accountid + " " + docs + " and currencyid=" + cmb_OneCurrency.SelectedValue.ToString() + " and " + date_type + " order by thed,parentID,EntryID  ", dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					num = ((dataTable.Rows.Count > 0) ? 1 : 0);
				}
				else
				{
					object[] array9 = new object[9]
					{
						"select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as الرصيد,Case When sum(Amount)>0 then 'لــه' else ' عليه ' end as حالته,currency as العملة,'' as التاريخ,' ' as المستند,' ' as رقمه ,'رصيـــــد سابــــق' as البيان from vewMain where  vewMain.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and year(thed)<'",
						null,
						null
					};
					array9[7] = dtp_OneSelected.Value.Date.Year;
					array9[8] = "'  group by currency";
					DataAdapter = new SqlDataAdapter(string.Concat(array9), dataAccessLayer.con);
					DataAdapter.Fill(dataTable);
					object[] array10 = new object[9]
					{
						"select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن  from vewMain where accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and  year(thed)<='",
						null,
						null
					};
					array10[7] = dtp_OneSelected.Value.Date.Year;
					array10[8] = "'  order by thed,parentID,EntryID  ";
					totales = string.Concat(array10);
					object[] array11 = new object[9]
					{
						"select sum(amount) as amount ,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where  vewMain.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and year(thed)<'",
						null,
						null
					};
					array11[7] = dtp_OneSelected.Value.Date.Year;
					array11[8] = "' group by currency";
					DataAdapter = new SqlDataAdapter(string.Concat(array11), dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					object[] array12 = new object[9]
					{
						"select amount ,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from vewMain where  vewMain.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and year(thed)='",
						null,
						null
					};
					array12[7] = dtp_OneSelected.Value.Date.Year;
					array12[8] = "' order by thed,parentID,EntryID  ";
					DataAdapter = new SqlDataAdapter(string.Concat(array12), dataAccessLayer.con);
					DataAdapter.Fill(dataTable3);
					num = ((dataTable.Rows.Count > 0) ? 1 : 0);
				}
				string text = "select Case When Amount<0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as مدين,Case When Amount>0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as دائن,' 'as الرصيد,' 'as حالته,currency as العملة,convert(varchar(10),thed,111) as التاريخ,doctype as المستند,docid as رقمه ,notes as البيان from vewMain where  vewMain.accountid=" + accountid + " " + docs + " and currencyid=" + cmb_OneCurrency.SelectedValue.ToString() + " and " + date_type + " order by thed,parentID,EntryID  ";
				DataAdapter = new SqlDataAdapter(chk_notes.Checked ? text.Replace("notes", changeNotes) : text, dataAccessLayer.con);
				DataAdapter.Fill(dataTable);
				totals = 0.0;
				if (dataTable3.Rows.Count > 0)
				{
					for (int i = 0; i < dataTable3.Rows.Count; i++)
					{
						totals += Convert.ToDouble(dataTable3.Rows[i][0].ToString());
						if (totals > 0.0)
						{
							dataTable.Rows[i][2] = FormatNumber(totals);
							dataTable.Rows[i][3] = "له";
						}
						else if (totals >= 0.0)
						{
							dataTable.Rows[i][2] = "0";
							dataTable.Rows[i][3] = "صفر";
						}
						else
						{
							dataTable.Rows[i][2] = FormatNumber(-1.0 * totals);
							dataTable.Rows[i][3] = "عليه";
						}
						num++;
					}
				}
				dataTable2 = Requests.getData(totales);
				if (dataTable.Rows.Count > 0)
				{
					for (int j = 0; j < dataTable2.Rows.Count; j++)
					{
						maden += Convert.ToDouble(dataTable2.Rows[j][0].ToString());
						daen += Convert.ToDouble(dataTable2.Rows[j][1].ToString());
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][8] = "الاجمالــــــــــــــــــــي";
					if (totals < 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = FormatNumber(-1.0 * totals);
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "عليه";
					}
					else if (totals <= 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "0";
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "صفر";
					}
					else
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = FormatNumber(totals);
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "له";
					}
					dataTable.Rows[dataTable.Rows.Count - 1][4] = dataTable.Rows[0][4].ToString();
					dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(maden);
					dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen);
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][3] = dataTable.Rows[0][3].ToString();
					if (daen - maden > 0.0)
					{
						ToWord toWord = new ToWord(Convert.ToDecimal((daen - maden).ToString()), Program.dal.Currencys(cmb_OneCurrency.Text));
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصيد لكم " + toWord.ConvertToArabic();
						dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen - maden);
					}
					else if (daen - maden >= 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصــــــــــــــيد ";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
					}
					else
					{
						ToWord toWord2 = new ToWord(Convert.ToDecimal((-1.0 * (daen - maden)).ToString()), Program.dal.Currencys(cmb_OneCurrency.Text));
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصيد عليكم " + toWord2.ConvertToArabic();
						dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(-1.0 * (daen - maden));
						dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
					}
					dgv_currency.DataSource = null;
					dgv_currency.DataSource = dataTable;
					dgv_currency.Columns[0].Width = 100;
					dgv_currency.Columns[1].Width = 100;
					dgv_currency.Columns[2].Width = 100;
					dgv_currency.Columns[3].Width = 70;
					dgv_currency.Columns[4].Width = 70;
					dgv_currency.Columns[5].Width = 80;
					dgv_currency.Columns[6].Width = 70;
					dgv_currency.Columns[7].Width = 100;
					if (chk_bydetails.Checked)
					{
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[2], true);
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], true);
					}
					else if (!chk_bydetails.Checked)
					{
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[2], false);
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], false);
						dgv_currency.DefaultCellStyle.BackColor = Color.White;
					}
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = SystemColors.Control;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.Black;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Moccasin;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_currency.Columns[8].Width = 400;
				}
				else if (dataTable.Rows.Count == 0)
				{
					dataTable.Clear();
					dgv_currency.DataSource = dataTable;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message + " in NoPrevAmount_OneByCurrencyReports() function");
			}
		}

		public void onestatue()
		{
			try
			{
				if (!dtp_OneSelected2.Visible)
				{
					cmb_statue.Text = "كشف حساب " + lb_accounts.GetItemText(lb_accounts.Items[lb_accounts.SelectedIndex]) + " بـالـ" + cmb_OneCurrency.Text + " " + cmb_OneShowType.Text + " " + dtp_OneSelected.Text;
				}
				else
				{
					cmb_statue.Text = "كشف حساب " + lb_accounts.GetItemText(lb_accounts.Items[lb_accounts.SelectedIndex]) + " بـالـ" + cmb_OneCurrency.Text + " " + cmb_OneShowType.Text + " " + dtp_OneSelected.Text + " الى " + dtp_OneSelected2.Text;
				}
			}
			catch
			{
			}
		}

		public void printSelected(int type)
		{
			try
			{
				int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
				ListBox listBox = new ListBox();
				int num = 0;
				int num2;
				if (cellCount <= 0 || type <= 0)
				{
					num2 = dgv_currency.Rows.Count - 1;
				}
				else
				{
					for (int num3 = cellCount - 1; num3 >= 0; num3--)
					{
						for (int i = 0; i < listBox.Items.Count; i++)
						{
							if (listBox.Items[i].Equals(dgv_currency.SelectedCells[num3].RowIndex.ToString()))
							{
								num++;
							}
						}
						if (num <= 0)
						{
							listBox.Items.Add(dgv_currency.SelectedCells[num3].RowIndex.ToString());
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
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				if (cmb_showAccountType.SelectedValue.ToString() == "AllAccounts" || cmb_showAccountType.SelectedValue.ToString() == "TotalAmount")
				{
					for (int j = 0; j < num2; j++)
					{
						int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
						Cls_AccountReports cls_AccountReports = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index].Cells["مدين"].Value.ToString(),
							daen = dgv_currency.Rows[index].Cells["دائن"].Value.ToString(),
							currency = dgv_currency.Rows[index].Cells["العملة"].Value.ToString(),
							accountname = dgv_currency.Rows[index].Cells["اسم الحساب"].Value.ToString(),
							notes = dgv_currency.Rows[index].Cells["المقابل مدين"].Value.ToString(),
							date = dgv_currency.Rows[index].Cells["المقابل دائن"].Value.ToString(),
							username = clsSettings.userName
						};
						cls_AccountReports.time = DateTime.Now.ToString("T");
						cls_AccountReports.type = cmb_statue.Text;
						cls_AccountReports.ExchangeNameA = Program.dal.ExchangeNameA;
						cls_AccountReports.ExchangeNameE = Program.dal.ExchangeNameE;
						cls_AccountReports.AddressA = Program.dal.AddressA;
						cls_AccountReports.AddressE = Program.dal.AddressE;
						cls_AccountReports.Tell = Program.dal.Tell;
						list.Add(cls_AccountReports);
					}
					if (cmb_showAccountType.SelectedValue.ToString() != "TotalAmount")
					{
						RPT = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllAccountReport.rdlc";
					}
					else
					{
						RPT = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AccountReportByTotal.rdlc";
					}
				}
				else if (cmb_showAccountType.SelectedValue.ToString() == "AllbyOneCurrency")
				{
					for (int k = 0; k < num2; k++)
					{
						int index2 = ((cellCount <= 0 || type <= 0) ? k : Convert.ToInt32(listBox.Items[k]));
						Cls_AccountReports cls_AccountReports2 = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index2].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[index2].Cells[1].Value.ToString(),
							currency = "يمني",
							accountname = dgv_currency.Rows[index2].Cells[2].Value.ToString(),
							notes = dgv_currency.Rows[index2].Cells[0].Value.ToString(),
							date = dgv_currency.Rows[index2].Cells[1].Value.ToString(),
							username = clsSettings.userName
						};
						cls_AccountReports2.time = DateTime.Now.ToString("dd/MM/yyyy");
						cls_AccountReports2.type = cmb_statue.Text;
						cls_AccountReports2.ExchangeNameA = Program.dal.ExchangeNameA;
						cls_AccountReports2.ExchangeNameE = Program.dal.ExchangeNameE;
						cls_AccountReports2.AddressA = Program.dal.AddressA;
						cls_AccountReports2.AddressE = Program.dal.AddressE;
						cls_AccountReports2.Tell = Program.dal.Tell;
						list.Add(cls_AccountReports2);
					}
					RPT = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllAccountReport.rdlc";
				}
				else if (cmb_showAccountType.SelectedValue.ToString() == "ByAllCurrencies")
				{
					for (int l = 0; l < num2; l++)
					{
						int index3 = ((cellCount <= 0 || type <= 0) ? l : Convert.ToInt32(listBox.Items[l]));
						Cls_AccountReports cls_AccountReports3 = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index3].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[index3].Cells[1].Value.ToString(),
							total = dgv_currency.Rows[index3].Cells[2].Value.ToString(),
							statue = dgv_currency.Rows[index3].Cells[3].Value.ToString(),
							currency = dgv_currency.Rows[index3].Cells[4].Value.ToString(),
							notes = dgv_currency.Rows[index3].Cells[5].Value.ToString(),
							accountname = dgv_currency.Rows[index3].Cells[6].Value.ToString(),
							username = clsSettings.userName
						};
						cls_AccountReports3.time = DateTime.Now.ToString("dd/MM/yyyy");
						cls_AccountReports3.type = cmb_statue.Text;
						cls_AccountReports3.ExchangeNameA = Program.dal.ExchangeNameA;
						cls_AccountReports3.ExchangeNameE = Program.dal.ExchangeNameE;
						cls_AccountReports3.AddressA = Program.dal.AddressA;
						cls_AccountReports3.AddressE = Program.dal.AddressE;
						cls_AccountReports3.Tell = Program.dal.Tell;
						list.Add(cls_AccountReports3);
					}
					RPT = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllAccountByAllCurrencyReport.rdlc";
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				if (!Station_System.Properties.Settings.Default.showDoc)
				{
					new Cls_print().PrintWithoutShow(RPT, rs);
					return;
				}
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = RPT;
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void printSelectedONE(int type)
		{
			try
			{
				int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
				ListBox listBox = new ListBox();
				int num = 0;
				int num2;
				if (cellCount <= 0 || type <= 0)
				{
					num2 = dgv_currency.Rows.Count - 1;
				}
				else
				{
					for (int num3 = cellCount - 1; num3 >= 0; num3--)
					{
						for (int i = 0; i < listBox.Items.Count; i++)
						{
							if (listBox.Items[i].Equals(dgv_currency.SelectedCells[num3].RowIndex.ToString()))
							{
								num++;
							}
						}
						if (num <= 0)
						{
							listBox.Items.Add(dgv_currency.SelectedCells[num3].RowIndex.ToString());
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
				if (cmb_OneCurrency.SelectedValue.ToString() == "10")
				{
					for (int j = 0; j < num2; j++)
					{
						int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
						Cls_AccountReports cls_AccountReports = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[index].Cells[1].Value.ToString(),
							currency = dgv_currency.Rows[index].Cells[2].Value.ToString(),
							notes = dgv_currency.Rows[index].Cells[6].Value.ToString(),
							accountname = dgv_currency.Rows[index].Cells[4].Value.ToString(),
							date = dgv_currency.Rows[index].Cells[3].Value.ToString(),
							username = clsSettings.userName
						};
						cls_AccountReports.time = DateTime.Now.ToString("dd/MM/yyyy");
						cls_AccountReports.type = cmb_statue.Text;
						cls_AccountReports.ExchangeNameA = Program.dal.ExchangeNameA;
						cls_AccountReports.ExchangeNameE = Program.dal.ExchangeNameE;
						cls_AccountReports.AddressA = Program.dal.AddressA;
						cls_AccountReports.AddressE = Program.dal.AddressE;
						cls_AccountReports.Tell = Program.dal.Tell;
						list.Add(cls_AccountReports);
					}
				}
				else if (cmb_OneCurrency.SelectedValue.ToString() != "0")
				{
					for (int k = 0; k < num2; k++)
					{
						int index2 = ((cellCount <= 0 || type <= 0) ? k : Convert.ToInt32(listBox.Items[k]));
						Cls_AccountReports cls_AccountReports2 = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index2].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[index2].Cells[1].Value.ToString(),
							total = dgv_currency.Rows[index2].Cells[2].Value.ToString(),
							statue = dgv_currency.Rows[index2].Cells[3].Value.ToString(),
							currency = dgv_currency.Rows[index2].Cells[4].Value.ToString(),
							notes = dgv_currency.Rows[index2].Cells[8].Value.ToString(),
							accountname = dgv_currency.Rows[index2].Cells[6].Value.ToString(),
							date = dgv_currency.Rows[index2].Cells[5].Value.ToString(),
							username = clsSettings.userName
						};
						cls_AccountReports2.time = DateTime.Now.ToString("dd/MM/yyyy");
						cls_AccountReports2.type = cmb_statue.Text;
						cls_AccountReports2.ExchangeNameA = Program.dal.ExchangeNameA;
						cls_AccountReports2.ExchangeNameE = Program.dal.ExchangeNameE;
						cls_AccountReports2.AddressA = Program.dal.AddressA;
						cls_AccountReports2.AddressE = Program.dal.AddressE;
						cls_AccountReports2.Tell = Program.dal.Tell;
						list.Add(cls_AccountReports2);
					}
				}
				else
				{
					for (int l = 0; l < num2; l++)
					{
						int index3 = ((cellCount <= 0 || type <= 0) ? l : Convert.ToInt32(listBox.Items[l]));
						Cls_AccountReports cls_AccountReports3 = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[index3].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[index3].Cells[1].Value.ToString(),
							currency = dgv_currency.Rows[index3].Cells[2].Value.ToString(),
							accountname = dgv_currency.Rows[index3].Cells[3].Value.ToString(),
							notes = dgv_currency.Rows[index3].Cells[4].Value.ToString(),
							date = dgv_currency.Rows[index3].Cells[5].Value.ToString(),
							username = clsSettings.userName
						};
						cls_AccountReports3.time = DateTime.Now.ToString("dd/MM/yyyy");
						cls_AccountReports3.type = cmb_statue.Text;
						cls_AccountReports3.ExchangeNameA = Program.dal.ExchangeNameA;
						cls_AccountReports3.ExchangeNameE = Program.dal.ExchangeNameE;
						cls_AccountReports3.AddressA = Program.dal.AddressA;
						cls_AccountReports3.AddressE = Program.dal.AddressE;
						cls_AccountReports3.Tell = Program.dal.Tell;
						list.Add(cls_AccountReports3);
					}
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				if (chk_bydetails.Checked)
				{
					RPT = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AccountReport.rdlc";
				}
				else if (cmb_OneCurrency.SelectedValue.ToString() != "0")
				{
					RPT = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AccountReportNotDetails.rdlc";
				}
				else
				{
					RPT = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AccountReportByTotal.rdlc";
				}
				if (!Station_System.Properties.Settings.Default.showDoc)
				{
					new Cls_print().PrintWithoutShow(RPT, rs);
					return;
				}
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = RPT;
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void select_AllbyOneCurrencyReports()
		{
			totales = "";
			daen = 0.0;
			maden = 0.0;
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			new DataTable();
			get_showType();
			ExchangePrice = "1";
			get_selectAllAccountToOneCurrency();
			select_report = "";
			tajmeea();
			testbranc = date_type + hideEradat + users + branchesT2;
			date_type = date_type + hideEradat + users + branchesT;
			currency_select2 = currency_select + AccountsException + firstSelect + testbranc;
			currency_select2 = currency_select2.Replace("'", "''");
			if (cmb_madenDain.SelectedValue.ToString() == "All")
			{
				select_report = "select   Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else ' ' end as [المقابل مدين],Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else ' ' end as [المقابل دائن],accountname as [اسم الحساب] from vewMain where  " + AccountsException + date_type + "  group by accountname";
				totales = "select   Case When sum(MCAmount)<0 then abs(sum(MCAmount))  else 0 end as مدين,Case When sum(MCAmount)>0 then abs(sum(MCAmount))  else 0 end as دائن from vewMain where " + AccountsException + date_type + " group by accountname ";
				select_report2 = "select   Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل مدين],Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل دائن],tt.gropID as [اسم الحساب] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "  group by tt.gropID";
				totales2 = "select   Case When sum(MCAmount)<0 then abs(sum(MCAmount))  else 0 end as مدين,Case When sum(MCAmount)>0 then abs(sum(MCAmount))  else 0 end as دائن from vewMain,@tabl tt where vewMain.accountID=tt.value and " + currency_select2 + " group by tt.gropID ";
			}
			else if (cmb_madenDain.SelectedValue.ToString() == "Maden")
			{
				select_report = "select  Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else ' ' end as [المقابل مدين],' 'as [المقابل دائن],accountname as [اسم الحساب] from vewMain where " + AccountsException + date_type + "  group by accountname";
				totales = "select   Case When sum(MCAmount)<0 then abs(sum(MCAmount))  else 0 end as مدين,0 as دائن from vewMain where  " + AccountsException + date_type + " group by accountname ";
				select_report2 = "select  Case When sum(MCAmount)<0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل مدين],'' ''as [المقابل دائن],tt.gropID as [اسم الحساب] from vewMain,@tabl tt where vewMain.accountID=tt.value and " + currency_select2 + "  group by tt.gropID";
				totales2 = "select   Case When sum(MCAmount)<0 then abs(sum(MCAmount))  else 0 end as مدين,0 as دائن from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + " group by tt.gropID ";
			}
			else if (cmb_madenDain.SelectedValue.ToString() == "dain")
			{
				select_report = "select  ' ' as [المقابل مدين],Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else ' ' end as [المقابل دائن],accountname as [اسم الحساب] from vewMain where  " + AccountsException + date_type + "  group by accountname";
				totales = "select  0 as مدين,Case When sum(MCAmount)>0 then abs(sum(MCAmount))  else 0 end as دائن from vewMain where  " + AccountsException + date_type + "  group by accountname";
				select_report2 = "select  '' '' as [المقابل مدين],Case When sum(MCAmount)>0 then CONVERT(varchar(64), (CAST(Round(abs(sum(MCAmount)/" + ExchangePrice + " ),2) AS decimal(38,18))))  else '' '' end as [المقابل دائن],tt.gropID as [اسم الحساب] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "  group by tt.gropID";
				totales2 = "select  0 as مدين,Case When sum(MCAmount)>0 then abs(sum(MCAmount))  else 0 end as دائن from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "  group by tt.gropID";
			}
			select_report2 = branchesQuery + select_report2 + "')";
			totales2 = branchesQuery + totales2 + "')";
			dataTable = Requests.getData(select_report);
			dataTable2 = Requests.getData(totales);
			if (chk_Brances.Checked)
			{
				dataTable.Merge(Requests.getData(select_report2));
				dataTable2.Merge(Requests.getData(totales2));
			}
			dtSort = new DataTable();
			if (dataTable.Rows.Count <= 0)
			{
				if (dataTable.Rows.Count == 0)
				{
					dataTable.Clear();
					dgv_currency.DataSource = dataTable;
				}
				return;
			}
			for (int i = 0; i < dataTable.Columns.Count; i++)
			{
				if (dataTable.Columns[i].ColumnName.Equals("المقابل مدين") || dataTable.Columns[i].ColumnName.Equals("المقابل دائن"))
				{
					dtSort.Columns.Add(dataTable.Columns[i].ColumnName, totals.GetType());
				}
				else
				{
					dtSort.Columns.Add(dataTable.Columns[i].ColumnName, dataTable.Columns[i].DataType);
				}
			}
			int num = dataTable.Rows.Count;
			for (int j = 0; j < num; j++)
			{
				if (dataTable.Rows[j][0].Equals(" ") && dataTable.Rows[j][1].Equals(" "))
				{
					dataTable.Rows.Remove(dataTable.Rows[j]);
					num--;
					j--;
				}
				else if (dataTable.Rows[j][0].Equals("0") || dataTable.Rows[j][1].Equals("0"))
				{
					dataTable.Rows.Remove(dataTable.Rows[j]);
					num--;
					j--;
				}
			}
			CultureInfo provider = new CultureInfo("en-US");
			for (int k = 0; k < dataTable.Rows.Count; k++)
			{
				if (!dataTable.Rows[k][0].Equals(" "))
				{
					maden += double.Parse(dataTable.Rows[k][0].ToString(), provider);
				}
				if (!dataTable.Rows[k][1].Equals(" "))
				{
					daen += double.Parse(dataTable.Rows[k][1].ToString(), provider);
				}
			}
			dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
			dataTable.Rows[dataTable.Rows.Count - 1][2] = "الاجمالـــــــــي";
			dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(maden);
			dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen);
			dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
			if (daen - maden > 0.0)
			{
				dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصــــــــــــــيد لكم";
				dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
				dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen - maden);
			}
			else if (daen - maden >= 0.0)
			{
				dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصــــــــــــــيد";
				dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
				dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
			}
			else
			{
				dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصــــــــــــــيد عليكم";
				dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(-1.0 * (daen - maden));
				dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
			}
			dgv_currency.DataSource = null;
			if (!cmb_sorting.Checked)
			{
				dgv_currency.DataSource = dataTable;
			}
			else
			{
				for (int l = 0; l < dataTable.Rows.Count; l++)
				{
					dataAcess.Presentation.GridSummaryRows.CopyFlag(dataTable.Rows[l],dtSort.Rows.Add());
					if (dataTable.Rows[l][0].ToString() != " ")
					{
						totals = double.Parse(dataTable.Rows[l][0].ToString(), provider);
						dtSort.Rows[l][0] = totals;
					}
					if (dataTable.Rows[l][1].ToString() != " ")
					{
						totals = double.Parse(dataTable.Rows[l][1].ToString(), provider);
						dtSort.Rows[l][1] = totals;
					}
					dtSort.Rows[l][2] = dataTable.Rows[l][2];
				}
				dgv_currency.DataSource = dtSort;
			}
			dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgv_currency.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dgv_currency.Columns[0].Width = 130;
			dgv_currency.Columns[1].Width = 130;
			dgv_currency.Columns[2].Width = 200;
			dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = SystemColors.Control;
			dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.Black;
			dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Moccasin;
			dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
			dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
		}

		public void select_ByAllCurrenciesReports()
		{
			try
			{
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				get_showType();
				get_selectCurrency();
				tajmeea();
				testbranc = date_type + hideEradat + users + branchesT2;
				date_type = date_type + hideEradat + users + branchesT;
				currency_select2 = currency_select + AccountsException + firstSelect + testbranc;
				currency_select2 = currency_select2.Replace("'", "''");
				if (chk_Brances.Checked)
				{
					getOtherRpt();
				}
				if (!chk_showMasrofat.Checked)
				{
					select_report = "SELECT CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [اليمني مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [اليمني دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [السعودي مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [السعودي دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الدولار مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الدولار دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الذهب مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الذهب دائـــن], accountname AS [اسم الحساب]                                                                                                                   FROM    vewMain where " + currency_select + " ref<>'حساب الأرباح والخسائر' and " + AccountsException + date_type + " GROUP BY accountname";
					noDetails = "SELECT CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [اليمني مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [اليمني دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [السعودي مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [السعودي دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الدولار مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الدولار دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الذهب مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الذهب دائـــن], fathername AS [اسم الحساب]                                                                                                                   FROM    vewMain where " + currency_select + " ref='حساب الأرباح والخسائر' and " + AccountsException + date_type + " GROUP BY fathername";
					dataTable = Requests.getData(select_report);
					dataTable2 = Requests.getData(noDetails);
					if (chk_Brances.Checked)
					{
						dataTable.Merge(Requests.getData(select_report2));
						dataTable2.Merge(Requests.getData(noDetails2));
					}
					if (dataTable2.Rows.Count > 0)
					{
						for (int i = 0; i < dataTable2.Rows.Count; i++)
						{
							dataTable.Rows.Add();
							for (int j = 0; j < dataTable2.Columns.Count; j++)
							{
								dataTable.Rows[dataTable.Rows.Count - 1][j] = dataTable2.Rows[i][j];
							}
						}
					}
				}
				else if (chk_showMasrofat.Checked)
				{
					select_report = "SELECT CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [اليمني مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 1 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [اليمني دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [السعودي مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 2 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [السعودي دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الدولار مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 3 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الدولار دائـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الذهب مديـــن],                                                                 CASE WHEN SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(CASE WHEN currencyid = 5 THEN amount ELSE 0 END)) AS decimal(38,18)))) ELSE ' ' END AS [الذهب دائـــن], accountname AS [اسم الحساب]                                                                                                                   FROM    vewMain where " + currency_select + " " + AccountsException + date_type + " GROUP BY accountname";
					dataTable = Requests.getData(select_report);
					if (chk_Brances.Checked)
					{
						dataTable.Merge(Requests.getData(select_report2));
					}
				}
				if (dataTable.Rows.Count <= 0)
				{
					dataTable.Clear();
					dgv_currency.DataSource = dataTable;
					return;
				}
				int num = dataTable.Rows.Count;
				for (int k = 0; k < num; k++)
				{
					if ((dataTable.Rows[k][0].Equals(" ") || dataTable.Rows[k][0].Equals("0")) && (dataTable.Rows[k][1].Equals(" ") || dataTable.Rows[k][1].Equals("0")) && (dataTable.Rows[k][2].Equals(" ") || dataTable.Rows[k][2].Equals("0")) && (dataTable.Rows[k][3].Equals(" ") || dataTable.Rows[k][3].Equals("0")) && (dataTable.Rows[k][4].Equals(" ") || dataTable.Rows[k][4].Equals("0")) && (dataTable.Rows[k][5].Equals(" ") || dataTable.Rows[k][5].Equals("0")) && (dataTable.Rows[k][6].Equals(" ") || dataTable.Rows[k][6].Equals("0")) && (dataTable.Rows[k][7].Equals(" ") || dataTable.Rows[k][7].Equals("0")))
					{
						dataTable.Rows.Remove(dataTable.Rows[k]);
						num--;
						k--;
					}
				}
				CultureInfo provider = new CultureInfo("en-US");
				dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
				dataTable.Rows[dataTable.Rows.Count - 1][8] = "الإجمــــــــــــــــــــالي";
				for (int l = 0; l < 8; l++)
				{
					maden = 0.0;
					for (int m = 0; m < dataTable.Rows.Count - 1; m++)
					{
						if (!dataTable.Rows[m][l].Equals(" "))
						{
							maden += double.Parse(dataTable.Rows[m][l].ToString(), provider);
						}
					}
					dataTable.Rows[dataTable.Rows.Count - 1][l] = FormatNumber(maden);
				}
				dgv_currency.DataSource = null;
				dgv_currency.DataSource = dataTable;
				dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dgv_currency.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Moccasin;
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
				if (dgv_currency.Columns.Count > 7)
				{
					dgv_currency.Columns[0].Width = 100;
					dgv_currency.Columns[1].Width = 100;
					dgv_currency.Columns[2].Width = 100;
					dgv_currency.Columns[3].Width = 100;
					dgv_currency.Columns[4].Width = 100;
					dgv_currency.Columns[5].Width = 100;
					dgv_currency.Columns[6].Width = 100;
					dgv_currency.Columns[7].Width = 100;
					dgv_currency.Columns[8].Width = 300;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void select_OneByCurrencyReports()
		{
			try
			{
				totals = 0.0;
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				new DataTable();
				DataTable dataTable2 = new DataTable();
				get_OneShowType();
				Doc();
				select_report = "select Case When Amount<0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as مدين,Case When Amount>0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as دائن,' 'as الرصيد,' 'as حالته,currency as العملة,convert(varchar(10),thed,111) as التاريخ,doctype as المستند,docid as رقمه ,notes as البيان,parentid,currencyid from view2222 where  view2222.accountid=" + accountid + " " + docs + " and currencyid=" + cmb_OneCurrency.SelectedValue.ToString() + " and " + date_type + " order by thed,parentID,EntryID  ";
				totales = "select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن  from view2222 where accountid=" + accountid + "  " + docs + " and currencyid=" + cmb_OneCurrency.SelectedValue.ToString() + " and " + date_type + " order by thed,parentID,EntryID   ";
				noDetails = "select amount ,currency as العملة,convert(varchar(10),thed,111) as التاريخ,doctype as المستند,docid as رقمه ,notes as البيان ,parentid,currencyid from view2222 where  view2222.accountid=" + accountid + "  " + docs + " and currencyid=" + cmb_OneCurrency.SelectedValue.ToString() + " and " + date_type + " order by thed,parentID,EntryID  ";
				DataTable dataTable3 = new DataTable();
				dataTable3 = Requests.getData("select entryid,balance,notes from tblConforming where accountid='" + accountid + "' and currencyid='" + cmb_OneCurrency.SelectedValue.ToString() + "' ");
				dataTable = Requests.getData(chk_notes.Checked ? select_report.Replace("notes", changeNotes) : select_report);
				dataTable2 = Requests.getData(chk_notes.Checked ? noDetails.Replace("notes", changeNotes) : noDetails);
				dtSort = new DataTable();
				totals = 0.0;
				for (int i = 0; i < dataTable2.Rows.Count; i++)
				{
					totals += Convert.ToDouble(dataTable2.Rows[i][0].ToString());
					if (totals > 0.0)
					{
						dataTable.Rows[i][2] = FormatNumber(totals);
						dataTable.Rows[i][3] = "له";
					}
					else if (totals >= 0.0)
					{
						dataTable.Rows[i][2] = "0";
						dataTable.Rows[i][3] = "صفر";
					}
					else
					{
						dataTable.Rows[i][2] = FormatNumber(-1.0 * totals);
						dataTable.Rows[i][3] = "عليه";
					}
				}
				Requests.getData(totales);
				if (dataTable.Rows.Count > 0)
				{
					for (int j = 0; j < dataTable.Columns.Count; j++)
					{
						if (dataTable.Columns[j].ColumnName.Equals("مدين") || dataTable.Columns[j].ColumnName.Equals("دائن") || dataTable.Columns[j].ColumnName.Equals("المقابل مدين") || dataTable.Columns[j].ColumnName.Equals("المقابل دائن"))
						{
							dtSort.Columns.Add(dataTable.Columns[j].ColumnName, totals.GetType());
						}
						else
						{
							dtSort.Columns.Add(dataTable.Columns[j].ColumnName, dataTable.Columns[j].DataType);
						}
					}
					int num = dataTable.Rows.Count;
					for (int k = 0; k < num; k++)
					{
						if (dataTable.Rows[k][0].Equals(" ") && dataTable.Rows[k][1].Equals(" "))
						{
							dataTable.Rows.Remove(dataTable.Rows[k]);
							num--;
							k--;
						}
						else if (dataTable.Rows[k][0].Equals("0") || dataTable.Rows[k][1].Equals("0"))
						{
							dataTable.Rows.Remove(dataTable.Rows[k]);
							num--;
							k--;
						}
					}
					CultureInfo provider = new CultureInfo("en-US");
					for (int l = 0; l < dataTable.Rows.Count; l++)
					{
						if (!dataTable.Rows[l][0].Equals(" "))
						{
							maden += double.Parse(dataTable.Rows[l][0].ToString(), provider);
						}
						if (!dataTable.Rows[l][1].Equals(" "))
						{
							daen += double.Parse(dataTable.Rows[l][1].ToString(), provider);
						}
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][8] = "الاجمالــــــــــــــــــــي";
					if (totals < 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = FormatNumber(-1.0 * totals);
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "عليه";
					}
					else if (totals <= 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "0";
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "صفر";
					}
					else
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = FormatNumber(totals);
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "له";
					}
					dataTable.Rows[dataTable.Rows.Count - 1][4] = dataTable.Rows[0][4].ToString();
					dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(maden);
					dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen);
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					if (daen - maden > 0.0)
					{
						ToWord toWord = new ToWord(Convert.ToDecimal((daen - maden).ToString()), Program.dal.Currencys(cmb_OneCurrency.Text));
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "له";
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصيد لكم " + toWord.ConvertToArabic();
						dataTable.Rows[dataTable.Rows.Count - 1][0] = "0";
						dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen - maden);
					}
					else if (daen - maden >= 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "صفر";
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصــــــــــــــيد صفر ";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = "0";
						dataTable.Rows[dataTable.Rows.Count - 1][1] = "0";
					}
					else
					{
						ToWord toWord2 = new ToWord(Convert.ToDecimal((-1.0 * (daen - maden)).ToString()), Program.dal.Currencys(cmb_OneCurrency.Text));
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "عليه";
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصيد عليكم " + toWord2.ConvertToArabic();
						dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(-1.0 * (daen - maden));
						dataTable.Rows[dataTable.Rows.Count - 1][1] = "0";
					}
					dgv_currency.DataSource = null;
					if (!cmb_sorting.Checked)
					{
						dgv_currency.DataSource = dataTable;
					}
					else
					{
						for (int m = 0; m < dataTable.Rows.Count; m++)
						{
							dataAcess.Presentation.GridSummaryRows.CopyFlag(dataTable.Rows[m],dtSort.Rows.Add());
							for (int n = 0; n < dataTable.Columns.Count; n++)
							{
								if (!dataTable.Columns[n].ColumnName.Equals("مدين") && !dataTable.Columns[n].ColumnName.Equals("دائن") && !dataTable.Columns[n].ColumnName.Equals("المقابل مدين") && !dataTable.Columns[n].ColumnName.Equals("المقابل دائن"))
								{
									dtSort.Rows[m][n] = dataTable.Rows[m][n];
								}
								else if (!dataTable.Rows[m][n].ToString().Equals(" "))
								{
									totals = double.Parse(dataTable.Rows[m][n].ToString(), provider);
									dtSort.Rows[m][n] = totals;
								}
							}
						}
						dgv_currency.DataSource = dtSort;
					}
					dgv_currency.Columns[0].Width = 100;
					dgv_currency.Columns[1].Width = 100;
					dgv_currency.Columns[2].Width = 100;
					dgv_currency.Columns[3].Width = 70;
					dgv_currency.Columns[4].Width = 70;
					dgv_currency.Columns[5].Width = 80;
					dgv_currency.Columns[6].Width = 70;
					dgv_currency.Columns[7].Width = 70;
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_currency.Columns[8].Width = 400;
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[9], false);
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[10], false);
					if (cmb_OneShowType.SelectedValue.ToString() != "oneday" && dataTable3.Rows.Count > 0)
					{
						CultureInfo provider2 = new CultureInfo("en-US");
						for (int num2 = 0; num2 < dgv_currency.Rows.Count - 2; num2++)
						{
							for (int num3 = 0; num3 < dataTable3.Rows.Count; num3++)
							{
								if (!dgv_currency.Rows[num2].Cells[9].Value.ToString().Equals(dataTable3.Rows[num3][0].ToString()))
								{
									dgv_currency.Rows[num2].DefaultCellStyle.BackColor = Color.White;
									continue;
								}
								if (!double.Parse(dgv_currency.Rows[num2].Cells[2].Value.ToString(), provider2).ToString().Equals(dataTable3.Rows[num3][1].ToString()))
								{
									dgv_currency.Rows[num2].DefaultCellStyle.BackColor = Color.Red;
								}
								else
								{
									dgv_currency.Rows[num2].DefaultCellStyle.BackColor = Color.Moccasin;
								}
								dgv_currency.Rows[num2].Cells[8].Value = dgv_currency.Rows[num2].Cells[8].Value.ToString() + "/" + dataTable3.Rows[num3][2].ToString();
							}
						}
					}
					if (chk_bydetails.Checked)
					{
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[2], true);
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], true);
					}
					else if (!chk_bydetails.Checked)
					{
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[2], false);
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], false);
						dgv_currency.DefaultCellStyle.BackColor = Color.White;
					}
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = SystemColors.Control;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.Black;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Moccasin;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
				}
				else if (dataTable.Rows.Count == 0)
				{
					dataTable.Clear();
					dgv_currency.DataSource = dataTable;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void select_OneReports()
		{
			try
			{
				general();
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				new DataTable();
				get_OneShowType();
				if (cmb_doc.SelectedValue.ToString() != "AllDocs")
				{
					select_report = "select Case When Amount<0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as مدين,Case When Amount>0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as دائن,currency as العملة,convert(varchar(10),thed,111) as التاريخ,doctype as المستند,docid as رقمه ,notes as البيان from vewMain where   vewMain.accountid=" + accountid + " and docType like '%" + cmb_doc.SelectedValue.ToString().Trim() + "%' and " + date_type + " order by currency,thed,EntryID";
					totales = "select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن ,currency as العملة from vewMain where    accountid=" + accountid + " and docType like '%" + cmb_doc.SelectedValue.ToString().Trim() + "%'  and " + date_type + " order by currency DESC ";
				}
				else if (ss != "")
				{
					select_report = "select Case When Amount<0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as مدين,Case When Amount>0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as دائن,currency as العملة,convert(varchar(10),thed,111) as التاريخ,doctype as المستند,docid as رقمه ,notes  as  البيان from vewMain where  " + ss + " and  " + date_type + " order by currency,thed,EntryID ";
					totales = "select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن ,currency as العملة from vewMain where  " + ss + " and " + date_type + " order by currency DESC ";
				}
				else
				{
					select_report = "select Case When Amount<0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as مدين,Case When Amount>0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as دائن,currency as العملة,convert(varchar(10),thed,111) as التاريخ,doctype as المستند,docid as رقمه ,notes as  البيان from vewMain where  vewMain.accountid=" + accountid + " and  " + date_type + " order by currency,thed,EntryID ";
					totales = "select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن ,currency as العملة from vewMain where  accountid=" + accountid + " and " + date_type + " order by currency DESC";
				}
				dataTable = Requests.getData(chk_notes.Checked ? select_report.Replace("notes", changeNotes) : select_report);
				dataTable2 = Requests.getData(totales);
				if (dataTable.Rows.Count > 0)
				{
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
					string text = dataTable2.Rows[0][2].ToString();
					for (int j = 0; j < dataTable2.Rows.Count; j++)
					{
						if (text != dataTable2.Rows[j][2].ToString())
						{
							dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
							dataTable.Rows[dataTable.Rows.Count - 1][6] = "الاجمالـــــــــي";
							dataTable.Rows[dataTable.Rows.Count - 1][2] = text;
							dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(maden);
							dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen);
							totals = daen - maden;
							if (totals >= 0.0)
							{
								toWord = new ToWord(Convert.ToDecimal(totals), Program.dal.Currencys(text));
							}
							else
							{
								toWord = new ToWord(Convert.ToDecimal(-1.0 * totals), Program.dal.Currencys(text));
							}
							dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
							dataTable.Rows[dataTable.Rows.Count - 1][4] = "-";
							dataTable.Rows[dataTable.Rows.Count - 1][2] = text;
							if (totals < 0.0)
							{
								dataTable.Rows[dataTable.Rows.Count - 1][6] = "الرصيد عليكم " + toWord.ConvertToArabic();
								dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(-1.0 * totals);
								dataTable.Rows[dataTable.Rows.Count - 1][1] = "";
							}
							else if (totals <= 0.0)
							{
								dataTable.Rows[dataTable.Rows.Count - 1][6] = "الرصيد صفـــــر";
								dataTable.Rows[dataTable.Rows.Count - 1][0] = "0";
								dataTable.Rows[dataTable.Rows.Count - 1][1] = "0";
							}
							else
							{
								dataTable.Rows[dataTable.Rows.Count - 1][6] = "الرصيد لكم " + toWord.ConvertToArabic();
								dataTable.Rows[dataTable.Rows.Count - 1][0] = "";
								dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(totals);
							}
							text = dataTable2.Rows[j][2].ToString();
							maden = Convert.ToDouble(dataTable2.Rows[j][0].ToString());
							daen = Convert.ToDouble(dataTable2.Rows[j][1].ToString());
						}
						else
						{
							maden += Convert.ToDouble(dataTable2.Rows[j][0].ToString());
							daen += Convert.ToDouble(dataTable2.Rows[j][1].ToString());
						}
						if (j == dataTable2.Rows.Count - 1)
						{
							dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
							dataTable.Rows[dataTable.Rows.Count - 1][6] = "الاجمالـــــــــي";
							dataTable.Rows[dataTable.Rows.Count - 1][2] = text;
							dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(maden);
							dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen);
							totals = daen - maden;
							if (totals >= 0.0)
							{
								toWord = new ToWord(Convert.ToDecimal(totals), Program.dal.Currencys(text));
							}
							else
							{
								toWord = new ToWord(Convert.ToDecimal(-1.0 * totals), Program.dal.Currencys(text));
							}
							dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
							dataTable.Rows[dataTable.Rows.Count - 1][4] = "-";
							dataTable.Rows[dataTable.Rows.Count - 1][2] = text;
							if (totals < 0.0)
							{
								dataTable.Rows[dataTable.Rows.Count - 1][6] = "الرصيد عليكم " + toWord.ConvertToArabic();
								dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(-1.0 * totals);
								dataTable.Rows[dataTable.Rows.Count - 1][1] = "";
							}
							else if (totals <= 0.0)
							{
								dataTable.Rows[dataTable.Rows.Count - 1][6] = "الرصيد صفـــــر ";
								dataTable.Rows[dataTable.Rows.Count - 1][0] = "0";
								dataTable.Rows[dataTable.Rows.Count - 1][1] = "0";
							}
							else
							{
								dataTable.Rows[dataTable.Rows.Count - 1][6] = "الرصيد لكم " + toWord.ConvertToArabic();
								dataTable.Rows[dataTable.Rows.Count - 1][0] = "";
								dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(totals);
							}
						}
					}
					DataView defaultView = dataTable.DefaultView;
					defaultView.Sort = "العملة DESC,التاريخ DESC";
					dgv_currency.DataSource = null;
					dgv_currency.DataSource = defaultView;
					dgv_currency.Columns[0].Width = 100;
					dgv_currency.Columns[1].Width = 100;
					dgv_currency.Columns[2].Width = 90;
					dgv_currency.Columns[3].Width = 90;
					dgv_currency.Columns[4].Width = 88;
					dgv_currency.Columns[5].Width = 70;
					for (int k = 0; k < dgv_currency.Rows.Count - 1; k++)
					{
						if (dgv_currency.Rows[k].Cells[6].Value.ToString() == "الاجمالـــــــــي")
						{
							dgv_currency.Rows[k].DefaultCellStyle.BackColor = SystemColors.Control;
							dgv_currency.Rows[k].DefaultCellStyle.ForeColor = Color.Black;
							dgv_currency.Rows[k].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
						}
						else if (dgv_currency.Rows[k].Cells[4].Value.ToString() == "-")
						{
							dgv_currency.Rows[k].DefaultCellStyle.BackColor = Color.Moccasin;
							dgv_currency.Rows[k].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
						}
					}
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_currency.Columns[6].Width = 400;
				}
				else if (dataTable.Rows.Count == 0)
				{
					dataTable.Clear();
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][6] = "الاجمالـــــــــي";
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][6] = "الرصيد";
					dgv_currency.DataSource = dataTable;
					if (dgv_currency.Rows.Count > 2)
					{
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = SystemColors.Control;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.Black;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Moccasin;
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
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
				get_OneShowType();
				select_report = "select Case When sum(amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,currency as العملة,'h' as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else ' ' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else ' ' end as [المقابل دائن] from vewMain where accountid=" + accountid + " and " + date_type + "   group by currency,accountid";
				totales = "select Case When sum(Amount) < 0 then abs(sum(MCAmount)) else 0 end as مدين,Case When sum(Amount) > 0 then sum(MCAmount) else 0 end as دائن  from vewMain where accountid=" + accountid + " and " + date_type + " group by currency,accountid ";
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
						else if (dataTable.Rows[i][0].Equals("0") && dataTable.Rows[i][1].Equals("0"))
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
						ToWord toWord = new ToWord(Convert.ToDecimal((daen - maden).ToString()), Program.dal.Currencys("يمني"));
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصيد لكم " + toWord.ConvertToArabic();
						dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
						dataTable.Rows[dataTable.Rows.Count - 1][5] = FormatNumber(daen - maden);
					}
					else if (daen - maden >= 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصيــــد";
						dataTable.Rows[dataTable.Rows.Count - 1][4] = "0";
						dataTable.Rows[dataTable.Rows.Count - 1][5] = "0";
					}
					else
					{
						ToWord toWord2 = new ToWord(Convert.ToDecimal((-1.0 * (daen - maden)).ToString()), Program.dal.Currencys("يمني"));
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصيد عليكم " + toWord2.ConvertToArabic();
						dataTable.Rows[dataTable.Rows.Count - 1][4] = FormatNumber(-1.0 * (daen - maden));
						dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					}
					dgv_currency.DataSource = null;
					dgv_currency.DataSource = dataTable;
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], false);
					dgvColumnsResize();
					dgv_currency.Columns["العملة"].Width = 250;
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Moccasin;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = SystemColors.Control;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.Black;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
				}
				else if (dataTable.Rows.Count == 0)
				{
					dataTable.Clear();
					dgv_currency.DataSource = dataTable;
				}
			}
			catch
			{
			}
		}

		public void select_reports()
		{
			try
			{
				totales = "";
				daen = 0.0;
				maden = 0.0;
				double num = 0.0;
				double num2 = 0.0;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				get_showType();
				get_selectCurrency();
				tajmeea();
				testbranc = date_type + hideEradat + users + branchesT2;
				date_type = date_type + hideEradat + users + branchesT;
				currency_select2 = currency_select + AccountsException + firstSelect + testbranc;
				currency_select2 = currency_select2.Replace("'", "''");
				if (chk_showMasrofat.Checked)
				{
					select_report = "";
					if (cmb_madenDain.SelectedValue.ToString() == "All")
					{
						select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as دائن,currency as العملة,accountname as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '' end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountname order by accountname,currency";
						totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as دائن,currency as العملة,accountname as [اسم الحساب],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + date_type + "   group by currency,accountname order by accountname,currency";
						select_report2 = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "  group by currency,tt.gropID order by tt.gropID,currency";
						totales2 = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الحساب],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "   group by currency,tt.gropID order by tt.gropID,currency";
					}
					else if (cmb_madenDain.SelectedValue.ToString() == "Maden")
					{
						select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as مدين,'' as دائن,currency as العملة,accountname as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل مدين],'' as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountname order by accountname,currency";
						totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as مدين,'' as دائن,currency as العملة,accountname as [اسم الحساب],Case When sum(Amount)<0 then abs(sum(MCamount))  else 0 end as [المقابل مدين],0 as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountname order by accountname,currency";
						select_report2 = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,tt.gropID as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],'''' as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "  group by currency,tt.gropID order by tt.gropID,currency";
						totales2 = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,tt.gropID as [اسم الحساب],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],0 as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "   group by currency,tt.gropID order by tt.gropID,currency";
					}
					else if (cmb_madenDain.SelectedValue.ToString() == "dain")
					{
						select_report = "select '' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as دائن,currency as العملة,accountname as [اسم الحساب],'' as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountname order by accountname,currency";
						totales = "select '' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as دائن,currency as العملة,accountname as [اسم الحساب],0  as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCamount))  else 0 end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountname order by accountname,currency";
						select_report2 = "select '''' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الحساب],''''  as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "  group by currency,tt.gropID order by tt.gropID,currency";
						totales2 = "select ''''  as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الحساب],0 as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "   group by currency,tt.gropID order by tt.gropID,currency";
					}
				}
				else if (!chk_showMasrofat.Checked)
				{
					if (cmb_madenDain.SelectedValue.ToString() == "All")
					{
						select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as دائن,currency as العملة,accountname as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + "  " + date_type + " and ref<>'حساب الأرباح والخسائر'  group by currency,accountname order by accountname,currency";
						noDetails = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as دائن,currency as العملة,fathername as [اسم الحساب]  ,Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + "  ref='حساب الأرباح والخسائر' and " + date_type + "   group by currency ,fathername order by fathername,currency";
						totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as دائن,currency as العملة,accountname as [اسم الحساب],Case When sum(Amount)<0 then abs(sum(MCamount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCamount))  else 0 end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + "  " + date_type + "  group by currency,accountname order by accountname,currency";
						select_report2 = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "  group by currency,tt.gropID order by tt.gropID,currency";
						totales2 = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الحساب],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "   group by currency,tt.gropID order by tt.gropID,currency";
					}
					else if (cmb_madenDain.SelectedValue.ToString() == "Maden")
					{
						select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as مدين,'' as دائن,currency as العملة,accountname as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل مدين],'' as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + date_type + " and ref<>'حساب الأرباح والخسائر' group by currency,accountname order by accountname,currency";
						noDetails = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as مدين,'' as دائن,currency as العملة,fathername as [اسم الحساب]  ,Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل مدين], '' as [المقابل دائن] from vewMain where " + currency_select + firstSelect + " ref='حساب الأرباح والخسائر' and " + date_type + "   group by currency ,fathername order by fathername,currency";
						totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as مدين,'' as دائن,currency as العملة,accountname as [اسم الحساب],Case When sum(Amount)<0 then abs(sum(MCamount))  else 0 end as [المقابل مدين],0 as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountname order by accountname,currency";
						select_report2 = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين, '''' as دائن,currency as العملة,tt.gropID as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "  group by currency,tt.gropID order by tt.gropID,currency";
						totales2 = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as مدين,'''' as دائن,currency as العملة,tt.gropID as [اسم الحساب],Case When sum(Amount)<0 then abs(sum(MCAmount))  else 0 end as [المقابل مدين],0 as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "   group by currency,tt.gropID order by tt.gropID,currency";
					}
					else if (cmb_madenDain.SelectedValue.ToString() == "dain")
					{
						select_report = "select '' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as دائن,currency as العملة,accountname as [اسم الحساب],'' as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + date_type + " and ref<>'حساب الأرباح والخسائر'  group by currency,accountname order by accountname,currency";
						noDetails = "select '' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as دائن,currency as العملة,fathername as [اسم الحساب]  ,'' as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else '' end as [المقابل دائن] from vewMain where " + currency_select + firstSelect + " ref='حساب الأرباح والخسائر' and " + date_type + "   group by currency ,fathername order by fathername,currency";
						totales = "select '' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '' end as دائن,currency as العملة,accountname as [اسم الحساب],0  as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCamount))  else 0 end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + firstSelect + date_type + "  group by currency,accountname order by accountname,currency";
						select_report2 = "select  '''' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCAmount)) AS decimal(38,18))))  else '''' end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "  group by currency,tt.gropID order by tt.gropID,currency";
						totales2 = "select ''''  as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else '''' end as دائن,currency as العملة,tt.gropID as [اسم الحساب],0 as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCAmount))  else 0 end as [المقابل دائن] from vewMain,@tabl tt where vewMain.accountID=tt.value and  " + currency_select2 + "   group by currency,tt.gropID order by tt.gropID,currency";
					}
				}
				dataTable = Requests.getData(select_report);
				dataTable2 = Requests.getData(totales);
				if (chk_Brances.Checked)
				{
					select_report2 = branchesQuery + select_report2 + "')";
					totales2 = branchesQuery + totales2 + "')";
					dataTable.Merge(Requests.getData(select_report2));
					dataTable2.Merge(Requests.getData(totales2));
				}
				dtSort = new DataTable();
				if (dataTable.Rows.Count <= 0)
				{
					dataTable.Clear();
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][3] = "الاجمالـــــــــي";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "0";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "0";
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][3] = "الرصـــــــيد";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					dgv_currency.DataSource = dataTable;
					if (dgv_currency.Rows.Count > 2)
					{
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Moccasin;
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = SystemColors.Control;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.Black;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
					}
					return;
				}
				for (int i = 0; i < dataTable.Columns.Count; i++)
				{
					if (dataTable.Columns[i].ColumnName.Equals("مدين") || dataTable.Columns[i].ColumnName.Equals("دائن") || dataTable.Columns[i].ColumnName.Equals("المقابل مدين") || dataTable.Columns[i].ColumnName.Equals("المقابل دائن"))
					{
						dtSort.Columns.Add(dataTable.Columns[i].ColumnName, totals.GetType());
					}
					else
					{
						dtSort.Columns.Add(dataTable.Columns[i].ColumnName, dataTable.Columns[i].DataType);
					}
				}
				if (!chk_showMasrofat.Checked)
				{
					dataTable3 = Requests.getData(noDetails);
					if (dataTable3.Rows.Count > 0)
					{
						for (int j = 0; j < dataTable3.Rows.Count; j++)
						{
							dataTable.Rows.Add();
							for (int k = 0; k < dataTable.Columns.Count; k++)
							{
								dataTable.Rows[dataTable.Rows.Count - 1][k] = dataTable3.Rows[j][k];
							}
						}
					}
				}
				int count = dataTable.Rows.Count;
				counter = dataTable.Rows.Count;
				for (int l = 0; l < dataTable.Rows.Count; l++)
				{
					if (dataTable.Rows[l][0].Equals("") && dataTable.Rows[l][1].Equals(""))
					{
						dataTable.Rows.Remove(dataTable.Rows[l]);
						l--;
						counter--;
					}
					else if (dataTable.Rows[l][0].Equals("0") && dataTable.Rows[l][1].Equals("0"))
					{
						dataTable.Rows.Remove(dataTable.Rows[l]);
						l--;
						counter--;
					}
				}
				CultureInfo provider = new CultureInfo("en-US");
				for (int m = 0; m < dataTable.Rows.Count; m++)
				{
					dataAcess.Presentation.GridSummaryRows.CopyFlag(dataTable.Rows[m],dtSort.Rows.Add());
					for (int n = 0; n < dataTable.Columns.Count; n++)
					{
						if (!dataTable.Columns[n].ColumnName.Equals("مدين") && !dataTable.Columns[n].ColumnName.Equals("دائن") && !dataTable.Columns[n].ColumnName.Equals("المقابل مدين") && !dataTable.Columns[n].ColumnName.Equals("المقابل دائن"))
						{
							dtSort.Rows[m][n] = dataTable.Rows[m][n];
						}
						else if (!dataTable.Rows[m][n].ToString().Equals(""))
						{
							totals = double.Parse(dataTable.Rows[m][n].ToString(), provider);
							dtSort.Rows[m][n] = totals;
						}
					}
					if (!dataTable.Rows[m][4].Equals(""))
					{
						maden += double.Parse(dataTable.Rows[m][4].ToString(), provider);
						num += double.Parse(dataTable.Rows[m][0].ToString(), provider);
					}
					if (!dataTable.Rows[m][5].Equals(""))
					{
						daen += double.Parse(dataTable.Rows[m][5].ToString(), provider);
						num2 += double.Parse(dataTable.Rows[m][1].ToString(), provider);
					}
				}
				dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
				dataTable.Rows[dataTable.Rows.Count - 1][3] = "الاجمالـــــــــي";
				dataTable.Rows[dataTable.Rows.Count - 1][4] = FormatNumber(maden);
				dataTable.Rows[dataTable.Rows.Count - 1][5] = FormatNumber(daen);
				dataAcess.Presentation.GridSummaryRows.Mark(dtSort.Rows.Add());
				dtSort.Rows[dtSort.Rows.Count - 1][3] = "الاجمالـــــــــي";
				dtSort.Rows[dtSort.Rows.Count - 1][4] = maden;
				dtSort.Rows[dtSort.Rows.Count - 1][5] = daen;
				if (cmb_currency.SelectedIndex > 0)
				{
					dtSort.Rows[dtSort.Rows.Count - 1][0] = num;
					dtSort.Rows[dtSort.Rows.Count - 1][1] = num2;
					dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(num);
					dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(num2);
				}
				counter++;
				dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
				dataAcess.Presentation.GridSummaryRows.Mark(dtSort.Rows.Add());
				dtSort.Rows[dtSort.Rows.Count - 1][3] = "الاجمالـــــــــي";
				counter++;
				dataTable.Rows[dataTable.Rows.Count - 1][3] = "الرصـــــــيد";
				if (daen - maden > 0.0)
				{
					dtSort.Rows[dtSort.Rows.Count - 1][4] = 0;
					dtSort.Rows[dtSort.Rows.Count - 1][5] = daen - maden;
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = FormatNumber(daen - maden);
					if (cmb_currency.SelectedIndex > 0)
					{
						dtSort.Rows[dtSort.Rows.Count - 1][0] = 0;
						dtSort.Rows[dtSort.Rows.Count - 1][1] = num2 - num;
						dataTable.Rows[dataTable.Rows.Count - 1][0] = "";
						dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(num2 - num);
					}
				}
				else if (daen - maden >= 0.0)
				{
					dtSort.Rows[dtSort.Rows.Count - 1][5] = 0;
					dtSort.Rows[dtSort.Rows.Count - 1][4] = 0;
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
				}
				else
				{
					dataTable.Rows[dataTable.Rows.Count - 1][4] = FormatNumber(-1.0 * (daen - maden));
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					dtSort.Rows[dtSort.Rows.Count - 1][5] = 0;
					dtSort.Rows[dtSort.Rows.Count - 1][4] = -1.0 * (daen - maden);
					if (cmb_currency.SelectedIndex > 0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(-1.0 * (num2 - num));
						dataTable.Rows[dataTable.Rows.Count - 1][1] = "";
						dtSort.Rows[dtSort.Rows.Count - 1][1] = 0;
						dtSort.Rows[dtSort.Rows.Count - 1][0] = -1.0 * (num2 - num);
					}
				}
				dgv_currency.DataSource = null;
				if (!cmb_sorting.Checked)
				{
					dgv_currency.DataSource = dataTable;
				}
				else
				{
					dgv_currency.DataSource = dtSort;
				}
				if (dgv_currency.Rows.Count > 2)
				{
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Moccasin;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = SystemColors.Control;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.Black;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
				}
				dgv_currency.DefaultCellStyle.BackColor = Color.White;
				dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dgv_currency.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], true);
				dgvColumnsResize();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void select_TotalReports()
		{
			try
			{
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				new DataTable();
				new DataTable();
				get_showType();
				get_selectCurrency();
				date_type = date_type + hideEradat + users;
				if (cmb_madenDain.SelectedValue.ToString() == "All")
				{
					select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,currency as العملة,'h' as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else ' ' end as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else ' ' end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + date_type + "  group by currency";
					totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,currency as العملة,'h' as [اسم الحساب],Case When sum(Amount)<0 then abs(sum(MCamount))  else 0 end as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCamount))  else 0 end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + date_type + "  group by currency";
				}
				else if (cmb_madenDain.SelectedValue.ToString() == "Maden")
				{
					select_report = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,' 'as دائن,currency as العملة,'h' as [اسم الحساب],Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else ' ' end as [المقابل مدين],' 'as [المقابل دائن] from vewMain where " + currency_select + AccountsException + date_type + "  group by currency";
					totales = "select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,' 'as دائن,currency as العملة,'h' as [اسم الحساب],Case When sum(Amount)<0 then abs(sum(MCamount))  else 0 end as [المقابل مدين], 0 as [المقابل دائن] from vewMain where " + currency_select + AccountsException + date_type + "  group by currency";
				}
				else if (cmb_madenDain.SelectedValue.ToString() == "dain")
				{
					select_report = "select ' ' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,currency as العملة,'h' as [اسم الحساب],' ' as [المقابل مدين],Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(MCamount)) AS decimal(38,18))))  else ' ' end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + date_type + "  group by currency";
					totales = "select ' ' as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,currency as العملة,'h' as [اسم الحساب],0  as [المقابل مدين],Case When sum(Amount)>0 then abs(sum(MCamount))  else 0 end as [المقابل دائن] from vewMain where " + currency_select + AccountsException + date_type + "  group by currency";
				}
				dataTable = Requests.getData(select_report);
				Requests.getData(totales);
				if (dataTable.Rows.Count > 0)
				{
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
					dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصـــــــيد";
					if (daen - maden > 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
						dataTable.Rows[dataTable.Rows.Count - 1][5] = FormatNumber(daen - maden);
					}
					else if (daen - maden >= 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
						dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					}
					else
					{
						dataTable.Rows[dataTable.Rows.Count - 1][4] = FormatNumber(-1.0 * (daen - maden));
						dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					}
					dgv_currency.DataSource = null;
					dgv_currency.DataSource = dataTable;
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], false);
					dgvColumnsResize();
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.DefaultCellStyle.BackColor = Color.White;
					if (dgv_currency.Rows.Count <= 2)
					{
						dgv_currency.Refresh();
						return;
					}
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Moccasin;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = SystemColors.Control;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.Black;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
				}
				else if (dataTable.Rows.Count == 0)
				{
					dataTable.Clear();
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][2] = "الاجمالـــــــــي";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "0";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "0";
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][2] = "الرصـــــــيد";
					dataTable.Rows[dataTable.Rows.Count - 1][4] = "";
					dataTable.Rows[dataTable.Rows.Count - 1][5] = "";
					dgv_currency.DataSource = dataTable;
					if (dgv_currency.Rows.Count > 2)
					{
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Moccasin;
						dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = SystemColors.Control;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.Black;
						dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message + " in get_totalReport() function");
			}
		}

		public void setAccountsException()
		{
			if (Program.groupUser_id == 1)
			{
				AccountsException = "";
			}
			else
			{
				AccountsException = " accountid not in(" + bl.AccountsException + ") and ";
			}
		}

		public void statue()
		{
			try
			{
				CultureInfo cultureInfo = new CultureInfo("ar-EG");
				dtp_OneSelected.Value.Date.ToString("MMM yyyy", cultureInfo);
				if (!dtp_selected2.Visible)
				{
					cmb_statue.Text = cmb_showAccountType.Text + " بـالـ" + cmb_currency.Text + " " + cmb_showType.Text + " " + dtp_selected.Text;
				}
				else
				{
					cmb_statue.Text = cmb_showAccountType.Text + " بـالـ" + cmb_currency.Text + " " + cmb_showType.Text + " " + dtp_selected.Text + " الى " + dtp_selected2.Text;
				}
			}
			catch
			{
			}
		}

		private void superTabItem1_Click(object sender, EventArgs e)
		{
			statue();
		}

		private void superTabItem2_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			cmb_accounts.Text = "";
			onestatue();
			if (cmb_branch2.Enabled)
			{
				getUsers2();
			}
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData("select * from tblaccounts where accountType<>'رئيسي' " + users2);
				lb_accounts.DataSource = dataTable;
				lb_accounts.DisplayMember = "accountname";
				lb_accounts.ValueMember = "id";
				lb_accounts.SelectedItems.Clear();
				if (cmb_OneCurrency.SelectedValue.ToString() != "0")
				{
					cmb_OneShowType.Enabled = true;
					cmb_OneShowType.Text = "خلال يوم";
					cmb_OneShowType.SelectedValue = "OneDay";
				}
				else
				{
					cmb_OneShowType.Enabled = false;
					cmb_OneShowType.Text = "حتى يوم";
					cmb_OneShowType.SelectedValue = "toDay";
				}
				SetSingleBalanceOptions();
			}
			catch
			{
			}
			dataAcess.Presentation.NativeInputState.Focus(cmb_accounts);
		}

		private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
		{
		}

		private void tajmeea()
		{
			branchesT = " ";
			branchesT2 = " ";
			if (chk_Brances.Checked)
			{
				branchesT = " and accountID not in(" + exAccounts + ") ";
				branchesT2 = " and accountID in(" + exAccounts + ") ";
			}
		}

		public void test()
		{
			try
			{
				totals = 0.0;
				totales = "";
				daen = 0.0;
				maden = 0.0;
				DataTable dataTable = new DataTable();
				new DataTable();
				DataTable dataTable2 = new DataTable();
				new DataTable();
				get_OneShowType();
				Doc();
				int num;
				if (cmb_OneShowType.SelectedValue.ToString() == "OneMounth")
				{
					object[] array = new object[9]
					{
						"select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as الرصيد,Case When sum(Amount)>0 then 'لــه' else ' عليه ' end as حالته,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'رصيـــــد سابــــق' as البيان from VIEW2222 where  VIEW2222.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and month(thed)<'",
						null,
						null
					};
					array[7] = dtp_OneSelected.Value.Date.Month;
					array[8] = "' group by currency ";
					DataAdapter = new SqlDataAdapter(string.Concat(array), dataAccessLayer.con);
					DataAdapter.Fill(dataTable);
					object[] array2 = new object[9]
					{
						"select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن  from VIEW2222 where accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and  month(thed)<='",
						null,
						null
					};
					array2[7] = dtp_OneSelected.Value.Date.Month;
					array2[8] = "' order by thed,parentID,EntryID   ";
					totales = string.Concat(array2);
					object[] array3 = new object[9]
					{
						"select sum(amount) as amount,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from VIEW2222 where  VIEW2222.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and month(thed)<'",
						null,
						null
					};
					array3[7] = dtp_OneSelected.Value.Date.Month;
					array3[8] = "' group by currency";
					DataAdapter = new SqlDataAdapter(string.Concat(array3), dataAccessLayer.con);
					DataAdapter.Fill(dataTable2);
					object[] array4 = new object[9]
					{
						"select amount ,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from VIEW2222 where  VIEW2222.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and month(thed)='",
						null,
						null
					};
					array4[7] = dtp_OneSelected.Value.Date.Month;
					array4[8] = "' order by thed,parentID,EntryID  ";
					DataAdapter = new SqlDataAdapter(string.Concat(array4), dataAccessLayer.con);
					DataAdapter.Fill(dataTable2);
					num = ((dataTable.Rows.Count > 0) ? 1 : 0);
				}
				else if (cmb_OneShowType.SelectedValue.ToString() != "Oneyear")
				{
					string[] array5 = new string[9]
					{
						"select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as الرصيد,Case When sum(Amount)>0 then 'لــه' else ' عليه ' end as حالته,currency as العملة,'' as التاريخ,' ' as المستند,' ' as رقمه ,'رصيـــــد سابــــق' as البيان from VIEW2222 where  VIEW2222.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and thed<'",
						null,
						null
					};
					array5[7] = dtp_OneSelected.Value.Date.ToString("M/d/yyyy");
					array5[8] = "'  group by currency";
					DataAdapter = new SqlDataAdapter(string.Concat(array5), dataAccessLayer.con);
					DataAdapter.Fill(dataTable);
					if (cmb_OneShowType.SelectedValue.ToString() != "between")
					{
						string[] array6 = new string[9]
						{
							"select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن  from VIEW2222 where accountid=",
							accountid,
							" ",
							docs,
							" and currencyid=",
							cmb_OneCurrency.SelectedValue.ToString(),
							" and  thed<='",
							null,
							null
						};
						array6[7] = dtp_OneSelected.Value.Date.ToString("M/d/yyyy");
						array6[8] = "' order by thed,parentID,EntryID   ";
						totales = string.Concat(array6);
					}
					else
					{
						string[] array7 = new string[9]
						{
							"select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن  from VIEW2222 where accountid=",
							accountid,
							" ",
							docs,
							" and currencyid=",
							cmb_OneCurrency.SelectedValue.ToString(),
							" and  thed<='",
							null,
							null
						};
						array7[7] = dtp_OneSelected2.Value.Date.ToString("M/d/yyyy");
						array7[8] = "' order by thed,parentID,EntryID   ";
						totales = string.Concat(array7);
					}
					string[] array8 = new string[9]
					{
						"select sum(amount)as amount ,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from VIEW2222 where  VIEW2222.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and thed<'",
						null,
						null
					};
					array8[7] = dtp_OneSelected.Value.Date.ToString("M/d/yyyy");
					array8[8] = "' group by currency";
					DataAdapter = new SqlDataAdapter(string.Concat(array8), dataAccessLayer.con);
					DataAdapter.Fill(dataTable2);
					DataAdapter = new SqlDataAdapter("select amount as amount ,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from VIEW2222 where  VIEW2222.accountid=" + accountid + " " + docs + " and currencyid=" + cmb_OneCurrency.SelectedValue.ToString() + " and " + date_type + " order by thed,parentID,EntryID  ", dataAccessLayer.con);
					DataAdapter.Fill(dataTable2);
					num = ((dataTable.Rows.Count > 0) ? 1 : 0);
				}
				else
				{
					object[] array9 = new object[9]
					{
						"select Case When sum(Amount)<0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as مدين,Case When sum(Amount)>0 then CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18))))  else ' ' end as دائن,CONVERT(varchar(64), (CAST(abs(sum(amount)) AS decimal(38,18)))) as الرصيد,Case When sum(Amount)>0 then 'لــه' else ' عليه ' end as حالته,currency as العملة,'' as التاريخ,' ' as المستند,' ' as رقمه ,'رصيـــــد سابــــق' as البيان from VIEW2222 where  VIEW2222.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and year(thed)<'",
						null,
						null
					};
					array9[7] = dtp_OneSelected.Value.Date.Year;
					array9[8] = "'  group by currency";
					DataAdapter = new SqlDataAdapter(string.Concat(array9), dataAccessLayer.con);
					DataAdapter.Fill(dataTable);
					object[] array10 = new object[9]
					{
						"select Case When Amount < 0 then abs(Amount) else 0 end as مدين,Case When Amount > 0 then abs(Amount) else 0 end as دائن  from VIEW2222 where accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and  year(thed)<='",
						null,
						null
					};
					array10[7] = dtp_OneSelected.Value.Date.Year;
					array10[8] = "' order by thed,parentID,EntryID   ";
					totales = string.Concat(array10);
					object[] array11 = new object[9]
					{
						"select sum(amount) as amount ,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from VIEW2222 where  VIEW2222.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and year(thed)<'",
						null,
						null
					};
					array11[7] = dtp_OneSelected.Value.Date.Year;
					array11[8] = "' group by currency";
					DataAdapter = new SqlDataAdapter(string.Concat(array11), dataAccessLayer.con);
					DataAdapter.Fill(dataTable2);
					object[] array12 = new object[9]
					{
						"select amount ,currency as العملة,'' as التاريخ,'' as المستند,'' as رقمه ,'' as البيان from VIEW2222 where  VIEW2222.accountid=",
						accountid,
						" ",
						docs,
						" and currencyid=",
						cmb_OneCurrency.SelectedValue.ToString(),
						" and year(thed)='",
						null,
						null
					};
					array12[7] = dtp_OneSelected.Value.Date.Year;
					array12[8] = "' order by thed,parentID,EntryID  ";
					DataAdapter = new SqlDataAdapter(string.Concat(array12), dataAccessLayer.con);
					DataAdapter.Fill(dataTable2);
					num = ((dataTable.Rows.Count > 0) ? 1 : 0);
				}
				string text = "select Case When Amount<0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as مدين,Case When Amount>0 then CONVERT(varchar(64), (CAST(abs(amount) AS decimal(38,18))))  else ' ' end as دائن,' 'as الرصيد,' 'as حالته,currency as العملة,convert(varchar(10),thed,111) as التاريخ,doctype as المستند,docid as رقمه , notes as البيان,parentid,currencyid from VIEW2222 where  VIEW2222.accountid=" + accountid + " " + docs + " and currencyid=" + cmb_OneCurrency.SelectedValue.ToString() + " and " + date_type + " order by thed,parentID,EntryID  ";
				DataAdapter = new SqlDataAdapter(chk_notes.Checked ? text.Replace("notes", changeNotes) : text, dataAccessLayer.con);
				DataAdapter.Fill(dataTable);
				DataTable dataTable3 = new DataTable();
				dataTable3 = Requests.getData("select entryid,balance,notes from tblConforming where accountid='" + accountid + "' and currencyid='" + cmb_OneCurrency.SelectedValue.ToString() + "' ");
				if (dataTable2.Rows.Count > 0)
				{
					for (int i = 0; i < dataTable2.Rows.Count; i++)
					{
						totals += Convert.ToDouble(dataTable2.Rows[i][0].ToString());
						if (totals > 0.0)
						{
							dataTable.Rows[i][2] = FormatNumber(totals);
							dataTable.Rows[i][3] = "له";
						}
						else if (totals >= 0.0)
						{
							dataTable.Rows[i][2] = "0";
							dataTable.Rows[i][3] = "صفر";
						}
						else
						{
							dataTable.Rows[i][2] = FormatNumber(-1.0 * totals);
							dataTable.Rows[i][3] = "عليه";
						}
						num++;
					}
				}
				Requests.getData(totales);
				if (dataTable.Rows.Count > 0)
				{
					int num2 = dataTable.Rows.Count;
					for (int j = 0; j < num2; j++)
					{
						if (dataTable.Rows[j][0].Equals(" ") && dataTable.Rows[j][1].Equals(" "))
						{
							dataTable.Rows.Remove(dataTable.Rows[j]);
							num2--;
							j--;
						}
						else if (dataTable.Rows[j][0].Equals("0") || dataTable.Rows[j][1].Equals("0"))
						{
							dataTable.Rows.Remove(dataTable.Rows[j]);
							num2--;
							j--;
						}
					}
					CultureInfo provider = new CultureInfo("en-US");
					for (int k = 0; k < dataTable.Rows.Count; k++)
					{
						if (!dataTable.Rows[k][0].Equals(" "))
						{
							maden += double.Parse(dataTable.Rows[k][0].ToString(), provider);
						}
						if (!dataTable.Rows[k][1].Equals(" "))
						{
							daen += double.Parse(dataTable.Rows[k][1].ToString(), provider);
						}
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					dataTable.Rows[dataTable.Rows.Count - 1][8] = "الاجمالــــــــــــــــــــي";
					if (totals < 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = FormatNumber(-1.0 * totals);
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "عليه";
					}
					else if (totals <= 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = "0";
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "صفر";
					}
					else
					{
						dataTable.Rows[dataTable.Rows.Count - 1][2] = FormatNumber(totals);
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "له";
					}
					dataTable.Rows[dataTable.Rows.Count - 1][4] = dataTable.Rows[0][4].ToString();
					dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(maden);
					dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen);
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
					if (daen - maden > 0.0)
					{
						ToWord toWord = new ToWord(Convert.ToDecimal((daen - maden).ToString()), Program.dal.Currencys(cmb_OneCurrency.Text));
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "له";
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصيد لكم " + toWord.ConvertToArabic();
						dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][1] = FormatNumber(daen - maden);
					}
					else if (daen - maden >= 0.0)
					{
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "صفر";
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصــــــــــــــيد ";
						dataTable.Rows[dataTable.Rows.Count - 1][0] = 0;
						dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
					}
					else
					{
						ToWord toWord2 = new ToWord(Convert.ToDecimal((-1.0 * (daen - maden)).ToString()), Program.dal.Currencys(cmb_OneCurrency.Text));
						dataTable.Rows[dataTable.Rows.Count - 1][3] = "عليه";
						dataTable.Rows[dataTable.Rows.Count - 1][8] = "الرصيد عليكم " + toWord2.ConvertToArabic();
						dataTable.Rows[dataTable.Rows.Count - 1][0] = FormatNumber(-1.0 * (daen - maden));
						dataTable.Rows[dataTable.Rows.Count - 1][1] = 0;
					}
					dgv_currency.DataSource = null;
					dgv_currency.DataSource = dataTable;
					dgv_currency.Columns[0].Width = 100;
					dgv_currency.Columns[1].Width = 100;
					dgv_currency.Columns[2].Width = 100;
					dgv_currency.Columns[3].Width = 70;
					dgv_currency.Columns[4].Width = 70;
					dgv_currency.Columns[5].Width = 80;
					dgv_currency.Columns[6].Width = 70;
					dgv_currency.Columns[7].Width = 70;
					dgv_currency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_currency.Columns[8].Width = 400;
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[9], false);
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[10], false);
					if (cmb_OneShowType.SelectedValue.ToString() != "oneday" && dataTable3.Rows.Count > 0)
					{
						CultureInfo provider2 = new CultureInfo("en-US");
						for (int l = 0; l < dgv_currency.Rows.Count - 2; l++)
						{
							for (int m = 0; m < dataTable3.Rows.Count; m++)
							{
								if (!dgv_currency.Rows[l].Cells[9].Value.ToString().Equals(dataTable3.Rows[m][0].ToString()))
								{
									dgv_currency.Rows[l].DefaultCellStyle.BackColor = Color.White;
									continue;
								}
								if (!double.Parse(dgv_currency.Rows[l].Cells[2].Value.ToString(), provider2).ToString().Equals(dataTable3.Rows[m][1].ToString()))
								{
									dgv_currency.Rows[l].DefaultCellStyle.BackColor = Color.Red;
								}
								else
								{
									dgv_currency.Rows[l].DefaultCellStyle.BackColor = Color.Moccasin;
								}
								dgv_currency.Rows[l].Cells[8].Value = dgv_currency.Rows[l].Cells[8].Value.ToString() + "/" + dataTable3.Rows[m][2].ToString();
							}
						}
					}
					if (chk_bydetails.Checked)
					{
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[2], true);
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], true);
					}
					else if (!chk_bydetails.Checked)
					{
						dgv_currency.DefaultCellStyle.BackColor = Color.White;
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[2], false);
						dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[3], false);
					}
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.BackColor = SystemColors.Control;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.ForeColor = Color.Black;
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Moccasin;
					dgv_currency.Rows[dgv_currency.Rows.Count - 3].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
					dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
				}
				else if (dataTable.Rows.Count == 0)
				{
					dataTable.Clear();
					dgv_currency.DataSource = dataTable;
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[9], false);
					dataAcess.Presentation.GridNavigation.SetAvailable(dgv_currency.Columns[10], false);
				}
				dgv_currency.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message + " in NoPrevAmount_OneByCurrencyReports() function");
			}
		}

		private void text_leav(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
		}

		private void txt_amount_KeyPress(object sender, KeyPressEventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			if (char.IsControl(e.KeyChar))
			{
				return;
			}
			if (char.IsDigit(e.KeyChar) || e.KeyChar == '.')
			{
				if (e.KeyChar != '.' || !textBox.Text.Contains("."))
				{
					ballon.CloseBalloon();
					return;
				}
				e.Handled = true;
				ballon.SetBalloonCaption(textBox, "لايمكن تكرار الفاصلة العشرية");
				ballon.SetBalloonText(textBox, "ارقام فقط");
				ballon.ShowBalloon(textBox);
				dataAcess.Presentation.NativeInputState.Focus(textBox);
			}
			else
			{
				e.Handled = true;
				ballon.SetBalloonCaption(textBox, "ارقام فقط !!");
				ballon.SetBalloonText(textBox, "لايمكن اضافة حروف في هذا الحقل");
				ballon.ShowBalloon(textBox);
				dataAcess.Presentation.NativeInputState.Focus(textBox);
			}
		}

		private void txt_from_acco_number_TextChanged(object sender, EventArgs e)
		{
		}

		private void txt_price_Enter(object sender, EventArgs e)
		{
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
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

		private void m_Opening(object sender, CancelEventArgs e)
		{
		}

		private void chk_notes_CheckedChanged(object sender, EventArgs e)
		{
			if (chk_notes.Checked)
			{
				chk_notes.TextColor = Color.Black;
			}
			else if (!chk_notes.Checked)
			{
				chk_notes.TextColor = Color.DarkGray;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_AccountingReport));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.cmb_statue = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.superTabControl1 = new AccountStatementTabs();
			this.superTabControlPanel2 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.cmb_branch2 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_accounts = new System.Windows.Forms.TextBox();
			this.cmb_OneCurrency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_update = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.btn_Confi = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.cmb_NoPrevAmount = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.button3 = new System.Windows.Forms.Button();
			this.chk_bydetails = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.button5 = new System.Windows.Forms.Button();
			this.lb_accounts = new System.Windows.Forms.ListBox();
			this.txt_from_acco_number = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.dtp_OneSelected2 = new System.Windows.Forms.DateTimePicker();
			this.label2 = new System.Windows.Forms.Label();
			this.cmb_OneShowType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_doc = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dtp_OneSelected = new System.Windows.Forms.DateTimePicker();
			this.superTabItem2 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControlPanel1 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.chk_Brances = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label16 = new System.Windows.Forms.Label();
			this.dtp_selected2 = new System.Windows.Forms.DateTimePicker();
			this.button6 = new System.Windows.Forms.Button();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button8 = new System.Windows.Forms.Button();
			this.cmb_showAccountType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button7 = new System.Windows.Forms.Button();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button2 = new System.Windows.Forms.Button();
			this.cmb_AccountsType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label3 = new System.Windows.Forms.Label();
			this.cmb_madenDain = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label1 = new System.Windows.Forms.Label();
			this.chk_hideEradat = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.chk_showMasrofat = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.superTabItem1 = new DevComponents.DotNetBar.SuperTabItem();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.themenu = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.copy = new System.Windows.Forms.ToolStripMenuItem();
			this.setcolor = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.sum = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
			this.rowIndex = new System.Windows.Forms.ToolStripMenuItem();
			this.colIndex = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
			this.update = new System.Windows.Forms.ToolStripMenuItem();
			this.exchangeMoney = new System.Windows.Forms.ToolStripMenuItem();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.treeView1 = new System.Windows.Forms.TreeView();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.cmb_sorting = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgv_currency = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.chk_notes = new DevComponents.DotNetBar.Controls.CheckBoxX();
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).BeginInit();
			this.superTabControl1.SuspendLayout();
			this.superTabControlPanel2.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.superTabControlPanel1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.themenu.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			base.SuspendLayout();
			this.cmb_statue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_statue.Enabled = false;
			this.cmb_statue.Font = new System.Drawing.Font("Tahoma", 9f);
			this.cmb_statue.FormattingEnabled = true;
			this.cmb_statue.Location = new System.Drawing.Point(437, 61);
			this.cmb_statue.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_statue.Name = "cmb_statue";
			this.cmb_statue.Size = new System.Drawing.Size(951, 26);
			this.cmb_statue.TabIndex = 252;
			this.superTabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.superTabControl1.ControlBox.CloseBox.Name = "";
			this.superTabControl1.ControlBox.MenuBox.Name = "";
			this.superTabControl1.ControlBox.Name = "";
			this.superTabControl1.ControlBox.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[2]
			{
				this.superTabControl1.ControlBox.CloseBox,
				this.superTabControl1.ControlBox.MenuBox
			});
			this.superTabControl1.Controls.Add(this.superTabControlPanel2);
			this.superTabControl1.Controls.Add(this.superTabControlPanel1);
			this.superTabControl1.Location = new System.Drawing.Point(437, 90);
			this.superTabControl1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.superTabControl1.Name = "superTabControl1";
			this.superTabControl1.ReorderTabsEnabled = true;
			this.superTabControl1.SelectedTabFont = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.superTabControl1.SelectedTabIndex = 0;
			this.superTabControl1.Size = new System.Drawing.Size(952, 210);
			this.superTabControl1.TabFont = new System.Drawing.Font("Tahoma", 8f);
			this.superTabControl1.TabIndex = 248;
			this.superTabControl1.Tabs.AddRange(new DevComponents.DotNetBar.BaseItem[2] { this.superTabItem1, this.superTabItem2 });
			this.superTabControl1.Text = "superTabControl1";
			this.superTabControl1.TextAlignment = DevComponents.DotNetBar.eItemAlignment.Far;
			this.superTabControlPanel2.Controls.Add(this.groupBox2);
			this.superTabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel2.Location = new System.Drawing.Point(0, 30);
			this.superTabControlPanel2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.superTabControlPanel2.Name = "superTabControlPanel2";
			this.superTabControlPanel2.Size = new System.Drawing.Size(952, 180);
			this.superTabControlPanel2.TabIndex = 0;
			this.superTabControlPanel2.TabItem = this.superTabItem2;
			this.groupBox2.BackColor = Station_System.Properties.Settings.Default.backColor;
			this.groupBox2.Controls.Add(this.cmb_branch2);
			this.groupBox2.Controls.Add(this.cmb_accounts);
			this.groupBox2.Controls.Add(this.cmb_OneCurrency);
			this.groupBox2.Controls.Add(this.btn_update);
			this.groupBox2.Controls.Add(this.button1);
			this.groupBox2.Controls.Add(this.btn_Confi);
			this.groupBox2.Controls.Add(this.button4);
			this.groupBox2.Controls.Add(this.chk_notes);
			this.groupBox2.Controls.Add(this.cmb_NoPrevAmount);
			this.groupBox2.Controls.Add(this.button3);
			this.groupBox2.Controls.Add(this.chk_bydetails);
			this.groupBox2.Controls.Add(this.button5);
			this.groupBox2.Controls.Add(this.lb_accounts);
			this.groupBox2.Controls.Add(this.txt_from_acco_number);
			this.groupBox2.Controls.Add(this.dtp_OneSelected2);
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.cmb_OneShowType);
			this.groupBox2.Controls.Add(this.cmb_doc);
			this.groupBox2.Controls.Add(this.dtp_OneSelected);
			this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox2.Location = new System.Drawing.Point(0, 0);
			this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Size = new System.Drawing.Size(952, 180);
			this.groupBox2.TabIndex = 0;
			this.groupBox2.TabStop = false;
			this.cmb_branch2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_branch2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_branch2.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_branch2.DisplayMember = "Text";
			this.cmb_branch2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_branch2.Enabled = false;
			this.cmb_branch2.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_branch2.FocusHighlightEnabled = true;
			this.cmb_branch2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_branch2.ForeColor = System.Drawing.Color.Black;
			this.cmb_branch2.FormattingEnabled = true;
			this.cmb_branch2.ItemHeight = 19;
			this.cmb_branch2.Location = new System.Drawing.Point(744, 30);
			this.cmb_branch2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branch2.Name = "cmb_branch2";
			this.cmb_branch2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch2.Size = new System.Drawing.Size(195, 25);
			this.cmb_branch2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch2.TabIndex = 1026;
			this.cmb_branch2.SelectedIndexChanged += new System.EventHandler(cmb_branch2_SelectedIndexChanged);
			this.cmb_accounts.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_accounts.Location = new System.Drawing.Point(5, 31);
			this.cmb_accounts.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_accounts.Name = "cmb_accounts";
			this.cmb_accounts.Size = new System.Drawing.Size(335, 24);
			this.cmb_accounts.TabIndex = 1025;
			this.cmb_accounts.TextChanged += new System.EventHandler(cmb_accounts_TextChanged_1);
			this.cmb_accounts.DoubleClick += new System.EventHandler(cmb_accounts_DoubleClick);
			this.cmb_accounts.Enter += new System.EventHandler(cmb_accounts_Enter_3);
			this.cmb_accounts.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown_2);
			this.cmb_accounts.Leave += new System.EventHandler(cmb_accounts_Leave_1);
			this.cmb_OneCurrency.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_OneCurrency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_OneCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_OneCurrency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_OneCurrency.FocusHighlightEnabled = true;
			this.cmb_OneCurrency.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_OneCurrency.FormattingEnabled = true;
			this.cmb_OneCurrency.ItemHeight = 19;
			this.cmb_OneCurrency.Location = new System.Drawing.Point(553, 30);
			this.cmb_OneCurrency.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_OneCurrency.Name = "cmb_OneCurrency";
			this.cmb_OneCurrency.Size = new System.Drawing.Size(188, 25);
			this.cmb_OneCurrency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_OneCurrency.TabIndex = 1015;
			this.cmb_OneCurrency.SelectedIndexChanged += new System.EventHandler(cmb_OneCurrency_SelectedIndexChanged);
			this.cmb_OneCurrency.SelectedValueChanged += new System.EventHandler(cmb_OneCurrency_SelectedValueChanged);
			this.cmb_OneCurrency.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_OneCurrency.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.cmb_OneCurrency.Leave += new System.EventHandler(cmb_OneCurrency_Leave);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btn_update.Image = Station_System.Properties.Resources.Zoom;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(441, 134);
			this.btn_update.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(142, 39);
			this.btn_update.TabIndex = 1024;
			this.btn_update.Text = "تعديل المستند";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(button9_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(841, 134);
			this.button1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(98, 39);
			this.button1.TabIndex = 11;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.btn_Confi.Enabled = false;
			this.btn_Confi.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btn_Confi.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_Confi.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_Confi.Location = new System.Drawing.Point(552, 88);
			this.btn_Confi.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.btn_Confi.Name = "btn_Confi";
			this.btn_Confi.Size = new System.Drawing.Size(189, 29);
			this.btn_Confi.TabIndex = 1022;
			this.btn_Confi.Text = "مطـــــــــابقة";
			this.btn_Confi.UseVisualStyleBackColor = true;
			this.btn_Confi.Click += new System.EventHandler(btn_Confi_Click);
			this.button4.Font = new System.Drawing.Font("Tahoma", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button4.Image = (System.Drawing.Image)resources.GetObject("button4.Image");
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(584, 134);
			this.button4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(130, 39);
			this.button4.TabIndex = 88;
			this.button4.Text = "طباعة المحدد";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click);
			this.cmb_NoPrevAmount.AutoSize = true;
			this.cmb_NoPrevAmount.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.cmb_NoPrevAmount.Enabled = false;
			this.cmb_NoPrevAmount.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_NoPrevAmount.Location = new System.Drawing.Point(816, 82);
			this.cmb_NoPrevAmount.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_NoPrevAmount.Name = "cmb_NoPrevAmount";
			this.cmb_NoPrevAmount.Size = new System.Drawing.Size(123, 20);
			this.cmb_NoPrevAmount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_NoPrevAmount.TabIndex = 1021;
			this.cmb_NoPrevAmount.Text = "بدون رصيد سابق";
			this.cmb_NoPrevAmount.TextColor = System.Drawing.Color.DarkGray;
			this.cmb_NoPrevAmount.CheckedChanged += new System.EventHandler(cmb_NoPrevAmount_CheckedChanged);
			this.button3.Font = new System.Drawing.Font("Tahoma", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button3.Image = (System.Drawing.Image)resources.GetObject("button3.Image");
			this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button3.Location = new System.Drawing.Point(715, 134);
			this.button3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(125, 39);
			this.button3.TabIndex = 77;
			this.button3.Text = "طباعة الكل";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click_1);
			this.chk_bydetails.AutoSize = true;
			this.chk_bydetails.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_bydetails.Checked = true;
			this.chk_bydetails.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chk_bydetails.CheckValue = "Y";
			this.chk_bydetails.Enabled = false;
			this.chk_bydetails.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_bydetails.Location = new System.Drawing.Point(816, 60);
			this.chk_bydetails.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.chk_bydetails.Name = "chk_bydetails";
			this.chk_bydetails.Size = new System.Drawing.Size(123, 20);
			this.chk_bydetails.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_bydetails.TabIndex = 1020;
			this.chk_bydetails.Text = "مع رصيد تفصيلي";
			this.chk_bydetails.TextColor = System.Drawing.Color.Black;
			this.chk_bydetails.Click += (s,e) => singleBalanceManuallyDisabled = !chk_bydetails.Checked;
			this.chk_bydetails.CheckedChanged += new System.EventHandler(chk_bydetails_CheckedChanged);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(350, 134);
			this.button5.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(90, 39);
			this.button5.TabIndex = 553;
			this.button5.Text = "خروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.lb_accounts.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lb_accounts.FormattingEnabled = true;
			this.lb_accounts.ItemHeight = 16;
			this.lb_accounts.Location = new System.Drawing.Point(5, 56);
			this.lb_accounts.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.lb_accounts.Name = "lb_accounts";
			this.lb_accounts.ScrollAlwaysVisible = true;
			this.lb_accounts.Size = new System.Drawing.Size(335, 116);
			this.lb_accounts.TabIndex = 1019;
			this.lb_accounts.Click += new System.EventHandler(lb_accounts_Click);
			this.lb_accounts.SelectedIndexChanged += new System.EventHandler(lb_accounts_SelectedIndexChanged_1);
			this.lb_accounts.SelectedValueChanged += new System.EventHandler(lb_accounts_SelectedValueChanged);
			this.lb_accounts.DoubleClick += new System.EventHandler(lb_accounts_DoubleClick);
			this.lb_accounts.Enter += new System.EventHandler(lb_accounts_Enter);
			this.lb_accounts.KeyDown += new System.Windows.Forms.KeyEventHandler(lb_accounts_KeyDown);
			this.lb_accounts.KeyPress += new System.Windows.Forms.KeyPressEventHandler(lb_accounts_KeyPress);
			this.lb_accounts.Leave += new System.EventHandler(lb_accounts_Leave);
			this.txt_from_acco_number.Border.Class = "TextBoxBorder";
			this.txt_from_acco_number.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_from_acco_number.Enabled = false;
			this.txt_from_acco_number.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_from_acco_number.Location = new System.Drawing.Point(567, 13);
			this.txt_from_acco_number.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.txt_from_acco_number.Multiline = true;
			this.txt_from_acco_number.Name = "txt_from_acco_number";
			this.txt_from_acco_number.PreventEnterBeep = true;
			this.txt_from_acco_number.Size = new System.Drawing.Size(138, 20);
			this.txt_from_acco_number.TabIndex = 2;
			this.txt_from_acco_number.TabStop = false;
			this.txt_from_acco_number.Visible = false;
			this.txt_from_acco_number.TextChanged += new System.EventHandler(txt_from_acco_number_TextChanged);
			this.txt_from_acco_number.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_from_acco_number.Leave += new System.EventHandler(text_leav);
			this.dtp_OneSelected2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_OneSelected2.Location = new System.Drawing.Point(350, 92);
			this.dtp_OneSelected2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.dtp_OneSelected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_OneSelected2.Name = "dtp_OneSelected2";
			this.dtp_OneSelected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_OneSelected2.Size = new System.Drawing.Size(198, 24);
			this.dtp_OneSelected2.TabIndex = 1018;
			this.dtp_OneSelected2.Visible = false;
			this.dtp_OneSelected2.ValueChanged += new System.EventHandler(dtp_OneSelected2_ValueChanged);
			this.dtp_OneSelected2.Enter += new System.EventHandler(dtp_OneSelected2_Enter);
			this.dtp_OneSelected2.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = System.Drawing.Color.Black;
			this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label2.Location = new System.Drawing.Point(241, 13);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(99, 17);
			this.label2.TabIndex = 1011;
			this.label2.Text = "الحـســــــــــاب";
			this.cmb_OneShowType.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_OneShowType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_OneShowType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_OneShowType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_OneShowType.FocusHighlightEnabled = true;
			this.cmb_OneShowType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_OneShowType.FormattingEnabled = true;
			this.cmb_OneShowType.ItemHeight = 19;
			this.cmb_OneShowType.Location = new System.Drawing.Point(553, 60);
			this.cmb_OneShowType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_OneShowType.Name = "cmb_OneShowType";
			this.cmb_OneShowType.Size = new System.Drawing.Size(188, 25);
			this.cmb_OneShowType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_OneShowType.TabIndex = 1017;
			this.cmb_OneShowType.SelectedIndexChanged += new System.EventHandler(cmb_OneShowType_SelectedIndexChanged_1);
			this.cmb_OneShowType.SelectedValueChanged += new System.EventHandler(cmb_OneShowType_SelectedValueChanged);
			this.cmb_OneShowType.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_OneShowType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.cmb_OneShowType.Leave += new System.EventHandler(cmb_OneCurrency_Leave);
			this.cmb_doc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_doc.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_doc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_doc.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_doc.FocusHighlightEnabled = true;
			this.cmb_doc.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_doc.FormattingEnabled = true;
			this.cmb_doc.ItemHeight = 19;
			this.cmb_doc.Location = new System.Drawing.Point(350, 30);
			this.cmb_doc.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_doc.Name = "cmb_doc";
			this.cmb_doc.Size = new System.Drawing.Size(198, 25);
			this.cmb_doc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_doc.TabIndex = 1015;
			this.cmb_doc.SelectedIndexChanged += new System.EventHandler(cmb_doc_SelectedIndexChanged);
			this.cmb_doc.SelectedValueChanged += new System.EventHandler(cmb_OneCurrency_SelectedValueChanged);
			this.cmb_doc.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_doc.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.cmb_doc.Leave += new System.EventHandler(cmb_OneCurrency_Leave);
			this.dtp_OneSelected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_OneSelected.Location = new System.Drawing.Point(350, 61);
			this.dtp_OneSelected.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.dtp_OneSelected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_OneSelected.Name = "dtp_OneSelected";
			this.dtp_OneSelected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_OneSelected.Size = new System.Drawing.Size(198, 24);
			this.dtp_OneSelected.TabIndex = 1016;
			this.dtp_OneSelected.ValueChanged += new System.EventHandler(dtp_OneSelected_ValueChanged);
			this.dtp_OneSelected.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_accounts_KeyDown);
			this.superTabItem2.AttachedControl = this.superTabControlPanel2;
			this.superTabItem2.GlobalItem = false;
			this.superTabItem2.Name = "superTabItem2";
			this.superTabItem2.Text = "حساب واحد";
			this.superTabItem2.Click += new System.EventHandler(superTabItem2_Click);
			this.superTabControlPanel1.Controls.Add(this.groupBox1);
			this.superTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel1.Location = new System.Drawing.Point(0, 30);
			this.superTabControlPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.superTabControlPanel1.Name = "superTabControlPanel1";
			this.superTabControlPanel1.Size = new System.Drawing.Size(952, 180);
			this.superTabControlPanel1.TabIndex = 1;
			this.superTabControlPanel1.TabItem = this.superTabItem1;
			this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.groupBox1.BackColor = Station_System.Properties.Settings.Default.backColor;
			this.groupBox1.Controls.Add(this.chk_Brances);
			this.groupBox1.Controls.Add(this.cmb_branch);
			this.groupBox1.Controls.Add(this.label16);
			this.groupBox1.Controls.Add(this.dtp_selected2);
			this.groupBox1.Controls.Add(this.button6);
			this.groupBox1.Controls.Add(this.cmb_currency);
			this.groupBox1.Controls.Add(this.button8);
			this.groupBox1.Controls.Add(this.cmb_showAccountType);
			this.groupBox1.Controls.Add(this.button7);
			this.groupBox1.Controls.Add(this.cmb_showType);
			this.groupBox1.Controls.Add(this.button2);
			this.groupBox1.Controls.Add(this.cmb_AccountsType);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.cmb_madenDain);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.chk_hideEradat);
			this.groupBox1.Controls.Add(this.chk_showMasrofat);
			this.groupBox1.Controls.Add(this.dtp_selected);
			this.groupBox1.Location = new System.Drawing.Point(0, 0);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(966, 185);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.chk_Brances.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.chk_Brances.AutoSize = true;
			this.chk_Brances.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_Brances.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_Brances.Location = new System.Drawing.Point(253, 97);
			this.chk_Brances.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.chk_Brances.Name = "chk_Brances";
			this.chk_Brances.Size = new System.Drawing.Size(150, 20);
			this.chk_Brances.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_Brances.TabIndex = 1014;
			this.chk_Brances.Text = "تجميع حسابات الفروع";
			this.chk_Brances.TextColor = System.Drawing.Color.DarkGray;
			this.chk_Brances.CheckedChanged += new System.EventHandler(cmb_sorting_CheckedChanged);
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
			this.cmb_branch.Location = new System.Drawing.Point(645, 38);
			this.cmb_branch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch.Size = new System.Drawing.Size(294, 25);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1016;
			this.cmb_branch.SelectedIndexChanged += new System.EventHandler(cmb_branch_SelectedIndexChanged);
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = System.Drawing.Color.Black;
			this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label16.Location = new System.Drawing.Point(875, 15);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(64, 17);
			this.label16.TabIndex = 1017;
			this.label16.Text = "الفـــــــرع";
			this.dtp_selected2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected2.Location = new System.Drawing.Point(25, 95);
			this.dtp_selected2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.dtp_selected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected2.Name = "dtp_selected2";
			this.dtp_selected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected2.Size = new System.Drawing.Size(215, 24);
			this.dtp_selected2.TabIndex = 1015;
			this.dtp_selected2.Visible = false;
			this.dtp_selected2.ValueChanged += new System.EventHandler(dtp_selected2_ValueChanged);
			this.dtp_selected2.Enter += new System.EventHandler(dtp_selected2_Enter);
			this.dtp_selected2.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button6.Image = (System.Drawing.Image)resources.GetObject("button6.Image");
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(672, 131);
			this.button6.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(130, 39);
			this.button6.TabIndex = 77;
			this.button6.Text = "طباعة الكل";
			this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(button6_Click);
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmb_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency.FocusHighlightEnabled = true;
			this.cmb_currency.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 19;
			this.cmb_currency.Location = new System.Drawing.Point(25, 35);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.Size = new System.Drawing.Size(215, 25);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 1014;
			this.cmb_currency.SelectedIndexChanged += new System.EventHandler(cmb_AccountsType_SelectedIndexChanged_1);
			this.cmb_currency.SelectedValueChanged += new System.EventHandler(cmb_currency_SelectedValueChanged);
			this.cmb_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button8.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button8.Image = Station_System.Properties.Resources.Sync1;
			this.button8.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button8.Location = new System.Drawing.Point(809, 131);
			this.button8.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(130, 39);
			this.button8.TabIndex = 11;
			this.button8.Text = "تحــــديث";
			this.button8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button8.UseVisualStyleBackColor = true;
			this.button8.Click += new System.EventHandler(button8_Click);
			this.cmb_showAccountType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showAccountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_showAccountType.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.cmb_showAccountType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_showAccountType.FocusHighlightEnabled = true;
			this.cmb_showAccountType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_showAccountType.FormattingEnabled = true;
			this.cmb_showAccountType.ItemHeight = 22;
			this.cmb_showAccountType.Location = new System.Drawing.Point(255, 35);
			this.cmb_showAccountType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_showAccountType.Name = "cmb_showAccountType";
			this.cmb_showAccountType.PopupCloseButtonVisible = false;
			this.cmb_showAccountType.PreservePopupSize = false;
			this.cmb_showAccountType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_showAccountType.Size = new System.Drawing.Size(363, 28);
			this.cmb_showAccountType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_showAccountType.TabIndex = 1014;
			this.cmb_showAccountType.SelectedIndexChanged += new System.EventHandler(cmb_AccountsType_SelectedIndexChanged_1);
			this.cmb_showAccountType.SelectedValueChanged += new System.EventHandler(cmb_showAccountType_SelectedValueChanged);
			this.cmb_showAccountType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button7.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button7.Image = (System.Drawing.Image)resources.GetObject("button7.Image");
			this.button7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button7.Location = new System.Drawing.Point(534, 131);
			this.button7.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(130, 39);
			this.button7.TabIndex = 88;
			this.button7.Text = "طباعة المحدد";
			this.button7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button7.UseVisualStyleBackColor = true;
			this.button7.Click += new System.EventHandler(button7_Click);
			this.cmb_showType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showType.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmb_showType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_showType.FocusHighlightEnabled = true;
			this.cmb_showType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.ItemHeight = 19;
			this.cmb_showType.Location = new System.Drawing.Point(255, 66);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(148, 25);
			this.cmb_showType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_showType.TabIndex = 1014;
			this.cmb_showType.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged_1);
			this.cmb_showType.SelectedValueChanged += new System.EventHandler(cmb_showType_SelectedValueChanged);
			this.cmb_showType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.button2.Image = Station_System.Properties.Resources.Exit;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(399, 131);
			this.button2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(130, 39);
			this.button2.TabIndex = 553;
			this.button2.Text = "خـــروج";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.cmb_AccountsType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_AccountsType.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmb_AccountsType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_AccountsType.FocusHighlightEnabled = true;
			this.cmb_AccountsType.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_AccountsType.FormattingEnabled = true;
			this.cmb_AccountsType.ItemHeight = 19;
			this.cmb_AccountsType.Location = new System.Drawing.Point(407, 66);
			this.cmb_AccountsType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_AccountsType.Name = "cmb_AccountsType";
			this.cmb_AccountsType.Size = new System.Drawing.Size(211, 25);
			this.cmb_AccountsType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_AccountsType.TabIndex = 1014;
			this.cmb_AccountsType.SelectedValueChanged += new System.EventHandler(cmb_AccountsType_SelectedValueChanged_1);
			this.cmb_AccountsType.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = System.Drawing.Color.Black;
			this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label3.Location = new System.Drawing.Point(176, 14);
			this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(64, 17);
			this.label3.TabIndex = 212;
			this.label3.Text = "العمـــــلة";
			this.cmb_madenDain.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_madenDain.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_madenDain.FocusHighlightEnabled = true;
			this.cmb_madenDain.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_madenDain.ItemHeight = 19;
			this.cmb_madenDain.Location = new System.Drawing.Point(762, 66);
			this.cmb_madenDain.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_madenDain.Name = "cmb_madenDain";
			this.cmb_madenDain.Size = new System.Drawing.Size(177, 25);
			this.cmb_madenDain.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_madenDain.TabIndex = 1014;
			this.cmb_madenDain.SelectedIndexChanged += new System.EventHandler(cmb_AccountsType_SelectedIndexChanged_1);
			this.cmb_madenDain.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(486, 14);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(132, 17);
			this.label1.TabIndex = 1011;
			this.label1.Text = "نـــــــــــــــوع الكشف";
			this.chk_hideEradat.AutoSize = true;
			this.chk_hideEradat.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_hideEradat.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_hideEradat.Location = new System.Drawing.Point(445, 97);
			this.chk_hideEradat.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.chk_hideEradat.Name = "chk_hideEradat";
			this.chk_hideEradat.Size = new System.Drawing.Size(173, 20);
			this.chk_hideEradat.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_hideEradat.TabIndex = 1013;
			this.chk_hideEradat.Text = "اخفاء المصروفات والايرادات";
			this.chk_hideEradat.TextColor = System.Drawing.Color.DarkGray;
			this.chk_hideEradat.CheckedChanged += new System.EventHandler(checkBoxX1_CheckedChanged);
			this.chk_showMasrofat.AutoSize = true;
			this.chk_showMasrofat.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_showMasrofat.Checked = true;
			this.chk_showMasrofat.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chk_showMasrofat.CheckValue = "Y";
			this.chk_showMasrofat.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_showMasrofat.Location = new System.Drawing.Point(665, 97);
			this.chk_showMasrofat.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.chk_showMasrofat.Name = "chk_showMasrofat";
			this.chk_showMasrofat.Size = new System.Drawing.Size(274, 20);
			this.chk_showMasrofat.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_showMasrofat.TabIndex = 1013;
			this.chk_showMasrofat.Text = " عرض تفاصيل المصروفات والايرادات والفوارق \r\n";
			this.chk_showMasrofat.TextColor = System.Drawing.Color.Black;
			this.chk_showMasrofat.CheckedChanged += new System.EventHandler(checkBoxX1_CheckedChanged);
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_selected.Location = new System.Drawing.Point(25, 66);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(215, 24);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.ValueChanged += new System.EventHandler(dtp_selected_ValueChanged);
			this.dtp_selected.KeyDown += new System.Windows.Forms.KeyEventHandler(cmb_showAccountType_KeyDown);
			this.superTabItem1.AttachedControl = this.superTabControlPanel1;
			this.superTabItem1.GlobalItem = false;
			this.superTabItem1.Name = "superTabItem1";
			this.superTabItem1.Text = "كافة الحسابات";
			this.superTabItem1.Click += new System.EventHandler(superTabItem1_Click);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.themenu.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.themenu.ImageScalingSize = new System.Drawing.Size(22, 22);
			this.themenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.copy, this.setcolor, this.toolStripSeparator1, this.sum, this.toolStripSeparator2, this.rowIndex, this.colIndex, this.toolStripSeparator3, this.update, this.exchangeMoney });
			this.themenu.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Table;
			this.themenu.Name = "m";
			this.themenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
			this.themenu.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.themenu.Size = new System.Drawing.Size(317, 200);
			this.themenu.Opening += new System.ComponentModel.CancelEventHandler(m_Opening);
			this.copy.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.copy.Name = "copy";
			this.copy.ShortcutKeyDisplayString = "Ctrl + C";
			this.copy.ShortcutKeys = System.Windows.Forms.Keys.C | System.Windows.Forms.Keys.Control;
			this.copy.Size = new System.Drawing.Size(316, 24);
			this.copy.Text = "نســــــخ";
			this.setcolor.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.setcolor.Name = "setcolor";
			this.setcolor.ShortcutKeyDisplayString = "Space  or  Ctrl+D";
			this.setcolor.Size = new System.Drawing.Size(316, 24);
			this.setcolor.Text = "وضع علامة للصف";
			this.toolStripSeparator1.AutoSize = false;
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new System.Drawing.Size(313, 6);
			this.sum.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.sum.Name = "sum";
			this.sum.ShortcutKeyDisplayString = "Ctrl+S";
			this.sum.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
			this.sum.Size = new System.Drawing.Size(316, 24);
			this.sum.Text = "اجمالي المحــــــدد";
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new System.Drawing.Size(313, 6);
			this.rowIndex.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.rowIndex.Name = "rowIndex";
			this.rowIndex.Size = new System.Drawing.Size(316, 24);
			this.rowIndex.Text = "عرض رقم الصـــــف";
			this.colIndex.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.colIndex.Name = "colIndex";
			this.colIndex.Size = new System.Drawing.Size(316, 24);
			this.colIndex.Text = "عرض رقم العمــــود";
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			this.toolStripSeparator3.Size = new System.Drawing.Size(313, 6);
			this.update.Name = "update";
			this.update.Size = new System.Drawing.Size(316, 24);
			this.update.Text = "تعديل المستند";
			this.exchangeMoney.Name = "exchangeMoney";
			this.exchangeMoney.Size = new System.Drawing.Size(316, 24);
			this.exchangeMoney.Text = "مصارفة المبلغ";
			this.groupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox3.BackColor = Station_System.Properties.Settings.Default.backColor;
			this.groupBox3.Controls.Add(this.treeView1);
			this.groupBox3.Controls.Add(this.cmb_sorting);
			this.groupBox3.Controls.Add(this.panelEx2);
			this.groupBox3.Controls.Add(this.superTabControl1);
			this.groupBox3.Controls.Add(this.cmb_statue);
			this.groupBox3.Location = new System.Drawing.Point(152, 3);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(1407, 346);
			this.groupBox3.TabIndex = 256;
			this.groupBox3.TabStop = false;
			this.treeView1.CheckBoxes = true;
			this.treeView1.ImageIndex = 0;
			this.treeView1.ImageList = this.imageList1;
			this.treeView1.Location = new System.Drawing.Point(5, 58);
			this.treeView1.Name = "treeView1";
			this.treeView1.SelectedImageIndex = 0;
			this.treeView1.Size = new System.Drawing.Size(427, 282);
			this.treeView1.TabIndex = 1018;
			this.treeView1.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(treeView1_AfterCheck);
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "folder.ico");
			this.imageList1.Images.SetKeyName(1, "folder-hd-png-wallpaper-folder-hd-2-by-jackxan-512.png");
			this.cmb_sorting.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_sorting.AutoSize = true;
			this.cmb_sorting.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.cmb_sorting.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_sorting.Location = new System.Drawing.Point(1224, 306);
			this.cmb_sorting.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_sorting.Name = "cmb_sorting";
			this.cmb_sorting.Size = new System.Drawing.Size(152, 20);
			this.cmb_sorting.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_sorting.TabIndex = 1014;
			this.cmb_sorting.Text = "السماح بالفرز والترتيب";
			this.cmb_sorting.TextColor = System.Drawing.Color.DarkGray;
			this.cmb_sorting.CheckedChanged += new System.EventHandler(cmb_sorting_CheckedChanged);
			this.panelEx2.CanvasColor = System.Drawing.Color.FromArgb(191, 219, 255);
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 18);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(1403, 34);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.Alpha = 170;
			this.panelEx2.Style.BackColor1.Color = System.Drawing.Color.FromArgb(191, 219, 255);
			this.panelEx2.Style.BackColor2.Color = System.Drawing.Color.FromArgb(191, 219, 255);
			this.panelEx2.Style.BackgroundImageAlpha = 30;
			this.panelEx2.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx2.Style.ForeColor.Color = System.Drawing.Color.Navy;
			this.panelEx2.Style.GradientAngle = 255;
			this.panelEx2.Style.UseMnemonic = false;
			this.panelEx2.TabIndex = 237;
			this.panelEx2.Text = "كشـــــــــــــف حســـــاب";
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.Azure;
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox3, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1710, 582);
			this.tableLayoutPanel1.TabIndex = 1016;
			this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(tableLayoutPanel1_Paint);
			this.dgv_currency.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgv_currency.BackgroundColor = System.Drawing.Color.Azure;
			this.dgv_currency.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 7, 0, 7);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_currency.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
			this.dgv_currency.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv_currency.Location = new System.Drawing.Point(3, 355);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dgv_currency.RowTemplate.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
			this.dgv_currency.RowTemplate.Height = 26;
			this.dgv_currency.Size = new System.Drawing.Size(1704, 224);
			this.dgv_currency.TabIndex = 1029;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.ColumnSortModeChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(dgv_currency_ColumnSortModeChanged);
			this.dgv_currency.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(dgv_currency_SortCompare);
			this.dgv_currency.Sorted += new System.EventHandler(dgv_currency_Sorted);
			this.dgv_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(dgv_currency_KeyDown);
			this.dgv_currency.MouseClick += new System.Windows.Forms.MouseEventHandler(dgv_currency_MouseClick);
			this.chk_notes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.chk_notes.AutoSize = true;
			this.chk_notes.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_notes.Checked = true;
			this.chk_notes.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chk_notes.CheckValue = "Y";
			this.chk_notes.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_notes.Location = new System.Drawing.Point(796, 106);
			this.chk_notes.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.chk_notes.Name = "chk_notes";
			this.chk_notes.Size = new System.Drawing.Size(143, 20);
			this.chk_notes.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_notes.TabIndex = 1021;
			this.chk_notes.Text = "عرض تفاصيل الفواتير";
			this.chk_notes.TextColor = System.Drawing.Color.Black;
			this.chk_notes.CheckedChanged += new System.EventHandler(chk_notes_CheckedChanged);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1710, 582);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			base.Name = "frm_AccountingReport";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "تقرير كشف حساب";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.Activated += new System.EventHandler(frm_AccountingReport_Activated);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_AccountingReport_FormClosing);
			base.Load += new System.EventHandler(frm_AccountingReport_Load);
			base.Shown += new System.EventHandler(frm_AccountingReport_Shown);
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).EndInit();
			this.superTabControl1.ResumeLayout(false);
			this.superTabControlPanel2.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.superTabControlPanel1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.themenu.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			base.ResumeLayout(false);
			InitializeResponsiveLayout();
		}
	}
}

