using System;
using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using DevComponents.Editors;
using Microsoft.Reporting.WinForms;
using dataAcess.Properties;
using dataAcess.Reports;
using dataAcess.classes;
using dataAcess.models;

namespace dataAcess.forms
{
	public class frmFirstAmounts : BaseForm
	{
		private System.DateTime? loadedTransactionDate;

		public override bool OpenStatementDocument(dataAcess.Presentation.StatementDocument document)
		{
			if (document.Date.HasValue) dtp_show.Value = document.Date.Value;
			chkDepit.Checked = true;
			savedEntries.SetDisplayFilter(dtp_show.Value, dtp_show.Enabled, chkDepit.Checked);
			getAllBills();
			int index = dataAcess.Presentation.StatementDocuments.Find(dtAllBills, "id", document.EntryId);
			if (index < 0) return false;
			getCurrentBill(index + 1);
			return txtBillNumber.Text == document.EntryId.ToString(System.Globalization.CultureInfo.InvariantCulture);
		}

		private DataTable dtAllAccounts = new DataTable();

		private DataTable dtCurrencies = new DataTable();

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private string processID = "0";

		private string allQuery = "";

		private int rowIndex = -1;

		private DataTable dtBillRows = new DataTable();

		private bool pumpIsCleck;

		private cls_checkNumbers cls_events = new cls_checkNumbers();

		private double payAmount;

		private DataTable dtAllBills = new DataTable();

		private string BuyEntryID = "0";

		private string billEntryID = "0";

		private int billsCount;

		private int currentBill = -1;

		private string currentBillID = "0";

		private DataTable dtxx = new DataTable();

		private ReportDataSource rs = new ReportDataSource();

		private IContainer components;

		private OpenFileDialog openFileDialog1;

		private ImageList imageList1;

		private DataGridViewX dgvPumps;

		private TableLayoutPanel tableLayoutPanel1;

		private TextBox txtAmount;

		private DateTimePicker dtp_show;

		private PanelEx panelEx2;

		private ComboBoxEx cmbShow;

		private ComboItem comboItem3;

		private ComboItem comboItem4;

		private ButtonX btnRemoveAll;

		private Label label16;

		private TextBox txtBillNumber;

		private DateTimePicker dtp;

		private Label label17;

		private Label label18;

		private ComboBoxEx cmbCurrencies;

		private Label label13;

		private TextBox txtExchangePrice;

		private Label label10;

		private TextBox txtValue;

		private Label label19;

		private ComboBoxEx cmbType;

		private Label label12;

		private Label lblAccount;

		private ComboBoxEx txtAccount;

		private TextBox txtAllNote;

		private Label label20;

		private ButtonX btnClose;

		private ButtonX btnDelete;

		private ButtonX buttonX1;

		private ButtonX btnAdd;

		private ButtonX btnEdit;

		private Label label6;

		private ComboBoxEx cmbSend;

		private TableLayoutPanel tableLayoutPanel3;

		private ButtonX buttonX4;

		private ButtonX buttonX10;

		private Label lblPage;

		private ButtonX buttonX11;

		private ButtonX buttonX12;

		private ButtonX buttonX13;

		private RadioButton chkNotDepit;

		private RadioButton chkDepit;

		private ButtonX btnSend;

		private ButtonX btnUnSend;

		private ButtonX btnPrint;

		private Label label1;

		private TextBox txtnotes;

		public frmFirstAmounts()
		{
			InitializeComponent();
			Presentation.AccountDirectoryUpdates.WatchResults(this, names => Presentation.AccountDirectoryUpdates.RefreshNames(dtBillRows, names));
			layoutSettings.checkTableLay(this);
			events.addFocus(txtAllNote);
			events.addFocus(txtAmount);
			events.addFocus(cmbCurrencies);
			events.addFocus(cmbType, autoComplate: false);
			events.addFocus(txtExchangePrice, autoComplate: false);
			events.addFocus(txtnotes, autoComplate: false);
			events.addFocus(txtAccount);
			InitializeForOpening(InitializeOpeningData);
		}

		private void InitializeOpeningData()
		{
			initalData();
			cmbShow.SelectedIndex = 0;
			buttonX1.Enabled = true;
			clearAll();
			currentBill = 0;
			changeCurrency();
		}

		private void initalData()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			dtAllAccounts = ReferenceData.Accounts("accountType='فرعي'", AccountVisibility.Debit, AccountVisibility.Credit);
			dataClass.ComboboxShowType(ref cmbShow, ref dtp_show);
			dtCurrencies = ReferenceData.Read(ReferenceKind.Currencies, "select * from tblCurrencies");
			cmbCurrencies.DataSource = dtCurrencies;
			cmbCurrencies.DisplayMember = "currencyName";
			cmbCurrencies.ValueMember = "id";
			cmbCurrencies.SelectedIndex = 0;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("thevalue");
			dataTable.Columns.Add("theText");
			dataTable.Rows.Add("1", "غير مرحل");
			dataTable.Rows.Add("2", "مرحل");
			cmbSend.DataSource = dataTable;
			cmbSend.DisplayMember = "theText";
			cmbSend.ValueMember = "thevalue";
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("thevalue");
			dataTable2.Columns.Add("theText");
			dataTable2.Rows.Add("1", "من حـ/");
			dataTable2.Rows.Add("2", "الى حـ/");
			cmbType.DataSource = dataTable2;
			cmbType.DisplayMember = "theText";
			cmbType.ValueMember = "thevalue";
			txtAccount.DataSource = myData.cloneDataTable(dtAllAccounts);
			txtAccount.DisplayMember = "accountName";
			txtAccount.ValueMember = "id";
			txtAccount.Text = "";
			txtAccount.SelectedIndex = -1;
			referesh();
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

		private void pumpsClear()
		{
			enabled(val: false);
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void clearAll()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			txtBillNumber.Text = "";
			BuyEntryID = "0";
			txtExchangePrice.Clear();
			txtAmount.Clear();
			txtAllNote.Clear();
			processID = "0";
			dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "BuyEntryID=0");
			hideColumns();
		}


		private void dgvPumpsSelection()
		{
			bool flag;
			if (dgvPumps.Rows.Count > 1 && dgvPumps.CurrentCell.RowIndex < dgvPumps.Rows.Count - 1 && dgvPumps.CurrentCell.RowIndex >= 0 && dgvPumps.Rows[dgvPumps.CurrentCell.RowIndex].Cells[1].FormattedValue != null)
			{
				int index = (rowIndex = dgvPumps.CurrentCell.RowIndex);
				if (dgvPumps.Rows[index].Cells["الحساب"].FormattedValue != null && !dgvPumps.Rows[index].Cells["الحساب"].FormattedValue.ToString().Contains("الاجمالي") && !dgvPumps.Rows[index].Cells["الحساب"].FormattedValue.ToString().Contains("الرصيد"))
				{
					ButtonX buttonX = btnDelete;
					flag = (btnEdit.Enabled = true);
					buttonX.Enabled = flag;
					processID = dgvPumps.Rows[index].Cells[0].FormattedValue.ToString();
					txtAmount.Text = dataTypes.getDouble(dgvPumps.Rows[index].Cells[1].FormattedValue.ToString()).ToString();
					cmbCurrencies.Text = dgvPumps.Rows[index].Cells[2].FormattedValue.ToString();
					cmbType.Text = dgvPumps.Rows[index].Cells[5].FormattedValue.ToString();
					txtAccount.Text = dgvPumps.Rows[index].Cells[6].FormattedValue.ToString();
					txtnotes.Text = dgvPumps.Rows[index].Cells[7].FormattedValue.ToString();
					txtExchangePrice.Text = Math.Abs(dataTypes.getDouble(dgvPumps.Rows[index].Cells["mcAmount"].FormattedValue.ToString()) / dataTypes.getDouble(dgvPumps.Rows[index].Cells[1].FormattedValue.ToString())).ToString();
					clac();
					return;
				}
			}
			using var emptySelectionPins = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			ButtonX buttonX2 = btnDelete;
			flag = (btnEdit.Enabled = false);
			buttonX2.Enabled = flag;
			TextBox textBox = txtAmount;
			string text = (txtnotes.Text = "");
			textBox.Text = text;
			txtAccount.Text = "";
			processID = "0";
			txtAccount.SelectedIndex = -1;
			dataAcess.Presentation.NativeInputState.Focus(txtAmount);
		}

