using System;
using System.Linq;
using System.Windows.Forms;

namespace Station_System
{
    internal sealed partial class RecordFormLayout
    {
        internal static void AddEntryField(Control owner, Control editor, Label caption, params Control[] companionEditors)
        {
            caption.RightToLeft = RightToLeft.Yes;
            var inputs = new[] { editor }.Concat(companionEditors);
            PetroXLabeledField field;
            if (editor is DateTimePicker date)
            {
                date.RightToLeft = RightToLeft.No;
                date.RightToLeftLayout = false;
                field = new PetroXDateField(caption, inputs);
            }
            else if (editor is ComboBox) field = new PetroXComboField(caption, inputs);
            else if (editor is NumericUpDown) field = new PetroXNumericField(caption, inputs);
            else field = new PetroXTextField(caption, inputs);
            field.Name = "field_" + editor.Name;
            owner.Controls.Add(field);
        }

        internal static void AddEntryPeriod(Control owner, ComboBox selector, DateTimePicker date)
        {
            var caption = new Label { Name = "periodCaption_" + selector.Name, Visible = false };
            var period = new PetroXPeriodField(caption, new Control[] { selector, date }, false)
            {
                Name = "period_" + selector.Name,
                SizeToWidestMode = true
            };
            owner.Controls.Add(period);
        }
    }

    internal sealed partial class RecordFieldBoard
    {
        private Slot[] stationEntryRight, stationEntryLeft;
        private Slot stationEntryStatus;
        private int stationEntryPreferredWidth;
        private int StationColumnGap => S(5);

        private void InitializeStationEntry()
        {
            var slots = lines.SelectMany(row => row).ToDictionary(
                slot => (slot.Item.Control as PetroXLabeledField)?.InputControl.Name ?? slot.Item.Control.Name);
            Slot[] Fields(params string[] names) => names.Select(name => slots[name]).ToArray();
            if (page.Owner is PL.frmChangePrices)
            {
                stationEntryPreferredWidth = 870;
                stationEntryRight = Fields("cmbMored", "txtQuantity", "txtNewPrice", "txtDeffAmount", "txtDeptAmount", "txtPaidAmount", "txtNote");
                stationEntryLeft = Fields("cmbMaterial", "txtCurrentPrice", "txtDeffPrice", "cmbCurrencies", "cmbAccount", "cmbPaidAccount", "dtp", "cmbShow");
                commands = Fields("btnAddPump", "btnPumpDelete", "btnPumpEdit", "btnPumpRef", "buttonX4").ToList();
            }
            else if (page.Owner is PL.frmFirstAmountMaterials)
            {
                stationEntryPreferredWidth = 720;
                stationEntryRight = Fields("cmbMaterial", "dtp", "cmbFirstAccountId", "txtNote");
                stationEntryLeft = Fields("txtQuantity", "txtBuyPrice", "txtAmount", "cmbShow", "btnTankDistribution");
                commands = Fields("btnAddPump", "btnPumpEdit", "btnPumpDelete", "btnPumpRef", "buttonX4").ToList();
            }
            else
            {
                stationEntryPreferredWidth = 724;
                stationEntryRight = Fields("txtTankName", "numCapacity");
                stationEntryLeft = Fields("cmbMaterial", "numAvailable");
                stationEntryStatus = slots["lblStatus"];
                commands = Fields("btnSave", "btnEdit", "btnDelete", "btnRefresh", "btnClose").ToList();
            }
            memo = stationEntryRight.FirstOrDefault(slot => IsMemo(slot.Item.Control));
            foreach (var slot in stationEntryRight.Concat(stationEntryLeft))
            {
                if (slot.Item.Control is PetroXLabeledField field)
                {
                    slot.FillHeight = true;
                    field.UseVoucherAppearance(true);
                }
                if (slot.Item.Control is PetroXPeriodField filter)
                    filter.SizeChanged += (s, e) => page.RequestMeasure();
            }
            InstallCommandRow();
        }

