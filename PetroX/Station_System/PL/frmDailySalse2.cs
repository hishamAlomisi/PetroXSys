using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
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
using dataAcess.Presentation;

namespace Station_System.PL
{
	public class frmDailySalse2 : dataAcess.BaseForm
	{
		private System.DateTime? loadedTransactionDate;

		private DataTable dtMaterials = new DataTable();

		private DataTable dtAllAccounts = new DataTable();

		private DataTable dtCurrencies = new DataTable();

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private string processID = "0";

		private string st_EntryID = "0";

		private string allQuery = "";

		private double currentPumpAmanat;

		private double currentPumpPendingAmanat;

		private string lastPumpID;

		private string lastMaterialID;

		private int rowIndex = -1;

		private bool beginInsert;

		private DataTable dtPumps = new DataTable();

		private DataTable dtWorkers = new DataTable();

		private DataTable dtBillRows = new DataTable();

		private bool pumpIsCleck;

		private double amount;

		private cls_events cls_events = new cls_events();

		private double perRead;

		private double CurrentRead;

		private double price;

		private double deff;

		private double totalAmount;

		private double payAmount;

		private DataTable dtAllBills = new DataTable();
		private bool historyFiltersReady;

		private string BillEntryID = "0";

		private bool invoiceHistoryCurrent;
		private bool invoiceDetailsCurrent;
		internal InvoiceHistoryView InvoiceHistory { get; private set; }

		private bool clickedForEdit;

		private bool reallyEdit;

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

		private Label label4;

		private Label label5;

		private TextBox txtPerRead;

		private ButtonX btnPumpRef;

		private Label label7;

		private ComboBoxEx cmbMaterial;

		private Label label8;

		private ComboBoxEx cmbPump;

		private TextBox txtCurrentRead;

		private TextBox txtDeff;

		private TextBox txtPrice;

		private TextBox txtTotalAmount;

		private Label label1;

		private Label label2;

		private Label label3;

		private Label label9;

		private ComboBoxEx cmbWorker;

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

		private Label label14;

		private ComboBoxEx cmbPaidAccount;

		private TextBox txtNote;

		private Label label20;

		private ButtonX buttonX8;

		private ButtonX buttonX7;

		private ButtonX buttonX1;

		private ButtonX buttonX6;

		private ButtonX buttonX9;

		private RecordLedger dataGridViewX1;

		private ButtonX buttonX2;

		private ComboBoxEx cmbTime;

