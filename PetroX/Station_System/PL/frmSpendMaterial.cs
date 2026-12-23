using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.PL.stationSystem;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frmSpendMaterial : dataAcess.BaseForm
	{
		private System.DateTime? loadedTransactionDate;

		private DataTable dtMaterials = new DataTable();

		private DataTable dtPumps = new DataTable();

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private string processID = "0";

		private string storeEntryID = "0";

		private string lastSellEntryID = "0";

		private string perviousRead = "0";

		private string currentRead = "0";

		private bool pumpIsCleck;

		private cls_events cls_events = new cls_events();

		private StringBuilder allQuery = new StringBuilder();

		private IContainer components;

		private OpenFileDialog openFileDialog1;

		private ImageList imageList1;

		private TableLayoutPanel tableLayoutPanel1;

		private DataGridViewX dgvPumps;

		private PanelEx panelEx2;

		private ButtonX btnPumpDelete;

		private ButtonX btnPumpEdit;

		private ButtonX btnAddPump;

		private ButtonX buttonX4;

		private Label label5;

		private Label label6;

		private TextBox txtQuantity;

		private TextBox txtNote;

		private ButtonX btnPumpRef;

		private Label label7;

		private ComboBoxEx cmbMaterial;

		private ComboBoxEx cmbShow;

		private DateTimePicker dtp_show;

		private Label label3;

		private DateTimePicker dtp;

		private ComboBoxEx cmbAccounts;

		private Label lblAccount;

		private TextBox txtTarget;

		private Label label1;

		private ComboBoxEx cmbWorker;

		private Label label2;

		private ComboBoxEx cmbPump;

		private TextBox txtDriverName;

		private TextBox txtCartype;

		private Label label4;

		private Label label8;

		private Label label9;

		private Label label10;

		private Label label11;

		private TextBox txtCarNumber;

		private TextBox txtPhone;

		private TextBox txtSpendNumber;

		private Label label12;

		private ButtonX btnPrint;

		public frmSpendMaterial()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, referesh, dgvPumps);
			layoutSettings.checkTableLay(this);
			events.addFocus(txtQuantity, autoComplate: false);
			events.addFocus(txtTarget, autoComplate: false);
			events.addFocus(txtCartype, autoComplate: false);
			events.addFocus(txtCarNumber, autoComplate: false);
			events.addFocus(txtDriverName, autoComplate: false);
			events.addFocus(txtPhone, autoComplate: false);
			events.addFocus(txtSpendNumber, autoComplate: false);
			events.addFocus(txtNote, autoComplate: false);
			InitializeForOpening(InitializeOpeningData);
		}

		private void InitializeOpeningData()
		{
			initalData();
		}

		private void customDataSource()
		{
			DataTable data = Requests.getData("select targetName,carType,driverName from tblAmanatSpend");
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			AutoCompleteStringCollection autoCompleteStringCollection2 = new AutoCompleteStringCollection();
			AutoCompleteStringCollection autoCompleteStringCollection3 = new AutoCompleteStringCollection();
			foreach (object row in data.Rows)
			{
				DataRow dataRow = (DataRow)row;
				if (!autoCompleteStringCollection.Contains(dataRow["targetName"].ToString().Trim()))
				{
					autoCompleteStringCollection.Add(dataRow["targetName"].ToString().Trim());
				}
				if (!autoCompleteStringCollection2.Contains(dataRow["carType"].ToString().Trim()))
				{
					autoCompleteStringCollection2.Add(dataRow["carType"].ToString().Trim());
				}
				if (!autoCompleteStringCollection3.Contains(dataRow["driverName"].ToString().Trim()))
				{
					autoCompleteStringCollection3.Add(dataRow["driverName"].ToString().Trim());
				}
			}
			txtCartype.AutoCompleteCustomSource = autoCompleteStringCollection2;
			txtDriverName.AutoCompleteCustomSource = autoCompleteStringCollection3;
			txtTarget.AutoCompleteCustomSource = autoCompleteStringCollection;
		}

		private void initalData()
		{
			cmbAccounts.DataSource = dataAcess.AccountListSource.Query("select  distinct accountID as id,accountName from tblAmanatStore,tblAccounts where \r\ntblAmanatStore.accountID = tblAccounts.id");
			cmbAccounts.DisplayMember = "accountName";
			cmbAccounts.ValueMember = "id";
			dtMaterials = ReferenceData.Read(ReferenceKind.Materials, "select * from tblMaterials");
			cmbMaterial.DataSource = dtMaterials;
			cmbMaterial.DisplayMember = "materialName";
			cmbMaterial.ValueMember = "id";
			cmbWorker.DataSource = ReferenceData.Read(ReferenceKind.Workers, "select * from tblWorkers");
			cmbWorker.DisplayMember = "workerName";
			cmbWorker.ValueMember = "id";
			dtPumps = Requests.getData("select p.id as id,p.pumpName,workerName,materialName from tblMaterials as m,tblWorkersMaterials as wm,tblWorkers as w,tblPumps as p\r\nwhere wm.pumpID=p.id and wm.workerID=w.id and p.materialID=m.id");
			cmbPump.DataSource = dtPumps;
			cmbPump.DisplayMember = "pumpName";
			cmbPump.ValueMember = "id";
			dataClass.ComboboxShowType(ref cmbShow, ref dtp_show);
			pumpsClear();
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

		private void frmSpendMaterial_Load(object sender, EventArgs e)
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
			lastSellEntryID = "0";
			perviousRead = "0";
			currentRead = "0";
			processID = "0";
			storeEntryID = "0";
			cmbPump.SelectedIndex = -1;
			cmbPump.Text = "";
			cmbMaterial.SelectedIndex = -1;
			cmbMaterial.Text = "";
			cmbWorker.SelectedIndex = -1;
			cmbWorker.Text = "";
			txtQuantity.Clear();
			txtTarget.Clear();
			txtCartype.Clear();
			txtCarNumber.Clear();
			txtDriverName.Clear();
			txtPhone.Clear();
			txtSpendNumber.Clear();
			txtNote.Clear();
			ButtonX buttonX = btnPumpDelete;
			ButtonX buttonX2 = btnPrint;
			bool flag = (btnPumpEdit.Enabled = false);
			bool enabled = (buttonX2.Enabled = flag);
			buttonX.Enabled = enabled;
			dataAcess.Presentation.NativeInputState.Focus(cmbAccounts);
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void dgvPumpsSelection()
		{
			if (dgvPumps.CurrentRow?.DataBoundItem is DataRowView)
			{
				int rowIndex = dgvPumps.CurrentCell.RowIndex;
				processID = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[0]);
				storeEntryID = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells["storeEntryID"]);
				perviousRead = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells["perviousRead"]);
				lastSellEntryID = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells["lastSellEntryID"]);
				cmbAccounts.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[1]);
				cmbPump.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[2]);
				cmbWorker.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[3]);
				cmbMaterial.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[4]);
				txtQuantity.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[5]);
				txtTarget.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[6]);
				txtCartype.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[7]);
				txtCarNumber.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[8]);
				txtDriverName.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[9]);
				txtPhone.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[10]);
				txtSpendNumber.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[11]);
				dtp.Value = getDateVaule(dgvPumps.Rows[rowIndex].Cells[12]);
				loadedTransactionDate = dtp.Value;
				txtNote.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[13]);
				ButtonX buttonX = btnPumpDelete;
				ButtonX buttonX2 = btnPrint;
				bool flag = (btnPumpEdit.Enabled = true);
				bool enabled = (buttonX2.Enabled = flag);
				buttonX.Enabled = enabled;
			}
			else
			{
				pumpsClear();
			}
		}

		private void referesh() => ShowLedger(0);

		private void ShowLedger(long storeId)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			string filter = storeId > 0 ? " AND inS.ID=" + storeId.ToString(System.Globalization.CultureInfo.InvariantCulture)
				: dtp_show.Enabled ? " AND " + ReportDateRange.Day(dtp_show.Value).Predicate("inS.thedate") : "";
			var records = Requests.getData("select inSp.id as [الرقم],ac.accountName as [حساب الامانات],PumpName as [المضخة],workerName as [العامل]\r\n,m.materialName as [المادة],abs(inS.quantity) as [الكمية]\r\n,inSp.targetName as [الجهة],carType as [نوع المركبة],carNumber as [رقم المركبة],driverName as [السائق],\r\ninSp.phone as [تلفون السائق],spendNumber as [رقم امر الصرف],convert(varchar,inS.thedate,103) as [التاريخ],\r\ninSp.notes as [ملاحظات],u.userName as [المستخدم],inS.EnterTime as [وقت الادخال],inSp.storeEntryID,inSp.perviousRead,inSp.lastSellEntryID\r\nfrom tblAmanatSpend as inSp,tblAmanatStore as inS,tblMaterials as m\r\n,tblAccounts as ac,tblUsers as u,tblPumps,tblWorkers\r\nwhere inSp.pumpID=tblPumps.id and inSp.workerID=tblWorkers.id and inSp.storeEntryID=inS.id and inS.materialID=m.id and inS.accountID=ac.id\r\nand inS.userID=u.id " + filter);
			if (records.Columns.Contains("error")) { msg.errorMsg(Convert.ToString(records.Rows[0][0])); return; }
			if (storeId > 0)
				records = dataAcess.Presentation.SavedVoucherRecords.Include(dgvPumps.DataSource as DataTable, records, "storeEntryID");
			pumpIsCleck = false;
			dgvPumps.DataSource = records;
			if (dgvPumps.Columns.Count > 2)
			{
				DataGridViewColumn dataGridViewColumn = dgvPumps.Columns["lastSellEntryID"];
				DataGridViewColumn dataGridViewColumn2 = dgvPumps.Columns["perviousRead"];
				bool flag = (dgvPumps.Columns["storeEntryID"].Visible = false);
				bool visible = (dataGridViewColumn2.Visible = flag);
				dataGridViewColumn.Visible = visible;
				dgvPumps.Columns["ملاحظات"].Width = 250;
				dgvPumps.Columns["وقت الادخال"].Width = 220;
			}
			dgvPumps.ClearSelection();
			customDataSource();
			pumpsClear();
			if (storeId > 0) dataAcess.Presentation.SavedVoucherRecords.ScrollToSaved(dgvPumps, records);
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
			if (Requests.getData("select * from tblAmanatSpend where storeEntryID=" + storeEntryID + " and lastSellEntryID<>0 ").Rows.Count > 0)
			{
				msg.infMsg("لايمكنك حذف او تعديل عملية قد تمت اضافة عمليات من بعدها");
				return false;
			}
			if (lastSellEntryID.Trim() != "0" && lastSellEntryID.Trim() != "")
			{
				msg.infMsg("لايمكنك حذف او تعديل عملية قد تمت اضافة عمليات من بعدها");
				return false;
			}
			return true;
		}

		private void btnPumpDelete_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Delete")) return;
			if (storeEntryID == "" || storeEntryID == "0")
			{
				msg.errorMsg("يجب تحديد سجل بشكل صحيح");
			}
			else if (checkLast() && AmanatPosting.ConfirmDelete(Convert.ToInt64(storeEntryID), income: false))
			{
				pumpIsCleck = false;
				if (dgvPumps.CurrentRow?.DataBoundItem is DataRowView row) row.Row.Table.Rows.Remove(row.Row);
				dgvPumps.ClearSelection();
				customDataSource();
				pumpsClear();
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
			dataAcess.Presentation.NativeInputState.Focus(txtQuantity);
		}

		private string getDgvRowValue(DataGridViewCell row)
		{
			if (row.FormattedValue != null)
			{
				return row.FormattedValue.ToString();
			}
			return "";
		}

		private void btnPumpEdit_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Edit")) return;
			SaveRecord(true);
		}

		private void SaveRecord(bool editing)
		{
			if (!chechValues(editing)) return;
			try
			{
				if (!dataAcess.TransactionDate.Confirm(this, dtp.Value, editing ? loadedTransactionDate : null)) return;
				long storeId = AmanatPosting.Save(allQuery.ToString(), editing ? Convert.ToInt64(storeEntryID) : 0, income: false);
				if (editing) msg.infMsg();
				ShowLedger(storeId);
			}
			catch (Exception ex) { msg.errorMsg(ex.Message); }
		}

		private bool checkQuantity(bool isEdit = false)
		{
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData(string.Concat("select sum(inS.quantity) as allQuantity,(select case when sum(IA.percents)<>0 then sum((tAS.quantity*(IA.percents/100))) else 0 end from tblIncomAmanat as IA,tblAmanatStore as tAS where IA.storeEntryID=tAS.id and tAS.accountID=inS.accountID and tAS.materialID=inS.materialID) as percents,sum(inS.quantity)-(select case when sum(IA.percents)<>0 then sum((tAS.quantity*(IA.percents/100))) else 0 end from tblIncomAmanat as IA,tblAmanatStore as tAS where IA.storeEntryID=tAS.id and tAS.accountID=inS.accountID and tAS.materialID=inS.materialID) as bagi\r\nfrom tblAmanatStore as inS\r\nwhere ins.accountID=", cmbAccounts.SelectedValue, " and materialID=", cmbMaterial.SelectedValue, isEdit ? (" and inS.ID<>" + storeEntryID + " ") : "", "\r\ngroup by materialID,accountID"));
			if (dataTable.Rows.Count > 0)
			{
				if (dataTypes.getDouble(dataTable.Rows[0][0].ToString()) < dataTypes.getDouble(txtQuantity.Text) && !msg.questionWarningMsg("لم يتبقى في حساب الامانات الخاص بحساب " + cmbAccounts.Text + " من مادة " + cmbMaterial.Text + " كمية كافية للصرف\n\nـــــــــــــــــ\nالكمية المتبقية : " + dataTable.Rows[0][0].ToString() + " لتر " + (dataTable.Rows[0][0].ToString().Contains("-") ? "(بالسالب)" : "") + "\n هل ترغب باضافة امر الصرف على اية حال؟؟"))
				{
					return false;
				}
			}
			else if (!msg.questionWarningMsg("لم يتبقى في حساب الامانات الخاص بحساب " + cmbAccounts.Text + " من مادة " + cmbMaterial.Text + " كمية كافية للصرف\n\nـــــــــــــــــ \n هل ترغب باضافة امر الصرف على اية حال؟؟"))
			{
				return false;
			}
			return true;
		}

		private bool chechValues(bool isEdit = false)
		{
			try
			{
				if (!events.checkComboboxEX(ref cmbAccounts, "حساب الأمانات"))
				{
					return false;
				}
				if (!events.checkComboboxEX(ref cmbPump, "المضخة"))
				{
					return false;
				}
				if (!events.checkComboboxEX(ref cmbWorker, "العامل"))
				{
					return false;
				}
				if (!events.checkTextbox(ref txtTarget, "الجهة"))
				{
					return false;
				}
				if (!events.checkComboboxEX(ref cmbMaterial, "المادة"))
				{
					return false;
				}
				if (!events.checkNumberTextbox(ref txtQuantity, "الكمية باللتر"))
				{
					return false;
				}
				if (!checkQuantity(isEdit))
				{
					return false;
				}
				allQuery.Clear();
				if (isEdit)
				{
					if (!msg.questionMsg("هل ترغب في تعديل السجل المحدد؟"))
					{
						return false;
					}
					if (storeEntryID == "" || storeEntryID == "0")
					{
						msg.errorMsg("يجب تحديد سجل لتعديله");
						return false;
					}
					if (!checkLast())
					{
						return false;
					}
					currentRead = (dataTypes.getDouble(perviousRead) + dataTypes.getDouble(txtQuantity.Text)).ToString();
					allQuery.AppendLine("begin ");
					allQuery.AppendLine(" set @storeEntryID=" + storeEntryID + ";");
					allQuery.AppendLine(string.Concat(" update tblAmanatStore set accountID=", cmbAccounts.SelectedValue, ",materialID=", cmbMaterial.SelectedValue, ",quantity=-1*convert(float,", dataTypes.getDouble(txtQuantity.Text), "),thedate=", dataTypes.dataBaseDateFormat(dtp.Value), ",userID=", clsSettings.userID, " where id=@storeEntryID;"));
					allQuery.AppendLine(string.Concat(" update tblAmanatSpend set pumpID=", cmbPump.SelectedValue, ",perviousRead=convert(float,", dataTypes.getDouble(perviousRead), "),currentRead=convert(float,", dataTypes.getDouble(currentRead), "),workerID=", cmbWorker.SelectedValue, ",targetName='", txtTarget.Text.Trim().Replace("'", "''"), "',carType='", txtCartype.Text.Trim().Replace("'", "''"), "',carNumber='", txtCarNumber.Text.Trim().Replace("'", "''"), "',driverName='", txtDriverName.Text.Trim().Replace("'", "''"), "',phone='", txtPhone.Text.Trim().Replace("'", "''"), "',spendNumber='", txtSpendNumber.Text.Trim().Replace("'", "''"), "',notes='", txtNote.Text.Trim().Replace("'", "''"), "',lastSellEntryID=", lastSellEntryID, " where storeEntryID=@storeEntryID;"));
					allQuery.AppendLine(" end ");
					return true;
				}
				DataTable data = Requests.getData("select currentRead from tblPumps where id=" + cmbPump.SelectedValue);
				if (data.Rows.Count > 0)
				{
					perviousRead = data.Rows[0][0].ToString();
					currentRead = (dataTypes.getDouble(perviousRead) + dataTypes.getDouble(txtQuantity.Text)).ToString();
				}
				lastSellEntryID = "0";
				allQuery.AppendLine("begin ");
				allQuery.AppendLine(string.Concat(" insert into tblAmanatStore (materialID,quantity,accountID,thedate,userID,EnterTime) values(", cmbMaterial.SelectedValue, ",-1*convert(float,", dataTypes.getDouble(txtQuantity.Text), "),", cmbAccounts.SelectedValue, ",", dataTypes.dataBaseDateFormat(dtp.Value), ",", clsSettings.userID, ",'", BusinessDate.SqlTimestamp(DateTime.Now), "');"));
				allQuery.AppendLine(" set @storeEntryID=scope_identity(); ");
				allQuery.AppendLine(string.Concat(" insert into tblAmanatSpend (storeEntryID,pumpID,perviousRead,currentRead,workerID,targetName,carType,carNumber,driverName,phone,spendNumber,notes,lastSellEntryID) values(@storeEntryID,", cmbPump.SelectedValue, ",convert(float,", dataTypes.getDouble(perviousRead), "),convert(float,", dataTypes.getDouble(currentRead), "),", cmbWorker.SelectedValue, ",'", txtTarget.Text.Trim().Replace("'", "''"), "','", txtCartype.Text.Trim().Replace("'", "''"), "','", txtCarNumber.Text.Trim().Replace("'", "''"), "','", txtDriverName.Text.Trim().Replace("'", "''"), "','", txtPhone.Text.Trim().Replace("'", "''"), "','", txtSpendNumber.Text.Trim().Replace("'", "''"), "','", txtNote.Text.Trim().Replace("'", "''"), "',", lastSellEntryID, ");"));
				allQuery.AppendLine(" end ");
				return true;
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
				return false;
			}
		}

		private void btnAddPump_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Add")) return;
			SaveRecord(false);
		}

		private void frmSpendMaterial_Shown(object sender, EventArgs e)
		{
		}

		private void cmbPump_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbPump.SelectedIndex >= 0)
			{
				cmbWorker.Text = dtPumps.Rows[cmbPump.SelectedIndex]["workerName"].ToString();
				cmbMaterial.Text = dtPumps.Rows[cmbPump.SelectedIndex]["materialName"].ToString();
			}
		}

		private void cmbMored_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmbMaterial_SelectedIndexChanged(object sender, EventArgs e)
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frmSpendMaterial));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgvPumps = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.btnPumpDelete = new DevComponents.DotNetBar.ButtonX();
			this.btnPumpEdit = new DevComponents.DotNetBar.ButtonX();
			this.btnAddPump = new DevComponents.DotNetBar.ButtonX();
			this.label6 = new System.Windows.Forms.Label();
			this.txtNote = new System.Windows.Forms.TextBox();
			this.btnPumpRef = new DevComponents.DotNetBar.ButtonX();
			this.label3 = new System.Windows.Forms.Label();
			this.txtTarget = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.cmbAccounts = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label7 = new System.Windows.Forms.Label();
			this.lblAccount = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.txtQuantity = new System.Windows.Forms.TextBox();
			this.cmbWorker = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label2 = new System.Windows.Forms.Label();
			this.cmbMaterial = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbPump = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dtp_show = new System.Windows.Forms.DateTimePicker();
			this.cmbShow = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txtDriverName = new System.Windows.Forms.TextBox();
			this.txtCartype = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.dtp = new System.Windows.Forms.DateTimePicker();
			this.txtCarNumber = new System.Windows.Forms.TextBox();
			this.txtPhone = new System.Windows.Forms.TextBox();
			this.txtSpendNumber = new System.Windows.Forms.TextBox();
			this.label12 = new System.Windows.Forms.Label();
			this.buttonX4 = new DevComponents.DotNetBar.ButtonX();
			this.btnPrint = new DevComponents.DotNetBar.ButtonX();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).BeginInit();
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
			this.tableLayoutPanel1.Controls.Add(this.dgvPumps, 0, 8);
			this.tableLayoutPanel1.Controls.Add(this.panelEx2, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpDelete, 2, 7);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpEdit, 3, 7);
			this.tableLayoutPanel1.Controls.Add(this.btnAddPump, 1, 7);
			this.tableLayoutPanel1.Controls.Add(this.label6, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtNote, 2, 6);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpRef, 4, 7);
			this.tableLayoutPanel1.Controls.Add(this.label3, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtTarget, 2, 4);
			this.tableLayoutPanel1.Controls.Add(this.label1, 1, 6);
			this.tableLayoutPanel1.Controls.Add(this.cmbAccounts, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.label7, 4, 4);
			this.tableLayoutPanel1.Controls.Add(this.lblAccount, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.label5, 4, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtQuantity, 5, 3);
			this.tableLayoutPanel1.Controls.Add(this.cmbWorker, 7, 1);
			this.tableLayoutPanel1.Controls.Add(this.label2, 4, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbMaterial, 2, 3);
			this.tableLayoutPanel1.Controls.Add(this.cmbPump, 5, 1);
			this.tableLayoutPanel1.Controls.Add(this.dtp_show, 7, 6);
			this.tableLayoutPanel1.Controls.Add(this.cmbShow, 5, 6);
			this.tableLayoutPanel1.Controls.Add(this.txtDriverName, 2, 5);
			this.tableLayoutPanel1.Controls.Add(this.txtCartype, 5, 4);
			this.tableLayoutPanel1.Controls.Add(this.label4, 6, 1);
			this.tableLayoutPanel1.Controls.Add(this.label8, 6, 3);
			this.tableLayoutPanel1.Controls.Add(this.label9, 6, 4);
			this.tableLayoutPanel1.Controls.Add(this.label10, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.label11, 4, 5);
			this.tableLayoutPanel1.Controls.Add(this.dtp, 7, 3);
			this.tableLayoutPanel1.Controls.Add(this.txtCarNumber, 7, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtPhone, 5, 5);
			this.tableLayoutPanel1.Controls.Add(this.txtSpendNumber, 7, 5);
			this.tableLayoutPanel1.Controls.Add(this.label12, 6, 5);
			this.tableLayoutPanel1.Controls.Add(this.buttonX4, 7, 7);
			this.tableLayoutPanel1.Controls.Add(this.btnPrint, 5, 7);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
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
			this.dgvPumps.Location = new System.Drawing.Point(3, 193);
			this.dgvPumps.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvPumps.Name = "dgvPumps";
			this.dgvPumps.Size = new System.Drawing.Size(1168, 539);
			this.dgvPumps.TabIndex = 15;
			this.dgvPumps.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvPumps_CellClick);
			this.dgvPumps.SelectionChanged += new System.EventHandler(dgvPumps_SelectionChanged);
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx2, 7);
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx2.Location = new System.Drawing.Point(172, 0);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(830, 31);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 90;
			this.panelEx2.TabIndex = 1031;
			this.panelEx2.Text = "شاشة صرف كمية من الامانات";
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
			this.btnPumpDelete.Location = new System.Drawing.Point(799, 157);
			this.btnPumpDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpDelete.Name = "btnPumpDelete";
			this.btnPumpDelete.Size = new System.Drawing.Size(108, 33);
			this.btnPumpDelete.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpDelete.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpDelete.TabIndex = 14;
			this.btnPumpDelete.Text = "حذف";
			this.btnPumpDelete.Click += new System.EventHandler(btnPumpDelete_Click);
			this.btnPumpEdit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpEdit.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpEdit.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpEdit.Enabled = false;
			this.btnPumpEdit.Image = (System.Drawing.Image)resources.GetObject("btnPumpEdit.Image");
			this.btnPumpEdit.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpEdit.ImageTextSpacing = 5;
			this.btnPumpEdit.Location = new System.Drawing.Point(666, 157);
			this.btnPumpEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpEdit.Name = "btnPumpEdit";
			this.btnPumpEdit.Size = new System.Drawing.Size(131, 33);
			this.btnPumpEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpEdit.TabIndex = 15;
			this.btnPumpEdit.Text = "تعديل";
			this.btnPumpEdit.Click += new System.EventHandler(btnPumpEdit_Click);
			this.btnAddPump.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnAddPump.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnAddPump.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnAddPump.Image = (System.Drawing.Image)resources.GetObject("btnAddPump.Image");
			this.btnAddPump.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnAddPump.ImageTextSpacing = 5;
			this.btnAddPump.Location = new System.Drawing.Point(909, 157);
			this.btnAddPump.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnAddPump.Name = "btnAddPump";
			this.btnAddPump.Size = new System.Drawing.Size(92, 33);
			this.btnAddPump.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnAddPump.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnAddPump.TabIndex = 13;
			this.btnAddPump.Text = "اضافة";
			this.btnAddPump.Click += new System.EventHandler(btnAddPump_Click);
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new System.Drawing.Point(911, 81);
			this.label6.Name = "label6";
			this.label6.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
			this.label6.Size = new System.Drawing.Size(88, 24);
			this.label6.TabIndex = 17;
			this.label6.Text = "الجهة";
			this.label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.tableLayoutPanel1.SetColumnSpan(this.txtNote, 2);
			this.txtNote.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtNote.Location = new System.Drawing.Point(665, 130);
			this.txtNote.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txtNote.Name = "txtNote";
			this.txtNote.Size = new System.Drawing.Size(243, 23);
			this.txtNote.TabIndex = 12;
			this.btnPumpRef.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpRef.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpRef.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpRef.Image = (System.Drawing.Image)resources.GetObject("btnPumpRef.Image");
			this.btnPumpRef.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpRef.ImageTextSpacing = 5;
			this.btnPumpRef.Location = new System.Drawing.Point(537, 157);
			this.btnPumpRef.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpRef.Name = "btnPumpRef";
			this.btnPumpRef.Size = new System.Drawing.Size(127, 33);
			this.btnPumpRef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpRef.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpRef.TabIndex = 16;
			this.btnPumpRef.Text = "تحديث";
			this.btnPumpRef.Click += new System.EventHandler(btnPumpRef_Click);
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new System.Drawing.Point(911, 56);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(88, 25);
			this.label3.TabIndex = 17;
			this.label3.Text = "المادة";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtTarget.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.txtTarget.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
			this.tableLayoutPanel1.SetColumnSpan(this.txtTarget, 2);
			this.txtTarget.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtTarget.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtTarget.Location = new System.Drawing.Point(665, 82);
			this.txtTarget.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txtTarget.Name = "txtTarget";
			this.txtTarget.Size = new System.Drawing.Size(243, 23);
			this.txtTarget.TabIndex = 6;
			this.txtTarget.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new System.Drawing.Point(911, 129);
			this.label1.Name = "label1";
			this.label1.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
			this.label1.Size = new System.Drawing.Size(88, 25);
			this.label1.TabIndex = 17;
			this.label1.Text = "ملاحظات";
			this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.cmbAccounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbAccounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbAccounts, 2);
			this.cmbAccounts.DisplayMember = "Text";
			this.cmbAccounts.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbAccounts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbAccounts.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbAccounts.FocusHighlightEnabled = true;
			this.cmbAccounts.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbAccounts.FormattingEnabled = true;
			this.cmbAccounts.ItemHeight = 18;
			this.cmbAccounts.Location = new System.Drawing.Point(665, 32);
			this.cmbAccounts.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.cmbAccounts.Name = "cmbAccounts";
			this.cmbAccounts.Size = new System.Drawing.Size(243, 24);
			this.cmbAccounts.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbAccounts.TabIndex = 0;
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new System.Drawing.Point(539, 81);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(123, 24);
			this.label7.TabIndex = 17;
			this.label7.Text = "نوع المركبة";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.lblAccount.AutoSize = true;
			this.lblAccount.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblAccount.Location = new System.Drawing.Point(911, 31);
			this.lblAccount.Name = "lblAccount";
			this.lblAccount.Size = new System.Drawing.Size(88, 25);
			this.lblAccount.TabIndex = 17;
			this.lblAccount.Text = "حساب الامانات";
			this.lblAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new System.Drawing.Point(539, 56);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(123, 25);
			this.label5.TabIndex = 17;
			this.label5.Text = "الكمية باللتر";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.txtQuantity.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtQuantity.Location = new System.Drawing.Point(405, 57);
			this.txtQuantity.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txtQuantity.Name = "txtQuantity";
			this.txtQuantity.Size = new System.Drawing.Size(131, 23);
			this.txtQuantity.TabIndex = 4;
			this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.cmbWorker.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbWorker.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbWorker.DisplayMember = "Text";
			this.cmbWorker.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbWorker.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbWorker.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbWorker.FocusHighlightEnabled = true;
			this.cmbWorker.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbWorker.FormattingEnabled = true;
			this.cmbWorker.ItemHeight = 18;
			this.cmbWorker.Location = new System.Drawing.Point(172, 32);
			this.cmbWorker.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.cmbWorker.Name = "cmbWorker";
			this.cmbWorker.Size = new System.Drawing.Size(148, 24);
			this.cmbWorker.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbWorker.TabIndex = 2;
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new System.Drawing.Point(539, 31);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(123, 25);
			this.label2.TabIndex = 17;
			this.label2.Text = "المضخة";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbMaterial.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbMaterial.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbMaterial, 2);
			this.cmbMaterial.DisplayMember = "Text";
			this.cmbMaterial.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbMaterial.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbMaterial.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbMaterial.FocusHighlightEnabled = true;
			this.cmbMaterial.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbMaterial.FormattingEnabled = true;
			this.cmbMaterial.ItemHeight = 18;
			this.cmbMaterial.Location = new System.Drawing.Point(665, 57);
			this.cmbMaterial.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.cmbMaterial.Name = "cmbMaterial";
			this.cmbMaterial.Size = new System.Drawing.Size(243, 24);
			this.cmbMaterial.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMaterial.TabIndex = 3;
			this.cmbMaterial.SelectedValueChanged += new System.EventHandler(cmbMaterial_SelectedValueChanged);
			this.cmbPump.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbPump.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbPump.DisplayMember = "Text";
			this.cmbPump.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbPump.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbPump.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbPump.FocusHighlightEnabled = true;
			this.cmbPump.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbPump.FormattingEnabled = true;
			this.cmbPump.ItemHeight = 18;
			this.cmbPump.Location = new System.Drawing.Point(405, 32);
			this.cmbPump.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.cmbPump.Name = "cmbPump";
			this.cmbPump.Size = new System.Drawing.Size(131, 24);
			this.cmbPump.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbPump.TabIndex = 1;
			this.cmbPump.SelectedIndexChanged += new System.EventHandler(cmbPump_SelectedIndexChanged);
			this.dtp_show.CustomFormat = "dd/MM/yyyy";
			this.dtp_show.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp_show.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp_show.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp_show.Location = new System.Drawing.Point(172, 130);
			this.dtp_show.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.dtp_show.Name = "dtp_show";
			this.dtp_show.RightToLeftLayout = true;
			this.dtp_show.Size = new System.Drawing.Size(148, 23);
			this.dtp_show.TabIndex = 19;
			this.dtp_show.TabStop = false;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbShow, 2);
			this.cmbShow.DisplayMember = "Text";
			this.cmbShow.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbShow.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShow.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbShow.FormattingEnabled = true;
			this.cmbShow.ItemHeight = 18;
			this.cmbShow.Location = new System.Drawing.Point(320, 130);
			this.cmbShow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.cmbShow.Name = "cmbShow";
			this.cmbShow.Size = new System.Drawing.Size(216, 24);
			this.cmbShow.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShow.TabIndex = 18;
			this.cmbShow.TabStop = false;
			this.cmbShow.ValueMember = "عرض حساب تاريخ";
			this.txtDriverName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.txtDriverName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
			this.tableLayoutPanel1.SetColumnSpan(this.txtDriverName, 2);
			this.txtDriverName.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtDriverName.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtDriverName.Location = new System.Drawing.Point(665, 106);
			this.txtDriverName.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txtDriverName.Name = "txtDriverName";
			this.txtDriverName.Size = new System.Drawing.Size(243, 23);
			this.txtDriverName.TabIndex = 9;
			this.txtDriverName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtCartype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.txtCartype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
			this.txtCartype.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtCartype.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtCartype.Location = new System.Drawing.Point(405, 82);
			this.txtCartype.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txtCartype.Name = "txtCartype";
			this.txtCartype.Size = new System.Drawing.Size(131, 23);
			this.txtCartype.TabIndex = 7;
			this.txtCartype.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label4.AutoSize = true;
			this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new System.Drawing.Point(323, 31);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(79, 25);
			this.label4.TabIndex = 17;
			this.label4.Text = "العامل";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label8.AutoSize = true;
			this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new System.Drawing.Point(323, 56);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(79, 25);
			this.label8.TabIndex = 17;
			this.label8.Text = "التاريخ";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label9.AutoSize = true;
			this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label9.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new System.Drawing.Point(323, 81);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(79, 24);
			this.label9.TabIndex = 17;
			this.label9.Text = "رقم اللوحة";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label10.AutoSize = true;
			this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label10.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new System.Drawing.Point(911, 105);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(88, 24);
			this.label10.TabIndex = 17;
			this.label10.Text = "اسم السائق";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label11.AutoSize = true;
			this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label11.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new System.Drawing.Point(539, 105);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(123, 24);
			this.label11.TabIndex = 17;
			this.label11.Text = "رقم التلفون";
			this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.dtp.CustomFormat = "dd/MM/yyyy";
			this.dtp.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp.Location = new System.Drawing.Point(172, 57);
			this.dtp.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.dtp.Name = "dtp";
			this.dtp.RightToLeftLayout = true;
			this.dtp.Size = new System.Drawing.Size(148, 23);
			this.dtp.TabIndex = 5;
			this.txtCarNumber.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtCarNumber.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtCarNumber.Location = new System.Drawing.Point(172, 82);
			this.txtCarNumber.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txtCarNumber.Name = "txtCarNumber";
			this.txtCarNumber.Size = new System.Drawing.Size(148, 23);
			this.txtCarNumber.TabIndex = 8;
			this.txtCarNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtPhone.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhone.Location = new System.Drawing.Point(405, 106);
			this.txtPhone.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txtPhone.Name = "txtPhone";
			this.txtPhone.Size = new System.Drawing.Size(131, 23);
			this.txtPhone.TabIndex = 10;
			this.txtPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSpendNumber.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtSpendNumber.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtSpendNumber.Location = new System.Drawing.Point(172, 106);
			this.txtSpendNumber.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
			this.txtSpendNumber.Name = "txtSpendNumber";
			this.txtSpendNumber.Size = new System.Drawing.Size(148, 23);
			this.txtSpendNumber.TabIndex = 11;
			this.txtSpendNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new System.Drawing.Point(323, 105);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(79, 24);
			this.label12.TabIndex = 17;
			this.label12.Text = "رقم امر الصرف";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.buttonX4.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX4.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX4.Image = (System.Drawing.Image)resources.GetObject("buttonX4.Image");
			this.buttonX4.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX4.ImageTextSpacing = 5;
			this.buttonX4.Location = new System.Drawing.Point(174, 157);
			this.buttonX4.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.buttonX4.Name = "buttonX4";
			this.buttonX4.Size = new System.Drawing.Size(145, 33);
			this.buttonX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX4.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX4.TabIndex = 18;
			this.buttonX4.Text = "خــــروج";
			this.buttonX4.Click += new System.EventHandler(buttonX4_Click_1);
			this.btnPrint.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPrint.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel1.SetColumnSpan(this.btnPrint, 2);
			this.btnPrint.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPrint.Enabled = false;
			this.btnPrint.Image = Station_System.Properties.Resources.printer;
			this.btnPrint.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPrint.ImageTextSpacing = 5;
			this.btnPrint.Location = new System.Drawing.Point(322, 157);
			this.btnPrint.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.btnPrint.Name = "btnPrint";
			this.btnPrint.Size = new System.Drawing.Size(213, 33);
			this.btnPrint.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPrint.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPrint.TabIndex = 17;
			this.btnPrint.Text = "طباعة السند";
			base.AcceptButton = this.btnAddPump;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1174, 735);
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmSpendMaterial";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "شاشة صرف كمية من الامانات";
			base.Shown += new System.EventHandler(frmSpendMaterial_Shown);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).EndInit();
			base.ResumeLayout(false);
		}
	}
}
