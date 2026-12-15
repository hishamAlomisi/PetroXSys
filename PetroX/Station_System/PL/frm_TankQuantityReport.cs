using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using dataAcess;
using dataAcess.Presentation;

namespace Station_System.PL
{
	public sealed class frm_TankQuantityReport : dataAcess.BaseForm
	{
		private const string CancelBalanceCaption = "إلغاء الموازنة";

		private readonly ComboBox cmbMaterial;

		private readonly ComboBox cmbTank;

		private readonly ComboBox cmbPeriod;

		private readonly ComboBox cmbReport;

		private readonly DateTimePicker dtpFrom;

		private readonly DateTimePicker dtpTo;

		private readonly Label lblExplanation;

		private readonly Label lblStatus;

		private readonly DataGridView gridReport;

		private readonly DataGridViewImageColumn cancelBalanceColumn;

		private readonly PetroXButton btnShow;

		private readonly PetroXButton btnRefresh;

		private readonly PetroXButton btnPrint;

		private readonly PetroXButton btnClose;

		private DataTable materials;

		private DataTable tanks;

		private DataTable tankChoices;

		private DataTable report;

		private Dictionary<DataRow, Guid> balanceOperations = new Dictionary<DataRow, Guid>();

		private Bitmap cancelBalanceIcon;

		private bool busy;

		private bool ready;

		private bool binding;

		private int operationVersion;

		private bool reportMatchesFilters;

		private bool balanceRefreshPending;

		private int displayedReportKind;

		private string displayedPeriod;

		private string displayedFilters;

