using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using dataAcess.Presentation;
using DevComponents.DotNetBar;
using Padding = System.Windows.Forms.Padding;

namespace Station_System
{
    /// <summary>A reusable field that owns one caption and the original native editor controls.</summary>
    public partial class PetroXLabeledField : UserControl
    {
        private readonly List<Control> inputs;
        private readonly Dictionary<Control, int> widthWeights = new Dictionary<Control, int>();
        private readonly Dictionary<Control, bool> localVisibility = new Dictionary<Control, bool>();
        private readonly Dictionary<Control, Font> ownedFonts = new Dictionary<Control, Font>();
        private readonly Dictionary<Control, FontStyle> originalInputStyles = new Dictionary<Control, FontStyle>();
        private readonly Dictionary<Control, float> originalInputHeights = new Dictionary<Control, float>();
        private readonly Control editorHost;
        private readonly float originalHostHeight;
        private readonly CaptionPainter captionPainter;
        private static readonly MethodInfo getState = typeof(Control).GetMethod("GetState", BindingFlags.NonPublic | BindingFlags.Instance);
        private DisplayPreferences preferences;
        private DisplayPreferences appliedPreferences;
        private static float cachedCaptionScale;
        private static int cachedCaptionDpi;
        private bool arranging, applyingStyle, labelOnRight = true, standardVoucherMetrics;
        private int labelWidth = 100;
        private Rectangle labelSegment;
        private readonly Dictionary<Control, Rectangle> inputSegments = new Dictionary<Control, Rectangle>();

        [Browsable(false)] public Control LabelControl { get; private set; }
        [Browsable(false)] public Control InputControl => inputs[0];
        [Browsable(false)] public IReadOnlyList<Control> Inputs => inputs.AsReadOnly();
        [Browsable(false)] public Control EditorHost => editorHost;
        [Category("Label")] public Font LabelFont { get { return LabelControl.Font; } set { PetroXDisplay.SetControlFont(LabelControl, value); } }
        [Category("Label")] public Color LabelForeColor { get { return LabelControl.ForeColor; } set { LabelControl.ForeColor = value; } }
        [Category("Label")] public Color LabelBackColor { get { return LabelControl.BackColor; } set { LabelControl.BackColor = value; } }
        public string Caption { get { return LabelControl == null ? base.Text : LabelControl.Text; } set { if (LabelControl != null) LabelControl.Text = value; base.Text = value; } }
        [Browsable(true)] public override string Text { get { return Caption; } set { Caption = value; } }
        public int LabelWidth { get { return labelWidth; } set { int next = Math.Max(0, value); if (labelWidth == next) return; labelWidth = next; LayoutField(); } }
        public bool LabelOnRight { get { return labelOnRight; } set { if (labelOnRight == value) return; labelOnRight = value; LayoutField(); } }
        internal DisplayPreferences Style => preferences ?? PetroXDisplay.Current;
        internal bool StackInputs { get; set; }
        private bool HasCaptionAction => RecordFormLayout.IsAction(LabelControl);

