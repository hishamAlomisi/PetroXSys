using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using DevComponents.Editors;
using Microsoft.Reporting.WinForms;
using Station_System.BL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;
using dataAcess.classes;

namespace Station_System.PL
{
	public class frm_accounts : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();
		private bool refreshingDirectory;

		private string acco_id;

		private static frm_accounts frms;

		public int frm_typeAdd;

		private string Ser = "proc";

		private DataTable dts = new DataTable();

		private DataTable dtRows = new DataTable();

		private DataTable dt_generalaccounts = new DataTable();

		private Cls_Permissions per = new Cls_Permissions();

		private cls_login bl1 = new cls_login();

		private int x;

		private int z;

		private int y;

		private TreeNode tree;

		private string result;

		private string counts;

		private DataTable dtCh = new DataTable();

		private int accountsCount = 1;

		private int[] array1 = new int[14];

		private DataTable dtISExesit = new DataTable();

		private int xm;

		private int xm2;

		private DataTable dt35;

		private string colName;

		private string cellsValue;

		private string cellsNewValues;

		private string rowsIndex;

		private DataTable dtsd = new DataTable();

		private CultureInfo culturez = new CultureInfo("en-US");

		private string accountCurrentId;

		private string accountType;

		private string fathername;

		private string accountNumber;

		private string accoUpdate = "0";

		private ReportDataSource rs = new ReportDataSource();

		private int click = 1;

		private int clickSecond;

		private DataTable checks = new DataTable();

		private string accoType;

		private IContainer components;

		private TreeView treeView1;

		private ImageList imageList1;

		private Button button5;

		private Button button4;

		private Button button1;

		private Button button3;

		private Button btn_delete;

		private Button button2;

		private Button btn_update;

		private Button btn_add;

		private ComboItem comboItem3;

		private ComboItem comboItem4;

		private ComboItem comboItem5;

		private ComboItem comboItem1;

		private ComboItem comboItem2;

		private GroupBox groupBox1;

		private PanelEx panelEx2;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private GroupBox groupBox2;

		private Label label13;

		private Label label11;

		private Label label7;

		private Label label1;

		private Label label14;

		private TableLayoutPanel tableLayoutPanel1;

		private ComboBoxEx cmb_branch;

		private Label label23;

		private DataGridViewX dgv_accounts;

		public ComboBoxEx cmb_g_accounts;

		public ComboBoxEx cmb_acco_refrences;

		public ComboBoxEx cmb_acco_type;

		public TextBoxX txt_acco_name;

		public TextBoxX txt_acco_id;

		public static frm_accounts get_frm_accounts
		{
			get
			{
				if (frms == null)
				{
					frms = new frm_accounts();
					frms.FormClosed += frm_formclosed;
				}
				return frms;
			}
		}

