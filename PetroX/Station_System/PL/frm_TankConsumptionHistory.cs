using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.PL
{
	public sealed class frm_TankConsumptionHistory : dataAcess.BaseForm
	{
		private readonly ComboBox cmbTank;

		private readonly DataGridView gridHistory;

		private readonly DateTimePicker dtpEffectiveAt;

		private readonly NumericUpDown numPrevious;

		private readonly NumericUpDown numCurrent;

		private readonly PetroXButton btnRefresh;

		private readonly PetroXButton btnEdit;

		private readonly PetroXButton btnSave;

		private readonly PetroXButton btnCancel;

		private readonly PetroXButton btnDelete;

		private readonly PetroXButton btnClose;

		private readonly Label lblStatus;

		private readonly long initialTankId;

		private DataTable tanks;

		private DataTable history;

		private bool busy;

		private bool binding;

		private bool editing;

		private bool initialized;

		private long editingLinkId;

		private int version;

		public frm_TankConsumptionHistory()
			: this(0L)
		{
		}

		public frm_TankConsumptionHistory(long tankId)
		{
			initialTankId = tankId;
			base.Name = "frm_TankConsumptionHistory";
			Text = "سجل تغييرات الاستهلاك للخزانات";
			base.Icon = PetroXBrand.Icon;
			Font = PetroXTypography.Create(11f);
			ForeColor = PetroXBrand.Navy;
			BackColor = Color.FromArgb(241, 246, 252);
			base.AutoScaleMode = AutoScaleMode.Dpi;
			base.AutoScaleDimensions = new SizeF(96f, 96f);
			base.ClientSize = new Size(1080, 730);
			MinimumSize = new Size(960, 650);
			RightToLeft = RightToLeft.Yes;
			RightToLeftLayout = true;
			base.StartPosition = FormStartPosition.CenterParent;
			DoubleBuffered = true;
			TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				Padding = new Padding(16),
				ColumnCount = 1,
				RowCount = 7
			};
			tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 54f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 78f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 54f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
			base.Controls.Add(tableLayoutPanel);
			tableLayoutPanel.Controls.Add(new Label
			{
				Text = Text,
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Font = PetroXTypography.Create(20f, FontStyle.Bold),
				Margin = new Padding(6, 0, 6, 8)
			}, 0, 0);
			TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				ColumnCount = 2,
				RowCount = 1,
				Margin = new Padding(6, 0, 6, 0)
			};
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110f));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			tableLayoutPanel2.Controls.Add(new Label
			{
				Text = "الخزان",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Font = PetroXTypography.Create(11f, FontStyle.Bold)
			}, 0, 0);
			cmbTank = new ComboBox
			{
				Name = "cmbTankHistory",
				AccessibleName = "الخزان",
				Dock = DockStyle.Fill,
				DropDownStyle = ComboBoxStyle.DropDownList,
				BindingContext = new BindingContext(),
				Margin = new Padding(6, 5, 6, 5),
				Font = PetroXTypography.Create(12f),
				TabIndex = 0
			};
			cmbTank.SelectedIndexChanged += delegate
			{
				if (!binding && !busy && initialized)
				{
					RefreshAsync();
				}
			};
			tableLayoutPanel2.Controls.Add(cmbTank, 1, 0);
			tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 1);
			tableLayoutPanel.Controls.Add(new Label
			{
				Text = "يمكن تعديل أو حذف آخر ربط قبل إنشاء فواتير بيع يومي لاحقة. ألغِ الفواتير اللاحقة والربط الأحدث أولاً.",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Margin = new Padding(6, 0, 6, 0)
			}, 0, 2);
			gridHistory = new DataGridView
			{
				Name = "gridHistory",
				AccessibleName = "سجل تغييرات الاستهلاك",
				Dock = DockStyle.Fill,
				ReadOnly = true,
				AllowUserToAddRows = false,
				AllowUserToDeleteRows = false,
				AllowUserToResizeRows = false,
				MultiSelect = false,
				SelectionMode = DataGridViewSelectionMode.FullRowSelect,
				RowHeadersVisible = false,
				AutoGenerateColumns = false,
				AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
				BackgroundColor = Color.White,
				BorderStyle = BorderStyle.FixedSingle,
				EnableHeadersVisualStyles = false,
				ColumnHeadersHeight = 46,
				ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
				RightToLeft = RightToLeft.Yes,
				Margin = new Padding(6, 2, 6, 8)
			};
			gridHistory.DefaultCellStyle.Font = PetroXTypography.Create(10.5f);
			gridHistory.DefaultCellStyle.ForeColor = PetroXBrand.Navy;
			gridHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 239, 254);
			gridHistory.DefaultCellStyle.SelectionForeColor = PetroXBrand.Navy;
			gridHistory.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			gridHistory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 250, 254);
			gridHistory.ColumnHeadersDefaultCellStyle.BackColor = PetroXBrand.Navy;
			gridHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			gridHistory.ColumnHeadersDefaultCellStyle.Font = PetroXTypography.Create(10.5f, FontStyle.Bold);
			gridHistory.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			gridHistory.RowTemplate.Height = 39;
			gridHistory.GridColor = Color.FromArgb(214, 227, 241);
			AddColumn("LinkID", "الرقم", 55f, null);
			AddColumn("tankName", "الخزان", 130f, null);
			AddColumn("pumpName", "المضخة", 130f, null);
			AddColumn("materialName", "المادة", 100f, null);
			AddColumn("actionName", "العملية", 105f, null);
			AddColumn("EffectiveAt", "تاريخ ووقت التحويل", 180f, "dd/MM/yyyy HH:mm:ss");
			AddColumn("previousRead", "القراءة السابقة", 120f, "N3");
			AddColumn("currentRead", "قراءة التحويل", 120f, "N3");
			gridHistory.Columns.Add(new DataGridViewCheckBoxColumn
			{
				Name = "CanEdit",
				DataPropertyName = "CanEdit",
				HeaderText = "قابل للتعديل",
				FillWeight = 65f,
				MinimumWidth = 70,
				ReadOnly = true
			});
			gridHistory.SelectionChanged += delegate
			{
				if (!binding && !editing)
				{
					UpdateSelected();
				}
			};
			tableLayoutPanel.Controls.Add(gridHistory, 0, 3);
			TableLayoutPanel tableLayoutPanel3 = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				ColumnCount = 2,
				RowCount = 4,
				Margin = new Padding(6, 0, 6, 4),
				Padding = new Padding(4, 3, 4, 2),
				BackColor = Color.White
			};
			tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
			tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			Label historyDateLabel = EditorLabel("تاريخ ووقت التحويل");
			tableLayoutPanel3.Controls.Add(historyDateLabel, 0, 0);
			tableLayoutPanel3.SetColumnSpan(historyDateLabel, 2);
			tableLayoutPanel3.Controls.Add(EditorLabel("القراءة السابقة"), 0, 2);
			tableLayoutPanel3.Controls.Add(EditorLabel("قراءة العداد وقت التحويل"), 1, 2);
			dtpEffectiveAt = new DateTimePicker
			{
				Name = "dtpHistoryEffectiveAt",
				AccessibleName = "تاريخ ووقت التحويل",
				Format = DateTimePickerFormat.Custom,
				CustomFormat = "dd/MM/yyyy   HH:mm:ss",
				Value = DateTime.Now,
				Dock = DockStyle.Fill,
				Font = PetroXTypography.Create(12f),
				Margin = new Padding(6, 4, 6, 5),
				RightToLeft = RightToLeft.No,
				TabIndex = 1
			};
			numPrevious = ReadEditor("numPrevious", "القراءة السابقة");
			numCurrent = ReadEditor("numCurrent", "قراءة العداد وقت التحويل");
			numPrevious.TabIndex = 2;
			numCurrent.TabIndex = 3;
			tableLayoutPanel3.Controls.Add(dtpEffectiveAt, 0, 1);
			tableLayoutPanel3.SetColumnSpan(dtpEffectiveAt, 2);
			tableLayoutPanel3.Controls.Add(numPrevious, 0, 3);
			tableLayoutPanel3.Controls.Add(numCurrent, 1, 3);
			tableLayoutPanel.Controls.Add(tableLayoutPanel3, 0, 4);
			FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
			{
				Dock = DockStyle.Fill,
				FlowDirection = FlowDirection.LeftToRight,
				WrapContents = false,
				Padding = new Padding(4, 1, 4, 1)
			};
			btnRefresh = Button("btnRefreshHistory", "تحديث", 110, primary: false);
			btnEdit = Button("btnEditHistory", "تعديل", 110, primary: false);
			btnSave = Button("btnSaveHistory", "حفظ", 110, primary: true);
			btnCancel = Button("btnCancelHistory", "إلغاء", 110, primary: false);
			btnDelete = Button("btnDeleteHistory", "حذف الربط", 150, primary: false);
			btnClose = Button("btnCloseHistory", "إغلاق", 110, primary: false);
			btnRefresh.Click += delegate
			{
				RefreshAsync();
			};
			btnEdit.Click += delegate
			{
				if (!dataAcess.BranchPermissions.Check(this, "EditHistory")) return;
				BeginEdit();
			};
			btnSave.Click += delegate
			{
				if (!dataAcess.BranchPermissions.Check(this, "EditHistory")) return;
				SaveAsync();
			};
			btnCancel.Click += delegate
			{
				editing = false;
				editingLinkId = 0L;
				UpdateSelected();
				SetBusy(value: false);
			};
			btnDelete.Click += delegate
			{
				if (!dataAcess.BranchPermissions.Check(this, "DeleteHistory")) return;
				DeleteAsync();
			};
			btnClose.CausesValidation = false;
			btnClose.Click += delegate
			{
				Close();
			};
			flowLayoutPanel.Controls.AddRange(new Control[6] { btnRefresh, btnEdit, btnSave, btnCancel, btnDelete, btnClose });
			tableLayoutPanel.Controls.Add(flowLayoutPanel, 0, 5);
			lblStatus = new Label
			{
				Name = "lblHistoryStatus",
				Text = "جاري تحميل سجل الربط…",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Margin = new Padding(6, 0, 6, 0),
				Font = PetroXTypography.Create(10.5f)
			};
			tableLayoutPanel.Controls.Add(lblStatus, 0, 6);
			SetBusy(value: false);
			PetroXMenuLayout.Install(this, tableLayoutPanel, gridHistory, 940);
		}

		private static Label EditorLabel(string text)
		{
			return new Label
			{
				Text = text,
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Font = PetroXTypography.Create(10.5f, FontStyle.Bold),
				Margin = new Padding(8, 0, 8, 0)
			};
		}

		private static NumericUpDown ReadEditor(string name, string caption)
		{
			return new PetroXQuantityInput
			{
				Name = name,
				AccessibleName = caption,
				Dock = DockStyle.Fill,
				DecimalPlaces = 3,
				Minimum = 0m,
				Maximum = 999999999999999.999m,
				ThousandsSeparator = true,
				Font = PetroXTypography.Create(12f),
				Margin = new Padding(6, 4, 6, 5),
				TextAlign = HorizontalAlignment.Right
			};
		}

		private static PetroXButton Button(string name, string text, int width, bool primary)
		{
			return new PetroXButton
			{
				Name = name,
				Text = text,
				Width = width,
				Height = 42,
				Primary = primary,
				Margin = new Padding(3, 3, 3, 3)
			};
		}

		private void AddColumn(string name, string heading, float weight, string format)
		{
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn
			{
				Name = name,
				DataPropertyName = name,
				HeaderText = heading,
				FillWeight = weight,
				MinimumWidth = ((name == "EffectiveAt") ? 170 : 55),
				ReadOnly = true,
				SortMode = DataGridViewColumnSortMode.NotSortable
			};
			if (format != null)
			{
				dataGridViewTextBoxColumn.DefaultCellStyle.Format = format;
			}
			gridHistory.Columns.Add(dataGridViewTextBoxColumn);
		}

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);
			RefreshAsync(loadHistory: initialTankId > 0);
		}

		private long SelectedTankId()
		{
			if (cmbTank.SelectedValue == null || !long.TryParse(Convert.ToString(cmbTank.SelectedValue, CultureInfo.InvariantCulture), out var result))
			{
				return 0L;
			}
			return result;
		}

		private DataRow SelectedRow()
		{
			return ((gridHistory.CurrentRow == null) ? null : (gridHistory.CurrentRow.DataBoundItem as DataRowView))?.Row;
		}

		private bool CanEditSelected()
		{
			DataRow dataRow = SelectedRow();
			if (dataRow != null)
			{
				return Convert.ToBoolean(dataRow["CanEdit"], CultureInfo.InvariantCulture);
			}
			return false;
		}

		private bool IsCurrent(int operationVersion)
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
			base.UseWaitCursor = value;
			ComboBox comboBox = cmbTank;
			bool enabled = (gridHistory.Enabled = !busy && !editing);
			comboBox.Enabled = enabled;
			btnRefresh.Enabled = !busy && !editing;
			PetroXButton petroXButton = btnEdit;
			enabled = (btnDelete.Enabled = !busy && !editing && CanEditSelected());
			petroXButton.Enabled = enabled;
			PetroXButton petroXButton2 = btnSave;
			enabled = (btnCancel.Enabled = !busy && editing);
			petroXButton2.Enabled = enabled;
			btnClose.Enabled = !busy;
			DateTimePicker dateTimePicker = dtpEffectiveAt;
			NumericUpDown numericUpDown = numPrevious;
			bool flag4 = (numCurrent.Enabled = !busy && editing);
			enabled = (numericUpDown.Enabled = flag4);
			dateTimePicker.Enabled = enabled;
		}

		private async void RefreshAsync(bool loadHistory = true)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			if (busy || editing)
			{
				return;
			}
			int operationVersion = ++version;
			long tankId = (initialized ? SelectedTankId() : initialTankId);
			SetBusy(value: true);
			Status(loadHistory ? "جاري تحميل سجل تغييرات الاستهلاك…" : "جاري تحميل الخزانات…", error: false);
			try
			{
				DataTable dataTable = await Task.Run(() => TankRepository.LoadTanks());
				if (!IsCurrent(operationVersion))
				{
					dataTable.Dispose();
					return;
				}
				binding = true;
				try
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["id"] = 0L;
					dataRow["tankName"] = "جميع الخزانات";
					dataTable.Rows.InsertAt(dataRow, 0);
					DataTable dataTable2 = tanks;
					tanks = dataTable;
					cmbTank.DisplayMember = "tankName";
					cmbTank.ValueMember = "id";
					cmbTank.DataSource = tanks;
					cmbTank.SelectedValue = tankId;
					if (cmbTank.SelectedIndex < 0)
					{
						cmbTank.SelectedValue = 0L;
					}
					initialized = true;
					dataTable2?.Dispose();
				}
				finally
				{
					binding = false;
				}
				if (!loadHistory)
				{
					Status("اختر الخزان أو اضغط تحديث لعرض سجل تغييرات الاستهلاك.", error: false);
					return;
				}
				long selectedTankId = SelectedTankId();
				DataTable dataTable3 = await Task.Run(() => TankConsumptionRepository.LoadHistory(selectedTankId));
				if (!IsCurrent(operationVersion))
				{
					dataTable3.Dispose();
					return;
				}
				BindHistory(dataTable3);
				if (history.Rows.Count == 0)
				{
					Status("لا توجد عمليات ربط محفوظة للخزان المحدد.", error: false);
				}
				else
				{
					UpdateSelected();
				}
			}
			catch (Exception ex)
			{
				if (IsCurrent(operationVersion))
				{
					Status("تعذر تحميل السجل: " + ex.Message, error: true);
				}
			}
			finally
			{
				if (IsCurrent(operationVersion))
				{
					SetBusy(value: false);
				}
			}
		}

		private void BindHistory(DataTable loaded)
		{
			binding = true;
			try
			{
				DataTable dataTable = history;
				history = loaded;
				gridHistory.DataSource = history;
				dataTable?.Dispose();
			}
			finally
			{
				binding = false;
			}
		}

		private void UpdateSelected()
		{
			DataRow dataRow = SelectedRow();
			if (dataRow != null)
			{
				DateTime dateTime = BusinessDate.Read(dataRow["EffectiveAt"]);
				if (dateTime >= dtpEffectiveAt.MinDate && dateTime <= dtpEffectiveAt.MaxDate)
				{
					dtpEffectiveAt.Value = dateTime;
				}
				numPrevious.Value = Convert.ToDecimal(dataRow["previousRead"], CultureInfo.InvariantCulture);
				numCurrent.Value = (dataRow.IsNull("currentRead") ? numPrevious.Value : Convert.ToDecimal(dataRow["currentRead"], CultureInfo.InvariantCulture));
				Status(CanEditSelected() ? "هذا آخر ربط، ولا توجد فواتير بيع يومي أُنشئت بعده؛ يمكن تعديله أو حذفه." : "يوجد ربط أحدث للمضخة أو فواتير بيع يومي أُنشئت بعد هذا الربط؛ ألغِها أولاً قبل تعديله أو حذفه.", error: false);
			}
			SetBusy(busy);
		}

		private void BeginEdit()
		{
			if (!busy && !editing && CanEditSelected())
			{
				editingLinkId = Convert.ToInt64(SelectedRow()["LinkID"], CultureInfo.InvariantCulture);
				editing = true;
				SetBusy(value: false);
				Status("عد\u0651ل القراءات وتاريخ التحويل ثم اضغط حفظ التعديل.", error: false);
				dataAcess.Presentation.NativeInputState.Focus(dtpEffectiveAt);
			}
		}

		private async void SaveAsync()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
			if (busy || !editing || editingLinkId <= 0)
			{
				return;
			}
			if (numCurrent.Value < numPrevious.Value)
			{
				Status("قراءة التحويل يجب ألا تقل عن القراءة السابقة.", error: true);
				dataAcess.Presentation.NativeInputState.Focus(numCurrent);
				return;
			}
			long linkId = editingLinkId;
			decimal previous = numPrevious.Value;
			decimal current = numCurrent.Value;
			if (!dataAcess.TransactionDate.Confirm(this, dtpEffectiveAt.Value, BusinessDate.Read(SelectedRow()["EffectiveAt"]))) return;
			DateTime effective = dtpEffectiveAt.Value;
			int operationVersion = ++version;
			SetBusy(value: true);
			Status("جاري حفظ تعديل الربط…", error: false);
			try
			{
				await Task.Run(delegate
				{
					TankConsumptionRepository.EditHistory(linkId, previous, current, effective);
				});
				if (IsCurrent(operationVersion))
				{
					editing = false;
					editingLinkId = 0L;
					long selectedTankId = SelectedTankId();
					DataTable dataTable = await Task.Run(() => TankConsumptionRepository.LoadHistory(selectedTankId));
					if (!IsCurrent(operationVersion))
					{
						dataTable.Dispose();
						return;
					}
					using var savedPins = dataAcess.Presentation.EntryFieldPins.Preserve(this);
					BindHistory(dataTable);
					UpdateSelected();
					Status("تم حفظ تعديل الربط.", error: false);
				}
			}
			catch (Exception ex)
			{
				if (IsCurrent(operationVersion))
				{
					Status("تعذر حفظ التعديل: " + ex.Message, error: true);
				}
			}
			finally
			{
				if (IsCurrent(operationVersion))
				{
					SetBusy(value: false);
				}
			}
		}

		private async void DeleteAsync()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
			if (busy || editing || !CanEditSelected())
			{
				return;
			}
			long linkId = Convert.ToInt64(SelectedRow()["LinkID"], CultureInfo.InvariantCulture);
			int operationVersion = ++version;
			SetBusy(value: true);
			Status("جاري حذف آخر ربط للمضخة…", error: false);
			try
			{
				await Task.Run(delegate
				{
					TankConsumptionRepository.DeleteHistory(linkId);
				});
				if (IsCurrent(operationVersion))
				{
					long selectedTankId = SelectedTankId();
					DataTable dataTable = await Task.Run(() => TankConsumptionRepository.LoadHistory(selectedTankId));
					if (!IsCurrent(operationVersion))
					{
						dataTable.Dispose();
						return;
					}
					using var remainingPins = dataAcess.Presentation.EntryFieldPins.Preserve(this);
					BindHistory(dataTable);
					UpdateSelected();
					Status("تم حذف آخر ربط؛ عاد ربط المضخة السابق إن و\u064fجد.", error: false);
				}
			}
			catch (Exception ex)
			{
				if (IsCurrent(operationVersion))
				{
					Status("تعذر حذف الربط: " + ex.Message, error: true);
				}
			}
			finally
			{
				if (IsCurrent(operationVersion))
				{
					SetBusy(value: false);
				}
			}
		}

		private void Status(string text, bool error)
		{
			lblStatus.Text = text;
			lblStatus.ForeColor = (error ? Color.FromArgb(174, 51, 51) : Color.FromArgb(68, 104, 142));
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				version++;
				if (tanks != null)
				{
					tanks.Dispose();
				}
				if (history != null)
				{
					history.Dispose();
				}
			}
			base.Dispose(disposing);
		}
	}
}
