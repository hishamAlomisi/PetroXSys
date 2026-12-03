using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
	public class frmBuyCurrencies : BaseForm
	{
		public override bool OpenStatementDocument(dataAcess.Presentation.StatementDocument document)
		{
			if (document.Date.HasValue) dtpShow.Value = document.Date.Value;
			referesh();
			if (!dataAcess.Presentation.StatementDocuments.SelectRow(dgv, "EntryID", document.EntryId)) return false;
			select();
			return EntryID == document.EntryId.ToString(System.Globalization.CultureInfo.InvariantCulture);
		}

		private DataTable dtCurrency = new DataTable();

		private DataTable dtValueCurrency = new DataTable();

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

		private double amount;

		private double price;

		private double valueAmount;

		private ReportDataSource rs = new ReportDataSource();

		private IContainer components;

		private TableLayoutPanel tableLayoutPanel1;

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

		private ButtonX btnAdd;

		private ButtonX btnEdit;

		private ButtonX btnSearch;

		private ButtonX btnRefersh;

		private ImageList imageList1;

		private ComboBoxEx cmbCurrencies;

		private TextBox txtAmount;

		private ComboBoxEx cmbAccount;

		private ButtonX buttonX1;

		private DateTimePicker dtpDate;

		private CheckBox chkUser;

		private DateTimePicker dtpShow;

		private ComboBoxEx cmbShowType;

		private Label label2;

		private Label label5;

		private TextBox txtPrice;

		private ComboBoxEx cmbValueCurrency;

		private TextBox txtValueAmount;

		private Label label1;

		private Label label7;

		private Label label8;

		private ComboBoxEx cmbCustomer;

		public frmBuyCurrencies()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void initial()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			dtCurrency = Requests.getData("select * from tblCurrencies");
			dtValueCurrency = Requests.getData("select * from tblCurrencies");
			dataClass.ComboboxBranches(ref cmbBranch);
			string groupAccount = initialClass.getGroupAccount("", withAnd: false, madenType: true, daenType: true);
			dataClass.ComboboxAccounts(ref cmbAccount, groupAccount);
			cmbCurrencies.DataSource = dtCurrency;
			cmbValueCurrency.DataSource = dtValueCurrency;
			cmbCurrencies.DisplayMember = "CurrencyName";
			cmbCurrencies.ValueMember = "ID";
			cmbValueCurrency.DisplayMember = "CurrencyName";
			cmbValueCurrency.ValueMember = "ID";
			DataTable data = Requests.getData("select distinct CashCustomerName from (select  CashCustomerName from tblBuyCurrencies\r\nunion all\r\nselect  CashCustomerName from tblsellCurrencies) as v");
			cmbCustomer.DataSource = data;
			cmbCustomer.DisplayMember = "CashCustomerName";
			cmbCustomer.Text = "";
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
			proposedDifference=0;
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
			if (!events.checkNumberTextbox(ref txtPrice, "السعر"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbCurrencies, "العملة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbValueCurrency, "عملة القيمة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbAccount, "الحساب"))
			{
				return false;
			}
			if (cmbCurrencies.SelectedValue.ToString() == cmbValueCurrency.SelectedValue.ToString())
			{
				msg.warningMsg("لايمكن ان تكون عملة القيمة هي نفسها عملة الشراء");
				return false;
			}
			double num = dataTypes.getDouble(dtCurrency.Rows[cmbCurrencies.SelectedIndex]["MinPrice"].ToString()) / dataTypes.getDouble(dtValueCurrency.Rows[cmbValueCurrency.SelectedIndex]["ExchangePrice"].ToString());
			double num2 = dataTypes.getDouble(dtCurrency.Rows[cmbCurrencies.SelectedIndex]["MaxPrice"].ToString()) / dataTypes.getDouble(dtValueCurrency.Rows[cmbValueCurrency.SelectedIndex]["ExchangePrice"].ToString());
			if (dataTypes.getDouble(txtPrice.Text) < num || dataTypes.getDouble(txtPrice.Text) > num2)
			{
				msg.warningMsg("ان سعر العملة المحدد لايقع بين ادنى سعر واعلى سعر للعملة المحددة\nادنى سعر : " + dataTypes.FormatNumber(num) + "\nاعلى سعر : " + dataTypes.FormatNumber(num2));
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
				AllQuery += updateQuery.q3_updateDoc(string.Concat("update tblBuyCurrencies set SourceAmount=convert(float,", dataTypes.getDouble(txtAmount.Text), "),SourceCurrencyID=", cmbCurrencies.SelectedValue, ",accountnumber=", cmbAccount.SelectedValue, ",TargetAmount=convert(float,", dataTypes.getDouble(txtValueAmount.Text), "),TargetCurrencyID=", cmbValueCurrency.SelectedValue, ",TheDate=", dataTypes.dataBaseDateFormat(dtpDate.Value), ",Notes='", txtNote.Text, "',CashCustomerName='", cmbCustomer.Text, "',Price=convert(float,", dataTypes.getDouble(txtPrice.Text), "),UserID=", clsSettings.userID, ",TheYear='", dtpDate.Value.Date.ToString("yyyy"), "' "));
				AllQuery += updateQuery.q4_updateOther(string.Concat("update tblEntriesDetails set Amount=-1*convert(float,", dataTypes.getDouble(txtAmount.Text), "),CurrencyID=", cmbCurrencies.SelectedValue, ",MCAmount=-1*(convert(float,", dataTypes.getDouble(txtAmount.Text), ")*convert(float,", dataTypes.getDouble(dtCurrency.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString()), ")),AccountID=", cmbAccount.SelectedValue, ",Notes='شراء من حسابكم من سعر ", txtPrice.Text, " والقيمة ", dataTypes.FormatNumber(dataTypes.getDouble(txtValueAmount.Text)), " ", cmbValueCurrency.Text, " ", txtNote.Text, "',UserID=", clsSettings.userID, " where ParentID=@EntryID  and amount<0 and accountID<>", clsSettings.buyCurrencyDefferentAccountID, "  "));
				AllQuery += updateQuery.q4_updateOther(string.Concat("update tblEntriesDetails set Amount=convert(float,", dataTypes.getDouble(txtValueAmount.Text), "),CurrencyID=", cmbValueCurrency.SelectedValue, ",MCAmount=(convert(float,", dataTypes.getDouble(txtValueAmount.Text), ")*convert(float,", dataTypes.getDouble(dtValueCurrency.Rows[cmbValueCurrency.SelectedIndex]["ExchangePrice"].ToString()), ")),AccountID=", cmbAccount.SelectedValue, ",Notes='قيمة شراء ", dataTypes.FormatNumber(dataTypes.getDouble(txtAmount.Text)), " ", cmbCurrencies.Text, " من سعر ", txtPrice.Text, " ", cmbValueCurrency.Text, " ", txtNote.Text, "',UserID=", clsSettings.userID, " where ParentID=@EntryID  and amount>0 and accountID<>", clsSettings.buyCurrencyDefferentAccountID, "  "));
				double num3 = dataTypes.getDouble(dtCurrency.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString()) / dataTypes.getDouble(dtValueCurrency.Rows[cmbValueCurrency.SelectedIndex]["ExchangePrice"].ToString()) - dataTypes.getDouble(txtPrice.Text);
				if (num3 != 0.0)
				{
					num3 *= dataTypes.getDouble(txtAmount.Text);
					AllQuery += updateQuery.q4_updateOther("if not exists (select * from tblEntriesDetails where parentID=@EntryID and accountID=" + clsSettings.buyCurrencyDefferentAccountID + ") begin ");
					insertDeff(num3);
					AllQuery += " end else begin ";
					updateDeff(num3);
					AllQuery += " end  ";
				}
				else
				{
					AllQuery += updateQuery.q4_updateOther("delete from tblEntriesDetails where parentID=@EntryID and accountID=" + clsSettings.buyCurrencyDefferentAccountID);
				}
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
			AllQuery += insertQuery.q2_insertEntries("شراء العملات", dtpDate.Value, txtNote.Text);
			AllQuery += insertQuery.q3_insertDoc("tblBuyCurrencies", string.Concat("insert into tblBuyCurrencies values(@EntryID,convert(float,", dataTypes.getDouble(txtAmount.Text), "),", cmbCurrencies.SelectedValue, ",", cmbAccount.SelectedValue, ",'نقدا\u064b',convert(float,", dataTypes.getDouble(txtValueAmount.Text), "),", cmbValueCurrency.SelectedValue, ",", dataTypes.dataBaseDateFormat(dtpDate.Value), ",'", txtNote.Text, "','", cmbCustomer.Text, "',convert(float,", dataTypes.getDouble(txtPrice.Text), "),", clsSettings.userID, ",0,'", DateTime.Now.ToString(), "',@EntryID,'','','','", dtpDate.Value.Date.ToString("yyyy"), "'); "));
			AllQuery += insertQuery.q4_updateEntries();
			AllQuery += insertQuery.q5_insertMadeenEntriesDetails(txtAmount.Text, cmbCurrencies.SelectedValue.ToString(), dtCurrency.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), cmbAccount.SelectedValue.ToString(), "شراء من حسابكم من سعر " + txtPrice.Text + " والقيمة " + dataTypes.FormatNumber(dataTypes.getDouble(txtValueAmount.Text)) + " " + cmbValueCurrency.Text + " " + txtNote.Text);
			AllQuery += insertQuery.q5_insertDaeenEntriesDetails(txtValueAmount.Text, cmbValueCurrency.SelectedValue.ToString(), dtValueCurrency.Rows[cmbValueCurrency.SelectedIndex]["ExchangePrice"].ToString(), cmbAccount.SelectedValue.ToString(), "قيمة شراء " + dataTypes.FormatNumber(dataTypes.getDouble(txtAmount.Text)) + " " + cmbCurrencies.Text + " من سعر " + txtPrice.Text + " " + cmbValueCurrency.Text + " " + txtNote.Text);
			double num4 = dataTypes.getDouble(dtCurrency.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString()) / dataTypes.getDouble(dtValueCurrency.Rows[cmbValueCurrency.SelectedIndex]["ExchangePrice"].ToString()) - dataTypes.getDouble(txtPrice.Text);
			if (num4 != 0.0)
			{
				num4 *= dataTypes.getDouble(txtAmount.Text);
				insertDeff(num4);
			}
			AllQuery += insertQuery.q7_end();
			return true;
		}

		private string DebitPlan()
		{
			string account=cmbAccount.SelectedValue.ToString();
			string rate=dtCurrency.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString();
			string targetRate=dtValueCurrency.Rows[cmbValueCurrency.SelectedIndex]["ExchangePrice"].ToString();
			return AccountCeilingPosting.CurrencyLine(account,txtAmount.Text,rate,-1)
				+AccountCeilingPosting.CurrencyLine(account,txtValueAmount.Text,targetRate,1)
				+(proposedDifference==0 ? "" : AccountCeilingPosting.CurrencyLine(clsSettings.buyCurrencyDefferentAccountID,proposedDifference.ToString(),targetRate,1));
		}

		private double proposedDifference;

		private void insertDeff(double defferent)
		{
			proposedDifference=defferent;
			AllQuery += insertQuery.q5_insertDaeenEntriesDetails(defferent.ToString(), cmbValueCurrency.SelectedValue.ToString(), dtValueCurrency.Rows[cmbValueCurrency.SelectedIndex]["ExchangePrice"].ToString(), clsSettings.buyCurrencyDefferentAccountID, "الفارق في شراء " + dataTypes.FormatNumber(dataTypes.getDouble(txtAmount.Text)) + " " + cmbCurrencies.Text + " من سعر " + txtPrice.Text + " " + cmbValueCurrency.Text + " " + txtNote.Text);
		}

		private void updateDeff(double defferent)
		{
			AllQuery += updateQuery.q4_updateOther(string.Concat("update tblEntriesDetails set Amount=convert(float,", defferent, "),CurrencyID=", cmbValueCurrency.SelectedValue, ",MCAmount=(convert(float,", defferent, ")*convert(float,", dataTypes.getDouble(dtValueCurrency.Rows[cmbValueCurrency.SelectedIndex]["ExchangePrice"].ToString()), ")),AccountID=", clsSettings.buyCurrencyDefferentAccountID, ",Notes='الفارق في شراء ", dataTypes.FormatNumber(dataTypes.getDouble(txtAmount.Text)), " ", cmbCurrencies.Text, " من سعر ", txtPrice.Text, " ", cmbValueCurrency.Text, " ", txtNote.Text, "',UserID=", clsSettings.userID, " where ParentID=@EntryID  and accountID=", clsSettings.buyCurrencyDefferentAccountID, "  "));
		}

		private void referesh(bool isInsert = false)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			if (isInsert && dtViews.Columns.Count > 1)
			{
				dtViews.Merge(Requests.getData("SELECT top 1 dbo.tblBuyCurrencies.ID AS الرقم,CONVERT(varchar(64), (CAST(abs(dbo.tblBuyCurrencies.SourceAmount) AS decimal(38,18)))) AS المبلغ,                dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ],CONVERT(varchar(64), (CAST(abs(dbo.tblBuyCurrencies.TargetAmount) AS decimal(38,18)))) AS القيمة, tblCurrencies_1.CurrencyName AS [عملة القيمة],dbo.tblentries.TheDate AS التاريخ, dbo.tblBuyCurrencies.Notes AS ملاحظات,dbo.tblBuyCurrencies.CashCustomerName AS [اسم زبون النقد], CONVERT(varchar(64), (CAST(abs(dbo.tblBuyCurrencies.price) AS decimal(38,18)))) AS السعر, dbo.tblUsers.UserName AS المستخدم, dbo.tblBuyCurrencies.Prints AS الطبعات, dbo.tblBuyCurrencies.EnterTime AS [وقت الإدخال], dbo.tblBuyCurrencies.entryid  FROM   tblentries,  dbo.tblBuyCurrencies INNER JOIN                       dbo.tblAccounts ON dbo.tblBuyCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN                                 dbo.tblCurrencies ON dbo.tblBuyCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblBuyCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN           \r\ndbo.tblUsers ON dbo.tblBuyCurrencies.UserID = dbo.tblUsers.ID where tblBuyCurrencies.entryID = tblentries.id and tblBuyCurrencies.UserID=" + clsSettings.userID + " order by tblBuyCurrencies.id desc"));
				clear();
				return;
			}
			dtViews = Requests.getData("SELECT  dbo.tblBuyCurrencies.ID AS الرقم, CONVERT(varchar(64), (CAST(abs(dbo.tblBuyCurrencies.SourceAmount) AS decimal(38,18)))) AS المبلغ,                dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ],CONVERT(varchar(64), (CAST(abs(dbo.tblBuyCurrencies.TargetAmount) AS decimal(38,18)))) AS القيمة, tblCurrencies_1.CurrencyName AS [عملة القيمة],dbo.tblentries.TheDate AS التاريخ, dbo.tblBuyCurrencies.Notes AS ملاحظات, dbo.tblBuyCurrencies.CashCustomerName AS [اسم زبون النقد], CONVERT(varchar(64), (CAST(abs(dbo.tblBuyCurrencies.price) AS decimal(38,18)))) AS السعر, dbo.tblUsers.UserName AS المستخدم, dbo.tblBuyCurrencies.Prints AS الطبعات, dbo.tblBuyCurrencies.EnterTime AS [وقت الإدخال], dbo.tblBuyCurrencies.entryid  FROM   tblentries,      dbo.tblBuyCurrencies INNER JOIN                       dbo.tblAccounts ON dbo.tblBuyCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN                                 dbo.tblCurrencies ON dbo.tblBuyCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblBuyCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN           \r\ndbo.tblUsers ON dbo.tblBuyCurrencies.UserID = dbo.tblUsers.ID where tblBuyCurrencies.entryID=tblentries.id and dbo.tblBuyCurrencies.ID <> 0 " + (chkUser.Checked ? ("and tblBuyCurrencies.UserID=" + clsSettings.userID + " ") : "") + (dtpShow.Enabled ? (" and tblentries.TheDate=" + dataTypes.dataBaseDateFormat(dtpShow.Value) + " ") : "") + " order by dbo.tblBuyCurrencies.ID asc");
			dgv.DataSource = dtViews;
			if (dgv.Columns.Contains("وقت الإدخال"))
			{
				dgv.Columns["وقت الإدخال"].Width = 150;
				dgv.Columns["EntryID"].Visible = false;
				dgv.Columns["ملاحظات"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			}
			if (dgv.Columns.Contains("التاريخ"))
			{
				dgv.Columns["التاريخ"].DefaultCellStyle.Format = "dd/MM/yyyy";
			}
			clear();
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
			txtNote.Clear();
			txtNumber.Clear();
			cmbAccount.SelectedIndex = -1;
			cmbAccount.Text = "";
			cmbCustomer.Text = "";
			txtPrice.Clear();
			txtValueAmount.Clear();
			txtAmount.Focus();
			selectedDate = DateTime.Now.Date;
			rowIndex = -1;
		}

		private void btnRefersh_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			initial();
			referesh();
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
				EntryID = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells["entryid"]);
				txtNumber.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[0]);
				txtAmount.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[1]);
				cmbCurrencies.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[2]);
				cmbAccount.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[3]);
				txtValueAmount.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[4]);
				txtPrice.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[9]);
				cmbValueCurrency.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[5]);
				dtpDate.Value = getDateVaule(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[6]);
				txtNote.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[7]);
				cmbCustomer.Text = getFormatedValues(dgv.Rows[dgv.CurrentCell.RowIndex].Cells[8]);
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
					msg.infMsg("تمت العملية بنجاح", "تعديل");
					dtViews.Rows[rowIndex][1] = dataTypes.FormatNumber(dataTypes.getDouble(txtAmount.Text));
					dtViews.Rows[rowIndex][2] = cmbCurrencies.Text;
					dtViews.Rows[rowIndex][3] = cmbAccount.Text;
					dtViews.Rows[rowIndex][4] = dataTypes.FormatNumber(dataTypes.getDouble(txtValueAmount.Text));
					dtViews.Rows[rowIndex][5] = cmbValueCurrency.Text;
					dtViews.Rows[rowIndex][6] = dtpDate.Text;
					dtViews.Rows[rowIndex][7] = txtNote.Text;
					dtViews.Rows[rowIndex][8] = cmbCustomer.Text;
					dtViews.Rows[rowIndex][9] = dataTypes.FormatNumber(dataTypes.getDouble(txtPrice.Text));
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
				string text = Requests.setDataWithTransaction("delete from tblBuyCurrencies where entryID=" + EntryID + ";delete from tblEntries where id=" + EntryID + ";");
				if (text.Contains("ok"))
				{
					dtViews.Rows.RemoveAt(rowIndex);
					msg.infMsg("تمت العملية بنجاح", "حذف");
					clear();
				}
				else
				{
					msg.errorMsg(text);
				}
			}
		}

		private void txtAmount_TextChanged(object sender, EventArgs e)
		{
			TextBox edited = sender as TextBox;
			if (edited == null || !edited.Focused || !edited.Modified) return;
			edited.Modified = false;
			ev.tooltipShow(sender, cmbCurrencies.Text);
			calc();
		}

		private void calc()
		{
			if (!dataAcess.Presentation.MoneyText.TryParse(txtAmount.Text, out decimal enteredAmount) ||
				!dataAcess.Presentation.MoneyText.TryParse(txtPrice.Text, out decimal enteredPrice))
			{
				amount = price = valueAmount = 0.0;
				dataAcess.Presentation.MoneyText.Set(txtValueAmount, string.Empty);
				return;
			}
			amount = (double)enteredAmount;
			price = (double)enteredPrice;
			decimal total = enteredAmount * enteredPrice;
			valueAmount = (double)total;
			dataAcess.Presentation.MoneyText.Set(txtValueAmount, total);
		}

		private void buttonX1_Click(object sender, EventArgs e)
		{
		}

		public void prints(int rowIndex)
		{
			try
			{
				if (rowIndex >= 0)
				{
					List<Cls_PassDataToReport> list = new List<Cls_PassDataToReport>();
					list.Clear();
					ToWord toWord = new ToWord(dataAcess.DisplayNumbers.ReadAmount(dtViews.Rows[rowIndex][1]), currencyInf.Currencys(dtViews.Rows[rowIndex][2].ToString()));
					list.Add(new Cls_PassDataToReport
					{
						number = dtViews.Rows[rowIndex][0].ToString(),
						amount = dataTypes.FormatNumber(Convert.ToDouble(dtViews.Rows[rowIndex][1].ToString())),
						currency = dtViews.Rows[rowIndex][2].ToString(),
						accountname = dtViews.Rows[rowIndex][3].ToString(),
						accountname2 = dtViews.Rows[rowIndex][4].ToString(),
						notes = dtViews.Rows[rowIndex][6].ToString(),
						date = dtViews.Rows[rowIndex][5].ToString(),
						username = dtViews.Rows[rowIndex][7].ToString(),
						stringAmount = toWord.ConvertToArabic().ToString()
					});
					rs.Name = "DataSet1";
					rs.Value = list;
					frmShowReport frmShowReport = new frmShowReport("سند قيد");
					frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
					frmShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
					frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "dataAcess.Reports.simpleTiesRpt.rdlc";
					frmShowReport.reportViewer1.LocalReport.Refresh();
					frmShowReport.Show();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btnDelete_EnabledChanged(object sender, EventArgs e)
		{
		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
			new frmSearch("SELECT convert(varchar, dbo.tblBuyCurrencies.ID) AS الرقم, CONVERT(varchar(64), (CAST(abs(dbo.tblBuyCurrencies.SourceAmount) AS decimal(38,18)))) AS المبلغ,                dbo.tblCurrencies.CurrencyName AS العملة, dbo.tblAccounts.AccountName AS [حساب المبلغ],CONVERT(varchar(64), (CAST(abs(dbo.tblBuyCurrencies.TargetAmount) AS decimal(38,18)))) AS القيمة, tblCurrencies_1.CurrencyName AS [عملة القيمة],dbo.tblentries.TheDate AS التاريخ, dbo.tblBuyCurrencies.Notes AS ملاحظات, dbo.tblBuyCurrencies.CashCustomerName AS [اسم زبون النقد], dbo.tblBuyCurrencies.price AS السعر, dbo.tblUsers.UserName AS المستخدم, dbo.tblBuyCurrencies.Prints AS الطبعات, dbo.tblBuyCurrencies.EnterTime AS [وقت الإدخال], dbo.tblBuyCurrencies.entryid  FROM   tblentries,      dbo.tblBuyCurrencies INNER JOIN                       dbo.tblAccounts ON dbo.tblBuyCurrencies.accountnumber = dbo.tblAccounts.ID INNER JOIN                                 dbo.tblCurrencies ON dbo.tblBuyCurrencies.SourceCurrencyID = dbo.tblCurrencies.ID INNER JOIN                       dbo.tblCurrencies tblCurrencies_1 ON dbo.tblBuyCurrencies.TargetCurrencyID = tblCurrencies_1.ID INNER JOIN           \r\ndbo.tblUsers ON dbo.tblBuyCurrencies.UserID = dbo.tblUsers.ID where tblBuyCurrencies.entryID=tblentries.id and dbo.tblBuyCurrencies.ID <> 0", ref dgv).ShowDialog();
		}

		private void txtValueAmount_TextChanged(object sender, EventArgs e)
		{
			if (!txtValueAmount.Focused || !txtValueAmount.Modified) return;
			txtValueAmount.Modified = false;
			ev.tooltipShow(sender, cmbValueCurrency.Text);
			calc2();
		}

		private void calc2()
		{
			if (!dataAcess.Presentation.MoneyText.TryParse(txtAmount.Text, out decimal enteredAmount) || enteredAmount == 0m ||
				!dataAcess.Presentation.MoneyText.TryParse(txtValueAmount.Text, out decimal enteredValue)) return;
			decimal calculatedPrice = enteredValue / enteredAmount;
			amount = (double)enteredAmount;
			valueAmount = (double)enteredValue;
			price = (double)calculatedPrice;
			dataAcess.Presentation.MoneyText.Set(txtPrice, calculatedPrice);
		}

		private void cmbCurrencies_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbCurrencies.Focused && cmbCurrencies.SelectedIndex >= 0 && cmbValueCurrency.SelectedIndex >= 0)
			{
				ApplyCurrencyPrice();
			}
		}

		private void cmbValueCurrency_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbValueCurrency.Focused && cmbCurrencies.SelectedIndex >= 0 && cmbValueCurrency.SelectedIndex >= 0)
			{
				ApplyCurrencyPrice();
			}
		}

		private void ApplyCurrencyPrice()
		{
			if (!dataAcess.Presentation.MoneyText.TryParse(dtCurrency.Rows[cmbCurrencies.SelectedIndex]["BuyPrice"].ToString(), out decimal sourceRate) ||
				!dataAcess.Presentation.MoneyText.TryParse(dtValueCurrency.Rows[cmbValueCurrency.SelectedIndex]["BuyPrice"].ToString(), out decimal targetRate) || targetRate == 0m) return;
			dataAcess.Presentation.MoneyText.Set(txtPrice, sourceRate / targetRate);
			calc();
		}

		private void txtAmount_Enter(object sender, EventArgs e)
		{
		}

		private void frmBuyCurrencies_Shown(object sender, EventArgs e)
		{
			events.addFocus(txtAmount);
			events.addFocus(txtPrice);
			events.addFocus(txtValueAmount);
			events.addFocus(txtNote);
			dataClass.ComboboxShowType(ref cmbShowType, ref dtpShow);
			initial();
			txtAmount.Focus();
		}

		private void frmBuyCurrencies_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dataAcess.forms.frmBuyCurrencies));
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel1.Visible = false;
			this.tableLayoutPanel1.Controls.Clear();
			this.tableLayoutPanel1.SuspendLayout();
			this.label2 = new System.Windows.Forms.Label();
			this.txtAmount = new System.Windows.Forms.TextBox();
			this.dgv = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.label3 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.buttonX5 = new DevComponents.DotNetBar.ButtonX();
			this.label10 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.txtNumber = new System.Windows.Forms.TextBox();
			this.btnDelete = new DevComponents.DotNetBar.ButtonX();
			this.btnAdd = new DevComponents.DotNetBar.ButtonX();
			this.btnEdit = new DevComponents.DotNetBar.ButtonX();
			this.cmbCurrencies = new DevComponents.DotNetBar.Controls.ComboBoxEx();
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
			this.btnSearch = new DevComponents.DotNetBar.ButtonX();
			this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
			this.label5 = new System.Windows.Forms.Label();
			this.txtPrice = new System.Windows.Forms.TextBox();
			this.cmbValueCurrency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txtValueAmount = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.cmbCustomer = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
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
			this.tableLayoutPanel1.Controls.Add(this.label2, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.txtAmount, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.dgv, 0, 8);
			this.tableLayoutPanel1.Controls.Add(this.label3, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.label6, 5, 3);
			this.tableLayoutPanel1.Controls.Add(this.panelEx1, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.label10, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.label4, 5, 2);
			this.tableLayoutPanel1.Controls.Add(this.label12, 5, 1);
			this.tableLayoutPanel1.Controls.Add(this.txtNumber, 6, 1);
			this.tableLayoutPanel1.Controls.Add(this.btnDelete, 3, 6);
			this.tableLayoutPanel1.Controls.Add(this.btnAdd, 2, 6);
			this.tableLayoutPanel1.Controls.Add(this.btnEdit, 4, 6);
			this.tableLayoutPanel1.Controls.Add(this.cmbCurrencies, 4, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbAccount, 2, 4);
			this.tableLayoutPanel1.Controls.Add(this.cmbBranch, 6, 3);
			this.tableLayoutPanel1.Controls.Add(this.btnClose, 7, 6);
			this.tableLayoutPanel1.Controls.Add(this.btnRefersh, 5, 7);
			this.tableLayoutPanel1.Controls.Add(this.dtpDate, 6, 2);
			this.tableLayoutPanel1.Controls.Add(this.chkUser, 4, 7);
			this.tableLayoutPanel1.Controls.Add(this.dtpShow, 3, 7);
			this.tableLayoutPanel1.Controls.Add(this.cmbShowType, 2, 7);
			this.tableLayoutPanel1.Controls.Add(this.label11, 5, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtNote, 6, 4);
			this.tableLayoutPanel1.Controls.Add(this.btnSearch, 7, 7);
			this.tableLayoutPanel1.Controls.Add(this.buttonX1, 5, 6);
			this.tableLayoutPanel1.Controls.Add(this.label5, 8, 0);
			this.tableLayoutPanel1.Controls.Add(this.txtPrice, 2, 2);
			this.tableLayoutPanel1.Controls.Add(this.cmbValueCurrency, 4, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtValueAmount, 2, 3);
			this.tableLayoutPanel1.Controls.Add(this.label1, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.label7, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.label8, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.cmbCustomer, 2, 5);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.tableLayoutPanel1.RowCount = 9;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1077, 368);
			this.tableLayoutPanel1.TabIndex = 0;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Tahoma", 6f, System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = System.Drawing.Color.Transparent;
			this.label2.Location = new System.Drawing.Point(898, 0);
			this.label2.Margin = new System.Windows.Forms.Padding(0, 0, 1, 0);
			this.label2.Name = "label2";
			this.tableLayoutPanel1.SetRowSpan(this.label2, 8);
			this.label2.Size = new System.Drawing.Size(179, 233);
			this.label2.TabIndex = 1032;
			this.label2.Text = ".";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtAmount, 2);
			this.txtAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAmount.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtAmount.Location = new System.Drawing.Point(634, 40);
			this.txtAmount.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.txtAmount.Name = "txtAmount";
			this.txtAmount.Size = new System.Drawing.Size(197, 22);
			this.txtAmount.TabIndex = 0;
			this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtAmount.TextChanged += new System.EventHandler(txtAmount_TextChanged);
			this.txtAmount.Enter += new System.EventHandler(txtAmount_Enter);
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
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label3.Location = new System.Drawing.Point(834, 109);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(60, 23);
			this.label3.TabIndex = 0;
			this.label3.Text = "الحساب";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label6.Location = new System.Drawing.Point(479, 86);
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
			this.panelEx1.Location = new System.Drawing.Point(181, 0);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(716, 39);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 90;
			this.panelEx1.TabIndex = 1031;
			this.panelEx1.Text = "شراء العملات";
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
			this.label10.Location = new System.Drawing.Point(834, 39);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(60, 24);
			this.label10.TabIndex = 0;
			this.label10.Text = "المبلغ";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label4.Location = new System.Drawing.Point(479, 63);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(54, 23);
			this.label4.TabIndex = 0;
			this.label4.Text = "التاريخ";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label12.Location = new System.Drawing.Point(479, 39);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(54, 24);
			this.label12.TabIndex = 0;
			this.label12.Text = "رقم السند";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtNumber, 2);
			this.txtNumber.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtNumber.Enabled = false;
			this.txtNumber.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtNumber.Location = new System.Drawing.Point(183, 41);
			this.txtNumber.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
			this.txtNumber.Name = "txtNumber";
			this.txtNumber.Size = new System.Drawing.Size(293, 22);
			this.txtNumber.TabIndex = 1;
			this.txtNumber.TabStop = false;
			this.txtNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.btnDelete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnDelete.Enabled = false;
			this.btnDelete.Image = (System.Drawing.Image)resources.GetObject("btnDelete.Image");
			this.btnDelete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnDelete.ImageTextSpacing = 5;
			this.btnDelete.Location = new System.Drawing.Point(634, 158);
			this.btnDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(94, 31);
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
			this.btnAdd.Location = new System.Drawing.Point(730, 158);
			this.btnAdd.Margin = new System.Windows.Forms.Padding(0, 3, 1, 3);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(101, 31);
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
			this.btnEdit.Location = new System.Drawing.Point(537, 158);
			this.btnEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnEdit.Name = "btnEdit";
			this.btnEdit.Size = new System.Drawing.Size(95, 31);
			this.btnEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnEdit.TabIndex = 10;
			this.btnEdit.Text = "تعديل";
			this.btnEdit.Click += new System.EventHandler(btnEdit_Click);
			this.cmbCurrencies.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmbCurrencies.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbCurrencies.DisplayMember = "Text";
			this.cmbCurrencies.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbCurrencies.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbCurrencies.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbCurrencies.FocusHighlightEnabled = true;
			this.cmbCurrencies.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbCurrencies.FormattingEnabled = true;
			this.cmbCurrencies.ItemHeight = 16;
			this.cmbCurrencies.Location = new System.Drawing.Point(538, 40);
			this.cmbCurrencies.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.cmbCurrencies.Name = "cmbCurrencies";
			this.cmbCurrencies.Size = new System.Drawing.Size(95, 22);
			this.cmbCurrencies.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbCurrencies.TabIndex = 1;
			this.cmbCurrencies.SelectedIndexChanged += new System.EventHandler(cmbCurrencies_SelectedIndexChanged);
			this.cmbAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbAccount, 3);
			this.cmbAccount.DisplayMember = "Text";
			this.cmbAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbAccount.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbAccount.FocusHighlightEnabled = true;
			this.cmbAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbAccount.FormattingEnabled = true;
			this.cmbAccount.ItemHeight = 16;
			this.cmbAccount.Location = new System.Drawing.Point(538, 110);
			this.cmbAccount.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.cmbAccount.Name = "cmbAccount";
			this.cmbAccount.Size = new System.Drawing.Size(293, 22);
			this.cmbAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbAccount.TabIndex = 4;
			this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbBranch, 2);
			this.cmbBranch.DisplayMember = "Text";
			this.cmbBranch.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbBranch.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbBranch.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbBranch.FocusHighlightEnabled = true;
			this.cmbBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbBranch.FormattingEnabled = true;
			this.cmbBranch.ItemHeight = 16;
			this.cmbBranch.Location = new System.Drawing.Point(183, 87);
			this.cmbBranch.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.cmbBranch.Name = "cmbBranch";
			this.cmbBranch.Size = new System.Drawing.Size(293, 22);
			this.cmbBranch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbBranch.TabIndex = 16;
			this.btnClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnClose.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnClose.Image = (System.Drawing.Image)resources.GetObject("btnClose.Image");
			this.btnClose.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnClose.ImageTextSpacing = 5;
			this.btnClose.Location = new System.Drawing.Point(183, 158);
			this.btnClose.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(191, 31);
			this.btnClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnClose.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnClose.TabIndex = 15;
			this.btnClose.Text = "خــــروج";
			this.btnClose.Click += new System.EventHandler(btnClose_Click);
			this.btnRefersh.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnRefersh.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.btnRefersh, 2);
			this.btnRefersh.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnRefersh.Image = (System.Drawing.Image)resources.GetObject("btnRefersh.Image");
			this.btnRefersh.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnRefersh.ImageTextSpacing = 5;
			this.btnRefersh.Location = new System.Drawing.Point(376, 195);
			this.btnRefersh.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnRefersh.Name = "btnRefersh";
			this.btnRefersh.Size = new System.Drawing.Size(159, 31);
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
			this.dtpDate.Location = new System.Drawing.Point(183, 63);
			this.dtpDate.Margin = new System.Windows.Forms.Padding(0, 0, 2, 0);
			this.dtpDate.Name = "dtpDate";
			this.dtpDate.Size = new System.Drawing.Size(293, 21);
			this.dtpDate.TabIndex = 6;
			this.chkUser.AutoSize = true;
			this.chkUser.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.chkUser.Location = new System.Drawing.Point(539, 211);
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
			this.dtpShow.Location = new System.Drawing.Point(636, 209);
			this.dtpShow.Name = "dtpShow";
			this.dtpShow.Size = new System.Drawing.Size(90, 21);
			this.dtpShow.TabIndex = 18;
			this.cmbShowType.DisplayMember = "Text";
			this.cmbShowType.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.cmbShowType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShowType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbShowType.FormattingEnabled = true;
			this.cmbShowType.ItemHeight = 16;
			this.cmbShowType.Location = new System.Drawing.Point(729, 208);
			this.cmbShowType.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
			this.cmbShowType.Name = "cmbShowType";
			this.cmbShowType.Size = new System.Drawing.Size(102, 22);
			this.cmbShowType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShowType.TabIndex = 17;
			this.cmbShowType.SelectedIndexChanged += new System.EventHandler(cmbShowType_SelectedIndexChanged);
			this.label11.AutoSize = true;
			this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label11.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.label11.Location = new System.Drawing.Point(479, 109);
			this.label11.Name = "label11";
			this.label11.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
			this.label11.Size = new System.Drawing.Size(54, 23);
			this.label11.TabIndex = 0;
			this.label11.Text = "ملاحظات";
			this.label11.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtNote, 2);
			this.txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtNote.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtNote.Location = new System.Drawing.Point(183, 110);
			this.txtNote.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.txtNote.Multiline = true;
			this.txtNote.Name = "txtNote";
			this.tableLayoutPanel1.SetRowSpan(this.txtNote, 2);
			this.txtNote.Size = new System.Drawing.Size(293, 45);
			this.txtNote.TabIndex = 6;
			this.btnSearch.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnSearch.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnSearch.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnSearch.Image = (System.Drawing.Image)resources.GetObject("btnSearch.Image");
			this.btnSearch.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnSearch.ImageTextSpacing = 5;
			this.btnSearch.Location = new System.Drawing.Point(182, 195);
			this.btnSearch.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(192, 31);
			this.btnSearch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnSearch.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnSearch.TabIndex = 11;
			this.btnSearch.Text = "بحث";
			this.btnSearch.Click += new System.EventHandler(btnSearch_Click);
			this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.buttonX1, 2);
			this.buttonX1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX1.Enabled = false;
			this.buttonX1.Image = (System.Drawing.Image)resources.GetObject("buttonX1.Image");
			this.buttonX1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX1.ImageTextSpacing = 5;
			this.buttonX1.Location = new System.Drawing.Point(376, 158);
			this.buttonX1.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX1.Name = "buttonX1";
			this.buttonX1.Size = new System.Drawing.Size(159, 31);
			this.buttonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX1.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX1.TabIndex = 14;
			this.buttonX1.Text = "طباعة السند";
			this.buttonX1.Click += new System.EventHandler(buttonX1_Click);
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Tahoma", 6f, System.Drawing.FontStyle.Bold);
			this.label5.ForeColor = System.Drawing.Color.Transparent;
			this.label5.Location = new System.Drawing.Point(1, 0);
			this.label5.Margin = new System.Windows.Forms.Padding(0, 0, 1, 0);
			this.label5.Name = "label5";
			this.tableLayoutPanel1.SetRowSpan(this.label5, 8);
			this.label5.Size = new System.Drawing.Size(180, 233);
			this.label5.TabIndex = 1032;
			this.label5.Text = ".";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtPrice, 2);
			this.txtPrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPrice.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtPrice.Location = new System.Drawing.Point(634, 64);
			this.txtPrice.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.txtPrice.Name = "txtPrice";
			this.txtPrice.Size = new System.Drawing.Size(197, 22);
			this.txtPrice.TabIndex = 2;
			this.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtPrice.TextChanged += new System.EventHandler(txtAmount_TextChanged);
			this.txtPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtAmount_KeyPress);
			this.cmbValueCurrency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmbValueCurrency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbValueCurrency.DisplayMember = "Text";
			this.cmbValueCurrency.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbValueCurrency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbValueCurrency.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbValueCurrency.FocusHighlightEnabled = true;
			this.cmbValueCurrency.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbValueCurrency.FormattingEnabled = true;
			this.cmbValueCurrency.ItemHeight = 16;
			this.cmbValueCurrency.Location = new System.Drawing.Point(538, 64);
			this.cmbValueCurrency.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.cmbValueCurrency.Name = "cmbValueCurrency";
			this.cmbValueCurrency.Size = new System.Drawing.Size(95, 22);
			this.cmbValueCurrency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbValueCurrency.TabIndex = 3;
			this.cmbValueCurrency.SelectedIndexChanged += new System.EventHandler(cmbValueCurrency_SelectedIndexChanged);
			this.tableLayoutPanel1.SetColumnSpan(this.txtValueAmount, 3);
			this.txtValueAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtValueAmount.Font = new System.Drawing.Font("Tahoma", 9f);
			this.txtValueAmount.Location = new System.Drawing.Point(537, 87);
			this.txtValueAmount.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.txtValueAmount.Name = "txtValueAmount";
			this.txtValueAmount.Size = new System.Drawing.Size(294, 22);
			this.txtValueAmount.TabIndex = 0;
			this.txtValueAmount.TabStop = false;
			this.txtValueAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtValueAmount.TextChanged += new System.EventHandler(txtValueAmount_TextChanged);
			this.txtValueAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtAmount_KeyPress);
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new System.Drawing.Point(834, 63);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(60, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "السعر";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new System.Drawing.Point(834, 86);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(60, 23);
			this.label7.TabIndex = 0;
			this.label7.Text = "القيمة";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label8.AutoSize = true;
			this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new System.Drawing.Point(834, 135);
			this.label8.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(60, 20);
			this.label8.TabIndex = 0;
			this.label8.Text = "اسم الزبون";
			this.label8.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.cmbCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmbCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbCustomer, 3);
			this.cmbCustomer.DisplayMember = "Text";
			this.cmbCustomer.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbCustomer.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbCustomer.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbCustomer.FocusHighlightEnabled = true;
			this.cmbCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbCustomer.FormattingEnabled = true;
			this.cmbCustomer.ItemHeight = 16;
			this.cmbCustomer.Location = new System.Drawing.Point(538, 133);
			this.cmbCustomer.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
			this.cmbCustomer.Name = "cmbCustomer";
			this.cmbCustomer.Size = new System.Drawing.Size(293, 22);
			this.cmbCustomer.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbCustomer.TabIndex = 5;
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
			base.Name = "frmBuyCurrencies";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "القيود البسيطة";
			base.Load += new System.EventHandler(frmBuyCurrencies_Load);
			base.Shown += new System.EventHandler(frmBuyCurrencies_Shown);
			this.tableLayoutPanel1.ResumeLayout();
			this.tableLayoutPanel1.Visible = true;
			this.tableLayoutPanel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv).EndInit();
			this.panelEx1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
