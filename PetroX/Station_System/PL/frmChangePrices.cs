using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using Station_System.PL.stationSystem;
using dataAcess;
using dataAcess.Reports;
using dataAcess.queries;

namespace Station_System.PL
{
	public class frmChangePrices : dataAcess.BaseForm
	{
		public override bool OpenStatementDocument(dataAcess.Presentation.StatementDocument document)
		{
			if (document.Date.HasValue) dtp_show.Value = document.Date.Value;
			referesh();
			if (!dataAcess.Presentation.StatementDocuments.SelectRow(dgvPumps, "EntryID", document.EntryId)) return false;
			dgvPumpsSelection();
			return EntryID == document.EntryId.ToString(System.Globalization.CultureInfo.InvariantCulture);
		}

		private DataTable dtMaterials = new DataTable();

		private DataTable dtCurrencies = new DataTable();

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private string processID = "0";

		private string EntryID = "0";

		private bool pumpIsCleck;

		private cls_events cls_events = new cls_events();

		private ReportDataSource rs = new ReportDataSource();

		private double quantity;

		private double currentPrice;

		private double newPrice;

		private double deptAmount;

		private double deffAmount;

		private double paidAmount;

		private double deffPrice;

		private double deff;

		private string allQuery = "";

		private IContainer components;

		private OpenFileDialog openFileDialog1;

		private ImageList imageList1;

		private TableLayoutPanel tableLayoutPanel1;

		private Label label15;

		private DataGridViewX dgvPumps;

		private DateTimePicker dtp;

		private PanelEx panelEx2;

		private ButtonX btnPumpDelete;

		private ComboBoxEx cmbCurrencies;

		private ButtonX btnPumpEdit;

		private ButtonX btnAddPump;

		private ButtonX buttonX4;

		private Label label4;

		private Label label5;

		private Label label6;

		private TextBox txtQuantity;

		private TextBox txtNote;

		private ButtonX btnPumpRef;

		private Label label7;

		private ComboBoxEx cmbMaterial;

		private Label label8;

		private ComboBoxEx cmbMored;

		private TextBox txtNewPrice;

		private TextBox txtDeffAmount;

		private TextBox txtDeffPrice;

		private Label label1;

		private Label label2;

		private Label label3;

		private Label label9;

		private Label label10;

		private Label label11;

		private Label label12;

		private Label lblAccount;

		private ComboBoxEx cmbPaidAccount;

		private TextBox txtDeptAmount;

		private ComboBoxEx cmbShow;

		private DateTimePicker dtp_show;

		private TextBox txtPaidAmount;

		private ComboBoxEx cmbAccount;

		private TextBox txtCurrentPrice;

		public frmChangePrices()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			events.addFocus(cmbMored);
			events.addFocus(cmbMaterial);
			events.addFocus(txtQuantity, autoComplate: false);
			events.addFocus(txtCurrentPrice, autoComplate: false);
			events.addFocus(txtNewPrice, autoComplate: false);
			events.addFocus(txtDeffPrice, autoComplate: false);
			events.addFocus(txtDeffAmount, autoComplate: false);
			events.addFocus(cmbPaidAccount);
			events.addFocus(cmbAccount);
			events.addFocus(txtNote, autoComplate: false);
			events.addFocus(txtDeptAmount, autoComplate: false);
			events.addFocus(txtPaidAmount, autoComplate: false);
			events.addFocus(cmbCurrencies);
			initalData();
		}

		private void getMaterials()
		{
			dtMaterials = Requests.getData("select m.*,(select case when count(*)>0 then sum(quitity) else 0 end from tblStation_EntriesDetails as en where en.materialID=m.id) as quitity from tblMaterials as m");
			cmbMaterial.DataSource = dtMaterials;
			cmbMaterial.DisplayMember = "materialName";
			cmbMaterial.ValueMember = "id";
		}

