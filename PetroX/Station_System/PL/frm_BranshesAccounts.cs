using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_BranshesAccounts : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dt = new DataTable();

		private string result;

		private string s;

		private string proc_id;

		private Cls_Permissions per = new Cls_Permissions();

		private string accountN;

		private DataTable dtRows = new DataTable();

		private bool chk;

		private IContainer components;

		public ContextMenuStrip acconts;

		private ToolStripMenuItem toolStripMenuItem1;

		private DataGridView dgv_currency;

		private Button button5;

		private Button button1;

		private Button btn_delete;

		private Button btn_update;

		private BalloonTip ballon;

		private Button btn_add;

		private GroupBox groupBox4;

		private GroupBox groupBox1;

		private GroupBox groupBox3;

		private Label label5;

		private PanelEx pnl_header;

		private TableLayoutPanel tableLayoutPanel1;

		private ComboBoxEx cmb_brock;

		private Label label3;

		private ComboBoxEx cmb_storages;

		private Label label2;

		private ComboBoxEx cmb_founds;

		private Label label1;

		private ComboBoxEx cmb_group;

		private ComboBoxEx cmb_customers;

		private Label label4;

		private ComboBoxEx cmb_sellCurrDef;

		private Label label10;

		private ComboBoxEx cmb_buyCurrDef;

		private Label label9;

		private ComboBoxEx cmb_sellGoldDef;

		private Label label8;

		private ComboBoxEx cmb_BuyGoldDeff;

		private Label label7;

		private ComboBoxEx cmb_mordeen;

		private Label label6;

		private ComboBoxEx cmb_Ajoor;

		private Label label11;

		private ComboBoxEx cmb_groupAccount;

		private Label label12;

		private ComboBoxEx cmb_exchangePrice;

		private Label label13;

		private ComboBoxEx cmb_descAccounts;

		private Label label14;

		public frm_BranshesAccounts()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void acconts_Opening(object sender, CancelEventArgs e)
		{
			try
			{
				ComboBox comboBox = (ComboBox)((ContextMenuStrip)sender).SourceControl;
				if (!(comboBox.Text != "") || comboBox.SelectedIndex >= 0)
				{
					acconts.Items[0].Enabled = false;
				}
				else
				{
					acconts.Items[0].Enabled = true;
				}
			}
			catch
			{
			}
		}

		public void addGroup()
		{
			try
			{
				if (cmb_group.SelectedIndex < 0 || cmb_brock.SelectedIndex < 0 || cmb_founds.SelectedIndex < 0 || cmb_storages.SelectedIndex < 0 || cmb_customers.SelectedIndex < 0 || cmb_groupAccount.SelectedIndex < 0 || cmb_mordeen.SelectedIndex < 0 || cmb_BuyGoldDeff.SelectedIndex < 0 || cmb_sellGoldDef.SelectedIndex < 0 || cmb_buyCurrDef.SelectedIndex < 0 || cmb_sellCurrDef.SelectedIndex < 0 || cmb_Ajoor.SelectedIndex < 0 || cmb_exchangePrice.SelectedIndex < 0 || cmb_descAccounts.SelectedIndex < 0)
				{
					MessageBox.Show("يجب اختيار الحسابات بشكل صحيح");
					return;
				}
				chk = true;
				if (dtRows.Select("groupId=" + cmb_group.SelectedValue).Length == 0)
				{
					checkRepate();
					if (!chk)
					{
						return;
					}
					new DataTable();
					if (Requests.getData("select * from tbl_users_accounts where accountgroupID=" + cmb_groupAccount.SelectedValue?.ToString() + " ").Rows.Count <= 0)
					{
						string text = string.Concat("IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='1211')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_founds.SelectedValue, ",''1211'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_founds.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''1211''');end ;");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='", Station_System.Properties.Settings.Default.storageID, "')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_storages.SelectedValue, ",''", Station_System.Properties.Settings.Default.storageID, "'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_storages.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''", Station_System.Properties.Settings.Default.storageID, "''');end ; ");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='", Station_System.Properties.Settings.Default.brockID, "')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_brock.SelectedValue, ",''", Station_System.Properties.Settings.Default.brockID, "'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_brock.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''", Station_System.Properties.Settings.Default.brockID, "''');end ; ");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='", Station_System.Properties.Settings.Default.cusomersFather, "')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_customers.SelectedValue, ",''", Station_System.Properties.Settings.Default.cusomersFather, "'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_customers.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''", Station_System.Properties.Settings.Default.cusomersFather, "''');end ; ");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='", Station_System.Properties.Settings.Default.mordenID, "')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_mordeen.SelectedValue, ",''", Station_System.Properties.Settings.Default.mordenID, "'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_mordeen.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''", Station_System.Properties.Settings.Default.mordenID, "''');end ;");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='4121')) begin  EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_BuyGoldDeff.SelectedValue, ",''4121'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_BuyGoldDeff.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''4121''');end ; ");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='4122')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_sellGoldDef.SelectedValue, ",''4122'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_sellGoldDef.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''4122''');end ; ");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='4123')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_buyCurrDef.SelectedValue, ",''4123'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_buyCurrDef.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''4123''');end ; ");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='4124')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_sellCurrDef.SelectedValue, ",''4124'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_sellCurrDef.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''4124''');end ; ");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='4125')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_Ajoor.SelectedValue, ",''4125'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_Ajoor.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''4125''');end ; ");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='4126')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_exchangePrice.SelectedValue, ",''4126'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_exchangePrice.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''4126''');end ; ");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='4127')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_descAccounts.SelectedValue, ",''4127'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_descAccounts.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''4127''');end ; ");
						text = string.Concat(text, "IF (NOT EXISTS (select * from tbl_users_accounts where usergroupID=", cmb_group.SelectedValue, ")) begin EXECUTE('insert into tbl_users_accounts values(", cmb_group.SelectedValue, ",", cmb_groupAccount.SelectedValue, ")'); end else begin EXECUTE('update tbl_users_accounts set accountgroupID=", cmb_groupAccount.SelectedValue, " where usergroupID=", cmb_group.SelectedValue, "');end ; ");
						result = Program.dal.ExecuteCommandCustom(text);
						MessageBox.Show("تمت الاضافة بنجاح", "اضافة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						MessageBox.Show("قم بإعادة تشغيل نظام جي برو لتطبيق الاعدادات", "اضافة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						if (Convert.ToInt16(result) <= 0)
						{
							MessageBox.Show("خطأ في الاضافة");
						}
						else
						{
							refresh();
						}
					}
					else
					{
						MessageBox.Show("مجموعة الحسابات هذه موجودة ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						dataAcess.Presentation.NativeInputState.Focus(cmb_groupAccount);
					}
				}
				else
				{
					MessageBox.Show("مجموعة الفرع هذه مضافة مسبقا\u064b ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					dataAcess.Presentation.NativeInputState.Focus(cmb_group);
					chk = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (checkDesc())
			{
				addGroup();
			}
		}

		private void btn_delete_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes && !proc_id.Equals(""))
			{
				result = Program.dal.ExecuteCommandCustom("delete from tbl_users_accounts where usergroupID=" + cmb_group.SelectedValue);
				result = Program.dal.ExecuteCommandCustom("delete from tbl_Accounts_permessions where groupId=" + cmb_group.SelectedValue);
				if (!(result != "-1") || !(result != "0"))
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", " حذف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				MessageBox.Show("  تمت العملية بنجاح", "حذف", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				refresh();
			}
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (cmb_group.SelectedIndex >= 0 && cmb_brock.SelectedIndex >= 0 && cmb_founds.SelectedIndex >= 0 && cmb_storages.SelectedIndex >= 0 && cmb_customers.SelectedIndex >= 0 && cmb_groupAccount.SelectedIndex >= 0 && cmb_mordeen.SelectedIndex >= 0 && cmb_BuyGoldDeff.SelectedIndex >= 0 && cmb_sellGoldDef.SelectedIndex >= 0 && cmb_buyCurrDef.SelectedIndex >= 0 && cmb_sellCurrDef.SelectedIndex >= 0 && cmb_Ajoor.SelectedIndex >= 0 && cmb_exchangePrice.SelectedIndex >= 0 && cmb_descAccounts.SelectedIndex >= 0)
			{
				chk = true;
				checkRepate();
				if (chk && checkDesc())
				{
					edit();
				}
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				refresh();
			}
			catch
			{
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
		}

		private void button3_Click(object sender, EventArgs e)
		{
		}

		private void button4_Click(object sender, EventArgs e)
		{
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private bool checkDesc()
		{
			if (!(cmb_group.Text != "") || cmb_group.SelectedIndex < 0 || !(cmb_descAccounts.Text != "") || cmb_descAccounts.SelectedIndex < 0)
			{
				MessageBox.Show("يجب اختيار الحسابات بشكل صحيح");
				return false;
			}
			if (!(cmb_descAccounts.SelectedValue.ToString().Trim() == "103") && !(cmb_descAccounts.SelectedValue.ToString().Trim() == "102"))
			{
				return true;
			}
			if (cmb_group.SelectedIndex == 0)
			{
				return true;
			}
			MessageBox.Show("ان حساب " + cmb_descAccounts.Text + " خاص فقط بالمركز الرئيسي\nيرجى اختيار حساب آخر");
			dataAcess.Presentation.NativeInputState.Focus(cmb_descAccounts);
			return false;
		}

		private void checkRepate()
		{
			chk = true;
			new DataTable();
			if (dtRows.Rows.Count <= 0)
			{
				chk = true;
				return;
			}
			chk = true;
			if (dtRows.Select(string.Concat("accountID=", cmb_founds.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب الصندوق هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_founds);
				chk = false;
			}
			else if (dtRows.Select(string.Concat("accountID=", cmb_storages.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب المخزون هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_storages);
				chk = false;
			}
			else if (dtRows.Select(string.Concat("accountID=", cmb_brock.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب الكسر هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_brock);
				chk = false;
			}
			else if (dtRows.Select(string.Concat("accountID=", cmb_customers.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب العملاء هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_customers);
				chk = false;
			}
			else if (dtRows.Select(string.Concat("accountID=", cmb_mordeen.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب الموردين هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_mordeen);
				chk = false;
			}
			else if (dtRows.Select(string.Concat("accountID=", cmb_BuyGoldDeff.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب فوارق شراء الذهب هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_BuyGoldDeff);
				chk = false;
			}
			else if (dtRows.Select(string.Concat("accountID=", cmb_sellGoldDef.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب بيع الذهب هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_sellGoldDef);
				chk = false;
			}
			else if (dtRows.Select(string.Concat("accountID=", cmb_buyCurrDef.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب شراء العملات هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_buyCurrDef);
				chk = false;
			}
			else if (dtRows.Select(string.Concat("accountID=", cmb_sellCurrDef.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب فوارق بيع العملات هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_sellCurrDef);
				chk = false;
			}
			else if (dtRows.Select(string.Concat("accountID=", cmb_Ajoor.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب المتبقيات هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_Ajoor);
				chk = false;
			}
			else if (dtRows.Select(string.Concat("accountID=", cmb_exchangePrice.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب فوارق تغيير سعر التحويل هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_exchangePrice);
				chk = false;
			}
			else if (dtRows.Select(string.Concat("accountID=", cmb_descAccounts.SelectedValue, " and groupId<>", cmb_group.SelectedValue)).Length != 0)
			{
				MessageBox.Show("حساب الخصوم هذا موجود ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				dataAcess.Presentation.NativeInputState.Focus(cmb_descAccounts);
				chk = false;
			}
		}

		private void cmb_account2_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_from_account_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmb_group_ContextMenuStripChanged(object sender, EventArgs e)
		{
		}

		private void cmb_show_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		private void create2()
		{
			try
			{
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_currency_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_currency_CellLeave(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
			select();
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			s = "not";
			refresh();
		}

		public void edit()
		{
			try
			{
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (proc_id.Equals(""))
				{
					MessageBox.Show("يجب   اختيار سجل اولا\u064b", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					if (dialogResult != DialogResult.Yes)
					{
						return;
					}
					if (!proc_id.Equals("1"))
					{
						new DataTable();
						if (Requests.getData(string.Concat("select * from tbl_users_accounts where accountgroupID=", cmb_groupAccount.SelectedValue, " and usergroupID<>", cmb_group.SelectedValue)).Rows.Count <= 0)
						{
							result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_Accounts_permessions set accountId=", cmb_founds.SelectedValue, " where groupID=", cmb_group.SelectedValue, " and fatherNumber=1211"));
							result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_Accounts_permessions set accountId=", cmb_storages.SelectedValue, " where groupID=", cmb_group.SelectedValue, " and fatherNumber='", Station_System.Properties.Settings.Default.storageID, "'"));
							result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_Accounts_permessions set accountId=", cmb_brock.SelectedValue, " where groupID=", cmb_group.SelectedValue, " and fatherNumber='", Station_System.Properties.Settings.Default.brockID, "'"));
							result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_Accounts_permessions set accountId=", cmb_customers.SelectedValue, " where groupID=", cmb_group.SelectedValue, " and fatherNumber='", Station_System.Properties.Settings.Default.cusomersFather, "'"));
							result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_Accounts_permessions set accountId=", cmb_mordeen.SelectedValue, " where groupID=", cmb_group.SelectedValue, " and fatherNumber='", Station_System.Properties.Settings.Default.mordenID, "'"));
							result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_Accounts_permessions set accountId=", cmb_BuyGoldDeff.SelectedValue, " where groupID=", cmb_group.SelectedValue, " and fatherNumber='4121'"));
							result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_Accounts_permessions set accountId=", cmb_sellGoldDef.SelectedValue, " where groupID=", cmb_group.SelectedValue, " and fatherNumber='4122'"));
							result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_Accounts_permessions set accountId=", cmb_buyCurrDef.SelectedValue, " where groupID=", cmb_group.SelectedValue, " and fatherNumber='4123'"));
							result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_Accounts_permessions set accountId=", cmb_sellCurrDef.SelectedValue, " where groupID=", cmb_group.SelectedValue, " and fatherNumber='4124'"));
							result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_Accounts_permessions set accountId=", cmb_Ajoor.SelectedValue, " where groupID=", cmb_group.SelectedValue, " and fatherNumber='4125'"));
							result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_Accounts_permessions set accountId=", cmb_exchangePrice.SelectedValue, " where groupID=", cmb_group.SelectedValue, " and fatherNumber='4126'"));
							s = string.Concat("IF (NOT EXISTS (select * from tbl_Accounts_permessions where groupId=", cmb_group.SelectedValue, " and fathernumber='4127')) begin EXECUTE('insert into tbl_Accounts_permessions values(", cmb_group.SelectedValue, ",", cmb_descAccounts.SelectedValue, ",''4127'')'); end else begin EXECUTE('update tbl_Accounts_permessions set accountId=", cmb_descAccounts.SelectedValue, " where groupId=", cmb_group.SelectedValue, " and fathernumber=''4127''');end ; ");
							result = Program.dal.ExecuteCommandCustom(s);
							new DataTable();
							if (Requests.getData("select * from tbl_users_accounts where usergroupID=" + cmb_group.SelectedValue).Rows.Count <= 0)
							{
								result = Program.dal.ExecuteCommandCustom(string.Concat("insert into tbl_users_accounts values(", cmb_group.SelectedValue, ",", cmb_groupAccount.SelectedValue, ") "));
							}
							else
							{
								result = Program.dal.ExecuteCommandCustom(string.Concat("update tbl_users_accounts set accountgroupID=", cmb_groupAccount.SelectedValue, " where usergroupID=", cmb_group.SelectedValue, " "));
							}
							if (Convert.ToInt32(result) <= 0)
							{
								MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								return;
							}
							MessageBox.Show("تمت العملية بنجــــــاح", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							MessageBox.Show("قم بإعادة تشغيل نظام جي برو لتطبيق الاعدادات", "اضافة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							s = "not";
							refresh();
						}
						else
						{
							MessageBox.Show("مجموعة الحسابات هذه موجودة ظمن فرع آخر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							dataAcess.Presentation.NativeInputState.Focus(cmb_groupAccount);
						}
					}
					else
					{
						MessageBox.Show("لايمكن تعديل مجموعة خاصة بالنظام ...\n تاكد من المدخلات وحاول مجددا\u064b", " تعديل", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
			catch
			{
			}
		}

		private void frm_buy_currencies_Load(object sender, EventArgs e)
		{
		}

		private void frm_sell_currencies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_SimpleTies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_SimpleTies_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			create2();
			getInitial();
			acconts.Items[0].Click += menu_Clik;
		}

		private void frm_SimpleTies_Shown(object sender, EventArgs e)
		{
			get_accounts();
			s = "not";
			refresh();
		}

		public void get_accounts()
		{
		}

		private void getInitial()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select convert(varchar,id) as sho_type,case when userGroupName='مدراء النظام' then 'المركز الرئيسي' else userGroupName end as sho_diplay from tblUserGroup");
			cmb_group.DataSource = dataTable;
			cmb_group.DisplayMember = dataTable.Columns[1].ToString();
			cmb_group.ValueMember = dataTable.Columns[0].ToString();
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '1211%' and accountnumber<>1211 and accountType<>'رئيسي'");
			cmb_founds.DataSource = dataTable2;
			cmb_founds.DisplayMember = dataTable2.Columns[2].ToString();
			cmb_founds.ValueMember = dataTable2.Columns[0].ToString();
			DataTable dataTable3 = new DataTable();
			dataTable3 = Requests.getData("select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '" + Station_System.Properties.Settings.Default.brockID + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.brockID + " and accountType<>'رئيسي'");
			cmb_brock.DataSource = dataTable3;
			cmb_brock.DisplayMember = dataTable3.Columns[2].ToString();
			cmb_brock.ValueMember = dataTable3.Columns[0].ToString();
			DataTable dataTable4 = new DataTable();
			dataTable4 = Requests.getData("select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '" + Station_System.Properties.Settings.Default.storageID + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.storageID + " and accountType<>'رئيسي'");
			cmb_storages.DataSource = dataTable4;
			cmb_storages.DisplayMember = dataTable4.Columns[2].ToString();
			cmb_storages.ValueMember = dataTable4.Columns[0].ToString();
			DataTable dataTable5 = new DataTable();
			dataTable5 = Requests.getData("select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '" + Station_System.Properties.Settings.Default.cusomersFather + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.cusomersFather + " and accountType='رئيسي'");
			cmb_customers.DataSource = dataTable5;
			cmb_customers.DisplayMember = dataTable5.Columns[2].ToString();
			cmb_customers.ValueMember = dataTable5.Columns[0].ToString();
			DataTable dataTable6 = new DataTable();
			dataTable6 = Requests.getData("select convert(varchar,id) as sho_type ,accountsgroupname as sho_diplay from tblAccountsGroups");
			cmb_groupAccount.DataSource = dataTable6;
			cmb_groupAccount.DisplayMember = "sho_diplay";
			cmb_groupAccount.ValueMember = "sho_type";
			DataTable dataTable7 = new DataTable();
			dataTable7 = Requests.getData("select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '" + Station_System.Properties.Settings.Default.mordenID + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.mordenID + " and accountType='رئيسي'");
			cmb_mordeen.DataSource = dataTable7;
			cmb_mordeen.DisplayMember = dataTable7.Columns[2].ToString();
			cmb_mordeen.ValueMember = dataTable7.Columns[0].ToString();
			string query = "select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '412%' and accountnumber<>412 and accountType<>'رئيسي'";
			cmb_BuyGoldDeff.DataSource = Requests.getData(query);
			cmb_BuyGoldDeff.DisplayMember = "accountName";
			cmb_BuyGoldDeff.ValueMember = "id";
			cmb_sellGoldDef.DataSource = Requests.getData(query);
			cmb_sellGoldDef.DisplayMember = "accountName";
			cmb_sellGoldDef.ValueMember = "id";
			cmb_buyCurrDef.DataSource = Requests.getData(query);
			cmb_buyCurrDef.DisplayMember = "accountName";
			cmb_buyCurrDef.ValueMember = "id";
			cmb_sellCurrDef.DataSource = Requests.getData(query);
			cmb_sellCurrDef.DisplayMember = "accountName";
			cmb_sellCurrDef.ValueMember = "id";
			cmb_Ajoor.DataSource = Requests.getData(query);
			cmb_Ajoor.DisplayMember = "accountName";
			cmb_Ajoor.ValueMember = "id";
			cmb_exchangePrice.DataSource = Requests.getData(query);
			cmb_exchangePrice.DisplayMember = "accountName";
			cmb_exchangePrice.ValueMember = "id";
			cmb_descAccounts.DataSource = Requests.getData(query);
			cmb_descAccounts.DisplayMember = "accountName";
			cmb_descAccounts.ValueMember = "id";
		}

		private void getRef_Accounts(string types, string accName)
		{
			string query = "select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '412%' and accountnumber<>412 and accountType<>'رئيسي'";
			switch (types)
			{
			case "cmb_group":
			{
				DataTable dataTable7 = new DataTable();
				dataTable7 = Requests.getData("select convert(varchar,id) as sho_type,case when userGroupName='مدراء النظام' then 'المركز الرئيسي' else userGroupName end as sho_diplay from tblUserGroup");
				cmb_group.DataSource = dataTable7;
				cmb_group.DisplayMember = dataTable7.Columns[1].ToString();
				cmb_group.ValueMember = dataTable7.Columns[0].ToString();
				cmb_group.Text = accName;
				break;
			}
			case "cmb_founds":
			{
				DataTable dataTable6 = new DataTable();
				dataTable6 = Requests.getData("select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '1211%' and accountnumber<>1211 and accountType<>'رئيسي'");
				cmb_founds.DataSource = dataTable6;
				cmb_founds.DisplayMember = dataTable6.Columns[2].ToString();
				cmb_founds.ValueMember = dataTable6.Columns[0].ToString();
				cmb_founds.Text = accName;
				break;
			}
			case "cmb_brock":
			{
				DataTable dataTable5 = new DataTable();
				dataTable5 = Requests.getData("select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '" + Station_System.Properties.Settings.Default.brockID + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.brockID + " and accountType<>'رئيسي'");
				cmb_brock.DataSource = dataTable5;
				cmb_brock.DisplayMember = dataTable5.Columns[2].ToString();
				cmb_brock.ValueMember = dataTable5.Columns[0].ToString();
				cmb_brock.Text = accName;
				break;
			}
			case "cmb_storages":
			{
				DataTable dataTable4 = new DataTable();
				dataTable4 = Requests.getData("select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '" + Station_System.Properties.Settings.Default.storageID + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.storageID + " and accountType<>'رئيسي'");
				cmb_storages.DataSource = dataTable4;
				cmb_storages.DisplayMember = dataTable4.Columns[2].ToString();
				cmb_storages.ValueMember = dataTable4.Columns[0].ToString();
				cmb_storages.Text = accName;
				break;
			}
			case "cmb_customers":
			{
				DataTable dataTable3 = new DataTable();
				dataTable3 = Requests.getData("select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '" + Station_System.Properties.Settings.Default.cusomersFather + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.cusomersFather + " and accountType='رئيسي'");
				cmb_customers.DataSource = dataTable3;
				cmb_customers.DisplayMember = dataTable3.Columns[2].ToString();
				cmb_customers.ValueMember = dataTable3.Columns[0].ToString();
				cmb_customers.Text = accName;
				break;
			}
			case "cmb_groupAccount":
			{
				DataTable dataTable2 = new DataTable();
				dataTable2 = Requests.getData("select convert(varchar,id) as sho_type ,accountsgroupname as sho_diplay from tblAccountsGroups");
				cmb_groupAccount.DataSource = dataTable2;
				cmb_groupAccount.DisplayMember = "sho_diplay";
				cmb_groupAccount.ValueMember = "sho_type";
				cmb_groupAccount.Text = accName;
				break;
			}
			case "cmb_mordeen":
			{
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData("select tblAccounts.id,fathernumber,accountName from tblAccounts where  accountnumber like '" + Station_System.Properties.Settings.Default.mordenID + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.mordenID + " and accountType='رئيسي'");
				cmb_mordeen.DataSource = dataTable;
				cmb_mordeen.DisplayMember = dataTable.Columns[2].ToString();
				cmb_mordeen.ValueMember = dataTable.Columns[0].ToString();
				cmb_mordeen.Text = accName;
				break;
			}
			case "cmb_BuyGoldDeff":
				cmb_BuyGoldDeff.DataSource = Requests.getData(query);
				cmb_BuyGoldDeff.DisplayMember = "accountName";
				cmb_BuyGoldDeff.ValueMember = "id";
				cmb_BuyGoldDeff.Text = accName;
				break;
			case "cmb_sellGoldDef":
				cmb_sellGoldDef.DataSource = Requests.getData(query);
				cmb_sellGoldDef.DisplayMember = "accountName";
				cmb_sellGoldDef.ValueMember = "id";
				cmb_sellGoldDef.Text = accName;
				break;
			case "cmb_buyCurrDef":
				cmb_buyCurrDef.DataSource = Requests.getData(query);
				cmb_buyCurrDef.DisplayMember = "accountName";
				cmb_buyCurrDef.ValueMember = "id";
				cmb_buyCurrDef.Text = accName;
				break;
			case "cmb_sellCurrDef":
				cmb_sellCurrDef.DataSource = Requests.getData(query);
				cmb_sellCurrDef.DisplayMember = "accountName";
				cmb_sellCurrDef.ValueMember = "id";
				cmb_sellCurrDef.Text = accName;
				break;
			case "cmb_Ajoor":
				cmb_Ajoor.DataSource = Requests.getData(query);
				cmb_Ajoor.DisplayMember = "accountName";
				cmb_Ajoor.ValueMember = "id";
				cmb_Ajoor.Text = accName;
				break;
			case "cmb_exchangePrice":
				cmb_exchangePrice.DataSource = Requests.getData(query);
				cmb_exchangePrice.DisplayMember = "accountName";
				cmb_exchangePrice.ValueMember = "id";
				cmb_exchangePrice.Text = accName;
				break;
			case "cmb_descAccounts":
				cmb_descAccounts.DataSource = Requests.getData(query);
				cmb_descAccounts.DisplayMember = "accountName";
				cmb_descAccounts.ValueMember = "id";
				cmb_descAccounts.Text = accName;
				break;
			}
		}

		private void insertAccounts(ComboBox cmb, object sender, EventArgs e)
		{
			accountN = cmb.Text;
			frm_container.get_container.دليلالحساباتToolStripMenuItem_Click(sender, e);
			frm_accounts.get_frm_accounts.cmb_g_accounts.Text = cmb.Tag.ToString();
			frm_accounts.get_frm_accounts.txt_acco_name.Text = accountN;
			frm_accounts.get_frm_accounts.txt_acco_id.Text = frm_accounts.get_frm_accounts.cmb_g_accounts.SelectedValue.ToString();
			if (cmb.Tag.ToString().Contains("العملاء والزبائن") || cmb.Tag.ToString().Contains("الموردين"))
			{
				frm_accounts.get_frm_accounts.cmb_acco_type.Text = "رئيسي";
				frm_accounts.get_frm_accounts.cmb_acco_refrences.Text = "الميزانية العمومية";
			}
			else
			{
				frm_accounts.get_frm_accounts.cmb_acco_type.Text = "فرعي";
				if (!cmb.Tag.ToString().Contains("ايرادات فوارق البيع والشراء"))
				{
					frm_accounts.get_frm_accounts.cmb_acco_refrences.Text = "الميزانية العمومية";
				}
				else
				{
					frm_accounts.get_frm_accounts.cmb_acco_refrences.Text = "حساب الأرباح والخسائر";
				}
			}
			accountN = frm_accounts.get_frm_accounts.txt_acco_name.Text;
			frm_accounts.get_frm_accounts.frm_typeAdd = 101;
			frm_accounts.get_frm_accounts.insert();
			getRef_Accounts(cmb.Name, accountN);
		}

		private void insertAccountsGroup(ComboBox cmb, object sender, EventArgs e)
		{
			accountN = cmb.Text;
			frm_container.get_container.مجموعاتالحساباتToolStripMenuItem_Click(sender, e);
			frm_AccountsGroups.get_frm_AccountsGroups.txt_Group.Text = accountN;
			accountN = frm_AccountsGroups.get_frm_AccountsGroups.txt_Group.Text;
			frm_AccountsGroups.get_frm_AccountsGroups.frm_typeAdd = 101;
			frm_AccountsGroups.get_frm_AccountsGroups.addGroup();
			getRef_Accounts(cmb.Name, accountN);
		}

		private void insertUserGroup(ComboBox cmb, object sender, EventArgs e)
		{
			accountN = cmb.Text;
			frm_container.get_container.دليلمجموعاتالمستخدمينToolStripMenuItem_Click(sender, e);
			frm_UsersGroups.get_frm_UsersGroups.txt_Group.Text = accountN;
			accountN = frm_UsersGroups.get_frm_UsersGroups.txt_Group.Text;
			frm_UsersGroups.get_frm_UsersGroups.frm_typeAdd = 101;
			frm_UsersGroups.get_frm_UsersGroups.addGroup();
			getRef_Accounts(cmb.Name, accountN);
		}

		private void menu_Clik(object sender, EventArgs e)
		{
			try
			{
				ComboBox comboBox = (ComboBox)((ContextMenuStrip)((ToolStripMenuItem)sender).Owner).SourceControl;
				if (comboBox.Tag != null)
				{
					if (!comboBox.Tag.ToString().Contains("المستخدمين") && !comboBox.Tag.ToString().Contains("الحسابات"))
					{
						insertAccounts(comboBox, sender, e);
					}
					else if (comboBox.Tag.ToString().Contains("الحسابات"))
					{
						insertAccountsGroup(comboBox, sender, e);
					}
					else if (comboBox.Tag.ToString().Contains("المستخدمين"))
					{
						insertUserGroup(comboBox, sender, e);
					}
				}
			}
			catch
			{
			}
		}

		public void refresh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				dtRows = new DataTable();
				dtRows = Requests.getData("select * from tbl_Accounts_permessions");
				dgv_currency.DataSource = Requests.getData("select 0 as[id], usergroupName as [مجموعة المستخدمين],   max(case when acc = 'found' then accountName end)[حساب الصندوق],   max(case when accountType = 'storage' then accountName end)[حساب المخزون],   max(case when accountType = 'brock' then accountName end)[حساب الكسر], max(case when accountType = 'customer' then accountName end)[حساب الزبائن], accoutsGroup as [مجموعة الحسابات], max(case when accountType = 'mordeen' then accountName end)[حساب الموردين], max(case when accountType = 'buyGoldDeff' then accountName end)[ح فوارق شراء الذهب], max(case when accountType = 'sellGoldDeff' then accountName end)[ح فوارق بيع الذهب], max(case when accountType = 'buyCurrDeff' then accountName end)[ح فوارق شراء العملات], max(case when accountType = 'sellCurrDeff' then accountName end)[ح فوارق بيع العملات], max(case when accountType = 'ajoor' then accountName end)[حساب المتبقيات], max(case when accountType = 'exchangex' then accountName end)[ح تغيير سعر التحويل] ,  max(case when acc = 'Desc' then accountName end)[حساب الخصوم] from vewAccountsBranshes group by usergroupName,accoutsGroup");
				dgv_currency.Columns[0].Visible = false;
				proc_id = "";
				cmb_group.SelectedIndex = -1;
				cmb_founds.SelectedIndex = -1;
				cmb_storages.SelectedIndex = -1;
				cmb_brock.SelectedIndex = -1;
				cmb_customers.SelectedIndex = -1;
				cmb_groupAccount.SelectedIndex = -1;
				cmb_mordeen.SelectedIndex = -1;
				cmb_BuyGoldDeff.SelectedIndex = -1;
				cmb_sellGoldDef.SelectedIndex = -1;
				cmb_buyCurrDef.SelectedIndex = -1;
				cmb_sellCurrDef.SelectedIndex = -1;
				cmb_Ajoor.SelectedIndex = -1;
				cmb_exchangePrice.SelectedIndex = -1;
				cmb_descAccounts.SelectedIndex = -1;
				dgv_currency.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
		}

		public void select()
		{
			try
			{
				if (dgv_currency.CurrentRow.Cells[0].Value.ToString() == "")
				{
					using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
					cmb_descAccounts.Text = "";
					proc_id = "";
					cmb_group.Text = "";
					cmb_founds.Text = "";
					cmb_storages.Text = "";
					cmb_brock.Text = "";
					cmb_customers.Text = "";
					cmb_groupAccount.Text = "";
					cmb_mordeen.Text = "";
					cmb_BuyGoldDeff.Text = "";
					cmb_sellGoldDef.Text = "";
					cmb_buyCurrDef.Text = "";
					cmb_sellCurrDef.Text = "";
					cmb_Ajoor.Text = "";
					cmb_exchangePrice.Text = "";
					btn_delete.Enabled = false;
					btn_update.Enabled = false;
				}
				else
				{
					proc_id = dgv_currency.CurrentRow.Cells[0].Value.ToString();
					cmb_group.Text = dgv_currency.CurrentRow.Cells[1].Value.ToString();
					cmb_founds.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
					cmb_storages.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
					cmb_brock.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
					cmb_customers.Text = dgv_currency.CurrentRow.Cells[5].Value.ToString();
					cmb_groupAccount.Text = dgv_currency.CurrentRow.Cells[6].Value.ToString();
					cmb_mordeen.Text = dgv_currency.CurrentRow.Cells[7].Value.ToString();
					cmb_BuyGoldDeff.Text = dgv_currency.CurrentRow.Cells[8].Value.ToString();
					cmb_sellGoldDef.Text = dgv_currency.CurrentRow.Cells[9].Value.ToString();
					cmb_buyCurrDef.Text = dgv_currency.CurrentRow.Cells[10].Value.ToString();
					cmb_sellCurrDef.Text = dgv_currency.CurrentRow.Cells[11].Value.ToString();
					cmb_Ajoor.Text = dgv_currency.CurrentRow.Cells[12].Value.ToString();
					cmb_exchangePrice.Text = dgv_currency.CurrentRow.Cells[13].Value.ToString();
					cmb_descAccounts.Text = dgv_currency.CurrentRow.Cells[14].Value.ToString();
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
				}
			}
			catch
			{
			}
		}

		private void text_leav(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
			ballon.CloseBalloon();
		}

		public void tooltipShow(object text)
		{
			CurrencyInfo currency = new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);
			TextBox textBox = (TextBox)text;
			try
			{
				if (textBox.Text == "")
				{
					ballon.CloseBalloon();
					return;
				}
				ToWord toWord = new ToWord(Convert.ToDecimal(textBox.Text), currency);
				ballon.SetBalloonCaption(textBox, toWord.ConvertToArabic().ToString());
				ballon.SetBalloonText(textBox, $"{Convert.ToDouble(textBox.Text):n0}");
				ballon.ShowBalloon(textBox);
			}
			catch
			{
			}
		}

		private void txt_amount_Enter(object sender, EventArgs e)
		{
			txt_amount_TextChanged(sender, e);
			TextBox textBox = (TextBox)sender;
			if (textBox.Text != "")
			{
				textBox.SelectAll();
			}
			textBox.BackColor = Color.LightGreen;
			ballon.CloseBalloon();
		}

		private void txt_amount_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		private void txt_amount_TextChanged(object sender, EventArgs e)
		{
		}

		private void txt_invenAmount_TextChanged(object sender, EventArgs e)
		{
		}

		private void txt_price_Enter(object sender, EventArgs e)
		{
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
		}

		private void txtFoundAmount_TextChanged(object sender, EventArgs e)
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
			this.btn_add = new System.Windows.Forms.Button();
			this.btn_update = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.cmb_descAccounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.acconts = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
			this.cmb_exchangePrice = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label14 = new System.Windows.Forms.Label();
			this.cmb_Ajoor = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label13 = new System.Windows.Forms.Label();
			this.cmb_sellCurrDef = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label11 = new System.Windows.Forms.Label();
			this.cmb_groupAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_customers = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label12 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.cmb_buyCurrDef = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_brock = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label9 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.cmb_sellGoldDef = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_storages = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label8 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.cmb_BuyGoldDeff = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label7 = new System.Windows.Forms.Label();
			this.cmb_founds = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_mordeen = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label1 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.cmb_group = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label5 = new System.Windows.Forms.Label();
			this.pnl_header = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.acconts.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(436, 21);
			this.btn_add.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(107, 39);
			this.btn_add.TabIndex = 15;
			this.btn_add.Text = "اضــــافة";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(322, 21);
			this.btn_update.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(112, 39);
			this.btn_update.TabIndex = 16;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(7, 21);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(96, 39);
			this.button5.TabIndex = 19;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(209, 21);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(110, 39);
			this.btn_delete.TabIndex = 17;
			this.btn_delete.Text = "حـــــــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(107, 21);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 39);
			this.button1.TabIndex = 18;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
			this.dgv_currency.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.ColumnHeadersHeight = 25;
			this.dgv_currency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_currency.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
			this.dgv_currency.Location = new System.Drawing.Point(3, 399);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(3, 56, 148);
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_currency.Size = new System.Drawing.Size(1490, 35);
			this.dgv_currency.TabIndex = 20;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellContentClick);
			this.dgv_currency.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellEnter);
			this.dgv_currency.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellLeave);
			this.dgv_currency.SelectionChanged += new System.EventHandler(dgv_currency_SelectionChanged);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.pnl_header);
			this.groupBox4.Location = new System.Drawing.Point(419, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 0, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(1075, 389);
			this.groupBox4.TabIndex = 279;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.groupBox1);
			this.groupBox3.Controls.Add(this.cmb_descAccounts);
			this.groupBox3.Controls.Add(this.cmb_exchangePrice);
			this.groupBox3.Controls.Add(this.label14);
			this.groupBox3.Controls.Add(this.cmb_Ajoor);
			this.groupBox3.Controls.Add(this.label13);
			this.groupBox3.Controls.Add(this.cmb_sellCurrDef);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Controls.Add(this.cmb_groupAccount);
			this.groupBox3.Controls.Add(this.cmb_customers);
			this.groupBox3.Controls.Add(this.label12);
			this.groupBox3.Controls.Add(this.label10);
			this.groupBox3.Controls.Add(this.label4);
			this.groupBox3.Controls.Add(this.cmb_buyCurrDef);
			this.groupBox3.Controls.Add(this.cmb_brock);
			this.groupBox3.Controls.Add(this.label9);
			this.groupBox3.Controls.Add(this.label3);
			this.groupBox3.Controls.Add(this.cmb_sellGoldDef);
			this.groupBox3.Controls.Add(this.cmb_storages);
			this.groupBox3.Controls.Add(this.label8);
			this.groupBox3.Controls.Add(this.label2);
			this.groupBox3.Controls.Add(this.cmb_BuyGoldDeff);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.cmb_founds);
			this.groupBox3.Controls.Add(this.cmb_mordeen);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Controls.Add(this.label6);
			this.groupBox3.Controls.Add(this.cmb_group);
			this.groupBox3.Controls.Add(this.label5);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(4, 63);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(1057, 324);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.groupBox1.Controls.Add(this.btn_add);
			this.groupBox1.Controls.Add(this.btn_delete);
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Controls.Add(this.button5);
			this.groupBox1.Controls.Add(this.btn_update);
			this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox1.Location = new System.Drawing.Point(505, 246);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(548, 67);
			this.groupBox1.TabIndex = 14;
			this.groupBox1.TabStop = false;
			this.cmb_descAccounts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_descAccounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_descAccounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_descAccounts.ContextMenuStrip = this.acconts;
			this.cmb_descAccounts.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_descAccounts.DisplayMember = "Text";
			this.cmb_descAccounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_descAccounts.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_descAccounts.FocusHighlightEnabled = true;
			this.cmb_descAccounts.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_descAccounts.ForeColor = System.Drawing.Color.Black;
			this.cmb_descAccounts.FormattingEnabled = true;
			this.cmb_descAccounts.ItemHeight = 22;
			this.cmb_descAccounts.Location = new System.Drawing.Point(5, 213);
			this.cmb_descAccounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_descAccounts.Name = "cmb_descAccounts";
			this.cmb_descAccounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_descAccounts.Size = new System.Drawing.Size(371, 28);
			this.cmb_descAccounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_descAccounts.TabIndex = 13;
			this.cmb_descAccounts.Tag = "ايرادات فوارق البيع والشراء";
			this.acconts.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.acconts.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.toolStripMenuItem1 });
			this.acconts.Name = "acconts";
			this.acconts.Size = new System.Drawing.Size(259, 28);
			this.acconts.Opening += new System.ComponentModel.CancelEventHandler(acconts_Opening);
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new System.Drawing.Size(258, 24);
			this.toolStripMenuItem1.Text = "اضافة الحساب الى الحسابات";
			this.cmb_exchangePrice.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_exchangePrice.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_exchangePrice.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_exchangePrice.ContextMenuStrip = this.acconts;
			this.cmb_exchangePrice.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_exchangePrice.DisplayMember = "Text";
			this.cmb_exchangePrice.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_exchangePrice.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_exchangePrice.FocusHighlightEnabled = true;
			this.cmb_exchangePrice.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_exchangePrice.ForeColor = System.Drawing.Color.Black;
			this.cmb_exchangePrice.FormattingEnabled = true;
			this.cmb_exchangePrice.ItemHeight = 22;
			this.cmb_exchangePrice.Location = new System.Drawing.Point(5, 181);
			this.cmb_exchangePrice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_exchangePrice.Name = "cmb_exchangePrice";
			this.cmb_exchangePrice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_exchangePrice.Size = new System.Drawing.Size(371, 28);
			this.cmb_exchangePrice.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_exchangePrice.TabIndex = 13;
			this.cmb_exchangePrice.Tag = "ايرادات فوارق البيع والشراء";
			this.label14.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label14.ForeColor = System.Drawing.Color.Black;
			this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label14.Location = new System.Drawing.Point(384, 220);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(81, 14);
			this.label14.TabIndex = 112;
			this.label14.Text = "حساب الخصوم";
			this.cmb_Ajoor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_Ajoor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_Ajoor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_Ajoor.ContextMenuStrip = this.acconts;
			this.cmb_Ajoor.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_Ajoor.DisplayMember = "Text";
			this.cmb_Ajoor.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_Ajoor.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_Ajoor.FocusHighlightEnabled = true;
			this.cmb_Ajoor.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_Ajoor.ForeColor = System.Drawing.Color.Black;
			this.cmb_Ajoor.FormattingEnabled = true;
			this.cmb_Ajoor.ItemHeight = 22;
			this.cmb_Ajoor.Location = new System.Drawing.Point(5, 148);
			this.cmb_Ajoor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_Ajoor.Name = "cmb_Ajoor";
			this.cmb_Ajoor.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_Ajoor.Size = new System.Drawing.Size(371, 28);
			this.cmb_Ajoor.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_Ajoor.TabIndex = 12;
			this.cmb_Ajoor.Tag = "ايرادات فوارق البيع والشراء";
			this.label13.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label13.AutoSize = true;
			this.label13.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label13.ForeColor = System.Drawing.Color.Black;
			this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label13.Location = new System.Drawing.Point(384, 186);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(137, 14);
			this.label13.TabIndex = 112;
			this.label13.Text = "ح فوارق تغيير سعر التحويل";
			this.cmb_sellCurrDef.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_sellCurrDef.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_sellCurrDef.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_sellCurrDef.ContextMenuStrip = this.acconts;
			this.cmb_sellCurrDef.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_sellCurrDef.DisplayMember = "Text";
			this.cmb_sellCurrDef.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_sellCurrDef.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_sellCurrDef.FocusHighlightEnabled = true;
			this.cmb_sellCurrDef.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_sellCurrDef.ForeColor = System.Drawing.Color.Black;
			this.cmb_sellCurrDef.FormattingEnabled = true;
			this.cmb_sellCurrDef.ItemHeight = 22;
			this.cmb_sellCurrDef.Location = new System.Drawing.Point(5, 113);
			this.cmb_sellCurrDef.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_sellCurrDef.Name = "cmb_sellCurrDef";
			this.cmb_sellCurrDef.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_sellCurrDef.Size = new System.Drawing.Size(371, 28);
			this.cmb_sellCurrDef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_sellCurrDef.TabIndex = 11;
			this.cmb_sellCurrDef.Tag = "ايرادات فوارق البيع والشراء";
			this.label11.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label11.ForeColor = System.Drawing.Color.Black;
			this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label11.Location = new System.Drawing.Point(385, 157);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(91, 14);
			this.label11.TabIndex = 112;
			this.label11.Text = "حساب المتبقيات";
			this.cmb_groupAccount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_groupAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_groupAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_groupAccount.ContextMenuStrip = this.acconts;
			this.cmb_groupAccount.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_groupAccount.DisplayMember = "Text";
			this.cmb_groupAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_groupAccount.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_groupAccount.FocusHighlightEnabled = true;
			this.cmb_groupAccount.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_groupAccount.ForeColor = System.Drawing.Color.Black;
			this.cmb_groupAccount.FormattingEnabled = true;
			this.cmb_groupAccount.ItemHeight = 22;
			this.cmb_groupAccount.Location = new System.Drawing.Point(524, 180);
			this.cmb_groupAccount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_groupAccount.Name = "cmb_groupAccount";
			this.cmb_groupAccount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_groupAccount.Size = new System.Drawing.Size(371, 28);
			this.cmb_groupAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_groupAccount.TabIndex = 6;
			this.cmb_groupAccount.Tag = "الحسابات";
			this.cmb_groupAccount.ContextMenuStripChanged += new System.EventHandler(cmb_group_ContextMenuStripChanged);
			this.cmb_customers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_customers.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_customers.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_customers.ContextMenuStrip = this.acconts;
			this.cmb_customers.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_customers.DisplayMember = "Text";
			this.cmb_customers.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_customers.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_customers.FocusHighlightEnabled = true;
			this.cmb_customers.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_customers.ForeColor = System.Drawing.Color.Black;
			this.cmb_customers.FormattingEnabled = true;
			this.cmb_customers.ItemHeight = 22;
			this.cmb_customers.Location = new System.Drawing.Point(524, 147);
			this.cmb_customers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_customers.Name = "cmb_customers";
			this.cmb_customers.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_customers.Size = new System.Drawing.Size(371, 28);
			this.cmb_customers.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_customers.TabIndex = 5;
			this.cmb_customers.Tag = "العملاء والزبائن";
			this.cmb_customers.ContextMenuStripChanged += new System.EventHandler(cmb_group_ContextMenuStripChanged);
			this.label12.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label12.AutoSize = true;
			this.label12.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label12.ForeColor = System.Drawing.Color.Black;
			this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label12.Location = new System.Drawing.Point(904, 187);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(99, 14);
			this.label12.TabIndex = 112;
			this.label12.Text = "مجموعة الحسابات";
			this.label10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label10.ForeColor = System.Drawing.Color.Black;
			this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label10.Location = new System.Drawing.Point(385, 120);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(92, 14);
			this.label10.TabIndex = 112;
			this.label10.Text = "ح فوارق بيع عملة";
			this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label4.ForeColor = System.Drawing.Color.Black;
			this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label4.Location = new System.Drawing.Point(904, 154);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(97, 14);
			this.label4.TabIndex = 112;
			this.label4.Text = "حساب زباين الفرع";
			this.cmb_buyCurrDef.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_buyCurrDef.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_buyCurrDef.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_buyCurrDef.ContextMenuStrip = this.acconts;
			this.cmb_buyCurrDef.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_buyCurrDef.DisplayMember = "Text";
			this.cmb_buyCurrDef.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_buyCurrDef.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_buyCurrDef.FocusHighlightEnabled = true;
			this.cmb_buyCurrDef.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_buyCurrDef.ForeColor = System.Drawing.Color.Black;
			this.cmb_buyCurrDef.FormattingEnabled = true;
			this.cmb_buyCurrDef.ItemHeight = 22;
			this.cmb_buyCurrDef.Location = new System.Drawing.Point(5, 80);
			this.cmb_buyCurrDef.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_buyCurrDef.Name = "cmb_buyCurrDef";
			this.cmb_buyCurrDef.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_buyCurrDef.Size = new System.Drawing.Size(371, 28);
			this.cmb_buyCurrDef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_buyCurrDef.TabIndex = 10;
			this.cmb_buyCurrDef.Tag = "ايرادات فوارق البيع والشراء";
			this.cmb_brock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_brock.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_brock.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_brock.ContextMenuStrip = this.acconts;
			this.cmb_brock.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_brock.DisplayMember = "Text";
			this.cmb_brock.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_brock.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_brock.FocusHighlightEnabled = true;
			this.cmb_brock.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_brock.ForeColor = System.Drawing.Color.Black;
			this.cmb_brock.FormattingEnabled = true;
			this.cmb_brock.ItemHeight = 22;
			this.cmb_brock.Location = new System.Drawing.Point(524, 114);
			this.cmb_brock.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_brock.Name = "cmb_brock";
			this.cmb_brock.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_brock.Size = new System.Drawing.Size(371, 28);
			this.cmb_brock.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_brock.TabIndex = 4;
			this.cmb_brock.Tag = "الكسر";
			this.cmb_brock.ContextMenuStripChanged += new System.EventHandler(cmb_group_ContextMenuStripChanged);
			this.label9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label9.ForeColor = System.Drawing.Color.Black;
			this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label9.Location = new System.Drawing.Point(385, 87);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(103, 14);
			this.label9.TabIndex = 112;
			this.label9.Text = "ح فوارق شراء عملة";
			this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label3.ForeColor = System.Drawing.Color.Black;
			this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label3.Location = new System.Drawing.Point(904, 121);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(76, 14);
			this.label3.TabIndex = 112;
			this.label3.Text = "حساب الكسر";
			this.cmb_sellGoldDef.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_sellGoldDef.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_sellGoldDef.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_sellGoldDef.ContextMenuStrip = this.acconts;
			this.cmb_sellGoldDef.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_sellGoldDef.DisplayMember = "Text";
			this.cmb_sellGoldDef.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_sellGoldDef.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_sellGoldDef.FocusHighlightEnabled = true;
			this.cmb_sellGoldDef.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_sellGoldDef.ForeColor = System.Drawing.Color.Black;
			this.cmb_sellGoldDef.FormattingEnabled = true;
			this.cmb_sellGoldDef.ItemHeight = 22;
			this.cmb_sellGoldDef.Location = new System.Drawing.Point(5, 47);
			this.cmb_sellGoldDef.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_sellGoldDef.Name = "cmb_sellGoldDef";
			this.cmb_sellGoldDef.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_sellGoldDef.Size = new System.Drawing.Size(371, 28);
			this.cmb_sellGoldDef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_sellGoldDef.TabIndex = 9;
			this.cmb_sellGoldDef.Tag = "ايرادات فوارق البيع والشراء";
			this.cmb_storages.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_storages.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_storages.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_storages.ContextMenuStrip = this.acconts;
			this.cmb_storages.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_storages.DisplayMember = "Text";
			this.cmb_storages.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_storages.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_storages.FocusHighlightEnabled = true;
			this.cmb_storages.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_storages.ForeColor = System.Drawing.Color.Black;
			this.cmb_storages.FormattingEnabled = true;
			this.cmb_storages.ItemHeight = 22;
			this.cmb_storages.Location = new System.Drawing.Point(524, 81);
			this.cmb_storages.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_storages.Name = "cmb_storages";
			this.cmb_storages.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_storages.Size = new System.Drawing.Size(371, 28);
			this.cmb_storages.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_storages.TabIndex = 3;
			this.cmb_storages.Tag = "المنتجات";
			this.cmb_storages.ContextMenuStripChanged += new System.EventHandler(cmb_group_ContextMenuStripChanged);
			this.label8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label8.ForeColor = System.Drawing.Color.Black;
			this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label8.Location = new System.Drawing.Point(385, 58);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(92, 14);
			this.label8.TabIndex = 112;
			this.label8.Text = "ح فوارق بيع ذهب";
			this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label2.ForeColor = System.Drawing.Color.Black;
			this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label2.Location = new System.Drawing.Point(904, 92);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(85, 14);
			this.label2.TabIndex = 112;
			this.label2.Text = "حساب المخزون";
			this.cmb_BuyGoldDeff.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_BuyGoldDeff.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_BuyGoldDeff.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_BuyGoldDeff.ContextMenuStrip = this.acconts;
			this.cmb_BuyGoldDeff.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_BuyGoldDeff.DisplayMember = "Text";
			this.cmb_BuyGoldDeff.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_BuyGoldDeff.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_BuyGoldDeff.FocusHighlightEnabled = true;
			this.cmb_BuyGoldDeff.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_BuyGoldDeff.ForeColor = System.Drawing.Color.Black;
			this.cmb_BuyGoldDeff.FormattingEnabled = true;
			this.cmb_BuyGoldDeff.ItemHeight = 22;
			this.cmb_BuyGoldDeff.Location = new System.Drawing.Point(5, 15);
			this.cmb_BuyGoldDeff.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_BuyGoldDeff.Name = "cmb_BuyGoldDeff";
			this.cmb_BuyGoldDeff.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_BuyGoldDeff.Size = new System.Drawing.Size(371, 28);
			this.cmb_BuyGoldDeff.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_BuyGoldDeff.TabIndex = 8;
			this.cmb_BuyGoldDeff.Tag = "ايرادات فوارق البيع والشراء";
			this.label7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(385, 22);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(103, 14);
			this.label7.TabIndex = 112;
			this.label7.Text = "ح فوارق شراء ذهب";
			this.cmb_founds.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_founds.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_founds.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_founds.ContextMenuStrip = this.acconts;
			this.cmb_founds.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_founds.DisplayMember = "Text";
			this.cmb_founds.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_founds.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_founds.FocusHighlightEnabled = true;
			this.cmb_founds.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_founds.ForeColor = System.Drawing.Color.Black;
			this.cmb_founds.FormattingEnabled = true;
			this.cmb_founds.ItemHeight = 22;
			this.cmb_founds.Location = new System.Drawing.Point(524, 49);
			this.cmb_founds.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_founds.Name = "cmb_founds";
			this.cmb_founds.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_founds.Size = new System.Drawing.Size(371, 28);
			this.cmb_founds.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_founds.TabIndex = 2;
			this.cmb_founds.Tag = "الصناديق";
			this.cmb_founds.ContextMenuStripChanged += new System.EventHandler(cmb_group_ContextMenuStripChanged);
			this.cmb_mordeen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_mordeen.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_mordeen.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_mordeen.ContextMenuStrip = this.acconts;
			this.cmb_mordeen.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_mordeen.DisplayMember = "Text";
			this.cmb_mordeen.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_mordeen.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_mordeen.FocusHighlightEnabled = true;
			this.cmb_mordeen.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_mordeen.ForeColor = System.Drawing.Color.Black;
			this.cmb_mordeen.FormattingEnabled = true;
			this.cmb_mordeen.ItemHeight = 22;
			this.cmb_mordeen.Location = new System.Drawing.Point(524, 213);
			this.cmb_mordeen.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_mordeen.Name = "cmb_mordeen";
			this.cmb_mordeen.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_mordeen.Size = new System.Drawing.Size(371, 28);
			this.cmb_mordeen.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_mordeen.TabIndex = 7;
			this.cmb_mordeen.Tag = "الموردين والتجار";
			this.cmb_mordeen.ContextMenuStripChanged += new System.EventHandler(cmb_group_ContextMenuStripChanged);
			this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(904, 56);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(87, 14);
			this.label1.TabIndex = 112;
			this.label1.Text = "حساب الصندوق";
			this.label6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label6.ForeColor = System.Drawing.Color.Black;
			this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label6.Location = new System.Drawing.Point(904, 220);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(86, 14);
			this.label6.TabIndex = 112;
			this.label6.Text = "حساب الموردين";
			this.cmb_group.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cmb_group.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_group.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_group.ContextMenuStrip = this.acconts;
			this.cmb_group.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_group.DisplayMember = "Text";
			this.cmb_group.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_group.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_group.FocusHighlightEnabled = true;
			this.cmb_group.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_group.ForeColor = System.Drawing.Color.Black;
			this.cmb_group.FormattingEnabled = true;
			this.cmb_group.ItemHeight = 22;
			this.cmb_group.Location = new System.Drawing.Point(524, 17);
			this.cmb_group.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_group.Name = "cmb_group";
			this.cmb_group.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_group.Size = new System.Drawing.Size(371, 28);
			this.cmb_group.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_group.TabIndex = 1;
			this.cmb_group.Tag = "المستخدمين";
			this.cmb_group.ContextMenuStripChanged += new System.EventHandler(cmb_group_ContextMenuStripChanged);
			this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label5.ForeColor = System.Drawing.Color.Black;
			this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label5.Location = new System.Drawing.Point(904, 24);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(136, 14);
			this.label5.TabIndex = 112;
			this.label5.Text = "مجموعة مستخدمين الفرع";
			this.pnl_header.CanvasColor = System.Drawing.SystemColors.Control;
			this.pnl_header.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.pnl_header.DisabledBackColor = System.Drawing.Color.Empty;
			this.pnl_header.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnl_header.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.pnl_header.Location = new System.Drawing.Point(2, 17);
			this.pnl_header.Margin = new System.Windows.Forms.Padding(0);
			this.pnl_header.Name = "pnl_header";
			this.pnl_header.Size = new System.Drawing.Size(1071, 35);
			this.pnl_header.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.pnl_header.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.pnl_header.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.pnl_header.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.pnl_header.Style.BackgroundImageAlpha = 30;
			this.pnl_header.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.pnl_header.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.pnl_header.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.pnl_header.Style.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.pnl_header.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.pnl_header.Style.GradientAngle = 255;
			this.pnl_header.Style.UseMnemonic = false;
			this.pnl_header.TabIndex = 237;
			this.pnl_header.Text = "حسابات الفروع";
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox4, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 438);
			this.tableLayoutPanel1.TabIndex = 280;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1496, 438);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_BranshesAccounts";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "حسابات الفروع";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_SimpleTies_FormClosing);
			base.Load += new System.EventHandler(frm_SimpleTies_Load);
			base.Shown += new System.EventHandler(frm_SimpleTies_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.acconts.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
