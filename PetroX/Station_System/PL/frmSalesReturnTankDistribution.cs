using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Station_System.PL
{
    /// <summary>Edits an allocation plan only; the caller commits it with the invoice.</summary>
    public sealed class frmSalesReturnTankDistribution : dataAcess.BaseForm
    {
        private const int QuantityDecimalPlaces = 9;
        private sealed class MaterialRow
        {
            public long Id;
            public string Name;
            public decimal Quantity;
        }

        private readonly List<MaterialRow> materials;
        private readonly Dictionary<long, SalesReturnTankOption> tanks;
        private readonly Dictionary<long, decimal> quantities = new Dictionary<long, decimal>();
        private readonly List<Font> ownedFonts = new List<Font>();
        private readonly DataGridView gridMaterials;
        private readonly DataGridView gridTanks;
        private readonly Label lblTankHeading;
        private readonly Label lblStatus;
        private readonly PetroXButton btnSave;
        private readonly PetroXButton btnCancel;
        private TextBox editingQuantity;
        private long selectedMaterialId;
        private bool binding;
        private bool accepted;
        private bool canceling;
        private string validationError;
        private readonly string documentTitle;
        private readonly bool readOnly;

        public IReadOnlyList<SalesReturnTankAllocation> Allocations { get; private set; }

        public frmSalesReturnTankDistribution(
            IReadOnlyList<SalesReturnMaterialQuantity> materialQuantities,
            IReadOnlyList<SalesReturnTankOption> tankOptions,
            IReadOnlyList<SalesReturnTankAllocation> initialAllocations = null,
            string documentTitle = null, bool readOnly = false)
        {
            this.documentTitle = documentTitle;
            this.readOnly = readOnly;
            if (materialQuantities == null) throw new ArgumentNullException(nameof(materialQuantities));
            if (tankOptions == null) throw new ArgumentNullException(nameof(tankOptions));
            if (materialQuantities.Any(x => x == null || x.MaterialId <= 0 || x.Quantity < 0m))
                throw new ArgumentException("بيانات كميات المرتجع غير صحيحة.");
            materials = materialQuantities.Where(x => x.Quantity > 0m)
                .GroupBy(x => x.MaterialId).Select(g => new MaterialRow
                {
                    Id = g.Key,
                    Name = g.First().MaterialName ?? string.Empty,
                    Quantity = g.Sum(x => x.Quantity)
                }).ToList();
            if (materials.Count == 0) throw new ArgumentException("أدخل كمية مرتجع لمادة واحدة على الأقل.");
            if (materials.Any(x => decimal.Round(x.Quantity, QuantityDecimalPlaces) != x.Quantity))
                throw new ArgumentException("كميات المرتجع تقبل تسع خانات عشرية كحد أقصى.");
            if (tankOptions.Any(x => x == null || x.TankId <= 0 || x.MaterialId <= 0 || x.CapacityLiters <= 0m))
                throw new ArgumentException("بيانات الخزانات غير صحيحة؛ حدّثها ثم أعد المحاولة.");
            tanks = tankOptions.ToDictionary(x => x.TankId, x => new SalesReturnTankOption
            {
                TankId = x.TankId,
                MaterialId = x.MaterialId,
                TankName = x.TankName,
                CapacityLiters = x.CapacityLiters,
                AvailableLiters = x.AvailableLiters
            });
            Allocations = Array.Empty<SalesReturnTankAllocation>();
            if (initialAllocations != null)
            {
                if (initialAllocations.Any(x => x == null || x.Quantity < 0m))
                    throw new ArgumentException("التوزيع السابق غير صحيح؛ راجع الفاتورة.");
                // Always show the saved plan, including when the invoice quantity changed.
                var currentMaterials = new HashSet<long>(materials.Select(material => material.Id));
                foreach (SalesReturnTankAllocation allocation in initialAllocations)
                {
                    SalesReturnTankOption tank;
                    if (allocation.Quantity > 0m && tanks.TryGetValue(allocation.TankId, out tank)
                        && tank.MaterialId == allocation.MaterialId
                        && currentMaterials.Contains(allocation.MaterialId))
                        quantities[allocation.TankId] = GetQuantity(allocation.TankId) + allocation.Quantity;
                }
            }

            Name = "frmSalesReturnTankDistribution";
            Text = documentTitle == null ? "توزيع مرتجع المبيعات على الخزانات"
                : (readOnly ? "استعراض توزيع " : "توزيع ") + documentTitle + " على الخزانات";
            Icon = PetroXBrand.Icon;
            Font = NewFont(10.5f);
            ForeColor = PetroXBrand.Navy;
            BackColor = Color.FromArgb(241, 246, 252);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            ClientSize = new Size(720, 620);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            DoubleBuffered = true;
            AutoValidate = AutoValidate.EnableAllowFocusChange;

            var layout = new TableLayoutPanel
            {
                Name = "layoutDistribution",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 7,
                Padding = new Padding(12),
                BackColor = BackColor
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 37f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 63f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50f));
            Controls.Add(layout);
            layout.Controls.Add(new Label
            {
                Text = Text,
                Dock = DockStyle.Fill,
                Font = NewFont(17f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            }, 0, 0);
            layout.Controls.Add(new Label
            {
                Text = readOnly ? "توزيع الفاتورة المحفوظ؛ اختر مادة لاستعراض خزاناتها."
                    : "المادة ذات الخزان الواحد تُوزّع تلقائياً؛ اختر مادة لمراجعة توزيعها أو تعديله.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 1);

            gridMaterials = CreateGrid("gridReturnMaterials", true);
            gridMaterials.Columns.Add(TextColumn("materialName", "اسم المادة", 45f, true));
            gridMaterials.Columns.Add(QuantityColumn("returnQuantity", documentTitle == null ? "كمية المرتجع" : "الكمية الواردة", 27.5f, true));
            gridMaterials.Columns.Add(QuantityColumn("unallocatedQuantity", "الكمية غير المخزنة", 27.5f, true));
            gridMaterials.CurrentCellChanged += MaterialSelectionChanged;
            layout.Controls.Add(gridMaterials, 0, 2);
            lblTankHeading = new Label
            {
                Name = "lblSelectedMaterialTanks",
                Dock = DockStyle.Fill,
                Font = NewFont(11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            layout.Controls.Add(lblTankHeading, 0, 3);
            gridTanks = CreateGrid("gridReturnTanks", readOnly);
            gridTanks.Columns.Add(TextColumn("tankName", "اسم الخزان", 45f, true));
            gridTanks.Columns.Add(QuantityColumn("remainingCapacity", "السعة المتبقية", 27.5f, true));
            gridTanks.Columns.Add(QuantityColumn("allocatedQuantity", "الكمية", 27.5f, readOnly));
            gridTanks.CellValidating += ValidateQuantityCell;
            gridTanks.CellParsing += ParseQuantityCell;
            gridTanks.CellValueChanged += QuantityCellChanged;
            gridTanks.CellEndEdit += QuantityEditEnded;
            gridTanks.EditingControlShowing += QuantityEditorShowing;
            gridTanks.DataError += delegate(object sender, DataGridViewDataErrorEventArgs e)
            {
                e.ThrowException = false;
                e.Cancel = true;
                SetError("أدخل كمية صحيحة؛ لا يمكن إدخال نص أو قيمة غير رقمية.");
            };
            layout.Controls.Add(gridTanks, 0, 4);
            lblStatus = new Label
            {
                Name = "lblDistributionStatus",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = false,
                Padding = new Padding(2, 0, 2, 0)
            };
            layout.Controls.Add(lblStatus, 0, 5);
            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 3, 0, 0)
            };
            btnSave = new PetroXButton
            {
                Name = "btnSaveDistribution",
                AccessibleName = documentTitle == null ? "حفظ توزيع المرتجع" : "حفظ توزيع الفاتورة الواردة",
                Text = "حفظ",
                Visible = !readOnly,
                Primary = true,
                CausesValidation = false,
                Size = new Size(140, 42),
                TabIndex = 2
            };
            btnCancel = new PetroXButton
            {
                Name = "btnCancelDistribution",
                Text = "إغلاق",
                Size = new Size(110, 42),
                CausesValidation = false,
                TabIndex = 3
            };
            btnSave.Click += SaveDistribution;
            btnCancel.Click += delegate { CancelDistribution(); };
            buttons.Controls.Add(btnSave);
            buttons.Controls.Add(btnCancel);
            layout.Controls.Add(buttons, 0, 6);
            AcceptButton = readOnly ? btnCancel : btnSave;
            CancelButton = btnCancel;
            foreach (MaterialRow material in materials) AllocateSingleTank(material);
            PopulateMaterials();
        }

        private void AllocateSingleTank(MaterialRow material)
        {
            if (readOnly) return;
            var options = tanks.Values.Where(tank => tank.MaterialId == material.Id).ToList();
            if (options.Count == 1 && material.Quantity <= options[0].RemainingCapacity)
                quantities[options[0].TankId] = material.Quantity;
        }

        private string SingleTankCapacityError(MaterialRow material)
        {
            var options = tanks.Values.Where(tank => tank.MaterialId == material.Id).ToList();
            return options.Count == 1 && material.Quantity > options[0].RemainingCapacity
                ? "تعذر توزيع مادة «" + material.Name + "» تلقائياً: كمية المرتجع " + FormatQuantity(material.Quantity)
                    + " لتر تتجاوز السعة المتبقية في خزانها الوحيد «" + options[0].TankName + "» ("
                    + FormatQuantity(options[0].RemainingCapacity) + " لتر). لا يمكن الحفظ قبل تصحيح الكمية أو السعة."
                : null;
        }

        private Font NewFont(float size, FontStyle style = FontStyle.Regular)
        {
            Font font = PetroXTypography.Create(size, style);
            ownedFonts.Add(font);
            return font;
        }

        private DataGridView CreateGrid(string name, bool readOnly)
        {
            var grid = new DataGridView
            {
                Name = name,
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToOrderColumns = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                ReadOnly = readOnly,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 36,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                EnableHeadersVisualStyles = false,
                ScrollBars = ScrollBars.Both,
                EditMode = readOnly ? DataGridViewEditMode.EditProgrammatically : DataGridViewEditMode.EditOnEnter,
                RightToLeft = RightToLeft.Yes,
                Margin = new Padding(1, 2, 1, 2),
                TabIndex = readOnly ? 0 : 1
            };
            grid.RowTemplate.Height = 34;
            grid.DefaultCellStyle.Font = Font;
            grid.DefaultCellStyle.ForeColor = PetroXBrand.Navy;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(217, 234, 248);
            grid.DefaultCellStyle.SelectionForeColor = PetroXBrand.Navy;
            grid.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            grid.ColumnHeadersDefaultCellStyle.BackColor = PetroXBrand.Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = NewFont(10.5f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.GridColor = Color.FromArgb(216, 225, 235);
            return grid;
        }

        private static DataGridViewTextBoxColumn TextColumn(string name, string title, float weight, bool readOnly)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = title,
                FillWeight = weight,
                ReadOnly = readOnly,
                MinimumWidth = 100,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
        }

        private static DataGridViewTextBoxColumn QuantityColumn(string name, string title, float weight, bool readOnly)
        {
            DataGridViewTextBoxColumn column = TextColumn(name, title, weight, readOnly);
            column.ValueType = typeof(decimal);
            column.DefaultCellStyle.Format = "0.#########";
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column.DefaultCellStyle.NullValue = "0";
            return column;
        }

        private void PopulateMaterials()
        {
            binding = true;
            try
            {
                gridMaterials.Rows.Clear();
                foreach (MaterialRow material in materials)
                {
                    int index = gridMaterials.Rows.Add(material.Name, material.Quantity, RemainingFor(material.Id));
                    gridMaterials.Rows[index].Tag = material;
                }
                gridMaterials.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(gridMaterials.Rows[0].Cells[0]);
                selectedMaterialId = materials[0].Id;
            }
            finally { binding = false; }
            PopulateTanks();
            UpdateRemaining();
        }

        private void MaterialSelectionChanged(object sender, EventArgs e)
        {
            if (binding || canceling || gridMaterials.CurrentRow == null) return;
            MaterialRow material = gridMaterials.CurrentRow.Tag as MaterialRow;
            if (material == null || material.Id == selectedMaterialId) return;
            if (gridTanks != null && (!gridTanks.EndEdit()
                || gridTanks.Rows.Cast<DataGridViewRow>().Any(row => !string.IsNullOrEmpty(row.ErrorText))))
            {
                BeginInvoke(new Action(delegate
                {
                    if (IsDisposed || canceling) return;
                    binding = true;
                    try
                    {
                    foreach (DataGridViewRow row in gridMaterials.Rows)
                        if (((MaterialRow)row.Tag).Id == selectedMaterialId)
                        {
                            gridMaterials.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(row.Cells[0]);
                            break;
                        }
                    }
                    finally { binding = false; }
                }));
                return;
            }
            selectedMaterialId = material.Id;
            PopulateTanks();
            UpdateRemaining();
        }

        private void PopulateTanks()
        {
            DetachQuantityEditor();
            binding = true;
            try
            {
                gridTanks.Rows.Clear();
                MaterialRow material = materials.First(x => x.Id == selectedMaterialId);
                AllocateSingleTank(material);
                lblTankHeading.Text = "الخزانات الخاصة بمادة: " + material.Name;
                foreach (SalesReturnTankOption tank in tanks.Values.Where(x => x.MaterialId == selectedMaterialId)
                    .OrderBy(x => x.TankName).ThenBy(x => x.TankId))
                {
                    int index = gridTanks.Rows.Add(tank.TankName, tank.RemainingCapacity, GetQuantity(tank.TankId));
                    gridTanks.Rows[index].Tag = tank;
                    gridTanks.Rows[index].Cells["allocatedQuantity"].Style.BackColor = Color.FromArgb(246, 250, 254);
                }
                if (gridTanks.Rows.Count > 0) gridTanks.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(gridTanks.Rows[0].Cells["allocatedQuantity"]);
            }
            finally { binding = false; }
            validationError = null;
        }

        private decimal GetQuantity(long tankId)
        {
            decimal quantity;
            return quantities.TryGetValue(tankId, out quantity) ? quantity : 0m;
        }

        private decimal RemainingFor(long materialId, long previewTankId = 0, decimal previewQuantity = 0m)
        {
            MaterialRow material = materials.First(x => x.Id == materialId);
            decimal allocated = 0m;
            foreach (SalesReturnTankOption tank in tanks.Values.Where(x => x.MaterialId == materialId))
                allocated += tank.TankId == previewTankId ? previewQuantity : GetQuantity(tank.TankId);
            return material.Quantity - allocated;
        }

        private void UpdateRemaining(long previewTankId = 0, decimal previewQuantity = 0m)
        {
            foreach (DataGridViewRow row in gridMaterials.Rows)
            {
                MaterialRow material = (MaterialRow)row.Tag;
                decimal remaining = RemainingFor(material.Id, previewTankId, previewQuantity);
                DataGridViewCell cell = row.Cells["unallocatedQuantity"];
                cell.Value = remaining;
                cell.Style.ForeColor = remaining == 0m ? Color.FromArgb(24, 124, 91) : Color.FromArgb(164, 74, 22);
                cell.Style.SelectionForeColor = cell.Style.ForeColor;
            }
            if (readOnly)
            {
                lblStatus.ForeColor = PetroXBrand.Navy;
                lblStatus.Text = "هذا توزيع الفاتورة المحفوظ. يمكن تغييره من زر تعديل الفاتورة.";
                return;
            }
            if (!string.IsNullOrEmpty(validationError)) return;
            MaterialRow selected = materials.First(x => x.Id == selectedMaterialId);
            if (!tanks.Values.Any(x => x.MaterialId == selectedMaterialId))
                SetError("لا توجد خزانات مهيأة لمادة " + selected.Name + ". أغلق الشاشة وأضف خزاناً مناسباً ثم أعد الحفظ.");
            else if (SingleTankCapacityError(selected) != null)
                SetError(SingleTankCapacityError(selected));
            else
            {
                decimal remaining = RemainingFor(selectedMaterialId, previewTankId, previewQuantity);
                lblStatus.ForeColor = remaining == 0m ? Color.FromArgb(24, 124, 91) : PetroXBrand.Navy;
                lblStatus.Text = materials.All(m => RemainingFor(m.Id, previewTankId, previewQuantity) == 0m)
                    ? "اكتمل توزيع جميع المواد. اضغط حفظ للمتابعة."
                    : remaining == 0m
                    ? "اكتمل توزيع مادة " + selected.Name + ". يجب إكمال بقية المواد قبل الحفظ."
                    : remaining < 0m
                    ? "التوزيع السابق لمادة " + selected.Name + " يزيد عن كمية المرتجع بمقدار " + FormatQuantity(-remaining) + " لتر. قلّل كميات الخزانات قبل الحفظ."
                    : "الكمية غير المخزنة لمادة " + selected.Name + ": " + FormatQuantity(remaining) + " لتر.";
                lblStatus.Text = AdaptMessage(lblStatus.Text);
            }
        }

        private bool ValidateQuantity(SalesReturnTankOption tank, string text, out decimal quantity, out string error)
        {
            quantity = 0m;
            error = null;
            if (!TryParseQuantity(text, out quantity))
                error = "أدخل كمية رقمية صحيحة بدون رموز أو صيغة علمية.";
            else if (quantity < 0m)
                error = "لا يمكن إدخال كمية سالبة.";
            else if (decimal.Round(quantity, QuantityDecimalPlaces) != quantity)
                error = "الكمية تقبل تسع خانات عشرية كحد أقصى.";
            else if (quantity > tank.RemainingCapacity)
                error = "الكمية أكبر من السعة المتبقية في خزان " + tank.TankName + " (" + FormatQuantity(tank.RemainingCapacity) + " لتر).";
            else if (RemainingFor(tank.MaterialId, tank.TankId, quantity) < 0m
                && !(RemainingFor(tank.MaterialId) < 0m && quantity <= GetQuantity(tank.TankId)))
                error = "الكمية الموزعة تتجاوز كمية مرتجع المادة. قلّل كمية هذا الخزان أو بقية خزانات المادة.";
            error = AdaptMessage(error);
            return error == null;
        }

        private static bool TryParseQuantity(string text, out decimal quantity)
        {
            quantity = 0m;
            if (string.IsNullOrWhiteSpace(text)) return true;
            var normalized = new StringBuilder(text.Length);
            foreach (char character in text.Trim())
            {
                if (character >= '\u0660' && character <= '\u0669') normalized.Append((char)('0' + character - '\u0660'));
                else if (character >= '\u06f0' && character <= '\u06f9') normalized.Append((char)('0' + character - '\u06f0'));
                else if (character == '\u066b') normalized.Append('.');
                else if (character == '\u066c') normalized.Append(',');
                else normalized.Append(character);
            }
            string value = normalized.ToString();
            const NumberStyles styles = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint
                | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;
            return decimal.TryParse(value, styles, CultureInfo.CurrentCulture, out quantity)
                || decimal.TryParse(value, styles, CultureInfo.InvariantCulture, out quantity);
        }

        private static string FormatQuantity(decimal quantity)
        {
            return dataAcess.DisplayNumbers.Format(quantity);
        }

        private void ValidateQuantityCell(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (binding || canceling || e.RowIndex < 0 || e.ColumnIndex != gridTanks.Columns["allocatedQuantity"].Index) return;
            SalesReturnTankOption tank = gridTanks.Rows[e.RowIndex].Tag as SalesReturnTankOption;
            if (tank == null) return;
            decimal quantity;
            string error;
            if (!ValidateQuantity(tank, Convert.ToString(e.FormattedValue, CultureInfo.CurrentCulture), out quantity, out error))
            {
                e.Cancel = true;
                gridTanks.Rows[e.RowIndex].ErrorText = error;
                SetError(error);
            }
            else
            {
                gridTanks.Rows[e.RowIndex].ErrorText = string.Empty;
                validationError = null;
            }
        }

        private void ParseQuantityCell(object sender, DataGridViewCellParsingEventArgs e)
        {
            if (binding || canceling || e.RowIndex < 0 || e.ColumnIndex != gridTanks.Columns["allocatedQuantity"].Index) return;
            SalesReturnTankOption tank = gridTanks.Rows[e.RowIndex].Tag as SalesReturnTankOption;
            if (tank == null) return;
            decimal quantity;
            string error;
            if (ValidateQuantity(tank, Convert.ToString(e.Value, CultureInfo.CurrentCulture), out quantity, out error))
            {
                e.Value = quantity;
                e.ParsingApplied = true;
                gridTanks.Rows[e.RowIndex].ErrorText = string.Empty;
                validationError = null;
            }
            else
            {
                e.Value = GetQuantity(tank.TankId);
                e.ParsingApplied = true;
                gridTanks.Rows[e.RowIndex].ErrorText = error;
                SetError(error);
            }
        }

        private void QuantityCellChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (binding || e.RowIndex < 0 || e.ColumnIndex != gridTanks.Columns["allocatedQuantity"].Index) return;
            SalesReturnTankOption tank = gridTanks.Rows[e.RowIndex].Tag as SalesReturnTankOption;
            if (tank == null) return;
            decimal quantity;
            string error;
            if (ValidateQuantity(tank, Convert.ToString(gridTanks.Rows[e.RowIndex].Cells[e.ColumnIndex].Value,
                CultureInfo.CurrentCulture), out quantity, out error))
            {
                quantities[tank.TankId] = quantity;
                gridTanks.Rows[e.RowIndex].ErrorText = string.Empty;
                validationError = null;
                UpdateRemaining();
            }
            else
            {
                binding = true;
                try { gridTanks.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = GetQuantity(tank.TankId); }
                finally { binding = false; }
                gridTanks.Rows[e.RowIndex].ErrorText = error;
                SetError(error);
                UpdateRemaining();
            }
        }

        private void QuantityEditEnded(object sender, DataGridViewCellEventArgs e)
        {
            DetachQuantityEditor();
            if (!canceling) UpdateRemaining();
        }

        private void QuantityEditorShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            DetachQuantityEditor();
            if (gridTanks.CurrentCell == null || gridTanks.CurrentCell.OwningColumn.Name != "allocatedQuantity") return;
            editingQuantity = e.Control as TextBox;
            if (editingQuantity != null)
            {
                editingQuantity.TextChanged += QuantityTextChanged;
                QuantityTextChanged(editingQuantity, EventArgs.Empty);
            }
        }

        private void QuantityTextChanged(object sender, EventArgs e)
        {
            if (binding || canceling || editingQuantity == null || gridTanks.CurrentRow == null) return;
            SalesReturnTankOption tank = gridTanks.CurrentRow.Tag as SalesReturnTankOption;
            if (tank == null) return;
            decimal quantity;
            string error;
            if (ValidateQuantity(tank, editingQuantity.Text, out quantity, out error))
            {
                validationError = null;
                gridTanks.CurrentRow.ErrorText = string.Empty;
                UpdateRemaining(tank.TankId, quantity);
            }
            else
            {
                SetError(error);
                gridTanks.CurrentRow.ErrorText = error;
                UpdateRemaining();
            }
        }

        private void DetachQuantityEditor()
        {
            if (editingQuantity != null) editingQuantity.TextChanged -= QuantityTextChanged;
            editingQuantity = null;
        }

        private void SetError(string error)
        {
            error = AdaptMessage(error);
            validationError = error;
            if (lblStatus != null)
            {
                lblStatus.ForeColor = Color.FromArgb(174, 45, 45);
                lblStatus.Text = error;
            }
        }

        private void SaveDistribution(object sender, EventArgs e)
        {
            if (canceling || readOnly) return;
            if (!gridTanks.EndEdit())
            {
                ShowValidationError(validationError ?? "صحّح كمية الخزان أولاً.");
                return;
            }
            DataGridViewRow invalidRow = gridTanks.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(row => !string.IsNullOrEmpty(row.ErrorText));
            if (invalidRow != null)
            {
                ShowValidationError(validationError ?? invalidRow.ErrorText);
                return;
            }
            foreach (DataGridViewRow row in gridTanks.Rows)
            {
                SalesReturnTankOption visibleTank = (SalesReturnTankOption)row.Tag;
                decimal visibleQuantity;
                string visibleError;
                if (!ValidateQuantity(visibleTank,
                    Convert.ToString(row.Cells["allocatedQuantity"].Value, CultureInfo.CurrentCulture),
                    out visibleQuantity, out visibleError))
                {
                    row.ErrorText = visibleError;
                    ShowValidationError(visibleError);
                    return;
                }
                quantities[visibleTank.TankId] = visibleQuantity;
            }
            foreach (MaterialRow material in materials)
            {
                decimal remaining = RemainingFor(material.Id);
                if (remaining != 0m)
                {
                    SelectMaterial(material.Id);
                    ShowValidationError(SingleTankCapacityError(material) ?? (remaining > 0m
                        ? "لم يكتمل توزيع مادة " + material.Name + ". الكمية غير المخزنة: " + FormatQuantity(remaining) + " لتر."
                        : "توزيع مادة " + material.Name + " يتجاوز كمية المرتجع. قلّل الكميات قبل الحفظ."));
                    return;
                }
            }
            var result = new List<SalesReturnTankAllocation>();
            foreach (SalesReturnTankOption tank in tanks.Values)
            {
                decimal quantity = GetQuantity(tank.TankId);
                if (quantity <= 0m) continue;
                decimal parsed;
                string error;
                if (!ValidateQuantity(tank, quantity.ToString(CultureInfo.CurrentCulture), out parsed, out error))
                {
                    SelectMaterial(tank.MaterialId);
                    ShowValidationError(error);
                    return;
                }
                result.Add(new SalesReturnTankAllocation { TankId = tank.TankId, MaterialId = tank.MaterialId, Quantity = quantity });
            }
            try
            {
                var required = materials.Select(x => new SalesReturnMaterialQuantity
                { MaterialId = x.Id, MaterialName = x.Name, Quantity = x.Quantity }).ToList();
                if (documentTitle == null) SalesReturnTankPosting.ValidateDistribution(required, result);
                else IncomingTankPosting.ValidateDistribution(required, result);
            }
            catch (ArgumentException ex) { ShowValidationError(ex.Message); return; }
            catch (InvalidOperationException ex) { ShowValidationError(ex.Message); return; }
            Allocations = result.AsReadOnly();
            accepted = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void SelectMaterial(long materialId)
        {
            foreach (DataGridViewRow row in gridMaterials.Rows)
                if (((MaterialRow)row.Tag).Id == materialId)
                {
                    gridMaterials.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(row.Cells[0]);
                    return;
                }
        }

        private void ShowValidationError(string error)
        {
            error = AdaptMessage(error);
            SetError(error);
            MessageBox.Show(this, error, documentTitle == null ? "توزيع مرتجع المبيعات" : Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            dataAcess.Presentation.NativeInputState.Focus(gridTanks);
        }

        private string AdaptMessage(string message)
        {
            return message == null || documentTitle == null ? message
                : message.Replace("كمية المرتجع", "الكمية الواردة").Replace("كمية مرتجع المادة", "الكمية الواردة للمادة")
                    .Replace("المرتجع", "الفاتورة الواردة");
        }

        private void CancelDistribution()
        {
            canceling = true;
            gridTanks.CancelEdit();
            Allocations = Array.Empty<SalesReturnTankAllocation>();
            DialogResult = DialogResult.Cancel;
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!accepted)
            {
                canceling = true;
                gridTanks.CancelEdit();
                Allocations = Array.Empty<SalesReturnTankAllocation>();
                DialogResult = DialogResult.Cancel;
            }
            base.OnFormClosing(e);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Rectangle workingArea = Screen.FromControl(Owner ?? this).WorkingArea;
            Size = new Size(Math.Min(Width, Math.Max(1, workingArea.Width - 24)),
                Math.Min(Height, Math.Max(1, workingArea.Height - 24)));
            if (Owner != null) CenterToParent();
            else CenterToScreen();
            Location = new Point(Math.Max(workingArea.Left, Math.Min(Left, workingArea.Right - Width)),
                Math.Max(workingArea.Top, Math.Min(Top, workingArea.Bottom - Height)));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) DetachQuantityEditor();
            base.Dispose(disposing);
            if (disposing)
            {
                foreach (Font font in ownedFonts) font.Dispose();
                ownedFonts.Clear();
            }
        }
    }
}