        public PetroXLabeledField() : this(new TextBox()) { }
        protected PetroXLabeledField(Control input) : this(new Label { Name = "fieldLabel", Text = "الحقل" }, new[] { input }, true) { }
        internal PetroXLabeledField(Control label, IEnumerable<Control> nativeInputs, bool labelOnRight = true)
            : this(label, nativeInputs, labelOnRight, null) { }
        internal PetroXLabeledField(Control label, IEnumerable<Control> nativeInputs, bool labelOnRight, Control editorHost)
        {
            if (label == null) throw new ArgumentNullException(nameof(label));
            inputs = nativeInputs == null ? null : nativeInputs.Distinct().ToList();
            if (inputs == null || inputs.Count == 0 || inputs.Any(input => input == null)) throw new ArgumentException("A field requires a native input.", nameof(nativeInputs));
            if (editorHost != null && !inputs.All(editorHost.Contains)) throw new ArgumentException("The editor host must contain every native input.", nameof(editorHost));
            this.editorHost = editorHost;
            originalHostHeight = editorHost == null ? 0 : Math.Max(1, PetroXDpi.OriginalBounds(editorHost).Height) / PetroXDisplay.DesignScaleFactor(editorHost);
            arranging = true;
            LabelControl = label;
            this.labelOnRight = labelOnRight;
            Name = "petroXField_" + (string.IsNullOrWhiteSpace(label.Name) ? inputs[0].Name : label.Name);
            AutoScaleMode = AutoScaleMode.None;
            TabStop = false;
            TabIndex = inputs.Min(input => input.TabIndex);
            Control originalParent = label.Parent ?? inputs[0].Parent;
            RightToLeft = originalParent == null ? RightToLeft.Yes : originalParent.RightToLeft;
            if (originalParent != null) BindingContext = originalParent.BindingContext;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(360, 30);
            foreach (Control input in inputs)
            {
                widthWeights[input] = Math.Max(1, input.Width);
                originalInputStyles[input] = PetroXDisplay.OriginalInputFontStyle(input) & FontStyle.Bold;
                originalInputHeights[input] = Math.Max(1, PetroXDpi.OriginalBounds(input).Height) / PetroXDisplay.DesignScaleFactor(input);
            }
            foreach (Control child in new[] { label }.Concat(editorHost == null ? (IEnumerable<Control>)inputs : new[] { editorHost }))
            {
                localVisibility[child] = IsLocallyVisible(child);
                child.Dock = DockStyle.None;
                child.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                if (child == label) { child.MinimumSize = Size.Empty; child.MaximumSize = Size.Empty; }
                PetroXCompactFields.AddToFieldHost(this, child);
            }
            foreach (Control child in new[] { label }.Concat(inputs).Concat(editorHost == null ? Enumerable.Empty<Control>() : new[] { editorHost }).Distinct())
            {
                localVisibility[child] = IsLocallyVisible(child);
                child.VisibleChanged += LeafVisibilityChanged;
                child.EnabledChanged += LeafAppearanceChanged;
                child.FontChanged += LeafMetricsChanged;
                child.BackColorChanged += LeafAppearanceChanged;
                child.ForeColorChanged += LeafAppearanceChanged;
            }
            label.TextChanged += LeafMetricsChanged;
            if (label is Label standard) standard.AutoSize = false;
            if (!HasCaptionAction) captionPainter = new CaptionPainter(this, label);
            arranging = false;
            ApplyPreferences(PetroXDisplay.Current);
            SynchronizeVisibility();
        }

