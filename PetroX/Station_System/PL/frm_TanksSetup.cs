using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.PL
{
	public sealed class frm_TanksSetup : dataAcess.BaseForm
	{
		private readonly TextBox txtTankName;

		private readonly ComboBox cmbMaterial;

		private readonly NumericUpDown numCapacity;

		private readonly NumericUpDown numAvailable;

		private readonly DataGridView gridTanks;

		private readonly PetroXButton btnNew;

		private readonly PetroXButton btnSave;
		private readonly PetroXButton btnEdit = new PetroXButton { Name="btnEdit",Text="تعديل",Width=110,Height=44,Enabled=false };
		private readonly PetroXButton btnDelete = new PetroXButton { Name="btnDelete",Text="حذف",Width=110,Height=44,Enabled=false };

		private readonly PetroXButton btnRefresh;

		private readonly PetroXButton btnClose;

		private readonly Button btnFetchStock;

		private readonly ToolTip tips;

		private readonly Label lblStatus;

		private readonly ErrorProvider errors;

		private DataTable materials;

		private DataTable tanks;

		private bool busy;

		private bool ready;

		private bool binding;

		private bool nameAllowed = true;

		private int operationVersion;

		private long selectedTankId;

		private decimal selectedAvailableLiters;

		public frm_TanksSetup()
		{
			base.Name = "frm_TanksSetup";
			Text = "تهيئة الخزانات";
			base.Icon = PetroXBrand.Icon;
			Font = PetroXTypography.Create(11f);
			ForeColor = PetroXBrand.Navy;
			BackColor = Color.FromArgb(241, 246, 252);
			base.AutoScaleMode = AutoScaleMode.Dpi;
			base.AutoScaleDimensions = new SizeF(96f, 96f);
			base.ClientSize = new Size(960, 650);
			MinimumSize = new Size(780, 570);
			RightToLeft = RightToLeft.Yes;
			RightToLeftLayout = true;
			base.StartPosition = FormStartPosition.CenterParent;
			DoubleBuffered = true;
			SuspendLayout();
			txtTankName = new TextBox
			{
				Name = "txtTankName",
				MaxLength = 150,
				Font = PetroXTypography.Create(12f),
				TabIndex = 0,
				AccessibleName = "اسم الخزان"
			};
			cmbMaterial = new ComboBox
			{
				Name = "cmbMaterial",
				DropDownStyle = ComboBoxStyle.DropDownList,
				Font = PetroXTypography.Create(12f),
				TabIndex = 1,
				AccessibleName = "نوع المادة",
				IntegralHeight = false,
				MaxDropDownItems = 12,
				DropDownHeight = 300
			};
			numCapacity = CreateQuantity("numCapacity", "سعة الخزان باللتر", 2, 0m);
			numAvailable = CreateQuantity("numAvailable", "الكمية المتوفرة باللتر", 3, 0m);
			btnFetchStock = new Button
			{
				Name = "btnFetchStock",
				Text = "↻",
				AccessibleName = "جلب مخزون المادة باللتر",
				Width = 42,
				UseMnemonic = false,
				Enabled = false,
				TabIndex = 4,
				Font = new Font("Segoe UI Symbol", 12f, FontStyle.Regular),
				FlatStyle = FlatStyle.Flat,
				BackColor = Color.White,
				ForeColor = PetroXBrand.Navy,
				UseVisualStyleBackColor = false
			};
			btnFetchStock.FlatAppearance.BorderColor = Color.FromArgb(170, 201, 227);
			btnFetchStock.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 241, 253);
			btnFetchStock.Click += delegate
			{
				if (!dataAcess.BranchPermissions.Check(this, "Fetch")) return;
				FetchStockAsync();
			};
			tips = new ToolTip();
			tips.SetToolTip(btnFetchStock, "جلب كمية مخزون المادة المحددة باللتر حتى اليوم");
			cmbMaterial.SelectedIndexChanged += delegate
			{
				UpdateFetchStock();
			};
			btnSave = new PetroXButton
			{
				Name = "btnSave",
				Text = "إضافة",
				Primary = true,
				Width = 172,
				Height = 44,
				TabIndex = 4,
				Enabled = false
			};
			btnNew = new PetroXButton
			{
				Name = "btnNew",
				Text = "جديد",
				Width = 145,
				Height = 44,
				TabIndex = 5,
				Enabled = false
			};
			btnRefresh = new PetroXButton
			{
				Name = "btnRefresh",
				Text = "تحديث",
				Width = 145,
				Height = 44,
				TabIndex = 6,
				Enabled = false
			};
			btnClose = new PetroXButton
			{
				Name = "btnClose",
				Text = "إغلاق",
				Width = 110,
				Height = 44,
				TabIndex = 7,
				CausesValidation = false
			};
			btnClose.Click += delegate
			{
				Close();
			};
			btnSave.Click += Save_Click;
			btnNew.Click += delegate
			{
				if (ready && !busy)
				{
					ClearEditor();
					ShowStatus("أدخل بيانات الخزان الجديد ثم اضغط حفظ.", error: false);
				}
			};
			btnRefresh.Click += delegate
			{
				if (!busy)
				{
					RefreshAsync();
				}
			};
			btnEdit.Click += Save_Click;
			btnDelete.Click += DeleteSelected;
			btnNew.Visible = false;
			base.AcceptButton = btnSave;
			base.CancelButton = btnClose;
			lblStatus = new Label
			{
				Name = "lblStatus",
				AutoSize = false,
				RightToLeft = RightToLeft.Yes,
				Text = "جاري تحميل الخزانات…",
				TextAlign = ContentAlignment.MiddleLeft,
				Font = PetroXTypography.Create(10.5f),
				ForeColor = Color.FromArgb(68, 104, 142)
			};
			gridTanks = new DataGridView
			{
				Name = "gridTanks",
				BackgroundColor = Color.White,
				BorderStyle = BorderStyle.FixedSingle,
				ReadOnly = true,
				AllowUserToAddRows = false,
				AllowUserToDeleteRows = false,
				AllowUserToResizeRows = false,
				AutoGenerateColumns = false,
				SelectionMode = DataGridViewSelectionMode.FullRowSelect,
				MultiSelect = false,
				RowHeadersVisible = false,
				EnableHeadersVisualStyles = false,
				AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
				RightToLeft = RightToLeft.Yes,
				ColumnHeadersHeight = 42,
				ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
				TabIndex = 7
			};
			gridTanks.DefaultCellStyle.Font = PetroXTypography.Create(10.5f);
			gridTanks.DefaultCellStyle.ForeColor = PetroXBrand.Navy;
			gridTanks.DefaultCellStyle.BackColor = Color.White;
			gridTanks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 239, 254);
			gridTanks.DefaultCellStyle.SelectionForeColor = PetroXBrand.Navy;
			gridTanks.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			gridTanks.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 250, 254);
			gridTanks.ColumnHeadersDefaultCellStyle.BackColor = PetroXBrand.Navy;
			gridTanks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			gridTanks.ColumnHeadersDefaultCellStyle.Font = PetroXTypography.Create(11f, FontStyle.Bold);
			gridTanks.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			gridTanks.RowTemplate.Height = 38;
			gridTanks.GridColor = Color.FromArgb(214, 227, 241);
			AddColumn("id", "الرقم", 45f, hidden: true, quantity: false);
			AddColumn("tankName", "اسم الخزان", 190f, hidden: false, quantity: false);
			AddColumn("materialID", "رقم المادة", 50f, hidden: true, quantity: false);
			AddColumn("materialName", "نوع المادة", 145f, hidden: false, quantity: false);
			AddColumn("capacityLiters", "السعة (لتر)", 150f, hidden: false, quantity: true);
			AddColumn("availableLiters", "المتوفر (لتر)", 150f, hidden: false, quantity: true);
			gridTanks.SelectionChanged += Grid_SelectionChanged;
			dataAcess.Presentation.BranchRecordScreen.Configure(this, RefreshAsync, gridTanks);
			numAvailable.Width = 250;
			RecordFormLayout.AddEntryField(this, txtTankName, FieldLabel("اسم الخزان"));
			RecordFormLayout.AddEntryField(this, cmbMaterial, FieldLabel("نوع المادة"));
			RecordFormLayout.AddEntryField(this, numCapacity, FieldLabel("سعة الخزان (لتر)"));
			RecordFormLayout.AddEntryField(this, numAvailable, FieldLabel("الكمية المتوفرة (لتر)"), btnFetchStock);
			Controls.AddRange(new Control[] { btnSave, btnEdit, btnDelete, btnRefresh, btnClose, btnNew, lblStatus, gridTanks });
			ResumeLayout(false);
			errors = new ErrorProvider
			{
				ContainerControl = this,
				BlinkStyle = ErrorBlinkStyle.NeverBlink,
				RightToLeft = true
			};
		}

		private static Label FieldLabel(string text)
		{
			return new Label
			{
				Text = text,
				TextAlign = ContentAlignment.MiddleLeft,
				Font = PetroXTypography.Create(11f, FontStyle.Bold),
			};
		}

		private static NumericUpDown CreateQuantity(string name, string accessibleName, int tabIndex, decimal minimum)
		{
			return new PetroXQuantityInput
			{
				Name = name,
				AccessibleName = accessibleName,
				DecimalPlaces = 3,
				Increment = 1m,
				Minimum = minimum,
				Maximum = 999999999999999.999m,
				Value = minimum,
				ThousandsSeparator = true,
				TextAlign = HorizontalAlignment.Right,
				RightToLeft = RightToLeft.No,
				Font = PetroXTypography.Create(12f),
				TabIndex = tabIndex
			};
		}

		private void AddColumn(string name, string heading, float weight, bool hidden, bool quantity)
		{
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn
			{
				Name = name,
				DataPropertyName = name,
				HeaderText = heading,
				Visible = !hidden,
				FillWeight = weight,
				MinimumWidth = (quantity ? 140 : 135),
				SortMode = DataGridViewColumnSortMode.Automatic
			};
			if (quantity)
			{
				dataGridViewTextBoxColumn.DefaultCellStyle.Format = "N3";
			}
			gridTanks.Columns.Add(dataGridViewTextBoxColumn);
		}

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);
			nameAllowed = txtTankName.Enabled;
			RefreshAsync();
		}

		private void UpdateEditorButtons()
		{
			btnSave.Enabled=ready && !busy && selectedTankId==0;
			btnEdit.Enabled=btnDelete.Enabled=ready && !busy && selectedTankId>0;
			AcceptButton=selectedTankId>0 ? btnEdit : btnSave;
		}

		private async void DeleteSelected(object sender,EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Delete")) return;
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
			if(busy || selectedTankId<=0 || gridTanks.SelectedRows.Count==0) return;
			var row=((DataRowView)gridTanks.SelectedRows[0].DataBoundItem).Row;
			if(MessageBox.Show(this,"حذف الخزان "+row["tankName"]+"؟",Text,MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
			var version=++operationVersion;
			SetBusy(true);
			try {
				await Task.Run(()=>TankRepository.DeleteTank(row));
				if(!IsCurrent(version))return;
				ClearEditor();SetBusy(false);RefreshAsync();
			}
			catch(Exception ex){if(IsCurrent(version)){ShowStatus(ex.Message,true);SetBusy(false);}}
		}

		private void SetBusy(bool value)
		{
			busy = value;
			PetroXButton petroXButton = btnSave;
			bool enabled = (btnNew.Enabled = ready && !value);
			petroXButton.Enabled = enabled;
			UpdateEditorButtons();
			btnRefresh.Enabled = !value;
			txtTankName.Enabled = nameAllowed && !value;
			ComboBox comboBox = cmbMaterial;
			NumericUpDown numericUpDown = numCapacity;
			bool flag2 = (numAvailable.Enabled = !value && ready);
			enabled = (numericUpDown.Enabled = flag2);
			comboBox.Enabled = enabled;
			gridTanks.Enabled = !value && ready;
			btnClose.Enabled = !value;
			UpdateFetchStock();
			base.UseWaitCursor = value;
		}

		private long SelectedMaterialId()
		{
			if (cmbMaterial.SelectedValue == null || !long.TryParse(Convert.ToString(cmbMaterial.SelectedValue, CultureInfo.InvariantCulture), out var result))
			{
				return 0L;
			}
			return result;
		}

		private void UpdateFetchStock()
		{
			if (btnFetchStock != null)
			{
				btnFetchStock.Enabled = !busy && ready && SelectedMaterialId() > 0;
			}
		}

		private async void FetchStockAsync()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			long materialId = SelectedMaterialId();
			if (busy || !ready || materialId <= 0)
			{
				return;
			}
			int version = ++operationVersion;
			SetBusy(value: true);
			ShowStatus("جاري جلب مخزون المادة باللتر…", error: false);
			try
			{
				decimal d = await Task.Run(() => TankRepository.LoadMaterialStockLiters(materialId));
				if (IsCurrent(version) && SelectedMaterialId() == materialId)
				{
					d = decimal.Round(d, 3);
					if (d < numAvailable.Minimum || d > numAvailable.Maximum)
					{
						throw new InvalidOperationException("كمية مخزون المادة خارج النطاق المسموح لحقل الكمية المتوفرة.");
					}
					numAvailable.Value = d;
					errors.SetError(numAvailable, "");
					ShowStatus("تم جلب مخزون المادة حتى اليوم: " + dataAcess.DisplayNumbers.Format(d) + " لتر.", error: false);
				}
			}
			catch (Exception ex)
			{
				if (IsCurrent(version))
				{
					ShowStatus("تعذر جلب المخزون: " + ex.Message, error: true);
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

		private bool IsCurrent(int version)
		{
			if (!base.IsDisposed && !base.Disposing)
			{
				return version == operationVersion;
			}
			return false;
		}

		private DataTable LoadTankRecords()
		{
			using var scope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true, includeReferenceRecords: true);
			return TankRepository.LoadTanks();
		}

		private async void RefreshAsync()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			if (busy)
			{
				return;
			}
			int version = ++operationVersion;
			SetBusy(value: true);
			ShowStatus("جاري تحميل الخزانات…", error: false);
			try
			{
				Tuple<DataTable, DataTable> tuple = await Task.Run(delegate
				{
					TankRepository.EnsureSchema();
					DataTable dataTable2 = TankRepository.LoadMaterials();
					try
					{
						return Tuple.Create(dataTable2, LoadTankRecords());
					}
					catch
					{
						dataTable2.Dispose();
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
					materials = tuple.Item1;
					DataRow dataRow = materials.NewRow();
					dataRow["id"] = 0L;
					dataRow["materialName"] = "اختر نوع المادة";
					materials.Rows.InsertAt(dataRow, 0);
					cmbMaterial.DisplayMember = "materialName";
					cmbMaterial.ValueMember = "id";
					cmbMaterial.DataSource = materials;
					dataTable?.Dispose();
					BindTanks(tuple.Item2);
					ready = materials.Rows.Count > 1;
					ClearEditor();
				}
				finally
				{
					binding = false;
				}
				ShowStatus(ready ? "اختر خزان\u064bا من القائمة لتعديله، أو أدخل خزان\u064bا جديد\u064bا." : "لا توجد مواد متاحة. أضف المادة في تهيئة نظام المحطات ثم اضغط تحديث.", !ready);
			}
			catch (Exception ex)
			{
				if (IsCurrent(version))
				{
					ShowStatus("تعذر تحميل الخزانات: " + ex.Message, error: true);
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

		private void BindTanks(DataTable data)
		{
			bool flag = binding;
			binding = true;
			try
			{
				DataTable dataTable = tanks;
				tanks = data;
				gridTanks.DataSource = tanks;
				gridTanks.CurrentCell = null;
				gridTanks.ClearSelection();
				dataTable?.Dispose();
			}
			finally
			{
				binding = flag;
			}
		}

		private void ClearEditor()
		{
			selectedTankId = 0L;
			selectedAvailableLiters = default(decimal);
			errors.Clear();
			txtTankName.Clear();
			cmbMaterial.SelectedValue = 0L;
			numCapacity.Value = numCapacity.Minimum;
			numAvailable.Value = 0m;
			UpdateEditorButtons();
			bool flag = binding;
			binding = true;
			try
			{
				gridTanks.CurrentCell = null;
				gridTanks.ClearSelection();
			}
			finally
			{
				binding = flag;
			}
			if (ready && !busy)
			{
				dataAcess.Presentation.NativeInputState.Focus(txtTankName);
			}
		}

		private void Grid_SelectionChanged(object sender, EventArgs e)
		{
			if (binding || busy || !ready || gridTanks.SelectedRows.Count == 0 || !(gridTanks.SelectedRows[0].DataBoundItem is DataRowView dataRowView))
			{
				return;
			}
			try
			{
				selectedTankId = Convert.ToInt64(dataRowView["id"], CultureInfo.InvariantCulture);
				txtTankName.Text = Convert.ToString(dataRowView["tankName"], CultureInfo.CurrentCulture);
				cmbMaterial.SelectedValue = Convert.ToInt64(dataRowView["materialID"], CultureInfo.InvariantCulture);
				numCapacity.Value = Convert.ToDecimal(dataRowView["capacityLiters"], CultureInfo.InvariantCulture);
				numAvailable.Value = Convert.ToDecimal(dataRowView["availableLiters"], CultureInfo.InvariantCulture);
				selectedAvailableLiters = numAvailable.Value;
				errors.Clear();
				UpdateEditorButtons();
				ShowStatus("تعديل الخزان المحدد: " + txtTankName.Text, error: false);
			}
			catch (Exception)
			{
				ClearEditor();
				ShowStatus("تعذر قراءة بيانات الخزان المحدد. اضغط تحديث.", error: true);
			}
		}

		private bool TryReadInput(out string name, out long materialId, out decimal capacity, out decimal available)
		{
			errors.Clear();
			ValidateChildren();
			name = txtTankName.Text.Trim();
			materialId = 0L;
			capacity = numCapacity.Value;
			available = numAvailable.Value;
			if (name.Length == 0)
			{
				errors.SetError(txtTankName, "اكتب اسم الخزان.");
				dataAcess.Presentation.NativeInputState.Focus(txtTankName);
				ShowStatus("اكتب اسم الخزان قبل الحفظ.", error: true);
				return false;
			}
			if (cmbMaterial.SelectedIndex < 0 || cmbMaterial.SelectedValue == null || !long.TryParse(Convert.ToString(cmbMaterial.SelectedValue, CultureInfo.InvariantCulture), out materialId) || materialId <= 0)
			{
				errors.SetError(cmbMaterial, "اختر نوع المادة.");
				dataAcess.Presentation.NativeInputState.Focus(cmbMaterial);
				ShowStatus("اختر نوع المادة قبل الحفظ.", error: true);
				return false;
			}
			if (capacity <= 0m)
			{
				errors.SetError(numCapacity, "يجب أن تكون سعة الخزان أكبر من صفر.");
				dataAcess.Presentation.NativeInputState.Focus(numCapacity);
				ShowStatus("يجب أن تكون سعة الخزان أكبر من صفر.", error: true);
				return false;
			}
			return true;
		}

		private async void Save_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, selectedTankId > 0 ? "Edit" : "Add")) return;
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
			if (busy || !ready || !TryReadInput(out var name, out var materialId, out var capacity, out var available))
			{
				return;
			}
			long id = selectedTankId;
			decimal expectedAvailable = selectedAvailableLiters;
			int version = ++operationVersion;
			bool saved = false;
			SetBusy(value: true);
			ShowStatus("جاري حفظ الخزان…", error: false);
			try
			{
				long num = await TankCapacityCheck.SaveAsync(this, approval => Task.Run(() =>
					TankRepository.SaveFromSnapshot(id, name, materialId, capacity, available, expectedAvailable, approval)));
				if (num == 0)
				{
					if (IsCurrent(version)) ShowStatus("تم إلغاء الحفظ.", error: false);
					return;
				}
				saved = true;
				if (IsCurrent(version))
				{
					selectedTankId = num;
					UpdateEditorButtons();
					DataTable dataTable = await Task.Run(LoadTankRecords);
					if (!IsCurrent(version))
					{
						dataTable.Dispose();
						return;
					}
					BindTanks(dataTable);
					ClearEditor();
					ShowStatus((id == 0L) ? "تم حفظ الخزان بنجاح." : "تم حفظ تعديل الخزان بنجاح.", error: false);
				}
			}
			catch (Exception ex)
			{
				if (IsCurrent(version))
				{
					ShowStatus(saved ? ("تم حفظ الخزان، وتعذر تحديث القائمة. اضغط تحديث: " + ex.Message) : ("تعذر حفظ الخزان: " + ex.Message), error: true);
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

		private void ShowStatus(string text, bool error)
		{
			lblStatus.Text = text;
			lblStatus.ForeColor = (error ? Color.FromArgb(174, 51, 51) : Color.FromArgb(68, 104, 142));
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				operationVersion++;
				errors.Dispose();
				tips.Dispose();
				if (materials != null)
				{
					materials.Dispose();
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
