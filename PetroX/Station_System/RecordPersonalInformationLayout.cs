using System;
using System.Linq;
using System.Windows.Forms;

namespace Station_System
{
    internal sealed partial class RecordFieldBoard
    {
        private (Slot[] Fields, int[] Weights)[] informationRows;
        private (Slot[] Fields, int[] Weights) informationActions;
        private Slot identityHeading;

        private void InitializePersonalInformation()
        {
            var slots = lines.SelectMany(row => row).ToDictionary(
                slot => slot.Item.Control is PetroXLabeledField field ? field.InputControl.Name : slot.Item.Control.Name);
            Slot[] Fields(params string[] names) => names.Select(name => slots[name]).ToArray();
            informationRows = new[]
            {
                (Fields("cmb_type", "cmb_country", "cmb_styeType", "txt_identfy"), new[] { 200, 198, 207, 324 }),
                (Fields("txt_name", "cmb_nationality", "txt_phone"), new[] { 402, 207, 324 }),
                (Fields("txt_Address", "txt_Tell"), new[] { 611, 324 }),
                (Fields("txt_Email", "txt_fax"), new[] { 400, 535 }),
                (Fields("txt_cardID", "cmb_cardtype", "dtp_product", "cmb_ProduceTarget"), new[] { 284, 213, 218, 211 }),
                (Fields("txt_notes"), new[] { 1 })
            };
            identityHeading = slots["identityHeading"];
            informationActions = (Fields("btn_add", "btn_update", "btn_delete", "button1", "button4", "button3", "button5"),
                new[] { 129, 126, 141, 121, 120, 129, 154 });
            foreach (var slot in informationRows.SelectMany(row => row.Fields)) slot.FillHeight = true;
        }

        private void MeasurePersonalInformationCaptions()
        {
            SetInformationCaptionWidth(104, informationRows.Select(row => row.Fields[0]).ToArray());
            SetInformationCaptionWidth(104, informationRows[0].Fields[3], informationRows[1].Fields[2], informationRows[2].Fields[1]);
            SetInformationCaptionWidth(86, informationRows[0].Fields[2], informationRows[1].Fields[1], informationRows[3].Fields[1]);
            SetInformationCaptionWidth(86, informationRows[0].Fields[1], informationRows[4].Fields[2], informationRows[4].Fields[3]);
            SetInformationCaptionWidth(104, informationRows[4].Fields[1]);
        }

        private void SetInformationCaptionWidth(int preferred, params Slot[] slots)
        {
            var fields = slots.Select(slot => (PetroXLabeledField)slot.Item.Control).ToArray();
            int width = Math.Max(S(preferred), fields.Max(field => field.PreferredLabelWidth));
            foreach (var field in fields) field.LabelWidth = width;
        }

        private int PersonalInformationWidth()
        {
            int gap = S(4);
            int minimum = informationRows.Append(informationActions).Max(row =>
                row.Fields.Sum(InformationFieldWidth) + (row.Fields.Length - 1) * gap);
            return Math.Max(S(940), minimum);
        }

        private int InformationFieldWidth(Slot slot)
        {
            if (slot.Item.Control is CheckBox) return WidthOf(slot);
            if (!(slot.Item.Control is PetroXLabeledField field))
                return CommandWidth(slot);
            var editor = field.InputControl;
            int inputWidth = editor is DateTimePicker
                ? RecordFormLayout.VoucherPixels(RecordDisplay.FilterDateWidth(PetroXDisplay.Current.DateTime)) + NativeFieldPin.ExtraWidth(editor)
                : S(editor is ComboBox ? 76 : 64);
            return field.LabelWidth + inputWidth + editor.Padding.Horizontal + slot.Insets.Horizontal + S(4);
        }

        private int ArrangePersonalInformation(int width, bool apply)
        {
            var first = informationRows[0];
            int gap = S(4);
            int y = ArrangeInformationRow(first, width, 0, apply);
            if (first.Fields.All(field => field.Included) && first.Fields.Sum(InformationFieldWidth) + 3 * gap <= width)
            {
                // The contact rows span the same columns so changing the font never moves the left column on its own.
                var columns = InformationWidths(first.Weights, first.Fields.Select(InformationFieldWidth).ToArray(), width - 3 * gap);
                int twoColumns = columns[0] + gap + columns[1];
                y = ArrangeInformationRow((informationRows[1].Fields, new[] { twoColumns, columns[2], columns[3] }), width, y, apply);
                y = ArrangeInformationRow((informationRows[2].Fields, new[] { twoColumns + gap + columns[2], columns[3] }), width, y, apply);
                y = ArrangeInformationRow((informationRows[3].Fields, new[] { twoColumns, columns[2] + gap + columns[3] }), width, y, apply);
            }
            else
            {
                foreach (var row in informationRows.Skip(1).Take(3))
                    y = ArrangeInformationRow(row, width, y, apply);
            }
            if (identityHeading.Included)
            {
                int height = identityHeading.Item.Control.Font.Height + S(4);
                if (apply) identityHeading.SetBounds(0, y, width, height);
                y += height + S(2);
            }
            foreach (var row in informationRows.Skip(4))
                y = ArrangeInformationRow(row, width, y, apply);
            return ArrangeInformationRow(informationActions, width, y + S(4), apply);
        }

        private int ArrangeInformationRow((Slot[] Fields, int[] Weights) row, int width, int top, bool apply)
        {
            var visible = row.Fields.Select((field, index) => new { Field = field, Weight = row.Weights[index] })
                .Where(item => item.Field.Included).ToArray();
            int gap = S(4);
            for (int start = 0; start < visible.Length;)
            {
                int total = Math.Min(width, InformationFieldWidth(visible[start].Field));
                int end = start + 1;
                while (end < visible.Length)
                {
                    int next = InformationFieldWidth(visible[end].Field);
                    if (total + next + gap > width) break;
                    total += next + gap;
                    end++;
                }
                var segment = visible.Skip(start).Take(end - start).ToArray();
                var minimums = segment.Select(item => Math.Min(width, InformationFieldWidth(item.Field))).ToArray();
                int available = width - gap * (segment.Length - 1);
                var widths = InformationWidths(segment.Select(item => item.Weight).ToArray(), minimums, available);
                int height = segment.Select((item, index) => RowHeight(item.Field, widths[index])).Max();
                if (apply)
                {
                    int right = width;
                    for (int index = 0; index < segment.Length; index++)
                    {
                        right -= widths[index];
                        segment[index].Field.SetBounds(right, top, widths[index], height);
                        right -= gap;
                    }
                }
                top += height + RowGap(5);
                start = end;
            }
            return top;
        }

        private static int[] InformationWidths(int[] weights, int[] minimums, int available)
        {
            int weight = weights.Sum();
            var widths = weights.Select(part => available * part / weight).ToArray();
            widths[widths.Length - 1] += available - widths.Sum();
            for (int index = 0; index < widths.Length; index++)
            {
                if (widths[index] >= minimums[index]) continue;
                foreach (int neighbor in Enumerable.Range(0, widths.Length).OrderBy(i => Math.Abs(i - index)))
                {
                    int transfer = Math.Min(minimums[index] - widths[index], Math.Max(0, widths[neighbor] - minimums[neighbor]));
                    widths[index] += transfer;
                    widths[neighbor] -= transfer;
                    if (widths[index] == minimums[index]) break;
                }
            }
            return widths;
        }
    }
}