        internal int PreferredLabelWidth
        {
            get
            {
                if (!IsLocallyVisible(LabelControl)) return 0;
                int text = TextRenderer.MeasureText(LabelControl.Text, LabelControl.Font, Size.Empty,
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width;
                if (HasCaptionAction) text += LabelControl.Font.Height + 20;
                return (int)Math.Ceiling(text * CaptionScale) + LabelControl.Padding.Horizontal + 2;
            }
        }
        internal int MinimumFieldHeight => MeasureFieldHeight(StackInputs);
        protected int MeasureFieldHeight(bool stackInputs)
        {
            if (standardVoucherMetrics && !stackInputs && editorHost == null)
            {
                var prefs = PetroXDisplay.Current;
                var style = InputControl is DateTimePicker ? prefs.DateTime : InputControl is ComboBox ? prefs.ComboBox : prefs.TextBox;
                return RecordFormLayout.VoucherPixels(RecordDisplay.FieldHeight(prefs.Label,style));
            }
            int height = (int)Math.Ceiling(LabelControl.Font.Height * CaptionScale) + LabelControl.Padding.Vertical;
            if (stackInputs) return Math.Max((int)Math.Ceiling(18 * PetroXDisplay.DesignScaleFactor(this)), inputs.Where(IsLocallyVisible).Sum(input => NativeInputHeight(input) + input.Padding.Vertical + 1) + 1);
            foreach (Control input in inputs)
            {
                int native = NativeInputHeight(input);
                height = Math.Max(height, Math.Max(native, (int)Math.Ceiling(input.Font.Height * CaptionScale)) + input.Padding.Vertical);
            }
            if (editorHost != null)
            {
                int hostHeight = 0;
                foreach (Control child in editorHost.Controls)
                {
                    int natural = inputs.Contains(child) ? NativeInputHeight(child) + child.Padding.Vertical
                        : child is ButtonBase ? child.GetPreferredSize(Size.Empty).Height
                        : (int)Math.Ceiling(child.Font.Height * CaptionScale) + child.Padding.Vertical + 2;
                    hostHeight = Math.Max(hostHeight, natural + child.Margin.Vertical);
                }
                height = Math.Max(height, hostHeight + InputControl.Padding.Vertical);
            }
            float scale = PetroXDisplay.DesignScaleFactor(this);
            return Math.Max((int)Math.Ceiling(18 * scale), height + (int)Math.Ceiling(2 * scale));
        }
        private int NativeInputHeight(Control input)
        {
            if (input is ComboBox combo) return Math.Max(combo.PreferredHeight, combo.MinimumSize.Height);
            if (input is TextBoxBase text) return text.Multiline ? Math.Max((int)Math.Ceiling(originalInputHeights[input] * PetroXDisplay.DesignScaleFactor(input)), text.MinimumSize.Height)
                : Math.Max(text.PreferredHeight, text.MinimumSize.Height);
            if (input is DateTimePicker date) return Math.Max(date.PreferredHeight, date.MinimumSize.Height);
            if (input is NumericUpDown) return (int)Math.Ceiling(input.Font.Height * CaptionScale + 2 * PetroXDisplay.DesignScaleFactor(input));
            return (int)Math.Ceiling(input.Font.Height * CaptionScale);
        }
        private static float CaptionScale
        {
            get
            {
                int dpi = PetroXDpi.SystemDpi;
                if (cachedCaptionScale > 0 && cachedCaptionDpi == dpi) return cachedCaptionScale;
                using (Graphics desktop = Graphics.FromHwnd(IntPtr.Zero)) cachedCaptionScale = Math.Max(1f, dpi / desktop.DpiX);
                cachedCaptionDpi = dpi;
                return cachedCaptionScale;
            }
        }

        /// <summary>Reapplies the global theme, replacing per-field caption font and color overrides.</summary>
        public void ApplyPreferences() { ApplyPreferences(RecordFormLayout.IsInstalled(FindForm()) ? RecordNativeStyle.Palette(PetroXDisplay.Current) : PetroXDisplay.Current); }
        internal void ApplyPreferences(DisplayPreferences value)
        {
            if (value == null || IsDisposed || applyingStyle) return;
            if (RecordFormLayout.IsInstalled(FindForm()) && !PetroXDisplay.Excluded(this))
                value = RecordNativeStyle.Palette(PetroXDisplay.Current);
            bool captionStyleMatches = HasCaptionAction ? LabelControl.Font.Equals(InputControl.Font) : LeafStyleMatches(LabelControl, value.Label);
            if (SamePresentation(appliedPreferences, value) && captionStyleMatches &&
                inputs.All(input => LeafStyleMatches(input, InputStyle(input, value))))
            { preferences = value; LayoutField(); return; }
            applyingStyle = true;
            SuspendLayout();
            try
            {
                preferences = value;
                if (!HasCaptionAction) ApplyLeafStyle(LabelControl, value.Label);
                foreach (Control input in inputs)
                {
                    ApplyLeafStyle(input, InputStyle(input, value));
                    PetroXCompactFields.ConfigureCompositeInput(input);
                    if (input is ComboBox combo) PetroXDpi.RefreshComboHeight(combo);
                    if (input is TextBoxBase text) PetroXDpi.RefreshTextHeight(text);
                }
                if (HasCaptionAction)
                    PetroXDisplay.SetControlFont(LabelControl, PetroXDisplay.StyleFont(InputStyle(InputControl, value), InputControl.Font.Style, InputControl));
                var labelMargin = value.Label.GetMargin(PetroXDisplay.DesignScaleFactor(LabelControl));
                var margins = inputs.Select(input => InputStyle(input, value).GetMargin(PetroXDisplay.DesignScaleFactor(input))).Concat(new[] { labelMargin }).ToArray();
                Margin = new Padding(margins.Max(margin => margin.Left), margins.Max(margin => margin.Top),
                    margins.Max(margin => margin.Right), margins.Max(margin => margin.Bottom));
                BackColor = Color.FromArgb(InputStyle(InputControl, value).BackArgb);
                if (currencyLabel != null)
                {
                    currencyLabel.Font=LabelControl.Font; currencyLabel.BackColor=LabelControl.BackColor;
                    currencyLabel.ForeColor=LabelControl.ForeColor;
                }
                ContentAlignment alignment = Alignment(value.FieldLabelAlignment);
                if (LabelControl is Label label) label.TextAlign = alignment;
                else if (LabelControl is LabelX labelX) { labelX.TextAlignment = alignment == ContentAlignment.MiddleLeft ? StringAlignment.Near : alignment == ContentAlignment.MiddleRight ? StringAlignment.Far : StringAlignment.Center; labelX.TextLineAlignment = StringAlignment.Center; }
                captionPainter?.Attach();
                appliedPreferences = value.Clone();
            }
            finally { ResumeLayout(false); applyingStyle = false; }
            LayoutField();
            Invalidate(); LabelControl.Invalidate();
        }
        private bool LeafStyleMatches(Control control, DisplayStyle style)
        {
            Font font;
            if (!ownedFonts.TryGetValue(control, out font) || !control.Font.Equals(font) || control.ForeColor.ToArgb() != style.ForeArgb ||
                control.Margin != style.GetMargin(PetroXDisplay.DesignScaleFactor(control)) || control.Padding != style.GetPadding(PetroXDisplay.DesignScaleFactor(control))) return false;
            return control.Focused || control != LabelControl && PetroXDisplay.HasSemanticInputBackground(control) || control.BackColor.ToArgb() == style.BackArgb;
        }
        private static bool SamePresentation(DisplayPreferences left, DisplayPreferences right)
        {
            return left != null && left.FieldBorderArgb == right.FieldBorderArgb && left.FieldLabelAlignment == right.FieldLabelAlignment &&
                SameStyle(left.Label, right.Label) && SameStyle(left.TextBox, right.TextBox) &&
                SameStyle(left.ComboBox, right.ComboBox) && SameStyle(left.DateTime, right.DateTime);
        }
        private static bool SameStyle(DisplayStyle left, DisplayStyle right)
        {
            return left.FontFamily == right.FontFamily && left.FontSize == right.FontSize && left.FontStyle == right.FontStyle &&
                left.ForeArgb == right.ForeArgb && left.BackArgb == right.BackArgb && left.MarginLeft == right.MarginLeft &&
                left.MarginTop == right.MarginTop && left.MarginRight == right.MarginRight && left.MarginBottom == right.MarginBottom &&
                left.PaddingLeft == right.PaddingLeft && left.PaddingTop == right.PaddingTop && left.PaddingRight == right.PaddingRight && left.PaddingBottom == right.PaddingBottom;
        }
        private void ApplyLeafStyle(Control control, DisplayStyle style)
        {
            Font previous;
            ownedFonts.TryGetValue(control, out previous);
            FontStyle extra; originalInputStyles.TryGetValue(control, out extra);
            FontStyle effective = style.FontStyle | extra;
            float pointSize = style.FontSize * PetroXDpi.PointScale * PetroXDisplay.DesignPercentFactor(control);
            if (previous == null || previous.FontFamily.Name != style.FontFamily || Math.Abs(previous.SizeInPoints - pointSize) > .001f || previous.Style != effective)
            {
                Font font = style.CreateFont(extra, pointSize);
                PetroXDisplay.SetControlFont(control, font);
                ownedFonts[control] = font;
                if (previous != null) previous.Dispose();
            }
            control.ForeColor = Color.FromArgb(style.ForeArgb);
            if (!control.Focused && (control == LabelControl || !PetroXDisplay.HasSemanticInputBackground(control))) control.BackColor = Color.FromArgb(style.BackArgb);
            float scale = PetroXDisplay.DesignScaleFactor(control);
            control.Margin = style.GetMargin(scale);
            control.Padding = style.GetPadding(scale);
        }
        internal static DisplayStyle InputStyle(Control input, DisplayPreferences value)
        {
            if (input is ComboBox && input.Parent is PetroXPeriodField period && period.HasReceiptAppearance)
            {
                var style = value.ComboBox.Clone();
                style.FontSize *= 12f / 13f;
                style.FontStyle = FontStyle.Bold;
                style.BackArgb = Color.FromArgb(205,225,250).ToArgb();
                return style;
            }
            return input is ComboBox ? value.ComboBox : input is DateTimePicker ? value.DateTime : value.TextBox;
        }
        private ContentAlignment Alignment(FieldLabelAlignment alignment)
        { return alignment == FieldLabelAlignment.Center ? ContentAlignment.MiddleCenter : alignment == FieldLabelAlignment.Right ? ContentAlignment.MiddleRight : alignment == FieldLabelAlignment.Left ? ContentAlignment.MiddleLeft : LabelOnRight ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleRight; }

        protected virtual int PreferredInputWidth(Control input) { return 0; }

        public void LayoutField()
        {
            if (arranging || applyingStyle || LabelControl == null || IsDisposed) return;
            arranging = true;
            bool changed = false;
            try
            {
                var periodField = this as PetroXPeriodField;
                bool fillPeriod = periodField?.FillWidth == true;
                if (fillPeriod) StackInputs = ClientSize.Width < periodField.MeasurePeriod(false).Width;
                int actualLabelWidth = IsLocallyVisible(LabelControl) ? Math.Min(labelWidth, Math.Max(0, ClientSize.Width - 18)) : 0;
                Rectangle content = new Rectangle(1, 1, Math.Max(0, ClientSize.Width - 2), Math.Max(0, ClientSize.Height - 2));
                Rectangle nextLabelSegment = LabelOnRight ? new Rectangle(content.Right - actualLabelWidth, content.Top, actualLabelWidth, content.Height)
                    : new Rectangle(content.Left, content.Top, actualLabelWidth, content.Height);
                if (labelSegment != nextLabelSegment) { labelSegment = nextLabelSegment; changed = true; }
                Rectangle caption = labelSegment;
                if (caption.Width > 0) { if (LabelOnRight) caption.X++; caption.Width = Math.Max(0, caption.Width - 1); }
                if (LabelControl.Bounds != caption) { LabelControl.Bounds = caption; changed = true; }
                Rectangle entry = LabelOnRight ? Rectangle.FromLTRB(content.Left, content.Top, labelSegment.Left, content.Bottom)
                    : Rectangle.FromLTRB(labelSegment.Right, content.Top, content.Right, content.Bottom);
                var visible = inputs.Where(IsLocallyVisible).ToArray();
                if (StackInputs)
                {
                    inputSegments.Clear();
                    int top = entry.Top;
                    foreach (Control input in visible)
                    {
                        int height = NativeInputHeight(input) + input.Padding.Vertical;
                        var segment = new Rectangle(entry.Left, top, entry.Width, height);
                        inputSegments[input] = segment;
                        Padding inset = input.Padding;
                        input.Bounds = NativeFieldPin.Reserve(input,new Rectangle(segment.Left + inset.Left, segment.Top + inset.Top,
                            Math.Max(1, segment.Width - inset.Horizontal), Math.Max(1, height - inset.Vertical)));
                        top += height + 1;
                    }
                    Invalidate();
                    return;
                }
                if (editorHost != null)
                {
                    if (inputSegments.Count != 1 || !inputSegments.ContainsKey(InputControl) || inputSegments[InputControl] != entry)
                    { inputSegments.Clear(); inputSegments[InputControl] = entry; changed = true; }
                    Padding inset = InputControl.Padding;
                    Rectangle hostBounds = Rectangle.FromLTRB(entry.Left + inset.Left, entry.Top + inset.Top,
                        Math.Max(entry.Left + inset.Left + 1, entry.Right - inset.Right), Math.Max(entry.Top + inset.Top + 1, entry.Bottom - inset.Bottom));
                    foreach(var input in visible) hostBounds=NativeFieldPin.Reserve(input,hostBounds);
                    if (editorHost.Bounds != hostBounds) { editorHost.Bounds = hostBounds; changed = true; }
                    editorHost.BackColor = InputControl.BackColor;
                    if (changed) { Invalidate(); LabelControl.Invalidate(); }
                    return;
                }
                int totalWeight = visible.Sum(input => widthWeights[input]);
                bool splitCurrency = receiptVoucherStyle && voucherCurrency != null && visible.Length == 2 && visible[1] == voucherCurrency;
                int gap = splitCurrency ? RecordFormLayout.VoucherPixels(VoucherLayout.AmountRowGap) :
                    this is PetroXPeriodField period ? period.InputGap : 1;
                int usable = Math.Max(0, entry.Width - Math.Max(0, visible.Length - 1) * gap);
                var spans = new int[visible.Length];
                int assigned = 0;
                for (int index = 0; index < visible.Length; index++)
                {
                    int preferred = PreferredInputWidth(visible[index]);
                    spans[index] = preferred > 0 ? preferred : index == visible.Length - 1 ? Math.Max(0, usable - assigned)
                        : Math.Max(0, (int)Math.Round(usable * widthWeights[visible[index]] / (double)Math.Max(1, totalWeight)));
                    assigned += spans[index];
                }
                if (visible.Length > 0 && fillPeriod)
                    spans[0] = Math.Max(0, usable - (assigned - spans[0]));
                if (voucherCurrency != null && visible.Length == 2 && visible[1] == voucherCurrency)
                {
                    int currencyInsets = splitCurrency ? VoucherCurrencyCaptionWidth + voucherCurrency.Padding.Left + 2 : 0;
                    spans[1] = splitCurrency ? Math.Min(usable, Math.Max(0, (usable + currencyInsets - InputControl.Padding.Horizontal) / 2)) :
                        Math.Min(usable/2, Math.Max(usable*36/100, TextRenderer.MeasureText("العملة  يمني",LabelControl.Font).Width+30));
                    spans[0] = usable-spans[1];
                }
                for (int index = 0; index < visible.Length; index++)
                {
                    if (!(visible[index] is DateTimePicker) || fillPeriod || receiptVoucherStyle && this is PetroXPeriodField) continue;
                    int minimum = PetroXDpi.MinimumInputWidth(visible[index]) + visible[index].Padding.Horizontal;
                    int needed = Math.Max(0, minimum - spans[index]);
                    for (int donor = 0; donor < visible.Length && needed > 0; donor++)
                    {
                        if (donor == index) continue;
                        int donorMinimum = visible[donor] is DateTimePicker ? PetroXDpi.MinimumInputWidth(visible[donor]) + visible[donor].Padding.Horizontal : 1;
                        int moved = Math.Min(needed, Math.Max(0, spans[donor] - donorMinimum));
                        spans[donor] -= moved; spans[index] += moved; needed -= moved;
                    }
                }
                int cursor = LabelOnRight ? entry.Right : entry.Left;
                var nextSegments = new Dictionary<Control, Rectangle>();
                for (int index = 0; index < visible.Length; index++)
                {
                    Control input = visible[index];
                    int span = PreferredInputWidth(input) > 0 ? spans[index] : index == visible.Length - 1 ? LabelOnRight ? cursor - entry.Left : entry.Right - cursor : spans[index];
                    span = Math.Max(0, span);
                    Rectangle segment = LabelOnRight ? new Rectangle(cursor - span, entry.Top, span, entry.Height) : new Rectangle(cursor, entry.Top, span, entry.Height);
                    nextSegments[input] = segment;
                    Padding inset = input.Padding;
                    Rectangle native = Rectangle.FromLTRB(segment.Left + inset.Left, segment.Top + inset.Top,
                        Math.Max(segment.Left + inset.Left, segment.Right - inset.Right), Math.Max(segment.Top + inset.Top, segment.Bottom - inset.Bottom));
                    native = NativeFieldPin.Reserve(input,native);
                    if (voucherCurrency != null && input == voucherCurrency)
                    {
                        int preferred = splitCurrency ? VoucherCurrencyCaptionWidth : TextRenderer.MeasureText(currencyLabel.Text,LabelControl.Font).Width+5;
                        int cap = Math.Min(Math.Max(0,native.Width-28), preferred);
                        int captionEdge = splitCurrency ? segment.Right : native.Right;
                        currencyLabel.SetBounds(captionEdge-cap, segment.Top, cap, segment.Height);
                        native.Width=Math.Max(1,currencyLabel.Left-native.Left-2);
                    }
                    if (accountSearch != null && input == InputControl)
                    {
                        int edge=Math.Min(segment.Height,Math.Max(0,native.Width-28));
                        accountSearch.SetBounds(native.Left,segment.Top,edge,segment.Height);
                        native.X+=edge;native.Width=Math.Max(1,native.Width-edge);
                    }
                    int availableTop = native.Top, availableHeight = native.Height;
                    int targetHeight = input is TextBoxBase multiline && multiline.Multiline ? native.Height : Math.Min(native.Height, NativeInputHeight(input));
                    native.Y += Math.Max(0, (native.Height - targetHeight) / 2); native.Height = Math.Max(1, targetHeight); native.Width = Math.Max(1, native.Width);
                    if (input.Bounds != native)
                    {
                        if (standardVoucherMetrics) PetroXCompactFields.ArrangeStandardInput(input,native);
                        else input.Bounds = native;
                        changed = true;
                    }
                    // Native date/combo windows can clamp a requested height.
                    // Center the height Windows actually accepted.
                    int acceptedTop = availableTop + Math.Max(0, (availableHeight - input.Height) / 2);
                    if (input.Top != acceptedTop) { input.Top = acceptedTop; changed = true; }
                    cursor = LabelOnRight ? segment.Left - gap : segment.Right + gap;
                }
                if (inputSegments.Count != nextSegments.Count || nextSegments.Any(pair => !inputSegments.ContainsKey(pair.Key) || inputSegments[pair.Key] != pair.Value))
                { inputSegments.Clear(); foreach (var pair in nextSegments) inputSegments.Add(pair.Key, pair.Value); changed = true; }
            }
            finally { arranging = false; }
            if (changed) { Invalidate(); LabelControl.Invalidate(); }
        }
        protected override void OnLayout(LayoutEventArgs e) { base.OnLayout(e); LayoutField(); }
        public override Size GetPreferredSize(Size proposedSize)
        { return LabelControl == null ? base.GetPreferredSize(proposedSize) : new Size(Math.Max(18, proposedSize.Width > 0 ? proposedSize.Width : Width), MinimumFieldHeight); }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (LabelControl == null || preferences == null || Width < 2 || Height < 2) return;
            if(voucherStyle)
            {
                e.Graphics.Clear(RecordFormLayout.Paper);
                e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                foreach(var pair in inputSegments)
                {
                    var box=pair.Value;
                    if(pair.Key==voucherCurrency && currencyLabel!=null)box.Width=Math.Max(1,currencyLabel.Left-box.Left);
                    box.Inflate(1,1);
                    if (receiptVoucherStyle && this is PetroXPeriodField && pair.Key is ComboBox)
                        PaintVoucherPart(e.Graphics,box,Color.FromArgb(213,229,252),Color.FromArgb(200,223,253),false);
                    else
                        PaintVoucherPart(e.Graphics,box,Color.FromArgb(245,248,255),Color.FromArgb(252,253,255),true);
                }
                return;
            }
            foreach (var segment in inputSegments)
                using (var brush = new SolidBrush(segment.Key.BackColor)) e.Graphics.FillRectangle(brush, segment.Value);
            if (labelSegment.Width > 0)
                using (var brush = new SolidBrush(CaptionBackground())) e.Graphics.FillRectangle(brush, labelSegment);
            using (var pen = new Pen(Color.FromArgb(preferences.FieldBorderArgb)))
            {
                if (RecordFormLayout.IsInstalled(FindForm()))
                {
                    e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    using(var path=RecordFormLayout.Round(ClientRectangle,4))e.Graphics.DrawPath(pen,path);
                }
                else e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
                if (labelSegment.Width > 0) e.Graphics.DrawLine(pen, LabelOnRight ? labelSegment.Left : labelSegment.Right, 0,
                    LabelOnRight ? labelSegment.Left : labelSegment.Right, Height - 1);
                foreach (var segment in inputSegments.Values.Skip(1)) e.Graphics.DrawLine(pen, LabelOnRight ? segment.Right : segment.Left, 0, LabelOnRight ? segment.Right : segment.Left, Height - 1);
            }
        }
        protected static bool IsLocallyVisible(Control control)
        {
            if (control == null || control.IsDisposed) return false;
            return getState == null ? control.Visible || control.Parent != null && !control.Parent.Visible : (bool)getState.Invoke(control, new object[] { 2 });
        }
        private void SynchronizeVisibility() { Visible = inputs.Any(IsLocallyVisible) && (editorHost == null || IsLocallyVisible(editorHost)); LayoutField(); }
        private void LeafVisibilityChanged(object sender, EventArgs e)
        {
            var child = (Control)sender; bool current = IsLocallyVisible(child);
            if (localVisibility[child] == current) return;
            localVisibility[child] = current; SynchronizeVisibility();
        }
        private void LeafAppearanceChanged(object sender, EventArgs e) { Invalidate(); }
        private void LeafMetricsChanged(object sender, EventArgs e) { if (applyingStyle) return; LayoutField(); Parent?.PerformLayout(this, "FieldMetrics"); }
        protected override void Dispose(bool disposing)
        {
            if (disposing) captionPainter?.Detach();
            base.Dispose(disposing);
            if (disposing) { foreach (Font font in ownedFonts.Values) font.Dispose(); ownedFonts.Clear(); }
        }

