using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL.stationSystem
{
	public class frmAddAjoor : dataAcess.BaseForm
	{
		private static DataTable dtAjoorAccounts;

		private bool changeValues;

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private DataGridViewTextBoxEditingControl currentCell;

		private IContainer components;

		private TableLayoutPanel tableLayoutPanel1;

		private PanelEx panelEx4;

		private ButtonX buttonX1;

		private ButtonX buttonX4;

		private ButtonX buttonX2;

		private ButtonX buttonX3;

		private DataGridView dgvAjoor;

		private DataGridViewTextBoxColumn accountName;

		private DataGridViewTextBoxColumn amount;

		private DataGridViewTextBoxColumn notes;

		private DataGridViewTextBoxColumn accountID;

		private DataGridView dataGridView1;

		private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

		private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

		private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

		private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

		private BalloonTip ballon;

		public frmAddAjoor(ref DataTable dtAjoorAccounts)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			frmAddAjoor.dtAjoorAccounts = dtAjoorAccounts;
			changeValues = false;
			for (int i = 0; i < frmAddAjoor.dtAjoorAccounts.Rows.Count; i++)
			{
				dgvAjoor.Rows.Add(frmAddAjoor.dtAjoorAccounts.Rows[i]["accountName"], frmAddAjoor.dtAjoorAccounts.Rows[i]["amount"], frmAddAjoor.dtAjoorAccounts.Rows[i]["notes"], frmAddAjoor.dtAjoorAccounts.Rows[i]["accountID"]);
			}
			calcValue();
			dgvAjoor.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			accountName.MinimumWidth = 200 * DeviceDpi / 96;
			amount.MinimumWidth = 132 * DeviceDpi / 96;
			notes.MinimumWidth = 290 * DeviceDpi / 96;
			notes.FillWeight = 210;
			dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			foreach (DataGridViewColumn column in dataGridView1.Columns)
				column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			dataGridView1.ScrollBars = ScrollBars.None;
			dgvAjoor.ColumnWidthChanged += (s,e) => AlignTotals();
			dgvAjoor.ColumnStateChanged += (s,e) => { if ((e.StateChanged & DataGridViewElementStates.Visible) != 0) AlignTotals(); };
			AlignTotals();
			if (dgvAjoor.Rows.Count > 0) dgvAjoor.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dgvAjoor.Rows[0].Cells[1]);
		}

		private void AlignTotals()
		{
			foreach (DataGridViewColumn column in dgvAjoor.Columns)
				{
				var footer = dataGridView1.Columns[column.Index];
				footer.Visible = column.Visible;
				if (column.Visible) footer.Width = column.Width;
			}
		}

		private void buttonX4_Click(object sender, EventArgs e)
		{
			if (!changeValues || msg.questionMsg("هل ترغب باغلاق النافذة دون حفظ البيانات"))
			{
				Close();
			}
		}

		private void panelEx4_MouseDown(object sender, MouseEventArgs e)
		{
			dragging = true;
			xOffset = Cursor.Position.X - base.Location.X;
			yOffset = Cursor.Position.Y - base.Location.Y;
		}

		private void panelEx4_MouseMove(object sender, MouseEventArgs e)
		{
			if (dragging)
			{
				base.Location = new Point(Cursor.Position.X - xOffset, Cursor.Position.Y - yOffset);
				Update();
			}
		}

		private void panelEx4_MouseUp(object sender, MouseEventArgs e)
		{
			dragging = false;
		}

		private string getValues(DataGridViewCell cell)
		{
			return Convert.ToString(cell.Value).Trim();
		}

		private bool TryTotal(out decimal total)
		{
			total = 0m;
			try
			{
				foreach (DataGridViewRow row in dgvAjoor.Rows)
					total += PurchasePriceHistory.ReadAmount(row.Cells["amount"].Value) ?? 0m;
				return true;
			}
			catch (FormatException) { return false; }
			catch (OverflowException) { return false; }
		}

		private void calcValue()
		{
			dataGridView1.Columns[1].HeaderText = TryTotal(out decimal total) ? DisplayNumbers.Format(total) : "";
		}

		private void clearValue()
		{
			try
			{
				for (int i = 0; i < dgvAjoor.Rows.Count; i++)
				{
					DataGridViewCell dataGridViewCell = dgvAjoor.Rows[i].Cells[1];
					object value = (dgvAjoor.Rows[i].Cells[2].Value = "");
					dataGridViewCell.Value = value;
				}
				dataGridView1.Columns[1].HeaderText = "0";
				dgvAjoor.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dgvAjoor.Rows[0].Cells[1]);
			}
			catch
			{
			}
		}

		private void dgvAjoor_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			changeValues = true;
			calcValue();
		}

		private void buttonX3_Click(object sender, EventArgs e)
		{
			if (!dgvAjoor.EndEdit() || !TryTotal(out _))
			{
				msg.errorMsg("تحقق من المبالغ المدخلة في جدول الأجور.");
				return;
			}
			dtAjoorAccounts.Rows.Clear();
			foreach (DataGridViewRow row in dgvAjoor.Rows)
				dtAjoorAccounts.Rows.Add(getValues(row.Cells[0]), getValues(row.Cells[1]), getValues(row.Cells[2]), getValues(row.Cells[3]));
			DialogResult = DialogResult.OK;
		}

		private void buttonX2_Click(object sender, EventArgs e)
		{
			if (!(dataGridView1.Columns[1].HeaderText != "0") || msg.questionMsg("هل ترغب في تفريغ كافة قيم الاجور الحالية؟"))
			{
				changeValues = true;
				clearValue();
			}
		}

		private void dgvAjoor_KeyPress(object sender, KeyPressEventArgs e)
		{
			msg.infMsg();
		}

		private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			if (dgvAjoor.CurrentCell.ColumnIndex == 1)
			{
				Control control = (DataGridViewTextBoxEditingControl)e.Control;
				currentCell = (DataGridViewTextBoxEditingControl)e.Control;
				control.KeyPress += dataGridViewTextBox_KeyPress;
				e.Control.KeyPress += dataGridViewTextBox_KeyPress;
			}
		}

		private void dataGridViewTextBox_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (dgvAjoor.CurrentCell.ColumnIndex == 1)
			{
				if (char.IsControl(e.KeyChar))
				{
					return;
				}
				if (char.IsDigit(e.KeyChar) || e.KeyChar == '.')
				{
					ballon.RemoveAll();
					ballon.CloseBalloon();
					return;
				}
				e.Handled = true;
				if (currentCell != null)
				{
					ballon.SetBalloonCaption(currentCell, "ارقام فقط !!");
					ballon.SetBalloonText(currentCell, "لايمكن اضافة حروف في هذا الحقل");
					ballon.ShowBalloon(currentCell);
					dataAcess.Presentation.NativeInputState.Focus(currentCell);
				}
			}
			else
			{
				ballon.RemoveAll();
				ballon.CloseBalloon();
			}
		}

		private void dgvAjoor_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgvAjoor_CellLeave(object sender, DataGridViewCellEventArgs e)
		{
			currentCell = null;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.stationSystem.frmAddAjoor));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.panelEx4 = new DevComponents.DotNetBar.PanelEx();
			this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX4 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX2 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX3 = new DevComponents.DotNetBar.ButtonX();
			this.dgvAjoor = new System.Windows.Forms.DataGridView();
			this.accountName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.notes = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.accountID = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.tableLayoutPanel1.SuspendLayout();
			this.panelEx4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvAjoor).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
			this.tableLayoutPanel1.Controls.Add(this.panelEx4, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.buttonX4, 2, 3);
			this.tableLayoutPanel1.Controls.Add(this.buttonX2, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.buttonX3, 0, 3);
			this.tableLayoutPanel1.Controls.Add(this.dgvAjoor, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.dataGridView1, 0, 2);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.panelEx4.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx4.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx4, 3);
			this.panelEx4.Controls.Add(this.buttonX1);
			this.panelEx4.DisabledBackColor = System.Drawing.Color.Empty;
			resources.ApplyResources(this.panelEx4, "panelEx4");
			this.panelEx4.Name = "panelEx4";
			this.panelEx4.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx4.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx4.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx4.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx4.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx4.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx4.Style.GradientAngle = 90;
			this.panelEx4.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx4_MouseDown);
			this.panelEx4.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx4_MouseMove);
			this.panelEx4.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx4_MouseUp);
			this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			resources.ApplyResources(this.buttonX1, "buttonX1");
			this.buttonX1.Image = Station_System.Properties.Resources.Delete;
			this.buttonX1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX1.ImageTextSpacing = 5;
			this.buttonX1.Name = "buttonX1";
			this.buttonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX1.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX1.Click += new System.EventHandler(buttonX4_Click);
			this.buttonX4.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX4.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			resources.ApplyResources(this.buttonX4, "buttonX4");
			this.buttonX4.Image = (System.Drawing.Image)resources.GetObject("buttonX4.Image");
			this.buttonX4.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX4.ImageTextSpacing = 5;
			this.buttonX4.Name = "buttonX4";
			this.buttonX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX4.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX4.Click += new System.EventHandler(buttonX4_Click);
			this.buttonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			resources.ApplyResources(this.buttonX2, "buttonX2");
			this.buttonX2.Image = (System.Drawing.Image)resources.GetObject("buttonX2.Image");
			this.buttonX2.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX2.ImageTextSpacing = 5;
			this.buttonX2.Name = "buttonX2";
			this.buttonX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX2.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX2.Click += new System.EventHandler(buttonX2_Click);
			this.buttonX3.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX3.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX3.DialogResult = System.Windows.Forms.DialogResult.OK;
			resources.ApplyResources(this.buttonX3, "buttonX3");
			this.buttonX3.Image = (System.Drawing.Image)resources.GetObject("buttonX3.Image");
			this.buttonX3.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX3.ImageTextSpacing = 5;
			this.buttonX3.Name = "buttonX3";
			this.buttonX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX3.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX3.Click += new System.EventHandler(buttonX3_Click);
			this.dgvAjoor.AllowUserToAddRows = false;
			this.dgvAjoor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvAjoor.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgvAjoor.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvAjoor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			resources.ApplyResources(this.dgvAjoor, "dgvAjoor");
			this.dgvAjoor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dgvAjoor.Columns.AddRange(this.accountName, this.amount, this.notes, this.accountID);
			this.tableLayoutPanel1.SetColumnSpan(this.dgvAjoor, 3);
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvAjoor.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgvAjoor.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
			this.dgvAjoor.EnableHeadersVisualStyles = false;
			this.dgvAjoor.Name = "dgvAjoor";
			this.dgvAjoor.RowHeadersVisible = false;
			this.dgvAjoor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.dgvAjoor.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(dgvAjoor_CellEndEdit);
			this.dgvAjoor.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgvAjoor_CellEnter);
			this.dgvAjoor.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgvAjoor_CellLeave);
			this.dgvAjoor.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(dataGridView1_EditingControlShowing);
			this.accountName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
			dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			this.accountName.DefaultCellStyle = dataGridViewCellStyle3;
			this.accountName.Frozen = true;
			resources.ApplyResources(this.accountName, "accountName");
			this.accountName.Name = "accountName";
			this.accountName.ReadOnly = true;
			resources.ApplyResources(this.amount, "amount");
			this.amount.Name = "amount";
			resources.ApplyResources(this.notes, "notes");
			this.notes.Name = "notes";
			resources.ApplyResources(this.accountID, "accountID");
			this.accountID.Name = "accountID";
			this.accountID.ReadOnly = true;
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
			resources.ApplyResources(this.dataGridView1, "dataGridView1");
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dataGridView1.Columns.AddRange(this.dataGridViewTextBoxColumn1, this.dataGridViewTextBoxColumn2, this.dataGridViewTextBoxColumn3, this.dataGridViewTextBoxColumn4);
			this.tableLayoutPanel1.SetColumnSpan(this.dataGridView1, 3);
			dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
			dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle5;
			this.dataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
			this.dataGridView1.EnableHeadersVisualStyles = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
			dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle6;
			this.dataGridViewTextBoxColumn1.Frozen = true;
			resources.ApplyResources(this.dataGridViewTextBoxColumn1, "dataGridViewTextBoxColumn1");
			this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
			this.dataGridViewTextBoxColumn1.ReadOnly = true;
			resources.ApplyResources(this.dataGridViewTextBoxColumn2, "dataGridViewTextBoxColumn2");
			this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
			resources.ApplyResources(this.dataGridViewTextBoxColumn3, "dataGridViewTextBoxColumn3");
			this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
			resources.ApplyResources(this.dataGridViewTextBoxColumn4, "dataGridViewTextBoxColumn4");
			this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
			this.dataGridViewTextBoxColumn4.ReadOnly = true;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowBalloonOnFocus = true;
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Name = "frmAddAjoor";
			this.tableLayoutPanel1.ResumeLayout(false);
			this.panelEx4.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgvAjoor).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
		}
	}
}
