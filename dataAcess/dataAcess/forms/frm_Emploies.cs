using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using dataAcess.Properties;
using dataAcess.queries;

namespace dataAcess.forms
{
	public class frm_Emploies : BaseForm
	{
		private int checkSal;

		private DataTable dt = new DataTable();

		private string result;

		private string proc_id;

		private string empName;

		private string AllQuery = "";

		private DataTable dtsd;

		private int fatherNumber;

		private int count;

		private int fatherid;

		private string accounts;

		private string salariesAccountid;

		private events ev = new events();

		private IContainer components;

		private TextBox txt_salaries;

		private BalloonTip ballon;

		private ComboBoxEx cmb_jobs;

		private ComboBoxEx cmb_Emploees;

		private DateTimePicker dtp_date;

		private TableLayoutPanel tableLayoutPanel1;

		private DataGridViewX dgv_emploees;

		private Label label7;

		private PanelEx panelEx1;

		private ButtonX buttonX5;

		private Label label10;

		private Label label11;

		private Label label12;

		private ButtonX btn_delete;

		private ButtonX btn_add;

		private ButtonX btn_update;

		private ButtonX btnClose;

		private ButtonX btnRefersh;

		private Label label13;

		private TextBox txt_notes;

		private ButtonX btn_check;

		private Label label14;

		private ImageList imageList1;

		private OpenFileDialog openFileDialog1;

		private ButtonX btn_sendSalaries;

		private Label label1;

		public frm_Emploies()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, refresh, dgv_emploees);
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button4_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Post")) return;
			if (msg.questionMsg("هل ترغب في ترحيل رواتب الموظفين لشهر " + dtp_date.Value.ToString("MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)))
			{
				sendSalary();
			}
		}

		private void checkSalary()
		{
			checkSal = 0;
			btn_sendSalaries.Enabled = checkSal > 0;
			if (dgv_emploees.Rows.Count > 1)
			{
				for (int i = 0; i < dgv_emploees.Rows.Count - 1; i++)
				{
					if (Requests.getData("select id from tblSimpleTies where notes like '%مقابل راتب شهر " + dtp_date.Value.Date.ToString("yyyy/M", System.Globalization.CultureInfo.InvariantCulture) + "%' and ToAccountID=" + dgv_emploees.Rows[i].Cells["accountid"].FormattedValue).Rows.Count > 0)
					{
						dgv_emploees.Rows[i].DefaultCellStyle.BackColor = Color.PaleTurquoise;
						continue;
					}
					dgv_emploees.Rows[i].DefaultCellStyle.BackColor = Color.White;
					checkSal++;
				}
			}
			btn_sendSalaries.Enabled = checkSal > 0;
		}

		private void button3_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Review")) return;
			checkSalary();
			if (checkSal <= 0 && dgv_emploees.Rows.Count > 1)
			{
				msg.infMsg("لقد تم ترحيل رواتب جميع الموظفين لشهر " + dtp_date.Value.ToString("MM/yyyy", System.Globalization.CultureInfo.InvariantCulture));
			}
		}

		private void frm_buy_currencies_Load(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				refresh();
				txt_salaries.Text = "";
			}
			catch
			{
			}
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
		}

		public void refresh()
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				dgv_emploees.DataSource = Requests.getData("select tblEmployees.id as  [رقم],accountname as [اسم الموظف],jop as[الوظيفة],salary as [الراتب],tblEmployees.notes as [ملاحظات],username as [اسم المستخدم],tblEmployees.entertime as [وقت الادخال] ,tblEmployees.accountid as accountid from tblEmployees,tblusers,tblaccounts where tblaccounts.id=tblEmployees.accountid and tblusers.id=tblEmployees.userid");
				dgv_emploees.ClearSelection();
				if (dgv_emploees.Columns.Count > 2)
				{
					dgv_emploees.Columns[0].Visible = false;
					dgv_emploees.Columns[7].Visible = false;
					dgv_emploees.Columns[1].Width = 200;
					dgv_emploees.Columns[2].Width = 150;
					dgv_emploees.Columns[3].Width = 150;
					dgv_emploees.Columns[4].Width = 150;
					dgv_emploees.Columns[6].Width = 210;
				}
				txt_salaries.Text = "";
				cmb_jobs.Text = "";
				txt_notes.Text = "";
				cmb_Emploees.Text = "";
				dgv_emploees.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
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

