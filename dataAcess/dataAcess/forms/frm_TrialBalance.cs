using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using dataAcess.Reports;
using dataAcess.models;

namespace dataAcess.forms
{
	public class frm_TrialBalance : BaseForm
	{
		private const string LayoutSettingsName = "TrialBalanceLayout";
		private readonly string layoutSettingsPath;

		private sealed class ReportSnapshot
		{
			internal object Source;

			internal string Title;

			internal string BalanceText;

			internal bool Balanced;

			internal bool BalanceVisible;

			internal Color BalanceBackColor;

			internal Color BalanceForeColor;

			internal DataGridViewCellStyle GridStyle;

			internal int CurrentRow = -1;

			internal int CurrentColumn = -1;

			internal int FirstRow = -1;

			internal int HorizontalOffset;

			internal readonly List<int> ColumnWidths = new List<int>();

			internal readonly List<string> ColumnHeaders = new List<string>();

			internal readonly List<bool> ColumnVisibility = new List<bool>();

			internal readonly List<DataGridViewCellStyle> ColumnStyles = new List<DataGridViewCellStyle>();

			internal readonly List<DataGridViewCellStyle> RowStyles = new List<DataGridViewCellStyle>();

			internal readonly List<int> RowMinimumHeights = new List<int>();

			internal readonly List<int> RowHeights = new List<int>();

			internal readonly List<Point> SelectedCells = new List<Point>();
		}

		private readonly Font rootAccountFont = new Font("Tahoma", 9f, FontStyle.Bold);

		private readonly Font mainAccountFont = new Font("Tahoma", 8.25f, FontStyle.Bold);

		private Label balanceStatus;

		private string balanceStatusText = "";

		private bool reportBalanced;

		private Label loadStatus;

		private string refreshButtonText;

		private Image refreshButtonImage;

		private CancellationTokenSource reportRequestCancellation;

		private readonly CancellationTokenSource loadCancellation = new CancellationTokenSource();

		private readonly Dictionary<Control, bool> busyControls = new Dictionary<Control, bool>();

		private bool isBusy;

		private bool dataInitialized;

		private string theType = "";

		private string hasAccouts = "0";

		private DataTable dtAllAccounts = new DataTable();

		private accountsTreeViewClass treeClass;

		private string query;

		private string title;

		private string where = "";

		private DataTable dtRows = new DataTable();

		private bool dragging;

		private int xOffset;

		private int yOffset;

		private accountModel model;

		private string docID = "0";

		private bool isClicked;

		private DataTable dtAllSelectedAccounts = new DataTable();

		private string selectedAccounts = "0";


		private IContainer components;

		private TableLayoutPanel tableLayoutPanel1;

		private PanelEx panelEx1;

		private ButtonX btnClose;

		private ButtonX buttonX5;

		private OpenFileDialog openFileDialog1;

		private DataGridViewX dgv;

		private ButtonX btnPrintAll1;

		private ButtonX btnRefersh;

		private TreeView treeVew;

		private ImageList imageList1;

		private TableLayoutPanel tableLayoutPanel2;

		private ComboBoxEx cmbBranch1;

		private ComboBoxEx cmbShowType1;

		private ComboBoxEx cmbLevel;

		private Label label14;

		private DateTimePicker dtp_1;

		private DateTimePicker dtpTo_1;

		private ButtonX btnPrintOne1;

		private CheckBox chkHideZero;

		private CheckBox chkIncludeAccountTree;

		public frm_TrialBalance() : this(AccountTreeLayoutSettings.PathFor(LayoutSettingsName)) { }

		internal frm_TrialBalance(string settingsPath)
		{
			layoutSettingsPath = settingsPath;
			InitializeComponent();
			chkIncludeAccountTree.Checked = AccountTreeLayoutSettings.Load(layoutSettingsPath);
			chkIncludeAccountTree.CheckedChanged += IncludeAccountTree_CheckedChanged;
			dataAcess.Presentation.BranchRecordScreen.ConfigureReport(this, () =>
			{
				if (dataAcess.BranchPermissions.Check(this, "Refresh")) _ = getAllAccountReport();
			}, dgv);
			layoutSettings.checkTableLay(this);
			typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(dgv, true, null);
			treeClass = new accountsTreeViewClass(ref treeVew, isCheckBoxes: true, checkGeneral: true, loadImmediately: false);
			Presentation.AccountDirectoryUpdates.Watch(this, () =>
			{
				Presentation.AccountDirectoryUpdates.RefreshTree(treeVew, treeClass.getTreeNode);
				treeClass.checkedAccounts = treeClass.getCheckedAccounts();
			});
			events.addFocus(cmbShowType1, autoComplate: false);
			events.addFocus(cmbLevel, autoComplate: false);
			initalData();
			dgv.AllowUserToAddRows = false;
			dgv.ReadOnly = true;
			InitializeBalanceStatus();
			InitializeLoadStatus();
			refreshButtonText = btnRefersh.Text;
			refreshButtonImage = btnRefersh.Image;
		}

