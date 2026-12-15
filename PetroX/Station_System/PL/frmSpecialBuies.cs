using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Threading;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using DevComponents.Editors;
using Microsoft.Reporting.WinForms;
using Station_System.PL.stationSystem;
using Station_System.Properties;
using dataAcess;
using dataAcess.Reports;
using dataAcess.queries;

namespace Station_System.PL
{
	public class frmSpecialBuies : dataAcess.BaseForm
	{
		private System.DateTime? loadedTransactionDate;

		public override bool OpenStatementDocument(dataAcess.Presentation.StatementDocument document)
		{
			if (document.Date.HasValue) dtp_show.Value = document.Date.Value;
			openingCancellation?.Cancel();
			if (!referesh(rebindAccounts: !entryListsReady)) return false;
			if (!dataAcess.Presentation.StatementDocuments.SelectRow(dgvPumps, "EntryID", document.EntryId)) return false;
			getSelect();
			return EntryID == document.EntryId.ToString(System.Globalization.CultureInfo.InvariantCulture);
		}

		public static DataTable dtAjoorAccounts = new DataTable();

		public static string ajoorAmount = "0";

		private string PerviousPrice;

		private string PerviuosQuantity;

		private string DefferentPrice;

		private string Allquantity;

		private string DeffAmount;

		private string CurrenySalePrice;

		private string Ajoor;

		private string InvoiceNumber;

		private DataTable dtMaterials = new DataTable();

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private bool isSelect;

		private string EntryID = "0";

		private string allQuery = "";

		private const string IncomingDocumentType = "فاتورة مشتريات مشتقات";
		private static string FeeAccountsSql => "select accountName,cast('' as nvarchar(64)) as amount,cast('' as nvarchar(max)) as notes,id as accountID from tblAccounts where fatherNumber=" + PurchaseFeesParentSql + " and accounttype='فرعي'";
        private static string PurchaseFeesParentSql => "(SELECT PurchaseFeesParentAccountNumber FROM dbo.tblBasicSystemSettings WHERE ID=1)";
		private const string MaterialsSql = "select id,materialName,storageID,(select case when count(price)>0 then sum(quitity) else 0 end from tblStation_EntriesDetails where tblStation_EntriesDetails.materialID=tblMaterials.id ) as quitity,materialPrice as salePrice from tblMaterials";
		private readonly Func<string, CancellationToken, Task<DataTable>> readOpeningTable;
		private Task<bool> openingLists;
		private CancellationTokenSource openingCancellation;
		private bool entryListsReady;
		private bool refreshing;
		private bool bindingMaterials;
		private bool loadingSavedInvoice;
		private long historyMaterialId;
		private PurchaseNumberBox txtPreviousNetPrice;
		private decimal? savedStockPrice;
		private ButtonX btnViewTankDistribution;

		private cls_events cls_events = new cls_events();

		private IContainer components;

		private OpenFileDialog openFileDialog1;

		private ImageList imageList1;

		private TableLayoutPanel tableLayoutPanel1;

		private ButtonX buttonX4;

		private Label label4;

		private Label label5;

		private Label label6;

		private DataGridViewX dgvPumps;

		private PurchaseNumberBox txtQuantity;

		private TextBox txtNote;

		private Label label7;

		private ComboBoxEx cmbMaterial;

		private PanelEx panelEx2;

		private ComboBoxEx cmbMored;

		private PurchaseNumberBox txtSalePrice;

		private PurchaseNumberBox txtAjoor;

		private PurchaseNumberBox txtMaterialAmount;

		private PurchaseNumberBox txtAlltotal;

		private Label label1;

		private Label label2;

		private Label label3;

		private Label label10;

		private Label label11;

		private Label label12;

		private Label lblAccount;

		private ComboBoxEx cmbInvoiceAccount;

		private PurchaseNumberBox txtPaidAmount;

		private PurchaseNumberBox txtPayAmount;

		private ComboBoxEx cmbAjoorType;

		private DateTimePicker dtp;

		private DateTimePicker dtp_show;

		private ComboBoxEx cmbShow;

		private ComboItem comboItem3;

		private ComboItem comboItem4;

		private ComboBoxEx cmbCurrencies;

		private ButtonX btnPrintInvoice;

		private Label label16;

		private Label label17;

		private Label label18;

		private Label label19;

		private Label label20;

		private PurchaseNumberBox txtPerviuosQuantity;

		private PurchaseNumberBox txtAllquantity;

		private PurchaseNumberBox txtPerviousPrice;

		private PurchaseNumberBox txtCurrenySalePrice;

		private PurchaseNumberBox txtDefferentPrice;

		private ButtonX buttonX1;

		private PurchaseNumberBox txtBuyPrice;

		private Label label8;

		private ComboBoxEx cmbAjoorAccount;

		private Label label9;

		private Label label14;

		private Label label13;

		private ButtonX btnPumpDelete;

		private ButtonX btnAddPump;

		private ButtonX buttonX5;

		private ButtonX btnPumpRef;

		private ButtonX btnPumpEdit;

		private Label label15;

		private PurchaseNumberBox txtPerviousBuyPrice;

		private Label label22;

		private PurchaseNumberBox txtDeffAmount;

		private TextBox txtInvoiceNumber;

		public frmSpecialBuies() : this((query, token) => Requests.ReadOpeningRecordsAsync(query, token)) { }

		internal frmSpecialBuies(Func<string, CancellationToken, Task<DataTable>> readOpeningTable)
		{
			this.readOpeningTable = readOpeningTable;
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, () => referesh(reloadEntryLists: false), dgvPumps);
			dataAcess.Presentation.AccountDirectoryUpdates.Watch(this, RefreshFeeAccounts);
			layoutSettings.checkTableLay(this);
			dgvPumps.DataBindingComplete += delegate
			{
				if (dgvPumps.Columns.Contains("tankInvoiceQuantity"))
					dgvPumps.Columns["tankInvoiceQuantity"].Visible = false;
			};

			InitializeForOpening(InitializeOpeningData);
		}

		private void InitializeOpeningData()
		{
			PerviousPrice = txtPerviousPrice.Text;
			PerviuosQuantity = txtPerviuosQuantity.Text;
			DefferentPrice = txtDefferentPrice.Text;
			Allquantity = txtAllquantity.Text;
			DeffAmount = txtDeffAmount.Text;
			CurrenySalePrice = txtCurrenySalePrice.Text;
			Ajoor = txtAjoor.Text;
			InvoiceNumber = txtInvoiceNumber.Text;
			events.addFocus(cmbMored, autoComplate: false);
			events.addFocus(cmbMaterial);
			events.addFocus(cmbInvoiceAccount, autoComplate: false);
			events.addFocus(cmbAjoorAccount, autoComplate: false);
			events.addFocus(cmbCurrencies);
			events.addFocus(txtNote, autoComplate: false);
			dataClass.ComboboxShowType(ref cmbShow, ref dtp_show, autoCompale: false);
			InitializeFeeTypes();
			clear(focusSupplier: false);
			SetEntryListsReady(false);
		}

		private void clearHint()
		{
			txtPerviousBuyPrice.SetAmount(null);
			txtPerviousPrice.Text = PerviousPrice;
			txtPerviuosQuantity.Text = PerviuosQuantity;
			txtDefferentPrice.Text = DefferentPrice;
			txtAllquantity.Text = Allquantity;
			txtDeffAmount.Text = DeffAmount;
			txtCurrenySalePrice.Text = CurrenySalePrice;
			txtAjoor.Text = Ajoor;
			txtInvoiceNumber.Text = InvoiceNumber;
			foreach (TextBox box in new TextBox[] {txtInvoiceNumber,txtPerviousPrice,txtPerviuosQuantity,
				txtDefferentPrice,txtAllquantity,txtDeffAmount,txtCurrenySalePrice,txtAjoor})
				box.ForeColor = Color.Gray;
		}

		private static void SetFeeAccounts(DataTable fees)
		{
			ajoorAmount = "0";
			dtAjoorAccounts = fees;
		}

		private void RefreshFeeAccounts()
		{
			if (!entryListsReady) return;
			using var choices = Requests.getData(FeeAccountsSql);
			if (!choices.Columns.Contains("accountID")) return;

			var previous = dtAjoorAccounts;
			dtAjoorAccounts = MergeFeeChoices(choices, previous);
			if (!previous.Columns.Contains("amount")) return;
			decimal previousTotal = FeeTotal(previous);
			decimal currentTotal = FeeTotal(dtAjoorAccounts);
			if (previousTotal == txtAjoor.Value && currentTotal != previousTotal) ApplyFeeTotal(currentTotal);
		}

		private static DataTable MergeFeeChoices(DataTable choices, DataTable drafts)
		{
			if (!drafts.Columns.Contains("accountID")) return choices.Copy();
			var byAccount = drafts.AsEnumerable().ToLookup(row => Convert.ToInt64(row["accountID"]));
			var result = choices.Clone();
			foreach (var account in choices.AsEnumerable().GroupBy(row => Convert.ToInt64(row["accountID"])))
			{
				var lines = byAccount[account.Key];
				if (!lines.Any())
				{
					foreach (var choice in account) result.ImportRow(choice);
					continue;
				}
				var current = account.First();
				foreach (var line in lines)
					result.Rows.Add(current["accountName"], line["amount"], line["notes"], current["accountID"]);
			}
			return result;
		}

		private void getAjoor(string EntryID)
		{
			ajoorAmount = "0";
			dtAjoorAccounts = Requests.getData("select accountName,cast('' as nvarchar(64)) as amount,cast(coalesce(tblAjoor.notes,N'') as nvarchar(max)) as notes,tblAccounts.id as accountID,tblAjoor.amount as storedFee from tblAccounts left join tblAjoor on tblAjoor.accountid=tblaccounts.id and EntryID=" + EntryID + " where fatherNumber=" + PurchaseFeesParentSql + " and accounttype='فرعي'");
			if (dtAjoorAccounts.Columns.Contains("storedFee"))
			{
				foreach (DataRow row in dtAjoorAccounts.Rows)
					row["amount"] = StoredAmount(row["storedFee"])?.ToString("0.############################", CultureInfo.CurrentCulture) ?? "";
				dtAjoorAccounts.Columns.Remove("storedFee");
			}
		}

		private void BindMaterials(DataTable materials)
		{
			bindingMaterials = true;
			try
			{
				dtMaterials = materials;
				cmbMaterial.DisplayMember = "materialName";
				cmbMaterial.ValueMember = "id";
				cmbMaterial.DataSource = dtMaterials;
				cmbMaterial.SelectedIndex = -1;
			}
			finally { bindingMaterials = false; }
		}