		public void select()
		{
			try
			{
				if (dgv_emploees.GetCellCount(DataGridViewElementStates.Selected) > 0 && dgv_emploees.CurrentRow.Index != dgv_emploees.Rows.Count - 1)
				{
					proc_id = dgv_emploees.CurrentRow.Cells[0].Value.ToString();
					cmb_Emploees.Text = dgv_emploees.CurrentRow.Cells[1].Value.ToString();
					cmb_jobs.Text = dgv_emploees.CurrentRow.Cells[2].Value.ToString();
					txt_salaries.Text = dgv_emploees.CurrentRow.Cells[3].Value.ToString();
					txt_notes.Text = dgv_emploees.CurrentRow.Cells[4].Value.ToString();
					accounts = dgv_emploees.CurrentRow.Cells[7].Value.ToString();
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
				}
				else
				{
					proc_id = "";
					using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
					txt_salaries.Text = "";
					cmb_Emploees.Text = "";
					txt_notes.Text = "";
					cmb_jobs.Text = "";
					btn_delete.Enabled = false;
					btn_update.Enabled = false;
				}
			}
			catch
			{
			}
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		public void edit()
		{
			try
			{
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (!proc_id.Equals(""))
				{
					if (dialogResult != DialogResult.Yes)
					{
						return;
					}
					if (cmb_Emploees.Text != "" && txt_salaries.Text != "" && cmb_jobs.Text != "")
					{
						empName = cmb_Emploees.Text;
						if (cmb_Emploees.SelectedIndex > -1)
						{
							if (!cmb_Emploees.SelectedValue.ToString().Equals(accounts))
							{
								new DataTable();
								if (Requests.getData("select id from tblEmployees where accountid=" + cmb_Emploees.SelectedValue.ToString()).Rows.Count > 0)
								{
									MessageBox.Show("هذا الموظف مضاف مسبقا\u064b الى قائمة الموظفين", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
									result = "0";
								}
								else
								{
									result = Requests.setDataWithTransaction("update tblEmployees set accountid=" + cmb_Emploees.SelectedValue.ToString() + ",jop='" + cmb_jobs.Text + "',salary='" + txt_salaries.Text + "',notes='" + txt_notes.Text + "',entertime='" + BusinessDate.SqlTimestamp(DateTime.Now) + "' where id=" + proc_id);
								}
							}
							else
							{
								result = Requests.setDataWithTransaction("update tblEmployees set accountid=" + cmb_Emploees.SelectedValue.ToString() + ",jop='" + cmb_jobs.Text + "',salary='" + txt_salaries.Text + "',notes='" + txt_notes.Text + "',entertime='" + BusinessDate.SqlTimestamp(DateTime.Now) + "' where id=" + proc_id);
							}
							if (Convert.ToInt32(result) > 0)
							{
								MessageBox.Show("تمت العملية بنجــــــاح", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								refresh();
							}
							else
							{
								MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							}
							return;
						}
						if (!BranchPermissions.Check("frm_accounts", "Add")) return;
						dialogResult = MessageBox.Show("هذا الموظف لاينتمي الى حساب جاري العمال والموظفين \n هل تريد اضافته الى دليل الحسابات ؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
						if (dialogResult != DialogResult.Yes || count == 0 || fatherid == 0 || fatherNumber == 0)
						{
							return;
						}
						string text = Requests.setDataWithTransaction("insert into tblaccounts (FatherNumber,AccountName,AccountNumber,AccountType,AccountReference,GroupID,[System],FatherID,EnterTime,UserID) values(" + fatherNumber + ",'" + cmb_Emploees.Text + "','" + fatherNumber + count + "','فرعي','الميزانية العمومية',1,0," + fatherid + ",'" + BusinessDate.SqlTimestamp(DateTime.Now) + "'," + clsSettings.userID + ")");
						if (!(text != "-1"))
						{
							return;
						}
						MessageBox.Show("تمت العملية بنجاح ...\n والان يمكنك تعديل بيانات الموظف");
						get_info();
						dataAcess.Presentation.NativeInputState.Focus(cmb_Emploees);
						cmb_Emploees.Text = empName;
						empName = "";
						dataAcess.Presentation.NativeInputState.Focus(cmb_jobs);
						if (!cmb_Emploees.SelectedValue.ToString().Equals(accounts))
						{
							new DataTable();
							if (Requests.getData("select id from tblEmployees where accountid=" + cmb_Emploees.SelectedValue.ToString()).Rows.Count > 0)
							{
								MessageBox.Show("هذا الموظف مضاف مسبقا\u064b الى قائمة الموظفين", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
								text = "0";
							}
							else
							{
								text = Requests.setDataWithTransaction("update tblEmployees set accountid=" + cmb_Emploees.SelectedValue.ToString() + ",jop='" + cmb_jobs.Text + "',salary='" + txt_salaries.Text + "',notes='" + txt_notes.Text + "',entertime='" + BusinessDate.SqlTimestamp(DateTime.Now) + "' where id=" + proc_id);
							}
						}
						else
						{
							text = Requests.setDataWithTransaction("update tblEmployees set accountid=" + cmb_Emploees.SelectedValue.ToString() + ",jop='" + cmb_jobs.Text + "',salary='" + txt_salaries.Text + "',notes='" + txt_notes.Text + "',entertime='" + BusinessDate.SqlTimestamp(DateTime.Now) + "' where id=" + proc_id);
						}
						if (Convert.ToInt32(text) > 0)
						{
							MessageBox.Show("تمت العملية بنجــــــاح", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							refresh();
						}
						else
						{
							MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
					else
					{
						MessageBox.Show("يجب تعبئة كافة الحقول", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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

		private void btn_delete_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Delete")) return;
			if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف ", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes && !proc_id.Equals(""))
			{
				result = Requests.setDataWithTransaction("delete from tblEmployees where id=" + proc_id + " ");
				if (result != "-1" && result != "0")
				{
					MessageBox.Show("  تمت العملية بنجاح", "حذف", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					refresh();
				}
				else
				{
					MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", " حذف", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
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
		}

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Edit")) return;
			edit();
		}

		private void text_leav(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
		}

		private void txt_price_Enter(object sender, EventArgs e)
		{
		}

		private void frm_sell_currencies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void frm_SimpleTies_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void cmb_account2_TextChanged(object sender, EventArgs e)
		{
		}

		public void add_new()
		{
			try
			{
				var commands = new System.Collections.Generic.List<string>();
				var plan = new System.Text.StringBuilder();
				for (int i = 0; i < dgv_emploees.Rows.Count - 1; i++)
				{
					if (!(dgv_emploees.Rows[i].DefaultCellStyle.BackColor == Color.LightSeaGreen))
					{
						AllQuery = insertQuery.q1_declareAll();
						AllQuery += insertQuery.q2_insertEntries("قيد بسيط", dtp_date.Value, "ترحيل رواتب شهر " + dtp_date.Value.Date.ToString("yyyy-M", System.Globalization.CultureInfo.InvariantCulture));
						AllQuery += insertQuery.q3_insertDoc("tblSimpleTies", "insert into tblSimpleTies (TheNumber,Amount,CurrencyID,FromAccountID,ToAccountID,TheDate,Notes,UserID,Prints,EnterTime,EntryID,TheYear) values(@EntryID,convert(float," + dataTypes.getDouble(dgv_emploees.Rows[i].Cells[3].Value.ToString()) + ")," + clsSettings.generalCurrencyID + "," + clsSettings.salaryAccountID + "," + dgv_emploees.Rows[i].Cells["accountid"].Value.ToString() + ",'" + BusinessDate.SqlText(dtp_date.Value.Date) + "','مقابل راتب شهر " + dtp_date.Value.Date.ToString("yyyy-M", System.Globalization.CultureInfo.InvariantCulture) + "'," + clsSettings.userID + ",0,'" + BusinessDate.SqlTimestamp(DateTime.Now) + "',@EntryID," + dtp_date.Value.Date.Year.ToString(System.Globalization.CultureInfo.InvariantCulture) + ") ");
						AllQuery += insertQuery.q4_updateEntries();
						AllQuery += insertQuery.q5_insertMadeenEntriesDetails(dgv_emploees.Rows[i].Cells[3].Value.ToString(), clsSettings.generalCurrencyID, clsSettings.generalExchangePrice, clsSettings.salaryAccountID, "راتب شهر " + dtp_date.Value.Date.ToString("yyyy-M", System.Globalization.CultureInfo.InvariantCulture) + " للموظف " + dgv_emploees.Rows[i].Cells[1].Value.ToString(), plan);
						AllQuery += insertQuery.q5_insertDaeenEntriesDetails(dgv_emploees.Rows[i].Cells[3].Value.ToString(), clsSettings.generalCurrencyID, clsSettings.generalExchangePrice, dgv_emploees.Rows[i].Cells["accountid"].Value.ToString(), "لكم من حساب مرتبات واجور مقابل راتب شهر " + dtp_date.Value.Date.ToString("yyyy-M", System.Globalization.CultureInfo.InvariantCulture), plan);
						AllQuery += insertQuery.q7_end();
						commands.Add(AllQuery);
					}
				}
				if (commands.Count != 0)
					AccountCeilingPosting.Execute(0,(db,tx) =>
					{
						foreach (string sql in commands)
							using (var cmd = new System.Data.SqlClient.SqlCommand(sql,db,tx)) cmd.ExecuteNonQuery();
						return true;
					},plan.ToString());
				MessageBox.Show("تمت العملية بنجـــــاح", " ترحيل قيد الرواتب", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				checkSalary();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void sendSalary()
		{
			dtsd = new DataTable();
			dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + BusinessDate.SqlText(dtp_date.Value) + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd.Rows.Count > 0)
			{
				MessageBox.Show(" لايمكن ترحيل قيد رواتب لهذا التاريخ بسبب قيود اقفال العمليات  ", "ترحيل قيد رواتب", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (dataAcess.TransactionDate.Confirm(this, dtp_date.Value, question: "أنت على وشك ترحيل الرواتب بتاريخ مختلف. هل تريد المتابعة؟"))
			{
				add_new();
			}
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
		}

		public void get_info()
		{
			salariesAccountid = clsSettings.salaryAccountID;
			DataTable dataTable = new DataTable();
			string workerParentID = ConfiguredAccounts.IdText("WorkerParentAccountNumber");
			dataTable = dataAcess.AccountListSource.Query("select e.id as accountid,e.accountname as accountname,f.id as fatherid from tblaccounts e,tblaccounts f where f.accountnumber=e.fathernumber and f.id=" + workerParentID);
			cmb_Emploees.DataSource = dataTable;
			cmb_Emploees.DisplayMember = "accountname";
			cmb_Emploees.ValueMember = "accountid";
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select (select count(*)+1 from tblaccounts e where e.fathernumber=f.accountnumber) as count,f.accountnumber,f.id from tblaccounts f where f.id=" + workerParentID);
			if (dataTable2.Rows.Count > 0)
			{
				fatherNumber = Convert.ToInt32(dataTable2.Rows[0][1].ToString());
				count = Convert.ToInt32(dataTable2.Rows[0][0].ToString());
				fatherid = Convert.ToInt32(dataTable2.Rows[0][2].ToString());
			}
			else
			{
				fatherNumber = 0;
				count = 0;
				fatherid = 0;
			}
		}

		private void frm_SimpleTies_Load(object sender, EventArgs e)
		{
		}

		private void txt_amount_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			select();
		}

		private void frm_SimpleTies_Shown(object sender, EventArgs e)
		{
			get_info();
			refresh();
			checkSalary();
		}

		private void button2_Click(object sender, EventArgs e)
		{
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void txtFoundAmount_TextChanged(object sender, EventArgs e)
		{
		}

		private void txt_invenAmount_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_from_account_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
			select();
		}

		private void dgv_currency_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dtp_date_ValueChanged(object sender, EventArgs e)
		{
			btn_check.Text = "فحص الرواتب لشهر " + dtp_date.Value.Date.ToString("MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
		}

		private void txt_salaries_KeyPress(object sender, KeyPressEventArgs e)
		{
			ev.justNumber(sender, e);
		}

		private void dgv_currency_CellLeave(object sender, DataGridViewCellEventArgs e)
		{
		}

		public void addEmp()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				if (cmb_Emploees.Text != "" && txt_salaries.Text != "" && cmb_jobs.Text != "")
				{
					empName = cmb_Emploees.Text;
					if (cmb_Emploees.SelectedIndex > -1)
					{
						new DataTable();
						if (Requests.getData("select id from tblEmployees where accountid=" + cmb_Emploees.SelectedValue.ToString()).Rows.Count > 0)
						{
							MessageBox.Show("هذا الموظف مضاف مسبقا\u064b الى قائمة الموظفين", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						}
						else if (!(Requests.setDataWithTransaction("insert into tblEmployees (AccountID,Jop,Salary,Notes,UserID,EnterTime) values(" + cmb_Emploees.SelectedValue.ToString() + ",'" + cmb_jobs.Text + "',convert(float,'" + txt_salaries.Text + "'),'" + txt_notes.Text + "'," + clsSettings.userID + ",'" + BusinessDate.SqlTimestamp(DateTime.Now) + "')") != "1"))
						{
							dgv_emploees.DataSource = Requests.getData("select tblEmployees.id as  [رقم],accountname as [اسم الموظف],jop as[الوظيفة],salary as [الراتب],tblEmployees.notes as [ملاحظات],username as [اسم المستخدم],tblEmployees.entertime as [وقت الادخال] ,tblEmployees.accountid as accountid from tblEmployees,tblusers,tblaccounts where tblaccounts.id=tblEmployees.accountid and tblusers.id=tblEmployees.userid");
							dgv_emploees.ClearSelection();
							dgv_emploees.Columns[0].Visible = false;
							dgv_emploees.Columns[7].Visible = false;
							get_info();
							txt_salaries.Text = "";
							cmb_jobs.Text = "";
							txt_notes.Text = "";
							cmb_Emploees.Text = "";
						}
					}
					else if (BranchPermissions.Check("frm_accounts", "Add") &&
						MessageBox.Show("هذا الموظف لاينتمي الى حساب جاري العمال والموظفين \n هل تريد اضافته الى دليل الحسابات ؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes && count != 0 && fatherid != 0 && fatherNumber != 0 && Requests.setDataWithTransaction("insert into tblaccounts (FatherNumber,AccountName,AccountNumber,AccountType,AccountReference,GroupID,[System],FatherID,EnterTime,UserID) values(" + fatherNumber + ",'" + cmb_Emploees.Text + "','" + fatherNumber + count + "','فرعي','الميزانية العمومية',1,0," + fatherid + ",'" + BusinessDate.SqlTimestamp(DateTime.Now) + "'," + clsSettings.userID + ")") != "-1")
					{
						MessageBox.Show("تمت العملية بنجاح ...\n والان يمكنك اضافة الموظف");
						get_info();
						dataAcess.Presentation.NativeInputState.Focus(cmb_Emploees);
						cmb_Emploees.Text = empName;
						empName = "";
						dataAcess.Presentation.NativeInputState.Focus(cmb_jobs);
						addEmp();
					}
				}
				else
				{
					MessageBox.Show("يجب تعبئة كافة الحقول", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Add")) return;
			addEmp();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dataAcess.forms.frm_Emploies));
			this.dtp_date = new System.Windows.Forms.DateTimePicker();
			this.cmb_jobs = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_Emploees = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txt_salaries = new System.Windows.Forms.TextBox();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.buttonX5 = new DevComponents.DotNetBar.ButtonX();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.dgv_emploees = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.label7 = new System.Windows.Forms.Label();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.label10 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.btn_delete = new DevComponents.DotNetBar.ButtonX();
			this.btn_add = new DevComponents.DotNetBar.ButtonX();
			this.btn_update = new DevComponents.DotNetBar.ButtonX();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.btn_sendSalaries = new DevComponents.DotNetBar.ButtonX();
			this.btnClose = new DevComponents.DotNetBar.ButtonX();
			this.btnRefersh = new DevComponents.DotNetBar.ButtonX();
			this.label13 = new System.Windows.Forms.Label();
			this.txt_notes = new System.Windows.Forms.TextBox();
			this.btn_check = new DevComponents.DotNetBar.ButtonX();
			this.label14 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.dgv_emploees).BeginInit();
			this.panelEx1.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutPanel1.SetColumnSpan(this.dtp_date, 2);
			this.dtp_date.CustomFormat = "dd/MM/yyyy";
			this.dtp_date.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp_date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp_date.Location = new System.Drawing.Point(648, 63);
			this.dtp_date.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.dtp_date.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_date.Name = "dtp_date";
			this.dtp_date.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_date.Size = new System.Drawing.Size(281, 21);
			this.dtp_date.TabIndex = 554;
			this.dtp_date.ValueChanged += new System.EventHandler(dtp_date_ValueChanged);
			this.cmb_jobs.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_jobs.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel1.SetColumnSpan(this.cmb_jobs, 2);
			this.cmb_jobs.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_jobs.DisplayMember = "Text";
			this.cmb_jobs.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_jobs.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_jobs.FormattingEnabled = true;
			this.cmb_jobs.ItemHeight = 16;
			this.cmb_jobs.Location = new System.Drawing.Point(648, 40);
			this.cmb_jobs.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.cmb_jobs.Name = "cmb_jobs";
			this.cmb_jobs.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_jobs.Size = new System.Drawing.Size(281, 22);
			this.cmb_jobs.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_jobs.TabIndex = 1;
			this.cmb_Emploees.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_Emploees.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel1.SetColumnSpan(this.cmb_Emploees, 3);
			this.cmb_Emploees.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_Emploees.DisplayMember = "Text";
			this.cmb_Emploees.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmb_Emploees.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_Emploees.FormattingEnabled = true;
			this.cmb_Emploees.ItemHeight = 16;
			this.cmb_Emploees.Location = new System.Drawing.Point(981, 40);
			this.cmb_Emploees.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.cmb_Emploees.Name = "cmb_Emploees";
			this.cmb_Emploees.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_Emploees.Size = new System.Drawing.Size(295, 22);
			this.cmb_Emploees.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_Emploees.TabIndex = 0;
			this.txt_salaries.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.SetColumnSpan(this.txt_salaries, 3);
			this.txt_salaries.Dock = System.Windows.Forms.DockStyle.Top;
			this.txt_salaries.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_salaries.Location = new System.Drawing.Point(981, 63);
			this.txt_salaries.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txt_salaries.Multiline = true;
			this.txt_salaries.Name = "txt_salaries";
			this.txt_salaries.Size = new System.Drawing.Size(295, 21);
			this.txt_salaries.TabIndex = 2;
			this.txt_salaries.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_salaries.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_salaries.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_salaries_KeyPress);
			this.txt_salaries.Leave += new System.EventHandler(text_leav);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = dataAcess.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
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
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "floder.png");
			this.imageList1.Images.SetKeyName(1, "account.png");
			this.openFileDialog1.FileName = "openFileDialog1";
			this.dgv_emploees.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgv_emploees.BackgroundColor = System.Drawing.Color.White;
			this.dgv_emploees.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_emploees.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_emploees.ColumnHeadersHeight = 22;
			this.tableLayoutPanel1.SetColumnSpan(this.dgv_emploees, 8);
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_emploees.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_emploees.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_emploees.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_emploees.EnableHeadersVisualStyles = false;
			this.dgv_emploees.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv_emploees.Location = new System.Drawing.Point(3, 177);
			this.dgv_emploees.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgv_emploees.Name = "dgv_emploees";
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_emploees.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_emploees.Size = new System.Drawing.Size(1348, 519);
			this.dgv_emploees.TabIndex = 15;
			this.dgv_emploees.SelectionChanged += new System.EventHandler(dgv_currency_SelectionChanged);
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label7.Location = new System.Drawing.Point(1279, 62);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(72, 22);
			this.label7.TabIndex = 0;
			this.label7.Text = "الراتب";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx1, 7);
			this.panelEx1.Controls.Add(this.buttonX5);
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx1.Font = new System.Drawing.Font("Tahoma", 10f);
			this.panelEx1.Location = new System.Drawing.Point(648, 0);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(706, 39);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 90;
			this.panelEx1.TabIndex = 1031;
			this.panelEx1.Text = "دليل الموظفين";
			this.label10.AutoSize = true;
			this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label10.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new System.Drawing.Point(1279, 39);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(72, 23);
			this.label10.TabIndex = 0;
			this.label10.Text = "اسم الموظف";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label11.AutoSize = true;
			this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label11.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label11.Location = new System.Drawing.Point(932, 62);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(46, 22);
			this.label11.TabIndex = 0;
			this.label11.Text = "التاريخ";
			this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label12.Location = new System.Drawing.Point(932, 39);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(46, 23);
			this.label12.TabIndex = 0;
			this.label12.Text = "الوظيفة";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_delete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btn_delete.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btn_delete.Enabled = false;
			this.btn_delete.Image = (System.Drawing.Image)resources.GetObject("btn_delete.Image");
			this.btn_delete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btn_delete.ImageTextSpacing = 5;
			this.btn_delete.Location = new System.Drawing.Point(1079, 110);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(94, 29);
			this.btn_delete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btn_delete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btn_delete.TabIndex = 9;
			this.btn_delete.Text = "حذف";
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.btn_add.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_add.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btn_add.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btn_add.Image = (System.Drawing.Image)resources.GetObject("btn_add.Image");
			this.btn_add.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btn_add.ImageTextSpacing = 5;
			this.btn_add.Location = new System.Drawing.Point(1175, 110);
			this.btn_add.Margin = new System.Windows.Forms.Padding(0, 3, 1, 3);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(101, 29);
			this.btn_add.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btn_add.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btn_add.TabIndex = 8;
			this.btn_add.Text = "اضافة";
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.btn_update.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_update.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btn_update.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btn_update.Enabled = false;
			this.btn_update.Image = (System.Drawing.Image)resources.GetObject("btn_update.Image");
			this.btn_update.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btn_update.ImageTextSpacing = 5;
			this.btn_update.Location = new System.Drawing.Point(982, 110);
			this.btn_update.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(95, 29);
			this.btn_update.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btn_update.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btn_update.TabIndex = 10;
			this.btn_update.Text = "تعديل";
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.ColumnCount = 8;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.Controls.Add(this.btn_sendSalaries, 5, 4);
			this.tableLayoutPanel1.Controls.Add(this.dtp_date, 5, 2);
			this.tableLayoutPanel1.Controls.Add(this.dgv_emploees, 0, 6);
			this.tableLayoutPanel1.Controls.Add(this.cmb_jobs, 5, 1);
			this.tableLayoutPanel1.Controls.Add(this.label7, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.cmb_Emploees, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.panelEx1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.label10, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.label11, 4, 2);
			this.tableLayoutPanel1.Controls.Add(this.label12, 4, 1);
			this.tableLayoutPanel1.Controls.Add(this.txt_salaries, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.btn_delete, 2, 4);
			this.tableLayoutPanel1.Controls.Add(this.btn_add, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.btn_update, 3, 4);
			this.tableLayoutPanel1.Controls.Add(this.btnClose, 6, 5);
			this.tableLayoutPanel1.Controls.Add(this.btnRefersh, 4, 5);
			this.tableLayoutPanel1.Controls.Add(this.label13, 0, 3);
			this.tableLayoutPanel1.Controls.Add(this.txt_notes, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.btn_check, 4, 4);
			this.tableLayoutPanel1.Controls.Add(this.label14, 7, 0);
			this.tableLayoutPanel1.Controls.Add(this.label1, 0, 5);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.tableLayoutPanel1.RowCount = 7;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1354, 699);
			this.tableLayoutPanel1.TabIndex = 2;
			this.btn_sendSalaries.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_sendSalaries.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btn_sendSalaries.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btn_sendSalaries.Enabled = false;
			this.btn_sendSalaries.Image = (System.Drawing.Image)resources.GetObject("btn_sendSalaries.Image");
			this.btn_sendSalaries.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btn_sendSalaries.ImageTextSpacing = 5;
			this.btn_sendSalaries.Location = new System.Drawing.Point(649, 110);
			this.btn_sendSalaries.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btn_sendSalaries.Name = "btn_sendSalaries";
			this.btn_sendSalaries.Size = new System.Drawing.Size(170, 29);
			this.btn_sendSalaries.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btn_sendSalaries.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btn_sendSalaries.TabIndex = 1033;
			this.btn_sendSalaries.Text = "ترحيل قيد الرواتب";
			this.btn_sendSalaries.Click += new System.EventHandler(button4_Click);
			this.btnClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnClose.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnClose.Image = (System.Drawing.Image)resources.GetObject("btnClose.Image");
			this.btnClose.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnClose.ImageTextSpacing = 5;
			this.btnClose.Location = new System.Drawing.Point(650, 145);
			this.btnClose.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(169, 29);
			this.btnClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnClose.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnClose.TabIndex = 15;
			this.btnClose.Text = "خــــروج";
			this.btnClose.Click += new System.EventHandler(button5_Click);
			this.btnRefersh.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnRefersh.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.btnRefersh, 2);
			this.btnRefersh.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnRefersh.Image = (System.Drawing.Image)resources.GetObject("btnRefersh.Image");
			this.btnRefersh.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnRefersh.ImageTextSpacing = 5;
			this.btnRefersh.Location = new System.Drawing.Point(821, 145);
			this.btnRefersh.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnRefersh.Name = "btnRefersh";
			this.btnRefersh.Size = new System.Drawing.Size(159, 29);
			this.btnRefersh.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnRefersh.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnRefersh.TabIndex = 12;
			this.btnRefersh.Text = "تحديث";
			this.btnRefersh.Click += new System.EventHandler(button1_Click);
			this.label13.AutoSize = true;
			this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label13.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label13.Location = new System.Drawing.Point(1279, 84);
			this.label13.Name = "label13";
			this.label13.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
			this.label13.Size = new System.Drawing.Size(72, 23);
			this.label13.TabIndex = 0;
			this.label13.Text = "ملاحظات";
			this.label13.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txt_notes, 6);
			this.txt_notes.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txt_notes.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txt_notes.Location = new System.Drawing.Point(648, 85);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.Size = new System.Drawing.Size(628, 22);
			this.txt_notes.TabIndex = 4;
			this.btn_check.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_check.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.btn_check, 2);
			this.btn_check.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btn_check.Image = (System.Drawing.Image)resources.GetObject("btn_check.Image");
			this.btn_check.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btn_check.ImageTextSpacing = 5;
			this.btn_check.Location = new System.Drawing.Point(821, 110);
			this.btn_check.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btn_check.Name = "btn_check";
			this.btn_check.Size = new System.Drawing.Size(159, 29);
			this.btn_check.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btn_check.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btn_check.TabIndex = 14;
			this.btn_check.Text = "فحص الرواتب";
			this.btn_check.Click += new System.EventHandler(button3_Click);
			this.label14.BackColor = System.Drawing.Color.Transparent;
			this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label14.Font = new System.Drawing.Font("Tahoma", 6f, System.Drawing.FontStyle.Bold);
			this.label14.ForeColor = System.Drawing.Color.Transparent;
			this.label14.Location = new System.Drawing.Point(1, 0);
			this.label14.Margin = new System.Windows.Forms.Padding(0, 0, 1, 0);
			this.label14.Name = "label14";
			this.tableLayoutPanel1.SetRowSpan(this.label14, 6);
			this.label14.Size = new System.Drawing.Size(647, 177);
			this.label14.TabIndex = 1032;
			this.label14.Text = ".";
			this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label1.AutoSize = true;
			this.tableLayoutPanel1.SetColumnSpan(this.label1, 4);
			this.label1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = System.Drawing.Color.Red;
			this.label1.Location = new System.Drawing.Point(984, 161);
			this.label1.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(367, 13);
			this.label1.TabIndex = 1034;
			this.label1.Text = "ملاحظة : * السجل الملون باللون الاخضر يعني راتب الموظف مرحل للشهر المحدد";
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1354, 699);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Name = "frm_Emploies";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "دليل الموظفين";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_SimpleTies_FormClosing);
			base.Load += new System.EventHandler(frm_SimpleTies_Load);
			base.Shown += new System.EventHandler(frm_SimpleTies_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_emploees).EndInit();
			this.panelEx1.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
