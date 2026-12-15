using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.PL.stationSystem;
using dataAcess;

namespace Station_System.PL
{
	public class frmPumps : dataAcess.BaseForm
	{
		private bool dragging;

		private int xOffset;

		private int yOffset;

		private string materialID = "0";

		private string workerID = "0";

		private string workerLinkID = "0";

		private materilaModel materila_Model;

		private string pumpID = "0";

		private pumpsModel pumps_Model;

		private bool isClicked;

		private DataTable dtPumps = new DataTable();

		private DataTable dtWorkers = new DataTable();

		private bool pumpIsCleck;

		private cls_events cls_events = new cls_events();

		private string workerQuery = "";

		private string accountID = "0";

		private bool workerIsSelection;

		private bool workerLinsSelected;

		private workerLinksModel WorkerLins_Model;

		private IContainer components;

		private OpenFileDialog openFileDialog1;

		private ImageList imageList1;

		private SuperTabControlPanel superTabControlPanel1;

		private TableLayoutPanel tableLayoutPanel2;

		private ButtonX btnMaterialAdd;

		private ButtonX btnMaterialDelete;

		private ButtonX btnMaterialEdit;

		private TextBox txtMaterialName;

		private Label label1;

		private Label label2;

		private Label label3;

		private DataGridViewX dgvMaterials;

		private SuperTabItem superTabItem1;

		private SuperTabControl superTabControl1;

		private SuperTabControlPanel superTabControlPanel4;

		private SuperTabItem superTabItem4;

		private SuperTabControlPanel superTabControlPanel3;

		private SuperTabItem superTabItem3;

		private SuperTabControlPanel superTabControlPanel2;

		private SuperTabItem superTabItem2;

		private ButtonX btnClose;

		private TextBox txtPrice;

		private TextBox txtNote;

		private ButtonX btnMaterialRef;

		private TableLayoutPanel tableLayoutPanel1;

		private ButtonX btnAddPump;

		private ButtonX btnPumpDelete;

		private ButtonX btnPumpEdit;

		private ButtonX buttonX4;

		private TextBox txtPumpName;

		private Label label4;

		private Label label5;

		private Label label6;

		private DataGridViewX dgvPumps;

		private TextBox txtCurrentRead;

		private TextBox txtPumpNote;

		private ButtonX btnPumpRef;

		private Label label7;

		private ComboBoxEx cmbMaterials;

		private Label label8;

		private TextBox txtPorts;

		private TableLayoutPanel tableLayoutPanel3;

		private Label label13;

		private TextBox txtAccountID;

		private ButtonX btnWorkerDelete;

		private ButtonX btnWorkerEdit;

		private ButtonX btnWorkerAdd;

		private ButtonX buttonX6;

		private TextBox txtWorkerName;

		private Label label9;

		private Label label10;

		private Label label11;

		private DataGridViewX dgvWorkers;

		private TextBox txtWorkerNote;

		private ButtonX btnWorkerRef;

		private Label label12;

		private ComboBoxEx cmbWorkTime;

		private TextBox txtPhone;

		private TableLayoutPanel tableLayoutPanel5;

		private Label label14;

		private TextBox txtMaterialWorker;

		private ButtonX btnAddLink;

		private ButtonX btnDeleteLink;

		private ButtonX btnEditLink;

		private ButtonX buttonX7;

		private Label label15;

		private Label label16;

		private Label label17;

		private DataGridViewX dgvLinks;

		private TextBox txtWorkerPumpNote;

		private ButtonX buttonX8;

		private Label label18;

		private ComboBoxEx cmbPump;

		private TextBox txtTime;

		private ComboBoxEx cmbWorker;

		private TableLayoutPanel tableLayoutPanel6;

		private PanelEx panelEx2;

		private TableLayoutPanel tableLayoutPanel4;

		private PanelEx panelEx1;

		private TableLayoutPanel tableLayoutPanel7;

		private PanelEx panelEx3;

		private TableLayoutPanel tableLayoutPanel8;

		private PanelEx panelEx4;

		private ComboBoxEx cmbStorageAccount;

		private Label label19;

