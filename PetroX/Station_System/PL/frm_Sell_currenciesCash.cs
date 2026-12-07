using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using DevComponents.Editors;
using Microsoft.Reporting.WinForms;
using Station_System.BL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;

namespace Station_System.PL
{
	public class frm_Sell_currenciesCash : dataAcess.BaseForm
	{
		private cls_getAccounts bl = new cls_getAccounts();

		private ReportDataSource rs = new ReportDataSource();

		private string printsCounts;

		private int p;

		private DataTable dt = new DataTable();

		private Cls_Permissions per = new Cls_Permissions();

		private string result;

		private double process_id;

		private double price;

		private double amount;

		private string s;

		private int x;

		private CultureInfo culturez = new CultureInfo("en-US");

		private int rowIndex;

		private string colName;

		private string cellsValue;

		private string cellsNewValues;

		private string rowsIndex;

		private DataTable dtsd;

		private DataTable dtsd2;

		private IContainer components;

		private BalloonTip ballon;

		private DataGridView dgv_currency;

		private DateTimePicker dtp_date;

		private Button button1;

		private DateTimePicker dtp2;

		private Button button4;

		private Button btn_PrintAll;

		private TextBoxX txt_totalAmount;

		private Button btn_PrentDoc;

		private Button btn_delete;

		private TextBoxX txt_notes;

		private Button button5;

		private ComboBoxEx cmb_currency;

		private Button btn_update;

		private ComboBoxEx cmb_show;

		private Button btn_add;

		private TextBoxX txt_price;

		private ComboBoxEx cmb_accounts;

		private TextBoxX txt_number;

		private ComboBoxEx cmb_currency2;

		private TextBoxX txt_amount;

		private ComboItem comboItem1;

		private GroupBox groupBox1;

		private PanelEx panelEx2;

		private GroupBox groupBox4;

		private Button button10;

		private GroupBox groupBox3;

		private Label label1;

		private Label label8;

		private GroupBox groupBox2;

		private Label label14;

		private Label label15;

		private Label label16;

		private Label label17;

		private Label label18;

		private TableLayoutPanel tableLayoutPanel1;

		public frm_Sell_currenciesCash()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		public void prints()
		{
			try
			{
				List<Cls_PassDataToReport> list = new List<Cls_PassDataToReport>();
				list.Clear();
				ToWord toWord = new ToWord(Convert.ToDecimal(dgv_currency.CurrentRow.Cells[2].Value.ToString()), Program.dal.Currencys(dgv_currency.CurrentRow.Cells[3].Value.ToString()));
				ToWord toWord2 = new ToWord(Convert.ToDecimal(dgv_currency.CurrentRow.Cells[4].Value.ToString()), Program.dal.Currencys(dgv_currency.CurrentRow.Cells[5].Value.ToString()));
				Cls_PassDataToReport cls_PassDataToReport = new Cls_PassDataToReport();
				cls_PassDataToReport.number = dgv_currency.CurrentRow.Cells[0].Value.ToString();
				cls_PassDataToReport.amount = dgv_currency.CurrentRow.Cells[2].Value.ToString();
				cls_PassDataToReport.currency = dgv_currency.CurrentRow.Cells[3].Value.ToString();
				cls_PassDataToReport.accountname = dgv_currency.CurrentRow.Cells[1].Value.ToString();
				cls_PassDataToReport.accountname2 = dgv_currency.CurrentRow.Cells[1].Value.ToString();
				cls_PassDataToReport.mcamount = dgv_currency.CurrentRow.Cells[4].Value.ToString();
				cls_PassDataToReport.currency2 = dgv_currency.CurrentRow.Cells[5].Value.ToString();
				cls_PassDataToReport.notes = dgv_currency.CurrentRow.Cells[9].Value.ToString();
				cls_PassDataToReport.price = "  بيع نقدا\u064b " + dgv_currency.CurrentRow.Cells[2].Value.ToString() + dgv_currency.CurrentRow.Cells[3].Value.ToString() + "  بسعر " + dgv_currency.CurrentRow.Cells[6].Value.ToString();
				cls_PassDataToReport.date = dgv_currency.CurrentRow.Cells[8].Value.ToString();
				cls_PassDataToReport.username = dgv_currency.CurrentRow.Cells[10].Value.ToString();
				cls_PassDataToReport.det2 = "استلمنا من العميل المذكور اعلاه";
				cls_PassDataToReport.det1 = "سل\u064bمنا للاخ المذكور اعلاه";
				cls_PassDataToReport.stringAmount = toWord.ConvertToArabic().ToString();
				cls_PassDataToReport.stringAmount2 = toWord2.ConvertToArabic().ToString();
				cls_PassDataToReport.time = dgv_currency.CurrentRow.Cells[11].Value.ToString();
				cls_PassDataToReport.type = "سند أشعار بيع نقدا\u064b ";
				cls_PassDataToReport.ExchangeNameA = Program.dal.ExchangeNameA;
				cls_PassDataToReport.ExchangeNameE = Program.dal.ExchangeNameE;
				cls_PassDataToReport.AddressA = Program.dal.AddressA;
				cls_PassDataToReport.AddressE = Program.dal.AddressE;
				cls_PassDataToReport.Tell = Program.dal.Tell;
				cls_PassDataToReport.prints = printsCounts;
				Cls_PassDataToReport item = cls_PassDataToReport;
				list.Add(item);
				rs.Name = "DataSet1";
				rs.Value = list;
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".BuyCurrencyRpt.rdlc";
				p++;
				result = Program.dal.ExecuteCommandCustom("update tblSellCurrenciesCash set prints='" + p + "' where id ='" + dgv_currency.CurrentRow.Cells[0].Value.ToString() + "'");
				frm_ShowReport.ShowDialog();
				s = cmb_show.SelectedValue.ToString();
				getColumnsName();
				Program.dal.insertAll_intoHistory(dgv_currency.CurrentRow.Cells[0].Value.ToString(), "طباعة", "بيع عملة نقدا\u064b", colName, cellsValue, cellsNewValues, dtp_date.Value.Date.ToString("M/d/yyyy"), clsSettings.userID.ToString(), DateTime.Now.ToString());
				refresh();
			}
			catch
			{
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			if (process_id != 0.0)
			{
				p = 0;
				if (!dgv_currency.CurrentRow.Cells[0].Value.ToString().Equals(""))
				{
					p = 0;
					printsCounts = "";
					prints();
				}
			}
			else
			{
				MessageBox.Show("قم بتحديد صف لطباعته");
			}
			if (process_id == 0.0)
			{
				MessageBox.Show("قم بتحديد صف لطباعته");
			}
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

		private void button3_Click(object sender, EventArgs e)
		{
			printSelected(0);
		}

		public void get_currency_accounts()
		{
			DataTable dataTable = new DataTable();
			new DataTable();
			dt = bl.get_currences("sp_get_currency", "null");
			dataTable = bl.get_currences("sp_get_currency", "null");
			cmb_currency.DataSource = dt;
			cmb_currency.DisplayMember = dt.Columns[1].ToString();
			cmb_currency.ValueMember = dt.Columns[0].ToString();
			cmb_currency2.DataSource = dataTable;
			cmb_currency2.DisplayMember = dataTable.Columns[1].ToString();
			cmb_currency2.ValueMember = dataTable.Columns[0].ToString();
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "datetime";
			dataTable2.Rows[0]["sho_diplay"] = "عرض حسب تاريخ محدد";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["sho_type"] = "null";
			dataTable2.Rows[1]["sho_diplay"] = "كافة السجلات";
			cmb_show.DataSource = dataTable2;
			cmb_show.DisplayMember = "sho_diplay";
			cmb_show.ValueMember = "sho_type";
		}

		private void frm_Sell_currenciesCash_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
			x = 0;
			try
			{
				dtp_date.Format = DateTimePickerFormat.Custom;
				dtp_date.CustomFormat = "dd/MM/yyyy";
				dtp2.Format = DateTimePickerFormat.Custom;
				dtp2.CustomFormat = "dd/MM/yyyy";
				get_currency_accounts();
			}
			catch
			{
			}
		}

		private void cmb_accounts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				s = cmb_show.SelectedValue.ToString();
				refresh();
				dataAcess.Presentation.NativeInputState.Focus(txt_amount);
				x = 0;
			}
			catch
			{
			}
		}