		private static (DataTable Payment, DataTable FeesPayment, DataTable Suppliers, DataTable Currencies) ReadAccountLists(
			DataTable accounts, DataTable currencies)
		{
			var payment = dataAcess.AccountListSource.Read(() => myData.cloneDataTable(accounts, "(" + dataAcess.ConfiguredAccounts.ChildrenFilter("CashParentAccountNumber") + ") or accountNumber like '1238%'"));
			return (payment, myData.cloneDataTable(payment), myData.cloneDataTable(accounts, "accountNumber like '1238%'"), myData.cloneDataTable(currencies));
		}

		private void BindAccountLists((DataTable Payment, DataTable FeesPayment, DataTable Suppliers, DataTable Currencies) lists)
		{
			dataClass.BindAccountList(cmbAjoorAccount, lists.FeesPayment);
			dataClass.BindAccountList(cmbInvoiceAccount, lists.Payment);
			dataClass.BindAccountList(cmbMored, lists.Suppliers);
			cmbCurrencies.DisplayMember = "currencyName";
			cmbCurrencies.ValueMember = "id";
			cmbCurrencies.DataSource = lists.Currencies;
		}

		private void InitializeFeeTypes()
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("thevalue");
			dataTable.Columns.Add("theText");
			dataTable.Rows.Add("1", "احتساب ضمن تكلفة الشراء");
			dataTable.Rows.Add("2", "احتساب كمصاريف اخرى");
			cmbAjoorType.DataSource = dataTable;
			cmbAjoorType.DisplayMember = "theText";
			cmbAjoorType.ValueMember = "thevalue";
			cmbAjoorType.SelectedIndex = 0;
			cmbAjoorType.SelectedValue = "1";
			cmbAjoorType.Enabled = false;
		}

		private void clear(bool focusSupplier = true)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			ButtonX buttonX = btnPumpEdit;
			ButtonX buttonX2 = btnPumpDelete;
			bool flag = (btnPrintInvoice.Enabled = false);
			bool enabled = (buttonX2.Enabled = flag);
			buttonX.Enabled = enabled;
			btnViewTankDistribution.Enabled = false;
			historyMaterialId = 0;
			savedStockPrice = null;
			txtPreviousNetPrice.SetAmount(null);
			txtPerviousBuyPrice.SetAmount(null);
			cmbMaterial.SelectedIndex = -1;
			cmbMaterial.Text = "";
			txtQuantity.Clear();
			txtMaterialAmount.Clear();
			txtSalePrice.Clear();
			txtAlltotal.Text = "0";
			txtBuyPrice.SetAmount(null);
			txtPayAmount.Clear();
			txtPaidAmount.Clear();
			txtNote.Clear();
			if (focusSupplier) dataAcess.Presentation.NativeInputState.Focus(cmbMored);
			clearHint();
			UpdatePaymentControls();
			EntryID = "0";
		}

		private bool referesh(bool reloadEntryLists = true, bool rebindAccounts = false)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			DataTable materials = null, fees = null;
			if (reloadEntryLists)
			{
				materials = Requests.getData(MaterialsSql);
				fees = Requests.getData(FeeAccountsSql);
				if (!ValidateEntryLists(materials, fees, showError: true)) return false;
			}
			var invoices = Requests.getData(@"SELECT b.id AS [رقم الفاتورة], supplier.AccountName AS [المورد],
    c.CurrencyName AS [عملة الفاتورة], m.materialName AS [المادة], ABS(b.quantity) AS [الكمية],
    ABS(b.buyPrice) AS [سعر الشراء], ABS(b.materialAmount) AS [قيمة الفاتورة], ABS(b.ajoorTotal) AS [قيمة الاجور],
    ABS(b.invoiceTotalAmount) AS [اجمالي الفاتورة], ABS(b.payAmount) AS [المدفوع], b.paidAmount AS [المتبقي],
    payment.AccountName AS [حساب دفع الفاتورة], fees.AccountName AS [حساب دفع الاجور], b.salePrice AS [سعر البيع],
    b.ajoorPushType AS [طريقة حساب الاجور], b.perQuantity AS [الكمية السابقة], b.perSalePrice AS [السعر السابق],
    e.Notes AS [ملاحظات], CONVERT(varchar(10),e.TheDate,103) AS [التاريخ], ABS(b.perQuantity+b.quantity) AS [اجمالي الكمية],
    CASE WHEN b.perSalePrice<>0 THEN ABS(b.salePrice-b.perSalePrice) ELSE 0 END AS [فارق السعر],
    CASE WHEN b.perSalePrice<>0 THEN ABS((b.salePrice-b.perSalePrice)*b.perQuantity) ELSE 0 END AS [فارق القيمة],
    b.EntryID,b.quantity AS tankInvoiceQuantity
FROM tblBuyMaterials b JOIN tblEntries e ON e.id=b.entryID JOIN tblMaterials m ON m.id=b.materialID
JOIN tblCurrencies c ON c.id=b.currencyID JOIN tblAccounts supplier ON supplier.id=b.moredAccountID
LEFT JOIN tblAccounts payment ON payment.id=b.invoicePushAccountID LEFT JOIN tblAccounts fees ON fees.id=b.ajoorPushAccountID"
				+ " WHERE 1=1" + AccountVisibility.DocumentAnd("e.ID") +
				(dtp_show.Enabled ? " AND " + ReportDateRange.Day(dtp_show.Value).Predicate("e.TheDate") : ""));
			if (!invoices.Columns.Contains("EntryID"))
			{
				msg.errorMsg(ReadError(invoices, "تعذر تحميل فواتير المشتريات."));
				invoices.Dispose();
				materials?.Dispose();
				fees?.Dispose();
				return false;
			}
			isSelect = false;
			if (reloadEntryLists)
			{
				if (rebindAccounts) BindAccountLists(ReadAccountLists(ReferenceData.Accounts("accounttype='فرعي'"), dataClass.dtCurrencies));
				BindMaterials(materials);
				SetFeeAccounts(fees);
				SetEntryListsReady(true);
			}
			dgvPumps.DataSource = invoices;
			clear();
			return true;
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

		private void buttonX4_Click(object sender, EventArgs e)
		{
			Close();
		}

		private static decimal? StoredAmount(object value)
		{
			return PurchasePriceHistory.ReadAmount(value);
		}

		private void InvoiceInputEdited(object sender, EventArgs e)
		{
			var input = (PurchaseNumberBox)sender;
			if (loadingSavedInvoice || !dataAcess.Presentation.NativeInputState.Focused(input)) return;
			try
			{
				if (input == txtQuantity || input == txtBuyPrice || input == txtMaterialAmount)
				{
					savedStockPrice = null;
					if (input == txtMaterialAmount || (input == txtQuantity && !txtBuyPrice.Amount.HasValue && txtMaterialAmount.Amount.HasValue))
						txtBuyPrice.SetAmount(txtQuantity.Value > 0 ? txtMaterialAmount.Amount / txtQuantity.Value : null);
					else
						txtMaterialAmount.SetAmount(txtQuantity.Amount * txtBuyPrice.Amount);
					UpdateTotals();
				}
				if (input == txtQuantity || input == txtSalePrice) UpdateComparison();
				if (input == txtPayAmount) UpdateBalance();
			}
			catch (OverflowException)
			{
				txtAlltotal.SetAmount(null);
			}
		}

		private void UpdateComparison()
		{
			txtAllquantity.SetAmount(txtPerviuosQuantity.Value + txtQuantity.Value);
			txtCurrenySalePrice.SetAmount(txtSalePrice.Amount, CurrenySalePrice);
			decimal? difference = txtPerviousPrice.Value > 0 && txtSalePrice.Value > 0
				? txtSalePrice.Value - txtPerviousPrice.Value : (decimal?)null;
			txtDefferentPrice.SetAmount(difference, DefferentPrice);
			txtDeffAmount.SetAmount(difference * txtPerviuosQuantity.Value, DeffAmount);
			foreach (var field in new[] { txtDefferentPrice, txtDeffAmount })
			{
				field.BackColor = field.Value > 0 ? Color.Aquamarine : field.Value < 0 ? Color.Red : Color.White;
				field.ForeColor = field.Value == 0 ? Color.Gray : Color.Black;
			}
		}

		private void UpdateBalance() => txtPaidAmount.SetAmount(txtAlltotal.Value - txtPayAmount.Value);

		private void UpdatePaymentControls()
		{
			cmbAjoorAccount.Enabled = cmbAjoorType.Enabled = txtAjoor.Value != 0;
			cmbInvoiceAccount.Enabled = txtMaterialAmount.Amount.HasValue;
		}

		private void UpdateTotals()
		{
			txtAlltotal.SetAmount(txtMaterialAmount.Value + txtAjoor.Value);
			UpdateBalance();
			UpdatePaymentControls();
		}

		private string getCellValue(DataGridViewCell cell)
		{
			if (cell.FormattedValue != null)
			{
				return cell.FormattedValue.ToString();
			}
			return "";
		}

		private void getSelect()
		{
			int rowIndex = dgvPumps.CurrentCell == null ? -1 : dgvPumps.CurrentCell.RowIndex;
			if (rowIndex < 0 || rowIndex >= dgvPumps.Rows.Count || dgvPumps.Rows[rowIndex].IsNewRow) return;
			DataGridViewRow row = dgvPumps.Rows[rowIndex];
			long savedEntry;
			if (!long.TryParse(getCellValue(row.Cells["EntryID"]), out savedEntry) || savedEntry <= 0) return;
			loadingSavedInvoice = true;
			try
			{
				txtInvoiceNumber.Text = getCellValue(row.Cells[0]);
				cmbMored.Text = getCellValue(row.Cells[1]);
				cmbCurrencies.Text = getCellValue(row.Cells[2]);
				cmbMaterial.Text = getCellValue(row.Cells[3]);
				txtQuantity.SetAmount(StoredAmount(dgvPumps.Columns.Contains("tankInvoiceQuantity") ? row.Cells["tankInvoiceQuantity"].Value : row.Cells[4].Value));
				savedStockPrice = StoredAmount(row.Cells[5].Value);
				txtMaterialAmount.SetAmount(StoredAmount(row.Cells[6].Value));
				txtAjoor.SetAmount(StoredAmount(row.Cells[7].Value), Ajoor);
				txtAlltotal.SetAmount(StoredAmount(row.Cells[8].Value));
				txtPayAmount.SetAmount(StoredAmount(row.Cells[9].Value));
				txtPaidAmount.SetAmount(StoredAmount(row.Cells[10].Value));
				cmbInvoiceAccount.Text = getCellValue(row.Cells[11]);
				cmbAjoorAccount.Text = getCellValue(row.Cells[12]);
				txtSalePrice.SetAmount(StoredAmount(row.Cells[13].Value));
				cmbAjoorType.Text = getCellValue(row.Cells[14]);
				txtPerviuosQuantity.SetAmount(StoredAmount(row.Cells[15].Value), PerviuosQuantity);
				txtPerviousPrice.SetAmount(StoredAmount(row.Cells[16].Value), PerviousPrice);
				txtNote.Text = getCellValue(row.Cells[17]);
				dtp.Value = BusinessDate.Read(row.Cells[18].Value);
				loadedTransactionDate = dtp.Value;
				txtBuyPrice.SetAmount(txtQuantity.Value > 0 ? txtMaterialAmount.Amount / txtQuantity.Value : savedStockPrice);
				UpdatePaymentControls();
				UpdateComparison();
				EntryID = savedEntry.ToString(CultureInfo.InvariantCulture);
				btnPumpEdit.Enabled = btnPumpDelete.Enabled = btnPrintInvoice.Enabled = btnViewTankDistribution.Enabled = true;
				getAjoor(EntryID);
			}
			finally { loadingSavedInvoice = false; }
			RefreshPurchaseHistory(false);
		}

		private void dgvPumps_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (!isSelect)
			{
				getSelect();
				isSelect = true;
			}
		}

		private void dgvPumps_SelectionChanged(object sender, EventArgs e)
		{
			if (isSelect)
			{
				isSelect = true;
				getSelect();
			}
		}

		private void btnAddPump_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Add")) return;
			if (!checkValues() || !SaveWithTankDistribution(false)) return;
			if (Station_System.Properties.Settings.Default.AutoPrint) PrintInvoice();
			referesh();
		}

		private void btnPumpEdit_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Edit")) return;
			if (checkValues(isEdit: true) && SaveWithTankDistribution(true)) referesh();
		}

		private bool SaveWithTankDistribution(bool isEdit)
		{
			if (!dataAcess.TransactionDate.Confirm(this, dtp.Value, isEdit ? loadedTransactionDate : null)) return false;
			try
			{
				decimal liters = IncomingInvoiceUi.ReadQuantity(txtQuantity.Value.ToString(CultureInfo.CurrentCulture));
				if (liters <= 0m) throw new ArgumentException("أدخل كمية واردة أكبر من صفر.");
				var materials = new List<SalesReturnMaterialQuantity>
				{
					new SalesReturnMaterialQuantity
					{
						MaterialId = Convert.ToInt64(cmbMaterial.SelectedValue, CultureInfo.InvariantCulture),
						MaterialName = cmbMaterial.Text, Quantity = liters
					}
				};
				long saved = IncomingInvoiceUi.Save(this, allQuery, materials, dtp.Value, txtNote.Text,
					IncomingDocumentType, isEdit ? long.Parse(EntryID, CultureInfo.InvariantCulture) : 0L, proposedDebits);
				if (saved == 0) return false;
				ReferenceData.Invalidate(ReferenceKind.Materials);
				EntryID = saved.ToString(CultureInfo.InvariantCulture);
				msg.infMsg();
				return true;
			}
			catch (Exception ex)
			{
				msg.errorMsg("تعذر حفظ فاتورة الشراء وتوزيع الخزانات.\n" + ex.Message);
				return false;
			}
		}

		private void btnPumpDelete_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Cancel")) return;
			long entryId;
			if (!long.TryParse(EntryID, out entryId) || entryId <= 0)
			{
				msg.errorMsg("يجب تحديد سجل لحذفه");
				return;
			}
			if (!msg.questionMsg("هل ترغب في الغاء الفاتورة المحددة؟")) return;
			if (IncomingInvoiceUi.Delete("delete from tblEntries where id=" + entryId.ToString(CultureInfo.InvariantCulture),
				entryId, IncomingDocumentType)) referesh();
		}

		private void cmbMored_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmbMored_SelectedValueChanged(object sender, EventArgs e)
		{
			if (dataAcess.Presentation.NativeInputState.Focused(cmbMored))
			{
				cmbAjoorAccount.SelectedValue = cmbMored.SelectedValue;
			}
		}

		private static bool Positive(PurchaseNumberBox box, string caption)
		{
			if (box.Value > 0) return true;
			msg.errorMsg("يجب إدخال " + caption + " بشكل صحيح");
			dataAcess.Presentation.NativeInputState.Focus(box);
			return false;
		}

		private bool checkValues(bool isEdit = false)
		{
			if (isEdit)
			{
				if (EntryID == "0" || EntryID == "")
				{
					msg.errorMsg("يجب تحديد سجل لتعديله");
					return false;
				}
				if (!msg.questionMsg("هل ترغب في تعديل بيانات الفاتورة المحددة؟"))
				{
					return false;
				}
			}
			if (!events.checkComboboxEX(ref cmbMored, "المورد"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbMaterial, "المادة"))
			{
				return false;
			}
			if (!Positive(txtQuantity, "الكمية"))
			{
				return false;
			}
			if (!Positive(txtMaterialAmount, "قيمة الفاتورة"))
			{
				return false;
			}
			if (!Positive(txtSalePrice, "سعر بيع اللتر"))
			{
				return false;
			}
			if (!Positive(txtBuyPrice, "سعر شراء اللتر"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbCurrencies, "العملة"))
			{
				return false;
			}
			if (txtAjoor.Value != 0)
			{
				if (!events.checkComboboxEX(ref cmbAjoorType, "طريقة حساب الاجور"))
				{
					return false;
				}
				if (!events.checkComboboxEX(ref cmbAjoorAccount, "حساب دفع الاجور"))
				{
					return false;
				}
			}
			if (txtPayAmount.Value != 0 && !events.checkComboboxEX(ref cmbInvoiceAccount, "حساب دفع القيمة"))
			{
				return false;
			}
			if (!txtAlltotal.Amount.HasValue)
			{
				msg.errorMsg("تحقق من قيمة الفاتورة والكمية المدخلة.");
				return false;
			}
			if (txtDeffAmount.Value != 0 && Requests.getData("select * from tblChangePrice where newPrice=" + SqlNumber(txtSalePrice.Value) +
				" and materialId=" + cmbMaterial.SelectedValue + " and abs(deffAmount)=" + SqlNumber(Math.Abs(txtDeffAmount.Value))).Rows.Count <= 0)
			{
				if (!msg.questionMsg("توجد هناك فوارق في تغيير سعر البيع لمادة ال" + cmbMaterial.Text + "\nاضغط على نعم لاضافة هذه الفوارق او اضغط لا للعودة"))
				{
					return false;
				}
				if (!dataAcess.BranchPermissions.CheckOpen(nameof(frmChangePrices))) return false;
				using var obj = new frmChangePrices();
				obj.FormBorderStyle = FormBorderStyle.FixedSingle;
				obj.WindowState = FormWindowState.Maximized;
				obj.ShowDialog();
				return false;
			}
			try { allQuery = BuildInvoiceQuery(isEdit); }
			catch (OverflowException)
			{
				msg.errorMsg("تتجاوز قيمة الفاتورة أو مقابلها بالعملة المحلية النطاق المسموح.");
				return false;
			}
			return true;
		}

		// Let the destination column parse the digits directly. A SQL numeric literal first converted
		// to legacy FLOAT by SQL Server 2008 can change an existing amount by one binary digit.
		private static string SqlNumber(decimal value) => "'" + value.ToString("0.############################", CultureInfo.InvariantCulture) + "'";
		private static string SqlText(string value) => value.Replace("'", "''");

		private string BuildInvoiceQuery(bool isEdit)
		{
			string supplier = dataTypes.comboboxValue(cmbMored), material = dataTypes.comboboxValue(cmbMaterial);
			string currency = dataTypes.comboboxValue(cmbCurrencies), payment = cmbInvoiceAccount.SelectedIndex >= 0 ? dataTypes.comboboxValue(cmbInvoiceAccount) : "0";
			string feesAccount = cmbAjoorAccount.SelectedIndex >= 0 ? dataTypes.comboboxValue(cmbAjoorAccount) : "0";
			string feeMode = SqlText(cmbAjoorType.Text);
			string warehouse = Convert.ToString(dtMaterials.Rows[cmbMaterial.SelectedIndex]["storageID"], CultureInfo.InvariantCulture);
			// The invoice editor shows the supplier's net price. Inventory keeps the original capitalization rule.
			decimal stockCost = savedStockPrice ?? (cmbAjoorType.SelectedIndex == 0 && txtAjoor.Value != 0
				? txtAlltotal.Value / txtQuantity.Value : txtBuyPrice.Value);
			string cost = SqlNumber(stockCost), sale = SqlNumber(txtSalePrice.Value), qty = SqlNumber(txtQuantity.Value);
			string amount = SqlNumber(txtMaterialAmount.Value), total = SqlNumber(txtAlltotal.Value), fees = SqlNumber(txtAjoor.Value);
			string paid = SqlNumber(txtPayAmount.Value), balance = SqlNumber(txtPaidAmount.Value);
			string previousQty = SqlNumber(txtPerviuosQuantity.Value), previousSale = SqlNumber(txtPerviousPrice.Value);
			string note = SqlText(txtNote.Text);
			string date = dtp.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
			string query;
			if (isEdit)
			{
				query = updateQuery.q1_declareAll(EntryID) +
					$"update tblEntries set TheDate='{date}', Notes=N'{note}', UserID={clsSettings.userID}, EnterTime=getdate(), TheYear={dtp.Value.Year} where id=@EntryID; ";
				query += updateQuery.q3_updateDoc($"update tblBuyMaterials set moredAccountID={supplier}, materialID={material}, invoicePushAccountID={payment}, ajoorPushAccountID={feesAccount}, paidAccountID={payment}, currencyID={currency}, quantity={qty}, materialAmount={amount}, invoiceTotalAmount={total}, payAmount={paid}, paidAmount={balance}, ajoorTotal={fees}, buyPrice={cost}, salePrice={sale}, ajoorPushType=N'{feeMode}', perQuantity={previousQty}, perSalePrice={previousSale}");
				query += updateQuery.q4_updateOther($"update tblStation_EntriesDetails set materialID={material}, storageID={warehouse}, quitity={qty}, price={cost} where EntryID=@EntryID;");
				query += updateQuery.q4_updateOther("delete from tblAjoor where EntryID=@EntryID; delete from tblEntriesDetails where parentID=@EntryID;");
			}
			else
			{
				query = insertQuery.q1_declareAll() +
					$"insert into tblEntries (EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear) values(0,0,N'{IncomingDocumentType}',0,'{date}',N'{note}',{clsSettings.userID},1,0,getdate(),{dtp.Value.Year}); set @EntryID=scope_identity(); ";
				query += insertQuery.q3_insertDoc("tblBuyMaterials", $"insert into tblBuyMaterials (EntryID,moredAccountID,materialID,invoicePushAccountID,ajoorPushAccountID,paidAccountID,currencyID,quantity,materialAmount,invoiceTotalAmount,payAmount,paidAmount,ajoorTotal,buyPrice,salePrice,ajoorPushType,perQuantity,perSalePrice) values(@EntryID,{supplier},{material},{payment},{feesAccount},{payment},{currency},{qty},{amount},{total},{paid},{balance},{fees},{cost},{sale},N'{feeMode}',{previousQty},{previousSale})");
				query += insertQuery.q4_updateEntries();
				query += insertQuery.q6_insertOther($"insert into tblStation_EntriesDetails (materialID,storageID,quitity,price,EntryID) values({material},{warehouse},{qty},{cost},@EntryID);");
			}
			query += $" update tblMaterials set materialPrice={sale} where id={material}; ";
			return query + BuildPostings(supplier, feesAccount, payment, currency) + (isEdit ? updateQuery.q6_end() : insertQuery.q7_end());
		}

		private string proposedDebits;

		private string BuildPostings(string supplier, string feeAccount, string payment, string currency)
		{
			var entries = new System.Text.StringBuilder();
			proposedDebits = "";
			decimal rate = StoredAmount(dataClass.dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"]) ?? 0m;
			string liters = txtQuantity.Text + " لتر " + cmbMaterial.Text + " ";
			string unitPrice = "من المورد " + cmbMored.Text + " من سعر " + txtBuyPrice.Text + " " + cmbCurrencies.Text + " ";
			string paidMemo = "مقابل دفع من قيمة فاتورة شراء " + liters;
			bool capitalize = cmbAjoorType.SelectedIndex == 0;
			decimal fees = txtAjoor.Value, amount = txtMaterialAmount.Value, total = txtAlltotal.Value, paid = txtPayAmount.Value;
			string feeDetail = fees != 0 ? "مضاف اليها الاجور والتكاليف الموضحة في الفاتورة بقيمة " + txtAjoor.Text + " " : "";
			void Post(decimal signed, string account, string description)
			{
				proposedDebits += AccountCeilingPosting.Line(long.Parse(account,CultureInfo.InvariantCulture),signed,signed * rate);
				entries.Append($" insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,{SqlNumber(signed)},{currency},{SqlNumber(signed * rate)},{account},N'{SqlText(description + txtNote.Text)}',0,{clsSettings.userID},getdate()); ");
			}
			Post(-(capitalize ? total : amount), dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber"), "مقابل شراء " + liters + unitPrice +
				(capitalize && fees != 0 ? "مضاف الاجور والتكاليف الى قيمة البضاعة " + txtAjoor.Text + " " : ""));
			if (fees != 0)
				foreach (DataRow row in dtAjoorAccounts.Rows)
				{
					decimal fee = StoredAmount(row["amount"]) ?? 0m;
					if (fee == 0) continue;
					entries.Append($" insert into tblAjoor (EntryID,accountID,amount,currencyID,notes) values(@EntryID,{row["accountID"]},{SqlNumber(fee)},{currency},N'{SqlText(Convert.ToString(row["notes"]))}'); ");
					if (!capitalize) Post(-fee, Convert.ToString(row["accountID"]), "مقابل اجور " + row["accountName"] +
						" في فاتورة شراء " + cmbMaterial.Text + " " + unitPrice + row["notes"] + " ");
				}
			bool sameAccount = supplier == feeAccount;
			Post(fees != 0 && sameAccount ? total : amount, supplier, "مقابل شراء " + liters + (sameAccount ? feeDetail : ""));
			if (fees != 0 && !sameAccount) Post(fees, feeAccount, "مقابل اجور وتكاليف فاتورة شراء " + liters);
			if (paid != 0)
			{
				Post(paid, payment, paidMemo + feeDetail);
				decimal toSupplier = sameAccount || feeAccount == "0" ? paid : Math.Min(paid, amount);
				Post(-toSupplier, supplier, paidMemo + (sameAccount ? feeDetail : ""));
				if (paid > toSupplier) Post(-(paid - toSupplier), feeAccount, "مقابل دفع من قيمة اجور فاتورة شراء " + liters);
			}
			return entries.ToString();
		}

		private void btnPrintInvoice_Click(object sender, EventArgs e)
		{
			PrintInvoice();
		}

		private void PrintInvoice()
		{
			if (!dataAcess.BranchPermissions.Check(this, "Print")) return;
			if (dgvPumps.Rows.Count <= 1)
			{
				return;
			}
			List<printModel> list = new List<printModel>();
			for (int i = 0; i < dtAjoorAccounts.Rows.Count; i++)
			{
				if (dataTypes.getDouble(dtAjoorAccounts.Rows[i]["amount"].ToString()) != 0.0)
				{
					if (list.Count() <= 0)
					{
						printModel item = new printModel
						{
							param0 = cmbMored.Text,
							param1 = cmbCurrencies.Text,
							param2 = cmbMaterial.Text,
							param3 = dataTypes.FormatNumber(dataTypes.getDouble(txtQuantity.Text)),
							param4 = "لتر",
							param5 = txtSalePrice.Text,
							param6 = dataTypes.FormatNumber(dataTypes.getDouble(txtMaterialAmount.Text)),
							param7 = ((txtAjoor.Text.Trim() != Ajoor && txtAjoor.Text.Trim() != "") ? dataTypes.FormatNumber(dataTypes.getDouble(txtAjoor.Text)) : "0"),
							param8 = dataTypes.FormatNumber(dataTypes.getDouble(txtBuyPrice.Text)),
							param9 = dataTypes.FormatNumber(dataTypes.getDouble(txtAlltotal.Text)),
							param10 = dataTypes.FormatNumber(dataTypes.getDouble(txtPayAmount.Text)),
							param11 = dataTypes.FormatNumber(dataTypes.getDouble(txtPaidAmount.Text)),
							param12 = txtNote.Text,
							param13 = dtAjoorAccounts.Rows[i]["accountName"].ToString(),
							param14 = dataTypes.FormatNumber(dataTypes.getDouble(dtAjoorAccounts.Rows[i]["amount"].ToString())),
							param15 = dtAjoorAccounts.Rows[i]["notes"].ToString(),
							param16 = ((txtInvoiceNumber.Text.Trim() != InvoiceNumber) ? txtInvoiceNumber.Text : dgvPumps.Rows.Count.ToString()),
							param17 = BusinessDate.Display(dtp.Value),
							param18 = ((txtAjoor.Text.Trim() != Ajoor && txtAjoor.Text.Trim() != "" && txtAjoor.Text.Trim() != "0" && cmbAjoorType.SelectedIndex == 0) ? ("(" + cmbAjoorType.Text + ")") : ""),
							param19 = ((txtAjoor.Text.Trim() != Ajoor && txtAjoor.Text.Trim() != "" && txtAjoor.Text.Trim() != "0") ? cmbAjoorAccount.Text : ""),
							param20 = ((txtPayAmount.Text.Trim() != "" && txtPayAmount.Text.Trim() != "0") ? cmbInvoiceAccount.Text : "")
						};
						list.Add(item);
					}
					else
					{
						printModel item2 = new printModel
						{
							param13 = dtAjoorAccounts.Rows[i]["accountName"].ToString(),
							param14 = dataTypes.FormatNumber(dataTypes.getDouble(dtAjoorAccounts.Rows[i]["amount"].ToString())),
							param15 = dtAjoorAccounts.Rows[i]["notes"].ToString()
						};
						list.Add(item2);
					}
				}
			}
			if (list.Count() <= 0)
			{
				printModel item3 = new printModel
				{
					param0 = cmbMored.Text,
					param1 = cmbCurrencies.Text,
					param2 = cmbMaterial.Text,
					param3 = dataTypes.FormatNumber(dataTypes.getDouble(txtQuantity.Text)),
					param4 = "لتر",
					param5 = txtSalePrice.Text,
					param6 = dataTypes.FormatNumber(dataTypes.getDouble(txtMaterialAmount.Text)),
					param7 = ((txtAjoor.Text.Trim() != Ajoor && txtAjoor.Text.Trim() != "") ? dataTypes.FormatNumber(dataTypes.getDouble(txtAjoor.Text)) : "0"),
					param8 = dataTypes.FormatNumber(dataTypes.getDouble(txtBuyPrice.Text)),
					param9 = dataTypes.FormatNumber(dataTypes.getDouble(txtAlltotal.Text)),
					param10 = dataTypes.FormatNumber(dataTypes.getDouble(txtPayAmount.Text)),
					param11 = dataTypes.FormatNumber(dataTypes.getDouble(txtPaidAmount.Text)),
					param12 = txtNote.Text,
					param13 = "",
					param14 = "",
					param15 = "",
					param16 = ((txtInvoiceNumber.Text.Trim() != InvoiceNumber) ? txtInvoiceNumber.Text : dgvPumps.Rows.Count.ToString()),
					param17 = BusinessDate.Display(dtp.Value),
					param18 = ((txtAjoor.Text.Trim() != Ajoor && txtAjoor.Text.Trim() != "" && txtAjoor.Text.Trim() != "0" && cmbAjoorType.SelectedIndex == 0) ? ("(" + cmbAjoorType.Text + ")") : ""),
					param19 = ((txtAjoor.Text.Trim() != Ajoor && txtAjoor.Text.Trim() != "" && txtAjoor.Text.Trim() != "0") ? cmbAjoorAccount.Text : ""),
					param20 = ((txtPayAmount.Text.Trim() != "" && txtPayAmount.Text.Trim() != "0") ? cmbInvoiceAccount.Text : "")
				};
				list.Add(item3);
			}
			frmShowReport frmShowReport = new frmShowReport("", new ReportParameter[1]
			{
				new ReportParameter("userName", clsSettings.userName)
			});
			frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
			frmShowReport.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", list));
			frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System.PL.stationSystem.reports.specialBuyRpt.rdlc";
			frmShowReport.reportViewer1.LocalReport.Refresh();
			frmShowReport.ShowDialog();
		}

		private async void frmSpecialBuies_Shown(object sender, EventArgs e)
		{
			await EnsureOpeningListsAsync(showError: false);
		}

		private Task<bool> EnsureOpeningListsAsync(bool showError) => entryListsReady ? Task.FromResult(true) :
			openingLists ?? (openingLists = LoadOpeningListsAsync(showError));

		private async Task<bool> LoadOpeningListsAsync(bool showError)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			using var request = new CancellationTokenSource();
			openingCancellation = request;
			var session = dataAccessLayer.con;
			try
			{
				await Dispatcher.Yield(DispatcherPriority.Background);
				if (request.IsCancellationRequested || IsDisposed || Disposing || !ReferenceEquals(session, dataAccessLayer.con)) return false;
				long accountRevision = AccountListSource.Revision;
				var accounts = ReferenceData.Accounts("accounttype='فرعي'");
				var currencies = dataClass.dtCurrencies;
				var listsTask = Task.Run(() => ReadAccountLists(accounts, currencies), request.Token);
				var materialsTask = readOpeningTable(MaterialsSql, request.Token);
				var feesTask = readOpeningTable(FeeAccountsSql, request.Token);
				await Task.WhenAll(listsTask, materialsTask, feesTask);

				var lists = listsTask.Result;
				var materials = materialsTask.Result;
				var fees = feesTask.Result;
				bool current = !request.IsCancellationRequested && !IsDisposed && !Disposing && ReferenceEquals(session, dataAccessLayer.con);
				if (!current || !ValidateEntryLists(materials, fees, showError))
				{
					lists.Payment.Dispose();
					lists.FeesPayment.Dispose();
					lists.Suppliers.Dispose();
					lists.Currencies.Dispose();
					if (!current) { materials.Dispose(); fees.Dispose(); }
					return false;
				}
				BindAccountLists(lists);
				BindMaterials(materials);
				SetFeeAccounts(fees);
				SetEntryListsReady(true);
				if (accountRevision != AccountListSource.Revision) RefreshFeeAccounts();
				return true;
			}
			catch (OperationCanceledException) when (request.IsCancellationRequested) { return false; }
			finally { openingLists = null; openingCancellation = null; }
		}

		private void SetEntryListsReady(bool ready)
		{
			entryListsReady = ready;
			cmbMored.Enabled = cmbMaterial.Enabled = cmbCurrencies.Enabled = buttonX1.Enabled = btnAddPump.Enabled = ready;
			btnPumpRef.AccessibleDescription = ready ? null : "تحميل قوائم المواد وحسابات الأجور";
			UpdatePaymentControls();
		}

		private bool ValidateEntryLists(DataTable materials, DataTable fees, bool showError)
		{
			if (materials.Columns.Contains("materialName") && fees.Columns.Contains("accountID")) return true;
			string message = materials.Columns.Contains("materialName") ? ReadError(fees, "تعذر تحميل حسابات الأجور.") :
				ReadError(materials, "تعذر تحميل قائمة المواد.");
			materials.Dispose();
			fees.Dispose();
			btnPumpRef.AccessibleDescription = message;
			if (showError) msg.errorMsg(message);
			return false;
		}

		private static string ReadError(DataTable table, string message) => table.Columns.Contains("error") && table.Rows.Count > 0 ?
			message + Environment.NewLine + Convert.ToString(table.Rows[0]["error"]) : message;

		private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
		{
			cls_events.checkMumbers(sender, e);
		}

		private void cmbAjoorType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (dataAcess.Presentation.NativeInputState.Focused(cmbAjoorType) && !loadingSavedInvoice) savedStockPrice = null;
		}

		private void buttonX1_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Fees")) return;
			if (dtAjoorAccounts.Rows.Count <= 0)
			{
				msg.warningMsg("يجب تحديد حسابات الاجور قبل تنفيذ هذه العملية");
				SetFeeAccounts(Requests.getData(FeeAccountsSql));
				return;
			}
			var drafts = dtAjoorAccounts;
			using (var dialog = new frmAddAjoor(ref drafts))
				if (dialog.ShowDialog(this) != DialogResult.OK) return;
			if (!ReferenceEquals(dtAjoorAccounts, drafts))
				dtAjoorAccounts = MergeFeeChoices(dtAjoorAccounts, drafts);
			ApplyFeeTotal(FeeTotal(dtAjoorAccounts));
		}

		private static decimal FeeTotal(DataTable fees) => fees.AsEnumerable().Sum(row => StoredAmount(row["amount"]) ?? 0m);

		private void ApplyFeeTotal(decimal fees)
		{
			if (fees != txtAjoor.Value) savedStockPrice = null;
			txtAjoor.SetAmount(fees != 0m ? fees : (decimal?)null, Ajoor);
			UpdateTotals();
		}

		private void getMaterials()
		{
			var row = cmbMaterial.SelectedItem as DataRowView;
			txtPerviuosQuantity.SetAmount(StoredAmount(row?["quitity"]), PerviuosQuantity);
			txtPerviousPrice.SetAmount(StoredAmount(row?["salePrice"]), PerviousPrice);
		}

		private void cmbMaterial_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (bindingMaterials || loadingSavedInvoice) return;
			getMaterials();
			RefreshPurchaseHistory(true);
		}

		private void InitializePurchaseHistoryControls()
		{
			txtPreviousNetPrice = new PurchaseNumberBox
			{
				Name = "txtPreviousNetPrice", ReadOnly = true, TabStop = false, TextAlign = HorizontalAlignment.Center,
				Font = txtPerviousBuyPrice.Font, Dock = DockStyle.Top, Margin = txtPerviousBuyPrice.Margin
			};
			var netCaption = new Label { Name = "lblPreviousNetPrice", Text = "سعر شراء اخر فاتورة بدون الاجور",
				Dock = DockStyle.Fill, TextAlign = label15.TextAlign, Font = label15.Font, Margin = label15.Margin };
			tableLayoutPanel1.Controls.Add(new PetroXTextField(netCaption, new[] { txtPreviousNetPrice })
				{ Name = "field_txtPreviousNetPrice", Dock = DockStyle.Fill }, 6, 8);
			tableLayoutPanel1.SetColumnSpan(txtPreviousNetPrice.Parent, 2);
			var numberCaption = new Label { Name = "lblInvoiceNumber", Text = "رقم الفاتورة", Font = label4.Font };
			var number = new PetroXTextField(numberCaption, new[] { txtInvoiceNumber })
				{ Name = "field_txtInvoiceNumber", Dock = DockStyle.Fill };
			panelEx2.Controls.Add(number);
			foreach (var box in new[] { txtQuantity, txtBuyPrice, txtMaterialAmount, txtSalePrice, txtPayAmount })
				box.Edited += InvoiceInputEdited;
			btnViewTankDistribution = new ButtonX
			{
				Name = "btnViewTankDistribution", Text = "استعراض توزيع الخزانات",
				Dock = DockStyle.Fill, Enabled = false, Margin = new System.Windows.Forms.Padding(3),
				Style = eDotNetBarStyle.StyleManagerControlled
			};
			tableLayoutPanel1.Controls.Add(btnViewTankDistribution, 4, 10);
			tableLayoutPanel1.SetColumnSpan(btnViewTankDistribution, 2);
			btnViewTankDistribution.Click += delegate
			{
				if (!dataAcess.BranchPermissions.Check(this, "Distribution")) return;
				long entry;
				if (long.TryParse(EntryID, out entry) && entry > 0)
					IncomingInvoiceUi.ShowSaved(this, entry, IncomingDocumentType);
			};
		}

		private void RefreshPurchaseHistory(bool fillInvoice)
		{
			long.TryParse(Convert.ToString(cmbMaterial.SelectedValue, CultureInfo.InvariantCulture), out long material);
			bool prefill = fillInvoice && (material != historyMaterialId || material == 0);
			historyMaterialId = material;
			LastPurchasePrice previous = null;
			string empty = "";
			try { if (material > 0) previous = PurchasePriceHistory.GetLatest(material); }
			catch (System.Data.SqlClient.SqlException) { empty = "تعذر جلب السعر"; }
			catch (InvalidOperationException) { empty = "تعذر جلب السعر"; }
			txtPerviousBuyPrice.SetAmount(previous?.PurchasePriceWithFees, empty);
			txtPreviousNetPrice.SetAmount(previous?.PurchasePriceWithoutFees, empty);
			if (prefill)
			{
				savedStockPrice = null;
				txtBuyPrice.SetAmount(previous?.PurchasePriceWithoutFees);
				txtSalePrice.SetAmount(previous?.SalePrice);
				UpdateComparison();
			}
		}

		private async void btnPumpRef_Click(object sender, EventArgs e)
		{
			if (refreshing) return;
			refreshing = true;
			try
			{
				bool alreadyReady = entryListsReady;
				if (!alreadyReady && (!await EnsureOpeningListsAsync(showError: true) || IsDisposed || Disposing)) return;
				if (referesh(reloadEntryLists: alreadyReady, rebindAccounts: alreadyReady)) cmbAjoorType.SelectedIndex = 0;
			}
			finally { refreshing = false; }
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing) openingCancellation?.Cancel();
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frmSpecialBuies));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgvPumps = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.buttonX4 = new DevComponents.DotNetBar.ButtonX();
			this.txtPerviuosQuantity = new PurchaseNumberBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.txtInvoiceNumber = new System.Windows.Forms.TextBox();
			this.btnPumpDelete = new DevComponents.DotNetBar.ButtonX();
			this.btnAddPump = new DevComponents.DotNetBar.ButtonX();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.txtQuantity = new PurchaseNumberBox();
			this.txtNote = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.cmbMaterial = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbMored = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txtSalePrice = new PurchaseNumberBox();
			this.txtMaterialAmount = new PurchaseNumberBox();
			this.txtAlltotal = new PurchaseNumberBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.lblAccount = new System.Windows.Forms.Label();
			this.txtPaidAmount = new PurchaseNumberBox();
			this.cmbAjoorType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.buttonX5 = new DevComponents.DotNetBar.ButtonX();
			this.label16 = new System.Windows.Forms.Label();
			this.label17 = new System.Windows.Forms.Label();
			this.label18 = new System.Windows.Forms.Label();
			this.label19 = new System.Windows.Forms.Label();
			this.label20 = new System.Windows.Forms.Label();
			this.txtAllquantity = new PurchaseNumberBox();
			this.txtPerviousPrice = new PurchaseNumberBox();
			this.txtCurrenySalePrice = new PurchaseNumberBox();
			this.txtDefferentPrice = new PurchaseNumberBox();
			this.txtAjoor = new PurchaseNumberBox();
			this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
			this.txtBuyPrice = new PurchaseNumberBox();
			this.label8 = new System.Windows.Forms.Label();
			this.txtPayAmount = new PurchaseNumberBox();
			this.cmbCurrencies = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbInvoiceAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbAjoorAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label9 = new System.Windows.Forms.Label();
			this.label14 = new System.Windows.Forms.Label();
			this.dtp = new System.Windows.Forms.DateTimePicker();
			this.btnPumpRef = new DevComponents.DotNetBar.ButtonX();
			this.btnPumpEdit = new DevComponents.DotNetBar.ButtonX();
			this.label13 = new System.Windows.Forms.Label();
			this.cmbShow = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.comboItem3 = new DevComponents.Editors.ComboItem();
			this.comboItem4 = new DevComponents.Editors.ComboItem();
			this.dtp_show = new System.Windows.Forms.DateTimePicker();
			this.btnPrintInvoice = new DevComponents.DotNetBar.ButtonX();
			this.label15 = new System.Windows.Forms.Label();
			this.label22 = new System.Windows.Forms.Label();
			this.txtPerviousBuyPrice = new PurchaseNumberBox();
			this.txtDeffAmount = new PurchaseNumberBox();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).BeginInit();
			this.panelEx2.SuspendLayout();
			base.SuspendLayout();
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "floder.png");
			this.imageList1.Images.SetKeyName(1, "account.png");
			this.openFileDialog1.FileName = "openFileDialog1";
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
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
			this.tableLayoutPanel1.Controls.Add(this.dgvPumps, 0, 12);
			this.tableLayoutPanel1.Controls.Add(this.buttonX4, 7, 11);
			this.tableLayoutPanel1.Controls.Add(this.txtPerviuosQuantity, 7, 1);
			this.tableLayoutPanel1.Controls.Add(this.panelEx2, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpDelete, 3, 11);
			this.tableLayoutPanel1.Controls.Add(this.btnAddPump, 2, 11);
			this.tableLayoutPanel1.Controls.Add(this.label4, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.label5, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.label6, 1, 7);
			this.tableLayoutPanel1.Controls.Add(this.txtQuantity, 2, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtNote, 2, 7);
			this.tableLayoutPanel1.Controls.Add(this.label7, 4, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbMaterial, 5, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbMored, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.txtSalePrice, 2, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtMaterialAmount, 5, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtAlltotal, 5, 4);
			this.tableLayoutPanel1.Controls.Add(this.label1, 4, 2);
			this.tableLayoutPanel1.Controls.Add(this.label2, 4, 4);
			this.tableLayoutPanel1.Controls.Add(this.label3, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.label10, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.label11, 4, 5);
			this.tableLayoutPanel1.Controls.Add(this.label12, 1, 6);
			this.tableLayoutPanel1.Controls.Add(this.lblAccount, 4, 6);
			this.tableLayoutPanel1.Controls.Add(this.txtPaidAmount, 5, 6);
			this.tableLayoutPanel1.Controls.Add(this.cmbAjoorType, 2, 6);
			this.tableLayoutPanel1.Controls.Add(this.buttonX5, 5, 11);
			this.tableLayoutPanel1.Controls.Add(this.label16, 6, 1);
			this.tableLayoutPanel1.Controls.Add(this.label17, 6, 2);
			this.tableLayoutPanel1.Controls.Add(this.label18, 6, 3);
			this.tableLayoutPanel1.Controls.Add(this.label19, 6, 4);
			this.tableLayoutPanel1.Controls.Add(this.label20, 6, 5);
			this.tableLayoutPanel1.Controls.Add(this.txtAllquantity, 7, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtPerviousPrice, 7, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtCurrenySalePrice, 7, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtDefferentPrice, 7, 5);
			this.tableLayoutPanel1.Controls.Add(this.txtAjoor, 5, 3);
			this.tableLayoutPanel1.Controls.Add(this.buttonX1, 4, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtBuyPrice, 2, 5);
			this.tableLayoutPanel1.Controls.Add(this.label8, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtPayAmount, 5, 5);
			this.tableLayoutPanel1.Controls.Add(this.cmbCurrencies, 2, 3);
			this.tableLayoutPanel1.Controls.Add(this.cmbInvoiceAccount, 5, 7);
			this.tableLayoutPanel1.Controls.Add(this.cmbAjoorAccount, 5, 8);
			this.tableLayoutPanel1.Controls.Add(this.label9, 4, 7);
			this.tableLayoutPanel1.Controls.Add(this.label14, 4, 8);
			this.tableLayoutPanel1.Controls.Add(this.dtp, 5, 9);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpRef, 6, 11);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpEdit, 4, 11);
			this.tableLayoutPanel1.Controls.Add(this.label13, 4, 9);
			this.tableLayoutPanel1.Controls.Add(this.cmbShow, 6, 10);
			this.tableLayoutPanel1.Controls.Add(this.dtp_show, 7, 10);
			this.tableLayoutPanel1.Controls.Add(this.btnPrintInvoice, 7, 9);
			this.tableLayoutPanel1.Controls.Add(this.label15, 6, 7);
			this.tableLayoutPanel1.Controls.Add(this.label22, 6, 6);
			this.tableLayoutPanel1.Controls.Add(this.txtPerviousBuyPrice, 7, 7);
			this.tableLayoutPanel1.Controls.Add(this.txtDeffAmount, 7, 6);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 13;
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
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1174, 735);
			this.tableLayoutPanel1.TabIndex = 1;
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
			this.tableLayoutPanel1.SetColumnSpan(this.dgvPumps, 9);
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
			this.dgvPumps.Location = new System.Drawing.Point(3, 326);
			this.dgvPumps.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvPumps.Name = "dgvPumps";
			this.dgvPumps.RowHeadersVisible = false;
			this.dgvPumps.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.dgvPumps.Size = new System.Drawing.Size(1168, 406);
			this.dgvPumps.TabIndex = 15;
			this.dgvPumps.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvPumps_CellClick);
			this.dgvPumps.SelectionChanged += new System.EventHandler(dgvPumps_SelectionChanged);
			this.buttonX4.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX4.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX4.Image = (System.Drawing.Image)resources.GetObject("buttonX4.Image");
			this.buttonX4.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX4.ImageTextSpacing = 5;
			this.buttonX4.Location = new System.Drawing.Point(68, 285);
			this.buttonX4.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.buttonX4.Name = "buttonX4";
			this.buttonX4.Size = new System.Drawing.Size(150, 38);
			this.buttonX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX4.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX4.TabIndex = 9;
			this.buttonX4.Text = "خــــروج";
			this.buttonX4.Click += new System.EventHandler(buttonX4_Click);
			this.txtPerviuosQuantity.BackColor = System.Drawing.Color.White;
			this.txtPerviuosQuantity.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPerviuosQuantity.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.txtPerviuosQuantity.ForeColor = System.Drawing.Color.Gray;
			this.txtPerviuosQuantity.Location = new System.Drawing.Point(69, 35);
			this.txtPerviuosQuantity.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.txtPerviuosQuantity.Name = "txtPerviuosQuantity";
			this.txtPerviuosQuantity.ReadOnly = true;
			this.txtPerviuosQuantity.Size = new System.Drawing.Size(147, 23);
			this.txtPerviuosQuantity.TabIndex = 0;
			this.txtPerviuosQuantity.TabStop = false;
			this.txtPerviuosQuantity.Text = "الكمية المتوفرة حاليا\u064b";
			this.txtPerviuosQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx2, 7);
			this.panelEx2.Controls.Add(this.txtInvoiceNumber);
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx2.Location = new System.Drawing.Point(66, 0);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(1043, 31);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 90;
			this.panelEx2.TabIndex = 1031;
			this.panelEx2.Text = "شاشة مشتريات المشتقات النفطية";
			this.panelEx2.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseDown);
			this.panelEx2.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseMove);
			this.panelEx2.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseUp);
			this.txtInvoiceNumber.BackColor = System.Drawing.Color.White;
			this.txtInvoiceNumber.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.txtInvoiceNumber.ForeColor = System.Drawing.Color.Gray;
			this.txtInvoiceNumber.Location = new System.Drawing.Point(3, 4);
			this.txtInvoiceNumber.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.txtInvoiceNumber.Name = "txtInvoiceNumber";
			this.txtInvoiceNumber.ReadOnly = true;
			this.txtInvoiceNumber.Size = new System.Drawing.Size(143, 23);
			this.txtInvoiceNumber.TabIndex = 0;
			this.txtInvoiceNumber.TabStop = false;
			this.txtInvoiceNumber.Text = "";
			this.txtInvoiceNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.btnPumpDelete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpDelete.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpDelete.Enabled = false;
			this.btnPumpDelete.Image = (System.Drawing.Image)resources.GetObject("btnPumpDelete.Image");
			this.btnPumpDelete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpDelete.ImageTextSpacing = 5;
			this.btnPumpDelete.Location = new System.Drawing.Point(741, 285);
			this.btnPumpDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpDelete.Name = "btnPumpDelete";
			this.btnPumpDelete.Size = new System.Drawing.Size(163, 38);
			this.btnPumpDelete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpDelete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpDelete.TabIndex = 16;
			this.btnPumpDelete.Text = "الغاء الفاتورة";
			this.btnPumpDelete.Click += new System.EventHandler(btnPumpDelete_Click);
			this.btnAddPump.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnAddPump.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnAddPump.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnAddPump.Image = (System.Drawing.Image)resources.GetObject("btnAddPump.Image");
			this.btnAddPump.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnAddPump.ImageTextSpacing = 5;
			this.btnAddPump.Location = new System.Drawing.Point(906, 285);
			this.btnAddPump.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnAddPump.Name = "btnAddPump";
			this.btnAddPump.Size = new System.Drawing.Size(92, 38);
			this.btnAddPump.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnAddPump.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnAddPump.TabIndex = 15;
			this.btnAddPump.Text = "اضافة";
			this.btnAddPump.Click += new System.EventHandler(btnAddPump_Click);
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new System.Drawing.Point(1002, 31);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(104, 29);
			this.label4.TabIndex = 17;
			this.label4.Text = "الشركة الموردة";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new System.Drawing.Point(1002, 60);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(104, 24);
			this.label5.TabIndex = 17;
			this.label5.Text = "الكمية باللتر";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new System.Drawing.Point(1002, 182);
			this.label6.Name = "label6";
			this.label6.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
			this.label6.Size = new System.Drawing.Size(104, 25);
			this.label6.TabIndex = 17;
			this.label6.Text = "ملاحظات";
			this.label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtQuantity.BackColor = System.Drawing.Color.Aquamarine;
			this.tableLayoutPanel1.SetColumnSpan(this.txtQuantity, 2);
			this.txtQuantity.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtQuantity.Location = new System.Drawing.Point(743, 60);
			this.txtQuantity.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtQuantity.Name = "txtQuantity";
			this.txtQuantity.Size = new System.Drawing.Size(253, 23);
			this.txtQuantity.TabIndex = 2;
			this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.txtQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtQuantity_KeyPress);
			this.tableLayoutPanel1.SetColumnSpan(this.txtNote, 2);
			this.txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtNote.Location = new System.Drawing.Point(743, 182);
			this.txtNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtNote.Multiline = true;
			this.txtNote.Name = "txtNote";
			this.tableLayoutPanel1.SetRowSpan(this.txtNote, 4);
			this.txtNote.Size = new System.Drawing.Size(253, 99);
			this.txtNote.TabIndex = 13;
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new System.Drawing.Point(615, 31);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(122, 29);
			this.label7.TabIndex = 17;
			this.label7.Text = "المادة";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbMaterial.DisplayMember = "Text";
			this.cmbMaterial.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbMaterial.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbMaterial.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbMaterial.FocusHighlightEnabled = true;
			this.cmbMaterial.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbMaterial.FormattingEnabled = true;
			this.cmbMaterial.ItemHeight = 18;
			this.cmbMaterial.Location = new System.Drawing.Point(402, 35);
			this.cmbMaterial.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbMaterial.Name = "cmbMaterial";
			this.cmbMaterial.Size = new System.Drawing.Size(207, 24);
			this.cmbMaterial.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMaterial.TabIndex = 1;
			this.cmbMaterial.SelectedIndexChanged += new System.EventHandler(cmbMaterial_SelectedIndexChanged);
			this.cmbMored.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbMored.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbMored, 2);
			this.cmbMored.DisplayMember = "Text";
			this.cmbMored.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbMored.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbMored.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbMored.FocusHighlightEnabled = true;
			this.cmbMored.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbMored.FormattingEnabled = true;
			this.cmbMored.ItemHeight = 18;
			this.cmbMored.Location = new System.Drawing.Point(743, 35);
			this.cmbMored.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbMored.Name = "cmbMored";
			this.cmbMored.Size = new System.Drawing.Size(253, 24);
			this.cmbMored.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMored.TabIndex = 0;
			this.cmbMored.SelectedIndexChanged += new System.EventHandler(cmbMored_SelectedIndexChanged);
			this.cmbMored.SelectedValueChanged += new System.EventHandler(cmbMored_SelectedValueChanged);
			this.txtSalePrice.BackColor = System.Drawing.Color.Aquamarine;
			this.tableLayoutPanel1.SetColumnSpan(this.txtSalePrice, 2);
			this.txtSalePrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtSalePrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtSalePrice.Location = new System.Drawing.Point(743, 109);
			this.txtSalePrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtSalePrice.Name = "txtSalePrice";
			this.txtSalePrice.Size = new System.Drawing.Size(253, 23);
			this.txtSalePrice.TabIndex = 6;
			this.txtSalePrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.txtSalePrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtQuantity_KeyPress);
			this.txtMaterialAmount.BackColor = System.Drawing.Color.Aquamarine;
			this.txtMaterialAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtMaterialAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaterialAmount.Location = new System.Drawing.Point(402, 60);
			this.txtMaterialAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtMaterialAmount.Name = "txtMaterialAmount";
			this.txtMaterialAmount.Size = new System.Drawing.Size(207, 23);
			this.txtMaterialAmount.TabIndex = 3;
			this.txtMaterialAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.txtMaterialAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtQuantity_KeyPress);
			this.txtAlltotal.BackColor = System.Drawing.Color.OldLace;
			this.txtAlltotal.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAlltotal.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtAlltotal.Location = new System.Drawing.Point(402, 109);
			this.txtAlltotal.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtAlltotal.Name = "txtAlltotal";
			this.txtAlltotal.ReadOnly = true;
			this.txtAlltotal.Size = new System.Drawing.Size(207, 23);
			this.txtAlltotal.TabIndex = 2;
			this.txtAlltotal.TabStop = false;
			this.txtAlltotal.Text = "0";
			this.txtAlltotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new System.Drawing.Point(615, 60);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(122, 24);
			this.label1.TabIndex = 17;
			this.label1.Text = "اجمالي قيمة الفاتورة";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new System.Drawing.Point(615, 109);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(122, 24);
			this.label2.TabIndex = 17;
			this.label2.Text = "اجمالي القيمة مع الاجور";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new System.Drawing.Point(1002, 84);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(104, 25);
			this.label3.TabIndex = 17;
			this.label3.Text = "عملة الفاتورة";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label10.AutoSize = true;
			this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label10.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new System.Drawing.Point(1002, 133);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(104, 24);
			this.label10.TabIndex = 17;
			this.label10.Text = "سعر شراء اللتر";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label11.AutoSize = true;
			this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label11.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new System.Drawing.Point(615, 133);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(122, 24);
			this.label11.TabIndex = 17;
			this.label11.Text = "المبلغ المدفوع";
			this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new System.Drawing.Point(1002, 157);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(104, 25);
			this.label12.TabIndex = 17;
			this.label12.Text = "طريقة حساب الاجور";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.lblAccount.AutoSize = true;
			this.lblAccount.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblAccount.Location = new System.Drawing.Point(615, 157);
			this.lblAccount.Name = "lblAccount";
			this.lblAccount.Size = new System.Drawing.Size(122, 25);
			this.lblAccount.TabIndex = 17;
			this.lblAccount.Text = "الباقي";
			this.lblAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtPaidAmount.BackColor = System.Drawing.Color.OldLace;
			this.txtPaidAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPaidAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPaidAmount.Location = new System.Drawing.Point(402, 157);
			this.txtPaidAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPaidAmount.Name = "txtPaidAmount";
			this.txtPaidAmount.ReadOnly = true;
			this.txtPaidAmount.Size = new System.Drawing.Size(207, 23);
			this.txtPaidAmount.TabIndex = 2;
			this.txtPaidAmount.TabStop = false;
			this.txtPaidAmount.Text = "0";
			this.txtPaidAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.tableLayoutPanel1.SetColumnSpan(this.cmbAjoorType, 2);
			this.cmbAjoorType.DisplayMember = "Text";
			this.cmbAjoorType.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbAjoorType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbAjoorType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbAjoorType.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbAjoorType.FormattingEnabled = true;
			this.cmbAjoorType.ItemHeight = 18;
			this.cmbAjoorType.Location = new System.Drawing.Point(743, 157);
			this.cmbAjoorType.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbAjoorType.Name = "cmbAjoorType";
			this.cmbAjoorType.Size = new System.Drawing.Size(253, 24);
			this.cmbAjoorType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbAjoorType.TabIndex = 8;
			this.cmbAjoorType.SelectedIndexChanged += new System.EventHandler(cmbAjoorType_SelectedIndexChanged);
			this.buttonX5.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX5.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX5.Image = (System.Drawing.Image)resources.GetObject("buttonX5.Image");
			this.buttonX5.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX5.ImageTextSpacing = 5;
			this.buttonX5.Location = new System.Drawing.Point(400, 285);
			this.buttonX5.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX5.Name = "buttonX5";
			this.buttonX5.Size = new System.Drawing.Size(211, 38);
			this.buttonX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX5.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX5.TabIndex = 18;
			this.buttonX5.Text = "بحــــــــث";
			this.label16.AutoSize = true;
			this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label16.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new System.Drawing.Point(222, 31);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(174, 29);
			this.label16.TabIndex = 17;
			this.label16.Text = "الكمية المتوفرة قبل الفاتورة الحالية";
			this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label17.AutoSize = true;
			this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label17.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new System.Drawing.Point(222, 60);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(174, 24);
			this.label17.TabIndex = 17;
			this.label17.Text = "الكمية المتوفرة مع الفاتورة الحالية";
			this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label18.AutoSize = true;
			this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label18.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new System.Drawing.Point(222, 84);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(174, 25);
			this.label18.TabIndex = 17;
			this.label18.Text = "سعر بيع اللتر في اخر فاتورة";
			this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label19.AutoSize = true;
			this.label19.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label19.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new System.Drawing.Point(222, 109);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(174, 24);
			this.label19.TabIndex = 17;
			this.label19.Text = "سعر بيع اللتر في الفاتورة الحالية";
			this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label20.AutoSize = true;
			this.label20.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label20.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new System.Drawing.Point(222, 133);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(174, 24);
			this.label20.TabIndex = 17;
			this.label20.Text = "فارق اسعار بيع اللتر";
			this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtAllquantity.BackColor = System.Drawing.Color.White;
			this.txtAllquantity.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAllquantity.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.txtAllquantity.ForeColor = System.Drawing.Color.Gray;
			this.txtAllquantity.Location = new System.Drawing.Point(69, 60);
			this.txtAllquantity.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtAllquantity.Name = "txtAllquantity";
			this.txtAllquantity.ReadOnly = true;
			this.txtAllquantity.Size = new System.Drawing.Size(147, 23);
			this.txtAllquantity.TabIndex = 0;
			this.txtAllquantity.TabStop = false;
			this.txtAllquantity.Text = "اجمالي الكمية";
			this.txtAllquantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.txtPerviousPrice.BackColor = System.Drawing.Color.White;
			this.txtPerviousPrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPerviousPrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.txtPerviousPrice.ForeColor = System.Drawing.Color.Gray;
			this.txtPerviousPrice.Location = new System.Drawing.Point(69, 84);
			this.txtPerviousPrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPerviousPrice.Name = "txtPerviousPrice";
			this.txtPerviousPrice.ReadOnly = true;
			this.txtPerviousPrice.Size = new System.Drawing.Size(147, 23);
			this.txtPerviousPrice.TabIndex = 0;
			this.txtPerviousPrice.TabStop = false;
			this.txtPerviousPrice.Text = "السعر السابق للبيع";
			this.txtPerviousPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.txtCurrenySalePrice.BackColor = System.Drawing.Color.White;
			this.txtCurrenySalePrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtCurrenySalePrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.txtCurrenySalePrice.ForeColor = System.Drawing.Color.Gray;
			this.txtCurrenySalePrice.Location = new System.Drawing.Point(69, 109);
			this.txtCurrenySalePrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtCurrenySalePrice.Name = "txtCurrenySalePrice";
			this.txtCurrenySalePrice.ReadOnly = true;
			this.txtCurrenySalePrice.Size = new System.Drawing.Size(147, 23);
			this.txtCurrenySalePrice.TabIndex = 0;
			this.txtCurrenySalePrice.TabStop = false;
			this.txtCurrenySalePrice.Text = "السعر الحالي للبيع";
			this.txtCurrenySalePrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.txtDefferentPrice.BackColor = System.Drawing.Color.White;
			this.txtDefferentPrice.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtDefferentPrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.txtDefferentPrice.ForeColor = System.Drawing.Color.Gray;
			this.txtDefferentPrice.Location = new System.Drawing.Point(69, 133);
			this.txtDefferentPrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtDefferentPrice.Name = "txtDefferentPrice";
			this.txtDefferentPrice.ReadOnly = true;
			this.txtDefferentPrice.Size = new System.Drawing.Size(147, 23);
			this.txtDefferentPrice.TabIndex = 0;
			this.txtDefferentPrice.TabStop = false;
			this.txtDefferentPrice.Text = "فارق اسعار البيع";
			this.txtDefferentPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.txtAjoor.BackColor = System.Drawing.Color.OldLace;
			this.txtAjoor.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAjoor.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtAjoor.Location = new System.Drawing.Point(402, 84);
			this.txtAjoor.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtAjoor.Name = "txtAjoor";
			this.txtAjoor.ReadOnly = true;
			this.txtAjoor.Size = new System.Drawing.Size(207, 23);
			this.txtAjoor.TabIndex = 5;
			this.txtAjoor.TabStop = false;
			this.txtAjoor.Text = "اجور اخرى";
			this.txtAjoor.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX1.ImageTextSpacing = 5;
			this.buttonX1.Location = new System.Drawing.Point(612, 84);
			this.buttonX1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
			this.buttonX1.Name = "buttonX1";
			this.buttonX1.Size = new System.Drawing.Size(128, 24);
			this.buttonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.VS2005;
			this.buttonX1.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX1.TabIndex = 8;
			this.buttonX1.Text = "اضافة اجور اخرى";
			this.buttonX1.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Right;
			this.buttonX1.Click += new System.EventHandler(buttonX1_Click);
			this.txtBuyPrice.BackColor = System.Drawing.Color.OldLace;
			this.tableLayoutPanel1.SetColumnSpan(this.txtBuyPrice, 2);
			this.txtBuyPrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtBuyPrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtBuyPrice.Location = new System.Drawing.Point(743, 133);
			this.txtBuyPrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtBuyPrice.Name = "txtBuyPrice";
			this.txtBuyPrice.ReadOnly = false;
			this.txtBuyPrice.Size = new System.Drawing.Size(253, 23);
			this.txtBuyPrice.TabIndex = 2;
			this.txtBuyPrice.TabStop = true;
			this.txtBuyPrice.Text = "";
			this.txtBuyPrice.KeyPress += new KeyPressEventHandler(txtQuantity_KeyPress);
			this.txtBuyPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.label8.AutoSize = true;
			this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new System.Drawing.Point(1002, 113);
			this.label8.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(104, 20);
			this.label8.TabIndex = 17;
			this.label8.Text = "سعر بيع اللتر";
			this.label8.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtPayAmount.BackColor = System.Drawing.Color.Aquamarine;
			this.txtPayAmount.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPayAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPayAmount.Location = new System.Drawing.Point(402, 133);
			this.txtPayAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPayAmount.Name = "txtPayAmount";
			this.txtPayAmount.Size = new System.Drawing.Size(207, 23);
			this.txtPayAmount.TabIndex = 7;
			this.txtPayAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			this.txtPayAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtQuantity_KeyPress);
			this.tableLayoutPanel1.SetColumnSpan(this.cmbCurrencies, 2);
			this.cmbCurrencies.DisplayMember = "Text";
			this.cmbCurrencies.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbCurrencies.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbCurrencies.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbCurrencies.FocusHighlightEnabled = true;
			this.cmbCurrencies.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbCurrencies.FormattingEnabled = true;
			this.cmbCurrencies.ItemHeight = 18;
			this.cmbCurrencies.Location = new System.Drawing.Point(743, 84);
			this.cmbCurrencies.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbCurrencies.Name = "cmbCurrencies";
			this.cmbCurrencies.Size = new System.Drawing.Size(253, 24);
			this.cmbCurrencies.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbCurrencies.TabIndex = 4;
			this.cmbInvoiceAccount.DisplayMember = "Text";
			this.cmbInvoiceAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbInvoiceAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbInvoiceAccount.Enabled = false;
			this.cmbInvoiceAccount.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbInvoiceAccount.FocusHighlightEnabled = true;
			this.cmbInvoiceAccount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbInvoiceAccount.FormattingEnabled = true;
			this.cmbInvoiceAccount.ItemHeight = 18;
			this.cmbInvoiceAccount.Location = new System.Drawing.Point(402, 182);
			this.cmbInvoiceAccount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbInvoiceAccount.Name = "cmbInvoiceAccount";
			this.cmbInvoiceAccount.Size = new System.Drawing.Size(207, 24);
			this.cmbInvoiceAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbInvoiceAccount.TabIndex = 9;
			this.cmbAjoorAccount.DisplayMember = "Text";
			this.cmbAjoorAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbAjoorAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbAjoorAccount.Enabled = false;
			this.cmbAjoorAccount.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbAjoorAccount.FocusHighlightEnabled = true;
			this.cmbAjoorAccount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbAjoorAccount.FormattingEnabled = true;
			this.cmbAjoorAccount.ItemHeight = 18;
			this.cmbAjoorAccount.Location = new System.Drawing.Point(402, 207);
			this.cmbAjoorAccount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbAjoorAccount.Name = "cmbAjoorAccount";
			this.cmbAjoorAccount.Size = new System.Drawing.Size(207, 24);
			this.cmbAjoorAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbAjoorAccount.TabIndex = 11;
			this.label9.AutoSize = true;
			this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label9.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new System.Drawing.Point(615, 186);
			this.label9.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(122, 21);
			this.label9.TabIndex = 17;
			this.label9.Text = "حساب دفع الفاتورة";
			this.label9.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.label14.AutoSize = true;
			this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label14.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new System.Drawing.Point(615, 211);
			this.label14.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(122, 21);
			this.label14.TabIndex = 17;
			this.label14.Text = "حساب دفع الاجور";
			this.label14.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.dtp.CustomFormat = "dd/MM/yyyy";
			this.dtp.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp.Location = new System.Drawing.Point(402, 232);
			this.dtp.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.dtp.Name = "dtp";
			this.dtp.RightToLeftLayout = true;
			this.dtp.Size = new System.Drawing.Size(207, 23);
			this.dtp.TabIndex = 14;
			this.btnPumpRef.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpRef.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpRef.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpRef.Image = (System.Drawing.Image)resources.GetObject("btnPumpRef.Image");
			this.btnPumpRef.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpRef.ImageTextSpacing = 5;
			this.btnPumpRef.Location = new System.Drawing.Point(220, 285);
			this.btnPumpRef.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpRef.Name = "btnPumpRef";
			this.btnPumpRef.Size = new System.Drawing.Size(178, 38);
			this.btnPumpRef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpRef.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpRef.TabIndex = 19;
			this.btnPumpRef.Text = "تحديث";
			this.btnPumpRef.Click += new System.EventHandler(btnPumpRef_Click);
			this.btnPumpEdit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpEdit.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpEdit.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpEdit.Enabled = false;
			this.btnPumpEdit.Image = (System.Drawing.Image)resources.GetObject("btnPumpEdit.Image");
			this.btnPumpEdit.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpEdit.ImageTextSpacing = 5;
			this.btnPumpEdit.Location = new System.Drawing.Point(613, 285);
			this.btnPumpEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpEdit.Name = "btnPumpEdit";
			this.btnPumpEdit.Size = new System.Drawing.Size(126, 38);
			this.btnPumpEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpEdit.TabIndex = 17;
			this.btnPumpEdit.Text = "تعديل";
			this.btnPumpEdit.Click += new System.EventHandler(btnPumpEdit_Click);
			this.label13.AutoSize = true;
			this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label13.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new System.Drawing.Point(615, 236);
			this.label13.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(122, 20);
			this.label13.TabIndex = 17;
			this.label13.Text = "تاريخ الفاتورة";
			this.label13.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.cmbShow.DisplayMember = "Text";
			this.cmbShow.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.cmbShow.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbShow.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbShow.FormattingEnabled = true;
			this.cmbShow.ItemHeight = 18;
			this.cmbShow.Items.AddRange(new object[2] { this.comboItem3, this.comboItem4 });
			this.cmbShow.Location = new System.Drawing.Point(222, 257);
			this.cmbShow.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbShow.Name = "cmbShow";
			this.cmbShow.Size = new System.Drawing.Size(174, 24);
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
			this.dtp_show.CustomFormat = "dd/MM/yyyy";
			this.dtp_show.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dtp_show.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp_show.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp_show.Location = new System.Drawing.Point(69, 258);
			this.dtp_show.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.dtp_show.Name = "dtp_show";
			this.dtp_show.RightToLeftLayout = true;
			this.dtp_show.Size = new System.Drawing.Size(147, 23);
			this.dtp_show.TabIndex = 1032;
			this.dtp_show.TabStop = false;
			this.btnPrintInvoice.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPrintInvoice.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPrintInvoice.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnPrintInvoice.Enabled = false;
			this.btnPrintInvoice.Image = Station_System.Properties.Resources.printer;
			this.btnPrintInvoice.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPrintInvoice.ImageTextSpacing = 5;
			this.btnPrintInvoice.Location = new System.Drawing.Point(67, 215);
			this.btnPrintInvoice.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPrintInvoice.Name = "btnPrintInvoice";
			this.btnPrintInvoice.Size = new System.Drawing.Size(151, 38);
			this.btnPrintInvoice.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPrintInvoice.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPrintInvoice.TabIndex = 20;
			this.btnPrintInvoice.Text = "طباعة الفاتورة";
			this.btnPrintInvoice.Click += new System.EventHandler(btnPrintInvoice_Click);
			this.label15.AutoSize = true;
			this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label15.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new System.Drawing.Point(222, 182);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(174, 25);
			this.label15.TabIndex = 17;
			this.label15.Text = "سعر شراء اخر فاتورة مع الاجور";
			this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label22.AutoSize = true;
			this.label22.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label22.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label22.Location = new System.Drawing.Point(222, 157);
			this.label22.Name = "label22";
			this.label22.Size = new System.Drawing.Size(174, 25);
			this.label22.TabIndex = 17;
			this.label22.Text = "قيمة فارق سعر البيع";
			this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtPerviousBuyPrice.BackColor = System.Drawing.Color.White;
			this.txtPerviousBuyPrice.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtPerviousBuyPrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.txtPerviousBuyPrice.ForeColor = System.Drawing.Color.Gray;
			this.txtPerviousBuyPrice.Location = new System.Drawing.Point(69, 182);
			this.txtPerviousBuyPrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPerviousBuyPrice.Name = "txtPerviousBuyPrice";
			this.txtPerviousBuyPrice.ReadOnly = true;
			this.txtPerviousBuyPrice.Size = new System.Drawing.Size(147, 23);
			this.txtPerviousBuyPrice.TabIndex = 0;
			this.txtPerviousBuyPrice.TabStop = false;
			this.txtPerviousBuyPrice.Text = "";
			this.txtPerviousBuyPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtDeffAmount.BackColor = System.Drawing.Color.White;
			this.txtDeffAmount.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtDeffAmount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.txtDeffAmount.ForeColor = System.Drawing.Color.Gray;
			this.txtDeffAmount.Location = new System.Drawing.Point(69, 157);
			this.txtDeffAmount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtDeffAmount.Name = "txtDeffAmount";
			this.txtDeffAmount.ReadOnly = true;
			this.txtDeffAmount.Size = new System.Drawing.Size(147, 23);
			this.txtDeffAmount.TabIndex = 0;
			this.txtDeffAmount.TabStop = false;
			this.txtDeffAmount.Text = "قيمة فارق سعر البيع";
			this.txtDeffAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

			base.AcceptButton = this.btnAddPump;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1174, 735);
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmSpecialBuies";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "شاشة مشتريات المشتقات النفطية";
			base.Shown += new System.EventHandler(frmSpecialBuies_Shown);
			InitializePurchaseHistoryControls();
			var feeField = new PetroXTextField(buttonX1, new[] { txtAjoor })
				{ Name = "field_txtAjoor", Dock = DockStyle.Fill };
			tableLayoutPanel1.Controls.Add(feeField, 4, 3);
			tableLayoutPanel1.SetColumnSpan(feeField, 2);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).EndInit();
			this.panelEx2.ResumeLayout(false);
			this.panelEx2.PerformLayout();
			ConfigureResponsiveColumns();
			base.ResumeLayout(false);
		}

		private void ConfigureResponsiveColumns()
		{
			tableLayoutPanel1.Tag = "PetroX.MenuFields";
			tableLayoutPanel1.ColumnStyles.Clear();
			// The date and longer stock captions reserve enough editable width.
			foreach (float width in new[] { 2f, 8f, 10f, 10f, 12f, 22f, 12f, 22f, 2f })
				tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
			tableLayoutPanel1.MinimumSize = Size.Empty;
			panelEx2.MinimumSize = Size.Empty;
		}
	}
}
