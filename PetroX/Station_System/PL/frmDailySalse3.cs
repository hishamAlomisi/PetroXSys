using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using static Station_System.PL.QuickSalesView;
using Wpf = System.Windows.Controls;
using dataAcess.Presentation;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using Station_System.PL.stationSystem;
using Station_System.Properties;
using dataAcess;
using dataAcess.Reports;
using dataAcess.forms;

namespace Station_System.PL
{
	public class frmDailySalse3 : dataAcess.BaseForm, IRecordPageHost
	{
		private System.DateTime? loadedTransactionDate;

		public override bool OpenStatementDocument(dataAcess.Presentation.StatementDocument document)
		{
			string entry = document.EntryId.ToString(CultureInfo.InvariantCulture);
			if (BillEntryID == entry && clickedForEdit) { view.Tabs.SelectedIndex = 0; return true; }
			if ((beginInsert && reallyAdd || clickedForEdit && reallyEdit) &&
				!msg.questionMsg("هناك تغييرات على الفاتورة الحالية. هل ترغب بمغادرتها قبل الحفظ؟")) return false;
			restoringFilter = true;
			try
			{
				reallyAdd = reallyEdit = false;
				if (document.Date.HasValue) view.Filter.Date.Value = document.Date.Value;
				else view.Filter.Mode.SelectedIndex = 1;
				appliedDate = view.Filter.Date.Value;
				appliedMode = view.Filter.Mode.SelectedIndex;
				getAllBills();
				getBillRows();
				if (!dataAcess.Presentation.StatementDocuments.SelectRow(dataGridViewX1, "EntryID", document.EntryId)) return false;
				if (!dgvClick()) return false;
				view.Tabs.SelectedIndex = 0;
				return BillEntryID == entry;
			}
			finally { restoringFilter = false; }
		}

		private DataGridViewComboBoxCell cel = new DataGridViewComboBoxCell();

		private DataTable dtMaterials = new DataTable();

		private DataTable dtAllAccounts = new DataTable();

		private DataTable dtCurrencies = new DataTable();

		private DataTable dtCellWorkers = new DataTable();

		private DataTable dtPumpWorkerAssignments = new DataTable();

		private string newInvoiceNumber;

		private bool configuringPumpWorkers;

		internal const string PumpWorkerAssignmentsSql = "SELECT DISTINCT wm.pumpID,w.id,w.workerName FROM dbo.tblWorkersMaterials AS wm INNER JOIN dbo.tblWorkers AS w ON w.id=wm.workerID ORDER BY wm.pumpID,w.id";




		private string processID = "0";

		private string st_EntryID = "0";

		private string allQuery = "";

		internal const string ApplyDailySalesEditRowsSql = @"
SELECT id,st_EntryID,pumpID,materialID,perRead,currentRead INTO #Station_DailySaleEditBefore
    FROM dbo.tblStation_DailySalse WHERE st_EntryID=@st_EntryID;
;WITH Existing AS
(
    SELECT id,pumpID,materialID,ROW_NUMBER() OVER(PARTITION BY pumpID,materialID ORDER BY id) AS rowPosition
    FROM dbo.tblStation_DailySalse WHERE st_EntryID=@st_EntryID
), Replacement AS
(
    SELECT *,ROW_NUMBER() OVER(PARTITION BY pumpID,materialID ORDER BY rowOrder) AS rowPosition FROM @TankDailySaleRows
), SalesRowPlan AS
(
    SELECT r.*,e.id AS savedID FROM Replacement r LEFT JOIN Existing e
        ON e.pumpID=r.pumpID AND e.materialID=r.materialID AND e.rowPosition=r.rowPosition
)
MERGE dbo.tblStation_DailySalse AS target
USING SalesRowPlan AS source ON target.id=source.savedID
WHEN MATCHED THEN UPDATE SET perRead=source.perRead,currentRead=source.currentRead,deff=source.deff,
    price=source.price,totalAmount=source.totalAmount,workerID=source.workerID,amanat=source.amanat
WHEN NOT MATCHED BY TARGET THEN INSERT(st_EntryID,pumpID,materialID,perRead,currentRead,deff,price,totalAmount,workerID,amanat)
    VALUES(source.st_EntryID,source.pumpID,source.materialID,source.perRead,source.currentRead,source.deff,source.price,source.totalAmount,source.workerID,source.amanat)
WHEN NOT MATCHED BY SOURCE AND target.st_EntryID=@st_EntryID THEN DELETE;
DROP TABLE #Station_DailySaleEditBefore;
";

		internal const string DailySalesEventsLockSql = @"
DECLARE @dailyEventsLock int;
EXEC @dailyEventsLock=sys.sp_getapplock @Resource=N'Station_System.TankDailySales.events',
    @LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=30000;
IF @dailyEventsLock<0 RAISERROR(N'تعذر حفظ تغيير البيع بسبب عملية أخرى؛ أعد المحاولة.',16,1);
";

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

		private string BillEntryID = "0";

		private int billRowIndex = -1;

		private string rows = "";

		private bool clickedForEdit;

		private bool reallyEdit;

		public bool reallyAdd;

		private DataGridViewTextBoxEditingControl currentCell;

		private object initialPumpValue;

		private string workerID = "";

		private string materialID = "";


		

		private DataGridViewX dgvPumps, dataGridViewX1;
		private QuickSalesView view;
		private MaterialSalesTotals materialTotals;
		public RecordPage Page => view?.Page;
		private bool restoringFilter;
		private int appliedMode;
		private DateTime appliedDate;
		private bool ready;
		private DailySalesPaymentPlan dailySalesPaymentPlan;

		private string dailySalesPaymentPlanKey;

		private string dailySalesPaymentSql;

		private string DailySalesPaymentKey => DailySalesPaymentInvoiceKey + ":currency:" + Convert.ToString(view.Currency.SelectedValue, CultureInfo.InvariantCulture);

		private string DailySalesPaymentInvoiceKey => beginInsert ? ("new:" + view.Number.Text) : ("entry:" + BillEntryID);

		private string DailySalesPaymentTotalSql => PaymentSqlNumber(dailySalesPaymentPlan.InvoiceTotal);

		private string DailySalesPaymentAllocatedSql => PaymentSqlNumber(dailySalesPaymentPlan.AllocatedTotal - dailySalesPaymentPlan.ReceiptTotal);

		private string DailySalesPaymentRemainingSql => PaymentSqlNumber(dailySalesPaymentPlan.Remaining);

		private decimal DailySalesPaymentExchangeRate => Convert.ToDecimal(dtCurrencies.Rows[view.Currency.SelectedIndex]["ExchangePrice"], CultureInfo.InvariantCulture);

		private string DailySalesPaymentInvoiceNoteSql => (view.Notes.Text ?? string.Empty).Replace("'", "''");