		private void IncludeAccountTree_CheckedChanged(object sender, EventArgs e)
		{
			try { AccountTreeLayoutSettings.Save(layoutSettingsPath, LayoutSettingsName, chkIncludeAccountTree.Checked); }
			catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is SecurityException)
			{
				MessageBox.Show(this, "تعذر حفظ خيار تضمين شجرة الحسابات.\n" + error.Message, Text,
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void initalData()
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("theValue");
				dataTable.Columns.Add("theText");
				dataTable.Rows.Add("theDate<=", "حتى يوم");
				dataTable.Rows.Add("theDate=", "خلال يوم");
				dataTable.Rows.Add("between", "خلال الفترة من");
				dataTable.Rows.Add("month(theDate)=", "خلال شهر");
				dataTable.Rows.Add("year(theDate)=", "خلال سنة");
				cmbShowType1.DataSource = dataTable;
				cmbShowType1.DisplayMember = "theText";
				cmbShowType1.ValueMember = "theValue";
				DataTable dataTable2 = new DataTable();
				dataTable2.Columns.Add("theValue");
				dataTable2.Columns.Add("theText");
				dataTable2.Rows.Add("having SUM(mcAmount)<>0", "كافة المستويات");
				dataTable2.Rows.Add("having sum(mcAmount)>0", "المستوى الاول");
				dataTable2.Rows.Add("having sum(mcAmount)>0", "المستوى الثاني");
				dataTable2.Rows.Add("having sum(mcAmount)>0", "المستوى الثالث");
				dataTable2.Rows.Add("having sum(mcAmount)>0", "المستوى الرابع");
				dataTable2.Rows.Add("having sum(mcAmount)<0", "المستوى الفرعي");
				cmbLevel.DataSource = dataTable2;
				cmbLevel.DisplayMember = "theText";
				cmbLevel.ValueMember = "theValue";
			}
			catch (Exception ex)
			{
				msg.infMsg(ex.Message);
			}
		}

		private string GetReportQuery()
		{
			DateTime dateTime = dtp_1.Value.Date;
			DateTime periodEndExclusive = dateTime.AddDays(1.0);
			string text = Convert.ToString(cmbShowType1.SelectedValue);
			title = "ميزان المراجعة" + dataAcess.Presentation.BranchRecordScreen.ReportBranch(this) + Environment.NewLine + cmbShowType1.Text + " ";
			switch (text)
			{
			case "between":
				if (dtpTo_1.Value.Date < dateTime)
				{
					throw new ArgumentException("تاريخ نهاية الفترة يجب ألا يسبق تاريخ بدايتها.");
				}
				periodEndExclusive = dtpTo_1.Value.Date.AddDays(1.0);
				title = title + dateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture) + " الى " + dtpTo_1.Value.Date.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
				break;
			case "month(theDate)=":
				dateTime = new DateTime(dateTime.Year, dateTime.Month, 1);
				periodEndExclusive = dateTime.AddMonths(1);
				title += dateTime.ToString("MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
				break;
			case "year(theDate)=":
				dateTime = new DateTime(dateTime.Year, 1, 1);
				periodEndExclusive = dateTime.AddYears(1);
				title += dateTime.ToString("yyyy", System.Globalization.CultureInfo.InvariantCulture);
				break;
			default:
				title += dateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
				break;
			}
			if (cmbLevel.SelectedIndex > 0)
			{
				title = title + " " + cmbLevel.Text;
			}
			string accountFilter = getSelectedAccounts("accountID");
			return (text == "theDate<=") ? TrialBalanceQueryBuilder.BuildUntil(accountFilter, periodEndExclusive, cmbLevel.SelectedIndex, chkHideZero.Checked) : TrialBalanceQueryBuilder.Build(accountFilter, dateTime, periodEndExclusive, cmbLevel.SelectedIndex, chkHideZero.Checked);
		}

		public void styles()
		{
			if (dgv.Columns.Count < 9) return;
			foreach (DataGridViewRow row in dgv.Rows) StyleBalanceRow(row);
			dgv.Columns[8].Visible = false;
		}

		private void StyleBalanceRow(DataGridViewRow item)
		{
			string text = Convert.ToString(item.Cells[8].Value);
			DataGridViewCellStyle defaultCellStyle = item.DefaultCellStyle;
			defaultCellStyle.BackColor = Color.White;
			defaultCellStyle.ForeColor = Color.Black;
			defaultCellStyle.Font = dgv.Font;
			defaultCellStyle.SelectionBackColor = Color.FromArgb(55, 93, 140);
			defaultCellStyle.SelectionForeColor = Color.White;
			switch (text)
			{
			case "1":
				defaultCellStyle.BackColor = Color.FromArgb(23, 54, 93);
				defaultCellStyle.ForeColor = Color.White;
				defaultCellStyle.Font = rootAccountFont;
				defaultCellStyle.SelectionBackColor = Color.FromArgb(35, 72, 116);
				item.MinimumHeight = 27;
				return;
			case "2":
				dataAcess.Presentation.GridSummaryRows.ApplyFinancialStyle(defaultCellStyle, subtotal: true);
				defaultCellStyle.Font = mainAccountFont;
				return;
			default:
				if (!string.IsNullOrEmpty(Convert.ToString(item.Cells[6].Value)))
				{
					return;
				}
				break;
			case "0":
				break;
			}
			dataAcess.Presentation.GridSummaryRows.ApplyFinancialStyle(defaultCellStyle);
			defaultCellStyle.Font = mainAccountFont;
			item.MinimumHeight = 27;
		}

		private async Task VisitBalanceRowsAsync(Action<DataGridViewRow> visit, CancellationToken token)
		{
			var slice = System.Diagnostics.Stopwatch.StartNew();
			for (int i = 0; i < dgv.Rows.Count; i++)
			{
				visit(dgv.Rows[i]);
				if ((i & 63) == 63 && slice.ElapsedMilliseconds >= 16)
				{
					await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.Background);
					token.ThrowIfCancellationRequested();
					slice.Restart();
				}
			}
		}

		private void InitializeBalanceStatus()
		{
			balanceStatus = new Label
			{
				Name = "balanceStatus",
				AutoSize = true,
				Dock = DockStyle.Fill,
				Margin = new System.Windows.Forms.Padding(0),
				Padding = new System.Windows.Forms.Padding(8, 6, 8, 6),
				MinimumSize = new Size(0, 32),
				TextAlign = ContentAlignment.MiddleRight,
				RightToLeft = RightToLeft.Yes,
				Font = mainAccountFont,
				Visible = false
			};
			tableLayoutPanel1.RowCount = 5;
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanel1.Controls.Add(balanceStatus, 0, 4);
			tableLayoutPanel1.SetColumnSpan(balanceStatus, 2);
		}

