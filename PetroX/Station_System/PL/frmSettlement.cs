using System;
using System.Collections.Generic;
using System.Globalization;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.PL.stationSystem;
using dataAcess;
using dataAcess.queries;

namespace Station_System.PL
{
	public class frmSettlement : dataAcess.BaseForm
	{
		private System.DateTime? loadedTransactionDate;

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

		private double systemQuantity;

		private double currentQuantity;

		private double deffQuantity;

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

		private TextBox txtSystemQuantity;

		private TextBox txtNote;

		private ButtonX btnPumpRef;

		private Label label7;

		private ComboBoxEx cmbMaterial;

		private TextBox txtQuantity;

		private TextBox txtDeffQuantity;

		private Label label1;

		private Label label3;

		private Label label12;

		private Label lblAccount;

		private ComboBoxEx cmbPaidAccount;

		private ComboBoxEx cmbShow;

		private DateTimePicker dtp_show;

		private DateTimePicker dtp;

		public frmSettlement()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.Configure(this, referesh, dgvPumps);
			layoutSettings.checkTableLay(this);
			events.addFocus(cmbMaterial);
			events.addFocus(txtSystemQuantity, autoComplate: false);
			events.addFocus(cmbPaidAccount);
			events.addFocus(txtQuantity, autoComplate: false);
			events.addFocus(txtDeffQuantity, autoComplate: false);
			events.addFocus(cmbPaidAccount);
			events.addFocus(txtNote, autoComplate: false);
			InitializeForOpening(InitializeOpeningData);
		}

		private void InitializeOpeningData()
		{
			initalData();
		}

		private void getMaterials()
		{
			dtMaterials = Requests.getData("select m.*,mDetails.* from tblMaterials as m,(select case when count(*)>0 then sum(quitity) else 0 end as quitity,materialID,case when count(*)>0 and sum(quitity)<>0 then sum(quitity*price)/sum(quitity) else (select mp.lastPrice from tblMaterialsPrices as mp where mp.materialID=ed.materialID) end as lastPrice from tblStation_EntriesDetails as ed group by materialID) as mDetails where mDetails.materialID=m.id");
			cmbMaterial.DataSource = dtMaterials;
			cmbMaterial.DisplayMember = "materialName";
			cmbMaterial.ValueMember = "id";
		}

