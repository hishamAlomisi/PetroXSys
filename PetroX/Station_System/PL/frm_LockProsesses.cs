using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_LockProsesses : dataAcess.BaseForm
	{
		private string proid;

		private IContainer components;

		private DateTimePicker dtp_date;

		private TextBoxX txt_notes;

		private Label label1;

		private Label label2;

		private DataGridView dgv_LockProsess;

		private Label label3;

		private Button btn_add;

		private Button button5;

		private Button button1;

		private PanelEx panelEx4;

		private GroupBox groupBox1;

		private TableLayoutPanel tableLayoutPanel1;

		private GroupBox groupBox2;

		public frm_LockProsesses()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void frm_LockProsesses_Shown(object sender, EventArgs e)
		{
			getP();
		}

		public void getP()
		{
			try
			{
				dgv_LockProsess.DataSource = Requests.getData("select tblLockProsesses.id,lockdate as [تاريخ الاقفال],tblLockProsesses.notes as [ملاحظـــــــات] ,username as [المستخدم],tblLockProsesses.entertime as [وقت الادخال] from tblLockProsesses,tblusers where tblusers.id=tblLockProsesses.userid");
				dgv_LockProsess.Columns[0].Visible = false;
				proid = "0";
				dgv_LockProsess.ClearSelection();
			}
			catch
			{
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + BusinessDate.SqlText(dtp_date.Value) + "' ORDER BY tblLockProsesses. id DESC");
				if (dataTable.Rows.Count <= 0)
				{
					Program.dal.ExecuteCommandCustom("insert into tblLockProsesses (LockDate,Notes,UserID,EnterTime) values('" + BusinessDate.SqlText(dtp_date.Value) + "','" + txt_notes.Text + "'," + clsSettings.userID + ",'" + BusinessDate.SqlTimestamp(DateTime.Now) + "')");
					getP();
					txt_notes.Text = "";
				}
				else
				{
					MessageBox.Show(" لايمكن قفل العمليات في تاريخ اقل من اخر عملية\n يجب ان يكون الاقفال في تاريخ اكبر من" + dataTable.Rows[0][1]?.ToString() + "  ", "الاقفالات", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch
			{
			}
		}

		private void frm_LockProsesses_Load(object sender, EventArgs e)
		{
			dtp_date.Format = DateTimePickerFormat.Custom;
			dtp_date.CustomFormat = "dd/MM/yyyy";
		}

		private void dgv_LockProsess_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void dgv_LockProsess_SelectionChanged(object sender, EventArgs e)
		{
			proid = "0";
			if (dgv_LockProsess.GetCellCount(DataGridViewElementStates.Selected) == 1 && !dgv_LockProsess.CurrentRow.Index.Equals(dgv_LockProsess.Rows.Count - 1) && dgv_LockProsess.Rows.Count > 1)
			{
				proid = dgv_LockProsess.CurrentRow.Cells[0].Value.ToString();
				button1.Enabled = true;
			}
			else
			{
				proid = "0";
				button1.Enabled = false;
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (!proid.Equals("0"))
			{
				Program.dal.ExecuteCommandCustom("Delete from tblLockProsesses where id='" + proid + "'");
				getP();
			}
			else
			{
				getP();
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_LockProsesses));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dtp_date = new System.Windows.Forms.DateTimePicker();
			this.txt_notes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.dgv_LockProsess = new System.Windows.Forms.DataGridView();
			this.label3 = new System.Windows.Forms.Label();
			this.btn_add = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.panelEx4 = new DevComponents.DotNetBar.PanelEx();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			((System.ComponentModel.ISupportInitialize)this.dgv_LockProsess).BeginInit();
			this.groupBox1.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			base.SuspendLayout();
			resources.ApplyResources(this.dtp_date, "dtp_date");
			this.dtp_date.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_date.Name = "dtp_date";
			resources.ApplyResources(this.txt_notes, "txt_notes");
			this.txt_notes.BackColor = System.Drawing.Color.White;
			this.txt_notes.Border.Class = "RibbonGalleryContainer";
			this.txt_notes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_notes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_notes.FocusHighlightEnabled = true;
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.PreventEnterBeep = true;
			resources.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			resources.ApplyResources(this.label2, "label2");
			this.label2.Name = "label2";
			dataGridViewCellStyle.NullValue = null;
			this.dgv_LockProsess.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_LockProsess.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
			this.dgv_LockProsess.BackgroundColor = System.Drawing.SystemColors.Control;
			this.dgv_LockProsess.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_LockProsess.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			resources.ApplyResources(this.dgv_LockProsess, "dgv_LockProsess");
			this.dgv_LockProsess.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_LockProsess.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_LockProsess.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_LockProsess.EnableHeadersVisualStyles = false;
			this.dgv_LockProsess.Name = "dgv_LockProsess";
			this.dgv_LockProsess.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_LockProsess.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_LockProsess.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_LockProsess.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_LockProsess_CellClick);
			this.dgv_LockProsess.SelectionChanged += new System.EventHandler(dgv_LockProsess_SelectionChanged);
			resources.ApplyResources(this.label3, "label3");
			this.label3.Name = "label3";
			resources.ApplyResources(this.btn_add, "btn_add");
			this.btn_add.Image = Station_System.Properties.Resources.Lock;
			this.btn_add.Name = "btn_add";
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			resources.ApplyResources(this.button5, "button5");
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.Name = "button5";
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			resources.ApplyResources(this.button1, "button1");
			this.button1.Image = Station_System.Properties.Resources.Unlock;
			this.button1.Name = "button1";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.panelEx4.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx4.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx4.DisabledBackColor = System.Drawing.Color.Empty;
			resources.ApplyResources(this.panelEx4, "panelEx4");
			this.panelEx4.Name = "panelEx4";
			this.panelEx4.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx4.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx4.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx4.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx4.Style.BackgroundImageAlpha = 0;
			this.panelEx4.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx4.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx4.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx4.Style.Font = new System.Drawing.Font("Tahoma", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx4.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx4.Style.GradientAngle = 90;
			this.panelEx4.Style.UseMnemonic = false;
			resources.ApplyResources(this.groupBox1, "groupBox1");
			this.groupBox1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
			this.groupBox1.Controls.Add(this.tableLayoutPanel1);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.TabStop = false;
			resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
			this.tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.dgv_LockProsess, 0, 1);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.groupBox2.Controls.Add(this.btn_add);
			this.groupBox2.Controls.Add(this.button5);
			this.groupBox2.Controls.Add(this.label3);
			this.groupBox2.Controls.Add(this.button1);
			this.groupBox2.Controls.Add(this.dtp_date);
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.txt_notes);
			this.groupBox2.Controls.Add(this.label1);
			resources.ApplyResources(this.groupBox2, "groupBox2");
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.TabStop = false;
			base.AcceptButton = this.btn_add;
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.button5;
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.panelEx4);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "frm_LockProsesses";
			base.Load += new System.EventHandler(frm_LockProsesses_Load);
			base.Shown += new System.EventHandler(frm_LockProsesses_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_LockProsess).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
