using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using Station_System.BL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;

namespace Station_System.PL
{
	public class frm_MixesTies : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dt = new DataTable();

		private Cls_Permissions per = new Cls_Permissions();

		private cls_login bl1 = new cls_login();

		private double exchange_price = 1.0;

		private double total;

		private DataTable dtn = new DataTable();

		private double deptor;

		private double creditor;

		private DataTable dtCheckAmount;

		private bool ckeck;

		private string result;

		private DataTable dtsd;

		private DataTable dtsd2;

		private string colName;

		private string cellsValue;

		private string cellsNewValues;

		private string indexRow;

		private string fromAccounts;

		private string toaccounts;

		private double maden;

		private double daen;

		private DialogResult r;

		private int counter;

		private int counts;

		private DataTable DtMixesTies;

		private string theDate;

		private string MyBranch_mixesTiesId;

		private double detail_id;

		private CultureInfo culturez = new CultureInfo("en-US");

		private string amount11;

		private string amount22;

		private ReportDataSource rs = new ReportDataSource();

		private DataTable dtxx = new DataTable();

		private string deffAccounts;

		private string users;

		private string accounts;

		private int click = 1;

		private int clickSecond;

		private IContainer components;

		private DateTimePicker dtp_date;

		private DateTimePicker dtp2;

		private TextBoxX txt_number;

		private DataGridView dgv_mixTises;

		private Button btn_NewTies;

		private ComboBoxEx cmb_show;

		private Button btn_print;

		private Button button5;

		private Button btn_send;

		private Button btn_unsendT;

		private TextBoxX txt_tiesNotes;

		private TextBoxX txt_tiesStatues;

		private TextBoxX txt_userName;

		private TextBoxX txt_amoutTotal;

		private TextBoxX txt_acco_id;

		private TextBoxX txt_amount;

		private Button btn_Add;

		private Button button7;

		private ComboBoxEx cmb_accounts;

		private TextBoxX txt_Notes;

		private TextBoxX txt_changePrice;

		private Button btn_delete;

		private ComboBoxEx cmb_TiesType;

		private ComboBoxEx cmb_currency;

		private Button btn_ref;

		private Button btn_TiesDelete;

		private Button btn_priv;

		private Button btn_next;

		private Label lbl_counter;

		private Button btn_unsend;

		private Button button1;

		private BalloonTip ballon;

		private GroupBox groupBox1;

		private PanelEx panelEx3;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private Label label1;

		private Label label14;

		private Label label15;

		private Label label22;

		private GroupBox groupBox2;

		private Label label17;

		private Label label19;

		private Label label20;

		private Label label4;

		private Label label2;

		private Label label3;

		private TableLayoutPanel tableLayoutPanel1;

		private ComboBoxEx cmb_branch;

		private Label label5;