		public frm_accounts()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, LoadDirectoryRecords, dgv_accounts);
			dataAcess.Presentation.AccountDirectoryUpdates.Watch(this, RefreshDirectory);
			layoutSettings.checkTableLay(this);
			InitializeForOpening(() => frms = this);
		}

        private void InstallAccountLayout()
        {
            var header = new TableLayoutPanel { ColumnCount = 2, RowCount = 3, RightToLeft = RightToLeft.Yes };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            for (int row = 0; row < 3; row++) header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelEx2.Dock = DockStyle.Top;
            header.Controls.Add(panelEx2, 0, 0);
            header.SetColumnSpan(panelEx2, 2);

            var fields = new TableLayoutPanel { Name = "accountFields", Tag = "PetroX.MenuFields", ColumnCount = 1, RowCount = 5,
                Dock = DockStyle.Top, CellBorderStyle = TableLayoutPanelCellBorderStyle.Single, Margin = new System.Windows.Forms.Padding(2) };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Control[] labels = { label13, label11, label14, label1, label7 };
            Control[] inputs = { cmb_g_accounts, txt_acco_name, txt_acco_id, cmb_acco_type, cmb_acco_refrences };
            for (int row = 0; row < inputs.Length; row++)
            {
                var pair = inputs[row] is ComboBox
                    ? (PetroXLabeledField)new PetroXComboField(labels[row], new[] { inputs[row] })
                    : new PetroXTextField(labels[row], new[] { inputs[row] });
                pair.Dock = DockStyle.Top;
                fields.Controls.Add(pair, 0, row);
            }
            header.Controls.Add(fields, 0, 1);

            var actions = new AccountActionRows { Name = "accountActions", ColumnCount = 4, RowCount = 2,
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = fields.Margin, CellBorderStyle = TableLayoutPanelCellBorderStyle.Single };
            for (int col = 0; col < 4; col++) actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            Control[] buttons = { btn_add, btn_update, btn_delete, button1, button2, button3, button4, button5 };
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Dock = DockStyle.Fill;
                actions.Controls.Add(buttons[i], i % 4, i / 4);
            }
            header.Controls.Add(actions, 0, 2);
            var treeFrame = new AccountTreeFrame { Dock = DockStyle.Fill, Margin = fields.Margin, BorderStyle = BorderStyle.FixedSingle };
            treeView1.BorderStyle = BorderStyle.None;
            treeFrame.Controls.Add(treeView1);
            header.Controls.Add(treeFrame, 1, 1);
            header.SetRowSpan(treeFrame, 2);
            Controls.Remove(tableLayoutPanel1);
            PetroXMenuLayout.InstallLegacy(this, header, dgv_accounts, 960);
            tableLayoutPanel1.Dispose();
        }

        internal sealed class AccountActionRows : TableLayoutPanel
        {
            internal void FitRows()
            {
                int height = Controls.Cast<Control>().Select(b => Math.Max(b.MinimumSize.Height, b.GetPreferredSize(Size.Empty).Height)
                    + b.Margin.Vertical).DefaultIfEmpty(1).Max();
                AutoSize = false;
                while (RowStyles.Count < 2) RowStyles.Add(new RowStyle());
                foreach (RowStyle style in RowStyles) { style.SizeType = SizeType.Absolute; style.Height = height; }
                Height = 2 * height + 3 + Padding.Vertical;
            }
            public override Size GetPreferredSize(Size proposedSize) { return new Size(proposedSize.Width, Height); }
        }

        private sealed class AccountTreeFrame : Panel
        {
            public override Size GetPreferredSize(Size proposedSize) { return new Size(1, 1); }
        }

		public void AddNew()
		{
			dtCh = new DataTable();
			if (txt_acco_id.Enabled)
			{
				AddNewByAccoNumber();
				return;
			}
			try
			{
				if (cmb_g_accounts.SelectedIndex <= -1)
				{
					MessageBox.Show("خطأ في اختيار حساب الاب", "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_g_accounts);
					return;
				}
				if (!(txt_acco_name.Text != "") || cmb_acco_refrences.SelectedIndex <= -1 || cmb_acco_type.SelectedIndex <= -1 || cmb_g_accounts.SelectedIndex <= -1 || !(cmb_g_accounts.Text != ""))
				{
					MessageBox.Show("يجب تعبئة كافة الحقول", "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				DataTable dataTable = new DataTable();
				try
				{
					dataTable = Requests.getData("select count(*)+" + accountsCount + " as count from tblaccounts where fathernumber=" + cmb_g_accounts.SelectedValue.ToString());
					if (dataTable.Rows.Count > 0)
					{
						counts = dataTable.Rows[0][0].ToString();
					}
					dtCh = Requests.getData("select * from tblaccounts where accountnumber=" + cmb_g_accounts.SelectedValue.ToString() + counts);
				}
				catch
				{
				}
				if (dtCh.Rows.Count != 0)
				{
					txt_acco_id.Enabled = false;
					accountsCount++;
					AddNew();
					return;
				}
				string[] array = new string[7]
				{
					cmb_g_accounts.SelectedValue.ToString(),
					txt_acco_name.Text,
					cmb_g_accounts.SelectedValue.ToString() + counts,
					cmb_acco_type.Text,
					cmb_acco_refrences.Text,
					null,
					null
				};
				array[5] = BusinessDate.SqlTimestamp(DateTime.Now);
				array[6] = clsSettings.userID.ToString();
				result = "0";
				result = bl.add_new_account(array, this);
				if (result != "1")
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b\n" + result, "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				result = Requests.getData("select Top 1 tblaccounts.id   from tblaccounts  ORDER BY tblaccounts.id DESC").Rows[0][0].ToString();
				MessageBox.Show("  تمت العملية بنجاح", "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				accountsCount = 1;
				get_infotest();
				clear();
				dataAcess.Presentation.NativeInputState.Focus(cmb_g_accounts);
				x = 1;
				y = 1;
				GetSelect(result);
				if (frm_typeAdd == 101)
				{
					frm_typeAdd = 0;
					Close();
				}
			}
			catch
			{
			}
		}

		public void AddNewByAccoNumber()
		{
			try
			{
				txt_acco_id.Enabled = false;
				if (cmb_g_accounts.SelectedIndex <= -1)
				{
					MessageBox.Show("خطأ في اختيار حساب الاب", "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_g_accounts);
					return;
				}
				if (!(txt_acco_name.Text != "") || cmb_acco_refrences.SelectedIndex <= -1 || cmb_acco_type.SelectedIndex <= -1 || cmb_g_accounts.SelectedIndex <= -1 || !(cmb_g_accounts.Text != ""))
				{
					MessageBox.Show("يجب تعبئة كافة الحقول", "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				new DataTable();
				try
				{
					counts = txt_acco_id.Text;
					dtCh = Requests.getData("select * from tblaccounts where accountnumber=" + cmb_g_accounts.SelectedValue.ToString() + counts);
				}
				catch
				{
				}
				if (dtCh.Rows.Count != 0)
				{
					MessageBox.Show("رقم الحساب موجود مسبقا\u064b", "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(txt_acco_id);
					txt_acco_id.Enabled = true;
					return;
				}
				string[] array = new string[7]
				{
					cmb_g_accounts.SelectedValue.ToString(),
					txt_acco_name.Text,
					cmb_g_accounts.SelectedValue.ToString() + counts,
					cmb_acco_type.Text,
					cmb_acco_refrences.Text,
					null,
					null
				};
				array[5] = BusinessDate.SqlTimestamp(DateTime.Now);
				array[6] = clsSettings.userID.ToString();
				result = "0";
				result = bl.add_new_account(array, this);
				if (result != "1")
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b\n" + result, "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				result = Requests.getData("select Top 1 tblaccounts.id   from tblaccounts  ORDER BY tblaccounts.id DESC").Rows[0][0].ToString();
				MessageBox.Show("  تمت العملية بنجاح", "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				get_infotest();
				clear();
				dataAcess.Presentation.NativeInputState.Focus(cmb_g_accounts);
				x = 1;
				y = 1;
				GetSelect(result);
				if (frm_typeAdd == 101)
				{
					frm_typeAdd = 0;
					Close();
				}
			}
			catch
			{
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
				nod1.Nodes.Add(treeNode);
			}
		}

		public void arrayAccounts()
		{
			array1[0] = 1;
			array1[1] = 2;
			array1[2] = 3;
			array1[3] = 4;
			array1[4] = 11;
			array1[5] = 12;
			array1[6] = 121;
			array1[7] = 122;
			array1[8] = 123;
			array1[9] = 1233;
			array1[10] = 22;
			array1[11] = 23;
			array1[12] = 31;
			array1[13] = 41;
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				insert();
			}
		}

		private void btn_delete_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			try
			{
				if (!checkAccounts())
				{
					MessageBox.Show("لايمكنك حذف هذا الحساب بهذه الطريقة", "حذف حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_g_accounts);
					return;
				}
				result = "0";
				if (acco_id == null)
				{
					MessageBox.Show("يجب   اختيار حساب اولا\u064b", "حذف حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					if (MessageBox.Show("سيتم حذف الحساب نهائيا\u064b\n هل انت متأكد؟", "حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
					{
						return;
					}
					if (!cmb_acco_type.Text.Contains("رئيسي"))
					{
						result = "0";
					}
					else
					{
						result = Requests.getData("select count(accountnumber) from tblaccounts where fathernumber=" + accountNumber).Rows[0][0].ToString();
					}
					if (!result.Contains("0"))
					{
						MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "حذف حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					if (dgv_accounts.Rows.Count <= 3)
					{
						accountCurrentId = "1";
					}
					else
					{
						accountCurrentId = dgv_accounts.Rows[dgv_accounts.CurrentRow.Index - 1].Cells[0].Value.ToString();
					}
					result = bl.deleted(accountNumber, "account", this);
					if (result == "1")
					{
						getColumnsName();
						string docid = dgv_accounts.CurrentRow.Cells[0].Value.ToString();
						string columnsName = colName;
						string description = cellsValue;
						string descriptionNew = cellsNewValues;
						string thedate = BusinessDate.SqlText(DateTime.Now);
						string userid = clsSettings.userID.ToString();
						DateTime now = DateTime.Now;
						Program.dal.insertAll_intoHistory(docid, "حذف", "دليل الحسابات", columnsName, description, descriptionNew, thedate, userid, BusinessDate.SqlTimestamp(now));
						MessageBox.Show("تمت العملية بنجاح", "حذف حساب", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						get_infotest();
						clear();
						dataAcess.Presentation.NativeInputState.Focus(txt_acco_name);
						x = 1;
						y = 1;
						GetSelect(accountCurrentId);
					}
					else if (result != "0")
					{
						MessageBox.Show("خطأ في القيود المفروضة ...\n  تاكد من المدخلات وحاول مجددا\u064b" + result, "حذف حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						MessageBox.Show("لايمكن حذف حساب جزء من النظام...\n قم بمراجعة الادارة    ", "حذف حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
			catch
			{
			}
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (!(cmb_g_accounts.Text != "") || cmb_g_accounts.Text.Contains("شجرة الحسابات"))
			{
				MessageBox.Show("ليس لديك صلاحية لتعديل الحسابات الرئيسية في شجرة الحسابات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (!checkAccounts())
			{
				MessageBox.Show("خطأ في اختيار حساب الاب", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_g_accounts);
			}
			else if (MessageBox.Show("سيتم تعديل البيانات  \n هل انت متأكد؟", "تعديل  ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
			{
				FirstCheck("Update");
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			initialClass.RefreshAccounts();
			get_infotest();
			treeView1.Nodes[0].Expand();
			clear();
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				new frm_Searsh(dgv_accounts, Ser, Text).ShowDialog();
			}
		}

		private void button3_Click(object sender, EventArgs e)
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

		private void button4_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			int cellCount = dgv_accounts.GetCellCount(DataGridViewElementStates.Selected);
			if (dgv_accounts.Rows.Count > 1 && cellCount > 0 && !dgv_accounts.CurrentRow.Index.Equals(dgv_accounts.Rows.Count - 1))
			{
				printSelected(1);
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private bool checkAccounts()
		{
			return dt_generalaccounts.Rows.Count > 0 && dt_generalaccounts.Select("accountName='" + cmb_g_accounts.Text + "'").Length != 0;
		}

		public void clear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			txt_acco_id.Text = "";
			txt_acco_name.Text = "";
			acco_id = null;
		}

		private void cmb_acco_refrences_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_acco_type_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_g_accounts_Click(object sender, EventArgs e)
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

		private void cmb_g_accounts_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		private void cmb_g_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_g_accounts_SelectedValueChanged(object sender, EventArgs e)
		{
			try
			{
				if (cmb_g_accounts.SelectedIndex <= -1 || !(cmb_g_accounts.Text != ""))
				{
					txt_acco_id.Text = "";
				}
				else
				{
					txt_acco_id.Text = cmb_g_accounts.SelectedValue.ToString();
				}
			}
			catch
			{
			}
		}

		private void dgv_accounts_CellBorderStyleChanged(object sender, EventArgs e)
		{
		}

		private void dgv_accounts_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void dgv_accounts_SelectionChanged(object sender, EventArgs e)
		{
			if (refreshingDirectory) return;
			if (dgv_accounts.GetCellCount(DataGridViewElementStates.Selected) > 0 && dgv_accounts.CurrentRow.Index != dgv_accounts.Rows.Count - 1)
			{
				GetSelect(dgv_accounts.CurrentRow.Cells[0].Value.ToString());
			}
		}

		public void FirstCheck(string Process)
		{
			if (!(txt_acco_id.Text != "") || !(txt_acco_name.Text != "") || !(cmb_g_accounts.Text != "") || cmb_acco_refrences.SelectedIndex <= -1 || cmb_acco_type.SelectedIndex <= -1 || cmb_g_accounts.SelectedIndex <= -1)
			{
				MessageBox.Show("يجب تعبئة كافة الحقول", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (!(cmb_g_accounts.Text != "") || cmb_g_accounts.SelectedIndex <= -1)
			{
				accoType = "فرعي";
			}
			else
			{
				checks = Requests.getData("select accountType from tblaccounts where accountnumber=" + cmb_g_accounts.SelectedValue.ToString());
				if (checks.Rows.Count <= 0)
				{
					accoType = "فرعي";
				}
				else
				{
					accoType = checks.Rows[0][0].ToString();
				}
			}
			if (!accoType.Contains("رئيسي"))
			{
				MessageBox.Show("لايمكن اضافة حسابات الى حساب فرعي", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (cmb_acco_refrences.SelectedIndex == 1)
			{
				if (txt_acco_id.Text.Substring(0, 1) == "3" || txt_acco_id.Text.Substring(0, 1) == "4")
				{
					SecondCheck(Process);
					return;
				}
				MessageBox.Show("لايمكن ان يكون الحساب الختامي حساب الأرباح والخسائر لغير المصروفات والأيرادات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_acco_refrences);
			}
			else if (txt_acco_id.Text.Substring(0, 1) != "3" && txt_acco_id.Text.Substring(0, 1) != "4")
			{
				SecondCheck(Process);
			}
			else
			{
				MessageBox.Show("يجب ان يكون الحساب الختامي حساب الأرباح والخسائر للمصروفات والأيرادات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_acco_refrences);
			}
		}

		private void frm_accounts_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_accounts_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			cmb_acco_type.Text = cmb_acco_type.Items[0].ToString();
			cmb_acco_refrences.Text = cmb_acco_refrences.Items[0].ToString();
			get_infotest();
			arrayAccounts();
			x = 0;
		}

		private void frm_accounts_Shown(object sender, EventArgs e)
		{
			try
			{
				tree = treeView1.Nodes[0];
				treeView1.Nodes[0].Expand();
			}
			catch
			{
			}
		}

		private static void frm_formclosed(object sender, FormClosedEventArgs e)
		{
			frms = null;
		}

		internal static DataTable ReadDirectoryRecords()
		{
			DataTable directory = Requests.getData(@"SELECT a.ID, parent.AccountName AS [الحساب الأب], a.AccountName AS [اسم الحساب],
    a.AccountNumber AS [رقم الحساب], a.AccountType AS [نوع الحساب], a.AccountReference AS [الحساب الختامي],
    editor.UserName AS المستخدم, a.EnterTime AS [وقت الادخال], a.System
FROM dbo.tblAccounts AS a
LEFT JOIN dbo.tblUsers AS editor ON a.UserID = editor.ID
LEFT JOIN dbo.tblAccounts AS parent ON a.FatherNumber = parent.AccountNumber
WHERE a.FatherNumber IS NOT NULL ORDER BY a.FatherNumber");
			return AccountVisibility.Filter(directory, "ID");
		}

		private void LoadDirectoryRecords()
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true);
			dgv_accounts.DataSource = ReadDirectoryRecords();
			if (dgv_accounts.Columns.Count < 9) return;
			dgv_accounts.Columns[8].Visible = false;
			dgv_accounts.Columns[0].HeaderText = "تسلسل";
			dgv_accounts.Columns[1].Width = 160;
			dgv_accounts.Columns[2].Width = 250;
			dgv_accounts.Columns[5].Width = 180;
		}

		private void RefreshDirectory()
		{
			string selected = acco_id;
			string accountNumberText = txt_acco_id.Text;
			object parent = cmb_g_accounts.SelectedValue;
			string parentLabel = cmb_g_accounts.Text;
			var prior = dtRows.AsEnumerable().FirstOrDefault(row => Convert.ToString(row["id"]) == selected);
			bool followName = prior != null && txt_acco_name.Text == Convert.ToString(prior["accountname"]);
			refreshingDirectory = true;
			try
			{
				dataAcess.Presentation.AccountDirectoryUpdates.RefreshTree(treeView1, get_infotest);
				cmb_g_accounts.SelectedValue = parent ?? DBNull.Value;
				if (parent == null) cmb_g_accounts.Text = parentLabel;
				txt_acco_id.Text = accountNumberText;
				if (prior == null) return;
				var current = dtRows.AsEnumerable().FirstOrDefault(row => Convert.ToString(row["id"]) == selected);
				if (current == null)
				{
					clear();
					btn_delete.Enabled = btn_update.Enabled = false;
					return;
				}
				if (followName) txt_acco_name.Text = Convert.ToString(current["accountname"]);
				var node = treeView1.Nodes.Find(selected, true).FirstOrDefault();
				if (node != null) treeView1.SelectedNode = node;
				foreach (DataGridViewRow row in dgv_accounts.Rows)
					if (!row.IsNewRow && Convert.ToString(row.Cells[0].Value) == selected)
					{
						dgv_accounts.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(row.Cells[2]);
						break;
					}
			}
			finally { refreshingDirectory = false; }
		}

		public void get_infotest()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			txt_acco_id.Enabled = false;
			DataTable dataTable = ReferenceData.VisibleAccountTree(ReferenceData.Read(ReferenceKind.Accounts, "SELECT * FROM dbo.tblAccounts ORDER BY FatherNumber"));
			dtRows = dataTable.Copy();
			LoadDirectoryRecords();
			dt_generalaccounts = ReferenceData.Accounts("accounttype='رئيسي' and accountnumber<>0");
			cmb_g_accounts.DataSource = dt_generalaccounts;
			cmb_g_accounts.DisplayMember = "accountname";
			cmb_g_accounts.ValueMember = "accountnumber";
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
		}

		public void getColumnsName()
		{
			colName = dgv_accounts.Columns[1].HeaderText.ToString();
			cellsValue = dgv_accounts.CurrentRow.Cells[1].Value.ToString();
			cellsNewValues = "";
			for (int i = 2; i < dgv_accounts.Columns.Count; i++)
			{
				colName = colName + "$" + dgv_accounts.Columns[i].HeaderText.ToString();
				cellsValue = cellsValue + "$" + dgv_accounts.CurrentRow.Cells[i].Value;
			}
		}

		public void getNewValue()
		{
			try
			{
				for (int i = 0; i < dgv_accounts.Rows.Count - 1; i++)
				{
					if (dgv_accounts.Rows[i].Cells[0].Value.ToString().Equals(acco_id))
					{
						dtsd = new DataTable();
						dtsd = gets();
						rowsIndex = dgv_accounts.Rows[i].Cells[0].Value.ToString();
						cellsNewValues = dgv_accounts.Rows[i].Cells[1].Value.ToString();
						for (int j = 2; j < dgv_accounts.Columns.Count; j++)
						{
							dgv_accounts.Rows[i].Cells[j].Value = dtsd.Rows[0][j];
							cellsNewValues = cellsNewValues + "$" + dtsd.Rows[0][j];
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public DataTable gets()
		{
			try
			{
				string query = "SELECT   * from tblaccounts where id=" + acco_id;
				dtsd = new DataTable();
				dtsd = Requests.getData(query);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return dtsd;
		}

		public void GetSelect(string searsh)
		{
			try
			{
				if (x == 0 || y == 0 || !(searsh != ""))
				{
					return;
				}
				select();
				treeView1.Refresh();
				for (int i = 0; i < tree.Nodes.Count; i++)
				{
					z = 0;
					if (tree.Nodes[i].Name.Equals(searsh))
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
						if (treeNode.Name.Equals(searsh))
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
							if (treeNode2.Name.Equals(searsh))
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
								if (treeNode3.Name.Equals(searsh))
								{
									treeNode3.Parent.Parent.Parent.Expand();
									treeNode3.Parent.Expand();
									treeView1.SelectedNode = treeNode3;
									z++;
									break;
								}
								if (treeNode3.Nodes.Count > 0)
								{
									foreach (object node4 in treeNode3.Nodes)
									{
										TreeNode treeNode4 = (TreeNode)node4;
										if (treeNode4.Name.Equals(searsh))
										{
											treeNode4.Parent.Parent.Parent.Parent.Expand();
											treeNode4.Parent.Expand();
											treeView1.SelectedNode = treeNode4;
											z++;
											break;
										}
										if (treeNode4.Nodes.Count > 0)
										{
											foreach (object node5 in treeNode4.Nodes)
											{
												TreeNode treeNode5 = (TreeNode)node5;
												if (treeNode5.Name.Equals(searsh))
												{
													treeNode5.Parent.Parent.Parent.Parent.Parent.Expand();
													treeNode5.Parent.Expand();
													treeView1.SelectedNode = treeNode5;
													z++;
													break;
												}
											}
										}
										if (z != 0)
										{
											break;
										}
										treeNode4.Collapse();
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



		public void insert()
		{
			if (!(cmb_g_accounts.Text != "") || cmb_g_accounts.Text.Contains("شجرة الحسابات"))
			{
				MessageBox.Show("ليس لديك صلاحية للأضافة الى شجرة الحسابات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (checkAccounts())
			{
				FirstCheck("New");
				return;
			}
			MessageBox.Show("خطأ في اختيار الحساب الأب", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			dataAcess.Presentation.NativeInputState.Focus(cmb_g_accounts);
		}

		private void panel2_Paint(object sender, PaintEventArgs e)
		{
		}

		public void printSelected(int type)
		{
			try
			{
				int cellCount = dgv_accounts.GetCellCount(DataGridViewElementStates.Selected);
				ListBox listBox = new ListBox();
				int num = 0;
				int num2;
				if (cellCount <= 0 || type <= 0)
				{
					num2 = dgv_accounts.Rows.Count - 1;
				}
				else
				{
					for (int num3 = cellCount - 1; num3 >= 0; num3--)
					{
						for (int i = 0; i < listBox.Items.Count; i++)
						{
							if (listBox.Items[i].Equals(dgv_accounts.SelectedCells[num3].RowIndex.ToString()))
							{
								num++;
							}
						}
						if (num <= 0)
						{
							listBox.Items.Add(dgv_accounts.SelectedCells[num3].RowIndex.ToString());
						}
						else
						{
							num = 0;
						}
					}
					num2 = listBox.Items.Count;
				}
				List<Cls_AllBuySellReport> list = new List<Cls_AllBuySellReport>();
				list.Clear();
				new frm_ShowReport();
				for (int j = 0; j < num2; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					list.Add(new Cls_AllBuySellReport
					{
						number = dgv_accounts.Rows[index].Cells[0].Value.ToString(),
						amount = dgv_accounts.Rows[index].Cells[1].Value.ToString(),
						currency = dgv_accounts.Rows[index].Cells[2].Value.ToString(),
						accountname = dgv_accounts.Rows[index].Cells[3].Value.ToString(),
						accountname2 = dgv_accounts.Rows[index].Cells[4].Value.ToString(),
						date = dgv_accounts.Rows[index].Cells[5].Value.ToString(),
						notes = dgv_accounts.Rows[index].Cells[6].Value.ToString(),
						username = clsSettings.userName,
						time = DateTime.Now.ToString("T"),
						type = "كشف تفاصيل الحسابات",
						ExchangeNameA = Program.dal.ExchangeNameA,
						ExchangeNameE = Program.dal.ExchangeNameE,
						AddressA = Program.dal.AddressA,
						AddressE = Program.dal.AddressE,
						Tell = Program.dal.Tell
					});
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				if (!Station_System.Properties.Settings.Default.showDoc)
				{
					new Cls_print().PrintWithoutShow("Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllAccountsRpt.rdlc", rs);
					return;
				}
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllAccountsRpt.rdlc";
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void SecondCheck(string Process)
		{
			try
			{
				if (Process == "New")
				{
					dtISExesit = Requests.getData("select * from tblaccounts where accountName='" + txt_acco_name.Text + "'");
				}
				else if (Process == "Update")
				{
					dtISExesit = Requests.getData("select * from tblaccounts where accountName='" + txt_acco_name.Text + "' and id<>" + acco_id);
				}
				if (dtISExesit.Rows.Count != 0)
				{
					MessageBox.Show("يوجد حساب بهذا الاسم مسبقا\u064b", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(txt_acco_name);
				}
				else if (!array1.Contains(Convert.ToInt16(cmb_g_accounts.SelectedValue.ToString())))
				{
					if (Process == "New")
					{
						AddNew();
					}
					else if (Process == "Update")
					{
						updates();
					}
				}
				else if (!cmb_acco_type.Text.Contains("رئيسي"))
				{
					MessageBox.Show("لايمكن اضافة حساب فرعي ضمن مجموعة حسابات رئيسية", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_acco_type);
				}
				else if (Process == "New")
				{
					AddNew();
				}
				else if (Process == "Update")
				{
					updates();
				}
			}
			catch
			{
			}
		}

		public void select()
		{
			try
			{
				if (dgv_accounts.CurrentRow.Index != dgv_accounts.Rows.Count - 1)
				{
					y = 1;
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
					accoUpdate = dgv_accounts.CurrentRow.Cells[0].Value.ToString();
					accountNumber = dgv_accounts.CurrentRow.Cells[3].Value.ToString();
					cmb_acco_refrences.Text = dgv_accounts.CurrentRow.Cells[5].Value.ToString();
					x = 1;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
		{
		}

		private void treeView1_AfterSelect_1(object sender, TreeViewEventArgs e)
		{
			if (refreshingDirectory) return;
			try
			{
				y = 0;
				treeView1.SelectedNode.SelectedImageIndex = treeView1.SelectedNode.ImageIndex;
				if (treeView1.SelectedNode.Name.Equals("0"))
				{
					using var rootPins = dataAcess.Presentation.EntryFieldPins.Preserve(this);
					cmb_g_accounts.Text = treeView1.SelectedNode.Text;
					txt_acco_name.Text = "";
					txt_acco_id.Text = "";
					acco_id = null;
					btn_delete.Enabled = false;
					btn_update.Enabled = false;
				}
				else
				{
					if (treeView1.SelectedNode.Parent.Name.Equals("0"))
					{
						cmb_g_accounts.Text = treeView1.SelectedNode.Parent.Text;
						txt_acco_id.Text = "0";
					}
					else
					{
						cmb_g_accounts.Text = treeView1.SelectedNode.Parent.Text.Substring(0, treeView1.SelectedNode.Parent.Text.IndexOf("("));
					}
					txt_acco_id.Text = treeView1.SelectedNode.Text.Substring(treeView1.SelectedNode.Text.IndexOf("(") + 1, treeView1.SelectedNode.Text.Length - treeView1.SelectedNode.Text.IndexOf("(") - 2);
					txt_acco_name.Text = treeView1.SelectedNode.Text.Substring(0, treeView1.SelectedNode.Text.IndexOf("("));
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
					fathername = cmb_g_accounts.Text;
					accountNumber = txt_acco_id.Text;
					if (treeView1.SelectedNode.ImageIndex != 0)
					{
						cmb_acco_type.Text = "فرعي";
					}
					else
					{
						cmb_acco_type.Text = "رئيسي";
					}
					accountType = cmb_acco_type.Text;
					acco_id = treeView1.SelectedNode.Name;
				}
				foreach (object item in (IEnumerable)dgv_accounts.Rows)
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)item;
					if (dataGridViewRow.Index != dgv_accounts.Rows.Count - 1)
					{
						if (dataGridViewRow.Cells[0].Value.ToString() != treeView1.SelectedNode.Name.ToString())
						{
							dataGridViewRow.Cells[2].Selected = false;
							dataGridViewRow.Cells[1].Selected = false;
							dataGridViewRow.Cells[3].Selected = false;
						}
						else
						{
							dataGridViewRow.Cells[2].Selected = true;
							dgv_accounts.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dataGridViewRow.Cells[2]);
							cmb_acco_refrences.Text = dataGridViewRow.Cells[5].Value.ToString();
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void treeView1_BeforeSelect(object sender, TreeViewCancelEventArgs e)
		{
		}

		private void txt_acco_id_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
		{
		}

		private void txt_acco_name_Enter(object sender, EventArgs e)
		{
		}

		private void txt_acco_name_Enter_1(object sender, EventArgs e)
		{
			((TextBoxX)sender).SelectAll();
		}

		public void updates()
		{
			try
			{
				dt35 = new DataTable();
				dt35 = Requests.getData("select tblaccounts.system as sys from tblaccounts where id=" + acco_id);
				if (!dt35.Rows[0][0].ToString().Contains("0"))
				{
					MessageBox.Show("لايمكنك حذف او تعديل حساب خاص بالنظام", "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(txt_acco_name);
					return;
				}
				if (cmb_g_accounts.SelectedIndex <= -1)
				{
					MessageBox.Show("خطأ في اختيار حساب الاب", "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_g_accounts);
					return;
				}
				if (!(txt_acco_name.Text != "") || cmb_acco_refrences.SelectedIndex <= -1 || cmb_acco_type.SelectedIndex <= -1 || cmb_g_accounts.SelectedIndex <= -1 || !(cmb_g_accounts.Text != "") || acco_id == null)
				{
					MessageBox.Show("يجب تعبئة كافة الحقول", "اضافة حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				dt35 = new DataTable();
				xm = 0;
				xm2 = 0;
				if (fathername != cmb_g_accounts.Text && accountType == "رئيسي")
				{
					new DataTable();
					if (Requests.getData("select * from tblaccounts where fathernumber='" + accountNumber + "'").Rows.Count <= 0)
					{
						xm = 0;
					}
					else
					{
						MessageBox.Show("لايمكن تغيير الحساب الاب لحساب رئيسي يحتوي على حسابات فرعية", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						xm = 5;
					}
				}
				if (xm != 0)
				{
					return;
				}
				if (accountType == "رئيسي" && cmb_acco_type.Text != accountType)
				{
					new DataTable();
					if (Requests.getData("select * from tblaccounts where fathernumber='" + accountNumber + "'").Rows.Count <= 0)
					{
						xm2 = 0;
					}
					else
					{
						MessageBox.Show("لايمكن تغيير نوع حساب رئيسي الى فرعي يحتوي على حسابات فرعية", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						xm2 = 5;
					}
				}
				if (xm2 != 0)
				{
					return;
				}
				if (fathername == cmb_g_accounts.Text)
				{
					counts = txt_acco_id.Text;
				}
				else
				{
					DataTable dataTable = new DataTable();
					dataTable = Requests.getData("select count(accountnumber)+" + accountsCount + "  as count from tblaccounts where fathernumber='" + cmb_g_accounts.SelectedValue.ToString() + "'");
					if (dataTable.Rows.Count <= 0)
					{
						counts = cmb_g_accounts.SelectedValue.ToString() + "1";
					}
					else
					{
						counts = cmb_g_accounts.SelectedValue.ToString() + dataTable.Rows[0][0].ToString();
					}
				}
				if (accountType == "رئيسي" && cmb_acco_type.Text != "رئيسي")
				{
					dt35 = Requests.getData("select * from tblaccounts where fathernumber='" + accountNumber + "'");
					if (dt35.Rows.Count <= 0)
					{
						xm2 = 0;
					}
					else
					{
						MessageBox.Show("لايمكن تغيير نوع حساب رئيسي الى فرعي يحتوي على حسابات فرعية", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						xm2 = 5;
					}
				}
				dtCh = new DataTable();
				dtCh = Requests.getData("select * from tblaccounts where accountnumber='" + counts + "' and id<>" + acco_id + " ");
				if (dtCh.Rows.Count != 0)
				{
					accountsCount++;
					updates();
					return;
				}
				string[] array = new string[8]
				{
					cmb_g_accounts.SelectedValue.ToString(),
					txt_acco_name.Text,
					null,
					null,
					null,
					null,
					null,
					null
				};
				if (xm2 <= 0)
				{
					array[2] = counts;
				}
				else
				{
					array[2] = "775288883";
				}
				array[3] = cmb_acco_type.Text;
				array[4] = cmb_acco_refrences.Text;
				array[5] = BusinessDate.SqlTimestamp(DateTime.Now);
				array[6] = clsSettings.userID.ToString();
				array[7] = acco_id.ToString();
				result = bl.Edit_account(array, this);
				getColumnsName();
				if (result != "1")
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل حساب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				getNewValue();
				string docid = rowsIndex;
				string columnsName = colName;
				string description = cellsValue;
				string descriptionNew = cellsNewValues;
				string thedate = BusinessDate.SqlText(DateTime.Now);
				string userid = clsSettings.userID.ToString();
				DateTime now = DateTime.Now;
				Program.dal.insertAll_intoHistory(docid, "تعديل", "دليل الحسابات", columnsName, description, descriptionNew, thedate, userid, BusinessDate.SqlTimestamp(now));
				MessageBox.Show(" تمت العملية بنجاح", "تعديل حساب", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				get_infotest();
				dataAcess.Presentation.NativeInputState.Focus(cmb_g_accounts);
				x = 1;
				y = 1;
				GetSelect(acco_id);
				clear();
			}
			catch
			{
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_accounts));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.button5 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.btn_update = new System.Windows.Forms.Button();
			this.cmb_acco_type = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.comboItem1 = new DevComponents.Editors.ComboItem();
			this.comboItem2 = new DevComponents.Editors.ComboItem();
			this.btn_add = new System.Windows.Forms.Button();
			this.cmb_acco_refrences = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.comboItem3 = new DevComponents.Editors.ComboItem();
			this.comboItem4 = new DevComponents.Editors.ComboItem();
			this.comboItem5 = new DevComponents.Editors.ComboItem();
			this.cmb_g_accounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.treeView1 = new System.Windows.Forms.TreeView();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label23 = new System.Windows.Forms.Label();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.txt_acco_name = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_acco_id = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.label13 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label14 = new System.Windows.Forms.Label();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgv_accounts = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.groupBox1.SuspendLayout();
			this.panelEx2.SuspendLayout();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_accounts).BeginInit();
			base.SuspendLayout();
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(9, 61);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(99, 39);
			this.button5.TabIndex = 14;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.button4.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button4.Image = (System.Drawing.Image)resources.GetObject("button4.Image");
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(110, 61);
			this.button4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(111, 39);
			this.button4.TabIndex = 13;
			this.button4.Text = "طباعة المحدد";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(9, 15);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(99, 39);
			this.button1.TabIndex = 10;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button3.Image = (System.Drawing.Image)resources.GetObject("button3.Image");
			this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button3.Location = new System.Drawing.Point(223, 61);
			this.button3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(111, 39);
			this.button3.TabIndex = 12;
			this.button3.Text = "طباعة الكل";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click);
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(110, 15);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(111, 39);
			this.btn_delete.TabIndex = 9;
			this.btn_delete.Text = "حـــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Zoom;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(337, 61);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(93, 39);
			this.button2.TabIndex = 11;
			this.button2.Text = "بحــــث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(223, 15);
			this.btn_update.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(111, 39);
			this.btn_update.TabIndex = 8;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.cmb_acco_type.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_acco_type.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_acco_type.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_acco_type.DisplayMember = "Text";
			this.cmb_acco_type.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_acco_type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_acco_type.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_acco_type.FocusHighlightEnabled = true;
			this.cmb_acco_type.FormattingEnabled = true;
			this.cmb_acco_type.ItemHeight = 22;
			this.cmb_acco_type.Items.AddRange(new object[2] { this.comboItem1, this.comboItem2 });
			this.cmb_acco_type.Location = new System.Drawing.Point(12, 111);
			this.cmb_acco_type.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_acco_type.Name = "cmb_acco_type";
			this.cmb_acco_type.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_acco_type.Size = new System.Drawing.Size(310, 28);
			this.cmb_acco_type.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_acco_type.TabIndex = 4;
			this.cmb_acco_type.SelectedIndexChanged += new System.EventHandler(cmb_acco_type_SelectedIndexChanged);
			this.comboItem1.Text = "رئيسي";
			this.comboItem1.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem2.Text = "فرعي";
			this.comboItem2.TextAlignment = System.Drawing.StringAlignment.Far;
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(336, 15);
			this.btn_add.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(93, 39);
			this.btn_add.TabIndex = 7;
			this.btn_add.Text = "اضــــافة";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.cmb_acco_refrences.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_acco_refrences.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_acco_refrences.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_acco_refrences.DisplayMember = "Text";
			this.cmb_acco_refrences.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_acco_refrences.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_acco_refrences.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_acco_refrences.FocusHighlightEnabled = true;
			this.cmb_acco_refrences.FormattingEnabled = true;
			this.cmb_acco_refrences.ItemHeight = 22;
			this.cmb_acco_refrences.Items.AddRange(new object[3] { this.comboItem3, this.comboItem4, this.comboItem5 });
			this.cmb_acco_refrences.Location = new System.Drawing.Point(12, 143);
			this.cmb_acco_refrences.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_acco_refrences.Name = "cmb_acco_refrences";
			this.cmb_acco_refrences.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_acco_refrences.Size = new System.Drawing.Size(310, 28);
			this.cmb_acco_refrences.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_acco_refrences.TabIndex = 5;
			this.cmb_acco_refrences.SelectedIndexChanged += new System.EventHandler(cmb_acco_refrences_SelectedIndexChanged);
			this.comboItem3.Text = "الميزانية العمومية";
			this.comboItem3.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem4.Text = "حساب الأرباح والخسائر";
			this.comboItem4.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem5.Text = "حساب المتاجرة";
			this.comboItem5.TextAlignment = System.Drawing.StringAlignment.Far;
			this.cmb_g_accounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_g_accounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_g_accounts.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_g_accounts.DisplayMember = "Text";
			this.cmb_g_accounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_g_accounts.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_g_accounts.FocusHighlightEnabled = true;
			this.cmb_g_accounts.FormattingEnabled = true;
			this.cmb_g_accounts.ItemHeight = 22;
			this.cmb_g_accounts.Location = new System.Drawing.Point(12, 20);
			this.cmb_g_accounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_g_accounts.Name = "cmb_g_accounts";
			this.cmb_g_accounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_g_accounts.Size = new System.Drawing.Size(310, 28);
			this.cmb_g_accounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_g_accounts.TabIndex = 1;
			this.cmb_g_accounts.SelectedIndexChanged += new System.EventHandler(cmb_g_accounts_SelectedIndexChanged);
			this.cmb_g_accounts.SelectedValueChanged += new System.EventHandler(cmb_g_accounts_SelectedValueChanged);
			this.cmb_g_accounts.Click += new System.EventHandler(cmb_g_accounts_Click);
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
			this.treeView1.Location = new System.Drawing.Point(5, 20);
			this.treeView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 4);
			this.treeView1.Name = "treeView1";
			this.treeView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.treeView1.SelectedImageIndex = 0;
			this.treeView1.Size = new System.Drawing.Size(428, 265);
			this.treeView1.StateImageList = this.imageList1;
			this.treeView1.TabIndex = 208;
			this.treeView1.BeforeSelect += new System.Windows.Forms.TreeViewCancelEventHandler(treeView1_BeforeSelect);
			this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(treeView1_AfterSelect_1);
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "folder.ico");
			this.imageList1.Images.SetKeyName(1, "folder-hd-png-wallpaper-folder-hd-2-by-jackxan-512.png");
			this.imageList1.Images.SetKeyName(2, "tune.ico");
			this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox1.BackColor = System.Drawing.Color.Azure;
			this.groupBox1.Controls.Add(this.panelEx2);
			this.groupBox1.Controls.Add(this.groupBox4);
			this.groupBox1.Controls.Add(this.groupBox3);
			this.groupBox1.Controls.Add(this.groupBox2);
			this.groupBox1.Location = new System.Drawing.Point(292, 3);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(913, 374);
			this.groupBox1.TabIndex = 248;
			this.groupBox1.TabStop = false;
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.Controls.Add(this.cmb_branch);
			this.panelEx2.Controls.Add(this.label23);
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(909, 34);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.Alpha = 250;
			this.panelEx2.Style.BackColor1.Color = System.Drawing.Color.Maroon;
			this.panelEx2.Style.BackColor2.Color = System.Drawing.Color.FromArgb(0, 0, 64);
			this.panelEx2.Style.BackgroundImageAlpha = 30;
			this.panelEx2.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx2.Style.ForeColor.Color = System.Drawing.Color.White;
			this.panelEx2.Style.GradientAngle = 255;
			this.panelEx2.Style.UseMnemonic = false;
			this.panelEx2.TabIndex = 237;
			this.panelEx2.Text = "إدارة الحســــــــــــابات";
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
			this.cmb_branch.ItemHeight = 22;
			this.cmb_branch.Location = new System.Drawing.Point(11, 4);
			this.cmb_branch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch.Size = new System.Drawing.Size(127, 28);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1014;
			this.label23.AutoSize = true;
			this.label23.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label23.ForeColor = System.Drawing.Color.White;
			this.label23.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label23.Location = new System.Drawing.Point(145, 9);
			this.label23.Name = "label23";
			this.label23.Size = new System.Drawing.Size(36, 17);
			this.label23.TabIndex = 1015;
			this.label23.Text = "الفرع";
			this.groupBox4.BackColor = System.Drawing.Color.Azure;
			this.groupBox4.Controls.Add(this.button5);
			this.groupBox4.Controls.Add(this.btn_delete);
			this.groupBox4.Controls.Add(this.button4);
			this.groupBox4.Controls.Add(this.btn_add);
			this.groupBox4.Controls.Add(this.btn_update);
			this.groupBox4.Controls.Add(this.button1);
			this.groupBox4.Controls.Add(this.button3);
			this.groupBox4.Controls.Add(this.button2);
			this.groupBox4.Location = new System.Drawing.Point(460, 253);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(439, 107);
			this.groupBox4.TabIndex = 6;
			this.groupBox4.TabStop = false;
			this.groupBox3.BackColor = System.Drawing.Color.Azure;
			this.groupBox3.Controls.Add(this.treeView1);
			this.groupBox3.Location = new System.Drawing.Point(11, 70);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(5, 3, 5, 5);
			this.groupBox3.Size = new System.Drawing.Size(438, 290);
			this.groupBox3.TabIndex = 213;
			this.groupBox3.TabStop = false;
			this.groupBox2.BackColor = System.Drawing.Color.Azure;
			this.groupBox2.Controls.Add(this.txt_acco_name);
			this.groupBox2.Controls.Add(this.txt_acco_id);
			this.groupBox2.Controls.Add(this.label13);
			this.groupBox2.Controls.Add(this.label11);
			this.groupBox2.Controls.Add(this.label7);
			this.groupBox2.Controls.Add(this.label1);
			this.groupBox2.Controls.Add(this.label14);
			this.groupBox2.Controls.Add(this.cmb_g_accounts);
			this.groupBox2.Controls.Add(this.cmb_acco_type);
			this.groupBox2.Controls.Add(this.cmb_acco_refrences);
			this.groupBox2.Location = new System.Drawing.Point(460, 69);
			this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Size = new System.Drawing.Size(438, 179);
			this.groupBox2.TabIndex = 0;
			this.groupBox2.TabStop = false;
			this.txt_acco_name.Border.Class = "TextBoxBorder";
			this.txt_acco_name.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_acco_name.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_acco_name.FocusHighlightEnabled = true;
			this.txt_acco_name.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.txt_acco_name.Location = new System.Drawing.Point(12, 50);
			this.txt_acco_name.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.txt_acco_name.Multiline = true;
			this.txt_acco_name.Name = "txt_acco_name";
			this.txt_acco_name.PreventEnterBeep = true;
			this.txt_acco_name.Size = new System.Drawing.Size(310, 26);
			this.txt_acco_name.TabIndex = 2;
			this.txt_acco_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_acco_name.Enter += new System.EventHandler(txt_acco_name_Enter_1);
			this.txt_acco_id.Border.Class = "TextBoxBorder";
			this.txt_acco_id.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_acco_id.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_acco_id.FocusHighlightEnabled = true;
			this.txt_acco_id.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.txt_acco_id.Location = new System.Drawing.Point(12, 80);
			this.txt_acco_id.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.txt_acco_id.Multiline = true;
			this.txt_acco_id.Name = "txt_acco_id";
			this.txt_acco_id.PreventEnterBeep = true;
			this.txt_acco_id.Size = new System.Drawing.Size(310, 26);
			this.txt_acco_id.TabIndex = 3;
			this.txt_acco_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_acco_id.Enter += new System.EventHandler(txt_acco_name_Enter_1);
			this.label13.AutoSize = true;
			this.label13.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label13.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label13.Location = new System.Drawing.Point(324, 24);
			this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(82, 17);
			this.label13.TabIndex = 200;
			this.label13.Text = "الحساب الاب";
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label11.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label11.Location = new System.Drawing.Point(324, 54);
			this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(86, 17);
			this.label11.TabIndex = 202;
			this.label11.Text = "اسم الحساب";
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label7.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(324, 146);
			this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(106, 17);
			this.label7.TabIndex = 203;
			this.label7.Text = "الحساب الختامي";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label1.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(324, 116);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(77, 17);
			this.label1.TabIndex = 203;
			this.label1.Text = "نوع الحساب";
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label14.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label14.Location = new System.Drawing.Point(324, 86);
			this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(80, 17);
			this.label14.TabIndex = 203;
			this.label14.Text = "رقم الحساب";
			this.tableLayoutPanel1.BackColor = System.Drawing.SystemColors.Control;
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.dgv_accounts, 0, 1);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 681);
			this.tableLayoutPanel1.TabIndex = 249;
			this.dgv_accounts.BackgroundColor = System.Drawing.SystemColors.Control;
			this.dgv_accounts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_accounts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_accounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9.75f);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_accounts.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_accounts.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_accounts.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_accounts.EnableHeadersVisualStyles = false;
			this.dgv_accounts.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv_accounts.Location = new System.Drawing.Point(3, 383);
			this.dgv_accounts.Name = "dgv_accounts";
			this.dgv_accounts.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f);
			this.dgv_accounts.RowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_accounts.RowTemplate.Height = 26;
			this.dgv_accounts.Size = new System.Drawing.Size(1490, 295);
			this.dgv_accounts.TabIndex = 241;
			this.dgv_accounts.CellBorderStyleChanged += new System.EventHandler(dgv_accounts_CellBorderStyleChanged);
			this.dgv_accounts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_accounts_CellClick);
			this.dgv_accounts.SelectionChanged += new System.EventHandler(dgv_accounts_SelectionChanged);
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1496, 681);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_accounts";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "دليل الحسابات";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_accounts_FormClosing);
			base.Load += new System.EventHandler(frm_accounts_Load);
			base.Shown += new System.EventHandler(frm_accounts_Shown);
			this.groupBox1.ResumeLayout(false);
			this.panelEx2.ResumeLayout(false);
			this.panelEx2.PerformLayout();
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgv_accounts).EndInit();
			base.ResumeLayout(false);
            InstallAccountLayout();
		}
	}
}
