using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using dataAcess.Reports;
using dataAcess.classes;
using dataAcess.models;
using dataAcess.queries;

namespace dataAcess.forms
{
	public partial class frmSpending : BaseForm, dataAcess.Presentation.IRecordPageHost, IHostedFormPermissionOwner
	{
		public override bool OpenStatementDocument(dataAcess.Presentation.StatementDocument document)
		{
			if (document.Date.HasValue) dtpShow.Value = document.Date.Value;
			if (document.EntryId <= 0) return false;
			referesh(entryId: document.EntryId);
			if (!dataAcess.Presentation.StatementDocuments.SelectRow(dgv, "EntryID", document.EntryId)) return false;
			voucherBindings.ShowCurrentRecord();
			select();
			return EntryID == document.EntryId.ToString(System.Globalization.CultureInfo.InvariantCulture);
		}

		private DataTable dtsd = new DataTable();

		private string rowsIndex = "-1";

		private string cellValues = "";

		private string cellsNewValues = "";

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private events ev = new events();

		private string EntryID = "";

		private string AllQuery;

		private DateTime selectedDate;

		private DataTable dtViews = new DataTable();

		private bool cellClick;

		private int rowIndex = -1;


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

		private Label label11;

		private Label label12;

		private TextBox txtNumber;

		private ComboBoxEx cmbBranch;

		private TextBox txtNote;

		private Label label7;

		private TextBox txtMnawlat;

		private ButtonX btnAdd;

		private ButtonX btnEdit;

		private ButtonX btnSearch;

		private ButtonX btnRefersh;

		private ImageList imageList1;

		private ComboBoxEx cmbCurrencies;

		private TextBox txtAmount;

		private ComboBoxEx cmbFund;

		private ComboBoxEx cmbAccount;

		private ButtonX buttonX1;

		private DateTimePicker dtpDate;

		private CheckBox chkUser;

		private DateTimePicker dtpShow;

		private ComboBoxEx cmbShowType;

		private Label label5;

		private Label label2;

		public frmSpending()
		{
			using (Presentation.FormOpeningTiming.Measure("Spending InitializeComponent")) InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, () => referesh(), dgv);
			events.addFocus(txtNumber);
			events.addFocus(txtNote);
			events.addFocus(txtMnawlat);
			events.addFocus(txtAmount);
		}

		public override bool ReuseManagedTab => true;

		public override void PrepareManagedOpen(bool reopening)
		{
			if (!reopening) return;
			using var timing = Presentation.FormOpeningTiming.Measure("Spending reopen data");
			initial(onlyIfChanged: true);
			cmbShowType.SelectedIndex = cmbShowType.Items.Count > 0 ? 0 : -1;
			dtpShow.Value = DateTime.Today;
			dtpDate.Value = DateTime.Today;
			cmbCurrencies.SelectedIndex = cmbCurrencies.Items.Count > 0 ? 0 : -1;
			view.Filter.Date.ResetText();
			view.EntryDate.ResetText();
			initialClass.chkUserPerm(chkUser);
			clear();
		}

		public override Task RefreshManagedOpenAsync(bool reopening, CancellationToken cancellationToken) =>
			reopening ? FocusManagedEditorAsync(view.Amount, cancellationToken) : Task.CompletedTask;

		public override void ReleaseManagedData()
		{
			voucherBindings.OpeningRecords.Cancel();
			dgv.DataSource = null;
			dtViews.Dispose();
			dtViews = new DataTable();
			dtsd.Dispose();
			dtsd = new DataTable();
			clear();
		}

		private void initial(bool onlyIfChanged = false)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			using (Presentation.FormOpeningTiming.Measure("Spending catalog binding"))
			{
				voucherBindings.BindCatalogs(() =>
				{
					dataClass.ComboboxAccounts(ref cmbAccount, autoCompale: false, allowedPermissions: new[] { AccountVisibility.Debit });
					dataClass.ComboboxCurrencies(ref cmbCurrencies, autoCompale: false);
					dataClass.ComboboxFunds(ref cmbFund, autoCompale: false);
				}, onlyIfChanged);
			}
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

		private void frm_RecivingFound_Load(object sender, EventArgs e)
		{
		}

		private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
		{
			ev.justNumber(sender, e);
		}

