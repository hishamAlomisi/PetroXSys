using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System
{
    internal sealed partial class RecordFormLayout
    {
        private static void ComposeCurrencyAndInventoryFields(Control root, bool currencies)
        {
            Control Find(string name) => root.Controls.Find(name, true).Single();

            void Pair(string editorName, string captionName)
            {
                var editor = Find(editorName);
                AddEntryField(editor.Parent, editor, (Label)Find(captionName));
            }

            if (currencies)
            {
                Pair("txt_c_name", "label13");
                Pair("txt_c_arabic_symble", "label7");
                Pair("txt_c_english_symble", "label3");
                Pair("txt_c_bay_sell", "label11");
                Pair("txt_c_sell_price", "label10");
                Pair("txt_c_mac_price", "label12");
                Pair("txt_c_min_price", "label9");
                Pair("txt_c_max_price", "label8");
                return;
            }

            foreach (string amount in new[] { "txt_number", "txt_invenAmount", "txtFoundAmount", "txt_DeffAmount" })
                ((TextBoxBase)Find(amount)).Multiline = false;

            Pair("txt_number", "label8");
            Pair("cmb_from_account", "label15");
            Pair("txt_invenAmount", "label17");
            Pair("txt_notes", "label9");
            Pair("dtp_date", "label11");
            Pair("txtFoundAmount", "label16");
            Pair("cmb_currency", "label14");
            Pair("txt_DeffAmount", "label18");
            Pair("cmb_to_account", "label19");

            var mode = (ComboBox)Find("cmb_show");
            AddEntryPeriod(mode.Parent, mode, (DateTimePicker)Find("dtp2"));
        }
    }

    internal sealed partial class RecordFieldBoard
    {
        private Slot[] currencyNames, currencyTrade, currencyRates;
        private Slot[] inventoryEntry, inventoryBalance, inventoryDifference;
        private Slot inventoryPeriod;
        private Slot[] currencyInventoryActions;

        private void InitializeCurrencyAndInventory()
        {
            var slots = lines.SelectMany(row => row).ToDictionary(
                slot => (slot.Item.Control as PetroXLabeledField)?.InputControl.Name ?? slot.Item.Control.Name);
            Slot[] Fields(params string[] names) => names.Select(name => slots[name]).ToArray();

            foreach (var slot in slots.Values.Where(slot => slot.Item.Control is PetroXLabeledField))
                slot.FillHeight = true;

            if (page.Owner is PL.frm_currencies)
            {
                currencyNames = Fields("txt_c_name", "txt_c_arabic_symble", "txt_c_english_symble");
                currencyTrade = Fields("txt_c_bay_sell", "txt_c_sell_price");
                currencyRates = Fields("txt_c_mac_price", "txt_c_min_price", "txt_c_max_price");
                currencyInventoryActions = Fields("btn_add", "btn_update", "btn_delete", "button1", "button5");
                return;
            }

            inventoryEntry = Fields("txt_number", "cmb_from_account", "txt_invenAmount", "txt_notes");
            inventoryBalance = Fields("dtp_date", "txtFoundAmount");
            inventoryDifference = Fields("cmb_currency", "txt_DeffAmount", "cmb_to_account");
            currencyInventoryActions = Fields("btn_add", "btn_update", "btn_delete", "button1", "button3",
                "button4", "button2", "tbn_send", "btn_unSend", "button5");

            foreach (Slot slot in Fields("cmb_from_account", "cmb_to_account"))
                ((PetroXLabeledField)slot.Item.Control).UseVoucherAppearance();

            inventoryPeriod = slots["cmb_show"];
            var filter = (PetroXPeriodField)inventoryPeriod.Item.Control;
            filter.UseReceiptAppearance();
            filter.SizeChanged += (sender, args) => page.RequestMeasure();
            Paint += (sender, args) =>
            {
                int top = currencyInventoryActions.Where(slot => slot.Included).Select(slot => slot.Top).DefaultIfEmpty(0).Min();
                if (top <= 0) return;
                using var pen = new Pen(Color.FromArgb(194, 211, 233));
                args.Graphics.DrawLine(pen, 0, top - S(4), ClientSize.Width, top - S(4));
            };
        }

        private void MeasureCurrencyAndInventoryCaptions()
        {
            if (currencyNames != null)
            {
                AlignCaptionColumn(currencyNames);
                AlignCaptionColumn(currencyTrade);
                AlignCaptionColumn(currencyRates);
            }
            else
            {
                AlignCaptionColumn(inventoryEntry);
                AlignCaptionColumn(inventoryBalance);
                AlignCaptionColumn(inventoryDifference);
            }
        }

        private int CurrencyAndInventoryWidth()
        {
            var active = currencyInventoryActions.Where(slot => slot.Included).ToArray();
            int actionWidth = active.Sum(CommandWidth) + Math.Max(0, active.Length - 1) * S(4);
            int fieldsWidth = (currencyNames != null ? CurrencyColumnMinimums() : InventoryColumnMinimums(InventoryDifferenceWidth())).Sum() + 2 * S(4);
            return Math.Max(S(currencyNames != null ? 660 : 910), Math.Max(actionWidth, fieldsWidth));
        }

        private int ArrangeCurrencyAndInventory(int width, bool apply)
        {
            int bottom = currencyNames != null ? ArrangeCurrencyDirectory(width, apply) : ArrangeFundInventory(width, apply);
            return ArrangeFieldActions(currencyInventoryActions, width, bottom + S(inventoryEntry == null ? 4 : 9), apply);
        }

        private int[] CurrencyColumnMinimums() => new[]
        {
            currencyNames.Skip(1).Max(InformationFieldWidth),
            currencyTrade.Max(InformationFieldWidth),
            currencyRates.Max(InformationFieldWidth)
        };

        private int ArrangeCurrencyDirectory(int width, bool apply)
        {
            int gap = S(4);
            var minimums = CurrencyColumnMinimums();
            if (width < minimums.Sum() + 2 * gap)
            {
                int y = ArrangeInformationRow((new[] { currencyNames[0], currencyRates[0] }, new[] { 69, 31 }), width, 0, apply);
                for (int row = 1; row < currencyNames.Length; row++)
                    y = ArrangeInformationRow((new[] { currencyNames[row], currencyTrade[row - 1], currencyRates[row] },
                        new[] { 39, 30, 31 }), width, y, apply);
                return y - RowGap(5);
            }

            var sizes = InformationWidths(new[] { 39, 30, 31 }, minimums, width - 2 * gap);
            int middle = sizes[2] + gap;
            int right = middle + sizes[1] + gap;
            int bottom = ArrangeFieldRow(0, apply, (currencyNames[0], middle, width - middle), (currencyRates[0], 0, sizes[2]));
            for (int row = 1; row < currencyNames.Length; row++)
                bottom = ArrangeFieldRow(bottom + S(3), apply, (currencyNames[row], right, sizes[0]),
                    (currencyTrade[row - 1], middle, sizes[1]), (currencyRates[row], 0, sizes[2]));
            return bottom;
        }

        private int InventoryAccountWidth(Slot slot)
        {
            var editor = ((PetroXLabeledField)slot.Item.Control).InputControl;
            return InformationFieldWidth(slot) + NativeFieldPin.ExtraWidth(editor) + S(20);
        }

        private int InventoryDifferenceWidth() =>
            Math.Max(inventoryDifference.Take(2).Max(InformationFieldWidth), InventoryAccountWidth(inventoryDifference[2]));

        private int[] InventoryColumnMinimums(int differenceWidth)
        {
            int right = Math.Max(inventoryEntry.Max(InformationFieldWidth), InventoryAccountWidth(inventoryEntry[1]));
            int balance = inventoryBalance.Max(InformationFieldWidth);
            int currency = Math.Max(InformationFieldWidth(inventoryDifference[0]), differenceWidth - balance - S(4));
            return new[] { right, currency, balance };
        }

        private int ArrangeFundInventory(int width, bool apply)
        {
            int gap = S(4);
            int differenceMinimum = InventoryDifferenceWidth();
            var minimums = InventoryColumnMinimums(differenceMinimum);
            Slot notes = inventoryEntry[3];
            var memo = ((PetroXLabeledField)notes.Item.Control).InputControl;
            int memoHeight = Math.Max(S(32), 2 * memo.Font.Height + memo.Padding.Vertical + S(4));
            int leftMinimum = Math.Max(differenceMinimum, minimums[2]);
            if (width < minimums[0] + leftMinimum + gap)
            {
                int bottom = 0;
                foreach (var field in new[] { inventoryEntry[0], inventoryBalance[0], inventoryEntry[1], inventoryDifference[0],
                    inventoryBalance[1], inventoryEntry[2], inventoryDifference[1], inventoryDifference[2] })
                {
                    if (!field.Included) continue;
                    bottom = ArrangeFieldRow(bottom, apply, (field, 0, width)) + S(3);
                }
                if (notes.Included)
                {
                    if (apply) notes.SetBounds(0, bottom, width, memoHeight);
                    bottom += memoHeight + S(3);
                }
                return ArrangeInventoryPeriod(width, bottom, apply);
            }

            bool currencyBesideBalance = width >= minimums.Sum() + 2 * gap;
            var sizes = currencyBesideBalance ? InformationWidths(new[] { 49, 26, 25 }, minimums, width - 2 * gap) :
                InformationWidths(new[] { 49, 51 }, new[] { minimums[0], leftMinimum }, width - gap);
            int rightWidth = sizes[0];
            int rightLeft = width - rightWidth;
            int leftWidth = rightLeft - gap;
            int balanceWidth = currencyBesideBalance ? sizes[2] : minimums[2];
            int numberWidth = Math.Min(rightWidth, Math.Max(S(250), InformationFieldWidth(inventoryEntry[0])));
            int top = ArrangeFieldRow(0, apply, (inventoryEntry[0], width - numberWidth, numberWidth),
                (inventoryBalance[0], 0, balanceWidth));
            var fund = (inventoryEntry[1], rightLeft, rightWidth);
            var balance = (inventoryBalance[1], 0, balanceWidth);
            top = currencyBesideBalance
                ? ArrangeFieldRow(top + S(3), apply, fund, (inventoryDifference[0], balanceWidth + gap, sizes[1]), balance)
                : ArrangeFieldRow(top + S(3), apply, fund, balance);
            top = ArrangeFieldRow(top + S(3), apply, (inventoryEntry[2], rightLeft, rightWidth),
                (inventoryDifference[currencyBesideBalance ? 1 : 0], 0, leftWidth));
            int notesTop = top + S(3);
            if (!currencyBesideBalance)
                top = ArrangeFieldRow(notesTop, apply, (inventoryDifference[1], 0, leftWidth));
            top = ArrangeFieldRow(top + S(3), apply, (inventoryDifference[2], 0, leftWidth));
            int end = ArrangeInventoryPeriod(leftWidth, top + S(3), apply);
            if (notes.Included)
            {
                end = Math.Max(end, notesTop + memoHeight);
                if (apply) notes.SetBounds(rightLeft, notesTop, rightWidth, end - notesTop);
            }
            return end;
        }

        private int ArrangeInventoryPeriod(int available, int top, bool apply)
        {
            if (!inventoryPeriod.Included) return top;
            var filter = (PetroXPeriodField)inventoryPeriod.Item.Control;
            var insets = inventoryPeriod.Insets;
            bool stack = filter.MeasurePeriod(false).Width + insets.Horizontal > available;
            Size size = filter.MeasurePeriod(stack);
            int height = size.Height + insets.Vertical;
            if (apply)
            {
                if (filter.StackInputs != stack)
                {
                    filter.StackInputs = stack;
                    filter.RefreshPeriod();
                }
                inventoryPeriod.SetBounds(0, top, Math.Min(available, size.Width + insets.Horizontal), height);
            }
            return top + height;
        }

    }
}