		public frmDailySalse3()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, () => ReloadHistory(this, EventArgs.Empty), dataGridViewX1);
			dataAcess.Presentation.AccountDirectoryUpdates.Watch(this, RefreshAccountChoices);
			InitializeForOpening(InitializeOpeningData);
		}

		private void InitializeOpeningData()
		{
			initalData();
			BindChoice(view.Filter.Mode, myData.cloneDataTable(dataClass.dtShowTypes), "theText", "thevalue");
			view.Filter.Date.IsEnabled=view.Filter.Mode.SelectedIndex==0;
			appliedMode=view.Filter.Mode.SelectedIndex;
			appliedDate=view.Filter.Date.Value;
			ready=true;
			view.New.IsEnabled = true;
		}

		private static bool CanSelectWorker => BranchPermissions.Allows(nameof(frmDailySalse3), "SelectWorker");

		private long SelectedWorkerId => view.Worker.SelectedIndex > 0 ? QuickEntryPumpWorkers.ReadId(view.Worker.SelectedValue) : 0;

		private bool NeedsWorker => SelectedWorkerId == 0 && !CanSelectWorker;

		private static bool CanEditPumpColumn(string column)
		{
			switch (column)
			{
				case "القراءة الحالية":
				case "amanat": return true;
				case "سعر اللتر": return BranchPermissions.Allows(nameof(frmDailySalse3), "EditPrice");
				case "اسم العامل": return CanSelectWorker;
				default: return false;
			}
		}

		private bool HasRequiredWorker()
		{
			if (!NeedsWorker) return true;
			msg.errorMsg("يجب اختيار عامل محدد قبل إنشاء فاتورة جديدة.");
			view.Worker.IsEnabled = true;
			NativeInputState.Focus(view.Worker);
			return false;
		}

		private bool CheckPumpEdits(DataTable visible, bool isEdit)
		{
			// A grant can be withdrawn while the invoice is open. Compare against the displayed copy before posting.
			if (!isEdit && !HasRequiredWorker()) return false;
			bool editPrice = CanEditPumpColumn("سعر اللتر"), selectWorker = CanSelectWorker;
			foreach (DataRow row in visible.Rows)
			{
				if (row.RowState == DataRowState.Deleted || QuickEntryPumpWorkers.ReadId(row["pumpID"]) == 0) continue;
				if (!editPrice && (!row.HasVersion(DataRowVersion.Original) || QuickEntryPumpWorkers.Number(row["سعر اللتر"]) !=
					QuickEntryPumpWorkers.Number(row["سعر اللتر", DataRowVersion.Original])))
					return BranchPermissions.Check(this, "EditPrice");
				if (!selectWorker && (!row.HasVersion(DataRowVersion.Original) || QuickEntryPumpWorkers.ReadId(row["workerID"]) !=
					(isEdit ? QuickEntryPumpWorkers.ReadId(row["workerID", DataRowVersion.Original]) : SelectedWorkerId)))
					return BranchPermissions.Check(this, "SelectWorker");
			}
			return true;
		}

		private void initalData()
		{
			dtAllAccounts = ReferenceData.Accounts("accounttype='فرعي'");
			dtCurrencies = ReferenceData.Read(ReferenceKind.Currencies, "select * from tblCurrencies");
			BindChoice(view.Currency, dtCurrencies, "currencyName", "id");
			BindChoice(view.Shift, ReferenceData.Read(ReferenceKind.Shifts, "select * from tblWorkTimes"), "workTime", "id");
			dtMaterials = ReferenceData.Read(ReferenceKind.Materials, "select * from tblMaterials");
			materialTotals=new MaterialSalesTotals(dtMaterials);
			if(dtMaterials.Rows.Count>0) Page.SidePanel=materialTotals;
			DataTable dataTable = new DataTable();
			dataTable = myData.cloneDataTable(dtMaterials);
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = "0";
			dataRow[1] = "كافة المواد";
			dataTable.Rows.InsertAt(dataRow, 0);
			BindChoice(view.Material, dataTable, "materialName", "id");
			view.Material.SelectedIndex = 0;
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("thevalue");
			dataTable2.Columns.Add("theText");
			dataTable2.Rows.Add("نقــــــــدا\u064b", "نقــــــــدا\u064b");
			dataTable2.Rows.Add("آجل من حساب", "آجل من حساب");
			BindChoice(view.PaymentType, dataTable2, "theText", "thevalue");
			EnsureDailySalesPaymentTypes();
			dtWorkers = ReferenceData.Read(ReferenceKind.Workers, "select dbo.tblWorkers.id as id,dbo.tblWorkers.workerName,dbo.tblWorkTimes.workTime,tblWorkers.accountID from dbo.tblWorkers, tblWorkTimes where dbo.tblWorkers.workTime = dbo.tblWorkTimes.id");
			dtCellWorkers = myData.cloneDataTable(dtWorkers);
			dtPumpWorkerAssignments = ReferenceData.Read(ReferenceKind.Workers, PumpWorkerAssignmentsSql);
			DataRow dataRow2 = dtWorkers.NewRow();
			dataRow2[0] = "0";
			dataRow2[1] = "كافة العمال";
			dtWorkers.Rows.InsertAt(dataRow2, 0);
			BindChoice(view.Worker, dtWorkers, "workerName", "id");
			view.Worker.SelectedIndex = 0;
			BindAccounts(view.Account, ReferenceData.Funds());
			pumpsClear();
			enableCol(enable: false);
		}

		private void buttonX4_Click(object sender, EventArgs e)
		{
			Close();
		}




		private void frmDailySalse3_Load(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void pumpsClear()
		{
			lastMaterialID = (lastPumpID = "0");
			view.Paid.Clear();
			processID = "0";
			st_EntryID = "0";
		}

		private void frmDailySalse3_Shown(object sender, EventArgs e)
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

		private bool checkLast(string processName)
		{
			new DataTable();
			if (Requests.getData("select * from tblStation_DailySalse where (materialID in((select materialID from tblStation_DailySalse where st_EntryID=" + view.Number.Text + ")) and pumpID in((select pumpID from tblStation_DailySalse where st_EntryID=" + view.Number.Text + "))) and st_EntryID>" + view.Number.Text).Rows.Count > 0)
			{
				msg.errorMsg("لايمكنك " + processName + " حركة بيع قد تم اضافة حركة بعدها لنفس المضخة ونفس المادة");
				return false;
			}
			return true;
		}

		private void clearAll()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			ResetDailySalesPaymentState();
			view.Number.Text = "";
			BillEntryID = "0";
			lastMaterialID = (lastPumpID = "0");
			view.Paid.Clear();
			view.Total.Clear();
			view.Number.Clear();
			view.Notes.Clear();
			processID = "0";
			st_EntryID = "0";
			clickedForEdit = (beginInsert = (reallyEdit = (reallyAdd = false)));
			getAllRows("0");
			hideColumns();
		}

		private string BuildCeilingPlan(System.Text.StringBuilder costs)
		{
			var plan = new System.Text.StringBuilder(costs.ToString());
			string rate = PaymentSqlNumber(DailySalesPaymentExchangeRate);
			plan.Append(AccountCeilingPosting.ProposedLine(dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber"), "@cost", "@cost*" + rate));
			plan.Append(AccountCeilingPosting.ProposedLine(dataAcess.ConfiguredAccounts.IdText("CostOfSalesAccountNumber"), "-@cost", "-(@cost*" + rate + ")"));
			plan.Append(AccountCeilingPosting.ProposedLine(dataAcess.ConfiguredAccounts.IdText("SalesAccountNumber"), "CONVERT(float," + DailySalesPaymentTotalSql + ")", "CONVERT(float," + DailySalesPaymentTotalSql + ")*" + rate));
			foreach (var posting in dailySalesPaymentPlan.GetAccountingPostings())
			{
				string value = "CONVERT(float," + posting.Amount.ToString("0.############################", CultureInfo.InvariantCulture) + ")";
				plan.Append(AccountCeilingPosting.ProposedLine(posting.AccountId.ToString(CultureInfo.InvariantCulture), value, value + "*CONVERT(float," + rate + ")"));
			}
			return plan.ToString();
		}

		private List<DataRow> PostingPumpRows(bool isEdit)
		{
			return QuickEntryPumpWorkers.InvoiceRows(dgvPumps.DataSource as DataTable, isEdit ? dtBillRows : null, view.Number.Text)
				.Where(QuickEntryPumpWorkers.HasSale).ToList();
		}

		private string BuildAutomaticInvoicePostingsSql(IReadOnlyList<DataRow> pumpRows)
		{
			string description = DailySalesPaymentSuggestionContext.BuildInvoicePostingNote(pumpRows,
				ChoiceText(view.Currency), DailySalesPaymentSuggestionContext.WorkerNames(dtWorkers), view.Notes.Text);
			return DailySalesPaymentJournal.BuildInvoicePostingsSql(dailySalesPaymentPlan.InvoiceTotal,
				Convert.ToInt64(view.Currency.SelectedValue, CultureInfo.InvariantCulture), DailySalesPaymentExchangeRate,
				description, Convert.ToInt64(clsSettings.userID, CultureInfo.InvariantCulture), DateTime.Now);
		}

		internal static string BuildPumpSaleSql(DataRow row, bool edit, System.Text.StringBuilder costs)
		{
			decimal Number(string column) => QuickEntryPumpWorkers.Number(row[column]);
			long pump = QuickEntryPumpWorkers.ReadId(row["pumpID"]);
			long material = QuickEntryPumpWorkers.ReadId(row["materialID"]);
			long store = QuickEntryPumpWorkers.ReadId(row["storageID"]);
			long worker = QuickEntryPumpWorkers.ReadId(row["workerID"]);
			decimal quantity = Number("فارق القراءة"), unitCost = Number("lastPrice"), cost = quantity * unitCost;
			string target = edit ? "@TankDailySaleRows" : "dbo.tblStation_DailySalse";
			costs.AppendLine(FormattableString.Invariant($"SET @cost=@cost+CONVERT(float,{cost});"));
			return FormattableString.Invariant($@"
INSERT INTO dbo.tblStation_EntriesDetails(materialID,storageID,quitity,price,EntryID)
VALUES({material},{store},-CONVERT(float,{quantity}),CONVERT(float,{unitCost}),@EntryID);
SET @buyPrice=@buyPrice+CONVERT(float,{cost});
IF EXISTS(SELECT 1 FROM dbo.tblMaterialsPrices WHERE materialID={material})
    UPDATE dbo.tblMaterialsPrices SET lastPrice=CONVERT(float,{unitCost}) WHERE materialID={material};
ELSE INSERT INTO dbo.tblMaterialsPrices(materialID,lastPrice) VALUES({material},CONVERT(float,{unitCost}));
INSERT INTO {target}(st_EntryID,pumpID,materialID,perRead,currentRead,deff,price,totalAmount,workerID,amanat)
VALUES(@st_EntryID,{pump},{material},CONVERT(float,{Number("القراءة السابقة")}),CONVERT(float,{Number("القراءة الحالية")}),
    CONVERT(float,{quantity}),CONVERT(float,{Number("سعر اللتر")}),CONVERT(float,{Number("القيمة")}),{worker},CONVERT(float,{Number("amanat")}));
");
		}

		private bool checkPumpsModel(bool isEdit = false)
		{
			var costs = new System.Text.StringBuilder("DECLARE @cost float; SET @cost=0;");
			if (!view.InvoiceDate.TryCommit() || !dgvPumps.EndEdit()) return false;
			foreach (DataGridViewRow row in dgvPumps.Rows) SynchronizePumpWorker(row);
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
			List<DataRow> postingPumpRows;
			bool writePumpRows;
			try
			{
				if (!CheckPumpEdits((DataTable)dgvPumps.DataSource, isEdit)) return false;
				postingPumpRows = PostingPumpRows(isEdit);
				writePumpRows = !isEdit || QuickEntryPumpWorkers.PumpRowsChanged((DataTable)dgvPumps.DataSource, dtBillRows, view.Number.Text);
			}
			catch (Exception ex) when (ex is FormatException || ex is OverflowException || ex is ArgumentException)
			{
				msg.errorMsg("تعذر قراءة بيانات المضخات. راجع الأرقام والقراءات قبل الحفظ.");
				return false;
			}
			if (postingPumpRows.Count == 0)
			{
				msg.errorMsg("لايمكن حفظ فاتورة فارغة");
				return false;
			}
			if (!HasSelection(view.Shift, "الوردية"))
			{
				return false;
			}
			if (!HasSelection(view.Currency, "العملة"))
			{
				return false;
			}
			if (!dataAcess.TransactionDate.Confirm(this, view.InvoiceDate.Value, isEdit ? loadedTransactionDate : null)) return false;
			if (!ConfirmDailySalesPayments(isEdit, postingPumpRows, writePumpRows, out var edit))
			{
				return false;
			}
			if (writePumpRows)
			{
				var missingWorker = postingPumpRows.FirstOrDefault(row => QuickEntryPumpWorkers.ReadId(row["workerID"]) == 0);
				if (missingWorker != null)
				{
					msg.errorMsg("يجب تحديد العامل الخاص بالمضخة " + Convert.ToString(missingWorker["المضخة"]) + " بشكل صحيح");
					return false;
				}
			}
			if (isEdit)
			{
				if (edit.PaymentsOnly)
					return SaveDailySalesEdit(edit, BuildDailySalesPaymentSql(), null);
				allQuery = DailySalesPaymentJournal.ConcatSqlValues(new object[31]
				{
					"declare @EntryID as varchar(20),@st_EntryID as varchar(20),@docID as varchar(20),@saleAccountID as varchar(20),@buyPrice as float \r\nbegin\r\nset @EntryID=",
					BillEntryID,
					";\r\nset @st_EntryID=(select id from tblStation_Entries where entryID=@EntryID);\r\nset @docID=@st_EntryID;\r\nset @saleAccountID=" + dataAcess.ConfiguredAccounts.IdText("SalesAccountNumber") + ";\r\n\r\nupdate tblEntries set TheDate=",
					dataTypes.dataBaseDateFormat(view.InvoiceDate.Value),
					",Notes='",
					DailySalesPaymentInvoiceNoteSql,
					"',UserID=",
					clsSettings.userID,
					",EnterTime='",
					BusinessDate.SqlTimestamp(DateTime.Now),
					"',TheYear=",
					view.InvoiceDate.Value.Date.Year,
					" where id=@EntryID;\r\n\r\n\r\nupdate tblStation_Entries set billTotal=convert(float,",
					DailySalesPaymentTotalSql,
					"),payAmount=convert(float,",
					DailySalesPaymentAllocatedSql,
					"),PaidAmount=convert(float,",
					DailySalesPaymentRemainingSql,
					"),currencyID=",
					view.Currency.SelectedValue,
					",pushType='",
					ChoiceText(view.PaymentType),
					"',pushAccountID=",
					view.Account.SelectedAccount?.Id,
					",note='",
					DailySalesPaymentInvoiceNoteSql,
					"',deffAccountID=",
					view.Account.SelectedAccount?.Id,
					",thetimeID=",
					view.Shift.SelectedValue,
					" where entryID=@EntryID;\r\ndelete from tblEntriesDetails where ParentID=@EntryID;\r\nset @buyPrice=0;\r\n" +
					(writePumpRows ? "delete from tblStation_EntriesDetails where EntryID=@EntryID;\r\n" +
						"declare @TankDailySaleRows table(rowOrder bigint identity(1,1),st_EntryID bigint,pumpID bigint,materialID bigint,perRead float,currentRead float,deff float,price float,totalAmount float,workerID bigint,amanat float);\r\n" : "")
				});
				if (writePumpRows)
				{
					foreach (DataRow pumpRow in postingPumpRows) allQuery += BuildPumpSaleSql(pumpRow, true, costs);
				}
				else
				{
					string costQuery = "COALESCE((SELECT SUM(-quitity*price) FROM dbo.tblStation_EntriesDetails WHERE EntryID=" +
						long.Parse(BillEntryID, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture) + "),0)";
					costs.AppendLine("SET @cost=" + costQuery + ";");
					allQuery += "SET @buyPrice=" + costQuery + ";\r\n";
				}
				allQuery += BuildAutomaticInvoicePostingsSql(postingPumpRows);
				if (writePumpRows) allQuery += ApplyDailySalesEditRowsSql;
				allQuery += BuildDailySalesPaymentSql();
				if (writePumpRows) allQuery += "update tblPumps set currentRead=tblStation_DailySalse.currentRead from tblStation_DailySalse where \r\n tblStation_DailySalse.pumpID = tblPumps.id and tblStation_DailySalse.st_EntryID = (select top 1 st_EntryID from tblStation_DailySalse order by id desc);";
				allQuery += "\r\nend";
				return SaveDailySalesEdit(edit, allQuery, BuildCeilingPlan(costs));
			}
			for (int j = 0; j < dgvPumps.Rows.Count - 1; j++)
			{
				if (dgvPumps.Rows[j].Cells[2].FormattedValue != null && dgvPumps.Rows[j].Cells[2].FormattedValue.ToString().Contains("اجمالي") && !dgvPumps.Rows[j].Cells[2].FormattedValue.ToString().Contains("اجمالي الكل"))
				{
					DataTable data = Requests.getData("select sum(quitity),count(*) from tblStation_EntriesDetails where materialID=" + dgvPumps.Rows[j].Cells["materialID"].FormattedValue.ToString());
					if ((data.Rows.Count <= 0 || data.Columns.Count <= 1) && !msg.questionMsg("ليس لديك في المخزن كمية كافية في " + dgvPumps.Rows[j].Cells["المادة"].FormattedValue.ToString() + " هل ترغب في المتابعة على اية حال؟"))
					{
						return false;
					}
					if (dataTypes.getDouble(data.Rows[0][0].ToString()) < dataTypes.getDouble(dgvPumps.Rows[j].Cells["فارق القراءة"].FormattedValue.ToString()) && !msg.questionMsg("ليس لديك في المخزن كمية كافية في " + dgvPumps.Rows[j].Cells["المادة"].FormattedValue.ToString() + " هل ترغب في المتابعة على اية حال؟"))
					{
						return false;
					}
				}
			}
			allQuery = DailySalesPaymentJournal.ConcatSqlValues(new object[29]
			{
				"declare @EntryID as varchar(20),@st_EntryID as varchar(20),@docID as varchar(20),@saleAccountID as varchar(20),@buyPrice as float\r\nbegin\r\nset @saleAccountID=" + dataAcess.ConfiguredAccounts.IdText("SalesAccountNumber") + ";\r\ninsert into tblEntries (EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear) values(0,0,'عمليات البيع اليومية',0,",
				dataTypes.dataBaseDateFormat(view.InvoiceDate.Value),
				",'",
				DailySalesPaymentInvoiceNoteSql,
				"',",
				clsSettings.userID,
				",1,0,'",
				BusinessDate.SqlTimestamp(DateTime.Now),
				"',",
				view.InvoiceDate.Value.Date.Year,
				");\r\nset @EntryID=SCOPE_IDENTITY();\r\n\r\ninsert into tblStation_Entries (entryID,billTotal,payAmount,PaidAmount,currencyID,pushType,pushAccountID,note,deffAccountID,thetimeID) values(@EntryID,convert(float,",
				DailySalesPaymentTotalSql,
				"),convert(float,",
				DailySalesPaymentAllocatedSql,
				"),convert(float,",
				DailySalesPaymentRemainingSql,
				"),",
				view.Currency.SelectedValue,
				",'",
				ChoiceText(view.PaymentType),
				"',",
				view.Account.SelectedAccount?.Id,
				",'",
				DailySalesPaymentInvoiceNoteSql,
				"',",
				view.Account.SelectedAccount?.Id,
				",",
				view.Shift.SelectedValue,
				");\r\n\r\nset @docID =(select top 1 id from tblStation_Entries where entryID=@EntryID order by id desc);\r\nupdate tblEntries set DocID=@docID,DocNumber=@docID,EntryNumber=@docID where id=@EntryID;\r\n\r\nset @st_EntryID=@docID;\r\nset @buyPrice=0;\r\n"
			});
			foreach (DataRow pumpRow in postingPumpRows) allQuery += BuildPumpSaleSql(pumpRow, false, costs);
			allQuery += BuildAutomaticInvoicePostingsSql(postingPumpRows);
			allQuery += BuildDailySalesPaymentSql();
			allQuery = allQuery + "update tblAmanatSpend set lastSellEntryID=@EntryID from tblAmanatStore where lastSellEntryID=0 and tblAmanatSpend.storeEntryID=tblAmanatStore.id and tblAmanatStore.theDate=" + dataTypes.dataBaseDateFormat(view.InvoiceDate.Value) + "; ";
			allQuery += "update tblPumps set currentRead=tblStation_DailySalse.currentRead from tblStation_DailySalse where \r\n tblStation_DailySalse.pumpID = tblPumps.id and tblStation_DailySalse.st_EntryID = (select top 1 st_EntryID from tblStation_DailySalse order by id desc);\r\n                end";
			string text2 = PostDailySalesInvoice(DailySalesEventsLockSql + allQuery, 0, BuildCeilingPlan(costs));
			if (text2 == "ok")
			{
				msg.infMsg();
				return true;
			}
			msg.errorMsg(text2);
			return false;
		}

		private void btnRefersh_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
		}


		private void cmbParentAccount_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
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
		}

		private void referesh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			getAllBills();
			getBillRows();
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
			getAllBills();
			getBillRows();
			clearAll();
		}

		private void getTotalAmount()
		{
			amount = 0.0;
			if (dgvPumps.Rows.Count > 1 && view.Number.Text.Trim() != "" && view.Number.Text.Trim() != "0")
			{
				amount = (from DataGridViewRow row in dgvPumps.Rows
					where row.Cells["القيمة"].FormattedValue != null
					select dataTypes.getDouble(row.Cells["القيمة"].FormattedValue.ToString())).Sum();
			}
			view.Total.Text = dataTypes.FormatNumber(amount);
		}

		private void refdgvRows(bool isClicked = true)
		{
			if (isClicked)
			{
				getAllRows((view.Number.Text == "") ? "0" : view.Number.Text);
				hideColumns();
			}
			st_EntryID = "0";
			rowIndex = -1;
			processID = "0";
			calcAmount();
		}

		private void btnPumpEdit_Click(object sender, EventArgs e)
		{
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
			if (view.PaymentType.SelectedIndex == 1)
			{
				view.AccountField.Caption = "الحساب";
				BindAccounts(view.Account, myData.cloneDataTable(dtAllAccounts));
			}
			else if (view.PaymentType.SelectedIndex == 0)
			{
				view.AccountField.Caption = "حساب الصندوق";
				BindAccounts(view.Account, ReferenceData.Funds());
			}
			if (clickedForEdit && ((System.Windows.UIElement)sender).IsKeyboardFocusWithin)
			{
				reallyEdit = true;
			}
			if (beginInsert && ((System.Windows.UIElement)sender).IsKeyboardFocusWithin)
			{
				reallyAdd = true;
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
		}

		private void buttonX5_Click(object sender, EventArgs e)
		{
			new frmSearch("SELECT dbo.tblStation_DailySalse.id AS رقم, dbo.tblPumps.pumpName AS المضخة, dbo.tblMaterials.materialName AS المادة, CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.perRead) \r\n                                  AS decimal(38,18))) AS [القراءة السابقة], CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.currentRead) AS decimal(38,18))) AS [القراءة الحالية], \r\n                                  CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.deff) AS decimal(38,18))) AS [فارق القراءة], CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.price) \r\n                                  AS decimal(38,18))) AS [سعر اللتر], CONVERT(varchar(64), CAST(ABS(dbo.tblStation_DailySalse.totalAmount) AS decimal(38,18))) AS القيمة, dbo.tblWorkers.workerName AS [اسم العامل], tblStation_DailySalse.st_EntryID,tblPumps.id as pumpID,tblMaterials.id as materialID,tblWorkers.id as workerID,tblMaterials.storageID as storageID\r\n\r\n            FROM         dbo.tblStation_DailySalse,tblPumps,tblWorkers,tblMaterials where\r\n                                   dbo.tblStation_DailySalse.pumpID = dbo.tblPumps.id and\r\n                                   dbo.tblStation_DailySalse.workerID = dbo.tblWorkers.id and\r\n                                  dbo.tblStation_DailySalse.materialID = dbo.tblMaterials.id", ref dgvPumps).Show();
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
			// After editing starts the filters are locked. A worker picked for the next invoice must not discard the current edits.
			if (view.Material.IsEnabled && !string.IsNullOrWhiteSpace(view.Number.Text))
			{
				getAllRows(view.Number.Text);
				hideColumns();
			}
		}

		private void getAllBills()
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			dtAllBills = Requests.getData("SELECT dbo.tblStation_Entries.id as [رقم الفاتورة], CONVERT(varchar(64), (CAST(abs(dbo.tblStation_Entries.billTotal) AS decimal(38,18)))) as [قيمة الفاتورة],  CONVERT(varchar(64), (CAST(abs(dbo.tblStation_Entries.payAmount) AS decimal(38,18)))) as[المدفوع], CONVERT(varchar(64), (CAST(abs(dbo.tblStation_Entries.PaidAmount) AS decimal(38,18)))) as[المتبقي], dbo.tblCurrencies.CurrencyName as [العملة], dbo.tblStation_Entries.pushType as[طريقة الدفع], \r\n                                  dbo.tblAccounts.AccountName as[الحساب], dbo.tblStation_Entries.note as[ملاحظات], dbo.tblEntries.TheDate as [التاريخ], dbo.tblUsers.UserName as[المستخدم], dbo.tblEntries.EnterTime as[وقت الادخال],workTime as [الوردية],dbo.tblEntries.ID as EntryID,differenceAccount.accountName as deffAccount,tblStation_Entries.pushAccountID,tblStation_Entries.deffAccountID\r\n            FROM         dbo.tblStation_Entries INNER JOIN\r\n                                  dbo.tblEntries ON dbo.tblStation_Entries.entryID = dbo.tblEntries.ID INNER JOIN\r\n                                  dbo.tblAccounts ON dbo.tblStation_Entries.pushAccountID = dbo.tblAccounts.ID INNER JOIN\r\n                                  dbo.tblCurrencies ON dbo.tblStation_Entries.currencyID = dbo.tblCurrencies.ID INNER JOIN\r\n                                  dbo.tblUsers ON dbo.tblEntries.UserID = dbo.tblUsers.ID INNER JOIN dbo.tblAccounts AS differenceAccount on tblStation_Entries.deffAccountID=differenceAccount.id inner join tblWorkTimes on tblStation_Entries.thetimeID=tblWorkTimes.id " + (view.Filter.Mode.SelectedIndex==0 ? (" where " + ReportDateRange.Day(view.Filter.Date.Value).Predicate("dbo.tblEntries.thedate")) : ""));
			dataGridViewX1.DataSource = dtAllBills;
			dataGridViewX1.Columns["deffAccount"].Visible = false;
			dataGridViewX1.Columns["pushAccountID"].Visible=false;
			dataGridViewX1.Columns["deffAccountID"].Visible=false;
			dataGridViewX1.Columns["EntryID"].Visible = false;
			dataGridViewX1.Columns["PaymentReport"].DisplayIndex = dataGridViewX1.Columns.Count - 1;
			if (dataGridViewX1.Columns.Contains("التاريخ"))
			{
				dataGridViewX1.Columns["التاريخ"].DefaultCellStyle.Format = "dd/MM/yyyy";
			}
			view.New.IsEnabled = true;
		}

		private void getNewInvoice(string st_EntryIDs)
		{
			if (st_EntryIDs.Trim() == "")
			{
				st_EntryIDs = "0";
				if (dataGridViewX1.Rows.Count > 1)
				{
					st_EntryIDs = dataGridViewX1.Rows[dataGridViewX1.Rows.Count - 2].Cells["رقم الفاتورة"].FormattedValue.ToString();
				}
			}
			dtPumpWorkerAssignments = ReferenceData.Read(ReferenceKind.Workers, PumpWorkerAssignmentsSql);
			newInvoiceNumber = st_EntryIDs;
			for (int i = dtBillRows.Rows.Count - 1; i >= 0; i--)
				if (Convert.ToString(dtBillRows.Rows[i]["st_EntryID"], CultureInfo.InvariantCulture) == st_EntryIDs) dtBillRows.Rows.RemoveAt(i);
			string query = BuildNewInvoiceQuery(st_EntryIDs, view.InvoiceDate.Value);
			dtBillRows.Merge(Requests.getData(query));
			getAllRows(st_EntryIDs);
			hideColumns();
		}

		internal static string BuildNewInvoiceQuery(string st_EntryIDs, DateTime invoiceDate)
		{
			return "select * from (\r\nselect convert(varchar,ROW_NUMBER() OVER (ORDER BY tblPumps.pumpName ASC,tblPumps.id ASC,tblMaterials.id asc)) AS [رقم],dbo.tblPumps.pumpName as المضخة\r\n,materialName as [المادة],CONVERT(varchar(64), (CAST(abs(CASE WHEN COALESCE(latestTransfer.EntryOrder,0)>COALESCE(latestSale.EntryOrder,0) THEN COALESCE(latestTransfer.CurrentRead,tblPumps.currentRead) ELSE COALESCE(latestSale.CurrentRead,tblPumps.currentRead) END) AS decimal(38,18)))) as [القراءة السابقة]\r\n,'' as [القراءة الحالية],'' as[فارق القراءة],CONVERT(varchar(64), (CAST(abs(tblMaterials.materialPrice) AS decimal(38,18)))) as [سعر اللتر],'' as [القيمة],convert(bigint,pumpWorker.workerID) as[اسم العامل],convert(varchar," + st_EntryIDs + ") as st_EntryID,tblPumps.id as [pumpID],tblMaterials.id as materialID,convert(bigint,pumpWorker.workerID) as workerID,tblMaterials.storageID ,(select case when count(materialID)>0 then case when sum(quitity)>0 then sum(quitity*price)/sum(quitity) else (select lastPrice from tblMaterialsPrices where materialID=tblMaterials.id) end else (select lastPrice from tblMaterialsPrices where materialID=tblMaterials.id) end from tblStation_EntriesDetails where materialID=tblMaterials.id) as lastPrice,abs((select case when count(quantity)>0 then sum(quantity) else 0 end from tblAmanatStore as st,tblAmanatSpend as sp where sp.storeEntryID=st.id and st.thedate=" + dataTypes.dataBaseDateFormat(invoiceDate) + " and sp.pumpID=tblPumps.id and st.materialID=tblMaterials.id and lastSellEntryID=0)) as amanat,'' as [الاجمالي]\r\nfrom tblPumps INNER JOIN tblMaterials ON tblPumps.materialID=tblMaterials.id\r\nOUTER APPLY (SELECT TOP (1) e.ID AS EntryOrder,d.currentRead AS CurrentRead FROM dbo.tblStation_DailySalse AS d JOIN dbo.tblStation_Entries AS se ON se.ID=d.st_EntryID JOIN dbo.tblEntries AS e ON e.ID=se.entryID WHERE d.pumpID=tblPumps.id AND d.materialID=tblPumps.materialID AND e.BranchID=tblPumps.BranchID ORDER BY e.ID DESC) AS latestSale\r\nOUTER APPLY (SELECT TOP (1) transfer.EntryID AS EntryOrder,transfer.CurrentRead FROM dbo.tblStation_BranchMaterialPumpReadings AS transfer WHERE transfer.PumpID=tblPumps.id AND transfer.MaterialID=tblPumps.materialID AND transfer.BranchID=tblPumps.BranchID ORDER BY transfer.EntryID DESC) AS latestTransfer\r\nCROSS APPLY (SELECT TOP (1) w.id AS workerID FROM tblWorkersMaterials AS wm INNER JOIN tblWorkers AS w ON w.id=wm.workerID WHERE wm.pumpID=tblPumps.id ORDER BY w.id) AS pumpWorker\r\nUNION all\r\nselect convert(varchar,max(tblPumps.id) +" + st_EntryIDs + ") AS[رقم], '' as المضخة\r\n, 'اجمالي ال' + materialName as [المادة],'' as [القراءة السابقة]\r\n, '' as [القراءة الحالية], '' as[فارق القراءة],CONVERT(varchar(64), (CAST(abs(tblMaterials.materialPrice) AS decimal(38,18))))  as [سعر اللتر], '' as [القيمة], 0 as[اسم العامل], convert(varchar," + st_EntryIDs + ") as st_EntryID, 0 as [pumpID], tblMaterials.id as materialID, 0 as workerID, 0 as storageID, 0 as lastPrice,abs((select case when count(quantity)>0 then sum(quantity) else 0 end from tblAmanatStore as st,tblAmanatSpend as sp where sp.storeEntryID=st.id and st.thedate=" + dataTypes.dataBaseDateFormat(invoiceDate) + " and st.materialID=tblMaterials.id and lastSellEntryID=0)) as amanat ,'' as [الاجمالي]\r\nfrom tblPumps INNER JOIN tblMaterials ON tblPumps.materialID=tblMaterials.id\r\nwhere EXISTS (SELECT 1 FROM tblWorkersMaterials AS wm INNER JOIN tblWorkers AS w ON w.id=wm.workerID WHERE wm.pumpID=tblPumps.id) group by tblPumps.materialID, tblMaterials.id, materialName,materialPrice\r\nUNION all\r\nselect convert(varchar,(select case when count(tblStation_DailySalse.PumpID)>0 then  max(tblStation_DailySalse.PumpID)+1000 else 1500 end from tblStation_DailySalse)+" + st_EntryIDs + "+3) AS [رقم],'' as المضخة\r\n,'اجمالي الكل'   as [المادة],'' [القراءة السابقة]\r\n,'' as [القراءة الحالية],'' as[فارق القراءة],\r\n'' as [سعر اللتر],CONVERT(varchar(64), (CAST(0 AS decimal(38,18)))) as [القيمة],0 as[اسم العامل],convert(varchar," + st_EntryIDs + ") as st_EntryID,0 as [pumpID],0 as materialID,0 as workerID,0 as storageID ,0 as lastPrice,0 as amanat,'' as [الاجمالي]\r\n) as a\r\norder by convert(bigint,[رقم])\r\n";
		}

		private void changeColor()
		{
			configuringPumpWorkers = true;
			try
			{
				foreach (DataGridViewRow row in dgvPumps.Rows)
				{
					if (row.IsNewRow) continue;
					string material = Convert.ToString(row.Cells[2].Value);
					if (QuickEntryPumpWorkers.ReadId(row.Cells["pumpID"].Value) == 0)
					{
						row.DefaultCellStyle.BackColor = material.Contains("اجمالي الكل") ? Color.FromArgb(205,222,247) : Color.FromArgb(224,235,251);
						row.ReadOnly = true;
						row.Cells[0].Style.ForeColor = row.DefaultCellStyle.BackColor;
						continue;
					}
					long selected = QuickEntryPumpWorkers.ReadId(row.Cells["اسم العامل"].Value);
					DataTable options = QuickEntryPumpWorkers.CreateOptions(dtPumpWorkerAssignments, dtCellWorkers,
						QuickEntryPumpWorkers.ReadId(row.Cells["pumpID"].Value), selected,
						view.Number.Text != newInvoiceNumber);
					if (CanSelectWorker && !options.Rows.Cast<DataRow>().Any(option => QuickEntryPumpWorkers.ReadId(option["id"]) == selected))
						selected = options.Rows.Count > 0 ? (long)options.Rows[0]["id"] : 0;
					var cell = new DataGridViewComboBoxCell
					{
						DataSource = options, DisplayMember = "workerName", ValueMember = "id", ValueType = typeof(long),
						DisplayStyle = CanSelectWorker ? DataGridViewComboBoxDisplayStyle.ComboBox : DataGridViewComboBoxDisplayStyle.Nothing,
						FlatStyle = FlatStyle.Flat
					};
					row.Cells["اسم العامل"] = cell;
					cell.Value = selected > 0 ? (object)selected : null;
					SynchronizePumpWorker(row);
				}
				if (dgvPumps.Rows.Count > 0) dgvPumps.Rows[dgvPumps.Rows.Count - 1].DefaultCellStyle.BackColor = Color.White;
			}
			finally { configuringPumpWorkers = false; }
		}

		private void SynchronizePumpWorker(DataGridViewRow row)
		{
			if (row.IsNewRow || !dgvPumps.Columns.Contains("pumpID")
				|| QuickEntryPumpWorkers.ReadId(row.Cells["pumpID"].Value) == 0) return;
			long selected = QuickEntryPumpWorkers.ReadId(row.Cells["اسم العامل"].Value);
			if (QuickEntryPumpWorkers.ReadId(row.Cells["workerID"].Value) != selected) row.Cells["workerID"].Value = selected;
		}

		private void dgvPumps_WorkerValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			if (!configuringPumpWorkers && e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvPumps.Columns[e.ColumnIndex].Name == "اسم العامل")
				SynchronizePumpWorker(dgvPumps.Rows[e.RowIndex]);
		}

		private void dgvPumps_WorkerDirtyStateChanged(object sender, EventArgs e)
		{
			if (dgvPumps.IsCurrentCellDirty && dgvPumps.CurrentCell is DataGridViewComboBoxCell)
				dgvPumps.CommitEdit(DataGridViewDataErrorContexts.Commit);
		}

		private void getBillRows()
		{
			newInvoiceNumber = null;
			dtPumpWorkerAssignments = ReferenceData.Read(ReferenceKind.Workers, PumpWorkerAssignmentsSql);
			dtBillRows = Requests.getData(BuildSavedInvoiceRowsQuery(view.Filter.Mode.SelectedIndex==0, view.Filter.Date.Value));
			getAllRows("0");
			hideColumns();
		}

		internal static string BuildSavedInvoiceRowsQuery(bool filterDate, DateTime showDate)
		{
			return "select * from(\r\nselect convert(varchar,ROW_NUMBER() OVER (PARTITION by tblStation_DailySalse.st_EntryID ORDER BY tblPumps.pumpName ASC,tblStation_DailySalse.id ASC,tblMaterials.id asc )) AS [رقم],dbo.tblPumps.pumpName as المضخة\r\n,materialName as [المادة],CONVERT(varchar(64), (CAST(abs(tblStation_DailySalse.perRead) AS decimal(38,18)))) [القراءة السابقة]\r\n,CONVERT(varchar(64), (CAST(abs(tblStation_DailySalse.currentRead) AS decimal(38,18)))) as [القراءة الحالية],CONVERT(varchar(64), (CAST(tblStation_DailySalse.deff AS decimal(38,18)))) as[فارق القراءة],CONVERT(varchar(64), (CAST(abs(tblStation_DailySalse.price) AS decimal(38,18)))) as [سعر اللتر],CONVERT(varchar(64), (CAST(abs(tblStation_DailySalse.totalAmount) AS decimal(38,18)))) as [القيمة],convert(bigint,tblStation_DailySalse.workerID) as[اسم العامل],convert(varchar,st_EntryID) as st_EntryID,tblPumps.id as [pumpID],tblMaterials.id as materialID,convert(bigint,tblStation_DailySalse.workerID) as workerID,tblMaterials.storageID ,(select avg(price) from tblStation_EntriesDetails where EntryID=tblStation_Entries.EntryId and materialID=tblMaterials.id) as lastPrice,tblStation_DailySalse.amanat as amanat,CONVERT(varchar(64), (CAST(tblStation_DailySalse.amanat+tblStation_DailySalse.deff AS decimal(38,18)))) as [الاجمالي]\r\nfrom tblEntries,tblPumps,tblMaterials,tblStation_DailySalse,tblStation_Entries\r\nwhere tblStation_Entries.entryID=tblEntries.id and tblStation_DailySalse.materialID=tblMaterials.id and tblStation_DailySalse.pumpID=tblPumps.id and tblStation_DailySalse.st_EntryID=tblStation_Entries.id " + (filterDate ? (" and " + ReportDateRange.Day(showDate).Predicate("tblEntries.thedate")) : "") + "\r\nUNION all\r\nselect convert(varchar,max(tblStation_DailySalse.PumpID)+st_EntryID) AS [رقم],'' as المضخة\r\n,'اجمالي ال' + materialName  as [المادة],'' [القراءة السابقة]\r\n,'' as [القراءة الحالية],CONVERT(varchar(64), (CAST(sum(tblStation_DailySalse.deff) AS decimal(38,18)))) as[فارق القراءة],CONVERT(varchar(64), (CAST((case when sum(totalAmount)<>0 and sum(tblStation_DailySalse.deff)<>0 then sum(totalAmount)/sum(tblStation_DailySalse.deff) else 0 end) AS decimal(38,18)))) as [سعر اللتر],CONVERT(varchar(64), (CAST(sum(totalAmount) AS decimal(38,18)))) as [القيمة],0 as[اسم العامل],convert(varchar,st_EntryID)  as st_EntryID,0 as [pumpID],tblMaterials.id as materialID,0 as workerID,tblMaterials.storageID ,0 as lastPrice,sum(tblStation_DailySalse.amanat) as amanat,CONVERT(varchar(64), (CAST(sum(tblStation_DailySalse.amanat+tblStation_DailySalse.deff) AS decimal(38,18)))) as [الاجمالي]\r\nfrom tblEntries,tblMaterials,tblStation_DailySalse,tblStation_Entries\r\nwhere  tblStation_Entries.entryID=tblEntries.id and tblStation_DailySalse.materialID=tblMaterials.id \r\nand tblStation_DailySalse.st_EntryID=tblStation_Entries.id " + (filterDate ? (" and " + ReportDateRange.Day(showDate).Predicate("tblEntries.thedate")) : "") + "\r\ngroup by tblMaterials.id,materialName,storageID,st_EntryID\r\nUNION all\r\nselect convert(varchar,(case when count(tblStation_DailySalse.PumpID)>0 then max(tblStation_DailySalse.PumpID)+1000 else 1500 end)+st_EntryID+3) AS [رقم],'' as المضخة\r\n,'اجمالي الكل'   as [المادة],'' [القراءة السابقة]\r\n,'' as [القراءة الحالية],'' as[فارق القراءة],\r\n'' as [سعر اللتر],CONVERT(varchar(64), (CAST(sum(totalAmount) AS decimal(38,18)))) as [القيمة],0 as[اسم العامل],convert(varchar,st_EntryID)  as st_EntryID,0 as [pumpID],0 as materialID,0 as workerID,0 as storageID ,0 as lastPrice,0 as amanat,'' as [الاجمالي]\r\nfrom tblStation_DailySalse,tblStation_Entries,tblEntries\r\nwhere tblStation_Entries.entryID=tblEntries.id and tblStation_DailySalse.st_EntryID=tblStation_Entries.id " + (filterDate ? (" and " + ReportDateRange.Day(showDate).Predicate("tblEntries.thedate")) : "") + "\r\ngroup by st_EntryID) as a\r\norder by convert(bigint,[رقم])\r\n\r\n ";
		}

		private void hideColumns()
		{
			if (dgvPumps.Columns.Count > 1)
			{
				if (dgvPumps.Columns.Contains("pumpID"))
				{
					dgvPumps.Columns["pumpID"].Visible = false;
					dgvPumps.Columns["st_EntryID"].Visible = false;
					dgvPumps.Columns["materialID"].Visible = false;
					dgvPumps.Columns["اسم العامل"].Width = 150;
					dgvPumps.Columns["workerID"].Visible = false;
					dgvPumps.Columns["storageID"].Visible = false;
					dgvPumps.Columns["lastPrice"].HeaderText = "سعر الشراء";
					dgvPumps.Columns["amanat"].HeaderText = "الامانات";
				}
				if (dgvPumps.Columns.Contains("التاريخ"))
				{
					dgvPumps.Columns["التاريخ"].DefaultCellStyle.Format = "dd/MM/yyyy";
				}
				if (dgvPumps.Rows.Count > 1)
				{
					changeColor();
					calcTotal();
				}
			}
		}

		private void enableCol(bool enable)
		{
			foreach(var input in new System.Windows.UIElement[] {view.InvoiceDate,view.Currency,view.Remaining,view.Paid,view.PaymentType,
				view.Account,view.Notes,view.Save,view.Cancel,view.Material}) input.IsEnabled=enable;
			view.Worker.IsEnabled = true;
		}

		private void buttonX1_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "New") || !HasRequiredWorker()) return;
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
			if (dtAllBills.Columns.Count == 0 || dtAllBills.Columns.Contains("error")) getAllBills();
			if (!dtAllBills.Columns.Contains("التاريخ")) return;
			clearAll();
			DataRow dataRow = dtAllBills.NewRow();
			dataRow["التاريخ"] = view.InvoiceDate.Value;
			dataRow["العملة"] = ChoiceText(view.Currency);
			rows = ((dtAllBills.Rows.Count > 0) ? (dataTypes.getDouble(dtAllBills.Rows[dtAllBills.Rows.Count - 1][0].ToString()) + 1.0).ToString() : (dtAllBills.Rows.Count + 1).ToString());
			dataRow[0] = rows;
			dtAllBills.Rows.Add(dataRow);
			dataGridViewX1.Refresh();
			billRowIndex = dtAllBills.Rows.Count - 1;
			enableCol(enable: true);
			view.Number.Text = rows;
			dataGridViewX1.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dataGridViewX1.Rows[billRowIndex].Cells["رقم الفاتورة"]);
			view.Save.IsEnabled = view.Print.IsEnabled = view.Edit.IsEnabled = view.New.IsEnabled = false;
			view.Save.IsDefault = false;
			clickedForEdit = false;
			reallyEdit = false;
			reallyAdd = false;
			view.New.IsEnabled = true;
			beginInsert = true;
			getNewInvoice(view.Number.Text);
			view.New.IsEnabled = true;
			if (dataGridViewX1.Columns.Contains("التاريخ"))
			{
				dataGridViewX1.Columns["التاريخ"].DefaultCellStyle.Format = "dd/MM/yyyy";
			}
		}

		private void buttonX6_Click_1(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Add")) return;
			if (view.Total.Text.Trim() == "" || view.Total.Text.Trim() == "0")
			{
				msg.errorMsg("لاتوجد قيم لحفظها");
			}
			else if (clickedForEdit)
			{
				msg.errorMsg("لايمكنك تكرار الفاتورة نفسها");
			}
			else if (checkPumpsModel())
			{
				view.New.IsEnabled = true;
				enableCol(enable: false);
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
			if (billRowIndex <= -1 || billRowIndex >= dataGridViewX1.Rows.Count - 1 || !msg.questionMsg("هل ترغب في الغاء الفاتورة؟"))
			{
				return;
			}
			if (BillEntryID != "" && BillEntryID != "0")
			{
				if (!checkLast("الغاء فاتورة"))
				{
					return;
				}
				string text = DailySalesInvoiceEdit.DeleteSale(Convert.ToInt64(BillEntryID), singlePump: false);
				if (text != "ok")
				{
					msg.errorMsg(text);
					return;
				}
			}
			string issueError = null;
			if (long.TryParse(BillEntryID, out long saleId) && saleId > 0)
			{
				using var linked = Requests.GetDataWithParameters("SELECT TOP (1) storeEntryID FROM tblAmanatSpend WHERE lastSellEntryID=@sale",
					new SqlParameter("@sale", SqlDbType.BigInt) { Value = saleId });
				if (linked.Columns.Contains("error")) issueError = Convert.ToString(linked.Rows[0][0]);
				else if (linked.Rows.Count > 0)
				{
					if (msg.questionWarningMsg("تم الغاء الفاتورة بنجاح\nهل ترغب في الغاء سندات الصرف من الامانات الخاص بهذه الفاتورة"))
					{
						try { AmanatPosting.DeleteSaleIssues(saleId); }
						catch (Exception ex) { issueError = ex.Message; }
					}
					else
					{
						string result = Requests.setDataWithTransaction("update tblAmanatSpend set lastSellEntryID=0 where lastSellEntryID=" + saleId + ";");
						if (result != "ok") issueError = result;
					}
				}
			}
			dtAllBills.Rows.RemoveAt(billRowIndex);
			for (int i = 0; i < dtBillRows.Rows.Count; i++)
			{
				if (dtBillRows.Rows[i]["st_EntryID"].ToString() == view.Number.Text)
				{
					dtBillRows.Rows.RemoveAt(i);
					i--;
				}
			}
			view.Number.Text = "";
			billRowIndex = -1;
			view.New.IsEnabled = true;
			view.Save.IsEnabled = view.Cancel.IsEnabled = view.Edit.IsEnabled = view.Print.IsEnabled = false;
			enableCol(enable: false);
			BillEntryID = "0";
			clearAll();
			if (issueError == null) msg.infMsg();
			else msg.errorMsg("أُلغيت الفاتورة وتعذّرت معالجة سندات صرف الأمانات المرتبطة بها.\n" + issueError);
		}

		private void cmbCurrencies_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (clickedForEdit && ((System.Windows.UIElement)sender).IsKeyboardFocusWithin)
			{
				reallyEdit = true;
			}
			if (beginInsert && ((System.Windows.UIElement)sender).IsKeyboardFocusWithin)
			{
				reallyAdd = true;
			}
		}

		private void txtAccount_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (clickedForEdit && ((System.Windows.UIElement)sender).IsKeyboardFocusWithin)
			{
				reallyEdit = true;
			}
			if (beginInsert && ((System.Windows.UIElement)sender).IsKeyboardFocusWithin)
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
			if (view.Total.Text.Trim() == "" || view.Total.Text.Trim() == "0")
			{
				msg.errorMsg("لاتوجد قيم لحفظها");
			}
			else if (!clickedForEdit)
			{
				msg.warningMsg("حدد فاتورة لتعديلها أولا\u064b");
			}
			else if (checkPumpsModel(isEdit: true))
			{
				view.New.IsEnabled = true;
				enableCol(enable: false);
				getAllBills();
				getBillRows();
				clearAll();
			}
		}

		private void txtNote_TextChanged(object sender, EventArgs e)
		{
			if (view.Notes.IsKeyboardFocusWithin && clickedForEdit)
			{
				reallyEdit = true;
			}
			if (view.Notes.IsKeyboardFocusWithin && beginInsert)
			{
				reallyAdd = true;
			}
		}

		private bool dgvClick()
		{
			if (beginInsert && reallyAdd)
			{
				clickedForEdit = false;
				if (!msg.questionMsg("لم تقم بحفظ الفاتورة الحالية\nستفقد جميع بياناتها عن المغادة قبل حفظها\nهل ترغب بمغادرة الفاتورة على اية حال؟"))
				{
					return false;
				}
			}
			if (clickedForEdit && reallyEdit)
			{
				beginInsert = false;
				if (!msg.questionMsg("لقد اجريت بعض التعديلات على هذه الفاتورة\nهل ترغب بمغادرة الفاتورة قبل حفظها؟"))
				{
					return false;
				}
			}
			if (dataGridViewX1.CurrentCell != null && dataGridViewX1.CurrentCell.RowIndex >= 0 && dataGridViewX1.CurrentCell.RowIndex < dataGridViewX1.Rows.Count - 1)
			{
				ResetDailySalesPaymentState();
				billRowIndex = dataGridViewX1.CurrentCell.RowIndex;
				BillEntryID = dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["EntryID"].Value.ToString();
				view.Number.Text = dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["رقم الفاتورة"].Value.ToString();
				SelectText(view.Shift, dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["الوردية"].Value.ToString());
				getAllRows(view.Number.Text);
				view.Print.IsEnabled = view.Edit.IsEnabled = BillEntryID != "" && BillEntryID != "0";
				clickedForEdit = true;
				reallyEdit = false;
				reallyAdd = false;
				beginInsert = false;
				hideColumns();
				enableCol(enable: true);
				view.Total.SetNumber(ReadDailySalesPaymentNumber(Convert.ToString(dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["قيمة الفاتورة"].Value)));
				view.Paid.SetNumber(ReadDailySalesPaymentNumber(Convert.ToString(dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["المدفوع"].Value)));
				SelectText(view.PaymentType, dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["طريقة الدفع"].Value.ToString());
				SelectText(view.Currency, dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["العملة"].Value.ToString());
				if(view.PaymentType.SelectedIndex>1) BindAccounts(view.Account,dtAllAccounts);
				view.Account.SelectId(dataGridViewX1.CurrentRow.Cells["pushAccountID"].Value);
				view.Notes.Text = dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["ملاحظات"].Value.ToString();
				view.InvoiceDate.Value = getDateVaule(dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["التاريخ"].Value);
				loadedTransactionDate = view.InvoiceDate.Value;
				if (dgvPumps.Rows.Count <= 1 && view.Number.Text.Trim() != "" &&
					!dtBillRows.AsEnumerable().Any(row => row.RowState != DataRowState.Deleted &&
						Convert.ToString(row["st_EntryID"]) == view.Number.Text && QuickEntryPumpWorkers.ReadId(row["pumpID"]) > 0))
				{
					getNewInvoice(view.Number.Text);
				}
			}
			else
			{
				clearAll();
				BillEntryID = "0";
				if (view.Shift.Items.Count > 0)
				{
					view.Shift.SelectedIndex = 0;
				}
				billRowIndex = -1;
				if (view.Number.Text.Trim() != "")
				{
					getNewInvoice(view.Number.Text);
				}
				else
				{
					getAllRows("0");
				}
				view.Edit.IsEnabled = view.Print.IsEnabled = BillEntryID != "" && BillEntryID != "0";
				hideColumns();
				enableCol(enable: false);
				clickedForEdit = false;
				reallyAdd = false;
				beginInsert = false;
				return false;
			}
			return true;
		}

		private void dataGridViewX1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (IsPaymentReportCell(e))
			{
				ShowSavedPaymentReport(e.RowIndex);
				return;
			}
			dgvClick();
		}

		private bool IsPaymentReportCell(DataGridViewCellEventArgs e) =>
			e.RowIndex >= 0 && e.ColumnIndex >= 0 && dataGridViewX1.Columns[e.ColumnIndex].Name == "PaymentReport";

		private long SavedEntryId(int rowIndex) =>
			rowIndex >= 0 && rowIndex < dataGridViewX1.Rows.Count && !dataGridViewX1.Rows[rowIndex].IsNewRow &&
			dataGridViewX1.Columns.Contains("EntryID")
				? QuickEntryPumpWorkers.ReadId(dataGridViewX1.Rows[rowIndex].Cells["EntryID"].Value) : 0;

		private void OpenSavedInvoice(object sender, DataGridViewCellEventArgs e)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			long entryId = SavedEntryId(e.RowIndex);
			if (entryId > 0 && !IsPaymentReportCell(e) &&
				(BillEntryID == entryId.ToString(CultureInfo.InvariantCulture) || dgvClick()))
				view.Tabs.SelectedIndex = 0;
		}

		private void ShowSavedPaymentReport(int rowIndex)
		{
			if (!dataAcess.BranchPermissions.Check(this, "PaymentReport")) return;
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			long entryId = SavedEntryId(rowIndex);
			if (entryId == 0) return;
			try
			{
				var accounts = DailySalesPaymentAccountCatalog.FromDataTable(ReferenceData.Accounts("accounttype='فرعي'",
					AccountVisibility.Report, AccountVisibility.Debit, AccountVisibility.Credit));
				var report = LoadSavedPaymentReport(entryId, accounts, out string invoiceNumber);
				using (var dialog = new DailySalesPaymentReportDialog(invoiceNumber, report))
					dialog.ShowDialog(this);
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message, "تقرير التدفيع");
			}
		}

		private static DailySalesPaymentReport LoadSavedPaymentReport(long entryId, List<DailySalesPaymentAccount> accounts,
			out string invoiceNumber)
		{
			using var connection = TankRepository.OpenConnection();
			using var transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
			var plan = LoadDailySalesSavedPayments(connection, transaction, entryId, accounts, out DataRow invoice);
			const string pumpSql = @"
SELECT CONVERT(bigint,p.materialID) AS MaterialID,
       COALESCE(m.materialName,N'مادة رقم '+CONVERT(nvarchar(20),p.materialID)) AS Material,
       CONVERT(decimal(28,12),p.deff) AS Quantity,
       CONVERT(decimal(28,12),p.price) AS Price,
       CONVERT(bigint,ISNULL(p.workerID,0)) AS WorkerID,
       COALESCE(NULLIF(w.workerName,N''),N'عامل رقم '+CONVERT(nvarchar(20),p.workerID),N'') AS Worker
FROM dbo.tblStation_DailySalse AS p
LEFT JOIN dbo.tblMaterials AS m ON m.id=p.materialID
LEFT JOIN dbo.tblWorkers AS w ON w.id=p.workerID
WHERE p.st_EntryID=@invoice AND p.deff<>0
ORDER BY p.id";
			using var command = BranchDatabase.ReadCommand(pumpSql, connection, transaction);
			command.Parameters.Add("@invoice", SqlDbType.BigInt).Value = Convert.ToInt64(invoice["id"], CultureInfo.InvariantCulture);
			using var pumpRows = new DataTable();
			using (var reader = command.ExecuteReader()) pumpRows.Load(reader);
			transaction.Commit();
			invoiceNumber = Convert.ToString(invoice["id"], CultureInfo.InvariantCulture);
			return new DailySalesPaymentReport(invoiceNumber, BusinessDate.Read(invoice["TheDate"]),
				Convert.ToString(invoice["CurrencyName"], CultureInfo.InvariantCulture), plan, accounts, pumpRows);
		}

		private void cmbPump_KeyDown(object sender, KeyEventArgs e)
		{
			Keys keyData = e.KeyData;
		}

		private void ReloadHistory(object sender,EventArgs e)
		{
			if(!ready || restoringFilter) return;
			restoringFilter=true;
			try
			{
				bool byDate=view.Filter.Mode.SelectedIndex==0;
				if(byDate && !view.Filter.Date.TryCommit())
				{
					view.Filter.Mode.SelectedIndex=appliedMode;
					return;
				}
				bool discard=beginInsert && reallyAdd || clickedForEdit && reallyEdit;
				if(discard && !msg.questionMsg("هناك تغييرات على الفاتورة الحالية. هل ترغب بمغادرتها قبل الحفظ؟"))
				{
					view.Filter.Mode.SelectedIndex=appliedMode;
					view.Filter.Date.Value=appliedDate;
					return;
				}
				appliedMode=view.Filter.Mode.SelectedIndex;
				appliedDate=view.Filter.Date.Value;
				view.Filter.Date.IsEnabled=byDate;
				getAllBills();
				getBillRows();
				clearAll();
				billRowIndex=-1;
				enableCol(false);
				view.Print.IsEnabled=view.Edit.IsEnabled=false;
				dataGridViewX1.ClearSelection();
			}
			finally { restoringFilter=false; }
		}

		private void buttonX7_Click_1(object sender, EventArgs e)
		{
			printSelected();
		}

		private void printSelected()
		{
			if (!dataAcess.BranchPermissions.Check(this, "Print") || !view.InvoiceDate.TryCommit()) return;
			if (dgvPumps.Rows.Count <= 1)
			{
				return;
			}
			var savedInvoice = dataGridViewX1.CurrentRow?.DataBoundItem as DataRowView;
			bool hasHistoricalDifference = !beginInsert && savedInvoice != null && view.Remaining.TryNumber(out decimal remaining) && remaining != 0;
			string historicalDifference = hasHistoricalDifference ? Convert.ToString(savedInvoice["deffAccount"]) : string.Empty;
			long? differenceAccountId = hasHistoricalDifference ? SelectedDailySalesAccountId(savedInvoice["deffAccountID"]) : null;
			var (accountName, accountId) = DailySalesPaymentAccountReportText();
			List<printModel> list = new List<printModel>();
			for (int i = 0; i < dgvPumps.Rows.Count - 1; i++)
			{
				DataGridViewRow dataGridViewRow = dgvPumps.Rows[i];
				if (dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[7])) != 0.0)
				{
					printModel item = new printModel
					{
						param0 = ChoiceText(view.Currency),
						param1 = getDgvRowValue(dataGridViewRow.Cells[1]),
						param2 = getDgvRowValue(dataGridViewRow.Cells[2]),
						param3 = ((getDgvRowValue(dataGridViewRow.Cells[3]) != "") ? dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[3]))) : ""),
						param4 = ((getDgvRowValue(dataGridViewRow.Cells[4]) != "") ? dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[4]))) : ""),
						param5 = ((getDgvRowValue(dataGridViewRow.Cells[5]) != "") ? dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[5]))) : ""),
						param6 = ((getDgvRowValue(dataGridViewRow.Cells[6]) != "") ? dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[6]))) : ""),
						param7 = ((getDgvRowValue(dataGridViewRow.Cells[7]) != "") ? dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[7]))) : ""),
						param8 = getDgvRowValue(dataGridViewRow.Cells[8]),
						param10 = clsSettings.userName,
						param11 = BusinessDate.DisplayTimestamp(DateTime.Now),
						param12 = view.Notes.Text,
						param13 = historicalDifference,
						param14 = accountName,
						param15 = dataTypes.FormatNumber(dataTypes.getDouble(view.Remaining.Text)),
						param16 = dataTypes.FormatNumber(dataTypes.getDouble(view.Paid.Text)),
						param18 = dataTypes.FormatNumber(dataTypes.getDouble(view.Total.Text)),
						param19 = BusinessDate.Display(view.InvoiceDate.Value),
						param20 = view.Number.Text,
						param17 = ((getDgvRowValue(dataGridViewRow.Cells["amanat"]) != "") ? dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells["amanat"]))) : ""),
						param9 = dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells["amanat"])) + dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[5])))
					};
					list.Add(item);
				}
			}
			var preview = new frmShowReport("");
			var report = preview.reportViewer1.LocalReport;
			report.DataSources.Clear();
			report.DataSources.Add(new ReportDataSource("DataSet1", list));
			report.ReportEmbeddedResource = "Station_System.PL.stationSystem.reports.rpt_saleBill.rdlc";
			if (differenceAccountId is long differenceId)
				DisplayNumbers.SetPrintAccountText(report, "param13", () => AccountDirectoryUpdates.CurrentName(differenceId.ToString(CultureInfo.InvariantCulture), historicalDifference));
			if (accountId is long paymentId)
				DisplayNumbers.SetPrintAccountText(report, "param14", () => AccountDirectoryUpdates.CurrentName(paymentId.ToString(CultureInfo.InvariantCulture), accountName));
			report.Refresh();
			preview.Show();
		}

		private void frmDailySalse3_Load_1(object sender, EventArgs e)
		{
		}

		private string lastPumpText;
		private void dgvPumps_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			if(currentCell!=null) currentCell.TextChanged-=PumpTextChanged;
			currentCell=e.Control as DataGridViewTextBoxEditingControl;
			if(currentCell==null || (dgvPumps.CurrentCell.ColumnIndex!=4 && dgvPumps.CurrentCell.ColumnIndex!=6)) return;
			string initial=currentCell.Text;
			if(DisplayNumbers.IsProjectedDecimal(initial))
				currentCell.Text=decimal.Parse(initial,CultureInfo.InvariantCulture).ToString("0.############################",CultureInfo.InvariantCulture);
			lastPumpText=currentCell.Text;
			currentCell.TextChanged+=PumpTextChanged;
		}

		private void PumpTextChanged(object sender,EventArgs e)
		{
			string value=NumberBox.Normalize(currentCell.Text);
			int caret=currentCell.SelectionStart;
			if(NumberBox.CanEdit(value)) lastPumpText=value;
			if(currentCell.Text==lastPumpText)
			{
				materialTotals?.Update(dgvPumps,dgvPumps.CurrentCell,lastPumpText);
				return;
			}
			currentCell.Text=lastPumpText;
			currentCell.SelectionStart=Math.Min(caret,currentCell.TextLength);
		}

		private void dgvPumps_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0 || dgvPumps.Rows[e.RowIndex].DataBoundItem is not DataRowView item) return;
			var row = item.Row;
			if (QuickEntryPumpWorkers.ReadId(row["pumpID"]) == 0) return;
			object current = dgvPumps.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
			string oldText = Convert.ToString(initialPumpValue, CultureInfo.InvariantCulture);
			string newText = Convert.ToString(current, CultureInfo.InvariantCulture);
			if (newText == oldText || (decimal.TryParse(NumberBox.Normalize(oldText), NumberStyles.Number, CultureInfo.InvariantCulture, out var oldValue) &&
				decimal.TryParse(NumberBox.Normalize(newText), NumberStyles.Number, CultureInfo.InvariantCulture, out var newValue) && oldValue == newValue)) return;

			string column = dgvPumps.Columns[e.ColumnIndex].Name;
			if (column == "القراءة الحالية" || column == "القراءة السابقة" || column == "سعر اللتر" || column == "amanat")
			{
				decimal reading = QuickEntryPumpWorkers.Number(row["القراءة الحالية"]);
				decimal deposit = QuickEntryPumpWorkers.Number(row["amanat"]);
				decimal difference = reading == 0m ? 0m : reading - QuickEntryPumpWorkers.Number(row["القراءة السابقة"]) - deposit;
				decimal value = difference * QuickEntryPumpWorkers.Number(row["سعر اللتر"]);
				string Raw(decimal number) => number.ToString("0.############################", CultureInfo.InvariantCulture);
				row["فارق القراءة"] = reading == 0m ? "" : Raw(difference);
				row["الاجمالي"] = reading == 0m ? "" : Raw(difference + deposit);
				row["القيمة"] = value == 0m ? "" : Raw(value);
			}
			calcTotal();
		}

		private void calcTotal()
		{
			materialTotals?.Update(dgvPumps);
			if (!(dgvPumps.DataSource is DataTable visible) || !visible.Columns.Contains("pumpID")) return;
			var records = visible.AsEnumerable().Where(row => row.RowState != DataRowState.Deleted).ToList();
			var sales = records.Where(row => QuickEntryPumpWorkers.ReadId(row["pumpID"]) > 0).ToList();
			var perMaterial = sales.ToLookup(row => QuickEntryPumpWorkers.ReadId(row["materialID"]));
			decimal Sum(IEnumerable<DataRow> rows, string column) => rows.Sum(row => QuickEntryPumpWorkers.Number(row[column]));
			// Subtotals describe what is visible. The invoice field also includes saved sales hidden by a filter.
			foreach (var subtotal in records.Where(row => QuickEntryPumpWorkers.ReadId(row["pumpID"]) == 0))
			{
				long material = QuickEntryPumpWorkers.ReadId(subtotal["materialID"]);
				if (material == 0) subtotal["القيمة"] = DisplayNumbers.Format(Sum(sales, "القيمة"));
				else foreach (var column in new[] { "فارق القراءة", "القيمة", "amanat", "الاجمالي" })
					subtotal[column] = Sum(perMaterial[material], column);
			}
			bool saved = !string.IsNullOrWhiteSpace(view.Number.Text) && newInvoiceNumber != view.Number.Text;
			decimal invoiceTotal = saved ? Sum(PostingPumpRows(true), "القيمة") : Sum(sales, "القيمة");
			view.Total.SetNumber(invoiceTotal);
			view.Save.IsEnabled = invoiceTotal != 0m;
		}

		private void cmbMaterial_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (view.Material.IsKeyboardFocusWithin)
			{
				getAllRows(view.Number.Text);
				hideColumns();
				if (dgvPumps.Columns.Contains("التاريخ"))
				{
					dgvPumps.Columns["التاريخ"].DefaultCellStyle.Format = "dd/MM/yyyy";
				}
			}
		}



		private void txtPayAmount_Enter(object sender, EventArgs e)
		{
			view.Save.IsDefault = true;
		}

		private void dgvPumps_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex < 0 || !CanEditPumpColumn(dgvPumps.Columns[e.ColumnIndex].Name)
				|| dgvPumps.Rows[e.RowIndex].IsNewRow || QuickEntryPumpWorkers.ReadId(dgvPumps.Rows[e.RowIndex].Cells["pumpID"].Value) == 0)
			{
				e.Cancel = true;
				return;
			}
			initialPumpValue = dgvPumps.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
			if (clickedForEdit)
			{
				reallyEdit = true;
			}
			if (beginInsert)
			{
				reallyAdd = true;
			}
			view.Worker.IsEnabled = view.Material.IsEnabled = false;
		}

		private void getAllRows(string theNumber)
		{
			try
			{
				bool newInvoice = theNumber == newInvoiceNumber;
				// Switching to all workers must not expose per-pump defaults on a restricted draft.
				var visible = newInvoice && NeedsWorker
					? dtBillRows.Clone()
					: QuickEntryPumpWorkers.FilterRows(dtBillRows, theNumber, SelectedWorkerId,
						view.Material.SelectedIndex > 0 ? QuickEntryPumpWorkers.ReadId(view.Material.SelectedValue) : 0,
						newInvoice, dtPumpWorkerAssignments);
				visible.AcceptChanges();
				dgvPumps.DataSource = visible;
				foreach (DataGridViewColumn column in dgvPumps.Columns)
				{
					column.ReadOnly = !CanEditPumpColumn(column.Name);
					column.DefaultCellStyle.BackColor = column.ReadOnly ? Color.Empty : Color.FromArgb(235,245,255);
				}
				if (dgvPumps.NewRowIndex >= 0) dgvPumps.Rows[dgvPumps.NewRowIndex].ReadOnly = true;
				materialTotals?.Update(dgvPumps);
				if (dgvPumps.Columns.Contains("التاريخ"))
				{
					dgvPumps.Columns["التاريخ"].DefaultCellStyle.Format = "dd/MM/yyyy";
				}
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
			}
		}


		private void buttonX2_Click_1(object sender, EventArgs e)
		{
		}


		private void txtPayAmount_TextChanged(object sender, EventArgs e)
		{
			calcAmount();
			if (clickedForEdit && ((System.Windows.UIElement)sender).IsKeyboardFocusWithin)
			{
				reallyEdit = true;
			}
			if (beginInsert && ((System.Windows.UIElement)sender).IsKeyboardFocusWithin)
			{
				reallyAdd = true;
			}
		}

		private void txtPrice_TextChanged(object sender, EventArgs e)
		{
		}

		private void calcAmount()
		{
			view.Total.TryNumber(out decimal total);
			view.Paid.TryNumber(out decimal paid);
			view.Remaining.SetNumber(total-paid);
		}

		private void txtCurrentRead_TextChanged(object sender, EventArgs e)
		{
		}

		private void InitializeComponent()
		{
			dgvPumps=new RecordLedger("dgvPumps",this) { EditMode=DataGridViewEditMode.EditOnKeystroke };
			dataGridViewX1=new RecordLedger("dataGridViewX1",this) { EditMode=DataGridViewEditMode.EditProgrammatically };
            view=new QuickSalesView(dataGridViewX1,dgvPumps);
            view.ConfigureDailySalesLayout();
			Name="frmDailySalse3";
			Text=Page.Title;
			FormBorderStyle=FormBorderStyle.None;
			AutoScaleMode=AutoScaleMode.None;
			ClientSize=new Size(1174,580);
			Controls.Add(RecordTemplates.Host(view,"QuickSalesHost"));
			RecordDisplay.Apply(Page,PetroXDisplay.Current);
			dgvPumps.CellBeginEdit+=dgvPumps_CellBeginEdit;
			dgvPumps.CellClick+=dgvPumps_CellClick;
			dgvPumps.CellContentClick+=dgvPumps_CellContentClick;
			dgvPumps.CellEndEdit+=dgvPumps_CellEndEdit;
			dgvPumps.CellValueChanged+=dgvPumps_WorkerValueChanged;
			dgvPumps.CurrentCellDirtyStateChanged+=dgvPumps_WorkerDirtyStateChanged;
			dgvPumps.EditingControlShowing+=dgvPumps_EditingControlShowing;
			dgvPumps.SelectionChanged+=dgvPumps_SelectionChanged;
			dgvPumps.MouseUp+=dgvPumps_MouseUp;
			dataGridViewX1.CellClick+=dataGridViewX1_CellClick;
			dataGridViewX1.CellDoubleClick+=OpenSavedInvoice;
			dataGridViewX1.Columns.Add(new DataGridViewImageColumn
			{
				Name = "PaymentReport",
				HeaderText = "التدفيع",
				ToolTipText = "عرض تقرير التدفيع",
				Image = SystemIcons.Information.ToBitmap(),
				ImageLayout = DataGridViewImageCellLayout.Zoom,
				AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
			});
			dataGridViewX1.CellMouseDown+=dataGridViewX1_CellMouseDown;
			dataGridViewX1.MouseClick+=dataGridViewX1_MouseClick;
			view.New.Click+=buttonX1_Click;
			view.Save.Click+=buttonX6_Click_1;
			view.Edit.Click+=buttonX9_Click;
			view.Print.Click+=buttonX7_Click_1;
			view.Cancel.Click+=buttonX8_Click;
			view.Exit.Click+=buttonX4_Click_1;
			view.Save.IsEnabled=view.Edit.IsEnabled=view.Print.IsEnabled=view.Cancel.IsEnabled=false;
			view.Worker.SelectionChanged+=cmbWorker_SelectedIndexChanged;
			view.Material.SelectionChanged+=cmbMaterial_SelectedIndexChanged;
			view.PaymentType.SelectionChanged+=txtPushType_SelectedIndexChanged;
			view.Currency.SelectionChanged+=cmbCurrencies_SelectedIndexChanged;
			view.Account.SelectionChanged+=txtAccount_SelectedIndexChanged;
			view.Notes.TextChanged+=txtNote_TextChanged;
			view.Paid.GotKeyboardFocus+=txtPayAmount_Enter;
			view.Paid.TextChanged+=txtPayAmount_TextChanged;
			view.Total.TextChanged+=txtPayAmount_TextChanged;
			view.Filter.Mode.SelectionChanged+=ReloadHistory;
			view.Filter.Date.ValueChanged+=ReloadHistory;
			view.Refresh.Click+=ReloadHistory;
			Load+=frmDailySalse3_Load_1;
		}

		private void RefreshAccountChoices()
		{
			dtAllAccounts = ReferenceData.Accounts("accounttype='فرعي'");
			var choices = DailySalesPaymentAccountCatalog.FromDataTable(view.PaymentType.SelectedIndex == 0 ? ReferenceData.Funds() : dtAllAccounts);
			if (view.PaymentType.SelectedIndex > 1)
			{
				long.TryParse(BillEntryID, out long entryID);
				var allowed = DailySalesPostingAccounts.ReadForInvoice(entryID);
				var other = DailySalesPaymentAccountCatalog.FromDataTable(allowed.Other, BranchDatabase.IsInstalled);
				choices = choices.Concat(other).GroupBy(account => account.Id).Select(group => group.First()).ToList();
			}
			view.Account.RefreshAccounts(choices);
		}

		private void ResetDailySalesPaymentState()
		{
			dailySalesPaymentPlan = null;
			dailySalesPaymentPlanKey = null;
			dailySalesPaymentSql = null;
		}

		private bool ConfirmDailySalesPayments(bool isEdit, IReadOnlyList<DataRow> pumpRows, bool writePumpRows, out DailySalesInvoiceEdit edit)
		{
			edit = null;
			try
			{
				var accounts = DailySalesPaymentAccountCatalog.FromDataTable(dtAllAccounts);
				var cash = DailySalesPaymentAccountCatalog.Filter(accounts, DailySalesPaymentKind.Cash);
				var bank = DailySalesPaymentAccountCatalog.Filter(accounts, DailySalesPaymentKind.Bank);
				var credit = DailySalesPaymentAccountCatalog.Filter(accounts, DailySalesPaymentKind.Credit);
				var allowed = DailySalesPostingAccounts.ReadForInvoice(isEdit ? long.Parse(BillEntryID, CultureInfo.InvariantCulture) : 0);
				var receipts = DailySalesPaymentAccountCatalog.FromDataTable(allowed.Receipts, BranchDatabase.IsInstalled);
				var other = DailySalesPaymentAccountCatalog.FromDataTable(allowed.Other, BranchDatabase.IsInstalled);
				decimal invoiceTotal = pumpRows.Sum(row => QuickEntryPumpWorkers.Number(row["القيمة"]));
				var cached = dailySalesPaymentPlanKey == DailySalesPaymentKey ? dailySalesPaymentPlan?.Clone() : null;
				var plan = isEdit
					? LoadDailySalesSavedPayments(long.Parse(BillEntryID, CultureInfo.InvariantCulture), accounts, out edit)
					: cached ?? NewDailySalesPaymentPlan(accounts, invoiceTotal);
				edit?.ValidateChanges(writePumpRows, view.InvoiceDate.Value, Convert.ToInt64(view.Shift.SelectedValue),
					Convert.ToInt64(view.Currency.SelectedValue), view.Notes.Text);
				decimal targetTotal = writePumpRows ? invoiceTotal : plan.InvoiceTotal;
				if (isEdit && cached != null && !edit.PaymentsOnly) plan = cached;
				plan.InvoiceTotal = targetTotal;

				using var dialog = new frmDailySalesPayment(plan, cash, bank, credit, receipts, other);
				if (isEdit) dialog.ShowSavedAccountNames(accounts);
				dialog.AmountHintCurrency = ChoiceText(view.Currency);
				dialog.PaymentSuggestions = DailySalesPaymentSuggestionContext.FromInvoiceRows(pumpRows, dialog.AmountHintCurrency, dtWorkers);
				if (dialog.ShowDialog(this) != DialogResult.OK) return false;
				plan = dialog.PaymentPlan;
				string error = plan.Validate(cash, bank, credit, receipts, other);
				if (error.Length > 0) throw new InvalidOperationException(error);
				ApplyDailySalesPaymentPlan(plan, accounts.Concat(other));
				string postingSql = edit?.PaymentsOnly == true
					? edit.BuildPaymentUpdate(plan, ChoiceText(view.PaymentType), view.Account.SelectedAccount.Id, Convert.ToInt64(clsSettings.userID), DateTime.Now)
					: PrepareDailySalesPaymentSql(plan);
				dailySalesPaymentPlan = plan.Clone();
				dailySalesPaymentPlanKey = DailySalesPaymentKey;
				dailySalesPaymentSql = postingSql;
				if (isEdit)
				{
					reallyEdit = true;
				}
				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "تعذر تجهيز توزيع الدفع", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return false;
			}
		}

		private DailySalesPaymentPlan NewDailySalesPaymentPlan(List<DailySalesPaymentAccount> accounts, decimal invoiceTotal)
		{
			DailySalesPaymentPlan dailySalesPaymentPlan = new DailySalesPaymentPlan(invoiceTotal);
			long? accountId = SelectedDailySalesAccountId(view.Account.SelectedAccount?.Id);
			decimal num = (view.Paid.TryNumber(out var exactAmount) ? exactAmount : 0m);
			if (num < 0m)
			{
				throw new InvalidOperationException("المبالغ الموزعة على حسابات الدفع يجب أن تكون موجبة.");
			}
			DailySalesPaymentAccount dailySalesPaymentAccount = (accountId.HasValue ? accounts.FirstOrDefault((DailySalesPaymentAccount a) => a.Id == accountId.Value) : null);
			if (dailySalesPaymentAccount != null)
			{
				DailySalesPaymentKind kind = DailySalesPaymentJournal.InferKind(dailySalesPaymentAccount, ChoiceText(view.PaymentType));
				if (num == 0m && view.PaymentType.SelectedIndex == 1)
				{
					num = invoiceTotal;
				}
				if (num > 0m)
				{
					dailySalesPaymentPlan.Lines.Add(new DailySalesPaymentLine(dailySalesPaymentAccount.Id, num, kind));
				}
			}
			return dailySalesPaymentPlan;
		}

		private DailySalesPaymentPlan LoadDailySalesSavedPayments(long entryId, List<DailySalesPaymentAccount> accounts, out DailySalesInvoiceEdit edit)
		{
			using var connection = TankRepository.OpenConnection();
			using var transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
			var details = new List<DataRow>();
			var plan = LoadDailySalesSavedPayments(connection, transaction, entryId, accounts, out var invoice, details);
			edit = new DailySalesInvoiceEdit(invoice, details);
			transaction.Commit();
			return plan;
		}

		private static DailySalesPaymentPlan LoadDailySalesSavedPayments(SqlConnection connection, SqlTransaction transaction,
			long entryId, List<DailySalesPaymentAccount> accounts, out DataRow invoice, List<DataRow> paymentDetails = null)
		{
			invoice = DailySalesInvoiceEdit.ReadHeader(connection, transaction, entryId, forUpdate: false);
			long currencyId = Convert.ToInt64(invoice["currencyID"], CultureInfo.InvariantCulture);
			int metadataVersion;
			using (var check = new SqlCommand(@"SELECT CASE WHEN OBJECT_ID(N'dbo.tblDailySalesPaymentDetails', N'U') IS NULL THEN 0
WHEN COL_LENGTH(N'dbo.tblDailySalesPaymentDetails',N'SuggestedPrefix') IS NULL THEN 1 ELSE 2 END", connection, transaction))
				metadataVersion = (int)check.ExecuteScalar();
			string metadata = metadataVersion == 0 ? "" : ",p.PaymentKind,p.LineNote";
			if (metadataVersion == 2) metadata += ",p.SuggestedPrefix";
			string join = metadataVersion == 0 ? "" : " LEFT JOIN " + DailySalesPaymentJournal.PaymentDetailsTable + " p ON p.DetailID=d.ID";
			using var entries = new DataTable();
			using (var command = BranchDatabase.ReadCommand("SELECT d.ID AS DetailID,d.AccountID,d.Amount,d.MCAmount,d.Notes" + metadata +
				" FROM dbo.tblEntriesDetails d" + join + " WHERE d.ParentID=@entry AND d.CurrencyID=@currency ORDER BY d.ID", connection, transaction))
			{
				command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
				command.Parameters.Add("@currency", SqlDbType.BigInt).Value = currencyId;
				using var reader = command.ExecuteReader();
				entries.Load(reader);
			}
			return DailySalesPaymentJournal.RestoreWithDetails(Convert.ToDecimal(invoice["billTotal"], CultureInfo.InvariantCulture), entries, accounts,
				Convert.ToString(invoice["pushType"], CultureInfo.InvariantCulture), Convert.ToString(invoice["note"], CultureInfo.InvariantCulture),
				Convert.ToString(invoice["id"], CultureInfo.InvariantCulture), paymentDetails);
		}

		private void ApplyDailySalesPaymentPlan(DailySalesPaymentPlan plan, IEnumerable<DailySalesPaymentAccount> accounts)
		{
			var primary = plan.Lines.FirstOrDefault(line => line.Kind != DailySalesPaymentKind.Receipt);
			long? accountId = primary?.AccountId ?? view.Account.SelectedAccount?.Id;
			var choices = accounts.GroupBy(account => account.Id).Select(group => group.First()).ToList();
			var selected = choices.FirstOrDefault(account => account.Id == accountId);
			if (selected == null)
				throw new InvalidOperationException("حدد حساب الفاتورة قبل حفظ التوزيع.");
			EnsureDailySalesPaymentTypes();
			if (plan.Lines.Select(line => line.Kind).Distinct().Count() > 1) view.PaymentType.SelectedValue = "تدفيع متعدد";
			else if (primary?.Kind == DailySalesPaymentKind.Other) view.PaymentType.SelectedValue = "حسابات أخرى";
			else if (primary?.Kind == DailySalesPaymentKind.Bank) view.PaymentType.SelectedValue = "محافظ وبنوك";
			else if (primary != null) view.PaymentType.SelectedIndex = primary.Kind == DailySalesPaymentKind.Credit ? 1 : 0;
			view.Account.SetAccounts(choices);
			view.Account.Choose(selected);
			view.Total.SetNumber(plan.InvoiceTotal);
			view.Paid.SetNumber(plan.AllocatedTotal - plan.ReceiptTotal);
			view.Remaining.SetNumber(plan.Remaining);
		}

		private string BuildDailySalesPaymentSql()
		{
			if (dailySalesPaymentPlan == null || dailySalesPaymentPlanKey != DailySalesPaymentKey)
			{
				throw new InvalidOperationException("يجب اعتماد توزيع الدفع قبل تنفيذ حفظ الفاتورة.");
			}
			return dailySalesPaymentSql;
		}

		private bool SaveDailySalesEdit(DailySalesInvoiceEdit edit, string sql, string ceilingPlan)
		{
			string result = PostDailySalesInvoice(sql, edit.EntryId, ceilingPlan, edit);
			if (result == "ok") msg.infMsg();
			else msg.errorMsg(result);
			return result == "ok";
		}

		private string PostDailySalesInvoice(string sql, long entryId, string ceilingPlan, DailySalesInvoiceEdit edit = null)
		{
			try
			{
				return AccountCeilingPosting.Execute(entryId, (connection, transaction) =>
				{
					edit?.ValidateForPosting(connection, transaction);
					DailySalesPaymentJournal.EnsurePaymentSchema(connection, transaction);
					var generalLines = dailySalesPaymentPlan.Lines.Where(line =>
						line.Kind == DailySalesPaymentKind.Receipt || line.Kind == DailySalesPaymentKind.Other).ToArray();
					if (generalLines.Length > 0)
					{
						var allowed = DailySalesPostingAccounts.ReadForInvoice(entryId, connection, transaction);
						var receipts = new HashSet<long>(allowed.Receipts.AsEnumerable().Select(row => Convert.ToInt64(row["ID"])));
						var other = new HashSet<long>(allowed.Other.AsEnumerable().Select(row => Convert.ToInt64(row["ID"])));
						if (generalLines.Any(line => !(line.Kind == DailySalesPaymentKind.Receipt ? receipts : other).Contains(line.AccountId)))
							throw new InvalidOperationException("تغيرت صلاحية أحد حسابات التوزيع أو فرعه. راجع الحساب المحدد قبل الحفظ.");
					}
					var history = OperationHistory.CaptureEntry(transaction, entryId);
					using var command = BranchDatabase.WriteCommand(sql, connection, transaction);
					command.ExecuteNonQuery();
					history?.Complete("تعديل");
					return "ok";
				}, ceilingPlan);
			}
			catch (Exception ex) { return ex.Message; }
		}

		private string PrepareDailySalesPaymentSql(DailySalesPaymentPlan plan)
		{
			long currencyId = Convert.ToInt64(view.Currency.SelectedValue, CultureInfo.InvariantCulture);
			decimal exchangeRate = Convert.ToDecimal(dtCurrencies.Rows[view.Currency.SelectedIndex]["ExchangePrice"], CultureInfo.InvariantCulture);
			return DailySalesPaymentJournal.BuildSql(plan, currencyId, exchangeRate, view.Notes.Text, Convert.ToInt64(clsSettings.userID), DateTime.Now);
		}

		private void EnsureDailySalesPaymentTypes()
		{
			if (!((view.PaymentType.ItemsSource as DataView)?.Table is DataTable dataTable))
			{
				return;
			}
			string[] array = { "محافظ وبنوك", "تدفيع متعدد", "تسوية فرق", "حسابات أخرى" };
			foreach (string caption in array)
			{
				if (!dataTable.AsEnumerable().Any((DataRow r) => Convert.ToString(r["thevalue"]) == caption))
				{
					dataTable.Rows.Add(caption, caption);
				}
			}
		}

		private static string PaymentSqlNumber(decimal value)
		{
			return value.ToString("0.####", CultureInfo.InvariantCulture);
		}

		private (string Text, long? AccountId) DailySalesPaymentAccountReportText()
		{
			var selected = (view.Account.Editor.Text, view.Account.SelectedAccount?.Id);
			try
			{
				List<DailySalesPaymentAccount> accounts = DailySalesPaymentAccountCatalog.FromDataTable(dtAllAccounts);
				long result;
				int num = ((dailySalesPaymentPlan != null && dailySalesPaymentPlanKey == DailySalesPaymentKey) ? dailySalesPaymentPlan : ((long.TryParse(BillEntryID, out result) && result > 0) ? LoadDailySalesSavedPayments(result, accounts, out _) : null))?.Lines.Select((DailySalesPaymentLine l) => l.AccountId).Distinct().Count() ?? 0;
				if (num > 1) return ("توزيع على " + num.ToString(CultureInfo.CurrentCulture) + " حسابات", null);
				return selected;
			}
			catch
			{
				return selected;
			}
		}

		private static long? SelectedDailySalesAccountId(object value)
		{
			long result;
			return (value != null && long.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out result) && result > 0) ? new long?(result) : ((long?)null);
		}

		private static decimal ReadDailySalesPaymentNumber(string text)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return 0m;
			}
			const NumberStyles sqlNumber = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
			if (decimal.TryParse(text, sqlNumber, CultureInfo.InvariantCulture, out var result) || MoneyText.TryParse(text, out result))
			{
				return DailySalesPaymentPlan.Round(result);
			}
			throw new InvalidOperationException("قيمة المبلغ غير صالحة.");
		}

	}
}
