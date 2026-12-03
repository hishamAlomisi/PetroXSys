using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using Station_System.BL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;

namespace Station_System.PL
{
	public class frm_arbahLock : dataAcess.BaseForm
	{
		private sealed class ProfitRequest
		{
			internal string Level;

			internal string DateFilter;

			internal string GroupId;

			internal string CustomersFather;

			internal string SuppliersFather;

			internal bool FilterGroup;

			internal bool IncludeValues;

		}

		private sealed class ProfitResult : IDisposable
		{
			internal DataTable Table;

			internal readonly HashSet<int> RedRows = new HashSet<int>();

			internal string UserFilter;

			internal string ExpenseFilter;

			internal string IncomeFilter;

			internal decimal LastAmount;

			internal decimal Expenses;

			internal decimal Income;

			public void Dispose()
			{
				if (Table != null)
				{
					Table.Dispose();
				}
			}
		}

		private sealed class ProfitRowAppearance
		{
			internal DataGridViewCellStyle Style;

			internal DataGridViewCellStyle[] Cells;

			internal int Height;

			internal int MinimumHeight;

			internal int DividerHeight;

			internal bool Selected;

			internal bool ReadOnly;

			internal bool Visible;

			internal bool Frozen;

			internal ProfitRowAppearance(DataGridViewRow row)
			{
				Style = row.DefaultCellStyle.Clone();
				Cells = new DataGridViewCellStyle[row.Cells.Count];
				for (int i = 0; i < row.Cells.Count; i++)
				{
					if (row.Cells[i].HasStyle)
					{
						Cells[i] = row.Cells[i].Style.Clone();
					}
				}
				Height = row.Height;
				MinimumHeight = row.MinimumHeight;
				DividerHeight = row.DividerHeight;
				Selected = row.Selected;
				ReadOnly = row.ReadOnly;
				Visible = row.Visible;
				Frozen = row.Frozen;
			}

			internal void Restore(DataGridViewRow row)
			{
				row.DefaultCellStyle = Style.Clone();
				for (int i = 0; i < Cells.Length && i < row.Cells.Count; i++)
				{
					row.Cells[i].Style = ((Cells[i] == null) ? null : Cells[i].Clone());
				}
				row.MinimumHeight = MinimumHeight;
				row.Height = Height;
				row.DividerHeight = DividerHeight;
				row.ReadOnly = ReadOnly;
				row.Visible = Visible;
				row.Frozen = Frozen;
				row.Selected = Selected;
			}
		}

		private sealed class ProfitGridAppearance : IDisposable
		{
			internal readonly object Source;

			internal readonly DataGridViewColumnHeadersHeightSizeMode HeaderSizing;

			private readonly int headerHeight;

			private readonly int firstRow;

			private readonly int firstColumn;

			private readonly int horizontalOffset;

			private readonly int currentRow;

			private readonly int currentColumn;

			private readonly bool autoGenerate;

			private readonly DataGridViewAutoSizeColumnsMode autoColumns;

			private readonly DataGridViewAutoSizeRowsMode autoRows;

			private readonly DataGridViewCellStyle gridStyle;

			private readonly DataGridViewCellStyle alternatingStyle;

			private readonly DataGridViewCellStyle rowsStyle;

			private readonly DataGridViewCellStyle headerStyle;

			private readonly DataGridViewCellStyle rowHeaderStyle;

			private readonly List<DataGridViewColumn> columns = new List<DataGridViewColumn>();

			private readonly List<int> displayIndexes = new List<int>();

			private readonly List<ProfitRowAppearance> rows = new List<ProfitRowAppearance>();

			private readonly List<Point> selectedCells = new List<Point>();

			private readonly string sortedColumn;

			private readonly System.Windows.Forms.SortOrder sortOrder;

			internal ProfitGridAppearance(DataGridView grid)
			{
				Source = grid.DataSource;
				HeaderSizing = grid.ColumnHeadersHeightSizeMode;
				headerHeight = grid.ColumnHeadersHeight;
				autoGenerate = grid.AutoGenerateColumns;
				autoColumns = grid.AutoSizeColumnsMode;
				autoRows = grid.AutoSizeRowsMode;
				gridStyle = grid.DefaultCellStyle.Clone();
				alternatingStyle = grid.AlternatingRowsDefaultCellStyle.Clone();
				rowsStyle = grid.RowsDefaultCellStyle.Clone();
				headerStyle = grid.ColumnHeadersDefaultCellStyle.Clone();
				rowHeaderStyle = grid.RowHeadersDefaultCellStyle.Clone();
				foreach (DataGridViewColumn column in grid.Columns)
				{
					columns.Add((DataGridViewColumn)column.Clone());
					displayIndexes.Add(column.DisplayIndex);
				}
				foreach (DataGridViewRow item in (IEnumerable)grid.Rows)
				{
					rows.Add(new ProfitRowAppearance(item));
				}
				foreach (DataGridViewCell selectedCell in grid.SelectedCells)
				{
					selectedCells.Add(new Point(selectedCell.ColumnIndex, selectedCell.RowIndex));
				}
				currentRow = ((grid.CurrentCell == null) ? (-1) : grid.CurrentCell.RowIndex);
				currentColumn = ((grid.CurrentCell == null) ? (-1) : grid.CurrentCell.ColumnIndex);
				firstRow = grid.FirstDisplayedScrollingRowIndex;
				firstColumn = grid.FirstDisplayedScrollingColumnIndex;
				horizontalOffset = grid.HorizontalScrollingOffset;
				sortedColumn = ((grid.SortedColumn == null) ? null : grid.SortedColumn.Name);
				sortOrder = grid.SortOrder;
			}

