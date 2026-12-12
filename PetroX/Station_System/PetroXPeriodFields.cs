using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using dataAcess.Presentation;

namespace Station_System
{
    // Keep each existing period selector/date picker, binding and event handler.
    // Their common component owns only the frame and native-editor geometry.
    internal static class PetroXPeriodFields
    {
        internal static void Apply(Control root)
        {
            if (root == null || root.IsDisposed || PetroXDisplay.Excluded(root) || root is PetroXLabeledField) return;
            Form owner = root as Form ?? root.FindForm();
            bool report = RecordFormLayout.IsReport(owner);
            foreach (ComboBox selector in root.Controls.OfType<ComboBox>().Where(IsPeriodSelector).Where(selector => !PetroXTitleBarLayout.IsTitleBar(root)).ToArray())
            {
                DateTimePicker[] dates = report ? ReportDates(selector) : AdjacentDates(root, selector);
                if (report)
                {
                    if (dates.Length > 1) PeriodVisibility.Attach(selector, dates);
                }
                else if (dates.Length > 0) Wrap(root, selector, dates);
            }
            foreach (Control child in root.Controls.Cast<Control>().ToArray()) Apply(child);
        }
        internal static bool IsPeriodSelector(ComboBox selector)
        {
            return IsPeriodSelectorName(selector.Name);
        }

        internal static bool IsPeriodSelectorName(string name)
        {
            name = (name ?? "").Replace("_", "");
            return name.StartsWith("cmbShowType", StringComparison.OrdinalIgnoreCase) || name.Equals("cmbShow", StringComparison.OrdinalIgnoreCase) ||
                name.Equals("cmbShowBy", StringComparison.OrdinalIgnoreCase) || name.Equals("cmbOneShowType", StringComparison.OrdinalIgnoreCase) ||
                name.Equals("cmbPeriod", StringComparison.OrdinalIgnoreCase);
        }

        internal static DateTimePicker[] ReportDates(ComboBox selector)
        {
            var field = selector.Parent as PetroXLabeledField;
            if (field != null && field.Inputs.OfType<DateTimePicker>().Any())
                return field.Inputs.OfType<DateTimePicker>().ToArray();
            for (Control scope = field ?? selector.Parent; scope != null; scope = scope.Parent)
            {
                DateTimePicker[] dates = RecordFormLayout.Descendants(scope).OfType<DateTimePicker>().ToArray();
                var pairs = dates.Select(first => new[] { first, dates.FirstOrDefault(last => last != first && IsEndDate(first, last)) })
                    .Where(pair => pair[1] != null).ToArray();
                if (pairs.Length == 1) return pairs[0];
                if (pairs.Length > 1)
                {
                    string name = selector.Name.Replace("_", "");
                    bool single = name.IndexOf("One", StringComparison.OrdinalIgnoreCase) >= 0;
                    var matched = pairs.Where(pair => (pair[0].Name.IndexOf("One", StringComparison.OrdinalIgnoreCase) >= 0) == single &&
                        (!char.IsDigit(name.Last()) || pair[0].Name.EndsWith(name.Last().ToString(), StringComparison.Ordinal))).ToArray();
                    if (matched.Length == 1) return matched[0];
                    return Array.Empty<DateTimePicker>();
                }
                if (scope is Form || scope is TabPage || scope is DevComponents.DotNetBar.SuperTabControlPanel) break;
            }
            return Array.Empty<DateTimePicker>();
        }

        private static bool IsEndDate(DateTimePicker first, DateTimePicker last)
        {
            string firstName = first.Name.Replace("_", ""), lastName = last.Name.Replace("_", "");
            return lastName.Equals(firstName + "2", StringComparison.OrdinalIgnoreCase) ||
                firstName.StartsWith("dtp", StringComparison.OrdinalIgnoreCase) &&
                lastName.Equals("dtpTo" + firstName.Substring(3), StringComparison.OrdinalIgnoreCase);
        }

        private sealed class PeriodVisibility
        {
            private static readonly ConditionalWeakTable<ComboBox, PeriodVisibility> bindings = new ConditionalWeakTable<ComboBox, PeriodVisibility>();
            private readonly ComboBox selector;
            private readonly DateTimePicker[] dates;
            private bool updating;

            internal static void Attach(ComboBox selector, DateTimePicker[] dates)
            {
                bindings.GetValue(selector, source => new PeriodVisibility(source, dates)).Refresh(null, EventArgs.Empty);
            }

            private PeriodVisibility(ComboBox selector, DateTimePicker[] dates)
            {
                this.selector = selector;
                this.dates = dates;
                selector.SelectedIndexChanged += Refresh;
                selector.SelectedValueChanged += Refresh;
                selector.DataSourceChanged += Refresh;
                selector.TextChanged += Refresh;
                foreach (DateTimePicker date in dates.Skip(1)) date.VisibleChanged += Refresh;
            }

