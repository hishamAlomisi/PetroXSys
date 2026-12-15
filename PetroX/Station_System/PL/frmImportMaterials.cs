using System;
using System.Globalization;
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
using Station_System.PL.stationSystem;
using Station_System.Properties;
using dataAcess;
using dataAcess.Reports;
using dataAcess.forms;

namespace Station_System.PL
{
	public class frmImportMaterials : dataAcess.BaseForm
	{
		private System.DateTime? loadedTransactionDate;

		public override bool OpenStatementDocument(dataAcess.Presentation.StatementDocument document)
		{
			string entry = document.EntryId.ToString(System.Globalization.CultureInfo.InvariantCulture);
			if (billEntryID == entry && clickedForEdit) return true;
			if ((beginInsert && reallyAdd || clickedForEdit && reallyEdit) &&
				!msg.questionMsg("هناك تغييرات على الفاتورة الحالية. هل ترغب بمغادرتها قبل الحفظ؟")) return false;
			reallyAdd = reallyEdit = false;
			if (document.Date.HasValue) dtp_show.Value = document.Date.Value;
			getAllBills();
			getBillRows();
			int index = dataAcess.Presentation.StatementDocuments.Find(dtAllBills, "EntryID", document.EntryId);
			if (index < 0) return false;
			getCurrentBill(index + 1);
			return billEntryID == entry;
		}

		private ButtonX btnTankDistribution;

		private DataTable dtMaterials = new DataTable();

		private DataTable dtAllAccounts = new DataTable();

		private DataTable dtCurrencies = new DataTable();

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private string processID = "0";

		private string allQuery = "";

		private int rowIndex = -1;

		private bool beginInsert;

		private DataTable dtBillRows = new DataTable();

		private bool pumpIsCleck;

		private double amount;

		private cls_events cls_events = new cls_events();

		private double price;

		private double quantity;

		private double totalAmount;

		private double payAmount;

		private DataTable dtAllBills = new DataTable();
		private bool historyFiltersReady;

		private string BuyEntryID = "0";

		private string billEntryID = "0";

		private int billsCount;

		private int currentBill = -1;

		private int billRowIndex = -1;

		private bool clickedForEdit;

		private bool reallyEdit;

		private ReportDataSource rs = new ReportDataSource();

		public bool reallyAdd;

		private double allTotalAmount;

		private IContainer components;

		private OpenFileDialog openFileDialog1;

		private ImageList imageList1;

		private DataGridViewX dgvPumps;

		private TableLayoutPanel tableLayoutPanel2;

		private TableLayoutPanel tableLayoutPanel1;

		private TextBox txtAllAmount;

		private DateTimePicker dtp_show;

		private PanelEx panelEx2;

		private ComboBoxEx cmbShow;

		private ComboItem comboItem3;

		private ComboItem comboItem4;

		private ButtonX btnPumpDelete;

		private ButtonX btnPumpEdit;

		private ButtonX btnAddPump;

		private Label label5;

		private TextBox txtTotal;

		private ButtonX btnPumpRef;

		private Label label7;

		private ComboBoxEx cmbMaterial;

		private Label label8;

		private TextBox txtQuantity;

		private TextBox txtPrice;

		private Label label3;

		private ButtonX buttonX5;

		private Label label16;

		private TextBox txtBillNumber;

		private DateTimePicker dtp;

		private Label label17;

		private Label label18;

		private ComboBoxEx cmbCurrencies;

		private Label label13;

		private TextBox txtPayAmount;

		private Label label10;

		private TextBox txtPaidAmount;

		private Label label19;

		private ComboBoxEx txtPushType;

		private Label label12;

		private Label lblAccount;

		private ComboBoxEx txtAccount;

		private TextBox txtNote;

		private Label label20;

		private ButtonX buttonX8;

		private ButtonX buttonX7;

		private ButtonX buttonX1;

		private ButtonX buttonX6;

		private ButtonX buttonX9;

		private ButtonX buttonX2;

		private Label label6;

		private ComboBoxEx cmbMored;

		private Label label11;

		private ComboBoxEx txtDriver;

		private Label label15;

		private TextBox txtTrakNumber;

		private TextBox txtMoredNote;

		private Label label21;

		private Label label22;

		private ComboBoxEx cmbReciever;

		private ButtonX buttonX3;

		private Label label1;

		private Label lblCurrency;

		private TableLayoutPanel tableLayoutPanel3;

		private ButtonX buttonX4;

		private ButtonX buttonX10;

		private Label lblPage;

		private ButtonX buttonX11;

		private ButtonX buttonX12;

		private ButtonX buttonX13;

		public frmImportMaterials()
		{
			InitializeComponent();
			InitializeTankDistributionButton();
			layoutSettings.checkTableLay(this);
			events.addFocus(cmbMored, autoComplate: false);
			events.addFocus(cmbMaterial);
			events.addFocus(txtTotal);
			events.addFocus(txtQuantity, autoComplate: false);
			events.addFocus(txtPrice, autoComplate: false);
			events.addFocus(txtPayAmount, autoComplate: false);
			events.addFocus(txtDriver);
			events.addFocus(cmbReciever);
			events.addFocus(txtPushType, autoComplate: false);
			events.addFocus(txtAccount, autoComplate: false);
			events.addFocus(txtNote, autoComplate: false);
			InitializeForOpening(InitializeOpeningData);
		}

		private void InitializeOpeningData()
		{
			initalData();
			dataAcess.Presentation.NativeInputState.Focus(cmbMaterial);
			cmbShow.SelectedIndex = 0;
			buttonX1.Enabled = true;
			historyFiltersReady = true;
			currentBill = 0;
		}

		private void initalData()
		{
			dtAllAccounts = ReferenceData.Accounts("accountType='فرعي'");
			dataClass.BindAccountList(cmbMored, myData.cloneDataTable(dtAllAccounts, "accountNumber like '1238%'"));
			cmbMored.Text = "";
			txtDriver.DataSource = Requests.getData("select distinct driverName from tblImportEntries");
			txtDriver.DisplayMember = "driverName";
			txtDriver.ValueMember = "driverName";
			txtDriver.Text = "";
			cmbReciever.DataSource = Requests.getData("select distinct receiverName from tblImportEntries");
			cmbReciever.DisplayMember = "receiverName";
			cmbReciever.ValueMember = "receiverName";
			cmbReciever.Text = "";
			dtCurrencies = ReferenceData.Read(ReferenceKind.Currencies, "select * from tblCurrencies");
			cmbCurrencies.DataSource = dtCurrencies;
			cmbCurrencies.DisplayMember = "currencyName";
			cmbCurrencies.ValueMember = "id";
			dtMaterials = ReferenceData.Read(ReferenceKind.Materials, "select * from tblMaterials");
			cmbMaterial.DataSource = dtMaterials;
			cmbMaterial.DisplayMember = "materialName";
			cmbMaterial.ValueMember = "id";
			cmbMaterial.SelectedIndex = -1;
			cmbMaterial.Text = "";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("thevalue");
			dataTable.Columns.Add("theText");
			dataTable.Rows.Add("نقــــــــدا\u064b", "نقــــــــدا\u064b");
			dataTable.Rows.Add("آجل من حساب", "آجل من حساب");
			txtPushType.DataSource = dataTable;
			txtPushType.DisplayMember = "theText";
			txtPushType.ValueMember = "thevalue";
			if (txtAccount.DataSource == null)
				dataClass.BindAccountList(txtAccount, dataAcess.ConfiguredAccounts.Children(dtAllAccounts, "CashParentAccountNumber"));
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

		private void frmImportMaterials_Load(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void pumpsClear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			cmbMaterial.SelectedIndex = -1;
			cmbMaterial.Text = "";
			txtPrice.Clear();
			txtTotal.Text = "0";
			txtTotal.Clear();
			txtQuantity.Clear();
			txtPayAmount.Clear();
			processID = "0";
			ButtonX buttonX = btnPumpDelete;
			bool enabled = (btnPumpEdit.Enabled = false);
			buttonX.Enabled = enabled;
			dataAcess.Presentation.NativeInputState.Focus(cmbMaterial);
		}

		private void frmImportMaterials_Shown(object sender, EventArgs e)
		{
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
		}

		private void clearAll()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			txtBillNumber.Text = "";
			BuyEntryID = "0";
			cmbReciever.SelectedIndex = -1;
			cmbReciever.Text = "";
			txtDriver.SelectedIndex = -1;
			txtDriver.Text = "";
			txtTrakNumber.Text = "";
			txtMoredNote.Text = "";
			cmbMaterial.SelectedIndex = -1;
			cmbMaterial.Text = "";
			txtPrice.Clear();
			txtPayAmount.Clear();
			txtAllAmount.Clear();
			txtBillNumber.Clear();
			txtNote.Clear();
			processID = "0";
			ButtonX buttonX = btnPumpDelete;
			bool enabled = (btnPumpEdit.Enabled = false);
			buttonX.Enabled = enabled;
			dataAcess.Presentation.NativeInputState.Focus(cmbMaterial);
			txtTotal.Text = "0";
			txtTotal.Clear();
			txtQuantity.Clear();
			clickedForEdit = (beginInsert = (reallyEdit = (reallyAdd = false)));
			dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "BuyEntryID=0");
			hideColumns();
		}