		private void InitializeLoadStatus()
		{
			loadStatus = new Label
			{
				Name = "loadStatus",
				AutoSize = true,
				Dock = DockStyle.Fill,
				Margin = new System.Windows.Forms.Padding(0),
				Padding = new System.Windows.Forms.Padding(8, 6, 8, 6),
				MinimumSize = new Size(0, 32),
				TextAlign = ContentAlignment.MiddleRight,
				RightToLeft = RightToLeft.Yes,
				Font = mainAccountFont,
				Visible = false
			};
			tableLayoutPanel1.RowCount = 6;
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanel1.Controls.Add(loadStatus, 0, 5);
			tableLayoutPanel1.SetColumnSpan(loadStatus, 2);
		}

		private void SetLoadStatus(string message, bool error)
		{
			loadStatus.Text = message ?? "";
			loadStatus.BackColor = (error ? Color.FromArgb(252, 232, 230) : Color.FromArgb(233, 237, 246));
			loadStatus.ForeColor = (error ? Color.FromArgb(156, 35, 35) : Color.FromArgb(23, 54, 93));
			loadStatus.Visible = !string.IsNullOrEmpty(message);
		}

		private string PreviousResultMessage()
		{
			return (dgv.DataSource != null && dgv.Rows.Count > 0) ? (" ما تزال آخر نتيجة ناجحة معروضة: " + title + ".") : " لا توجد نتيجة معروضة بعد.";
		}

		private void PresentLoadFailure(Exception error, string context)
		{
			if (!base.IsDisposed && !base.Disposing && !loadCancellation.IsCancellationRequested)
			{
				SetLoadStatus(context + " " + error.Message + PreviousResultMessage(), error: true);
				if (!(error is TrialBalanceLoadException))
				{
					msg.errorMsg(error.Message);
				}
			}
		}

		private static decimal ReportAmount(object value)
		{
			return value == null || value == DBNull.Value || value is string text && string.IsNullOrWhiteSpace(text)
				? 0m : DisplayNumbers.ReadAmount(value, CultureInfo.InvariantCulture);
		}

		private void UpdateBalanceStatus(DataTable table)
		{
			balanceStatusText = "";
			balanceStatus.Visible = false;
			if (table.Rows.Count == 0)
			{
				return;
			}
			DataRow dataRow = table.Rows[table.Rows.Count - 1];
			if (!string.IsNullOrEmpty(Convert.ToString(dataRow[6])))
			{
				throw new InvalidOperationException("صف إجمالي ميزان المراجعة غير موجود.");
			}
			string[] array = new string[3] { "رصيد أول الفترة", "حركة الفترة", "رصيد آخر الفترة" };
			List<string> list = new List<string>();
			for (int i = 0; i < 3; i++)
			{
				decimal num = ReportAmount(dataRow[i * 2]) - ReportAmount(dataRow[i * 2 + 1]);
				if (num != 0m)
				{
					list.Add(array[i] + ": فرق " + DisplayNumbers.Format(Math.Abs(num)) + ((num > 0m) ? " لصالح المدين" : " لصالح الدائن"));
				}
			}
			bool flag = (reportBalanced = list.Count == 0);
			balanceStatusText = (flag ? "الميزان متزن: المدين يساوي الدائن في رصيد أول الفترة وحركة الفترة ورصيد آخر الفترة." : ("الميزان غير متزن للحسابات المعروضة — " + string.Join("؛ ", list)));
			balanceStatus.Text = balanceStatusText;
			balanceStatus.BackColor = (flag ? Color.FromArgb(232, 242, 227) : Color.FromArgb(252, 232, 230));
			balanceStatus.ForeColor = (flag ? Color.FromArgb(39, 83, 35) : Color.FromArgb(156, 35, 35));
			balanceStatus.Visible = true;
			dataAcess.Presentation.GridSummaryRows.ApplyFinancialStyle(dgv.Rows[dgv.Rows.Count - 1].DefaultCellStyle, balanced: flag);
		}

		private static void ValidateReportData(DataTable table)
		{
			if (table == null || table.Columns.Count != 9 || table.Rows.Count == 0)
			{
				throw new InvalidOperationException("نتيجة ميزان المراجعة غير مكتملة.");
			}
			int num = 0;
			while (num < table.Rows.Count)
			{
				DataRow dataRow = table.Rows[num];
				bool flag = num == table.Rows.Count - 1;
				string value = Convert.ToString(dataRow[6]);
				string text = Convert.ToString(dataRow[8], CultureInfo.InvariantCulture);
				bool num2;
				if (!flag)
				{
					if (!string.IsNullOrEmpty(value))
					{
						if (text != "1" && text != "2")
						{
							num2 = text != "100";
							goto IL_00ce;
						}
						goto IL_00df;
					}
				}
				else if (string.IsNullOrEmpty(value))
				{
					num2 = text != "0";
					goto IL_00ce;
				}
				goto IL_00d4;
				IL_00ce:
				if (num2)
				{
					goto IL_00d4;
				}
				goto IL_00df;
				IL_00df:
				for (int i = 0; i < 6; i++)
				{
					if (ReportAmount(dataRow[i]) < 0m)
					{
						throw new InvalidOperationException("توجد قيمة غير صالحة في ميزان المراجعة.");
					}
				}
				num++;
				continue;
				IL_00d4:
				throw new InvalidOperationException("صفوف ميزان المراجعة أو صف الإجمالي غير مكتملة.");
			}
			dataAcess.Presentation.GridSummaryRows.Mark(table.Rows[table.Rows.Count-1]);
		}