            private void Refresh(object sender, EventArgs args)
            {
                if (updating || selector.IsDisposed) return;
                updating = true;
                try
                {
                    bool range = DateFilterMode.IsRange(selector.SelectedValue, selector.GetItemText(selector.SelectedItem));
                    foreach (DateTimePicker date in dates.Skip(1))
                        if (!date.IsDisposed && RecordFormLayout.LocalVisible(date) != range) date.Visible = range;
                }
                finally { updating = false; }
            }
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
                        (candidate.Name.Replace("_", "").Equals(date.Name.Replace("_", "") + "2", StringComparison.OrdinalIgnoreCase) ||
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
                field.UseReceiptAppearance();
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
        private Size preferredInlineSize;
        internal bool FillWidth { get; }
        internal event EventHandler PeriodSizeChanged;
        internal bool HasReceiptAppearance => receiptAppearance;
        internal bool SizeToWidestMode { get; set; }
        internal int InputGap => receiptAppearance ? RecordFormLayout.VoucherPixels(4) : 1;

        internal void UseReceiptAppearance()
        {
            if (receiptAppearance) return;
            receiptAppearance = true;
            selector.RightToLeft = RightToLeft.Yes;
            PetroXCompactFields.ConfigureReceiptFilterInput(selector);
            foreach (var date in dates) PetroXCompactFields.ConfigureReceiptFilterInput(date);
            RefreshPeriod();
        }
        internal Size MeasurePeriod(bool stacked)
        {
            var widths = Inputs.Where(IsLocallyVisible).Select(PreferredInputWidth).ToArray();
            int caption = FillWidth ? Math.Max(PreferredLabelWidth, LabelWidth) : PreferredLabelWidth;
            int width = caption + 2 + (stacked ? widths.DefaultIfEmpty().Max() : widths.Sum() + Math.Max(0, widths.Length - 1) * InputGap);
            return new Size(width, MeasureFieldHeight(stacked));
        }

        internal PetroXPeriodField(Control label, IEnumerable<Control> inputs, bool stack, bool fillWidth = false) : base(label, inputs, true)
        {
            FillWidth = fillWidth;
            StackInputs = stack;
            selector = Inputs.OfType<ComboBox>().Single();
            dates = Inputs.OfType<DateTimePicker>().ToArray();
            LabelWidth = PreferredLabelWidth;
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
            if (FillWidth)
            {
                if (combo == null)
                    return Math.Max((int)Math.Ceiling(110 * PetroXDisplay.DesignScaleFactor(input)),
                        PetroXDpi.MeasureInputWidth(input, includeSystemIdeal: false)) + input.Padding.Horizontal;
                string example = dates.Length > 1 ? "خلال الفترة من" : "حتى يوم";
                int textWidth = Math.Max(PetroXDpi.TextWidth(combo, example), PetroXDpi.TextWidth(combo));
                foreach (object item in combo.Items)
                    textWidth = Math.Max(textWidth, PetroXDpi.TextWidth(combo, combo.GetItemText(item)));
                return textWidth + SystemInformation.VerticalScrollBarWidth + combo.Padding.Horizontal + 8;
            }
            if (combo == null)
                return receiptAppearance ? Math.Max(RecordFormLayout.VoucherPixels(RecordDisplay.FilterDateWidth(PetroXDisplay.Current.DateTime)),
                    ReceiptEditorWidth(input,"88/88/8888")) :
                    Math.Max((int)Math.Ceiling(132 * PetroXDpi.ScaleFactor), PetroXDpi.MinimumInputWidth(input)) + input.Padding.Horizontal;
            if (receiptAppearance)
            {
                string text = string.IsNullOrWhiteSpace(combo.Text) ? "عرض حسب تاريخ" : combo.Text;
                int ModeWidth(string caption) => Math.Max(
                    RecordFormLayout.VoucherPixels(RecordDisplay.FilterModeWidth(PetroXDisplay.Current.ComboBox, caption)),
                    ReceiptEditorWidth(combo,caption));
                int selectedWidth = ModeWidth(text);
                return SizeToWidestMode
                    ? combo.Items.Cast<object>().Select(item => ModeWidth(combo.GetItemText(item))).DefaultIfEmpty(selectedWidth).Max()
                    : selectedWidth;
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
                bool range = DateFilterMode.IsRange(selector.SelectedValue, selector.GetItemText(selector.SelectedItem));
                for (int index = 0; index < dates.Length; index++)
                {
                    dates[index].Format = DateTimePickerFormat.Custom;
                    dates[index].CustomFormat = "dd/MM/yyyy";
                    dates[index].Visible = index == 0 || range;
                }
                if (FillWidth)
                {
                    Size inline = MeasurePeriod(false);
                    if (preferredInlineSize != inline)
                    {
                        preferredInlineSize = inline;
                        PeriodSizeChanged?.Invoke(this, EventArgs.Empty);
                    }
                }
                else
                {
                    LabelWidth = PreferredLabelWidth;
                    Size size = MeasurePeriod(StackInputs);
                    if (MinimumSize != size || MaximumSize.Width != size.Width)
                    {
                        MinimumSize = Size.Empty;
                        MaximumSize = new Size(size.Width, 0);
                        MinimumSize = size;
                    }
                    if (Size != size) Size = size;
                }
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
        {
            if (selector == null) return base.GetPreferredSize(proposedSize);
            bool stack = FillWidth && proposedSize.Width > 0 ? proposedSize.Width < MeasurePeriod(false).Width : StackInputs;
            return MeasurePeriod(stack);
        }
    }
}