		private void initalData()
		{
			dataClass.ComboboxAccounts(ref cmbPaidAccount, "accountNumber like '3%' or accountNumber like '4%' or accountName like '%عجز%' or accountName like '%تبخر%'");
			DataRow[] array = ReferenceData.Accounts("accounttype='فرعي'").Select("accountName like '%عجز%' or accountName like '%تبخر%'");
			if (array.Length != 0)
			{
				cmbPaidAccount.Text = array.CopyToDataTable().Rows[0]["accountName"].ToString();
			}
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

		private void frmSettlement_Load(object sender, EventArgs e)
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
			txtSystemQuantity.Text = "0";
			txtQuantity.Text = "";
			txtDeffQuantity.Text = "0";
			txtNote.Clear();
			btnAddPump.Enabled = true;
			ButtonX buttonX = btnPumpDelete;
			bool enabled = (btnPumpEdit.Enabled = false);
			buttonX.Enabled = enabled;
			dataAcess.Presentation.NativeInputState.Focus(cmbMaterial);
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
				cmbMaterial.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[1]);
				txtSystemQuantity.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[2]);
				txtQuantity.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[3]);
				txtDeffQuantity.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells["deffQuantity"]);
				cmbPaidAccount.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[7]);
				dtp.Value = getDateVaule(dgvPumps.Rows[rowIndex].Cells[8]);
				loadedTransactionDate = dtp.Value;
				txtNote.Text = getDgvRowValue(dgvPumps.Rows[rowIndex].Cells[9]);
				btnAddPump.Enabled = false;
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
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			dgvPumps.DataSource = Requests.getData("select sett.id as [رقم],materialName as [المادة],CONVERT(varchar(64), (CAST(sysQuantity AS decimal(38,18)))) as [الكمية في النظام],CONVERT(varchar(64), (CAST(currentQuantity AS decimal(38,18)))) as[الكمية في الخزان],CONVERT(varchar(64), (CAST(abs(deffQuantity) AS decimal(38,18)))) as[فارق الكمية],'لتر' as[الوحدة],case when deffQuantity<0 then 'عجز' else case when deffQuantity>0 then 'زيادة' else 'مستاوي' end end as [الحالة],accountName as [حساب الفارق],convert(varchar,ed.thedate,103) as[التاريخ],ed.notes as [ملاحظات],userName as[المستخدم],ed.enterTime as [وقت الادخال],sett.EntryID,sett.deffQuantity\r\nfrom tblSettlement as sett,tblEntries as ed,tblusers as u,tblAccounts,tblMaterials\r\nwhere sett.deffAccountID=tblAccounts.id and ed.userID=u.id and sett.materialID=tblMaterials.id and sett.entryID=ed.id " + (dtp_show.Enabled ? (" and " + ReportDateRange.Day(dtp_show.Value).Predicate("ed.thedate")) : ""));
			if (dgvPumps.Columns.Count > 2)
			{
				DataGridViewColumn dataGridViewColumn = dgvPumps.Columns["EntryID"];
				bool visible = (dgvPumps.Columns["deffQuantity"].Visible = false);
				dataGridViewColumn.Visible = visible;
				dgvPumps.Columns["ملاحظات"].Width = 250;
				dgvPumps.Columns["وقت الادخال"].Width = 220;
			}
			pumpsClear();
			getColors();
		}

		private void getColors()
		{
			for (int i = 0; i < dgvPumps.Rows.Count - 1; i++)
			{
				if (dgvPumps.Rows[i].Cells[4].FormattedValue != null)
				{
					DataGridViewCellStyle style = dgvPumps.Rows[i].Cells[4].Style;
					Color backColor = (dgvPumps.Rows[i].Cells[6].Style.BackColor = (dgvPumps.Rows[i].Cells["deffQuantity"].FormattedValue.ToString().Contains("-") ? Color.Red : ((dgvPumps.Rows[i].Cells["deffQuantity"].FormattedValue.ToString().Trim() != "0") ? Color.LightSeaGreen : Color.White)));
					style.BackColor = backColor;
				}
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
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			referesh();
		}

		private bool checkLast()
		{
			if (Requests.getData("select * from tblSettlement where EntryID>" + EntryID).Rows.Count > 0 || Requests.getData("select * from tblStation_EntriesDetails where EntryID>" + EntryID).Rows.Count > 0)
			{
				msg.infMsg("لايمكنك حذف او تعديل عملية تسوية قد تمت اضافة عمليات تسوية اخرى من بعدها");
				return false;
			}
			return true;
		}

		private void btnPumpDelete_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Delete")) return;
			if (EntryID == "" || EntryID == "0")
			{
				msg.errorMsg("يجب تحديد سجل بشكل صحيح");
			}
			else if (checkLast() && msg.questionMsg("هل ترغب في إلغاء السجل المحدد وتوزيع الخزانات؟") && IncomingInvoiceUi.Delete("delete from tblEntries where id=" + EntryID, long.Parse(EntryID, CultureInfo.InvariantCulture), "تسوية المخزون"))
			{
				referesh();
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
				txtSystemQuantity.Text = dtMaterials.Rows[cmbMaterial.SelectedIndex]["quitity"].ToString();
				btnAddPump.Enabled = true;
			}
			else
			{
				txtSystemQuantity.Text = "0";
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
			if (!dataAcess.BranchPermissions.Check(this, "Edit")) return;
			if (chechValues(isEdit: true))
			{
				if (SaveWithTankDistribution(true)) referesh();

			}
		}

		private bool chechValues(bool isEdit = false)
		{
			ceilingPlan.Clear();
			if (!events.checkComboboxEX(ref cmbMaterial, "المادة"))
			{
				return false;
			}
			if (!events.checkNumberTextbox(ref txtQuantity, "الكمية في الخزانات"))
			{
				return false;
			}
			if (!events.checkComboboxEX(ref cmbPaidAccount, "حساب الفارق"))
			{
				return false;
			}
			allQuery.Clear();
			if (!isEdit)
			{
				allQuery.AppendLine(insertQuery.q1_declareAll());
				allQuery.AppendLine(insertQuery.q2_insertEntries("تسوية المخزون", dtp.Value.Date, txtNote.Text));
				allQuery.AppendLine(insertQuery.q3_insertDoc("tblSettlement", string.Concat("insert into tblSettlement (EntryID,materialID,sysQuantity,currentQuantity,deffQuantity,deffAccountID) values(@EntryID,", cmbMaterial.SelectedValue, ",convert(float,", dataTypes.getDouble(txtSystemQuantity.Text), "),convert(float,", dataTypes.getDouble(txtQuantity.Text), "),convert(float,", dataTypes.getDouble(txtDeffQuantity.Text), "),", cmbPaidAccount.SelectedValue, ");")));
				allQuery.AppendLine(insertQuery.q4_updateEntries());
				if (txtDeffQuantity.Text.Trim() != "" && txtDeffQuantity.Text.Trim() != "0")
				{
					allQuery.AppendLine(insertQuery.q6_insertOther(string.Concat("insert into tblStation_EntriesDetails (materialID,storageID,quitity,price,EntryID) values(", cmbMaterial.SelectedValue, ",", dtMaterials.Rows[cmbMaterial.SelectedIndex]["storageID"].ToString(), ",convert(float,", dataTypes.getDouble(txtDeffQuantity.Text), "),convert(float,", dataTypes.getDouble(dtMaterials.Rows[cmbMaterial.SelectedIndex]["lastPrice"].ToString()), "),@EntryID);")));
					getEntriesAmounts();
				}
				allQuery.AppendLine(insertQuery.q7_end());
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
			allQuery.AppendLine(updateQuery.q1_declareAll(EntryID));
			allQuery.AppendLine(updateQuery.q2_updateEntries(dtp.Value.Date, txtNote.Text));
			allQuery.AppendLine(updateQuery.q3_updateDoc(string.Concat("update tblSettlement set materialID=", cmbMaterial.SelectedValue, ",sysQuantity=convert(float,", dataTypes.getDouble(txtSystemQuantity.Text), "),currentQuantity=convert(float,", dataTypes.getDouble(txtQuantity.Text), "),deffQuantity=convert(float,", dataTypes.getDouble(txtDeffQuantity.Text), "),deffAccountID=", cmbPaidAccount.SelectedValue)));
			if (txtDeffQuantity.Text.Trim() != "" && txtDeffQuantity.Text.Trim() != "0")
			{
				allQuery.AppendLine(updateQuery.q4_updateOther("if not exists(select * from tblEntriesDetails where parentID=@EntryID) begin "));
				getEntriesAmounts();
				allQuery.AppendLine(string.Concat(" insert into tblStation_EntriesDetails (materialID,storageID,quitity,price,EntryID) values(", cmbMaterial.SelectedValue, ",", dtMaterials.Rows[cmbMaterial.SelectedIndex]["storageID"].ToString(), ",convert(float,", dataTypes.getDouble(txtDeffQuantity.Text), "),convert(float,", dataTypes.getDouble(dtMaterials.Rows[cmbMaterial.SelectedIndex]["lastPrice"].ToString()), "),@EntryID);"));
				allQuery.AppendLine(" end");
				allQuery.AppendLine(" else begin");
				getUpdateEntriesAmounts();
				allQuery.AppendLine(string.Concat("update tblStation_EntriesDetails set materialID=", cmbMaterial.SelectedValue, ",storageID=", dtMaterials.Rows[cmbMaterial.SelectedIndex]["storageID"].ToString(), ",quitity=convert(float,", dataTypes.getDouble(txtDeffQuantity.Text), "),price=convert(float,", dataTypes.getDouble(dtMaterials.Rows[cmbMaterial.SelectedIndex]["lastPrice"].ToString()), ") where EntryID=@EntryID;"));
				allQuery.AppendLine(" end");
			}
			else
			{
				allQuery.AppendLine(updateQuery.q4_updateOther("delete from tblEntriesDetails where parentID=@EntryID; delete from tblStation_EntriesDetails where EntryID=@EntryID;"));
			}
			allQuery.AppendLine(updateQuery.q6_end());
			return true;
		}

		private void txtSystemQuantity_TextChanged(object sender, EventArgs e)
		{
			calcAmount();
		}

		private readonly System.Text.StringBuilder ceilingPlan = new System.Text.StringBuilder();

		private void getEntriesAmounts()
		{
			if (dataTypes.getDouble(txtDeffQuantity.Text) < 0.0)
			{
				allQuery.AppendLine(insertQuery.q5_insertMadeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeffQuantity.Text) * dataTypes.getDouble(dtMaterials.Rows[cmbMaterial.SelectedIndex]["lastPrice"].ToString())).ToString(), "1", "1", cmbPaidAccount.SelectedValue.ToString(), "مقابل تسوية المخزون في مادة ال" + cmbMaterial.Text + " كمية النظام " + txtSystemQuantity.Text + " والكمية في الخزان " + txtQuantity.Text + " اي ان الفارق " + txtDeffQuantity.Text + " لتر  " + txtNote.Text, ceilingPlan));
				allQuery.AppendLine(insertQuery.q5_insertDaeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeffQuantity.Text) * dataTypes.getDouble(dtMaterials.Rows[cmbMaterial.SelectedIndex]["lastPrice"].ToString())).ToString(), "1", "1", dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber"), "مقابل تسوية المخزون في مادة ال" + cmbMaterial.Text + " كمية النظام " + txtSystemQuantity.Text + " والكمية في الخزان " + txtQuantity.Text + " اي ان الفارق " + txtDeffQuantity.Text + " لتر  " + txtNote.Text, ceilingPlan));
			}
			else
			{
				allQuery.AppendLine(insertQuery.q5_insertDaeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeffQuantity.Text) * dataTypes.getDouble(dtMaterials.Rows[cmbMaterial.SelectedIndex]["lastPrice"].ToString())).ToString(), "1", "1", cmbPaidAccount.SelectedValue.ToString(), "مقابل تسوية المخزون في مادة ال" + cmbMaterial.Text + " كمية النظام " + txtSystemQuantity.Text + " والكمية في الخزان " + txtQuantity.Text + " اي ان الفارق " + txtDeffQuantity.Text + " لتر  " + txtNote.Text, ceilingPlan));
				allQuery.AppendLine(insertQuery.q5_insertMadeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeffQuantity.Text) * dataTypes.getDouble(dtMaterials.Rows[cmbMaterial.SelectedIndex]["lastPrice"].ToString())).ToString(), "1", "1", dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber"), "مقابل تسوية المخزون في مادة ال" + cmbMaterial.Text + " كمية النظام " + txtSystemQuantity.Text + " والكمية في الخزان " + txtQuantity.Text + " اي ان الفارق " + txtDeffQuantity.Text + " لتر  " + txtNote.Text, ceilingPlan));
			}
		}

		private void getUpdateEntriesAmounts()
		{
			if (dataTypes.getDouble(txtDeffQuantity.Text) < 0.0)
			{
				allQuery.AppendLine(updateQuery.q5_updateMadeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeffQuantity.Text) * dataTypes.getDouble(dtMaterials.Rows[cmbMaterial.SelectedIndex]["lastPrice"].ToString())).ToString(), "1", "1", cmbPaidAccount.SelectedValue.ToString(), "مقابل تسوية المخزون في مادة ال" + cmbMaterial.Text + " كمية النظام " + txtSystemQuantity.Text + " والكمية في الخزان " + txtQuantity.Text + " اي ان الفارق " + txtDeffQuantity.Text + " لتر  " + txtNote.Text));
				allQuery.AppendLine(updateQuery.q5_updateDaeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeffQuantity.Text) * dataTypes.getDouble(dtMaterials.Rows[cmbMaterial.SelectedIndex]["lastPrice"].ToString())).ToString(), "1", "1", dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber"), "مقابل تسوية المخزون في مادة ال" + cmbMaterial.Text + " كمية النظام " + txtSystemQuantity.Text + " والكمية في الخزان " + txtQuantity.Text + " اي ان الفارق " + txtDeffQuantity.Text + " لتر  " + txtNote.Text));
			}
			else
			{
				allQuery.AppendLine(updateQuery.q5_updateDaeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeffQuantity.Text) * dataTypes.getDouble(dtMaterials.Rows[cmbMaterial.SelectedIndex]["lastPrice"].ToString())).ToString(), "1", "1", cmbPaidAccount.SelectedValue.ToString(), "مقابل تسوية المخزون في مادة ال" + cmbMaterial.Text + " كمية النظام " + txtSystemQuantity.Text + " والكمية في الخزان " + txtQuantity.Text + " اي ان الفارق " + txtDeffQuantity.Text + " لتر  " + txtNote.Text));
				allQuery.AppendLine(updateQuery.q5_updateMadeenEntriesDetails(Math.Abs(dataTypes.getDouble(txtDeffQuantity.Text) * dataTypes.getDouble(dtMaterials.Rows[cmbMaterial.SelectedIndex]["lastPrice"].ToString())).ToString(), "1", "1", dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber"), "مقابل تسوية المخزون في مادة ال" + cmbMaterial.Text + " كمية النظام " + txtSystemQuantity.Text + " والكمية في الخزان " + txtQuantity.Text + " اي ان الفارق " + txtDeffQuantity.Text + " لتر  " + txtNote.Text));
			}
		}

		private void btnAddPump_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Add")) return;
			if (chechValues())
			{
				if (SaveWithTankDistribution(false)) referesh();

			}
		}

		private void frmSettlement_Shown(object sender, EventArgs e)
		{
			getColors();
		}

		private void cmbMored_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmbMaterial_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void calcAmount()
		{
			systemQuantity = (currentQuantity = (deffQuantity = 0.0));
			if (txtSystemQuantity.Text.Trim() != "")
			{
				systemQuantity = dataTypes.getDouble(txtSystemQuantity.Text.Trim());
			}
			if (txtQuantity.Text.Trim() != "")
			{
				currentQuantity = dataTypes.getDouble(txtQuantity.Text.Trim());
			}
			deffQuantity = currentQuantity - systemQuantity;
			txtDeffQuantity.Text = dataTypes.FormatNumber(deffQuantity);
			if (deffQuantity < 0.0)
			{
				txtDeffQuantity.BackColor = Color.Red;
			}
			else if (deffQuantity > 0.0)
			{
				txtDeffQuantity.BackColor = Color.LightSeaGreen;
			}
			else
			{
				txtDeffQuantity.BackColor = Color.White;
			}
		}


        private bool SaveWithTankDistribution(bool isEdit)
        {
            if (!dataAcess.TransactionDate.Confirm(this, dtp.Value, isEdit ? loadedTransactionDate : null)) return false;
            try
            {
                decimal quantity = IncomingInvoiceUi.ReadQuantity(txtDeffQuantity.Text, true);
                var materials = new List<SalesReturnMaterialQuantity>();
                if (quantity > 0m) materials.Add(new SalesReturnMaterialQuantity
                {
                    MaterialId = Convert.ToInt64(cmbMaterial.SelectedValue, CultureInfo.InvariantCulture),
                    MaterialName = cmbMaterial.Text, Quantity = quantity
                });
                long savedId = IncomingInvoiceUi.Save(this, allQuery.ToString(), materials,
                    dtp.Value, txtNote.Text, "تسوية المخزون", isEdit ? long.Parse(EntryID, CultureInfo.InvariantCulture) : 0L, ceilingPlan.ToString());
                if (savedId == 0L) return false;
                EntryID = savedId.ToString(CultureInfo.InvariantCulture);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frmSettlement));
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
			this.buttonX4 = new DevComponents.DotNetBar.ButtonX();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.txtSystemQuantity = new System.Windows.Forms.TextBox();
			this.txtNote = new System.Windows.Forms.TextBox();
			this.btnPumpRef = new DevComponents.DotNetBar.ButtonX();
			this.label7 = new System.Windows.Forms.Label();
			this.cmbMaterial = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label1 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.lblAccount = new System.Windows.Forms.Label();
			this.cmbShow = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dtp_show = new System.Windows.Forms.DateTimePicker();
			this.cmbPaidAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txtDeffQuantity = new System.Windows.Forms.TextBox();
			this.txtQuantity = new System.Windows.Forms.TextBox();
			this.dtp = new System.Windows.Forms.DateTimePicker();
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
			this.tableLayoutPanel1.Controls.Add(this.dgvPumps, 0, 8);
			this.tableLayoutPanel1.Controls.Add(this.panelEx2, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpDelete, 2, 7);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpEdit, 3, 7);
			this.tableLayoutPanel1.Controls.Add(this.btnAddPump, 1, 7);
			this.tableLayoutPanel1.Controls.Add(this.buttonX4, 5, 7);
			this.tableLayoutPanel1.Controls.Add(this.label5, 4, 1);
			this.tableLayoutPanel1.Controls.Add(this.label6, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.txtSystemQuantity, 5, 1);
			this.tableLayoutPanel1.Controls.Add(this.txtNote, 2, 5);
			this.tableLayoutPanel1.Controls.Add(this.btnPumpRef, 4, 7);
			this.tableLayoutPanel1.Controls.Add(this.label7, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.cmbMaterial, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.label1, 4, 3);
			this.tableLayoutPanel1.Controls.Add(this.label3, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.label12, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.lblAccount, 4, 4);
			this.tableLayoutPanel1.Controls.Add(this.cmbShow, 5, 5);
			this.tableLayoutPanel1.Controls.Add(this.dtp_show, 5, 6);
			this.tableLayoutPanel1.Controls.Add(this.cmbPaidAccount, 2, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtDeffQuantity, 5, 4);
			this.tableLayoutPanel1.Controls.Add(this.txtQuantity, 5, 3);
			this.tableLayoutPanel1.Controls.Add(this.dtp, 2, 3);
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
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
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
			this.dgvPumps.Location = new System.Drawing.Point(3, 197);
			this.dgvPumps.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvPumps.Name = "dgvPumps";
			this.dgvPumps.Size = new System.Drawing.Size(1168, 535);
			this.dgvPumps.TabIndex = 15;
			this.dgvPumps.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvPumps_CellClick);
			this.dgvPumps.SelectionChanged += new System.EventHandler(dgvPumps_SelectionChanged);
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx2, 5);
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx2.Location = new System.Drawing.Point(253, 0);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(668, 31);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 90;
			this.panelEx2.TabIndex = 1031;
			this.panelEx2.Text = "شاشة تسوية المخزون";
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
			this.btnPumpDelete.Location = new System.Drawing.Point(718, 161);
			this.btnPumpDelete.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpDelete.Name = "btnPumpDelete";
			this.btnPumpDelete.Size = new System.Drawing.Size(108, 33);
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
			this.btnPumpEdit.Location = new System.Drawing.Point(597, 161);
			this.btnPumpEdit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpEdit.Name = "btnPumpEdit";
			this.btnPumpEdit.Size = new System.Drawing.Size(119, 33);
			this.btnPumpEdit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpEdit.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpEdit.TabIndex = 7;
			this.btnPumpEdit.Text = "تعديل";
			this.btnPumpEdit.Click += new System.EventHandler(btnPumpEdit_Click);
			this.btnAddPump.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnAddPump.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnAddPump.Image = (System.Drawing.Image)resources.GetObject("btnAddPump.Image");
			this.btnAddPump.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnAddPump.ImageTextSpacing = 5;
			this.btnAddPump.Location = new System.Drawing.Point(828, 161);
			this.btnAddPump.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnAddPump.Name = "btnAddPump";
			this.btnAddPump.Size = new System.Drawing.Size(92, 33);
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
			this.buttonX4.Location = new System.Drawing.Point(255, 161);
			this.buttonX4.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.buttonX4.Name = "buttonX4";
			this.buttonX4.Size = new System.Drawing.Size(228, 33);
			this.buttonX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX4.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX4.TabIndex = 9;
			this.buttonX4.Text = "خــــروج";
			this.buttonX4.Click += new System.EventHandler(buttonX4_Click_1);
			this.label5.AutoSize = true;
			this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new System.Drawing.Point(487, 31);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(106, 29);
			this.label5.TabIndex = 17;
			this.label5.Text = "الكمية في النظام";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label6.AutoSize = true;
			this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new System.Drawing.Point(830, 109);
			this.label6.Name = "label6";
			this.label6.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
			this.label6.Size = new System.Drawing.Size(88, 25);
			this.label6.TabIndex = 17;
			this.label6.Text = "ملاحظات";
			this.label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.txtSystemQuantity.Dock = System.Windows.Forms.DockStyle.Top;
			this.txtSystemQuantity.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtSystemQuantity.Location = new System.Drawing.Point(256, 35);
			this.txtSystemQuantity.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.txtSystemQuantity.Name = "txtSystemQuantity";
			this.txtSystemQuantity.ReadOnly = true;
			this.txtSystemQuantity.Size = new System.Drawing.Size(225, 23);
			this.txtSystemQuantity.TabIndex = 1;
			this.txtSystemQuantity.TabStop = false;
			this.txtSystemQuantity.Text = "0";
			this.txtSystemQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSystemQuantity.TextChanged += new System.EventHandler(txtSystemQuantity_TextChanged);
			this.txtSystemQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.tableLayoutPanel1.SetColumnSpan(this.txtNote, 2);
			this.txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtNote.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtNote.Location = new System.Drawing.Point(599, 109);
			this.txtNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtNote.Multiline = true;
			this.txtNote.Name = "txtNote";
			this.tableLayoutPanel1.SetRowSpan(this.txtNote, 2);
			this.txtNote.Size = new System.Drawing.Size(225, 48);
			this.txtNote.TabIndex = 4;
			this.btnPumpRef.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPumpRef.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPumpRef.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPumpRef.Image = (System.Drawing.Image)resources.GetObject("btnPumpRef.Image");
			this.btnPumpRef.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPumpRef.ImageTextSpacing = 5;
			this.btnPumpRef.Location = new System.Drawing.Point(485, 161);
			this.btnPumpRef.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPumpRef.Name = "btnPumpRef";
			this.btnPumpRef.Size = new System.Drawing.Size(110, 33);
			this.btnPumpRef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPumpRef.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPumpRef.TabIndex = 8;
			this.btnPumpRef.Text = "تحديث";
			this.btnPumpRef.Click += new System.EventHandler(btnPumpRef_Click);
			this.label7.AutoSize = true;
			this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new System.Drawing.Point(830, 31);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(88, 29);
			this.label7.TabIndex = 17;
			this.label7.Text = "المادة";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
			this.cmbMaterial.Location = new System.Drawing.Point(599, 35);
			this.cmbMaterial.Margin = new System.Windows.Forms.Padding(3, 4, 3, 1);
			this.cmbMaterial.Name = "cmbMaterial";
			this.cmbMaterial.Size = new System.Drawing.Size(225, 24);
			this.cmbMaterial.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMaterial.TabIndex = 0;
			this.cmbMaterial.SelectedIndexChanged += new System.EventHandler(cmbMaterial_SelectedIndexChanged);
			this.cmbMaterial.SelectedValueChanged += new System.EventHandler(cmbMaterial_SelectedValueChanged);
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new System.Drawing.Point(487, 60);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(106, 24);
			this.label1.TabIndex = 17;
			this.label1.Text = "الكمية في الخزانات";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new System.Drawing.Point(830, 60);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(88, 24);
			this.label3.TabIndex = 17;
			this.label3.Text = "التاريخ";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new System.Drawing.Point(830, 84);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(88, 25);
			this.label12.TabIndex = 17;
			this.label12.Text = "حساب الفارق";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.lblAccount.AutoSize = true;
			this.lblAccount.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblAccount.Location = new System.Drawing.Point(487, 84);
			this.lblAccount.Name = "lblAccount";
			this.lblAccount.Size = new System.Drawing.Size(106, 25);
			this.lblAccount.TabIndex = 17;
			this.lblAccount.Text = "فارق الكمية";
			this.lblAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.cmbShow.DisplayMember = "Text";
			this.cmbShow.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbShow.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShow.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbShow.FormattingEnabled = true;
			this.cmbShow.ItemHeight = 18;
			this.cmbShow.Location = new System.Drawing.Point(256, 109);
			this.cmbShow.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbShow.Name = "cmbShow";
			this.cmbShow.Size = new System.Drawing.Size(225, 24);
			this.cmbShow.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShow.TabIndex = 1;
			this.cmbShow.TabStop = false;
			this.cmbShow.ValueMember = "عرض حساب تاريخ";
			this.dtp_show.CustomFormat = "dd/MM/yyyy";
			this.dtp_show.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp_show.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp_show.Location = new System.Drawing.Point(256, 134);
			this.dtp_show.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.dtp_show.Name = "dtp_show";
			this.dtp_show.RightToLeftLayout = true;
			this.dtp_show.Size = new System.Drawing.Size(225, 23);
			this.dtp_show.TabIndex = 1032;
			this.dtp_show.TabStop = false;
			this.cmbPaidAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbPaidAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.tableLayoutPanel1.SetColumnSpan(this.cmbPaidAccount, 2);
			this.cmbPaidAccount.DisplayMember = "Text";
			this.cmbPaidAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbPaidAccount.FocusHighlightColor = System.Drawing.Color.LightSkyBlue;
			this.cmbPaidAccount.FocusHighlightEnabled = true;
			this.cmbPaidAccount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbPaidAccount.FormattingEnabled = true;
			this.cmbPaidAccount.ItemHeight = 18;
			this.cmbPaidAccount.Location = new System.Drawing.Point(599, 84);
			this.cmbPaidAccount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbPaidAccount.Name = "cmbPaidAccount";
			this.cmbPaidAccount.Size = new System.Drawing.Size(225, 24);
			this.cmbPaidAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbPaidAccount.TabIndex = 3;
			this.txtDeffQuantity.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtDeffQuantity.Location = new System.Drawing.Point(256, 84);
			this.txtDeffQuantity.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtDeffQuantity.Name = "txtDeffQuantity";
			this.txtDeffQuantity.ReadOnly = true;
			this.txtDeffQuantity.Size = new System.Drawing.Size(225, 23);
			this.txtDeffQuantity.TabIndex = 2;
			this.txtDeffQuantity.TabStop = false;
			this.txtDeffQuantity.Text = "0";
			this.txtDeffQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtDeffQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.txtQuantity.Location = new System.Drawing.Point(256, 60);
			this.txtQuantity.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.txtQuantity.Name = "txtQuantity";
			this.txtQuantity.Size = new System.Drawing.Size(225, 23);
			this.txtQuantity.TabIndex = 1;
			this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtQuantity.TextChanged += new System.EventHandler(txtSystemQuantity_TextChanged);
			this.txtQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPrice_KeyPress);
			this.tableLayoutPanel1.SetColumnSpan(this.dtp, 2);
			this.dtp.CustomFormat = "dd/MM/yyyy";
			this.dtp.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.dtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp.Location = new System.Drawing.Point(599, 60);
			this.dtp.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.dtp.Name = "dtp";
			this.dtp.RightToLeftLayout = true;
			this.dtp.Size = new System.Drawing.Size(225, 23);
			this.dtp.TabIndex = 2;
			base.AcceptButton = this.btnAddPump;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1174, 735);
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmSettlement";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "شاشة تسوية المخزون";
			base.Shown += new System.EventHandler(frmSettlement_Shown);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvPumps).EndInit();
			base.ResumeLayout(false);
		}
	}
}
