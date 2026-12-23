using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using dataAcess.Presentation;
using static Station_System.PL.QuickSalesView;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using DevComponents.Editors;
using Microsoft.Reporting.WinForms;
using Station_System.PL.stationSystem;
using Station_System.Properties;
using dataAcess;
using dataAcess.Reports;

namespace Station_System.PL
{
	public class frmReturnsMaterials : dataAcess.BaseForm, IRecordPageHost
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
				dgvClick(dataGridViewX1.CurrentCell.RowIndex);
				view.Tabs.SelectedIndex = 0;
				return BillEntryID == entry;
			}
			finally { restoringFilter = false; }
		}

		private bool loadedSplitPayment;

		private DataTable dtCurrencies = new DataTable();

		private bool dragging;

		private int xOffset;

		private int yOffset;


		private string lastPumpID;

		private string lastMaterialID;

		private int rowIndex = -1;

		private bool beginInsert;

		private DataTable dtBillRows = new DataTable();

		private bool pumpIsCleck;

		private double amount;

		private cls_events cls_events = new cls_events();

		private double perRead;

		private double CurrentRead;

		private double price;

		private double deff;

		private double totalAmount;


		private DataTable dtAllBills = new DataTable();

		private string BillEntryID = "0";

		private int billRowIndex = -1;

		private string rows = "";

		private bool clickedForEdit;

		private bool reallyEdit;

		private bool savingReturn;

		private bool bindingReturnInvoice;

		private ReportDataSource rs = new ReportDataSource();

		public bool reallyAdd;

		private DataGridViewTextBoxEditingControl currentCell;

		private double deff1;

		private double currentVal;

		private double amount1;

		private int dgvRowIndex = -1;


		private DataGridViewX dgvPumps, dataGridViewX1;
		private QuickSalesView view;
		private bool ready, restoringFilter;
		private int appliedMode;
		private DateTime appliedDate;
		public RecordPage Page => view?.Page;
		public frmReturnsMaterials()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, () => ReloadHistory(this, EventArgs.Empty), dataGridViewX1);
			AccountDirectoryUpdates.Watch(this, RefreshPaymentAccounts);
			dataGridViewX1.AllowUserToAddRows = false;
			dgvPumps.AllowUserToAddRows = false;
			InitializeForOpening(InitializeOpeningData);
		}

		private void InitializeOpeningData()
		{
			initalData();
			view.Filter.Mode.ItemsSource=new[]{"عرض حسب تاريخ","عرض كافة السجلات"};
			view.Filter.Mode.SelectedIndex=0;
			appliedDate=view.Filter.Date.Value;
			ready=true;
			view.New.IsEnabled = true;
		}

		private void refColumns()
		{
			if (dgvPumps.Columns.Count > 6)
			{
				for (int i = 0; i < dgvPumps.Columns.Count; i++)
				{
					dgvPumps.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
					dgvPumps.Columns[i].ReadOnly = true;
				}
				dgvPumps.Columns[2].ReadOnly = false;
				dgvPumps.Columns[3].ReadOnly = false;
				foreach (DataGridViewRow row in dgvPumps.Rows)
				{
					if (row.IsNewRow || Convert.ToString(row.Cells["المادة"].Value, CultureInfo.CurrentCulture).Contains("اجمالي"))
						row.ReadOnly = true;
				}
			}
		}

		private void initalData()
		{
			dtCurrencies = ReferenceData.Read(ReferenceKind.Currencies, "select * from tblCurrencies");
			BindChoice(view.Currency, dtCurrencies, "currencyName", "id");
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("thevalue");
			dataTable.Columns.Add("theText");
			dataTable.Rows.Add(SalesReturnPayment.Cash, SalesReturnPayment.Cash);
			dataTable.Rows.Add(SalesReturnPayment.Deferred, SalesReturnPayment.Deferred);
			BindChoice(view.PaymentType, dataTable, "theText", "thevalue");
			pumpsClear();
			enableCol(enable: false);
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

		private void frmReturnsMaterials_Load(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void pumpsClear()
		{
			lastMaterialID = (lastPumpID = "0");
			view.Paid.Clear();
		}

		private void frmReturnsMaterials_Shown(object sender, EventArgs e)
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
			bool wasBinding = bindingReturnInvoice;
			bindingReturnInvoice = true;
			try
			{
				BillEntryID = "0";
				lastMaterialID = (lastPumpID = "0");
				loadedSplitPayment = false;
				view.Paid.Clear();
				view.Remaining.Clear();
				view.Total.Clear();
				view.DifferenceAccount.Choose(null);
				if (!view.AccountField.IsPinned)
				{
					view.Account.Choose(null);
					view.PaymentType.SelectedIndex = 0;
				}
				view.Number.Clear();
				view.Notes.Clear();
				clickedForEdit = (beginInsert = (reallyEdit = (reallyAdd = false)));
				getAllRows("0");
				hideColumns();
				billRowIndex = -1;
				view.New.IsEnabled = true;
				view.Print.IsEnabled = view.Edit.IsEnabled = false;
			}
			finally { bindingReturnInvoice = wasBinding; }
		}

		private bool checkPumpsModel(bool isEdit = false)
		{
			if (isEdit && (string.IsNullOrEmpty(BillEntryID) || BillEntryID == "0"))
			{
				msg.errorMsg("يجب تحديد سجل لتعديله");
				return false;
			}
			if (!HasSelection(view.PaymentType, "نوع الدفع") || !HasSelection(view.Account, "حساب الدفع") ||
				!HasSelection(view.Currency, "العملة")) return false;
			if (dgvPumps.Rows.Count <= 1 || !view.Total.TryNumber(out decimal total) || total <= 0)
			{
				msg.errorMsg("لا يمكن حفظ فاتورة مرتجع فارغة أو بقيمة غير موجبة.");
				return false;
			}
			if (!TryReadReturnMaterials(out var materials)) return false;
			if (isEdit && !msg.questionMsg(loadedSplitPayment
				? "هذه الفاتورة تتضمن دفعة جزئية. سيُرحّل كامل مبلغ المرتجع إلى حساب الدفع المحدد بدلًا من تقسيمه. هل ترغب في المتابعة؟"
				: "هل ترغب في تعديل بيانات الفاتورة؟")) return false;
			var payment = new SalesReturnPayment(view.PaymentType.SelectedIndex == 0, view.Account.SelectedAccount.Id, (double)total);
			return SaveWithTankDistribution(materials, isEdit, payment);
		}

		private string BuildInvoiceSql(long entryId, SalesReturnPayment payment, out string ceilingPlan)
		{
			bool isEdit = entryId > 0;
			bool distribute = view.DistributeReturn.IsChecked == true;
			string returns = ConfiguredAccounts.IdText("SalesReturnsAccountNumber");
			string costOfSales = ConfiguredAccounts.IdText("CostOfSalesAccountNumber");
			string inventory = distribute ? null : ConfiguredAccounts.IdText("InventoryAccountNumber");
			string rate = Convert.ToDouble(dtCurrencies.Rows[view.Currency.SelectedIndex]["ExchangePrice"]).ToString("R", CultureInfo.InvariantCulture);
			var plan = new StringBuilder("DECLARE @cost float; SET @cost=0;\n");
			var sql = new StringBuilder(@"
DECLARE @EntryID bigint, @docID varchar(20), @buyPrice float, @returns bigint;
SET @buyPrice=0;
SET @returns=" + returns + ";");
			if (isEdit)
			{
				sql.Append(@"
SET @EntryID=@existing;
SELECT @docID=CONVERT(varchar(20),id) FROM dbo.tblStation_ReturnEntries WHERE entryID=@EntryID;
UPDATE dbo.tblEntries SET TheDate=@date,Notes=@notes,UserID=@user,EnterTime=@time,TheYear=YEAR(@date) WHERE ID=@EntryID;");
				sql.Append(payment.HeaderSql(true));
				sql.Append(@"
DELETE FROM dbo.tblStation_EntriesDetails WHERE EntryID=@EntryID;
DELETE FROM dbo.tblStation_ReturnDetails WHERE EntryID=@EntryID;
DELETE FROM dbo.tblEntriesDetails WHERE ParentID=@EntryID;");
			}
			else
			{
				sql.Append(@"
INSERT dbo.tblEntries(EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear)
VALUES(0,0,N'فاتورة مرتجع مبيعات',0,@date,@notes,@user,1,0,@time,YEAR(@date));
SET @EntryID=CONVERT(bigint,SCOPE_IDENTITY());");
				sql.Append(payment.HeaderSql(false));
				sql.Append("UPDATE dbo.tblEntries SET DocID=@docID,DocNumber=@docID,EntryNumber=@docID WHERE ID=@EntryID;");
			}

			// Add and edit rebuild the very same material, cost and payment lines.
			foreach (DataGridViewRow row in dgvPumps.Rows)
			{
				if (row.IsNewRow || !long.TryParse(Convert.ToString(row.Cells["materialID"].Value), out long material) || material <= 0) continue;
				double Number(string field) => dataTypes.getDouble(Convert.ToString(row.Cells[field].FormattedValue, CultureInfo.CurrentCulture));
				double quantity = Number("الكمية");
				if (quantity <= 0) continue;
				string qty = quantity.ToString("R", CultureInfo.InvariantCulture);
				string price = Number("سعر اللتر").ToString("R", CultureInfo.InvariantCulture);
				string buy = Number("lastPrice").ToString("R", CultureInfo.InvariantCulture);
				string storage = distribute ? returns : Convert.ToInt64(row.Cells["storageID"].Value).ToString(CultureInfo.InvariantCulture);
				string cost = $"(CONVERT(float,{qty})*CONVERT(float,{buy}))";
				plan.AppendLine($"SET @cost=@cost+{cost};");
				sql.Append($@"
INSERT dbo.tblStation_EntriesDetails(materialID,storageID,quitity,price,EntryID)
VALUES({material},{storage},CONVERT(float,{qty}),CONVERT(float,{buy}),@EntryID);
SET @buyPrice=@buyPrice+{cost};
INSERT dbo.tblStation_ReturnDetails(EntryID,materialID,quantity,salePrice,buyPrice,totalSaleAmount,totalBuyAmount)
VALUES(@EntryID,{material},CONVERT(float,{qty}),CONVERT(float,{price}),CONVERT(float,{buy}),CONVERT(float,{qty})*CONVERT(float,{price}),{cost});");
				if (distribute)
				{
					plan.Append(AccountCeilingPosting.ProposedLine(returns, "-" + cost, "-" + cost + "*" + rate));
					sql.Append($@"
INSERT dbo.tblEntriesDetails(ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
VALUES(@EntryID,-{cost},@currency,-{cost}*@rate,@returns,N'مقابل فاتورة مرتجع رقم '+@docID+N' {qty} لتر  {SqlReturnMaterialName(row)}'+@notes,0,@user,@time);");
				}
			}
			sql.AppendLine("\nIF @buyPrice<>0 BEGIN");
			if (!distribute)
			{
				plan.Append(AccountCeilingPosting.ProposedLine(inventory, "-@cost", "-@cost*" + rate));
				sql.Append($@"
INSERT dbo.tblEntriesDetails(ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
VALUES(@EntryID,-@buyPrice,@currency,-@buyPrice*@rate,{inventory},N'مقابل فاتورة مرتجع رقم '+@docID+@notes,0,@user,@time);");
			}
			sql.Append($@"
INSERT dbo.tblEntriesDetails(ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
VALUES(@EntryID,@buyPrice,@currency,@buyPrice*@rate,{costOfSales},N'مقابل فاتورة مرتجع رقم '+@docID+@notes,0,@user,@time);
END;
INSERT dbo.tblEntriesDetails(ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
VALUES(@EntryID,-@returnTotal,@currency,-@returnTotal*@rate,@returns,N'مقابل فاتورة مرتجع بيع رقم '+@docID+@notes,0,@user,@time);");
			sql.Append(payment.CreditSql);
			plan.Append(AccountCeilingPosting.ProposedLine(costOfSales, "@cost", "@cost*" + rate));
			string amount = "CONVERT(float," + payment.Total.ToString("R", CultureInfo.InvariantCulture) + ")";
			plan.Append(AccountCeilingPosting.ProposedLine(returns, "-" + amount, "-" + amount + "*" + rate));
			plan.Append(AccountCeilingPosting.ProposedLine(payment.AccountId.ToString(CultureInfo.InvariantCulture), amount, amount + "*" + rate));
			ceilingPlan = plan.ToString();
			return sql.ToString();
		}

		private bool TryReadReturnMaterials(out IReadOnlyList<SalesReturnMaterialQuantity> materials)
		{
			materials = new List<SalesReturnMaterialQuantity>();
			var quantities = new Dictionary<long, SalesReturnMaterialQuantity>();
			foreach (DataGridViewRow row in dgvPumps.Rows)
			{
				if (row.IsNewRow) continue;
				long materialId;
				if (!long.TryParse(Convert.ToString(row.Cells["materialID"].Value, CultureInfo.InvariantCulture), out materialId) || materialId <= 0) continue;
				string quantityText = Convert.ToString(row.Cells["الكمية"].FormattedValue, CultureInfo.CurrentCulture).Trim();
				if (quantityText.Length == 0) continue;
				decimal quantity;
				if (!decimal.TryParse(quantityText, NumberStyles.Number, CultureInfo.CurrentCulture, out quantity)
					&& !decimal.TryParse(quantityText, NumberStyles.Number, CultureInfo.InvariantCulture, out quantity))
				{
					msg.errorMsg("أدخل كمية مرتجع صحيحة للمادة «" + row.Cells["المادة"].FormattedValue + "».");
					return false;
				}
				if (quantity == 0m) continue;
				if (quantity < 0m || quantity > 9999999999999999999m || decimal.Round(quantity, 9) != quantity)
				{
					msg.errorMsg("كمية المرتجع يجب أن تكون موجبة، وبحد أقصى تسع خانات عشرية.");
					return false;
				}
				double salePrice = dataTypes.getDouble(Convert.ToString(row.Cells["سعر اللتر"].FormattedValue, CultureInfo.CurrentCulture));
				if (double.IsNaN(salePrice) || double.IsInfinity(salePrice) || salePrice <= 0d)
				{
					msg.errorMsg("أدخل سعر لتر صحيحاً للمادة «" + row.Cells["المادة"].FormattedValue + "» قبل حفظ المرتجع.");
					return false;
				}
				SalesReturnMaterialQuantity material;
				if (!quantities.TryGetValue(materialId, out material))
				{
					material = new SalesReturnMaterialQuantity { MaterialId = materialId, MaterialName = Convert.ToString(row.Cells["المادة"].FormattedValue, CultureInfo.CurrentCulture) };
					quantities.Add(materialId, material);
				}
				material.Quantity += quantity;
			}
			if (quantities.Count == 0)
			{
				msg.errorMsg("أدخل كمية مرتجع لمادة واحدة على الأقل قبل الحفظ.");
				return false;
			}
			materials = quantities.Values.ToList().AsReadOnly();
			return true;
		}

		private static string SqlReturnMaterialName(DataGridViewRow row)
		{
			return Convert.ToString(row.Cells["المادة"].FormattedValue, CultureInfo.CurrentCulture).Replace("'", "''");
		}

		private bool SaveWithTankDistribution(IReadOnlyList<SalesReturnMaterialQuantity> materials, bool isEdit, SalesReturnPayment payment)
		{
			if (!dataAcess.TransactionDate.Confirm(this, view.InvoiceDate.Value, isEdit ? loadedTransactionDate : null)) return false;
			try
			{
				long entryId = isEdit ? long.Parse(BillEntryID, CultureInfo.InvariantCulture) : 0L;
				string invoiceSql = BuildInvoiceSql(entryId, payment, out string ceilingPlan);
				long user = long.Parse(clsSettings.userID, CultureInfo.InvariantCulture);
				void BindInvoice(SqlCommand command)
				{
					SalesReturnAccounts.Validate(command.Connection, command.Transaction, entryId, payment.AccountId, payment.IsCash);
					payment.Bind(command);
					command.Parameters.Add("@existing", SqlDbType.BigInt).Value = entryId;
					command.Parameters.Add("@date", SqlDbType.Date).Value = view.InvoiceDate.Value.Date;
					command.Parameters.Add("@user", SqlDbType.BigInt).Value = user;
					command.Parameters.Add("@time", SqlDbType.VarChar, 30).Value = BusinessDate.SqlTimestamp(DateTime.Now);
					command.Parameters.Add("@notes", SqlDbType.NVarChar, -1).Value = view.Notes.Text;
					command.Parameters.Add("@currency", SqlDbType.BigInt).Value = view.Currency.SelectedValue;
					command.Parameters.Add("@rate", SqlDbType.Float).Value = dtCurrencies.Rows[view.Currency.SelectedIndex]["ExchangePrice"];
				}
				var tanks = SalesReturnTankPosting.GetTanks(entryId);
				var previous = isEdit ? SalesReturnTankPosting.GetAllocations(entryId) : null;
				using (var distribution = new frmSalesReturnTankDistribution(materials, tanks, previous))
				{
					if (distribution.ShowDialog(this) != DialogResult.OK) return false;
					long savedEntryId = TankCapacityCheck.Save(this, approval => SalesReturnTankPosting.Save(invoiceSql, materials, distribution.Allocations,
						view.InvoiceDate.Value, user, view.Notes.Text, entryId, ceilingPlan, approval, BindInvoice));
					if (savedEntryId == 0) return false;
					BillEntryID = savedEntryId.ToString(CultureInfo.InvariantCulture);
				}
				msg.infMsg();
				return true;
			}
			catch (Exception ex)
			{
				msg.errorMsg("تعذر حفظ فاتورة المرتجع وتوزيع الخزانات.\n" + ex.Message);
				return false;
			}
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

		private void referesh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			getAllBills();
			getBillRows();
			pumpsClear();
		}

		private void dgvPumps_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgvPumps_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void btnPumpRef_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			getAllBills();
			getBillRows();
			clearAll();
		}

		private void refdgvRows(bool isClicked = true)
		{
			if (isClicked)
			{
				getAllRows((view.Number.Text == "") ? "0" : view.Number.Text);
				hideColumns();
			}
			rowIndex = -1;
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

		private void RefreshPaymentAccounts()
		{
			if (view.PaymentType.SelectedIndex < 0)
			{
				view.Account.SetAccounts(new List<DailySalesPaymentAccount>());
				return;
			}
			try
			{
				long entryId = clickedForEdit ? long.Parse(BillEntryID, CultureInfo.InvariantCulture) : 0;
				using var accounts = SalesReturnAccounts.Read(entryId, view.PaymentType.SelectedIndex == 0);
				view.Account.RefreshAccounts(DailySalesPaymentAccountCatalog.FromDataTable(accounts));
			}
			catch (Exception error)
			{
				view.Account.SetAccounts(new List<DailySalesPaymentAccount>());
				msg.errorMsg("تعذر تحميل حسابات الدفع.\n" + error.Message);
			}
		}

		private void txtPushType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (bindingReturnInvoice || !ready) return;
			view.Account.Choose(null);
			RefreshPaymentAccounts();
			calcAmount();
			txtAccount_SelectedIndexChanged(sender, e);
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

		private void getAllBills()
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			// Distributed lines use the returns account as storage. Recover this from the original
			// posting so changing just the payment account does not change inventory treatment.
			dtAllBills = Requests.getData(@"SELECT r.id AS [رقم الفاتورة],
    CONVERT(varchar(64),CAST(ABS(r.billTotal) AS decimal(38,18))) AS [قيمة الفاتورة],
    CONVERT(varchar(64),CAST(ABS(r.payAmount) AS decimal(38,18))) AS [المدفوع],
    CONVERT(varchar(64),CAST(ABS(r.PaidAmount) AS decimal(38,18))) AS [المتبقي],
    c.CurrencyName AS [العملة],r.pushType AS [طريقة الدفع],a.AccountName AS [الحساب],r.note AS [ملاحظات],
    e.TheDate AS [التاريخ],u.UserName AS [المستخدم],e.EnterTime AS [وقت الادخال],e.ID AS EntryID,
    differenceAccount.AccountName AS deffAccount,r.pushAccountID,r.deffAccountID,
    CAST(CASE WHEN EXISTS(SELECT 1 FROM dbo.tblStation_EntriesDetails m
        JOIN dbo.tblEntriesDetails d ON d.ParentID=m.EntryID AND d.AccountID=m.storageID
        WHERE m.EntryID=r.entryID AND d.Notes LIKE N'مقابل فاتورة مرتجع بيع رقم %') THEN 1 ELSE 0 END AS bit) AS [Distributed]
FROM dbo.tblStation_ReturnEntries r
JOIN dbo.tblEntries e ON r.entryID=e.ID
JOIN dbo.tblAccounts a ON r.pushAccountID=a.ID
JOIN dbo.tblCurrencies c ON r.currencyID=c.ID
JOIN dbo.tblUsers u ON e.UserID=u.ID
LEFT JOIN dbo.tblAccounts differenceAccount ON r.deffAccountID=differenceAccount.ID " +
				(view.Filter.Mode.SelectedIndex == 0 ? " WHERE " + ReportDateRange.Day(view.Filter.Date.Value).Predicate("e.TheDate") : ""));
			dataGridViewX1.DataSource = dtAllBills;
			dataGridViewX1.Columns["Distributed"].Visible = dataGridViewX1.Columns["deffAccount"].Visible = false;
			dataGridViewX1.Columns["pushAccountID"].Visible=dataGridViewX1.Columns["deffAccountID"].Visible=false;
			dataGridViewX1.Columns["EntryID"].Visible = false;
			if (dataGridViewX1.Columns.Contains("التاريخ"))
			{
				dataGridViewX1.Columns["التاريخ"].DefaultCellStyle.Format = "dd/MM/yyyy";
			}
		}

		private void getNewInvoice()
		{
			DataTable draft = Requests.getData("select * from(\r\nselect ROW_NUMBER() OVER (ORDER BY tblMaterials.id ASC ) AS [رقم]\r\n,materialName as [المادة],'' as[الكمية],CONVERT(varchar(64), (CAST(abs(case when (select count(tblStation_DailySalse.price) from tblStation_DailySalse where tblStation_DailySalse.materialID=tblMaterials.id)>0 then (select top 1 tblStation_DailySalse.price from tblStation_DailySalse where tblStation_DailySalse.materialID=tblMaterials.id order by id desc) else tblMaterials.materialPrice end) AS decimal(38,18)))) as [سعر اللتر],\r\n'' as [القيمة],\r\n convert(varchar,0) as EntryID,tblMaterials.id as materialID,tblMaterials.storageID ,case when (select count(md.price) from tblStation_EntriesDetails as md where md.materialID=tblmaterials.id)>0 then (select top 1 md.price from tblStation_EntriesDetails as md where md.materialID=tblmaterials.id and md.quitity<0 order by md.entryId desc) else (select lastPrice from tblMaterialsPrices where materialID=tblMaterials.id) end as lastPrice,'' as lastAmount\r\nfrom  tblMaterials\r\nUNION all\r\nselect max(tblMaterials.id)+3 AS [رقم]\r\n,'اجمالي الكل'   as [المادة],'' as[الكمية],\r\n'' as [سعر اللتر],'' as [القيمة],convert(varchar,0)  as EntryID,0 as materialID,0 as storageID ,0 as lastPrice,'' as lastAmount\r\nfrom tblMaterials) as a\r\norder by [رقم]\r\n");
			BindDetailRows(draft);
			hideColumns();
		}

		private void changeColor()
		{
			if (dgvPumps.Rows.Count > 1)
			{
				(from DataGridViewRow row in dgvPumps.Rows
					where row.Cells[1].FormattedValue != null && row.Cells[1].FormattedValue.ToString().Contains("اجمالي")
					select row.DefaultCellStyle.BackColor = Color.FromArgb(224,235,251)).Count();
				(from DataGridViewRow row in dgvPumps.Rows
					where row.Cells[1].FormattedValue != null && row.Cells[1].FormattedValue.ToString().Contains("اجمالي")
					select row.Cells[0].Style.ForeColor = row.DefaultCellStyle.BackColor).Count();
				(from DataGridViewRow row in dgvPumps.Rows
					where row.Cells[1].FormattedValue != null && row.Cells[1].FormattedValue.ToString().Contains("اجمالي")
					select row.ReadOnly = true).Count();
			}
			if (dgvPumps.Rows.Count > 0 && dgvPumps.Rows[dgvPumps.Rows.Count - 1].IsNewRow)
				dgvPumps.Rows[dgvPumps.Rows.Count - 1].DefaultCellStyle.BackColor = Color.White;
		}

		private void getBillRows()
		{
			dtBillRows = Requests.getData("select * from(\r\nselect ROW_NUMBER() OVER (PARTITION by tblStation_ReturnDetails.EntryID ORDER BY tblStation_ReturnDetails.id ASC,tblMaterials.id asc ) AS [رقم]\r\n,materialName as [المادة],CONVERT(varchar(64), (CAST(tblStation_ReturnDetails.quantity AS decimal(38,18)))) as[الكمية],CONVERT(varchar(64), (CAST(abs(tblStation_ReturnDetails.salePrice) AS decimal(38,18)))) as [سعر اللتر],\r\nCONVERT(varchar(64), (CAST(abs(tblStation_ReturnDetails.totalSaleAmount) AS decimal(38,18)))) as [القيمة],\r\nconvert(varchar,tblStation_ReturnDetails.EntryID) as EntryID,tblMaterials.id as materialID,tblMaterials.storageID ,tblStation_ReturnDetails.buyPrice as lastPrice, CONVERT(varchar(64), (CAST(abs(tblStation_ReturnDetails.totalBuyAmount) AS decimal(38,18)))) as lastAmount\r\nfrom  tblMaterials,tblStation_ReturnDetails,tblStation_ReturnEntries\r\nwhere  tblStation_ReturnDetails.materialID=tblMaterials.id  and\r\n tblStation_ReturnDetails.EntryID=tblStation_ReturnEntries.EntryID\r\nUNION all\r\nselect (case when count(tblStation_ReturnDetails.materialID)>0 then max(tblStation_ReturnDetails.materialID)+1000 else 1500 end)+3 AS [رقم]\r\n,'اجمالي الكل'   as [المادة],'' as[الكمية],\r\n'' as [سعر اللتر],CONVERT(varchar(64), (CAST(sum(totalSaleAmount) AS decimal(38,18)))) as [القيمة],convert(varchar,tblStation_ReturnDetails.EntryID)  as EntryID,0 as materialID,0 as storageID ,0 as lastPrice,'' as lastAmount\r\nfrom tblStation_ReturnDetails,tblStation_ReturnEntries\r\nwhere  tblStation_ReturnDetails.EntryID=tblStation_ReturnEntries.EntryID\r\ngroup by tblStation_ReturnDetails.EntryID) as a\r\norder by [رقم]\r\n\r\n ");
			getAllRows("0");
			hideColumns();
		}

		private void hideColumns()
		{
			if (dgvPumps.Columns.Contains("materialID"))
			{
				dgvPumps.Columns["materialID"].Visible = false;
				dgvPumps.Columns["storageID"].Visible = false;
				dgvPumps.Columns["EntryID"].Visible = false;
				dgvPumps.Columns["lastPrice"].Visible = false;
				dgvPumps.Columns["lastAmount"].Visible = false;
			}
			changeColor();
			calcTotal();
		}

		private void enableCol(bool enable)
		{
			foreach(var input in new System.Windows.UIElement[]{view.InvoiceDate,view.Currency,view.Remaining,view.Paid,view.PaymentType,view.Account,view.DistributeReturn,view.Notes,view.Save,view.Cancel})
				input.IsEnabled=enable;
		}

		private void buttonX1_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "New")) return;
			DataTable data = Requests.getData("select count(*),count(id) from tblStation_DailySalse");
			if (data.Rows.Count <= 0 || data.Columns.Count <= 1)
			{
				msg.warningMsg("لايوجد لديك عمليات بيع حتى تتمكن من عمل فاتورة مرتجع مبيعات");
				return;
			}
			if (data.Rows[0][0].ToString() == "0")
			{
				msg.warningMsg("لايوجد لديك عمليات بيع حتى تتمكن من عمل فاتورة مرتجع مبيعات");
				return;
			}
			if (dtAllBills.Columns.Count == 0 || dtAllBills.Columns.Contains("error")) getAllBills();
			if (!dtAllBills.Columns.Contains("التاريخ")) return;
			clearAll();
			RefreshPaymentAccounts();
			if (!view.AccountField.IsPinned && view.PaymentType.SelectedIndex == 0 && clsSettings.DefaultFundID.HasValue)
				view.Account.SelectId(clsSettings.DefaultFundID.Value);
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
			getNewInvoice();
			dataGridViewX1.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dataGridViewX1.Rows[billRowIndex].Cells[0]);
			view.Save.IsEnabled = view.Print.IsEnabled = view.Edit.IsEnabled = view.New.IsEnabled = false;
			beginInsert = true;
			if (dataGridViewX1.Columns.Contains("التاريخ"))
			{
				dataGridViewX1.Columns["التاريخ"].DefaultCellStyle.Format = "dd/MM/yyyy";
			}
		}

		private void buttonX6_Click_1(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Add")) return;
			if (savingReturn) return;
			savingReturn = true;
			try
			{
			if (!view.InvoiceDate.TryCommit() || !dgvPumps.EndEdit()) return;
			calcTotal();
			if (view.Total.Text.Trim() == "" || view.Total.Text.Trim() == "0")
			{
				msg.errorMsg("لاتوجد قيم لحفظها");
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
			finally { savingReturn = false; }
		}

		private void buttonX8_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Cancel")) return;
			if (billRowIndex < 0 || billRowIndex >= dtAllBills.Rows.Count || !msg.questionMsg("هل ترغب في الغاء الفاتورة؟"))
			{
				return;
			}
			if (BillEntryID != "" && BillEntryID != "0")
			{
				try
				{
					long entryId = long.Parse(BillEntryID, CultureInfo.InvariantCulture);
					SalesReturnTankPosting.Delete("delete from tblEntries where id=" + entryId.ToString(CultureInfo.InvariantCulture), entryId);
				}
				catch (Exception ex)
				{
					msg.errorMsg("تعذر إلغاء فاتورة المرتجع وحركة الخزانات.\n" + ex.Message);
					return;
				}
			}
			dtAllBills.Rows.RemoveAt(billRowIndex);
			for (int i = 0; i < dtBillRows.Rows.Count; i++)
			{
				if (dtBillRows.Rows[i]["EntryID"].ToString() == BillEntryID)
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
			// Account search can commit from a modal window after the editor has lost focus.
			if (bindingReturnInvoice || !ready) return;
			if (clickedForEdit) reallyEdit = true;
			if (beginInsert) reallyAdd = true;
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
			if (savingReturn) return;
			savingReturn = true;
			try
			{
			if (!view.InvoiceDate.TryCommit() || !dgvPumps.EndEdit()) return;
			calcTotal();
			if (view.Total.Text.Trim() == "" || view.Total.Text.Trim() == "0")
			{
				msg.errorMsg("لاتوجد قيم لحفظها");
			}
			else if (!clickedForEdit || !reallyEdit)
			{
				msg.warningMsg("لم تقم باجراء اي تعديلات لحفظها");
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
			finally { savingReturn = false; }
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

		private void dgvClick(int selectedRowIndex)
		{
			if (savingReturn || bindingReturnInvoice || selectedRowIndex < 0 || selectedRowIndex >= dataGridViewX1.Rows.Count)
				return;
			DataGridViewRow selectedRow = dataGridViewX1.Rows[selectedRowIndex];
			long entryId;
			if (selectedRow.IsNewRow || !dataGridViewX1.Columns.Contains("EntryID")
				|| !long.TryParse(Convert.ToString(selectedRow.Cells["EntryID"].Value, CultureInfo.InvariantCulture),
					NumberStyles.Integer, CultureInfo.InvariantCulture, out entryId) || entryId <= 0)
				return;
			string selectedEntryId = entryId.ToString(CultureInfo.InvariantCulture);
			if (clickedForEdit && BillEntryID == selectedEntryId)
				return;
			if (beginInsert && reallyAdd)
			{
				if (!msg.questionMsg("لم تقم بحفظ الفاتورة الحالية\nستفقد جميع بياناتها عن المغادة قبل حفظها\nهل ترغب بمغادرة الفاتورة على اية حال؟"))
				{
					return;
				}
			}
			if (clickedForEdit && reallyEdit)
			{
				if (!msg.questionMsg("لقد اجريت بعض التعديلات على هذه الفاتورة\nهل ترغب بمغادرة الفاتورة قبل حفظها؟"))
				{
					return;
				}
			}
			bindingReturnInvoice = true;
			try
			{
				DataRowView selectedData = selectedRow.DataBoundItem as DataRowView;
				billRowIndex = selectedData == null ? selectedRowIndex : dtAllBills.Rows.IndexOf(selectedData.Row);
				BillEntryID = selectedEntryId;
				view.Number.Text = Convert.ToString(selectedRow.Cells["رقم الفاتورة"].Value, CultureInfo.CurrentCulture);
				getAllRows(BillEntryID);
				view.Print.IsEnabled=view.Edit.IsEnabled=true;
				clickedForEdit = true;
				reallyEdit = false;
				reallyAdd = false;
				beginInsert = false;
				hideColumns();
				view.DistributeReturn.IsChecked = Convert.ToBoolean(selectedRow.Cells["Distributed"].Value);
				view.DifferenceAccount.Editor.Text = Convert.ToString(selectedRow.Cells["deffAccount"].Value);
				enableCol(enable: true);
				view.Total.SetNumber(Convert.ToDecimal(selectedRow.Cells["قيمة الفاتورة"].Value, CultureInfo.InvariantCulture));
				decimal paid = Convert.ToDecimal(selectedRow.Cells["المدفوع"].Value, CultureInfo.InvariantCulture);
				decimal remaining = Convert.ToDecimal(selectedRow.Cells["المتبقي"].Value, CultureInfo.InvariantCulture);
				loadedSplitPayment = paid != 0 && remaining != 0;
				view.Paid.SetNumber(paid);
				view.Remaining.SetNumber(remaining);
				SelectText(view.PaymentType, SalesReturnPayment.NormalizeType(Convert.ToString(selectedRow.Cells["طريقة الدفع"].Value)));
				RefreshPaymentAccounts();
				SelectText(view.Currency, Convert.ToString(selectedRow.Cells["العملة"].Value, CultureInfo.CurrentCulture));
				view.Account.SelectId(selectedRow.Cells["pushAccountID"].Value);
				view.Notes.Text = Convert.ToString(selectedRow.Cells["ملاحظات"].Value, CultureInfo.CurrentCulture);
				view.InvoiceDate.Value = getDateVaule(selectedRow.Cells["التاريخ"].Value);
				loadedTransactionDate = view.InvoiceDate.Value;
				view.Save.IsEnabled = false;
			}
			finally { bindingReturnInvoice = false; }
		}

		private void dataGridViewX1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			dgvClick(e.RowIndex);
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
				view.New.IsEnabled=true;
				view.DifferenceAccount.IsEnabled=false;
				dataGridViewX1.ClearSelection();
			}
			finally { restoringFilter=false; }
		}

		private void buttonX7_Click_1(object sender, EventArgs e)
		{
			printSelected();
		}

		private void frmReturnsMaterials_Load_1(object sender, EventArgs e)
		{
		}

		private string lastPumpText;
		private void dgvPumps_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			if(currentCell!=null) currentCell.TextChanged-=PumpTextChanged;
			currentCell=e.Control as DataGridViewTextBoxEditingControl;
			if(currentCell==null || (dgvPumps.CurrentCell.ColumnIndex!=2 && dgvPumps.CurrentCell.ColumnIndex!=3)) return;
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
			if(currentCell.Text==lastPumpText) return;
			currentCell.Text=lastPumpText;
			currentCell.SelectionStart=Math.Min(caret,currentCell.TextLength);
		}

		private void dgvPumps_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			if (dgvRowIndex < dgvPumps.Rows.Count - 1 && dgvRowIndex >= 0)
			{
				currentVal = (amount1 = 0.0);
				if (dgvPumps.Rows[dgvRowIndex].Cells[2].FormattedValue != null && dgvPumps.Rows[dgvRowIndex].Cells[2].FormattedValue.ToString().Trim() != "" && dgvPumps.Rows[dgvRowIndex].Cells[2].FormattedValue.ToString().Trim() != "0")
				{
					currentVal = dataTypes.getDouble(dgvPumps.Rows[dgvRowIndex].Cells[2].FormattedValue.ToString());
					dgvPumps.Rows[dgvRowIndex].Cells[2].Value = dataTypes.FormatNumber(currentVal);
				}
				if (dgvPumps.Rows[dgvRowIndex].Cells[3].FormattedValue != null && dgvPumps.Rows[dgvRowIndex].Cells[3].FormattedValue.ToString().Trim() != "" && dgvPumps.Rows[dgvRowIndex].Cells[3].FormattedValue.ToString().Trim() != "0")
				{
					amount1 = dataTypes.getDouble(dgvPumps.Rows[dgvRowIndex].Cells[3].FormattedValue.ToString());
					dgvPumps.Rows[dgvRowIndex].Cells[3].Value = dataTypes.FormatNumber(amount1);
				}
				if (currentVal != 0.0 && amount1 != 0.0)
				{
					dgvPumps.Rows[dgvRowIndex].Cells[4].Value = dataTypes.FormatNumber(amount1 * currentVal);
				}
				else
				{
					dgvPumps.Rows[dgvRowIndex].Cells[4].Value = "";
				}
			}
			calcTotal();
		}

		private void calcTotal()
		{
			if (dgvPumps.Rows.Count <= 1)
			{
				return;
			}
			IEnumerable<DataGridViewRow> enumerable = from DataGridViewRow row in dgvPumps.Rows
				where row.Cells[1].FormattedValue != null && row.Cells[1].FormattedValue.ToString().Contains("اجمالي الكل") && row.Cells[1].FormattedValue.ToString().Trim() != ""
				select row;
			if (enumerable != null && enumerable.Count() > 0)
			{
				int index = enumerable.First().Index;
				dgvPumps.Rows[index].Cells[4].Value = dataTypes.FormatNumber((from DataGridViewRow row in dgvPumps.Rows
					where !row.Cells[1].FormattedValue.ToString().Contains("اجمالي") && row.Cells[4].FormattedValue != null && row.Cells[4].FormattedValue.ToString().Trim() != ""
					select dataTypes.getDouble(row.Cells[4].FormattedValue.ToString())).Sum());
				view.Total.Text = ((dgvPumps.Rows[index].Cells[4].FormattedValue != null && dgvPumps.Rows[index].Cells[4].FormattedValue.ToString() != "") ? dataTypes.FormatNumber(dataTypes.getDouble(dgvPumps.Rows[index].Cells[4].FormattedValue.ToString())) : "0");
				view.Save.IsEnabled = beginInsert && view.Total.Text.Trim() != "0" && view.Total.Text.Trim() != "";
			}
			else
			{
				view.Total.Text = "0";
				view.Save.IsEnabled = beginInsert && view.Total.Text.Trim() != "0" && view.Total.Text.Trim() != "";
			}
		}

		private void cmbMaterial_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void txtPayAmount_Leave(object sender, EventArgs e)
		{
			view.Paid.Text = ((view.Paid.Text.Trim() != "") ? dataTypes.FormatNumber(dataTypes.getDouble(view.Paid.Text)) : "");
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
		}

		private void buttonX7_Click_2(object sender, EventArgs e)
		{
			printSelected();
		}

		private void printSelected()
		{
			if (!dataAcess.BranchPermissions.Check(this, "Print")) return;
			if(!view.InvoiceDate.TryCommit()) return;
			if (dgvPumps.Rows.Count <= 1)
			{
				return;
			}
			List<printModel> list = new List<printModel>();
			for (int i = 0; i < dgvPumps.Rows.Count - 1; i++)
			{
				DataGridViewRow dataGridViewRow = dgvPumps.Rows[i];
				if (dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[4])) != 0.0)
				{
					printModel item = new printModel
					{
						param0 = ChoiceText(view.Currency),
						param8 = getDgvRowValue(dataGridViewRow.Cells[0]),
						param2 = getDgvRowValue(dataGridViewRow.Cells[1]),
						param5 = dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[2]))),
						param6 = dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[3]))),
						param7 = dataTypes.FormatNumber(dataTypes.getDouble(getDgvRowValue(dataGridViewRow.Cells[4]))),
						param10 = clsSettings.userName,
						param11 = BusinessDate.DisplayTimestamp(DateTime.Now),
						param12 = view.Notes.Text,
						param13 = loadedSplitPayment ? view.DifferenceAccount.Editor.Text :
							(view.PaymentType.SelectedIndex == 1 ? view.Account.Editor.Text : ""),
						param14 = view.Account.Editor.Text,
						param15 = dataTypes.FormatNumber(dataTypes.getDouble(view.Remaining.Text)),
						param16 = dataTypes.FormatNumber(dataTypes.getDouble(view.Paid.Text)),
						param18 = dataTypes.FormatNumber(dataTypes.getDouble(view.Total.Text)),
						param19 = BusinessDate.Display(view.InvoiceDate.Value),
						param20 = view.Number.Text
					};
					list.Add(item);
				}
			}
			rs.Value = list;
			rs.Name = "DataSet1";
			frmShowReport frmShowReport = new frmShowReport("");
			frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
			frmShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
			frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System.PL.stationSystem.reports.rpt_returnSalse.rdlc";
			frmShowReport.reportViewer1.LocalReport.Refresh();
			frmShowReport.Show();
		}

		private void getAllRows(string theNumber)
		{
			DataTable invoiceRows = dtBillRows.Clone();
			if (dtBillRows.Columns.Contains("EntryID"))
			{
				foreach (DataRow row in dtBillRows.Rows)
				{
					if (row.RowState != DataRowState.Deleted && Convert.ToString(row["EntryID"], CultureInfo.InvariantCulture) == theNumber)
						invoiceRows.ImportRow(row);
				}
			}
			BindDetailRows(invoiceRows);
		}

		private void BindDetailRows(DataTable invoiceRows)
		{
			dgvRowIndex = -1;
			// The returns query reserves materialID zero for its generated grand total.
			if (invoiceRows.Columns.Contains("materialID"))
				foreach (DataRow row in invoiceRows.Rows)
					if (row["materialID"].ToString() == "0") dataAcess.Presentation.GridSummaryRows.Mark(row);
			dgvPumps.DataSource = invoiceRows;
			if (dgvPumps.Columns.Contains("الكمية"))
				dgvPumps.Columns["الكمية"].DefaultCellStyle.BackColor = Color.FromArgb(235,245,255);
			if (dgvPumps.Columns.Contains("سعر اللتر"))
				dgvPumps.Columns["سعر اللتر"].DefaultCellStyle.BackColor = Color.FromArgb(235,245,255);
			refColumns();
		}

		private void buttonX2_Click_1(object sender, EventArgs e)
		{
		}

		private void cmbShow_SelectedValueChanged(object sender, EventArgs e)
		{
			view.Filter.Date.IsEnabled = view.Filter.Mode.SelectedIndex == 0;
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
			if (bindingReturnInvoice) return;
			view.Total.TryNumber(out decimal total);
			view.Paid.SetNumber(view.PaymentType.SelectedIndex == 0 ? total : 0);
			view.Remaining.SetNumber(view.PaymentType.SelectedIndex == 1 ? total : 0);
		}

		private void txtCurrentRead_TextChanged(object sender, EventArgs e)
		{
		}

		private void InitializeComponent()
		{
			dgvPumps=new RecordLedger("dgvPumps",this) { EditMode=DataGridViewEditMode.EditOnKeystroke, AllowUserToAddRows=false };
			dataGridViewX1=new RecordLedger("dataGridViewX1",this) { EditMode=DataGridViewEditMode.EditProgrammatically, AllowUserToAddRows=false };
            view=new QuickSalesView(dataGridViewX1,dgvPumps);
			view.ConfigureReturn();
			Name="frmReturnsMaterials";
			Text=Page.Title;
			FormBorderStyle=FormBorderStyle.None;
			AutoScaleMode=AutoScaleMode.None;
			ClientSize=new Size(1174,580);
			Controls.Add(RecordTemplates.Host(view,"SalesReturnHost"));
			RecordDisplay.Apply(Page,PetroXDisplay.Current);
			dgvPumps.CellBeginEdit+=dgvPumps_CellBeginEdit;
			dgvPumps.CellClick+=dgvPumps_CellClick;
			dgvPumps.CellContentClick+=dgvPumps_CellContentClick;
			dgvPumps.CellEndEdit+=dgvPumps_CellEndEdit;
			dgvPumps.EditingControlShowing+=dgvPumps_EditingControlShowing;
			dgvPumps.SelectionChanged+=dgvPumps_SelectionChanged;
			dgvPumps.MouseUp+=dgvPumps_MouseUp;
			dataGridViewX1.CellClick+=dataGridViewX1_CellClick;
			dataGridViewX1.CellMouseDown+=dataGridViewX1_CellMouseDown;
			dataGridViewX1.MouseClick+=dataGridViewX1_MouseClick;
			view.New.Click+=buttonX1_Click;
			view.Save.Click+=buttonX6_Click_1;
			view.Edit.Click+=buttonX9_Click;
			view.Print.Click+=buttonX7_Click_2;
			view.Cancel.Click+=buttonX8_Click;
			view.Exit.Click+=buttonX4_Click_1;
			view.PaymentType.SelectionChanged+=txtPushType_SelectedIndexChanged;
			view.Currency.SelectionChanged+=cmbCurrencies_SelectedIndexChanged;
			view.Account.SelectionChanged+=txtAccount_SelectedIndexChanged;
			view.Notes.TextChanged+=txtNote_TextChanged;
			view.Total.TextChanged+=txtPayAmount_TextChanged;
			view.Filter.Mode.SelectionChanged+=ReloadHistory;
			view.Filter.Date.ValueChanged+=ReloadHistory;
			view.Refresh.Click+=ReloadHistory;
			view.DistributeReturn.Click+=(sender,e)=>{ if(clickedForEdit) reallyEdit=true; if(beginInsert) reallyAdd=true; };
			view.InvoiceDate.ValueChanged+=(sender,e)=>{ if(!bindingReturnInvoice && clickedForEdit) reallyEdit=true; };
			view.Save.IsEnabled=view.Edit.IsEnabled=view.Print.IsEnabled=view.Cancel.IsEnabled=false;
			view.DifferenceAccount.IsEnabled=false;
			Load+=frmReturnsMaterials_Load_1;
		}
	}
}
