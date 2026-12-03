using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System
{
    // Keep each existing period selector/date picker, binding and event handler.
    // Their common component owns only the frame and native-editor geometry.
    internal static class PetroXPeriodFields
    {
        internal static void Apply(Control root)
        {
            if (root == null || root.IsDisposed || PetroXDisplay.Excluded(root) || root is PetroXLabeledField) return;
            foreach (ComboBox selector in root.Controls.OfType<ComboBox>().Where(IsPeriodSelector).Where(selector => !PetroXTitleBarLayout.IsTitleBar(root)).ToArray())
            {
                DateTimePicker[] dates = AdjacentDates(root, selector);
                if (dates.Length > 0) Wrap(root, selector, dates);
            }
            foreach (Control child in root.Controls.Cast<Control>().ToArray()) Apply(child);
        }
        internal static bool IsPeriodSelector(ComboBox selector)
        {
            string name = (selector.Name ?? "").Replace("_", "");
            return name.StartsWith("cmbShowType", StringComparison.OrdinalIgnoreCase) || name.Equals("cmbShow", StringComparison.OrdinalIgnoreCase) ||
                name.Equals("cmbShowBy", StringComparison.OrdinalIgnoreCase) || name.Equals("cmbOneShowType", StringComparison.OrdinalIgnoreCase);
        }

        internal static bool IsPeriodSelectorName(string name)
        {
            name = (name ?? "").Replace("_", "");
            return name.StartsWith("cmbShowType", StringComparison.OrdinalIgnoreCase) || name.Equals("cmbShow", StringComparison.OrdinalIgnoreCase) ||
                name.Equals("cmbShowBy", StringComparison.OrdinalIgnoreCase) || name.Equals("cmbOneShowType", StringComparison.OrdinalIgnoreCase);
        }
        private static DateTimePicker[] AdjacentDates(Control parent, ComboBox selector)
        {
            var result = new List<DateTimePicker>();
            if (parent is TableLayoutPanel table)
            {
                int row = table.GetRow(selector);
                foreach (int direction in new[] { 1, -1 })
                {
                    Control previous = selector;
                    for (int count = 0; count < 2; count++)
                    {
                        int column = direction > 0 ? table.GetColumn(previous) + table.GetColumnSpan(previous) : table.GetColumn(previous) - 1;
                        if (column < 0 || column >= table.ColumnCount) break;
                        DateTimePicker date = table.GetControlFromPosition(column, row) as DateTimePicker;
                        if (date == null || date.Parent != parent || table.GetRow(date) != row || table.GetRowSpan(date) != table.GetRowSpan(selector)) break;
                        result.Add(date); previous = date;
                    }
                    if (result.Count > 0) break;
                }
                if (result.Count == 0)
                {
                    int column = table.GetColumn(selector), nextRow = row + table.GetRowSpan(selector);
                    DateTimePicker below = nextRow < table.RowCount ? table.GetControlFromPosition(column, nextRow) as DateTimePicker : null;
                    if (below != null && below.Parent == parent && table.GetColumn(below) == column) result.Add(below);
                }
                if (result.Count == 1)
                {
                    DateTimePicker first = result[0];
                    DateTimePicker below = table.GetControlFromPosition(table.GetColumn(first), table.GetRow(first) + table.GetRowSpan(first)) as DateTimePicker;
                    if (below != null && below != first && below.Parent == parent) result.Add(below);
                }
            }
            else if (parent is FlowLayoutPanel)
            {
                Control[] ordered = parent.Controls.Cast<Control>().ToArray();
                int index = Array.IndexOf(ordered, selector);
                for (int next = index + 1; next < ordered.Length && next <= index + 2 && ordered[next] is DateTimePicker; next++) result.Add((DateTimePicker)ordered[next]);
            }
            else
            {
                DateTimePicker date = parent.Controls.OfType<DateTimePicker>().Where(candidate =>
                    Math.Min(candidate.Bottom, selector.Bottom) - Math.Max(candidate.Top, selector.Top) >= Math.Min(candidate.Height, selector.Height) / 2 &&
                    Math.Min(Math.Abs(candidate.Left - selector.Right), Math.Abs(selector.Left - candidate.Right)) <= 24 * PetroXDpi.ScaleFactor)
                    .OrderBy(candidate => Math.Abs(candidate.Left - selector.Left)).FirstOrDefault();
                if (date != null)
                {
                    result.Add(date);
                    DateTimePicker second = parent.Controls.OfType<DateTimePicker>().Where(candidate => candidate != date &&
                        (candidate.Name.Equals(date.Name + "2", StringComparison.OrdinalIgnoreCase) ||
                         candidate.Name.StartsWith("dtpTo", StringComparison.OrdinalIgnoreCase) && candidate.Name.Last() == date.Name.Last()))
                        .OrderBy(candidate => Math.Abs(candidate.Left - date.Left)).FirstOrDefault();
                    if (second != null) result.Add(second);
                }
                else
                {
                    DateTimePicker[] named = parent.Controls.OfType<DateTimePicker>().Where(candidate =>
                        candidate.Name.Equals("dtp_show", StringComparison.OrdinalIgnoreCase) || candidate.Name.Equals("dtpShow", StringComparison.OrdinalIgnoreCase)).ToArray();
                    if (named.Length == 1) result.Add(named[0]);
                }
            }
            return result.ToArray();
        }
        private static void Wrap(Control parent, ComboBox selector, DateTimePicker[] dates)
        {
            Control[] inputs = new Control[] { selector }.Concat(dates).ToArray();
            Rectangle bounds = inputs.Select(input => input.Bounds).Aggregate(Rectangle.Union);
            Rectangle original = inputs.Select(PetroXDpi.OriginalBounds).Aggregate(Rectangle.Union);
            int index = parent.Controls.GetChildIndex(selector);
            int row = -1, column = -1, span = 1, rowSpan = 1;
            var table = parent as TableLayoutPanel;
            if (table != null)
            {
                row = table.GetRow(selector); column = inputs.Min(table.GetColumn);
                span = inputs.Max(input => table.GetColumn(input) + table.GetColumnSpan(input)) - column;
                rowSpan = inputs.Max(input => table.GetRow(input) + table.GetRowSpan(input)) - row;
            }
            bool stack = table != null && dates.Length == 1 && dates[0].Name.Equals("dtp_show", StringComparison.OrdinalIgnoreCase)
                && table.GetRow(dates[0]) > row;
            Control caption = null;
            if (parent is FlowLayoutPanel && index > 0)
            {
                Control preceding = parent.Controls[index - 1];
                if (preceding is Label && preceding.Text.Length > 0 && preceding.Text.Length < 40)
                { caption = preceding; index--; original = Rectangle.Union(original, PetroXDpi.OriginalBounds(caption)); }
            }
            if (caption == null) caption = new Label { Name = "periodCaption_" + selector.Name, Text = "", Visible = false, Size = Size.Empty };
            parent.SuspendLayout();
            try
            {
                var field = new PetroXPeriodField(caption, inputs, stack)
                {
                    Name = "period_" + selector.Name, Bounds = bounds, TabIndex = selector.TabIndex,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                if (table != null)
                {
                    field.Height = field.MinimumFieldHeight; table.Controls.Add(field, column, row);
                    table.SetColumnSpan(field, span); table.SetRowSpan(field, rowSpan);
                }
                else
                {
                    parent.Controls.Add(field); parent.Controls.SetChildIndex(field, Math.Min(index, parent.Controls.Count - 1));
                }
                PetroXDpi.RegisterCompositeField(field, caption, inputs, parent, original);
                field.ApplyPreferences();
                field.RefreshPeriod();
            }
            finally { parent.ResumeLayout(true); }
        }
    }

    public sealed class PetroXPeriodField : PetroXLabeledField
    {
        internal const int ReceiptArrowWidth = 23;
        internal const int ReceiptTextInset = 4;
        private readonly ComboBox selector;
        private readonly DateTimePicker[] dates;
        private bool refreshing, receiptAppearance;
        internal bool HasReceiptAppearance => receiptAppearance;
        internal int InputGap => receiptAppearance ? RecordFormLayout.VoucherPixels(4) : 1;

        internal void UseReceiptAppearance()
        {
            receiptAppearance = true;
            selector.RightToLeft = RightToLeft.Yes;
            PetroXCompactFields.ConfigureReceiptFilterInput(selector);
            foreach (var date in dates) PetroXCompactFields.ConfigureReceiptFilterInput(date);
            RefreshPeriod();
        }
        internal Size MeasurePeriod(bool stacked)
        {
            var widths = Inputs.Where(IsLocallyVisible).Select(PreferredInputWidth).ToArray();
            int width = PreferredLabelWidth + 2 + (stacked ? widths.DefaultIfEmpty().Max() : widths.Sum() + Math.Max(0, widths.Length - 1) * InputGap);
            return new Size(width, MeasureFieldHeight(stacked));
        }

        internal PetroXPeriodField(Control label, IEnumerable<Control> inputs, bool stack) : base(label, inputs, true)
        {
            StackInputs = stack;
            selector = Inputs.OfType<ComboBox>().Single();
            dates = Inputs.OfType<DateTimePicker>().ToArray();
            selector.SelectedIndexChanged += delegate { RefreshPeriod(); };
            selector.SelectedValueChanged += delegate { RefreshPeriod(); };
            selector.DataSourceChanged += delegate { RefreshPeriod(); };
            selector.DisplayMemberChanged += delegate { RefreshPeriod(); };
            foreach (Control input in Inputs)
            {
                input.FontChanged += delegate { RefreshPeriod(); };
                input.PaddingChanged += delegate { RefreshPeriod(); };
                input.VisibleChanged += delegate { RefreshPeriod(); };
            }
            foreach (var date in dates)
                date.HandleCreated += delegate { RefreshPeriod(); };
            RefreshPeriod();
        }

        protected override int PreferredInputWidth(Control input)
        {
            var combo = input as ComboBox;
            if (combo == null)
                return receiptAppearance ? Math.Max(RecordFormLayout.VoucherPixels(RecordDisplay.FilterDateWidth(PetroXDisplay.Current.DateTime)),
                    ReceiptEditorWidth(input,"88/88/8888")) :
                    Math.Max((int)Math.Ceiling(132 * PetroXDpi.ScaleFactor), PetroXDpi.MinimumInputWidth(input)) + input.Padding.Horizontal;
            if (receiptAppearance)
            {
                string text = string.IsNullOrWhiteSpace(combo.Text) ? "عرض حسب تاريخ" : combo.Text;
                return Math.Max(RecordFormLayout.VoucherPixels(RecordDisplay.FilterModeWidth(PetroXDisplay.Current.ComboBox, text)),
                    ReceiptEditorWidth(combo,text));
            }
            return DropDownWidth(combo);
        }

        private static int ReceiptEditorWidth(Control input, string text)
        {
            var flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            if (input is ComboBox) flags |= TextFormatFlags.RightToLeft;
            using (var graphics = Graphics.FromHwnd(input.IsHandleCreated ? input.Handle : IntPtr.Zero))
                return TextRenderer.MeasureText(graphics,text,input.Font,Size.Empty,flags).Width + input.Padding.Horizontal +
                    RecordFormLayout.VoucherPixels(ReceiptArrowWidth + ReceiptTextInset) + 2;
        }

        private static int DropDownWidth(ComboBox combo)
        {
            int textWidth = TextRenderer.MeasureText("خلال الفترة من", combo.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
            foreach (object item in combo.Items)
                textWidth = Math.Max(textWidth, TextRenderer.MeasureText(combo.GetItemText(item), combo.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width);
            float raster;
            using (Graphics desktop = Graphics.FromHwnd(IntPtr.Zero)) raster = desktop.DpiX;
            return (int)Math.Ceiling((textWidth + SystemInformation.VerticalScrollBarWidth + 8) * PetroXDpi.SystemDpi / raster) + combo.Padding.Horizontal;
        }

        internal void RefreshPeriod()
        {
            if (refreshing || selector == null || dates == null || IsDisposed) return;
            refreshing = true;
            SuspendLayout();
            try
            {
                bool range = string.Equals(Convert.ToString(selector.SelectedValue), "between", StringComparison.OrdinalIgnoreCase) ||
                    selector.GetItemText(selector.SelectedItem).Contains("خلال الفترة");
                for (int index = 0; index < dates.Length; index++)
                {
                    dates[index].Format = DateTimePickerFormat.Custom;
                    dates[index].CustomFormat = "dd/MM/yyyy";
                    dates[index].Visible = index == 0 || range;
                }
                LabelWidth = PreferredLabelWidth;
                Size size = MeasurePeriod(StackInputs);
                int width = size.Width;
                if (MinimumSize != size || MaximumSize.Width != width)
                {
                    MinimumSize = Size.Empty;
                    MaximumSize = new Size(width, 0);
                    MinimumSize = size;
                }
                if (Size != size) Size = size;
                selector.DropDownWidth = Math.Max(PreferredInputWidth(selector), DropDownWidth(selector));
                LayoutField();
            }
            finally { ResumeLayout(false); refreshing = false; }
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            RefreshPeriod();
            base.OnLayout(e);
        }

        public override Size GetPreferredSize(Size proposedSize)
        { return selector == null ? base.GetPreferredSize(proposedSize) : MeasurePeriod(StackInputs); }
    }
}
