using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_categoriesConfi : dataAcess.BaseForm
	{
		private string query = "";

		private string wazn = "0";

		private string quintity = "0";

		private string type = "";

		private string colName = "";

		private DataTable dtFilter = new DataTable();

		private DataTable dtAllCate = new DataTable();

		private int count;

		private List<int> indexes = new List<int>();

		private IContainer components;

		private PanelEx panelEx4;

		private DataGridView dgv_currency;

		private TableLayoutPanel tableLayoutPanel1;

		private TableLayoutPanel tableLayoutPanel2;

		private Button button1;

		private Button button2;

		private Button button3;

		private Button button4;

		private Button button5;

		private Button button6;

		private Label label1;

		private TextBox textBox1;

		public frm_categoriesConfi(string query, string wazn, string quintity, string type, string colName)
		{
			this.query = query;
			this.wazn = wazn;
			this.quintity = quintity;
			this.type = type;
			this.colName = colName;
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void dgv_currency_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Space || e.KeyCode == Keys.D)
			{
				if (dgv_currency.CurrentRow.DefaultCellStyle.BackColor == Color.Yellow)
				{
					dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.White;
				}
				else
				{
					dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.Yellow;
				}
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				if (dtAllCate.Rows.Count > 0 && wazn != "0")
				{
					DataRow[] array = ((!(quintity != "1") || !(quintity != "-1")) ? dtAllCate.Select("[" + colName + "]>=" + wazn + "-1 and [" + colName + "]<=" + wazn + "+2 ") : dtAllCate.Select("[" + colName + "]<=" + wazn));
					if (array.Length != 0)
					{
						dtFilter.Clear();
						dtFilter = array.CopyToDataTable();
					}
					dgv_currency.DataSource = dtFilter;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			try
			{
				if (query != "")
				{
					dtAllCate.Clear();
					dtAllCate = Requests.getData(query);
					dgv_currency.DataSource = dtAllCate;
					dgv_currency.Columns["productId"].Visible = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			if (dgv_currency.Rows.Count > 1)
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					dgv_currency.Rows[i].DefaultCellStyle.BackColor = dgv_currency.DefaultCellStyle.BackColor;
				}
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button4_Click_1(object sender, EventArgs e)
		{
			dgv_currency.CurrentRow.DefaultCellStyle.BackColor = Color.Yellow;
		}

		private void textBox1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && textBox1.Text != "" && dgv_currency.Rows.Count > 1)
			{
				indexes.Clear();
				count = 0;
				search();
			}
		}

		private void search()
		{
			for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
			{
				if (dgv_currency.Rows[i].Cells["الباركود"].Value.ToString().Trim() == textBox1.Text.Trim())
				{
					if (dgv_currency.Rows[i].DefaultCellStyle.BackColor == Color.Yellow)
					{
						count++;
						indexes.Add(i);
						MessageBox.Show("لقد تم وضع علامة على رقم الباركود هذا مسبقا\u064b", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						dgv_currency.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dgv_currency.Rows[i].Cells[1]);
						break;
					}
					count++;
					indexes.Add(i);
					dgv_currency.Rows[i].DefaultCellStyle.BackColor = Color.Yellow;
					dgv_currency.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dgv_currency.Rows[i].Cells[1]);
				}
			}
			if (count == 0)
			{
				MessageBox.Show("لايوجد في المنتجات باركود بهذا الرقم", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (count > 1 && indexes.Count > 1)
			{
				MessageBox.Show("يوجد " + indexes.Count + " منتجات برقم الباركود هذا\nسيتم تمييزهن باللون الأخضر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				for (int j = 0; j < indexes.Count; j++)
				{
					dgv_currency.Rows[indexes[j]].DefaultCellStyle.BackColor = Color.Turquoise;
					dgv_currency.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dgv_currency.Rows[indexes[j]].Cells[1]);
				}
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
		}

		private void frm_categoriesConfi_Shown(object sender, EventArgs e)
		{
			try
			{
				if (query != "")
				{
					dtAllCate.Clear();
					dtAllCate = Requests.getData(query);
					dgv_currency.DataSource = dtAllCate;
					dgv_currency.Columns["productId"].Visible = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void frm_categoriesConfi_Load(object sender, EventArgs e)
		{
		}

		private void button5_Click_1(object sender, EventArgs e)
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.panelEx4 = new DevComponents.DotNetBar.PanelEx();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.button6 = new System.Windows.Forms.Button();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.panelEx4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			base.SuspendLayout();
			this.panelEx4.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx4.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx4.Controls.Add(this.label1);
			this.panelEx4.Controls.Add(this.textBox1);
			this.panelEx4.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx4.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx4.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx4.Location = new System.Drawing.Point(0, 0);
			this.panelEx4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.panelEx4.Name = "panelEx4";
			this.panelEx4.Size = new System.Drawing.Size(1108, 34);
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
			this.panelEx4.TabIndex = 155;
			this.panelEx4.Text = "عرض المنتجات";
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
			this.dgv_currency.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.ColumnHeadersHeight = 25;
			this.dgv_currency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_currency.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
			this.dgv_currency.Location = new System.Drawing.Point(3, 4);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(3, 56, 148);
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_currency.Size = new System.Drawing.Size(1102, 293);
			this.dgv_currency.TabIndex = 213;
			this.dgv_currency.KeyDown += new System.Windows.Forms.KeyEventHandler(dgv_currency_KeyDown);
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 34);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1108, 350);
			this.tableLayoutPanel1.TabIndex = 217;
			this.tableLayoutPanel2.ColumnCount = 7;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.Controls.Add(this.button1, 2, 0);
			this.tableLayoutPanel2.Controls.Add(this.button2, 1, 0);
			this.tableLayoutPanel2.Controls.Add(this.button3, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.button4, 3, 0);
			this.tableLayoutPanel2.Controls.Add(this.button5, 6, 0);
			this.tableLayoutPanel2.Controls.Add(this.button6, 5, 0);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 304);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 1;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(1102, 43);
			this.tableLayoutPanel2.TabIndex = 218;
			this.button1.Dock = System.Windows.Forms.DockStyle.Top;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.ic_repor;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(666, 4);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(165, 34);
			this.button1.TabIndex = 159;
			this.button1.Text = "فرز حسب فارق الوزن";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.Dock = System.Windows.Forms.DockStyle.Top;
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Refresh1;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(837, 4);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(128, 34);
			this.button2.TabIndex = 159;
			this.button2.Text = "تحديث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button3.Dock = System.Windows.Forms.DockStyle.Top;
			this.button3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button3.Image = Station_System.Properties.Resources.Create;
			this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button3.Location = new System.Drawing.Point(971, 4);
			this.button3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(128, 34);
			this.button3.TabIndex = 159;
			this.button3.Text = "اختيار";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click);
			this.button4.Dock = System.Windows.Forms.DockStyle.Top;
			this.button4.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button4.Image = Station_System.Properties.Resources.OK1;
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(536, 4);
			this.button4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(124, 34);
			this.button4.TabIndex = 159;
			this.button4.Text = "تحديد";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click_1);
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(274, 4);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(128, 34);
			this.button5.TabIndex = 159;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.button6.Dock = System.Windows.Forms.DockStyle.Top;
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button6.Image = Station_System.Properties.Resources.Info;
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(408, 4);
			this.button6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(122, 34);
			this.button6.TabIndex = 159;
			this.button6.Text = "الغاء تحديد الكل";
			this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(button4_Click);
			this.textBox1.Location = new System.Drawing.Point(12, 4);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(144, 24);
			this.textBox1.TabIndex = 0;
			this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(textBox1_KeyDown);
			this.label1.AutoSize = true;
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(163, 7);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(129, 17);
			this.label1.TabIndex = 1;
			this.label1.Text = "ابحث برقم الباركود";
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1108, 384);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Controls.Add(this.panelEx4);
			this.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "frm_categoriesConfi";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "عرض المنتجات";
			base.Load += new System.EventHandler(frm_categoriesConfi_Load);
			base.Shown += new System.EventHandler(frm_categoriesConfi_Shown);
			this.panelEx4.ResumeLayout(false);
			this.panelEx4.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
