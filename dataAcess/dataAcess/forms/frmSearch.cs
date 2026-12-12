using System.Collections.Generic;
using System.Linq;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;

namespace dataAcess.forms
{
	public class frmSearch : BaseForm
	{
		private DataTable dtSearch = new DataTable();


		private string whereQuery;

		private double val;

		private bool chechDouble;

		private string value;

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private IContainer components;

		private PanelEx panelEx1;

		private ButtonX btnSearch;

		private TableLayoutPanel tableLayoutPanel1;

		private ButtonX buttonX2;

		private DataGridViewX dgvSearch;

		private ButtonX buttonX3;

		private ButtonX buttonX1;

		private DataGridViewTextBoxColumn columnName;

		private DataGridViewTextBoxColumn columnValue;

		private DataGridViewComboBoxColumn columnWhare;

        private readonly Action<DataTable> showResults;

        public frmSearch(string searchQuery, ref DataGridViewX dgv) : this(searchQuery, (DataGridView)dgv) {}
        public frmSearch(string searchQuery, ref DataGridView dgv) : this(searchQuery, dgv) {}

        private frmSearch(string searchQuery, DataGridView grid)
            : this(searchQuery, grid.Columns.Cast<DataGridViewColumn>().Where(c=>c.Visible).Select(c=>c.HeaderText),
                   result=> { grid.DataSource=null; grid.DataSource=result; }) {}

        public frmSearch(string searchQuery, IEnumerable<string> headers, Action<DataTable> apply)
        {
            showResults=apply;
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			try
			{
				DataTable dataSource = new DataTable
				{
					Columns = { "theValue", "theText" },
					Rows = 
					{
						new object[2] { "يحتوي", "يحتوي" },
						new object[2] { "يساوي", "يساوي" },
						new object[2] { "لايحتوي", "لايحتوي" },
						new object[2] { "لايساوي", "لايساوي" },
						new object[2] { "يبدأ بـ", "يبدأ بـ" },
						new object[2] { "ينتهي بـ", "ينتهي بـ" },
						new object[2] { "اكبر من ويساوي", "اكبر من ويساوي" },
						new object[2] { "اصغر من ويساوي", "اصغر من ويساوي" }
					}
				};
				columnWhare.DataSource = dataSource;
				columnWhare.DisplayMember = "theText";
				columnWhare.ValueMember = "theValue";
                dtSearch=Requests.getData(searchQuery);
                var scope = BranchDataScope.Active;
                Presentation.AccountDirectoryUpdates.Watch(this, () =>
                {
                    using (BranchDataScope.UseOperationBranches(scope?.Branches, scope?.IncludeBranchColumns == true,
                        scope?.IncludeReferenceRecords == true, scope?.OperationReport == true))
                        dtSearch = Requests.getData(searchQuery);
                });
                var searchFields = headers.Where(name => !Presentation.BranchRecordScreen.IsMetadataColumn(name)).ToArray();
                if (searchFields.Length == 0 && !dtSearch.Columns.Contains("error"))
                    searchFields = dtSearch.Columns.Cast<DataColumn>()
                        .Select(column => column.ColumnName)
                        .Where(name => !name.Equals("EntryID", StringComparison.OrdinalIgnoreCase) &&
                            !Presentation.BranchRecordScreen.IsMetadataColumn(name))
                        .ToArray();
                foreach(var header in searchFields) dgvSearch.Rows.Add(header);
            }
            catch(Exception ex) { msg.errorMsg(ex.Message); }
        }

		private void buttonX2_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void getSearch(List<Func<DataRow, bool>> datePatterns)
		{
			try
			{
				if (whereQuery.Trim() == "" && datePatterns.Count == 0)
				{
					msg.infMsg("لم تقم بادخال اي بيانات للبحث عنها");
					return;
				}
				DataRow[] array = dtSearch.Select(whereQuery).Where(row => datePatterns.All(matches => matches(row))).ToArray();
				if (array.Length != 0)
				{
					showResults(array.CopyToDataTable());
				}
				else
				{
					msg.warningMsg("لاتوجد سجلات تحتوي على بيانات البحث الذي قمت بادخالها");
				}
			}
			catch (Exception ex)
			{
				msg.errorMsg("يوجد خطأ في تنفيذ عملية البحث\n" + ex.Message);
			}
		}

		private string getEquals(int rowIndex, string value)
		{
			switch (dgvSearch.Rows[rowIndex].Cells[2].FormattedValue.ToString())
			{
			case "يحتوي":
				return " like '%" + value.Replace("'", "") + "%'";
			case "لايحتوي":
				return " not like '%" + value.Replace("'", "") + "%'";
			case "يساوي":
				return "=" + value;
			case "لايساوي":
				return "<>" + value;
			case "يبدأ بـ":
				return " like '" + value.Replace("'", "") + "%'";
			case "ينتهي بـ":
				return " like '%" + value.Replace("'", "") + "'";
			case "اكبر من ويساوي":
				return ">=" + value;
			case "اصغر من ويساوي":
				return "<=" + value;
			default:
				return "=" + value;
			}
		}

