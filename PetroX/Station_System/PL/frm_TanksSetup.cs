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
			TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				Padding = new Padding(16),
				ColumnCount = 1,
				RowCount = 5,
				BackColor = BackColor
			};
			tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 166f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 56f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			base.Controls.Add(tableLayoutPanel);
			Label control = new Label
			{
				Name = "lblHeading",
				Text = Text,
				Dock = DockStyle.Fill,
				Font = PetroXTypography.Create(21f, FontStyle.Bold),
				TextAlign = ContentAlignment.MiddleLeft,
				ForeColor = PetroXBrand.Navy,
				Margin = new Padding(5, 0, 5, 10)
			};
			tableLayoutPanel.Controls.Add(control, 0, 0);
			TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				ColumnCount = 2,
				RowCount = 4,
				BackColor = Color.White,
				Padding = new Padding(4)
			};
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 47f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 47f));
			tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 1);
			txtTankName = new TextBox
			{
				Name = "txtTankName",
				MaxLength = 150,
				Dock = DockStyle.Fill,
				Font = PetroXTypography.Create(12f),
				Margin = new Padding(8, 3, 8, 12),
				TabIndex = 0,
				AccessibleName = "اسم الخزان"
			};
			cmbMaterial = new ComboBox
			{
				Name = "cmbMaterial",
				Dock = DockStyle.Fill,
				DropDownStyle = ComboBoxStyle.DropDownList,
				Font = PetroXTypography.Create(12f),
				Margin = new Padding(8, 3, 8, 12),
				TabIndex = 1,
				AccessibleName = "نوع المادة",
				IntegralHeight = false,
				MaxDropDownItems = 12,
				DropDownHeight = 300
			};
			numCapacity = CreateQuantity("numCapacity", "سعة الخزان باللتر", 2, 0m);
			numAvailable = CreateQuantity("numAvailable", "الكمية المتوفرة باللتر", 3, 0m);
			tableLayoutPanel2.Controls.Add(FieldLabel("اسم الخزان"), 0, 0);
			tableLayoutPanel2.Controls.Add(FieldLabel("نوع المادة"), 1, 0);
			tableLayoutPanel2.Controls.Add(txtTankName, 0, 1);
			tableLayoutPanel2.Controls.Add(cmbMaterial, 1, 1);
			tableLayoutPanel2.Controls.Add(FieldLabel("سعة الخزان (لتر)"), 0, 2);
			tableLayoutPanel2.Controls.Add(FieldLabel("الكمية المتوفرة (لتر)"), 1, 2);
			tableLayoutPanel2.Controls.Add(numCapacity, 0, 3);
			TableLayoutPanel tableLayoutPanel3 = new TableLayoutPanel
			{
				Name = "availableField",
				Dock = DockStyle.Fill,
				ColumnCount = 2,
				RowCount = 1,
				Margin = new Padding(8, 0, 8, 0)
			};
			tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42f));
			numAvailable.Margin = new Padding(0, 0, 5, 0);
			btnFetchStock = new Button
			{
				Name = "btnFetchStock",
				Text = "↻",
				AccessibleName = "جلب مخزون المادة باللتر",
				Dock = DockStyle.Fill,
				Margin = new Padding(0),
				MinimumSize = new Size(34, 34),
				Enabled = false,
				TabIndex = 4,
				Font = new Font("Segoe UI Symbol", 18f, FontStyle.Regular),
				FlatStyle = FlatStyle.Flat,
				BackColor = Color.White,
				ForeColor = PetroXBrand.Navy,
				UseVisualStyleBackColor = false
			};
			btnFetchStock.FlatAppearance.BorderColor = Color.FromArgb(170, 201, 227);
			btnFetchStock.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 241, 253);
			btnFetchStock.Click += delegate
			{
				FetchStockAsync();
			};
			tableLayoutPanel3.Controls.Add(numAvailable, 0, 0);
			tableLayoutPanel3.Controls.Add(btnFetchStock, 1, 0);
			tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 1, 3);
			tips = new ToolTip();
			tips.SetToolTip(btnFetchStock, "جلب كمية مخزون المادة المحددة باللتر حتى اليوم");
			cmbMaterial.SelectedIndexChanged += delegate
			{
				UpdateFetchStock();
			};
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
			flowLayoutPanel.Controls.AddRange(new Control[] { btnSave,btnEdit,btnDelete,btnRefresh,btnClose });
			btnNew.Visible=false;
			tableLayoutPanel.Controls.Add(flowLayoutPanel, 0, 2);
			base.AcceptButton = btnSave;
			base.CancelButton = btnClose;
			lblStatus = new Label
			{
				Name = "lblStatus",
				Text = "جاري تحميل الخزانات…",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Font = PetroXTypography.Create(10.5f),
				Margin = new Padding(8, 0, 8, 3),
				ForeColor = Color.FromArgb(68, 104, 142)
			};
			tableLayoutPanel.Controls.Add(lblStatus, 0, 3);
			gridTanks = new DataGridView
			{
				Name = "gridTanks",
				Dock = DockStyle.Fill,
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
				Margin = new Padding(6, 2, 6, 4),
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
			tableLayoutPanel.Controls.Add(gridTanks, 0, 4);
			errors = new ErrorProvider
			{
				ContainerControl = this,
				BlinkStyle = ErrorBlinkStyle.NeverBlink,
				RightToLeft = true
			};
			PetroXMenuLayout.Install(this, tableLayoutPanel, gridTanks, 780);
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

		private static NumericUpDown CreateQuantity(string name, string accessibleName, int tabIndex, decimal minimum)
		{
			return new PetroXQuantityInput
			{
				Name = name,
				AccessibleName = accessibleName,
				Dock = DockStyle.Fill,
				DecimalPlaces = 3,
				Increment = 1m,
				Minimum = minimum,
				Maximum = 999999999999999.999m,
				Value = minimum,
				ThousandsSeparator = true,
				TextAlign = HorizontalAlignment.Right,
				RightToLeft = RightToLeft.No,
				Font = PetroXTypography.Create(12f),
				Margin = new Padding(8, 3, 8, 12),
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

		private async void RefreshAsync()
		{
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
						return Tuple.Create(dataTable2, TankRepository.LoadTanks());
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
				txtTankName.Focus();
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
				txtTankName.Focus();
				ShowStatus("اكتب اسم الخزان قبل الحفظ.", error: true);
				return false;
			}
			if (cmbMaterial.SelectedIndex < 0 || cmbMaterial.SelectedValue == null || !long.TryParse(Convert.ToString(cmbMaterial.SelectedValue, CultureInfo.InvariantCulture), out materialId) || materialId <= 0)
			{
				errors.SetError(cmbMaterial, "اختر نوع المادة.");
				cmbMaterial.Focus();
				ShowStatus("اختر نوع المادة قبل الحفظ.", error: true);
				return false;
			}
			if (capacity <= 0m)
			{
				errors.SetError(numCapacity, "يجب أن تكون سعة الخزان أكبر من صفر.");
				numCapacity.Focus();
				ShowStatus("يجب أن تكون سعة الخزان أكبر من صفر.", error: true);
				return false;
			}
			if (available < 0m || available > capacity)
			{
				errors.SetError(numAvailable, "يجب ألا تتجاوز الكمية المتوفرة سعة الخزان.");
				numAvailable.Focus();
				ShowStatus("الكمية المتوفرة لا يمكن أن تتجاوز سعة الخزان.", error: true);
				return false;
			}
			return true;
		}

		private async void Save_Click(object sender, EventArgs e)
		{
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
				long num = await Task.Run(() => TankRepository.SaveFromSnapshot(id, name, materialId, capacity, available, expectedAvailable));
				saved = true;
				if (IsCurrent(version))
				{
					selectedTankId = num;
					UpdateEditorButtons();
					DataTable dataTable = await Task.Run(() => TankRepository.LoadTanks());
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