		private async Task<ReportSnapshot> CaptureReportSnapshotAsync(CancellationToken token)
		{
			ReportSnapshot reportSnapshot = new ReportSnapshot
			{
				Source = dgv.DataSource,
				Title = title,
				BalanceText = balanceStatusText,
				Balanced = reportBalanced,
				BalanceVisible = balanceStatus.Visible,
				BalanceBackColor = balanceStatus.BackColor,
				BalanceForeColor = balanceStatus.ForeColor,
				GridStyle = dgv.DefaultCellStyle.Clone(),
				FirstRow = dgv.FirstDisplayedScrollingRowIndex,
				HorizontalOffset = dgv.HorizontalScrollingOffset
			};
			if (dgv.CurrentCell != null)
			{
				reportSnapshot.CurrentRow = dgv.CurrentCell.RowIndex;
				reportSnapshot.CurrentColumn = dgv.CurrentCell.ColumnIndex;
			}
			foreach (DataGridViewColumn column in dgv.Columns)
			{
				reportSnapshot.ColumnWidths.Add(column.Width);
				reportSnapshot.ColumnHeaders.Add(column.HeaderText);
				reportSnapshot.ColumnVisibility.Add(column.Visible);
				reportSnapshot.ColumnStyles.Add(column.DefaultCellStyle.Clone());
			}
			await VisitBalanceRowsAsync(item =>
			{
				reportSnapshot.RowStyles.Add(item.DefaultCellStyle.Clone());
				reportSnapshot.RowMinimumHeights.Add(item.MinimumHeight);
				reportSnapshot.RowHeights.Add(item.Height);
			}, token);
			foreach (DataGridViewCell selectedCell in dgv.SelectedCells)
			{
				reportSnapshot.SelectedCells.Add(new Point(selectedCell.ColumnIndex, selectedCell.RowIndex));
			}
			return reportSnapshot;
		}

