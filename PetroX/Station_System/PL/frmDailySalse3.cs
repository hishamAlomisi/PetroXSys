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
	public class frmDailySalse3 : dataAcess.BaseForm, IRecordPageHost, IHostedFormPermissions
	{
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

		private ReportDataSource rs = new ReportDataSource();

		public bool reallyAdd;

		private DataGridViewTextBoxEditingControl currentCell;

		private double deff1;

		private double currentVal;

		private double amount1;

		private double amanat;

		private int dgvRowIndex = -1;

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

		private string dailySalesPaymentPumpEditKey;

		private bool dailySalesPaymentPumpEdited;

		private string dailySalesPaymentSql;

		private string DailySalesPaymentKey => DailySalesPaymentInvoiceKey + ":currency:" + Convert.ToString(view.Currency.SelectedValue, CultureInfo.InvariantCulture);

		private string DailySalesPaymentInvoiceKey => beginInsert ? ("new:" + view.Number.Text) : ("entry:" + BillEntryID);

		private string DailySalesPaymentTotalSql => PaymentSqlNumber(dailySalesPaymentPlan.InvoiceTotal);

		private string DailySalesPaymentAllocatedSql => PaymentSqlNumber(dailySalesPaymentPlan.AllocatedTotal);

		private string DailySalesPaymentRemainingSql => PaymentSqlNumber(dailySalesPaymentPlan.Remaining);

		private decimal DailySalesPaymentExchangeRate => Convert.ToDecimal(dtCurrencies.Rows[view.Currency.SelectedIndex]["ExchangePrice"], CultureInfo.InvariantCulture);

		private string DailySalesPaymentInvoiceNoteSql => (view.Notes.Text ?? string.Empty).Replace("'", "''");

		public frmDailySalse3()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, () => ReloadHistory(this, EventArgs.Empty), dataGridViewX1);
			initalData();
			BindChoice(view.Filter.Mode, myData.cloneDataTable(dataClass.dtShowTypes), "theText", "thevalue");
			view.Filter.Date.IsEnabled=view.Filter.Mode.SelectedIndex==0;
			appliedMode=view.Filter.Mode.SelectedIndex;
			appliedDate=view.Filter.Date.Value;
			ready=true;
			view.New.IsEnabled = true;
		}

		private void refColumns()
		{
			dgvPumps.ClearSelection();
			if (dgvPumps.Columns.Count > 6)
			{
				for (int i = 0; i < dgvPumps.Columns.Count; i++)
				{
					dgvPumps.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
					dgvPumps.Columns[i].ReadOnly = true;
				}
				dgvPumps.Columns[6].ReadOnly = false;
				dgvPumps.Rows[dgvPumps.Rows.Count - 1].ReadOnly = true;
				dgvPumps.Rows[dgvPumps.Rows.Count - 1].Frozen = true;
				dgvPumps.Columns[4].ReadOnly = false;
			}
			dgvPumps.ClearSelection();
		}

		private void initalData()
		{
			dtAllAccounts = ReferenceData.Accounts("accounttype='فرعي'");
			BindAccounts(view.DifferenceAccount, myData.cloneDataTable(dtAllAccounts));
			view.DifferenceAccount.SelectName("");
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
			plan.Append(AccountCeilingPosting.ProposedLine("194", "@cost", "@cost*" + rate));
			plan.Append(AccountCeilingPosting.ProposedLine("179", "-@cost", "-(@cost*" + rate + ")"));
			plan.Append(AccountCeilingPosting.ProposedLine("171", "CONVERT(float," + DailySalesPaymentTotalSql + ")", "CONVERT(float," + DailySalesPaymentTotalSql + ")*" + rate));
			foreach (var posting in dailySalesPaymentPlan.GetAccountingPostings())
			{
				string value = "CONVERT(float," + posting.Amount.ToString("0.############################", CultureInfo.InvariantCulture) + ")";
				plan.Append(AccountCeilingPosting.ProposedLine(posting.AccountId.ToString(CultureInfo.InvariantCulture), value, value + "*CONVERT(float," + rate + ")"));
			}
			return plan.ToString();
		}

		private IEnumerable<DataGridViewRow> PostingPumpRows()
		{
			return dgvPumps.Rows.Cast<DataGridViewRow>().Take(dgvPumps.Rows.Count - 1).Where(row =>
			{
				string material = Convert.ToString(row.Cells["المادة"].FormattedValue);
				string reading = Convert.ToString(row.Cells["القراءة الحالية"].FormattedValue);
				string quantity = Convert.ToString(row.Cells["فارق القراءة"].FormattedValue).Trim();
				return row.Cells["المادة"].FormattedValue != null && !material.Contains("اجمالي")
					&& !string.IsNullOrWhiteSpace(reading) && quantity.Length > 0 && quantity != "0";
			});
		}

		private string BuildAutomaticInvoicePostingsSql(IReadOnlyList<DataGridViewRow> pumpRows)
		{
			var workers = pumpRows.ToLookup(row => QuickEntryPumpWorkers.ReadId(row.Cells["workerID"].Value),
				row => Convert.ToString(row.Cells[8].FormattedValue));
			var rows = pumpRows.Select(row => row.DataBoundItem).OfType<DataRowView>().Select(row => row.Row);
			string description = DailySalesPaymentSuggestionContext.BuildInvoicePostingNote(rows,
				ChoiceText(view.Currency), workers, view.Notes.Text);
			return DailySalesPaymentJournal.BuildInvoicePostingsSql(dailySalesPaymentPlan.InvoiceTotal,
				Convert.ToInt64(view.Currency.SelectedValue, CultureInfo.InvariantCulture), DailySalesPaymentExchangeRate,
				description, Convert.ToInt64(clsSettings.userID, CultureInfo.InvariantCulture), DateTime.Now);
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
			if (dgvPumps.Rows.Count <= 1)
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
			if (!ConfirmDailySalesPayments(isEdit))
			{
				return false;
			}
			var postingPumpRows = PostingPumpRows().ToArray();
			if (isEdit)
			{
				if (!checkLast("تعديل"))
				{
					return false;
				}
				allQuery = DailySalesPaymentJournal.ConcatSqlValues(new object[31]
				{
					"declare @EntryID as varchar(20),@st_EntryID as varchar(20),@docID as varchar(20),@saleAccountID as varchar(20),@buyPrice as float \r\nbegin\r\nset @EntryID=",
					BillEntryID,
					";\r\nset @st_EntryID=(select id from tblStation_Entries where entryID=@EntryID);\r\nset @docID=@st_EntryID;\r\nset @saleAccountID='171';\r\n\r\nupdate tblEntries set TheDate=",
					dataTypes.dataBaseDateFormat(view.InvoiceDate.Value),
					",Notes='",
					DailySalesPaymentInvoiceNoteSql,
					"',UserID=",
					clsSettings.userID,
					",EnterTime='",
					DateTime.Now.ToString(),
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
					(view.DifferenceAccount.SelectedAccount != null) ? view.DifferenceAccount.SelectedAccount?.Id : view.Account.SelectedAccount?.Id,
					",thetimeID=",
					view.Shift.SelectedValue,
					" where entryID=@EntryID;\r\n\r\ndelete from tblStation_EntriesDetails where EntryID=@EntryID;\r\ndelete from tblEntriesDetails where ParentID=@EntryID;\r\ndeclare @TankDailySaleRows table(rowOrder bigint identity(1,1),st_EntryID bigint,pumpID bigint,materialID bigint,perRead float,currentRead float,deff float,price float,totalAmount float,workerID bigint,amanat float);\r\nset @buyPrice=0;\r\n"
				});
				foreach (DataGridViewRow pumpRow in postingPumpRows)
				{
					if (pumpRow.Cells[8] == null || pumpRow.Cells[8].FormattedValue == null || pumpRow.Cells[8].FormattedValue.ToString().Trim() == "" || ((DataGridViewComboBoxCell)pumpRow.Cells[8]).Value == null || ((DataGridViewComboBoxCell)pumpRow.Cells[8]).Value.ToString() == "0")
					{
						msg.errorMsg("يجب تحديد العامل الخاص بالمضخة " + pumpRow.Cells[1].FormattedValue?.ToString() + " بشكل صحيح");
						return false;
					}
					string cost = (dataTypes.getDouble(pumpRow.Cells["lastPrice"].FormattedValue.ToString()) * dataTypes.getDouble(pumpRow.Cells["فارق القراءة"].FormattedValue.ToString())).ToString(CultureInfo.InvariantCulture);
					costs.AppendLine("SET @cost=@cost+convert(float," + cost + ");");
					allQuery = DailySalesPaymentJournal.ConcatSqlValues(new object[40]
					{
						allQuery,
						"\r\ninsert into tblStation_EntriesDetails (materialID,storageID,quitity,price,EntryID) values(",
						pumpRow.Cells["materialID"].FormattedValue.ToString(),
						",",
						pumpRow.Cells["storageID"].FormattedValue.ToString(),
						",-1*convert(float,",
						dataTypes.getDouble(pumpRow.Cells["فارق القراءة"].FormattedValue.ToString()),
						"),convert(float,",
						dataTypes.getDouble(pumpRow.Cells["lastPrice"].FormattedValue.ToString()),
						"),@EntryID);\r\n\r\nset @buyPrice=@buyPrice+convert(float,",
						cost,
						");\r\n\r\nif not exists((select * from tblMaterialsPrices where materialID=",
						pumpRow.Cells["materialID"].FormattedValue.ToString(),
						"))\r\nbegin\r\ninsert into tblMaterialsPrices (materialID,lastPrice) values(",
						pumpRow.Cells["materialID"].FormattedValue.ToString(),
						",convert(float,",
						dataTypes.getDouble(pumpRow.Cells["lastPrice"].FormattedValue.ToString()),
						"));\r\nend\r\nelse\r\nbegin\r\nupdate tblMaterialsPrices set lastPrice=convert(float,",
						dataTypes.getDouble(pumpRow.Cells["lastPrice"].FormattedValue.ToString()),
						") where materialID=",
						pumpRow.Cells["materialID"].FormattedValue.ToString(),
						";\r\n\r\nend\r\n\r\n\r\ninsert into @TankDailySaleRows values(@st_EntryID,",
						pumpRow.Cells["pumpID"].FormattedValue.ToString(),
						",",
						pumpRow.Cells["materialID"].FormattedValue.ToString(),
						",convert(float,",
						dataTypes.getDouble(pumpRow.Cells["القراءة السابقة"].FormattedValue.ToString()),
						"),convert(float,",
						dataTypes.getDouble(pumpRow.Cells["القراءة الحالية"].FormattedValue.ToString()),
						"),convert(float,",
						dataTypes.getDouble(pumpRow.Cells["فارق القراءة"].FormattedValue.ToString()),
						"),convert(float,",
						dataTypes.getDouble(pumpRow.Cells["سعر اللتر"].FormattedValue.ToString()),
						"),convert(float,",
						dataTypes.getDouble(pumpRow.Cells["القيمة"].FormattedValue.ToString()),
						"),",
						((DataGridViewComboBoxCell)pumpRow.Cells[8]).Value,
						",convert(float,",
						dataTypes.getDouble(pumpRow.Cells["amanat"].FormattedValue.ToString()),
						"));\r\n"
					});
				}
				allQuery += BuildAutomaticInvoicePostingsSql(postingPumpRows);
				allQuery = DailySalesEventsLockSql + allQuery;
				allQuery += ApplyDailySalesEditRowsSql;
				allQuery += BuildDailySalesPaymentSql();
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
				"declare @EntryID as varchar(20),@st_EntryID as varchar(20),@docID as varchar(20),@saleAccountID as varchar(20),@buyPrice as float\r\nbegin\r\nset @saleAccountID='171';\r\ninsert into tblEntries (EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear) values(0,0,'عمليات البيع اليومية',0,",
				dataTypes.dataBaseDateFormat(view.InvoiceDate.Value),
				",'",
				DailySalesPaymentInvoiceNoteSql,
				"',",
				clsSettings.userID,
				",1,0,'",
				DateTime.Now.ToString(),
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
				(view.DifferenceAccount.SelectedAccount != null) ? view.DifferenceAccount.SelectedAccount?.Id : view.Account.SelectedAccount?.Id,
				",",
				view.Shift.SelectedValue,
				");\r\n\r\nset @docID =(select top 1 id from tblStation_Entries where entryID=@EntryID order by id desc);\r\nupdate tblEntries set DocID=@docID,DocNumber=@docID,EntryNumber=@docID where id=@EntryID;\r\n\r\nset @st_EntryID=@docID;\r\nset @buyPrice=0;\r\n"
			});
			foreach (DataGridViewRow pumpRow in postingPumpRows)
			{
				if (pumpRow.Cells[8] == null || pumpRow.Cells[8].FormattedValue == null || pumpRow.Cells[8].FormattedValue.ToString().Trim() == "" || ((DataGridViewComboBoxCell)pumpRow.Cells[8]).Value == null || ((DataGridViewComboBoxCell)pumpRow.Cells[8]).Value.ToString() == "0")
				{
					msg.errorMsg("يجب تحديد العامل الخاص بالمضخة " + pumpRow.Cells[1].FormattedValue?.ToString() + " بشكل صحيح");
					return false;
				}
				string cost = (dataTypes.getDouble(pumpRow.Cells["lastPrice"].FormattedValue.ToString()) * dataTypes.getDouble(pumpRow.Cells["فارق القراءة"].FormattedValue.ToString())).ToString(CultureInfo.InvariantCulture);
				costs.AppendLine("SET @cost=@cost+convert(float," + cost + ");");
				allQuery = DailySalesPaymentJournal.ConcatSqlValues(new object[40]
				{
					allQuery,
					"\r\ninsert into tblStation_EntriesDetails (materialID,storageID,quitity,price,EntryID) values(",
					pumpRow.Cells["materialID"].FormattedValue.ToString(),
					",",
					pumpRow.Cells["storageID"].FormattedValue.ToString(),
					",-1*convert(float,",
					dataTypes.getDouble(pumpRow.Cells["فارق القراءة"].FormattedValue.ToString()),
					"),convert(float,",
					dataTypes.getDouble(pumpRow.Cells["lastPrice"].FormattedValue.ToString()),
					"),@EntryID);\r\n\r\nif not exists((select * from tblMaterialsPrices where materialID=",
					pumpRow.Cells["materialID"].FormattedValue.ToString(),
					"))\r\nbegin\r\ninsert into tblMaterialsPrices (materialID,lastPrice) values(",
					pumpRow.Cells["materialID"].FormattedValue.ToString(),
					",convert(float,",
					dataTypes.getDouble(pumpRow.Cells["lastPrice"].FormattedValue.ToString()),
					"));\r\nend\r\nelse\r\nbegin\r\nupdate tblMaterialsPrices set lastPrice=convert(float,",
					dataTypes.getDouble(pumpRow.Cells["lastPrice"].FormattedValue.ToString()),
					") where materialID=",
					pumpRow.Cells["materialID"].FormattedValue.ToString(),
					";\r\n\r\nend\r\n\r\nset @buyPrice=@buyPrice+convert(float,",
					cost,
					");\r\n\r\ninsert into tblStation_DailySalse (st_EntryID,pumpID,materialID,perRead,currentRead,deff,price,totalAmount,workerID,amanat) values(@st_EntryID,",
					pumpRow.Cells["pumpID"].FormattedValue.ToString(),
					",",
					pumpRow.Cells["materialID"].FormattedValue.ToString(),
					",convert(float,",
					dataTypes.getDouble(pumpRow.Cells["القراءة السابقة"].FormattedValue.ToString()),
					"),convert(float,",
					dataTypes.getDouble(pumpRow.Cells["القراءة الحالية"].FormattedValue.ToString()),
					"),convert(float,",
					dataTypes.getDouble(pumpRow.Cells["فارق القراءة"].FormattedValue.ToString()),
					"),convert(float,",
					dataTypes.getDouble(pumpRow.Cells["سعر اللتر"].FormattedValue.ToString()),
					"),convert(float,",
					dataTypes.getDouble(pumpRow.Cells["القيمة"].FormattedValue.ToString()),
					"),",
					((DataGridViewComboBoxCell)pumpRow.Cells[8]).Value,
					",convert(float,",
					dataTypes.getDouble(pumpRow.Cells["amanat"].FormattedValue.ToString()),
					"));\r\n"
				});
			}
			allQuery += BuildAutomaticInvoicePostingsSql(postingPumpRows);
			allQuery += BuildDailySalesPaymentSql();
			allQuery = allQuery + "update tblAmanatSpend set lastSellEntryID=@EntryID from tblAmanatStore where lastSellEntryID=0 and tblAmanatSpend.storeEntryID=tblAmanatStore.id and tblAmanatStore.theDate=" + dataTypes.dataBaseDateFormat(view.InvoiceDate.Value) + "; ";
			allQuery += "update tblPumps set currentRead=tblStation_DailySalse.currentRead from tblStation_DailySalse where \r\n tblStation_DailySalse.pumpID = tblPumps.id and tblStation_DailySalse.st_EntryID = (select top 1 st_EntryID from tblStation_DailySalse order by id desc);\r\n                end";
			string text2 = AccountCeilingPosting.RunBatch(DailySalesEventsLockSql + allQuery, 0, BuildCeilingPlan(costs));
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
			if (view.Worker.IsKeyboardFocusWithin)
			{
				if (view.Worker.SelectedIndex > 0)
				{
					view.DifferenceAccount.SelectName(ChoiceText(view.Worker));
				}
				getAllRows(view.Number.Text);
				hideColumns();
			}
		}

		private void getAllBills()
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			dtAllBills = Requests.getData("SELECT dbo.tblStation_Entries.id as [رقم الفاتورة], CONVERT(varchar(64), (CAST(abs(dbo.tblStation_Entries.billTotal) AS decimal(38,18)))) as [قيمة الفاتورة],  CONVERT(varchar(64), (CAST(abs(dbo.tblStation_Entries.payAmount) AS decimal(38,18)))) as[المدفوع], CONVERT(varchar(64), (CAST(abs(dbo.tblStation_Entries.PaidAmount) AS decimal(38,18)))) as[المتبقي], dbo.tblCurrencies.CurrencyName as [العملة], dbo.tblStation_Entries.pushType as[طريقة الدفع], \r\n                                  dbo.tblAccounts.AccountName as[الحساب], dbo.tblStation_Entries.note as[ملاحظات], dbo.tblEntries.TheDate as [التاريخ], dbo.tblUsers.UserName as[المستخدم], dbo.tblEntries.EnterTime as[وقت الادخال],workTime as [الوردية],dbo.tblEntries.ID as EntryID,differenceAccount.accountName as deffAccount,tblStation_Entries.pushAccountID,tblStation_Entries.deffAccountID\r\n            FROM         dbo.tblStation_Entries INNER JOIN\r\n                                  dbo.tblEntries ON dbo.tblStation_Entries.entryID = dbo.tblEntries.ID INNER JOIN\r\n                                  dbo.tblAccounts ON dbo.tblStation_Entries.pushAccountID = dbo.tblAccounts.ID INNER JOIN\r\n                                  dbo.tblCurrencies ON dbo.tblStation_Entries.currencyID = dbo.tblCurrencies.ID INNER JOIN\r\n                                  dbo.tblUsers ON dbo.tblEntries.UserID = dbo.tblUsers.ID INNER JOIN dbo.tblAccounts AS differenceAccount on tblStation_Entries.deffAccountID=differenceAccount.id inner join tblWorkTimes on tblStation_Entries.thetimeID=tblWorkTimes.id " + (view.Filter.Mode.SelectedIndex==0 ? (" where dbo.tblEntries.thedate=" + dataTypes.dataBaseDateFormat(view.Filter.Date.Value)) : ""));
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
			return "select * from (\r\nselect convert(varchar,ROW_NUMBER() OVER (ORDER BY tblPumps.pumpName ASC,tblPumps.id ASC,tblMaterials.id asc)) AS [رقم],dbo.tblPumps.pumpName as المضخة\r\n,materialName as [المادة],CONVERT(varchar(64), (CAST(abs((select case when count(tblStation_DailySalse.pumpID)>0 then max(tblStation_DailySalse.currentRead) else tblPumps.currentRead end from tblStation_DailySalse where tblStation_DailySalse.pumpID=tblPumps.id and tblStation_DailySalse.materialID=tblPumps.materialID)) AS decimal(38,18)))) as [القراءة السابقة]\r\n,'' as [القراءة الحالية],'' as[فارق القراءة],CONVERT(varchar(64), (CAST(abs(tblMaterials.materialPrice) AS decimal(38,18)))) as [سعر اللتر],'' as [القيمة],convert(bigint,pumpWorker.workerID) as[اسم العامل],convert(varchar," + st_EntryIDs + ") as st_EntryID,tblPumps.id as [pumpID],tblMaterials.id as materialID,convert(bigint,pumpWorker.workerID) as workerID,tblMaterials.storageID ,(select case when count(materialID)>0 then case when sum(quitity)>0 then sum(quitity*price)/sum(quitity) else (select lastPrice from tblMaterialsPrices where materialID=tblMaterials.id) end else (select lastPrice from tblMaterialsPrices where materialID=tblMaterials.id) end from tblStation_EntriesDetails where materialID=tblMaterials.id) as lastPrice,abs((select case when count(quantity)>0 then sum(quantity) else 0 end from tblAmanatStore as st,tblAmanatSpend as sp where sp.storeEntryID=st.id and st.thedate=" + dataTypes.dataBaseDateFormat(invoiceDate) + " and sp.pumpID=tblPumps.id and st.materialID=tblMaterials.id and lastSellEntryID=0)) as amanat,'' as [الاجمالي]\r\nfrom tblPumps INNER JOIN tblMaterials ON tblPumps.materialID=tblMaterials.id\r\nCROSS APPLY (SELECT TOP (1) w.id AS workerID FROM tblWorkersMaterials AS wm INNER JOIN tblWorkers AS w ON w.id=wm.workerID WHERE wm.pumpID=tblPumps.id ORDER BY w.id) AS pumpWorker\r\nUNION all\r\nselect convert(varchar,max(tblPumps.id) +" + st_EntryIDs + ") AS[رقم], '' as المضخة\r\n, 'اجمالي ال' + materialName as [المادة],'' as [القراءة السابقة]\r\n, '' as [القراءة الحالية], '' as[فارق القراءة],CONVERT(varchar(64), (CAST(abs(tblMaterials.materialPrice) AS decimal(38,18))))  as [سعر اللتر], '' as [القيمة], 0 as[اسم العامل], convert(varchar," + st_EntryIDs + ") as st_EntryID, 0 as [pumpID], tblMaterials.id as materialID, 0 as workerID, 0 as storageID, 0 as lastPrice,abs((select case when count(quantity)>0 then sum(quantity) else 0 end from tblAmanatStore as st,tblAmanatSpend as sp where sp.storeEntryID=st.id and st.thedate=" + dataTypes.dataBaseDateFormat(invoiceDate) + " and st.materialID=tblMaterials.id and lastSellEntryID=0)) as amanat ,'' as [الاجمالي]\r\nfrom tblPumps INNER JOIN tblMaterials ON tblPumps.materialID=tblMaterials.id\r\nwhere EXISTS (SELECT 1 FROM tblWorkersMaterials AS wm INNER JOIN tblWorkers AS w ON w.id=wm.workerID WHERE wm.pumpID=tblPumps.id) group by tblPumps.materialID, tblMaterials.id, materialName,materialPrice\r\nUNION all\r\nselect convert(varchar,(select case when count(tblStation_DailySalse.PumpID)>0 then  max(tblStation_DailySalse.PumpID)+1000 else 1500 end from tblStation_DailySalse)+" + st_EntryIDs + "+3) AS [رقم],'' as المضخة\r\n,'اجمالي الكل'   as [المادة],'' [القراءة السابقة]\r\n,'' as [القراءة الحالية],'' as[فارق القراءة],\r\n'' as [سعر اللتر],CONVERT(varchar(64), (CAST(0 AS decimal(38,18)))) as [القيمة],0 as[اسم العامل],convert(varchar," + st_EntryIDs + ") as st_EntryID,0 as [pumpID],0 as materialID,0 as workerID,0 as storageID ,0 as lastPrice,0 as amanat,'' as [الاجمالي]\r\n) as a\r\norder by convert(bigint,[رقم])\r\n";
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
					long selected = QuickEntryPumpWorkers.ReadId(row.Cells[8].Value);
					DataTable options = QuickEntryPumpWorkers.CreateOptions(dtPumpWorkerAssignments, dtCellWorkers,
						QuickEntryPumpWorkers.ReadId(row.Cells["pumpID"].Value), selected,
						view.Number.Text != newInvoiceNumber);
					if (!options.Rows.Cast<DataRow>().Any(option => QuickEntryPumpWorkers.ReadId(option["id"]) == selected))
						selected = options.Rows.Count > 0 ? (long)options.Rows[0]["id"] : 0;
					var cell = new DataGridViewComboBoxCell
					{
						DataSource = options, DisplayMember = "workerName", ValueMember = "id", ValueType = typeof(long),
						DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox, FlatStyle = FlatStyle.Flat
					};
					row.Cells[8] = cell;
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
			long selected = QuickEntryPumpWorkers.ReadId(row.Cells[8].Value);
			if (QuickEntryPumpWorkers.ReadId(row.Cells["workerID"].Value) != selected) row.Cells["workerID"].Value = selected;
		}

		private void dgvPumps_WorkerValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			if (!configuringPumpWorkers && e.RowIndex >= 0 && e.ColumnIndex == 8)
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
			return "select * from(\r\nselect convert(varchar,ROW_NUMBER() OVER (PARTITION by tblStation_DailySalse.st_EntryID ORDER BY tblPumps.pumpName ASC,tblStation_DailySalse.id ASC,tblMaterials.id asc )) AS [رقم],dbo.tblPumps.pumpName as المضخة\r\n,materialName as [المادة],CONVERT(varchar(64), (CAST(abs(tblStation_DailySalse.perRead) AS decimal(38,18)))) [القراءة السابقة]\r\n,CONVERT(varchar(64), (CAST(abs(tblStation_DailySalse.currentRead) AS decimal(38,18)))) as [القراءة الحالية],CONVERT(varchar(64), (CAST(tblStation_DailySalse.deff AS decimal(38,18)))) as[فارق القراءة],CONVERT(varchar(64), (CAST(abs(tblStation_DailySalse.price) AS decimal(38,18)))) as [سعر اللتر],CONVERT(varchar(64), (CAST(abs(tblStation_DailySalse.totalAmount) AS decimal(38,18)))) as [القيمة],convert(bigint,tblStation_DailySalse.workerID) as[اسم العامل],convert(varchar,st_EntryID) as st_EntryID,tblPumps.id as [pumpID],tblMaterials.id as materialID,convert(bigint,tblStation_DailySalse.workerID) as workerID,tblMaterials.storageID ,(select avg(price) from tblStation_EntriesDetails where EntryID=tblStation_Entries.EntryId and materialID=tblMaterials.id) as lastPrice,tblStation_DailySalse.amanat as amanat,CONVERT(varchar(64), (CAST(tblStation_DailySalse.amanat+tblStation_DailySalse.deff AS decimal(38,18)))) as [الاجمالي]\r\nfrom tblEntries,tblPumps,tblMaterials,tblStation_DailySalse,tblStation_Entries\r\nwhere tblStation_Entries.entryID=tblEntries.id and tblStation_DailySalse.materialID=tblMaterials.id and tblStation_DailySalse.pumpID=tblPumps.id and tblStation_DailySalse.st_EntryID=tblStation_Entries.id " + (filterDate ? (" and tblEntries.thedate=" + dataTypes.dataBaseDateFormat(showDate)) : "") + "\r\nUNION all\r\nselect convert(varchar,max(tblStation_DailySalse.PumpID)+st_EntryID) AS [رقم],'' as المضخة\r\n,'اجمالي ال' + materialName  as [المادة],'' [القراءة السابقة]\r\n,'' as [القراءة الحالية],CONVERT(varchar(64), (CAST(sum(tblStation_DailySalse.deff) AS decimal(38,18)))) as[فارق القراءة],CONVERT(varchar(64), (CAST((case when sum(totalAmount)<>0 and sum(tblStation_DailySalse.deff)<>0 then sum(totalAmount)/sum(tblStation_DailySalse.deff) else 0 end) AS decimal(38,18)))) as [سعر اللتر],CONVERT(varchar(64), (CAST(sum(totalAmount) AS decimal(38,18)))) as [القيمة],0 as[اسم العامل],convert(varchar,st_EntryID)  as st_EntryID,0 as [pumpID],tblMaterials.id as materialID,0 as workerID,tblMaterials.storageID ,0 as lastPrice,sum(tblStation_DailySalse.amanat) as amanat,CONVERT(varchar(64), (CAST(sum(tblStation_DailySalse.amanat+tblStation_DailySalse.deff) AS decimal(38,18)))) as [الاجمالي]\r\nfrom tblEntries,tblMaterials,tblStation_DailySalse,tblStation_Entries\r\nwhere  tblStation_Entries.entryID=tblEntries.id and tblStation_DailySalse.materialID=tblMaterials.id \r\nand tblStation_DailySalse.st_EntryID=tblStation_Entries.id " + (filterDate ? (" and tblEntries.thedate=" + dataTypes.dataBaseDateFormat(showDate)) : "") + "\r\ngroup by tblMaterials.id,materialName,storageID,st_EntryID\r\nUNION all\r\nselect convert(varchar,(case when count(tblStation_DailySalse.PumpID)>0 then max(tblStation_DailySalse.PumpID)+1000 else 1500 end)+st_EntryID+3) AS [رقم],'' as المضخة\r\n,'اجمالي الكل'   as [المادة],'' [القراءة السابقة]\r\n,'' as [القراءة الحالية],'' as[فارق القراءة],\r\n'' as [سعر اللتر],CONVERT(varchar(64), (CAST(sum(totalAmount) AS decimal(38,18)))) as [القيمة],0 as[اسم العامل],convert(varchar,st_EntryID)  as st_EntryID,0 as [pumpID],0 as materialID,0 as workerID,0 as storageID ,0 as lastPrice,0 as amanat,'' as [الاجمالي]\r\nfrom tblStation_DailySalse,tblStation_Entries,tblEntries\r\nwhere tblStation_Entries.entryID=tblEntries.id and tblStation_DailySalse.st_EntryID=tblStation_Entries.id " + (filterDate ? (" and tblEntries.thedate=" + dataTypes.dataBaseDateFormat(showDate)) : "") + "\r\ngroup by st_EntryID) as a\r\norder by convert(bigint,[رقم])\r\n\r\n ";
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
					dgvPumps.Columns[8].ReadOnly = false;
					dgvPumps.Columns[8].Width = 150;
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
				view.Account,view.Notes,view.Save,view.Cancel,view.Worker,view.Material}) input.IsEnabled=enable;
		}

		private void buttonX1_Click(object sender, EventArgs e)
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
				string text = Requests.setDataWithTransaction(DailySalesEventsLockSql + "if (select count(distinct st_entryID) from tblStation_DailySalse)>1\r\nbegin\r\ndelete from tblEntries where id = " + BillEntryID + ";\r\n                    update tblPumps set currentRead = tblStation_DailySalse.currentRead from tblStation_DailySalse where\r\n                       tblStation_DailySalse.pumpID = tblPumps.id and tblStation_DailySalse.st_EntryID = (select top 1 st_EntryID from tblStation_DailySalse order by id desc);\r\n end else\r\n begin\r\n update tblPumps set currentRead = tblPumps.currentRead - tblStation_DailySalse.deff from tblStation_DailySalse where\r\n     tblStation_DailySalse.pumpID = tblPumps.id and tblStation_DailySalse.st_EntryID = (select top 1 st_EntryID from tblStation_DailySalse order by id desc);\r\n delete from tblEntries where id = " + BillEntryID + ";\r\n                    end\r\n ");
				if (!text.ToLower().Contains("ok"))
				{
					msg.errorMsg(text);
					return;
				}
			}
			if (Requests.getData("select storeEntryID from tblAmanatSpend where lastSellEntryID=" + BillEntryID).Rows.Count > 0)
			{
				if (msg.questionWarningMsg("تم الغاء الفاتورة بنجاح\nهل ترغب في الغاء سندات الصرف من الامانات الخاص بهذه الفاتورة"))
				{
					Requests.setDataWithTransaction("delete from tblAmanatStore where id=(select storeEntryID from tblAmanatSpend where lastSellEntryID=" + BillEntryID + ");");
				}
				else
				{
					Requests.setDataWithTransaction("update tblAmanatSpend set lastSellEntryID=0 where lastSellEntryID=" + BillEntryID + ";");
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
			msg.infMsg();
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

		private void cmbPaidAccount_SelectedIndexChanged(object sender, EventArgs e)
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
				view.DifferenceAccount.SelectId(dataGridViewX1.CurrentRow.Cells["deffAccountID"].Value);
				enableCol(enable: true);
				view.Total.SetNumber(ReadDailySalesPaymentNumber(Convert.ToString(dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["قيمة الفاتورة"].Value)));
				view.Paid.SetNumber(ReadDailySalesPaymentNumber(Convert.ToString(dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["المدفوع"].Value)));
				SelectText(view.PaymentType, dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["طريقة الدفع"].Value.ToString());
				SelectText(view.Currency, dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["العملة"].Value.ToString());
				if(view.PaymentType.SelectedIndex>1) BindAccounts(view.Account,dtAllAccounts);
				view.Account.SelectId(dataGridViewX1.CurrentRow.Cells["pushAccountID"].Value);
				view.Notes.Text = dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["ملاحظات"].Value.ToString();
				view.InvoiceDate.Value = getDateVaule(dataGridViewX1.Rows[dataGridViewX1.CurrentCell.RowIndex].Cells["التاريخ"].Value);
				if (dgvPumps.Rows.Count <= 1 && view.Number.Text.Trim() != "")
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
				view.DifferenceAccount.SelectName("");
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
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			long entryId = SavedEntryId(rowIndex);
			if (entryId == 0) return;
			try
			{
				var accounts = DailySalesPaymentAccountCatalog.FromDataTable(dtAllAccounts);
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
			return new DailySalesPaymentReport(invoiceNumber, Convert.ToDateTime(invoice["TheDate"], CultureInfo.InvariantCulture),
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
				view.DifferenceAccount.IsEnabled=false;
				dataGridViewX1.ClearSelection();
			}
			finally { restoringFilter=false; }
		}

		private void buttonX7_Click_1(object sender, EventArgs e)
		{
			if (!view.InvoiceDate.TryCommit()) return;
			printSelected();
		}

		private void printSelected()
		{
			if (dgvPumps.Rows.Count <= 1)
			{
				return;
			}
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
						param11 = DateTime.Now.ToString(),
						param12 = view.Notes.Text,
						param13 = view.DifferenceAccount.Editor.Text,
						param14 = DailySalesPaymentAccountReportText(),
						param15 = dataTypes.FormatNumber(dataTypes.getDouble(view.Remaining.Text)),
						param16 = dataTypes.FormatNumber(dataTypes.getDouble(view.Paid.Text)),
						param18 = dataTypes.FormatNumber(dataTypes.getDouble(view.Total.Text)),
						param19 = view.InvoiceDate.Value.Date.ToString(),
						param20 = view.Number.Text,
						param17 = ((getDgvRowValue(dataGridViewRow.Cells["amanat"]) != "") ? dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells["amanat"]))) : ""),
						param9 = dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells["amanat"])) + dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[5])))
					};
					list.Add(item);
				}
			}
			rs.Value = list;
			rs.Name = "DataSet1";
			frmShowReport frmShowReport = new frmShowReport("");
			frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
			frmShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
			frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System.PL.stationSystem.reports.rpt_saleBill.rdlc";
			frmShowReport.reportViewer1.LocalReport.Refresh();
			frmShowReport.Show();
		}

		private void frmDailySalse3_Load_1(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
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
			MarkDailySalesPaymentPumpEdit();
			if (dgvRowIndex < dgvPumps.Rows.Count - 1 && dgvRowIndex >= 0)
			{
				amount1 = (deff1 = (currentVal = (amanat = 0.0)));
				if (dgvPumps.Rows[dgvRowIndex].Cells[4].FormattedValue != null && dgvPumps.Rows[dgvRowIndex].Cells[4].FormattedValue.ToString().Trim() != "" && dgvPumps.Rows[dgvRowIndex].Cells[4].FormattedValue.ToString().Trim() != "0")
				{
					currentVal = dataTypes.getDouble(dgvPumps.Rows[dgvRowIndex].Cells[4].FormattedValue.ToString());
					amanat = dataTypes.getDouble((dgvPumps.Rows[dgvRowIndex].Cells["amanat"].FormattedValue ?? "0").ToString());
					deff1 = currentVal - dataTypes.getDouble(dgvPumps.Rows[dgvRowIndex].Cells[3].FormattedValue.ToString());
					deff1 -= amanat;
					dgvPumps.Rows[dgvRowIndex].Cells[5].Value = dataTypes.FormatNumber(deff1);
					dgvPumps.Rows[dgvRowIndex].Cells["الاجمالي"].Value = dataTypes.FormatNumber(deff1 + amanat);
				}
				else
				{
					dgvPumps.Rows[dgvRowIndex].Cells[4].Value = "";
					dgvPumps.Rows[dgvRowIndex].Cells[5].Value = "";
					dgvPumps.Rows[dgvRowIndex].Cells["الاجمالي"].Value = "";
				}
				if (dgvPumps.Rows[dgvRowIndex].Cells[6].FormattedValue != null && dgvPumps.Rows[dgvRowIndex].Cells[6].FormattedValue.ToString().Trim() != "" && dgvPumps.Rows[dgvRowIndex].Cells[6].FormattedValue.ToString().Trim() != "0" && deff1 != 0.0)
				{
					amount1 = deff1 * dataTypes.getDouble(dgvPumps.Rows[dgvRowIndex].Cells[6].FormattedValue.ToString());
					dgvPumps.Rows[dgvRowIndex].Cells[7].Value = dataTypes.FormatNumber(amount1);
				}
				else
				{
					dgvPumps.Rows[dgvRowIndex].Cells[7].Value = "";
				}
			}
			calcTotal();
		}

		private void calcTotal()
		{
			materialTotals?.Update(dgvPumps);
			if (dgvPumps.Rows.Count <= 1)
			{
				return;
			}
			(from DataGridViewRow row in dgvPumps.Rows
				where row.Cells["lastPrice"].FormattedValue != null && row.Cells["lastPrice"].FormattedValue.ToString().Trim() != "" && row.Cells["lastPrice"].FormattedValue.ToString().Trim() != "0"
				select row.Cells["lastPrice"].Value = Math.Round(dataTypes.getDouble(row.Cells["lastPrice"].FormattedValue.ToString().Trim()), 3).ToString()).Count();
			IEnumerable<DataGridViewRow> enumerable = from DataGridViewRow row in dgvPumps.Rows
				where row.Cells[2].FormattedValue != null && row.Cells[2].FormattedValue.ToString().Contains("اجمالي الكل") && row.Cells[2].FormattedValue.ToString().Trim() != ""
				select row;
			if (enumerable != null && enumerable.Count() > 0)
			{
				int index = enumerable.First().Index;
				int i;
				for (i = 0; i < dgvPumps.Rows.Count - 1; i++)
				{
					if (dgvPumps.Rows[i].Cells[2].FormattedValue != null && dgvPumps.Rows[i].Cells[2].FormattedValue.ToString().Contains("اجمالي") && !dgvPumps.Rows[i].Cells[2].FormattedValue.ToString().Contains("اجمالي الكل"))
					{
						dgvPumps.Rows[i].Cells[5].Value = dataTypes.FormatNumber((from DataGridViewRow row in dgvPumps.Rows
							where !row.Cells[2].FormattedValue.ToString().Contains("اجمالي") && row.Cells[5].FormattedValue != null && row.Cells[5].FormattedValue.ToString().Trim() != "" && row.Cells["materialID"].FormattedValue.ToString() == dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString()
							select dataTypes.getDouble(row.Cells[5].FormattedValue.ToString())).Sum());
						dgvPumps.Rows[i].Cells[7].Value = dataTypes.FormatNumber((from DataGridViewRow row in dgvPumps.Rows
							where !row.Cells[2].FormattedValue.ToString().Contains("اجمالي") && row.Cells[7].FormattedValue != null && row.Cells[7].FormattedValue.ToString().Trim() != "" && row.Cells["materialID"].FormattedValue.ToString() == dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString()
							select dataTypes.getDouble(row.Cells[7].FormattedValue.ToString())).Sum());
						dgvPumps.Rows[i].Cells["amanat"].Value = dataTypes.FormatNumber((from DataGridViewRow row in dgvPumps.Rows
							where !row.Cells[2].FormattedValue.ToString().Contains("اجمالي") && row.Cells["amanat"].FormattedValue != null && row.Cells["amanat"].FormattedValue.ToString().Trim() != "" && row.Cells["materialID"].FormattedValue.ToString() == dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString()
							select dataTypes.getDouble(row.Cells["amanat"].FormattedValue.ToString())).Sum());
						dgvPumps.Rows[i].Cells["الاجمالي"].Value = dataTypes.FormatNumber((from DataGridViewRow row in dgvPumps.Rows
							where !row.Cells[2].FormattedValue.ToString().Contains("اجمالي") && row.Cells["الاجمالي"].FormattedValue != null && row.Cells["الاجمالي"].FormattedValue.ToString().Trim() != "" && row.Cells["materialID"].FormattedValue.ToString() == dgvPumps.Rows[i].Cells["materialID"].FormattedValue.ToString()
							select dataTypes.getDouble(row.Cells["الاجمالي"].FormattedValue.ToString())).Sum());
					}
				}
				dgvPumps.Rows[index].Cells[7].Value = dataTypes.FormatNumber((from DataGridViewRow row in dgvPumps.Rows
					where !row.Cells[2].FormattedValue.ToString().Contains("اجمالي") && row.Cells[7].FormattedValue != null && row.Cells[7].FormattedValue.ToString().Trim() != ""
					select dataTypes.getDouble(row.Cells[7].FormattedValue.ToString())).Sum());
				view.Total.Text = ((dgvPumps.Rows[index].Cells[7].FormattedValue != null && dgvPumps.Rows[index].Cells[7].FormattedValue.ToString() != "") ? dataTypes.FormatNumber(dataTypes.getDouble(dgvPumps.Rows[index].Cells[7].FormattedValue.ToString())) : "0");
				view.Save.IsEnabled = view.Total.Text.Trim() != "0" && view.Total.Text.Trim() != "";
			}
			else
			{
				view.Total.Text = "0";
				view.Save.IsEnabled = view.Total.Text.Trim() != "0" && view.Total.Text.Trim() != "";
			}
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
			dgvRowIndex = dgvPumps.CurrentCell.RowIndex;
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
				dgvPumps.DataSource = QuickEntryPumpWorkers.FilterRows(dtBillRows, theNumber,
					view.Worker.SelectedIndex > 0 ? QuickEntryPumpWorkers.ReadId(view.Worker.SelectedValue) : 0,
					view.Material.SelectedIndex > 0 ? QuickEntryPumpWorkers.ReadId(view.Material.SelectedValue) : 0,
					theNumber == newInvoiceNumber, dtPumpWorkerAssignments);
				materialTotals?.Update(dgvPumps);
				if (dgvPumps.Columns.Count > 1)
				{
					DataGridViewCellStyle defaultCellStyle = dgvPumps.Columns[4].DefaultCellStyle;
					Color backColor = (dgvPumps.Columns[6].DefaultCellStyle.BackColor = Color.FromArgb(235,245,255));
					defaultCellStyle.BackColor = backColor;
					if (dgvPumps.Rows.Count > 0) dgvPumps.Rows[dgvPumps.Rows.Count - 1].ReadOnly = true;
				}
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
			view.DifferenceAccount.IsEnabled=total!=paid;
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
			view.DifferenceAccount.IsEnabled=false;
			view.Worker.SelectionChanged+=cmbWorker_SelectedIndexChanged;
			view.Material.SelectionChanged+=cmbMaterial_SelectedIndexChanged;
			view.PaymentType.SelectionChanged+=txtPushType_SelectedIndexChanged;
			view.Currency.SelectionChanged+=cmbCurrencies_SelectedIndexChanged;
			view.Account.SelectionChanged+=txtAccount_SelectedIndexChanged;
			view.DifferenceAccount.SelectionChanged+=cmbPaidAccount_SelectedIndexChanged;
			view.Notes.TextChanged+=txtNote_TextChanged;
			view.Paid.GotKeyboardFocus+=txtPayAmount_Enter;
			view.Paid.TextChanged+=txtPayAmount_TextChanged;
			view.Total.TextChanged+=txtPayAmount_TextChanged;
			view.Filter.Mode.SelectionChanged+=ReloadHistory;
			view.Filter.Date.ValueChanged+=ReloadHistory;
			view.Refresh.Click+=ReloadHistory;
			Load+=frmDailySalse3_Load_1;
		}

		void IHostedFormPermissions.ApplyRestrictedControls(ICollection<string> names) => view.ApplyRestrictedControls(names);

		private void MarkDailySalesPaymentPumpEdit()
		{
			dailySalesPaymentPumpEditKey = DailySalesPaymentInvoiceKey;
			dailySalesPaymentPumpEdited = true;
		}

		private void ResetDailySalesPaymentState()
		{
			dailySalesPaymentPlan = null;
			dailySalesPaymentPlanKey = null;
			dailySalesPaymentPumpEdited = false;
			dailySalesPaymentPumpEditKey = null;
			dailySalesPaymentSql = null;
		}

		private bool ConfirmDailySalesPayments(bool isEdit)
		{
			
			object selectedValue = view.DifferenceAccount.SelectedAccount?.Id;
			try
			{
				List<DailySalesPaymentAccount> list = DailySalesPaymentAccountCatalog.FromDataTable(dtAllAccounts);
				List<DailySalesPaymentAccount> cash = DailySalesPaymentAccountCatalog.Filter(list, DailySalesPaymentKind.Cash);
				List<DailySalesPaymentAccount> bank = DailySalesPaymentAccountCatalog.Filter(list, DailySalesPaymentKind.Bank);
				List<DailySalesPaymentAccount> credit = DailySalesPaymentAccountCatalog.Filter(list, DailySalesPaymentKind.Credit);
				List<DailySalesPaymentAccount> difference = DailySalesPaymentAccountCatalog.DifferenceAccounts(list);
				decimal invoiceTotal = (view.Total.TryNumber(out var exactAmount) ? exactAmount : 0m);
				DailySalesPaymentPlan dailySalesPaymentPlan = GetDailySalesPaymentPlan(isEdit, list, invoiceTotal);
				bool flag = dailySalesPaymentPumpEdited && dailySalesPaymentPumpEditKey == DailySalesPaymentInvoiceKey;
				if (!isEdit || flag)
				{
					dailySalesPaymentPlan.InvoiceTotal = invoiceTotal;
				}
				using (frmDailySalesPayment frmDailySalesPayment2 = new frmDailySalesPayment(dailySalesPaymentPlan, cash, bank, credit, difference))
				{
					frmDailySalesPayment2.AmountHintCurrency = ChoiceText(view.Currency);
					frmDailySalesPayment2.PaymentSuggestions = DailySalesPaymentSuggestionContext.FromRows(dgvPumps.DataSource as DataTable, frmDailySalesPayment2.AmountHintCurrency, dtWorkers);
					frmDailySalesPayment2.DifferenceAccountChanged = delegate(long? id)
					{
						SetOriginalDailySalesDifferenceAccount(id);
					};
					if (frmDailySalesPayment2.ShowDialog(this) != DialogResult.OK)
					{
						view.DifferenceAccount.SelectId(selectedValue);
						return false;
					}
					dailySalesPaymentPlan = frmDailySalesPayment2.PaymentPlan.Clone();
				}
				string text = dailySalesPaymentPlan.Validate(cash, bank, credit, difference);
				if (text.Length != 0)
				{
					throw new InvalidOperationException(text);
				}
				string text2 = PrepareDailySalesPaymentSql(dailySalesPaymentPlan);
				ApplyDailySalesPaymentPlan(dailySalesPaymentPlan);
				this.dailySalesPaymentPlan = dailySalesPaymentPlan.Clone();
				dailySalesPaymentPlanKey = DailySalesPaymentKey;
				dailySalesPaymentSql = text2;
				if (isEdit)
				{
					reallyEdit = true;
				}
				return true;
			}
			catch (Exception ex)
			{
				view.DifferenceAccount.SelectId(selectedValue);
				MessageBox.Show(this, ex.Message, "تعذر تجهيز توزيع الدفع", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return false;
			}
		}

		private DailySalesPaymentPlan GetDailySalesPaymentPlan(bool isEdit, List<DailySalesPaymentAccount> accounts, decimal invoiceTotal)
		{
			if (this.dailySalesPaymentPlan != null && dailySalesPaymentPlanKey == DailySalesPaymentKey)
			{
				return this.dailySalesPaymentPlan.Clone();
			}
			if (isEdit && long.TryParse(BillEntryID, out var result) && result > 0)
			{
				return LoadDailySalesSavedPayments(result, accounts);
			}
			DailySalesPaymentPlan dailySalesPaymentPlan = new DailySalesPaymentPlan(invoiceTotal)
			{
				DifferenceAccountId = SelectedDailySalesAccountId(view.DifferenceAccount.SelectedAccount?.Id)
			};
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

		private DailySalesPaymentPlan LoadDailySalesSavedPayments(long entryId, List<DailySalesPaymentAccount> accounts)
		{
			using var connection = TankRepository.OpenConnection();
			using var transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
			var plan = LoadDailySalesSavedPayments(connection, transaction, entryId, accounts, out _);
			transaction.Commit();
			return plan;
		}

		private static DailySalesPaymentPlan LoadDailySalesSavedPayments(SqlConnection connection, SqlTransaction transaction,
			long entryId, List<DailySalesPaymentAccount> accounts, out DataRow invoice)
		{
			using var header = new DataTable();
			using (var command = BranchDatabase.ReadCommand(@"SELECT s.id,s.note,s.billTotal,s.currencyID,s.pushType,s.deffAccountID,e.TheDate,c.CurrencyName
FROM dbo.tblStation_Entries s JOIN dbo.tblEntries e ON e.ID=s.entryID
LEFT JOIN dbo.tblCurrencies c ON c.ID=s.currencyID
WHERE s.entryID=@entry", connection, transaction))
			{
				command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
				using var reader = command.ExecuteReader();
				header.Load(reader);
			}
			if (header.Rows.Count != 1)
				throw new InvalidOperationException("تعذر قراءة بيانات الفاتورة الأصلية.");

			invoice = header.Rows[0];
			long currencyId = Convert.ToInt64(invoice["currencyID"], CultureInfo.InvariantCulture);
			bool hasPaymentMetadata;
			using (var check = new SqlCommand("SELECT OBJECT_ID(N'dbo.tblDailySalesPaymentDetails', N'U')", connection, transaction))
				hasPaymentMetadata = check.ExecuteScalar() != DBNull.Value;
			string metadata = hasPaymentMetadata ? ",p.PaymentKind,p.LineNote" : "";
			string join = hasPaymentMetadata ? " LEFT JOIN " + DailySalesPaymentJournal.PaymentDetailsTable + " p ON p.DetailID=d.ID" : "";
			using var entries = new DataTable();
			using (var command = BranchDatabase.ReadCommand("SELECT d.AccountID,d.Amount,d.Notes" + metadata +
				" FROM dbo.tblEntriesDetails d" + join + " WHERE d.ParentID=@entry AND d.CurrencyID=@currency ORDER BY d.ID", connection, transaction))
			{
				command.Parameters.Add("@entry", SqlDbType.BigInt).Value = entryId;
				command.Parameters.Add("@currency", SqlDbType.BigInt).Value = currencyId;
				using var reader = command.ExecuteReader();
				entries.Load(reader);
			}
			return DailySalesPaymentJournal.Restore(Convert.ToDecimal(invoice["billTotal"], CultureInfo.InvariantCulture), entries, accounts,
				Convert.ToString(invoice["pushType"], CultureInfo.InvariantCulture), SelectedDailySalesAccountId(invoice["deffAccountID"]),
				Convert.ToString(invoice["note"], CultureInfo.InvariantCulture), Convert.ToString(invoice["id"], CultureInfo.InvariantCulture));
		}

		private void ApplyDailySalesPaymentPlan(DailySalesPaymentPlan plan)
		{
			long id = plan.GetAggregatedLines().FirstOrDefault()?.AccountId ?? plan.DifferenceAccountId.Value;
			EnsureDailySalesPaymentTypes();
			int num = plan.Lines.Select((DailySalesPaymentLine l) => l.Kind).Distinct().Count();
			string text = ((num > 1) ? "تدفيع متعدد" : ((plan.Lines.Count == 0) ? "تسوية فرق" : ((plan.Lines[0].Kind == DailySalesPaymentKind.Bank) ? "محافظ وبنوك" : null)));
			if (text != null)
			{
				view.PaymentType.SelectedValue = text;
			}
			else
			{
				view.PaymentType.SelectedIndex = ((plan.Lines[0].Kind == DailySalesPaymentKind.Credit) ? 1 : 0);
			}
			BindAccounts(view.Account, dtAllAccounts.Copy());
			view.Account.SelectId(id);
			if (view.Account.SelectedAccount == null)
			{
				throw new InvalidOperationException("حساب توزيع الدفع غير موجود في دليل الحسابات الحالي.");
			}
			view.Total.SetNumber(plan.InvoiceTotal);
			view.Paid.SetNumber(plan.AllocatedTotal);
			view.Remaining.SetNumber(plan.Remaining);
			SetOriginalDailySalesDifferenceAccount(plan.DifferenceAccountId);
			view.DifferenceAccount.IsEnabled = plan.Remaining != 0m;
		}

		private string BuildDailySalesPaymentSql()
		{
			if (dailySalesPaymentPlan == null || dailySalesPaymentPlanKey != DailySalesPaymentKey)
			{
				throw new InvalidOperationException("يجب اعتماد توزيع الدفع قبل تنفيذ حفظ الفاتورة.");
			}
			return dailySalesPaymentSql;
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
			string[] array = new string[3] { "محافظ وبنوك", "تدفيع متعدد", "تسوية فرق" };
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

		private string DailySalesPaymentAccountReportText()
		{
			try
			{
				List<DailySalesPaymentAccount> accounts = DailySalesPaymentAccountCatalog.FromDataTable(dtAllAccounts);
				long result;
				int num = ((dailySalesPaymentPlan != null && dailySalesPaymentPlanKey == DailySalesPaymentKey) ? dailySalesPaymentPlan : ((long.TryParse(BillEntryID, out result) && result > 0) ? LoadDailySalesSavedPayments(result, accounts) : null))?.Lines.Select((DailySalesPaymentLine l) => l.AccountId).Distinct().Count() ?? 0;
				return (num > 1) ? ("توزيع على " + num.ToString(CultureInfo.CurrentCulture) + " حسابات") : view.Account.Editor.Text;
			}
			catch
			{
				return view.Account.Editor.Text;
			}
		}

		private void SetOriginalDailySalesDifferenceAccount(long? accountId)
		{
			view.DifferenceAccount.SelectId(accountId);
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
			if (decimal.TryParse(text, NumberStyles.Number | NumberStyles.AllowExponent, CultureInfo.CurrentCulture, out var result) || decimal.TryParse(text, NumberStyles.Number | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out result))
			{
				return DailySalesPaymentPlan.Round(result);
			}
			throw new InvalidOperationException("قيمة المبلغ غير صالحة.");
		}

	}
}
