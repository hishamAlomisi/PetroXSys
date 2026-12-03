using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.PL;
using Padding = System.Windows.Forms.Padding;

namespace Station_System
{
    // Action rows share the table with fields, but their captions need not have
    // the same widths as those field columns. Keep the designer cells and event
    // owners intact while measuring and arranging the actions as a flowing row.
    internal sealed class PetroXActionLayout
    {
        private sealed class Item
        {
            internal Control Control;
            internal Rectangle Bounds;
        }

        private sealed class ActionRow
        {
            internal int Row, Height;
            internal bool FillCells;
            internal readonly List<Item> Items = new List<Item>();
        }

        private static readonly ConditionalWeakTable<TableLayoutPanel, PetroXActionLayout> layouts = new ConditionalWeakTable<TableLayoutPanel, PetroXActionLayout>();
        private static readonly MethodInfo localVisible = typeof(Control).GetMethod("GetState", BindingFlags.Instance | BindingFlags.NonPublic);
        private readonly TableLayoutPanel table;
        private bool arranging;

        private sealed class PlainActions
        {
            internal bool Arranging;
            internal bool Hooked;
        }

        private static readonly ConditionalWeakTable<Control, PlainActions> plainLayouts = new ConditionalWeakTable<Control, PlainActions>();

        private static bool Field(Control control)
        { return control is TextBoxBase || control is ComboBox || control is DateTimePicker || control is NumericUpDown || control is PetroXLabeledField; }

        private static bool Period(Control control)
        { return control is PetroXPeriodField || control is ComboBox combo && PetroXPeriodFields.IsPeriodSelector(combo)
            || control is DateTimePicker date && (date.Name.Equals("dtp_show", StringComparison.OrdinalIgnoreCase)
                || date.Name.Equals("dtpShow", StringComparison.OrdinalIgnoreCase)
                || date.Parent != null && date.Parent.Controls.OfType<ComboBox>().Any(PetroXPeriodFields.IsPeriodSelector)); }

        private static bool ContainsFields(Control control)
        { return Field(control) || control.Controls.Cast<Control>().Any(ContainsFields); }

        private static bool ContainsRecords(Control control)
        { return control is DataGridView || control.Controls.Cast<Control>().Any(ContainsRecords); }

        private static bool BeforeRecords(Control control)
        {
            for (Control current = control; current.Parent != null; current = current.Parent)
            {
                Control parent = current.Parent;
                var records = parent.Controls.Cast<Control>().Where(item => item != current && Visible(item) && ContainsRecords(item)).ToArray();
                if (records.Length == 0) continue;
                var layout = parent as TableLayoutPanel;
                if (layout != null) return records.Any(item => layout.GetRow(item) > layout.GetRow(current));
                Rectangle original = PetroXDpi.OriginalBounds(current);
                return records.Any(item => item.Dock == DockStyle.Fill && current.Dock == DockStyle.Top || PetroXDpi.OriginalBounds(item).Top >= original.Bottom);
            }
            return false;
        }

        private static bool FitRow(TableLayoutPanel layout, int row)
        {
            if (!PetroXDisplay.Current.ButtonFillAvailableSpace || row < 0 || PetroXDisplay.Excluded(layout)) return false;
            Control[] controls = layout.Controls.Cast<Control>().Where(Visible).ToArray();
            int firstGridRow = controls.Where(ContainsRecords).Select(layout.GetRow).DefaultIfEmpty(int.MaxValue).Min();
            if (controls.Any(item => layout.GetRow(item) > row && layout.GetRow(item) < firstGridRow && Button(item))) return false;
            if (controls.Any(item => ContainsRecords(item) && layout.GetRow(item) <= row)) return false;
            bool recordsBelow = controls.Any(item => ContainsRecords(item) && layout.GetRow(item) > row) || BeforeRecords(layout);
            bool fieldsAbove = controls.Any(item => Field(item) && !Period(item) && layout.GetRow(item) < row)
                || layout.Parent != null && layout.Parent.Controls.Cast<Control>().Any(item => item != layout && ContainsFields(item));
            return recordsBelow && fieldsAbove;
        }

        private static Control[] PlainItems(Control parent)
        {
            if (parent == null || parent is TableLayoutPanel || parent is PetroXLabeledField || PetroXDisplay.Excluded(parent) || PetroXTitleBarLayout.IsTitleBar(parent)) return new Control[0];
            Control[] controls = parent.Controls.Cast<Control>().Where(Visible).ToArray();
            Control[] buttons = controls.Where(Button).ToArray();
            if (buttons.Length < 2 || !BeforeRecords(buttons[0])) return new Control[0];
            bool dedicated = controls.All(item => Button(item) || Period(item));
            if (dedicated) return controls;
            int lastTop = buttons.Max(item => PetroXDpi.OriginalBounds(item).Top);
            int tolerance = Math.Max(2, (int)Math.Ceiling(8 * PetroXDpi.ScaleFactor));
            Control[] row = buttons.Where(item => Math.Abs(PetroXDpi.OriginalBounds(item).Top - lastTop) <= tolerance).ToArray();
            if (row.Length < 2 || !controls.Any(item => Field(item) && !Period(item) && PetroXDpi.OriginalBounds(item).Top < lastTop)) return new Control[0];
            return row.Concat(controls.Where(item => Period(item) && Math.Abs(PetroXDpi.OriginalBounds(item).Top - lastTop) <= tolerance)).ToArray();
        }