		private bool checkPumpsModel(bool isEdit = false)
		{
			IReadOnlyList<SalesReturnMaterialQuantity> incomingMaterials;
			try { incomingMaterials = IncomingInvoiceUi.ReadGridMaterials(dgvPumps); }
			catch (Exception ex) { msg.errorMsg(ex.Message); return false; }
			if (isEdit)
			{
				if (BuyEntryID == "" || BuyEntryID == "0" || billEntryID == "" || billEntryID == "0")
				{
					msg.errorMsg("يجب تحديد سجل لتعديله");
					return false;
				}
				if (!msg.questionMsg("هل ترغب في تعديل بيانات الفاتورة"))
				{
					return false;
				}
			}
			if (dgvPumps.Rows.Count <= 1)
			{
				msg.errorMsg("لايمكن حفظ فاتورة فارغة");
				return false;
			}
			if (txtPayAmount.Text.Trim() == "")
			{
				txtPayAmount.Text = "0";
			}
			if (txtPayAmount.Text.Trim() != "0")
			{
				if (!events.checkComboboxEX(ref txtPushType, "طريقة الدفع"))
				{
					return false;
				}
				if (!events.checkComboboxEX(ref txtAccount, "الحساب"))
				{
					return false;
				}
			}
			if (!events.checkComboboxEX(ref cmbCurrencies, "العملة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbMored, "حساب المورد"))
			{
				return false;
			}
			if ((txtPayAmount.Text.Trim() == "0" || txtPayAmount.Text.Trim() == "") && txtAllAmount.Text.Trim() != "" && txtAllAmount.Text.Trim() != "0" && txtPushType.SelectedIndex == 0)
			{
				msg.warningMsg("لم يتم دفع اي مبلغ للعملية\nلذا يجب ان تكون العملية آجل");
				txtAccount.Text = cmbMored.Text;
				dataAcess.Presentation.NativeInputState.Focus(txtPushType);
				return false;
			}
			if (dataTypes.getDouble(txtPaidAmount.Text.Trim()) != dataTypes.getDouble(txtAllAmount.Text.Trim()) && txtPaidAmount.Text.Trim() != "" && txtPaidAmount.Text.Trim() != "0")
			{
				if (!msg.questionMsg("يوجد هناك " + ((dataTypes.getDouble(txtPaidAmount.Text.Trim()) < 0.0) ? ("زيادة " + Math.Abs(dataTypes.getDouble(txtPaidAmount.Text.Trim())) + " في المبلغ المدفوع") : ("نقص " + Math.Abs(dataTypes.getDouble(txtPaidAmount.Text.Trim())) + " في المبلغ المدفوع")) + "\nهل ترغب في ترحيله الى حساب " + cmbMored.Text + "?"))
				{
					return false;
				}
				if (!events.checkComboboxEX(ref cmbMored, "حساب المورد"))
				{
					return false;
				}
			}
			if (isEdit)
			{
				allQuery = string.Concat("declare @EntryID as varchar(20),@BuyEntryID as varchar(20),@buyAccountID as varchar(20)\r\n            begin\r\n           set @BuyEntryID=", BuyEntryID, ";\r\n           set @EntryID=", billEntryID, ";\r\n            set @buyAccountID=" + dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber") + ";\r\n            update tblEntries set thedate=", dataTypes.dataBaseDateFormat(dtp.Value), ",Notes='", txtNote.Text, "',UserID=", clsSettings.userID, ",EnterTime='", BusinessDate.SqlTimestamp(DateTime.Now), "',TheYear=", dtp.Value.Date.Year, " where id=@EntryID;\r\n\r\n\r\n\r\n            update tblImportEntries set billtotal=convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),puyAmount=convert(float,", dataTypes.getDouble(txtPayAmount.Text), "),PaidAmount=convert(float,", dataTypes.getDouble(txtPaidAmount.Text), "),currencyId=", cmbCurrencies.SelectedValue, ",pushType='", txtPushType.Text, "',pushAccountID=", txtAccount.SelectedValue, ",moredAccountID=", cmbMored.SelectedValue, ",driverName='", txtDriver.Text, "',trakNumber='", txtTrakNumber.Text, "',moredNote='", txtMoredNote.Text, "',receiverName='", cmbReciever.Text, "' where EntryID=@EntryID;\r\n\r\n           delete from tblStation_EntriesDetails where EntryID=@EntryID;\r\ndelete from tblImportEntriesDetails where BuyEntryID=@BuyEntryID;\r\ndelete from tblEntriesDetails where ParentID=@EntryID;\r\n            ");
				for (int i = 0; i < dgvPumps.Rows.Count - 1; i++)
				{
					allQuery = allQuery + "\r\n            insert into tblStation_EntriesDetails (materialID,storageID,quitity,price,EntryID) values(" + dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString() + "," + dgvPumps.Rows[i].Cells["storageID"].FormattedValue.ToString() + ",convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["الكمية"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["سعر اللتر"].FormattedValue.ToString()) + "),@EntryID);\r\n\r\nif not exists((select * from tblMaterialsPrices where materialID=" + dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString() + "))\r\nbegin\r\ninsert into tblMaterialsPrices (materialID,lastPrice) values(" + dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString() + ",convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["سعر اللتر"].FormattedValue.ToString()) + "));\r\nend\r\nelse\r\nbegin\r\nupdate tblMaterialsPrices set lastPrice=convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["سعر اللتر"].FormattedValue.ToString()) + ") where materialID=" + dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString() + ";\r\n\r\nend\r\n\r\n            insert into tblImportEntriesDetails (materialID,quantity,price,total,BuyEntryID) values(" + dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString() + ",convert(float," + dgvPumps.Rows[i].Cells["الكمية"].FormattedValue.ToString() + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["سعر اللتر"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["القيمة"].FormattedValue.ToString()) + "),@BuyEntryID);\r\n            ";
				}
				allQuery = string.Concat(allQuery, "\r\n            insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,-1*convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),", cmbCurrencies.SelectedValue, ",-1*(convert(float,", dataTypes.getDouble(txtAllAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), "),@buyAccountID,'مقابل فاتورة توريد مشتقات رقم '+@BuyEntryID+' من ", cmbMored.Text, " ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "'); \r\n\r\n            ");
				if (txtAllAmount.Text != "" && txtAllAmount.Text != "0" && (txtPayAmount.Text.Trim() == "" || txtPayAmount.Text.Trim() == "0"))
				{
					allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),", cmbCurrencies.SelectedValue, ",convert(float,", dataTypes.getDouble(txtAllAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), ",", txtAccount.SelectedValue, ",'مقابل قيمة فاتورة توريد مشتقات آجل رقم '+@BuyEntryID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
				}
				else
				{
					allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,convert(float,", dataTypes.getDouble(txtPayAmount.Text), "),", cmbCurrencies.SelectedValue, ",convert(float,", dataTypes.getDouble(txtPayAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), ",", txtAccount.SelectedValue, ",'مقابل قيمة فاتورة توريد مشتقات رقم '+@BuyEntryID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
					if (txtPaidAmount.Text.Trim() != "" && txtPaidAmount.Text.Trim() != "0")
					{
						allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,convert(float,", dataTypes.getDouble(txtPaidAmount.Text), "),", cmbCurrencies.SelectedValue, ",convert(float,", dataTypes.getDouble(txtPaidAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), ",", cmbMored.SelectedValue, ",'مقابل فارق في القيمة في فاتورة توريد مشتقات رقم '+@BuyEntryID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
					}
				}
				allQuery += "end";
				return SaveWithTankDistribution(incomingMaterials, true);

			}
			allQuery = string.Concat("declare @EntryID as varchar(20),@BuyEntryID as varchar(20),@buyAccountID as varchar(20)\r\n            begin\r\n            set @buyAccountID=" + dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber") + ";\r\n            insert into tblEntries (EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear) values(0,0,'فاتورة توريد مشتقات',0,", dataTypes.dataBaseDateFormat(dtp.Value), ",'", txtNote.Text, "',", clsSettings.userID, ",1,0,'", BusinessDate.SqlTimestamp(DateTime.Now), "',", dtp.Value.Date.Year, ");\r\n\r\n            set @EntryID=(select top 1 id from tblEntries where DocType='فاتورة توريد مشتقات' order by id desc);\r\n\r\n\r\n            insert into tblImportEntries (billtotal,puyAmount,PaidAmount,currencyId,pushType,pushAccountID,moredAccountID,driverName,trakNumber,moredNote,receiverName,EntryID) values(convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),convert(float,", dataTypes.getDouble(txtPayAmount.Text), "),convert(float,", dataTypes.getDouble(txtPaidAmount.Text), "),", cmbCurrencies.SelectedValue, ",'", txtPushType.Text, "',", txtAccount.SelectedValue, ",", cmbMored.SelectedValue, ",'", txtDriver.Text, "','", txtTrakNumber.Text, "','", txtMoredNote.Text, "','", cmbReciever.Text, "',@EntryID);\r\n\r\n            set @BuyEntryID =(select top 1 id from tblImportEntries where EntryID=@EntryID order by id desc);\r\n            update tblEntries set DocID=@BuyEntryID,DocNumber=@BuyEntryID,EntryNumber=@BuyEntryID where id=@EntryID;\r\n            ");
			for (int j = 0; j < dgvPumps.Rows.Count - 1; j++)
			{
				allQuery = allQuery + "\r\n            insert into tblStation_EntriesDetails (materialID,storageID,quitity,price,EntryID) values(" + dgvPumps.Rows[j].Cells["materialID"].FormattedValue.ToString() + "," + dgvPumps.Rows[j].Cells["storageID"].FormattedValue.ToString() + ",convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["الكمية"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["سعر اللتر"].FormattedValue.ToString()) + "),@EntryID);\r\n\r\nif not exists((select * from tblMaterialsPrices where materialID=" + dgvPumps.Rows[j].Cells["materialID"].FormattedValue.ToString() + "))\r\nbegin\r\ninsert into tblMaterialsPrices (materialID,lastPrice) values(" + dgvPumps.Rows[j].Cells["materialID"].FormattedValue.ToString() + ",convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["سعر اللتر"].FormattedValue.ToString()) + "));\r\nend\r\nelse\r\nbegin\r\nupdate tblMaterialsPrices set lastPrice=convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["سعر اللتر"].FormattedValue.ToString()) + ") where materialID=" + dgvPumps.Rows[j].Cells["materialID"].FormattedValue.ToString() + ";\r\n\r\nend\r\n\r\n            insert into tblImportEntriesDetails (materialID,quantity,price,total,BuyEntryID) values(" + dgvPumps.Rows[j].Cells["materialID"].FormattedValue.ToString() + ",convert(float," + dgvPumps.Rows[j].Cells["الكمية"].FormattedValue.ToString() + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["سعر اللتر"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["القيمة"].FormattedValue.ToString()) + "),@BuyEntryID);\r\n            ";
			}
			allQuery = string.Concat(allQuery, "\r\n            insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,-1*convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),", cmbCurrencies.SelectedValue, ",-1*(convert(float,", dataTypes.getDouble(txtAllAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), "),@buyAccountID,'مقابل فاتورة توريد مشتقات رقم '+@BuyEntryID+' من ", cmbMored.Text, " ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "'); \r\n\r\n            ");
			if (txtAllAmount.Text != "" && txtAllAmount.Text != "0" && (txtPayAmount.Text.Trim() == "" || txtPayAmount.Text.Trim() == "0"))
			{
				allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),", cmbCurrencies.SelectedValue, ",convert(float,", dataTypes.getDouble(txtAllAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), ",", txtAccount.SelectedValue, ",'مقابل قيمة فاتورة توريد مشتقات آجل رقم '+@BuyEntryID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
			}
			else
			{
				allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,convert(float,", dataTypes.getDouble(txtPayAmount.Text), "),", cmbCurrencies.SelectedValue, ",convert(float,", dataTypes.getDouble(txtPayAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), ",", txtAccount.SelectedValue, ",'مقابل قيمة فاتورة توريد مشتقات رقم '+@BuyEntryID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
				if (txtPaidAmount.Text.Trim() != "" && txtPaidAmount.Text.Trim() != "0")
				{
					allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,convert(float,", dataTypes.getDouble(txtPaidAmount.Text), "),", cmbCurrencies.SelectedValue, ",convert(float,", dataTypes.getDouble(txtPaidAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), ",", cmbMored.SelectedValue, ",'مقابل فارق في القيمة في فاتورة توريد مشتقات رقم '+@BuyEntryID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
				}
			}
			allQuery += "end";
			return SaveWithTankDistribution(incomingMaterials, false);

		}

		private bool addNewRow(bool isEdit = false)
		{
			if (isEdit)
			{
				if (rowIndex < 0 || rowIndex >= dtBillRows.Rows.Count || processID == "0" || processID == "")
				{
					msg.errorMsg("يجب تحديد سجل لتعديله");
					return false;
				}
				if (!msg.questionMsg("هل ترغب في تعديل البيانات"))
				{
					return false;
				}
			}
			if (!events.checkComboboxEX(ref cmbMaterial, "نوع المادة"))
			{
				return false;
			}
			if (!events.checkNumberTextbox(ref txtQuantity, "القراءة الحالية"))
			{
				return false;
			}
			if (!events.checkNumberTextbox(ref txtPrice, "سعر اللتر"))
			{
				return false;
			}
			if (isEdit)
			{
				int index = dtBillRows.Rows.IndexOf((from DataRow dtrs in dtBillRows.Rows
					where dtrs[0].ToString() == processID.ToString()
					select dtrs).Last());
				dtBillRows.Rows[index]["materialID"] = cmbMaterial.SelectedValue.ToString();
				dtBillRows.Rows[index]["storageID"] = dtMaterials.Rows[cmbMaterial.SelectedIndex]["storageID"].ToString();
				dtBillRows.Rows[index][1] = cmbMaterial.Text;
				dtBillRows.Rows[index][2] = txtQuantity.Text;
				dtBillRows.Rows[index][3] = txtPrice.Text;
				dtBillRows.Rows[index][4] = txtTotal.Text;
				return true;
			}
			DataRow dataRow = dtBillRows.NewRow();
			dataRow[0] = (dtBillRows.Rows.Count + 1).ToString();
			dataRow[1] = cmbMaterial.Text;
			dataRow[2] = txtQuantity.Text;
			dataRow[3] = txtPrice.Text;
			dataRow[4] = txtTotal.Text;
			dataRow["materialID"] = cmbMaterial.SelectedValue.ToString();
			dataRow["storageID"] = dtMaterials.Rows[cmbMaterial.SelectedIndex]["storageID"].ToString();
			dataRow["BuyEntryID"] = txtBillNumber.Text;
			dtBillRows.Rows.Add(dataRow);
			return true;
		}

		private void btnRefersh_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
		}

		private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
		{
		}

		private void cmbParentAccount_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
		}