        private Color CaptionBackground()
        {
            Color caption = LabelControl.BackColor;
            if (caption.A == 255) return caption;
            Color behind = SystemColors.Control;
            for (Control node = this; node != null; node = node.Parent)
                if (node.BackColor.A == 255) { behind = node.BackColor; break; }
            if (caption.A == 0) return behind;
            int alpha = caption.A;
            return Color.FromArgb((caption.R * alpha + behind.R * (255 - alpha)) / 255,
                (caption.G * alpha + behind.G * (255 - alpha)) / 255,
                (caption.B * alpha + behind.B * (255 - alpha)) / 255);
        }

        private sealed class CaptionPainter
        {
            private readonly PetroXLabeledField field;
            private readonly Control label;
            private bool attached;
            internal CaptionPainter(PetroXLabeledField field, Control label)
            {
                this.field = field; this.label = label;
                Attach();
            }
            internal void Attach()
            {
                if (attached || label.IsDisposed) return;
                label.Paint += PaintCaption;
                attached = true;
            }
            internal void Detach()
            {
                if (!attached) return;
                label.Paint -= PaintCaption;
                attached = false;
            }
            private void PaintCaption(object sender, PaintEventArgs args)
            {
                if (field.IsDisposed || label.IsDisposed) return;
                // Use the current paint clip/DC, for both the screen and printing.
                // An alpha-zero brush cannot erase the label's native text, so
                // resolve its visible background before painting one caption.
                if(field.voucherStyle)
                {
                    args.Graphics.Clear(RecordFormLayout.Paper);
                    args.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    PaintVoucherPart(args.Graphics,label.ClientRectangle,Color.FromArgb(213,229,252),Color.FromArgb(200,223,253),false);
                }
                else using (var brush = new SolidBrush(field.CaptionBackground())) args.Graphics.FillRectangle(brush, label.ClientRectangle);
                Padding inset = label.Padding;
                Rectangle text = Rectangle.FromLTRB(inset.Left, inset.Top, Math.Max(inset.Left, label.Width - inset.Right), Math.Max(inset.Top, label.Height - inset.Bottom));
                var alignment = field.voucherStyle ? ContentAlignment.MiddleCenter : field.Alignment(field.Style.FieldLabelAlignment);
                TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping;
                flags |= alignment == ContentAlignment.MiddleLeft ? TextFormatFlags.Left : alignment == ContentAlignment.MiddleRight ? TextFormatFlags.Right : TextFormatFlags.HorizontalCenter;
                if (label.RightToLeft == RightToLeft.Yes) flags |= TextFormatFlags.RightToLeft;
                if(field.InputControl is TextBoxBase memo && memo.Multiline && RecordFormLayout.IsInstalled(field.FindForm()))
                    flags=(flags & ~TextFormatFlags.VerticalCenter)|TextFormatFlags.Top;
                TextRenderer.DrawText(args.Graphics, label.Text, label.Font, text, label.Enabled ? label.ForeColor : SystemColors.GrayText, flags);
            }
        }
    }