			internal void Restore(DataGridView grid)
			{
				grid.DataSource = null;
				grid.AutoGenerateColumns = false;
				grid.Columns.Clear();
				grid.DefaultCellStyle = gridStyle.Clone();
				grid.AlternatingRowsDefaultCellStyle = alternatingStyle.Clone();
				grid.RowsDefaultCellStyle = rowsStyle.Clone();
				grid.ColumnHeadersDefaultCellStyle = headerStyle.Clone();
				grid.RowHeadersDefaultCellStyle = rowHeaderStyle.Clone();
				grid.AutoSizeColumnsMode = autoColumns;
				grid.AutoSizeRowsMode = autoRows;
				grid.Columns.AddRange(columns.ToArray());
				grid.DataSource = Source;
				grid.AutoGenerateColumns = autoGenerate;
				for (int i = 0; i < columns.Count; i++)
				{
					grid.Columns[i].DisplayIndex = displayIndexes[i];
				}
				if (sortedColumn != null && grid.Columns.Contains(sortedColumn) && sortOrder != System.Windows.Forms.SortOrder.None)
				{
					grid.Sort(grid.Columns[sortedColumn], (sortOrder != System.Windows.Forms.SortOrder.Ascending) ? ListSortDirection.Descending : ListSortDirection.Ascending);
				}
				grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				grid.ColumnHeadersHeight = headerHeight;
				grid.ColumnHeadersHeightSizeMode = HeaderSizing;
				grid.ClearSelection();
				for (int j = 0; j < rows.Count && j < grid.Rows.Count; j++)
				{
					rows[j].Restore(grid.Rows[j]);
				}
				if (currentRow >= 0 && currentRow < grid.Rows.Count && currentColumn >= 0 && currentColumn < grid.Columns.Count)
				{
					grid.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(grid.Rows[currentRow].Cells[currentColumn]);
				}
				grid.ClearSelection();
				for (int k = 0; k < rows.Count && k < grid.Rows.Count; k++)
				{
					if (rows[k].Selected)
					{
						grid.Rows[k].Selected = true;
					}
				}
				foreach (Point selectedCell in selectedCells)
				{
					if (selectedCell.Y < grid.Rows.Count && selectedCell.X < grid.Columns.Count)
					{
						grid.Rows[selectedCell.Y].Cells[selectedCell.X].Selected = true;
					}
				}
				if (firstRow >= 0 && firstRow < grid.Rows.Count && grid.Rows[firstRow].Visible && !grid.Rows[firstRow].Frozen)
				{
					grid.FirstDisplayedScrollingRowIndex = firstRow;
				}
				if (firstColumn >= 0 && firstColumn < grid.Columns.Count && grid.Columns[firstColumn].Visible && !grid.Columns[firstColumn].Frozen)
				{
					grid.FirstDisplayedScrollingColumnIndex = firstColumn;
				}
				grid.HorizontalScrollingOffset = horizontalOffset;
			}

			public void Dispose()
			{
				foreach (DataGridViewColumn column in columns)
				{
					if (column.DataGridView == null)
					{
						column.Dispose();
					}
				}
			}
		}

		private readonly CancellationTokenSource loadCancellation = new CancellationTokenSource();

		private CancellationTokenSource profitOperationCancellation;

		private readonly Dictionary<Control, bool> busyControls = new Dictionary<Control, bool>();

		private readonly Font profitBoldFont = new Font("Tahoma", 8f, FontStyle.Bold);

		private readonly Font profitRegularFont = new Font("Tahoma", 8f, FontStyle.Regular);

		private readonly System.Windows.Forms.Timer profitStatusTimer = new System.Windows.Forms.Timer
		{
			Interval = 180
		};

		private EventHandler profitStatusTick;

		private bool profitHideStatusAtFinish;

		private bool isBusy;

		private bool dataInitialized;

		private bool bindingBranches;

		private bool profitResourcesDisposed;

		private bool profitIsClosing;

		private Task activeLoadTask = Task.FromResult(0);

		private string reportCaption;

		private string profitRefreshText;

		private Label profitLoadStatus;

		private string date_type;

		private Cls_Permissions per = new Cls_Permissions();

		private string masrofat;

		private string eradat;

		private string select_report;

		private string users;

		private string users2;

		private ReportDataSource rs = new ReportDataSource();

		private decimal amount;

		private decimal masrofats;

		private decimal eradats;

		private IContainer components;

		private DateTimePicker dtp_selected;

		private Button button2;

		private Button button6;

		private Button button1;

		private BalloonTip ballon;

		private DateTimePicker dtp_selected2;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private Label label7;

		private Label label11;

		private PanelEx panelEx2;

		private ComboBoxEx cmb_level;

		private ComboBoxEx cmb_showType;

		private GroupBox groupBox1;

		private Label label4;

		private Label label3;

		private Label label2;

		private Label label1;

		private Button button3;

		private Button button4;

		private TableLayoutPanel tableLayoutPanel1;

		private TableLayoutPanel tableLayoutPanel2;

		private ComboBoxEx cmb_branch;

		private Label label16;

		private DataGridViewX dgv_currency;

		public frm_arbahLock()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			InitializeProfitLoadingUI();
			FinancialReportLayout.Install(tableLayoutPanel1, panelEx2, dgv_currency, profitLoadStatus,
				new[] { new Control[] { label16, cmb_branch }, new Control[] { label11, cmb_showType, dtp_selected, dtp_selected2 }, new Control[] { label7, cmb_level } },
				new Control[] { button6, button1, button2, button3, button4 }, new Control[] { label1, label2, label3, label4 });
		}

		public void get_first()
		{
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			dtp_selected2.Format = DateTimePickerFormat.Custom;
			dtp_selected2.CustomFormat = "dd/MM/yyyy";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "toDay";
			dataTable.Rows[0]["sho_diplay"] = "حتى يوم";
			dataTable.Rows.Add();
			dataTable.Rows[1]["sho_type"] = "OneDay";
			dataTable.Rows[1]["sho_diplay"] = "خلال يوم";
			dataTable.Rows.Add();
			dataTable.Rows[2]["sho_type"] = "between";
			dataTable.Rows[2]["sho_diplay"] = "خلال الفترة من";
			dataTable.Rows.Add();
			dataTable.Rows[3]["sho_type"] = "OneMounth";
			dataTable.Rows[3]["sho_diplay"] = "خلال شهر ";
			dataTable.Rows.Add();
			dataTable.Rows[4]["sho_type"] = "Oneyear";
			dataTable.Rows[4]["sho_diplay"] = "خلال سنة ";
			cmb_showType.DataSource = dataTable;
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "AllLevels";
			dataTable2.Rows[0]["sho_diplay"] = "كـافة الفئات";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["sho_type"] = "1st";
			dataTable2.Rows[1]["sho_diplay"] = "المستوى الأول:1";
			dataTable2.Rows.Add();
			dataTable2.Rows[2]["sho_type"] = "2nd";
			dataTable2.Rows[2]["sho_diplay"] = "المستوى الثاني:2";
			dataTable2.Rows.Add();
			dataTable2.Rows[3]["sho_type"] = "3rd";
			dataTable2.Rows[3]["sho_diplay"] = "المستوى الثالث:3";
			dataTable2.Rows.Add();
			dataTable2.Rows[4]["sho_type"] = "4th";
			dataTable2.Rows[4]["sho_diplay"] = "المستوى الرابع:4";
			cmb_level.DataSource = dataTable2;
			cmb_level.DisplayMember = "sho_diplay";
			cmb_level.ValueMember = "sho_type";
		}

		public void get_showType()
		{
			try
			{
				if (cmb_showType.SelectedValue.ToString() == "toDay")
				{
					date_type = "thed<='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneDay")
				{
					date_type = "thed='" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "between")
				{
					dtp_selected2.Visible = true;
					date_type = "thed between '" + dtp_selected.Value.Date.ToString("M/d/yyyy") + "' and '" + dtp_selected2.Value.Date.ToString("M/d/yyyy") + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "OneMounth")
				{
					date_type = "month(thed)='" + dtp_selected.Value.Date.Month + "'";
				}
				else if (cmb_showType.SelectedValue.ToString() == "Oneyear")
				{
					date_type = "year(thed)='" + dtp_selected.Value.Date.Year + "'";
				}
			}
			catch
			{
			}
		}