		private void referesh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			pumpsClear();
		}

		private void dgvPumps_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (!pumpIsCleck && e.RowIndex < dgvPumps.Rows.Count - 1)
			{
				pumpIsCleck = true;
				dgvPumpsSelection();
			}
		}

		private void dgvPumps_SelectionChanged(object sender, EventArgs e)
		{
			if (pumpIsCleck)
			{
				dgvPumpsSelection();
				pumpIsCleck = true;
			}
		}

		private void btnPumpEdit_Click(object sender, EventArgs e)
		{
		}

		private void btnPumpDelete_Click(object sender, EventArgs e)
		{
			if (rowIndex < 0 || rowIndex >= dgvPumps.Rows.Count)
			{
				msg.errorMsg("يجب تحديد سجل لحذفه");
			}
			else if (msg.questionMsg("هل ترغب في حذف السجل المحدد؟"))
			{
				int index = dtBillRows.Rows.IndexOf((from DataRow dtr in dtBillRows.Rows
					where dtr[0].ToString() == processID
					select dtr).Last());
				dtBillRows.Rows.RemoveAt(index);
			}
		}

		private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
		{
			cls_events.checkMumbers(sender, e);
		}

		private string getDgvRowValue(DataGridViewCell row)
		{
			if (row.FormattedValue != null)
			{
				return row.FormattedValue.ToString();
			}
			return "";
		}

		private void getCurrentBill(int billNumber, string billID = "")
		{
			try
			{
				if (long.TryParse(billID, out long entryId))
				{
					int index = dataAcess.Presentation.StatementDocuments.Find(dtAllBills, "id", entryId);
					if (index >= 0) billNumber = index + 1;
				}

				billsCount = dtAllBills.Rows.Count;
				if (billsCount > 0 && (billNumber < 1 || billNumber > billsCount)) return;

				pumpIsCleck = false;
				processID = "0";
				btnEdit.Enabled = btnDelete.Enabled = false;
				currentBill = billsCount == 0 ? 0 : billNumber;
				if (currentBill > 0)
				{
					DataRow header = dtAllBills.Rows[currentBill - 1];
					txtBillNumber.Text = currentBillID = header["id"].ToString();
					dtp.Value = getDateVaule(header["thedate1"]);
					loadedTransactionDate = dtp.Value;
					txtAllNote.Text = header["notes"].ToString();
					cmbSend.Text = header["isSend"].ToString();
				}
				else
				{
					currentBillID = "0";
					txtBillNumber.Clear();
					txtAllNote.Clear();
					cmbSend.Text = "";
				}
				dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "parentID=" + currentBillID);
				lblPage.Text = currentBill + " \\ " + billsCount;
				hideColumns();
			}
			catch (Exception ex)
			{
				msg.infMsg(ex.Message);
			}
		}

		private readonly dataAcess.Presentation.SavedVoucherEntries savedEntries = new dataAcess.Presentation.SavedVoucherEntries();

		private void getAllBills()
		{
			string filter = savedEntries.JournalFilter(dtp_show.Value, dtp_show.Enabled, chkDepit.Checked);
			dtAllBills = Requests.getData("select *,thedate as thedate1,case when Debited=1 then N'مرحل' else N'غير مرحل' end as isSend from tblEntries where docType=N'رصيد افتتاحي' " + filter + " ORDER BY tblEntries.ID");
			billsCount = dtAllBills.Rows.Count;
			currentBill = 0;
			lblPage.Text = currentBill + " \\ " + billsCount;
			getBillRows(filter);
			if (billsCount <= 0)
			{
				BuyEntryID = "0";
				billEntryID = "0";
				buttonX1.Enabled = true;
				ButtonX buttonX = btnDelete;
				bool flag = (btnEdit.Enabled = BuyEntryID != "" && BuyEntryID != "0");
				buttonX.Enabled = flag;
			}
		}

		private void getBillRows(string filter)
		{
			dtBillRows = dataAcess.Presentation.GridSummaryRows.Extract(Requests.getData("select 0 AS [__PetroXSummary], details.id as [رقم],CONVERT(varchar(64), (CAST(abs(amount)  AS decimal(38,18)))) as [المبلغ],currencyName as [العملة],case when mcAmount<0 then CONVERT(varchar(64), (CAST(abs(mcAmount)  AS decimal(38,18)))) else '' end as [المقابل مدين],case when mcAmount>0 then CONVERT(varchar(64), (CAST( abs(mcAmount)   AS decimal(38,18)))) else '' end as [المقابل دائن],case when mcAmount<0 then N'من حـ/' else N'الى حـ/' end as [القيد],accountName as [الحساب],details.notes as[ملاحظات],parentId,CONVERT(varchar(64), (CAST(mcAmount  AS decimal(38,18)))) as mcAmount from tblEntriesDetails as details,tblEntries ,tblCurrencies,tblAccounts where details.parentID=tblEntries.id and details.accountId=tblAccounts.id and details.currencyId=tblCurrencies.id and doctype=N'رصيد افتتاحي' " + filter + "\r\nunion all\r\nselect 1 AS [__PetroXSummary], max(details.id+1) as [رقم], '' as [المبلغ], '' as [العملة],CONVERT(varchar(64), (CAST(sum(case when mcAmount < 0 then abs(mcAmount) else 0 end)  AS decimal(38,18)))) as [المقابل مدين],CONVERT(varchar(64), (CAST(sum(case when mcAmount > 0 then  abs(mcAmount) else 0 end)  AS decimal(38,18)))) as [المقابل دائن],'' as [القيد], N'الاجمالي' as [الحساب], '' as[ملاحظات], parentId,CONVERT(varchar(64), (CAST(sum(mcAmount)  AS decimal(38,18)))) as mcAmount from tblEntriesDetails as details, tblEntries, tblCurrencies, tblAccounts where details.parentID = tblEntries.id and details.accountId = tblAccounts.id and details.currencyId = tblCurrencies.id and doctype = N'رصيد افتتاحي' " + filter + " group by parentId\r\nunion all\r\nselect 1 AS [__PetroXSummary], max(details.id+2) as [رقم], '' as [المبلغ], '' as [العملة],case when sum(mcAmount)<0 then CONVERT(varchar(64), (CAST(abs(sum(mcAmount))  AS decimal(38,18)))) else '' end as [المقابل مدين],case when sum(mcAmount)>0 then CONVERT(varchar(64), (CAST(sum(mcAmount)  AS decimal(38,18)))) else '' end as [المقابل دائن],'' as [القيد], N'الرصيد' as [الحساب], '' as[ملاحظات], parentId,CONVERT(varchar(64), (CAST(sum(mcAmount)  AS decimal(38,18)))) as mcAmount from tblEntriesDetails as details, tblEntries, tblCurrencies, tblAccounts where details.parentID = tblEntries.id and details.accountId = tblAccounts.id and details.currencyId = tblCurrencies.id and doctype = N'رصيد افتتاحي' " + filter + " group by parentId\r\n\r\norder by [رقم]\r\n"));
		}

		private void hideColumns()
		{
			dataAcess.Presentation.GridSummaryRows.NormalizeJournalBalances(dgvPumps.DataSource as DataTable);
			changeSend();
			if (dgvPumps.Columns.Count <= 1)
			{
				return;
			}
			DataGridViewColumn dataGridViewColumn = dgvPumps.Columns[0];
			DataGridViewColumn dataGridViewColumn2 = dgvPumps.Columns["mcAmount"];
			bool flag = (dgvPumps.Columns["parentId"].Visible = false);
			bool visible = (dataGridViewColumn2.Visible = flag);
			dataGridViewColumn.Visible = visible;
			dgvPumps.Columns["الحساب"].Width = 250;
			dgvPumps.Columns["ملاحظات"].Width = 300;
			if (dgvPumps.Rows.Count <= 1)
			{
				return;
			}
			foreach (object item in (IEnumerable)dgvPumps.Rows)
			{
				DataGridViewRow dataGridViewRow = (DataGridViewRow)item;
				if (dgvPumps.Rows.IndexOf(dataGridViewRow) >= dgvPumps.Rows.Count - 1)
				{
					break;
				}
				if (dataGridViewRow.Cells["الحساب"].FormattedValue != null)
				{
					if (dataGridViewRow.Cells["الحساب"].FormattedValue.ToString().Contains("الاجمالي"))
					{
						dataGridViewRow.DefaultCellStyle.BackColor = Color.Lavender;
						dataGridViewRow.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
					}
					else if (dataGridViewRow.Cells["الحساب"].FormattedValue.ToString().Contains("الرصيد"))
					{
						dataGridViewRow.DefaultCellStyle.BackColor = SystemColors.Menu;
						dataGridViewRow.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
					}
				}
			}
		}

		private void enabled(bool val)
		{
			Control control = btnAdd;
			Control control2 = btnRemoveAll;
			Control control3 = txtAmount;
			Control control4 = txtExchangePrice;
			Control control5 = cmbType;
			Control control6 = cmbCurrencies;
			Control control7 = txtAccount;
			txtValue.Enabled = val;
			txtnotes.Enabled = val;
			control7.Enabled = val;
			control6.Enabled = val;
			control5.Enabled = val;
			control4.Enabled = val;
			control3.Enabled = val;
			control2.Enabled = val;
			control.Enabled = val;
			if (!val)
			{
				base.AcceptButton = null;
			}
		}

		private void buttonX1_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "New")) return;
			pumpIsCleck = false;
			btnEdit.Enabled = btnDelete.Enabled = false;
			processID = currentBillID = "0";
			// Allocate the actual entry number together with the first accepted journal line.
			txtBillNumber.Text = "0";
			cmbSend.Text = "غير مرحل";
			dgvPumps.DataSource = dtBillRows.Clone();
			enabled(true);
			changeSend();
			dataAcess.Presentation.NativeInputState.Focus(txtAmount);
			base.AcceptButton = btnAdd;
		}

		private void changeCurrency()
		{
			if (cmbCurrencies.SelectedIndex >= 0)
			{
				txtExchangePrice.Text = dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString();
			}
			else
			{
				txtExchangePrice.Text = "";
			}
		}

		private void cmbCurrencies_SelectedIndexChanged(object sender, EventArgs e)
		{
			changeCurrency();
			clac();
		}

		private void txtBillNumber_TextChanged(object sender, EventArgs e)
		{
			enabled(txtBillNumber.Text.Trim() != "");
		}

		private void EnsureHistory()
		{
			if (dtAllBills.Columns.Count > 0 && !dtAllBills.Columns.Contains("error")) return;
			getAllBills();
		}

		private void buttonX4_Click_2(object sender, EventArgs e)
		{
			EnsureHistory();
			getCurrentBill(currentBill - 1);
		}

		private void buttonX10_Click(object sender, EventArgs e)
		{
			EnsureHistory();
			getCurrentBill(currentBill + 1);
		}

		private void buttonX12_Click(object sender, EventArgs e)
		{
			EnsureHistory();
			getCurrentBill(dtAllBills.Rows.Count);
		}

		private void txtExchangePrice_TextChanged(object sender, EventArgs e)
		{
			TextBox edited = sender as TextBox;
			if (edited == null || !dataAcess.Presentation.NativeInputState.Focused(edited) || !edited.Modified) return;
			edited.Modified = false;
			clac();
		}

		private void buttonX13_Click(object sender, EventArgs e)
		{
			savedEntries.Clear();
			getAllBills();
			getCurrentBill(currentBill + 1);
		}

		private bool checkInsertRow(bool isEdit = false)
		{
			if (cmbSend.Text.Trim() == "مرحل")
			{
				msg.errorMsg("لايمكنك تعديل بيانات قيد قد تم ترحيله\nيجب الغاء الترحيل قبل القيام بمثل هذا العملية");
				return false;
			}
			if (txtBillNumber.Text.Trim() == "")
			{
				msg.errorMsg("يجب انشاء قيد جديد اولا\u064b او تحديد قيد غير مرحل");
				return false;
			}
			if (!events.checkNumberTextbox(ref txtAmount, "المبلغ"))
			{
				return false;
			}
			if (!events.checkNumberTextbox(ref txtExchangePrice, "سعر التحويل"))
			{
				return false;
			}
			if (!events.checkNumberTextbox(ref txtValue, "القيمة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbCurrencies, "العملة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbType, "نوع القيد"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref txtAccount, "الحساب"))
			{
				return false;
			}
			if (!dataAcess.Presentation.MoneyText.TryParse(txtAmount.Text, out decimal enteredAmount) ||
				!dataAcess.Presentation.MoneyText.TryParse(txtValue.Text, out decimal enteredValue))
			{
				msg.errorMsg("يجب إدخال مبلغ وقيمة صحيحين");
				return false;
			}
			int sign = cmbType.SelectedIndex == 0 ? -1 : 1;
			if (!dataAcess.TransactionDate.Confirm(this, dtp.Value, txtBillNumber.Text == "0" ? null : loadedTransactionDate)) return false;
			string signedAmount = dataAcess.Presentation.MoneyText.Sql(sign * enteredAmount);
			string signedValue = dataAcess.Presentation.MoneyText.Sql(sign * enteredValue);
			if (!isEdit)
			{
				bool isNew = txtBillNumber.Text == "0";
				string entryNumber = isNew ? "@newEntry" : txtBillNumber.Text;
				allQuery = isNew ? "DECLARE @newEntry bigint; INSERT dbo.tblEntries (EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear) VALUES(0,0,N'رصيد افتتاحي',0," +
					dataTypes.dataBaseDateFormat(dtp.Value) + ",N'" + txtAllNote.Text.Replace("'","''") + "'," + clsSettings.userID +
					",0,0,''," + dtp.Value.Year + "); SET @newEntry=SCOPE_IDENTITY();" : "";
				allQuery += " update tblEntries set EntryNumber=" + entryNumber + ",DocNumber=" + entryNumber + ",DocID=" + entryNumber + ",TheDate=" + dataTypes.dataBaseDateFormat(dtp.Value) + ",Notes=N'" + txtAllNote.Text.Replace("'", "''") + "' where id=" + entryNumber + "; ";
				allQuery = string.Concat(allQuery, " insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(", entryNumber, ",", signedAmount, ",", cmbCurrencies.SelectedValue, ",", signedValue, ",", txtAccount.SelectedValue, ",N'", txtnotes.Text.Replace("'","''"), "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "'); ");
				if (isNew) allQuery += " SELECT @newEntry;";
				currentBillID = txtBillNumber.Text;
				return true;
			}
			if (!msg.questionWarningMsg("هل ترغب في تعديل السجل المحدد؟"))
			{
				return false;
			}
			if (processID == "0" || processID == "")
			{
				msg.errorMsg("يجب تحديد سجل لتعديله");
				return false;
			}
			allQuery = string.Concat("update tblEntriesDetails set Amount=", signedAmount, ",CurrencyID=", cmbCurrencies.SelectedValue, ",MCAmount=", signedValue, ",AccountID=", txtAccount.SelectedValue, ",Notes=N'", txtnotes.Text.Replace("'","''"), "',UserID=", clsSettings.userID, " where parentID=", txtBillNumber.Text, " and id=", processID, "; ");
			currentBillID = txtBillNumber.Text;
			return true;
		}

		private string ProposedRow(bool edit)
		{
			int sign = cmbType.SelectedIndex == 0 ? -1 : 1;
            dataAcess.Presentation.MoneyText.TryParse(txtAmount.Text, out decimal enteredAmount);
            dataAcess.Presentation.MoneyText.TryParse(txtValue.Text, out decimal enteredValue);
            string amount = dataAcess.Presentation.MoneyText.Sql(sign * enteredAmount);
            string equivalent = dataAcess.Presentation.MoneyText.Sql(sign * enteredValue);
            return AccountCeilingPosting.DetailPlan(Convert.ToInt64(txtAccount.SelectedValue), amount, equivalent,
                edit ? Convert.ToInt64(processID) : 0);
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Add")) return;
			if (!checkInsertRow()) return;
			try
			{
				long entry=Convert.ToInt64(txtBillNumber.Text);
				long saved=AccountCeilingPosting.Execute(entry,(db,tx)=>{
					using(var command=new System.Data.SqlClient.SqlCommand(allQuery,db,tx))
					{
						if(entry==0) return Convert.ToInt64(command.ExecuteScalar());
						var history = OperationHistory.CaptureEntry(tx, entry);
						command.ExecuteNonQuery();
						history.Complete("تعديل");
						return entry;
					}
				},ProposedRow(false));
				savedEntries.Remember(saved);
				txtBillNumber.Text=currentBillID=saved.ToString();
				refereshRows();
			}
			catch(Exception ex){msg.errorMsg(ex.Message);}
		}

		private void refereshRows()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			processID = "0";
			int previousPage = currentBill;
			getAllBills();
			getCurrentBill(Math.Max(1, Math.Min(previousPage, billsCount)), currentBillID != "0" ? currentBillID : "");
			TextBox textBox = txtAmount;
			string text = (txtnotes.Text = "");
			textBox.Text = text;
			txtAccount.Text = "";
			txtAccount.SelectedIndex = -1;
			dataAcess.Presentation.NativeInputState.Focus(txtAmount);
		}

		private void txtValue_TextChanged(object sender, EventArgs e)
		{
			if (!dataAcess.Presentation.NativeInputState.Focused(txtValue) || !txtValue.Modified ||
				!dataAcess.Presentation.MoneyText.TryParse(txtValue.Text, out decimal value)) return;
			txtValue.Modified = false;
			try
			{
				if (dataAcess.Presentation.MoneyText.TryParse(txtAmount.Text, out decimal amount) && amount != 0m)
					dataAcess.Presentation.MoneyText.Set(txtExchangePrice, value / amount);
				else if (string.IsNullOrWhiteSpace(txtAmount.Text) &&
					dataAcess.Presentation.MoneyText.TryParse(txtExchangePrice.Text, out decimal rate) && rate != 0m)
					dataAcess.Presentation.MoneyText.Set(txtAmount, value / rate);
			}
			catch (ArithmeticException) { }
		}

		private void btnClose_Click_1(object sender, EventArgs e)
		{
			Close();
		}

		private void changeSend()
		{
			if (!(txtBillNumber.Text.Trim() != "") || !(txtBillNumber.Text.Trim() != "0"))
			{
				btnPrint.Enabled = false;
				btnSend.Enabled = false;
				btnUnSend.Enabled = false;
				btnRemoveAll.Enabled = false;
			}
			else if (cmbSend.Text != "مرحل" && dgvPumps.Rows.Count > 1)
			{
				btnSend.Enabled = true;
				btnRemoveAll.Enabled = true;
				btnUnSend.Enabled = false;
				btnPrint.Enabled = false;
			}
			else if (cmbSend.Text == "مرحل" && dgvPumps.Rows.Count > 1)
			{
				btnPrint.Enabled = true;
				btnSend.Enabled = false;
				btnUnSend.Enabled = true;
				btnRemoveAll.Enabled = false;
			}
			else
			{
				btnPrint.Enabled = false;
				btnSend.Enabled = false;
				btnUnSend.Enabled = false;
				btnRemoveAll.Enabled = true;
			}
		}

		private void cmbSend_TextChanged(object sender, EventArgs e)
		{
			changeSend();
		}

		private void btnSend_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Post")) return;
			if (dgvPumps.Rows.Count > 1 && cmbSend.Text.Trim() != "مرحل" && txtBillNumber.Text.Trim() != "0" && txtBillNumber.Text.Trim() != "")
			{
				DataGridViewRow balanceRow = dgvPumps.Rows.Cast<DataGridViewRow>().FirstOrDefault(row =>
					row.Cells["الحساب"].Value != null && Convert.ToString(row.Cells["الحساب"].Value).Contains("الرصيد"));
				if (balanceRow == null || !dataAcess.Presentation.MoneyText.TryParse(
					Convert.ToString(balanceRow.Cells["mcAmount"].Value, CultureInfo.InvariantCulture), out decimal balance))
				{
					msg.errorMsg("تعذر قراءة رصيد القيد");
					return;
				}
				if (balance != 0m)
				{
					msg.errorMsg("يجب تسوية رصيد القيد قبل ترحيله");
				}
				else if (TransactionDate.Confirm(this, dtp.Value, loadedTransactionDate) && msg.questionMsg("هل ترغب بترحيل القيد؟"))
				{
					allQuery = "update tblEntries set TheDate=" + dataTypes.dataBaseDateFormat(dtp.Value) + ",Notes=N'" + txtAllNote.Text.Replace("'","''") + "',UserID=" + clsSettings.userID + ",Debited=1 where id=" + txtBillNumber.Text + ";";
					string text = AccountCeilingPosting.RunBatch(allQuery,Convert.ToInt64(txtBillNumber.Text),
						AccountCeilingPosting.ExistingDocumentDebits);
					if (text == "ok")
					{
						msg.infMsg("تمت عملية الترحيل بنجاح");
						txtBillNumber.Text = "";
						currentBillID = "0";
						refereshRows();
					}
					else
					{
						msg.errorMsg(text);
					}
				}
			}
			else
			{
				msg.errorMsg("لايمكنك ترحيل هذا القيد");
			}
		}

		private void btnUnSend_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Unpost")) return;
			if (txtBillNumber.Text.Trim() != "" && cmbSend.Text.Trim() == "مرحل")
			{
				if (msg.questionWarningMsg("هل ترغب بالغاء ترحيل القيد؟"))
				{
					allQuery = "update tblEntries set Notes=N'تم الغاء ترحيل القيد من قبل " + clsSettings.userName.Replace("'","''") + " في " + BusinessDate.DisplayTimestamp(DateTime.Now) + " " + txtAllNote.Text.Replace("'","''") + "',UserID=" + clsSettings.userID + ",Debited=0 where id=" + txtBillNumber.Text + ";";
					string text = OperationHistory.RunEntryChange(allQuery, Convert.ToInt64(txtBillNumber.Text), "إلغاء الترحيل");
					if (text == "ok")
					{
						msg.infMsg("تمت عملية الغاء الترحيل بنجاح");
						txtBillNumber.Text = "";
						currentBillID = "0";
						refereshRows();
					}
					else
					{
						msg.errorMsg(text);
					}
				}
			}
			else
			{
				msg.errorMsg("لايمكنك الغاء ترحيل هذا القيد");
			}
		}

		private void btnRemoveAll_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Cancel")) return;
			if (txtBillNumber.Text.Trim() == "0")
            {
                if (msg.questionWarningMsg("هل ترغب بالغاء هذا القيد نهائياً؟"))
                {
                    txtBillNumber.Text = "";
                    currentBillID = "0";
                    refereshRows();
                }
                return;
            }
            if (txtBillNumber.Text.Trim() != "" && cmbSend.Text.Trim() != "مرحل")
			{
				if (msg.questionWarningMsg("هل ترغب بالغاء هذا القيد نهائيا\u064b؟"))
				{
					allQuery = "delete from tblEntries  where id=" + txtBillNumber.Text + ";";
					string text = OperationHistory.RunEntryChange(allQuery, Convert.ToInt64(txtBillNumber.Text));
					if (text == "ok")
					{
						msg.infMsg("تمت عملية الغاء القيد بنجاح");
						txtBillNumber.Text = "";
						currentBillID = "0";
						refereshRows();
					}
					else
					{
						msg.errorMsg(text);
					}
				}
			}
			else if (cmbSend.Text.Trim() == "مرحل")
			{
				msg.errorMsg("لايمكنك حذف قيد مرحل\nيجب الغاء ترحيل القيد قبل عملية الحذف");
			}
			else
			{
				msg.errorMsg("لايمكنك الغاء هذا القيد");
			}
		}

		private void cmbSend_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Edit")) return;
			if (checkInsertRow(isEdit: true))
			{
				string text = AccountCeilingPosting.RunBatch(allQuery,Convert.ToInt64(txtBillNumber.Text),ProposedRow(true), Convert.ToInt64(processID));
				if (text == "ok")
				{
					refereshRows();
				}
				else
				{
					msg.errorMsg(text);
				}
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Delete")) return;
			if (txtBillNumber.Text.Trim() == "" || txtBillNumber.Text.Trim() == "0")
			{
				return;
			}
			if (cmbSend.Text.Trim() == "مرحل")
			{
				msg.errorMsg("لايمكنك تعديل بيانات قيد قد تم ترحيله\nيجب الغاء الترحيل قبل القيام بمثل هذا العملية");
			}
			else
			{
				if (!msg.questionWarningMsg("هل ترغب في حذف السجل المحدد؟"))
				{
					return;
				}
				if (processID == "0" || processID == "")
				{
					msg.errorMsg("يجب تحديد سجل لحذفه");
					return;
				}
				string text = OperationHistory.RunEntryChange("delete from tblEntriesDetails where id=" + processID + " and parentID=" + txtBillNumber.Text, Convert.ToInt64(txtBillNumber.Text), "حذف صف", Convert.ToInt64(processID));
				if (text == "ok")
				{
					refereshRows();
				}
				else
				{
					msg.errorMsg(text);
				}
			}
		}

		private void frmFirstAmounts_Shown(object sender, EventArgs e)
		{
			hideColumns();
		}

		private void btnPrint_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Print")) return;
			dtxx = Requests.getData("SELECT abs(dbo.tblEntriesDetails.Amount) as amount1,                   dbo.tblCurrencies.CurrencyName AS العملة,  dbo.tblAccounts.AccountName AS[اسم الحساب], CAST(0 AS decimal(38,18)) as am2 , '' as c2 , '' as ac2    FROM         dbo.tblEntriesDetails INNER JOIN dbo.tblEntries On dbo.tblEntries.ID = dbo.tblEntriesDetails.ParentID INNER JOIN                       dbo.tblCurrencies ON dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblAccounts ON dbo.tblEntriesDetails.AccountID = dbo.tblAccounts.ID where dbo.tblEntriesDetails.Amount<0 and tblEntriesDetails.parentID=" + txtBillNumber.Text + " order by dbo.tblCurrencies.CurrencyName");
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("SELECT abs(dbo.tblEntriesDetails.Amount) as amount2,                   dbo.tblCurrencies.CurrencyName AS العملة2,  dbo.tblAccounts.AccountName AS[2اسم الحساب]    FROM         dbo.tblEntriesDetails INNER JOIN dbo.tblEntries On dbo.tblEntries.ID = dbo.tblEntriesDetails.ParentID INNER JOIN                       dbo.tblCurrencies ON dbo.tblEntriesDetails.CurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblAccounts ON dbo.tblEntriesDetails.AccountID = dbo.tblAccounts.ID where dbo.tblEntriesDetails.Amount>0 and tblEntriesDetails.parentID=" + txtBillNumber.Text + " order by dbo.tblCurrencies.CurrencyName");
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

		public void prints()
		{
			try
			{
				List<Cls_PassDataToReport> list = new List<Cls_PassDataToReport>();
				list.Clear();
				for (int i = 0; i < dtxx.Rows.Count; i++)
				{
					decimal debit = DisplayNumbers.ReadAmount(dtxx.Rows[i][0], CultureInfo.InvariantCulture);
					decimal credit = DisplayNumbers.ReadAmount(dtxx.Rows[i][3], CultureInfo.InvariantCulture);
					Cls_PassDataToReport cls_PassDataToReport = new Cls_PassDataToReport
					{
						number = txtBillNumber.Text,
						amount = debit == 0 ? "" : DisplayNumbers.Format(debit),
						currency = dtxx.Rows[i][1].ToString(),
						accountname = dtxx.Rows[i][2].ToString(),
						accountname2 = dtxx.Rows[i][5].ToString(),
						mcamount = credit == 0 ? "" : DisplayNumbers.Format(credit),
						currency2 = dtxx.Rows[i][4].ToString(),
						username = clsSettings.userName
					};
					cls_PassDataToReport.date = dtp.Value.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
					cls_PassDataToReport.prints = "قيد " + cmbSend.Text;
					list.Add(cls_PassDataToReport);
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				frmShowReport frmShowReport = new frmShowReport("سند قيد رصيد افتتاحي", new[] { new ReportParameter("printUser", clsSettings.userName) });
				frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frmShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = string.Concat("dataAcess.Reports.MixesTies.rdlc");
				frmShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void txtAmount_Enter(object sender, EventArgs e)
		{
			base.AcceptButton = btnAdd;
		}

		private void buttonX11_Click(object sender, EventArgs e)
		{
			EnsureHistory();
			getCurrentBill(1);
		}

		private void clac()
		{
			try
			{
				if (!dataAcess.Presentation.MoneyText.TryParse(txtExchangePrice.Text, out decimal rate) ||
					!dataAcess.Presentation.MoneyText.TryParse(txtAmount.Text, out decimal amount)) return;
				dataAcess.Presentation.MoneyText.Set(txtValue, rate * amount);
			}
			catch (ArithmeticException) { }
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dataAcess.forms.frmFirstAmounts));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.dgvPumps = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.btnDelete = new DevComponents.DotNetBar.ButtonX();
			this.label20 = new System.Windows.Forms.Label();
			this.txtAllNote = new System.Windows.Forms.TextBox();
			this.txtAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.lblAccount = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.cmbType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label19 = new System.Windows.Forms.Label();
			this.txtValue = new System.Windows.Forms.TextBox();
			this.label10 = new System.Windows.Forms.Label();
			this.txtExchangePrice = new System.Windows.Forms.TextBox();
			this.label13 = new System.Windows.Forms.Label();
			this.cmbCurrencies = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label18 = new System.Windows.Forms.Label();
			this.label17 = new System.Windows.Forms.Label();
			this.dtp = new System.Windows.Forms.DateTimePicker();
			this.txtBillNumber = new System.Windows.Forms.TextBox();
			this.label16 = new System.Windows.Forms.Label();
			this.cmbShow = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.comboItem3 = new DevComponents.Editors.ComboItem();
			this.comboItem4 = new DevComponents.Editors.ComboItem();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.dtp_show = new System.Windows.Forms.DateTimePicker();
			this.txtAmount = new System.Windows.Forms.TextBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
			this.buttonX12 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX11 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX10 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX4 = new DevComponents.DotNetBar.ButtonX();
			this.lblPage = new System.Windows.Forms.Label();
			this.buttonX13 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
			this.chkDepit = new System.Windows.Forms.RadioButton();
			this.chkNotDepit = new System.Windows.Forms.RadioButton();
			this.btnAdd = new DevComponents.DotNetBar.ButtonX();
			this.btnEdit = new DevComponents.DotNetBar.ButtonX();
			this.btnSend = new DevComponents.DotNetBar.ButtonX();
			this.btnUnSend = new DevComponents.DotNetBar.ButtonX();
			this.btnPrint = new DevComponents.DotNetBar.ButtonX();
			this.label1 = new System.Windows.Forms.Label();
			this.txtnotes = new System.Windows.Forms.TextBox();
			this.btnRemoveAll = new DevComponents.DotNetBar.ButtonX();
			this.btnClose = new DevComponents.DotNetBar.ButtonX();
			this.label6 = new System.Windows.Forms.Label();
			this.cmbSend = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).BeginInit();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel3.SuspendLayout();
			base.SuspendLayout();
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "floder.png");
			this.imageList1.Images.SetKeyName(1, "account.png");
			this.openFileDialog1.FileName = "openFileDialog1";
			this.dgvPumps.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgvPumps.BackgroundColor = System.Drawing.Color.White;
			this.dgvPumps.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvPumps.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgvPumps.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.tableLayoutPanel1.SetColumnSpan(this.dgvPumps, 7);
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvPumps.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgvPumps.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvPumps.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgvPumps.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgvPumps.Location = new System.Drawing.Point(3, 311);
			this.dgvPumps.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvPumps.Name = "dgvPumps";
			this.dgvPumps.Size = new System.Drawing.Size(1168, 166);
			this.dgvPumps.TabIndex = 15;
			this.dgvPumps.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvPumps_CellClick);
			this.dgvPumps.SelectionChanged += new System.EventHandler(dgvPumps_SelectionChanged);
			this.btnDelete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnDelete.Enabled = false;
			this.btnDelete.Image = (System.Drawing.Image)resources.GetObject("btnDelete.Image");
			this.btnDelete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnDelete.ImageTextSpacing = 5;
			this.btnDelete.Location = new System.Drawing.Point(742, 274);
			this.btnDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(121, 34);
			this.btnDelete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnDelete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnDelete.TabIndex = 7;
			this.btnDelete.Text = "حذف";
			this.btnDelete.Click += new System.EventHandler(btnDelete_Click);
			this.label20.AutoSize = true;
			this.label20.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label20.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new System.Drawing.Point(1101, 106);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(70, 24);
			this.label20.TabIndex = 17;
			this.label20.Text = "ملاحظة القيد";
			this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtAllNote, 5);
			this.txtAllNote.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAllNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtAllNote.Location = new System.Drawing.Point(476, 106);
			this.txtAllNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtAllNote.Name = "txtAllNote";
			this.txtAllNote.Size = new System.Drawing.Size(619, 23);
			this.txtAllNote.TabIndex = 9;
			this.tableLayoutPanel1.SetColumnSpan(this.txtAccount, 2);
			this.txtAccount.DisplayMember = "Text";
			this.txtAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.txtAccount.Enabled = false;
			this.txtAccount.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.txtAccount.FocusHighlightEnabled = true;
			this.txtAccount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txtAccount.FormattingEnabled = true;
			this.txtAccount.ItemHeight = 18;
			this.txtAccount.Location = new System.Drawing.Point(476, 220);
			this.txtAccount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtAccount.Name = "txtAccount";
			this.txtAccount.Size = new System.Drawing.Size(262, 24);
			this.txtAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.txtAccount.TabIndex = 3;
			this.lblAccount.AutoSize = true;
			this.lblAccount.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblAccount.Location = new System.Drawing.Point(744, 220);
			this.lblAccount.Name = "lblAccount";
			this.lblAccount.Size = new System.Drawing.Size(117, 25);
			this.lblAccount.TabIndex = 17;
			this.lblAccount.Text = "اسم الحساب";
			this.lblAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new System.Drawing.Point(1101, 220);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(70, 25);
			this.label12.TabIndex = 17;
			this.label12.Text = "القيمة";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbType.DisplayMember = "Text";
			this.cmbType.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbType.Enabled = false;
			this.cmbType.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbType.FocusHighlightEnabled = true;
			this.cmbType.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbType.FormattingEnabled = true;
			this.cmbType.ItemHeight = 18;
			this.cmbType.Location = new System.Drawing.Point(644, 195);
			this.cmbType.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbType.Name = "cmbType";
			this.cmbType.Size = new System.Drawing.Size(94, 24);
			this.cmbType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbType.TabIndex = 2;
			this.label19.AutoSize = true;
			this.label19.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label19.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new System.Drawing.Point(744, 195);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(117, 25);
			this.label19.TabIndex = 17;
			this.label19.Text = "نوع القيد";
			this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtValue.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.SetColumnSpan(this.txtValue, 2);
			this.txtValue.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtValue.Enabled = true;
			this.txtValue.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtValue.Location = new System.Drawing.Point(867, 220);
			this.txtValue.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtValue.Name = "txtValue";
			this.txtValue.Size = new System.Drawing.Size(228, 23);
			this.txtValue.TabIndex = 2;
			this.txtValue.TabStop = true;
			this.txtValue.Text = "0";
			this.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtValue.TextChanged += new System.EventHandler(txtValue_TextChanged);
			this.txtValue.Enter += new System.EventHandler(txtAmount_Enter);
			this.txtValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label10.AutoSize = true;
			this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label10.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new System.Drawing.Point(1101, 195);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(70, 25);
			this.label10.TabIndex = 17;
			this.label10.Text = "سعر التحويل";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtExchangePrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtExchangePrice.Enabled = false;
			this.txtExchangePrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtExchangePrice.Location = new System.Drawing.Point(989, 195);
			this.txtExchangePrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtExchangePrice.Name = "txtExchangePrice";
			this.txtExchangePrice.Size = new System.Drawing.Size(106, 23);
			this.txtExchangePrice.TabIndex = 2;
			this.txtExchangePrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtExchangePrice.TextChanged += new System.EventHandler(txtExchangePrice_TextChanged);
			this.txtExchangePrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label13.AutoSize = true;
			this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label13.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new System.Drawing.Point(744, 174);
			this.label13.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(117, 21);
			this.label13.TabIndex = 17;
			this.label13.Text = "العملة";
			this.label13.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.cmbCurrencies.DisplayMember = "Text";
			this.cmbCurrencies.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbCurrencies.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbCurrencies.Enabled = false;
			this.cmbCurrencies.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbCurrencies.FocusHighlightEnabled = true;
			this.cmbCurrencies.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbCurrencies.FormattingEnabled = true;
			this.cmbCurrencies.ItemHeight = 18;
			this.cmbCurrencies.Location = new System.Drawing.Point(644, 170);
			this.cmbCurrencies.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbCurrencies.Name = "cmbCurrencies";
			this.cmbCurrencies.Size = new System.Drawing.Size(94, 24);
			this.cmbCurrencies.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbCurrencies.TabIndex = 1;
			this.cmbCurrencies.SelectedIndexChanged += new System.EventHandler(cmbCurrencies_SelectedIndexChanged);
			this.label18.AutoSize = true;
			this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label18.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new System.Drawing.Point(1101, 170);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(70, 25);
			this.label18.TabIndex = 17;
			this.label18.Text = "المبلغ";
			this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label17.AutoSize = true;
			this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label17.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new System.Drawing.Point(867, 81);
			this.label17.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(116, 25);
			this.label17.TabIndex = 17;
			this.label17.Text = "تاريخ القيد";
			this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.dtp.CustomFormat = "dd/MM/yyyy";
			this.dtp.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp.Location = new System.Drawing.Point(744, 81);
			this.dtp.Margin = new System.Windows.Forms.Padding(3, 3, 3, 1);
			this.dtp.Name = "dtp";
			this.dtp.RightToLeftLayout = true;
			this.dtp.Size = new System.Drawing.Size(117, 23);
			this.dtp.TabIndex = 18;
			this.txtBillNumber.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtBillNumber.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtBillNumber.Location = new System.Drawing.Point(989, 81);
			this.txtBillNumber.Margin = new System.Windows.Forms.Padding(3, 3, 3, 1);
			this.txtBillNumber.Name = "txtBillNumber";
			this.txtBillNumber.ReadOnly = true;
			this.txtBillNumber.Size = new System.Drawing.Size(106, 23);
			this.txtBillNumber.TabIndex = 1;
			this.txtBillNumber.TabStop = false;
			this.txtBillNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtBillNumber.TextChanged += new System.EventHandler(txtBillNumber_TextChanged);
			this.txtBillNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label16.AutoSize = true;
			this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label16.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new System.Drawing.Point(1101, 81);
			this.label16.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(70, 25);
			this.label16.TabIndex = 17;
			this.label16.Text = "رقم القيد";
			this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbShow.DisplayMember = "Text";
			this.cmbShow.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.cmbShow.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShow.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbShow.FormattingEnabled = true;
			this.cmbShow.ItemHeight = 18;
			this.cmbShow.Items.AddRange(new object[2] { this.comboItem3, this.comboItem4 });
			this.cmbShow.Location = new System.Drawing.Point(456, 5);
			this.cmbShow.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbShow.Name = "cmbShow";
			this.cmbShow.Size = new System.Drawing.Size(163, 24);
			this.cmbShow.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShow.TabIndex = 1;
			this.cmbShow.TabStop = false;
			this.cmbShow.ValueMember = "عرض حساب تاريخ";
			this.comboItem3.Text = "عرض حساب تاريخ";
			this.comboItem3.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem3.TextLineAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem3.Value = "عرض حساب تاريخ";
			this.comboItem4.Text = "عرض كافة السجلات";
			this.comboItem4.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem4.TextLineAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem4.Value = "عرض كافة السجلات";
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx2.Location = new System.Drawing.Point(0, 0);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
			this.panelEx2.Size = new System.Drawing.Size(1174, 39);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 90;
			this.panelEx2.TabIndex = 1031;
			this.panelEx2.Text = "الأرصدة الأفتتاحية";
			this.panelEx2.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseDown);
			this.panelEx2.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseMove);
			this.panelEx2.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseUp);
			this.dtp_show.CustomFormat = "dd/MM/yyyy";
			this.dtp_show.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dtp_show.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp_show.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp_show.Location = new System.Drawing.Point(336, 4);
			this.dtp_show.Name = "dtp_show";
			this.dtp_show.RightToLeftLayout = true;
			this.dtp_show.Size = new System.Drawing.Size(114, 23);
			this.dtp_show.TabIndex = 1032;
			this.dtp_show.TabStop = false;
			this.txtAmount.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.SetColumnSpan(this.txtAmount, 2);
			this.txtAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAmount.Enabled = false;
			this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txtAmount.Location = new System.Drawing.Point(867, 170);
			this.txtAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtAmount.Name = "txtAmount";
			this.txtAmount.Size = new System.Drawing.Size(228, 23);
			this.txtAmount.TabIndex = 0;
			this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtAmount.TextChanged += new System.EventHandler(txtExchangePrice_TextChanged);
			this.txtAmount.Enter += new System.EventHandler(txtAmount_Enter);
			this.txtAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel1.ColumnCount = 7;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.txtAmount, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.dgvPumps, 0, 9);
			this.tableLayoutPanel1.Controls.Add(this.label16, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.txtBillNumber, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.label17, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.label18, 0, 4);
			this.tableLayoutPanel1.Controls.Add(this.cmbCurrencies, 4, 4);
			this.tableLayoutPanel1.Controls.Add(this.label13, 3, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtExchangePrice, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.label10, 0, 5);
			this.tableLayoutPanel1.Controls.Add(this.label19, 3, 5);
			this.tableLayoutPanel1.Controls.Add(this.label12, 0, 6);
			this.tableLayoutPanel1.Controls.Add(this.lblAccount, 3, 6);
			this.tableLayoutPanel1.Controls.Add(this.txtAccount, 4, 6);
			this.tableLayoutPanel1.Controls.Add(this.txtAllNote, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.label20, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.btnDelete, 3, 8);
			this.tableLayoutPanel1.Controls.Add(this.btnAdd, 1, 8);
			this.tableLayoutPanel1.Controls.Add(this.btnEdit, 2, 8);
			this.tableLayoutPanel1.Controls.Add(this.btnSend, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.btnUnSend, 2, 3);
			this.tableLayoutPanel1.Controls.Add(this.btnPrint, 3, 3);
			this.tableLayoutPanel1.Controls.Add(this.label1, 0, 7);
			this.tableLayoutPanel1.Controls.Add(this.txtnotes, 1, 7);
			this.tableLayoutPanel1.Controls.Add(this.btnRemoveAll, 4, 3);
			this.tableLayoutPanel1.Controls.Add(this.btnClose, 4, 8);
			this.tableLayoutPanel1.Controls.Add(this.dtp, 3, 1);
			this.tableLayoutPanel1.Controls.Add(this.label6, 4, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbSend, 5, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbType, 4, 5);
			this.tableLayoutPanel1.Controls.Add(this.txtValue, 1, 6);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 39);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1174, 480);
			this.tableLayoutPanel1.TabIndex = 1;
			this.tableLayoutPanel3.BackColor = System.Drawing.Color.PaleGreen;
			this.tableLayoutPanel3.ColumnCount = 8;
			this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel3, 5);
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66.66666f));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334f));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.Controls.Add(this.buttonX12, 7, 1);
			this.tableLayoutPanel3.Controls.Add(this.buttonX11, 2, 1);
			this.tableLayoutPanel3.Controls.Add(this.buttonX10, 6, 1);
			this.tableLayoutPanel3.Controls.Add(this.buttonX4, 3, 1);
			this.tableLayoutPanel3.Controls.Add(this.lblPage, 4, 1);
			this.tableLayoutPanel3.Controls.Add(this.buttonX13, 1, 1);
			this.tableLayoutPanel3.Controls.Add(this.buttonX1, 0, 1);
			this.tableLayoutPanel3.Controls.Add(this.cmbShow, 0, 0);
			this.tableLayoutPanel3.Controls.Add(this.dtp_show, 1, 0);
			this.tableLayoutPanel3.Controls.Add(this.chkDepit, 2, 0);
			this.tableLayoutPanel3.Controls.Add(this.chkNotDepit, 5, 0);
			this.tableLayoutPanel3.Location = new System.Drawing.Point(473, 3);
			this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
			this.tableLayoutPanel3.Name = "tableLayoutPanel3";
			this.tableLayoutPanel3.RowCount = 2;
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel3.Size = new System.Drawing.Size(622, 72);
			this.tableLayoutPanel3.TabIndex = 1032;
			this.buttonX12.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX12.BackColor = System.Drawing.Color.Transparent;
			this.buttonX12.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
			this.buttonX12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX12.Image = (System.Drawing.Image)resources.GetObject("buttonX12.Image");
			this.buttonX12.Location = new System.Drawing.Point(3, 33);
			this.buttonX12.Name = "buttonX12";
			this.buttonX12.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(2);
			this.buttonX12.Size = new System.Drawing.Size(47, 36);
			this.buttonX12.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX12.TabIndex = 1037;
			this.buttonX12.ThemeAware = true;
			this.buttonX12.Click += new System.EventHandler(buttonX12_Click);
			this.buttonX11.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX11.BackColor = System.Drawing.Color.Transparent;
			this.buttonX11.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
			this.buttonX11.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX11.Image = (System.Drawing.Image)resources.GetObject("buttonX11.Image");
			this.buttonX11.Location = new System.Drawing.Point(291, 33);
			this.buttonX11.Name = "buttonX11";
			this.buttonX11.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(2);
			this.buttonX11.Size = new System.Drawing.Size(39, 36);
			this.buttonX11.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX11.TabIndex = 1036;
			this.buttonX11.ThemeAware = true;
			this.buttonX11.Click += new System.EventHandler(buttonX11_Click);
			this.buttonX10.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX10.BackColor = System.Drawing.Color.Transparent;
			this.buttonX10.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
			this.buttonX10.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX10.Image = (System.Drawing.Image)resources.GetObject("buttonX10.Image");
			this.buttonX10.Location = new System.Drawing.Point(56, 33);
			this.buttonX10.Name = "buttonX10";
			this.buttonX10.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(2);
			this.buttonX10.Size = new System.Drawing.Size(39, 36);
			this.buttonX10.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX10.TabIndex = 1034;
			this.buttonX10.ThemeAware = true;
			this.buttonX10.Click += new System.EventHandler(buttonX10_Click);
			this.buttonX4.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX4.BackColor = System.Drawing.Color.Transparent;
			this.buttonX4.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
			this.buttonX4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX4.Image = (System.Drawing.Image)resources.GetObject("buttonX4.Image");
			this.buttonX4.Location = new System.Drawing.Point(246, 33);
			this.buttonX4.Name = "buttonX4";
			this.buttonX4.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(2);
			this.buttonX4.Size = new System.Drawing.Size(39, 36);
			this.buttonX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX4.TabIndex = 1033;
			this.buttonX4.ThemeAware = true;
			this.buttonX4.Click += new System.EventHandler(buttonX4_Click_2);
			this.lblPage.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel3.SetColumnSpan(this.lblPage, 2);
			this.lblPage.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.lblPage.Location = new System.Drawing.Point(101, 30);
			this.lblPage.Name = "lblPage";
			this.lblPage.Size = new System.Drawing.Size(139, 42);
			this.lblPage.TabIndex = 1035;
			this.lblPage.Text = "0 / 0";
			this.lblPage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.buttonX13.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX13.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX13.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX13.Image = (System.Drawing.Image)resources.GetObject("buttonX13.Image");
			this.buttonX13.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX13.ImageTextSpacing = 5;
			this.buttonX13.Location = new System.Drawing.Point(334, 33);
			this.buttonX13.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX13.Name = "buttonX13";
			this.buttonX13.Size = new System.Drawing.Size(118, 36);
			this.buttonX13.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX13.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX13.TabIndex = 25;
			this.buttonX13.Text = "تحديث";
			this.buttonX13.Click += new System.EventHandler(buttonX13_Click);
			this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX1.Image = (System.Drawing.Image)resources.GetObject("buttonX1.Image");
			this.buttonX1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX1.ImageTextSpacing = 5;
			this.buttonX1.Location = new System.Drawing.Point(458, 33);
			this.buttonX1.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.buttonX1.Name = "buttonX1";
			this.buttonX1.Size = new System.Drawing.Size(159, 36);
			this.buttonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.VS2005;
			this.buttonX1.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX1.TabIndex = 5;
			this.buttonX1.Text = "قيد جديد";
			this.buttonX1.Click += new System.EventHandler(buttonX1_Click);
			this.chkDepit.AutoSize = true;
			this.chkDepit.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkDepit.Checked = true;
			this.tableLayoutPanel3.SetColumnSpan(this.chkDepit, 3);
			this.chkDepit.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.chkDepit.Location = new System.Drawing.Point(162, 10);
			this.chkDepit.Name = "chkDepit";
			this.chkDepit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.chkDepit.Size = new System.Drawing.Size(168, 17);
			this.chkDepit.TabIndex = 0;
			this.chkDepit.TabStop = true;
			this.chkDepit.Text = "عرض القيود المرحلة";
			this.chkDepit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkDepit.UseVisualStyleBackColor = true;
			this.chkNotDepit.AutoSize = true;
			this.chkNotDepit.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel3.SetColumnSpan(this.chkNotDepit, 2);
			this.chkNotDepit.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.chkNotDepit.Location = new System.Drawing.Point(56, 10);
			this.chkNotDepit.Name = "chkNotDepit";
			this.chkNotDepit.Size = new System.Drawing.Size(100, 17);
			this.chkNotDepit.TabIndex = 0;
			this.chkNotDepit.Text = "عرض الغير مرحلة";
			this.chkNotDepit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkNotDepit.UseVisualStyleBackColor = true;
			this.btnAdd.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnAdd.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnAdd.Enabled = false;
			this.btnAdd.Image = (System.Drawing.Image)resources.GetObject("btnAdd.Image");
			this.btnAdd.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnAdd.ImageTextSpacing = 5;
			this.btnAdd.Location = new System.Drawing.Point(987, 274);
			this.btnAdd.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(110, 34);
			this.btnAdd.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnAdd.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnAdd.TabIndex = 5;
			this.btnAdd.Text = "اضافة";
			this.btnAdd.Click += new System.EventHandler(btnAdd_Click);
			this.btnEdit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnEdit.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnEdit.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnEdit.Enabled = false;
			this.btnEdit.Image = (System.Drawing.Image)resources.GetObject("btnEdit.Image");
			this.btnEdit.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnEdit.ImageTextSpacing = 5;
			this.btnEdit.Location = new System.Drawing.Point(865, 274);
			this.btnEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnEdit.Name = "btnEdit";
			this.btnEdit.Size = new System.Drawing.Size(120, 34);
			this.btnEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnEdit.TabIndex = 6;
			this.btnEdit.Text = "تعديل";
			this.btnEdit.Click += new System.EventHandler(btnEdit_Click);
			this.btnSend.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnSend.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnSend.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnSend.Enabled = false;
			this.btnSend.Image = (System.Drawing.Image)resources.GetObject("btnSend.Image");
			this.btnSend.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnSend.ImageTextSpacing = 5;
			this.btnSend.Location = new System.Drawing.Point(987, 133);
			this.btnSend.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnSend.Name = "btnSend";
			this.btnSend.Size = new System.Drawing.Size(110, 34);
			this.btnSend.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnSend.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnSend.TabIndex = 11;
			this.btnSend.Text = "ترحيل";
			this.btnSend.Click += new System.EventHandler(btnSend_Click);
			this.btnUnSend.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnUnSend.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnUnSend.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnUnSend.Enabled = false;
			this.btnUnSend.Image = (System.Drawing.Image)resources.GetObject("btnUnSend.Image");
			this.btnUnSend.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnUnSend.ImageTextSpacing = 5;
			this.btnUnSend.Location = new System.Drawing.Point(865, 133);
			this.btnUnSend.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnUnSend.Name = "btnUnSend";
			this.btnUnSend.Size = new System.Drawing.Size(120, 34);
			this.btnUnSend.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnUnSend.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnUnSend.TabIndex = 12;
			this.btnUnSend.Text = "الغاء الترحيل";
			this.btnUnSend.Click += new System.EventHandler(btnUnSend_Click);
			this.btnPrint.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPrint.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPrint.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnPrint.Enabled = false;
			this.btnPrint.Image = (System.Drawing.Image)resources.GetObject("btnPrint.Image");
			this.btnPrint.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPrint.ImageTextSpacing = 5;
			this.btnPrint.Location = new System.Drawing.Point(742, 133);
			this.btnPrint.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPrint.Name = "btnPrint";
			this.btnPrint.Size = new System.Drawing.Size(121, 34);
			this.btnPrint.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPrint.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPrint.TabIndex = 13;
			this.btnPrint.Text = "طباعة";
			this.btnPrint.Click += new System.EventHandler(btnPrint_Click);
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new System.Drawing.Point(1101, 249);
			this.label1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(70, 22);
			this.label1.TabIndex = 17;
			this.label1.Text = "ملاحظات";
			this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtnotes.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.SetColumnSpan(this.txtnotes, 5);
			this.txtnotes.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtnotes.Enabled = false;
			this.txtnotes.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtnotes.Location = new System.Drawing.Point(476, 245);
			this.txtnotes.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtnotes.Multiline = true;
			this.txtnotes.Name = "txtnotes";
			this.txtnotes.Size = new System.Drawing.Size(619, 25);
			this.txtnotes.TabIndex = 4;
			this.txtnotes.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.btnRemoveAll.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnRemoveAll.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.btnRemoveAll, 2);
			this.btnRemoveAll.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnRemoveAll.Enabled = false;
			this.btnRemoveAll.Image = (System.Drawing.Image)resources.GetObject("btnRemoveAll.Image");
			this.btnRemoveAll.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnRemoveAll.ImageTextSpacing = 5;
			this.btnRemoveAll.Location = new System.Drawing.Point(474, 133);
			this.btnRemoveAll.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnRemoveAll.Name = "btnRemoveAll";
			this.btnRemoveAll.Size = new System.Drawing.Size(266, 34);
			this.btnRemoveAll.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnRemoveAll.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnRemoveAll.TabIndex = 14;
			this.btnRemoveAll.Text = "الغاء القيد";
			this.btnRemoveAll.Click += new System.EventHandler(btnRemoveAll_Click);
			this.btnClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.btnClose, 2);
			this.btnClose.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnClose.Image = dataAcess.Properties.Resources.close;
			this.btnClose.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnClose.ImageTextSpacing = 5;
			this.btnClose.Location = new System.Drawing.Point(474, 274);
			this.btnClose.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(266, 34);
			this.btnClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnClose.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnClose.TabIndex = 8;
			this.btnClose.Text = "خروج";
			this.btnClose.Click += new System.EventHandler(btnClose_Click_1);
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new System.Drawing.Point(644, 81);
			this.label6.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(94, 25);
			this.label6.TabIndex = 17;
			this.label6.Text = "حالة القيد";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbSend.DisplayMember = "Text";
			this.cmbSend.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbSend.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbSend.Enabled = false;
			this.cmbSend.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbSend.FocusHighlightEnabled = true;
			this.cmbSend.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbSend.FormattingEnabled = true;
			this.cmbSend.ItemHeight = 18;
			this.cmbSend.Location = new System.Drawing.Point(476, 81);
			this.cmbSend.Margin = new System.Windows.Forms.Padding(3, 3, 3, 1);
			this.cmbSend.Name = "cmbSend";
			this.cmbSend.Size = new System.Drawing.Size(162, 24);
			this.cmbSend.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbSend.TabIndex = 10;
			this.cmbSend.SelectedIndexChanged += new System.EventHandler(cmbSend_SelectedIndexChanged);
			this.cmbSend.TextChanged += new System.EventHandler(cmbSend_TextChanged);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1174, 519);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Controls.Add(this.panelEx2);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmFirstAmounts";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "شاشة العملات";
			base.Shown += new System.EventHandler(frmFirstAmounts_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).EndInit();
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			this.tableLayoutPanel3.ResumeLayout(false);
			this.tableLayoutPanel3.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