		public frmPumps()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, ReloadRecords, dgvMaterials, dgvPumps, dgvWorkers, dgvLinks);
			layoutSettings.checkTableLay(this);
			events.addFocus(txtMaterialName, autoComplate: false);
			events.addFocus(txtPrice, autoComplate: false);
			events.addFocus(txtNote, autoComplate: false);
			events.addFocus(txtPumpName, autoComplate: false);
			events.addFocus(cmbMaterials);
			events.addFocus(txtCurrentRead, autoComplate: false);
			events.addFocus(txtPorts, autoComplate: false);
			events.addFocus(txtPumpNote, autoComplate: false);
			events.addFocus(txtWorkerName, autoComplate: false);
			events.addFocus(txtPhone, autoComplate: false);
			events.addFocus(cmbWorkTime);
			events.addFocus(txtWorkerNote, autoComplate: false);
			events.addFocus(cmbWorker);
			events.addFocus(cmbPump);
			events.addFocus(txtWorkerPumpNote, autoComplate: false);
			events.addFocus(cmbStorageAccount);
			InitializeForOpening(InitializeOpeningData);
		}

		private void InitializeOpeningData()
		{
			cmbWorkTime.DataSource = ReferenceData.Read(ReferenceKind.Shifts, "select * from tblWorkTimes");
			cmbWorkTime.DisplayMember = "workTime";
			cmbWorkTime.ValueMember = "id";
			cmbStorageAccount.DataSource = ReferenceData.Accounts("fatherNumber='1237' and accounttype='فرعي'");
			cmbStorageAccount.DisplayMember = "accountName";
			cmbStorageAccount.ValueMember = "id";
			materilaReferesh();
			workersReferesh();
			getPumps();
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

		private void frmPumps_Load(object sender, EventArgs e)
		{
		}

		private void dgv_currency_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void dgvMaterilaSelection()
		{
			if (dgvMaterials.Rows.Count > 1 && dgvMaterials.CurrentCell.RowIndex >= 0 && dgvMaterials.CurrentCell.RowIndex < dgvMaterials.Rows.Count - 1 && dgvMaterials.Rows[dgvMaterials.CurrentCell.RowIndex].Cells[0].FormattedValue != null)
			{
				int rowIndex = dgvMaterials.CurrentCell.RowIndex;
				ButtonX buttonX = btnMaterialDelete;
				bool enabled = (btnMaterialEdit.Enabled = true);
				buttonX.Enabled = enabled;
				materialID = dgvMaterials.Rows[rowIndex].Cells[0].FormattedValue.ToString();
				txtMaterialName.Text = dgvMaterials.Rows[rowIndex].Cells[1].FormattedValue.ToString();
				txtPrice.Text = dgvMaterials.Rows[rowIndex].Cells[2].FormattedValue.ToString();
				cmbStorageAccount.Text = dgvMaterials.Rows[rowIndex].Cells[3].FormattedValue.ToString();
				txtNote.Text = dgvMaterials.Rows[rowIndex].Cells[4].FormattedValue.ToString();
			}
			else
			{
				MaterilaClear();
			}
		}

		private void MaterilaClear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			txtMaterialName.Clear();
			txtNote.Clear();
			txtPrice.Clear();
			dataAcess.Presentation.NativeInputState.Focus(txtMaterialName);
			materialID = "0";
			ButtonX buttonX = btnMaterialDelete;
			bool enabled = (btnMaterialEdit.Enabled = false);
			buttonX.Enabled = enabled;
		}

		private void dgvPumpsSelection()
		{
			if (dgvPumps.Rows.Count > 1 && dgvPumps.CurrentCell.RowIndex < dgvPumps.Rows.Count - 1 && dgvPumps.CurrentCell.RowIndex >= 0 && dgvPumps.Rows[dgvPumps.CurrentCell.RowIndex].Cells[0].FormattedValue != null)
			{
				int rowIndex = dgvPumps.CurrentCell.RowIndex;
				ButtonX buttonX = btnPumpDelete;
				bool enabled = (btnPumpEdit.Enabled = true);
				buttonX.Enabled = enabled;
				pumpID = dgvPumps.Rows[rowIndex].Cells[0].FormattedValue.ToString();
				txtPumpName.Text = dgvPumps.Rows[rowIndex].Cells[1].FormattedValue.ToString();
				cmbMaterials.Text = dgvPumps.Rows[rowIndex].Cells[2].FormattedValue.ToString();
				txtCurrentRead.Text = dgvPumps.Rows[rowIndex].Cells[3].FormattedValue.ToString();
				txtPorts.Text = dgvPumps.Rows[rowIndex].Cells[4].FormattedValue.ToString();
				txtPumpNote.Text = dgvPumps.Rows[rowIndex].Cells[5].FormattedValue.ToString();
			}
			else
			{
				pumpsClear();
			}
		}

		private void pumpsClear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			txtPumpName.Clear();
			txtPumpNote.Clear();
			txtCurrentRead.Clear();
			txtPorts.Text = "1";
			pumpID = "0";
			ButtonX buttonX = btnPumpDelete;
			bool enabled = (btnPumpEdit.Enabled = false);
			buttonX.Enabled = enabled;
		}

		private void dgvWorkersSelection()
		{
			if (dgvWorkers.Rows.Count > 1 && dgvWorkers.CurrentCell.RowIndex < dgvWorkers.Rows.Count - 1 && dgvWorkers.CurrentCell.RowIndex >= 0 && dgvWorkers.Rows[dgvWorkers.CurrentCell.RowIndex].Cells[0].FormattedValue != null)
			{
				int rowIndex = dgvWorkers.CurrentCell.RowIndex;
				ButtonX buttonX = btnWorkerDelete;
				bool enabled = (btnWorkerEdit.Enabled = true);
				buttonX.Enabled = enabled;
				workerID = dgvWorkers.Rows[rowIndex].Cells[0].FormattedValue.ToString();
				txtWorkerName.Text = dgvWorkers.Rows[rowIndex].Cells[1].FormattedValue.ToString();
				txtPhone.Text = dgvWorkers.Rows[rowIndex].Cells[2].FormattedValue.ToString();
				cmbWorkTime.Text = dgvWorkers.Rows[rowIndex].Cells[3].FormattedValue.ToString();
				txtAccountID.Text = dgvWorkers.Rows[rowIndex].Cells[4].FormattedValue.ToString();
				accountID = dgvWorkers.Rows[rowIndex].Cells[4].FormattedValue.ToString();
				txtWorkerNote.Text = dgvWorkers.Rows[rowIndex].Cells[5].FormattedValue.ToString();
			}
			else
			{
				workersClear();
			}
		}

		private void dgvWorkersLinksSelection()
		{
			if (dgvLinks.Rows.Count > 1 && dgvLinks.CurrentCell.RowIndex < dgvLinks.Rows.Count - 1 && dgvLinks.CurrentCell.RowIndex >= 0 && dgvLinks.Rows[dgvLinks.CurrentCell.RowIndex].Cells[0].FormattedValue != null)
			{
				int rowIndex = dgvLinks.CurrentCell.RowIndex;
				ButtonX buttonX = btnDeleteLink;
				bool enabled = (btnEditLink.Enabled = true);
				buttonX.Enabled = enabled;
				workerLinkID = dgvLinks.Rows[rowIndex].Cells[0].FormattedValue.ToString();
				cmbWorker.Text = dgvLinks.Rows[rowIndex].Cells[1].FormattedValue.ToString();
				cmbPump.Text = dgvLinks.Rows[rowIndex].Cells[2].FormattedValue.ToString();
				txtWorkerPumpNote.Text = dgvLinks.Rows[rowIndex].Cells[3].FormattedValue.ToString();
			}
			else
			{
				workerLinkClear();
			}
		}

		private void workerLinkClear()
		{
			txtNote.Clear();
			workerLinkID = "0";
			ButtonX buttonX = btnDeleteLink;
			bool enabled = (btnEditLink.Enabled = false);
			buttonX.Enabled = enabled;
		}

		private void workersClear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			txtWorkerName.Clear();
			txtPhone.Clear();
			txtWorkerNote.Clear();
			txtAccountID.Clear();
			workerID = (accountID = "0");
			ButtonX buttonX = btnWorkerDelete;
			bool enabled = (btnWorkerEdit.Enabled = false);
			buttonX.Enabled = enabled;
		}

		private void frmPumps_Shown(object sender, EventArgs e)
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

		private bool checkMaterialsModel(bool isEdit = false)
		{
			if (isEdit && (materialID == "0" || materialID == ""))
			{
				msg.errorMsg("يجب تحديد سجل بشكل صحيح");
				return false;
			}
			if (!events.checkTextbox(ref txtMaterialName, "اسم المادة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbStorageAccount, "حساب المخزون"))
			{
				return false;
			}
			materila_Model = new materilaModel
			{
				materialName = txtMaterialName.Text.Trim(),
				materialPrice = txtPrice.Text.Trim(),
				storageID = cmbStorageAccount.SelectedValue.ToString(),
				note = txtNote.Text
			};
			if (isEdit)
			{
				materila_Model.id = materialID;
			}
			return true;
		}

		private bool checkPumpsModel(bool isEdit = false)
		{
			if (isEdit && (pumpID == "0" || pumpID == ""))
			{
				msg.errorMsg("يجب تحديد سجل بشكل صحيح");
				return false;
			}
			if (!events.checkTextbox(ref txtPumpName, "اسم المضخة"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbMaterials, "نوع المادة"))
			{
				return false;
			}
			if (txtPorts.Text.Trim() == "")
			{
				txtPorts.Text = "1";
			}
			if (txtCurrentRead.Text.Trim() == "")
			{
				txtCurrentRead.Text = "0";
			}
			pumps_Model = new pumpsModel
			{
				pumpName = txtPumpName.Text.Trim(),
				portsCount = txtPorts.Text.Trim(),
				currentRead = txtCurrentRead.Text.Trim(),
				materialID = cmbMaterials.SelectedValue.ToString(),
				note = txtPumpNote.Text
			};
			if (isEdit)
			{
				pumps_Model.id = pumpID;
			}
			return true;
		}

		private void btnRefersh_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			materilaReferesh();
		}

		private void dataGridViewX1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (!isClicked)
			{
				dgvMaterilaSelection();
				isClicked = true;
			}
		}

		private void dgv_SelectionChanged(object sender, EventArgs e)
		{
			if (isClicked)
			{
				dgvMaterilaSelection();
			}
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

		private void superTabControl1_SelectedTabChanged(object sender, SuperTabStripSelectedTabChangedEventArgs e)
		{
			if (superTabControl1.SelectedTabIndex == 0)
			{
				base.AcceptButton = btnMaterialAdd;
				if (dgvMaterials.Columns.Count <= 0)
				{
					materilaReferesh();
				}
			}
			else if (superTabControl1.SelectedTabIndex == 1)
			{
				base.AcceptButton = btnAddPump;
				if (dgvPumps.Columns.Count <= 0)
				{
					pumpsReferesh();
				}
			}
			else if (superTabControl1.SelectedTabIndex == 2)
			{
				base.AcceptButton = btnWorkerAdd;
				if (dgvWorkers.Columns.Count <= 0)
				{
					workersReferesh();
				}
			}
			else if (superTabControl1.SelectedTabIndex == 3)
			{
				base.AcceptButton = btnAddLink;
				if (dgvLinks.Columns.Count <= 0)
				{
					workersLinksReferesh();
				}
			}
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

		private void btnPrintAll1_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "DeleteMaterial")) return;
			if (materialID == "" || materialID == "0")
			{
				msg.errorMsg("يجب تحديد سجل بشكل صحيح");
			}
			else if (Requests.deleteWithParam(materilaModel.tableName, new string[1] { "id" }, new string[1] { materialID }))
			{
				ReferenceData.Invalidate(ReferenceKind.Materials);
				materilaReferesh();
			}
		}

		private void ReloadRecords()
		{
			materilaReferesh();
			pumpsReferesh();
			workersReferesh();
			workersLinksReferesh();
		}

		private void materilaReferesh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			using (dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true))
				dgvMaterials.DataSource = materilaModel.getData();
			getMaterilas();
			MaterilaClear();
		}

		private void getMaterilas()
		{
			cmbMaterials.DataSource = ReferenceData.Read(ReferenceKind.Materials, "select * from tblMaterials");
			cmbMaterials.DisplayMember = "materialName";
			cmbMaterials.ValueMember = "id";
		}

		private void getPumps()
		{
			dtPumps = Requests.getData("select tblPumps.id as id,pumpName,materialName from tblPumps,tblMaterials where  tblPumps.materialID=tblMaterials.id");
			cmbPump.DataSource = dtPumps;
			cmbPump.DisplayMember = "pumpName";
			cmbPump.ValueMember = "id";
		}

		private void getWorkers()
		{
			dtWorkers = ReferenceData.Read(ReferenceKind.Workers, "select dbo.tblWorkers.id as id,dbo.tblWorkers.workerName,dbo.tblWorkTimes.workTime from dbo.tblWorkers, tblWorkTimes where dbo.tblWorkers.workTime = dbo.tblWorkTimes.id");
			cmbWorker.DataSource = dtWorkers;
			cmbWorker.DisplayMember = "workerName";
			cmbWorker.ValueMember = "id";
		}

		private void pumpsReferesh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			using (dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true))
				dgvPumps.DataSource = pumpsModel.getData();
			getPumps();
			pumpsClear();
		}

		private void workersReferesh()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			using (dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true))
				dgvWorkers.DataSource = Requests.getData("SELECT     dbo.tblWorkers.id AS [رقم], dbo.tblWorkers.workerName AS[اسم العامل], dbo.tblWorkers.phone AS[التلفون], dbo.tblWorkTimes.workTime AS[فترة العمل], dbo.tblWorkers.accountID AS[رقم الحساب]\r\n, dbo.tblWorkers.note AS[ملاحظات], dbo.tblUsers.UserName AS[المستخدم],\r\n                      dbo.tblWorkers.EnterTime AS[وقت الادخال]\r\nFROM         dbo.tblWorkers, tblWorkTimes, tblUsers\r\nwhere dbo.tblWorkers.workTime = dbo.tblWorkTimes.id AND dbo.tblWorkers.userID = dbo.tblUsers.ID");
			workersClear();
			getWorkers();
		}

		private void workersLinksReferesh()
		{
			using (dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true))
				dgvLinks.DataSource = workerLinksModel.getData();
			workerLinkClear();
		}

		private void btnMaterialAdd_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "AddMaterial")) return;
			if (checkMaterialsModel() && Requests.insertDataModel(materila_Model, "materialName"))
			{
				ReferenceData.Invalidate(ReferenceKind.Materials);
				materilaReferesh();
			}
		}

		private void btnMaterialEdit_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "EditMaterial")) return;
			if (checkMaterialsModel(isEdit: true) && Requests.editAllDataModel(materila_Model, new string[1] { "id" }, new string[1] { materialID }, "materialName"))
			{
				ReferenceData.Invalidate(ReferenceKind.Materials);
				materilaReferesh();
			}
		}

		private void btnAddPump_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "AddPump")) return;
			if (checkPumpsModel() && Requests.insertDataModel(pumps_Model, "pumpName"))
			{
				ReferenceData.Invalidate(ReferenceKind.Pumps);
				pumpsReferesh();
			}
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
			pumpsReferesh();
		}

		private void btnPumpEdit_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "EditPump")) return;
			if (checkPumpsModel(isEdit: true) && Requests.editAllDataModel(pumps_Model, new string[1] { "id" }, new string[1] { pumpID }, "pumpName"))
			{
				ReferenceData.Invalidate(ReferenceKind.Pumps);
				pumpsReferesh();
			}
		}

		private void btnPumpDelete_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "DeletePump")) return;
			if (pumpID == "" || pumpID == "0")
			{
				msg.errorMsg("يجب تحديد سجل بشكل صحيح");
			}
			else if (Requests.deleteWithParam(pumpsModel.tableName, new string[1] { "id" }, new string[1] { pumpID }))
			{
				ReferenceData.Invalidate(ReferenceKind.Pumps);
				pumpsReferesh();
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

		private void btnWorkerRef_Click(object sender, EventArgs e)
		{
			workersReferesh();
		}

		private bool checkWorkerModel(bool isEdit = false)
		{
			if (isEdit)
			{
				if (workerID == "0" || workerID == "" || accountID == "" || accountID == "0")
				{
					msg.errorMsg("يجب تحديد سجل بشكل صحيح");
					return false;
				}
				if (!msg.questionMsg("هل ترغب في تعديل بيانات العامل " + txtWorkerName.Text))
				{
					return false;
				}
			}
			if (!events.checkTextbox(ref txtWorkerName, "اسم العامل"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbWorkTime, "فترة العمل"))
			{
				return false;
			}
			if (Requests.getData("select * from tblWorkers where workerName='" + txtWorkerName.Text.Trim() + "' " + (isEdit ? (" and id<>" + workerID) : "")).Rows.Count > 0)
			{
				msg.errorMsg("لايمكن تكرار اسم العامل " + txtWorkerName.Text);
				return false;
			}
			if (isEdit)
			{
				workerQuery = string.Concat("\r\nupdate tblaccounts set accountName='", txtWorkerName.Text.Trim(), "' where id=", accountID, ";\r\nupdate tblWorkers set workerName='", txtWorkerName.Text.Trim(), "',phone='", txtPhone.Text.Trim(), "',workTime=", cmbWorkTime.SelectedValue, ",note='", txtWorkerNote.Text.Trim(), "',userID=", clsSettings.userID, ",EnterTime='", BusinessDate.SqlTimestamp(DateTime.Now), "' where id=", workerID, ";\r\n");
				return true;
			}
			string workerParentNumber, workerParentID;
            try
            {
                workerParentNumber = ConfiguredAccounts.Number("WorkerParentAccountNumber").Replace("'", "''");
                workerParentID = ConfiguredAccounts.IdText("WorkerParentAccountNumber");
            }
            catch (InvalidOperationException error) { msg.errorMsg(error.Message); return false; }
			workerQuery = "DECLARE @workerParent varchar(150)='" + workerParentNumber + "',@workerParentID bigint=" + workerParentID + ";" + string.Concat("\r\ndeclare @accountID as varchar(20)\r\nbegin\r\nif not exists (select * from tblaccounts where accountName='", txtWorkerName.Text.Trim(), "')\r\nbegin\r\ninsert into tblaccounts (FatherNumber,AccountName,AccountNumber,AccountType,AccountReference,GroupID,[System],FatherID,EnterTime,UserID) values(@workerParent,'", txtWorkerName.Text.Trim(), "',(select case when count(accountNumber)>0 then convert(varchar,max(accountNumber)+1) else @workerParent+'1' end as accountn from tblaccounts where FatherNumber=@workerParent),'فرعي','الميزانية العمومية',1,0,@workerParentID,'", BusinessDate.SqlTimestamp(DateTime.Now), "',", clsSettings.userID, ");\r\nend\r\nset @accountID=(select id from tblaccounts where accountName='", txtWorkerName.Text.Trim(), "' );\r\n\r\ninsert into tblWorkers (workerName,phone,workTime,accountID,note,userID,EnterTime) values('", txtWorkerName.Text.Trim(), "','", txtPhone.Text.Trim(), "',", cmbWorkTime.SelectedValue, ",@accountID,'", txtWorkerNote.Text.Trim(), "',", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');\r\nend\r\n");
			return true;
		}

		private void btnWorkerAdd_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "AddWorker")) return;
			if (checkWorkerModel() && Requests.setDataWithTransaction(workerQuery).ToLower().Contains("ok"))
			{
				WorkersChanged();
				msg.infMsg();
				workersReferesh();
			}
		}

		private void btnWorkerDelete_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "DeleteWorker")) return;
			if (workerID == "" || workerID == "0" || accountID == "" || accountID == "0")
			{
				msg.errorMsg("يجب تحديد سجل بشكل صحيح");
			}
			else if (msg.questionMsg("هل ترغب في حذف بيانات العامل " + txtWorkerName.Text) && Requests.setDataWithTransaction("delete from tblAccounts where id=" + accountID).ToLower().Contains("ok"))
			{
				WorkersChanged();
				msg.infMsg();
				workersReferesh();
			}
		}

		private void btnWorkerEdit_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "EditWorker")) return;
			if (checkWorkerModel(isEdit: true) && Requests.setDataWithTransaction(workerQuery).ToLower().Contains("ok"))
			{
				WorkersChanged();
				msg.infMsg();
				workersReferesh();
			}
		}

		private static void WorkersChanged()
		{
			ReferenceData.Invalidate(ReferenceKind.Workers);
			dataAcess.classes.initialClass.RefreshAccounts();
		}

		private void dgvWorkers_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (!workerIsSelection)
			{
				dgvWorkersSelection();
				workerIsSelection = true;
			}
		}

		private void dgvWorkers_SelectionChanged(object sender, EventArgs e)
		{
			if (workerIsSelection)
			{
				dgvWorkersSelection();
			}
		}

		private void buttonX7_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void cmbWorker_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbWorker.SelectedIndex >= 0)
			{
				txtTime.Text = dtWorkers.Rows[cmbWorker.SelectedIndex][2].ToString();
			}
			else
			{
				txtTime.Clear();
			}
		}

		private void cmbPump_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbPump.SelectedIndex >= 0)
			{
				txtMaterialWorker.Text = dtPumps.Rows[cmbPump.SelectedIndex][2].ToString();
			}
			else
			{
				txtMaterialWorker.Clear();
			}
		}

		private void dgvLinks_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (!workerLinsSelected)
			{
				dgvWorkersLinksSelection();
				workerLinsSelected = true;
			}
		}

		private void dgvLinks_SelectionChanged(object sender, EventArgs e)
		{
			if (workerLinsSelected)
			{
				dgvWorkersLinksSelection();
			}
		}

		private void buttonX8_Click(object sender, EventArgs e)
		{
			workersLinksReferesh();
			cmbPump.SelectedIndex = -1;
			cmbWorker.SelectedIndex = -1;
			txtMaterialWorker.Clear();
			txtTime.Clear();
			txtWorkerPumpNote.Clear();
		}

		private bool checkWorkerLinskModel(bool isEdit = false)
		{
			if (isEdit && (workerLinkID == "0" || workerLinkID == ""))
			{
				msg.errorMsg("يجب تحديد سجل بشكل صحيح");
				return false;
			}
			if (!events.checkComboboxEX(ref cmbWorker, "اسم العامل"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbPump, "المضخة"))
			{
				return false;
			}
			if (Requests.getData("select * from tblWorkersMaterials where workerID=" + cmbWorker.SelectedValue.ToString() + " and pumpID=" + cmbPump.SelectedValue.ToString() + " " + (isEdit ? (" and id<>" + workerLinkID) : "")).Rows.Count > 0)
			{
				msg.errorMsg("لايمكنك تكرار نفس البيانات لنفس العامل " + cmbWorker.Text);
				return false;
			}
			WorkerLins_Model = new workerLinksModel
			{
				pumpID = cmbPump.SelectedValue.ToString(),
				workerID = cmbWorker.SelectedValue.ToString(),
				note = txtWorkerPumpNote.Text.Trim()
			};
			if (isEdit)
			{
				WorkerLins_Model.id = workerLinkID;
			}
			return true;
		}

		private void btnAddLink_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "AddLink")) return;
			if (checkWorkerLinskModel() && Requests.insertDataModel(WorkerLins_Model))
			{
				ReferenceData.Invalidate(ReferenceKind.Workers);
				workersLinksReferesh();
			}
		}

		private void btnDeleteLink_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "DeleteLink")) return;
			if (workerLinkID == "" || workerLinkID == "0")
			{
				msg.errorMsg("يجب تحديد سجل بشكل صحيح");
			}
			else if (Requests.deleteWithParam(workerLinksModel.tableName, new string[1] { "id" }, new string[1] { workerLinkID }))
			{
				ReferenceData.Invalidate(ReferenceKind.Workers);
				workersLinksReferesh();
			}
		}

		private void btnEditLink_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "EditLink")) return;
			if (checkWorkerLinskModel(isEdit: true) && Requests.editAllDataModel(WorkerLins_Model, new string[1] { "id" }, new string[1] { workerLinkID }))
			{
				ReferenceData.Invalidate(ReferenceKind.Workers);
				workersLinksReferesh();
			}
		}

		private void dgvPumps_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void frmPumps_Load_1(object sender, EventArgs e)
		{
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frmPumps));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.superTabControlPanel1 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.panelEx4 = new DevComponents.DotNetBar.PanelEx();
			this.txtMaterialName = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.txtPrice = new System.Windows.Forms.TextBox();
			this.txtNote = new System.Windows.Forms.TextBox();
			this.btnMaterialEdit = new DevComponents.DotNetBar.ButtonX();
			this.btnMaterialDelete = new DevComponents.DotNetBar.ButtonX();
			this.btnMaterialAdd = new DevComponents.DotNetBar.ButtonX();
			this.btnClose = new DevComponents.DotNetBar.ButtonX();
			this.btnMaterialRef = new DevComponents.DotNetBar.ButtonX();
			this.cmbStorageAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label19 = new System.Windows.Forms.Label();
			this.dgvMaterials = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.superTabItem1 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControl1 = new DevComponents.DotNetBar.SuperTabControl();
			this.superTabControlPanel2 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.btnPumpDelete = new DevComponents.DotNetBar.ButtonX();
			this.btnPumpEdit = new DevComponents.DotNetBar.ButtonX();
			this.btnAddPump = new DevComponents.DotNetBar.ButtonX();
			this.buttonX4 = new DevComponents.DotNetBar.ButtonX();
			this.txtPumpName = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.txtCurrentRead = new System.Windows.Forms.TextBox();
			this.txtPumpNote = new System.Windows.Forms.TextBox();
			this.btnPumpRef = new DevComponents.DotNetBar.ButtonX();
			this.label7 = new System.Windows.Forms.Label();
			this.cmbMaterials = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label8 = new System.Windows.Forms.Label();
			this.txtPorts = new System.Windows.Forms.TextBox();
			this.dgvPumps = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.superTabItem2 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControlPanel3 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.label13 = new System.Windows.Forms.Label();
			this.txtAccountID = new System.Windows.Forms.TextBox();
			this.btnWorkerAdd = new DevComponents.DotNetBar.ButtonX();
			this.btnWorkerDelete = new DevComponents.DotNetBar.ButtonX();
			this.btnWorkerEdit = new DevComponents.DotNetBar.ButtonX();
			this.buttonX6 = new DevComponents.DotNetBar.ButtonX();
			this.txtWorkerName = new System.Windows.Forms.TextBox();
			this.label9 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.txtWorkerNote = new System.Windows.Forms.TextBox();
			this.btnWorkerRef = new DevComponents.DotNetBar.ButtonX();
			this.label12 = new System.Windows.Forms.Label();
			this.cmbWorkTime = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txtPhone = new System.Windows.Forms.TextBox();
			this.dgvWorkers = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.superTabItem3 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControlPanel4 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
			this.panelEx3 = new DevComponents.DotNetBar.PanelEx();
			this.label14 = new System.Windows.Forms.Label();
			this.txtMaterialWorker = new System.Windows.Forms.TextBox();
			this.btnDeleteLink = new DevComponents.DotNetBar.ButtonX();
			this.btnAddLink = new DevComponents.DotNetBar.ButtonX();
			this.buttonX7 = new DevComponents.DotNetBar.ButtonX();
			this.btnEditLink = new DevComponents.DotNetBar.ButtonX();
			this.label15 = new System.Windows.Forms.Label();
			this.label16 = new System.Windows.Forms.Label();
			this.label17 = new System.Windows.Forms.Label();
			this.txtWorkerPumpNote = new System.Windows.Forms.TextBox();
			this.buttonX8 = new DevComponents.DotNetBar.ButtonX();
			this.label18 = new System.Windows.Forms.Label();
			this.cmbPump = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txtTime = new System.Windows.Forms.TextBox();
			this.cmbWorker = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dgvLinks = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.superTabItem4 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControlPanel1.SuspendLayout();
			this.tableLayoutPanel8.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvMaterials).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).BeginInit();
			this.superTabControl1.SuspendLayout();
			this.superTabControlPanel2.SuspendLayout();
			this.tableLayoutPanel6.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).BeginInit();
			this.superTabControlPanel3.SuspendLayout();
			this.tableLayoutPanel4.SuspendLayout();
			this.tableLayoutPanel3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvWorkers).BeginInit();
			this.superTabControlPanel4.SuspendLayout();
			this.tableLayoutPanel7.SuspendLayout();
			this.tableLayoutPanel5.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvLinks).BeginInit();
			base.SuspendLayout();
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "floder.png");
			this.imageList1.Images.SetKeyName(1, "account.png");
			this.openFileDialog1.FileName = "openFileDialog1";
			this.superTabControlPanel1.Controls.Add(this.tableLayoutPanel8);
			this.superTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel1.Location = new System.Drawing.Point(0, 30);
			this.superTabControlPanel1.Name = "superTabControlPanel1";
			this.superTabControlPanel1.Size = new System.Drawing.Size(1174, 705);
			this.superTabControlPanel1.TabIndex = 1;
			this.superTabControlPanel1.TabItem = this.superTabItem1;
			this.tableLayoutPanel8.ColumnCount = 1;
			this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel8.Controls.Add(this.tableLayoutPanel2, 0, 0);
			this.tableLayoutPanel8.Controls.Add(this.dgvMaterials, 0, 1);
			this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel8.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel8.Name = "tableLayoutPanel8";
			this.tableLayoutPanel8.RowCount = 2;
			this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel8.Size = new System.Drawing.Size(1174, 705);
			this.tableLayoutPanel8.TabIndex = 1035;
			this.tableLayoutPanel2.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.tableLayoutPanel2.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel2.ColumnCount = 4;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.Controls.Add(this.panelEx4, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.txtMaterialName, 1, 1);
			this.tableLayoutPanel2.Controls.Add(this.label1, 0, 1);
			this.tableLayoutPanel2.Controls.Add(this.label2, 0, 2);
			this.tableLayoutPanel2.Controls.Add(this.label3, 0, 4);
			this.tableLayoutPanel2.Controls.Add(this.txtPrice, 1, 2);
			this.tableLayoutPanel2.Controls.Add(this.txtNote, 1, 4);
			this.tableLayoutPanel2.Controls.Add(this.btnMaterialEdit, 3, 5);
			this.tableLayoutPanel2.Controls.Add(this.btnMaterialDelete, 2, 5);
			this.tableLayoutPanel2.Controls.Add(this.btnMaterialAdd, 1, 5);
			this.tableLayoutPanel2.Controls.Add(this.btnClose, 3, 6);
			this.tableLayoutPanel2.Controls.Add(this.btnMaterialRef, 1, 6);
			this.tableLayoutPanel2.Controls.Add(this.cmbStorageAccount, 1, 3);
			this.tableLayoutPanel2.Controls.Add(this.label19, 0, 3);
			this.tableLayoutPanel2.Location = new System.Drawing.Point(360, 3);
			this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(10, 3, 10, 3);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 7;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.Size = new System.Drawing.Size(455, 239);
			this.tableLayoutPanel2.TabIndex = 0;
			this.panelEx4.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx4.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel2.SetColumnSpan(this.panelEx4, 4);
			this.panelEx4.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx4.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx4.Location = new System.Drawing.Point(0, 0);
			this.panelEx4.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx4.Name = "panelEx4";
			this.panelEx4.Size = new System.Drawing.Size(455, 31);
			this.panelEx4.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx4.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx4.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx4.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx4.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx4.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx4.Style.GradientAngle = 90;
			this.panelEx4.TabIndex = 1035;
			this.panelEx4.Text = "تهيئة المواد";
			this.tableLayoutPanel2.SetColumnSpan(this.txtMaterialName, 3);
			this.txtMaterialName.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtMaterialName.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaterialName.Location = new System.Drawing.Point(3, 35);
			this.txtMaterialName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.txtMaterialName.Name = "txtMaterialName";
			this.txtMaterialName.Size = new System.Drawing.Size(363, 23);
			this.txtMaterialName.TabIndex = 0;
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new System.Drawing.Point(372, 31);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(80, 28);
			this.label1.TabIndex = 17;
			this.label1.Text = "اسم المادة";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new System.Drawing.Point(372, 59);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(80, 24);
			this.label2.TabIndex = 17;
			this.label2.Text = "سعر اللتر";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new System.Drawing.Point(372, 108);
			this.label3.Name = "label3";
			this.label3.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
			this.label3.Size = new System.Drawing.Size(80, 61);
			this.label3.TabIndex = 17;
			this.label3.Text = "ملاحظات";
			this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.tableLayoutPanel2.SetColumnSpan(this.txtPrice, 3);
			this.txtPrice.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPrice.Location = new System.Drawing.Point(3, 59);
			this.txtPrice.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPrice.Name = "txtPrice";
			this.txtPrice.Size = new System.Drawing.Size(363, 23);
			this.txtPrice.TabIndex = 1;
			this.txtPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.tableLayoutPanel2.SetColumnSpan(this.txtNote, 3);
			this.txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtNote.Location = new System.Drawing.Point(3, 108);
			this.txtNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtNote.Multiline = true;
			this.txtNote.Name = "txtNote";
			this.txtNote.Size = new System.Drawing.Size(363, 60);
			this.txtNote.TabIndex = 2;
			this.btnMaterialEdit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnMaterialEdit.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnMaterialEdit.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnMaterialEdit.Enabled = false;
			this.btnMaterialEdit.Image = (System.Drawing.Image)resources.GetObject("btnMaterialEdit.Image");
			this.btnMaterialEdit.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnMaterialEdit.ImageTextSpacing = 5;
			this.btnMaterialEdit.Location = new System.Drawing.Point(1, 172);
			this.btnMaterialEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnMaterialEdit.Name = "btnMaterialEdit";
			this.btnMaterialEdit.Size = new System.Drawing.Size(163, 29);
			this.btnMaterialEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnMaterialEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnMaterialEdit.TabIndex = 5;
			this.btnMaterialEdit.Text = "تعديل";
			this.btnMaterialEdit.Click += new System.EventHandler(btnMaterialEdit_Click);
			this.btnMaterialDelete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnMaterialDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnMaterialDelete.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnMaterialDelete.Enabled = false;
			this.btnMaterialDelete.Image = (System.Drawing.Image)resources.GetObject("btnMaterialDelete.Image");
			this.btnMaterialDelete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnMaterialDelete.ImageTextSpacing = 5;
			this.btnMaterialDelete.Location = new System.Drawing.Point(166, 172);
			this.btnMaterialDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnMaterialDelete.Name = "btnMaterialDelete";
			this.btnMaterialDelete.Size = new System.Drawing.Size(108, 29);
			this.btnMaterialDelete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnMaterialDelete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnMaterialDelete.TabIndex = 4;
			this.btnMaterialDelete.Text = "حذف";
			this.btnMaterialDelete.Click += new System.EventHandler(btnPrintAll1_Click);
			this.btnMaterialAdd.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnMaterialAdd.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnMaterialAdd.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnMaterialAdd.Image = (System.Drawing.Image)resources.GetObject("btnMaterialAdd.Image");
			this.btnMaterialAdd.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnMaterialAdd.ImageTextSpacing = 5;
			this.btnMaterialAdd.Location = new System.Drawing.Point(276, 172);
			this.btnMaterialAdd.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnMaterialAdd.Name = "btnMaterialAdd";
			this.btnMaterialAdd.Size = new System.Drawing.Size(92, 29);
			this.btnMaterialAdd.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnMaterialAdd.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnMaterialAdd.TabIndex = 3;
			this.btnMaterialAdd.Text = "اضافة";
			this.btnMaterialAdd.Click += new System.EventHandler(btnMaterialAdd_Click);
			this.btnClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnClose.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnClose.Image = (System.Drawing.Image)resources.GetObject("btnClose.Image");
			this.btnClose.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnClose.ImageTextSpacing = 5;
			this.btnClose.Location = new System.Drawing.Point(2, 207);
			this.btnClose.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(162, 29);
			this.btnClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnClose.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnClose.TabIndex = 7;
			this.btnClose.Text = "خــــروج";
			this.btnClose.Click += new System.EventHandler(btnClose_Click);
			this.btnMaterialRef.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnMaterialRef.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel2.SetColumnSpan(this.btnMaterialRef, 2);
			this.btnMaterialRef.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnMaterialRef.Image = (System.Drawing.Image)resources.GetObject("btnMaterialRef.Image");
			this.btnMaterialRef.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnMaterialRef.ImageTextSpacing = 5;
			this.btnMaterialRef.Location = new System.Drawing.Point(166, 207);
			this.btnMaterialRef.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnMaterialRef.Name = "btnMaterialRef";
			this.btnMaterialRef.Size = new System.Drawing.Size(202, 29);
			this.btnMaterialRef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnMaterialRef.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnMaterialRef.TabIndex = 6;
			this.btnMaterialRef.Text = "تحديث";
			this.btnMaterialRef.Click += new System.EventHandler(btnRefersh_Click);
			this.tableLayoutPanel2.SetColumnSpan(this.cmbStorageAccount, 3);
			this.cmbStorageAccount.DisplayMember = "Text";
			this.cmbStorageAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbStorageAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbStorageAccount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbStorageAccount.FormattingEnabled = true;
			this.cmbStorageAccount.ItemHeight = 18;
			this.cmbStorageAccount.Location = new System.Drawing.Point(3, 83);
			this.cmbStorageAccount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbStorageAccount.Name = "cmbStorageAccount";
			this.cmbStorageAccount.Size = new System.Drawing.Size(363, 24);
			this.cmbStorageAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbStorageAccount.TabIndex = 1036;
			this.label19.AutoSize = true;
			this.label19.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label19.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new System.Drawing.Point(372, 83);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(80, 25);
			this.label19.TabIndex = 17;
			this.label19.Text = "حساب المخزون";
			this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.dgvMaterials.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgvMaterials.BackgroundColor = System.Drawing.Color.White;
			this.dgvMaterials.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvMaterials.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgvMaterials.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvMaterials.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgvMaterials.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvMaterials.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgvMaterials.Location = new System.Drawing.Point(3, 245);
			this.dgvMaterials.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvMaterials.Name = "dgvMaterials";
			this.dgvMaterials.Size = new System.Drawing.Size(1168, 457);
			this.dgvMaterials.TabIndex = 15;
			this.dgvMaterials.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridViewX1_CellClick);
			this.dgvMaterials.SelectionChanged += new System.EventHandler(dgv_SelectionChanged);
			this.superTabItem1.AttachedControl = this.superTabControlPanel1;
			this.superTabItem1.GlobalItem = false;
			this.superTabItem1.Name = "superTabItem1";
			this.superTabItem1.Text = "تهيئة المواد";
			this.superTabControl1.ControlBox.CloseBox.Name = "";
			this.superTabControl1.ControlBox.MenuBox.Name = "";
			this.superTabControl1.ControlBox.Name = "";
			this.superTabControl1.ControlBox.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[2]
			{
				this.superTabControl1.ControlBox.CloseBox,
				this.superTabControl1.ControlBox.MenuBox
			});
			this.superTabControl1.Controls.Add(this.superTabControlPanel1);
			this.superTabControl1.Controls.Add(this.superTabControlPanel2);
			this.superTabControl1.Controls.Add(this.superTabControlPanel3);
			this.superTabControl1.Controls.Add(this.superTabControlPanel4);
			this.superTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControl1.Location = new System.Drawing.Point(0, 0);
			this.superTabControl1.Name = "superTabControl1";
			this.superTabControl1.ReorderTabsEnabled = true;
			this.superTabControl1.SelectedTabFont = new System.Drawing.Font("Segoe UI Semibold", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.superTabControl1.SelectedTabIndex = 0;
			this.superTabControl1.Size = new System.Drawing.Size(1174, 735);
			this.superTabControl1.TabFont = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.superTabControl1.TabIndex = 1;
			this.superTabControl1.Tabs.AddRange(new DevComponents.DotNetBar.BaseItem[4] { this.superTabItem1, this.superTabItem2, this.superTabItem3, this.superTabItem4 });
			this.superTabControl1.Text = "ربط العمال بالمضخات";
			this.superTabControl1.SelectedTabChanged += new System.EventHandler<DevComponents.DotNetBar.SuperTabStripSelectedTabChangedEventArgs>(superTabControl1_SelectedTabChanged);
			this.superTabControlPanel2.Controls.Add(this.tableLayoutPanel6);
			this.superTabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel2.Location = new System.Drawing.Point(0, 30);
			this.superTabControlPanel2.Name = "superTabControlPanel2";
			this.superTabControlPanel2.Size = new System.Drawing.Size(1174, 705);
			this.superTabControlPanel2.TabIndex = 0;
			this.superTabControlPanel2.TabItem = this.superTabItem2;
			this.tableLayoutPanel6.ColumnCount = 1;
			this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel6.Controls.Add(this.tableLayoutPanel1, 0, 0);
			this.tableLayoutPanel6.Controls.Add(this.dgvPumps, 0, 1);
			this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel6.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel6.Name = "tableLayoutPanel6";
			this.tableLayoutPanel6.RowCount = 2;
			this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel6.Size = new System.Drawing.Size(1174, 705);
			this.tableLayoutPanel6.TabIndex = 17;
			this.tableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel1.ColumnCount = 5;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.Controls.Add(this.panelEx2, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpDelete, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpEdit, 2, 4);
			this.tableLayoutPanel1.Controls.Add(this.btnAddPump, 0, 4);
			this.tableLayoutPanel1.Controls.Add(this.buttonX4, 4, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtPumpName, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.label4, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.label5, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.label6, 0, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtCurrentRead, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtPumpNote, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpRef, 3, 4);
			this.tableLayoutPanel1.Controls.Add(this.label7, 3, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbMaterials, 4, 1);
			this.tableLayoutPanel1.Controls.Add(this.label8, 3, 2);
			this.tableLayoutPanel1.Controls.Add(this.txtPorts, 4, 2);
			this.tableLayoutPanel1.Location = new System.Drawing.Point(295, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 5;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.Size = new System.Drawing.Size(584, 161);
			this.tableLayoutPanel1.TabIndex = 1;
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx2, 5);
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx2.Location = new System.Drawing.Point(0, 0);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(584, 31);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 90;
			this.panelEx2.TabIndex = 1031;
			this.panelEx2.Text = "تهيئة المضخات";
			this.panelEx2.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseDown);
			this.panelEx2.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseMove);
			this.panelEx2.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseUp);
			this.btnPumpDelete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpDelete.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpDelete.Enabled = false;
			this.btnPumpDelete.Image = (System.Drawing.Image)resources.GetObject("btnPumpDelete.Image");
			this.btnPumpDelete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpDelete.ImageTextSpacing = 5;
			this.btnPumpDelete.Location = new System.Drawing.Point(381, 129);
			this.btnPumpDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpDelete.Name = "btnPumpDelete";
			this.btnPumpDelete.Size = new System.Drawing.Size(108, 29);
			this.btnPumpDelete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpDelete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpDelete.TabIndex = 6;
			this.btnPumpDelete.Text = "حذف";
			this.btnPumpDelete.Click += new System.EventHandler(btnPumpDelete_Click);
			this.btnPumpEdit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpEdit.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpEdit.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpEdit.Enabled = false;
			this.btnPumpEdit.Image = (System.Drawing.Image)resources.GetObject("btnPumpEdit.Image");
			this.btnPumpEdit.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpEdit.ImageTextSpacing = 5;
			this.btnPumpEdit.Location = new System.Drawing.Point(260, 129);
			this.btnPumpEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpEdit.Name = "btnPumpEdit";
			this.btnPumpEdit.Size = new System.Drawing.Size(119, 29);
			this.btnPumpEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpEdit.TabIndex = 7;
			this.btnPumpEdit.Text = "تعديل";
			this.btnPumpEdit.Click += new System.EventHandler(btnPumpEdit_Click);
			this.btnAddPump.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnAddPump.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnAddPump.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnAddPump.Image = (System.Drawing.Image)resources.GetObject("btnAddPump.Image");
			this.btnAddPump.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnAddPump.ImageTextSpacing = 5;
			this.btnAddPump.Location = new System.Drawing.Point(491, 129);
			this.btnAddPump.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnAddPump.Name = "btnAddPump";
			this.btnAddPump.Size = new System.Drawing.Size(92, 29);
			this.btnAddPump.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnAddPump.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnAddPump.TabIndex = 5;
			this.btnAddPump.Text = "اضافة";
			this.btnAddPump.Click += new System.EventHandler(btnAddPump_Click);
			this.buttonX4.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX4.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX4.Image = (System.Drawing.Image)resources.GetObject("buttonX4.Image");
			this.buttonX4.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX4.ImageTextSpacing = 5;
			this.buttonX4.Location = new System.Drawing.Point(2, 129);
			this.buttonX4.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.buttonX4.Name = "buttonX4";
			this.buttonX4.Size = new System.Drawing.Size(162, 29);
			this.buttonX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX4.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX4.TabIndex = 9;
			this.buttonX4.Text = "خــــروج";
			this.buttonX4.Click += new System.EventHandler(buttonX4_Click_1);
			this.tableLayoutPanel1.SetColumnSpan(this.txtPumpName, 2);
			this.txtPumpName.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPumpName.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPumpName.Location = new System.Drawing.Point(262, 35);
			this.txtPumpName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.txtPumpName.Name = "txtPumpName";
			this.txtPumpName.Size = new System.Drawing.Size(225, 23);
			this.txtPumpName.TabIndex = 0;
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new System.Drawing.Point(493, 31);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(88, 29);
			this.label4.TabIndex = 17;
			this.label4.Text = "اسم المضخة";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new System.Drawing.Point(493, 60);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(88, 24);
			this.label5.TabIndex = 17;
			this.label5.Text = "قراءة العداد";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new System.Drawing.Point(493, 84);
			this.label6.Name = "label6";
			this.label6.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
			this.label6.Size = new System.Drawing.Size(88, 42);
			this.label6.TabIndex = 17;
			this.label6.Text = "ملاحظات";
			this.label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtCurrentRead, 2);
			this.txtCurrentRead.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtCurrentRead.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtCurrentRead.Location = new System.Drawing.Point(262, 60);
			this.txtCurrentRead.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtCurrentRead.Name = "txtCurrentRead";
			this.txtCurrentRead.Size = new System.Drawing.Size(225, 23);
			this.txtCurrentRead.TabIndex = 2;
			this.txtCurrentRead.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.tableLayoutPanel1.SetColumnSpan(this.txtPumpNote, 4);
			this.txtPumpNote.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtPumpNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPumpNote.Location = new System.Drawing.Point(3, 84);
			this.txtPumpNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPumpNote.Multiline = true;
			this.txtPumpNote.Name = "txtPumpNote";
			this.txtPumpNote.Size = new System.Drawing.Size(484, 41);
			this.txtPumpNote.TabIndex = 4;
			this.btnPumpRef.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpRef.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpRef.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpRef.Image = (System.Drawing.Image)resources.GetObject("btnPumpRef.Image");
			this.btnPumpRef.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpRef.ImageTextSpacing = 5;
			this.btnPumpRef.Location = new System.Drawing.Point(166, 129);
			this.btnPumpRef.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpRef.Name = "btnPumpRef";
			this.btnPumpRef.Size = new System.Drawing.Size(92, 29);
			this.btnPumpRef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpRef.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpRef.TabIndex = 8;
			this.btnPumpRef.Text = "تحديث";
			this.btnPumpRef.Click += new System.EventHandler(btnPumpRef_Click);
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new System.Drawing.Point(168, 31);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(88, 29);
			this.label7.TabIndex = 17;
			this.label7.Text = "المادة";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbMaterials.DisplayMember = "Text";
			this.cmbMaterials.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbMaterials.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbMaterials.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbMaterials.FormattingEnabled = true;
			this.cmbMaterials.ItemHeight = 18;
			this.cmbMaterials.Location = new System.Drawing.Point(3, 35);
			this.cmbMaterials.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbMaterials.Name = "cmbMaterials";
			this.cmbMaterials.Size = new System.Drawing.Size(159, 24);
			this.cmbMaterials.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMaterials.TabIndex = 1;
			this.label8.AutoSize = true;
			this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new System.Drawing.Point(168, 60);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(88, 24);
			this.label8.TabIndex = 17;
			this.label8.Text = "عدد المنافذ";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtPorts.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPorts.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPorts.Location = new System.Drawing.Point(3, 60);
			this.txtPorts.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtPorts.Name = "txtPorts";
			this.txtPorts.Size = new System.Drawing.Size(159, 23);
			this.txtPorts.TabIndex = 3;
			this.txtPorts.Text = "1";
			this.txtPorts.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtPorts.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.dgvPumps.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgvPumps.BackgroundColor = System.Drawing.Color.White;
			this.dgvPumps.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Semibold", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvPumps.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
			this.dgvPumps.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvPumps.DefaultCellStyle = dataGridViewCellStyle4;
			this.dgvPumps.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvPumps.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgvPumps.Location = new System.Drawing.Point(3, 167);
			this.dgvPumps.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvPumps.Name = "dgvPumps";
			this.dgvPumps.Size = new System.Drawing.Size(1168, 535);
			this.dgvPumps.TabIndex = 15;
			this.dgvPumps.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvPumps_CellClick);
			this.dgvPumps.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvPumps_CellContentClick);
			this.dgvPumps.SelectionChanged += new System.EventHandler(dgvPumps_SelectionChanged);
			this.superTabItem2.AttachedControl = this.superTabControlPanel2;
			this.superTabItem2.GlobalItem = false;
			this.superTabItem2.Name = "superTabItem2";
			this.superTabItem2.Text = "تهئية المضخات";
			this.superTabControlPanel3.Controls.Add(this.tableLayoutPanel4);
			this.superTabControlPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel3.Location = new System.Drawing.Point(0, 30);
			this.superTabControlPanel3.Name = "superTabControlPanel3";
			this.superTabControlPanel3.Size = new System.Drawing.Size(1174, 705);
			this.superTabControlPanel3.TabIndex = 0;
			this.superTabControlPanel3.TabItem = this.superTabItem3;
			this.tableLayoutPanel4.ColumnCount = 1;
			this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel3, 0, 0);
			this.tableLayoutPanel4.Controls.Add(this.dgvWorkers, 0, 1);
			this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel4.Name = "tableLayoutPanel4";
			this.tableLayoutPanel4.RowCount = 2;
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel4.Size = new System.Drawing.Size(1174, 705);
			this.tableLayoutPanel4.TabIndex = 1035;
			this.tableLayoutPanel3.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.tableLayoutPanel3.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel3.ColumnCount = 5;
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel3.Controls.Add(this.panelEx1, 0, 0);
			this.tableLayoutPanel3.Controls.Add(this.label13, 3, 2);
			this.tableLayoutPanel3.Controls.Add(this.txtAccountID, 4, 2);
			this.tableLayoutPanel3.Controls.Add(this.btnWorkerAdd, 0, 4);
			this.tableLayoutPanel3.Controls.Add(this.btnWorkerDelete, 1, 4);
			this.tableLayoutPanel3.Controls.Add(this.btnWorkerEdit, 2, 4);
			this.tableLayoutPanel3.Controls.Add(this.buttonX6, 4, 4);
			this.tableLayoutPanel3.Controls.Add(this.txtWorkerName, 1, 1);
			this.tableLayoutPanel3.Controls.Add(this.label9, 0, 1);
			this.tableLayoutPanel3.Controls.Add(this.label10, 0, 2);
			this.tableLayoutPanel3.Controls.Add(this.label11, 0, 3);
			this.tableLayoutPanel3.Controls.Add(this.txtWorkerNote, 1, 3);
			this.tableLayoutPanel3.Controls.Add(this.btnWorkerRef, 3, 4);
			this.tableLayoutPanel3.Controls.Add(this.label12, 3, 1);
			this.tableLayoutPanel3.Controls.Add(this.cmbWorkTime, 1, 2);
			this.tableLayoutPanel3.Controls.Add(this.txtPhone, 4, 1);
			this.tableLayoutPanel3.Location = new System.Drawing.Point(312, 3);
			this.tableLayoutPanel3.Name = "tableLayoutPanel3";
			this.tableLayoutPanel3.RowCount = 5;
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel3.Size = new System.Drawing.Size(551, 165);
			this.tableLayoutPanel3.TabIndex = 2;
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel3.SetColumnSpan(this.panelEx1, 5);
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx1.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx1.Location = new System.Drawing.Point(0, 0);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(551, 31);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 90;
			this.panelEx1.TabIndex = 1035;
			this.panelEx1.Text = "تهيئة العمال";
			this.label13.AutoSize = true;
			this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label13.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new System.Drawing.Point(135, 59);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(88, 25);
			this.label13.TabIndex = 19;
			this.label13.Text = "رقم الحساب";
			this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtAccountID.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtAccountID.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtAccountID.Location = new System.Drawing.Point(3, 59);
			this.txtAccountID.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtAccountID.Name = "txtAccountID";
			this.txtAccountID.ReadOnly = true;
			this.txtAccountID.Size = new System.Drawing.Size(126, 23);
			this.txtAccountID.TabIndex = 18;
			this.btnWorkerAdd.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnWorkerAdd.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnWorkerAdd.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnWorkerAdd.Image = (System.Drawing.Image)resources.GetObject("btnWorkerAdd.Image");
			this.btnWorkerAdd.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnWorkerAdd.ImageTextSpacing = 5;
			this.btnWorkerAdd.Location = new System.Drawing.Point(458, 133);
			this.btnWorkerAdd.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnWorkerAdd.Name = "btnWorkerAdd";
			this.btnWorkerAdd.Size = new System.Drawing.Size(92, 29);
			this.btnWorkerAdd.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnWorkerAdd.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnWorkerAdd.TabIndex = 4;
			this.btnWorkerAdd.Text = "اضافة";
			this.btnWorkerAdd.Click += new System.EventHandler(btnWorkerAdd_Click);
			this.btnWorkerDelete.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnWorkerDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnWorkerDelete.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnWorkerDelete.Enabled = false;
			this.btnWorkerDelete.Image = (System.Drawing.Image)resources.GetObject("btnWorkerDelete.Image");
			this.btnWorkerDelete.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnWorkerDelete.ImageTextSpacing = 5;
			this.btnWorkerDelete.Location = new System.Drawing.Point(348, 133);
			this.btnWorkerDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnWorkerDelete.Name = "btnWorkerDelete";
			this.btnWorkerDelete.Size = new System.Drawing.Size(108, 29);
			this.btnWorkerDelete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnWorkerDelete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnWorkerDelete.TabIndex = 5;
			this.btnWorkerDelete.Text = "حذف";
			this.btnWorkerDelete.Click += new System.EventHandler(btnWorkerDelete_Click);
			this.btnWorkerEdit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnWorkerEdit.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnWorkerEdit.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnWorkerEdit.Enabled = false;
			this.btnWorkerEdit.Image = (System.Drawing.Image)resources.GetObject("btnWorkerEdit.Image");
			this.btnWorkerEdit.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnWorkerEdit.ImageTextSpacing = 5;
			this.btnWorkerEdit.Location = new System.Drawing.Point(227, 133);
			this.btnWorkerEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnWorkerEdit.Name = "btnWorkerEdit";
			this.btnWorkerEdit.Size = new System.Drawing.Size(119, 29);
			this.btnWorkerEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnWorkerEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnWorkerEdit.TabIndex = 6;
			this.btnWorkerEdit.Text = "تعديل";
			this.btnWorkerEdit.Click += new System.EventHandler(btnWorkerEdit_Click);
			this.buttonX6.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX6.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX6.Image = (System.Drawing.Image)resources.GetObject("buttonX6.Image");
			this.buttonX6.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX6.ImageTextSpacing = 5;
			this.buttonX6.Location = new System.Drawing.Point(2, 133);
			this.buttonX6.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.buttonX6.Name = "buttonX6";
			this.buttonX6.Size = new System.Drawing.Size(129, 29);
			this.buttonX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX6.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX6.TabIndex = 8;
			this.buttonX6.Text = "خــــروج";
			this.buttonX6.Click += new System.EventHandler(buttonX6_Click);
			this.tableLayoutPanel3.SetColumnSpan(this.txtWorkerName, 2);
			this.txtWorkerName.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtWorkerName.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtWorkerName.Location = new System.Drawing.Point(229, 35);
			this.txtWorkerName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.txtWorkerName.Name = "txtWorkerName";
			this.txtWorkerName.Size = new System.Drawing.Size(225, 23);
			this.txtWorkerName.TabIndex = 0;
			this.label9.AutoSize = true;
			this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label9.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new System.Drawing.Point(460, 31);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(88, 28);
			this.label9.TabIndex = 17;
			this.label9.Text = "اسم العامل";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label10.AutoSize = true;
			this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label10.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new System.Drawing.Point(460, 59);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(88, 25);
			this.label10.TabIndex = 17;
			this.label10.Text = "فترة العمل";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label11.AutoSize = true;
			this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label11.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new System.Drawing.Point(460, 84);
			this.label11.Name = "label11";
			this.label11.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
			this.label11.Size = new System.Drawing.Size(88, 46);
			this.label11.TabIndex = 17;
			this.label11.Text = "ملاحظات";
			this.label11.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.tableLayoutPanel3.SetColumnSpan(this.txtWorkerNote, 4);
			this.txtWorkerNote.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtWorkerNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtWorkerNote.Location = new System.Drawing.Point(3, 84);
			this.txtWorkerNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtWorkerNote.Multiline = true;
			this.txtWorkerNote.Name = "txtWorkerNote";
			this.txtWorkerNote.Size = new System.Drawing.Size(451, 45);
			this.txtWorkerNote.TabIndex = 3;
			this.btnWorkerRef.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnWorkerRef.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnWorkerRef.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnWorkerRef.Image = (System.Drawing.Image)resources.GetObject("btnWorkerRef.Image");
			this.btnWorkerRef.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnWorkerRef.ImageTextSpacing = 5;
			this.btnWorkerRef.Location = new System.Drawing.Point(133, 133);
			this.btnWorkerRef.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnWorkerRef.Name = "btnWorkerRef";
			this.btnWorkerRef.Size = new System.Drawing.Size(92, 29);
			this.btnWorkerRef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnWorkerRef.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnWorkerRef.TabIndex = 7;
			this.btnWorkerRef.Text = "تحديث";
			this.btnWorkerRef.Click += new System.EventHandler(btnWorkerRef_Click);
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new System.Drawing.Point(135, 31);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(88, 28);
			this.label12.TabIndex = 17;
			this.label12.Text = "التلفون";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel3.SetColumnSpan(this.cmbWorkTime, 2);
			this.cmbWorkTime.DisplayMember = "Text";
			this.cmbWorkTime.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbWorkTime.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbWorkTime.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbWorkTime.FormattingEnabled = true;
			this.cmbWorkTime.ItemHeight = 18;
			this.cmbWorkTime.Location = new System.Drawing.Point(229, 59);
			this.cmbWorkTime.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbWorkTime.Name = "cmbWorkTime";
			this.cmbWorkTime.Size = new System.Drawing.Size(225, 24);
			this.cmbWorkTime.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbWorkTime.TabIndex = 2;
			this.txtPhone.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhone.Location = new System.Drawing.Point(3, 35);
			this.txtPhone.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.txtPhone.Name = "txtPhone";
			this.txtPhone.Size = new System.Drawing.Size(126, 23);
			this.txtPhone.TabIndex = 1;
			this.dgvWorkers.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgvWorkers.BackgroundColor = System.Drawing.Color.White;
			this.dgvWorkers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI Semibold", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvWorkers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
			this.dgvWorkers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvWorkers.DefaultCellStyle = dataGridViewCellStyle6;
			this.dgvWorkers.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvWorkers.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgvWorkers.Location = new System.Drawing.Point(3, 171);
			this.dgvWorkers.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvWorkers.Name = "dgvWorkers";
			this.dgvWorkers.Size = new System.Drawing.Size(1168, 531);
			this.dgvWorkers.TabIndex = 15;
			this.dgvWorkers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvWorkers_CellClick);
			this.dgvWorkers.SelectionChanged += new System.EventHandler(dgvWorkers_SelectionChanged);
			this.superTabItem3.AttachedControl = this.superTabControlPanel3;
			this.superTabItem3.GlobalItem = false;
			this.superTabItem3.Name = "superTabItem3";
			this.superTabItem3.Text = "تهية العمال";
			this.superTabControlPanel4.Controls.Add(this.tableLayoutPanel7);
			this.superTabControlPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel4.Location = new System.Drawing.Point(0, 30);
			this.superTabControlPanel4.Name = "superTabControlPanel4";
			this.superTabControlPanel4.Size = new System.Drawing.Size(1174, 705);
			this.superTabControlPanel4.TabIndex = 0;
			this.superTabControlPanel4.TabItem = this.superTabItem4;
			this.tableLayoutPanel7.ColumnCount = 1;
			this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel7.Controls.Add(this.tableLayoutPanel5, 0, 0);
			this.tableLayoutPanel7.Controls.Add(this.dgvLinks, 0, 1);
			this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel7.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel7.Name = "tableLayoutPanel7";
			this.tableLayoutPanel7.RowCount = 2;
			this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel7.Size = new System.Drawing.Size(1174, 705);
			this.tableLayoutPanel7.TabIndex = 1039;
			this.tableLayoutPanel5.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.tableLayoutPanel5.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel5.ColumnCount = 5;
			this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel5.Controls.Add(this.panelEx3, 0, 0);
			this.tableLayoutPanel5.Controls.Add(this.label14, 3, 2);
			this.tableLayoutPanel5.Controls.Add(this.txtMaterialWorker, 4, 2);
			this.tableLayoutPanel5.Controls.Add(this.btnDeleteLink, 1, 4);
			this.tableLayoutPanel5.Controls.Add(this.btnAddLink, 0, 4);
			this.tableLayoutPanel5.Controls.Add(this.buttonX7, 4, 4);
			this.tableLayoutPanel5.Controls.Add(this.btnEditLink, 2, 4);
			this.tableLayoutPanel5.Controls.Add(this.label15, 0, 1);
			this.tableLayoutPanel5.Controls.Add(this.label16, 0, 2);
			this.tableLayoutPanel5.Controls.Add(this.label17, 0, 3);
			this.tableLayoutPanel5.Controls.Add(this.txtWorkerPumpNote, 1, 3);
			this.tableLayoutPanel5.Controls.Add(this.buttonX8, 3, 4);
			this.tableLayoutPanel5.Controls.Add(this.label18, 3, 1);
			this.tableLayoutPanel5.Controls.Add(this.cmbPump, 1, 2);
			this.tableLayoutPanel5.Controls.Add(this.txtTime, 4, 1);
			this.tableLayoutPanel5.Controls.Add(this.cmbWorker, 1, 1);
			this.tableLayoutPanel5.Location = new System.Drawing.Point(286, 3);
			this.tableLayoutPanel5.Name = "tableLayoutPanel5";
			this.tableLayoutPanel5.RowCount = 5;
			this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel5.Size = new System.Drawing.Size(603, 165);
			this.tableLayoutPanel5.TabIndex = 3;
			this.panelEx3.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx3.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel5.SetColumnSpan(this.panelEx3, 5);
			this.panelEx3.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx3.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx3.Location = new System.Drawing.Point(0, 0);
			this.panelEx3.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx3.Name = "panelEx3";
			this.panelEx3.Size = new System.Drawing.Size(603, 31);
			this.panelEx3.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx3.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx3.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx3.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx3.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx3.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx3.Style.GradientAngle = 90;
			this.panelEx3.TabIndex = 1039;
			this.panelEx3.Text = "ربط العمال بالمضخات";
			this.label14.AutoSize = true;
			this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label14.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new System.Drawing.Point(187, 60);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(88, 25);
			this.label14.TabIndex = 19;
			this.label14.Text = "المادة";
			this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaterialWorker.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtMaterialWorker.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaterialWorker.Location = new System.Drawing.Point(3, 60);
			this.txtMaterialWorker.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtMaterialWorker.Name = "txtMaterialWorker";
			this.txtMaterialWorker.ReadOnly = true;
			this.txtMaterialWorker.Size = new System.Drawing.Size(178, 23);
			this.txtMaterialWorker.TabIndex = 18;
			this.btnDeleteLink.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnDeleteLink.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnDeleteLink.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnDeleteLink.Enabled = false;
			this.btnDeleteLink.Image = (System.Drawing.Image)resources.GetObject("btnDeleteLink.Image");
			this.btnDeleteLink.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnDeleteLink.ImageTextSpacing = 5;
			this.btnDeleteLink.Location = new System.Drawing.Point(400, 133);
			this.btnDeleteLink.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnDeleteLink.Name = "btnDeleteLink";
			this.btnDeleteLink.Size = new System.Drawing.Size(108, 29);
			this.btnDeleteLink.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnDeleteLink.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnDeleteLink.TabIndex = 5;
			this.btnDeleteLink.Text = "حذف";
			this.btnDeleteLink.Click += new System.EventHandler(btnDeleteLink_Click);
			this.btnAddLink.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnAddLink.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnAddLink.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnAddLink.Image = (System.Drawing.Image)resources.GetObject("btnAddLink.Image");
			this.btnAddLink.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnAddLink.ImageTextSpacing = 5;
			this.btnAddLink.Location = new System.Drawing.Point(510, 133);
			this.btnAddLink.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnAddLink.Name = "btnAddLink";
			this.btnAddLink.Size = new System.Drawing.Size(92, 29);
			this.btnAddLink.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnAddLink.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnAddLink.TabIndex = 4;
			this.btnAddLink.Text = "اضافة";
			this.btnAddLink.Click += new System.EventHandler(btnAddLink_Click);
			this.buttonX7.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX7.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX7.Image = (System.Drawing.Image)resources.GetObject("buttonX7.Image");
			this.buttonX7.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX7.ImageTextSpacing = 5;
			this.buttonX7.Location = new System.Drawing.Point(2, 133);
			this.buttonX7.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.buttonX7.Name = "buttonX7";
			this.buttonX7.Size = new System.Drawing.Size(181, 29);
			this.buttonX7.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX7.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX7.TabIndex = 8;
			this.buttonX7.Text = "خــــروج";
			this.buttonX7.Click += new System.EventHandler(buttonX7_Click);
			this.btnEditLink.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnEditLink.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnEditLink.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnEditLink.Enabled = false;
			this.btnEditLink.Image = (System.Drawing.Image)resources.GetObject("btnEditLink.Image");
			this.btnEditLink.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnEditLink.ImageTextSpacing = 5;
			this.btnEditLink.Location = new System.Drawing.Point(279, 133);
			this.btnEditLink.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnEditLink.Name = "btnEditLink";
			this.btnEditLink.Size = new System.Drawing.Size(119, 29);
			this.btnEditLink.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnEditLink.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnEditLink.TabIndex = 6;
			this.btnEditLink.Text = "تعديل";
			this.btnEditLink.Click += new System.EventHandler(btnEditLink_Click);
			this.label15.AutoSize = true;
			this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label15.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new System.Drawing.Point(512, 31);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(88, 29);
			this.label15.TabIndex = 17;
			this.label15.Text = "اسم العامل";
			this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label16.AutoSize = true;
			this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label16.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new System.Drawing.Point(512, 60);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(88, 25);
			this.label16.TabIndex = 17;
			this.label16.Text = "المضخة";
			this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label17.AutoSize = true;
			this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label17.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new System.Drawing.Point(512, 85);
			this.label17.Name = "label17";
			this.label17.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
			this.label17.Size = new System.Drawing.Size(88, 45);
			this.label17.TabIndex = 17;
			this.label17.Text = "ملاحظات";
			this.label17.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.tableLayoutPanel5.SetColumnSpan(this.txtWorkerPumpNote, 4);
			this.txtWorkerPumpNote.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtWorkerPumpNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtWorkerPumpNote.Location = new System.Drawing.Point(3, 85);
			this.txtWorkerPumpNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtWorkerPumpNote.Multiline = true;
			this.txtWorkerPumpNote.Name = "txtWorkerPumpNote";
			this.txtWorkerPumpNote.Size = new System.Drawing.Size(503, 44);
			this.txtWorkerPumpNote.TabIndex = 3;
			this.buttonX8.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX8.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX8.Image = (System.Drawing.Image)resources.GetObject("buttonX8.Image");
			this.buttonX8.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX8.ImageTextSpacing = 5;
			this.buttonX8.Location = new System.Drawing.Point(185, 133);
			this.buttonX8.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX8.Name = "buttonX8";
			this.buttonX8.Size = new System.Drawing.Size(92, 29);
			this.buttonX8.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX8.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX8.TabIndex = 7;
			this.buttonX8.Text = "تحديث";
			this.buttonX8.Click += new System.EventHandler(buttonX8_Click);
			this.label18.AutoSize = true;
			this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label18.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new System.Drawing.Point(187, 31);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(88, 29);
			this.label18.TabIndex = 17;
			this.label18.Text = "الفترة";
			this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel5.SetColumnSpan(this.cmbPump, 2);
			this.cmbPump.DisplayMember = "Text";
			this.cmbPump.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbPump.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbPump.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbPump.FormattingEnabled = true;
			this.cmbPump.ItemHeight = 18;
			this.cmbPump.Location = new System.Drawing.Point(281, 60);
			this.cmbPump.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbPump.Name = "cmbPump";
			this.cmbPump.Size = new System.Drawing.Size(225, 24);
			this.cmbPump.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbPump.TabIndex = 2;
			this.cmbPump.SelectedIndexChanged += new System.EventHandler(cmbPump_SelectedIndexChanged);
			this.txtTime.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtTime.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtTime.Location = new System.Drawing.Point(3, 35);
			this.txtTime.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.txtTime.Name = "txtTime";
			this.txtTime.ReadOnly = true;
			this.txtTime.Size = new System.Drawing.Size(178, 23);
			this.txtTime.TabIndex = 1;
			this.tableLayoutPanel5.SetColumnSpan(this.cmbWorker, 2);
			this.cmbWorker.DisplayMember = "Text";
			this.cmbWorker.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbWorker.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbWorker.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbWorker.FormattingEnabled = true;
			this.cmbWorker.ItemHeight = 18;
			this.cmbWorker.Location = new System.Drawing.Point(281, 35);
			this.cmbWorker.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbWorker.Name = "cmbWorker";
			this.cmbWorker.Size = new System.Drawing.Size(225, 24);
			this.cmbWorker.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbWorker.TabIndex = 2;
			this.cmbWorker.SelectedIndexChanged += new System.EventHandler(cmbWorker_SelectedIndexChanged);
			this.dgvLinks.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgvLinks.BackgroundColor = System.Drawing.Color.White;
			this.dgvLinks.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI Semibold", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvLinks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
			this.dgvLinks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle8.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvLinks.DefaultCellStyle = dataGridViewCellStyle8;
			this.dgvLinks.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvLinks.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgvLinks.Location = new System.Drawing.Point(3, 171);
			this.dgvLinks.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvLinks.Name = "dgvLinks";
			this.dgvLinks.Size = new System.Drawing.Size(1168, 531);
			this.dgvLinks.TabIndex = 15;
			this.dgvLinks.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvLinks_CellClick);
			this.dgvLinks.SelectionChanged += new System.EventHandler(dgvLinks_SelectionChanged);
			this.superTabItem4.AttachedControl = this.superTabControlPanel4;
			this.superTabItem4.GlobalItem = false;
			this.superTabItem4.Name = "superTabItem4";
			this.superTabItem4.Text = "ربط العمال بالمضخات";
			base.AcceptButton = this.btnMaterialAdd;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1174, 735);
			base.Controls.Add(this.superTabControl1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmPumps";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "شاشة العملات";
			base.Load += new System.EventHandler(frmPumps_Load_1);
			base.Shown += new System.EventHandler(frmPumps_Shown);
			this.superTabControlPanel1.ResumeLayout(false);
			this.tableLayoutPanel8.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvMaterials).EndInit();
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).EndInit();
			this.superTabControl1.ResumeLayout(false);
			this.superTabControlPanel2.ResumeLayout(false);
			this.tableLayoutPanel6.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).EndInit();
			this.superTabControlPanel3.ResumeLayout(false);
			this.tableLayoutPanel4.ResumeLayout(false);
			this.tableLayoutPanel3.ResumeLayout(false);
			this.tableLayoutPanel3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvWorkers).EndInit();
			this.superTabControlPanel4.ResumeLayout(false);
			this.tableLayoutPanel7.ResumeLayout(false);
			this.tableLayoutPanel5.ResumeLayout(false);
			this.tableLayoutPanel5.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvLinks).EndInit();
			base.ResumeLayout(false);
		}
	}
}