		public frm_MixesTies()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void btn_Add_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (cmb_accounts.SelectedIndex <= -1)
			{
				MessageBox.Show("اسم الحساب هذا غير صحيح", "قيد مزدوج ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_accounts);
			}
			else
			{
				if (!bl.checkAccountProteced(cmb_accounts))
				{
					return;
				}
				if (cmb_currency.SelectedIndex > -1)
				{
					try
					{
						if (!(txt_amount.Text != "") || !(cmb_currency.Text != "") || !(cmb_accounts.Text != "") || !(txt_acco_id.Text != "") || !(txt_changePrice.Text != ""))
						{
							MessageBox.Show("  يجب تعبئة كافة الحقول ", " اضافة قيد", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							insert_ties();
							clear();
							referesh();
						}
						return;
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message);
						return;
					}
				}
				MessageBox.Show("خطأ في اختيار عملة", "قيد مزدوج ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_currency);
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
			dtsd = new DataTable();
			dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + events.DetectDateTimeFormat(dgv_mixTises.CurrentRow.Cells[9].Value, culturez).ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd.Rows.Count > 0)
			{
				MessageBox.Show(" لايمكن اتمام عملية الحذف بسبب قيود اقفال العمليات  ", "حذف قيد ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف القيد ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes || detail_id == 0.0)
				{
					return;
				}
				result = Requests.getData("select debited from tblentries,tblentriesDetails where tblentries.id=tblentriesDetails.parentid and tblentriesDetails.id=" + detail_id + " ").Rows[0][0].ToString();
				if (!result.Contains("0"))
				{
					MessageBox.Show("لايمكن تعديل او حذف قيد مرحل", "حذف قيد", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				result = Program.dal.ExecuteCommandCustom("delete from tblentriesdetails where id=" + detail_id);
				if (!(result != "-1") || !(result != "0"))
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "قيد مزدوج", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				MessageBox.Show("تمت العملية بنجاح", "قيد مزدوج", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				button8_Click(sender, e);
			}
		}

		private void btn_MewTies_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			dtsd = new DataTable();
			dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.Date.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd.Rows.Count > 0)
			{
				MessageBox.Show(" لايمكن اتمام العملية  بسبب قيود اقفال العمليات  ", "اضافة قيد ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
			deptor = 0.0;
			creditor = 0.0;
			dtn.Clear();
			dataAcess.Presentation.GridSummaryRows.Mark(dtn.Rows.Add());
			dtn.Rows[dtn.Rows.Count - 1][5] = "الاجمالي";
			dataAcess.Presentation.GridSummaryRows.Mark(dtn.Rows.Add());
			dtn.Rows[dtn.Rows.Count - 1][5] = "الرصيد";
			dgv_mixTises.DataSource = dtn;
			dgv_mixTises.Rows[dtn.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Black;
			dgv_mixTises.Rows[dtn.Rows.Count - 2].DefaultCellStyle.ForeColor = Color.White;
			dgv_mixTises.Rows[dtn.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightSkyBlue;
			dgv_mixTises.Rows[dtn.Rows.Count - 1].DefaultCellStyle.ForeColor = Color.Black;
			txt_number.Text = "0";
			clear();
		}

		private void btn_next_Click(object sender, EventArgs e)
		{
			counts++;
			if (counts < counter && counts >= 0)
			{
				lbl_counter.Text = counter + "/ " + (counts + 1);
				txt_number.Text = DtMixesTies.Rows[counts][0].ToString();
			}
			else if (counts == counter - 1)
			{
				lbl_counter.Text = counter + "/ " + (counts + 1);
				btn_next.Enabled = false;
				btn_priv.Enabled = true;
				txt_number.Text = DtMixesTies.Rows[counts][0].ToString();
			}
		}

		private void btn_priv_Click(object sender, EventArgs e)
		{
			counts--;
			if (counts > 0 && counts <= counter - 1)
			{
				txt_number.Text = DtMixesTies.Rows[counts][0].ToString();
				lbl_counter.Text = counter + "/ " + (counts + 1);
			}
			else if (counts == 0)
			{
				lbl_counter.Text = counter + "/ " + (counts + 1);
				txt_number.Text = DtMixesTies.Rows[counts][0].ToString();
			}
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			get_branchMixes();
			show(0);
			btn_print.Enabled = false;
			if (dgv_mixTises.Rows.Count > 1)
			{
				clear();
			}
		}

		private void button1_Click_1(object sender, EventArgs e)
		{
			clear();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			dtxx = Requests.getData("SELECT round(abs(dbo.tblEntriesDetails.Amount) ,3) as amount1,                   dbo.tblCurrencies.CurrencyName AS العملة,  dbo.tblAccounts.AccountName AS[اسم الحساب], 0 as am2 , '' as c2 , '' as ac2    FROM         dbo.tblEntriesDetails INNER JOIN dbo.tblEntries On dbo.tblEntries.ID = dbo.tblEntriesDetails.ParentID INNER JOIN                       dbo.tblCurrencies ON dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblAccounts ON dbo.tblEntriesDetails.AccountID = dbo.tblAccounts.ID where dbo.tblEntriesDetails.Amount<0 and tblEntriesDetails.parentID=" + txt_number.Text + " order by dbo.tblCurrencies.CurrencyName");
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("SELECT round(abs(dbo.tblEntriesDetails.Amount) ,3) as amount2,                   dbo.tblCurrencies.CurrencyName AS العملة2,  dbo.tblAccounts.AccountName AS[2اسم الحساب]    FROM         dbo.tblEntriesDetails INNER JOIN dbo.tblEntries On dbo.tblEntries.ID = dbo.tblEntriesDetails.ParentID INNER JOIN                       dbo.tblCurrencies ON dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblAccounts ON dbo.tblEntriesDetails.AccountID = dbo.tblAccounts.ID where dbo.tblEntriesDetails.Amount>0 and tblEntriesDetails.parentID=" + txt_number.Text + " order by dbo.tblCurrencies.CurrencyName");
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				if (dtxx.Rows.Count != i)
				{
					dtxx.Rows[i][3] = dataTable.Rows[i][0];
					dtxx.Rows[i][4] = dataTable.Rows[i][1];
					dtxx.Rows[i][5] = dataTable.Rows[i][2];
					continue;
				}
				dtxx.Rows.Add(0, "", "", dataTable.Rows[i][0], dataTable.Rows[i][1], dataTable.Rows[i][2]);
			}
			if (dtxx.Rows.Count > 0)
			{
				prints();
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			r = MessageBox.Show("هل ترغب في ترحيل القيد؟", "ترحيل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (r == DialogResult.Yes)
			{
				sendTies();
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
			dtsd = new DataTable();
			dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd.Rows.Count > 0)
			{
				MessageBox.Show(" لايمكن اتمام عملية الحذف بسبب قيود اقفال العمليات  ", "الغاء قيد ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "الغاء القيد  ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
				{
					return;
				}
				string[] array = new string[6]
				{
					clsSettings.userID.ToString(),
					null,
					null,
					null,
					null,
					null
				};
				array[1] = dtp_date.Value.Date.ToString("M/d/yyyy");
				array[2] = txt_tiesNotes.Text;
				array[3] = txt_number.Text;
				array[4] = DateTime.Now.ToString();
				array[5] = DateTime.Now.Year.ToString();
				try { result = bl.AddEdite_MixesTies(array, "delete", "قيد مزدوج"); }
				catch (Exception ex) { MessageBox.Show(ex.Message); return; }
				if (result != "-1" && result != "0")
				{
					getColumnsName();
					if (indexRow != "0")
					{
						string docid = indexRow;
						string columnsName = colName;
						string description = cellsValue;
						string descriptionNew = cellsNewValues;
						string thedate = DateTime.Now.ToString("M/d/yyyy", culturez);
						string userid = clsSettings.userID.ToString();
						DateTime now = DateTime.Now;
						Program.dal.insertAll_intoHistory(docid, "حذف", "قيد مزدوج", columnsName, description, descriptionNew, thedate, userid, now.ToString());
					}
					txt_number.Text = "";
					MessageBox.Show("تمت العملية بنجــــــاح", " الغاء القيد", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					referesh();
				}
			}
		}

		private void button4_Click_1(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			r = MessageBox.Show("هل ترغب في الغاء ترحيل القيد؟", "الغاء الترحيل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (r == DialogResult.Yes)
			{
				unsendTies();
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			if (btn_NewTies.Enabled)
			{
				Close();
			}
			else if (MessageBox.Show("   يوجد قيد لايحتوي على بيانات \n هل  تريد الخروج؟", " خروج  ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
			{
				string[] array = new string[6]
				{
					clsSettings.userID.ToString(),
					null,
					null,
					null,
					null,
					null
				};
				array[1] = dtp_date.Value.Date.ToString("M/d/yyyy");
				array[2] = txt_tiesNotes.Text;
				array[3] = txt_number.Text;
				array[4] = DateTime.Now.ToString();
				array[5] = DateTime.Now.Year.ToString();
				try { result = bl.AddEdite_MixesTies(array, "delete", "قيد مزدوج"); }
				catch (Exception ex) { MessageBox.Show(ex.Message); return; }
				Close();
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
			result = Requests.getData("select debited from tblentries,tblentriesDetails where tblentries.id=tblentriesDetails.parentid and tblentriesDetails.id=" + detail_id + " ").Rows[0][0].ToString();
			if (!result.Contains("0"))
			{
				MessageBox.Show(" لايمكن تعديل قيد مرحل  ", "تعديل قيد ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			dtsd = new DataTable();
			dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + events.DetectDateTimeFormat(dgv_mixTises.CurrentRow.Cells[9].Value, culturez).ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
			dtsd2 = new DataTable();
			dtsd2 = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.Date.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd.Rows.Count > 0 || dtsd2.Rows.Count > 0)
			{
				MessageBox.Show(" لايمكن اتمام عملية الحذف بسبب قيود اقفال العمليات  ", "تعديل قيد ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (!(txt_amount.Text != "") || cmb_accounts.SelectedIndex <= -1 || cmb_currency.SelectedIndex <= -1)
			{
				MessageBox.Show("يجب تعبئة كافة الحقول", "", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (bl.checkAccountProteced(cmb_accounts))
			{
				Edit();
				return;
			}
			MessageBox.Show("ليس لديك صلاحية للتعامل مع هذا الحساب", "تعديل قيد ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			dataAcess.Presentation.NativeInputState.Focus(cmb_accounts);
		}

		private void button8_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			get_branchMixes();
			show(1);
			btn_print.Enabled = true;
			clear();
		}


		public void clear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			txt_acco_id.Text = "";
			txt_amount.Text = "";
			txt_amoutTotal.Text = "";
			txt_Notes.Text = "";
			cmb_accounts.Text = "";
			cmb_currency.SelectedIndex = 0;
		}

		private void cmb_accounts_Click(object sender, EventArgs e)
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

		private void cmb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmb_accounts.Text != "")
			{
				txt_acco_id.Text = cmb_accounts.SelectedValue.ToString();
			}
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (cmb_accounts.Text != "")
				{
					txt_acco_id.Text = bl.search_accounts(cmb_accounts.Text).Rows[0][0].ToString();
				}
			}
			catch
			{
			}
		}

		private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
		{
			getUsers();
			if (cmb_branch.SelectedIndex >= 0)
			{
				get_SelectBranch_accounts();
			}
		}

		private void cmb_currency_Enter(object sender, EventArgs e)
		{
			try
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					if (dt.Rows[i][0].ToString() == cmb_currency.SelectedValue.ToString())
					{
						txt_changePrice.Text = dt.Rows[i][3].ToString();
					}
				}
			}
			catch
			{
			}
		}

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (cmb_currency.SelectedIndex < 0)
				{
					txt_changePrice.Text = "";
				}
				else
				{
					txt_changePrice.Text = dt.Rows[cmb_currency.SelectedIndex][2].ToString();
				}
			}
			catch
			{
			}
		}

		private void dgv_mixTises_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				if (dgv_mixTises.CurrentRow.Index == dgv_mixTises.Rows.Count - 1 || dgv_mixTises.CurrentRow.Index == dgv_mixTises.Rows.Count - 2 || dgv_mixTises.ReadOnly)
				{
					clear();
					return;
				}
				txt_amount.Text = dgv_mixTises.CurrentRow.Cells[0].Value.ToString();
				cmb_accounts.Text = dgv_mixTises.CurrentRow.Cells[5].Value.ToString();
				detail_id = Convert.ToDouble(dgv_mixTises.CurrentRow.Cells[7].Value.ToString());
				cmb_TiesType.Text = dgv_mixTises.CurrentRow.Cells[4].Value.ToString();
				dtp_date.Value = events.DetectDateTimeFormat(dgv_mixTises.CurrentRow.Cells[9].Value, culturez);
				txt_number.Text = dgv_mixTises.CurrentRow.Cells[8].Value.ToString();
			}
			catch
			{
			}
		}

		public void Edit()
		{
			try
			{
				double num = Convert.ToDouble(txt_amount.Text);
				double num2 = Convert.ToDouble(txt_amoutTotal.Text);
				string text = "لكم من حساب قيد مزدوج رقم" + txt_number.Text + " ";
				if (cmb_TiesType.SelectedIndex == 0)
                {
                    num = -num;
                    num2 = -num2;
                    text = "عليكم الى حساب قيد مزدوج رقم" + txt_number.Text + " ";
                }
                string plan = AccountCeilingPosting.DetailPlan(Convert.ToInt64(cmb_accounts.SelectedValue),
                    num.ToString(CultureInfo.InvariantCulture), num2.ToString(CultureInfo.InvariantCulture), Convert.ToInt64(detail_id));
                result = AccountCeilingPosting.RunBatch("update tblentriesDetails set amount=convert(float," + num + "),currencyid=" + cmb_currency.SelectedValue.ToString() + ",MCamount=convert(float," + num2 + "),accountID=" + cmb_accounts.SelectedValue.ToString() + ",notes='" + text + txt_Notes.Text + "' where id=" + detail_id, Convert.ToInt64(txt_number.Text), plan);
                if (result != "ok") { MessageBox.Show(result); return; }
				referesh();
				MessageBox.Show("تمت العملية بنجاح");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return Convert.ToDecimal(number).ToString("#,##0.############################", CultureInfo.CurrentCulture);
		}

		private void frm_MixesTies_Activated(object sender, EventArgs e)
		{
		}

		private void frm_MixesTies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_MixesTies_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_date.Format = DateTimePickerFormat.Custom;
			dtp_date.CustomFormat = "dd/MM/yyyy";
			dtp2.Format = DateTimePickerFormat.Custom;
			dtp2.CustomFormat = "dd/MM/yyyy";
			get_currency_accounts();
			if (!clsSettings.userGroupName.Contains("مدراء النظام"))
			{
				cmb_branch.Text = clsSettings.userGroupName;
				cmb_branch.Enabled = false;
			}
			else
			{
				cmb_branch.Enabled = true;
			}
			btn_next.Enabled = false;
			btn_priv.Enabled = false;
		}

		private void frm_MixesTies_Shown(object sender, EventArgs e)
		{
			referesh();
		}

		private void get_branchMixes()
		{
			MyBranch_mixesTiesId = " ";
			if (cmb_branch.SelectedIndex <= 0)
			{
				if (cmb_branch.SelectedIndex == 0)
				{
					MyBranch_mixesTiesId = " ";
				}
			}
			else
			{
				string text = "SELECT DISTINCT tblEntries.id from tblEntries,tblEntriesDetails Where tblEntries.id=tblEntriesDetails.parentID and dbo.tblEntries.DocType='قيد مزدوج' " + deffAccounts + " ";
				MyBranch_mixesTiesId = " and tblEntries.id not in(" + text + ") ";
			}
		}

		public void get_currency_accounts()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			new DataTable();
			DataTable dataTable = new DataTable();
			dt = bl.get_currences("sp_get_currency", "null");
			cmb_currency.DataSource = dt;
			cmb_currency.DisplayMember = dt.Columns[1].ToString();
			cmb_currency.ValueMember = dt.Columns[0].ToString();
			dataTable = bl.getBranch_Accounts("");
			cmb_accounts.DataSource = dataTable;
			cmb_accounts.DisplayMember = dataTable.Columns[2].ToString();
			cmb_accounts.ValueMember = dataTable.Columns[0].ToString();
			txt_acco_id.Text = dataTable.Rows[0][3].ToString();
			cmb_accounts.Text = "";
			txt_acco_id.Text = "";
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "datetime";
			dataTable2.Rows[0]["sho_diplay"] = "حسب تاريخ";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["sho_type"] = "null";
			dataTable2.Rows[1]["sho_diplay"] = "كافة السجلات";
			cmb_show.DataSource = dataTable2;
			cmb_show.DisplayMember = "sho_diplay";
			cmb_show.ValueMember = "sho_type";
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("ties_type");
			dataTable3.Columns.Add("ties_name");
			dataTable3.Rows.Add();
			dataTable3.Rows[0]["ties_type"] = "fromAccount";
			dataTable3.Rows[0]["ties_name"] = "/من حـ";
			dataTable3.Rows.Add();
			dataTable3.Rows[1]["ties_type"] = "toAccount";
			dataTable3.Rows[1]["ties_name"] = "/الى حـ";
			cmb_TiesType.DataSource = dataTable3;
			cmb_TiesType.DisplayMember = "ties_name";
			cmb_TiesType.ValueMember = "ties_type";
			dtn.Columns.Add("المبلغ");
			dtn.Columns.Add("العملة");
			dtn.Columns.Add("مدين");
			dtn.Columns.Add("دائن");
			dtn.Columns.Add("القيد");
			dtn.Columns.Add("اسم الحساب");
			dtn.Columns.Add("ملاحظات");
			dtn.Columns.Add("المستخدم");
			dtn.Columns.Add("رقم");
			dtn.Columns.Add("thedate");
			dgv_mixTises.DataSource = dtn;
			dgv_mixTises.Columns[8].Visible = false;
			txt_changePrice.Text = "1";
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
			bl1.getBranches(cmb_branch);
		}

		public void get_select()
		{
			try
			{
				string query = string.Concat(" SELECT tblEntries.id from tblEntries Where dbo.tblEntries.DocType='قيد مزدوج' and tblEntries.docid");
				DtMixesTies = new DataTable();
				DtMixesTies = Requests.getData(query);
				counter = Convert.ToInt32(DtMixesTies.Rows.Count.ToString());
				counts = 0;
				if (counter <= 0)
				{
					dtn.Clear();
					dgv_mixTises.DataSource = dtn;
					txt_number.Text = "";
					lbl_counter.Text = "0/0";
					clear();
					btn_next.Enabled = false;
					btn_priv.Enabled = false;
				}
				else
				{
					lbl_counter.Text = counter + "/ " + (counts + 1);
					txt_number.Text = DtMixesTies.Rows[counts][0].ToString();
					btn_next.Enabled = true;
					btn_priv.Enabled = true;
				}
				dgv_mixTises.ClearSelection();
				int count = dgv_mixTises.Rows.Count;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
		}

		public void get_SelectBranch_accounts()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				DataTable dataTable = new DataTable();
				cmb_accounts.DataSource = null;
				dataTable = ((cmb_branch.SelectedIndex != 0) ? bl.GetMyBranchAccounts("", cmb_branch.SelectedValue.ToString()) : bl.GetMyBranchAccounts("", "0"));
				cmb_accounts.DataSource = dataTable;
				cmb_accounts.DisplayMember = dataTable.Columns[2].ToString();
				cmb_accounts.ValueMember = dataTable.Columns[0].ToString();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void getColumnsName()
		{
			try
			{
				if (dgv_mixTises.Rows.Count <= 3)
				{
					indexRow = "0";
					return;
				}
				fromAccounts = "";
				toaccounts = "";
				colName = "";
				cellsValue = "";
				cellsNewValues = "";
				colName = "رقم$العملة$مدين$دائن$من حساب$الى حساب$ملاحظات$التاريخ";
				for (int i = 0; i < dgv_mixTises.Rows.Count - 3; i++)
				{
					if (dgv_mixTises.Rows[i].Cells[2].Value.ToString().Equals("0"))
					{
						daen += Convert.ToDouble(dgv_mixTises.Rows[i].Cells[3].Value.ToString());
						if (!toaccounts.Equals(""))
						{
							toaccounts = toaccounts + " + " + dgv_mixTises.Rows[i].Cells[5].Value.ToString();
						}
						else
						{
							toaccounts = dgv_mixTises.Rows[i].Cells[5].Value.ToString();
						}
					}
					else
					{
						maden += Convert.ToDouble(dgv_mixTises.Rows[i].Cells[2].Value.ToString());
						if (!fromAccounts.Equals(""))
						{
							fromAccounts = fromAccounts + " + " + dgv_mixTises.Rows[i].Cells[5].Value.ToString();
						}
						else
						{
							fromAccounts = dgv_mixTises.Rows[i].Cells[5].Value.ToString();
						}
					}
				}
				string[] array = new string[15]
				{
					txt_number.Text,
					"$",
					dgv_mixTises.Rows[0].Cells[1].Value.ToString(),
					"$",
					maden.ToString(),
					"$",
					daen.ToString(),
					"$",
					fromAccounts,
					"$",
					toaccounts,
					"$",
					txt_tiesNotes.Text,
					"$",
					null
				};
				array[14] = dtp_date.Value.Date.ToString("M/d/yyyy");
				cellsValue = string.Concat(array);
				indexRow = txt_number.Text;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void getUsers()
		{
			accounts = "";
			deffAccounts = "";
			if (cmb_branch.SelectedIndex < 0)
			{
				users = "775288883";
			}
			else if (cmb_branch.Enabled)
			{
				if (cmb_branch.SelectedIndex != 0)
				{
					users = bl1.getsList_OFAcc(cmb_branch.SelectedValue.ToString());
				}
				else
				{
					users = "";
					accounts = "";
					deffAccounts = "";
				}
			}
			else if (cmb_branch.SelectedIndex > 0)
			{
				users = bl1.getsList_OFAcc(Program.groupUser_id.ToString());
			}
			if (users != "" && users != string.Empty)
			{
				accounts = " and tblEntriesDetails.AccountID in(" + users + ") ";
				deffAccounts = " and tblEntriesDetails.AccountID not in(" + users + ") ";
				users = " and tblEntriesDetails.AccountID in(" + users + ")";
			}
		}

		private void groupBox2_Enter(object sender, EventArgs e)
		{
		}

		public void insert_ties()
		{
			dtsd = new DataTable();
			dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.Date.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd.Rows.Count > 0)
			{
				MessageBox.Show(" لايمكن اتمام العملية بسبب قيود اقفال العمليات  ", "اضافة قيد ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			string[] array = new string[12]
			{
				clsSettings.userID.ToString(),
				dtp_date.Value.Date.ToString("M/d/yyyy"),
				txt_Notes.Text,
				txt_number.Text,
				DateTime.Now.ToString(),
				DateTime.Now.Year.ToString(),
				"insert",
				null,
				null,
				null,
				null,
				null
			};
			if (cmb_TiesType.SelectedIndex != 0)
			{
				double num = Convert.ToDouble(txt_amount.Text);
				double num2 = Convert.ToDouble(txt_amoutTotal.Text);
				array[7] = num.ToString();
				array[8] = num2.ToString();
			}
			else
			{
				double num3 = Convert.ToDouble(txt_amount.Text);
				double num4 = Convert.ToDouble(txt_amoutTotal.Text);
				array[7] = (-1.0 * num3).ToString();
				array[8] = (-1.0 * num4).ToString();
			}
			array[9] = cmb_currency.SelectedValue.ToString();
			array[10] = txt_acco_id.Text;
			array[11] = "قيد مزدوج رقم " + txt_number.Text;
			long existing = Convert.ToInt64(txt_number.Text);
            string plan = AccountCeilingPosting.DetailPlan(Convert.ToInt64(array[10]), "ROUND(CONVERT(float," + dataTypes.getDouble(array[7]).ToString(CultureInfo.InvariantCulture) + "),3)",
                "ROUND(CONVERT(float," + dataTypes.getDouble(array[8]).ToString(CultureInfo.InvariantCulture) + "),3)");
            txt_number.Text = AccountCeilingPosting.Execute(existing,(db,tx) =>
            {
                if (existing == 0)
                {
                    string[] header = { array[0],array[1],txt_tiesNotes.Text,"0",array[4],array[5] };
                    bl.AddEdite_MixesTies(header,"insert","قيد مزدوج",tx);
                    array[3] = bl.AddEdite_MixesTies(null,"get_maxEntryID","قيد مزدوج",tx);
                    array[11] = "قيد مزدوج رقم " + array[3];
                }
                bl.AddEdite_MixesT(array,"قيد مزدوج",tx);
                return array[3];
            },plan);
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
		}

		public void prints()
		{
			try
			{
				List<Cls_PassDataToReport> list = new List<Cls_PassDataToReport>();
				list.Clear();
				for (int i = 0; i < dtxx.Rows.Count; i++)
				{
					amount11 = "";
					amount22 = "";
					if (dtxx.Rows[i][0].ToString() != "0")
					{
						amount11 = FormatNumber(Convert.ToDouble(dtxx.Rows[i][0].ToString()));
					}
					if (dtxx.Rows[i][3].ToString() != "0")
					{
						amount22 = FormatNumber(Convert.ToDouble(dtxx.Rows[i][3].ToString()));
					}
					Cls_PassDataToReport cls_PassDataToReport = new Cls_PassDataToReport
					{
						number = txt_number.Text,
						amount = amount11,
						currency = dtxx.Rows[i][1].ToString(),
						accountname = dtxx.Rows[i][2].ToString(),
						accountname2 = dtxx.Rows[i][5].ToString(),
						mcamount = amount22,
						currency2 = dtxx.Rows[i][4].ToString(),
						username = clsSettings.userName
					};
					cls_PassDataToReport.date = dtp_date.Value.Date.ToString("dd/MM/yyyy");
					cls_PassDataToReport.prints = "قيد " + txt_tiesStatues.Text;
					cls_PassDataToReport.type = "سند قيد مزدوج ";
					cls_PassDataToReport.ExchangeNameA = Program.dal.ExchangeNameA;
					cls_PassDataToReport.ExchangeNameE = Program.dal.ExchangeNameE;
					cls_PassDataToReport.AddressA = Program.dal.AddressA;
					cls_PassDataToReport.AddressE = Program.dal.AddressE;
					cls_PassDataToReport.Tell = Program.dal.Tell;
					list.Add(cls_PassDataToReport);
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				if (!Station_System.Properties.Settings.Default.showDoc)
				{
					new Cls_print().PrintWithoutShow("Station_System." + Station_System.Properties.Settings.Default.RptName + ".MixesTies.rdlc", rs);
					return;
				}
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".MixesTies.rdlc";
				frm_ShowReport.ShowDialog();
			}
			catch
			{
			}
		}

		public void referesh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			txt_tiesStatues.ReadOnly = true;
			if (txt_number.Text == "")
			{
				show_details("7752888");
				btn_unsendT.Enabled = false;
				btn_send.Enabled = false;
				btn_TiesDelete.Enabled = false;
				tools_control(re: false);
				clear();
				return;
			}
			result = Requests.getData("select debited from tblentries where id=" + txt_number.Text + " ").Rows[0][0].ToString();
			if (!result.Contains("0"))
			{
				txt_tiesStatues.Text = "مرحل";
				btn_unsendT.Enabled = true;
				btn_send.Enabled = false;
				tools_control(re: false);
			}
			else
			{
				tools_control(re: true);
				btn_unsendT.Enabled = false;
				btn_send.Enabled = true;
				txt_tiesStatues.Text = "غير مرحل";
			}
			show_details(txt_number.Text);
			clear();
		}

		private void sendTies()
		{
			if (txt_number.Text == "0") return;
			dtsd = new DataTable();
			dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.Date.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd.Rows.Count > 0)
			{
				MessageBox.Show(" لايمكن اتمام عملية الترحيل بسبب قيود اقفال العمليات  ", "ترحيل قيد ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (deptor != creditor)
			{
				MessageBox.Show("  يجب ان يكون القيد متساويا\u064b قبل الترحيل", "  القيد غير متساوي", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			string[] array = new string[6]
			{
				clsSettings.userID.ToString(),
				dtp_date.Text,
				txt_tiesNotes.Text,
				txt_number.Text,
				null,
				null
			};
			array[4] = DateTime.Now.ToString();
			array[5] = DateTime.Now.Year.ToString();
			try { result = bl.AddEdite_MixesTies(array, "send", "قيد مزدوج"); }
			catch (Exception ex) { MessageBox.Show(ex.Message); return; }
			if (result != "-1" && result != "0")
			{
				getColumnsName();
				if (indexRow != "0")
				{
					string docid = indexRow;
					string columnsName = colName;
					string description = cellsValue;
					string descriptionNew = cellsNewValues;
					string thedate = DateTime.Now.ToString("M/d/yyyy", culturez);
					string userid = clsSettings.userID.ToString();
					DateTime now = DateTime.Now;
					Program.dal.insertAll_intoHistory(docid, "ترحيل", "قيد مزدوج", columnsName, description, descriptionNew, thedate, userid, now.ToString());
				}
				txt_number.Text = "";
				referesh();
				MessageBox.Show("تمت عملية ترحيل القيد بنجــــــاح", " ترحيل القيد", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		public void show(int types)
		{
			DtMixesTies = new DataTable();
			if (cmb_show.SelectedValue.ToString() == "null")
			{
				theDate = "";
			}
			else
			{
				theDate = " and tblEntries.thedate='" + dtp2.Value.Date.ToString("M/d/yyyy") + "'";
			}
			string query = "SELECT tblEntries.id from tblEntries Where  dbo.tblEntries.DocType='قيد مزدوج' and tblEntries.debited=" + types + " " + theDate + MyBranch_mixesTiesId + " order by tblEntries.id";
			DtMixesTies = Requests.getData(query);
			counter = DtMixesTies.Rows.Count;
			counts = 0;
			if (counter <= 0)
			{
				txt_tiesStatues.Text = "";
				txt_number.Text = "";
				lbl_counter.Text = "0/0";
				clear();
				btn_next.Enabled = false;
				btn_priv.Enabled = false;
			}
			else
			{
				lbl_counter.Text = counter + "/ " + (counts + 1);
				txt_number.Text = DtMixesTies.Rows[counts][0].ToString();
				btn_next.Enabled = true;
				btn_priv.Enabled = true;
			}
		}

		public void show_details(string Entry)
		{
			deptor = 0.0;
			creditor = 0.0;
			DataTable dataTable = new DataTable();
			dataTable = bl.get_MixTies("searsh", 1, Entry, "قيد مزدوج");
			if (dataTable.Rows.Count <= 0)
			{
				dtp_date.Value = DateTime.Now;
				dtn.Clear();
				dataAcess.Presentation.GridSummaryRows.Mark(dtn.Rows.Add());
				dtn.Rows[dtn.Rows.Count - 1][5] = "الاجمالي";
				dataAcess.Presentation.GridSummaryRows.Mark(dtn.Rows.Add());
				dtn.Rows[dtn.Rows.Count - 1][5] = "الرصيد";
				dgv_mixTises.DataSource = dtn;
				dgv_mixTises.Rows[dtn.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Black;
				dgv_mixTises.Rows[dtn.Rows.Count - 2].DefaultCellStyle.ForeColor = Color.White;
				dgv_mixTises.Rows[dtn.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightSkyBlue;
				dgv_mixTises.Rows[dtn.Rows.Count - 1].DefaultCellStyle.ForeColor = Color.Black;
				return;
			}
			dtp_date.Value = events.DetectDateTimeFormat(dataTable.Rows[0][9], culturez);
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				deptor += Convert.ToDouble(dataTable.Rows[i][2].ToString());
				creditor += Convert.ToDouble(dataTable.Rows[i][3].ToString());
			}
			dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
			dataTable.Rows[dataTable.Rows.Count - 1][5] = "الاجمالي";
			dataTable.Rows[dataTable.Rows.Count - 1][2] = $"{deptor.ToString():n0}";
			dataTable.Rows[dataTable.Rows.Count - 1][3] = $"{creditor.ToString():n0}";
			dataAcess.Presentation.GridSummaryRows.Mark(dataTable.Rows.Add());
			total = deptor - creditor;
			dataTable.Rows[dataTable.Rows.Count - 1][5] = "الرصيـــــد";
			if (total > 0.0)
			{
				dataTable.Rows[dataTable.Rows.Count - 1][2] = total.ToString();
				dataTable.Rows[dataTable.Rows.Count - 1][3] = 0;
			}
			else if (total >= 0.0)
			{
				dataTable.Rows[dataTable.Rows.Count - 1][2] = 0;
				dataTable.Rows[dataTable.Rows.Count - 1][3] = 0;
			}
			else
			{
				dataTable.Rows[dataTable.Rows.Count - 1][2] = 0;
				dataTable.Rows[dataTable.Rows.Count - 1][3] = (-1.0 * total).ToString();
			}
			dgv_mixTises.DataSource = dataTable;
			dgv_mixTises.Rows[dataTable.Rows.Count - 2].DefaultCellStyle.BackColor = Color.Black;
			dgv_mixTises.Rows[dataTable.Rows.Count - 2].DefaultCellStyle.ForeColor = Color.White;
			dgv_mixTises.Rows[dataTable.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightSkyBlue;
			dgv_mixTises.Rows[dataTable.Rows.Count - 1].DefaultCellStyle.ForeColor = Color.Black;
			dgv_mixTises.ClearSelection();
		}

		public void tools_control(bool re)
		{
			dgv_mixTises.ReadOnly = !re;
			btn_delete.Enabled = re;
			button7.Enabled = re;
			btn_Add.Enabled = re;
			txt_changePrice.Enabled = re;
			txt_amount.Enabled = re;
			cmb_accounts.Enabled = re;
			cmb_currency.Enabled = re;
			cmb_TiesType.Enabled = re;
			txt_Notes.Enabled = re;
		}

		public void tooltipShow(object text)
		{
			TextBox textBox = (TextBox)text;
			try
			{
				if (textBox.Text == "")
				{
					ballon.CloseBalloon();
					return;
				}
				ToWord toWord = new ToWord(Convert.ToDecimal(textBox.Text), Program.dal.Currencys(cmb_currency.Text));
				ballon.SetBalloonCaption(textBox, toWord.ConvertToArabic().ToString());
				ballon.SetBalloonText(textBox, $"{Convert.ToDouble(textBox.Text):n0}");
				ballon.ShowBalloon(textBox);
			}
			catch
			{
			}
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

		private void txt_amount_Leave(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
			ballon.CloseBalloon();
		}

		private void txt_amount_TextChanged(object sender, EventArgs e)
		{
			tooltipShow(txt_amount);
			if (txt_amount.Text != "")
			{
				total = Convert.ToDouble(txt_amount.Text);
				txt_amoutTotal.Text = (total * exchange_price).ToString();
			}
		}

		private void txt_changePrice_TextChanged(object sender, EventArgs e)
		{
			if (!(txt_amount.Text != "") || !(txt_changePrice.Text != ""))
			{
				if (txt_changePrice.Text != "")
				{
					exchange_price = Convert.ToDouble(txt_changePrice.Text);
				}
			}
			else
			{
				exchange_price = Convert.ToDouble(txt_changePrice.Text);
				total = Convert.ToDouble(txt_amount.Text);
				txt_amoutTotal.Text = (total * exchange_price).ToString();
			}
		}

		private void txt_Notes_TextChanged(object sender, EventArgs e)
		{
		}

		private void txt_number_TextChanged(object sender, EventArgs e)
		{
			referesh();
			btn_TiesDelete.Enabled = false;
			if (txt_number.Text != "")
			{
				btn_print.Enabled = true;
				if (btn_send.Enabled)
				{
					btn_TiesDelete.Enabled = true;
				}
			}
			else
			{
				btn_print.Enabled = false;
			}
		}

		private void unsendTies()
		{
			dtsd = new DataTable();
			dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.Date.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd.Rows.Count > 0)
			{
				MessageBox.Show(" لايمكن اتمام عملية الغاء الترحيل بسبب قيود اقفال العمليات  ", " الغاء ترحيل قيد  ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			string[] array = new string[6]
			{
				clsSettings.userID.ToString(),
				null,
				null,
				null,
				null,
				null
			};
			array[1] = dtp_date.Value.Date.ToString("M/d/yyyy");
			array[2] = txt_tiesNotes.Text;
			array[3] = txt_number.Text;
			array[4] = DateTime.Now.ToString();
			array[5] = DateTime.Now.Year.ToString();
			try { result = bl.AddEdite_MixesTies(array, "unsend", "قيد مزدوج"); }
			catch (Exception ex) { MessageBox.Show(ex.Message); return; }
			if (result != "-1" && result != "0")
			{
				getColumnsName();
				if (indexRow != "0")
				{
					string docid = indexRow;
					string columnsName = colName;
					string description = cellsValue;
					string descriptionNew = cellsNewValues;
					string thedate = DateTime.Now.ToString("M/d/yyyy", culturez);
					string userid = clsSettings.userID.ToString();
					DateTime now = DateTime.Now;
					Program.dal.insertAll_intoHistory(docid, "الغاء ترحيل", "قيد مزدوج", columnsName, description, descriptionNew, thedate, userid, now.ToString());
				}
				txt_number.Text = "";
				referesh();
				MessageBox.Show("تمت عملية  الغاء ترحيل القيد بنجــــــاح", " الغاء ترحيل القيد", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		private void btn_send_EnabledChanged(object sender, EventArgs e)
		{
			if (btn_send.Enabled && txt_number.Text != "")
			{
				btn_TiesDelete.Enabled = true;
			}
			else
			{
				btn_TiesDelete.Enabled = false;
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
			this.dtp_date = new System.Windows.Forms.DateTimePicker();
			this.dtp2 = new System.Windows.Forms.DateTimePicker();
			this.txt_number = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.dgv_mixTises = new System.Windows.Forms.DataGridView();
			this.txt_tiesNotes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_tiesStatues = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_userName = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.btn_NewTies = new System.Windows.Forms.Button();
			this.btn_print = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_send = new System.Windows.Forms.Button();
			this.btn_TiesDelete = new System.Windows.Forms.Button();
			this.btn_unsendT = new System.Windows.Forms.Button();
			this.cmb_show = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_accounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txt_Notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_changePrice = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.button1 = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.txt_amoutTotal = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_TiesType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txt_acco_id = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_amount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.lbl_counter = new System.Windows.Forms.Label();
			this.btn_priv = new System.Windows.Forms.Button();
			this.btn_next = new System.Windows.Forms.Button();
			this.btn_unsend = new System.Windows.Forms.Button();
			this.btn_ref = new System.Windows.Forms.Button();
			this.btn_Add = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.panelEx3 = new DevComponents.DotNetBar.PanelEx();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label5 = new System.Windows.Forms.Label();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label14 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label15 = new System.Windows.Forms.Label();
			this.label22 = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.label17 = new System.Windows.Forms.Label();
			this.label19 = new System.Windows.Forms.Label();
			this.label20 = new System.Windows.Forms.Label();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_mixTises).BeginInit();
			this.groupBox1.SuspendLayout();
			this.panelEx3.SuspendLayout();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.dtp_date.Location = new System.Drawing.Point(21, 24);
			this.dtp_date.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_date.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_date.Name = "dtp_date";
			this.dtp_date.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_date.Size = new System.Drawing.Size(121, 24);
			this.dtp_date.TabIndex = 2;
			this.dtp2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp2.Location = new System.Drawing.Point(511, 68);
			this.dtp2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp2.Name = "dtp2";
			this.dtp2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp2.Size = new System.Drawing.Size(139, 24);
			this.dtp2.TabIndex = 24;
			this.txt_number.Border.Class = "TextBoxBorder";
			this.txt_number.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_number.Enabled = false;
			this.txt_number.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_number.FocusHighlightEnabled = true;
			this.txt_number.Location = new System.Drawing.Point(678, 24);
			this.txt_number.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_number.Multiline = true;
			this.txt_number.Name = "txt_number";
			this.txt_number.PreventEnterBeep = true;
			this.txt_number.Size = new System.Drawing.Size(108, 26);
			this.txt_number.TabIndex = 10;
			this.txt_number.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_number.TextChanged += new System.EventHandler(txt_number_TextChanged);
			this.txt_number.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			dataGridViewCellStyle.NullValue = null;
			this.dgv_mixTises.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_mixTises.BackgroundColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_mixTises.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_mixTises.ColumnHeadersHeight = 25;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_mixTises.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_mixTises.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_mixTises.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_mixTises.EnableHeadersVisualStyles = false;
			this.dgv_mixTises.Location = new System.Drawing.Point(3, 414);
			this.dgv_mixTises.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_mixTises.Name = "dgv_mixTises";
			this.dgv_mixTises.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(3, 56, 148);
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_mixTises.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_mixTises.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_mixTises.Size = new System.Drawing.Size(1490, 129);
			this.dgv_mixTises.TabIndex = 212;
			this.dgv_mixTises.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_mixTises_CellClick);
			this.txt_tiesNotes.Border.Class = "TextBoxBorder";
			this.txt_tiesNotes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_tiesNotes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_tiesNotes.FocusHighlightEnabled = true;
			this.txt_tiesNotes.Location = new System.Drawing.Point(389, 23);
			this.txt_tiesNotes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_tiesNotes.Multiline = true;
			this.txt_tiesNotes.Name = "txt_tiesNotes";
			this.txt_tiesNotes.PreventEnterBeep = true;
			this.txt_tiesNotes.Size = new System.Drawing.Size(202, 26);
			this.txt_tiesNotes.TabIndex = 0;
			this.txt_tiesStatues.Border.Class = "TextBoxBorder";
			this.txt_tiesStatues.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_tiesStatues.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_tiesStatues.FocusHighlightEnabled = true;
			this.txt_tiesStatues.Location = new System.Drawing.Point(212, 22);
			this.txt_tiesStatues.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_tiesStatues.Multiline = true;
			this.txt_tiesStatues.Name = "txt_tiesStatues";
			this.txt_tiesStatues.PreventEnterBeep = true;
			this.txt_tiesStatues.Size = new System.Drawing.Size(113, 26);
			this.txt_tiesStatues.TabIndex = 1;
			this.txt_tiesStatues.TextChanged += new System.EventHandler(txt_number_TextChanged);
			this.txt_userName.Border.Class = "TextBoxBorder";
			this.txt_userName.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_userName.Location = new System.Drawing.Point(29, 103);
			this.txt_userName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_userName.Multiline = true;
			this.txt_userName.Name = "txt_userName";
			this.txt_userName.PreventEnterBeep = true;
			this.txt_userName.Size = new System.Drawing.Size(127, 26);
			this.txt_userName.TabIndex = 27;
			this.txt_userName.TabStop = false;
			this.txt_userName.Visible = false;
			this.txt_userName.TextChanged += new System.EventHandler(txt_number_TextChanged);
			this.btn_NewTies.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_NewTies.Image = Station_System.Properties.Resources.OK1;
			this.btn_NewTies.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_NewTies.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_NewTies.Location = new System.Drawing.Point(667, 61);
			this.btn_NewTies.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_NewTies.Name = "btn_NewTies";
			this.btn_NewTies.Size = new System.Drawing.Size(120, 39);
			this.btn_NewTies.TabIndex = 3;
			this.btn_NewTies.Text = "قيد جديد";
			this.btn_NewTies.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_NewTies.UseVisualStyleBackColor = true;
			this.btn_NewTies.Click += new System.EventHandler(btn_MewTies_Click);
			this.btn_print.Enabled = false;
			this.btn_print.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_print.Image = Station_System.Properties.Resources.Print1;
			this.btn_print.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_print.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_print.Location = new System.Drawing.Point(278, 61);
			this.btn_print.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_print.Name = "btn_print";
			this.btn_print.Size = new System.Drawing.Size(120, 39);
			this.btn_print.TabIndex = 6;
			this.btn_print.Text = "طباعة";
			this.btn_print.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_print.UseVisualStyleBackColor = true;
			this.btn_print.Click += new System.EventHandler(button2_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(19, 24);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(198, 39);
			this.button5.TabIndex = 22;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.btn_send.Enabled = false;
			this.btn_send.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_send.Image = Station_System.Properties.Resources.ic_reporting3;
			this.btn_send.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_send.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_send.Location = new System.Drawing.Point(149, 61);
			this.btn_send.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_send.Name = "btn_send";
			this.btn_send.Size = new System.Drawing.Size(120, 39);
			this.btn_send.TabIndex = 7;
			this.btn_send.Text = "ترحيل القيد";
			this.btn_send.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_send.UseVisualStyleBackColor = true;
			this.btn_send.EnabledChanged += new System.EventHandler(btn_send_EnabledChanged);
			this.btn_send.Click += new System.EventHandler(button3_Click);
			this.btn_TiesDelete.Enabled = false;
			this.btn_TiesDelete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_TiesDelete.Image = Station_System.Properties.Resources.No1;
			this.btn_TiesDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_TiesDelete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_TiesDelete.Location = new System.Drawing.Point(407, 61);
			this.btn_TiesDelete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_TiesDelete.Name = "btn_TiesDelete";
			this.btn_TiesDelete.Size = new System.Drawing.Size(254, 39);
			this.btn_TiesDelete.TabIndex = 5;
			this.btn_TiesDelete.Text = "الغاء القيد";
			this.btn_TiesDelete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_TiesDelete.UseVisualStyleBackColor = true;
			this.btn_TiesDelete.Click += new System.EventHandler(button4_Click);
			this.btn_unsendT.Enabled = false;
			this.btn_unsendT.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_unsendT.Image = Station_System.Properties.Resources.No1;
			this.btn_unsendT.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_unsendT.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_unsendT.Location = new System.Drawing.Point(21, 61);
			this.btn_unsendT.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_unsendT.Name = "btn_unsendT";
			this.btn_unsendT.Size = new System.Drawing.Size(120, 39);
			this.btn_unsendT.TabIndex = 8;
			this.btn_unsendT.Text = "الغاء الترحيل";
			this.btn_unsendT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_unsendT.UseVisualStyleBackColor = true;
			this.btn_unsendT.Click += new System.EventHandler(button4_Click_1);
			this.cmb_show.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_show.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_show.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_show.DisplayMember = "Text";
			this.cmb_show.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_show.Font = new System.Drawing.Font("Tahoma", 8f);
			this.cmb_show.FormattingEnabled = true;
			this.cmb_show.ItemHeight = 22;
			this.cmb_show.Location = new System.Drawing.Point(662, 68);
			this.cmb_show.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_show.Name = "cmb_show";
			this.cmb_show.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_show.Size = new System.Drawing.Size(128, 28);
			this.cmb_show.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_show.TabIndex = 23;
			this.cmb_accounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_accounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_accounts.DisabledBackColor = System.Drawing.Color.White;
			this.cmb_accounts.DisplayMember = "Text";
			this.cmb_accounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_accounts.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_accounts.FocusHighlightEnabled = true;
			this.cmb_accounts.FormattingEnabled = true;
			this.cmb_accounts.ItemHeight = 21;
			this.cmb_accounts.Location = new System.Drawing.Point(21, 40);
			this.cmb_accounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_accounts.Name = "cmb_accounts";
			this.cmb_accounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_accounts.Size = new System.Drawing.Size(233, 27);
			this.cmb_accounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_accounts.TabIndex = 15;
			this.cmb_accounts.SelectedIndexChanged += new System.EventHandler(cmb_accounts_SelectedIndexChanged);
			this.cmb_accounts.TextChanged += new System.EventHandler(cmb_accounts_TextChanged);
			this.cmb_accounts.Click += new System.EventHandler(cmb_accounts_Click);
			this.txt_Notes.Border.Class = "TextBoxBorder";
			this.txt_Notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_Notes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_Notes.FocusHighlightEnabled = true;
			this.txt_Notes.Location = new System.Drawing.Point(20, 72);
			this.txt_Notes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_Notes.Multiline = true;
			this.txt_Notes.Name = "txt_Notes";
			this.txt_Notes.PreventEnterBeep = true;
			this.txt_Notes.Size = new System.Drawing.Size(655, 26);
			this.txt_Notes.TabIndex = 16;
			this.txt_Notes.TextChanged += new System.EventHandler(txt_Notes_TextChanged);
			this.txt_changePrice.Border.Class = "TextBoxBorder";
			this.txt_changePrice.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_changePrice.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_changePrice.FocusHighlightEnabled = true;
			this.txt_changePrice.Location = new System.Drawing.Point(352, 41);
			this.txt_changePrice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_changePrice.Multiline = true;
			this.txt_changePrice.Name = "txt_changePrice";
			this.txt_changePrice.PreventEnterBeep = true;
			this.txt_changePrice.Size = new System.Drawing.Size(101, 26);
			this.txt_changePrice.TabIndex = 13;
			this.txt_changePrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_changePrice.TextChanged += new System.EventHandler(txt_changePrice_TextChanged);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Refresh1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(229, 24);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(117, 39);
			this.button1.TabIndex = 21;
			this.button1.Text = "تحـــديــث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click_1);
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_delete.Image = Station_System.Properties.Resources.Delete;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(359, 24);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(140, 39);
			this.btn_delete.TabIndex = 20;
			this.btn_delete.Text = "حــــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.txt_amoutTotal.Border.Class = "TextBoxBorder";
			this.txt_amoutTotal.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_amoutTotal.Enabled = false;
			this.txt_amoutTotal.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_amoutTotal.FocusHighlightEnabled = true;
			this.txt_amoutTotal.Location = new System.Drawing.Point(457, 41);
			this.txt_amoutTotal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_amoutTotal.Multiline = true;
			this.txt_amoutTotal.Name = "txt_amoutTotal";
			this.txt_amoutTotal.PreventEnterBeep = true;
			this.txt_amoutTotal.Size = new System.Drawing.Size(108, 26);
			this.txt_amoutTotal.TabIndex = 12;
			this.txt_amoutTotal.TabStop = false;
			this.txt_amoutTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_amoutTotal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.cmb_TiesType.DisabledBackColor = System.Drawing.Color.White;
			this.cmb_TiesType.DisplayMember = "Text";
			this.cmb_TiesType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_TiesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_TiesType.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_TiesType.FocusHighlightEnabled = true;
			this.cmb_TiesType.FormattingEnabled = true;
			this.cmb_TiesType.ItemHeight = 21;
			this.cmb_TiesType.Location = new System.Drawing.Point(257, 40);
			this.cmb_TiesType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_TiesType.Name = "cmb_TiesType";
			this.cmb_TiesType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_TiesType.Size = new System.Drawing.Size(92, 27);
			this.cmb_TiesType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_TiesType.TabIndex = 14;
			this.cmb_currency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_currency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_currency.DisabledBackColor = System.Drawing.Color.White;
			this.cmb_currency.DisplayMember = "Text";
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency.FocusHighlightEnabled = true;
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 21;
			this.cmb_currency.Location = new System.Drawing.Point(570, 40);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_currency.Size = new System.Drawing.Size(105, 27);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 11;
			this.cmb_currency.SelectedIndexChanged += new System.EventHandler(cmb_currency_SelectedIndexChanged);
			this.cmb_currency.Enter += new System.EventHandler(cmb_currency_Enter);
			this.txt_acco_id.Border.Class = "TextBoxBorder";
			this.txt_acco_id.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_acco_id.Enabled = false;
			this.txt_acco_id.Location = new System.Drawing.Point(162, 103);
			this.txt_acco_id.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_acco_id.Multiline = true;
			this.txt_acco_id.Name = "txt_acco_id";
			this.txt_acco_id.PreventEnterBeep = true;
			this.txt_acco_id.Size = new System.Drawing.Size(70, 26);
			this.txt_acco_id.TabIndex = 5;
			this.txt_acco_id.TabStop = false;
			this.txt_acco_id.Visible = false;
			this.txt_acco_id.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_amount.Border.Class = "TextBoxBorder";
			this.txt_amount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_amount.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_amount.FocusHighlightEnabled = true;
			this.txt_amount.Location = new System.Drawing.Point(678, 41);
			this.txt_amount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_amount.Multiline = true;
			this.txt_amount.Name = "txt_amount";
			this.txt_amount.PreventEnterBeep = true;
			this.txt_amount.Size = new System.Drawing.Size(108, 26);
			this.txt_amount.TabIndex = 10;
			this.txt_amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_amount.TextChanged += new System.EventHandler(txt_amount_TextChanged);
			this.txt_amount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_amount.Leave += new System.EventHandler(txt_amount_Leave);
			this.lbl_counter.AutoSize = true;
			this.lbl_counter.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.lbl_counter.ForeColor = System.Drawing.Color.Black;
			this.lbl_counter.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.lbl_counter.Location = new System.Drawing.Point(102, 72);
			this.lbl_counter.Name = "lbl_counter";
			this.lbl_counter.Size = new System.Drawing.Size(34, 17);
			this.lbl_counter.TabIndex = 0;
			this.lbl_counter.Text = "0/0";
			this.btn_priv.BackColor = System.Drawing.Color.Salmon;
			this.btn_priv.Font = new System.Drawing.Font("Tahoma", 6.5f, System.Drawing.FontStyle.Bold);
			this.btn_priv.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_priv.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_priv.Location = new System.Drawing.Point(19, 67);
			this.btn_priv.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_priv.Name = "btn_priv";
			this.btn_priv.Size = new System.Drawing.Size(72, 27);
			this.btn_priv.TabIndex = 28;
			this.btn_priv.Text = ">>";
			this.btn_priv.UseVisualStyleBackColor = false;
			this.btn_priv.Click += new System.EventHandler(btn_priv_Click);
			this.btn_next.BackColor = System.Drawing.Color.Salmon;
			this.btn_next.Font = new System.Drawing.Font("Tahoma", 6.5f, System.Drawing.FontStyle.Bold);
			this.btn_next.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_next.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_next.Location = new System.Drawing.Point(145, 67);
			this.btn_next.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_next.Name = "btn_next";
			this.btn_next.Size = new System.Drawing.Size(72, 27);
			this.btn_next.TabIndex = 27;
			this.btn_next.Text = "<<";
			this.btn_next.UseVisualStyleBackColor = false;
			this.btn_next.Click += new System.EventHandler(btn_next_Click);
			this.btn_unsend.BackColor = System.Drawing.Color.Transparent;
			this.btn_unsend.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_unsend.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_unsend.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_unsend.Location = new System.Drawing.Point(229, 67);
			this.btn_unsend.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_unsend.Name = "btn_unsend";
			this.btn_unsend.Size = new System.Drawing.Size(118, 27);
			this.btn_unsend.TabIndex = 26;
			this.btn_unsend.Text = "عرض الغير مرحلة";
			this.btn_unsend.UseVisualStyleBackColor = false;
			this.btn_unsend.Click += new System.EventHandler(button1_Click);
			this.btn_ref.BackColor = System.Drawing.Color.Transparent;
			this.btn_ref.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_ref.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_ref.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_ref.Location = new System.Drawing.Point(359, 67);
			this.btn_ref.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_ref.Name = "btn_ref";
			this.btn_ref.Size = new System.Drawing.Size(141, 27);
			this.btn_ref.TabIndex = 25;
			this.btn_ref.Text = "عرض القيود المرحلة";
			this.btn_ref.UseVisualStyleBackColor = false;
			this.btn_ref.Click += new System.EventHandler(button8_Click);
			this.btn_Add.Enabled = false;
			this.btn_Add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_Add.Image = Station_System.Properties.Resources.OK1;
			this.btn_Add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_Add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_Add.Location = new System.Drawing.Point(660, 24);
			this.btn_Add.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_Add.Name = "btn_Add";
			this.btn_Add.Size = new System.Drawing.Size(127, 39);
			this.btn_Add.TabIndex = 18;
			this.btn_Add.Text = "اضــــافة";
			this.btn_Add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_Add.UseVisualStyleBackColor = true;
			this.btn_Add.Click += new System.EventHandler(btn_Add_Click);
			this.button7.Enabled = false;
			this.button7.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button7.Image = Station_System.Properties.Resources.Save1;
			this.button7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button7.Location = new System.Drawing.Point(510, 24);
			this.button7.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(138, 39);
			this.button7.TabIndex = 19;
			this.button7.Text = "تعـــديل";
			this.button7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button7.UseVisualStyleBackColor = true;
			this.button7.Click += new System.EventHandler(button7_Click);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowBalloonOnFocus = true;
			this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox1.Controls.Add(this.panelEx3);
			this.groupBox1.Controls.Add(this.groupBox4);
			this.groupBox1.Controls.Add(this.groupBox3);
			this.groupBox1.Controls.Add(this.groupBox2);
			this.groupBox1.Location = new System.Drawing.Point(334, 3);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(828, 404);
			this.groupBox1.TabIndex = 251;
			this.groupBox1.TabStop = false;
			this.panelEx3.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx3.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx3.Controls.Add(this.cmb_branch);
			this.panelEx3.Controls.Add(this.label5);
			this.panelEx3.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx3.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx3.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx3.Location = new System.Drawing.Point(2, 20);
			this.panelEx3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx3.Name = "panelEx3";
			this.panelEx3.Size = new System.Drawing.Size(824, 34);
			this.panelEx3.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx3.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx3.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx3.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx3.Style.BackgroundImageAlpha = 30;
			this.panelEx3.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx3.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx3.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx3.Style.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx3.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx3.Style.GradientAngle = 255;
			this.panelEx3.Style.UseMnemonic = false;
			this.panelEx3.TabIndex = 237;
			this.panelEx3.Text = "قيـــــــــــــــــــــــــــد مــــــــــزدوج";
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
			this.cmb_branch.Location = new System.Drawing.Point(31, 5);
			this.cmb_branch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch.Size = new System.Drawing.Size(127, 25);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1020;
			this.cmb_branch.SelectedIndexChanged += new System.EventHandler(cmb_branch_SelectedIndexChanged);
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label5.Location = new System.Drawing.Point(163, 10);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(36, 17);
			this.label5.TabIndex = 1021;
			this.label5.Text = "الفرع";
			this.groupBox4.Controls.Add(this.button1);
			this.groupBox4.Controls.Add(this.cmb_show);
			this.groupBox4.Controls.Add(this.dtp2);
			this.groupBox4.Controls.Add(this.button7);
			this.groupBox4.Controls.Add(this.btn_Add);
			this.groupBox4.Controls.Add(this.btn_delete);
			this.groupBox4.Controls.Add(this.lbl_counter);
			this.groupBox4.Controls.Add(this.btn_ref);
			this.groupBox4.Controls.Add(this.btn_unsend);
			this.groupBox4.Controls.Add(this.button5);
			this.groupBox4.Controls.Add(this.btn_next);
			this.groupBox4.Controls.Add(this.btn_priv);
			this.groupBox4.Location = new System.Drawing.Point(14, 296);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(799, 101);
			this.groupBox4.TabIndex = 17;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.cmb_accounts);
			this.groupBox3.Controls.Add(this.txt_acco_id);
			this.groupBox3.Controls.Add(this.txt_userName);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Controls.Add(this.txt_Notes);
			this.groupBox3.Controls.Add(this.label4);
			this.groupBox3.Controls.Add(this.label14);
			this.groupBox3.Controls.Add(this.label2);
			this.groupBox3.Controls.Add(this.label3);
			this.groupBox3.Controls.Add(this.label15);
			this.groupBox3.Controls.Add(this.txt_changePrice);
			this.groupBox3.Controls.Add(this.label22);
			this.groupBox3.Controls.Add(this.cmb_TiesType);
			this.groupBox3.Controls.Add(this.txt_amount);
			this.groupBox3.Controls.Add(this.cmb_currency);
			this.groupBox3.Controls.Add(this.txt_amoutTotal);
			this.groupBox3.Location = new System.Drawing.Point(14, 182);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(799, 113);
			this.groupBox3.TabIndex = 9;
			this.groupBox3.TabStop = false;
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label1.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(109, 19);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(55, 17);
			this.label1.TabIndex = 201;
			this.label1.Text = "الحساب";
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label4.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label4.Location = new System.Drawing.Point(681, 77);
			this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(99, 17);
			this.label4.TabIndex = 200;
			this.label4.Text = "ملاحظــــــــــات";
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label14.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label14.Location = new System.Drawing.Point(713, 19);
			this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(42, 17);
			this.label14.TabIndex = 200;
			this.label14.Text = "المبلغ";
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label2.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label2.Location = new System.Drawing.Point(369, 19);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(81, 17);
			this.label2.TabIndex = 202;
			this.label2.Text = "سعر التحويل";
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label3.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label3.Location = new System.Drawing.Point(601, 20);
			this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(44, 17);
			this.label3.TabIndex = 202;
			this.label3.Text = "العملة";
			this.label15.AutoSize = true;
			this.label15.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label15.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label15.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label15.Location = new System.Drawing.Point(488, 19);
			this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(49, 17);
			this.label15.TabIndex = 202;
			this.label15.Text = "المقابل";
			this.label22.AutoSize = true;
			this.label22.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label22.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label22.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label22.Location = new System.Drawing.Point(289, 19);
			this.label22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label22.Name = "label22";
			this.label22.Size = new System.Drawing.Size(35, 17);
			this.label22.TabIndex = 203;
			this.label22.Text = "القيد";
			this.groupBox2.Controls.Add(this.dtp_date);
			this.groupBox2.Controls.Add(this.txt_tiesStatues);
			this.groupBox2.Controls.Add(this.txt_tiesNotes);
			this.groupBox2.Controls.Add(this.label17);
			this.groupBox2.Controls.Add(this.btn_NewTies);
			this.groupBox2.Controls.Add(this.label19);
			this.groupBox2.Controls.Add(this.btn_print);
			this.groupBox2.Controls.Add(this.label20);
			this.groupBox2.Controls.Add(this.btn_send);
			this.groupBox2.Controls.Add(this.txt_number);
			this.groupBox2.Controls.Add(this.btn_TiesDelete);
			this.groupBox2.Controls.Add(this.btn_unsendT);
			this.groupBox2.Location = new System.Drawing.Point(14, 68);
			this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox2.Size = new System.Drawing.Size(799, 115);
			this.groupBox2.TabIndex = 0;
			this.groupBox2.TabStop = false;
			this.groupBox2.Enter += new System.EventHandler(groupBox2_Enter);
			this.label17.AutoSize = true;
			this.label17.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label17.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label17.Location = new System.Drawing.Point(594, 28);
			this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(83, 17);
			this.label17.TabIndex = 201;
			this.label17.Text = "ملاحظة القيد";
			this.label19.AutoSize = true;
			this.label19.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label19.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label19.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label19.Location = new System.Drawing.Point(145, 27);
			this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(66, 17);
			this.label19.TabIndex = 202;
			this.label19.Text = "تاريخ القيد";
			this.label20.AutoSize = true;
			this.label20.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label20.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label20.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label20.Location = new System.Drawing.Point(324, 27);
			this.label20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(64, 17);
			this.label20.TabIndex = 204;
			this.label20.Text = "حالة القيد";
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_mixTises, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 547);
			this.tableLayoutPanel1.TabIndex = 277;
			base.AcceptButton = this.btn_Add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(1496, 547);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_MixesTies";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "القيود المزدوجة";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.Activated += new System.EventHandler(frm_MixesTies_Activated);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_MixesTies_FormClosing);
			base.Load += new System.EventHandler(frm_MixesTies_Load);
			base.Shown += new System.EventHandler(frm_MixesTies_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_mixTises).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.panelEx3.ResumeLayout(false);
			this.panelEx3.PerformLayout();
			this.groupBox4.ResumeLayout(false);
			this.groupBox4.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