        private void MeasureStationEntryCaptions()
        {
            foreach (var column in new[] { stationEntryRight, stationEntryLeft })
            {
                var fields = column.Select(slot => slot.Item.Control).OfType<PetroXLabeledField>()
                    .Where(field => !(field is PetroXPeriodField)).ToArray();
                int width = fields.Max(field => field.PreferredLabelWidth) + S(4);
                foreach (var field in fields) field.LabelWidth = width;
            }
        }

        private int StationColumnMinimum(Slot[] column) => column.Where(slot => slot.Included).Select(slot =>
        {
            if (slot.Item.Control is PetroXPeriodField filter)
                return filter.MeasurePeriod(false).Width + slot.Insets.Horizontal;
            if (!(slot.Item.Control is PetroXLabeledField field)) return CommandWidth(slot);
            var editor = field.InputControl;
            int editorWidth = editor is DateTimePicker ? PetroXDpi.MinimumInputWidth(editor) : S(100);
            return field.LabelWidth + editorWidth + editor.Padding.Horizontal + NativeFieldPin.ExtraWidth(editor) + slot.Insets.Horizontal + S(2);
        }).DefaultIfEmpty(1).Max();

        private int StationEntryWidth()
        {
            var active = commands.Where(slot => slot.Included).ToArray();
            int actionWidth = active.Sum(CommandWidth) + Math.Max(0, active.Length - 1) * S(4);
            return Math.Max(S(stationEntryPreferredWidth), Math.Max(actionWidth,
                StationColumnMinimum(stationEntryRight) + StationColumnGap + StationColumnMinimum(stationEntryLeft)));
        }

        private int StationEntryRowHeight(Slot slot, int width)
        {
            int height = RowHeight(slot, width);
            if (slot.Item.Control is PetroXComboField field)
            {
                var editor = field.Input;
                int nativeHeight = Math.Max(editor.Height, editor.PreferredHeight);
                height = Math.Max(height, nativeHeight + editor.Padding.Vertical + 2 + slot.Insets.Vertical);
            }
            return height;
        }

        private int ArrangeStationEntry(int width, bool apply)
        {
            int available = Math.Max(2, width - StationColumnGap);
            int rightMinimum = StationColumnMinimum(stationEntryRight);
            int leftMinimum = StationColumnMinimum(stationEntryLeft);
            int rightWidth = Math.Max(1, Math.Min(available - 1, Math.Max(rightMinimum, Math.Min(available / 2, available - leftMinimum))));
            int leftWidth = available - rightWidth;
            int right = leftWidth + StationColumnGap, top = 0, noteTop = 0;
            int gap = RecordFormLayout.VoucherPixels(2.5);
            int rows = Math.Max(stationEntryRight.Length, stationEntryLeft.Length);
            for (int row = 0; row < rows; row++)
            {
                Slot rightSlot = row < stationEntryRight.Length ? stationEntryRight[row] : null;
                Slot leftSlot = row < stationEntryLeft.Length ? stationEntryLeft[row] : null;
                // The notes editor covers the two final rows on forms with a period filter.
                if (memo != null && rightSlot == memo) noteTop = top;
                int height = Math.Max(StationEntryRowHeight(rightSlot ?? memo, rightWidth),
                    leftSlot != null && leftSlot.Included ? StationEntryRowHeight(leftSlot, leftWidth) : 0);
                if (apply)
                {
                    if (rightSlot != null && rightSlot != memo) rightSlot.SetBounds(right, top, rightWidth, height);
                    if (leftSlot != null && leftSlot.Included)
                    {
                        int fieldWidth = leftSlot.Item.Control is PetroXPeriodField filter
                            ? Math.Min(leftWidth, filter.MeasurePeriod(false).Width + leftSlot.Insets.Horizontal) : leftWidth;
                        leftSlot.SetBounds(leftWidth - fieldWidth, top, fieldWidth, height);
                    }
                }
                top += height + gap;
            }
            top -= gap;
            if (apply && memo != null) memo.SetBounds(right, noteTop, rightWidth, top - noteTop);
            top = ArrangeCommands(top, width, apply);
            if (stationEntryStatus == null || !stationEntryStatus.Included) return top;
            int statusHeight = RowHeight(stationEntryStatus, width);
            if (apply) stationEntryStatus.SetBounds(0, top, width, statusHeight);
            return top + statusHeight;
        }
    }
}
