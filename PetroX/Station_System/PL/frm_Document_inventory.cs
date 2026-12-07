using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_Document_inventory : dataAcess.BaseForm
	{
		public override bool OpenStatementDocument(dataAcess.Presentation.StatementDocument document)
		{
			if (document.Date.HasValue) dtp2.Value = document.Date.Value;
			refresh();
			if (!dataAcess.Presentation.StatementDocuments.SelectRow(dgv_currency, "الرقم", document.EntryId)) return false;
			select();
			return process_id == document.EntryId;
		}
		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dt = new DataTable();

		private string result;

		private double process_id;

		private string s;

		private string query = "SELECT     dbo.tblFundsInventory.entryid AS الرقم, dbo.tblFundsInventory.TheDate AS التاريخ, \r\n                      tblAccounts_1.AccountName AS الصندوق, tblCurrencies_CurrencyID.CurrencyName AS العملة, Round(dbo.tblFundsInventory.Amount ,3)AS [رصيد النظام], \r\n                   Round(   dbo.tblFundsInventory.Inventory,3) AS [رصيد الجرد],  Round(dbo.tblFundsInventory.Difference ,3) AS الفارق, tblAccounts_FundAccountID.AccountName AS [حساب الجرد], '' AS الفئات, \r\n                      dbo.tblFundsInventory.Notes AS ملاحظات, tblUsers_UserID.UserName AS المستخدم, '' AS التوقيع, dbo.tblFundsInventory.EnterTime AS [وقت الإدخال],\r\ncase when tblEntries.debited>0 then 'مرحل' else  'غير مرحل' end as [حالة القيد]\r\n,tblEntries.Debited\r\nFROM     tblEntries,    dbo.tblFundsInventory INNER JOIN\r\n                      dbo.tblAccounts tblAccounts_FundAccountID ON dbo.tblFundsInventory.FundAccountID = tblAccounts_FundAccountID.ID INNER JOIN\r\n                      dbo.tblCurrencies tblCurrencies_CurrencyID ON dbo.tblFundsInventory.CurrencyID = tblCurrencies_CurrencyID.ID INNER JOIN\r\n                      dbo.tblUsers tblUsers_UserID ON dbo.tblFundsInventory.UserID = tblUsers_UserID.ID LEFT OUTER JOIN\r\n                      dbo.tblAccounts tblAccounts_1 ON dbo.tblFundsInventory.InventoryAccountID = tblAccounts_1.ID\r\nwhere tblEntries.id=tblFundsInventory.EntryID";

		private CultureInfo culturez = new CultureInfo("en-US");

		private int x;

		private string colName;

		private string cellsValue;

		private string cellsNewValues;

		private int rowIndex;

		private DataTable dtsd;

		private DataTable dtsd2;

		private Cls_Permissions per = new Cls_Permissions();

		private cls_login bl1 = new cls_login();

		private double realAmount;

		private string users;

		private int click = 1;

		private int clickSecond;

		private IContainer components;

		private DataGridView dgv_currency;

		private Button button5;

		private Button button4;

		private Button button1;

		private Button button3;

		private Button btn_delete;

		private Button button2;

		private Button btn_update;

		private Button btn_add;

		private TextBoxX txt_notes;

		private TextBoxX txt_number;

		private TextBoxX txt_DeffAmount;

		private ComboBoxEx cmb_from_account;

		private ComboBoxEx cmb_currency;

		private DateTimePicker dtp2;

		private ComboBoxEx cmb_show;

		private Button tbn_send;

		private DateTimePicker dtp_date;

		private ComboBoxEx cmb_to_account;

		private BalloonTip ballon;

		private TextBoxX txt_invenAmount;

		private TextBoxX txtFoundAmount;

		private Button btn_unSend;

		private GroupBox groupBox1;

		private PanelEx panelEx2;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private Label label8;

		private Label label9;

		private Label label11;

		private GroupBox groupBox2;

		private Label label14;

		private Label label15;

		private Label label16;

		private Label label17;

		private Label label19;

		private Label label18;

		private TableLayoutPanel tableLayoutPanel1;

		private ComboBoxEx cmb_branch;

		private Label label23;

		public frm_Document_inventory()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button4_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (process_id > 0.0 && MessageBox.Show("هل ترغب في الغاء ترحيل فارق الجرد؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				result = Program.dal.ExecuteCommandCustom("update tblEntries set debited=0 where id=" + process_id);
				MessageBox.Show("تمت العملية بنجاح");
				refresh();
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		public void get_currency_accounts()
		{
			new DataTable();
			dt = bl.get_currences("sp_get_currency", "null");
			cmb_currency.DataSource = dt;
			cmb_currency.DisplayMember = dt.Columns[1].ToString();
			cmb_currency.ValueMember = dt.Columns[0].ToString();
			cmb_currency.Text = "";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "datetime";
			dataTable.Rows[0]["sho_diplay"] = "عرض حسب تاريخ محدد";
			dataTable.Rows.Add();
			dataTable.Rows[1]["sho_type"] = "null";
			dataTable.Rows[1]["sho_diplay"] = "كافة السجلات";
			cmb_show.DataSource = dataTable;
			cmb_show.DisplayMember = "sho_diplay";
			cmb_show.ValueMember = "sho_type";
		}

		private void frm_buy_currencies_Load(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				s = cmb_show.SelectedValue.ToString();
				refresh();
				txt_notes.Text = "";
				txt_number.Text = "";
				cmb_from_account.Text = clsSettings.FoundName;
				cmb_to_account.Text = "";
				txtFoundAmount.Text = "";
				txt_invenAmount.Text = "";
				txt_DeffAmount.Text = "0";
				cmb_currency.SelectedIndex = 0;
			}
			catch
			{
			}
		}

		public void add_new()
		{
			try
			{
				if (txt_DeffAmount.Text != "" && cmb_from_account.Text != "" && cmb_currency.Text != "")
				{
					if (cmb_to_account.Text.Equals(""))
					{
						MessageBox.Show("يجب اختيار حساب الفارق", " جرد الصندوق", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						dataAcess.Presentation.NativeInputState.Focus(cmb_to_account);
					}
					else
					{
						string[] array = new string[15]
						{
							clsSettings.userID.ToString(),
							dtp_date.Value.Date.ToString("M/d/yyyy"),
							txt_notes.Text,
							"insert",
							DateTime.Now.ToString(),
							DateTime.Now.Year.ToString(),
							null,
							cmb_currency.SelectedValue.ToString(),
							null,
							null,
							null,
							null,
							null,
							null,
							txt_DeffAmount.Text
						};
						array[8] = cmb_to_account.SelectedValue.ToString();
						array[9] = cmb_to_account.Text;
						array[10] = cmb_from_account.SelectedValue.ToString();
						array[11] = cmb_from_account.Text;
						array[6] = txtFoundAmount.Text;
						array[12] = "0";
						array[13] = txt_invenAmount.Text;
						try { result = bl.AddEdite_Fundiventory(array); }
						catch (Exception ex) { MessageBox.Show(ex.Message); return; }
						if (Convert.ToInt32(result) > 0)
						{
							s = cmb_show.SelectedValue.ToString();
							refresh();
						}
						else
						{
							MessageBox.Show(result, " جرد الصناديق", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
				}
				else
				{
					MessageBox.Show("يجب تعبئة كافة الحقول", "عملية  ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch
			{
			}
			cmb_currency.Text = "";
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (cmb_to_account.SelectedIndex > -1)
			{
				if (!bl.checkAccountProteced(cmb_to_account))
				{
					return;
				}
				if (cmb_from_account.SelectedIndex <= -1)
				{
					MessageBox.Show("اسم الحساب هذا غير صحيح", "جرد الصناديق ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_from_account);
				}
				else
				{
					if (!bl.checkAccountProteced(cmb_from_account))
					{
						return;
					}
					if (cmb_currency.SelectedIndex <= -1)
					{
						MessageBox.Show("خطأ في اختيار عملة", "جرد الصناديق ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						dataAcess.Presentation.NativeInputState.Focus(cmb_currency);
						return;
					}
					dtsd2 = new DataTable();
					dtsd2 = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
					if (dtsd2.Rows.Count > 0)
					{
						MessageBox.Show(" لايمكن اتمام عملية الاضافة  بسبب قيود اقفال العمليات  ", "اضافة ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (!(DateTime.Now.Date.ToString("M/d/yyyy") != dtp_date.Value.Date.ToString("M/d/yyyy")))
					{
						add_new();
					}
					else if (MessageBox.Show("انت على وشك الاضافة بتاريخ مختلف \n هل تريد المتابعة ؟", " جرد الصناديق", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						add_new();
					}
				}
			}
			else
			{
				MessageBox.Show("اسم الحساب هذا غير صحيح", "جرد الصناديق ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_to_account);
			}
		}

		public void refresh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				if (cmb_show.SelectedIndex == 1)
				{
					dgv_currency.DataSource = Requests.getData(query + users + " order by dbo.tblFundsInventory.entryid");
				}
				else
				{
					dgv_currency.DataSource = Requests.getData(query + users + " and dbo.tblFundsInventory.TheDate='" + dtp2.Value.Date.ToString("M/d/yyyy") + "' order by dbo.tblFundsInventory.entryid");
				}
				txt_DeffAmount.Text = "0";
				txt_number.Text = "";
				txt_notes.Text = "";
				txtFoundAmount.Text = "";
				txt_invenAmount.Text = "";
				cmb_currency.Text = "";
				dataAcess.Presentation.NativeInputState.Focus(txt_DeffAmount);
				s = cmb_show.SelectedValue.ToString();
				dgv_currency.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
			dataAcess.Presentation.NativeInputState.Focus(txt_DeffAmount);
			cmb_currency.Text = "";
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			s = "not";
			refresh();
		}

		public void get_SelectBranch_accounts()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				if (cmb_branch.SelectedIndex == 0)
				{
					dataTable2 = bl.GetMyBranchAccounts("and accountnumber like '1211%' and accountnumber<>'1211'", "0");
					dataTable = bl.GetMyBranchAccounts(" and accountNumber not like '412%' ", "0");
				}
				else
				{
					dataTable2 = bl.GetMyBranchAccounts("and accountnumber like '1211%' and accountnumber<>'1211'", cmb_branch.SelectedValue.ToString());
					dataTable = bl.GetMyBranchAccounts(" and accountNumber not like '412%' ", cmb_branch.SelectedValue.ToString());
				}
				cmb_from_account.DataSource = null;
				cmb_to_account.DataSource = null;
				cmb_to_account.DataSource = dataTable;
				cmb_to_account.DisplayMember = dataTable.Columns[2].ToString();
				cmb_to_account.ValueMember = dataTable.Columns[0].ToString();
				cmb_to_account.Text = "";
				cmb_from_account.DataSource = dataTable2;
				cmb_from_account.DisplayMember = dataTable2.Columns[2].ToString();
				cmb_from_account.ValueMember = dataTable2.Columns[0].ToString();
				cmb_from_account.Text = clsSettings.FoundName;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void get_accounts()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			DataTable dataTable2 = bl.getBranch_Accounts(" and accountNumber not like '412%' ");
			DataTable dataTable = ReferenceData.Accounts("accountnumber like '1211%' and accountnumber<>'1211'");
			cmb_from_account.DataSource = dataTable;
			cmb_from_account.DisplayMember = "accountname";
			cmb_from_account.ValueMember = "id";
			cmb_to_account.DataSource = dataTable2;
			cmb_to_account.DisplayMember = dataTable2.Columns[2].ToString();
			cmb_to_account.ValueMember = dataTable2.Columns[0].ToString();
			cmb_to_account.Text = "";
			cmb_from_account.Text = clsSettings.FoundName;
		}

		private void cmb_show_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				s = cmb_show.SelectedValue.ToString();
			}
			catch
			{
			}
		}

		public void select()
		{
			try
			{
				if (dgv_currency.CurrentRow.Index < dgv_currency.Rows.Count - 1)
				{
					process_id = Convert.ToDouble(dgv_currency.CurrentRow.Cells[0].Value.ToString());
					txt_number.Text = process_id.ToString();
					cmb_from_account.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
					cmb_currency.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
					txtFoundAmount.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
					txt_invenAmount.Text = dgv_currency.CurrentRow.Cells[5].Value.ToString();
					cmb_to_account.Text = dgv_currency.CurrentRow.Cells[7].Value.ToString();
					dtp_date.Value = events.DetectDateTimeFormat(dgv_currency.CurrentRow.Cells[1].Value, culturez);
					txt_notes.Text = dgv_currency.CurrentRow.Cells[9].Value.ToString();
					if (dgv_currency.CurrentRow.Cells["debited"].Value.ToString().Contains("0"))
					{
						tbn_send.Enabled = true;
						btn_unSend.Enabled = false;
					}
					else if (dgv_currency.CurrentRow.Cells["debited"].Value.ToString().Contains("1"))
					{
						tbn_send.Enabled = false;
						btn_unSend.Enabled = true;
					}
					else
					{
						tbn_send.Enabled = false;
						btn_unSend.Enabled = false;
					}
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
				}
				else
				{
					tbn_send.Enabled = false;
					btn_unSend.Enabled = false;
					btn_delete.Enabled = false;
					btn_update.Enabled = false;
					txt_DeffAmount.Text = "0";
					using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
					txt_notes.Text = "";
					txt_number.Text = "";
					cmb_from_account.Text = "";
					cmb_to_account.Text = "";
					txtFoundAmount.Text = "";
					txt_invenAmount.Text = "";
					txt_DeffAmount.Text = "0";
				}
			}
			catch
			{
			}
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (x == 0)
			{
				select();
				x = 1;
			}
		}

		public void edit()
		{
			try
			{
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (txt_number.Text != null)
				{
					if (dialogResult == DialogResult.Yes && txt_DeffAmount.Text != "" && cmb_from_account.Text != "" && cmb_currency.Text != "")
					{
						string[] array = new string[15]
						{
							clsSettings.userID.ToString(),
							dtp_date.Value.Date.ToString("M/d/yyyy"),
							txt_notes.Text,
							"update",
							DateTime.Now.ToString(),
							DateTime.Now.Year.ToString(),
							null,
							cmb_currency.SelectedValue.ToString(),
							null,
							null,
							null,
							null,
							null,
							null,
							txt_DeffAmount.Text
						};
						array[8] = cmb_to_account.SelectedValue.ToString();
						array[9] = cmb_to_account.Text;
						array[10] = cmb_from_account.SelectedValue.ToString();
						array[11] = cmb_from_account.Text;
						array[6] = txtFoundAmount.Text;
						array[12] = process_id.ToString();
						array[13] = txt_invenAmount.Text;
						try { result = bl.AddEdite_Fundiventory(array); }
						catch (Exception ex) { MessageBox.Show(ex.Message); return; }
						getColumnsName();
						rowIndex = Convert.ToInt32(dgv_currency.CurrentRow.Cells[0].Value.ToString());
						if (Convert.ToInt32(result) > 0)
						{
							MessageBox.Show("تمت العملية بنجــــــاح", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							s = "not";
							refresh();
							getNewValue();
							Program.dal.insertAll_intoHistory(rowIndex.ToString(), "تعديل", "جرد الصندوق", colName, cellsValue, cellsNewValues, dtp_date.Value.Date.ToString("M/d/yyyy"), clsSettings.userID.ToString(), DateTime.Now.ToString());
						}
						else
						{
							MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
				}
				else
				{
					MessageBox.Show("يجب   اختيار سجل اولا\u064b", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch
			{
			}
		}

		public void getColumnsName()
		{
			try
			{
				colName = dgv_currency.Columns[0].HeaderText.ToString();
				cellsValue = dgv_currency.CurrentRow.Cells[0].Value.ToString();
				cellsNewValues = "";
				for (int i = 1; i < dgv_currency.Columns.Count; i++)
				{
					colName = colName + "," + dgv_currency.Columns[i].HeaderText.ToString();
					cellsValue = cellsValue + "," + dgv_currency.CurrentRow.Cells[i].Value;
				}
			}
			catch
			{
			}
		}

		public void getNewValue()
		{
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (Convert.ToInt32(dgv_currency.Rows[i].Cells[0].Value.ToString()) == rowIndex)
					{
						cellsNewValues = dgv_currency.Rows[i].Cells[0].Value.ToString();
						for (int j = 1; j < dgv_currency.Columns.Count; j++)
						{
							cellsNewValues = cellsNewValues + "," + dgv_currency.Rows[i].Cells[j].Value;
						}
						break;
					}
				}
			}
			catch
			{
			}
		}

		private void btn_delete_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				if (!bl.checkAccountProteced(cmb_from_account) || !bl.checkAccountProteced(cmb_to_account))
				{
					return;
				}
				dtsd = new DataTable();
				dtsd2 = new DataTable();
				dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dgv_currency.CurrentRow.Cells[1].Value?.ToString() + "' ORDER BY tblLockProsesses. id DESC");
				if (dtsd.Rows.Count <= 0)
				{
					if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes && process_id != 0.0)
					{
						getColumnsName();
						result = Program.dal.ExecuteCommandCustom("delete from tblFundsInventory where entryid=" + process_id + "; delete from tblentries where id=" + process_id);
						if (result != "-1" && result != "0")
						{
							Program.dal.insertAll_intoHistory(dgv_currency.CurrentRow.Cells[0].Value.ToString(), "حذف", "جرد الصندوق", colName, cellsValue, cellsNewValues, dtp_date.Value.Date.ToString("M/d/yyyy"), clsSettings.userID.ToString(), DateTime.Now.ToString());
							MessageBox.Show("  تمت العملية بنجاح", "حذف", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							refresh();
						}
						else
						{
							MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", " حذف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
				}
				else
				{
					MessageBox.Show(" لايمكن اتمام عملية الحذف بسبب قيود اقفال العمليات  ", "حذف ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}

		public void tooltipShow(object text)
		{
			CurrencyInfo currency = new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);
			TextBox textBox = (TextBox)text;
			try
			{
				if (textBox.Text != "")
				{
					ToWord toWord = new ToWord(Convert.ToDecimal(textBox.Text), currency);
					ballon.SetBalloonCaption(textBox, toWord.ConvertToArabic().ToString());
					ballon.SetBalloonText(textBox, $"{Convert.ToDouble(textBox.Text):n0}");
					ballon.ShowBalloon(textBox);
				}
				else
				{
					ballon.CloseBalloon();
				}
			}
			catch
			{
			}
		}

		private void txt_amount_TextChanged(object sender, EventArgs e)
		{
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

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!cmb_currency.Text.Equals("") && !cmb_from_account.Text.Equals("") && cmb_from_account.SelectedIndex >= 0 && cmb_currency.SelectedIndex >= 0)
			{
				try
				{
					DataTable dataTable = new DataTable();
					dataTable = Requests.getData("select sum(amount) as total from vewMain where accountid=" + cmb_from_account.SelectedValue.ToString() + "  and currencyid='" + cmb_currency.SelectedValue.ToString() + "'");
					if (dataTable.Rows.Count > 0)
					{
						txtFoundAmount.Text = dataTable.Rows[0][0].ToString();
					}
					else
					{
						txtFoundAmount.Text = "0";
					}
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
					return;
				}
			}
			txtFoundAmount.Text = "0";
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (cmb_to_account.SelectedIndex > -1 && cmb_from_account.SelectedIndex > -1 && cmb_currency.SelectedIndex > -1)
			{
				if (bl.checkAccountProteced(cmb_from_account) && bl.checkAccountProteced(cmb_to_account))
				{
					dtsd = new DataTable();
					dtsd2 = new DataTable();
					dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dgv_currency.CurrentRow.Cells[1].Value?.ToString() + "' ORDER BY tblLockProsesses. id DESC");
					dtsd2 = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
					if (dtsd.Rows.Count > 0 || dtsd2.Rows.Count > 0)
					{
						MessageBox.Show(" لايمكن اتمام عملية التعديل بسبب قيود اقفال العمليات  ", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (!(DateTime.Now.Date.ToString("M/d/yyyy") != dtp_date.Value.Date.ToString("M/d/yyyy")))
					{
						edit();
					}
					else if (MessageBox.Show("انت على وشك الاضافة بتاريخ مختلف \n هل تريد المتابعة ؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						edit();
					}
				}
			}
			else
			{
				MessageBox.Show("يجب اختيار الحسابات والعملة بشكل صحيح");
			}
		}

		private void text_leav(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
			ballon.CloseBalloon();
		}

		private void frm_sell_currencies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_SimpleTies_FormClosing(object sender, FormClosingEventArgs e)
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

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_account2_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void frm_SimpleTies_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_date.Format = DateTimePickerFormat.Custom;
			dtp_date.CustomFormat = "dd/MM/yyyy";
			dtp2.Format = DateTimePickerFormat.Custom;
			dtp2.CustomFormat = "dd/MM/yyyy";
			tbn_send.Enabled = false;
			btn_unSend.Enabled = false;
			bl1.getBranches(cmb_branch);
			if (clsSettings.userGroupName.Contains("مدراء النظام"))
			{
				cmb_branch.Enabled = true;
				return;
			}
			cmb_branch.Text = clsSettings.userGroupName;
			cmb_branch.Enabled = false;
		}

		private void txt_amount_KeyPress(object sender, KeyPressEventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			if (!char.IsControl(e.KeyChar))
			{
				if (char.IsDigit(e.KeyChar) || e.KeyChar == '.')
				{
					ballon.CloseBalloon();
					return;
				}
				e.Handled = true;
				ballon.SetBalloonCaption(textBox, "ارقام فقط !!");
				ballon.SetBalloonText(textBox, "لايمكن اضافة حروف في هذا الحقل");
				ballon.ShowBalloon(textBox);
				dataAcess.Presentation.NativeInputState.Focus(textBox);
			}
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void frm_SimpleTies_Shown(object sender, EventArgs e)
		{
			dataAcess.Presentation.NativeInputState.Focus(txt_DeffAmount);
			get_currency_accounts();
			get_accounts();
			s = "not";
			dataAcess.Presentation.NativeInputState.Focus(txt_DeffAmount);
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (process_id > 0.0 && MessageBox.Show("هل ترغب في ترحيل فارق الجرد؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				if (!txt_DeffAmount.Text.Equals("0"))
				{
					result = AccountCeilingPosting.RunBatch("update tblEntries set debited=1 where id=" + process_id, Convert.ToInt64(process_id), AccountCeilingPosting.ExistingDocumentDebits);
					if (result != "ok") { MessageBox.Show(result); return; }
					MessageBox.Show("تمت العملية بنجاح");
					refresh();
				}
				else
				{
					MessageBox.Show("لايمكن ترحيل الفارق صفر", "جرد الصندوق  ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}

		private void txtFoundAmount_TextChanged(object sender, EventArgs e)
		{
			realAmount = 0.0;
			if (txtFoundAmount.Text != "")
			{
				if (txt_invenAmount.Text != "")
				{
					realAmount = Convert.ToDouble(txt_invenAmount.Text);
				}
				else
				{
					realAmount = 0.0;
				}
				if (Convert.ToDouble(txtFoundAmount.Text) >= 0.0)
				{
					txt_DeffAmount.Text = (realAmount - Convert.ToDouble(txtFoundAmount.Text)).ToString();
				}
				else if (Convert.ToDouble(txtFoundAmount.Text) < 0.0)
				{
					txt_DeffAmount.Text = (realAmount - -1.0 * Convert.ToDouble(txtFoundAmount.Text)).ToString();
				}
			}
			else if (txt_invenAmount.Text != "")
			{
				txt_DeffAmount.Text = txt_invenAmount.Text;
			}
			else
			{
				txt_DeffAmount.Text = "0";
			}
		}

		private void txt_invenAmount_TextChanged(object sender, EventArgs e)
		{
			if (txt_invenAmount.Text != "")
			{
				realAmount = Convert.ToDouble(txt_invenAmount.Text);
				if (!(txtFoundAmount.Text != ""))
				{
					txt_DeffAmount.Text = txt_invenAmount.Text;
				}
				else if (Convert.ToDouble(txtFoundAmount.Text) >= 0.0)
				{
					txt_DeffAmount.Text = (realAmount - Convert.ToDouble(txtFoundAmount.Text)).ToString();
				}
				else if (Convert.ToDouble(txtFoundAmount.Text) < 0.0)
				{
					txt_DeffAmount.Text = (realAmount - -1.0 * Convert.ToDouble(txtFoundAmount.Text)).ToString();
				}
				return;
			}
			realAmount = 0.0;
			if (txtFoundAmount.Text != "")
			{
				if (Convert.ToDouble(txtFoundAmount.Text) >= 0.0)
				{
					txt_DeffAmount.Text = (realAmount - Convert.ToDouble(txtFoundAmount.Text)).ToString();
				}
				else if (Convert.ToDouble(txtFoundAmount.Text) < 0.0)
				{
					txt_DeffAmount.Text = (realAmount - -1.0 * Convert.ToDouble(txtFoundAmount.Text)).ToString();
				}
			}
			else
			{
				txt_DeffAmount.Text = "0";
			}
		}

		private void cmb_from_account_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!cmb_currency.Text.Equals("") && !cmb_from_account.Text.Equals("") && cmb_from_account.SelectedIndex >= 0 && cmb_currency.SelectedIndex >= 0)
			{
				try
				{
					DataTable dataTable = new DataTable();
					dataTable = Requests.getData("select sum(amount) as total from vewMain where accountid=" + cmb_from_account.SelectedValue.ToString() + "  and currencyid='" + cmb_currency.SelectedValue.ToString() + "'");
					if (dataTable.Rows.Count > 0)
					{
						txtFoundAmount.Text = dataTable.Rows[0][0].ToString();
					}
					else
					{
						txtFoundAmount.Text = "0";
					}
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
					return;
				}
			}
			txtFoundAmount.Text = "0";
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
			if (x == 1)
			{
				select();
			}
		}

		private void dgv_currency_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_currency_CellLeave(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void cmb_from_account_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
		{
			users = " and tblAccounts_FundAccountID.id in(775288) ";
			getUsers();
			if (cmb_branch.SelectedIndex >= 0)
			{
				get_SelectBranch_accounts();
			}
		}

		private void getUsers()
		{
			if (cmb_branch.SelectedIndex >= 0)
			{
				if (cmb_branch.Enabled)
				{
					if (cmb_branch.SelectedIndex == 0)
					{
						users = "";
					}
					else
					{
						users = bl1.getsList_OFAcc(cmb_branch.SelectedValue.ToString());
					}
				}
				else if (cmb_branch.SelectedIndex > 0)
				{
					users = bl1.getsList_OFAcc(Program.groupUser_id.ToString());
				}
			}
			else
			{
				users = "775288883";
			}
			if (users != "" && users != string.Empty)
			{
				users = " and (tblAccounts_FundAccountID.id in(" + users + ") or tblAccounts_1.id in(" + users + ")) ";
			}
		}

		private void cmb_to_account_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		private void cmb_from_account_Click(object sender, EventArgs e)
		{
			try
			{
				if (click == 2 && clickSecond == Convert.ToInt16(DateTime.Now.Second))
				{
					click = 1;
					new frm_SearshAccount(((ComboBox)sender).Text, sender).ShowDialog();
				}
				else
				{
					click = 2;
					clickSecond = Convert.ToInt16(DateTime.Now.Second);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_Document_inventory));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.tbn_send = new System.Windows.Forms.Button();
			this.dtp_date = new System.Windows.Forms.DateTimePicker();
			this.dtp2 = new System.Windows.Forms.DateTimePicker();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_number = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_invenAmount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txtFoundAmount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_DeffAmount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_to_account = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_from_account = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_add = new System.Windows.Forms.Button();
			this.cmb_show = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_update = new System.Windows.Forms.Button();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button2 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.btn_unSend = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label23 = new System.Windows.Forms.Label();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label8 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.label14 = new System.Windows.Forms.Label();
			this.label15 = new System.Windows.Forms.Label();
			this.label16 = new System.Windows.Forms.Label();
			this.label17 = new System.Windows.Forms.Label();
			this.label19 = new System.Windows.Forms.Label();
			this.label18 = new System.Windows.Forms.Label();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox1.SuspendLayout();
			this.panelEx2.SuspendLayout();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.tbn_send.Enabled = false;
			this.tbn_send.Font = new System.Drawing.Font("Tahoma", 6.5f, System.Drawing.FontStyle.Bold);
			this.tbn_send.Image = Station_System.Properties.Resources.Go_back;
			this.tbn_send.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tbn_send.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.tbn_send.Location = new System.Drawing.Point(120, 24);
			this.tbn_send.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.tbn_send.Name = "tbn_send";
			this.tbn_send.Size = new System.Drawing.Size(110, 39);
			this.tbn_send.TabIndex = 82;
			this.tbn_send.Text = "ترحيل الفارق";
			this.tbn_send.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.tbn_send.UseVisualStyleBackColor = true;
			this.tbn_send.Click += new System.EventHandler(button7_Click);
			this.dtp_date.Location = new System.Drawing.Point(13, 20);
			this.dtp_date.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_date.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_date.Name = "dtp_date";
			this.dtp_date.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_date.Size = new System.Drawing.Size(130, 24);
			this.dtp_date.TabIndex = 9;
			this.dtp_date.ValueChanged += new System.EventHandler(dtp2_ValueChanged);
			this.dtp2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp2.Location = new System.Drawing.Point(471, 83);
			this.dtp2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp2.Name = "dtp2";
			this.dtp2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp2.Size = new System.Drawing.Size(182, 24);
			this.dtp2.TabIndex = 99;
			this.dtp2.ValueChanged += new System.EventHandler(dtp2_ValueChanged);
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_notes.Location = new System.Drawing.Point(13, 55);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_notes.Multiline = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Size = new System.Drawing.Size(304, 93);
			this.txt_notes.TabIndex = 8;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.txt_number.Border.Class = "TextBoxBorder";
			this.txt_number.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_number.Enabled = false;
			this.txt_number.Location = new System.Drawing.Point(191, 20);
			this.txt_number.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_number.Multiline = true;
			this.txt_number.Name = "txt_number";
			this.txt_number.PreventEnterBeep = true;
			this.txt_number.Size = new System.Drawing.Size(126, 26);
			this.txt_number.TabIndex = 0;
			this.txt_number.TabStop = false;
			this.txt_number.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_invenAmount.AutoSelectAll = true;
			this.txt_invenAmount.BackColor = System.Drawing.Color.White;
			this.txt_invenAmount.Border.Class = "TextBoxBorder";
			this.txt_invenAmount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_invenAmount.Location = new System.Drawing.Point(10, 57);
			this.txt_invenAmount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_invenAmount.Multiline = true;
			this.txt_invenAmount.Name = "txt_invenAmount";
			this.txt_invenAmount.PreventEnterBeep = true;
			this.txt_invenAmount.Size = new System.Drawing.Size(107, 26);
			this.txt_invenAmount.TabIndex = 4;
			this.txt_invenAmount.TextChanged += new System.EventHandler(txt_invenAmount_TextChanged);
			this.txt_invenAmount.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_invenAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_invenAmount.Leave += new System.EventHandler(text_leav);
			this.txtFoundAmount.AutoSelectAll = true;
			this.txtFoundAmount.BackColor = System.Drawing.Color.White;
			this.txtFoundAmount.Border.Class = "TextBoxBorder";
			this.txtFoundAmount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txtFoundAmount.Location = new System.Drawing.Point(189, 57);
			this.txtFoundAmount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txtFoundAmount.Multiline = true;
			this.txtFoundAmount.Name = "txtFoundAmount";
			this.txtFoundAmount.PreventEnterBeep = true;
			this.txtFoundAmount.Size = new System.Drawing.Size(142, 26);
			this.txtFoundAmount.TabIndex = 3;
			this.txtFoundAmount.TextChanged += new System.EventHandler(txtFoundAmount_TextChanged);
			this.txtFoundAmount.Enter += new System.EventHandler(txt_amount_Enter);
			this.txtFoundAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txtFoundAmount.Leave += new System.EventHandler(text_leav);
			this.txt_DeffAmount.AutoSelectAll = true;
			this.txt_DeffAmount.BackColor = System.Drawing.Color.White;
			this.txt_DeffAmount.Border.Class = "TextBoxBorder";
			this.txt_DeffAmount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_DeffAmount.Enabled = false;
			this.txt_DeffAmount.Location = new System.Drawing.Point(10, 90);
			this.txt_DeffAmount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_DeffAmount.Multiline = true;
			this.txt_DeffAmount.Name = "txt_DeffAmount";
			this.txt_DeffAmount.PreventEnterBeep = true;
			this.txt_DeffAmount.Size = new System.Drawing.Size(320, 26);
			this.txt_DeffAmount.TabIndex = 5;
			this.txt_DeffAmount.Text = "0";
			this.txt_DeffAmount.TextChanged += new System.EventHandler(txt_amount_TextChanged);
			this.txt_DeffAmount.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_DeffAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_DeffAmount.Leave += new System.EventHandler(text_leav);
			this.cmb_to_account.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_to_account.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_to_account.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_to_account.DisplayMember = "Text";
			this.cmb_to_account.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_to_account.FormattingEnabled = true;
			this.cmb_to_account.ItemHeight = 22;
			this.cmb_to_account.Location = new System.Drawing.Point(10, 125);
			this.cmb_to_account.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_to_account.Name = "cmb_to_account";
			this.cmb_to_account.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_to_account.Size = new System.Drawing.Size(321, 28);
			this.cmb_to_account.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_to_account.TabIndex = 6;
			this.cmb_to_account.SelectedIndexChanged += new System.EventHandler(cmb_account2_SelectedIndexChanged);
			this.cmb_to_account.TextChanged += new System.EventHandler(cmb_account2_TextChanged);
			this.cmb_to_account.Click += new System.EventHandler(cmb_from_account_Click);
			this.cmb_to_account.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(cmb_to_account_MouseDoubleClick);
			this.cmb_from_account.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_from_account.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_from_account.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_from_account.DisplayMember = "Text";
			this.cmb_from_account.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_from_account.FormattingEnabled = true;
			this.cmb_from_account.ItemHeight = 22;
			this.cmb_from_account.Location = new System.Drawing.Point(163, 26);
			this.cmb_from_account.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_from_account.Name = "cmb_from_account";
			this.cmb_from_account.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_from_account.Size = new System.Drawing.Size(169, 28);
			this.cmb_from_account.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_from_account.TabIndex = 1;
			this.cmb_from_account.SelectedIndexChanged += new System.EventHandler(cmb_from_account_SelectedIndexChanged);
			this.cmb_from_account.TextChanged += new System.EventHandler(cmb_accounts_TextChanged);
			this.cmb_from_account.Click += new System.EventHandler(cmb_from_account_Click);
			this.cmb_from_account.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(cmb_from_account_MouseDoubleClick);
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(748, 24);
			this.btn_add.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(89, 39);
			this.btn_add.TabIndex = 8;
			this.btn_add.Text = "اضــــافة";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.cmb_show.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_show.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_show.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_show.DisplayMember = "Text";
			this.cmb_show.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_show.Font = new System.Drawing.Font("Tahoma", 8f);
			this.cmb_show.FormattingEnabled = true;
			this.cmb_show.ItemHeight = 22;
			this.cmb_show.Location = new System.Drawing.Point(656, 82);
			this.cmb_show.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_show.Name = "cmb_show";
			this.cmb_show.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_show.Size = new System.Drawing.Size(182, 28);
			this.cmb_show.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_show.TabIndex = 122;
			this.cmb_show.SelectedIndexChanged += new System.EventHandler(cmb_show_SelectedIndexChanged);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(656, 24);
			this.btn_update.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(89, 39);
			this.btn_update.TabIndex = 9;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.cmb_currency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_currency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_currency.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_currency.DisplayMember = "Text";
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 22;
			this.cmb_currency.Location = new System.Drawing.Point(10, 26);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_currency.Size = new System.Drawing.Size(107, 28);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 2;
			this.cmb_currency.SelectedIndexChanged += new System.EventHandler(cmb_currency_SelectedIndexChanged);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Zoom;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(471, 24);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(89, 39);
			this.button2.TabIndex = 12;
			this.button2.Text = "بحــــث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(6, 67);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(342, 39);
			this.button5.TabIndex = 553;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(563, 24);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(89, 39);
			this.btn_delete.TabIndex = 10;
			this.btn_delete.Text = "حـــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.button3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button3.Image = (System.Drawing.Image)resources.GetObject("button3.Image");
			this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button3.Location = new System.Drawing.Point(352, 24);
			this.button3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(114, 39);
			this.button3.TabIndex = 13;
			this.button3.Text = "طباعة الكل";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click);
			this.btn_unSend.Enabled = false;
			this.btn_unSend.Font = new System.Drawing.Font("Tahoma", 6.5f, System.Drawing.FontStyle.Bold);
			this.btn_unSend.Image = Station_System.Properties.Resources.Erase1;
			this.btn_unSend.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_unSend.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_unSend.Location = new System.Drawing.Point(6, 24);
			this.btn_unSend.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_unSend.Name = "btn_unSend";
			this.btn_unSend.Size = new System.Drawing.Size(110, 39);
			this.btn_unSend.TabIndex = 88;
			this.btn_unSend.Text = "الغاء الترحيل";
			this.btn_unSend.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_unSend.UseVisualStyleBackColor = true;
			this.btn_unSend.Click += new System.EventHandler(button4_Click);
			this.button4.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button4.Image = (System.Drawing.Image)resources.GetObject("button4.Image");
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(234, 24);
			this.button4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(114, 39);
			this.button4.TabIndex = 88;
			this.button4.Text = "طباعة المحدد";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(352, 67);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(114, 39);
			this.button1.TabIndex = 11;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
			this.dgv_currency.Location = new System.Drawing.Point(3, 370);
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
			this.dgv_currency.Size = new System.Drawing.Size(1490, 486);
			this.dgv_currency.TabIndex = 212;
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
			this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox1.Controls.Add(this.panelEx2);
			this.groupBox1.Controls.Add(this.groupBox4);
			this.groupBox1.Controls.Add(this.groupBox3);
			this.groupBox1.Controls.Add(this.groupBox2);
			this.groupBox1.Location = new System.Drawing.Point(314, 3);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(868, 360);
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
			this.panelEx2.Size = new System.Drawing.Size(864, 34);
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
			this.panelEx2.Text = "جـــــــــــرد الصنــــــــاديق";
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
			this.cmb_branch.Location = new System.Drawing.Point(22, 4);
			this.cmb_branch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch.Size = new System.Drawing.Size(127, 28);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1014;
			this.cmb_branch.SelectedIndexChanged += new System.EventHandler(cmb_branch_SelectedIndexChanged);
			this.label23.AutoSize = true;
			this.label23.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label23.ForeColor = System.Drawing.Color.White;
			this.label23.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label23.Location = new System.Drawing.Point(156, 10);
			this.label23.Name = "label23";
			this.label23.Size = new System.Drawing.Size(36, 17);
			this.label23.TabIndex = 1015;
			this.label23.Text = "الفرع";
			this.groupBox4.Controls.Add(this.tbn_send);
			this.groupBox4.Controls.Add(this.button1);
			this.groupBox4.Controls.Add(this.dtp2);
			this.groupBox4.Controls.Add(this.button4);
			this.groupBox4.Controls.Add(this.button3);
			this.groupBox4.Controls.Add(this.btn_delete);
			this.groupBox4.Controls.Add(this.button5);
			this.groupBox4.Controls.Add(this.button2);
			this.groupBox4.Controls.Add(this.btn_update);
			this.groupBox4.Controls.Add(this.btn_unSend);
			this.groupBox4.Controls.Add(this.btn_add);
			this.groupBox4.Controls.Add(this.cmb_show);
			this.groupBox4.Location = new System.Drawing.Point(11, 238);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(844, 118);
			this.groupBox4.TabIndex = 10;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.label8);
			this.groupBox3.Controls.Add(this.dtp_date);
			this.groupBox3.Controls.Add(this.label9);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Controls.Add(this.txt_notes);
			this.groupBox3.Controls.Add(this.txt_number);
			this.groupBox3.Location = new System.Drawing.Point(11, 70);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(396, 164);
			this.groupBox3.TabIndex = 7;
			this.groupBox3.TabStop = false;
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label8.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label8.Location = new System.Drawing.Point(322, 26);
			this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(68, 17);
			this.label8.TabIndex = 205;
			this.label8.Text = "رقم السند";
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label9.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label9.Location = new System.Drawing.Point(323, 61);
			this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(59, 17);
			this.label9.TabIndex = 208;
			this.label9.Text = "ملاحظات";
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label11.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label11.Location = new System.Drawing.Point(144, 25);
			this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(43, 17);
			this.label11.TabIndex = 208;
			this.label11.Text = "التاريخ";
			this.groupBox2.Controls.Add(this.label14);
			this.groupBox2.Controls.Add(this.label15);
			this.groupBox2.Controls.Add(this.label16);
			this.groupBox2.Controls.Add(this.label17);
			this.groupBox2.Controls.Add(this.label19);
			this.groupBox2.Controls.Add(this.label18);
			this.groupBox2.Controls.Add(this.cmb_from_account);
			this.groupBox2.Controls.Add(this.cmb_currency);
			this.groupBox2.Controls.Add(this.txtFoundAmount);
			this.groupBox2.Controls.Add(this.txt_invenAmount);
			this.groupBox2.Controls.Add(this.txt_DeffAmount);
			this.groupBox2.Controls.Add(this.cmb_to_account);
			this.groupBox2.Location = new System.Drawing.Point(414, 70);
			this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Size = new System.Drawing.Size(441, 164);
			this.groupBox2.TabIndex = 0;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "بيانات الصندوق";
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label14.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label14.Location = new System.Drawing.Point(119, 28);
			this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(44, 17);
			this.label14.TabIndex = 201;
			this.label14.Text = "العملة";
			this.label15.AutoSize = true;
			this.label15.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label15.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label15.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label15.Location = new System.Drawing.Point(334, 27);
			this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(57, 17);
			this.label15.TabIndex = 200;
			this.label15.Text = "الصندوق";
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label16.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label16.Location = new System.Drawing.Point(334, 62);
			this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(90, 17);
			this.label16.TabIndex = 202;
			this.label16.Text = "رصيد الصندوق";
			this.label17.AutoSize = true;
			this.label17.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label17.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label17.Location = new System.Drawing.Point(120, 61);
			this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(67, 17);
			this.label17.TabIndex = 204;
			this.label17.Text = "مبلغ الجرد";
			this.label19.AutoSize = true;
			this.label19.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label19.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label19.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label19.Location = new System.Drawing.Point(334, 130);
			this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(86, 17);
			this.label19.TabIndex = 203;
			this.label19.Text = "حساب الفارق";
			this.label18.AutoSize = true;
			this.label18.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label18.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label18.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label18.Location = new System.Drawing.Point(334, 93);
			this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(69, 17);
			this.label18.TabIndex = 203;
			this.label18.Text = "فارق الجرد";
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 860);
			this.tableLayoutPanel1.TabIndex = 249;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1496, 860);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_Document_inventory";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "جرد الصناديق";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_SimpleTies_FormClosing);
			base.Load += new System.EventHandler(frm_SimpleTies_Load);
			base.Shown += new System.EventHandler(frm_SimpleTies_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.panelEx2.ResumeLayout(false);
			this.panelEx2.PerformLayout();
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