		public void add_new()
		{
			try
			{
				if (txt_amount.Text != "" && txt_price.Text != "" && txt_totalAmount.Text != "" && cmb_accounts.Text != "" && cmb_currency.Text != "")
				{
					result = Program.dal.ExecuteCommandCustom("insert into tblSellCurrenciesCash values('" + cmb_accounts.Text + "','" + txt_amount.Text + "'," + cmb_currency.SelectedValue.ToString() + ",'" + txt_totalAmount.Text + "'," + cmb_currency2.SelectedValue.ToString() + ",'" + dtp_date.Value.Date.ToString("M/d/yyyy") + "','" + txt_notes.Text + "'," + clsSettings.userID + ",'" + DateTime.Now.ToString() + "',0)");
					if (Convert.ToInt32(result) <= 0)
					{
						MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "بيع نقدا\u064b", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
				else
				{
					MessageBox.Show("يجب تعبئة كافة الحقول", "عملية البيع ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch
			{
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			dtsd2 = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd2.Rows.Count > 0)
			{
				MessageBox.Show(" لايمكن اتمام عملية التعديل بسبب قيود اقفال العمليات  ", " عملية بيع", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (DateTime.Now.Date.ToString("M/d/yyyy") != dtp_date.Value.Date.ToString("M/d/yyyy"))
			{
				if (MessageBox.Show("انت على وشك الاضافة بتاريخ مختلف \n هل تريد المتابعة ؟", "عملية بيع", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					if (cmb_currency.SelectedValue.ToString() == cmb_currency2.SelectedValue.ToString())
					{
						MessageBox.Show("لايمكن ان تتساوى العملة وعملة القيمة", "عملية البيع ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					add_new();
					s = cmb_show.SelectedValue.ToString();
					refresh();
					x = 0;
				}
			}
			else if (cmb_currency.SelectedValue.ToString() == cmb_currency2.SelectedValue.ToString())
			{
				MessageBox.Show("لايمكن ان تتساوى العملة وعملة القيمة", "عملية البيع ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				add_new();
				s = cmb_show.SelectedValue.ToString();
				refresh();
				x = 0;
			}
		}

		private void txt_price_TextChanged(object sender, EventArgs e)
		{
			if (txt_amount.Text != "" && txt_price.Text != "")
			{
				try
				{
					amount = Convert.ToDouble(txt_amount.Text);
					price = Convert.ToDouble(txt_price.Text);
					txt_totalAmount.Text = (amount * price).ToString();
				}
				catch
				{
				}
			}
		}

		public DataTable gets()
		{
			try
			{
				string query = " SELECT * from vewSellCurrenciesCash where ID=" + txt_number.Text;
				dtsd = new DataTable();
				dtsd = Requests.getData(query);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return dtsd;
		}

		public void refresh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				if (s == "null")
				{
					dgv_currency.DataSource = Requests.getData("select * from vewSellCurrenciesCash");
					dgv_currency.Columns[0].Visible = false;
				}
				else
				{
					dgv_currency.DataSource = Requests.getData("select * from vewSellCurrenciesCash where التاريخ='" + dtp2.Value.Date.ToString("M/d/yyyy") + "'");
					dgv_currency.Columns[0].Visible = false;
				}
				txt_amount.Text = "";
				txt_price.Text = "";
				txt_notes.Text = "";
				txt_totalAmount.Text = "";
				s = cmb_show.SelectedValue.ToString();
				dgv_currency.ClearSelection();
				button4.Enabled = false;
				if (dgv_currency.Rows.Count > 1)
				{
					btn_PrintAll.Enabled = true;
				}
				else
				{
					btn_PrintAll.Enabled = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			s = "not";
			refresh();
		}

		private void dgv_currency_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
				if (cellCount > 0 && dgv_currency.CurrentRow.Index != dgv_currency.Rows.Count - 1)
				{
					if (cellCount > 0)
					{
						button4.Enabled = true;
						if (cellCount == 1)
						{
							btn_PrentDoc.Enabled = true;
						}
						else
						{
							btn_PrentDoc.Enabled = false;
						}
					}
					else
					{
						button4.Enabled = false;
						btn_PrentDoc.Enabled = false;
					}
					x++;
					process_id = Convert.ToDouble(dgv_currency.CurrentRow.Cells[0].Value.ToString());
					txt_number.Text = process_id.ToString();
					txt_amount.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
					cmb_currency.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
					cmb_accounts.Text = dgv_currency.CurrentRow.Cells[1].Value.ToString();
					txt_totalAmount.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
					cmb_currency2.Text = dgv_currency.CurrentRow.Cells[5].Value.ToString();
					dtp_date.Value = events.DetectDateTimeFormat(dgv_currency.CurrentRow.Cells[8].Value, culturez);
					txt_notes.Text = dgv_currency.CurrentRow.Cells[9].Value.ToString();
					txt_price.Text = dgv_currency.CurrentRow.Cells[6].Value.ToString();
					btn_delete.Enabled = true;
					btn_update.Enabled = true;
				}
				else
				{
					btn_delete.Enabled = false;
					btn_update.Enabled = false;
					btn_PrentDoc.Enabled = false;
					button4.Enabled = false;
					process_id = 0.0;
					txt_number.Text = "";
					txt_amount.Text = "";
					cmb_currency.Text = "";
					cmb_accounts.Text = "";
					txt_totalAmount.Text = "";
					cmb_currency2.Text = "";
					txt_notes.Text = "";
					txt_price.Text = "";
				}
			}
			catch
			{
			}
		}

		public void edit()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				DialogResult dialogResult = MessageBox.Show("سيتم تعديل البيانات السابقة  \n هل انت متأكد؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (txt_number.Text != null)
				{
					if (dialogResult == DialogResult.Yes)
					{
						if (txt_amount.Text != "" && txt_price.Text != "" && txt_totalAmount.Text != "" && cmb_accounts.Text != "" && cmb_currency.Text != "")
						{
							result = Program.dal.ExecuteCommandCustom("update tblSellCurrenciesCash set CashCustomerName='" + cmb_accounts.Text + "',SourceAmount='" + txt_amount.Text + "' ,SourceCurrencyID=" + cmb_currency.SelectedValue.ToString() + " ,TargetAmount='" + txt_totalAmount.Text + "' ,TargetCurrencyID=" + cmb_currency2.SelectedValue.ToString() + " ,TheDate='" + dtp_date.Value.Date.ToString("M/d/yyyy") + "' ,Notes='" + txt_notes.Text + "' , EnterTime='" + DateTime.Now.ToString() + "' where id=" + process_id);
							getColumnsName();
							rowIndex = dgv_currency.CurrentRow.Index;
						}
						if (Convert.ToInt32(result) > 0)
						{
							getNewValue();
							Program.dal.insertAll_intoHistory(rowsIndex, "تعديل", "بيع عملة نقدا\u064b", colName, cellsValue, cellsNewValues, DateTime.Now.ToString("M/d/yyyy", culturez), clsSettings.userID.ToString(), DateTime.Now.ToString());
							MessageBox.Show("تمت العملية بنجــــــاح", "تعديل عملية بيع", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							process_id = 0.0;
							txt_number.Text = "";
							txt_amount.Text = "";
							cmb_currency.Text = "";
							cmb_accounts.Text = "";
							txt_totalAmount.Text = "";
							cmb_currency2.Text = "";
							txt_notes.Text = "";
							txt_price.Text = "";
						}
						else
						{
							MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "تعديل عملية بيع", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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
			colName = dgv_currency.Columns[1].HeaderText.ToString();
			cellsValue = dgv_currency.CurrentRow.Cells[1].Value.ToString();
			cellsNewValues = "";
			for (int i = 2; i < dgv_currency.Columns.Count; i++)
			{
				colName = colName + "," + dgv_currency.Columns[i].HeaderText.ToString();
				cellsValue = cellsValue + "," + dgv_currency.CurrentRow.Cells[i].Value;
			}
		}

		public void del()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].Cells[0].Value.ToString().Equals(txt_number.Text))
					{
						dgv_currency.Rows.Remove(dgv_currency.Rows[i]);
						process_id = 0.0;
						txt_number.Text = "";
						txt_amount.Text = "";
						cmb_currency.Text = "";
						cmb_accounts.Text = "";
						txt_totalAmount.Text = "";
						cmb_currency2.Text = "";
						txt_notes.Text = "";
						txt_price.Text = "";
					}
				}
				dgv_currency.Refresh();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void getNewValue()
		{
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].Cells[0].Value.ToString().Equals(txt_number.Text))
					{
						dtsd = new DataTable();
						dtsd = gets();
						rowsIndex = dgv_currency.Rows[i].Cells[0].Value.ToString();
						cellsNewValues = dgv_currency.Rows[i].Cells[1].Value.ToString();
						for (int j = 2; j < dgv_currency.Columns.Count; j++)
						{
							dgv_currency.Rows[i].Cells[j].Value = dtsd.Rows[0][j];
							cellsNewValues = cellsNewValues + "," + dtsd.Rows[0][j];
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btn_delete_Click(object sender, EventArgs e)
		{
			if (dgv_currency.GetCellCount(DataGridViewElementStates.Selected) <= 0 || dgv_currency.CurrentRow.Index == dgv_currency.Rows.Count - 1)
			{
				return;
			}
			try
			{
				dtsd = new DataTable();
				dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + events.DetectDateTimeFormat(dgv_currency.CurrentRow.Cells[8].Value, culturez).ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
				if (dtsd.Rows.Count <= 0)
				{
					if (MessageBox.Show("سيتم حذف البيانات نهائيا\u064b \n هل انت متأكد؟", "حذف عملية البيع", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes && process_id != 0.0)
					{
						result = Program.dal.ExecuteCommandCustom("delete from tblSellCurrenciesCash where id=" + process_id);
						getColumnsName();
						Program.dal.insertAll_intoHistory(dgv_currency.CurrentRow.Cells[0].Value.ToString(), "حذف", "بيع عملة نقدا\u064b", colName, cellsValue, cellsNewValues, DateTime.Now.ToString("M/d/yyyy", culturez), clsSettings.userID.ToString(), DateTime.Now.ToString());
						if (result != "-1" && result != "0")
						{
							del();
							MessageBox.Show("تمت العملية بنجاح", " عملية الحذف", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						else
						{
							MessageBox.Show("خطأ في القيود المفروضة ...\n تاكد من المدخلات وحاول مجددا\u064b", "بيع عملة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
				}
				else
				{
					MessageBox.Show(" لايمكن الحذف بسبب قيود اقفال العمليات  ", "حذف عملية بيع", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void tooltipShow(object text)
		{
			TextBox textBox = (TextBox)text;
			try
			{
				if (textBox.Text != "")
				{
					ToWord toWord = new ToWord(Convert.ToDecimal(textBox.Text), Program.dal.Currencys(cmb_currency.Text));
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
			try
			{
				if (!txt_amount.Text.Equals("") && txt_amount.BackColor == Color.LightGreen)
				{
					tooltipShow(txt_amount);
				}
				else
				{
					ballon.CloseBalloon();
				}
				if (txt_amount.Text != "" && txt_price.Text != "")
				{
					amount = Convert.ToDouble(txt_amount.Text);
					price = Convert.ToDouble(txt_price.Text);
					txt_totalAmount.Text = (amount * price).ToString();
				}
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
		}

		private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					if (dt.Rows[i][0].ToString() == cmb_currency.SelectedValue.ToString())
					{
						txt_price.Text = dt.Rows[i][3].ToString();
					}
				}
			}
			catch
			{
			}
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
			if (dgv_currency.GetCellCount(DataGridViewElementStates.Selected) <= 0 || dgv_currency.CurrentRow.Index == dgv_currency.Rows.Count - 1)
			{
				return;
			}
			dtsd = new DataTable();
			dtsd2 = new DataTable();
			dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dgv_currency.CurrentRow.Cells[8].Value?.ToString() + "' ORDER BY tblLockProsesses. id DESC");
			dtsd2 = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd.Rows.Count <= 0 && dtsd2.Rows.Count <= 0)
			{
				if (events.DetectDateTimeFormat(dgv_currency.CurrentRow.Cells[8].Value, culturez).ToString("M/d/yyyy") != dtp_date.Value.ToString("M/d/yyyy"))
				{
					if (MessageBox.Show("انت على وشك الاضافة بتاريخ مختلف \n هل تريد المتابعة ؟", "تعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						if (cmb_currency.SelectedValue.ToString() == cmb_currency2.SelectedValue.ToString())
						{
							MessageBox.Show("لايمكن ان تتساوى العملة وعملة القيمة", "عملية البيع ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							edit();
						}
					}
				}
				else if (cmb_currency.SelectedValue.ToString() == cmb_currency2.SelectedValue.ToString())
				{
					MessageBox.Show("لايمكن ان تتساوى العملة وعملة القيمة", "عملية البيع ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					edit();
				}
			}
			else
			{
				MessageBox.Show(" لايمكن اتمام عملية التعديل بسبب قيود اقفال العمليات  ", "تعديل عملية بيع", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void text_leav(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
			ballon.CloseBalloon();
		}

		private void txt_price_Enter(object sender, EventArgs e)
		{
			txt_amount_Enter(sender, e);
			try
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					if (dt.Rows[i][0].ToString() == cmb_currency.SelectedValue.ToString())
					{
						txt_price.Text = dt.Rows[i][3].ToString();
					}
				}
				txt_price.SelectAll();
			}
			catch
			{
			}
		}

		private void cmb_show_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmb_show_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			try
			{
				s = cmb_show.SelectedValue.ToString();
			}
			catch
			{
			}
		}

		private void frm_Sell_currenciesCash_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void cmb_accounts_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmb_accounts_Enter(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			comboBox.BackColor = Color.LightGreen;
		}

		private void cmb_currency_Leave(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.White;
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

		private void panel1_MouseEnter(object sender, EventArgs e)
		{
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
			if (x <= 0)
			{
				return;
			}
			try
			{
				int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
				if (cellCount > 0)
				{
					button4.Enabled = true;
					if (cellCount == 1)
					{
						btn_PrentDoc.Enabled = true;
					}
					else
					{
						btn_PrentDoc.Enabled = false;
					}
				}
				else
				{
					button4.Enabled = false;
					btn_PrentDoc.Enabled = false;
				}
				txt_amount.Text = dgv_currency.CurrentRow.Cells[2].Value.ToString();
				cmb_currency.Text = dgv_currency.CurrentRow.Cells[3].Value.ToString();
				cmb_accounts.Text = dgv_currency.CurrentRow.Cells[1].Value.ToString();
				txt_totalAmount.Text = dgv_currency.CurrentRow.Cells[4].Value.ToString();
				cmb_currency2.Text = dgv_currency.CurrentRow.Cells[5].Value.ToString();
				dtp_date.Value = events.DetectDateTimeFormat(dgv_currency.CurrentRow.Cells[8].Value, culturez);
				txt_notes.Text = dgv_currency.CurrentRow.Cells[9].Value.ToString();
				txt_price.Text = dgv_currency.CurrentRow.Cells[6].Value.ToString();
				process_id = Convert.ToDouble(dgv_currency.CurrentRow.Cells[0].Value.ToString());
				txt_number.Text = process_id.ToString();
				rowIndex = dgv_currency.CurrentRow.Index;
				btn_delete.Enabled = true;
				btn_update.Enabled = true;
			}
			catch
			{
			}
		}

		private void frm_Sell_currenciesCash_Shown(object sender, EventArgs e)
		{
			dgv_currency.ClearSelection();
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
		}

		public void printSelected(int type)
		{
			try
			{
				int cellCount = dgv_currency.GetCellCount(DataGridViewElementStates.Selected);
				ListBox listBox = new ListBox();
				int num = 0;
				int num3;
				if (cellCount > 0 && type > 0)
				{
					for (int num2 = cellCount - 1; num2 >= 0; num2--)
					{
						for (int i = 0; i < listBox.Items.Count; i++)
						{
							if (listBox.Items[i].Equals(dgv_currency.SelectedCells[num2].RowIndex.ToString()))
							{
								num++;
							}
						}
						if (num > 0)
						{
							num = 0;
						}
						else
						{
							listBox.Items.Add(dgv_currency.SelectedCells[num2].RowIndex.ToString());
						}
					}
					num3 = listBox.Items.Count;
				}
				else
				{
					num3 = dgv_currency.Rows.Count - 1;
				}
				List<Cls_AllBuySellReport> list = new List<Cls_AllBuySellReport>();
				list.Clear();
				for (int j = 0; j < num3; j++)
				{
					num = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					Cls_AllBuySellReport item = new Cls_AllBuySellReport
					{
						number = dgv_currency.Rows[num].Cells[0].Value.ToString(),
						amount = dgv_currency.Rows[num].Cells[2].Value.ToString(),
						currency = dgv_currency.Rows[num].Cells[3].Value.ToString(),
						accountname = dgv_currency.Rows[num].Cells[1].Value.ToString(),
						accountname2 = dgv_currency.Rows[num].Cells[1].Value.ToString(),
						mcamount = dgv_currency.Rows[num].Cells[4].Value.ToString(),
						currency2 = dgv_currency.Rows[num].Cells[5].Value.ToString(),
						notes = dgv_currency.Rows[num].Cells[9].Value.ToString(),
						price = dgv_currency.Rows[num].Cells[6].Value.ToString(),
						date = dgv_currency.Rows[num].Cells[8].Value.ToString(),
						username = dgv_currency.Rows[num].Cells[10].Value.ToString(),
						time = dgv_currency.Rows[num].Cells[11].Value.ToString(),
						type = " تقرير البيع نقدا\u064b",
						ExchangeNameA = Program.dal.ExchangeNameA,
						ExchangeNameE = Program.dal.ExchangeNameE,
						AddressA = Program.dal.AddressA,
						AddressE = Program.dal.AddressE,
						Tell = Program.dal.Tell
					};
					list.Add(item);
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".AllBuySellReport.rdlc";
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void button4_Click_1(object sender, EventArgs e)
		{
			printSelected(1);
		}

		public int get_select()
		{
			int num = 0;
			try
			{
				string query = "SELECT dbo.tblBuyCurrencies.ID, dbo.tblBuyCurrencies.TheNumber AS الرقم,dbo.tblBuyCurrencies.SourceAmount AS المبلغ,                dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ], FLOOR(dbo.tblBuyCurrencies.TargetAmount) AS القيمة, tblCurrencies_1.CurrencyName AS [عملة القيمة], dbo.tblBuyCurrencies.TheDate AS التاريخ, dbo.tblBuyCurrencies.Notes AS ملاحظات,                       dbo.tblBuyCurrencies.CashCustomerName AS [اسم زبون النقد], dbo.tblBuyCurrencies.price AS السعر, dbo.tblUsers.UserName AS المستخدم, dbo.tblBuyCurrencies.Prints AS الطبعات, dbo.tblBuyCurrencies.EnterTime AS [وقت الإدخال], dbo.tblBuyCurrencies.Purpose AS الغرض, dbo.tblBuyCurrencies.Source AS المصدر ,dbo.tblBuyCurrencies.entryid AS [رقم السند]  FROM         dbo.tblBuyCurrencies INNER JOIN                       dbo.tblAccounts ON dbo.tblBuyCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN                                 dbo.tblCurrencies ON dbo.tblBuyCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblBuyCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN\r\ndbo.tblUsers ON dbo.tblBuyCurrencies.UserID = dbo.tblUsers.ID where tblBuyCurrencies.ID";
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData(query);
				num = dataTable.Rows.Count;
				dgv_currency.DataSource = dataTable;
				txt_amount.Text = "";
				txt_price.Text = "";
				txt_number.Text = "";
				txt_notes.Text = "";
				txt_totalAmount.Text = "";
				dgv_currency.Columns[0].Visible = false;
				dgv_currency.ClearSelection();
				dgv_currency.Rows[0].Selected = true;
				button4.Enabled = false;
				if (dgv_currency.Rows.Count > 1)
				{
					btn_PrintAll.Enabled = true;
				}
				else
				{
					btn_PrintAll.Enabled = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			btn_delete.Enabled = false;
			btn_update.Enabled = false;
			dataAcess.Presentation.NativeInputState.Focus(txt_amount);
			return num;
		}

		private void frm_Sell_currenciesCash_Activated(object sender, EventArgs e)
		{
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.txt_amount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_currency2 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txt_number = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_accounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.comboItem1 = new DevComponents.Editors.ComboItem();
			this.txt_price = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.btn_add = new System.Windows.Forms.Button();
			this.cmb_show = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btn_update = new System.Windows.Forms.Button();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.button5 = new System.Windows.Forms.Button();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.btn_delete = new System.Windows.Forms.Button();
			this.btn_PrentDoc = new System.Windows.Forms.Button();
			this.txt_totalAmount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.btn_PrintAll = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.dtp2 = new System.Windows.Forms.DateTimePicker();
			this.button1 = new System.Windows.Forms.Button();
			this.dtp_date = new System.Windows.Forms.DateTimePicker();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.label14 = new System.Windows.Forms.Label();
			this.label15 = new System.Windows.Forms.Label();
			this.label16 = new System.Windows.Forms.Label();
			this.label17 = new System.Windows.Forms.Label();
			this.label18 = new System.Windows.Forms.Label();
			this.button10 = new System.Windows.Forms.Button();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox1.SuspendLayout();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowBalloonOnFocus = true;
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
			this.dgv_currency.Location = new System.Drawing.Point(4, 395);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_currency.Size = new System.Drawing.Size(1723, 230);
			this.dgv_currency.TabIndex = 212;
			this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellClick);
			this.dgv_currency.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_currency_CellContentClick);
			this.dgv_currency.SelectionChanged += new System.EventHandler(dgv_currency_SelectionChanged);
			this.txt_amount.BackColor = System.Drawing.Color.White;
			this.txt_amount.Border.Class = "RibbonGalleryContainer";
			this.txt_amount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_amount.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_amount.FocusHighlightEnabled = true;
			this.txt_amount.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_amount.Location = new System.Drawing.Point(241, 30);
			this.txt_amount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_amount.Multiline = true;
			this.txt_amount.Name = "txt_amount";
			this.txt_amount.PreventEnterBeep = true;
			this.txt_amount.Size = new System.Drawing.Size(184, 31);
			this.txt_amount.TabIndex = 0;
			this.txt_amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_amount.TextChanged += new System.EventHandler(txt_amount_TextChanged);
			this.txt_amount.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_amount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_amount.Leave += new System.EventHandler(text_leav);
			this.cmb_currency2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_currency2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_currency2.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_currency2.DisplayMember = "Text";
			this.cmb_currency2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_currency2.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency2.FocusHighlightEnabled = true;
			this.cmb_currency2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_currency2.FormattingEnabled = true;
			this.cmb_currency2.ItemHeight = 22;
			this.cmb_currency2.Location = new System.Drawing.Point(20, 73);
			this.cmb_currency2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_currency2.Name = "cmb_currency2";
			this.cmb_currency2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_currency2.Size = new System.Drawing.Size(126, 28);
			this.cmb_currency2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency2.TabIndex = 4;
			this.cmb_currency2.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_currency2.Leave += new System.EventHandler(cmb_currency_Leave);
			this.txt_number.Border.Class = "TextBoxBorder";
			this.txt_number.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_number.Location = new System.Drawing.Point(10, 75);
			this.txt_number.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_number.Multiline = true;
			this.txt_number.Name = "txt_number";
			this.txt_number.PreventEnterBeep = true;
			this.txt_number.Size = new System.Drawing.Size(147, 31);
			this.txt_number.TabIndex = 27;
			this.txt_number.TabStop = false;
			this.txt_number.Visible = false;
			this.cmb_accounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_accounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_accounts.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_accounts.DisplayMember = "Text";
			this.cmb_accounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_accounts.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_accounts.FocusHighlightEnabled = true;
			this.cmb_accounts.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_accounts.FormattingEnabled = true;
			this.cmb_accounts.ItemHeight = 22;
			this.cmb_accounts.Items.AddRange(new object[1] { this.comboItem1 });
			this.cmb_accounts.Location = new System.Drawing.Point(174, 30);
			this.cmb_accounts.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_accounts.Name = "cmb_accounts";
			this.cmb_accounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_accounts.Size = new System.Drawing.Size(276, 28);
			this.cmb_accounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_accounts.TabIndex = 5;
			this.cmb_accounts.SelectedIndexChanged += new System.EventHandler(cmb_accounts_SelectedIndexChanged);
			this.cmb_accounts.TextChanged += new System.EventHandler(cmb_accounts_TextChanged);
			this.cmb_accounts.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_accounts.Leave += new System.EventHandler(cmb_currency_Leave);
			this.comboItem1.Text = "زبـــــون نقــــدي";
			this.txt_price.Border.Class = "TextBoxBorder";
			this.txt_price.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_price.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_price.FocusHighlightEnabled = true;
			this.txt_price.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_price.Location = new System.Drawing.Point(243, 70);
			this.txt_price.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_price.Multiline = true;
			this.txt_price.Name = "txt_price";
			this.txt_price.PreventEnterBeep = true;
			this.txt_price.Size = new System.Drawing.Size(182, 31);
			this.txt_price.TabIndex = 2;
			this.txt_price.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_price.TextChanged += new System.EventHandler(txt_price_TextChanged);
			this.txt_price.Enter += new System.EventHandler(txt_price_Enter);
			this.txt_price.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_price.Leave += new System.EventHandler(text_leav);
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(1003, 21);
			this.btn_add.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(122, 46);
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
			this.cmb_show.Location = new System.Drawing.Point(912, 82);
			this.cmb_show.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_show.Name = "cmb_show";
			this.cmb_show.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_show.Size = new System.Drawing.Size(213, 28);
			this.cmb_show.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_show.TabIndex = 122;
			this.cmb_show.SelectedIndexChanged += new System.EventHandler(cmb_show_SelectedIndexChanged);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(870, 21);
			this.btn_update.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(129, 46);
			this.btn_update.TabIndex = 25;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.cmb_currency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_currency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_currency.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_currency.DisplayMember = "Text";
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency.FocusHighlightEnabled = true;
			this.cmb_currency.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 22;
			this.cmb_currency.Location = new System.Drawing.Point(20, 31);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_currency.Size = new System.Drawing.Size(126, 28);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 1;
			this.cmb_currency.SelectedIndexChanged += new System.EventHandler(cmb_currency_SelectedIndexChanged);
			this.cmb_currency.Enter += new System.EventHandler(cmb_accounts_Enter);
			this.cmb_currency.Leave += new System.EventHandler(cmb_currency_Leave);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(7, 21);
			this.button5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(130, 46);
			this.button5.TabIndex = 553;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.txt_notes.Border.Class = "TextBoxBorder";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_notes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_notes.FocusHighlightEnabled = true;
			this.txt_notes.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_notes.Location = new System.Drawing.Point(10, 72);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_notes.Multiline = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			this.txt_notes.Size = new System.Drawing.Size(440, 83);
			this.txt_notes.TabIndex = 6;
			this.txt_notes.Enter += new System.EventHandler(txt_amount_Enter);
			this.txt_notes.Leave += new System.EventHandler(text_leav);
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(733, 21);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(133, 46);
			this.btn_delete.TabIndex = 44;
			this.btn_delete.Text = "حـــــــــذف";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.btn_PrentDoc.Enabled = false;
			this.btn_PrentDoc.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_PrentDoc.Image = Station_System.Properties.Resources.Print1;
			this.btn_PrentDoc.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_PrentDoc.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_PrentDoc.Location = new System.Drawing.Point(575, 21);
			this.btn_PrentDoc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_PrentDoc.Name = "btn_PrentDoc";
			this.btn_PrentDoc.Size = new System.Drawing.Size(154, 46);
			this.btn_PrentDoc.TabIndex = 99;
			this.btn_PrentDoc.Text = "طباعة السند";
			this.btn_PrentDoc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_PrentDoc.UseVisualStyleBackColor = true;
			this.btn_PrentDoc.Click += new System.EventHandler(button4_Click);
			this.txt_totalAmount.Border.Class = "TextBoxBorder";
			this.txt_totalAmount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_totalAmount.Enabled = false;
			this.txt_totalAmount.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_totalAmount.FocusHighlightEnabled = true;
			this.txt_totalAmount.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_totalAmount.Location = new System.Drawing.Point(20, 112);
			this.txt_totalAmount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_totalAmount.Multiline = true;
			this.txt_totalAmount.Name = "txt_totalAmount";
			this.txt_totalAmount.PreventEnterBeep = true;
			this.txt_totalAmount.Size = new System.Drawing.Size(405, 31);
			this.txt_totalAmount.TabIndex = 3;
			this.txt_totalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_totalAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_totalAmount.Leave += new System.EventHandler(text_leav);
			this.btn_PrintAll.Enabled = false;
			this.btn_PrintAll.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_PrintAll.Image = Station_System.Properties.Resources.Print1;
			this.btn_PrintAll.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_PrintAll.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_PrintAll.Location = new System.Drawing.Point(414, 21);
			this.btn_PrintAll.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_PrintAll.Name = "btn_PrintAll";
			this.btn_PrintAll.Size = new System.Drawing.Size(157, 46);
			this.btn_PrintAll.TabIndex = 77;
			this.btn_PrintAll.Text = "طباعة الكل";
			this.btn_PrintAll.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_PrintAll.UseVisualStyleBackColor = true;
			this.btn_PrintAll.Click += new System.EventHandler(button3_Click);
			this.button4.Enabled = false;
			this.button4.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button4.Image = Station_System.Properties.Resources.Print1;
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(263, 21);
			this.button4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(147, 46);
			this.button4.TabIndex = 88;
			this.button4.Text = "طباعة المحدد";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click_1);
			this.dtp2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.dtp2.Location = new System.Drawing.Point(735, 82);
			this.dtp2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dtp2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp2.Name = "dtp2";
			this.dtp2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp2.Size = new System.Drawing.Size(169, 27);
			this.dtp2.TabIndex = 99;
			this.dtp2.ValueChanged += new System.EventHandler(dtp2_ValueChanged);
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Sync1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(575, 70);
			this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(153, 46);
			this.button1.TabIndex = 55;
			this.button1.Text = "تحديث";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.dtp_date.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp_date.Location = new System.Drawing.Point(10, 30);
			this.dtp_date.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dtp_date.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_date.Name = "dtp_date";
			this.dtp_date.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_date.Size = new System.Drawing.Size(156, 27);
			this.dtp_date.TabIndex = 7;
			this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox1.Controls.Add(this.panelEx2);
			this.groupBox1.Controls.Add(this.groupBox4);
			this.groupBox1.Controls.Add(this.groupBox3);
			this.groupBox1.Controls.Add(this.groupBox2);
			this.groupBox1.Location = new System.Drawing.Point(279, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(1174, 384);
			this.groupBox1.TabIndex = 260;
			this.groupBox1.TabStop = false;
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(3, 23);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(1168, 40);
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
			this.panelEx2.Text = "بيـــــــــع العملات النقدية";
			this.groupBox4.Controls.Add(this.txt_number);
			this.groupBox4.Controls.Add(this.dtp2);
			this.groupBox4.Controls.Add(this.button4);
			this.groupBox4.Controls.Add(this.button1);
			this.groupBox4.Controls.Add(this.btn_PrintAll);
			this.groupBox4.Controls.Add(this.button10);
			this.groupBox4.Controls.Add(this.btn_PrentDoc);
			this.groupBox4.Controls.Add(this.button5);
			this.groupBox4.Controls.Add(this.cmb_show);
			this.groupBox4.Controls.Add(this.btn_delete);
			this.groupBox4.Controls.Add(this.btn_update);
			this.groupBox4.Controls.Add(this.btn_add);
			this.groupBox4.Location = new System.Drawing.Point(26, 252);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Size = new System.Drawing.Size(1133, 120);
			this.groupBox4.TabIndex = 214;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.dtp_date);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Controls.Add(this.cmb_accounts);
			this.groupBox3.Controls.Add(this.label8);
			this.groupBox3.Controls.Add(this.txt_notes);
			this.groupBox3.Location = new System.Drawing.Point(26, 83);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(579, 163);
			this.groupBox3.TabIndex = 213;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "بيانات البيع";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label1.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(453, 32);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(100, 19);
			this.label1.TabIndex = 205;
			this.label1.Text = "اسم الحساب";
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label8.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label8.Location = new System.Drawing.Point(453, 72);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(99, 19);
			this.label8.TabIndex = 208;
			this.label8.Text = "الملاحظـــــات";
			this.groupBox2.Controls.Add(this.label14);
			this.groupBox2.Controls.Add(this.label15);
			this.groupBox2.Controls.Add(this.label16);
			this.groupBox2.Controls.Add(this.cmb_currency2);
			this.groupBox2.Controls.Add(this.txt_amount);
			this.groupBox2.Controls.Add(this.label17);
			this.groupBox2.Controls.Add(this.label18);
			this.groupBox2.Controls.Add(this.cmb_currency);
			this.groupBox2.Controls.Add(this.txt_price);
			this.groupBox2.Controls.Add(this.txt_totalAmount);
			this.groupBox2.Location = new System.Drawing.Point(628, 82);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(530, 163);
			this.groupBox2.TabIndex = 212;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "بيانات المبلغ";
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label14.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label14.Location = new System.Drawing.Point(150, 35);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(51, 19);
			this.label14.TabIndex = 201;
			this.label14.Text = "العملة";
			this.label15.AutoSize = true;
			this.label15.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label15.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label15.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label15.Location = new System.Drawing.Point(428, 34);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(49, 19);
			this.label15.TabIndex = 200;
			this.label15.Text = "المبلغ";
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label16.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label16.Location = new System.Drawing.Point(428, 74);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(94, 19);
			this.label16.TabIndex = 202;
			this.label16.Text = "سعر التحويل";
			this.label17.AutoSize = true;
			this.label17.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label17.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label17.Location = new System.Drawing.Point(150, 76);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(90, 19);
			this.label17.TabIndex = 204;
			this.label17.Text = "عملة القيمة";
			this.label18.AutoSize = true;
			this.label18.Font = new System.Drawing.Font("Tahoma", 8f);
			this.label18.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			this.label18.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label18.Location = new System.Drawing.Point(427, 116);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(63, 19);
			this.label18.TabIndex = 203;
			this.label18.Text = "القيمـــة";
			this.button10.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button10.Image = Station_System.Properties.Resources.Zoom;
			this.button10.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button10.Location = new System.Drawing.Point(141, 21);
			this.button10.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button10.Name = "button10";
			this.button10.Size = new System.Drawing.Size(118, 45);
			this.button10.TabIndex = 66;
			this.button10.Text = "بحــــث";
			this.button10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button10.UseVisualStyleBackColor = true;
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1731, 630);
			this.tableLayoutPanel1.TabIndex = 261;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(1731, 630);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			base.Name = "frm_Sell_currenciesCash";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "بيع العملات النقدية";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.Activated += new System.EventHandler(frm_Sell_currenciesCash_Activated);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_Sell_currenciesCash_FormClosing);
			base.Load += new System.EventHandler(frm_Sell_currenciesCash_Load);
			base.Shown += new System.EventHandler(frm_Sell_currenciesCash_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.groupBox1.ResumeLayout(false);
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