		public frmDailySalse2()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, () => _ = LoadInvoiceHistoryAsync(), InvoiceHistory.Grid);
			layoutSettings.checkTableLay(this);
			events.addFocus(cmbPump, autoComplate: false);
			events.addFocus(cmbMaterial);
			events.addFocus(txtPerRead);
			events.addFocus(txtCurrentRead, autoComplate: false);
			events.addFocus(txtPrice, autoComplate: false);
			events.addFocus(txtPayAmount, autoComplate: false);
			events.addFocus(cmbWorker);
			events.addFocus(txtPushType, autoComplate: false);
			events.addFocus(txtAccount, autoComplate: false);
			events.addFocus(txtNote, autoComplate: false);
			InitializeForOpening(InitializeOpeningData);
		}

		private void InitializeOpeningData()
		{
			initalData();
			dataAcess.Presentation.NativeInputState.Focus(cmbPump);
			cmbShow.SelectedIndex = 0;
			dtp_show.Enabled = true;
			buttonX1.Enabled = true;
			historyFiltersReady = true;
		}

		private void getPumps()
		{
			dtPumps = Requests.getData("select tblPumps.id as id,pumpName,materialName,workerName,tblMaterials.storageID,tblPumps.currentRead as perRead ,(select case when count(materialID)>0 then case when sum(quitity)>0 then sum(quitity*price)/sum(quitity) else (select lastPrice from tblMaterialsPrices where materialID=tblMaterials.id) end else (select lastPrice from tblMaterialsPrices where materialID=tblMaterials.id) end from tblStation_EntriesDetails where materialID=tblMaterials.id) as lastPrice\r\nfrom tblWorkersMaterials, tblWorkers, tblPumps, tblMaterials\r\nwhere  tblPumps.materialID = tblMaterials.id and\r\ntblWorkersMaterials.workerID = tblWorkers.id and tblWorkersMaterials.pumpID = tblPumps.id");
			cmbPump.DataSource = dtPumps;
			cmbPump.DisplayMember = "pumpName";
			cmbPump.ValueMember = "id";
			cmbPump.SelectedIndex = -1;
			cmbPump.Text = "";
		}

		private void initalData()
		{
			dtAllAccounts = ReferenceData.Accounts("accountType='فرعي'");
			dataClass.BindAccountList(cmbPaidAccount, myData.cloneDataTable(dtAllAccounts));
			cmbPaidAccount.Text = "";
			cmbTime.DataSource = ReferenceData.Read(ReferenceKind.Shifts, "select * from tblWorkTimes");
			cmbTime.DisplayMember = "workTime";
			cmbTime.ValueMember = "id";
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
			dtWorkers = ReferenceData.Read(ReferenceKind.Workers, "select dbo.tblWorkers.id as id,dbo.tblWorkers.workerName,dbo.tblWorkTimes.workTime,tblWorkers.accountID from dbo.tblWorkers, tblWorkTimes where dbo.tblWorkers.workTime = dbo.tblWorkTimes.id");
			cmbWorker.DataSource = dtWorkers;
			cmbWorker.DisplayMember = "workerName";
			cmbWorker.ValueMember = "id";
			cmbWorker.SelectedIndex = -1;
			cmbWorker.Text = "";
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

		private void frmDailySalse2_Load(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void pumpsClear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			currentPumpAmanat = 0;
			lastMaterialID = (lastPumpID = "0");
			cmbPump.SelectedIndex = -1;
			cmbPump.Text = "";
			cmbMaterial.SelectedIndex = -1;
			cmbMaterial.Text = "";
			txtPrice.Clear();
			txtPerRead.Text = "0";
			txtPerRead.Clear();
			txtCurrentRead.Clear();
			txtPayAmount.Clear();
			processID = "0";
			st_EntryID = "0";
			ButtonX buttonX = btnPumpDelete;
			bool enabled = (btnPumpEdit.Enabled = false);
			buttonX.Enabled = enabled;
			dataAcess.Presentation.NativeInputState.Focus(cmbPump);
		}

		private void frmDailySalse2_Shown(object sender, EventArgs e)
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

		private bool checkLast(string processName, bool allowOwnAmanat = false)
		{
			new DataTable();
			if (Requests.getData("select * from tblStation_DailySalse where (materialID in((select materialID from tblStation_DailySalse where st_EntryID=" + txtBillNumber.Text + ")) and pumpID in((select pumpID from tblStation_DailySalse where st_EntryID=" + txtBillNumber.Text + "))) and st_EntryID>" + txtBillNumber.Text).Rows.Count > 0)
			{
				msg.errorMsg("لايمكنك " + processName + " حركة بيع قد تم اضافة حركة بعدها لنفس المضخة ونفس المادة");
				return false;
			}
			if (Requests.getData("select * from tblAmanatSpend where lastSellEntryID" + (allowOwnAmanat ? ">" : ">=") + BillEntryID).Rows.Count > 0)
			{
				msg.errorMsg("لايمكنك " + processName + " حركة بيع قد تم اضافة حركة صرف من الامانات من بعدها");
				return false;
			}
			return true;
		}

		private void clearAll()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			currentPumpAmanat = 0;
			txtBillNumber.Text = "";
			BillEntryID = "0";
			lastMaterialID = (lastPumpID = "0");
			cmbPump.SelectedIndex = -1;
			cmbPump.Text = "";
			cmbMaterial.SelectedIndex = -1;
			cmbMaterial.Text = "";
			txtPrice.Clear();
			txtPayAmount.Clear();
			txtAllAmount.Clear();
			txtBillNumber.Clear();
			txtNote.Clear();
			processID = "0";
			st_EntryID = "0";
			ButtonX buttonX = btnPumpDelete;
			bool enabled = (btnPumpEdit.Enabled = false);
			buttonX.Enabled = enabled;
			dataAcess.Presentation.NativeInputState.Focus(cmbPump);
			getPumps();
			txtPerRead.Text = "0";
			txtPerRead.Clear();
			txtCurrentRead.Clear();
			clickedForEdit = (beginInsert = (reallyEdit = (reallyAdd = false)));
			dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "st_EntryID=0");
		}


		internal static string BuildPendingAmanatQuery(long pumpId, long materialId, DateTime invoiceDate)
		{
			return "SELECT ABS(ISNULL(SUM(st.quantity),0)) AS amanat FROM dbo.tblAmanatStore AS st "
				+ "INNER JOIN dbo.tblAmanatSpend AS sp ON sp.storeEntryID=st.id WHERE st.thedate="
				+ dataTypes.dataBaseDateFormat(invoiceDate) + " AND sp.pumpID=" + pumpId.ToString(CultureInfo.InvariantCulture)
				+ " AND st.materialID=" + materialId.ToString(CultureInfo.InvariantCulture) + " AND sp.lastSellEntryID=0";
		}

		private static string SqlNumber(double value) { return value.ToString("R", CultureInfo.InvariantCulture); }

		private static double RowNumber(DataRow row, string column)
		{
			return row.Table.Columns.Contains(column) ? dataTypes.getDouble(Convert.ToString(row[column])) : 0;
		}

		private static void EnsureAmanatColumns(DataTable rows)
		{
			if (!rows.Columns.Contains("amanat")) rows.Columns.Add(new DataColumn("amanat", typeof(double)) { DefaultValue = 0d });
			if (!rows.Columns.Contains("pendingAmanat")) rows.Columns.Add(new DataColumn("pendingAmanat", typeof(double)) { DefaultValue = 0d });
			if (!rows.Columns.Contains("savedAmanat")) rows.Columns.Add(new DataColumn("savedAmanat", typeof(bool)) { DefaultValue = false });
		}

		internal static void ApplyAmanatToRow(DataRow row, double amanatQuantity)
		{
			if (double.IsNaN(amanatQuantity) || double.IsInfinity(amanatQuantity) || amanatQuantity < 0)
				throw new ArgumentException("كمية الأمانات غير صحيحة.");
			EnsureAmanatColumns(row.Table);
			row["amanat"] = amanatQuantity;
			double sold = RowNumber(row, "القراءة الحالية") - RowNumber(row, "القراءة السابقة") - amanatQuantity;
			row["فارق القراءة"] = dataTypes.FormatNumber(sold);
			row["القيمة"] = dataTypes.FormatNumber(sold * RowNumber(row, "سعر اللتر"));
		}

		private DataRow CurrentCachedPumpRow()
		{
			if (processID == "0" || string.IsNullOrEmpty(processID) || !dtBillRows.Columns.Contains("st_EntryID")) return null;
			return dtBillRows.Rows.Cast<DataRow>().FirstOrDefault(row => row.RowState != DataRowState.Deleted
				&& Convert.ToString(row["رقم"]) == processID && Convert.ToString(row["st_EntryID"]) == txtBillNumber.Text);
		}

		private double PendingAmanat(long pumpId, long materialId)
		{
			DataTable quantity = Requests.getData(BuildPendingAmanatQuery(pumpId, materialId, dtp.Value));
			if (!quantity.Columns.Contains("amanat") || quantity.Rows.Count != 1)
				throw new InvalidOperationException("تعذر تحميل كمية الأمانات؛ تحقق من الاتصال ثم أعد المحاولة.");
			return dataTypes.getDouble(Convert.ToString(quantity.Rows[0]["amanat"]));
		}

		private double OriginalInvoiceAmanat(long pumpId, long materialId)
		{
			long entryId;
			if (!clickedForEdit || !long.TryParse(BillEntryID, out entryId) || entryId <= 0) return 0;
			DataTable quantity = Requests.getData("SELECT ISNULL(SUM(d.amanat),0) AS amanat FROM dbo.tblStation_DailySalse AS d "
				+ "INNER JOIN dbo.tblStation_Entries AS e ON e.id=d.st_EntryID WHERE e.entryID=" + entryId.ToString(CultureInfo.InvariantCulture)
				+ " AND d.pumpID=" + pumpId.ToString(CultureInfo.InvariantCulture) + " AND d.materialID=" + materialId.ToString(CultureInfo.InvariantCulture));
			if (!quantity.Columns.Contains("amanat") || quantity.Rows.Count != 1)
				throw new InvalidOperationException("تعذر تحميل أمانات الفاتورة المحفوظة؛ تحقق من الاتصال ثم أعد المحاولة.");
			return dataTypes.getDouble(Convert.ToString(quantity.Rows[0]["amanat"]));
		}

		private double GetCurrentPumpAmanat(out double pendingAmanat)
		{
			pendingAmanat = 0;
			long pumpId, materialId;
			if (!long.TryParse(Convert.ToString(cmbPump.SelectedValue), out pumpId) || pumpId <= 0
				|| !long.TryParse(Convert.ToString(cmbMaterial.SelectedValue), out materialId) || materialId <= 0) return 0;
			DataRow selected = CurrentCachedPumpRow();
			if (selected != null && dtBillRows.Columns.Contains("savedAmanat") && Convert.ToBoolean(selected["savedAmanat"])
				&& RowNumber(selected, "pumpID") == pumpId && RowNumber(selected, "materialID") == materialId)
				return RowNumber(selected, "amanat");
			double reserved = dtBillRows.Columns.Contains("pendingAmanat") ? dtBillRows.Rows.Cast<DataRow>()
				.Where(row => row != selected && row.RowState != DataRowState.Deleted
					&& Convert.ToString(row["st_EntryID"]) == txtBillNumber.Text && RowNumber(row, "pumpID") == pumpId
					&& RowNumber(row, "materialID") == materialId).Sum(row => RowNumber(row, "pendingAmanat")) : 0;
			pendingAmanat = Math.Max(0, PendingAmanat(pumpId, materialId) - reserved);
			double reservedOriginal = dtBillRows.Columns.Contains("amanat") ? dtBillRows.Rows.Cast<DataRow>()
				.Where(row => row != selected && row.RowState != DataRowState.Deleted
					&& Convert.ToString(row["st_EntryID"]) == txtBillNumber.Text && RowNumber(row, "pumpID") == pumpId
					&& RowNumber(row, "materialID") == materialId).Sum(row => RowNumber(row, "amanat") - RowNumber(row, "pendingAmanat")) : 0;
			return pendingAmanat + Math.Max(0, OriginalInvoiceAmanat(pumpId, materialId) - reservedOriginal);
		}

		private bool RefreshCurrentAmanat()
		{
			try
			{
				currentPumpAmanat = GetCurrentPumpAmanat(out currentPumpPendingAmanat);
				return true;
			}
			catch (Exception ex)
			{
				currentPumpAmanat = currentPumpPendingAmanat = 0;
				msg.errorMsg(ex.Message);
				return false;
			}
		}

		private void RefreshDraftAmanatRows()
		{
			if (string.IsNullOrEmpty(txtBillNumber.Text) || !dtBillRows.Columns.Contains("pumpID")) return;
			EnsureAmanatColumns(dtBillRows);
			SynchronizeCurrentInvoiceRows();
			var draftGroups = dtBillRows.Rows.Cast<DataRow>().Where(row => row.RowState != DataRowState.Deleted
				&& Convert.ToString(row["st_EntryID"]) == txtBillNumber.Text && !Convert.ToBoolean(row["savedAmanat"]))
				.GroupBy(row => new { Pump = (long)RowNumber(row, "pumpID"), Material = (long)RowNumber(row, "materialID") }).ToList();
			if (draftGroups.Count == 0) return;
			foreach (var group in draftGroups)
			{
				double remaining = PendingAmanat(group.Key.Pump, group.Key.Material);
				double reservedOriginal = dtBillRows.Rows.Cast<DataRow>().Where(row => row.RowState != DataRowState.Deleted
					&& Convert.ToString(row["st_EntryID"]) == txtBillNumber.Text && Convert.ToBoolean(row["savedAmanat"])
					&& RowNumber(row, "pumpID") == group.Key.Pump && RowNumber(row, "materialID") == group.Key.Material)
					.Sum(row => RowNumber(row, "amanat"));
				double remainingOriginal = Math.Max(0, OriginalInvoiceAmanat(group.Key.Pump, group.Key.Material) - reservedOriginal);
				foreach (DataRow row in group)
				{
					ApplyAmanatToRow(row, remaining + remainingOriginal);
					row["pendingAmanat"] = remaining;
					remaining = 0;
					remainingOriginal = 0;
				}
			}
			dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "st_EntryID=" + txtBillNumber.Text);
			hideColumns();
			getTotalAmount();
		}

		private void SynchronizeCurrentInvoiceRows()
		{
			DataTable boundRows = dgvPumps.DataSource as DataTable;
			if (boundRows == null || boundRows == dtBillRows || !boundRows.Columns.Contains("st_EntryID")) return;
			var visibleRowIds = new HashSet<string>(boundRows.Rows.Cast<DataRow>()
				.Where(row => row.RowState != DataRowState.Deleted && Convert.ToString(row["st_EntryID"]) == txtBillNumber.Text)
				.Select(row => Convert.ToString(row["رقم"])));
			foreach (DataRow removed in dtBillRows.Rows.Cast<DataRow>().Where(row => row.RowState != DataRowState.Deleted
				&& Convert.ToString(row["st_EntryID"]) == txtBillNumber.Text && !visibleRowIds.Contains(Convert.ToString(row["رقم"]))).ToList())
				dtBillRows.Rows.Remove(removed);
			foreach (DataRow bound in boundRows.Rows)
			{
				if (bound.RowState == DataRowState.Deleted || Convert.ToString(bound["st_EntryID"]) != txtBillNumber.Text) continue;
				DataRow cached = dtBillRows.Rows.Cast<DataRow>().FirstOrDefault(row => row.RowState != DataRowState.Deleted
					&& Convert.ToString(row["st_EntryID"]) == txtBillNumber.Text && Convert.ToString(row["رقم"]) == Convert.ToString(bound["رقم"]));
				if (cached == null) continue;
				bool inputsChanged = RowNumber(cached, "القراءة السابقة") != RowNumber(bound, "القراءة السابقة")
					|| RowNumber(cached, "القراءة الحالية") != RowNumber(bound, "القراءة الحالية")
					|| RowNumber(cached, "سعر اللتر") != RowNumber(bound, "سعر اللتر");
				foreach (DataColumn column in boundRows.Columns)
					if (dtBillRows.Columns.Contains(column.ColumnName) && !dtBillRows.Columns[column.ColumnName].ReadOnly)
						cached[column.ColumnName] = bound[column];
				if (inputsChanged)
				{
					ApplyAmanatToRow(cached, RowNumber(cached, "amanat"));
					bound["فارق القراءة"] = cached["فارق القراءة"];
					bound["القيمة"] = cached["القيمة"];
				}
			}
		}

		private string BuildAmanatPostingSql(bool isEdit)
		{
			string sql = isEdit ? "UPDATE sp SET lastSellEntryID=0 FROM dbo.tblAmanatSpend AS sp "
				+ "INNER JOIN dbo.tblAmanatStore AS st ON st.id=sp.storeEntryID WHERE sp.lastSellEntryID=@EntryID "
				+ "AND NOT EXISTS(SELECT 1 FROM dbo.tblStation_DailySalse AS d WHERE d.st_EntryID=@st_EntryID "
				+ "AND d.pumpID=sp.pumpID AND d.materialID=st.materialID AND d.amanat>0);\r\n" : "";
			var pendingGroups = dgvPumps.Rows.Cast<DataGridViewRow>().Where(row => !row.IsNewRow)
				.Select(row => new { Pump = Convert.ToInt64(row.Cells["pumpID"].Value), Material = Convert.ToInt64(row.Cells["materialID"].Value),
					Quantity = dataTypes.getDouble(Convert.ToString(row.Cells["pendingAmanat"].Value)) })
				.Where(row => row.Quantity > 0).GroupBy(row => new { row.Pump, row.Material }).OrderBy(group => group.Key.Pump).ThenBy(group => group.Key.Material);
			int index = 0;
			foreach (var group in pendingGroups)
			{
				string condition = "st.thedate=" + dataTypes.dataBaseDateFormat(dtp.Value) + " AND sp.pumpID=" + group.Key.Pump.ToString(CultureInfo.InvariantCulture)
					+ " AND st.materialID=" + group.Key.Material.ToString(CultureInfo.InvariantCulture) + " AND sp.lastSellEntryID=0";
				string quantityVariable = "@ordinaryPendingAmanat" + index++;
				sql += "DECLARE " + quantityVariable + " float; SELECT " + quantityVariable + "=ABS(ISNULL(SUM(st.quantity),0)) "
					+ "FROM dbo.tblAmanatStore AS st WITH(UPDLOCK,HOLDLOCK) INNER JOIN dbo.tblAmanatSpend AS sp WITH(UPDLOCK,HOLDLOCK) ON sp.storeEntryID=st.id WHERE " + condition + ";\r\n"
					+ "IF ABS(" + quantityVariable + "-" + SqlNumber(group.Sum(row => row.Quantity)) + ")>0.000000001 BEGIN RAISERROR(N'تغيرت كمية الأمانات؛ أعد تحميل بيانات المضخة ثم احفظ الفاتورة.',16,1); RETURN; END;\r\n"
					+ "UPDATE sp SET lastSellEntryID=@EntryID FROM dbo.tblAmanatSpend AS sp INNER JOIN dbo.tblAmanatStore AS st ON sp.storeEntryID=st.id WHERE " + condition + ";\r\n";
			}
			return sql;
		}

		private string BuildCeilingPlan(System.Text.StringBuilder costs)
		{
			var plan = new System.Text.StringBuilder(costs.ToString());
			string rate = dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString();
			plan.Append(AccountCeilingPosting.ProposedLine(dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber"), "@cost", "@cost*" + rate));
			plan.Append(AccountCeilingPosting.ProposedLine(dataAcess.ConfiguredAccounts.IdText("CostOfSalesAccountNumber"), "-@cost", "-(@cost*" + rate + ")"));
			plan.Append(AccountCeilingPosting.CurrencyLine(dataAcess.ConfiguredAccounts.IdText("SalesAccountNumber"), txtAllAmount.Text, rate, 1));
			bool deferred = txtAllAmount.Text != "" && txtAllAmount.Text != "0" && (txtPayAmount.Text.Trim() == "" || txtPayAmount.Text.Trim() == "0");
			plan.Append(AccountCeilingPosting.CurrencyLine(Convert.ToString(txtAccount.SelectedValue), deferred ? txtAllAmount.Text : txtPayAmount.Text, rate, -1));
			if (!deferred && txtPaidAmount.Text.Trim() != "" && txtPaidAmount.Text.Trim() != "0")
				plan.Append(AccountCeilingPosting.CurrencyLine(Convert.ToString(cmbPaidAccount.SelectedValue), txtPaidAmount.Text, rate, -1));
			return plan.ToString();
		}

		private bool checkPumpsModel(bool isEdit = false)
		{
			var costs = new System.Text.StringBuilder("DECLARE @cost float; SET @cost=0;");
			if (!dgvPumps.EndEdit()) return false;
			if (!dataAcess.TransactionDate.Confirm(this, dtp.Value, isEdit ? loadedTransactionDate : null)) return false;
			try { RefreshDraftAmanatRows(); }
			catch (Exception ex) { msg.errorMsg(ex.Message); return false; }
			foreach (DataGridViewRow row in dgvPumps.Rows)
			{
				if (!row.IsNewRow && dataTypes.getDouble(Convert.ToString(row.Cells["فارق القراءة"].Value)) < 0)
				{
					msg.errorMsg("كمية الأمانات أكبر من فارق قراءة المضخة؛ راجع القراءات وسندات الأمانات قبل الحفظ.");
					return false;
				}
			}
			getTotalAmount();
			if (isEdit)
			{
				if (BillEntryID == "" || BillEntryID == "0")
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
				if (!events.checkComboboxEX(ref txtAccount, "حساب الدفع"))
				{
					return false;
				}
			}
			if (!events.checkComboboxEX(ref cmbCurrencies, "العملة"))
			{
				return false;
			}
			if ((txtPayAmount.Text.Trim() == "0" || txtPayAmount.Text.Trim() == "") && txtAllAmount.Text.Trim() != "" && txtAllAmount.Text.Trim() != "0" && txtPushType.SelectedIndex == 0)
			{
				msg.warningMsg("لم يتم قبض اي مبلغ للعملية\nلذا يجب ان تكون العملية آجل");
				dataAcess.Presentation.NativeInputState.Focus(txtPushType);
				return false;
			}
			if (txtPaidAmount.Text.Trim() != txtAllAmount.Text.Trim() && txtPaidAmount.Text.Trim() != "" && txtPaidAmount.Text.Trim() != "0")
			{
				if (!msg.questionMsg("يوجد هناك " + ((dataTypes.getDouble(txtPaidAmount.Text.Trim()) < 0.0) ? ("زيادة " + Math.Abs(dataTypes.getDouble(txtPaidAmount.Text.Trim())) + " في المبلغ المقبوض") : ("عجز " + Math.Abs(dataTypes.getDouble(txtPaidAmount.Text.Trim())) + " في المبلغ المقبوض")) + "\nهل ترغب في ترحيله الى حساب " + cmbPaidAccount.Text + "?"))
				{
					return false;
				}
				if (!events.checkComboboxEX(ref cmbPaidAccount, "حساب العجز"))
				{
					return false;
				}
			}
			if (isEdit)
			{
				if (!checkLast("تعديل", allowOwnAmanat: true))
				{
					return false;
				}
				allQuery = string.Concat("declare @EntryID as varchar(20),@st_EntryID as varchar(20),@docID as varchar(20),@saleAccountID as varchar(20),@buyPrice as float \r\nbegin\r\nset @EntryID=", BillEntryID, ";\r\nset @st_EntryID=(select id from tblStation_Entries where entryID=@EntryID);\r\nset @docID=@st_EntryID;\r\nset @saleAccountID=" + dataAcess.ConfiguredAccounts.IdText("SalesAccountNumber") + ";\r\n\r\nupdate tblEntries set TheDate=", dataTypes.dataBaseDateFormat(dtp.Value), ",Notes='", txtNote.Text, "',UserID=", clsSettings.userID, ",EnterTime='", BusinessDate.SqlTimestamp(DateTime.Now), "',TheYear=", dtp.Value.Date.Year, " where id=@EntryID;\r\n\r\n\r\nupdate tblStation_Entries set billTotal=convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),payAmount=convert(float,", dataTypes.getDouble(txtPayAmount.Text), "),PaidAmount=convert(float,", dataTypes.getDouble(txtPaidAmount.Text), "),currencyID=", cmbCurrencies.SelectedValue, ",pushType='", txtPushType.Text, "',pushAccountID=", txtAccount.SelectedValue, ",note='", txtNote.Text, "',deffAccountID=", (cmbPaidAccount.SelectedIndex >= 0) ? cmbPaidAccount.SelectedValue : txtAccount.SelectedValue, ",thetimeID=", cmbTime.SelectedValue, " where entryID=@EntryID;\r\n\r\ndelete from tblStation_EntriesDetails where EntryID=@EntryID;\r\ndelete from tblStation_DailySalse where st_EntryID=@st_EntryID;\r\ndelete from tblEntriesDetails where ParentID=@EntryID;\r\nset @buyPrice=0;\r\n");
				for (int i = 0; i < dgvPumps.Rows.Count - 1; i++)
				{
					string cost = (dataTypes.getDouble(dgvPumps.Rows[i].Cells["lastPrice"].FormattedValue.ToString()) * dataTypes.getDouble(dgvPumps.Rows[i].Cells["فارق القراءة"].FormattedValue.ToString())).ToString(System.Globalization.CultureInfo.CurrentCulture);
					costs.AppendLine("SET @cost=@cost+convert(float," + cost + ");");
					allQuery = allQuery + "\r\ninsert into tblStation_EntriesDetails (materialID,storageID,quitity,price,EntryID) values(" + dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString() + "," + dgvPumps.Rows[i].Cells["storageID"].FormattedValue.ToString() + ",-1*convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["فارق القراءة"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["lastPrice"].FormattedValue.ToString()) + "),@EntryID);\r\n\r\nset @buyPrice=@buyPrice+convert(float," + cost + ");\r\n\r\nif not exists((select * from tblMaterialsPrices where materialID=" + dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString() + "))\r\nbegin\r\ninsert into tblMaterialsPrices (materialID,lastPrice) values(" + dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString() + ",convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["lastPrice"].FormattedValue.ToString()) + "));\r\nend\r\nelse\r\nbegin\r\nupdate tblMaterialsPrices set lastPrice=convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["lastPrice"].FormattedValue.ToString()) + ") where materialID=" + dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString() + ";\r\n\r\nend\r\n\r\n\r\ninsert into tblStation_DailySalse(st_EntryID,pumpID,materialID,perRead,currentRead,deff,price,totalAmount,workerID,amanat) values(@st_EntryID," + dgvPumps.Rows[i].Cells["pumpID"].FormattedValue.ToString() + "," + dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString() + ",convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["القراءة السابقة"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["القراءة الحالية"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["فارق القراءة"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["سعر اللتر"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[i].Cells["القيمة"].FormattedValue.ToString()) + ")," + dgvPumps.Rows[i].Cells["workerID"].FormattedValue.ToString() + ",convert(float," + SqlNumber(dataTypes.getDouble(Convert.ToString(dgvPumps.Rows[i].Cells["amanat"].Value))) + "));\r\n";
				}
				allQuery = string.Concat(allQuery, "\r\n\r\nif(@buyPrice<>0)\r\nbegin\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,@buyPrice,", cmbCurrencies.SelectedValue, ",@buyPrice*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), "," + dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber") + ",'مقابل تكلفة فاتورة بيع رقم '+@docID+'", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "'); \r\n\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,-1*@buyPrice,", cmbCurrencies.SelectedValue, ",-1*(@buyPrice*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), ")," + dataAcess.ConfiguredAccounts.IdText("CostOfSalesAccountNumber") + ",'مقابل تكلفة فاتورة بيع رقم '+@docID+'", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');\r\n\r\nend\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),", cmbCurrencies.SelectedValue, ",convert(float,", dataTypes.getDouble(txtAllAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), ",@saleAccountID,'مقابل فاتورة بيع رقم '+@docID+'", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "'); \r\n\r\n");
				if (txtAllAmount.Text != "" && txtAllAmount.Text != "0" && (txtPayAmount.Text.Trim() == "" || txtPayAmount.Text.Trim() == "0"))
				{
					allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,-1*convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),", cmbCurrencies.SelectedValue, ",-1*(convert(float,", dataTypes.getDouble(txtAllAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), "),", txtAccount.SelectedValue, ",'مقابل قيمة فاتورة بيع رقم '+@docID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
				}
				else
				{
					allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,-1*convert(float,", dataTypes.getDouble(txtPayAmount.Text), "),", cmbCurrencies.SelectedValue, ",-1*(convert(float,", dataTypes.getDouble(txtPayAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), "),", txtAccount.SelectedValue, ",'مقابل قيمة فاتورة بيع رقم '+@docID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
					if (txtPaidAmount.Text.Trim() != "" && txtPaidAmount.Text.Trim() != "0")
					{
						allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,-1*convert(float,", dataTypes.getDouble(txtPaidAmount.Text), "),", cmbCurrencies.SelectedValue, ",-1*(convert(float,", dataTypes.getDouble(txtPaidAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), "),", cmbPaidAccount.SelectedValue, ",'مقابل فارق في القيمة في فاتورة بيع رقم '+@docID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
					}
				}
				allQuery += BuildAmanatPostingSql(isEdit: true);
				allQuery += "update tblPumps set currentRead=tblStation_DailySalse.currentRead from tblStation_DailySalse where \r\n tblStation_DailySalse.pumpID = tblPumps.id and tblStation_DailySalse.st_EntryID = (select top 1 st_EntryID from tblStation_DailySalse order by id desc);\r\n                end";
				string text = AccountCeilingPosting.RunBatch(allQuery, Convert.ToInt64(BillEntryID), BuildCeilingPlan(costs));
				if (text == "ok")
				{
					msg.infMsg();
					return true;
				}
				msg.errorMsg(text);
				return false;
			}
			allQuery = string.Concat("declare @EntryID as varchar(20),@st_EntryID as varchar(20),@docID as varchar(20),@saleAccountID as varchar(20),@buyPrice as float\r\nbegin\r\nset @saleAccountID=" + dataAcess.ConfiguredAccounts.IdText("SalesAccountNumber") + ";\r\ninsert into tblEntries (EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear) values(0,0,'عمليات البيع اليومية',0,", dataTypes.dataBaseDateFormat(dtp.Value), ",'", txtNote.Text, "',", clsSettings.userID, ",1,0,'", BusinessDate.SqlTimestamp(DateTime.Now), "',", dtp.Value.Date.Year, ");\r\nset @EntryID=SCOPE_IDENTITY();\r\n\r\ninsert into tblStation_Entries (entryID,billTotal,payAmount,PaidAmount,currencyID,pushType,pushAccountID,note,deffAccountID,thetimeID) values(@EntryID,convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),convert(float,", dataTypes.getDouble(txtPayAmount.Text), "),convert(float,", dataTypes.getDouble(txtPaidAmount.Text), "),", cmbCurrencies.SelectedValue, ",'", txtPushType.Text, "',", txtAccount.SelectedValue, ",'", txtNote.Text, "',", (cmbPaidAccount.SelectedIndex >= 0) ? cmbPaidAccount.SelectedValue : txtAccount.SelectedValue, ",", cmbTime.SelectedValue, ");\r\n\r\nset @docID =(select top 1 id from tblStation_Entries where entryID=@EntryID order by id desc);\r\nupdate tblEntries set DocID=@docID,DocNumber=@docID,EntryNumber=@docID where id=@EntryID;\r\n\r\nset @st_EntryID=@docID;\r\nset @buyPrice=0;\r\n");
			for (int j = 0; j < dgvPumps.Rows.Count - 1; j++)
			{
				string cost = (dataTypes.getDouble(dgvPumps.Rows[j].Cells["lastPrice"].FormattedValue.ToString()) * dataTypes.getDouble(dgvPumps.Rows[j].Cells["فارق القراءة"].FormattedValue.ToString())).ToString(System.Globalization.CultureInfo.CurrentCulture);
				costs.AppendLine("SET @cost=@cost+convert(float," + cost + ");");
				allQuery = allQuery + "\r\ninsert into tblStation_EntriesDetails (materialID,storageID,quitity,price,EntryID) values(" + dgvPumps.Rows[j].Cells["materialID"].FormattedValue.ToString() + "," + dgvPumps.Rows[j].Cells["storageID"].FormattedValue.ToString() + ",-1*convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["فارق القراءة"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["lastPrice"].FormattedValue.ToString()) + "),@EntryID);\r\n\r\nif not exists((select * from tblMaterialsPrices where materialID=" + dgvPumps.Rows[j].Cells["materialID"].FormattedValue.ToString() + "))\r\nbegin\r\ninsert into tblMaterialsPrices (materialID,lastPrice) values(" + dgvPumps.Rows[j].Cells["materialID"].FormattedValue.ToString() + ",convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["lastPrice"].FormattedValue.ToString()) + "));\r\nend\r\nelse\r\nbegin\r\nupdate tblMaterialsPrices set lastPrice=convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["lastPrice"].FormattedValue.ToString()) + ") where materialID=" + dgvPumps.Rows[j].Cells["materialID"].FormattedValue.ToString() + ";\r\n\r\nend\r\n\r\nset @buyPrice=@buyPrice+convert(float," + cost + ");\r\n\r\ninsert into tblStation_DailySalse(st_EntryID,pumpID,materialID,perRead,currentRead,deff,price,totalAmount,workerID,amanat) values(@st_EntryID," + dgvPumps.Rows[j].Cells["pumpID"].FormattedValue.ToString() + "," + dgvPumps.Rows[j].Cells["materialID"].FormattedValue.ToString() + ",convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["القراءة السابقة"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["القراءة الحالية"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["فارق القراءة"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["سعر اللتر"].FormattedValue.ToString()) + "),convert(float," + dataTypes.getDouble(dgvPumps.Rows[j].Cells["القيمة"].FormattedValue.ToString()) + ")," + dgvPumps.Rows[j].Cells["workerID"].FormattedValue.ToString() + ",convert(float," + SqlNumber(dataTypes.getDouble(Convert.ToString(dgvPumps.Rows[j].Cells["amanat"].Value))) + "));\r\n";
			}
			allQuery = string.Concat(allQuery, "\r\nif(@buyPrice<>0)\r\nbegin\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,@buyPrice,", cmbCurrencies.SelectedValue, ",@buyPrice*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), "," + dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber") + ",'مقابل تكلفة فاتورة بيع رقم '+@docID+'", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "'); \r\n\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,-1*@buyPrice,", cmbCurrencies.SelectedValue, ",-1*(@buyPrice*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), ")," + dataAcess.ConfiguredAccounts.IdText("CostOfSalesAccountNumber") + ",'مقابل تكلفة فاتورة بيع رقم '+@docID+'", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');\r\n\r\nend\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),", cmbCurrencies.SelectedValue, ",convert(float,", dataTypes.getDouble(txtAllAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), ",@saleAccountID,'مقابل فاتورة بيع رقم '+@docID+'", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "'); \r\n\r\n");
			if (txtAllAmount.Text != "" && txtAllAmount.Text != "0" && (txtPayAmount.Text.Trim() == "" || txtPayAmount.Text.Trim() == "0"))
			{
				allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,-1*convert(float,", dataTypes.getDouble(txtAllAmount.Text), "),", cmbCurrencies.SelectedValue, ",-1*(convert(float,", dataTypes.getDouble(txtAllAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), "),", txtAccount.SelectedValue, ",'مقابل قيمة فاتورة بيع رقم '+@docID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
			}
			else
			{
				allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,-1*convert(float,", dataTypes.getDouble(txtPayAmount.Text), "),", cmbCurrencies.SelectedValue, ",-1*(convert(float,", dataTypes.getDouble(txtPayAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), "),", txtAccount.SelectedValue, ",'مقابل قيمة فاتورة بيع رقم '+@docID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
				if (txtPaidAmount.Text.Trim() != "" && txtPaidAmount.Text.Trim() != "0")
				{
					allQuery = string.Concat(allQuery, "insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,-1*convert(float,", dataTypes.getDouble(txtPaidAmount.Text), "),", cmbCurrencies.SelectedValue, ",-1*(convert(float,", dataTypes.getDouble(txtPaidAmount.Text), ")*", dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"].ToString(), "),", cmbPaidAccount.SelectedValue, ",'مقابل فارق في القيمة في فاتورة بيع رقم '+@docID+' ", txtNote.Text, "',0,", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');");
				}
			}
			allQuery += BuildAmanatPostingSql(isEdit: false);
			allQuery += "update tblPumps set currentRead=tblStation_DailySalse.currentRead from tblStation_DailySalse where \r\n tblStation_DailySalse.pumpID = tblPumps.id and tblStation_DailySalse.st_EntryID = (select top 1 st_EntryID from tblStation_DailySalse order by id desc);\r\n                end";
			string text2 = AccountCeilingPosting.RunBatch(allQuery, 0, BuildCeilingPlan(costs));
			if (text2 == "ok")
			{
				msg.infMsg();
				return true;
			}
			msg.errorMsg(text2);
			return false;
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
			if (!events.checkComboboxEX(ref cmbPump, "اسم المضخة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbMaterial, "نوع المادة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbWorker, "اسم العامل"))
			{
				return false;
			}
			if (!events.checkNumberTextbox(ref txtCurrentRead, "القراءة الحالية"))
			{
				return false;
			}
			if (!events.checkNumberTextbox(ref txtPrice, "سعر اللتر"))
			{
				return false;
			}
			if (dataTypes.getDouble(txtCurrentRead.Text) < dataTypes.getDouble(txtPerRead.Text))
			{
				msg.errorMsg("لايمكن ان تكون القراءة الحالية اقل من القراءة السابقة");
				return false;
			}
			if (Requests.getData(string.Concat("select * from tblStation_DailySalse where pumpID=", cmbPump.SelectedValue, " and materialID=", cmbMaterial.SelectedValue, " and perRead=convert(float,", dataTypes.getDouble(txtPerRead.Text), ") and currentRead=convert(float,", dataTypes.getDouble(txtCurrentRead.Text), ") ")).Rows.Count > 0)
			{
				msg.errorMsg("لقد تم تسجيل هذه القراءة مسبقا\u064b ولايمكن ترحيلها مرة اخرى");
				return false;
			}
			if (dtBillRows.Select(string.Concat("[pumpID]=", cmbPump.SelectedValue, " and [materialID]=", cmbMaterial.SelectedValue, " and [القراءة السابقة]=", dataTypes.getDouble(txtPerRead.Text.Trim()), " and [القراءة الحالية]=", dataTypes.getDouble(txtCurrentRead.Text.Trim()), " ", isEdit ? (" and [رقم]<>" + processID) : "")).Length != 0)
			{
				msg.errorMsg("لقد تم تسجيل هذه القراءة مسبقا\u064b ولايمكن ترحيلها مرة اخرى");
				return false;
			}
			if (!RefreshCurrentAmanat()) return false;
			clac();
			if (deff < 0)
			{
				msg.errorMsg("كمية الأمانات أكبر من فارق قراءة المضخة؛ راجع القراءات وسندات الأمانات.");
				return false;
			}
			double pendingAmanat = currentPumpPendingAmanat;
			EnsureAmanatColumns(dtBillRows);
			if (!isEdit)
			{
				DataRow dataRow = dtBillRows.NewRow();
				dataRow[0] = (dtBillRows.Rows.Count + 1).ToString();
				dataRow["st_EntryID"] = txtBillNumber.Text;
				dataRow[1] = cmbPump.Text;
				dataRow[2] = cmbMaterial.Text;
				dataRow[3] = txtPerRead.Text;
				dataRow[4] = txtCurrentRead.Text;
				dataRow[5] = txtDeff.Text;
				dataRow[6] = txtPrice.Text;
				dataRow[7] = txtTotalAmount.Text;
				dataRow[8] = cmbWorker.Text;
				if (dtBillRows.Columns.Contains("pumpID"))
				{
					dataRow["pumpID"] = cmbPump.SelectedValue.ToString();
					dataRow["materialID"] = cmbMaterial.SelectedValue.ToString();
					dataRow["workerID"] = cmbWorker.SelectedValue.ToString();
					dataRow["storageID"] = dtPumps.Rows[cmbPump.SelectedIndex]["storageID"].ToString();
					dataRow["lastPrice"] = dtPumps.Rows[cmbPump.SelectedIndex]["lastPrice"].ToString();
				}
				ApplyAmanatToRow(dataRow, currentPumpAmanat);
				dataRow["pendingAmanat"] = pendingAmanat;
				dataRow["savedAmanat"] = false;
				dtBillRows.Rows.Add(dataRow);
				return true;
			}
			int index = dtBillRows.Rows.IndexOf((from DataRow dtrs in dtBillRows.Rows
				where dtrs[0].ToString() == processID.ToString()
				select dtrs).Last());
			if (dtBillRows.Select(string.Concat("materialID=", dtBillRows.Rows[index]["materialID"], " and pumpID=", dtBillRows.Rows[index]["pumpID"], " and [القراءة السابقة]>=", dataTypes.getDouble(dtBillRows.Rows[index][4].ToString()))).Length != 0)
			{
				msg.errorMsg("لايمكنك تعديل عملية قد تمت اضافة عمليات بعدها لنفس المضخة ونفس المادة");
				return false;
			}
			bool preserveSavedAmanat = Convert.ToBoolean(dtBillRows.Rows[index]["savedAmanat"])
				&& Convert.ToString(dtBillRows.Rows[index]["pumpID"]) == Convert.ToString(cmbPump.SelectedValue)
				&& Convert.ToString(dtBillRows.Rows[index]["materialID"]) == Convert.ToString(cmbMaterial.SelectedValue);
			if (dtBillRows.Columns.Contains("pumpID"))
			{
				dtBillRows.Rows[index]["pumpID"] = cmbPump.SelectedValue.ToString();
				dtBillRows.Rows[index]["materialID"] = cmbMaterial.SelectedValue.ToString();
				dtBillRows.Rows[index]["workerID"] = cmbWorker.SelectedValue.ToString();
				dtBillRows.Rows[index]["storageID"] = dtPumps.Rows[cmbPump.SelectedIndex]["storageID"].ToString();
				dtBillRows.Rows[index]["lastPrice"] = dtPumps.Rows[cmbPump.SelectedIndex]["lastPrice"].ToString();
			}
			dtBillRows.Rows[index][1] = cmbPump.Text;
			dtBillRows.Rows[index][2] = cmbMaterial.Text;
			dtBillRows.Rows[index][3] = txtPerRead.Text;
			dtBillRows.Rows[index][4] = txtCurrentRead.Text;
			dtBillRows.Rows[index][5] = txtDeff.Text;
			dtBillRows.Rows[index][6] = txtPrice.Text;
			dtBillRows.Rows[index][7] = txtTotalAmount.Text;
			dtBillRows.Rows[index][8] = cmbWorker.Text;
			ApplyAmanatToRow(dtBillRows.Rows[index], currentPumpAmanat);
			dtBillRows.Rows[index]["pendingAmanat"] = pendingAmanat;
			dtBillRows.Rows[index]["savedAmanat"] = preserveSavedAmanat;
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
			if (dgvPumps.Rows.Count <= 1 || dgvPumps.CurrentCell.RowIndex >= dgvPumps.Rows.Count - 1)
			{
				refdgvRows(isClicked: false);
			}
			else if (dgvPumps.CurrentCell.RowIndex >= 0 && dgvPumps.Rows[dgvPumps.CurrentCell.RowIndex].Cells[0].FormattedValue != null)
			{
				int index = (rowIndex = dgvPumps.CurrentCell.RowIndex);
				ButtonX buttonX = btnPumpDelete;
				bool enabled = (btnPumpEdit.Enabled = true);
				buttonX.Enabled = enabled;
				processID = dgvPumps.Rows[index].Cells[0].FormattedValue.ToString();
				currentPumpAmanat = dgvPumps.Columns.Contains("amanat")
					? dataTypes.getDouble(Convert.ToString(dgvPumps.Rows[index].Cells["amanat"].Value)) : 0;
				cmbPump.Text = dgvPumps.Rows[index].Cells[1].FormattedValue.ToString();
				cmbMaterial.Text = dgvPumps.Rows[index].Cells[2].FormattedValue.ToString();
				txtPerRead.Text = dataTypes.getDouble(dgvPumps.Rows[index].Cells[3].FormattedValue.ToString()).ToString();
				txtCurrentRead.Text = dataTypes.getDouble(dgvPumps.Rows[index].Cells[4].FormattedValue.ToString()).ToString();
				txtDeff.Text = dataTypes.getDouble(dgvPumps.Rows[index].Cells[5].FormattedValue.ToString()).ToString();
				txtPrice.Text = dgvPumps.Rows[index].Cells[6].FormattedValue.ToString();
				txtTotalAmount.Text = dgvPumps.Rows[index].Cells[7].FormattedValue.ToString();
				cmbWorker.Text = dgvPumps.Rows[index].Cells[8].FormattedValue.ToString();
				st_EntryID = dgvPumps.Rows[index].Cells[9].FormattedValue.ToString();
				lastPumpID = cmbPump.SelectedValue.ToString();
				lastMaterialID = cmbMaterial.SelectedValue.ToString();
			}
			else
			{
				refdgvRows(isClicked: false);
			}
		}

		private void referesh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			getPumps();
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
				pumpIsCleck = true;
			}
		}

		private void btnPumpRef_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			ResetInvoice();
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
			if (dataAcess.Presentation.NativeInputState.Focused(cmbPump))
			{
				pumpChanged();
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
				dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "st_EntryID=" + ((txtBillNumber.Text == "") ? "0" : txtBillNumber.Text));
				hideColumns();
			}
			currentPumpAmanat = 0;
			getPumps();
			cmbPump.SelectedIndex = -1;
			cmbPump.Text = "";
			cmbMaterial.SelectedIndex = -1;
			cmbMaterial.Text = "";
			txtPrice.Clear();
			txtPerRead.Text = "0";
			txtPerRead.Clear();
			txtCurrentRead.Clear();
			st_EntryID = "0";
			rowIndex = -1;
			processID = "0";
			ButtonX buttonX = btnPumpDelete;
			bool enabled = (btnPumpEdit.Enabled = false);
			buttonX.Enabled = enabled;
			buttonX6.Enabled = dgvPumps.Rows.Count > 1;
			dataAcess.Presentation.NativeInputState.Focus(cmbPump);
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
			else
			{
				if (!msg.questionMsg("هل ترغب في حذف السجل المحدد؟"))
				{
					return;
				}
				int index = dtBillRows.Rows.IndexOf((from DataRow dtr in dtBillRows.Rows
					where dtr[0].ToString() == processID
					select dtr).Last());
				if (dtBillRows.Select(string.Concat("materialID=", cmbMaterial.SelectedValue, " and pumpID=", cmbPump.SelectedValue, " and [القراءة السابقة]>=", txtCurrentRead.Text)).Length != 0)
				{
					msg.errorMsg("لايمكنك حذف عملية قد تمت اضافة عمليات بعدها لنفس المضخة ونفس المادة");
					return;
				}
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
				dataClass.BindAccountList(txtAccount, myData.cloneDataTable(dtAllAccounts));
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

		private void pumpChanged()
		{
			if (cmbPump.SelectedIndex < 0 || !(cmbPump.Text.Trim() != ""))
			{
				cmbMaterial.SelectedIndex = -1;
				return;
			}
			cmbMaterial.Text = dtPumps.Rows[cmbPump.SelectedIndex]["materialName"].ToString();
			cmbWorker.Text = dtPumps.Rows[cmbPump.SelectedIndex]["workerName"].ToString();
			txtPerRead.Text = dtPumps.Rows[cmbPump.SelectedIndex]["perRead"].ToString();
			cmbPaidAccount.Text = cmbWorker.Text;
			RefreshCurrentAmanat();
			txtCurrentRead.Clear();
			if (txtPerRead.Text.Trim() == "0" || txtPerRead.Text.Trim() == "")
			{
				txtPerRead.Enabled = true;
				dataAcess.Presentation.NativeInputState.Focus(txtPerRead);
			}
			else
			{
				dataAcess.Presentation.NativeInputState.Focus(txtCurrentRead);
			}
		}

		private void cmbPump_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmbMaterial_SelectedValueChanged(object sender, EventArgs e)
		{
			if (cmbMaterial.SelectedIndex >= 0)
			{
				txtPrice.Text = dtMaterials.Rows[cmbMaterial.SelectedIndex]["materialPrice"].ToString();
				if (beginInsert || clickedForEdit) { RefreshCurrentAmanat(); clac(); }
			}
			else
			{
				txtPrice.Text = "";
			}
		}

		private void cmbPump_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void cmbPump_Leave(object sender, EventArgs e)
		{
			pumpChanged();
		}

		private void buttonX5_Click(object sender, EventArgs e)
		{
			new frmSearch("SELECT dbo.tblStation_DailySalse.id AS رقم, dbo.tblPumps.pumpName AS المضخة, dbo.tblMaterials.materialName AS المادة, CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.perRead) \r\n                                  AS decimal(38,18))) AS [القراءة السابقة], CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.currentRead) AS decimal(38,18))) AS [القراءة الحالية], \r\n                                  CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.deff) AS decimal(38,18))) AS [فارق القراءة], CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.price) \r\n                                  AS decimal(38,18))) AS [سعر اللتر], CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.totalAmount) AS decimal(38,18))) AS القيمة, dbo.tblWorkers.workerName AS [اسم العامل], tblStation_DailySalse.st_EntryID,tblPumps.id as pumpID,tblMaterials.id as materialID,tblWorkers.id as workerID,tblMaterials.storageID as storageID,ISNULL(tblStation_DailySalse.amanat,0) as amanat,CONVERT(float,0) as pendingAmanat,CONVERT(bit,1) as savedAmanat\r\n\r\n            FROM         dbo.tblStation_DailySalse,tblPumps,tblWorkers,tblMaterials where\r\n                                   dbo.tblStation_DailySalse.pumpID = dbo.tblPumps.id and\r\n                                   dbo.tblStation_DailySalse.workerID = dbo.tblWorkers.id and\r\n                                  dbo.tblStation_DailySalse.materialID = dbo.tblMaterials.id", ref dgvPumps).Show();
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
		}

		private void dgvPumps_MouseUp(object sender, MouseEventArgs e)
		{
		}

		private void cmbWorker_SelectedIndexChanged(object sender, EventArgs e)
		{
			cmbPaidAccount.Text = cmbWorker.Text;
		}

		private (string Sql, SqlParameter[] Parameters) InvoiceHistoryQuery()
		{
			const string sql = @"SELECT sale.id AS [رقم الفاتورة], sale.billTotal AS [قيمة الفاتورة],
	sale.payAmount AS [المدفوع], sale.PaidAmount AS [المتبقي], currency.CurrencyName AS [العملة],
	sale.pushType AS [طريقة الدفع], account.AccountName AS [الحساب], sale.note AS [ملاحظات],
	entry.TheDate AS [التاريخ], actor.UserName AS [المستخدم], entry.EnterTime AS [وقت الادخال],
	entry.ID AS EntryID, difference.accountName AS deffAccount, sale.theTimeID AS shiftID,
	account.ID AS pushAccountID, difference.ID AS deffAccountID
FROM dbo.tblStation_Entries AS sale
JOIN dbo.tblEntries AS entry ON sale.entryID=entry.ID
JOIN dbo.tblAccounts AS account ON sale.pushAccountID=account.ID
JOIN dbo.tblCurrencies AS currency ON sale.currencyID=currency.ID
JOIN dbo.tblUsers AS actor ON entry.UserID=actor.ID
JOIN dbo.tblAccounts AS difference ON sale.deffAccountID=difference.id";
			const string order = " ORDER BY sale.id DESC";
			return cmbShow.SelectedIndex == 0
				? (sql + " WHERE entry.TheDate>=@day AND entry.TheDate<DATEADD(day,1,@day)" + order,
					new[] { new SqlParameter("@day", SqlDbType.Date) { Value = dtp_show.Value.Date } })
				: (sql + order, Array.Empty<SqlParameter>());
		}

		private bool getAllBills()
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			InvoiceHistory.CancelRead();
			var (sql, parameters) = InvoiceHistoryQuery();
			return ApplyInvoiceHistory(Requests.GetDataWithParameters(sql, parameters));
		}

		private Task LoadInvoiceHistoryAsync()
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			var (sql, parameters) = InvoiceHistoryQuery();
			return InvoiceHistory.ReadAsync(sql, parameters, invoices => ApplyInvoiceHistory(invoices));
		}

		private bool ApplyInvoiceHistory(DataTable invoices)
		{
			if (!invoices.Columns.Contains("EntryID"))
			{
				ReportReadError(invoices, "تعذر تحميل قائمة الفواتير.");
				return false;
			}
			BindInvoiceHistory(invoices);
			invoiceDetailsCurrent = false;
			return true;
		}

		private void BindInvoiceHistory(DataTable invoices)
		{
			var previous = dtAllBills;
			dtAllBills = invoices;
			dataGridViewX1.DataSource = invoices;
			dataGridViewX1.ClearSelection();
			invoiceHistoryCurrent = true;
			if (previous != invoices) previous?.Dispose();
		}

		private static void ReportReadError(DataTable rows, string message)
		{
			if (rows.Columns.Contains("error") && rows.Rows.Count > 0)
				message += Environment.NewLine + rows.Rows[0]["error"];
			rows.Dispose();
			msg.errorMsg(message);
		}

		// The entry editor uses historical readings to validate duplicates and later readings.
		private const string InvoiceReadingsSql = "SELECT dbo.tblStation_DailySalse.id AS رقم, dbo.tblPumps.pumpName AS المضخة, dbo.tblMaterials.materialName AS المادة, ABS(dbo.tblStation_DailySalse.perRead)  AS [القراءة السابقة], ABS(dbo.tblStation_DailySalse.currentRead) AS [القراءة الحالية], \r\n                                  CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.deff) AS decimal(38,18))) AS [فارق القراءة], CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.price) \r\n                                  AS decimal(38,18))) AS [سعر اللتر], CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.totalAmount) AS decimal(38,18))) AS القيمة, dbo.tblWorkers.workerName AS [اسم العامل], tblStation_DailySalse.st_EntryID,tblPumps.id as pumpID,tblMaterials.id as materialID,tblWorkers.id as workerID,tblMaterials.storageID as storageID,\r\n                                  (select case when count(price)>0 then max(price) else 0 end from tblStation_EntriesDetails,tblStation_Entries where tblStation_Entries.entryID=tblStation_EntriesDetails.entryID and tblStation_EntriesDetails.materialID=tblMaterials.id and tblStation_Entries.id=tblStation_DailySalse.st_EntryID) as lastPrice,ISNULL(tblStation_DailySalse.amanat,0) as amanat,CONVERT(float,0) as pendingAmanat,CONVERT(bit,1) as savedAmanat\r\n\r\n            FROM         dbo.tblStation_DailySalse,tblPumps,tblWorkers,tblMaterials where\r\n                                   dbo.tblStation_DailySalse.pumpID = dbo.tblPumps.id and\r\n                                   dbo.tblStation_DailySalse.workerID = dbo.tblWorkers.id and\r\n                                  dbo.tblStation_DailySalse.materialID = dbo.tblMaterials.id ";

		private bool getBillRows() => ApplyBillRows(Requests.getData(InvoiceReadingsSql));

		private bool ApplyBillRows(DataTable rows)
		{
			if (!rows.Columns.Contains("st_EntryID"))
			{
				ReportReadError(rows, "تعذر تحميل تفاصيل الفواتير.");
				return false;
			}
			dtBillRows = rows;
			invoiceDetailsCurrent = true;
			return true;
		}

		private void hideColumns()
		{
			if (dgvPumps.Columns.Contains("amanat"))
			{
				dgvPumps.Columns["amanat"].HeaderText = "الامانات";
				dgvPumps.Columns["amanat"].ReadOnly = true;
			}
			if (dgvPumps.Columns.Contains("pendingAmanat")) dgvPumps.Columns["pendingAmanat"].Visible = false;
			if (dgvPumps.Columns.Contains("savedAmanat")) dgvPumps.Columns["savedAmanat"].Visible = false;
			if (dgvPumps.Columns.Contains("pumpID"))
			{
				dgvPumps.Columns["pumpID"].Visible = false;
				dgvPumps.Columns["st_EntryID"].Visible = false;
				dgvPumps.Columns["materialID"].Visible = false;
				dgvPumps.Columns["workerID"].Visible = false;
				dgvPumps.Columns["storageID"].Visible = false;
				dgvPumps.Columns["lastPrice"].Visible = false;
			}
		}

		private void buttonX1_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "New")) return;
			if (!CanLeaveInvoice()) return;
			if (!invoiceHistoryCurrent && !getAllBills()) return;
			if ((!invoiceDetailsCurrent || beginInsert || reallyEdit) && !getBillRows()) return;
			long number = dtAllBills.AsEnumerable().Select(row => Convert.ToInt64(row["رقم الفاتورة"], CultureInfo.InvariantCulture))
				.DefaultIfEmpty(0).Max() + 1;
			clearAll();
			txtBillNumber.Text = number.ToString(CultureInfo.InvariantCulture);
			tableLayoutPanel1.Enabled = buttonX8.Enabled = true;
			buttonX1.Enabled = buttonX6.Enabled = buttonX7.Enabled = buttonX9.Enabled = false;
			dataAcess.Presentation.NativeInputState.Focus(cmbPump);
			beginInsert = true;
		}

		private void buttonX6_Click_1(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Add")) return;
			if (!checkPumpsModel()) return;
			if (Station_System.Properties.Settings.Default.AutoPrint) printSelected();
			ResetInvoice();
		}

		private void buttonX8_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Cancel")) return;
			bool saved = BillEntryID != "" && BillEntryID != "0";
			if ((!beginInsert && !saved) || !msg.questionMsg("هل ترغب في الغاء الفاتورة؟"))
			{
				return;
			}
			if (BillEntryID != "" && BillEntryID != "0")
			{
				if (!checkLast("الغاء فاتورة"))
				{
					return;
				}
				string text = Requests.setDataWithTransaction("if (select count(distinct st_entryID) from tblStation_DailySalse)>1\r\nbegin\r\ndelete from tblEntries where id = " + BillEntryID + ";\r\n                    update tblPumps set currentRead = tblStation_DailySalse.currentRead from tblStation_DailySalse where\r\n                       tblStation_DailySalse.pumpID = tblPumps.id and tblStation_DailySalse.st_EntryID = (select top 1 st_EntryID from tblStation_DailySalse order by id desc);\r\n end else\r\n begin\r\n update tblPumps set currentRead = tblPumps.currentRead - tblStation_DailySalse.deff from tblStation_DailySalse where\r\n     tblStation_DailySalse.pumpID = tblPumps.id and tblStation_DailySalse.st_EntryID = (select top 1 st_EntryID from tblStation_DailySalse order by id desc);\r\n delete from tblEntries where id = " + BillEntryID + ";\r\n                    end\r\n  ");
				if (!text.ToLower().Contains("ok"))
				{
					msg.errorMsg(text);
					return;
				}
			}
			ResetInvoice();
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
			if (beginInsert || clickedForEdit)
			{
				try { RefreshDraftAmanatRows(); RefreshCurrentAmanat(); clac(); }
				catch (Exception ex) { msg.errorMsg(ex.Message); }
			}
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
				msg.warningMsg("لم تقم باجراء اي تعديلات لحفظها");
			else if (checkPumpsModel(isEdit: true))
				ResetInvoice();
		}

		private void ResetInvoice()
		{
			InvoiceHistory.CancelRead();
			invoiceHistoryCurrent = invoiceDetailsCurrent = false;
			dataGridViewX1.DataSource = null;
			dtBillRows = dtBillRows.Clone();
			clearAll();
			hideColumns();
			tableLayoutPanel1.Enabled = buttonX6.Enabled = buttonX7.Enabled = buttonX8.Enabled = buttonX9.Enabled = false;
			buttonX1.Enabled = true;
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

		private bool CanLeaveInvoice()
		{
			if (beginInsert && reallyAdd)
				return msg.questionMsg("لم تقم بحفظ الفاتورة الحالية. هل ترغب بمغادرتها قبل الحفظ؟");
			if (clickedForEdit && reallyEdit)
				return msg.questionMsg("لقد أجريت تعديلات على الفاتورة. هل ترغب بمغادرتها قبل الحفظ؟");
			return true;
		}

		private async void OpenSavedInvoice(DataRow invoice)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			if (!long.TryParse(Convert.ToString(invoice["EntryID"], CultureInfo.InvariantCulture), out long entryId) || entryId <= 0)
				return;

			string entry = entryId.ToString(CultureInfo.InvariantCulture);
			if (clickedForEdit && BillEntryID == entry)
			{
				InvoiceHistory.Tabs.SelectedIndex = 0;
				return;
			}
			if (!CanLeaveInvoice()) return;
			if (invoiceDetailsCurrent && !beginInsert && !reallyEdit)
			{
				ShowSavedInvoice(invoice, entry);
				return;
			}
			await InvoiceHistory.ReadDetailsAsync(InvoiceReadingsSql, Array.Empty<SqlParameter>(), rows =>
			{
				if (ApplyBillRows(rows)) ShowSavedInvoice(invoice, entry);
			});
		}

		private void ShowSavedInvoice(DataRow invoice, string entry)
		{
			ApplySavedInvoice(invoice, entry);
			InvoiceHistory.Tabs.SelectedIndex = 0;
		}

		private void ApplySavedInvoice(DataRow invoice, string entry)
		{
			pumpIsCleck = false;
			clickedForEdit = beginInsert = reallyAdd = reallyEdit = false;
			currentPumpAmanat = 0;
			processID = st_EntryID = lastPumpID = lastMaterialID = "0";
			rowIndex = -1;
			cmbPump.SelectedIndex = cmbMaterial.SelectedIndex = -1;
			cmbPump.Text = cmbMaterial.Text = "";
			cmbWorker.SelectedIndex = -1;
			cmbWorker.Text = "";
			txtPerRead.Clear();
			txtCurrentRead.Clear();
			txtDeff.Clear();
			txtPrice.Clear();
			txtTotalAmount.Clear();
			BillEntryID = entry;
			txtBillNumber.Text = Convert.ToString(invoice["رقم الفاتورة"], CultureInfo.InvariantCulture);
			dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "st_EntryID=" + txtBillNumber.Text);
			hideColumns();
			txtAllAmount.Text = dataTypes.getDouble(invoice["قيمة الفاتورة"].ToString()).ToString();
			txtPayAmount.Text = dataTypes.getDouble(invoice["المدفوع"].ToString()).ToString();
			txtPushType.Text = invoice["طريقة الدفع"].ToString();
			cmbCurrencies.Text = invoice["العملة"].ToString();
			SelectSavedAccount(txtAccount, invoice["pushAccountID"], Convert.ToString(invoice["الحساب"]));
			SelectSavedAccount(cmbPaidAccount, invoice["deffAccountID"], Convert.ToString(invoice["deffAccount"]));
			txtNote.Text = invoice["ملاحظات"].ToString();
			dtp.Value = getDateVaule(invoice["التاريخ"]);
			loadedTransactionDate = dtp.Value;
			if (cmbTime.DataSource != null && !invoice.IsNull("shiftID")) cmbTime.SelectedValue = invoice["shiftID"];
			calcAmount();
			btnPumpEdit.Enabled = btnPumpDelete.Enabled = buttonX6.Enabled = false;
			tableLayoutPanel1.Enabled = buttonX1.Enabled = buttonX7.Enabled = buttonX8.Enabled = buttonX9.Enabled = true;
			clickedForEdit = true;
		}

		private static void SelectSavedAccount(ComboBox editor, object accountId, string accountName)
		{
			editor.SelectedValue = accountId;
			if (editor.SelectedIndex < 0) editor.Text = accountName;
		}

		private static string SelectedPrintAccountId(ComboBox editor) =>
			editor.SelectedIndex >= 0 && editor.GetItemText(editor.SelectedItem) == editor.Text
				? Convert.ToString(editor.SelectedValue, CultureInfo.InvariantCulture) : string.Empty;

		private void InitializeInvoiceHistory()
		{
			var refresh = new ButtonX { Name = "btnRefreshInvoices", Text = "تحديث", AccessibleRole = AccessibleRole.PushButton };
			InvoiceHistory = new InvoiceHistoryView("singlePumpInvoice", dataGridViewX1, cmbShow, dtp_show, refresh);
			InvoiceHistory.AddColumn("رقم الفاتورة", "رقم الفاتورة", 90);
			InvoiceHistory.AddColumn("التاريخ", "التاريخ", 105, "dd/MM/yyyy");
			InvoiceHistory.AddColumn("قيمة الفاتورة", "قيمة الفاتورة", 105);
			InvoiceHistory.AddColumn("المدفوع", "المدفوع", 90);
			InvoiceHistory.AddColumn("المتبقي", "المتبقي", 90);
			InvoiceHistory.AddColumn("العملة", "العملة", 75);
			InvoiceHistory.AddColumn("طريقة الدفع", "طريقة الدفع", 105);
			InvoiceHistory.AddColumn("الحساب", "الحساب", 155);
			InvoiceHistory.AddColumn("ملاحظات", "ملاحظات", 170);
			InvoiceHistory.AddColumn("المستخدم", "المستخدم", 110);
			InvoiceHistory.AddColumn("وقت الادخال", "وقت الإدخال", 140);
			Controls.AddRange(new Control[] { InvoiceHistory, InvoiceHistory.TabHost });
			refresh.Click += async (sender, args) => await LoadInvoiceHistoryAsync();
			InvoiceHistory.InvoiceSelected += OpenSavedInvoice;
			InvoiceHistory.Tabs.SelectionChanged += async (sender, args) =>
			{
				if (args.Source == InvoiceHistory.Tabs && historyFiltersReady &&
					InvoiceHistory.Tabs.SelectedIndex == 1 && !invoiceHistoryCurrent) await LoadInvoiceHistoryAsync();
			};
		}

		private void cmbPump_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyData == Keys.Return)
			{
				pumpChanged();
			}
		}

		private void dtp_show_ValueChanged(object sender, EventArgs e) => UpdateInvoiceHistoryFilter();

		private async void UpdateInvoiceHistoryFilter()
		{
			invoiceHistoryCurrent = false;
			if (!historyFiltersReady) return;
			dataGridViewX1.DataSource = null;
			if (InvoiceHistory.Tabs.SelectedIndex == 1) await LoadInvoiceHistoryAsync();
		}

		private void buttonX7_Click_1(object sender, EventArgs e)
		{
			printSelected();
		}

		private void printSelected()
		{
			if (!dataAcess.BranchPermissions.Check(this, "Print")) return;
			if (dgvPumps.Rows.Count > 1)
			{
				double num = 0.0;
				double num2 = 0.0;
				string accountName = txtAccount.Text;
				string accountId = SelectedPrintAccountId(txtAccount);
				string differenceAccountName = cmbPaidAccount.Text;
				string differenceAccountId = SelectedPrintAccountId(cmbPaidAccount);
				DataTable data = Requests.getData("select distinct materialID from tblStation_DailySalse where st_EntryID=" + dgvPumps.Rows[0].Cells["st_EntryID"].Value.ToString());
				List<printModel> list = new List<printModel>();
				for (int i = 0; i < dgvPumps.Rows.Count - 1; i++)
				{
					DataGridViewRow dataGridViewRow = dgvPumps.Rows[i];
					num += dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[5]));
					num2 += dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[7]));
					printModel item = new printModel
					{
						param0 = cmbCurrencies.Text,
						param1 = getDgvRowValue(dataGridViewRow.Cells[1]),
						param2 = getDgvRowValue(dataGridViewRow.Cells[2]),
						param3 = dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[3]))),
						param4 = dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[4]))),
						param5 = dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[5]))),
						param6 = getDgvRowValue(dataGridViewRow.Cells[6]),
						param7 = getDgvRowValue(dataGridViewRow.Cells[7]),
						param8 = getDgvRowValue(dataGridViewRow.Cells[8]),
						param10 = clsSettings.userName,
						param11 = BusinessDate.DisplayTimestamp(DateTime.Now),
						param12 = txtNote.Text,
						param13 = differenceAccountName,
						param14 = accountName,
						param15 = dataTypes.FormatNumber(dataTypes.getDouble(txtPaidAmount.Text)),
						param16 = dataTypes.FormatNumber(dataTypes.getDouble(txtPayAmount.Text)),
						param18 = dataTypes.FormatNumber(dataTypes.getDouble(txtAllAmount.Text)),
						param19 = BusinessDate.Display(dtp.Value),
						param20 = txtBillNumber.Text
					};
					list.Add(item);
				}
				for (int j = 0; j < data.Rows.Count; j++)
				{
				}
				if (num != 0.0)
				{
					list.Add(new printModel
					{
						param5 = dataTypes.FormatNumber(num),
						param7 = dataTypes.FormatNumber(num2),
						param1 = "الاجمالي"
					});
				}
				var preview = new frmShowReport("");
				var report = preview.reportViewer1.LocalReport;
				report.DataSources.Clear();
				report.DataSources.Add(new ReportDataSource("DataSet1", list));
				report.ReportEmbeddedResource = "Station_System.PL.stationSystem.reports.rpt_saleBill.rdlc";
				if (!string.IsNullOrEmpty(differenceAccountId))
					DisplayNumbers.SetPrintAccountText(report, "param13", () => AccountDirectoryUpdates.CurrentName(differenceAccountId, differenceAccountName));
				if (!string.IsNullOrEmpty(accountId))
					DisplayNumbers.SetPrintAccountText(report, "param14", () => AccountDirectoryUpdates.CurrentName(accountId, accountName));
				report.Refresh();
				preview.Show();
			}
		}

		private void frmDailySalse2_Load_1(object sender, EventArgs e)
		{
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
			else
			{
				dgvPumps.DataSource = myData.cloneDataTable(dtBillRows, "st_EntryID=" + txtBillNumber.Text);
				hideColumns();
			}
		}

		private void buttonX2_Click_1(object sender, EventArgs e)
		{
		}

		private void cmbShow_SelectedValueChanged(object sender, EventArgs e)
		{
			dtp_show.Enabled = cmbShow.SelectedIndex == 0;
			UpdateInvoiceHistoryFilter();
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

		private void calcAmount()
		{
			payAmount = 0.0;
			allTotalAmount = 0.0;
			allTotalAmount = dataTypes.getDouble(txtAllAmount.Text.Trim());
			payAmount = dataTypes.getDouble(txtPayAmount.Text.Trim());
			txtPaidAmount.Text = dataTypes.FormatNumber(allTotalAmount - payAmount);
			cmbPaidAccount.Enabled = txtPaidAmount.Text.Trim() != "0" && txtPaidAmount.Text.Trim() != "";
		}

		private void clac()
		{
			try
			{
				perRead = (CurrentRead = (deff = (totalAmount = 0.0)));
				price = dataTypes.getDouble(txtPrice.Text.Trim());
				perRead = dataTypes.getDouble(txtPerRead.Text.Trim());
				CurrentRead = dataTypes.getDouble(txtCurrentRead.Text.Trim());
				deff = CurrentRead - perRead - currentPumpAmanat;
				txtDeff.Text = dataTypes.FormatNumber(deff);
				totalAmount = deff * price;
				txtTotalAmount.Text = dataTypes.FormatNumber(totalAmount);
			}
			catch
			{
			}
		}

		private void txtCurrentRead_TextChanged(object sender, EventArgs e)
		{
			clac();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frmDailySalse2));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.dgvPumps = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.dataGridViewX1 = new RecordLedger("dataGridViewX1", this);
			this.buttonX9 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX6 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX7 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX8 = new DevComponents.DotNetBar.ButtonX();
			this.label20 = new System.Windows.Forms.Label();
			this.txtNote = new System.Windows.Forms.TextBox();
			this.cmbPaidAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label14 = new System.Windows.Forms.Label();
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
			this.cmbWorker = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label9 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.txtTotalAmount = new System.Windows.Forms.TextBox();
			this.txtPrice = new System.Windows.Forms.TextBox();
			this.txtDeff = new System.Windows.Forms.TextBox();
			this.txtCurrentRead = new System.Windows.Forms.TextBox();
			this.cmbPump = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label8 = new System.Windows.Forms.Label();
			this.cmbMaterial = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label7 = new System.Windows.Forms.Label();
			this.btnPumpRef = new DevComponents.DotNetBar.ButtonX();
			this.txtPerRead = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.btnAddPump = new DevComponents.DotNetBar.ButtonX();
			this.btnPumpEdit = new DevComponents.DotNetBar.ButtonX();
			this.btnPumpDelete = new DevComponents.DotNetBar.ButtonX();
			this.cmbShow = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.comboItem3 = new DevComponents.Editors.ComboItem();
			this.comboItem4 = new DevComponents.Editors.ComboItem();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.dtp_show = new System.Windows.Forms.DateTimePicker();
			this.buttonX2 = new DevComponents.DotNetBar.ButtonX();
			this.txtAllAmount = new System.Windows.Forms.TextBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.cmbTime = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridViewX1).BeginInit();
			this.panelEx2.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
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
			this.tableLayoutPanel2.SetColumnSpan(this.dgvPumps, 2);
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
			this.dgvPumps.Location = new System.Drawing.Point(3, 355);
			this.dgvPumps.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvPumps.Name = "dgvPumps";
			this.dgvPumps.Size = new System.Drawing.Size(1168, 161);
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
			this.buttonX9.Location = new System.Drawing.Point(358, 131);
			this.buttonX9.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX9.Name = "buttonX9";
			this.buttonX9.Size = new System.Drawing.Size(119, 34);
			this.buttonX9.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX9.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX9.TabIndex = 18;
			this.buttonX9.Text = "تعديل";
			this.buttonX9.Click += new System.EventHandler(buttonX9_Click);
			this.buttonX6.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX6.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX6.Enabled = false;
			this.buttonX6.Image = (System.Drawing.Image)resources.GetObject("buttonX6.Image");
			this.buttonX6.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX6.ImageTextSpacing = 5;
			this.buttonX6.Location = new System.Drawing.Point(479, 131);
			this.buttonX6.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX6.Name = "buttonX6";
			this.buttonX6.Size = new System.Drawing.Size(108, 34);
			this.buttonX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX6.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX6.TabIndex = 17;
			this.buttonX6.Text = "حفظ الفاتورة";
			this.buttonX6.Click += new System.EventHandler(buttonX6_Click_1);
			this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX1.Dock = System.Windows.Forms.DockStyle.Right;
			this.buttonX1.Image = (System.Drawing.Image)resources.GetObject("buttonX1.Image");
			this.buttonX1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX1.ImageTextSpacing = 5;
			this.buttonX1.Location = new System.Drawing.Point(1074, 0);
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
			this.buttonX7.Location = new System.Drawing.Point(235, 131);
			this.buttonX7.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX7.Name = "buttonX7";
			this.buttonX7.Size = new System.Drawing.Size(121, 34);
			this.buttonX7.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX7.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX7.TabIndex = 19;
			this.buttonX7.Text = "طباعة الفاتورة";
			this.buttonX7.Click += new System.EventHandler(buttonX7_Click_1);
			this.buttonX8.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX8.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX8.Enabled = false;
			this.buttonX8.Image = (System.Drawing.Image)resources.GetObject("buttonX8.Image");
			this.buttonX8.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX8.ImageTextSpacing = 5;
			this.buttonX8.Location = new System.Drawing.Point(1, 131);
			this.buttonX8.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX8.Name = "buttonX8";
			this.buttonX8.Size = new System.Drawing.Size(232, 34);
			this.buttonX8.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX8.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX8.TabIndex = 20;
			this.buttonX8.Text = "الغاء الفاتورة";
			this.buttonX8.Click += new System.EventHandler(buttonX8_Click);
			this.label20.AutoSize = true;
			this.label20.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label20.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new System.Drawing.Point(591, 103);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(106, 25);
			this.label20.TabIndex = 17;
			this.label20.Text = "ملاحظات الفاتورة";
			this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtNote, 2);
			this.txtNote.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtNote.Location = new System.Drawing.Point(360, 103);
			this.txtNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtNote.Name = "txtNote";
			this.txtNote.Size = new System.Drawing.Size(225, 23);
			this.txtNote.TabIndex = 13;
			this.txtNote.TextChanged += new System.EventHandler(txtNote_TextChanged);
			this.cmbPaidAccount.DisplayMember = "Text";
			this.cmbPaidAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbPaidAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbPaidAccount.Enabled = false;
			this.cmbPaidAccount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbPaidAccount.FormattingEnabled = true;
			this.cmbPaidAccount.ItemHeight = 18;
			this.cmbPaidAccount.Location = new System.Drawing.Point(3, 103);
			this.cmbPaidAccount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbPaidAccount.Name = "cmbPaidAccount";
			this.cmbPaidAccount.Size = new System.Drawing.Size(228, 24);
			this.cmbPaidAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbPaidAccount.TabIndex = 14;
			this.cmbPaidAccount.SelectedIndexChanged += new System.EventHandler(cmbPaidAccount_SelectedIndexChanged);
			this.label14.AutoSize = true;
			this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label14.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new System.Drawing.Point(237, 107);
			this.label14.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(117, 21);
			this.label14.TabIndex = 17;
			this.label14.Text = "حساب العجز";
			this.label14.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtAccount.DisplayMember = "Text";
			this.txtAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.txtAccount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txtAccount.FormattingEnabled = true;
			this.txtAccount.ItemHeight = 18;
			this.txtAccount.Location = new System.Drawing.Point(3, 78);
			this.txtAccount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtAccount.Name = "txtAccount";
			this.txtAccount.Size = new System.Drawing.Size(228, 24);
			this.txtAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.txtAccount.TabIndex = 12;
			this.txtAccount.SelectedIndexChanged += new System.EventHandler(txtAccount_SelectedIndexChanged);
			this.lblAccount.AutoSize = true;
			this.lblAccount.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblAccount.Location = new System.Drawing.Point(237, 78);
			this.lblAccount.Name = "lblAccount";
			this.lblAccount.Size = new System.Drawing.Size(117, 25);
			this.lblAccount.TabIndex = 17;
			this.lblAccount.Text = "حساب الصندوق";
			this.lblAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new System.Drawing.Point(591, 78);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(106, 25);
			this.label12.TabIndex = 17;
			this.label12.Text = "نوع الدفع";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtPushType, 2);
			this.txtPushType.DisplayMember = "Text";
			this.txtPushType.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPushType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.txtPushType.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txtPushType.FormattingEnabled = true;
			this.txtPushType.ItemHeight = 18;
			this.txtPushType.Location = new System.Drawing.Point(360, 78);
			this.txtPushType.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPushType.Name = "txtPushType";
			this.txtPushType.Size = new System.Drawing.Size(225, 24);
			this.txtPushType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.txtPushType.TabIndex = 11;
			this.txtPushType.SelectedIndexChanged += new System.EventHandler(txtPushType_SelectedIndexChanged);
			this.label19.AutoSize = true;
			this.label19.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label19.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new System.Drawing.Point(237, 54);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(117, 24);
			this.label19.TabIndex = 17;
			this.label19.Text = "المبلغ الفارق";
			this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtPaidAmount.BackColor = System.Drawing.Color.White;
			this.txtPaidAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPaidAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPaidAmount.Location = new System.Drawing.Point(3, 54);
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
			this.label10.Location = new System.Drawing.Point(591, 54);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(106, 24);
			this.label10.TabIndex = 17;
			this.label10.Text = "المبلغ المدفوع";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtPayAmount, 2);
			this.txtPayAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPayAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPayAmount.Location = new System.Drawing.Point(360, 54);
			this.txtPayAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPayAmount.Name = "txtPayAmount";
			this.txtPayAmount.Size = new System.Drawing.Size(225, 23);
			this.txtPayAmount.TabIndex = 10;
			this.txtPayAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtPayAmount.TextChanged += new System.EventHandler(txtPayAmount_TextChanged);
			this.txtPayAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label13.AutoSize = true;
			this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label13.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new System.Drawing.Point(237, 29);
			this.label13.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(117, 25);
			this.label13.TabIndex = 17;
			this.label13.Text = "العملة";
			this.label13.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.cmbCurrencies.DisplayMember = "Text";
			this.cmbCurrencies.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbCurrencies.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbCurrencies.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbCurrencies.FormattingEnabled = true;
			this.cmbCurrencies.ItemHeight = 18;
			this.cmbCurrencies.Location = new System.Drawing.Point(3, 25);
			this.cmbCurrencies.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbCurrencies.Name = "cmbCurrencies";
			this.cmbCurrencies.Size = new System.Drawing.Size(228, 24);
			this.cmbCurrencies.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbCurrencies.TabIndex = 15;
			this.cmbCurrencies.SelectedIndexChanged += new System.EventHandler(cmbCurrencies_SelectedIndexChanged);
			this.label18.AutoSize = true;
			this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label18.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new System.Drawing.Point(591, 25);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(106, 29);
			this.label18.TabIndex = 17;
			this.label18.Text = "اجمالي قيمة الفاتورة";
			this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label17.AutoSize = true;
			this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label17.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new System.Drawing.Point(237, 0);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(117, 25);
			this.label17.TabIndex = 17;
			this.label17.Text = "تاريخ الفاتورة";
			this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.dtp.CustomFormat = "dd/MM/yyyy";
			this.dtp.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp.Location = new System.Drawing.Point(3, 0);
			this.dtp.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.dtp.Name = "dtp";
			this.dtp.RightToLeftLayout = true;
			this.dtp.Size = new System.Drawing.Size(228, 23);
			this.dtp.TabIndex = 16;
			this.txtBillNumber.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtBillNumber.Enabled = false;
			this.txtBillNumber.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtBillNumber.Location = new System.Drawing.Point(481, 0);
			this.txtBillNumber.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtBillNumber.Name = "txtBillNumber";
			this.txtBillNumber.Size = new System.Drawing.Size(104, 23);
			this.txtBillNumber.TabIndex = 1;
			this.txtBillNumber.TabStop = false;
			this.txtBillNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtBillNumber.TextChanged += new System.EventHandler(txtBillNumber_TextChanged);
			this.txtBillNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label16.AutoSize = true;
			this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label16.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new System.Drawing.Point(591, 0);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(106, 25);
			this.label16.TabIndex = 17;
			this.label16.Text = "رقم الفاتورة";
			this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.buttonX5.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX5.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX5.Image = (System.Drawing.Image)resources.GetObject("buttonX5.Image");
			this.buttonX5.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX5.ImageTextSpacing = 5;
			this.buttonX5.Location = new System.Drawing.Point(1, 281);
			this.buttonX5.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX5.Name = "buttonX5";
			this.buttonX5.Size = new System.Drawing.Size(232, 34);
			this.buttonX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX5.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX5.TabIndex = 9;
			this.buttonX5.Text = "بحــــــــث";
			this.buttonX5.Click += new System.EventHandler(buttonX5_Click);
			this.cmbWorker.DisplayMember = "Text";
			this.cmbWorker.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbWorker.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbWorker.Enabled = false;
			this.cmbWorker.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbWorker.FormattingEnabled = true;
			this.cmbWorker.ItemHeight = 18;
			this.cmbWorker.Location = new System.Drawing.Point(3, 205);
			this.cmbWorker.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbWorker.Name = "cmbWorker";
			this.cmbWorker.Size = new System.Drawing.Size(228, 24);
			this.cmbWorker.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbWorker.TabIndex = 1;
			this.cmbWorker.TabStop = false;
			this.cmbWorker.SelectedIndexChanged += new System.EventHandler(cmbWorker_SelectedIndexChanged);
			this.label9.AutoSize = true;
			this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label9.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new System.Drawing.Point(591, 254);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(106, 24);
			this.label9.TabIndex = 17;
			this.label9.Text = "فارق القراءة";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new System.Drawing.Point(591, 230);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(106, 24);
			this.label3.TabIndex = 17;
			this.label3.Text = "القراءة الحالية";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new System.Drawing.Point(237, 254);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(117, 24);
			this.label2.TabIndex = 17;
			this.label2.Text = "القيمة";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new System.Drawing.Point(237, 230);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(117, 24);
			this.label1.TabIndex = 17;
			this.label1.Text = "سعر اللتر";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtTotalAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtTotalAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtTotalAmount.Location = new System.Drawing.Point(3, 254);
			this.txtTotalAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtTotalAmount.Name = "txtTotalAmount";
			this.txtTotalAmount.ReadOnly = true;
			this.txtTotalAmount.Size = new System.Drawing.Size(228, 23);
			this.txtTotalAmount.TabIndex = 2;
			this.txtTotalAmount.TabStop = false;
			this.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtTotalAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.txtPrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPrice.Location = new System.Drawing.Point(3, 230);
			this.txtPrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPrice.Name = "txtPrice";
			this.txtPrice.Size = new System.Drawing.Size(228, 23);
			this.txtPrice.TabIndex = 3;
			this.txtPrice.TabStop = false;
			this.txtPrice.Text = "0";
			this.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtPrice.TextChanged += new System.EventHandler(txtCurrentRead_TextChanged);
			this.txtPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.tableLayoutPanel1.SetColumnSpan(this.txtDeff, 2);
			this.txtDeff.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtDeff.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtDeff.Location = new System.Drawing.Point(360, 254);
			this.txtDeff.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtDeff.Name = "txtDeff";
			this.txtDeff.ReadOnly = true;
			this.txtDeff.Size = new System.Drawing.Size(225, 23);
			this.txtDeff.TabIndex = 2;
			this.txtDeff.TabStop = false;
			this.txtDeff.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtDeff.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.tableLayoutPanel1.SetColumnSpan(this.txtCurrentRead, 2);
			this.txtCurrentRead.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtCurrentRead.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtCurrentRead.Location = new System.Drawing.Point(360, 230);
			this.txtCurrentRead.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtCurrentRead.Name = "txtCurrentRead";
			this.txtCurrentRead.Size = new System.Drawing.Size(225, 23);
			this.txtCurrentRead.TabIndex = 2;
			this.txtCurrentRead.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtCurrentRead.TextChanged += new System.EventHandler(txtCurrentRead_TextChanged);
			this.txtCurrentRead.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.cmbPump.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbPump.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbPump, 2);
			this.cmbPump.DisplayMember = "Text";
			this.cmbPump.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbPump.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbPump.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbPump.FocusHighlightEnabled = true;
			this.cmbPump.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbPump.FormattingEnabled = true;
			this.cmbPump.ItemHeight = 18;
			this.cmbPump.Location = new System.Drawing.Point(360, 180);
			this.cmbPump.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbPump.Name = "cmbPump";
			this.cmbPump.Size = new System.Drawing.Size(225, 24);
			this.cmbPump.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbPump.TabIndex = 0;
			this.cmbPump.SelectedIndexChanged += new System.EventHandler(cmbPump_SelectedIndexChanged);
			this.cmbPump.SelectedValueChanged += new System.EventHandler(cmbPump_SelectedValueChanged);
			this.cmbPump.KeyDown += new System.Windows.Forms.KeyEventHandler(cmbPump_KeyDown);
			this.cmbPump.Leave += new System.EventHandler(cmbPump_Leave);
			this.label8.AutoSize = true;
			this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new System.Drawing.Point(237, 205);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(117, 25);
			this.label8.TabIndex = 17;
			this.label8.Text = "العامل";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbMaterial.DisplayMember = "Text";
			this.cmbMaterial.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbMaterial.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbMaterial.Enabled = false;
			this.cmbMaterial.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbMaterial.FormattingEnabled = true;
			this.cmbMaterial.ItemHeight = 18;
			this.cmbMaterial.Location = new System.Drawing.Point(3, 180);
			this.cmbMaterial.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbMaterial.Name = "cmbMaterial";
			this.cmbMaterial.Size = new System.Drawing.Size(228, 24);
			this.cmbMaterial.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMaterial.TabIndex = 1;
			this.cmbMaterial.SelectedValueChanged += new System.EventHandler(cmbMaterial_SelectedValueChanged);
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new System.Drawing.Point(237, 176);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(117, 29);
			this.label7.TabIndex = 17;
			this.label7.Text = "المادة";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnPumpRef.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpRef.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpRef.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpRef.Image = (System.Drawing.Image)resources.GetObject("btnPumpRef.Image");
			this.btnPumpRef.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpRef.ImageTextSpacing = 5;
			this.btnPumpRef.Location = new System.Drawing.Point(235, 281);
			this.btnPumpRef.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpRef.Name = "btnPumpRef";
			this.btnPumpRef.Size = new System.Drawing.Size(121, 34);
			this.btnPumpRef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpRef.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpRef.TabIndex = 7;
			this.btnPumpRef.Text = "تحديث";
			this.btnPumpRef.Click += new System.EventHandler(btnPumpRef_Click);
			this.tableLayoutPanel1.SetColumnSpan(this.txtPerRead, 2);
			this.txtPerRead.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPerRead.Enabled = false;
			this.txtPerRead.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPerRead.Location = new System.Drawing.Point(360, 205);
			this.txtPerRead.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPerRead.Name = "txtPerRead";
			this.txtPerRead.Size = new System.Drawing.Size(225, 23);
			this.txtPerRead.TabIndex = 1;
			this.txtPerRead.TabStop = false;
			this.txtPerRead.Text = "0";
			this.txtPerRead.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtPerRead.TextChanged += new System.EventHandler(txtCurrentRead_TextChanged);
			this.txtPerRead.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new System.Drawing.Point(591, 205);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(106, 25);
			this.label5.TabIndex = 17;
			this.label5.Text = "القراءة السابقة";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new System.Drawing.Point(591, 176);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(106, 29);
			this.label4.TabIndex = 17;
			this.label4.Text = "اسم المضخة";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnAddPump.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnAddPump.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnAddPump.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnAddPump.Image = (System.Drawing.Image)resources.GetObject("btnAddPump.Image");
			this.btnAddPump.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnAddPump.ImageTextSpacing = 5;
			this.btnAddPump.Location = new System.Drawing.Point(589, 281);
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
			this.btnPumpEdit.Enabled = false;
			this.btnPumpEdit.Image = (System.Drawing.Image)resources.GetObject("btnPumpEdit.Image");
			this.btnPumpEdit.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpEdit.ImageTextSpacing = 5;
			this.btnPumpEdit.Location = new System.Drawing.Point(358, 281);
			this.btnPumpEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpEdit.Name = "btnPumpEdit";
			this.btnPumpEdit.Size = new System.Drawing.Size(119, 33);
			this.btnPumpEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpEdit.TabIndex = 6;
			this.btnPumpEdit.Text = "تعديل";
			this.btnPumpEdit.Click += new System.EventHandler(btnPumpEdit_Click);
			this.btnPumpDelete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpDelete.Enabled = false;
			this.btnPumpDelete.Image = (System.Drawing.Image)resources.GetObject("btnPumpDelete.Image");
			this.btnPumpDelete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpDelete.ImageTextSpacing = 5;
			this.btnPumpDelete.Location = new System.Drawing.Point(479, 281);
			this.btnPumpDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpDelete.Name = "btnPumpDelete";
			this.btnPumpDelete.Size = new System.Drawing.Size(108, 33);
			this.btnPumpDelete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpDelete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpDelete.TabIndex = 5;
			this.btnPumpDelete.Text = "حذف";
			this.btnPumpDelete.Click += new System.EventHandler(btnPumpDelete_Click);
			this.cmbShow.DisplayMember = "Text";
			this.cmbShow.Dock = System.Windows.Forms.DockStyle.Left;
			this.cmbShow.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbShow.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbShow.FormattingEnabled = true;
			this.cmbShow.ItemHeight = 18;
			this.cmbShow.Items.AddRange(new object[2] { this.comboItem3, this.comboItem4 });
			this.cmbShow.Location = new System.Drawing.Point(182, 0);
			this.cmbShow.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbShow.Name = "cmbShow";
			this.cmbShow.Size = new System.Drawing.Size(119, 24);
			this.cmbShow.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShow.TabIndex = 1;
			this.cmbShow.TabStop = false;
			this.cmbShow.ValueMember = "Value";
			this.cmbShow.SelectedValueChanged += new System.EventHandler(cmbShow_SelectedValueChanged);
			this.comboItem3.Text = "عرض حسب تاريخ";
			this.comboItem3.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem3.TextLineAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem3.Value = "عرض حسب تاريخ";
			this.comboItem4.Text = "عرض كافة السجلات";
			this.comboItem4.TextAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem4.TextLineAlignment = System.Drawing.StringAlignment.Far;
			this.comboItem4.Value = "عرض كافة السجلات";
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel2.SetColumnSpan(this.panelEx2, 2);
			this.panelEx2.Controls.Add(this.buttonX1);
			this.panelEx2.Controls.Add(this.buttonX2);
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx2.Location = new System.Drawing.Point(0, 0);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
			this.panelEx2.Size = new System.Drawing.Size(1174, 31);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 90;
			this.panelEx2.TabIndex = 1031;
			this.panelEx2.Text = "فاتورة بيع لمضخة واحدة";
			this.panelEx2.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseDown);
			this.panelEx2.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseMove);
			this.panelEx2.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseUp);
			this.dtp_show.CustomFormat = "dd/MM/yyyy";
			this.dtp_show.Dock = System.Windows.Forms.DockStyle.Left;
			this.dtp_show.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp_show.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp_show.Location = new System.Drawing.Point(85, 0);
			this.dtp_show.Name = "dtp_show";
			this.dtp_show.RightToLeftLayout = true;
			this.dtp_show.Size = new System.Drawing.Size(97, 23);
			this.dtp_show.TabIndex = 1032;
			this.dtp_show.TabStop = false;
			this.dtp_show.ValueChanged += new System.EventHandler(dtp_show_ValueChanged);
			this.buttonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX2.Dock = System.Windows.Forms.DockStyle.Left;
			this.buttonX2.Image = (System.Drawing.Image)resources.GetObject("buttonX2.Image");
			this.buttonX2.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX2.ImageTextSpacing = 5;
			this.buttonX2.Location = new System.Drawing.Point(0, 0);
			this.buttonX2.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.buttonX2.Name = "buttonX2";
			this.buttonX2.Size = new System.Drawing.Size(85, 31);
			this.buttonX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX2.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX2.TabIndex = 8;
			this.buttonX2.Text = "خــــروج";
			this.buttonX2.Click += new System.EventHandler(buttonX4_Click_1);
			this.txtAllAmount.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.SetColumnSpan(this.txtAllAmount, 2);
			this.txtAllAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAllAmount.Enabled = false;
			this.txtAllAmount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.txtAllAmount.Location = new System.Drawing.Point(360, 28);
			this.txtAllAmount.Name = "txtAllAmount";
			this.txtAllAmount.ReadOnly = true;
			this.txtAllAmount.Size = new System.Drawing.Size(225, 23);
			this.txtAllAmount.TabIndex = 0;
			this.txtAllAmount.Text = "0";
			this.txtAllAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtAllAmount.TextChanged += new System.EventHandler(txtPayAmount_TextChanged);
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel1.ColumnCount = 5;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.Controls.Add(this.txtAllAmount, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpDelete, 1, 11);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpEdit, 2, 11);
			this.tableLayoutPanel1.Controls.Add(this.btnAddPump, 0, 11);
			this.tableLayoutPanel1.Controls.Add(this.label4, 0, 7);
			this.tableLayoutPanel1.Controls.Add(this.label5, 0, 8);
			this.tableLayoutPanel1.Controls.Add(this.txtPerRead, 1, 8);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpRef, 3, 11);
			this.tableLayoutPanel1.Controls.Add(this.label7, 3, 7);
			this.tableLayoutPanel1.Controls.Add(this.cmbMaterial, 4, 7);
			this.tableLayoutPanel1.Controls.Add(this.label8, 3, 8);
			this.tableLayoutPanel1.Controls.Add(this.cmbPump, 1, 7);
			this.tableLayoutPanel1.Controls.Add(this.txtCurrentRead, 1, 9);
			this.tableLayoutPanel1.Controls.Add(this.txtDeff, 1, 10);
			this.tableLayoutPanel1.Controls.Add(this.txtPrice, 4, 9);
			this.tableLayoutPanel1.Controls.Add(this.txtTotalAmount, 4, 10);
			this.tableLayoutPanel1.Controls.Add(this.label1, 3, 9);
			this.tableLayoutPanel1.Controls.Add(this.label2, 3, 10);
			this.tableLayoutPanel1.Controls.Add(this.label3, 0, 9);
			this.tableLayoutPanel1.Controls.Add(this.label9, 0, 10);
			this.tableLayoutPanel1.Controls.Add(this.cmbWorker, 4, 8);
			this.tableLayoutPanel1.Controls.Add(this.buttonX5, 4, 11);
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
			this.tableLayoutPanel1.Controls.Add(this.label14, 3, 4);
			this.tableLayoutPanel1.Controls.Add(this.cmbPaidAccount, 4, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtNote, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.label20, 0, 4);
			this.tableLayoutPanel1.Controls.Add(this.buttonX8, 4, 5);
			this.tableLayoutPanel1.Controls.Add(this.buttonX7, 3, 5);
			this.tableLayoutPanel1.Controls.Add(this.buttonX6, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.buttonX9, 2, 5);
			this.tableLayoutPanel1.Controls.Add(this.cmbTime, 2, 0);
			this.tableLayoutPanel1.Enabled = false;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(471, 34);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 12;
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
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(700, 318);
			this.tableLayoutPanel1.TabIndex = 1;
			this.cmbTime.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbTime.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbTime.DisplayMember = "Text";
			this.cmbTime.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbTime.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbTime.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbTime.FocusHighlightEnabled = true;
			this.cmbTime.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbTime.FormattingEnabled = true;
			this.cmbTime.ItemHeight = 18;
			this.cmbTime.Location = new System.Drawing.Point(360, 0);
			this.cmbTime.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbTime.Name = "cmbTime";
			this.cmbTime.Size = new System.Drawing.Size(115, 24);
			this.cmbTime.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbTime.TabIndex = 0;
			this.tableLayoutPanel2.ColumnCount = 2;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel1, 0, 1);
			this.tableLayoutPanel2.Controls.Add(this.dgvPumps, 0, 2);
			this.tableLayoutPanel2.Controls.Add(this.panelEx2, 0, 0);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 3;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(1174, 519);
			this.tableLayoutPanel2.TabIndex = 16;
			base.AcceptButton = this.btnAddPump;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1174, 519);
			base.Controls.Add(this.tableLayoutPanel2);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmDailySalse2";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "فاتورة بيع لمضخة واحدة";
			base.Load += new System.EventHandler(frmDailySalse2_Load_1);
			base.Shown += new System.EventHandler(frmDailySalse2_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridViewX1).EndInit();
			this.panelEx2.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			this.tableLayoutPanel2.ResumeLayout(false);
			InitializeInvoiceHistory();
			base.ResumeLayout(false);
		}
	}
}