		private void frm_arbahLock_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			get_first();
		}

		private void getUsers()
		{
		}

		public void general()
		{
			BeginProfitLoad(includeValues: false);
		}

		private async void button2_Click(object sender, EventArgs e)
		{
			if (isBusy)
			{
				if (profitOperationCancellation != null)
				{
					profitOperationCancellation.Cancel();
				}
			}
			else
			{
				await BeginProfitLoad(includeValues: true);
			}
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		public void printSelected()
		{
			try
			{
				if (dgv_currency.Rows.Count > 1)
				{
					int num = dgv_currency.Rows.Count - 1;
					List<Cls_AccountReports> list = new List<Cls_AccountReports>();
					list.Clear();
					frm_ShowReport frm_ShowReport = new frm_ShowReport();
					for (int i = 0; i < num; i++)
					{
						string currency = ((!(dgv_currency.Rows[i].Cells[4].Value.ToString() == "12") && !(dgv_currency.Rows[i].Cells[4].Value.ToString() == "13") && !(dgv_currency.Rows[i].Cells[4].Value.ToString() == "15")) ? "يمني" : "-");
						Cls_AccountReports item = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[i].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[i].Cells[1].Value.ToString(),
							currency = currency,
							accountname = dgv_currency.Rows[i].Cells[2].Value.ToString(),
							username = clsSettings.userName,
							time = DateTime.Now.ToString("dd/MM/yyyy"),
							type = "كشف حساب الأرباح والخسائر",
							ExchangeNameA = Program.dal.ExchangeNameA,
							ExchangeNameE = Program.dal.ExchangeNameE,
							AddressA = Program.dal.AddressA,
							AddressE = Program.dal.AddressE,
							Tell = Program.dal.Tell
						};
						list.Add(item);
					}
					frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".ArbaahAndKhasaerRpt.rdlc";
					rs.Name = "DataSet1";
					rs.Value = list;
					frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
					frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
					frm_ShowReport.ShowDialog();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void button6_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			if (button.Tag != null && button.Tag.ToString().Contains("false"))
			{
				MessageBox.Show("ليس لديك الصلاحية للقيام بهذه العملية", button.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				printSelected();
			}
		}

		public void styles(DataGridView dgSite)
		{
			try
			{
				for (int i = 0; i < dgSite.Rows.Count - 1; i++)
				{
					if (dgSite.Rows[i].Cells[4].Value.ToString() == "1")
					{
						dgSite.Rows[i].DefaultCellStyle.Font = profitBoldFont;
					}
					else if (dgSite.Rows[i].Cells[4].Value.ToString() == "2" || dgSite.Rows[i].Cells[4].Value.ToString() == "11" || dgSite.Rows[i].Cells[4].Value.ToString() == "22")
					{
						dgSite.Rows[i].DefaultCellStyle.Font = profitBoldFont;
					}
					else if (dgSite.Rows[i].Cells[4].Value.ToString() == "3")
					{
						dgSite.Rows[i].DefaultCellStyle.Font = profitBoldFont;
					}
					else if (dgSite.Rows[i].Cells[4].Value.ToString() == "12" || dgSite.Rows[i].Cells[4].Value.ToString() == "13")
					{
						dgSite.Rows[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
						dgSite.Rows[i].DefaultCellStyle.Font = profitBoldFont;
						dgSite.Rows[i].DefaultCellStyle.BackColor = SystemColors.Control;
						dgSite.Rows[i].DefaultCellStyle.ForeColor = Color.Black;
					}
					else if (dgSite.Rows[i].Cells[4].Value.ToString() == "4")
					{
						dgSite.Rows[i].DefaultCellStyle.Font = profitRegularFont;
					}
					else if (dgSite.Rows[i].Cells[4].Value.ToString() == "15")
					{
						dgSite.Rows[i].DefaultCellStyle.Font = profitBoldFont;
						dgSite.Rows[i].DefaultCellStyle.BackColor = Color.Moccasin;
					}
				}
				dgSite.Columns[3].Visible = false;
				dgSite.Columns[4].Visible = false;
			}
			catch
			{
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		public void get_values(DataGridView dgSite)
		{
			BeginProfitLoad(includeValues: true);
		}

		private void label11_Click(object sender, EventArgs e)
		{
		}

		private void dgv_totals_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void button3_Click(object sender, EventArgs e)
		{
		}

		private void button4_Click(object sender, EventArgs e)
		{
		}

		private void button3_Click_1(object sender, EventArgs e)
		{
		}

		private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!bindingBranches && !isBusy)
			{
			}
		}

		private void button3_Click_2(object sender, EventArgs e)
		{
			frm_container.get_container.فوارقصرفالعملاتToolStripMenuItem_Click(frm_container.get_container.فوارقصرفالعملاتToolStripMenuItem, e);
		}

		private void button4_Click_1(object sender, EventArgs e)
		{
			frm_container.get_container.قيودالإقفالToolStripMenuItem_Click(frm_container.get_container.قيودالإقفالToolStripMenuItem, e);
		}

		private void groupBox4_Enter(object sender, EventArgs e)
		{
		}

		private void panelEx2_Click(object sender, EventArgs e)
		{
		}

		private void cmb_showType_SelectedIndexChanged(object sender, EventArgs e)
		{
			dtp_selected2.Visible = Convert.ToString(cmb_showType.SelectedValue) == "between";
		}

		private async void frm_arbahLock_Shown(object sender, EventArgs e)
		{
			await BeginProfitLoad(includeValues: false);
		}

		private void frm_arbahLock_FormClosing(object sender, FormClosingEventArgs e)
		{
			profitIsClosing = true;
			if (profitOperationCancellation != null)
			{
				profitOperationCancellation.Cancel();
			}
			loadCancellation.Cancel();
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void InitializeProfitLoadingUI()
		{
			reportCaption = panelEx2.Text;
			profitRefreshText = button2.Text;
			profitLoadStatus = new Label
			{
				Name = "profitLoadStatus",
				AutoSize = true,
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleRight,
				ForeColor = Color.DarkSlateGray,
				Margin = new System.Windows.Forms.Padding(3),
				Visible = false
			};
			tableLayoutPanel1.SuspendLayout();
			tableLayoutPanel1.RowCount = 2;
			tableLayoutPanel1.RowStyles.Insert(0, new RowStyle(SizeType.AutoSize));
			tableLayoutPanel1.SetRow(dgv_currency, 1);
			tableLayoutPanel1.SetRow(tableLayoutPanel2, 1);
			tableLayoutPanel1.Controls.Add(profitLoadStatus, 0, 0);
			tableLayoutPanel1.SetColumnSpan(profitLoadStatus, 2);
			tableLayoutPanel1.ResumeLayout();
			base.Disposed += ProfitDisposed;
		}

		private Task BeginProfitLoad(bool includeValues)
		{
			if (isBusy || base.IsDisposed || base.Disposing || profitIsClosing)
			{
				return activeLoadTask;
			}
			activeLoadTask = RefreshReportAsync(includeValues);
			return activeLoadTask;
		}

		private void ProfitDisposed(object sender, EventArgs e)
		{
			if (profitResourcesDisposed)
			{
				return;
			}
			profitResourcesDisposed = true;
			StopProfitStatusDelay();
			profitStatusTimer.Dispose();
			loadCancellation.Cancel();
			profitBoldFont.Dispose();
			profitRegularFont.Dispose();
			Task task = activeLoadTask;
			if (task.IsCompleted)
			{
				loadCancellation.Dispose();
				return;
			}
			task.ContinueWith(delegate
			{
				loadCancellation.Dispose();
			}, TaskScheduler.Default);
		}

		private void StopProfitStatusDelay()
		{
			profitStatusTimer.Stop();
			if (profitStatusTick != null)
			{
				profitStatusTimer.Tick -= profitStatusTick;
			}
			profitStatusTick = null;
		}

		private void ShowProfitDelayedStatus(CancellationTokenSource operation)
		{
			if (operation != null && !base.IsDisposed && !base.Disposing && !profitIsClosing && isBusy && profitOperationCancellation == operation && !operation.IsCancellationRequested)
			{
				profitLoadStatus.Visible = true;
			}
		}

		private void UpdateProfitProgress(CancellationTokenSource operation, FinancialReportLoadProgress value)
		{
			if (operation != null && !base.IsDisposed && !base.Disposing && !profitIsClosing && isBusy && profitOperationCancellation == operation && !operation.IsCancellationRequested)
			{
				profitLoadStatus.Text = value.Message + " (" + value.ElapsedSeconds + " ثانية)";
			}
		}

		private void SetBusy(bool value, string message)
		{
			if (profitIsClosing || base.IsDisposed || base.Disposing)
			{
				return;
			}
			isBusy = value;
			SuspendLayout();
			tableLayoutPanel1.SuspendLayout();
			tableLayoutPanel2.SuspendLayout();
			groupBox4.SuspendLayout();
			groupBox3.SuspendLayout();
			try
			{
				StopProfitStatusDelay();
				if (value)
				{
					profitHideStatusAtFinish = false;
					busyControls.Clear();
					Control[] array = new Control[10] { cmb_branch, cmb_showType, cmb_level, dtp_selected, dtp_selected2, button2, button6, button3, button4, dgv_currency };
					foreach (Control control in array)
					{
						busyControls.Add(control, control.Enabled);
						if (control != button2)
						{
							control.Enabled = false;
						}
					}
					profitRefreshText = button2.Text;
					button2.Text = "إيقاف التحميل";
					button2.Enabled = true;
					profitLoadStatus.Text = message;
					profitLoadStatus.ForeColor = Color.DarkSlateGray;
					CancellationTokenSource operation = profitOperationCancellation;
					if (operation != null)
					{
						profitStatusTick = delegate
						{
							StopProfitStatusDelay();
							ShowProfitDelayedStatus(operation);
						};
						profitStatusTimer.Tick += profitStatusTick;
						profitStatusTimer.Start();
					}
				}
				else
				{
					if (profitHideStatusAtFinish && profitLoadStatus.Visible)
					{
						profitLoadStatus.Visible = false;
					}
					foreach (KeyValuePair<Control, bool> busyControl in busyControls)
					{
						busyControl.Key.Enabled = busyControl.Value;
					}
					busyControls.Clear();
					button2.Text = profitRefreshText;
					profitHideStatusAtFinish = false;
				}
				base.UseWaitCursor = value;
				if (panelEx2.Text != reportCaption)
				{
					panelEx2.Text = reportCaption;
				}
			}
			finally
			{
				groupBox3.ResumeLayout(performLayout: false);
				groupBox4.ResumeLayout(performLayout: false);
				tableLayoutPanel2.ResumeLayout(performLayout: false);
				tableLayoutPanel1.ResumeLayout(performLayout: true);
				ResumeLayout(performLayout: true);
			}
		}

		private async Task InitializeDataAsync(CancellationToken token, IProgress<FinancialReportLoadProgress> progress)
		{
			if (dataInitialized)
			{
				return;
			}
			DataTable branches = await FinancialReportDataLoader.RunAsync("فروع الأرباح والخسائر", delegate(FinancialReportReadSession session)
			{
				using (DataSet dataSet = session.GetDataSet("select convert(varchar,id) as sho_type,case when userGroupName='مدراء النظام' then 'المركز الرئيسي' else userGroupName end as sho_diplay from tblUserGroup where userGroupName='مدراء النظام';select convert(varchar,id) as sho_type,case when userGroupName='مدراء النظام' then 'المركز الرئيسي' else userGroupName end as sho_diplay from tblUserGroup where userGroupName<>'مدراء النظام';"))
				{
					DataTable dataTable = new DataTable();
					try
					{
						dataTable.Columns.Add("sho_type");
						dataTable.Columns.Add("sho_diplay");
						dataTable.Rows.Add("all", "<كافة الفروع>");
						dataTable.Merge(dataSet.Tables[0]);
						if (dataTable.Rows.Count >= 2)
						{
							dataTable.Rows[0][0] = dataTable.Rows[1][0];
						}
						dataTable.Merge(dataSet.Tables[1]);
						return dataTable;
					}
					catch
					{
						dataTable.Dispose();
						throw;
					}
				}
			}, token, progress);
			if (base.IsDisposed || base.Disposing || profitIsClosing || token.IsCancellationRequested)
			{
				branches.Dispose();
				token.ThrowIfCancellationRequested();
				return;
			}
			object previous = cmb_branch.DataSource;
			string oldDisplay = cmb_branch.DisplayMember;
			string oldValue = cmb_branch.ValueMember;
			bindingBranches = true;
			try
			{
				cmb_branch.DataSource = branches;
				cmb_branch.DisplayMember = "sho_diplay";
				cmb_branch.ValueMember = "sho_type";
				bool allowed = clsSettings.userGroupName.Contains("مدراء النظام");
				if (!allowed)
				{
					cmb_branch.Text = clsSettings.userGroupName;
				}
				busyControls[cmb_branch] = allowed;
				cmb_branch.Enabled = false;
				dataInitialized = true;
				DataTable oldTable = previous as DataTable;
				if (oldTable != null && oldTable != branches)
				{
					oldTable.Dispose();
				}
			}
			catch
			{
				cmb_branch.DataSource = previous;
				cmb_branch.DisplayMember = oldDisplay;
				cmb_branch.ValueMember = oldValue;
				branches.Dispose();
				throw;
			}
			finally
			{
				bindingBranches = false;
			}
		}

		private ProfitRequest CaptureRequest(bool includeValues)
		{
			get_showType();
			bool flag = ((isBusy && busyControls.ContainsKey(cmb_branch)) ? busyControls[cmb_branch] : cmb_branch.Enabled);
			bool filterGroup = cmb_branch.SelectedIndex >= 0 && (flag ? (cmb_branch.SelectedIndex != 0) : (cmb_branch.SelectedIndex > 0));
			return new ProfitRequest
			{
				Level = Convert.ToString(cmb_level.SelectedValue),
				DateFilter = date_type,
				GroupId = (flag ? Convert.ToString(cmb_branch.SelectedValue) : Program.groupUser_id.ToString()),
				FilterGroup = filterGroup,
				IncludeValues = includeValues,
				CustomersFather = Station_System.Properties.Settings.Default.cusomersFather,
				SuppliersFather = Station_System.Properties.Settings.Default.mordenID
			};
		}

		private async Task RefreshReportAsync(bool includeValues)
		{
			if (isBusy || base.IsDisposed || base.Disposing || profitIsClosing || loadCancellation.IsCancellationRequested)
			{
				return;
			}
			Exception failure = null;
			bool cancelled = false;
			bool completed = false;
			CancellationTokenSource operation = CancellationTokenSource.CreateLinkedTokenSource(loadCancellation.Token);
			try
			{
				profitOperationCancellation = operation;
				SetBusy(value: true, dataInitialized ? "جار\u064d إعداد التقرير..." : "جار\u064d تحميل الفروع...");
				try
				{
					Progress<FinancialReportLoadProgress> progress = new Progress<FinancialReportLoadProgress>(delegate(FinancialReportLoadProgress value)
					{
						UpdateProfitProgress(operation, value);
					});
					if (!dataInitialized)
					{
						await InitializeDataAsync(operation.Token, progress);
					}
					if (base.IsDisposed || base.Disposing || profitIsClosing)
					{
						return;
					}
					operation.Token.ThrowIfCancellationRequested();
					ProfitRequest request = CaptureRequest(includeValues);
					profitLoadStatus.Text = "جار\u064d إعداد التقرير...";
					using (ProfitResult result = await FinancialReportDataLoader.RunAsync("الأرباح والخسائر", (FinancialReportReadSession session) => BuildProfitReport(session, request), operation.Token, progress))
					{
						if (base.IsDisposed || base.Disposing || profitIsClosing)
						{
							return;
						}
						operation.Token.ThrowIfCancellationRequested();
						PublishProfitReport(result, includeValues);
					}
					completed = true;
				}
				catch (OperationCanceledException)
				{
					cancelled = true;
				}
				catch (Exception ex2)
				{
					Exception error = ex2;
					failure = error;
				}
				finally
				{
					if (profitOperationCancellation == operation)
					{
						profitOperationCancellation = null;
					}
					if (!base.IsDisposed && !base.Disposing && !profitIsClosing)
					{
						profitHideStatusAtFinish = completed;
						SetBusy(value: false, null);
					}
				}
			}
			finally
			{
				if (operation != null)
				{
					((IDisposable)operation).Dispose();
				}
			}
			if (base.IsDisposed || base.Disposing || profitIsClosing)
			{
				return;
			}
			if (completed)
			{
				profitLoadStatus.Visible = false;
			}
			else if (cancelled)
			{
				profitLoadStatus.Visible = true;
				profitLoadStatus.Text = "أ\u064fلغي التحميل. بقي التقرير السابق معروض\u064bا؛ اضغط تحديث للمحاولة مجدد\u064bا.";
			}
			else if (failure != null)
			{
				profitLoadStatus.Visible = true;
				profitLoadStatus.ForeColor = Color.DarkRed;
				profitLoadStatus.Text = failure.Message + " بقي التقرير السابق معروض\u064bا؛ اضغط تحديث للمحاولة مجدد\u064bا.";
				if (!(failure is FinancialReportLoadException))
				{
					MessageBox.Show(failure.Message + "\nبقي التقرير السابق معروض\u064bا.", "الأرباح والخسائر");
				}
			}
		}

		private static string NumericKey(object value)
		{
			string text = Convert.ToString(value, CultureInfo.InvariantCulture);
			decimal result;
			return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out result) ? result.ToString("G29", CultureInfo.InvariantCulture) : text;
		}

		private static DataRow RootAccount(FinancialReportReadSession session, string name, string excluded)
		{
			DataTable table = session.GetTable("select tblAccounts.id,tblAccounts.accountnumber,accountname,fathernumber,accountreference from tblAccounts where tblAccounts.accountname like '%" + name + "%' and id not in(" + excluded + ")");
			if (table.Rows.Count == 0)
			{
				throw new InvalidOperationException("لم يوجد الحساب الرئيسي المطلوب للتقرير.");
			}
			return table.Rows[0];
		}

		private static string GroupFilter(FinancialReportReadSession session, ProfitRequest request)
		{
			if (!request.FilterGroup)
			{
				return " ";
			}
			string groupId = request.GroupId;
			string text = "";
			DataTable table = session.GetTable("select accountgroupID from tbl_users_accounts where usergroupID=" + groupId);
			if (table.Rows.Count == 0)
			{
				text = "77528883";
			}
			else
			{
				DataTable table2 = session.GetTable("select accountslist from tblAccountsGroups where id=" + table.Rows[0][0]);
				text = ((table2.Rows.Count == 0 || table2.Rows[0][0].ToString() == "" || table2.Rows[0][0].ToString() == " ") ? "77528883" : table2.Rows[0][0].ToString());
			}
			DataTable table3 = session.GetTable("select accountID from tbl_Accounts_permessions where groupID=" + groupId);
			if (table3.Rows.Count > 0)
			{
				if (text == "")
				{
					text = "775288883";
				}
				foreach (DataRow row in table3.Rows)
				{
					text = text + "," + row[0];
				}
			}
			DataTable table4 = session.GetTable("select DISTINCT tblAccounts.id,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + groupId + " ");
			string[] array = new string[2] { request.CustomersFather, request.SuppliersFather };
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i];
				DataTable table5 = session.GetTable("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + groupId + " and accountnumber like '" + text2 + "%' and accountnumber<>" + text2);
				if (table5.Rows.Count > 0)
				{
					table4.Merge(session.GetTable("select " + ((i == 1) ? "DISTINCT " : " ") + "tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + table5.Rows[0][0]?.ToString() + "%'  and accountnumber<>" + table5.Rows[0][0]));
				}
			}
			string text3 = " and accountID in(";
			if (table4.Rows.Count > 0)
			{
				List<string> list = new List<string>();
				foreach (DataRow row2 in table4.Rows)
				{
					if (row2[0].ToString() != "" && row2[0].ToString() != " ")
					{
						list.Add(row2[0].ToString());
					}
				}
				text3 = text3 + string.Join(",", list) + ((text == "") ? "" : ("," + text)) + ") ";
			}
			else
			{
				text3 = text3 + ((text == "") ? "556633,7744555" : text) + ") ";
			}
			return text3.Replace(", ", ",").Replace(" ,", ",").Replace(",,", ",")
				.Replace(",)", ")");
		}

		private static List<DataRow> FindChildren(DataTable accounts, string number)
		{
			string text = NumericKey(number);
			List<DataRow> list = new List<DataRow>();
			foreach (DataRow row in accounts.Rows)
			{
				if (NumericKey(row["fathernumber"]) == text)
				{
					list.Add(row);
				}
			}
			return list;
		}

		private static int Depth(string level)
		{
			int result;
			switch (level)
			{
			default:
				result = 4;
				break;
			case "3rd":
				result = 3;
				break;
			case "2nd":
				result = 2;
				break;
			case "1st":
				result = 1;
				break;
			}
			return result;
		}

		private static void AddRow(DataTable table, string name, string number, string level)
		{
			var row = table.Rows.Add(DBNull.Value, DBNull.Value, name, number, level);
			if (level == "11" || level == "22" || level == "12" || level == "13" || level == "15")
				dataAcess.Presentation.GridSummaryRows.Mark(row);
		}

		private static ProfitResult BuildProfitReport(FinancialReportReadSession session, ProfitRequest request)
		{
			ProfitResult profitResult = new ProfitResult();
			profitResult.UserFilter = GroupFilter(session, request);
			DataTable table = session.GetTable("select accountslist from tblAccountsGroups where id=5");
			string excluded = ((table.Rows.Count == 0 || table.Rows[0][0].ToString() == "" || table.Rows[0][0].ToString() == " ") ? "0" : table.Rows[0][0].ToString());
			DataRow dataRow = RootAccount(session, "المصروفات", excluded);
			DataRow dataRow2 = RootAccount(session, "الإيرادات", excluded);
			DataTable table2 = session.GetTable("select * from tblaccounts");
			int num = Depth(request.Level);
			List<string> list = new List<string>();
			HashSet<string> hashSet = new HashSet<string>();
			List<string> list2 = new List<string>();
			DataRow[] array = new DataRow[2] { dataRow, dataRow2 };
			foreach (DataRow dataRow3 in array)
			{
				if (dataRow3["fathernumber"].ToString() != "0" || dataRow3["accountreference"].ToString() != "حساب الأرباح والخسائر" || num < 2)
				{
					continue;
				}
				string text = dataRow3["accountnumber"].ToString();
				if (hashSet.Add(NumericKey(text)))
				{
					list.Add(text);
				}
				if (num < 3)
				{
					continue;
				}
				foreach (DataRow item in FindChildren(table2, text))
				{
					string text2 = item["accountnumber"].ToString();
					if (hashSet.Add(NumericKey(text2)))
					{
						list.Add(text2);
					}
					if (num < 4)
					{
						continue;
					}
					foreach (DataRow item2 in FindChildren(table2, text2))
					{
						string text3 = item2["accountnumber"].ToString();
						if (hashSet.Add(NumericKey(text3)))
						{
							list.Add(text3);
						}
						foreach (DataRow item3 in FindChildren(table2, text3))
						{
							list2.Add(item3["accountnumber"].ToString());
						}
					}
				}
			}
			Dictionary<string, DataTable> dictionary = new Dictionary<string, DataTable>();
			if (list.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder("SET NOCOUNT ON;");
				foreach (string item4 in list)
				{
					stringBuilder.Append("select * from tblaccounts where fathernumber=").Append(item4).Append(" ;");
				}
				DataSet dataSet = session.GetDataSet(stringBuilder.ToString());
				for (int j = 0; j < list.Count; j++)
				{
					dictionary[NumericKey(list[j])] = dataSet.Tables[j];
				}
			}
			HashSet<string> hashSet2 = new HashSet<string>();
			if (list2.Count > 0)
			{
				DataTable table3 = session.GetTable("select DISTINCT accountnumber from view1 where accountnumber in(" + string.Join(",", list2) + ") " + profitResult.UserFilter);
				foreach (DataRow row in table3.Rows)
				{
					hashSet2.Add(NumericKey(row[0]));
				}
			}
			profitResult.Table = new DataTable();
			string[] array2 = new string[5] { "الحالة", "القيمة الجزئية", "اسم الحساب", "رقم الحساب", " المستوى" };
			foreach (string columnName in array2)
			{
				profitResult.Table.Columns.Add(columnName);
			}
			profitResult.ExpenseFilter = AddSection(profitResult.Table, dataRow, income: false, num, dictionary, hashSet2);
			profitResult.IncomeFilter = AddSection(profitResult.Table, dataRow2, income: true, num, dictionary, hashSet2);
			AddRow(profitResult.Table, "الاجـــمالي ", dataRow2["accountnumber"].ToString(), "15");
			if (request.IncludeValues)
			{
				FillProfitValues(session, profitResult, request);
			}
			return profitResult;
		}

		private static string AddSection(DataTable table, DataRow root, bool income, int depth, Dictionary<string, DataTable> children, HashSet<string> present)
		{
			string text = root["accountnumber"].ToString();
			string result = "";
			if (root["fathernumber"].ToString() == "0" && root["accountreference"].ToString() == "حساب الأرباح والخسائر")
			{
				AddRow(table, income ? "     الأيـــــــــــــرادات" : " المصـــــــروفات", text, "1");
				result = "view1.accountnumber in(" + text;
				if (depth >= 2 && children.TryGetValue(NumericKey(text), out var value))
				{
					foreach (DataRow row in value.Rows)
					{
						string text2 = row["accountnumber"].ToString();
						AddRow(table, row["accountname"].ToString(), text2, "2");
						result = result + "," + text2;
						if (depth >= 3 && children.TryGetValue(NumericKey(text2), out var value2))
						{
							foreach (DataRow row2 in value2.Rows)
							{
								string text3 = row2["accountnumber"].ToString();
								AddRow(table, "------" + row2["accountname"], text3, "3");
								result = result + "," + text3;
								if (depth >= 4 && children.TryGetValue(NumericKey(text3), out var value3))
								{
									foreach (DataRow row3 in value3.Rows)
									{
										string text4 = row3["accountnumber"].ToString();
										if (present.Contains(NumericKey(text4)))
										{
											AddRow(table, "                       " + row3["accountname"], text4, "4");
											result = result + "," + text4;
										}
									}
								}
								AddRow(table, (income ? "------(إجمالــي " : "------( إجمالــي ") + row2["accountname"]?.ToString() + ")", text3, "11");
							}
						}
						AddRow(table, (income ? "<<إجمالــي " : "<< إجمالــي ") + row["accountname"]?.ToString() + ">>", text2, "22");
					}
				}
				result += ")";
			}
			AddRow(table, income ? "اجمــــالي الإيرادات" : "اجمــــالي المصروفات", text, income ? "13" : "12");
			return result;
		}

		private static void FillProfitValues(FinancialReportReadSession session, ProfitResult result, ProfitRequest request)
		{
			List<string> list = new List<string>();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (DataRow row in result.Table.Rows)
			{
				if (row[4].ToString() != "1" && row[4].ToString() != "2" && row[4].ToString() != "3" && hashSet.Add(row[3].ToString()))
				{
					list.Add(row[3].ToString());
				}
			}
			StringBuilder stringBuilder = new StringBuilder("SET NOCOUNT ON;");
			foreach (string item in list)
			{
				stringBuilder.Append("select case when sum(exchangeamount)=0 then 0 else sum(exchangeamount) end as totales from view1 where accountnumber like '").Append(item).Append("%' and ")
					.Append(request.DateFilter)
					.Append(' ')
					.Append(result.UserFilter)
					.Append(';');
			}
			DataSet dataSet = session.GetDataSet(stringBuilder.ToString());
			Dictionary<string, decimal> dictionary = new Dictionary<string, decimal>();
			HashSet<string> hashSet2 = new HashSet<string>();
			for (int i = 0; i < list.Count; i++)
			{
				var rows = dataSet.Tables[i].Rows;
				if (rows.Count == 0 || rows[0].IsNull(0))
				{
					hashSet2.Add(list[i]);
					dictionary[list[i]] = 0m;
				}
				else
				{
					dictionary[list[i]] = Convert.ToDecimal(rows[0][0]);
				}
			}
			for (int j = 0; j < result.Table.Rows.Count; j++)
			{
				session.CancellationToken.ThrowIfCancellationRequested();
				DataRow dataRow2 = result.Table.Rows[j];
				string text2 = dataRow2[4].ToString();
				if (text2 == "1" || text2 == "2" || text2 == "3")
				{
					continue;
				}
				decimal num = (result.LastAmount = dictionary[dataRow2[3].ToString()]);
				if (num == 0m)
				{
					if (hashSet2.Contains(dataRow2[3].ToString()))
					{
						dataRow2[1] = "";
					}
				}
				else if (text2 == "12" || text2 == "13")
				{
					dataRow2[0] = ((num < 0m) ? ("(" + dataAcess.DisplayNumbers.Format(-num) + ")") : dataAcess.DisplayNumbers.Format(num));
					dataRow2[1] = ((num < 0m) ? "-" : "+");
					if (num < 0m)
					{
						result.RedRows.Add(j);
					}
					if (text2 == "12")
					{
						result.Expenses = num;
					}
					else
					{
						result.Income = num;
					}
				}
				else if (text2 == "15")
				{
					decimal num2 = result.Income + result.Expenses;
					dataRow2[0] = ((num2 < 0m) ? ("(" + dataAcess.DisplayNumbers.Format(-num2) + ")") : dataAcess.DisplayNumbers.Format(num2));
					dataRow2[1] = ((num2 < 0m) ? "-" : "+");
					if (num2 < 0m)
					{
						result.RedRows.Add(j);
					}
				}
				else
				{
					dataRow2[0] = ((num < 0m) ? "-" : "+");
					dataRow2[1] = ((num < 0m) ? ("(" + dataAcess.DisplayNumbers.Format(-num) + ")") : dataAcess.DisplayNumbers.Format(num));
					if (num < 0m)
					{
						result.RedRows.Add(j);
					}
				}
			}
			dataSet.Dispose();
		}

		private void PublishProfitReport(ProfitResult result, bool includeValues)
		{
			if (result.Table == null || result.Table.Columns.Count != 5 || result.Table.Rows.Count == 0)
			{
				throw new InvalidOperationException("بيانات التقرير غير مكتملة.");
			}
			decimal num = amount;
			decimal num2 = masrofats;
			decimal num3 = eradats;
			string text = users;
			string text2 = users2;
			string text3 = masrofat;
			string text4 = eradat;
			string text5 = select_report;
			using (ProfitGridAppearance profitGridAppearance = new ProfitGridAppearance(dgv_currency))
			{
				dgv_currency.SuspendLayout();
				try
				{
					dgv_currency.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
					dgv_currency.DataSource = result.Table;
					dgv_currency.Columns[0].Width = 130;
					dgv_currency.Columns[1].Width = 150;
					dgv_currency.Columns[2].Width = Math.Max(20, dgv_currency.Width - 285);
					dgv_currency.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dgv_currency.Rows[result.Table.Rows.Count - 1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					styles(dgv_currency);
					foreach (int redRow in result.RedRows)
					{
						dgv_currency.Rows[redRow].DefaultCellStyle.ForeColor = Color.Red;
					}
					users = " ";
					users2 = result.UserFilter;
					masrofat = result.ExpenseFilter;
					eradat = result.IncomeFilter;
					if (includeValues)
					{
						amount = result.LastAmount;
						masrofats = result.Expenses;
						eradats = result.Income;
					}
					result.Table = null;
					if (profitGridAppearance.Source is DataTable dataTable && dataTable != dgv_currency.DataSource)
					{
						dataTable.Dispose();
					}
				}
				catch
				{
					amount = num;
					masrofats = num2;
					eradats = num3;
					users = text;
					users2 = text2;
					masrofat = text3;
					eradat = text4;
					select_report = text5;
					profitGridAppearance.Restore(dgv_currency);
					throw;
				}
				finally
				{
					dgv_currency.ColumnHeadersHeightSizeMode = profitGridAppearance.HeaderSizing;
					dgv_currency.ResumeLayout();
				}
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dtp_selected2 = new System.Windows.Forms.DateTimePicker();
			this.button6 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.cmb_branch = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label16 = new System.Windows.Forms.Label();
			this.cmb_level = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label7 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.button4 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgv_currency = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.tableLayoutPanel2.SuspendLayout();
			base.SuspendLayout();
			this.dtp_selected2.Font = new System.Drawing.Font("Tahoma", 7f);
			this.dtp_selected2.Location = new System.Drawing.Point(215, 81);
			this.dtp_selected2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected2.Name = "dtp_selected2";
			this.dtp_selected2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected2.Size = new System.Drawing.Size(96, 22);
			this.dtp_selected2.TabIndex = 1021;
			this.dtp_selected2.Visible = false;
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button6.Image = Station_System.Properties.Resources.Print1;
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(102, 19);
			this.button6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(108, 84);
			this.button6.TabIndex = 554;
			this.button6.Text = "طباعة الكل";
			this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(button6_Click);
			this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Exit;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(9, 19);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(89, 84);
			this.button1.TabIndex = 553;
			this.button1.Text = "خـــروج";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Sync1;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(373, 195);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(108, 47);
			this.button2.TabIndex = 11;
			this.button2.Text = "تحــــــــديث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 7f);
			this.dtp_selected.Location = new System.Drawing.Point(215, 50);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(96, 22);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.ValueChanged += new System.EventHandler(dtp_selected_ValueChanged);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.groupBox4.Controls.Add(this.button2);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Controls.Add(this.button4);
			this.groupBox4.Controls.Add(this.button3);
			this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
			this.groupBox4.Location = new System.Drawing.Point(2, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(485, 253);
			this.groupBox4.TabIndex = 266;
			this.groupBox4.TabStop = false;
			this.groupBox4.Enter += new System.EventHandler(groupBox4_Enter);
			this.groupBox3.Controls.Add(this.cmb_branch);
			this.groupBox3.Controls.Add(this.label16);
			this.groupBox3.Controls.Add(this.button1);
			this.groupBox3.Controls.Add(this.button6);
			this.groupBox3.Controls.Add(this.cmb_level);
			this.groupBox3.Controls.Add(this.cmb_showType);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.dtp_selected2);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Controls.Add(this.dtp_selected);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(5, 65);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(477, 123);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.cmb_branch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
			this.cmb_branch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_branch.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_branch.DisplayMember = "Text";
			this.cmb_branch.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_branch.Enabled = false;
			this.cmb_branch.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_branch.FocusHighlightEnabled = true;
			this.cmb_branch.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_branch.ForeColor = System.Drawing.Color.Black;
			this.cmb_branch.FormattingEnabled = true;
			this.cmb_branch.ItemHeight = 19;
			this.cmb_branch.Location = new System.Drawing.Point(215, 19);
			this.cmb_branch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_branch.Name = "cmb_branch";
			this.cmb_branch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_branch.Size = new System.Drawing.Size(218, 25);
			this.cmb_branch.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_branch.TabIndex = 1024;
			this.cmb_branch.SelectedIndexChanged += new System.EventHandler(cmb_branch_SelectedIndexChanged);
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = System.Drawing.Color.Black;
			this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label16.Location = new System.Drawing.Point(436, 22);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(36, 17);
			this.label16.TabIndex = 1025;
			this.label16.Text = "الفرع";
			this.cmb_level.DisplayMember = "Text";
			this.cmb_level.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.cmb_level.FormattingEnabled = true;
			this.cmb_level.ItemHeight = 22;
			this.cmb_level.Location = new System.Drawing.Point(315, 79);
			this.cmb_level.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_level.Name = "cmb_level";
			this.cmb_level.Size = new System.Drawing.Size(118, 28);
			this.cmb_level.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_level.TabIndex = 1023;
			this.cmb_level.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged);
			this.cmb_showType.DisplayMember = "Text";
			this.cmb_showType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.ItemHeight = 19;
			this.cmb_showType.Location = new System.Drawing.Point(315, 49);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(118, 25);
			this.cmb_showType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_showType.TabIndex = 1022;
			this.cmb_showType.SelectedIndexChanged += new System.EventHandler(cmb_showType_SelectedIndexChanged);
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(435, 83);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(30, 14);
			this.label7.TabIndex = 101;
			this.label7.Text = "الفئة";
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label11.ForeColor = System.Drawing.Color.Black;
			this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label11.Location = new System.Drawing.Point(436, 54);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(34, 14);
			this.label11.TabIndex = 101;
			this.label11.Text = "الفترة";
			this.label11.Click += new System.EventHandler(label11_Click);
			this.panelEx2.CanvasColor = System.Drawing.Color.FromArgb(191, 219, 255);
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(481, 34);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.Alpha = 170;
			this.panelEx2.Style.BackColor1.Color = System.Drawing.Color.FromArgb(191, 219, 255);
			this.panelEx2.Style.BackColor2.Color = System.Drawing.Color.FromArgb(191, 219, 255);
			this.panelEx2.Style.BackgroundImageAlpha = 30;
			this.panelEx2.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.Font = new System.Drawing.Font("Tahoma", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx2.Style.ForeColor.Color = System.Drawing.Color.Navy;
			this.panelEx2.Style.GradientAngle = 255;
			this.panelEx2.Style.UseMnemonic = false;
			this.panelEx2.TabIndex = 237;
			this.panelEx2.Text = "حساب الأرباح والخسائر";
			this.button4.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button4.Image = Station_System.Properties.Resources.Lock;
			this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button4.Location = new System.Drawing.Point(5, 195);
			this.button4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(188, 47);
			this.button4.TabIndex = 11;
			this.button4.Text = "قيـــــــــــــــود الاقفـــال";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(button4_Click_1);
			this.button3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button3.Image = Station_System.Properties.Resources.Back;
			this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button3.Location = new System.Drawing.Point(198, 195);
			this.button3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(171, 47);
			this.button3.TabIndex = 11;
			this.button3.Text = "فوارق صرف العملات";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(button3_Click_2);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.groupBox1.Location = new System.Drawing.Point(2, 304);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox1.Size = new System.Drawing.Size(485, 148);
			this.groupBox1.TabIndex = 267;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "ملاحظات";
			this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label4.ForeColor = System.Drawing.Color.Maroon;
			this.label4.Location = new System.Drawing.Point(138, 112);
			this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(337, 14);
			this.label4.TabIndex = 1;
			this.label4.Text = "* - في حال وجود فوارق غير دقيقة قم بترحيل فوارق صرف العملات.";
			this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label3.ForeColor = System.Drawing.Color.Maroon;
			this.label3.Location = new System.Drawing.Point(267, 86);
			this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(192, 14);
			this.label3.TabIndex = 1;
			this.label3.Text = "* - الرقم بين قوسين () يعتبر خسارة.";
			this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label2.ForeColor = System.Drawing.Color.Maroon;
			this.label2.Location = new System.Drawing.Point(282, 58);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(173, 14);
			this.label2.TabIndex = 0;
			this.label2.Text = "* - الرقم باللون الاسود يعتبر ارباح.";
			this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label1.ForeColor = System.Drawing.Color.Maroon;
			this.label1.Location = new System.Drawing.Point(273, 29);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(184, 14);
			this.label1.TabIndex = 0;
			this.label1.Text = "* - الرقم باللون الأحمر يعتبر خسارة.";
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 1;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 461);
			this.tableLayoutPanel1.TabIndex = 268;
			this.dgv_currency.BackgroundColor = System.Drawing.SystemColors.Control;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.ColumnHeadersHeight = 30;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9.75f);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_currency.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
			this.dgv_currency.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv_currency.Location = new System.Drawing.Point(496, 3);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f);
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.RowTemplate.Height = 26;
			this.dgv_currency.Size = new System.Drawing.Size(997, 455);
			this.dgv_currency.TabIndex = 1030;
			this.tableLayoutPanel2.BackColor = Station_System.Properties.Settings.Default.backColor;
			this.tableLayoutPanel2.ColumnCount = 1;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Controls.Add(this.groupBox1, 0, 1);
			this.tableLayoutPanel2.Controls.Add(this.groupBox4, 0, 0);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(2, 3);
			this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 2;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.Size = new System.Drawing.Size(489, 455);
			this.tableLayoutPanel2.TabIndex = 269;
			base.AcceptButton = this.button2;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(1496, 461);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_arbahLock";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "حساب الأرباح والخسائر";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_arbahLock_FormClosing);
			base.Load += new System.EventHandler(frm_arbahLock_Load);
			base.Shown += new System.EventHandler(frm_arbahLock_Shown);
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.tableLayoutPanel2.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
