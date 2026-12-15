using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.PL
{
	public sealed class frm_TankTransfer : dataAcess.BaseForm
	{
		private readonly ComboBox cmbSourceTank;

		private readonly ComboBox cmbTargetTank;

		private readonly NumericUpDown numQuantity;

		private readonly Label lblSourceDetails;

		private readonly Label lblTargetDetails;

		private readonly Label lblPreview;

		private readonly Label lblStatus;

		private readonly PetroXButton btnTransfer;

		private readonly PetroXButton btnRefresh;

		private readonly PetroXButton btnClose;

		private readonly ErrorProvider errors;

		private DataTable tanks;

		private DataTable sourceChoices;

		private DataTable targetChoices;

		private bool busy;

		private bool ready;
		private readonly DataGridView records = new DataGridView();
		private readonly PetroXButton btnEdit = new PetroXButton { Name="btnEdit", Text="تعديل", Width=110, Height=44, Enabled=false };
		private readonly PetroXButton btnDelete = new PetroXButton { Name="btnDelete", Text="حذف", Width=110, Height=44, Enabled=false };
		private DataRow selected;

		private bool binding;

		private int operationVersion;

		public frm_TankTransfer()
		{
			base.Name = "frm_TankTransfer";
			Text = "تفريغ من خزان لآخر";
			base.Icon = PetroXBrand.Icon;
			Font = PetroXTypography.Create(11f);
			ForeColor = PetroXBrand.Navy;
			BackColor = Color.FromArgb(241, 246, 252);
			base.AutoScaleMode = AutoScaleMode.Dpi;
			base.AutoScaleDimensions = new SizeF(96f, 96f);
			base.ClientSize = new Size(920, 500);
			MinimumSize = new Size(820, 520);
			RightToLeft = RightToLeft.Yes;
			RightToLeftLayout = true;
			base.StartPosition = FormStartPosition.CenterParent;
			DoubleBuffered = true;
			TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				Padding = new Padding(16),
				ColumnCount = 1,
				RowCount = 6,
				BackColor = BackColor
			};
			tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 190f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 94f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 56f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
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
				RowCount = 3,
				BackColor = Color.White,
				Padding = new Padding(4)
			};
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			cmbSourceTank = CreateTankChoice("cmbSourceTank", "الخزان المصدر", 0);
			cmbTargetTank = CreateTankChoice("cmbTargetTank", "الخزان الهدف", 1);
			lblSourceDetails = CreateDetails("lblSourceDetails");
			lblTargetDetails = CreateDetails("lblTargetDetails");
			tableLayoutPanel2.Controls.Add(FieldLabel("الخزان المصدر"), 0, 0);
			tableLayoutPanel2.Controls.Add(FieldLabel("الخزان الهدف"), 1, 0);
			tableLayoutPanel2.Controls.Add(cmbSourceTank, 0, 1);
			tableLayoutPanel2.Controls.Add(cmbTargetTank, 1, 1);
			var details = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, RowCount = 1, AutoSize = true };
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            details.Controls.Add(lblSourceDetails, 0, 0);
            details.Controls.Add(lblTargetDetails, 1, 0);
            tableLayoutPanel.Controls.Add(details, 0, 3);
			tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 1);
			TableLayoutPanel tableLayoutPanel3 = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				ColumnCount = 2,
				RowCount = 2,
				BackColor = Color.White,
				Padding = new Padding(4),
				Margin = new Padding(3, 6, 3, 6)
			};
			tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
			tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
			tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
			tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			numQuantity = new PetroXQuantityInput
			{
				Name = "numQuantity",
				AccessibleName = "كمية التفريغ باللتر",
				Dock = DockStyle.Fill,
				DecimalPlaces = 3,
				Increment = 1m,
				Minimum = 0m,
				Maximum = 999999999999999.999m,
				ThousandsSeparator = true,
				TextAlign = HorizontalAlignment.Left,
				Font = PetroXTypography.Create(13f),
				Margin = new Padding(8, 2, 8, 10),
				TabIndex = 2,
				Enabled = false
			};
			tableLayoutPanel3.Controls.Add(FieldLabel("كمية التفريغ (لتر)"), 0, 0);
			tableLayoutPanel3.Controls.Add(numQuantity, 0, 1);
			tableLayoutPanel.Controls.Add(tableLayoutPanel3, 0, 2);
			lblPreview = new Label
			{
				Name = "lblPreview",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Margin = new Padding(8, 0, 8, 0),
				Padding = new Padding(12, 4, 12, 4),
				Font = PetroXTypography.Create(10.5f),
				BackColor = Color.FromArgb(246, 250, 254)
			};
			tableLayoutPanel3.Controls.Add(lblPreview, 1, 0);
			tableLayoutPanel3.SetRowSpan(lblPreview, 2);
			FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
			{
				Dock = DockStyle.Fill,
				FlowDirection = FlowDirection.LeftToRight,
				WrapContents = false,
				Padding = new Padding(4, 1, 4, 1)
			};
			btnTransfer = new PetroXButton
			{
				Name = "btnTransfer",
				Text = "تنفيذ التفريغ",
				Primary = true,
				Width = 180,
				Height = 44,
				TabIndex = 3,
				Enabled = false
			};
			btnRefresh = new PetroXButton
			{
				Name = "btnRefresh",
				Text = "تحديث",
				Width = 175,
				Height = 44,
				TabIndex = 4,
				Enabled = false
			};
			btnTransfer.Click += delegate
			{
				if (!dataAcess.BranchPermissions.Check(this, "Add")) return;
				TransferAsync();
			};
			btnRefresh.Click += delegate
			{
				LoadDataAsync();
			};
			btnClose = new PetroXButton
			{
				Name = "btnClose",
				Text = "إغلاق",
				Width = 110,
				Height = 44,
				TabIndex = 5,
				CausesValidation = false
			};
			btnClose.Click += delegate
			{
				Close();
			};
			flowLayoutPanel.Controls.AddRange(new Control[] { btnTransfer, btnEdit, btnDelete, btnRefresh, btnClose });
			tableLayoutPanel.Controls.Add(flowLayoutPanel, 0, 4);
			base.AcceptButton = btnTransfer;
			base.CancelButton = btnClose;
			lblStatus = new Label
			{
				Name = "lblStatus",
				Text = "جاري تحميل الخزانات…",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Margin = new Padding(8, 0, 8, 0),
				Font = PetroXTypography.Create(10.5f),
				ForeColor = Color.FromArgb(68, 104, 142)
			};
			tableLayoutPanel.Controls.Add(lblStatus, 0, 5);
			errors = new ErrorProvider
			{
				ContainerControl = this,
				BlinkStyle = ErrorBlinkStyle.NeverBlink,
				RightToLeft = true
			};
			cmbSourceTank.SelectedIndexChanged += SelectionChanged;
			cmbTargetTank.SelectedIndexChanged += SelectionChanged;
			numQuantity.ValueChanged += SelectionChanged;
			UpdateSelectionSummary();
			records.Name = "gridTransfers";
			records.ReadOnly = true;
			records.AllowUserToAddRows = records.AllowUserToDeleteRows = records.MultiSelect = false;
			records.RowHeadersVisible = records.AutoGenerateColumns = false;
			records.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			records.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			foreach (var col in new[] { ("movementDate","التاريخ"), ("sourceName","الخزان المصدر"), ("targetName","الخزان الهدف"), ("materialName","المادة"), ("quantityLiters","الكمية باللتر") })
				records.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName=col.Item1, HeaderText=col.Item2 });
			records.SelectionChanged += delegate {
				if (busy || binding || records.SelectedRows.Count == 0) return;
				var view = records.SelectedRows[0].DataBoundItem as DataRowView;
				if (view == null) return;
				selected = view.Row;
				cmbSourceTank.SelectedValue = selected["sourceTankId"];
				cmbTargetTank.SelectedValue = selected["targetTankId"];
				numQuantity.Value = (decimal)selected["quantityLiters"];
				SetBusy(false);
				UpdateSelectionSummary();
			};
			btnEdit.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "Edit")) return; ChangeSelected(false); };
			btnDelete.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "Delete")) return; ChangeSelected(true); };
			PetroXMenuLayout.Install(this, tableLayoutPanel, records, 920);
			dataAcess.Presentation.BranchRecordScreen.Configure(this, () => LoadDataAsync(), records);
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

		private static ComboBox CreateTankChoice(string name, string accessibleName, int tabIndex)
		{
			return new ComboBox
			{
				Name = name,
				AccessibleName = accessibleName,
				Dock = DockStyle.Fill,
				DropDownStyle = ComboBoxStyle.DropDownList,
				Font = PetroXTypography.Create(12f),
				Margin = new Padding(8, 3, 8, 8),
				TabIndex = tabIndex,
				Enabled = false,
				IntegralHeight = false,
				MaxDropDownItems = 12,
				DropDownHeight = 300,
				BindingContext = new BindingContext()
			};
		}

		private static Label CreateDetails(string name)
		{
			return new Label
			{
				Name = name,
				Dock = DockStyle.Fill,
				BackColor = Color.White,
				TextAlign = ContentAlignment.MiddleLeft,
				Padding = new Padding(12, 6, 12, 6),
				Margin = new Padding(8, 0, 8, 10),
				Font = PetroXTypography.Create(10.5f)
			};
		}

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);
			LoadDataAsync(loadRecords: false);
		}

		private void SetBusy(bool value)
		{
			busy = value;
			ComboBox comboBox = cmbSourceTank;
			ComboBox comboBox2 = cmbTargetTank;
			bool flag = (numQuantity.Enabled = ready && !value);
			bool enabled = (comboBox2.Enabled = flag);
			comboBox.Enabled = enabled;
			btnTransfer.Enabled = ready && !value && selected == null;
			btnEdit.Enabled = btnDelete.Enabled = ready && !value && selected != null;
			records.Enabled = !value;
			btnRefresh.Enabled = !value;
			btnClose.Enabled = !value;
			base.UseWaitCursor = value;
		}

		private bool IsCurrent(int version)
		{
			if (!base.IsDisposed && !base.Disposing)
			{
				return version == operationVersion;
			}
			return false;
		}

		private static long SelectedId(ComboBox combo)
		{
			if (combo.SelectedValue == null || !long.TryParse(Convert.ToString(combo.SelectedValue, CultureInfo.InvariantCulture), out var result))
			{
				return 0L;
			}
			return result;
		}

		private static DataRow SelectedTank(ComboBox combo)
		{
			if (!(combo.SelectedItem is DataRowView dataRowView) || SelectedId(combo) <= 0)
			{
				return null;
			}
			return dataRowView.Row;
		}

		private void BindTanks(DataTable data, long sourceId, long targetId)
		{
			DataTable dataTable = data.Copy();
			DataTable dataTable2 = data.Copy();
			DataTable[] array = new DataTable[2] { dataTable, dataTable2 };
			foreach (DataTable obj in array)
			{
				DataRow dataRow = obj.NewRow();
				dataRow["id"] = 0L;
				dataRow["tankName"] = "اختر الخزان";
				obj.Rows.InsertAt(dataRow, 0);
			}
			binding = true;
			try
			{
				DataTable dataTable3 = tanks;
				DataTable dataTable4 = sourceChoices;
				DataTable dataTable5 = targetChoices;
				tanks = data;
				sourceChoices = dataTable;
				targetChoices = dataTable2;
				ComboBox comboBox = cmbSourceTank;
				string displayMember = (cmbTargetTank.DisplayMember = "tankName");
				comboBox.DisplayMember = displayMember;
				ComboBox comboBox2 = cmbSourceTank;
				displayMember = (cmbTargetTank.ValueMember = "id");
				comboBox2.ValueMember = displayMember;
				cmbSourceTank.DataSource = sourceChoices;
				cmbTargetTank.DataSource = targetChoices;
				cmbSourceTank.SelectedValue = sourceId;
				cmbTargetTank.SelectedValue = targetId;
				if (cmbSourceTank.SelectedIndex < 0)
				{
					cmbSourceTank.SelectedValue = 0L;
				}
				if (cmbTargetTank.SelectedIndex < 0)
				{
					cmbTargetTank.SelectedValue = 0L;
				}
				ready = tanks.Rows.Count >= 2;
				dataTable3?.Dispose();
				dataTable4?.Dispose();
				dataTable5?.Dispose();
			}
			finally
			{
				binding = false;
			}
			errors.Clear();
			UpdateSelectionSummary();
		}

		private async Task BindRecords(int version)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
			var data = await Task.Run(() => TankRepository.LoadTransfers());
			if (!IsCurrent(version)) { data.Dispose(); return; }
			var previous = records.DataSource as DataTable;
			selected = null;
			records.DataSource = data;
			records.ClearSelection();
			records.CurrentCell = null;
			numQuantity.Value = 0m;
			previous?.Dispose();
		}

		private async void ChangeSelected(bool remove)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
			if (busy || selected == null) return;
			long source = SelectedId(cmbSourceTank), target = SelectedId(cmbTargetTank);
			decimal quantity = numQuantity.Value;
			if (!remove && (source<=0 || target<=0 || source==target || quantity<=0)) {
				ShowStatus("اختر خزانين مختلفين وكمية موجبة.",true); return;
			}
			if (!remove && !dataAcess.TransactionDate.Confirm(this, Convert.ToDateTime(selected["movementDate"]))) return;
			if (MessageBox.Show(this,remove ? "حذف التفريغ وإعادة الكمية؟" : "حفظ تعديل التفريغ؟",Text,MessageBoxButtons.YesNo) != DialogResult.Yes) return;
			var record = selected;
			int version = ++operationVersion;
			SetBusy(true);
			try {
				bool changed = await TankCapacityCheck.SaveAsync(this, approval => Task.Run(() =>
				{
					TankRepository.ChangeTransfer(record, source, target, quantity, remove, approval);
					return true;
				}));
				if (!changed)
				{
					if (IsCurrent(version)) { SetBusy(false); ShowStatus("تم إلغاء العملية.", false); }
					return;
				}
				if (!IsCurrent(version)) return;
				selected = null;
				SetBusy(false);
				LoadDataAsync();
			}
			catch (Exception ex) { if (IsCurrent(version)) { ShowStatus(ex.Message,true); SetBusy(false); } }
		}

		private async void LoadDataAsync(bool loadRecords = true)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			if (busy)
			{
				return;
			}
			long sourceId = SelectedId(cmbSourceTank);
			long targetId = SelectedId(cmbTargetTank);
			int version = ++operationVersion;
			SetBusy(value: true);
			ShowStatus("جاري تحديث أرصدة الخزانات…", error: false);
			try
			{
				DataTable dataTable = await Task.Run(() => TankRepository.LoadTanks());
				if (!IsCurrent(version))
				{
					dataTable.Dispose();
					return;
				}
				BindTanks(dataTable, sourceId, targetId);
				if (loadRecords) await BindRecords(version);
				if (!IsCurrent(version)) return;
				ShowStatus(ready ? "اختر المصدر والهدف وأدخل كمية التفريغ." : "يلزم وجود خزانين على الأقل. أضف الخزانات من تهئية الخزانات ثم اضغط تحديث الأرصدة.", !ready);
			}
			catch (Exception ex)
			{
				if (IsCurrent(version))
				{
					ready = false;
					ShowStatus("تعذر تحديث الأرصدة: " + ex.Message, error: true);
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

		private void SelectionChanged(object sender, EventArgs e)
		{
			if (!binding && !busy)
			{
				errors.Clear();
				UpdateSelectionSummary();
			}
		}

		private static string Liters(decimal value)
		{
			return dataAcess.DisplayNumbers.Format(value);
		}

		private static decimal Value(DataRow row, string name)
		{
			return Convert.ToDecimal(row[name], CultureInfo.InvariantCulture);
		}

		private void UpdateSelectionSummary()
		{
			DataRow dataRow = SelectedTank(cmbSourceTank);
			DataRow dataRow2 = SelectedTank(cmbTargetTank);
			lblSourceDetails.Text = ((dataRow == null) ? "اختر الخزان الذي سيتم التفريغ منه." : string.Concat("المادة: ", dataRow["materialName"], "   •   المتوفر: ", Liters(Value(dataRow, "availableLiters")), " لتر   •   السعة: ", Liters(Value(dataRow, "capacityLiters")), " لتر"));
			lblTargetDetails.Text = ((dataRow2 == null) ? "اختر الخزان الذي سيستقبل الكمية." : string.Concat("المادة: ", dataRow2["materialName"], "   •   المتوفر: ", Liters(Value(dataRow2, "availableLiters")), " لتر   •   السعة: ", Liters(Value(dataRow2, "capacityLiters")), " لتر   •   المتبقي: ", Liters(Math.Max(0m, Value(dataRow2, "capacityLiters") - Value(dataRow2, "availableLiters"))), " لتر"));
			bool flag = false;
			string text;
			if (dataRow == null || dataRow2 == null)
			{
				text = "اختر الخزانين لعرض الحد المتاح للتفريغ.";
			}
			else if (SelectedId(cmbSourceTank) == SelectedId(cmbTargetTank))
			{
				text = "يجب اختيار خزان هدف مختلف عن المصدر.";
				flag = true;
			}
			else if (!dataRow["materialID"].Equals(dataRow2["materialID"]))
			{
				text = "لا يمكن التفريغ بين خزانين بمواد مختلفة.";
				flag = true;
			}
			else
			{
				decimal num = Value(dataRow, "availableLiters");
				decimal targetBalance=Value(dataRow2,"availableLiters");
				if (selected != null) {
					long oldSource=(long)selected["sourceTankId"], oldTarget=(long)selected["targetTankId"];
					decimal oldQuantity=(decimal)selected["quantityLiters"];
					long source=SelectedId(cmbSourceTank), target=SelectedId(cmbTargetTank);
					num += source==oldSource ? oldQuantity : source==oldTarget ? -oldQuantity : 0;
					targetBalance += target==oldSource ? oldQuantity : target==oldTarget ? -oldQuantity : 0;
				}
				text = "المتاح في المصدر: " + Liters(num) + " لتر";
				if (numQuantity.Value > num)
				{
					text += "\nالكمية المدخلة تتجاوز رصيد المصدر.";
					flag = true;
				}
				else if (numQuantity.Value > 0m)
				{
					if (targetBalance + numQuantity.Value > Value(dataRow2, "capacityLiters"))
					{
						text += "   •   سيتجاوز رصيد الهدف سعة الخزان.";
						flag = true;
					}
					text = text + "   •   بعد التفريغ — المصدر: " + Liters(num - numQuantity.Value) + " لتر، الهدف: " + Liters(targetBalance + numQuantity.Value) + " لتر";
				}
			}
			lblPreview.Text = text;
			lblPreview.ForeColor = (flag ? Color.FromArgb(174, 51, 51) : PetroXBrand.Navy);
		}

		private bool TryReadInput(out long sourceId, out long targetId, out decimal quantity)
		{
			errors.Clear();
			ValidateChildren();
			sourceId = SelectedId(cmbSourceTank);
			targetId = SelectedId(cmbTargetTank);
			quantity = numQuantity.Value;
			if (sourceId <= 0)
			{
				return InputError(cmbSourceTank, "اختر الخزان المصدر.");
			}
			if (targetId <= 0)
			{
				return InputError(cmbTargetTank, "اختر الخزان الهدف.");
			}
			if (sourceId == targetId)
			{
				return InputError(cmbTargetTank, "الخزان الهدف يجب أن يختلف عن المصدر.");
			}
			DataRow dataRow = SelectedTank(cmbSourceTank);
			DataRow dataRow2 = SelectedTank(cmbTargetTank);
			if (dataRow == null || dataRow2 == null)
			{
				return InputError(cmbSourceTank, "حد\u0651ث الأرصدة ثم اختر الخزانين.");
			}
			if (!dataRow["materialID"].Equals(dataRow2["materialID"]))
			{
				return InputError(cmbTargetTank, "لا يمكن التفريغ بين خزانين بمواد مختلفة.");
			}
			if (quantity <= 0m)
			{
				return InputError(numQuantity, "أدخل كمية تفريغ أكبر من صفر.");
			}
			if (quantity > Value(dataRow, "availableLiters"))
			{
				return InputError(numQuantity, "كمية التفريغ أكبر من الكمية المتوفرة في الخزان المصدر.");
			}
			return true;
		}

		private bool InputError(Control control, string message)
		{
			errors.SetError(control, message);
			dataAcess.Presentation.NativeInputState.Focus(control);
			ShowStatus(message, error: true);
			return false;
		}

		private async void TransferAsync()
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
			if (busy || !ready || !TryReadInput(out var sourceId, out var targetId, out var quantity))
			{
				return;
			}
			int version = ++operationVersion;
			bool transferred = false;
			SetBusy(value: true);
			ShowStatus("جاري تنفيذ التفريغ…", error: false);
			try
			{
				transferred = await TankCapacityCheck.SaveAsync(this, approval => Task.Run(() =>
				{
					TankRepository.Transfer(sourceId, targetId, quantity, approval);
					return true;
				}));
				if (!transferred)
				{
					if (IsCurrent(version)) ShowStatus("تم إلغاء التفريغ.", error: false);
					return;
				}
				if (!IsCurrent(version))
				{
					return;
				}
				numQuantity.Value = 0m;
				ready = false;
				DataTable dataTable = await Task.Run(() => TankRepository.LoadTanks());
				if (!IsCurrent(version))
				{
					dataTable.Dispose();
					return;
				}
				BindTanks(dataTable, sourceId, targetId);
				await BindRecords(version);
				ShowStatus("تم تفريغ " + Liters(quantity) + " لتر بنجاح وتحديث رصيد الخزانين.", error: false);
			}
			catch (Exception ex)
			{
				if (!IsCurrent(version))
				{
					return;
				}
				string message = (transferred ? ("تم التفريغ، وتعذر تحديث الأرصدة. اضغط تحديث الأرصدة: " + ex.Message) : ("لم يتم التفريغ: " + ex.Message));
				if (!transferred)
				{
					try
					{
						DataTable dataTable2 = await Task.Run(() => TankRepository.LoadTanks());
						if (!IsCurrent(version))
						{
							dataTable2.Dispose();
							return;
						}
						BindTanks(dataTable2, sourceId, targetId);
					}
					catch
					{
						if (IsCurrent(version))
						{
							ready = false;
						}
					}
				}
				if (IsCurrent(version))
				{
					ShowStatus(message, error: true);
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
				if (tanks != null)
				{
					tanks.Dispose();
				}
				if (sourceChoices != null)
				{
					sourceChoices.Dispose();
				}
				if (targetChoices != null)
				{
					targetChoices.Dispose();
				}
			}
			base.Dispose(disposing);
		}
	}
}
