using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System
{
    internal sealed partial class RecordFieldBoard
    {
        private static readonly string[][] JournalRows =
        {
            new[] { "txtBillNumber", "dtp", "cmbSend" },
            new[] { "txtAllNote" },
            new[] { "buttonX1", "btnSend", "btnUnSend", "btnRemoveAll", "btnPrint" },
            new[] { "txtAmount", "cmbCurrencies", "cmbType", "txtAccount" },
            new[] { "txtExchangePrice", "txtValue", "txtnotes" },
            new[] { "btnAdd", "btnEdit", "btnDelete", "buttonX13", "btnClose", "cmbShow", "dtp_show", "chkDepit", "chkNotDepit", "buttonX11", "buttonX4", "lblPage", "buttonX10", "buttonX12" }
        };

        private static readonly int[][] JournalWidths =
        {
            new[] { 34, 33, 33 }, new[] { 100 }, new[] { 20, 20, 20, 20, 20 },
            new[] { 22, 18, 18, 42 }, new[] { 22, 36, 42 }, null
        };

        private static readonly string[][] JournalFooterStacks =
        {
            new[] { "cmbShow", "dtp_show" },
            new[] { "chkDepit", "chkNotDepit" }
        };

        private readonly List<int> journalSeparators = new List<int>();

        private int JournalUnitWidth(List<Slot> unit) => unit.Max(slot =>
            (slot.Item.Control is PetroXPeriodField period ? period.MeasurePeriod(true).Width :
                RecordFormLayout.IsAction(slot.Item.Control) && string.IsNullOrWhiteSpace(slot.Item.Control.Text)
                    ? Math.Max(S(44), WidthOf(slot)) : WidthOf(slot)) + slot.Insets.Horizontal);

        internal int JournalPreferredWidth
        {
            get
            {
                var units = BuildJournalFooterUnits(lines[JournalRows.Length - 1].Where(slot => slot.Included).ToArray());
                return units.Sum(JournalUnitWidth) + Math.Max(0, units.Count - 1) * S(5);
            }
        }

        private static bool MatchesJournalControl(Item item, string name) =>
            string.Equals(item.Control.Name, name, StringComparison.Ordinal) ||
            item.Control is PetroXLabeledField field && field.Inputs.Any(input => input.Name == name);

        private static void SetJournalRows(List<Item> items, List<List<Item>> rows)
        {
            var remaining = new List<Item>(items);
            rows.Clear();
            foreach (string[] keys in JournalRows)
            {
                var ordered = new List<Item>();
                foreach (string key in keys)
                {
                    var match = remaining.FirstOrDefault(item => MatchesJournalControl(item, key));
                    if (match == null) continue;
                    ordered.Add(match);
                    remaining.Remove(match);
                }
                rows.Add(ordered);
            }
            rows.AddRange(remaining.GroupBy(item => item.Design.Top).Select(group => group.ToList()));
        }

        private int ArrangeJournal(int width, bool apply)
        {
            int y = 0, gap = S(5);
            if (apply) journalSeparators.Clear();
            for (int row = 0; row < lines.Count; row++)
            {
                var visible = lines[row].Where(slot => slot.Included).ToArray();
                if (visible.Length == 0) continue;
                if (row == 2 || row == 3 || row == 5)
                {
                    if (apply) journalSeparators.Add(y + gap / 2);
                    y += gap;
                }

                bool footer = row == JournalRows.Length - 1;
                if (footer)
                    foreach (var period in visible.Select(slot => slot.Item.Control).OfType<PetroXPeriodField>()
                        .Where(field => field.Inputs.Any(input => input.Name == "cmbShow")))
                        period.StackInputs = true;
                var units = footer ? BuildJournalFooterUnits(visible) : visible.Select(slot => new List<Slot> { slot }).ToList();
                int available = Math.Max(units.Count, width - (units.Count - 1) * gap);
                int[] shares = row < JournalWidths.Length ? JournalWidths[row] : null;
                int[] sizes = units.Select(unit =>
                {
                    if (shares == null) return footer ? JournalUnitWidth(unit) : unit.Max(slot => WidthOf(slot) + slot.Insets.Horizontal);
                    return unit.Sum(slot => JournalRows[row].Select((key, index) => MatchesJournalControl(slot.Item, key) ? shares[index] : 0).Sum());
                }).ToArray();
                int total = sizes.Sum();
                if (footer && total > available)
                {
                    bool[] fixedWidths = units.Select(unit => unit.Count == 1 && RecordFormLayout.IsAction(unit[0].Item.Control)
                        && string.IsNullOrWhiteSpace(unit[0].Item.Control.Text)).ToArray();
                    int reserved = sizes.Where((size, index) => fixedWidths[index]).Sum();
                    int flexible = Math.Max(1, total - reserved);
                    int remaining = Math.Max(units.Count - fixedWidths.Count(value => value), available - reserved);
                    sizes = sizes.Select((size, index) => fixedWidths[index] ? size : Math.Max(1, size * remaining / flexible)).ToArray();
                }
                else if (shares != null || total > available)
                    sizes = sizes.Select(size => Math.Max(1, size * available / Math.Max(1, total))).ToArray();
                if (row == 3 || row == 4)
                {
                    int entryWidth = Math.Max(4, width - 3 * gap);
                    int amountWidth = entryWidth * 22 / 100;
                    int currencyWidth = entryWidth * 18 / 100;
                    int accountWidth = entryWidth - amountWidth - 2 * currencyWidth;
                    int[] aligned = row == 3
                        ? new[] { amountWidth, currencyWidth, currencyWidth, accountWidth }
                        : new[] { amountWidth, 2 * currencyWidth + gap, accountWidth };
                    sizes = units.Select(unit => JournalRows[row].Select((key, index) =>
                        unit.Any(slot => MatchesJournalControl(slot.Item, key)) ? aligned[index] : 0).Sum()).ToArray();
                }
                int x = row == 0 ? Math.Min(width, sizes.Sum() + gap * (sizes.Length - 1)) : width;
                int[] unitHeights = units.Select((unit, i) => footer && unit.Count > 1
                    ? unit.Sum(slot => HeightOf(slot, Math.Max(1, sizes[i] - slot.Insets.Horizontal)) + slot.Insets.Vertical) + S(2) * (unit.Count - 1)
                    : unit.Max(slot => HeightOf(slot, Math.Max(1, sizes[i] - slot.Insets.Horizontal)) + slot.Insets.Vertical)).ToArray();
                int height = unitHeights.Max();
                for (int i = 0; i < units.Count; i++)
                {
                    x -= sizes[i];
                    if (apply)
                    {
                        var unit = units[i];
                        int unitHeight = unitHeights[i];
                        int itemY = y + Math.Max(0, (height - unitHeight) / 2);
                        if (unit.Count == 1)
                            unit[0].SetBounds(x, y, sizes[i], height);
                        else
                            foreach (var slot in unit)
                            {
                                int itemHeight = HeightOf(slot, Math.Max(1, sizes[i] - slot.Insets.Horizontal)) + slot.Insets.Vertical;
                                slot.SetBounds(x, itemY, sizes[i], itemHeight);
                                itemY += itemHeight + S(2);
                            }
                    }
                    x -= gap;
                }
                y += height + RowGap(5);
            }
            if (apply) Invalidate();
            return Math.Max(1, y);
        }

        private static List<List<Slot>> BuildJournalFooterUnits(Slot[] visible)
        {
            var units = new List<List<Slot>>();
            var assigned = new HashSet<Slot>();
            foreach (var slot in visible)
            {
                if (assigned.Contains(slot)) continue;
                var stack = JournalFooterStacks.FirstOrDefault(keys => keys.Any(key => MatchesJournalControl(slot.Item, key)));
                if (stack == null)
                {
                    units.Add(new List<Slot> { slot });
                    assigned.Add(slot);
                    continue;
                }

                var members = stack.Select(key => visible.FirstOrDefault(candidate => MatchesJournalControl(candidate.Item, key)))
                    .Where(candidate => candidate != null).Distinct().ToList();
                units.Add(members);
                foreach (var member in members) assigned.Add(member);
            }
            return units;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!journal) return;
            using (var divider = new Pen(Color.FromArgb(166, 193, 231)))
                foreach (int y in journalSeparators) e.Graphics.DrawLine(divider, 0, y, Width, y);
        }

        internal static void ApplyJournalGridColumns(DataGridView grid)
        {
            string[] names = { "المبلغ", "العملة", "المقابل مدين", "المقابل دائن", "القيد", "الحساب", "ملاحظات" };
            if (!names.All(grid.Columns.Contains)) return;
            int[] weights = { 13, 10, 13, 13, 8, 20, 23 };
            for (int i = 0; i < names.Length; i++)
            {
                var column = grid.Columns[names[i]];
                column.FillWeight = weights[i];
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }
    }
}