		private void buttonX2_Click(object sender, EventArgs e)
		{
		}

		private void txtAccountName_KeyDown(object sender, KeyEventArgs e)
		{
		}

		private void cmbBranch1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void dgvPumpsSelection()
		{
			if (dgvPumps.Rows.Count > 1 && dgvPumps.CurrentCell.RowIndex < dgvPumps.Rows.Count - 1 && dgvPumps.CurrentCell.RowIndex >= 0 && dgvPumps.Rows[dgvPumps.CurrentCell.RowIndex].Cells[0].FormattedValue != null)
			{
				int index = (rowIndex = dgvPumps.CurrentCell.RowIndex);
				ButtonX buttonX = btnPumpDelete;
				bool enabled = (btnPumpEdit.Enabled = true);
				buttonX.Enabled = enabled;
				processID = dgvPumps.Rows[index].Cells[0].FormattedValue.ToString();
				cmbMaterial.Text = dgvPumps.Rows[index].Cells[1].FormattedValue.ToString();
				txtPrice.Text = dataTypes.getDouble(dgvPumps.Rows[index].Cells[3].FormattedValue.ToString()).ToString();
				txtQuantity.Text = dataTypes.getDouble(dgvPumps.Rows[index].Cells[2].FormattedValue.ToString()).ToString();
				txtTotal.Text = dataTypes.getDouble(dgvPumps.Rows[index].Cells[4].FormattedValue.ToString()).ToString();
				BuyEntryID = dgvPumps.Rows[index].Cells[5].FormattedValue.ToString();
			}
			else
			{
				refdgvRows(isClicked: false);
			}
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

		private void btnPumpRef_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			cmbMaterial.Text = "";
			cmbMaterial.SelectedIndex = -1;
			txtQuantity.Text = "";
			txtPrice.Text = "";
			dataAcess.Presentation.NativeInputState.Focus(cmbMaterial);
		}

		private void getTotalAmount()
		{
			amount = 0.0;
			if (dgvPumps.Rows.Count > 1 && txtBillNumber.Text.Trim() != "" && txtBillNumber.Text.Trim() != "0")
			{
				amount = (from DataGridViewRow row in dgvPumps.Rows
					where row.Cells["القيمة"].FormattedValue != null
					select dataTypes.getDouble(row.Cells["القيمة"].FormattedValue.ToString())).Sum();
			}
			txtAllAmount.Text = dataTypes.FormatNumber(amount);
		}