		public frm_TankQuantityReport()
		{
			base.Name = "frm_TankQuantityReport";
			Text = "تقرير كميات الخزانات";
			base.Icon = PetroXBrand.Icon;
			Font = PetroXTypography.Create(11f);
			ForeColor = PetroXBrand.Navy;
			BackColor = Color.FromArgb(241, 246, 252);
			base.AutoScaleMode = AutoScaleMode.Dpi;
			base.AutoScaleDimensions = new SizeF(96f, 96f);
			base.ClientSize = new Size(1120, 740);
			MinimumSize = new Size(970, 660);
			RightToLeft = RightToLeft.Yes;
			RightToLeftLayout = true;
			base.StartPosition = FormStartPosition.CenterParent;
			DoubleBuffered = true;
			TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				Padding = new Padding(18),
				ColumnCount = 1,
				RowCount = 6
			};
			tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 160f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 54f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			base.Controls.Add(tableLayoutPanel);
			tableLayoutPanel.Controls.Add(new Label
			{
				Name = "lblHeading",
				Text = Text,
				Dock = DockStyle.Fill,
				Font = PetroXTypography.Create(21f, FontStyle.Bold),
				TextAlign = ContentAlignment.MiddleLeft,
				Margin = new Padding(6, 0, 6, 8)
			}, 0, 0);
			TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
			{
				Name = "filters",
				Dock = DockStyle.Fill,
				ColumnCount = 3,
				RowCount = 3,
				BackColor = Color.White,
				Padding = new Padding(8, 4, 8, 4),
				Margin = new Padding(6, 0, 6, 8)
			};
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 46f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			cmbReport = Choice("cmbReport", "نوع التقرير", 0);
			cmbMaterial = Choice("cmbMaterial", "المادة", 1);
			cmbTank = Choice("cmbTank", "الخزان", 2);
			cmbPeriod = Choice("cmbPeriod", "نوع العرض", 3);
			cmbPeriod.Items.AddRange(new object[5] { "خلال يوم", "حتى يوم", "خلال شهر", "خلال سنة", "خلال الفترة من إلى" });
			cmbReport.Items.AddRange(new object[3] { "تقرير إجمالي", "إجمالي وارد ومنصرف", "تقرير تفصيلي" });
			cmbPeriod.SelectedIndex = (cmbReport.SelectedIndex = 0);
			tableLayoutPanel2.Controls.Add(FieldLabel("نوع التقرير"), 0, 0);
			tableLayoutPanel2.Controls.Add(FieldLabel("المادة"), 1, 0);
			tableLayoutPanel2.Controls.Add(FieldLabel("الخزان"), 2, 0);
			tableLayoutPanel2.Controls.Add(cmbReport, 0, 1);
			tableLayoutPanel2.Controls.Add(cmbMaterial, 1, 1);
			tableLayoutPanel2.Controls.Add(cmbTank, 2, 1);
			dtpFrom = DateChoice("dtpFrom", "التاريخ أو بداية الفترة", 4);
			dtpTo = DateChoice("dtpTo", "نهاية الفترة", 5);
			var period = new PetroXPeriodField(new Label { Visible = false }, new Control[] { cmbPeriod, dtpFrom, dtpTo }, false)
			{
				Name = "period_cmbPeriod",
				Anchor = AnchorStyles.Top | AnchorStyles.Right
			};
			tableLayoutPanel2.Controls.Add(period, 0, 2);
			tableLayoutPanel2.SetColumnSpan(period, 3);
			tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 1);
			FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
			{
				Dock = DockStyle.Fill,
				FlowDirection = FlowDirection.LeftToRight,
				WrapContents = false,
				Padding = new Padding(4, 1, 4, 1)
			};
			btnShow = new PetroXButton
			{
				Name = "btnShow",
				Text = "عرض التقرير",
				Primary = true,
				Width = 180,
				Height = 44,
				TabIndex = 6,
				Enabled = false
			};
			btnRefresh = new PetroXButton
			{
				Name = "btnRefresh",
				Text = "تحديث القوائم",
				Width = 180,
				Height = 44,
				TabIndex = 7,
				Enabled = false
			};
			btnPrint = new PetroXButton
			{
				Name = "btnPrint",
				Text = "طباعة التقرير",
				Width = 180,
				Height = 44,
				TabIndex = 8,
				Enabled = false
			};
			btnClose = new PetroXButton
			{
				Name = "btnClose",
				Text = "إغلاق",
				Width = 130,
				Height = 44,
				TabIndex = 9,
				CausesValidation = false
			};
			btnShow.Click += delegate
			{
				LoadReportAsync();
			};
			btnRefresh.Click += delegate
			{
				if (!dataAcess.BranchPermissions.Check(this, "Refresh")) return;
				LoadChoicesAsync();
			};
			btnPrint.Click += delegate
			{
				if (!dataAcess.BranchPermissions.Check(this, "Print")) return;
				PrintReport();
			};
			btnClose.Click += delegate
			{
				Close();
			};
			flowLayoutPanel.Controls.AddRange(new Control[4] { btnShow, btnPrint, btnRefresh, btnClose });
			tableLayoutPanel.Controls.Add(flowLayoutPanel, 0, 2);
			base.AcceptButton = btnShow;
			base.CancelButton = btnClose;
			lblExplanation = new Label
			{
				Name = "lblExplanation",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Margin = new Padding(8, 0, 8, 2),
				Font = PetroXTypography.Create(10.5f)
			};
			tableLayoutPanel.Controls.Add(lblExplanation, 0, 3);
			lblStatus = new Label
			{
				Name = "lblStatus",
				Text = "جاري تحميل قوائم الخزانات…",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Margin = new Padding(8, 0, 8, 2),
				Font = PetroXTypography.Create(10.5f),
				ForeColor = Color.FromArgb(68, 104, 142)
			};
			tableLayoutPanel.Controls.Add(lblStatus, 0, 4);
			gridReport = new DataGridView
			{
				Name = "gridReport",
				Dock = DockStyle.Fill,
				BackgroundColor = Color.White,
				BorderStyle = BorderStyle.FixedSingle,
				ReadOnly = true,
				AllowUserToAddRows = false,
				AllowUserToDeleteRows = false,
				AllowUserToResizeRows = false,
				AutoGenerateColumns = true,
				SelectionMode = DataGridViewSelectionMode.FullRowSelect,
				MultiSelect = true,
				RowHeadersVisible = false,
				EnableHeadersVisualStyles = false,
				AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
				RightToLeft = RightToLeft.Yes,
				ColumnHeadersHeight = 44,
				ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
				Margin = new Padding(6, 2, 6, 4),
				TabIndex = 10
			};
			gridReport.DefaultCellStyle.Font = PetroXTypography.Create(10.5f);
			gridReport.DefaultCellStyle.ForeColor = PetroXBrand.Navy;
			gridReport.DefaultCellStyle.BackColor = Color.White;
			gridReport.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 239, 254);
			gridReport.DefaultCellStyle.SelectionForeColor = PetroXBrand.Navy;
			gridReport.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			gridReport.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 250, 254);
			gridReport.ColumnHeadersDefaultCellStyle.BackColor = PetroXBrand.Navy;
			gridReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			gridReport.ColumnHeadersDefaultCellStyle.Font = PetroXTypography.Create(11f, FontStyle.Bold);
			gridReport.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			gridReport.RowTemplate.Height = 38;
			gridReport.GridColor = Color.FromArgb(214, 227, 241);
			cancelBalanceColumn = new DataGridViewImageColumn
			{
				Name = "cancelTankBalance",
				HeaderText = "إلغاء",
				Description = CancelBalanceCaption,
				AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
				Width = 64,
				ReadOnly = true,
				SortMode = DataGridViewColumnSortMode.NotSortable,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleCenter,
					NullValue = null
				}
			};
			gridReport.CellFormatting += FormatCancellationCell;
			gridReport.CellContentClick += CancelBalanceAsync;
			gridReport.CellToolTipTextNeeded += (sender, e) =>
			{
				if (TryBalanceOperation(e.ColumnIndex, e.RowIndex, out _)) e.ToolTipText = CancelBalanceCaption;
			};
			tableLayoutPanel.Controls.Add(gridReport, 0, 5);
			cmbMaterial.SelectedIndexChanged += MaterialChanged;
			cmbTank.SelectedIndexChanged += FiltersChanged;
			cmbPeriod.SelectedIndexChanged += delegate
			{
				UpdateDateMode();
				FiltersChanged(null, EventArgs.Empty);
			};
			cmbReport.SelectedIndexChanged += FiltersChanged;
			dtpFrom.ValueChanged += FiltersChanged;
			dtpTo.ValueChanged += FiltersChanged;
			UpdateDateMode();
			SetBusy(value: false);
			PetroXMenuLayout.Install(this, tableLayoutPanel, gridReport, 940);
			dataAcess.Presentation.BranchRecordScreen.SetReportAction(this, () => "Show");
			dataAcess.Presentation.BranchRecordScreen.ConfigureReport(this, LoadReportAsync, gridReport);
		}

		private static Label FieldLabel(string text)
		{
			return new Label
			{
				Text = text,
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Font = PetroXTypography.Create(11f, FontStyle.Bold),
				Margin = new Padding(8, 0, 8, 0)
			};
		}

		private static ComboBox Choice(string name, string accessibleName, int tabIndex)
		{
			return new ComboBox
			{
				Name = name,
				AccessibleName = accessibleName,
				Dock = DockStyle.Fill,
				DropDownStyle = ComboBoxStyle.DropDownList,
				Font = PetroXTypography.Create(11f),
				Margin = new Padding(8, 2, 8, 8),
				TabIndex = tabIndex,
				Enabled = false,
				IntegralHeight = false,
				DropDownHeight = 300,
				MaxDropDownItems = 12,
				BindingContext = new BindingContext()
			};
		}

		private static DateTimePicker DateChoice(string name, string accessibleName, int tabIndex)
		{
			return new DateTimePicker
			{
				Name = name,
				AccessibleName = accessibleName,
				Dock = DockStyle.Fill,
				Format = DateTimePickerFormat.Custom,
				CustomFormat = "dd/MM/yyyy",
				Value = DateTime.Today,
				Margin = new Padding(8, 2, 8, 8),
				TabIndex = tabIndex,
				Font = PetroXTypography.Create(11f),
				Enabled = false
			};
		}

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);
			LoadChoicesAsync();
		}

		private static long SelectedId(ComboBox combo)
		{
			if (combo.SelectedValue == null || !long.TryParse(Convert.ToString(combo.SelectedValue, CultureInfo.InvariantCulture), out var result))
			{
				return 0L;
			}
			return result;
		}

		private bool IsCurrent(int version)
		{
			if (!base.IsDisposed && !base.Disposing)
			{
				return version == operationVersion;
			}
			return false;
		}

		private void SetBusy(bool value)
		{
			busy = value;
			ComboBox comboBox = cmbMaterial;
			ComboBox comboBox2 = cmbTank;
			ComboBox comboBox3 = cmbPeriod;
			bool flag = (cmbReport.Enabled = ready && !value);
			bool flag3 = (comboBox3.Enabled = flag);
			bool enabled = (comboBox2.Enabled = flag3);
			comboBox.Enabled = enabled;
			dtpFrom.Enabled = ready && !value;
			dtpTo.Enabled = ready && !value && cmbPeriod.SelectedIndex == 4;
			btnShow.Enabled = ready && !value;
			btnRefresh.Enabled = !value;
			btnPrint.Enabled = !value && reportMatchesFilters && report != null;
			base.UseWaitCursor = value;
		}

		private async void LoadChoicesAsync()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			if (busy)
			{
				return;
			}
			long materialId = SelectedId(cmbMaterial);
			long tankId = SelectedId(cmbTank);
			int version = ++operationVersion;
			bool loadedChoices = false;
			SetBusy(value: true);
			reportMatchesFilters = false;
			ShowStatus("جاري تحميل قوائم المواد والخزانات…", error: false);
			try
			{
				Tuple<DataTable, DataTable> tuple = await Task.Run(delegate
				{
					DataTable dataTable3 = TankRepository.LoadMaterials();
					try
					{
						return Tuple.Create(dataTable3, TankRepository.LoadTanks());
					}
					catch
					{
						dataTable3.Dispose();
						throw;
					}
				});
				if (!IsCurrent(version))
				{
					tuple.Item1.Dispose();
					tuple.Item2.Dispose();
					return;
				}
				binding = true;
				try
				{
					DataTable dataTable = materials;
					DataTable dataTable2 = tanks;
					materials = tuple.Item1;
					tanks = tuple.Item2;
					DataRow dataRow = materials.NewRow();
					dataRow["id"] = 0L;
					dataRow["materialName"] = "كافة المواد";
					materials.Rows.InsertAt(dataRow, 0);
					cmbMaterial.DisplayMember = "materialName";
					cmbMaterial.ValueMember = "id";
					cmbMaterial.DataSource = materials;
					cmbMaterial.SelectedValue = materialId;
					if (cmbMaterial.SelectedIndex < 0)
					{
						cmbMaterial.SelectedValue = 0L;
					}
					BindTankChoices(tankId);
					ready = true;
					dataTable?.Dispose();
					dataTable2?.Dispose();
				}
				finally
				{
					binding = false;
				}
				loadedChoices = true;
				UpdateExplanation();
				ShowStatus("تم تحديث القوائم. اضغط عرض التقرير.", error: false);
			}
			catch (Exception ex)
			{
				if (IsCurrent(version))
				{
					ready = false;
					ShowStatus("تعذر تحميل القوائم: " + ex.Message, error: true);
				}
			}
			finally
			{
				if (IsCurrent(version))
				{
					SetBusy(value: false);
				}
			}
			if (loadedChoices && IsCurrent(version) && BranchPermissions.Allows(nameof(frm_TankQuantityReport), "Show"))
			{
				LoadReportAsync();
			}
		}

		private void BindTankChoices(long tankId)
		{
			DataTable dataTable = tanks.Clone();
			long num = SelectedId(cmbMaterial);
			foreach (DataRow row in tanks.Rows)
			{
				if (num == 0L || Convert.ToInt64(row["materialID"], CultureInfo.InvariantCulture) == num)
				{
					dataTable.ImportRow(row);
				}
			}
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2["id"] = 0L;
			dataRow2["tankName"] = "كافة الخزانات";
			dataTable.Rows.InsertAt(dataRow2, 0);
			DataTable dataTable2 = tankChoices;
			tankChoices = dataTable;
			cmbTank.DisplayMember = "tankName";
			cmbTank.ValueMember = "id";
			cmbTank.DataSource = tankChoices;
			cmbTank.SelectedValue = tankId;
			if (cmbTank.SelectedIndex < 0)
			{
				cmbTank.SelectedValue = 0L;
			}
			dataTable2?.Dispose();
		}

		private void MaterialChanged(object sender, EventArgs e)
		{
			if (!binding && !busy && tanks != null)
			{
				binding = true;
				try
				{
					BindTankChoices(SelectedId(cmbTank));
				}
				finally
				{
					binding = false;
				}
				FiltersChanged(sender, e);
			}
		}

		private void FiltersChanged(object sender, EventArgs e)
		{
			if (!binding && !busy)
			{
				reportMatchesFilters = false;
				btnPrint.Enabled = false;
				UpdateExplanation();
				if (ready)
				{
					UpdateCancellationColumn(false);
					ShowStatus("تغيرت خيارات العرض. اضغط عرض التقرير لتحديث النتائج.", error: false);
				}
			}
		}

		private void UpdateDateMode()
		{
			int selectedIndex = cmbPeriod.SelectedIndex;
			dtpFrom.ShowUpDown = selectedIndex == 2 || selectedIndex == 3;
			dtpTo.Enabled = ready && !busy && selectedIndex == 4;
			UpdateExplanation();
		}

		internal static void GetDateRange(int mode, DateTime primary, DateTime last, out DateTime? fromInclusive, out DateTime endExclusive)
		{
			switch (mode)
			{
			case 0:
				fromInclusive = primary.Date;
				endExclusive = primary.Date.AddDays(1.0);
				break;
			case 1:
				fromInclusive = null;
				endExclusive = primary.Date.AddDays(1.0);
				break;
			case 2:
				fromInclusive = new DateTime(primary.Year, primary.Month, 1);
				endExclusive = fromInclusive.Value.AddMonths(1);
				break;
			case 3:
				fromInclusive = new DateTime(primary.Year, 1, 1);
				endExclusive = fromInclusive.Value.AddYears(1);
				break;
			case 4:
				if (primary.Date > last.Date)
				{
					throw new ArgumentException("تاريخ بداية الفترة يجب ألا يتجاوز تاريخ نهايتها.");
				}
				fromInclusive = primary.Date;
				endExclusive = last.Date.AddDays(1.0);
				break;
			default:
				throw new ArgumentException("اختر طريقة عرض التاريخ.");
			}
		}

		private void UpdateExplanation()
		{
			if (lblExplanation == null)
			{
				return;
			}
			try
			{
				GetDateRange(cmbPeriod.SelectedIndex, dtpFrom.Value, dtpTo.Value, out var fromInclusive, out var endExclusive);
				string text = (fromInclusive.HasValue ? ("من " + BusinessDate.Display(fromInclusive.Value) + " إلى " + BusinessDate.Display(endExclusive.AddDays(-1.0))) : ("حتى " + BusinessDate.Display(endExclusive.AddDays(-1.0))));
				lblExplanation.Text = ((cmbReport.SelectedIndex == 2) ? ("الحركات ضمن الفترة: " + text + ". جميع الكميات باللتر.") : ("الكمية المتبقية هي الرصيد التراكمي حتى نهاية " + BusinessDate.Display(endExclusive.AddDays(-1.0)) + ((cmbReport.SelectedIndex == 1) ? ("؛ الوارد والمنصرف ضمن الفترة: " + text + ".") : ".") + " جميع الكميات باللتر."));
				lblExplanation.ForeColor = PetroXBrand.Navy;
			}
			catch (Exception ex)
			{
				lblExplanation.Text = ex.Message;
				lblExplanation.ForeColor = Color.FromArgb(174, 51, 51);
			}
		}

		internal void RefreshAfterTankBalance()
		{
			if (IsDisposed || Disposing || !BranchPermissions.Allows(nameof(frm_TankQuantityReport), "Show")) return;
			balanceRefreshPending = busy;
			if (!busy) LoadReportAsync();
		}

		private async void LoadReportAsync() => await LoadReportAsyncCore();

		private async Task LoadReportAsyncCore(string completion = "")
		{
			if (busy || !ready || !BranchPermissions.Check(this, "Show")) return;
			balanceRefreshPending = false;
			using var operation = OperationProgress.Begin(this);
			using var branchScope = BranchRecordScreen.Use(this);
			DateTime? from;
			DateTime end;
			try
			{
				GetDateRange(cmbPeriod.SelectedIndex, dtpFrom.Value, dtpTo.Value, out from, out end);
			}
			catch (Exception ex)
			{
				ShowStatus(ex.Message, error: true);
				return;
			}
			long materialId = SelectedId(cmbMaterial);
			long tankId = SelectedId(cmbTank);
			int kind = cmbReport.SelectedIndex;
			int version = ++operationVersion;
			string periodText = lblExplanation.Text;
			string filterText = "المادة: " + cmbMaterial.Text + "     الخزان: " + cmbTank.Text;
			reportMatchesFilters = false;
			SetBusy(value: true);
			ShowStatus("جاري إعداد التقرير…", error: false);
			try
			{
				var result = await Task.Run(() => TankReportRepository.Load(materialId, tankId, from, end, kind));
				if (!IsCurrent(version))
				{
					result.Report.Dispose();
					return;
				}
				displayedReportKind = kind;
				displayedPeriod = periodText;
				displayedFilters = filterText;
				BindReport(result.Report, result.BalanceOperations);
				reportMatchesFilters = true;
				UpdateExplanation();
				string resultStatus = report.Rows.Count == 0 ? "لا توجد حركات تطابق الخيارات المحددة." :
					"تم عرض التقرير — عدد السجلات: " + report.Rows.Count.ToString("N0");
				ShowStatus(completion + resultStatus, error: false);
			}
			catch (Exception ex2)
			{
				if (IsCurrent(version))
				{
					ShowStatus(completion + "تعذر إعداد التقرير: " + ex2.Message, error: true);
				}
			}
			finally
			{
				if (IsCurrent(version))
				{
					SetBusy(value: false);
					if (balanceRefreshPending) LoadReportAsync();
				}
			}
		}

		private void BindReport(DataTable data, Dictionary<DataRow, Guid> operations)
		{
			DataTable previous = report;
			report = data;
			balanceOperations = operations;
			gridReport.DataSource = report;
			foreach (DataGridViewColumn column in gridReport.Columns)
			{
				if (column == cancelBalanceColumn) continue;
				column.ReadOnly = true;
				column.MinimumWidth = 125;
				if (column.ValueType == typeof(decimal) || column.ValueType == typeof(double))
				{
					column.DefaultCellStyle.Format = "N3";
					column.MinimumWidth = 155;
				}
				else if (column.ValueType == typeof(DateTime))
				{
					column.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
					column.MinimumWidth = 195;
				}
				else if (column.HeaderText == "طريقة الحركة")
				{
					column.MinimumWidth = 220;
				}
			}
			UpdateCancellationColumn(balanceOperations.Count != 0 && !dataAcess.clsSettings.IsAdministrationBranch);
			previous?.Dispose();
		}

		private void UpdateCancellationColumn(bool available)
		{
			bool attached = cancelBalanceColumn.DataGridView == gridReport;
			if (available && !attached)
			{
				gridReport.Columns.Add(cancelBalanceColumn);
				cancelBalanceColumn.DisplayIndex = 0;
			}
			else if (!available && attached)
				gridReport.Columns.Remove(cancelBalanceColumn);
		}

		private bool TryBalanceOperation(int columnIndex, int rowIndex, out Guid operationId)
		{
			operationId = Guid.Empty;
			return columnIndex >= 0 && columnIndex == cancelBalanceColumn.Index && cancelBalanceColumn.Visible && rowIndex >= 0 &&
				rowIndex < gridReport.Rows.Count && gridReport.Rows[rowIndex].DataBoundItem is DataRowView view &&
				balanceOperations.TryGetValue(view.Row, out operationId);
		}

		private void FormatCancellationCell(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.ColumnIndex < 0 || e.ColumnIndex != cancelBalanceColumn.Index || e.RowIndex < 0) return;
			e.Value = null;
			if (TryBalanceOperation(e.ColumnIndex, e.RowIndex, out _))
			{
				int iconSize = Math.Max(16, 20 * gridReport.DeviceDpi / 96);
				if (cancelBalanceIcon?.Width != iconSize)
				{
					cancelBalanceIcon?.Dispose();
					cancelBalanceIcon = PetroXIcons.Create("cancel", iconSize, Color.Firebrick);
				}
				e.Value = cancelBalanceIcon;
			}
			e.FormattingApplied = true;
		}

		private async void CancelBalanceAsync(object sender, DataGridViewCellEventArgs e)
		{
			if (busy || !reportMatchesFilters || dataAcess.clsSettings.IsAdministrationBranch ||
				!TryBalanceOperation(e.ColumnIndex, e.RowIndex, out Guid operationId)) return;
			if (!dataAcess.BranchPermissions.Check(this, "CancelBalance")) return;
			if (MessageBox.Show(this, "هل تريد إلغاء عملية الموازنة بالكامل وإزالة حركاتها من جميع الخزانات المرتبطة بها؟",
				CancelBalanceCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2,
				MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading) != DialogResult.Yes) return;

			int version = ++operationVersion;
			SetBusy(true);
			ShowStatus("جاري إلغاء عملية الموازنة…", error: false);
			string completion = null;
			try
			{
				using var operation = OperationProgress.BeginImmediate(this, "جاري إلغاء عملية الموازنة…");
				int removed = await Task.Run(() => TankBalanceRepository.Cancel(operationId));
				completion = removed == 0 ? "أُلغيت عملية الموازنة مسبقاً. " : "تم إلغاء عملية الموازنة لكافة الخزانات المرتبطة بها. ";
			}
			catch (Exception ex)
			{
				if (IsCurrent(version)) ShowStatus("تعذر إلغاء عملية الموازنة: " + ex.Message, error: true);
			}
			finally
			{
				if (IsCurrent(version)) SetBusy(false);
			}
			if (IsCurrent(version) && (completion != null || balanceRefreshPending))
				await LoadReportAsyncCore(completion ?? "");
		}

		private void ShowStatus(string text, bool error)
		{
			lblStatus.Text = text;
			lblStatus.ForeColor = (error ? Color.FromArgb(174, 51, 51) : Color.FromArgb(68, 104, 142));
		}

		private void PrintReport()
		{
			if (busy || !reportMatchesFilters || report == null)
			{
				return;
			}
			try
			{
				using (DataTable dataTable = report.Copy())
				{
					using (TankReportPrintPreview tankReportPrintPreview = new TankReportPrintPreview(dataTable, displayedReportKind, displayedPeriod, displayedFilters))
					{
						tankReportPrintPreview.ShowDialog(this);
					}
				}
			}
			catch (Exception ex)
			{
				ShowStatus("تعذر فتح طباعة التقرير: " + ex.Message, error: true);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				operationVersion++;
				if (materials != null)
				{
					materials.Dispose();
				}
				if (tanks != null)
				{
					tanks.Dispose();
				}
				if (tankChoices != null)
				{
					tankChoices.Dispose();
				}
				if (report != null)
				{
					report.Dispose();
				}
				balanceOperations.Clear();
				if (cancelBalanceColumn.DataGridView == null) cancelBalanceColumn.Dispose();
				cancelBalanceIcon?.Dispose();
			}
			base.Dispose(disposing);
		}
	}
}