		private void cmbShowType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private bool checkValues(bool idEdite = false)
		{
			if (idEdite)
			{
				if (!msg.questionMsg("هل ترغب في تعديل بيانات السجل المحدد؟"))
				{
					return false;
				}
				if (EntryID == "" || EntryID == "0")
				{
					msg.errorMsg("يجب تحديد سجل لتعديله");
					return false;
				}
			}
			if (!events.checkNumberTextbox(ref txtAmount, "المبلغ"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbCurrencies, "العملة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbFund, "الصندوق"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbAccount, "الحساب"))
			{
				return false;
			}
			if (idEdite)
			{
				if (selectedDate.Date != dtpDate.Value.Date && !msg.questionWarningMsg("انت على وشك الاضافة بتاريخ مختلف هل ترغب بالاضافة على اية حال؟"))
				{
					return false;
				}
				AllQuery = updateQuery.q1_declareAll(EntryID);
				AllQuery += updateQuery.q2_updateEntries(dtpDate.Value, txtNote.Text);
				AllQuery += updateQuery.q3_updateDoc(string.Concat("update tblSpending set PayAmount=convert(float,", dataTypes.getDouble(txtAmount.Text), "),PayCurrencyID=", cmbCurrencies.SelectedValue, ",AccountAmount=convert(float,", dataTypes.getDouble(txtAmount.Text), "),AccountCurrencyID=", cmbCurrencies.SelectedValue, ",FromAccountID=", cmbAccount.SelectedValue, ",TheDate=", dataTypes.dataBaseDateFormat(dtpDate.Value), ",Notes='", txtNote.Text, "',Monawalat='", txtMnawlat.Text, "',ToAccountID=", cmbFund.SelectedValue, ",UserID=", clsSettings.userID, ",EnterTime='", BusinessDate.SqlTimestamp(DateTime.Now), "',TheYear=", dtpDate.Value.Date.Year.ToString(System.Globalization.CultureInfo.InvariantCulture), " "));
				AllQuery += updateQuery.q5_updateDaeenEntriesDetails(txtAmount.Text, cmbCurrencies.SelectedValue.ToString(), dataClass.dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), cmbFund.SelectedValue.ToString(), "صرف من حساب " + cmbAccount.Text + ((txtMnawlat.Text.Trim() != "") ? (" مناولة " + txtMnawlat.Text) : "") + " " + txtNote.Text);
				AllQuery += updateQuery.q5_updateMadeenEntriesDetails(txtAmount.Text, cmbCurrencies.SelectedValue.ToString(), dataClass.dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), cmbAccount.SelectedValue.ToString(), "صرف من حسابكم " + ((txtMnawlat.Text.Trim() != "") ? (" مناولة " + txtMnawlat.Text) : "") + " " + txtNote.Text);
				AllQuery += updateQuery.q6_end();
				return true;
			}
			if (DateTime.Now.Date != dtpDate.Value.Date && !msg.questionWarningMsg("انت على وشك الاضافة بتاريخ مختلف هل ترغب بالاضافة على اية حال؟"))
			{
				return false;
			}
			if (txtNumber.Text.Trim() != "" && txtNumber.Text.Trim() != "0" && !msg.questionWarningMsg("قد يكون هذا السند مضاف مسبقا\u064b هل ترغب بالاضافة على اية حال؟"))
			{
				return false;
			}
			AllQuery = insertQuery.q1_declareAll();
			AllQuery += insertQuery.q2_insertEntries("صرف عملاء", dtpDate.Value, txtNote.Text);
			AllQuery += insertQuery.q3_insertDoc("tblSpending", string.Concat("insert into tblSpending (TheNumber,ThePay,PayAmount,PayCurrencyID,AccountAmount,AccountCurrencyID,FromAccountID,TheDate,Notes,Monawalat,ToAccountID,ChequeNumber,ChequeDate,ChequeBank,UserID,Prints,EnterTime,EntryID,TheYear) values(@EntryID,'نقدا\u064b',convert(float,", dataTypes.getDouble(txtAmount.Text), "),", cmbCurrencies.SelectedValue, ",convert(float,", dataTypes.getDouble(txtAmount.Text), "),", cmbCurrencies.SelectedValue, ",", cmbAccount.SelectedValue, ",", dataTypes.dataBaseDateFormat(dtpDate.Value), ",'", txtNote.Text, "','", txtMnawlat.Text, "',", cmbFund.SelectedValue, ",'','','',", clsSettings.userID, ",0,'", BusinessDate.SqlTimestamp(DateTime.Now), "',@EntryID,", dtpDate.Value.Date.Year.ToString(System.Globalization.CultureInfo.InvariantCulture), ") "));
			AllQuery += insertQuery.q4_updateEntries();
			AllQuery += insertQuery.q5_insertDaeenEntriesDetails(txtAmount.Text, cmbCurrencies.SelectedValue.ToString(), dataClass.dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), cmbFund.SelectedValue.ToString(), "صرف من حساب " + cmbAccount.Text + ((txtMnawlat.Text.Trim() != "") ? (" مناولة " + txtMnawlat.Text) : "") + " " + txtNote.Text);
			AllQuery += insertQuery.q5_insertMadeenEntriesDetails(txtAmount.Text, cmbCurrencies.SelectedValue.ToString(), dataClass.dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), cmbAccount.SelectedValue.ToString(), "صرف من حسابكم " + ((txtMnawlat.Text.Trim() != "") ? (" مناولة " + txtMnawlat.Text) : "") + " " + txtNote.Text);
			AllQuery += insertQuery.q7_end();
			return true;
		}

		private string DebitPlan()
		{
			string rate=dataClass.dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString();
			return AccountCeilingPosting.CurrencyLine(cmbAccount.SelectedValue.ToString(),txtAmount.Text,rate,-1)
				+AccountCeilingPosting.CurrencyLine(cmbFund.SelectedValue.ToString(),txtAmount.Text,rate,1);
		}

		private void referesh(bool isInsert = false, long entryId = 0)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			voucherBindings.OpeningRecords.Cancel();
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			if (isInsert && dtViews.Columns.Count > 1)
			{
				dtViews.Merge(Requests.getData("SELECT top 1 dbo.tblSpending.id AS الرقم, dbo.tblSpending.ThePay AS الصرف,CONVERT(varchar(64), (CAST(abs(tblSpending.PayAmount) AS decimal(38,18)))) AS [مبلغ الصرف], dbo.tblCurrencies.CurrencyName AS [عملة الصرف],CONVERT(varchar(64), (CAST(abs(tblSpending.AccountAmount) AS decimal(38,18)))) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب], dbo.tblAccounts.AccountName AS [اسم الحساب],tblEntries.TheDate AS التاريخ, dbo.tblSpending.Notes AS ملاحظات, dbo.tblSpending.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblUsers.UserName AS المستخدم, dbo.tblSpending.Prints AS الطبعات, dbo.tblSpending.EnterTime AS [وقت الإدخال],tblSpending.EntryID,dbo.tblAccounts.AccountNumber AS PrintAccountNumber FROM dbo.tblSpending INNER JOIN dbo.tblCurrencies ON dbo.tblSpending.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSpending.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN dbo.tblAccounts ON dbo.tblSpending.FromAccountID = dbo.tblAccounts.ID INNER JOIN dbo.tblAccounts tblAccounts_1 ON dbo.tblSpending.ToAccountID = tblAccounts_1.ID INNER JOIN dbo.tblUsers ON dbo.tblSpending.UserID = dbo.tblUsers.ID, tblentries where tblSpending.EntryID=tblentries.id and tblSpending.UserID=" + clsSettings.userID + " order by tblSpending.id desc"));
				clear();
				return;
			}
			BindRecords(Requests.getData(RecordsQuery(entryId)));
			clear();
		}

		private string RecordsQuery(long entryId = 0) => "SELECT dbo.tblSpending.id AS الرقم, dbo.tblSpending.ThePay AS الصرف,CONVERT(varchar(64), (CAST(abs(tblSpending.PayAmount) AS decimal(38,18))))  AS [مبلغ الصرف], dbo.tblCurrencies.CurrencyName AS [عملة الصرف], CONVERT(varchar(64), (CAST(abs(tblSpending.AccountAmount) AS decimal(38,18)))) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب], dbo.tblAccounts.AccountName AS [اسم الحساب],tblEntries. TheDate AS التاريخ, dbo.tblSpending.Notes AS ملاحظات, dbo.tblSpending.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblUsers.UserName AS المستخدم, dbo.tblSpending.Prints AS الطبعات, dbo.tblSpending.EnterTime AS [وقت الإدخال],tblSpending.EntryID,dbo.tblAccounts.AccountNumber AS PrintAccountNumber FROM dbo.tblSpending INNER JOIN dbo.tblCurrencies ON dbo.tblSpending.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSpending.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN dbo.tblAccounts ON dbo.tblSpending.fromAccountID = dbo.tblAccounts.ID INNER JOIN dbo.tblAccounts tblAccounts_1 ON dbo.tblSpending.ToAccountID = tblAccounts_1.ID INNER JOIN dbo.tblUsers ON dbo.tblSpending.UserID = dbo.tblUsers.ID, tblentries where  tblSpending.EntryID=tblentries.id and tblSpending.id<>0 " + (chkUser.Checked ? ("and tblSpending.UserID=" + clsSettings.userID + " ") : "") + (dtpShow.Enabled ? (" and " + ReportDateRange.Day(dtpShow.Value).Predicate("tblentries.TheDate") + " ") : "") + (entryId > 0 ? " and tblSpending.EntryID=" + entryId.ToString(System.Globalization.CultureInfo.InvariantCulture) : "") + " order by tblSpending.id desc";

		private void BindRecords(DataTable records)
		{
			dtViews = records;
			using (Presentation.FormOpeningTiming.Measure("Spending bind ledger")) dgv.DataSource = dtViews;
			if (dgv.Columns.Contains("وقت الإدخال"))
			{
				dgv.Columns["وقت الإدخال"].Width = 150;
				dgv.Columns["EntryID"].Visible = false;
				if (dgv.Columns.Contains("PrintAccountNumber")) dgv.Columns["PrintAccountNumber"].Visible = false;
				dgv.Columns["ملاحظات"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			}
			if (dgv.Columns.Contains("التاريخ"))
			{
				dgv.Columns["التاريخ"].DefaultCellStyle.Format = "dd/MM/yyyy";
			}
		}

		private void clear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			ButtonX buttonX = btnEdit;
			ButtonX buttonX2 = btnDelete;
			bool flag = (buttonX1.Enabled = false);
			bool enabled = (buttonX2.Enabled = flag);
			buttonX.Enabled = enabled;
			EntryID = "";
			txtAmount.Clear();
			txtMnawlat.Clear();
			txtNote.Clear();
			txtNumber.Clear();
			cmbAccount.SelectedIndex = -1;
			cmbAccount.Text = "";
			selectedDate = DateTime.Now.Date;
			dataClass.SelectDefaultFund(cmbFund);
			dataAcess.Presentation.NativeInputState.Focus(txtAmount);
			rowIndex = -1;
			voucherBindings.ClearSelection();
			if (view.IsVisible) view.Amount.Focus();
		}

		private async void btnRefersh_Click(object sender, EventArgs e)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			initial();
			clear();
			string query = RecordsQuery();
			await voucherBindings.OpeningRecords.LoadAsync(token => Requests.ReadOpeningRecordsAsync(query, token), records =>
			{
				using var pinnedFields = Presentation.EntryFieldPins.Preserve(this);
				BindRecords(records);
				voucherBindings.ClearSelection();
			});
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		private string getFormatedValues(DataGridViewCell cell)
		{
			if (cell.FormattedValue != null)
			{
				return cell.FormattedValue.ToString();
			}
			return "";
		}

		private void select()
		{
			if (dgv.Rows.Count > 1 && dgv.CurrentCell.RowIndex < dgv.Rows.Count - 1 && dgv.CurrentCell.RowIndex >= 0)
			{
				rowIndex = dgv.CurrentCell.RowIndex;
				EntryID = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells["EntryID"]);
				txtNumber.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[0]);
				txtAmount.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[2]);
				cmbCurrencies.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[3]);
				cmbAccount.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[6]);
				dtpDate.Value = getDateVaule(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[7]);
				txtNote.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[8]);
				txtMnawlat.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[9]);
				cmbFund.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[10]);
				selectedDate = dtpDate.Value.Date;
				ButtonX buttonX = btnEdit;
				ButtonX buttonX2 = btnDelete;
				bool flag = (buttonX1.Enabled = true);
				bool enabled = (buttonX2.Enabled = flag);
				buttonX.Enabled = enabled;
			}
			else
			{
				clear();
			}
		}

		private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (!cellClick)
			{
				select();
				cellClick = true;
			}
		}

		private void dgv_SelectionChanged(object sender, EventArgs e)
		{
			if (cellClick)
			{
				select();
			}
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			if (checkValues(idEdite: true))
			{
				string text = AccountCeilingPosting.RunBatch(AllQuery,Convert.ToInt64(EntryID),DebitPlan());
				if (text == "ok")
				{
					getNewValue();
					Requests.insertAll_intoHistory(dgv.CurrentRow.Cells[0].Value.ToString(), sender, "سند صرف عملاء", cellsNewValues, dgv, dtpDate.Value, cellValues);
					msg.infMsg("تمت العملية بنجاح", "تعديل");
					dtViews.Rows[rowIndex][2] = dataTypes.FormatNumber(dataTypes.getDouble(txtAmount.Text));
					dtViews.Rows[rowIndex][3] = cmbCurrencies.Text;
					dtViews.Rows[rowIndex][4] = dataTypes.FormatNumber(dataTypes.getDouble(txtAmount.Text));
					dtViews.Rows[rowIndex][5] = cmbCurrencies.Text;
					dtViews.Rows[rowIndex][6] = cmbAccount.Text;
					dtViews.Rows[rowIndex]["PrintAccountNumber"] = ((DataRowView)cmbAccount.SelectedItem)["accountNumber"];
					dtViews.Rows[rowIndex][7] = dtpDate.Value.Date;
					dtViews.Rows[rowIndex][8] = txtNote.Text;
					dtViews.Rows[rowIndex][9] = txtMnawlat.Text;
					dtViews.Rows[rowIndex][10] = cmbFund.Text;
					clear();
				}
				else
				{
					msg.errorMsg(text);
				}
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (EntryID == "" || EntryID == "0" || rowIndex < 0)
			{
				msg.errorMsg("يجب تحديد سجل بشكل صحيح");
			}
			else if (msg.questionMsg("هل ترغب في حذف السجل المحدد؟"))
			{
				string text = Requests.setDataWithTransaction("delete from tblSpending where entryID=" + EntryID + ";delete from tblEntries where id=" + EntryID + ";");
				Requests.insertAll_intoHistory(dgv.CurrentRow.Cells[0].Value.ToString(), sender, "سند صرف عملاء", cellsNewValues, dgv, dtpDate.Value);
				if (text.Contains("ok"))
				{
					dtViews.Rows.RemoveAt(rowIndex);
					msg.infMsg("تمت العملية بنجاح", "حذف");
				}
				else
				{
					msg.errorMsg(text);
				}
			}
		}

		public void getNewValue()
		{
			try
			{
				cellValues = "";
				for (int i = 0; i < dgv.Rows.Count - 1; i++)
				{
					if (dgv.Rows[i].Cells[0].Value.ToString().Equals(txtNumber.Text))
					{
						dtsd = new DataTable();
						dtsd = gets();
						rowsIndex = dgv.Rows[i].Cells[0].Value.ToString();
						cellsNewValues = dgv.Rows[i].Cells[0].Value.ToString();
						for (int j = 1; j < dgv.Columns.Count; j++)
						{
							cellValues = cellValues + "$" + dgv.Rows[i].Cells[j].Value;
							dgv.Rows[i].Cells[j].Value = dtsd.Rows[0][j];
							cellsNewValues = cellsNewValues + "$" + dtsd.Rows[0][j];
						}
						break;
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
				string query = " SELECT top 1 dbo.tblSpending.id AS الرقم, dbo.tblSpending.ThePay AS الصرف,CONVERT(varchar(64), (CAST(abs(tblSpending.PayAmount) AS decimal(38,18)))) AS [مبلغ الصرف], dbo.tblCurrencies.CurrencyName AS [عملة الصرف],CONVERT(varchar(64), (CAST(abs(tblSpending.AccountAmount) AS decimal(38,18)))) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب], dbo.tblAccounts.AccountName AS [اسم الحساب],tblEntries.TheDate AS التاريخ, dbo.tblSpending.Notes AS ملاحظات, dbo.tblSpending.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblUsers.UserName AS المستخدم, dbo.tblSpending.Prints AS الطبعات, dbo.tblSpending.EnterTime AS [وقت الإدخال],tblSpending.EntryID,dbo.tblAccounts.AccountNumber AS PrintAccountNumber FROM dbo.tblSpending INNER JOIN dbo.tblCurrencies ON dbo.tblSpending.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSpending.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN dbo.tblAccounts ON dbo.tblSpending.FromAccountID = dbo.tblAccounts.ID INNER JOIN dbo.tblAccounts tblAccounts_1 ON dbo.tblSpending.ToAccountID = tblAccounts_1.ID INNER JOIN dbo.tblUsers ON dbo.tblSpending.UserID = dbo.tblUsers.ID, tblentries where tblSpending.EntryID=tblentries.id and tblSpending.entryid=" + EntryID;
				dtsd = new DataTable();
				dtsd = Requests.getData(query);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return dtsd;
		}

		private void txtAmount_TextChanged(object sender, EventArgs e)
		{
			ev.tooltipShow(txtAmount, cmbCurrencies.Text);
		}

		private void buttonX1_Click(object sender, EventArgs e)
		{
			if (dgv.CurrentRow?.DataBoundItem is DataRowView record) PrintVoucher(record.Row);
		}

		public void prints(int rowIndex)
		{
			if (rowIndex >= 0 && rowIndex < dtViews.Rows.Count) PrintVoucher(dtViews.Rows[rowIndex]);
		}

		private void PrintVoucher(DataRow row)
		{
			try
			{
				VoucherNoticePrint.Preview(new[] { VoucherNoticePrint.Cash(row, true) }).Show();
			}
			catch (Exception ex) { MessageBox.Show(ex.Message); }
		}

		private void btnDelete_EnabledChanged(object sender, EventArgs e)
		{
		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			new frmSearch("SELECT  dbo.tblSpending.id AS الرقم, dbo.tblSpending.ThePay AS الدفع,CONVERT(varchar(64), (CAST(abs(tblSpending.PayAmount) AS decimal(38,18))))  AS [مبلغ الدفع], dbo.tblCurrencies.CurrencyName AS [عملة الدفع], CONVERT(varchar(64), (CAST(abs(tblSpending.AccountAmount) AS decimal(38,18)))) AS [مبلغ الحساب], tblCurrencies_1.CurrencyName AS [عملة الحساب], dbo.tblAccounts.AccountName AS [اسم الحساب], " + dataTypes.VoucherDateSql("dbo.tblSpending") + " AS التاريخ, dbo.tblSpending.Notes AS ملاحظات, dbo.tblSpending.Monawalat AS مناولة, tblAccounts_1.AccountName AS الصندوق, dbo.tblUsers.UserName AS المستخدم, dbo.tblSpending.Prints AS الطبعات, dbo.tblSpending.EnterTime AS [وقت الإدخال],tblSpending.EntryID,dbo.tblAccounts.AccountNumber AS PrintAccountNumber FROM dbo.tblSpending LEFT JOIN dbo.tblEntries AS journal ON journal.ID=dbo.tblSpending.EntryID INNER JOIN dbo.tblCurrencies ON dbo.tblSpending.PayCurrencyID = dbo.tblCurrencies.ID INNER JOIN dbo.tblCurrencies tblCurrencies_1 ON dbo.tblSpending.AccountCurrencyID = tblCurrencies_1.ID INNER JOIN dbo.tblAccounts ON dbo.tblSpending.FromAccountID = dbo.tblAccounts.ID INNER JOIN dbo.tblAccounts tblAccounts_1 ON dbo.tblSpending.ToAccountID = tblAccounts_1.ID INNER JOIN dbo.tblUsers ON dbo.tblSpending.UserID = dbo.tblUsers.ID order by id desc", ref dgv).ShowDialog();
		}

		private void frmSpending_Shown(object sender, EventArgs e)
		{
			view.Amount.Focus();
		}

		private void frmSpending_Load(object sender, EventArgs e)
		{
			dataClass.ComboboxShowType(ref cmbShowType, ref dtpShow);
			initial();
			initialClass.chkUserPerm(chkUser);
			applayPermissions.getFormPermission(this);
			clear();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			if (checkValues())
			{
				string text = AccountCeilingPosting.RunBatch(AllQuery,0,DebitPlan());
				if (text == "ok")
				{
					referesh(isInsert: true);
				}
				else
				{
					msg.errorMsg(text);
				}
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dataAcess.forms.frmSpending));
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.label5 = new System.Windows.Forms.Label();
			this.txtAmount = new System.Windows.Forms.TextBox();
			this.dgv = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.label1 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.buttonX5 = new DevComponents.DotNetBar.ButtonX();
			this.label10 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.txtNumber = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.btnDelete = new DevComponents.DotNetBar.ButtonX();
			this.btnAdd = new DevComponents.DotNetBar.ButtonX();
			this.btnEdit = new DevComponents.DotNetBar.ButtonX();
			this.cmbCurrencies = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbFund = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbBranch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btnClose = new DevComponents.DotNetBar.ButtonX();
			this.btnRefersh = new DevComponents.DotNetBar.ButtonX();
			this.dtpDate = new System.Windows.Forms.DateTimePicker();
			this.chkUser = new System.Windows.Forms.CheckBox();
			this.dtpShow = new System.Windows.Forms.DateTimePicker();
			this.cmbShowType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label11 = new System.Windows.Forms.Label();
			this.txtNote = new System.Windows.Forms.TextBox();
			this.txtMnawlat = new System.Windows.Forms.TextBox();
			this.btnSearch = new DevComponents.DotNetBar.ButtonX();
			this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
			this.label2 = new System.Windows.Forms.Label();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv).BeginInit();
			this.panelEx1.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.ColumnCount = 9;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.Controls.Add(this.label5, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.txtAmount, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.dgv, 0, 9);
			this.tableLayoutPanel1.Controls.Add(this.label1, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.label3, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.label6, 5, 3);
			this.tableLayoutPanel1.Controls.Add(this.panelEx1, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.label10, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.label4, 5, 2);
			this.tableLayoutPanel1.Controls.Add(this.label12, 5, 1);
			this.tableLayoutPanel1.Controls.Add(this.txtNumber, 6, 1);
			this.tableLayoutPanel1.Controls.Add(this.label7, 5, 5);
			this.tableLayoutPanel1.Controls.Add(this.btnDelete, 3, 7);
			this.tableLayoutPanel1.Controls.Add(this.btnAdd, 2, 7);
			this.tableLayoutPanel1.Controls.Add(this.btnEdit, 4, 7);
			this.tableLayoutPanel1.Controls.Add(this.cmbCurrencies, 4, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbFund, 2, 2);
			this.tableLayoutPanel1.Controls.Add(this.cmbAccount, 2, 3);
			this.tableLayoutPanel1.Controls.Add(this.cmbBranch, 6, 3);
			this.tableLayoutPanel1.Controls.Add(this.btnClose, 7, 7);
			this.tableLayoutPanel1.Controls.Add(this.btnRefersh, 5, 8);
			this.tableLayoutPanel1.Controls.Add(this.dtpDate, 6, 2);
			this.tableLayoutPanel1.Controls.Add(this.chkUser, 4, 8);
			this.tableLayoutPanel1.Controls.Add(this.dtpShow, 3, 8);
			this.tableLayoutPanel1.Controls.Add(this.cmbShowType, 2, 8);
			this.tableLayoutPanel1.Controls.Add(this.label11, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.txtNote, 2, 5);
			this.tableLayoutPanel1.Controls.Add(this.txtMnawlat, 6, 5);
			this.tableLayoutPanel1.Controls.Add(this.btnSearch, 7, 8);
			this.tableLayoutPanel1.Controls.Add(this.buttonX1, 5, 7);
			this.tableLayoutPanel1.Controls.Add(this.label2, 8, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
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
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1077, 368);
			this.tableLayoutPanel1.TabIndex = 0;
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Tahoma", 6f, System.Drawing.FontStyle.Bold);
			this.label5.ForeColor = System.Drawing.Color.Transparent;
			this.label5.Location = new System.Drawing.Point(895, 0);
			this.label5.Margin = new System.Windows.Forms.Padding(0, 0, 1, 0);
			this.label5.Name = "label5";
			this.tableLayoutPanel1.SetRowSpan(this.label5, 9);
			this.label5.Size = new System.Drawing.Size(182, 233);
			this.label5.TabIndex = 1033;
			this.label5.Text = ".";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtAmount, 2);
			this.txtAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAmount.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtAmount.Location = new System.Drawing.Point(605, 40);
			this.txtAmount.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.txtAmount.Name = "txtAmount";
			this.txtAmount.Size = new System.Drawing.Size(197, 22);
			this.txtAmount.TabIndex = 0;
			this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtAmount.TextChanged += new System.EventHandler(txtAmount_TextChanged);
			this.txtAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtAmount_KeyPress);
			this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgv.BackgroundColor = System.Drawing.Color.White;
			this.dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv.ColumnHeadersHeight = 22;
			this.tableLayoutPanel1.SetColumnSpan(this.dgv, 9);
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv.EnableHeadersVisualStyles = false;
			this.dgv.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv.Location = new System.Drawing.Point(3, 233);
			this.dgv.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgv.Name = "dgv";
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv.Size = new System.Drawing.Size(1071, 132);
			this.dgv.TabIndex = 15;
			this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_CellClick);
			this.dgv.SelectionChanged += new System.EventHandler(dgv_SelectionChanged);
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label1.Location = new System.Drawing.Point(805, 63);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(86, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "الصندوق";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label3.Location = new System.Drawing.Point(805, 86);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(86, 23);
			this.label3.TabIndex = 0;
			this.label3.Text = "صرف من حساب";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label6.Location = new System.Drawing.Point(450, 86);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(54, 23);
			this.label6.TabIndex = 0;
			this.label6.Text = "الفرع";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx1, 7);
			this.panelEx1.Controls.Add(this.buttonX5);
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx1.Font = new System.Drawing.Font("Tahoma", 10f);
			this.panelEx1.Location = new System.Drawing.Point(184, 0);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(710, 39);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 90;
			this.panelEx1.TabIndex = 1031;
			this.panelEx1.Text = "سند صرف نقد";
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
			this.label10.Location = new System.Drawing.Point(805, 39);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(86, 24);
			this.label10.TabIndex = 0;
			this.label10.Text = "المبلغ";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label4.Location = new System.Drawing.Point(450, 63);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(54, 23);
			this.label4.TabIndex = 0;
			this.label4.Text = "التاريخ";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label12.Location = new System.Drawing.Point(450, 39);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(54, 24);
			this.label12.TabIndex = 0;
			this.label12.Text = "رقم السند";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtNumber, 2);
			this.txtNumber.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtNumber.Enabled = false;
			this.txtNumber.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtNumber.Location = new System.Drawing.Point(186, 41);
			this.txtNumber.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
			this.txtNumber.Name = "txtNumber";
			this.txtNumber.Size = new System.Drawing.Size(261, 22);
			this.txtNumber.TabIndex = 1;
			this.txtNumber.TabStop = false;
			this.txtNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label7.Location = new System.Drawing.Point(450, 109);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(54, 23);
			this.label7.TabIndex = 0;
			this.label7.Text = "مناولة";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnDelete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnDelete.Enabled = false;
			this.btnDelete.Image = (System.Drawing.Image)resources.GetObject("btnDelete.Image");
			this.btnDelete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnDelete.ImageTextSpacing = 5;
			this.btnDelete.Location = new System.Drawing.Point(605, 166);
			this.btnDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(94, 29);
			this.btnDelete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnDelete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnDelete.TabIndex = 9;
			this.btnDelete.Text = "حذف";
			this.btnDelete.EnabledChanged += new System.EventHandler(btnDelete_EnabledChanged);
			this.btnDelete.Click += new System.EventHandler(btnDelete_Click);
			this.btnAdd.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnAdd.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnAdd.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnAdd.Image = (System.Drawing.Image)resources.GetObject("btnAdd.Image");
			this.btnAdd.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnAdd.ImageTextSpacing = 5;
			this.btnAdd.Location = new System.Drawing.Point(701, 166);
			this.btnAdd.Margin = new System.Windows.Forms.Padding(0, 3, 1, 3);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(101, 29);
			this.btnAdd.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnAdd.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnAdd.TabIndex = 8;
			this.btnAdd.Text = "اضافة";
			this.btnAdd.Click += new System.EventHandler(btnAdd_Click);
			this.btnEdit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnEdit.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnEdit.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnEdit.Enabled = false;
			this.btnEdit.Image = (System.Drawing.Image)resources.GetObject("btnEdit.Image");
			this.btnEdit.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnEdit.ImageTextSpacing = 5;
			this.btnEdit.Location = new System.Drawing.Point(508, 166);
			this.btnEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnEdit.Name = "btnEdit";
			this.btnEdit.Size = new System.Drawing.Size(95, 29);
			this.btnEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnEdit.TabIndex = 10;
			this.btnEdit.Text = "تعديل";
			this.btnEdit.Click += new System.EventHandler(btnEdit_Click);
			this.cmbCurrencies.DisplayMember = "Text";
			this.cmbCurrencies.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbCurrencies.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbCurrencies.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbCurrencies.FocusHighlightEnabled = true;
			this.cmbCurrencies.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbCurrencies.FormattingEnabled = true;
			this.cmbCurrencies.ItemHeight = 16;
			this.cmbCurrencies.Location = new System.Drawing.Point(509, 40);
			this.cmbCurrencies.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.cmbCurrencies.Name = "cmbCurrencies";
			this.cmbCurrencies.Size = new System.Drawing.Size(95, 22);
			this.cmbCurrencies.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbCurrencies.TabIndex = 1;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbFund, 3);
			this.cmbFund.DisplayMember = "Text";
			this.cmbFund.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbFund.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbFund.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbFund.FocusHighlightEnabled = true;
			this.cmbFund.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbFund.FormattingEnabled = true;
			this.cmbFund.Location = new System.Drawing.Point(509, 64);
			this.cmbFund.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.cmbFund.Name = "cmbFund";
			this.cmbFund.Size = new System.Drawing.Size(293, 22);
			this.cmbFund.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbFund.TabIndex = 2;
			this.cmbFund.TabStop = false;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbAccount, 3);
			this.cmbAccount.DisplayMember = "Text";
			this.cmbAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbAccount.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbAccount.FocusHighlightEnabled = true;
			this.cmbAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbAccount.FormattingEnabled = true;
			this.cmbAccount.Location = new System.Drawing.Point(509, 87);
			this.cmbAccount.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.cmbAccount.Name = "cmbAccount";
			this.cmbAccount.Size = new System.Drawing.Size(293, 22);
			this.cmbAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbAccount.TabIndex = 3;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbBranch, 2);
			this.cmbBranch.DisplayMember = "Text";
			this.cmbBranch.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbBranch.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbBranch.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbBranch.FocusHighlightEnabled = true;
			this.cmbBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbBranch.FormattingEnabled = true;
			this.cmbBranch.ItemHeight = 16;
			this.cmbBranch.Location = new System.Drawing.Point(186, 87);
			this.cmbBranch.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.cmbBranch.Enabled = false;
			this.cmbBranch.Name = "cmbBranch";
			this.cmbBranch.Size = new System.Drawing.Size(261, 22);
			this.cmbBranch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbBranch.TabIndex = 16;
			this.btnClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnClose.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnClose.Image = (System.Drawing.Image)resources.GetObject("btnClose.Image");
			this.btnClose.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnClose.ImageTextSpacing = 5;
			this.btnClose.Location = new System.Drawing.Point(186, 166);
			this.btnClose.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(159, 29);
			this.btnClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnClose.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnClose.TabIndex = 15;
			this.btnClose.Text = "خــــروج";
			this.btnClose.Click += new System.EventHandler(btnClose_Click);
			this.btnRefersh.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnRefersh.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.btnRefersh, 2);
			this.btnRefersh.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnRefersh.Image = (System.Drawing.Image)resources.GetObject("btnRefersh.Image");
			this.btnRefersh.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnRefersh.ImageTextSpacing = 5;
			this.btnRefersh.Location = new System.Drawing.Point(347, 201);
			this.btnRefersh.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnRefersh.Name = "btnRefersh";
			this.btnRefersh.Size = new System.Drawing.Size(159, 29);
			this.btnRefersh.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnRefersh.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnRefersh.TabIndex = 12;
			this.btnRefersh.Text = "تحديث";
			this.btnRefersh.Click += new System.EventHandler(btnRefersh_Click);
			this.tableLayoutPanel1.SetColumnSpan(this.dtpDate, 2);
			this.dtpDate.CustomFormat = "dd/MM/yyyy";
			this.dtpDate.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtpDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpDate.Location = new System.Drawing.Point(186, 63);
			this.dtpDate.Margin = new System.Windows.Forms.Padding(0, 0, 2, 0);
			this.dtpDate.Name = "dtpDate";
			this.dtpDate.Size = new System.Drawing.Size(261, 21);
			this.dtpDate.TabIndex = 6;
			this.chkUser.AutoSize = true;
			this.chkUser.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.chkUser.Location = new System.Drawing.Point(510, 211);
			this.chkUser.Name = "chkUser";
			this.chkUser.Size = new System.Drawing.Size(91, 19);
			this.chkUser.TabIndex = 19;
			this.chkUser.Text = "بيانات المستخدم";
			this.chkUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.chkUser.UseVisualStyleBackColor = true;
			this.dtpShow.CustomFormat = "dd/MM/yyyy";
			this.dtpShow.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dtpShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtpShow.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpShow.Location = new System.Drawing.Point(607, 209);
			this.dtpShow.Name = "dtpShow";
			this.dtpShow.Size = new System.Drawing.Size(90, 21);
			this.dtpShow.TabIndex = 18;
			this.cmbShowType.DisplayMember = "Text";
			this.cmbShowType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbShowType.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.cmbShowType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShowType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbShowType.FormattingEnabled = true;
			this.cmbShowType.ItemHeight = 16;
			this.cmbShowType.Location = new System.Drawing.Point(700, 208);
			this.cmbShowType.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
			this.cmbShowType.Name = "cmbShowType";
			this.cmbShowType.Size = new System.Drawing.Size(102, 22);
			this.cmbShowType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShowType.TabIndex = 17;
			this.cmbShowType.SelectedIndexChanged += new System.EventHandler(cmbShowType_SelectedIndexChanged);
			this.label11.AutoSize = true;
			this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label11.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label11.Location = new System.Drawing.Point(805, 109);
			this.label11.Name = "label11";
			this.label11.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
			this.label11.Size = new System.Drawing.Size(86, 23);
			this.label11.TabIndex = 0;
			this.label11.Text = "ملاحظات";
			this.label11.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtNote, 3);
			this.txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtNote.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtNote.Location = new System.Drawing.Point(509, 110);
			this.txtNote.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.txtNote.Multiline = true;
			this.txtNote.Name = "txtNote";
			this.tableLayoutPanel1.SetRowSpan(this.txtNote, 2);
			this.txtNote.Size = new System.Drawing.Size(293, 53);
			this.txtNote.TabIndex = 4;
			this.tableLayoutPanel1.SetColumnSpan(this.txtMnawlat, 2);
			this.txtMnawlat.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtMnawlat.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtMnawlat.Location = new System.Drawing.Point(186, 110);
			this.txtMnawlat.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.txtMnawlat.Name = "txtMnawlat";
			this.txtMnawlat.Size = new System.Drawing.Size(261, 22);
			this.txtMnawlat.TabIndex = 5;
			this.btnSearch.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnSearch.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnSearch.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnSearch.Image = (System.Drawing.Image)resources.GetObject("btnSearch.Image");
			this.btnSearch.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnSearch.ImageTextSpacing = 5;
			this.btnSearch.Location = new System.Drawing.Point(185, 201);
			this.btnSearch.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(160, 29);
			this.btnSearch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnSearch.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnSearch.TabIndex = 11;
			this.btnSearch.Text = "بحث";
			this.btnSearch.Click += new System.EventHandler(btnSearch_Click);
			this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.buttonX1, 2);
			this.buttonX1.Dock = System.Windows.Forms.DockStyle.Top;
			this.buttonX1.Enabled = false;
			this.buttonX1.Image = (System.Drawing.Image)resources.GetObject("buttonX1.Image");
			this.buttonX1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX1.ImageTextSpacing = 5;
			this.buttonX1.Location = new System.Drawing.Point(347, 166);
			this.buttonX1.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX1.Name = "buttonX1";
			this.buttonX1.Size = new System.Drawing.Size(159, 29);
			this.buttonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX1.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX1.TabIndex = 14;
			this.buttonX1.Text = "طباعة السند";
			this.buttonX1.Click += new System.EventHandler(buttonX1_Click);
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Tahoma", 6f, System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = System.Drawing.Color.Transparent;
			this.label2.Location = new System.Drawing.Point(1, 0);
			this.label2.Margin = new System.Windows.Forms.Padding(0, 0, 1, 0);
			this.label2.Name = "label2";
			this.tableLayoutPanel1.SetRowSpan(this.label2, 9);
			this.label2.Size = new System.Drawing.Size(183, 233);
			this.label2.TabIndex = 1033;
			this.label2.Text = ".";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "floder.png");
			this.imageList1.Images.SetKeyName(1, "account.png");
			this.openFileDialog1.FileName = "openFileDialog1";
			base.AcceptButton = this.btnAdd;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.btnClose;
			base.ClientSize = new System.Drawing.Size(1077, 368);
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmSpending";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "سند قبض عملاء";
			base.Load += new System.EventHandler(frmSpending_Load);
			base.Shown += new System.EventHandler(frmSpending_Shown);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv).EndInit();
			this.panelEx1.ResumeLayout(false);
			base.ResumeLayout(false);
			InitializeVoucherScreen();
		}
	}
}