		private void btnAddPump_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "AddDetail")) return;
			if (dataAcess.Presentation.NativeInputState.Focused(cmbMaterial))
			{
				materialChanged();
			}
			else if (addNewRow())
			{
				refdgvRows();
				if (clickedForEdit)
				{
					reallyEdit = true;
				}
				if (beginInsert)
				{
					reallyAdd = true;
				}
			}
		}

		private void refdgvRows(bool isClicked = true)
		{
			if (isClicked)
			{
				dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "BuyEntryID=" + ((txtBillNumber.Text == "") ? "0" : txtBillNumber.Text));
				hideColumns();
			}
			cmbMaterial.SelectedIndex = -1;
			cmbMaterial.Text = "";
			txtPrice.Clear();
			txtTotal.Text = "0";
			txtTotal.Clear();
			txtQuantity.Clear();
			rowIndex = -1;
			processID = "0";
			ButtonX buttonX = btnPumpDelete;
			bool enabled = (btnPumpEdit.Enabled = false);
			buttonX.Enabled = enabled;
			buttonX6.Enabled = dgvPumps.Rows.Count > 1;
			dataAcess.Presentation.NativeInputState.Focus(cmbMaterial);
			getTotalAmount();
			calcAmount();
		}

		private void btnPumpEdit_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "EditDetail")) return;
			if (addNewRow(isEdit: true))
			{
				refdgvRows();
				if (clickedForEdit)
				{
					reallyEdit = true;
				}
				if (beginInsert)
				{
					reallyAdd = true;
				}
			}
		}

		private void btnPumpDelete_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "DeleteDetail")) return;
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
				refdgvRows();
				if (clickedForEdit)
				{
					reallyEdit = true;
				}
				if (beginInsert)
				{
					reallyAdd = true;
				}
			}
		}

		private void buttonX4_Click_1(object sender, EventArgs e)
		{
			if (beginInsert && reallyAdd)
			{
				clickedForEdit = false;
				if (!msg.questionMsg("لم تقم بحفظ الفاتورة الحالية\nستفقد جميع بياناتها عن المغادة قبل حفظها\nهل ترغب بمغادرة الفاتورة على اية حال؟"))
				{
					return;
				}
			}
			if (clickedForEdit && reallyEdit)
			{
				beginInsert = false;
				if (!msg.questionMsg("لقد اجريت بعض التعديلات على هذه الفاتورة\nهل ترغب بمغادرة الفاتورة قبل حفظها؟"))
				{
					return;
				}
			}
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

		private void dgvPumps_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void txtPushType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (txtPushType.SelectedIndex == 1)
			{
				lblAccount.Text = "الحساب";
				dataClass.BindAccountList(txtAccount, dataAcess.ConfiguredAccounts.Children(dtAllAccounts, "CashParentAccountNumber", true));
				txtAccount.Text = cmbMored.Text;
			}
			else if (txtPushType.SelectedIndex == 0)
			{
				lblAccount.Text = "حساب الصندوق";
				dataClass.BindAccountList(txtAccount, dataAcess.ConfiguredAccounts.Children(dtAllAccounts, "CashParentAccountNumber"));
			}
			if (clickedForEdit && dataAcess.Presentation.NativeInputState.Focused(((ComboBoxEx)sender)))
			{
				reallyEdit = true;
			}
			if (beginInsert && dataAcess.Presentation.NativeInputState.Focused(((ComboBoxEx)sender)))
			{
				reallyAdd = true;
			}
		}

		private void materialChanged()
		{
			if (cmbMaterial.SelectedIndex >= 0 && cmbMaterial.Text.Trim() != "")
			{
				txtPrice.Text = dtMaterials.Rows[cmbMaterial.SelectedIndex]["materialPrice"].ToString();
				txtQuantity.Clear();
				dataAcess.Presentation.NativeInputState.Focus(txtQuantity);
			}
			else
			{
				txtPrice.Text = "";
			}
		}

		private void cmbPump_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmbMaterial_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmbPump_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmbPump_Leave(object sender, EventArgs e)
		{
			materialChanged();
		}

		private void buttonX5_Click(object sender, EventArgs e)
		{
			new frmSearch("select en.id as [رقم],materialName as [المادة],en.quantity as [الكمية],en.price as [سعر اللتر],en.total as [القيمة],en.BuyEntryID as [رقم الفاتورة],en.materialID,m.storageID from tblImportEntriesDetails as en,tblmaterials as m where en.materialID=m.id ", ref dgvPumps).ShowDialog();
			hideColumns();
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
			frmShowReport frmShowReport = new frmShowReport("عمليات البيع اليومية " + (dtp_show.Enabled ? ("خلال يوم " + BusinessDate.Display(dtp_show.Value)) : ""));
			frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
			frmShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
			frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System.PL.stationSystem.reports.rptDailyRows.rdlc";
			frmShowReport.reportViewer1.LocalReport.Refresh();
			frmShowReport.Show();
		}

		private void dgvPumps_MouseUp(object sender, MouseEventArgs e)
		{
		}

		private void getCurrentBill(int billNumber)
		{
			try
			{
				if (beginInsert && reallyAdd)
				{
					clickedForEdit = false;
					if (!msg.questionMsg("لم تقم بحفظ الفاتورة الحالية\nستفقد جميع بياناتها عن المغادة قبل حفظها\nهل ترغب بمغادرة الفاتورة على اية حال؟"))
					{
						return;
					}
				}
				if (clickedForEdit && reallyEdit)
				{
					beginInsert = false;
					if (!msg.questionMsg("لقد اجريت بعض التعديلات على هذه الفاتورة\nهل ترغب بمغادرة الفاتورة قبل حفظها؟"))
					{
						return;
					}
				}
				if (billNumber - 1 >= 0 && billNumber - 1 < dtAllBills.Rows.Count)
				{
					billRowIndex = billNumber - 1;
					txtBillNumber.Text = dtAllBills.Rows[billNumber - 1][0].ToString();
					dtp.Value = getDateVaule(dtAllBills.Rows[billNumber - 1]["thedate"]);
					loadedTransactionDate = dtp.Value;
					cmbMored.Text = dtAllBills.Rows[billNumber - 1]["moredName"].ToString();
					txtAllAmount.Text = dtAllBills.Rows[billNumber - 1]["billtotal"].ToString();
					cmbCurrencies.Text = dtAllBills.Rows[billNumber - 1]["currencyName"].ToString();
					txtDriver.Text = dtAllBills.Rows[billNumber - 1]["driverName"].ToString();
					txtPayAmount.Text = dtAllBills.Rows[billNumber - 1]["puyAmount"].ToString();
					txtTrakNumber.Text = dtAllBills.Rows[billNumber - 1]["trakNumber"].ToString();
					txtPushType.Text = dtAllBills.Rows[billNumber - 1]["pushType"].ToString();
					txtAccount.Text = dtAllBills.Rows[billNumber - 1]["pushAccountName"].ToString();
					txtMoredNote.Text = dtAllBills.Rows[billNumber - 1]["moredNote"].ToString();
					txtNote.Text = dtAllBills.Rows[billNumber - 1]["notes"].ToString();
					cmbReciever.Text = dtAllBills.Rows[billNumber - 1]["receiverName"].ToString();
					billEntryID = dtAllBills.Rows[billNumber - 1]["EntryID"].ToString();
			UpdateTankDistributionButton();
					BuyEntryID = dtAllBills.Rows[billNumber - 1][0].ToString();
					clickedForEdit = true;
					dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "BuyEntryID=" + txtBillNumber.Text);
					clickedForEdit = true;
					reallyEdit = false;
					reallyAdd = false;
					beginInsert = false;
					hideColumns();
					currentBill = billNumber;
					lblPage.Text = currentBill + " \\ " + billsCount;
					ButtonX buttonX = buttonX8;
					bool enabled = (tableLayoutPanel1.Enabled = billEntryID != "0" && billEntryID != "");
					buttonX.Enabled = enabled;
					ButtonX buttonX2 = buttonX7;
					enabled = (buttonX9.Enabled = BuyEntryID != "" && BuyEntryID != "0");
					buttonX2.Enabled = enabled;
				}
			}
			catch (Exception ex)
			{
				msg.infMsg(ex.Message);
			}
		}

		private void getAllBills()
		{
			dtAllBills = Requests.getData("select e.*,currencyName,pushA.AccountName as pushAccountName,mored.accountName as moredName,en.thedate,en.notes,en.userID \r\nfrom tblImportEntries as e,tblentries as en,tblAccounts as pushA,tblaccounts as mored,tblcurrencies as c\r\n where e.entryID=en.id and e.moredAccountID=mored.id and e.pushAccountID=pushA.id and e.currencyID=c.id " + (dtp_show.Enabled ? (" and " + ReportDateRange.Day(dtp_show.Value).Predicate("en.thedate")) : ""));
			billsCount = dtAllBills.Rows.Count;
			currentBill = 0;
			lblPage.Text = currentBill + " \\ " + billsCount;
			clearAll();
			if (billsCount <= 0)
			{
				BuyEntryID = "0";
				billEntryID = "0";
			UpdateTankDistributionButton();
				buttonX1.Enabled = true;
				ButtonX buttonX = buttonX8;
				bool enabled = (tableLayoutPanel1.Enabled = false);
				buttonX.Enabled = enabled;
				ButtonX buttonX2 = buttonX7;
				enabled = (buttonX9.Enabled = BuyEntryID != "" && BuyEntryID != "0");
				buttonX2.Enabled = enabled;
			}
		}

		private void getBillRows()
		{
			dtBillRows = Requests.getData("select en.id as [رقم],materialName as [المادة],en.quantity as [الكمية],en.price as [سعر اللتر],en.total as [القيمة],en.BuyEntryID,en.materialID,m.storageID from tblImportEntriesDetails as en,tblmaterials as m where en.materialID=m.id");
			dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "BuyEntryID=0");
			hideColumns();
		}

		private void hideColumns()
		{
			if (dgvPumps.Columns.Contains("BuyEntryID"))
			{
				dgvPumps.Columns["BuyEntryID"].Visible = false;
				dgvPumps.Columns["materialID"].Visible = false;
				dgvPumps.Columns["storageID"].Visible = false;
			}
		}

		private void buttonX1_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "New")) return;
			if (beginInsert && reallyAdd)
			{
				clickedForEdit = false;
				if (!msg.questionMsg("لم تقم بحفظ الفاتورة الحالية\nستفقد جميع بياناتها عن المغادة قبل حفظها\nهل ترغب بمغادرة الفاتورة على اية حال؟"))
				{
					return;
				}
			}
			if (clickedForEdit && reallyEdit)
			{
				beginInsert = false;
				if (!msg.questionMsg("لقد اجريت بعض التعديلات على هذه الفاتورة\nهل ترغب بمغادرة الفاتورة قبل حفظها؟"))
				{
					return;
				}
			}
			EnsureHistory();
			if (!dtAllBills.Columns.Contains("thedate") || !dtBillRows.Columns.Contains("BuyEntryID")) return;
			clearAll();
			DataRow dataRow = dtAllBills.NewRow();
			dataRow["thedate"] = dtp.Value;
			dataRow["currencyName"] = cmbCurrencies.Text;
			dataRow[0] = ((dtAllBills.Rows.Count > 0) ? (dataTypes.getDouble(dtAllBills.Rows[dtAllBills.Rows.Count - 1][0].ToString()) + 1.0).ToString() : (dtAllBills.Rows.Count + 1).ToString());
			dtAllBills.Rows.Add(dataRow);
			billRowIndex = dtAllBills.Rows.Count - 1;
			tableLayoutPanel1.Enabled = true;
			buttonX8.Enabled = true;
			txtBillNumber.Text = dtAllBills.Rows[billRowIndex][0].ToString();
			dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "BuyEntryID=" + txtBillNumber.Text);
			hideColumns();
			ButtonX buttonX = buttonX6;
			ButtonX buttonX2 = buttonX7;
			ButtonX buttonX3 = buttonX9;
			bool flag = (buttonX1.Enabled = false);
			bool flag3 = (buttonX3.Enabled = flag);
			bool enabled = (buttonX2.Enabled = flag3);
			buttonX.Enabled = enabled;
			dataAcess.Presentation.NativeInputState.Focus(cmbMaterial);
			beginInsert = true;
			if (dgvPumps.Columns.Contains("التاريخ"))
			{
				dgvPumps.Columns["التاريخ"].DefaultCellStyle.Format = "dd/MM/yyyy";
			}
		}

		private void buttonX6_Click_1(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Add")) return;
			if (checkPumpsModel())
			{
				buttonX1.Enabled = true;
				TableLayoutPanel tableLayoutPanel = tableLayoutPanel1;
				bool enabled = (buttonX8.Enabled = false);
				tableLayoutPanel.Enabled = enabled;
				if (Station_System.Properties.Settings.Default.AutoPrint)
				{
					printSelected();
				}
				getAllBills();
				getBillRows();
				clearAll();
			}
		}

		private void buttonX8_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Cancel")) return;
			if (billRowIndex < 0 || billRowIndex >= dtAllBills.Rows.Count || !msg.questionMsg("هل ترغب في الغاء الفاتورة؟"))
			{
				return;
			}
			if (billEntryID != "" && billEntryID != "0")
			{
				if (!IncomingInvoiceUi.Delete("delete from tblEntries where id=" + billEntryID, long.Parse(billEntryID, CultureInfo.InvariantCulture), "فاتورة توريد مشتقات")) return;

			}
			dtAllBills.Rows.RemoveAt(billRowIndex);
			for (int i = 0; i < dtBillRows.Rows.Count; i++)
			{
				if (dtBillRows.Rows[i]["BuyEntryID"].ToString() == txtBillNumber.Text)
				{
					dtBillRows.Rows.RemoveAt(i);
					i--;
				}
			}
			txtBillNumber.Text = "";
			billRowIndex = -1;
			buttonX1.Enabled = true;
			ButtonX buttonX = buttonX6;
			ButtonX buttonX2 = buttonX8;
			ButtonX buttonX3 = buttonX9;
			ButtonX buttonX4 = buttonX7;
			bool flag = (tableLayoutPanel1.Enabled = false);
			bool flag3 = (buttonX4.Enabled = flag);
			bool flag5 = (buttonX3.Enabled = flag3);
			bool enabled = (buttonX2.Enabled = flag5);
			buttonX.Enabled = enabled;
			BuyEntryID = "0";
			clearAll();
			getAllBills();
			getBillRows();
			msg.infMsg();
		}

		private void cmbCurrencies_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (clickedForEdit && dataAcess.Presentation.NativeInputState.Focused(((ComboBoxEx)sender)))
			{
				reallyEdit = true;
			}
			if (beginInsert && dataAcess.Presentation.NativeInputState.Focused(((ComboBoxEx)sender)))
			{
				reallyAdd = true;
			}
		}

		private void txtAccount_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (clickedForEdit && dataAcess.Presentation.NativeInputState.Focused(((ComboBoxEx)sender)))
			{
				reallyEdit = true;
			}
			if (beginInsert && dataAcess.Presentation.NativeInputState.Focused(((ComboBoxEx)sender)))
			{
				reallyAdd = true;
			}
		}

		private void cmbPaidAccount_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (clickedForEdit && dataAcess.Presentation.NativeInputState.Focused(((ComboBoxEx)sender)))
			{
				reallyEdit = true;
			}
			if (beginInsert && dataAcess.Presentation.NativeInputState.Focused(((ComboBoxEx)sender)))
			{
				reallyAdd = true;
			}
		}

		private void dtp_ValueChanged(object sender, EventArgs e)
		{
		}

		private void dataGridViewX1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
		{
		}

		private void dataGridViewX1_MouseClick(object sender, MouseEventArgs e)
		{
		}

		private void buttonX9_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Edit")) return;
			if (!clickedForEdit || !reallyEdit)
			{
				msg.warningMsg("لم تقم باجراء اي تعديلات لحفظها");
			}
			else if (checkPumpsModel(isEdit: true))
			{
				buttonX1.Enabled = true;
				TableLayoutPanel tableLayoutPanel = tableLayoutPanel1;
				bool enabled = (buttonX8.Enabled = false);
				tableLayoutPanel.Enabled = enabled;
				getAllBills();
				getBillRows();
				clearAll();
			}
		}

		private void txtNote_TextChanged(object sender, EventArgs e)
		{
			if (dataAcess.Presentation.NativeInputState.Focused(txtNote) && clickedForEdit)
			{
				reallyEdit = true;
			}
			if (dataAcess.Presentation.NativeInputState.Focused(txtNote) && beginInsert)
			{
				reallyAdd = true;
			}
		}

		private void dataGridViewX1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void cmbPump_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyData == Keys.Return)
			{
				materialChanged();
			}
		}

		private void dtp_show_ValueChanged(object sender, EventArgs e)
		{
		}

		private void cmbShow_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!historyFiltersReady) return;
			getAllBills();
			getBillRows();
			currentBill = 0;
			getCurrentBill(currentBill + 1);
		}

		private void cmbCurrencies_SelectedValueChanged(object sender, EventArgs e)
		{
			lblCurrency.Text = cmbCurrencies.Text;
		}

		private void txtBillNumber_TextChanged(object sender, EventArgs e)
		{
			if (txtBillNumber.Text.Trim() == "" || txtBillNumber.Text.Trim() == "0")
			{
				clickedForEdit = false;
				reallyEdit = false;
				reallyAdd = false;
				ButtonX buttonX = buttonX8;
				bool enabled = (tableLayoutPanel1.Enabled = false);
				buttonX.Enabled = enabled;
				clearAll();
				buttonX1.Enabled = true;
			}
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
			dtp_show.Enabled = cmbShow.SelectedIndex == 0;
		}

		private void txtPayAmount_TextChanged(object sender, EventArgs e)
		{
			calcAmount();
			if (clickedForEdit && dataAcess.Presentation.NativeInputState.Focused(((TextBox)sender)))
			{
				reallyEdit = true;
			}
			if (beginInsert && dataAcess.Presentation.NativeInputState.Focused(((TextBox)sender)))
			{
				reallyAdd = true;
			}
		}

		private void txtPrice_TextChanged(object sender, EventArgs e)
		{
		}

		private void cmbMaterial_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmbMored_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void pageNavigator1_NavigateNextPage(object sender, EventArgs e)
		{
			msg.infMsg("next");
		}

		private void pageNavigator1_NavigatePreviousPage(object sender, EventArgs e)
		{
		}

		private void buttonX13_Click(object sender, EventArgs e)
		{
			if (beginInsert && reallyAdd)
			{
				clickedForEdit = false;
				if (!msg.questionMsg("لم تقم بحفظ الفاتورة الحالية\nستفقد جميع بياناتها عن المغادة قبل حفظها\nهل ترغب بمغادرة الفاتورة على اية حال؟"))
				{
					return;
				}
			}
			if (clickedForEdit && reallyEdit)
			{
				beginInsert = false;
				if (!msg.questionMsg("لقد اجريت بعض التعديلات على هذه الفاتورة\nهل ترغب بمغادرة الفاتورة قبل حفظها؟"))
				{
					return;
				}
			}
			getAllBills();
			getBillRows();
			currentBill = 0;
			getCurrentBill(currentBill + 1);
		}

		private void EnsureHistory()
		{
			if (dtAllBills.Columns.Count == 0 || dtAllBills.Columns.Contains("error")) getAllBills();
			if (dtBillRows.Columns.Count == 0 || dtBillRows.Columns.Contains("error")) getBillRows();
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

		private void buttonX11_Click(object sender, EventArgs e)
		{
			EnsureHistory();
			getCurrentBill(1);
		}

		private void buttonX7_Click_1(object sender, EventArgs e)
		{
			printSelected();
		}

		private void printSelected()
		{
			if (!dataAcess.BranchPermissions.Check(this, "Print")) return;
			double num = 0.0;
			double num2 = 0.0;
			List<printModel> list = new List<printModel>();
			for (int i = 0; i < dgvPumps.Rows.Count - 1; i++)
			{
				DataGridViewRow dataGridViewRow = dgvPumps.Rows[i];
				num += dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[2]));
				num2 += dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[4]));
				printModel item = new printModel
				{
					param0 = cmbCurrencies.Text,
					param2 = getDgvRowValue(dataGridViewRow.Cells[1]),
					param5 = dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[2]))),
					param7 = dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[4]))),
					param6 = dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[3]))),
					param4 = txtDriver.Text,
					param3 = txtTrakNumber.Text,
					param8 = getDgvRowValue(dataGridViewRow.Cells[0]),
					param9 = cmbMored.Text,
					param10 = clsSettings.userName,
					param11 = BusinessDate.DisplayTimestamp(DateTime.Now),
					param12 = txtNote.Text,
					param13 = txtAccount.Text,
					param14 = cmbMored.Text,
					param15 = dataTypes.FormatNumber(dataTypes.getDouble(txtPaidAmount.Text)),
					param16 = dataTypes.FormatNumber(dataTypes.getDouble(txtPayAmount.Text)),
					param18 = dataTypes.FormatNumber(dataTypes.getDouble(txtAllAmount.Text)),
					param19 = BusinessDate.Display(dtp.Value),
					param20 = txtBillNumber.Text
				};
				list.Add(item);
			}
			if (num != 0.0)
			{
				list.Add(new printModel
				{
					param5 = dataTypes.FormatNumber(num),
					param7 = dataTypes.FormatNumber(num2),
					param2 = "الاجمالي"
				});
			}
			rs.Value = list;
			rs.Name = "DataSet1";
			frmShowReport frmShowReport = new frmShowReport("");
			frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
			frmShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
			frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System.PL.stationSystem.reports.rpt_imports.rdlc";
			frmShowReport.reportViewer1.LocalReport.Refresh();
			frmShowReport.Show();
		}

		private void frmImportMaterials_Load_1(object sender, EventArgs e)
		{
		}

		private void calcAmount()
		{
			payAmount = 0.0;
			allTotalAmount = 0.0;
			allTotalAmount = dataTypes.getDouble(txtAllAmount.Text.Trim());
			payAmount = dataTypes.getDouble(txtPayAmount.Text.Trim());
			txtPaidAmount.Text = dataTypes.FormatNumber(allTotalAmount - payAmount);
		}

		private void clac()
		{
			try
			{
				quantity = (totalAmount = 0.0);
				price = dataTypes.getDouble(txtPrice.Text.Trim());
				quantity = dataTypes.getDouble(txtQuantity.Text.Trim());
				txtTotal.Text = dataTypes.FormatNumber(price * quantity);
			}
			catch
			{
			}
		}

		private void txtCurrentRead_TextChanged(object sender, EventArgs e)
		{
			clac();
		}


        private void InitializeTankDistributionButton()
        {
            btnTankDistribution = new ButtonX
            {
                Name = "btnTankDistribution", Text = "توزيع الخزانات",
                Dock = DockStyle.Fill, Height = 32, MinimumSize = new Size(120, 30),
                Enabled = false, Margin = new System.Windows.Forms.Padding(3, 2, 3, 2)
            };
            tableLayoutPanel1.Controls.Add(btnTankDistribution, 5, 9);
            tableLayoutPanel1.SetColumnSpan(btnTankDistribution, 2);
            btnTankDistribution.Click += delegate
            {
                if (!dataAcess.BranchPermissions.Check(this, "Distribution")) return;
                long entryId;
                if (long.TryParse(billEntryID, NumberStyles.Integer, CultureInfo.InvariantCulture, out entryId))
                    IncomingInvoiceUi.ShowSaved(this, entryId, "فاتورة توريد مشتقات");
            };
        }

        private void UpdateTankDistributionButton()
        {
            long entryId;
            if (btnTankDistribution != null)
                btnTankDistribution.Enabled = long.TryParse(billEntryID, NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out entryId) && entryId > 0;
        }
        private string BuildCeilingPlan()
		{
			var plan = new System.Text.StringBuilder();
			string rate = dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString();
			plan.Append(AccountCeilingPosting.CurrencyLine(dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber"), txtAllAmount.Text, rate, -1));
			bool deferred = txtAllAmount.Text != "" && txtAllAmount.Text != "0" && (txtPayAmount.Text.Trim() == "" || txtPayAmount.Text.Trim() == "0");
			plan.Append(AccountCeilingPosting.CurrencyLine(Convert.ToString(txtAccount.SelectedValue), deferred ? txtAllAmount.Text : txtPayAmount.Text, rate, 1));
			if (!deferred && txtPaidAmount.Text.Trim() != "" && txtPaidAmount.Text.Trim() != "0")
				plan.Append(AccountCeilingPosting.CurrencyLine(Convert.ToString(cmbMored.SelectedValue), txtPaidAmount.Text, rate, 1));
			return plan.ToString();
		}

		private bool SaveWithTankDistribution(IReadOnlyList<SalesReturnMaterialQuantity> materials, bool isEdit)
        {
			if (!dataAcess.TransactionDate.Confirm(this, dtp.Value, isEdit ? loadedTransactionDate : null)) return false;
            try
            {
                long savedId = IncomingInvoiceUi.Save(this, allQuery, materials,
                    dtp.Value, txtNote.Text, "فاتورة توريد مشتقات", isEdit ? long.Parse(billEntryID, CultureInfo.InvariantCulture) : 0L, BuildCeilingPlan());
                if (savedId == 0L) return false;
                billEntryID = savedId.ToString(CultureInfo.InvariantCulture);
                UpdateTankDistributionButton();
                msg.infMsg();
                return true;
            }
            catch (Exception ex)
            {
                msg.errorMsg("تعذر حفظ الفاتورة وتوزيع الخزانات.\n" + ex.Message);
                return false;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frmImportMaterials));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.dgvPumps = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.buttonX9 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX6 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX7 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX8 = new DevComponents.DotNetBar.ButtonX();
			this.label20 = new System.Windows.Forms.Label();
			this.txtNote = new System.Windows.Forms.TextBox();
			this.txtAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.lblAccount = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.txtPushType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label19 = new System.Windows.Forms.Label();
			this.txtPaidAmount = new System.Windows.Forms.TextBox();
			this.label10 = new System.Windows.Forms.Label();
			this.txtPayAmount = new System.Windows.Forms.TextBox();
			this.label13 = new System.Windows.Forms.Label();
			this.cmbCurrencies = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label18 = new System.Windows.Forms.Label();
			this.label17 = new System.Windows.Forms.Label();
			this.dtp = new System.Windows.Forms.DateTimePicker();
			this.txtBillNumber = new System.Windows.Forms.TextBox();
			this.label16 = new System.Windows.Forms.Label();
			this.buttonX5 = new DevComponents.DotNetBar.ButtonX();
			this.label3 = new System.Windows.Forms.Label();
			this.txtPrice = new System.Windows.Forms.TextBox();
			this.txtQuantity = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.cmbMaterial = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label7 = new System.Windows.Forms.Label();
			this.btnPumpRef = new DevComponents.DotNetBar.ButtonX();
			this.txtTotal = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.btnAddPump = new DevComponents.DotNetBar.ButtonX();
			this.btnPumpEdit = new DevComponents.DotNetBar.ButtonX();
			this.btnPumpDelete = new DevComponents.DotNetBar.ButtonX();
			this.cmbShow = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.comboItem3 = new DevComponents.Editors.ComboItem();
			this.comboItem4 = new DevComponents.Editors.ComboItem();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.buttonX2 = new DevComponents.DotNetBar.ButtonX();
			this.dtp_show = new System.Windows.Forms.DateTimePicker();
			this.txtAllAmount = new System.Windows.Forms.TextBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.label6 = new System.Windows.Forms.Label();
			this.cmbMored = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label11 = new System.Windows.Forms.Label();
			this.txtDriver = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label15 = new System.Windows.Forms.Label();
			this.txtTrakNumber = new System.Windows.Forms.TextBox();
			this.txtMoredNote = new System.Windows.Forms.TextBox();
			this.label21 = new System.Windows.Forms.Label();
			this.label22 = new System.Windows.Forms.Label();
			this.cmbReciever = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.buttonX3 = new DevComponents.DotNetBar.ButtonX();
			this.label1 = new System.Windows.Forms.Label();
			this.lblCurrency = new System.Windows.Forms.Label();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
			this.buttonX12 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX11 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX10 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX4 = new DevComponents.DotNetBar.ButtonX();
			this.lblPage = new System.Windows.Forms.Label();
			this.buttonX13 = new DevComponents.DotNetBar.ButtonX();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).BeginInit();
			this.panelEx2.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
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
			this.dgvPumps.Location = new System.Drawing.Point(3, 358);
			this.dgvPumps.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvPumps.Name = "dgvPumps";
			this.dgvPumps.Size = new System.Drawing.Size(1168, 158);
			this.dgvPumps.TabIndex = 15;
			this.dgvPumps.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvPumps_CellClick);
			this.dgvPumps.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvPumps_CellContentClick);
			this.dgvPumps.SelectionChanged += new System.EventHandler(dgvPumps_SelectionChanged);
			this.dgvPumps.MouseUp += new System.Windows.Forms.MouseEventHandler(dgvPumps_MouseUp);
			this.buttonX9.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX9.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX9.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX9.Enabled = false;
			this.buttonX9.Image = (System.Drawing.Image)resources.GetObject("buttonX9.Image");
			this.buttonX9.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX9.ImageTextSpacing = 5;
			this.buttonX9.Location = new System.Drawing.Point(666, 130);
			this.buttonX9.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX9.Name = "buttonX9";
			this.buttonX9.Size = new System.Drawing.Size(120, 34);
			this.buttonX9.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX9.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX9.TabIndex = 22;
			this.buttonX9.Text = "تعديل";
			this.buttonX9.Click += new System.EventHandler(buttonX9_Click);
			this.buttonX6.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX6.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX6.Enabled = false;
			this.buttonX6.Image = (System.Drawing.Image)resources.GetObject("buttonX6.Image");
			this.buttonX6.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX6.ImageTextSpacing = 5;
			this.buttonX6.Location = new System.Drawing.Point(788, 130);
			this.buttonX6.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX6.Name = "buttonX6";
			this.buttonX6.Size = new System.Drawing.Size(110, 34);
			this.buttonX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX6.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX6.TabIndex = 23;
			this.buttonX6.Text = "حفظ الفاتورة";
			this.buttonX6.Click += new System.EventHandler(buttonX6_Click_1);
			this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.buttonX1.Image = (System.Drawing.Image)resources.GetObject("buttonX1.Image");
			this.buttonX1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX1.ImageTextSpacing = 5;
			this.buttonX1.Location = new System.Drawing.Point(867, 8);
			this.buttonX1.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.buttonX1.Name = "buttonX1";
			this.buttonX1.Size = new System.Drawing.Size(95, 31);
			this.buttonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.VS2005;
			this.buttonX1.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX1.TabIndex = 5;
			this.buttonX1.Text = "جديد";
			this.buttonX1.Click += new System.EventHandler(buttonX1_Click);
			this.buttonX7.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX7.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX7.Enabled = false;
			this.buttonX7.Image = Station_System.Properties.Resources.printer;
			this.buttonX7.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX7.ImageTextSpacing = 5;
			this.buttonX7.Location = new System.Drawing.Point(543, 130);
			this.buttonX7.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX7.Name = "buttonX7";
			this.buttonX7.Size = new System.Drawing.Size(121, 34);
			this.buttonX7.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX7.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX7.TabIndex = 23;
			this.buttonX7.Text = "طباعة الفاتورة";
			this.buttonX7.Click += new System.EventHandler(buttonX7_Click_1);
			this.buttonX8.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX8.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX8.Enabled = false;
			this.buttonX8.Image = (System.Drawing.Image)resources.GetObject("buttonX8.Image");
			this.buttonX8.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX8.ImageTextSpacing = 5;
			this.buttonX8.Location = new System.Drawing.Point(1, 130);
			this.buttonX8.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX8.Name = "buttonX8";
			this.buttonX8.Size = new System.Drawing.Size(215, 34);
			this.buttonX8.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX8.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX8.TabIndex = 26;
			this.buttonX8.Text = "الغاء الفاتورة";
			this.buttonX8.Click += new System.EventHandler(buttonX8_Click);
			this.label20.AutoSize = true;
			this.label20.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label20.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new System.Drawing.Point(902, 102);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(106, 25);
			this.label20.TabIndex = 17;
			this.label20.Text = "ملاحظات الفاتورة";
			this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtNote, 4);
			this.txtNote.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtNote.Location = new System.Drawing.Point(311, 102);
			this.txtNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtNote.Name = "txtNote";
			this.txtNote.Size = new System.Drawing.Size(585, 23);
			this.txtNote.TabIndex = 20;
			this.txtNote.TextChanged += new System.EventHandler(txtNote_TextChanged);
			this.txtAccount.DisplayMember = "Text";
			this.txtAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.txtAccount.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.txtAccount.FocusHighlightEnabled = true;
			this.txtAccount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txtAccount.FormattingEnabled = true;
			this.txtAccount.ItemHeight = 18;
			this.txtAccount.Location = new System.Drawing.Point(311, 77);
			this.txtAccount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtAccount.Name = "txtAccount";
			this.txtAccount.Size = new System.Drawing.Size(228, 24);
			this.txtAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.txtAccount.TabIndex = 12;
			this.txtAccount.SelectedIndexChanged += new System.EventHandler(txtAccount_SelectedIndexChanged);
			this.lblAccount.AutoSize = true;
			this.lblAccount.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblAccount.Location = new System.Drawing.Point(545, 77);
			this.lblAccount.Name = "lblAccount";
			this.lblAccount.Size = new System.Drawing.Size(117, 25);
			this.lblAccount.TabIndex = 17;
			this.lblAccount.Text = "حساب الصندوق";
			this.lblAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new System.Drawing.Point(902, 77);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(106, 25);
			this.label12.TabIndex = 17;
			this.label12.Text = "نوع الدفع";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtPushType, 2);
			this.txtPushType.DisplayMember = "Text";
			this.txtPushType.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPushType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.txtPushType.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.txtPushType.FocusHighlightEnabled = true;
			this.txtPushType.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txtPushType.FormattingEnabled = true;
			this.txtPushType.ItemHeight = 18;
			this.txtPushType.Location = new System.Drawing.Point(668, 77);
			this.txtPushType.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPushType.Name = "txtPushType";
			this.txtPushType.Size = new System.Drawing.Size(228, 24);
			this.txtPushType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.txtPushType.TabIndex = 11;
			this.txtPushType.SelectedIndexChanged += new System.EventHandler(txtPushType_SelectedIndexChanged);
			this.label19.AutoSize = true;
			this.label19.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label19.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new System.Drawing.Point(545, 53);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(117, 24);
			this.label19.TabIndex = 17;
			this.label19.Text = "المبلغ المتبقي";
			this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtPaidAmount.BackColor = System.Drawing.Color.White;
			this.txtPaidAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPaidAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPaidAmount.Location = new System.Drawing.Point(311, 53);
			this.txtPaidAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPaidAmount.Name = "txtPaidAmount";
			this.txtPaidAmount.ReadOnly = true;
			this.txtPaidAmount.Size = new System.Drawing.Size(228, 23);
			this.txtPaidAmount.TabIndex = 2;
			this.txtPaidAmount.TabStop = false;
			this.txtPaidAmount.Text = "0";
			this.txtPaidAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtPaidAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label10.AutoSize = true;
			this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label10.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new System.Drawing.Point(902, 53);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(106, 24);
			this.label10.TabIndex = 17;
			this.label10.Text = "المبلغ المدفوع";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtPayAmount, 2);
			this.txtPayAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPayAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPayAmount.Location = new System.Drawing.Point(668, 53);
			this.txtPayAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPayAmount.Name = "txtPayAmount";
			this.txtPayAmount.Size = new System.Drawing.Size(228, 23);
			this.txtPayAmount.TabIndex = 10;
			this.txtPayAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtPayAmount.TextChanged += new System.EventHandler(txtPayAmount_TextChanged);
			this.txtPayAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label13.AutoSize = true;
			this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label13.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new System.Drawing.Point(545, 32);
			this.label13.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(117, 21);
			this.label13.TabIndex = 17;
			this.label13.Text = "العملة";
			this.label13.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.cmbCurrencies.DisplayMember = "Text";
			this.cmbCurrencies.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbCurrencies.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbCurrencies.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbCurrencies.FocusHighlightEnabled = true;
			this.cmbCurrencies.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbCurrencies.FormattingEnabled = true;
			this.cmbCurrencies.ItemHeight = 18;
			this.cmbCurrencies.Location = new System.Drawing.Point(311, 28);
			this.cmbCurrencies.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbCurrencies.Name = "cmbCurrencies";
			this.cmbCurrencies.Size = new System.Drawing.Size(228, 24);
			this.cmbCurrencies.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbCurrencies.TabIndex = 19;
			this.cmbCurrencies.SelectedIndexChanged += new System.EventHandler(cmbCurrencies_SelectedIndexChanged);
			this.cmbCurrencies.SelectedValueChanged += new System.EventHandler(cmbCurrencies_SelectedValueChanged);
			this.label18.AutoSize = true;
			this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label18.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new System.Drawing.Point(902, 28);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(106, 25);
			this.label18.TabIndex = 17;
			this.label18.Text = "اجمالي قيمة الفاتورة";
			this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label17.AutoSize = true;
			this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label17.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new System.Drawing.Point(545, 3);
			this.label17.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(117, 25);
			this.label17.TabIndex = 17;
			this.label17.Text = "تاريخ الفاتورة";
			this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.dtp.CustomFormat = "dd/MM/yyyy";
			this.dtp.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp.Location = new System.Drawing.Point(311, 3);
			this.dtp.Margin = new System.Windows.Forms.Padding(3, 3, 3, 1);
			this.dtp.Name = "dtp";
			this.dtp.RightToLeftLayout = true;
			this.dtp.Size = new System.Drawing.Size(228, 23);
			this.dtp.TabIndex = 18;
			this.txtBillNumber.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtBillNumber.Enabled = false;
			this.txtBillNumber.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtBillNumber.Location = new System.Drawing.Point(790, 3);
			this.txtBillNumber.Margin = new System.Windows.Forms.Padding(3, 3, 3, 1);
			this.txtBillNumber.Name = "txtBillNumber";
			this.txtBillNumber.Size = new System.Drawing.Size(106, 23);
			this.txtBillNumber.TabIndex = 1;
			this.txtBillNumber.TabStop = false;
			this.txtBillNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtBillNumber.TextChanged += new System.EventHandler(txtBillNumber_TextChanged);
			this.txtBillNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label16.AutoSize = true;
			this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label16.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new System.Drawing.Point(902, 3);
			this.label16.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(106, 25);
			this.label16.TabIndex = 17;
			this.label16.Text = "رقم الفاتورة";
			this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.buttonX5.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX5.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX5.Image = (System.Drawing.Image)resources.GetObject("buttonX5.Image");
			this.buttonX5.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX5.ImageTextSpacing = 5;
			this.buttonX5.Location = new System.Drawing.Point(309, 130);
			this.buttonX5.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX5.Name = "buttonX5";
			this.buttonX5.Size = new System.Drawing.Size(232, 34);
			this.buttonX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX5.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX5.TabIndex = 24;
			this.buttonX5.Text = "بحــــــــث";
			this.buttonX5.Click += new System.EventHandler(buttonX5_Click);
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new System.Drawing.Point(545, 170);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(117, 29);
			this.label3.TabIndex = 17;
			this.label3.Text = "الكمية";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtPrice, 2);
			this.txtPrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPrice.Location = new System.Drawing.Point(668, 199);
			this.txtPrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.txtPrice.Name = "txtPrice";
			this.txtPrice.Size = new System.Drawing.Size(228, 23);
			this.txtPrice.TabIndex = 3;
			this.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtPrice.TextChanged += new System.EventHandler(txtCurrentRead_TextChanged);
			this.txtPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.txtQuantity.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtQuantity.Location = new System.Drawing.Point(311, 174);
			this.txtQuantity.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.txtQuantity.Name = "txtQuantity";
			this.txtQuantity.Size = new System.Drawing.Size(228, 23);
			this.txtQuantity.TabIndex = 2;
			this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtQuantity.TextChanged += new System.EventHandler(txtCurrentRead_TextChanged);
			this.txtQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label8.AutoSize = true;
			this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new System.Drawing.Point(220, 170);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(85, 29);
			this.label8.TabIndex = 17;
			this.label8.Text = "لتر";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbMaterial, 2);
			this.cmbMaterial.DisplayMember = "Text";
			this.cmbMaterial.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbMaterial.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbMaterial.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbMaterial.FocusHighlightEnabled = true;
			this.cmbMaterial.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbMaterial.FormattingEnabled = true;
			this.cmbMaterial.ItemHeight = 18;
			this.cmbMaterial.Location = new System.Drawing.Point(668, 174);
			this.cmbMaterial.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbMaterial.Name = "cmbMaterial";
			this.cmbMaterial.Size = new System.Drawing.Size(228, 24);
			this.cmbMaterial.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMaterial.TabIndex = 1;
			this.cmbMaterial.SelectedIndexChanged += new System.EventHandler(cmbMaterial_SelectedIndexChanged);
			this.cmbMaterial.SelectedValueChanged += new System.EventHandler(cmbMaterial_SelectedValueChanged);
			this.cmbMaterial.KeyDown += new System.Windows.Forms.KeyEventHandler(cmbPump_KeyDown);
			this.cmbMaterial.Leave += new System.EventHandler(cmbPump_Leave);
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new System.Drawing.Point(902, 170);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(106, 29);
			this.label7.TabIndex = 17;
			this.label7.Text = "المادة";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnPumpRef.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpRef.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpRef.Image = (System.Drawing.Image)resources.GetObject("btnPumpRef.Image");
			this.btnPumpRef.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpRef.ImageTextSpacing = 5;
			this.btnPumpRef.Location = new System.Drawing.Point(311, 228);
			this.btnPumpRef.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpRef.Name = "btnPumpRef";
			this.btnPumpRef.Size = new System.Drawing.Size(230, 34);
			this.btnPumpRef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpRef.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpRef.TabIndex = 7;
			this.btnPumpRef.Text = "تحديث";
			this.btnPumpRef.Click += new System.EventHandler(btnPumpRef_Click);
			this.txtTotal.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtTotal.Enabled = false;
			this.txtTotal.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtTotal.Location = new System.Drawing.Point(311, 199);
			this.txtTotal.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.txtTotal.Name = "txtTotal";
			this.txtTotal.Size = new System.Drawing.Size(228, 23);
			this.txtTotal.TabIndex = 1;
			this.txtTotal.TabStop = false;
			this.txtTotal.Text = "0";
			this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtTotal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new System.Drawing.Point(902, 199);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(106, 26);
			this.label5.TabIndex = 17;
			this.label5.Text = "سعر اللتر";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnAddPump.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnAddPump.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnAddPump.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnAddPump.Image = (System.Drawing.Image)resources.GetObject("btnAddPump.Image");
			this.btnAddPump.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnAddPump.ImageTextSpacing = 5;
			this.btnAddPump.Location = new System.Drawing.Point(788, 228);
			this.btnAddPump.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnAddPump.Name = "btnAddPump";
			this.btnAddPump.Size = new System.Drawing.Size(110, 34);
			this.btnAddPump.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnAddPump.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnAddPump.TabIndex = 4;
			this.btnAddPump.Text = "اضافة";
			this.btnAddPump.Click += new System.EventHandler(btnAddPump_Click);
			this.btnPumpEdit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpEdit.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpEdit.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnPumpEdit.Enabled = false;
			this.btnPumpEdit.Image = (System.Drawing.Image)resources.GetObject("btnPumpEdit.Image");
			this.btnPumpEdit.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpEdit.ImageTextSpacing = 5;
			this.btnPumpEdit.Location = new System.Drawing.Point(543, 228);
			this.btnPumpEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpEdit.Name = "btnPumpEdit";
			this.btnPumpEdit.Size = new System.Drawing.Size(121, 33);
			this.btnPumpEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpEdit.TabIndex = 6;
			this.btnPumpEdit.Text = "تعديل";
			this.btnPumpEdit.Click += new System.EventHandler(btnPumpEdit_Click);
			this.btnPumpDelete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpDelete.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnPumpDelete.Enabled = false;
			this.btnPumpDelete.Image = (System.Drawing.Image)resources.GetObject("btnPumpDelete.Image");
			this.btnPumpDelete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpDelete.ImageTextSpacing = 5;
			this.btnPumpDelete.Location = new System.Drawing.Point(666, 228);
			this.btnPumpDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpDelete.Name = "btnPumpDelete";
			this.btnPumpDelete.Size = new System.Drawing.Size(120, 33);
			this.btnPumpDelete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpDelete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpDelete.TabIndex = 5;
			this.btnPumpDelete.Text = "حذف";
			this.btnPumpDelete.Click += new System.EventHandler(btnPumpDelete_Click);
			this.cmbShow.DisplayMember = "Text";
			this.cmbShow.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.cmbShow.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbShow.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbShow.FormattingEnabled = true;
			this.cmbShow.ItemHeight = 18;
			this.cmbShow.Items.AddRange(new object[2] { this.comboItem3, this.comboItem4 });
			this.cmbShow.Location = new System.Drawing.Point(740, 17);
			this.cmbShow.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbShow.Name = "cmbShow";
			this.cmbShow.Size = new System.Drawing.Size(119, 24);
			this.cmbShow.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShow.TabIndex = 1;
			this.cmbShow.TabStop = false;
			this.cmbShow.ValueMember = "عرض حساب تاريخ";
			this.cmbShow.SelectedIndexChanged += new System.EventHandler(cmbShow_SelectedIndexChanged);
			this.cmbShow.SelectedValueChanged += new System.EventHandler(cmbShow_SelectedValueChanged);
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
			this.panelEx2.Controls.Add(this.buttonX2);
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
			this.panelEx2.Text = "فاتورة توريد مشتقات";
			this.panelEx2.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseDown);
			this.panelEx2.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseMove);
			this.panelEx2.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseUp);
			this.buttonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX2.Dock = System.Windows.Forms.DockStyle.Left;
			this.buttonX2.Image = (System.Drawing.Image)resources.GetObject("buttonX2.Image");
			this.buttonX2.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX2.ImageTextSpacing = 5;
			this.buttonX2.Location = new System.Drawing.Point(0, 0);
			this.buttonX2.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.buttonX2.Name = "buttonX2";
			this.buttonX2.Size = new System.Drawing.Size(85, 39);
			this.buttonX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX2.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX2.TabIndex = 8;
			this.buttonX2.Text = "خــــروج";
			this.buttonX2.Click += new System.EventHandler(buttonX4_Click_1);
			this.dtp_show.CustomFormat = "dd/MM/yyyy";
			this.dtp_show.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dtp_show.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp_show.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp_show.Location = new System.Drawing.Point(637, 16);
			this.dtp_show.Name = "dtp_show";
			this.dtp_show.RightToLeftLayout = true;
			this.dtp_show.Size = new System.Drawing.Size(97, 23);
			this.dtp_show.TabIndex = 1032;
			this.dtp_show.TabStop = false;
			this.dtp_show.ValueChanged += new System.EventHandler(dtp_show_ValueChanged);
			this.txtAllAmount.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.SetColumnSpan(this.txtAllAmount, 2);
			this.txtAllAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAllAmount.Enabled = false;
			this.txtAllAmount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txtAllAmount.Location = new System.Drawing.Point(668, 28);
			this.txtAllAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtAllAmount.Name = "txtAllAmount";
			this.txtAllAmount.ReadOnly = true;
			this.txtAllAmount.Size = new System.Drawing.Size(228, 23);
			this.txtAllAmount.TabIndex = 0;
			this.txtAllAmount.Text = "0";
			this.txtAllAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtAllAmount.TextChanged += new System.EventHandler(txtPayAmount_TextChanged);
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel1.ColumnCount = 7;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.txtAllAmount, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpDelete, 2, 9);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpEdit, 3, 9);
			this.tableLayoutPanel1.Controls.Add(this.btnAddPump, 1, 9);
			this.tableLayoutPanel1.Controls.Add(this.label5, 0, 8);
			this.tableLayoutPanel1.Controls.Add(this.label7, 0, 7);
			this.tableLayoutPanel1.Controls.Add(this.cmbMaterial, 1, 7);
			this.tableLayoutPanel1.Controls.Add(this.label16, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.txtBillNumber, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.dtp, 4, 0);
			this.tableLayoutPanel1.Controls.Add(this.label17, 3, 0);
			this.tableLayoutPanel1.Controls.Add(this.label18, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbCurrencies, 4, 1);
			this.tableLayoutPanel1.Controls.Add(this.label13, 3, 1);
			this.tableLayoutPanel1.Controls.Add(this.txtPayAmount, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.label10, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtPaidAmount, 4, 2);
			this.tableLayoutPanel1.Controls.Add(this.label19, 3, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtPushType, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.label12, 0, 3);
			this.tableLayoutPanel1.Controls.Add(this.lblAccount, 3, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtAccount, 4, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtNote, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.label20, 0, 4);
			this.tableLayoutPanel1.Controls.Add(this.buttonX7, 3, 5);
			this.tableLayoutPanel1.Controls.Add(this.buttonX6, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.buttonX9, 2, 5);
			this.tableLayoutPanel1.Controls.Add(this.label6, 5, 0);
			this.tableLayoutPanel1.Controls.Add(this.cmbMored, 6, 0);
			this.tableLayoutPanel1.Controls.Add(this.label11, 5, 1);
			this.tableLayoutPanel1.Controls.Add(this.txtDriver, 6, 1);
			this.tableLayoutPanel1.Controls.Add(this.label15, 5, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtTrakNumber, 6, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtMoredNote, 6, 3);
			this.tableLayoutPanel1.Controls.Add(this.label21, 5, 3);
			this.tableLayoutPanel1.Controls.Add(this.label22, 5, 4);
			this.tableLayoutPanel1.Controls.Add(this.cmbReciever, 6, 4);
			this.tableLayoutPanel1.Controls.Add(this.buttonX8, 6, 5);
			this.tableLayoutPanel1.Controls.Add(this.buttonX5, 4, 5);
			this.tableLayoutPanel1.Controls.Add(this.buttonX3, 5, 5);
			this.tableLayoutPanel1.Controls.Add(this.txtQuantity, 4, 7);
			this.tableLayoutPanel1.Controls.Add(this.label3, 3, 7);
			this.tableLayoutPanel1.Controls.Add(this.label8, 5, 7);
			this.tableLayoutPanel1.Controls.Add(this.label1, 3, 8);
			this.tableLayoutPanel1.Controls.Add(this.lblCurrency, 5, 8);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpRef, 4, 9);
			this.tableLayoutPanel1.Controls.Add(this.txtPrice, 1, 8);
			this.tableLayoutPanel1.Controls.Add(this.txtTotal, 4, 8);
			this.tableLayoutPanel1.Enabled = false;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(160, 90);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 10;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1011, 265);
			this.tableLayoutPanel1.TabIndex = 1;
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new System.Drawing.Point(220, 3);
			this.label6.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(85, 25);
			this.label6.TabIndex = 17;
			this.label6.Text = "حساب المورد";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbMored.DisplayMember = "Text";
			this.cmbMored.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbMored.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbMored.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbMored.FocusHighlightEnabled = true;
			this.cmbMored.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbMored.FormattingEnabled = true;
			this.cmbMored.ItemHeight = 18;
			this.cmbMored.Location = new System.Drawing.Point(3, 3);
			this.cmbMored.Margin = new System.Windows.Forms.Padding(3, 3, 3, 1);
			this.cmbMored.Name = "cmbMored";
			this.cmbMored.Size = new System.Drawing.Size(211, 24);
			this.cmbMored.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMored.TabIndex = 13;
			this.cmbMored.SelectedIndexChanged += new System.EventHandler(cmbMored_SelectedIndexChanged);
			this.label11.AutoSize = true;
			this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label11.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new System.Drawing.Point(220, 28);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(85, 25);
			this.label11.TabIndex = 17;
			this.label11.Text = "اسم السائق";
			this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtDriver.DisplayMember = "Text";
			this.txtDriver.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtDriver.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.txtDriver.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.txtDriver.FocusHighlightEnabled = true;
			this.txtDriver.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txtDriver.FormattingEnabled = true;
			this.txtDriver.ItemHeight = 18;
			this.txtDriver.Location = new System.Drawing.Point(3, 28);
			this.txtDriver.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtDriver.Name = "txtDriver";
			this.txtDriver.Size = new System.Drawing.Size(211, 24);
			this.txtDriver.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.txtDriver.TabIndex = 14;
			this.label15.AutoSize = true;
			this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label15.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new System.Drawing.Point(220, 53);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(85, 24);
			this.label15.TabIndex = 17;
			this.label15.Text = "رقم الناقلة";
			this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtTrakNumber.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtTrakNumber.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrakNumber.Location = new System.Drawing.Point(3, 53);
			this.txtTrakNumber.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtTrakNumber.Name = "txtTrakNumber";
			this.txtTrakNumber.Size = new System.Drawing.Size(211, 23);
			this.txtTrakNumber.TabIndex = 15;
			this.txtTrakNumber.TabStop = false;
			this.txtTrakNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.txtMoredNote.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtMoredNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtMoredNote.Location = new System.Drawing.Point(3, 77);
			this.txtMoredNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtMoredNote.Name = "txtMoredNote";
			this.txtMoredNote.Size = new System.Drawing.Size(211, 23);
			this.txtMoredNote.TabIndex = 16;
			this.txtMoredNote.TabStop = false;
			this.txtMoredNote.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label21.AutoSize = true;
			this.label21.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label21.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label21.Location = new System.Drawing.Point(220, 77);
			this.label21.Name = "label21";
			this.label21.Size = new System.Drawing.Size(85, 25);
			this.label21.TabIndex = 17;
			this.label21.Text = "ملاحظات المورد";
			this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label22.AutoSize = true;
			this.label22.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label22.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label22.Location = new System.Drawing.Point(220, 102);
			this.label22.Name = "label22";
			this.label22.Size = new System.Drawing.Size(85, 25);
			this.label22.TabIndex = 17;
			this.label22.Text = "اسم المستلم";
			this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbReciever.DisplayMember = "Text";
			this.cmbReciever.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbReciever.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbReciever.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbReciever.FocusHighlightEnabled = true;
			this.cmbReciever.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbReciever.FormattingEnabled = true;
			this.cmbReciever.ItemHeight = 18;
			this.cmbReciever.Location = new System.Drawing.Point(3, 102);
			this.cmbReciever.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbReciever.Name = "cmbReciever";
			this.cmbReciever.Size = new System.Drawing.Size(211, 24);
			this.cmbReciever.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbReciever.TabIndex = 17;
			this.buttonX3.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX3.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX3.Image = (System.Drawing.Image)resources.GetObject("buttonX3.Image");
			this.buttonX3.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX3.ImageTextSpacing = 5;
			this.buttonX3.Location = new System.Drawing.Point(218, 130);
			this.buttonX3.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX3.Name = "buttonX3";
			this.buttonX3.Size = new System.Drawing.Size(89, 34);
			this.buttonX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX3.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX3.TabIndex = 25;
			this.buttonX3.Text = "تحديث";
			this.buttonX3.Click += new System.EventHandler(btnPumpRef_Click);
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new System.Drawing.Point(545, 199);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(117, 26);
			this.label1.TabIndex = 17;
			this.label1.Text = "القيمة";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.lblCurrency.AutoSize = true;
			this.lblCurrency.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblCurrency.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.lblCurrency.Location = new System.Drawing.Point(220, 199);
			this.lblCurrency.Name = "lblCurrency";
			this.lblCurrency.Size = new System.Drawing.Size(85, 26);
			this.lblCurrency.TabIndex = 17;
			this.lblCurrency.Text = "يمني";
			this.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.tableLayoutPanel2.ColumnCount = 1;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel1, 0, 2);
			this.tableLayoutPanel2.Controls.Add(this.dgvPumps, 0, 3);
			this.tableLayoutPanel2.Controls.Add(this.panelEx2, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 1);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 4;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(1174, 519);
			this.tableLayoutPanel2.TabIndex = 16;
			this.tableLayoutPanel3.ColumnCount = 10;
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel3.Controls.Add(this.buttonX12, 8, 0);
			this.tableLayoutPanel3.Controls.Add(this.buttonX11, 4, 0);
			this.tableLayoutPanel3.Controls.Add(this.buttonX10, 7, 0);
			this.tableLayoutPanel3.Controls.Add(this.dtp_show, 2, 0);
			this.tableLayoutPanel3.Controls.Add(this.buttonX1, 0, 0);
			this.tableLayoutPanel3.Controls.Add(this.cmbShow, 1, 0);
			this.tableLayoutPanel3.Controls.Add(this.buttonX4, 5, 0);
			this.tableLayoutPanel3.Controls.Add(this.lblPage, 6, 0);
			this.tableLayoutPanel3.Controls.Add(this.buttonX13, 3, 0);
			this.tableLayoutPanel3.Location = new System.Drawing.Point(197, 42);
			this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(10, 3, 0, 3);
			this.tableLayoutPanel3.Name = "tableLayoutPanel3";
			this.tableLayoutPanel3.RowCount = 1;
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel3.Size = new System.Drawing.Size(967, 42);
			this.tableLayoutPanel3.TabIndex = 1032;
			this.buttonX12.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX12.BackColor = System.Drawing.Color.Transparent;
			this.buttonX12.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
			this.buttonX12.Image = Station_System.Properties.Resources.icons8_previous_35__1_;
			this.buttonX12.Location = new System.Drawing.Point(212, 3);
			this.buttonX12.Name = "buttonX12";
			this.buttonX12.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(2);
			this.buttonX12.Size = new System.Drawing.Size(39, 36);
			this.buttonX12.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX12.TabIndex = 1037;
			this.buttonX12.ThemeAware = true;
			this.buttonX12.Click += new System.EventHandler(buttonX12_Click);
			this.buttonX11.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX11.BackColor = System.Drawing.Color.Transparent;
			this.buttonX11.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
			this.buttonX11.Image = Station_System.Properties.Resources.icons8_next_35__1_;
			this.buttonX11.Location = new System.Drawing.Point(472, 3);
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
			this.buttonX10.Image = Station_System.Properties.Resources.icons8_return_to_the_previous_song_button_with_an_arrow_key_35;
			this.buttonX10.Location = new System.Drawing.Point(257, 3);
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
			this.buttonX4.Image = Station_System.Properties.Resources.icons8_right_button_35;
			this.buttonX4.Location = new System.Drawing.Point(427, 3);
			this.buttonX4.Name = "buttonX4";
			this.buttonX4.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(2);
			this.buttonX4.Size = new System.Drawing.Size(39, 36);
			this.buttonX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX4.TabIndex = 1033;
			this.buttonX4.ThemeAware = true;
			this.buttonX4.Click += new System.EventHandler(buttonX4_Click_2);
			this.lblPage.BackColor = System.Drawing.Color.Transparent;
			this.lblPage.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.lblPage.Location = new System.Drawing.Point(302, 0);
			this.lblPage.Name = "lblPage";
			this.lblPage.Size = new System.Drawing.Size(119, 42);
			this.lblPage.TabIndex = 1035;
			this.lblPage.Text = "0 / 0";
			this.lblPage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.buttonX13.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX13.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX13.Image = (System.Drawing.Image)resources.GetObject("buttonX13.Image");
			this.buttonX13.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX13.ImageTextSpacing = 5;
			this.buttonX13.Location = new System.Drawing.Point(515, 3);
			this.buttonX13.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX13.Name = "buttonX13";
			this.buttonX13.Size = new System.Drawing.Size(118, 34);
			this.buttonX13.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX13.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX13.TabIndex = 25;
			this.buttonX13.Text = "تحديث";
			this.buttonX13.Click += new System.EventHandler(buttonX13_Click);
			base.AcceptButton = this.btnAddPump;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1174, 519);
			base.Controls.Add(this.tableLayoutPanel2);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmImportMaterials";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "شاشة العملات";
			base.Load += new System.EventHandler(frmImportMaterials_Load_1);
			base.Shown += new System.EventHandler(frmImportMaterials_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).EndInit();
			this.panelEx2.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel3.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