        internal static bool FitsButton(Control control)
        {
            if (control == null || !Button(control) || !PetroXDisplay.Current.ButtonFillAvailableSpace || PetroXDisplay.Excluded(control)) return false;
            var layout = control.Parent as TableLayoutPanel;
            if (layout != null) return FitRow(layout, layout.GetRow(control));
            return PlainItems(control.Parent).Contains(control);
        }

        internal static Padding ButtonPadding(Control control, Padding padding)
        {
            if (!FitsButton(control)) return padding;
            return control.Parent is TableLayoutPanel ? Padding.Empty : new Padding(0, padding.Top, 0, padding.Bottom);
        }

        internal static bool FitPlain(Control parent)
        {
            if (!PetroXDisplay.Current.ButtonFillAvailableSpace) return false;
            Control[] items = PlainItems(parent);
            if (items.Length == 0) return false;
            PlainActions state = plainLayouts.GetValue(parent, value => new PlainActions());
            if (state.Arranging) return true;
            state.Arranging = true;
            parent.SuspendLayout();
            try
            {
                var fields = parent.Controls.Cast<Control>().Where(item => Visible(item) && Field(item) && !Period(item) && !items.Contains(item)).ToArray();
                int left = fields.Length > 0 ? fields.Min(item => item.Left) : parent.Padding.Left;
                int right = fields.Length > 0 ? fields.Max(item => item.Right) : parent.ClientSize.Width - parent.Padding.Right;
                left = Math.Max(parent.Padding.Left, left);
                right = Math.Min(parent.ClientSize.Width - parent.Padding.Right, right);
                int width = Math.Max(0, right - left - items.Length + 1);
                Control[] ordered = items.OrderBy(item => PetroXDpi.OriginalBounds(item).Left).ThenBy(item => item.TabIndex).ToArray();
                int top = items.Min(item => item.Top);
                int cursor = left, assigned = 0;
                int remainingWidth = Math.Max(0, width - ordered.OfType<PetroXPeriodField>().Sum(field => field.GetPreferredSize(Size.Empty).Width));
                int flexibleItems = ordered.Count(item => !(item is PetroXPeriodField)), flexibleIndex = 0;
                for (int index = 0; index < ordered.Length; index++)
                {
                    Control item = ordered[index];
                    int itemWidth;
                    if (item is PetroXPeriodField period) itemWidth = period.GetPreferredSize(Size.Empty).Width;
                    else
                    {
                        int next = remainingWidth * ++flexibleIndex / flexibleItems;
                        itemWidth = next - assigned;
                        assigned = next;
                    }
                    item.Dock = DockStyle.None;
                    item.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    item.Margin = parent is FlowLayoutPanel && index < ordered.Length - 1 ? new Padding(0, 0, 1, 0) : Padding.Empty;
                    if (!(item is PetroXPeriodField)) item.MinimumSize = new Size(0, item.MinimumSize.Height);
                    if (item is ButtonBase native) native.AutoSize = false;
                    int height = Button(item) ? Math.Max(item.GetPreferredSize(Size.Empty).Height, item.MinimumSize.Height) : Math.Max(item.Height, item.MinimumSize.Height);
                    item.SetBounds(cursor, top, itemWidth, height);
                    cursor += itemWidth + 1;
                }
                if (parent is FlowLayoutPanel flow) { flow.WrapContents = false; flow.AutoSize = false; }
                if (!state.Hooked)
                {
                    state.Hooked = true;
                    parent.Layout += delegate { FitPlain(parent); };
                }
            }
            finally { parent.ResumeLayout(false); state.Arranging = false; }
            return true;
        }


        private PetroXActionLayout(TableLayoutPanel value)
        {
            table = value;
            table.Layout += delegate { Arrange(); };
        }

        private static bool HasOwnLayout(TableLayoutPanel table)
        {
            return table == null || table.IsDisposed || table is PL.frm_accounts.AccountActionRows ||
                table is dataAcess.forms.DatabaseConnectionActions;
        }

        internal static void Apply(TableLayoutPanel table)
        {
            if (HasOwnLayout(table)) return;
            layouts.GetValue(table, value => new PetroXActionLayout(value)).Arrange();
        }

        internal static int RequiredRowHeight(TableLayoutPanel table, int row)
        {
            if (HasOwnLayout(table)) return 0;
            return layouts.GetValue(table, value => new PetroXActionLayout(value)).Measure()
                .Where(value => value.Row == row).Select(value => value.Height).DefaultIfEmpty(0).Max();
        }