    public sealed class PetroXTextField : PetroXLabeledField
    {
        public PetroXTextField() : base(new TextBox { Name = "fieldInput", BorderStyle = BorderStyle.None }) { }
        internal PetroXTextField(Control label, IEnumerable<Control> inputs, bool labelOnRight = true) : base(label, inputs, labelOnRight) { }
        internal PetroXTextField(Control label, IEnumerable<Control> inputs, bool labelOnRight, Control editorHost) : base(label, inputs, labelOnRight, editorHost) { }
        [Browsable(false)] public TextBoxBase Input => (TextBoxBase)InputControl;
    }
    public sealed class PetroXComboField : PetroXLabeledField
    {
        public PetroXComboField() : base(new ComboBox { Name = "fieldInput", DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat }) { }
        internal PetroXComboField(Control label, IEnumerable<Control> inputs, bool labelOnRight = true) : base(label, inputs, labelOnRight) { }
        internal PetroXComboField(Control label, IEnumerable<Control> inputs, bool labelOnRight, Control editorHost) : base(label, inputs, labelOnRight, editorHost) { }
        [Browsable(false)] public ComboBox Input => (ComboBox)InputControl;
    }
    public sealed class PetroXDateField : PetroXLabeledField
    {
        public PetroXDateField() : base(new DateTimePicker { Name = "fieldInput", Format = DateTimePickerFormat.Short }) { }
        internal PetroXDateField(Control label, IEnumerable<Control> inputs, bool labelOnRight = true) : base(label, inputs, labelOnRight) { }
        internal PetroXDateField(Control label, IEnumerable<Control> inputs, bool labelOnRight, Control editorHost) : base(label, inputs, labelOnRight, editorHost) { }
        [Browsable(false)] public DateTimePicker Input => (DateTimePicker)InputControl;
    }
    public sealed class PetroXNumericField : PetroXLabeledField
    {
        public PetroXNumericField() : base(new NumericUpDown { Name = "fieldInput", BorderStyle = BorderStyle.None }) { }
        internal PetroXNumericField(Control label, IEnumerable<Control> inputs, bool labelOnRight = true) : base(label, inputs, labelOnRight) { }
        internal PetroXNumericField(Control label, IEnumerable<Control> inputs, bool labelOnRight, Control editorHost) : base(label, inputs, labelOnRight, editorHost) { }
        [Browsable(false)] public NumericUpDown Input => (NumericUpDown)InputControl;
    }
}