		private void RestoreReportSnapshot(ReportSnapshot snapshot)
		{
			title = snapshot.Title;
			if (dgv.DataSource != snapshot.Source)
			{
				DataGridViewAutoSizeRowsMode autoSizeRowsMode = dgv.AutoSizeRowsMode;
				DataGridViewColumnHeadersHeightSizeMode columnHeadersHeightSizeMode = dgv.ColumnHeadersHeightSizeMode;
				dgv.SuspendLayout();
				try
				{
					dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
					dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
					dgv.DataSource = null;
					dgv.DataSource = snapshot.Source;
					dgv.DefaultCellStyle = snapshot.GridStyle;
					for (int i = 0; i < dgv.Columns.Count && i < snapshot.ColumnWidths.Count; i++)
					{
						dgv.Columns[i].Width = snapshot.ColumnWidths[i];
						dgv.Columns[i].HeaderText = snapshot.ColumnHeaders[i];
						dgv.Columns[i].Visible = snapshot.ColumnVisibility[i];
						dgv.Columns[i].DefaultCellStyle = snapshot.ColumnStyles[i];
						dgv.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
					}
					for (int j = 0; j < dgv.Rows.Count && j < snapshot.RowStyles.Count; j++)
					{
						dgv.Rows[j].DefaultCellStyle = snapshot.RowStyles[j];
						dgv.Rows[j].MinimumHeight = snapshot.RowMinimumHeights[j];
						dgv.Rows[j].Height = Math.Max(snapshot.RowHeights[j], snapshot.RowMinimumHeights[j]);
					}
					if (snapshot.CurrentRow >= 0 && snapshot.CurrentRow < dgv.Rows.Count && snapshot.CurrentColumn < dgv.Columns.Count)
					{
						dgv.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dgv.Rows[snapshot.CurrentRow].Cells[snapshot.CurrentColumn]);
					}
					dgv.ClearSelection();
					foreach (Point selectedCell in snapshot.SelectedCells)
					{
						if (selectedCell.Y < dgv.Rows.Count && selectedCell.X < dgv.Columns.Count)
						{
							dgv.Rows[selectedCell.Y].Cells[selectedCell.X].Selected = true;
						}
					}
					if (snapshot.FirstRow >= 0 && snapshot.FirstRow < dgv.Rows.Count)
					{
						dgv.FirstDisplayedScrollingRowIndex = snapshot.FirstRow;
					}
					dgv.HorizontalScrollingOffset = snapshot.HorizontalOffset;
				}
				finally
				{
					dgv.AutoSizeRowsMode = autoSizeRowsMode;
					dgv.ColumnHeadersHeightSizeMode = columnHeadersHeightSizeMode;
					dgv.ResumeLayout();
				}
			}
			balanceStatusText = snapshot.BalanceText;
			reportBalanced = snapshot.Balanced;
			balanceStatus.Text = snapshot.BalanceText;
			balanceStatus.BackColor = snapshot.BalanceBackColor;
			balanceStatus.ForeColor = snapshot.BalanceForeColor;
			balanceStatus.Visible = snapshot.BalanceVisible;
		}

		private void UpdateReportProgress(CancellationTokenSource request, TrialBalanceLoadProgress progress)
		{
			if (!base.IsDisposed && !base.Disposing && isBusy && reportRequestCancellation == request && !request.IsCancellationRequested && progress.ElapsedSeconds >= 2)
			{
				string text = progress.Message + " (" + progress.ElapsedSeconds.ToString(CultureInfo.InvariantCulture) + " ثانية)";
				panelEx1.Text = "ميزان المراجعة — " + text;
				SetLoadStatus(text + PreviousResultMessage(), error: false);
			}
		}

		private async Task getAllAccountReport()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			if (isBusy || base.IsDisposed || base.Disposing)
			{
				return;
			}
			string previousTitle = title;
			ReportSnapshot previous = null;
			CancellationTokenSource request = CancellationTokenSource.CreateLinkedTokenSource(loadCancellation.Token);
			reportRequestCancellation = request;
			Exception genericError = null;
			SetBusy(busy: true, "جار\u064d إعداد التقرير...");
			try
			{
				query = GetReportQuery();
				string requestedTitle = title;
				title = previousTitle;
				if (loadStatus.Visible)
				{
					SetLoadStatus("جار\u064d إعادة تحميل التقرير." + PreviousResultMessage(), error: false);
				}
				DataTable dataTable = await TrialBalanceDataLoader.LoadWithProgressAsync(progress: new Progress<TrialBalanceLoadProgress>(delegate(TrialBalanceLoadProgress value)
				{
					UpdateReportProgress(request, value);
				}), query: query, cancellationToken: request.Token);
				if (base.IsDisposed || base.Disposing || loadCancellation.IsCancellationRequested)
				{
					return;
				}
				request.Token.ThrowIfCancellationRequested();
				await Task.Run(() => ValidateReportData(dataTable), request.Token);
				request.Token.ThrowIfCancellationRequested();
				previous = await CaptureReportSnapshotAsync(request.Token);
				request.Token.ThrowIfCancellationRequested();
				DataGridViewAutoSizeRowsMode previousRowSizing = dgv.AutoSizeRowsMode;
				DataGridViewColumnHeadersHeightSizeMode previousHeaderSizing = dgv.ColumnHeadersHeightSizeMode;
				dgv.SuspendLayout();
				try
				{
					dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
					dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
					dgv.DataSource = null;
					if (dataTable.Rows.Count > 0)
					{
						dgv.DataSource = dataTable;
						dgv.Columns[0].HeaderText = " \n\nمدين";
						dgv.Columns[1].HeaderText = " \n\nدائن";
						dgv.Columns[2].HeaderText = " \n\nمدين";
						dgv.Columns[3].HeaderText = " \n\nدائن";
						dgv.Columns[4].HeaderText = " \n\nمدين";
						dgv.Columns[5].HeaderText = " \n\nدائن";
						dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
						dgv.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
						dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;
						dgv.Columns[0].Width = 120;
						dgv.Columns[1].Width = 110;
						dgv.Columns[2].Width = 110;
						dgv.Columns[3].Width = 110;
						dgv.Columns[4].Width = 110;
						dgv.Columns[5].Width = 110;
						dgv.Columns[6].Width = 100;
						dgv.Columns[7].Width = 250;
						dgv.Columns[8].Visible = false;
					}
					foreach (DataGridViewColumn column in dgv.Columns)
					{
						column.SortMode = DataGridViewColumnSortMode.NotSortable;
					}
					await VisitBalanceRowsAsync(StyleBalanceRow, request.Token);
					UpdateBalanceStatus(dataTable);
					title = requestedTitle;
					SetLoadStatus(null, error: false);
				}
				finally
				{
					if (!dgv.IsDisposed)
					{
						dgv.AutoSizeRowsMode = previousRowSizing;
						dgv.ColumnHeadersHeightSizeMode = previousHeaderSizing;
						dgv.ResumeLayout();
					}
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				if (!base.IsDisposed && !base.Disposing && !loadCancellation.IsCancellationRequested)
				{
					title = previousTitle;
					if (previous != null) RestoreReportSnapshot(previous);
					if (request.IsCancellationRequested)
					{
						SetLoadStatus("تم إيقاف تحميل التقرير." + PreviousResultMessage(), error: false);
					}
					else if (ex2 is TrialBalanceLoadException)
					{
						SetLoadStatus(ex2.Message + PreviousResultMessage(), error: true);
					}
					else
					{
						SetLoadStatus("تعذر إعداد التقرير." + PreviousResultMessage(), error: true);
						genericError = ex2;
					}
				}
			}
			finally
			{
				if (reportRequestCancellation == request)
				{
					reportRequestCancellation = null;
				}
				request.Dispose();
				if (!base.IsDisposed && !base.Disposing)
				{
					SetBusy(busy: false, null);
				}
			}
			if (genericError != null && !base.IsDisposed && !base.Disposing && !loadCancellation.IsCancellationRequested)
			{
				msg.errorMsg(genericError.Message);
			}
		}

		private void getTotal()
		{
			try
			{
			}
			catch
			{
			}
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

		private void frm_TrialBalance_Load(object sender, EventArgs e)
		{
		}

		private void dgvSelection()
		{
			if (isBusy || dgv.CurrentCell == null)
			{
				btnPrintOne1.Enabled = false;
				return;
			}
			int rowIndex = dgv.CurrentCell.RowIndex;
			if (dgv.Rows.Count > 1 && rowIndex >= 0 && rowIndex < dgv.Rows.Count - 1)
			{
				btnPrintOne1.Enabled = true;
			}
			else
			{
				btnPrintOne1.Enabled = true;
			}
		}

		private async void frm_TrialBalance_Shown(object sender, EventArgs e)
		{
			await InitializeDataAsync();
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

		private async void btnRefersh_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Refresh")) return;
			if (reportRequestCancellation != null)
			{
				btnRefersh.Enabled = false;
				panelEx1.Text = "ميزان المراجعة — جار\u064d إيقاف التحميل...";
				reportRequestCancellation.Cancel();
			}
			else if (!isBusy)
			{
				if (!dataInitialized)
				{
					await InitializeDataAsync();
				}
				if (dataInitialized && !base.IsDisposed && !base.Disposing)
				{
					await getAllAccountReport();
				}
			}
		}

		private void dataGridViewX1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (!isClicked)
			{
				dgvSelection();
				isClicked = true;
			}
		}

		private void dgv_SelectionChanged(object sender, EventArgs e)
		{
			if (isClicked)
			{
				dgvSelection();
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

		private void cmbShowType1_SelectedIndexChanged(object sender, EventArgs e)
		{
			ComboBoxEx comboBoxEx = (ComboBoxEx)sender;
			dtp_1.CustomFormat = "dd/MM/yyyy";
			if (comboBoxEx.SelectedIndex >= 0 && comboBoxEx.SelectedValue.ToString() == "between")
			{
				dtpTo_1.Visible = true;
				return;
			}
			dtpTo_1.Visible = false;
			if (comboBoxEx.SelectedIndex == 3)
			{
				dtp_1.CustomFormat = "MM-yyyy";
			}
			else if (comboBoxEx.SelectedIndex == 4)
			{
				dtp_1.CustomFormat = "yyyy";
			}
		}

		private string getSelectedAccounts(string columnName)
		{
			return " and " + columnName + " in(" + treeClass.checkedAccounts + ") ";
		}

		private void print(int type)
		{
			if (isBusy || dgv.Rows.Count == 0)
			{
				return;
			}
			var selected = new HashSet<int>(dgv.SelectedCells.Cast<DataGridViewCell>().Select(cell => cell.RowIndex));
			var list = new List<Cls_Send_FullData_ToReports>();
			foreach (DataGridViewRow row in dgv.Rows)
			{
				if (row.IsNewRow || type != 0 && !selected.Contains(row.Index)) continue;
				string Amount(int column) => DisplayNumbers.CellText(row.Cells[column].Value, "المبلغ") ?? Convert.ToString(row.Cells[column].Value);
				list.Add(new Cls_Send_FullData_ToReports
				{
					param0 = Amount(0), param1 = Amount(1), param2 = Amount(2), param3 = Amount(3),
					param4 = Amount(4), param5 = Amount(5), param6 = Convert.ToString(row.Cells[6].Value),
					param7 = Convert.ToString(row.Cells[7].Value), param8 = Convert.ToString(row.Cells[8].Value),
					param9 = reportBalanced ? "1" : "0", username = clsSettings.userName
				});
			}
			if (list.Count == 0) return;
			frmShowReport frmShowReport = new frmShowReport(title + " — " + balanceStatusText);
			frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
			frmShowReport.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", list));
			frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "dataAcess.Reports.rptTrialBalance.rdlc";
			frmShowReport.reportViewer1.LocalReport.Refresh();
			frmShowReport.Show();
		}

		private void btnPrintOne1_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "PrintSelected")) return;
			print(1);
		}

		private void frm_TrialBalance_Load_1(object sender, EventArgs e)
		{
		}

		private void dgv_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
		{
		}

		private void dgv_Paint(object sender, PaintEventArgs e)
		{
			dataAcess.Presentation.RecordGridHeader.PaintTrialBalance(dgv, e.Graphics);
		}

		private void btnPrintAll1_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "PrintAll")) return;
			print(0);
		}

		private async Task InitializeDataAsync()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			if (isBusy || dataInitialized || base.IsDisposed || base.Disposing)
			{
				return;
			}
			Exception error = null;
			SetBusy(busy: true, "جار\u064d تحميل الحسابات...");
			try
			{
				long revision = AccountListSource.Revision;
				DataTable accounts = await Task.Run(() => ReferenceData.TreeAccounts(), loadCancellation.Token);
				if (base.IsDisposed || base.Disposing)
				{
					return;
				}
				if (revision == AccountListSource.Revision) treeClass.getTreeNode(accounts);
				dataInitialized = true;
				SetLoadStatus(null, error: false);
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				if (!base.IsDisposed && !base.Disposing && !loadCancellation.IsCancellationRequested)
				{
					error = ex2;
				}
			}
			finally
			{
				if (!base.IsDisposed && !base.Disposing)
				{
					SetBusy(busy: false, null);
				}
			}
			if (error != null)
			{
				PresentLoadFailure(error, "تعذر تحميل الحسابات. اضغط تحديث للمحاولة مجدد\u064bا.");
			}
		}

		private void SetBusy(bool busy, string status)
		{
			isBusy = busy;
			if (busy)
			{
				busyControls.Clear();
				Control[] array = new Control[] { treeVew, cmbShowType1, cmbLevel, dtp_1, dtpTo_1, btnRefersh, chkHideZero, dgv };
				foreach (Control control in array)
				{
					busyControls.Add(control, control.Enabled);
					control.Enabled = false;
				}
				if (reportRequestCancellation != null)
				{
					btnRefersh.Text = "إيقاف التحميل";
					btnRefersh.Image = null;
					btnRefersh.Enabled = true;
				}
			}
			else
			{
				foreach (KeyValuePair<Control, bool> busyControl in busyControls)
				{
					busyControl.Key.Enabled = busyControl.Value;
				}
				busyControls.Clear();
				btnRefersh.Text = refreshButtonText;
				btnRefersh.Image = refreshButtonImage;
			}
			ButtonX buttonX = btnPrintAll1;
			bool enabled = (btnPrintOne1.Enabled = !busy && dgv.Rows.Count > 1);
			buttonX.Enabled = enabled;
			base.UseWaitCursor = busy;
			panelEx1.Text = (busy ? ("ميزان المراجعة — " + status) : "ميزان المراجعة");
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			loadCancellation.Cancel();
			base.OnFormClosed(e);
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dataAcess.forms.frm_TrialBalance));
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.dgv = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.cmbBranch1 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
			this.buttonX5 = new DevComponents.DotNetBar.ButtonX();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.cmbShowType1 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbLevel = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label14 = new System.Windows.Forms.Label();
			this.dtp_1 = new System.Windows.Forms.DateTimePicker();
			this.dtpTo_1 = new System.Windows.Forms.DateTimePicker();
			this.btnRefersh = new DevComponents.DotNetBar.ButtonX();
			this.btnPrintAll1 = new DevComponents.DotNetBar.ButtonX();
			this.btnPrintOne1 = new DevComponents.DotNetBar.ButtonX();
			this.btnClose = new DevComponents.DotNetBar.ButtonX();
			this.chkHideZero = new System.Windows.Forms.CheckBox();
			this.treeVew = new System.Windows.Forms.TreeView();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv).BeginInit();
			this.panelEx1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70f));
			this.tableLayoutPanel1.Controls.Add(this.dgv, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.cmbBranch1, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.panelEx1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.treeVew, 0, 2);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.tableLayoutPanel1.RowCount = 4;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1214, 519);
			this.tableLayoutPanel1.TabIndex = 0;
			this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(tableLayoutPanel1_Paint);
			this.dgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgv.BackgroundColor = System.Drawing.Color.White;
			this.dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgv.Location = new System.Drawing.Point(3, 202);
			this.dgv.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgv.Name = "dgv";
			this.dgv.RowHeadersVisible = false;
			this.dgv.Size = new System.Drawing.Size(986, 314);
			this.dgv.TabIndex = 15;
			this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridViewX1_CellClick);
			this.dgv.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(dgv_CellPainting);
			this.dgv.SelectionChanged += new System.EventHandler(dgv_SelectionChanged);
			this.dgv.Paint += new System.Windows.Forms.PaintEventHandler(dgv_Paint);
			this.cmbBranch1.DisplayMember = "Text";
			this.cmbBranch1.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbBranch1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbBranch1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbBranch1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbBranch1.FormattingEnabled = true;
			this.cmbBranch1.ItemHeight = 16;
			this.cmbBranch1.Location = new System.Drawing.Point(992, 43);
			this.cmbBranch1.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
			this.cmbBranch1.Enabled = false;
			this.cmbBranch1.Name = "cmbBranch1";
			this.cmbBranch1.Size = new System.Drawing.Size(222, 22);
			this.cmbBranch1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbBranch1.TabIndex = 0;
			this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel1.SetColumnSpan(this.panelEx1, 2);
			this.panelEx1.Controls.Add(this.buttonX5);
			this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx1.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx1.Location = new System.Drawing.Point(0, 0);
			this.panelEx1.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx1.Name = "panelEx1";
			this.panelEx1.Size = new System.Drawing.Size(1214, 39);
			this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx1.Style.GradientAngle = 90;
			this.panelEx1.TabIndex = 1031;
			this.panelEx1.Text = "ميزان المراجعة";
			this.panelEx1.MouseDown += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseDown);
			this.panelEx1.MouseMove += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseMove);
			this.panelEx1.MouseUp += new System.Windows.Forms.MouseEventHandler(panelEx1_MouseUp);
			this.buttonX5.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX5.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX5.Dock = System.Windows.Forms.DockStyle.Left;
			this.buttonX5.Image = (System.Drawing.Image)resources.GetObject("buttonX5.Image");
			this.buttonX5.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX5.ImageTextSpacing = 5;
			this.buttonX5.Location = new System.Drawing.Point(0, 0);
			this.buttonX5.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
			this.buttonX5.Name = "buttonX5";
			this.buttonX5.Size = new System.Drawing.Size(36, 39);
			this.buttonX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX5.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX5.TabIndex = 3;
			this.buttonX5.Click += new System.EventHandler(buttonX4_Click);
			this.tableLayoutPanel1.SetRowSpan(this.tableLayoutPanel2, 2);
			this.tableLayoutPanel2.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel2.ColumnCount = 8;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Controls.Add(this.cmbShowType1, 2, 1);
			this.tableLayoutPanel2.Controls.Add(this.cmbLevel, 2, 2);
			this.tableLayoutPanel2.Controls.Add(this.label14, 1, 1);
			this.tableLayoutPanel2.Controls.Add(this.dtp_1, 3, 1);
			this.tableLayoutPanel2.Controls.Add(this.dtpTo_1, 3, 1);
			this.tableLayoutPanel2.Controls.Add(this.btnRefersh, 0, 5);
			this.tableLayoutPanel2.Controls.Add(this.btnPrintAll1, 2, 5);
			this.tableLayoutPanel2.Controls.Add(this.btnPrintOne1, 3, 5);
			this.tableLayoutPanel2.Controls.Add(this.btnClose, 4, 5);
			this.tableLayoutPanel2.Controls.Add(this.chkHideZero, 2, 4);
			this.chkIncludeAccountTree = new System.Windows.Forms.CheckBox
			{
				AutoSize = true,
				Checked = true,
				Dock = System.Windows.Forms.DockStyle.Top,
				Name = "chkIncludeAccountTree",
				TabIndex = 2,
				Text = "تضمين شجرة الحسابات"
			};
			this.tableLayoutPanel2.Controls.Add(this.chkIncludeAccountTree, 5, 4);
			this.tableLayoutPanel2.SetColumnSpan(this.chkIncludeAccountTree, 2);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 6;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 5f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.Size = new System.Drawing.Size(715, 132);
			this.tableLayoutPanel2.TabIndex = 0;
			this.cmbShowType1.DisplayMember = "Text";
			this.cmbShowType1.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbShowType1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShowType1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbShowType1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmbShowType1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbShowType1.FormattingEnabled = true;
			this.cmbShowType1.ItemHeight = 16;
			this.cmbShowType1.Location = new System.Drawing.Point(495, 7);
			this.cmbShowType1.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.cmbShowType1.Name = "cmbShowType1";
			this.cmbShowType1.Size = new System.Drawing.Size(126, 22);
			this.cmbShowType1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShowType1.TabIndex = 0;
			this.cmbShowType1.SelectedIndexChanged += new System.EventHandler(cmbShowType1_SelectedIndexChanged);
			this.tableLayoutPanel2.SetColumnSpan(this.cmbLevel, 2);
			this.cmbLevel.DisplayMember = "Text";
			this.cmbLevel.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbLevel.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbLevel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cmbLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmbLevel.FormattingEnabled = true;
			this.cmbLevel.ItemHeight = 16;
			this.cmbLevel.Location = new System.Drawing.Point(369, 33);
			this.cmbLevel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
			this.cmbLevel.Name = "cmbLevel";
			this.cmbLevel.Size = new System.Drawing.Size(252, 22);
			this.cmbLevel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbLevel.TabIndex = 0;
			this.label14.AutoSize = true;
			this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label14.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new System.Drawing.Point(624, 5);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(34, 26);
			this.label14.TabIndex = 0;
			this.label14.Text = "الفترة";
			this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.dtp_1.CustomFormat = "dd/MM/yyyy";
			this.dtp_1.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtp_1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp_1.Location = new System.Drawing.Point(246, 8);
			this.dtp_1.Name = "dtp_1";
			this.dtp_1.Size = new System.Drawing.Size(120, 20);
			this.dtp_1.TabIndex = 2;
			this.dtpTo_1.CustomFormat = "dd/MM/yyyy";
			this.dtpTo_1.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtpTo_1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpTo_1.Location = new System.Drawing.Point(372, 8);
			this.dtpTo_1.Name = "dtpTo_1";
			this.dtpTo_1.Size = new System.Drawing.Size(120, 20);
			this.dtpTo_1.TabIndex = 2;
			this.dtpTo_1.Visible = false;
			this.btnRefersh.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnRefersh.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel2.SetColumnSpan(this.btnRefersh, 2);
			this.btnRefersh.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnRefersh.Image = (System.Drawing.Image)resources.GetObject("btnRefersh.Image");
			this.btnRefersh.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnRefersh.ImageTextSpacing = 5;
			this.btnRefersh.Location = new System.Drawing.Point(622, 100);
			this.btnRefersh.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnRefersh.Name = "btnRefersh";
			this.btnRefersh.Size = new System.Drawing.Size(92, 29);
			this.btnRefersh.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnRefersh.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnRefersh.TabIndex = 13;
			this.btnRefersh.Text = "تحديث";
			this.btnRefersh.Click += new System.EventHandler(btnRefersh_Click);
			this.btnPrintAll1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPrintAll1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPrintAll1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPrintAll1.Enabled = false;
			this.btnPrintAll1.Image = (System.Drawing.Image)resources.GetObject("btnPrintAll1.Image");
			this.btnPrintAll1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPrintAll1.ImageTextSpacing = 5;
			this.btnPrintAll1.Location = new System.Drawing.Point(496, 100);
			this.btnPrintAll1.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPrintAll1.Name = "btnPrintAll1";
			this.btnPrintAll1.Size = new System.Drawing.Size(124, 29);
			this.btnPrintAll1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPrintAll1.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPrintAll1.TabIndex = 12;
			this.btnPrintAll1.Text = "طباعة الكل";
			this.btnPrintAll1.Click += new System.EventHandler(btnPrintAll1_Click);
			this.btnPrintOne1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnPrintOne1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnPrintOne1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnPrintOne1.Enabled = false;
			this.btnPrintOne1.Image = (System.Drawing.Image)resources.GetObject("btnPrintOne1.Image");
			this.btnPrintOne1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnPrintOne1.ImageTextSpacing = 5;
			this.btnPrintOne1.Location = new System.Drawing.Point(370, 100);
			this.btnPrintOne1.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnPrintOne1.Name = "btnPrintOne1";
			this.btnPrintOne1.Size = new System.Drawing.Size(124, 29);
			this.btnPrintOne1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnPrintOne1.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnPrintOne1.TabIndex = 12;
			this.btnPrintOne1.Text = "طباعة المحدد";
			this.btnPrintOne1.Click += new System.EventHandler(btnPrintOne1_Click);
			this.btnClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnClose.Image = (System.Drawing.Image)resources.GetObject("btnClose.Image");
			this.btnClose.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnClose.ImageTextSpacing = 5;
			this.btnClose.Location = new System.Drawing.Point(247, 100);
			this.btnClose.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(121, 29);
			this.btnClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnClose.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnClose.TabIndex = 14;
			this.btnClose.Text = "خــــروج";
			this.btnClose.Click += new System.EventHandler(btnClose_Click);
			this.chkHideZero.AutoSize = true;
			this.chkHideZero.BackColor = System.Drawing.Color.Lavender;
			this.chkHideZero.Checked = true;
			this.chkHideZero.CheckState = System.Windows.Forms.CheckState.Checked;
			this.tableLayoutPanel2.SetColumnSpan(this.chkHideZero, 3);
			this.chkHideZero.Dock = System.Windows.Forms.DockStyle.Top;
			this.chkHideZero.Location = new System.Drawing.Point(246, 58);
			this.chkHideZero.Name = "chkHideZero";
			this.chkHideZero.Size = new System.Drawing.Size(372, 17);
			this.chkHideZero.TabIndex = 1;
			this.chkHideZero.Text = "اخفاء القيم الحسابات الصفرية";
			this.chkHideZero.UseVisualStyleBackColor = false;
			this.treeVew.BackColor = System.Drawing.Color.White;
			this.treeVew.Dock = System.Windows.Forms.DockStyle.Fill;
			this.treeVew.Font = new System.Drawing.Font("Tahoma", 9f);
			this.treeVew.FullRowSelect = true;
			this.treeVew.HideSelection = false;
			this.treeVew.HotTracking = true;
			this.treeVew.ImageIndex = 0;
			this.treeVew.ImageList = this.imageList1;
			this.treeVew.Indent = 19;
			this.treeVew.ItemHeight = 22;
			this.treeVew.Location = new System.Drawing.Point(992, 67);
			this.treeVew.Margin = new System.Windows.Forms.Padding(0, 2, 0, 1);
			this.treeVew.Name = "treeVew";
			this.treeVew.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.tableLayoutPanel1.SetRowSpan(this.treeVew, 2);
			this.treeVew.SelectedImageIndex = 0;
			this.treeVew.Size = new System.Drawing.Size(222, 451);
			this.treeVew.TabIndex = 208;
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "floder.png");
			this.imageList1.Images.SetKeyName(1, "account.png");
			this.openFileDialog1.FileName = "openFileDialog1";
			base.AcceptButton = this.btnRefersh;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1214, 519);
			base.Controls.Add(this.tableLayoutPanel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_TrialBalance";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "ميزان المراجعة";
			base.Load += new System.EventHandler(frm_TrialBalance_Load_1);
			base.Shown += new System.EventHandler(frm_TrialBalance_Shown);
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dgv).EndInit();
			this.panelEx1.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel2.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