		private void initalData()
		{
			dataClass.ComboboxAccounts(ref cmbPaidAccount);
			dataClass.ComboboxAccounts(ref cmbMored, "accountNumber like '1238%'");
			dataClass.ComboboxAccounts(ref cmbAccount, "accountNumber like '1238%'");
			dtCurrencies = Requests.getData("select * from tblCurrencies");
			dataClass.ComboboxShowType(ref cmbShow, ref dtp_show);
			cmbCurrencies.DataSource = dtCurrencies;
			cmbCurrencies.DisplayMember = "currencyName";
			cmbCurrencies.ValueMember = "id";
			getMaterials();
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

		private void frmChangePrices_Load(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void pumpsClear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			getMaterials();
			cmbMaterial.SelectedIndex = -1;
			cmbMaterial.Text = "";
			processID = "0";
			EntryID = "0";
			txtCurrentPrice.Text = "0";
			txtNewPrice.Clear();
			txtDeffPrice.Text = "0";
			txtQuantity.Clear();
			txtDeffAmount.Text = "0";
			txtDeptAmount.Clear();
			txtPaidAmount.Clear();
			txtNote.Clear();
			ButtonX buttonX = btnPumpDelete;
			bool enabled = (btnPumpEdit.Enabled = false);
			buttonX.Enabled = enabled;
			cmbMaterial.Focus();
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void dgvPumpsSelection()
		{
			if (dgvPumps.Rows.Count > 1 && dgvPumps.CurrentCell.RowIndex < dgvPumps.Rows.Count - 1 && dgvPumps.CurrentCell.RowIndex >= 0 && dgvPumps.Rows[dgvPumps.CurrentCell.RowIndex].Cells[0].FormattedValue != null)
			{
				int rowIndex = dgvPumps.CurrentCell.RowIndex;
				processID = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[0]);
				EntryID = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells["EntryID"]);
				cmbMored.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[1]);
				cmbMaterial.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[2]);
				txtCurrentPrice.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[3]);
				txtNewPrice.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[4]);
				txtDeffPrice.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[5]);
				txtQuantity.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[6]);
				txtDeffAmount.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[7]);
				txtDeptAmount.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[8]);
				cmbAccount.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[9]);
				txtPaidAmount.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[10]);
				cmbPaidAccount.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[11]);
				cmbCurrencies.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[12]);
				dtp.Value = getDateVaule(dgvPumps.Rows[rowIndex].Cells[13]);
				txtNote.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[14]);
				ButtonX buttonX = btnPumpDelete;
				bool enabled = (btnPumpEdit.Enabled = true);
				buttonX.Enabled = enabled;
			}
			else
			{
				pumpsClear();
			}
		}

		private void referesh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			dgvPumps.DataSource = Requests.getData("select chP.id as [رقم],mored.accountName as [جهة الاشعار],m.materialName as [المادة],CONVERT(varchar(64), (cast(chP.currentprice AS decimal(38,18)))) as [السعر السابق],\r\nnewPrice as [السعر الجديد],CONVERT(varchar(64), (cast(chP.deffPrice AS decimal(38,18)))) as [فارق السعر],CONVERT(varchar(64), (cast(chP.quantity AS decimal(38,18)))) as[الكمية],CONVERT(varchar(64), (cast(chP.deffAmount AS decimal(38,18)))) as [فارق القيمة],\r\nCONVERT(varchar(64), (cast(chP.deptAmount AS decimal(38,18)))) as [القيمة المعتمدة],account.accountName as[حساب المبلغ],CONVERT(varchar(64), (cast(chP.paidAmount AS decimal(38,18)))) as[الباقي],paidAccount.accountName as[حساب الباقي]\r\n,c.currencyName as[العملة],convert(varchar,en.thedate,103) as [التاريخ],en.notes as[ملاحظات],userName as[المستخدم],en.EnterTime as [وقت الادخال],chp.EntryID from tblChangePrice as chP,tblaccounts as mored,tblaccounts as account,tblaccounts as paidAccount,tblcurrencies as c,tblentries as en,tblmaterials as m,tblUsers as u\r\nwhere chP.currencyId=c.id and chP.moredID=mored.id and chP.entryID=en.id and chP.paidAccount=paidAccount.id \r\nand chP.materialID=m.id and en.userId=u.id and chP.deptAccountID=account.id " + (dtp_show.Enabled ? (" and en.thedate=" + dataTypes.dataBaseDateFormat(dtp_show.Value)) : ""));
			pumpsClear();
		}

		private void dgvPumps_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (!pumpIsCleck)
			{
				dgvPumpsSelection();
				pumpIsCleck = true;
			}
		}

		private void dgvPumps_SelectionChanged(object sender, EventArgs e)
		{
			if (pumpIsCleck)
			{
				dgvPumpsSelection();
			}
		}

		private void btnPumpRef_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			referesh();
		}

		private bool checkLast()
		{
			if (Requests.getData("select * from tblChangePrice where EntryID>" + EntryID).Rows.Count > 0 || Requests.getData("select * from tblStation_EntriesDetails where EntryID>" + EntryID).Rows.Count > 0)
			{
				msg.infMsg("لايمكنك حذف او تعديل اشعار قد تمت اضافة اشعارات اخرى من بعدها");
				return false;
			}
			return true;
		}

		private void btnPumpDelete_Click(object sender, EventArgs e)
		{
			if (EntryID == "" || EntryID == "0")
			{
				msg.errorMsg("يجب تحديد سجل بشكل صحيح");
			}
			else if (checkLast())
			{
				Requests.SetData("update tblMaterials set materialPrice=convert(float," + dataTypes.getDouble(txtCurrentPrice.Text) + ") where id=" + cmbMaterial.SelectedValue);
				if (Requests.deleteWithParam("tblEntries", new string[1] { "id" }, new string[1] { EntryID }))
				{
					referesh();
				}
			}
		}

		private void buttonX4_Click_1(object sender, EventArgs e)
		{
			Close();
		}

		private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
		{
			cls_events.checkMumbers(sender, e);
		}

		private void buttonX6_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void buttonX7_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void cmbMaterial_SelectedValueChanged(object sender, EventArgs e)
		{
			if (cmbMaterial.SelectedIndex >= 0)
			{
				txtCurrentPrice.Text = dtMaterials.Rows[cmbMaterial.SelectedIndex]["materialPrice"].ToString();
				txtQuantity.Text = dtMaterials.Rows[cmbMaterial.SelectedIndex]["quitity"].ToString();
			}
			else
			{
				txtCurrentPrice.Text = "";
				txtQuantity.Text = "0";
			}
		}

		private string getDgvRowValue(DataGridViewCell row)
		{
			if (row.FormattedValue != null)
			{
				return row.FormattedValue.ToString();
			}
			return "";
		}

		private void buttonX3_Click(object sender, EventArgs e)
		{
			int cellCount = dgvPumps.GetCellCount(DataGridViewElementStates.Selected);
			if (dgvPumps.Rows.Count > 1 && cellCount > 0 && !dgvPumps.CurrentRow.Index.Equals(dgvPumps.Rows.Count - 1))
			{
				printSelected(1);
			}
		}

		private void printSelected(int type)
		{
			int cellCount = dgvPumps.GetCellCount(DataGridViewElementStates.Selected);
			ListBox listBox = new ListBox();
			int num = 0;
			int num2;
			if (cellCount <= 0 || type <= 0)
			{
				num2 = dgvPumps.Rows.Count - 1;
			}
			else
			{
				for (int num3 = cellCount - 1; num3 >= 0; num3--)
				{
					for (int i = 0; i < listBox.Items.Count; i++)
					{
						if (listBox.Items[i].Equals(dgvPumps.SelectedCells[num3].RowIndex.ToString()))
						{
							num++;
						}
					}
					if (num <= 0)
					{
						listBox.Items.Add(dgvPumps.SelectedCells[num3].RowIndex.ToString());
					}
					else
					{
						num = 0;
					}
				}
				num2 = listBox.Items.Count;
			}
			List<printModel> list = new List<printModel>();
			for (int j = 0; j < num2; j++)
			{
				int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
				DataGridViewRow dataGridViewRow = dgvPumps.Rows[index];
				if (dataGridViewRow.Index == dgvPumps.Rows.Count - 1)
				{
					break;
				}
				printModel item = new printModel
				{
					param0 = getDgvRowValue(dataGridViewRow.Cells[0]),
					param1 = getDgvRowValue(dataGridViewRow.Cells[1]),
					param2 = getDgvRowValue(dataGridViewRow.Cells[2]),
					param3 = getDgvRowValue(dataGridViewRow.Cells[3]),
					param4 = getDgvRowValue(dataGridViewRow.Cells[4]),
					param5 = getDgvRowValue(dataGridViewRow.Cells[5]),
					param6 = getDgvRowValue(dataGridViewRow.Cells[6]),
					param7 = getDgvRowValue(dataGridViewRow.Cells[7]),
					param8 = getDgvRowValue(dataGridViewRow.Cells[8]),
					param9 = getDgvRowValue(dataGridViewRow.Cells[9]),
					param10 = getDgvRowValue(dataGridViewRow.Cells[10]),
					param11 = getDgvRowValue(dataGridViewRow.Cells[11]),
					param12 = getDgvRowValue(dataGridViewRow.Cells[12]),
					param13 = getDgvRowValue(dataGridViewRow.Cells[13]),
					param14 = getDgvRowValue(dataGridViewRow.Cells[14]),
					param15 = getDgvRowValue(dataGridViewRow.Cells[15]),
					param16 = getDgvRowValue(dataGridViewRow.Cells[16]),
					param17 = getDgvRowValue(dataGridViewRow.Cells[17]),
					param18 = getDgvRowValue(dataGridViewRow.Cells[18])
				};
				list.Add(item);
			}
			rs.Value = list;
			rs.Name = "DataSet1";
			frmShowReport frmShowReport = new frmShowReport("عمليات البيع اليومية " + (dtp_show.Enabled ? ("خلال يوم " + dtp_show.Value.Date.ToString("dd/MM/yyyy")) : ""));
			frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
			frmShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
			frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System.PL.stationSystem.reports.rptDailyRows.rdlc";
			frmShowReport.reportViewer1.LocalReport.Refresh();
			frmShowReport.Show();
		}

		private void buttonX2_Click_1(object sender, EventArgs e)
		{
			if (dgvPumps.Rows.Count > 0)
			{
				printSelected(0);
			}
		}

		private void cmbShow_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void txtPayAmount_TextChanged(object sender, EventArgs e)
		{
		}

		private void txtPrice_TextChanged(object sender, EventArgs e)
		{
		}

		private void btnPumpEdit_Click(object sender, EventArgs e)
		{
			if (chechValues(isEdit: true))
			{
				string text = AccountCeilingPosting.RunBatch(allQuery,Convert.ToInt64(EntryID),ceilingPlan.ToString());
				if (text == "ok")
				{
					msg.infMsg();
					referesh();
				}
				else
				{
					msg.errorMsg(text);
				}
			}
		}

		private bool chechValues(bool isEdit = false)
		{
			ceilingPlan.Clear();
			if (!events.checkComboboxEX(ref cmbMored, "جهة الاشعار"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbMaterial, "المادة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbCurrencies, "العملة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbAccount, "حساب المبلغ"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbPaidAccount, "حساب الباقي"))
			{
				return false;
			}
			if (!events.checkNumberTextbox(ref txtNewPrice, "السعر الجديد"))
			{
				return false;
			}
			if (!events.checkNumberTextbox(ref txtDeptAmount, "المبلغ المعتمد"))
			{
				return false;
			}
			if (Requests.getData("select * from tblAccounts where accountName='فوارق تغيير اسعار المشتقات'").Rows.Count <= 0)
			{
				msg.errorMsg("يجب اضافة حساب فوارق تغيير اسعار المشتقات");
				return false;
			}
			if (!isEdit)
			{
				allQuery = insertQuery.q1_declareAll();
				allQuery += insertQuery.q2_insertEntries("فارق تغيير اسعار البيع", dtp.Value.Date, txtNote.Text);
				allQuery += insertQuery.q3_insertDoc("tblChangePrice", string.Concat("insert into tblChangePrice values(", cmbMored.SelectedValue, ",", cmbMaterial.SelectedValue, ",convert(float,", dataTypes.getDouble(txtQuantity.Text), "),convert(float,", dataTypes.getDouble(txtCurrentPrice.Text), "),convert(float,", dataTypes.getDouble(txtNewPrice.Text), "),convert(float,", dataTypes.getDouble(txtDeffPrice.Text), "),convert(float,", dataTypes.getDouble(txtDeffAmount.Text), "),convert(float,", dataTypes.getDouble(txtDeptAmount.Text), "),", cmbAccount.SelectedValue, ",convert(float,", dataTypes.getDouble(txtPaidAmount.Text), "),", cmbPaidAccount.SelectedValue, ",", cmbCurrencies.SelectedValue, ",@EntryID)"));
				allQuery += insertQuery.q4_updateEntries();
				getEntriesAmounts();
				allQuery += insertQuery.q6_insertOther("update tblMaterials set materialPrice=convert(float," + dataTypes.getDouble(txtNewPrice.Text) + ") where id=" + cmbMaterial.SelectedValue);
				allQuery += insertQuery.q7_end();
				return true;
			}
			if (!msg.questionMsg("هل ترغب في تعديل السجل المحدد؟"))
			{
				return false;
			}
			if (EntryID == "" || EntryID == "0")
			{
				msg.errorMsg("يجب تحديد سجل لتعديله");
				return false;
			}
			if (!checkLast())
			{
				return false;
			}
			allQuery = updateQuery.q1_declareAll(EntryID);
			allQuery += updateQuery.q2_updateEntries(dtp.Value.Date, txtNote.Text);
			allQuery += updateQuery.q3_updateDoc(string.Concat("update tblChangePrice set moredID=", cmbMored.SelectedValue, ",materialID=", cmbMaterial.SelectedValue, ",quantity=convert(float,", dataTypes.getDouble(txtQuantity.Text), "),currentprice=convert(float,", dataTypes.getDouble(txtCurrentPrice.Text), "),newPrice=convert(float,", dataTypes.getDouble(txtNewPrice.Text), "),deffPrice=convert(float,", dataTypes.getDouble(txtDeffPrice.Text), "),deffAmount=convert(float,", dataTypes.getDouble(txtDeffAmount.Text), "),deptAmount=convert(float,", dataTypes.getDouble(txtDeptAmount.Text), "),deptAccountId=", cmbAccount.SelectedValue, ",paidAmount=convert(float,", dataTypes.getDouble(txtPaidAmount.Text), "),paidAccount=", cmbPaidAccount.SelectedValue, ",currencyId=", cmbCurrencies.SelectedValue));
			allQuery += updateQuery.q4_updateOther("update tblMaterials set materialPrice=convert(float," + dataTypes.getDouble(txtNewPrice.Text) + ") where id=" + cmbMaterial.SelectedValue);
			allQuery += updateQuery.q4_updateOther("delete from tblEntriesDetails where parentID=@EntryID");
			getEntriesAmounts();
			allQuery += updateQuery.q6_end();
			return true;
		}

		private readonly System.Text.StringBuilder ceilingPlan = new System.Text.StringBuilder();

		private void getEntriesAmounts()
		{
			if (!(txtDeffAmount.Text.Trim() != "") || !(txtDeffAmount.Text.Trim() != "0"))
			{
				return;
			}
			if (dataTypes.getDouble(txtDeffAmount.Text) > 0.0)
			{
				allQuery += insertQuery.q5_insertMadeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeffAmount.Text)).ToString(), cmbCurrencies.SelectedValue.ToString(), dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["exchangePrice"].ToString(), "(select id from tblAccounts where accountName='فوارق تغيير اسعار المشتقات')", "مقابل الفارق في تغيير سعر بيع ال" + cmbMaterial.Text + " الكمية المتوفرة " + txtQuantity.Text + " لتر السعر السابق " + txtCurrentPrice.Text + " والسعر الجديد " + txtNewPrice.Text + " " + txtNote.Text, ceilingPlan);
				if (dataTypes.getDouble(txtDeptAmount.Text) != 0.0)
				{
					allQuery += insertQuery.q5_insertDaeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeptAmount.Text)).ToString(), cmbCurrencies.SelectedValue.ToString(), dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["exchangePrice"].ToString(), cmbAccount.SelectedValue.ToString(), "مقابل المبلغ المعتمد من الفارق في تغيير سعر بيع ال" + cmbMaterial.Text + " الكمية المتوفرة " + txtQuantity.Text + " لتر السعر السابق " + txtCurrentPrice.Text + " والسعر الجديد " + txtNewPrice.Text + " " + txtNote.Text, ceilingPlan);
				}
				if (dataTypes.getDouble(txtPaidAmount.Text) != 0.0)
				{
					allQuery += insertQuery.q5_insertDaeenEntriesDetails(dataTypes.getDouble(txtPaidAmount.Text).ToString(), cmbCurrencies.SelectedValue.ToString(), dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["exchangePrice"].ToString(), cmbPaidAccount.SelectedValue.ToString(), "مقابل الباقي في فارق تغيير سعر بيع ال" + cmbMaterial.Text + " الكمية المتوفرة " + txtQuantity.Text + " لتر السعر السابق " + txtCurrentPrice.Text + " والسعر الجديد " + txtNewPrice.Text + " " + txtNote.Text, ceilingPlan);
				}
			}
			else if (dataTypes.getDouble(txtDeffAmount.Text) < 0.0)
			{
				allQuery += insertQuery.q5_insertDaeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeffAmount.Text)).ToString(), cmbCurrencies.SelectedValue.ToString(), dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["exchangePrice"].ToString(), "(select id from tblAccounts where accountName='فوارق تغيير اسعار المشتقات')", "مقابل الفارق في تغيير سعر بيع ال" + cmbMaterial.Text + " الكمية المتوفرة " + txtQuantity.Text + " لتر السعر السابق " + txtCurrentPrice.Text + " والسعر الجديد " + txtNewPrice.Text + " " + txtNote.Text, ceilingPlan);
				if (dataTypes.getDouble(txtDeptAmount.Text) != 0.0)
				{
					allQuery += insertQuery.q5_insertMadeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeptAmount.Text)).ToString(), cmbCurrencies.SelectedValue.ToString(), dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["exchangePrice"].ToString(), cmbAccount.SelectedValue.ToString(), "مقابل المبلغ المعتمد من الفارق في تغيير سعر بيع ال" + cmbMaterial.Text + " الكمية المتوفرة " + txtQuantity.Text + " لتر السعر السابق " + txtCurrentPrice.Text + " والسعر الجديد " + txtNewPrice.Text + " " + txtNote.Text, ceilingPlan);
				}
				if (dataTypes.getDouble(txtPaidAmount.Text) != 0.0)
				{
					allQuery += insertQuery.q5_insertMadeenEntriesDetails(dataTypes.getDouble(txtPaidAmount.Text).ToString(), cmbCurrencies.SelectedValue.ToString(), dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["exchangePrice"].ToString(), cmbPaidAccount.SelectedValue.ToString(), "مقابل الباقي في فارق تغيير سعر بيع ال" + cmbMaterial.Text + " الكمية المتوفرة " + txtQuantity.Text + " لتر السعر السابق " + txtCurrentPrice.Text + " والسعر الجديد " + txtNewPrice.Text + " " + txtNote.Text, ceilingPlan);
				}
			}
		}

		private void btnAddPump_Click(object sender, EventArgs e)
		{
			if (chechValues())
			{
				string text = AccountCeilingPosting.RunBatch(allQuery,0,ceilingPlan.ToString());
				if (text == "ok")
				{
					referesh();
				}
				else
				{
					msg.errorMsg(text);
				}
			}
		}

		private void cmbMored_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbMored.Focused)
			{
				cmbAccount.SelectedValue = cmbMored.SelectedValue;
			}
		}

		private void cmbMaterial_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void txtDeffAmount_TextChanged(object sender, EventArgs e)
		{
			calcAmount();
		}

		private void calcAmount()
		{
			deptAmount = (deffAmount = (paidAmount = 0.0));
			if (txtDeffAmount.Text.Trim() != "")
			{
				deffAmount = dataTypes.getDouble(txtDeffAmount.Text.Trim());
			}
			if (txtDeptAmount.Text.Trim() != "")
			{
				deptAmount = dataTypes.getDouble(txtDeptAmount.Text.Trim());
			}
			txtPaidAmount.Text = dataTypes.FormatNumber(Math.Abs(deffAmount) - deptAmount);
		}

		private void calc()
		{
			quantity = (currentPrice = (newPrice = 0.0));
			if (txtQuantity.Text.Trim() != "")
			{
				quantity = dataTypes.getDouble(txtQuantity.Text.Trim());
			}
			if (txtCurrentPrice.Text.Trim() != "")
			{
				currentPrice = dataTypes.getDouble(txtCurrentPrice.Text.Trim());
			}
			if (txtNewPrice.Text.Trim() != "")
			{
				newPrice = dataTypes.getDouble(txtNewPrice.Text.Trim());
			}
			if (newPrice != 0.0)
			{
				deffPrice = newPrice - currentPrice;
				txtDeffPrice.Text = dataTypes.FormatNumber(deffPrice);
				if (deffPrice < 0.0)
				{
					txtDeffPrice.BackColor = Color.Red;
				}
				else if (deffPrice > 0.0)
				{
					txtDeffPrice.BackColor = Color.LightSeaGreen;
				}
				else
				{
					txtDeffPrice.BackColor = Color.White;
				}
				deff = deffPrice * quantity;
				txtDeffAmount.Text = dataTypes.FormatNumber(deff);
				if (deff < 0.0)
				{
					txtDeffAmount.BackColor = Color.Red;
				}
				else if (deff > 0.0)
				{
					txtDeffAmount.BackColor = Color.LightSeaGreen;
				}
				else
				{
					txtDeffAmount.BackColor = Color.White;
				}
			}
		}

		private void txtCurrentRead_TextChanged(object sender, EventArgs e)
		{
			calc();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frmChangePrices));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.txtCurrentPrice = new System.Windows.Forms.TextBox();
			this.cmbAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txtPaidAmount = new System.Windows.Forms.TextBox();
			this.dtp_show = new System.Windows.Forms.DateTimePicker();
			this.cmbShow = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txtDeptAmount = new System.Windows.Forms.TextBox();
			this.cmbPaidAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.lblAccount = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.txtDeffPrice = new System.Windows.Forms.TextBox();
			this.txtDeffAmount = new System.Windows.Forms.TextBox();
			this.txtNewPrice = new System.Windows.Forms.TextBox();
			this.cmbMored = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label8 = new System.Windows.Forms.Label();
			this.cmbMaterial = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label7 = new System.Windows.Forms.Label();
			this.btnPumpRef = new DevComponents.DotNetBar.ButtonX();
			this.txtNote = new System.Windows.Forms.TextBox();
			this.txtQuantity = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.buttonX4 = new DevComponents.DotNetBar.ButtonX();
			this.btnAddPump = new DevComponents.DotNetBar.ButtonX();
			this.btnPumpEdit = new DevComponents.DotNetBar.ButtonX();
			this.cmbCurrencies = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.btnPumpDelete = new DevComponents.DotNetBar.ButtonX();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.dtp = new System.Windows.Forms.DateTimePicker();
			this.dgvPumps = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.label15 = new System.Windows.Forms.Label();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).BeginInit();
			base.SuspendLayout();
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "floder.png");
			this.imageList1.Images.SetKeyName(1, "account.png");
			this.openFileDialog1.FileName = "openFileDialog1";
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel1.ColumnCount = 7;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.Controls.Add(this.label15, 4, 7);
			this.tableLayoutPanel1.Controls.Add(this.dgvPumps, 0, 11);
			this.tableLayoutPanel1.Controls.Add(this.dtp, 5, 7);
			this.tableLayoutPanel1.Controls.Add(this.panelEx2, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpDelete, 2, 10);
			this.tableLayoutPanel1.Controls.Add(this.cmbCurrencies, 5, 4);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpEdit, 3, 10);
			this.tableLayoutPanel1.Controls.Add(this.btnAddPump, 1, 10);
			this.tableLayoutPanel1.Controls.Add(this.buttonX4, 5, 10);
			this.tableLayoutPanel1.Controls.Add(this.label4, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.label5, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.label6, 1, 7);
			this.tableLayoutPanel1.Controls.Add(this.txtQuantity, 2, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtNote, 2, 7);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpRef, 4, 10);
			this.tableLayoutPanel1.Controls.Add(this.label7, 4, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbMaterial, 5, 1);
			this.tableLayoutPanel1.Controls.Add(this.label8, 4, 2);
			this.tableLayoutPanel1.Controls.Add(this.cmbMored, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.txtNewPrice, 2, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtDeffAmount, 2, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtDeffPrice, 5, 3);
			this.tableLayoutPanel1.Controls.Add(this.label1, 4, 3);
			this.tableLayoutPanel1.Controls.Add(this.label2, 4, 4);
			this.tableLayoutPanel1.Controls.Add(this.label3, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.label9, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.label10, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.label11, 4, 5);
			this.tableLayoutPanel1.Controls.Add(this.label12, 1, 6);
			this.tableLayoutPanel1.Controls.Add(this.lblAccount, 4, 6);
			this.tableLayoutPanel1.Controls.Add(this.cmbPaidAccount, 5, 6);
			this.tableLayoutPanel1.Controls.Add(this.txtDeptAmount, 2, 5);
			this.tableLayoutPanel1.Controls.Add(this.cmbShow, 5, 8);
			this.tableLayoutPanel1.Controls.Add(this.dtp_show, 5, 9);
			this.tableLayoutPanel1.Controls.Add(this.txtPaidAmount, 2, 6);
			this.tableLayoutPanel1.Controls.Add(this.cmbAccount, 5, 5);
			this.tableLayoutPanel1.Controls.Add(this.txtCurrentPrice, 5, 2);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 12;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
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
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1174, 735);
			this.tableLayoutPanel1.TabIndex = 1;
			this.txtCurrentPrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtCurrentPrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtCurrentPrice.Location = new System.Drawing.Point(265, 60);
			this.txtCurrentPrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtCurrentPrice.Name = "txtCurrentPrice";
			this.txtCurrentPrice.ReadOnly = true;
			this.txtCurrentPrice.Size = new System.Drawing.Size(207, 23);
			this.txtCurrentPrice.TabIndex = 1;
			this.txtCurrentPrice.TabStop = false;
			this.txtCurrentPrice.Text = "0";
			this.txtCurrentPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtCurrentPrice.TextChanged += new System.EventHandler(txtCurrentRead_TextChanged);
			this.txtCurrentPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.cmbAccount.DisplayMember = "Text";
			this.cmbAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbAccount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbAccount.FormattingEnabled = true;
			this.cmbAccount.ItemHeight = 18;
			this.cmbAccount.Location = new System.Drawing.Point(265, 133);
			this.cmbAccount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbAccount.Name = "cmbAccount";
			this.cmbAccount.Size = new System.Drawing.Size(207, 24);
			this.cmbAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbAccount.TabIndex = 4;
			this.tableLayoutPanel1.SetColumnSpan(this.txtPaidAmount, 2);
			this.txtPaidAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPaidAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPaidAmount.Location = new System.Drawing.Point(590, 158);
			this.txtPaidAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPaidAmount.Name = "txtPaidAmount";
			this.txtPaidAmount.ReadOnly = true;
			this.txtPaidAmount.Size = new System.Drawing.Size(225, 23);
			this.txtPaidAmount.TabIndex = 2;
			this.txtPaidAmount.TabStop = false;
			this.txtPaidAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtPaidAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.dtp_show.CustomFormat = "dd/MM/yyyy";
			this.dtp_show.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp_show.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp_show.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp_show.Location = new System.Drawing.Point(265, 239);
			this.dtp_show.Name = "dtp_show";
			this.dtp_show.RightToLeftLayout = true;
			this.dtp_show.Size = new System.Drawing.Size(207, 23);
			this.dtp_show.TabIndex = 1032;
			this.dtp_show.TabStop = false;
			this.cmbShow.DisplayMember = "Text";
			this.cmbShow.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbShow.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShow.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbShow.FormattingEnabled = true;
			this.cmbShow.ItemHeight = 18;
			this.cmbShow.Location = new System.Drawing.Point(265, 211);
			this.cmbShow.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbShow.Name = "cmbShow";
			this.cmbShow.Size = new System.Drawing.Size(207, 24);
			this.cmbShow.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShow.TabIndex = 1;
			this.cmbShow.TabStop = false;
			this.cmbShow.ValueMember = "عرض حساب تاريخ";
			this.tableLayoutPanel1.SetColumnSpan(this.txtDeptAmount, 2);
			this.txtDeptAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtDeptAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtDeptAmount.Location = new System.Drawing.Point(590, 133);
			this.txtDeptAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtDeptAmount.Name = "txtDeptAmount";
			this.txtDeptAmount.Size = new System.Drawing.Size(225, 23);
			this.txtDeptAmount.TabIndex = 3;
			this.txtDeptAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtDeptAmount.TextChanged += new System.EventHandler(txtDeffAmount_TextChanged);
			this.txtDeptAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.cmbPaidAccount.DisplayMember = "Text";
			this.cmbPaidAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbPaidAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbPaidAccount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbPaidAccount.FormattingEnabled = true;
			this.cmbPaidAccount.ItemHeight = 18;
			this.cmbPaidAccount.Location = new System.Drawing.Point(265, 158);
			this.cmbPaidAccount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbPaidAccount.Name = "cmbPaidAccount";
			this.cmbPaidAccount.Size = new System.Drawing.Size(207, 24);
			this.cmbPaidAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbPaidAccount.TabIndex = 5;
			this.lblAccount.AutoSize = true;
			this.lblAccount.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblAccount.Location = new System.Drawing.Point(478, 158);
			this.lblAccount.Name = "lblAccount";
			this.lblAccount.Size = new System.Drawing.Size(106, 25);
			this.lblAccount.TabIndex = 17;
			this.lblAccount.Text = "حساب الباقي";
			this.lblAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new System.Drawing.Point(821, 158);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(88, 25);
			this.label12.TabIndex = 17;
			this.label12.Text = "الباقي";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label11.AutoSize = true;
			this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label11.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new System.Drawing.Point(478, 133);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(106, 25);
			this.label11.TabIndex = 17;
			this.label11.Text = "حساب المبلغ";
			this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label10.AutoSize = true;
			this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label10.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new System.Drawing.Point(821, 133);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(88, 25);
			this.label10.TabIndex = 17;
			this.label10.Text = "المبلغ المعتمد";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label9.AutoSize = true;
			this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label9.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new System.Drawing.Point(821, 108);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(88, 25);
			this.label9.TabIndex = 17;
			this.label9.Text = "فارق القيمة";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new System.Drawing.Point(821, 84);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(88, 24);
			this.label3.TabIndex = 17;
			this.label3.Text = "السعر الجديد";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new System.Drawing.Point(478, 108);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(106, 25);
			this.label2.TabIndex = 17;
			this.label2.Text = "العملة";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new System.Drawing.Point(478, 84);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(106, 24);
			this.label1.TabIndex = 17;
			this.label1.Text = "فارق الاسعار";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtDeffPrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtDeffPrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtDeffPrice.Location = new System.Drawing.Point(265, 84);
			this.txtDeffPrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtDeffPrice.Name = "txtDeffPrice";
			this.txtDeffPrice.ReadOnly = true;
			this.txtDeffPrice.Size = new System.Drawing.Size(207, 23);
			this.txtDeffPrice.TabIndex = 2;
			this.txtDeffPrice.TabStop = false;
			this.txtDeffPrice.Text = "0";
			this.txtDeffPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtDeffPrice.TextChanged += new System.EventHandler(txtCurrentRead_TextChanged);
			this.txtDeffPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.tableLayoutPanel1.SetColumnSpan(this.txtDeffAmount, 2);
			this.txtDeffAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtDeffAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtDeffAmount.Location = new System.Drawing.Point(590, 108);
			this.txtDeffAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtDeffAmount.Name = "txtDeffAmount";
			this.txtDeffAmount.ReadOnly = true;
			this.txtDeffAmount.Size = new System.Drawing.Size(225, 23);
			this.txtDeffAmount.TabIndex = 2;
			this.txtDeffAmount.TabStop = false;
			this.txtDeffAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtDeffAmount.TextChanged += new System.EventHandler(txtDeffAmount_TextChanged);
			this.txtDeffAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.tableLayoutPanel1.SetColumnSpan(this.txtNewPrice, 2);
			this.txtNewPrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtNewPrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtNewPrice.Location = new System.Drawing.Point(590, 84);
			this.txtNewPrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtNewPrice.Name = "txtNewPrice";
			this.txtNewPrice.Size = new System.Drawing.Size(225, 23);
			this.txtNewPrice.TabIndex = 2;
			this.txtNewPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtNewPrice.TextChanged += new System.EventHandler(txtCurrentRead_TextChanged);
			this.txtNewPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.cmbMored.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbMored.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbMored, 2);
			this.cmbMored.DisplayMember = "Text";
			this.cmbMored.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbMored.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbMored.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbMored.FormattingEnabled = true;
			this.cmbMored.ItemHeight = 18;
			this.cmbMored.Location = new System.Drawing.Point(590, 35);
			this.cmbMored.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbMored.Name = "cmbMored";
			this.cmbMored.Size = new System.Drawing.Size(225, 24);
			this.cmbMored.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMored.TabIndex = 0;
			this.cmbMored.SelectedIndexChanged += new System.EventHandler(cmbMored_SelectedIndexChanged);
			this.label8.AutoSize = true;
			this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new System.Drawing.Point(478, 60);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(106, 24);
			this.label8.TabIndex = 17;
			this.label8.Text = "السعر السابق";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbMaterial.DisplayMember = "Text";
			this.cmbMaterial.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbMaterial.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbMaterial.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbMaterial.FormattingEnabled = true;
			this.cmbMaterial.ItemHeight = 18;
			this.cmbMaterial.Location = new System.Drawing.Point(265, 35);
			this.cmbMaterial.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbMaterial.Name = "cmbMaterial";
			this.cmbMaterial.Size = new System.Drawing.Size(207, 24);
			this.cmbMaterial.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMaterial.TabIndex = 1;
			this.cmbMaterial.SelectedIndexChanged += new System.EventHandler(cmbMaterial_SelectedIndexChanged);
			this.cmbMaterial.SelectedValueChanged += new System.EventHandler(cmbMaterial_SelectedValueChanged);
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new System.Drawing.Point(478, 31);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(106, 29);
			this.label7.TabIndex = 17;
			this.label7.Text = "المادة";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnPumpRef.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpRef.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpRef.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpRef.Image = (System.Drawing.Image)resources.GetObject("btnPumpRef.Image");
			this.btnPumpRef.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpRef.ImageTextSpacing = 5;
			this.btnPumpRef.Location = new System.Drawing.Point(476, 268);
			this.btnPumpRef.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpRef.Name = "btnPumpRef";
			this.btnPumpRef.Size = new System.Drawing.Size(110, 33);
			this.btnPumpRef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpRef.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpRef.TabIndex = 12;
			this.btnPumpRef.Text = "تحديث";
			this.btnPumpRef.Click += new System.EventHandler(btnPumpRef_Click);
			this.tableLayoutPanel1.SetColumnSpan(this.txtNote, 2);
			this.txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtNote.Location = new System.Drawing.Point(590, 183);
			this.txtNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtNote.Multiline = true;
			this.txtNote.Name = "txtNote";
			this.tableLayoutPanel1.SetRowSpan(this.txtNote, 3);
			this.txtNote.Size = new System.Drawing.Size(225, 81);
			this.txtNote.TabIndex = 7;
			this.tableLayoutPanel1.SetColumnSpan(this.txtQuantity, 2);
			this.txtQuantity.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtQuantity.Location = new System.Drawing.Point(590, 60);
			this.txtQuantity.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtQuantity.Name = "txtQuantity";
			this.txtQuantity.ReadOnly = true;
			this.txtQuantity.Size = new System.Drawing.Size(225, 23);
			this.txtQuantity.TabIndex = 1;
			this.txtQuantity.TabStop = false;
			this.txtQuantity.Text = "0";
			this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtQuantity.TextChanged += new System.EventHandler(txtCurrentRead_TextChanged);
			this.txtQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new System.Drawing.Point(821, 183);
			this.label6.Name = "label6";
			this.label6.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
			this.label6.Size = new System.Drawing.Size(88, 24);
			this.label6.TabIndex = 17;
			this.label6.Text = "ملاحظات";
			this.label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new System.Drawing.Point(821, 60);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(88, 24);
			this.label5.TabIndex = 17;
			this.label5.Text = "الكمية الحالية";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new System.Drawing.Point(821, 31);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(88, 29);
			this.label4.TabIndex = 17;
			this.label4.Text = "جهة الاشعار";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.buttonX4.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX4.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX4.Image = (System.Drawing.Image)resources.GetObject("buttonX4.Image");
			this.buttonX4.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX4.ImageTextSpacing = 5;
			this.buttonX4.Location = new System.Drawing.Point(264, 268);
			this.buttonX4.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.buttonX4.Name = "buttonX4";
			this.buttonX4.Size = new System.Drawing.Size(210, 33);
			this.buttonX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX4.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX4.TabIndex = 16;
			this.buttonX4.Text = "خــــروج";
			this.buttonX4.Click += new System.EventHandler(buttonX4_Click_1);
			this.btnAddPump.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnAddPump.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnAddPump.Image = (System.Drawing.Image)resources.GetObject("btnAddPump.Image");
			this.btnAddPump.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnAddPump.ImageTextSpacing = 5;
			this.btnAddPump.Location = new System.Drawing.Point(819, 268);
			this.btnAddPump.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnAddPump.Name = "btnAddPump";
			this.btnAddPump.Size = new System.Drawing.Size(92, 33);
			this.btnAddPump.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnAddPump.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnAddPump.TabIndex = 9;
			this.btnAddPump.Text = "اضافة";
			this.btnAddPump.Click += new System.EventHandler(btnAddPump_Click);
			this.btnPumpEdit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpEdit.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpEdit.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpEdit.Enabled = false;
			this.btnPumpEdit.Image = (System.Drawing.Image)resources.GetObject("btnPumpEdit.Image");
			this.btnPumpEdit.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpEdit.ImageTextSpacing = 5;
			this.btnPumpEdit.Location = new System.Drawing.Point(588, 268);
			this.btnPumpEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpEdit.Name = "btnPumpEdit";
			this.btnPumpEdit.Size = new System.Drawing.Size(119, 33);
			this.btnPumpEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpEdit.TabIndex = 11;
			this.btnPumpEdit.Text = "تعديل";
			this.btnPumpEdit.Click += new System.EventHandler(btnPumpEdit_Click);
			this.cmbCurrencies.DisplayMember = "Text";
			this.cmbCurrencies.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbCurrencies.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbCurrencies.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbCurrencies.FormattingEnabled = true;
			this.cmbCurrencies.ItemHeight = 18;
			this.cmbCurrencies.Location = new System.Drawing.Point(265, 108);
			this.cmbCurrencies.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbCurrencies.Name = "cmbCurrencies";
			this.cmbCurrencies.Size = new System.Drawing.Size(207, 24);
			this.cmbCurrencies.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbCurrencies.TabIndex = 6;
			this.btnPumpDelete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpDelete.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpDelete.Enabled = false;
			this.btnPumpDelete.Image = (System.Drawing.Image)resources.GetObject("btnPumpDelete.Image");
			this.btnPumpDelete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpDelete.ImageTextSpacing = 5;
			this.btnPumpDelete.Location = new System.Drawing.Point(709, 268);
			this.btnPumpDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpDelete.Name = "btnPumpDelete";
			this.btnPumpDelete.Size = new System.Drawing.Size(108, 33);
			this.btnPumpDelete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpDelete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpDelete.TabIndex = 10;
			this.btnPumpDelete.Text = "حذف";
			this.btnPumpDelete.Click += new System.EventHandler(btnPumpDelete_Click);
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx2, 5);
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx2.Location = new System.Drawing.Point(262, 0);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(650, 31);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 90;
			this.panelEx2.TabIndex = 1031;
			this.panelEx2.Text = "اشعارات تغيير اسعار بيع المشتقات النفطية";
			this.panelEx2.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseDown);
			this.panelEx2.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseMove);
			this.panelEx2.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseUp);
			this.dtp.CustomFormat = "dd/MM/yyyy";
			this.dtp.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp.Location = new System.Drawing.Point(265, 183);
			this.dtp.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.dtp.Name = "dtp";
			this.dtp.RightToLeftLayout = true;
			this.dtp.Size = new System.Drawing.Size(207, 23);
			this.dtp.TabIndex = 8;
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
			this.dgvPumps.Location = new System.Drawing.Point(3, 304);
			this.dgvPumps.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvPumps.Name = "dgvPumps";
			this.dgvPumps.Size = new System.Drawing.Size(1168, 428);
			this.dgvPumps.TabIndex = 15;
			this.dgvPumps.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvPumps_CellClick);
			this.dgvPumps.SelectionChanged += new System.EventHandler(dgvPumps_SelectionChanged);
			this.label15.AutoSize = true;
			this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label15.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new System.Drawing.Point(478, 187);
			this.label15.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(106, 20);
			this.label15.TabIndex = 1033;
			this.label15.Text = "تاريخ الاشعار";
			this.label15.TextAlign = System.Drawing.ContentAlignment.TopRight;
			base.AcceptButton = this.btnAddPump;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1174, 735);
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmChangePrices";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "شاشة تغيير اسعار المشتقات النفطية";
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).EndInit();
			base.ResumeLayout(false);
		}
	}
}