        internal static Dictionary<int, int> RequiredRowHeights(TableLayoutPanel table)
        {
            if (HasOwnLayout(table)) return new Dictionary<int, int>();
            return layouts.GetValue(table, value => new PetroXActionLayout(value)).Measure()
                .ToDictionary(row => row.Row, row => row.Height);
        }

        internal static void Refresh(Control root)
        {
            if (root == null || root.IsDisposed || root is RecordFormLayout) return;
            if (root is TableLayoutPanel table) Apply(table);
            foreach (Control child in root.Controls.Cast<Control>().ToArray()) Refresh(child);
            if (PetroXTitleBarLayout.Apply(root)) return;
            FitPlain(root);
        }

        private static bool Visible(Control control)
        {
            try { return localVisible == null || (bool)localVisible.Invoke(control, new object[] { 2 }); }
            catch { return true; }
        }

        private static bool Button(Control control)
        { return control is System.Windows.Forms.Button || control is ButtonX || control is PetroXButton; }

        private static bool Caption(Control control)
        { return control is Label || control.GetType().Name == "LabelX"; }

        private List<ActionRow> Measure()
        {
            var result = new List<ActionRow>();
            var controls = table.Controls.Cast<Control>().Where(Visible).ToArray();
            int available = Math.Max(1, table.ClientSize.Width - table.Padding.Horizontal);
            bool rtl = table.RightToLeft == RightToLeft.Yes;
            foreach (var group in controls.GroupBy(table.GetRow))
            {
                int buttonsInRow = group.Count(Button);
                bool fillCells = FitRow(table, group.Key);
                if (group.Key < 0 || buttonsInRow == 0 || group.Any(control => !Button(control) && !Caption(control) && !(fillCells && Period(control)) || table.GetRowSpan(control) != 1)) continue;
                if (group.Any(Caption) && buttonsInRow < 2) continue;
                // A control spanning down from an earlier row remains part of
                // that row's canvas, so action packing must not overlap it.
                if (controls.Any(control => table.GetRow(control) < group.Key && table.GetRow(control) + table.GetRowSpan(control) > group.Key)) continue;
                var row = new ActionRow { Row = group.Key };
                if (fillCells)
                {
                    row.FillCells = true;
                    row.Height = group.Max(button => button.GetPreferredSize(Size.Empty).Height);
                    foreach (Control button in group.Where(Button)) row.Items.Add(new Item { Control = button });
                    result.Add(row);
                    continue;
                }
                var buttons = rtl ? group.OrderByDescending(table.GetColumn) : group.OrderBy(table.GetColumn);
                int x = 0, y = 0, lineHeight = 0;
                foreach (Control button in buttons)
                {
                    Size preferred = button.GetPreferredSize(Size.Empty);
                    int width = Math.Max(1, button.MinimumSize.Width > 0 ? button.MinimumSize.Width : preferred.Width);
                    int height = Math.Max(1, button.MinimumSize.Height > 0 ? button.MinimumSize.Height : preferred.Height);
                    int outerWidth = width + button.Margin.Horizontal;
                    if (x > 0 && x + outerWidth > available)
                    { y += lineHeight; x = 0; lineHeight = 0; }
                    row.Items.Add(new Item { Control = button, Bounds = new Rectangle(x + button.Margin.Left, y + button.Margin.Top, width, height) });
                    x += outerWidth;
                    lineHeight = Math.Max(lineHeight, height + button.Margin.Vertical);
                }
                row.Height = y + lineHeight;
                result.Add(row);
            }
            return result;
        }

        private void Arrange()
        {
            if (arranging || table.IsDisposed || table.ClientSize.Width < 1) return;
            arranging = true;
            table.SuspendLayout();
            try
            {
                int[] heights = table.GetRowHeights();
                foreach (ActionRow row in Measure())
                {
                    if (row.Row >= heights.Length) continue;
                    int top = table.Padding.Top + heights.Take(row.Row).Sum();
                    foreach (Item item in row.Items)
                    {
                        Control button = item.Control;
                        if (row.FillCells)
                        {
                            int[] widths = table.GetColumnWidths();
                            int column = table.GetColumn(button), span = table.GetColumnSpan(button);
                            int width = widths.Skip(column).Take(span).Sum();
                            int left = table.RightToLeft == RightToLeft.Yes
                                ? table.ClientSize.Width - table.Padding.Right - widths.Take(column + span).Sum()
                                : table.Padding.Left + widths.Take(column).Sum();
                            button.Margin = Padding.Empty;
                            button.Padding = Padding.Empty;
                            button.MinimumSize = Size.Empty;
                            button.Dock = DockStyle.Fill;
                            if (button is ButtonBase native) native.AutoSize = false;
                            button.SetBounds(left, top, width, heights[row.Row]);
                            continue;
                        }
                        button.Dock = DockStyle.None;
                        button.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                        button.SetBounds(table.Padding.Left + item.Bounds.Left, top + item.Bounds.Top, item.Bounds.Width, item.Bounds.Height);
                    }
                }
            }
            finally { table.ResumeLayout(false); arranging = false; }
        }
    }
}