		private void btnRestoreDb_Click(object sender, EventArgs e)
		{
			var datePatterns = new List<Func<DataRow, bool>>();
			whereQuery = "";
			for (int i = 0; i < dgvSearch.Rows.Count - 1; i++)
			{
				if (dgvSearch.Rows[i].Cells[1].FormattedValue != null && dgvSearch.Rows[i].Cells[1].FormattedValue.ToString().Trim() != "")
				{
					if (dgvSearch.Rows[i].Cells[2].FormattedValue == null || dgvSearch.Rows[i].Cells[2].FormattedValue.ToString().Trim() == "")
					{
						msg.errorMsg("يجب تحديد شرط البحث");
						dgvSearch.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dgvSearch.Rows[i].Cells[2]);
						return;
					}
					chechDouble = double.TryParse(dgvSearch.Rows[i].Cells[1].FormattedValue.ToString(), out val);
					value = (chechDouble ? dgvSearch.Rows[i].Cells[1].FormattedValue.ToString() : ("'" + dgvSearch.Rows[i].Cells[1].FormattedValue.ToString() + "'"));
					string column="["+dgvSearch.Rows[i].Cells[0].FormattedValue+"]";
                    string condition=getEquals(i,value);
                    var sourceColumn = dtSearch.Columns[Convert.ToString(dgvSearch.Rows[i].Cells[0].Value)];
                    bool pattern = condition.IndexOf("like", StringComparison.OrdinalIgnoreCase) >= 0;
                    if (sourceColumn?.DataType == typeof(DateTime) && pattern)
                    {
                        string term = Presentation.NumberBox.Normalize(Convert.ToString(dgvSearch.Rows[i].Cells[1].Value).Trim());
                        string op = Convert.ToString(dgvSearch.Rows[i].Cells[2].Value);
                        datePatterns.Add(row =>
                        {
                            string shown = BusinessDate.CellText(row[sourceColumn], sourceColumn.ColumnName) ?? "";
                            switch (op)
                            {
                                case "لايحتوي": return !shown.Contains(term);
                                case "يبدأ بـ": return shown.StartsWith(term, StringComparison.Ordinal);
                                case "ينتهي بـ": return shown.EndsWith(term, StringComparison.Ordinal);
                                default: return shown.Contains(term);
                            }
                        });
                        continue;
                    }
                    if (sourceColumn?.DataType == typeof(DateTime))
                    {
                        if (!BusinessDate.TryRead(dgvSearch.Rows[i].Cells[1].Value, out var day))
                        {
                            msg.errorMsg("أدخل التاريخ بصيغة يوم/شهر/سنة");
                            return;
                        }
                        condition = getEquals(i, "#" + day.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture) + "#");
                    }
                    if(pattern)
                        column="Convert("+column+", 'System.String')";
                    whereQuery+= (whereQuery.Length==0 ? "" : " and ")+column+condition;
				}
			}
			getSearch(datePatterns);
		}

		private void buttonX3_Click(object sender, EventArgs e)
		{
			whereQuery = "";
			for (int i = 0; i < dgvSearch.Rows.Count - 1; i++)
			{
				dgvSearch.Rows[i].Cells[1].Value = "";
			}
		}

		private void dgvSearch_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
		{
			if (e.ColumnIndex == 1 && (dgvSearch.Rows[e.RowIndex].Cells[2].FormattedValue == null || dgvSearch.Rows[e.RowIndex].Cells[2].FormattedValue.ToString().Trim() == ""))
			{
				dgvSearch.Rows[e.RowIndex].Cells[2].Value = "يحتوي";
			}
		}

		private void dgvSearch_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			if (dgvSearch.Rows[e.RowIndex].Cells[1].FormattedValue == null || dgvSearch.Rows[e.RowIndex].Cells[1].FormattedValue.ToString().Trim() == "")
			{
				dgvSearch.Rows[e.RowIndex].Cells[2].Value = "";
				dgvSearch.Rows[e.RowIndex].Cells[2].Value = null;
			}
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dataAcess.forms.frmSearch));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.buttonX2 = new DevComponents.DotNetBar.ButtonX();
			this.btnSearch = new DevComponents.DotNetBar.ButtonX();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgvSearch = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.columnName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.columnValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.columnWhare = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.buttonX3 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
			this.panelEx1.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvSearch).BeginInit();
			base.SuspendLayout();
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.panelEx1.Controls.Add(this.buttonX2);
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx1.Location = new System.Drawing.Point(0, 0);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(531, 58);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 90;
			this.panelEx1.TabIndex = 0;
			this.panelEx1.Text = "شاشة البحث";
			this.panelEx1.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseDown);
			this.panelEx1.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseMove);
			this.panelEx1.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseUp);
			this.buttonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX2.Dock = System.Windows.Forms.DockStyle.Left;
			this.buttonX2.Image = (System.Drawing.Image)resources.GetObject("buttonX2.Image");
			this.buttonX2.Location = new System.Drawing.Point(0, 0);
			this.buttonX2.Name = "buttonX2";
			this.buttonX2.Size = new System.Drawing.Size(46, 58);
			this.buttonX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX2.TabIndex = 0;
			this.buttonX2.Click += new System.EventHandler(buttonX2_Click);
			this.btnSearch.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnSearch.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnSearch.Image = (System.Drawing.Image)resources.GetObject("btnSearch.Image");
			this.btnSearch.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnSearch.ImageTextSpacing = 5;
			this.btnSearch.Location = new System.Drawing.Point(426, 474);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(102, 37);
			this.btnSearch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnSearch.TabIndex = 4;
			this.btnSearch.Text = "بحث";
			this.btnSearch.Click += new System.EventHandler(btnRestoreDb_Click);
			this.tableLayoutPanel1.ColumnCount = 4;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgvSearch, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.btnSearch, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.buttonX3, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.buttonX1, 2, 1);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 58);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.Size = new System.Drawing.Size(531, 514);
			this.tableLayoutPanel1.TabIndex = 5;
			this.dgvSearch.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgvSearch.BackgroundColor = System.Drawing.SystemColors.Control;
			this.dgvSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvSearch.ColumnHeadersVisible = false;
			this.dgvSearch.Columns.AddRange(this.columnName, this.columnValue, this.columnWhare);
			this.tableLayoutPanel1.SetColumnSpan(this.dgvSearch, 4);
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgvSearch.DefaultCellStyle = dataGridViewCellStyle;
			this.dgvSearch.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvSearch.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
			this.dgvSearch.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgvSearch.Location = new System.Drawing.Point(3, 3);
			this.dgvSearch.Name = "dgvSearch";
			this.dgvSearch.RowHeadersVisible = false;
			this.dgvSearch.Size = new System.Drawing.Size(525, 465);
			this.dgvSearch.TabIndex = 5;
			this.dgvSearch.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(dgvSearch_CellBeginEdit);
			this.dgvSearch.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(dgvSearch_CellEndEdit);
			this.columnName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
			this.columnName.DefaultCellStyle = dataGridViewCellStyle2;
			this.columnName.Frozen = true;
			this.columnName.HeaderText = "columnName";
			this.columnName.Name = "columnName";
			this.columnName.ReadOnly = true;
			this.columnName.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.columnName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.columnName.Width = 21;
			this.columnValue.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11.25f);
			this.columnValue.DefaultCellStyle = dataGridViewCellStyle3;
			this.columnValue.HeaderText = "columnValue";
			this.columnValue.Name = "columnValue";
			this.columnValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11.25f);
			this.columnWhare.DefaultCellStyle = dataGridViewCellStyle4;
			this.columnWhare.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
			this.columnWhare.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.columnWhare.HeaderText = "columnWhare";
			this.columnWhare.Name = "columnWhare";
			this.columnWhare.ToolTipText = "شرط البحث";
			this.buttonX3.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX3.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX3.Image = (System.Drawing.Image)resources.GetObject("buttonX3.Image");
			this.buttonX3.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX3.ImageTextSpacing = 5;
			this.buttonX3.Location = new System.Drawing.Point(324, 474);
			this.buttonX3.Name = "buttonX3";
			this.buttonX3.Size = new System.Drawing.Size(96, 37);
			this.buttonX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX3.TabIndex = 4;
			this.buttonX3.Text = "تفريغ";
			this.buttonX3.Click += new System.EventHandler(buttonX3_Click);
			this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.buttonX1.Image = (System.Drawing.Image)resources.GetObject("buttonX1.Image");
			this.buttonX1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX1.ImageTextSpacing = 5;
			this.buttonX1.Location = new System.Drawing.Point(222, 474);
			this.buttonX1.Name = "buttonX1";
			this.buttonX1.Size = new System.Drawing.Size(96, 37);
			this.buttonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX1.TabIndex = 4;
			this.buttonX1.Text = "اغلاق";
			this.buttonX1.Click += new System.EventHandler(buttonX2_Click);
			base.AcceptButton = this.btnSearch;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.buttonX1;
			base.ClientSize = new System.Drawing.Size(531, 572);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Controls.Add(this.panelEx1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmSearch";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			this.Text = "frmSearch";
			this.panelEx1.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgvSearch).EndInit();
			base.ResumeLayout(false);
		}
	}
}
