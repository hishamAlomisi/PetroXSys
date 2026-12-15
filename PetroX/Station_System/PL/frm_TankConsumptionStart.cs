using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.PL
{
	public sealed class frm_TankConsumptionStart : dataAcess.BaseForm
	{
		private sealed class PumpReadGrid : DataGridView
		{
			public Action AdvanceRead;

			private bool HandleReadEnter(Keys keyData)
			{
				if ((keyData & Keys.KeyCode) != Keys.Return || (keyData & (Keys.Shift | Keys.Control | Keys.Alt)) != Keys.None || base.CurrentCell == null || base.CurrentCell.OwningColumn.Name != "currentRead")
				{
					return false;
				}
				if (EndEdit() && AdvanceRead != null)
				{
					AdvanceRead();
				}
				return true;
			}

			protected override bool ProcessDialogKey(Keys keyData)
			{
				if (!HandleReadEnter(keyData))
				{
					return base.ProcessDialogKey(keyData);
				}
				return true;
			}

			protected override bool ProcessDataGridViewKey(KeyEventArgs e)
			{
				if (!HandleReadEnter(e.KeyData))
				{
					return base.ProcessDataGridViewKey(e);
				}
				return true;
			}
		}

		private readonly ComboBox cmbTank;

		private readonly PumpReadGrid gridPumps;

		private readonly PetroXButton btnSave;

		private readonly CheckBox btnSelectAll;

		private readonly PetroXButton btnRefresh;

		private readonly PetroXButton btnHistory;

		private readonly PetroXButton btnClose;

		private readonly DateTimePicker dtpEffectiveAt;

		private readonly Label lblDetails;

		private readonly Label lblStatus;

		private readonly Dictionary<long, DataTable> drafts = new Dictionary<long, DataTable>();

		private DataTable tanks;

		private DataTable pumps;

		private bool busy;

		private bool binding;

		private bool ready;

		private bool dirty;

		private int operationVersion;

		private long loadedTankId;

		public frm_TankConsumptionStart()
		{
			base.Name = "frm_TankConsumptionStart";
			Text = "بدء الاستهلاك من خزان";
			base.Icon = PetroXBrand.Icon;
			Font = PetroXTypography.Create(11f);
			ForeColor = PetroXBrand.Navy;
			BackColor = Color.FromArgb(241, 246, 252);
			base.AutoScaleMode = AutoScaleMode.Dpi;
			base.AutoScaleDimensions = new SizeF(96f, 96f);
			base.ClientSize = new Size(1000, 700);
			MinimumSize = new Size(880, 620);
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
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 72f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 56f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
			base.Controls.Add(tableLayoutPanel);
			tableLayoutPanel.Controls.Add(new Label
			{
				Name = "lblHeading",
				Text = Text,
				Dock = DockStyle.Fill,
				Font = PetroXTypography.Create(21f, FontStyle.Bold),
				TextAlign = ContentAlignment.MiddleLeft,
				Margin = new Padding(6, 0, 6, 10)
			}, 0, 0);
			TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				ColumnCount = 2,
				RowCount = 2
			};
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			tableLayoutPanel2.Controls.Add(new Label
			{
				Text = "الخزان",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Font = PetroXTypography.Create(11f, FontStyle.Bold),
				Margin = new Padding(8, 0, 8, 0)
			}, 0, 0);
			cmbTank = new ComboBox
			{
				Name = "cmbTank",
				AccessibleName = "الخزان",
				Dock = DockStyle.Fill,
				DropDownStyle = ComboBoxStyle.DropDownList,
				Font = PetroXTypography.Create(12f),
				Margin = new Padding(8, 3, 8, 10),
				IntegralHeight = false,
				MaxDropDownItems = 12,
				DropDownHeight = 300,
				Enabled = false,
				BindingContext = new BindingContext()
			};
			tableLayoutPanel2.Controls.Add(cmbTank, 0, 1);
			lblDetails = new Label
			{
				Name = "lblDetails",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Padding = new Padding(12, 4, 12, 4),
				Margin = new Padding(8, 0, 8, 10),
				BackColor = Color.White,
				Font = PetroXTypography.Create(10.5f),
				Text = "اختر الخزان لعرض مضخات مادته."
			};
			tableLayoutPanel2.Controls.Add(lblDetails, 1, 0);
			tableLayoutPanel2.SetRowSpan(lblDetails, 2);
			tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 1);
			TableLayoutPanel tableLayoutPanel3 = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				ColumnCount = 2,
				RowCount = 1,
				Margin = new Padding(6, 0, 6, 0)
			};
			tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220f));
			tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			tableLayoutPanel3.Controls.Add(new Label
			{
				Text = "تاريخ ووقت بدء الاستهلاك",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Font = PetroXTypography.Create(11f, FontStyle.Bold)
			}, 0, 0);
			dtpEffectiveAt = new DateTimePicker
			{
				Name = "dtpEffectiveAt",
				AccessibleName = "تاريخ ووقت بدء الاستهلاك",
				Format = DateTimePickerFormat.Custom,
				CustomFormat = "dd/MM/yyyy   HH:mm:ss",
				Value = DateTime.Now,
				Dock = DockStyle.Fill,
				Font = PetroXTypography.Create(12f),
				Margin = new Padding(8, 10, 8, 10),
				RightToLeft = RightToLeft.No
			};
			tableLayoutPanel3.Controls.Add(dtpEffectiveAt, 1, 0);
			tableLayoutPanel.Controls.Add(tableLayoutPanel3, 0, 2);
			tableLayoutPanel.Controls.Add(new Label
			{
				Name = "lblInstructions",
				Dock = DockStyle.Fill,
				Text = "حدد المضخات وأدخل قراءة العداد وقت التحويل. ي\u064fسج\u0651\u064eل الاستهلاك عند حفظ البيع اليومي.",
				TextAlign = ContentAlignment.MiddleLeft,
				Margin = new Padding(8, 0, 8, 0),
				Font = PetroXTypography.Create(10.5f)
			}, 0, 3);
			gridPumps = new PumpReadGrid
			{
				Name = "gridPumps",
				Dock = DockStyle.Fill,
				BackgroundColor = Color.White,
				BorderStyle = BorderStyle.FixedSingle,
				AllowUserToAddRows = false,
				AllowUserToDeleteRows = false,
				AllowUserToResizeRows = false,
				AutoGenerateColumns = false,
				MultiSelect = false,
				SelectionMode = DataGridViewSelectionMode.CellSelect,
				RowHeadersVisible = false,
				EnableHeadersVisualStyles = false,
				AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
				RightToLeft = RightToLeft.Yes,
				ColumnHeadersHeight = 44,
				ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
				Margin = new Padding(6, 2, 6, 8),
				Enabled = false,
				EditMode = DataGridViewEditMode.EditOnEnter
			};
			gridPumps.DefaultCellStyle.Font = PetroXTypography.Create(11f);
			gridPumps.DefaultCellStyle.ForeColor = PetroXBrand.Navy;
			gridPumps.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 239, 254);
			gridPumps.DefaultCellStyle.SelectionForeColor = PetroXBrand.Navy;
			gridPumps.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			gridPumps.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 250, 254);
			gridPumps.ColumnHeadersDefaultCellStyle.BackColor = PetroXBrand.Navy;
			gridPumps.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			gridPumps.ColumnHeadersDefaultCellStyle.Font = PetroXTypography.Create(11f, FontStyle.Bold);
			gridPumps.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			gridPumps.GridColor = Color.FromArgb(214, 227, 241);
			gridPumps.RowTemplate.Height = 40;
			gridPumps.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "pumpID",
				DataPropertyName = "pumpID",
				Visible = false,
				ReadOnly = true
			});
			gridPumps.Columns.Add(new DataGridViewCheckBoxColumn
			{
				Name = "isSelected",
				DataPropertyName = "isSelected",
				HeaderText = "تحديد",
				FillWeight = 55f,
				MinimumWidth = 65,
				SortMode = DataGridViewColumnSortMode.NotSortable
			});
			AddColumn("pumpName", "اسم المضخة", 220f, readOnly: true, numeric: false);
			AddColumn("previousRead", "القراءة السابقة", 160f, readOnly: true, numeric: true);
			AddColumn("currentRead", "القراءة الحالية", 160f, readOnly: false, numeric: true);
			AddColumn("quantity", "الكمية (لتر)", 155f, readOnly: true, numeric: true);
			gridPumps.AdvanceRead = MoveToNextSelectedRead;
			gridPumps.CurrentCellDirtyStateChanged += delegate
			{
				if (!binding && gridPumps.IsCurrentCellDirty && gridPumps.CurrentCell is DataGridViewCheckBoxCell)
				{
					gridPumps.CommitEdit(DataGridViewDataErrorContexts.Commit);
				}
			};
			gridPumps.CellBeginEdit += delegate(object sender, DataGridViewCellCancelEventArgs e)
			{
				if (gridPumps.Columns[e.ColumnIndex].Name == "currentRead" && !IsSelected(gridPumps.Rows[e.RowIndex]))
				{
					e.Cancel = true;
				}
			};
			gridPumps.CellValidating += CellValidating;
			gridPumps.CellParsing += CellParsing;
			gridPumps.CellValueChanged += CellValueChanged;
			gridPumps.DataError += delegate(object sender, DataGridViewDataErrorEventArgs e)
			{
				e.ThrowException = false;
				e.Cancel = true;
				ShowStatus("أدخل قراءة رقمية صحيحة وبثلاث خانات عشرية كحد أقصى.", error: true);
			};
			tableLayoutPanel.Controls.Add(gridPumps, 0, 4);
			FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
			{
				Dock = DockStyle.Fill,
				FlowDirection = FlowDirection.LeftToRight,
				WrapContents = false,
				Padding = new Padding(4, 1, 4, 1)
			};
			btnSave = new PetroXButton
			{
				Name = "btnSave",
				Text = "حفظ",
				Primary = true,
				Width = 125,
				Height = 44,
				Enabled = false
			};
			btnSelectAll = new CheckBox {
				Name="btnSelectAll", AccessibleName="تحديد جميع المضخات", AutoSize=false, CheckAlign=ContentAlignment.MiddleCenter,
				AutoCheck=false, BackColor=gridPumps.ColumnHeadersDefaultCellStyle.BackColor
			};
			gridPumps.Columns["isSelected"].HeaderText = "";
			gridPumps.Controls.Add(btnSelectAll);
			gridPumps.Layout += delegate { PositionHeaderCheck(); };
			gridPumps.ColumnWidthChanged += delegate { PositionHeaderCheck(); };
			gridPumps.ColumnHeadersHeightChanged += delegate { PositionHeaderCheck(); };
			btnSelectAll.FontChanged += delegate { PositionHeaderCheck(); };
			gridPumps.Scroll += delegate { PositionHeaderCheck(); };
			btnRefresh = new PetroXButton
			{
				Name = "btnRefresh",
				Text = "تحديث",
				Width = 150,
				Height = 44,
				Enabled = false
			};
			btnHistory = new PetroXButton
			{
				Name = "btnHistory",
				Text = "", AccessibleName = "سجل الربط", BackgroundImage = Station_System.Properties.Resources.ic_reporting2, BackgroundImageLayout=ImageLayout.Zoom,
				Width = 40,
				Height = 44
			};
			btnClose = new PetroXButton
			{
				Name = "btnClose",
				Text = "إغلاق",
				Width = 110,
				Height = 44,
				CausesValidation = false
			};
			btnSave.Click += delegate
			{
				if (!dataAcess.BranchPermissions.Check(this, "Add")) return;
				SaveAsync();
			};
			btnSelectAll.Click += delegate
			{
				if (!dataAcess.BranchPermissions.Check(this, "SelectAll")) return;
				ToggleAll();
			};
			btnRefresh.Click += delegate
			{
				RefreshAsync();
			};
			btnHistory.Click += delegate
			{
				if (!dataAcess.BranchPermissions.Check(this, "History")) return;
				using (frm_TankConsumptionHistory frm_TankConsumptionHistory2 = new frm_TankConsumptionHistory(SelectedId()))
				{
					frm_TankConsumptionHistory2.ShowDialog(this);
				}
				RefreshAsync();
			};
			btnClose.Click += delegate
			{
				Close();
			};
			base.CancelButton = btnClose;
			flowLayoutPanel.Controls.AddRange(new Control[] { btnSave, btnRefresh, btnClose });
			tableLayoutPanel2.ColumnCount = 3;
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,52f));
			tableLayoutPanel2.Controls.Add(btnHistory,2,0);
			tableLayoutPanel2.SetRowSpan(btnHistory,2);
			btnHistory.Anchor=AnchorStyles.None;
			historyTip.SetToolTip(btnHistory,"سجل الربط");
			tableLayoutPanel.Controls.Add(flowLayoutPanel, 0, 5);
			lblStatus = new Label
			{
				Name = "lblStatus",
				Text = "جاري تحميل الخزانات…",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Margin = new Padding(8, 0, 8, 0),
				ForeColor = Color.FromArgb(68, 104, 142),
				Font = PetroXTypography.Create(10.5f)
			};
			tableLayoutPanel.Controls.Add(lblStatus, 0, 6);
			cmbTank.SelectedIndexChanged += TankSelectionChanged;
			PetroXMenuLayout.Install(this, tableLayoutPanel, gridPumps, 920);
		}

		private void AddColumn(string name, string heading, float weight, bool readOnly, bool numeric)
		{
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn
			{
				Name = name,
				DataPropertyName = name,
				HeaderText = heading,
				ReadOnly = readOnly,
				FillWeight = weight,
				MinimumWidth = (numeric ? 150 : 170),
				SortMode = DataGridViewColumnSortMode.NotSortable
			};
			if (numeric)
			{
				dataGridViewTextBoxColumn.DefaultCellStyle.Format = "N3";
				dataGridViewTextBoxColumn.DefaultCellStyle.NullValue = "";
			}
			if (readOnly)
			{
				dataGridViewTextBoxColumn.DefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
			}
			gridPumps.Columns.Add(dataGridViewTextBoxColumn);
		}

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);
			RefreshAsync();
		}

		private long SelectedId()
		{
			if (cmbTank.SelectedValue == null || !long.TryParse(Convert.ToString(cmbTank.SelectedValue, CultureInfo.InvariantCulture), out var result))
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
			cmbTank.Enabled = !value && ready;
			gridPumps.Enabled = !value && loadedTankId > 0;
			PetroXButton petroXButton = btnSave;
			bool enabled = (btnSelectAll.Enabled = !value && loadedTankId > 0 && pumps != null && pumps.Rows.Count > 0);
			petroXButton.Enabled = enabled;
			btnRefresh.Enabled = !value;
			PetroXButton petroXButton2 = btnHistory;
			PetroXButton petroXButton3 = btnClose;
			bool flag2 = (dtpEffectiveAt.Enabled = !value);
			enabled = (petroXButton3.Enabled = flag2);
			petroXButton2.Enabled = enabled;
			base.UseWaitCursor = value;
		}

		private void CaptureDraft()
		{
			if (dirty && loadedTankId > 0 && pumps != null)
			{
				if (drafts.TryGetValue(loadedTankId, out var value))
				{
					value.Dispose();
				}
				drafts[loadedTankId] = pumps.Copy();
			}
		}

		private bool FinishEdit()
		{
			if (!gridPumps.EndEdit())
			{
				return false;
			}
			if (pumps != null && BindingContext[pumps] != null)
			{
				BindingContext[pumps].EndCurrentEdit();
			}
			return true;
		}

		private async void RefreshAsync()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			if (busy || !FinishEdit())
			{
				return;
			}
			CaptureDraft();
			long tankId = SelectedId();
			int version = ++operationVersion;
			SetBusy(value: true);
			ShowStatus("جاري تحميل الخزانات والقراءات…", error: false);
			try
			{
				DataTable dataTable = await Task.Run(() => TankRepository.LoadTanks());
				if (!IsCurrent(version))
				{
					dataTable.Dispose();
					return;
				}
				binding = true;
				try
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["id"] = 0L;
					dataRow["tankName"] = "اختر الخزان";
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
					dataTable2?.Dispose();
					ready = tanks.Rows.Count > 1;
				}
				finally
				{
					binding = false;
				}
				tankId = SelectedId();
				if (tankId > 0)
				{
					DataTable dataTable3 = await Task.Run(() => TankConsumptionRepository.Load(tankId));
					if (!IsCurrent(version))
					{
						dataTable3.Dispose();
						return;
					}
					bool stale = BindPumps(tankId, dataTable3);
					ShowLoadedStatus(stale);
				}
				else
				{
					ClearPumps();
					ShowStatus(ready ? "اختر الخزان لعرض المضخات وحفظ إعدادات بدء الاستهلاك." : "أضف خزان\u064bا من تهئية الخزانات ثم اضغط تحديث القراءات.", !ready);
				}
				UpdateDetails();
			}
			catch (Exception ex)
			{
				if (IsCurrent(version))
				{
					ShowStatus("تعذر تحديث القراءات: " + ex.Message, error: true);
				}
			}
			finally
			{
				if (IsCurrent(version))
				{
					SetBusy(value: false);
				}
			}
		}

		private async void TankSelectionChanged(object sender, EventArgs e)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			if (binding || busy)
			{
				return;
			}
			if (!FinishEdit())
			{
				binding = true;
				try
				{
					cmbTank.SelectedValue = loadedTankId;
					return;
				}
				finally
				{
					binding = false;
				}
			}
			CaptureDraft();
			long tankId = SelectedId();
			if (tankId <= 0)
			{
				ClearPumps();
				UpdateDetails();
				SetBusy(value: false);
				ShowStatus("اختر الخزان لعرض مضخات مادته.", error: false);
				return;
			}
			int version = ++operationVersion;
			SetBusy(value: true);
			ShowStatus("جاري تحميل مضخات الخزان…", error: false);
			try
			{
				DataTable dataTable = await Task.Run(() => TankConsumptionRepository.Load(tankId));
				if (!IsCurrent(version))
				{
					dataTable.Dispose();
					return;
				}
				bool stale = BindPumps(tankId, dataTable);
				UpdateDetails();
				ShowLoadedStatus(stale);
			}
			catch (Exception ex)
			{
				if (IsCurrent(version))
				{
					ClearPumps();
					UpdateDetails();
					ShowStatus("تعذر تحميل المضخات: " + ex.Message, error: true);
				}
			}
			finally
			{
				if (IsCurrent(version))
				{
					SetBusy(value: false);
				}
			}
		}

		private bool BindPumps(long tankId, DataTable loaded)
		{
			bool result = false;
			dirty = drafts.TryGetValue(tankId, out var value);
			if (dirty)
			{
				Dictionary<long, DataRow> dictionary = new Dictionary<long, DataRow>();
				foreach (DataRow row in value.Rows)
				{
					dictionary[Convert.ToInt64(row["pumpID"], CultureInfo.InvariantCulture)] = row;
				}
				foreach (DataRow row2 in loaded.Rows)
				{
					if (dictionary.TryGetValue(Convert.ToInt64(row2["pumpID"], CultureInfo.InvariantCulture), out var value2))
					{
						row2["isSelected"] = value2["isSelected"];
						if (Convert.ToDecimal(row2["previousRead"], CultureInfo.InvariantCulture) == Convert.ToDecimal(value2["previousRead"], CultureInfo.InvariantCulture))
						{
							row2["currentRead"] = value2["currentRead"];
							continue;
						}
						row2["currentRead"] = DBNull.Value;
						result = true;
					}
				}
			}
			binding = true;
			try
			{
				DataTable dataTable = pumps;
				pumps = loaded;
				loadedTankId = tankId;
				gridPumps.DataSource = pumps;
				gridPumps.CurrentCell = null;
				gridPumps.ClearSelection();
				dataTable?.Dispose();
				UpdateToggleText();
				return result;
			}
			finally
			{
				binding = false;
			}
		}

		private void ClearPumps()
		{
			binding = true;
			try
			{
				gridPumps.DataSource = null;
				if (pumps != null)
				{
					pumps.Dispose();
				}
				pumps = null;
				loadedTankId = 0L;
				dirty = false;
				UpdateToggleText();
			}
			finally
			{
				binding = false;
			}
		}

		private void UpdateDetails()
		{
			DataRowView dataRowView = cmbTank.SelectedItem as DataRowView;
			lblDetails.Text = ((dataRowView == null || SelectedId() <= 0) ? "اختر الخزان لعرض مضخات مادته." : string.Concat("المادة: ", dataRowView["materialName"], "   •   المتوفر: ", dataAcess.DisplayNumbers.Format(Convert.ToDecimal(dataRowView["availableLiters"], CultureInfo.InvariantCulture)), " لتر"));
		}

		private void ShowLoadedStatus(bool stale)
		{
			if (stale)
			{
				ShowStatus("تغيرت قراءة سابقة؛ أعد إدخال القراءة الحالية للمضخة المعنية. بقيت الاختيارات والتعديلات الأخرى محفوظة في الشاشة.", error: true);
			}
			else if (pumps.Rows.Count == 0)
			{
				ShowStatus("لا توجد مضخات تعمل بمادة الخزان المحدد.", error: false);
			}
			else
			{
				ShowStatus(dirty ? "تم تحديث القراءات مع الاحتفاظ بتعديلاتك غير المحفوظة." : "ت\u064fحفظ إعدادات الربط والقراءات هنا تمهيد\u064bا لاحتساب الاستهلاك.", error: false);
			}
		}

		private static bool IsSelected(DataGridViewRow row)
		{
			object value = row.Cells["isSelected"].Value;
			if (value != null && value != DBNull.Value)
			{
				return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			}
			return false;
		}

		private void CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			if (!binding && e.RowIndex >= 0 && e.ColumnIndex >= 0)
			{
				string name = gridPumps.Columns[e.ColumnIndex].Name;
				if (!(name != "isSelected") || !(name != "currentRead"))
				{
					dirty = true;
					gridPumps.Rows[e.RowIndex].ErrorText = "";
					UpdateToggleText();
					ShowStatus("توجد تعديلات غير محفوظة. اضغط حفظ لتثبيت إعدادات هذا الخزان.", error: false);
				}
			}
		}

		private readonly ToolTip historyTip = new ToolTip();

		private void PositionHeaderCheck()
		{
			var column = gridPumps.Columns["isSelected"];
			if (column == null) return;
			var bounds = Rectangle.Intersect(gridPumps.ClientRectangle, gridPumps.GetCellDisplayRectangle(column.Index, -1, true));
			btnSelectAll.Visible = bounds.Width > 0 && bounds.Height > 0;
			if (!btnSelectAll.Visible) return;
			var preferred = btnSelectAll.GetPreferredSize(Size.Empty);
			int width = Math.Min(bounds.Width, preferred.Width);
			int height = Math.Min(bounds.Height, preferred.Height);
			btnSelectAll.SetBounds(bounds.X + (bounds.Width-width)/2, bounds.Y + (bounds.Height-height)/2, width, height);
		}

		private void UpdateToggleText()
		{
			bool flag = pumps != null && pumps.Rows.Count > 0;
			if (pumps != null)
			{
				foreach (DataRow row in pumps.Rows)
				{
					if (!Convert.ToBoolean(row["isSelected"], CultureInfo.InvariantCulture))
					{
						flag = false;
						break;
					}
				}
			}
			btnSelectAll.Checked = flag;
		}

		private void ToggleAll()
		{
			if (busy || pumps == null || !FinishEdit())
			{
				return;
			}
			bool flag = pumps.Rows.Count > 0;
			foreach (DataRow row in pumps.Rows)
			{
				if (!Convert.ToBoolean(row["isSelected"], CultureInfo.InvariantCulture))
				{
					flag = false;
					break;
				}
			}
			foreach (DataRow row2 in pumps.Rows)
			{
				row2["isSelected"] = !flag;
			}
			dirty = true;
			UpdateToggleText();
			ShowStatus("تم " + (flag ? "إلغاء تحديد" : "تحديد") + " جميع المضخات. اضغط حفظ لتثبيت الاختيار.", error: false);
		}

		private static bool TryParseRead(object value, out decimal read)
		{
			string s = Convert.ToString(value, CultureInfo.CurrentCulture).Trim();
			if (!decimal.TryParse(s, NumberStyles.Number, CultureInfo.CurrentCulture, out read))
			{
				return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out read);
			}
			return true;
		}

		private void CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
		{
			if (binding || e.RowIndex < 0 || gridPumps.Columns[e.ColumnIndex].Name != "currentRead")
			{
				return;
			}
			DataGridViewRow dataGridViewRow = gridPumps.Rows[e.RowIndex];
			string text = Convert.ToString(e.FormattedValue, CultureInfo.CurrentCulture).Trim();
			if (text.Length == 0)
			{
				dataGridViewRow.ErrorText = "";
				return;
			}
			decimal num = Convert.ToDecimal(dataGridViewRow.Cells["previousRead"].Value, CultureInfo.InvariantCulture);
			if (!TryParseRead(text, out var read) || read < num || read > 999999999999999.999m || decimal.Round(read, 3) != read)
			{
				e.Cancel = true;
				dataGridViewRow.ErrorText = "القراءة الحالية يجب ألا تقل عن السابقة، وبثلاث خانات عشرية كحد أقصى.";
				ShowStatus(dataGridViewRow.ErrorText, error: true);
			}
			else
			{
				dataGridViewRow.ErrorText = "";
			}
		}

		private void CellParsing(object sender, DataGridViewCellParsingEventArgs e)
		{
			if (!(gridPumps.Columns[e.ColumnIndex].Name != "currentRead"))
			{
				string text = Convert.ToString(e.Value, CultureInfo.CurrentCulture).Trim();
				decimal read;
				if (text.Length == 0)
				{
					e.Value = DBNull.Value;
					e.ParsingApplied = true;
				}
				else if (TryParseRead(text, out read))
				{
					e.Value = read;
					e.ParsingApplied = true;
				}
			}
		}

		private void MoveToNextSelectedRead()
		{
			if (busy || gridPumps.CurrentCell == null)
			{
				return;
			}
			for (int i = gridPumps.CurrentCell.RowIndex + 1; i < gridPumps.Rows.Count; i++)
			{
				if (IsSelected(gridPumps.Rows[i]))
				{
					gridPumps.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(gridPumps.Rows[i].Cells["currentRead"]);
					gridPumps.BeginEdit(selectAll: true);
					if (gridPumps.EditingControl is TextBox textBox)
					{
						textBox.SelectAll();
					}
					return;
				}
			}
			ShowStatus("وصلت إلى آخر مضخة محددة. اضغط حفظ لتثبيت الإعدادات.", error: false);
			dataAcess.Presentation.NativeInputState.Focus(btnSave);
		}

		private async void SaveAsync()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
			if (busy || loadedTankId <= 0 || pumps == null || !FinishEdit())
			{
				return;
			}
			try
			{
				if (!TankPumpReadInput.Prepare(pumps, (string message) => MessageBox.Show(this, message, "تأكيد القراءات الحالية", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading) == DialogResult.Yes))
				{
					ShowStatus("لم يتم الحفظ. أدخل القراءات الحالية أو وافق على اعتماد القراءات السابقة.", error: false);
					return;
				}
			}
			catch (ArgumentException ex)
			{
				ShowStatus(ex.Message, error: true);
				return;
			}
			long tankId = loadedTankId;
			DateTime effectiveAt = dtpEffectiveAt.Value;
			if (!dataAcess.TransactionDate.Confirm(this, effectiveAt)) return;
			DataTable snapshot = pumps.Copy();
			int version = ++operationVersion;
			SetBusy(value: true);
			ShowStatus("جاري حفظ إعدادات بدء الاستهلاك…", error: false);
			try
			{
				await Task.Run(delegate
				{
					TankConsumptionRepository.Save(tankId, snapshot, effectiveAt);
				});
				if (IsCurrent(version))
				{
					if (drafts.TryGetValue(tankId, out var value))
					{
						drafts.Remove(tankId);
						value.Dispose();
					}
					dirty = false;
					pumps.AcceptChanges();
					ShowStatus("تم حفظ الربط وتاريخ التحويل. ي\u064fحتسب الاستهلاك عند إدخال البيع اليومي.", error: false);
				}
			}
			catch (Exception ex2)
			{
				if (IsCurrent(version))
				{
					ShowStatus("تعذر الحفظ: " + ex2.Message, error: true);
				}
			}
			finally
			{
				snapshot.Dispose();
				if (IsCurrent(version))
				{
					SetBusy(value: false);
				}
			}
		}

		private void ShowStatus(string text, bool error)
		{
			lblStatus.Text = text;
			lblStatus.ForeColor = (error ? Color.FromArgb(174, 51, 51) : Color.FromArgb(68, 104, 142));
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				historyTip.Dispose();
				operationVersion++;
				foreach (DataTable value in drafts.Values)
				{
					value.Dispose();
				}
				drafts.Clear();
				if (pumps != null)
				{
					pumps.Dispose();
				}
				if (tanks != null)
				{
					tanks.Dispose();
				}
			}
			base.Dispose(disposing);
		}
	}
}
