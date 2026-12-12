using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.PL;
using Padding = System.Windows.Forms.Padding;

namespace Station_System
{
    /// <summary>A single 96-DPI reference for legacy geometry; fonts remain point-sized.</summary>
    internal static class PetroXDpi
    {
        internal const int ReferenceDpi = 96;
        internal const int MinimumSupportedDpi = 96;
        internal const int MaximumSupportedDpi = 192;
        internal static readonly Size MinimumLogicalWorkArea = new Size(1280, 720);
        internal const string Description = "المساحة الموصى بها: 1280 × 720 نقطة عرض فعلية على الأقل، وتكبير ويندوز من 100% إلى 200%. تملأ شاشات القوائم التبويب، ويكون تمرير السجلات داخل الجدول.";

        private sealed class FormState
        {
            internal Panel Content;
            internal Size MinimumContent;
            internal Size ReferenceMinimum;
            internal Size ReferenceCanvas;
            internal float FontScale = 1f;
            internal float AppliedScaleFactor = 1f;
            internal readonly List<Geometry> Baselines = new List<Geometry>();
            internal bool Updating;
            internal bool Metrics;
            internal bool ContentSizedDialog;
        }

        private sealed class Geometry
        {
            internal Control Control;
            internal Control Parent;
            internal DockStyle Dock;
            internal Rectangle Bounds;
            internal Padding Padding, Margin;
            internal Size Minimum, Maximum;
            internal float FontPoints, GridHeaderPoints, GridCellPoints;
            internal float[] Rows, Columns;
            internal int[] ColumnWidths;
        }

        private sealed class PlainLayoutState
        {
            internal bool Updating, Hooked, HasFields;
            internal int MinimumHeight, MinimumWidth;
        }

        private sealed class PlainRow
        {
            internal int OriginalTop;
            internal readonly List<Geometry> Items = new List<Geometry>();
        }

        private sealed class PlainColumn
        {
            internal Rectangle Original;
            internal int Width;
            internal Geometry Caption, Input;
            internal PetroXLabeledField Composite;
            internal PlainBand Band;
            internal readonly List<Geometry> Items = new List<Geometry>();
        }

        private sealed class PlainBand
        {
            internal Rectangle Original;
            internal bool LabelOnRight;
            internal int CaptionWidth, Width, Left, Anchor;
            internal readonly List<PlainColumn> Fields = new List<PlainColumn>();
        }

        private sealed class TableBand
        {
            internal int Start, End, LabelColumn;
            internal readonly List<Control> Labels = new List<Control>();
        }

        private sealed class CompositeGeometry
        {
            internal Rectangle Caption, Input;
            internal bool Stacked;
        }
        private static readonly ConditionalWeakTable<Control, CompositeGeometry> CompositeFields = new ConditionalWeakTable<Control, CompositeGeometry>();

        internal static void RegisterCompositeField(Control wrapper, Control label, IList<Control> inputs, Control originalParent, Rectangle originalBounds)
        {
            if (wrapper == null || label == null || inputs == null || inputs.Count == 0) return;
            CompositeGeometry metadata = CompositeFields.GetValue(wrapper, key => new CompositeGeometry());
            metadata.Caption = OriginalBounds(label);
            metadata.Input = inputs.Select(OriginalBounds).Aggregate(Rectangle.Union);
            metadata.Stacked = Math.Min(metadata.Caption.Bottom, metadata.Input.Bottom) - Math.Max(metadata.Caption.Top, metadata.Input.Top)
                < Math.Min(metadata.Caption.Height, metadata.Input.Height) / 2;
            Form owner = wrapper.FindForm() ?? originalParent?.FindForm(); FormState state;
            if (owner != null && Forms.TryGetValue(owner, out state) && !state.Baselines.Any(item => item.Control == wrapper))
                state.Baselines.Add(new Geometry { Control = wrapper, Parent = wrapper.Parent, Dock = wrapper.Dock, Bounds = originalBounds,
                    Padding = wrapper.Padding, Margin = wrapper.Margin, Minimum = wrapper.MinimumSize, Maximum = wrapper.MaximumSize, FontPoints = wrapper.Font.SizeInPoints });
        }

        private static readonly ConditionalWeakTable<Control, PlainLayoutState> PlainLayouts = new ConditionalWeakTable<Control, PlainLayoutState>();
        private static readonly ConditionalWeakTable<SuperTabControl, object> TabMetricHooks = new ConditionalWeakTable<SuperTabControl, object>();

        private static readonly ConditionalWeakTable<Form, FormState> Forms = new ConditionalWeakTable<Form, FormState>();
        private static bool initialized;
        internal static int SystemDpi { get; private set; } = ReferenceDpi;
        // Captured primary working area and DPI in verification/display-settings/reference/reference.json.
        private static readonly Size ReferenceWorkArea = new Size(1920, 1140);
        private const int CapturedDpi = 120;
        private static float displayScale;
        internal static float ScaleFactor => displayScale > 0f ? displayScale : SystemDpi / (float)ReferenceDpi;
        internal static float PointScale => ScaleFactor * ReferenceDpi / SystemDpi;

        internal static float ScaleForWorkArea(Size workArea) => workArea.Width > 0 && workArea.Height > 0
            ? CapturedDpi / (float)ReferenceDpi * Math.Min(workArea.Width / (float)ReferenceWorkArea.Width,
                workArea.Height / (float)ReferenceWorkArea.Height)
            : CapturedDpi / (float)ReferenceDpi;

        internal static bool RefreshWorkArea(Form shell)
        {
            if (!initialized) return false;
            var screen = shell != null && shell.IsHandleCreated ? Screen.FromControl(shell) : Screen.PrimaryScreen;
            float next = ScaleForWorkArea(screen?.WorkingArea.Size ?? ReferenceWorkArea);
            if (Math.Abs(next - displayScale) < .001f) return false;
            displayScale = next;
            return true;
        }

        internal static void InitializeApplication()
        {
            if (initialized) return;
            initialized = true;
            // Manifest establishes SystemAware before CLR startup. This also covers hosted/test entry points.
            try { SetProcessDPIAware(); } catch (EntryPointNotFoundException) { }
            IntPtr dc = GetDC(IntPtr.Zero);
            if (dc != IntPtr.Zero)
            {
                try { SystemDpi = Math.Max(ReferenceDpi, GetDeviceCaps(dc, 88)); }
                finally { ReleaseDC(IntPtr.Zero, dc); }
            }
            RefreshWorkArea(null);
        }

        internal static Size GetLogicalWorkArea(Control control)
        {
            Rectangle work = Screen.FromControl(control).WorkingArea;
            return new Size((int)(work.Width / ScaleFactor), (int)(work.Height / ScaleFactor));
        }

        private static bool IsDashboard(Control control)
        {
            for (Control parent = control; parent != null; parent = parent.Parent)
                if (parent is dataAcess.Presentation.IRecordPageHost || parent is frm_dashboard || parent.GetType().Name.StartsWith("Dashboard", StringComparison.Ordinal) ||
                    parent.GetType().Name == "frm_login" || parent.GetType().Name == "frmSplash" ||
                    (parent.GetType().FullName ?? "").StartsWith("Microsoft.Reporting.WinForms.", StringComparison.Ordinal)) return true;
            return false;
        }

        internal static void Apply(Control root)
        {
            Form form = root as Form;
            if (form == null || form.IsDisposed || PetroXBrand.IsDesignMode(form) || IsDashboard(form) && !(form is PL.frmDailySalesPayment) || RecordFormLayout.IsInstalled(form) || form is PL.frm_DisplaySettings) return;
            FormState existing;
            if (Forms.TryGetValue(form, out existing))
            {
                float updatedScale = PetroXDisplay.DesignScaleFactor(form);
                if (Math.Abs(existing.AppliedScaleFactor - updatedScale) >= .001f && existing.AppliedScaleFactor > 0f)
                {
                    form.SuspendLayout();
                    try
                    {
                        float ratio = updatedScale / existing.AppliedScaleFactor;
                        form.Scale(new SizeF(ratio, ratio));
                        existing.AppliedScaleFactor = updatedScale;
                        if (existing.Content != null)
                        {
                            existing.Baselines.Clear();
                            CaptureGeometry(existing.Content, existing);
                            existing.ReferenceCanvas = existing.Content.Size;
                        }
                    }
                    finally { form.ResumeLayout(true); }
                    ResizeViewport(form, existing);
                }
                return;
            }
            FormState state = new FormState();
            state.AppliedScaleFactor = PetroXDisplay.DesignScaleFactor(form);
            Forms.Add(form, state);
            bool nativeDpi = form.AutoScaleMode == AutoScaleMode.Dpi;
            Size design;
            bool legacy = PetroXDpiDesignSizes.Sizes.TryGetValue(form.GetType().FullName, out design);
            form.SuspendLayout();
            try
            {
                if (!nativeDpi)
                {
                    form.AutoScaleMode = AutoScaleMode.None;
                    form.AutoScaleDimensions = new SizeF(96f, 96f);
                    if (Math.Abs(state.AppliedScaleFactor - 1f) > .001f) form.Scale(new SizeF(state.AppliedScaleFactor, state.AppliedScaleFactor));
                }
                else if (Math.Abs(PetroXDisplay.DesignPercentFactor(form) - 1f) > .001f)
                    form.Scale(new SizeF(PetroXDisplay.DesignPercentFactor(form), PetroXDisplay.DesignPercentFactor(form)));
                // The shell is responsive; its legacy dialogs/tab pages keep a readable minimum canvas.
                if (legacy && form.GetType().Name != "frm_container" && form.GetType().Name != "frm_DisplaySettings"
                    && form.GetType().Name != "frm_login" && form.GetType().Name != "frmSplash")
                {
                    // Designer dimensions describe the original window, not a minimum
                    // canvas. Only actual compact content may require scrolling.
                    state.MinimumContent = Size.Empty;
                    state.ReferenceMinimum = Size.Empty;
                    form.MinimumSize = Size.Empty;
                    state.ContentSizedDialog = !ContainsGrid(form) &&
                        !RecordFormLayout.Descendants(form).Any(c => c is Microsoft.Reporting.WinForms.ReportViewer);
                    InstallViewport(form, state);
                }
                else if (form.GetType().Name == "frm_container")
                {
                    Rectangle work = Screen.FromControl(form).WorkingArea;
                    Size minimum = ScaleSize(MinimumLogicalWorkArea);
                    form.MinimumSize = new Size(Math.Min(minimum.Width, work.Width), Math.Min(minimum.Height, work.Height));
                }
                ConstrainTopLevelForm(form);
                if (state.Baselines.Count == 0) CaptureGeometry(form, state);
            }
            finally { form.ResumeLayout(true); }
            form.Shown += delegate { ConstrainTopLevelForm(form); ResizeViewport(form, state); };
            form.SizeChanged += delegate { ResizeViewport(form, state); };
            form.ParentChanged += delegate { ResizeViewport(form, state); };
        }

        private static Size ScaleSize(Size value)
        {
            return new Size((int)Math.Ceiling(value.Width * ScaleFactor), (int)Math.Ceiling(value.Height * ScaleFactor));
        }

        private static void InstallViewport(Form form, FormState state)
        {
            Control[] children = form.Controls.Cast<Control>().ToArray();
            if (children.Length == 0) return;
            Size canvas = form.ClientSize;
            Panel content = new Panel
            {
                Name = "petroXDisplayContent", Location = Point.Empty, Size = canvas,
                Anchor = AnchorStyles.Top | AnchorStyles.Left, BackColor = form.BackColor,
                RightToLeft = form.RightToLeft, TabIndex = 0,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            state.Content = content;
            state.ReferenceCanvas = canvas;
            content.SuspendLayout();
            // Controls retain their own docking order, references, event handlers and validation.
            form.Controls.Clear();
            foreach (Control child in children) PetroXCompactFields.AddToFieldHost(content, child);
            form.Controls.Add(content);
            form.AutoScroll = !state.ContentSizedDialog;
            form.AutoScrollMargin = Size.Empty;
            content.ResumeLayout(true);
            ResizeViewport(form, state);
            CaptureGeometry(content, state);
            if (state.ContentSizedDialog)
                foreach (var label in state.Baselines.Select(b => b.Control).OfType<Label>())
                    label.TextChanged += delegate { RefreshMetrics(form); };
        }

        private static void CaptureGeometry(Control root, FormState state)
        {
            foreach (Control child in root.Controls)
            {
                if (child is IDataGridViewEditingControl || IsDashboard(child)) continue;
                Geometry item = new Geometry
                {
                    Control = child, Parent = child.Parent, Dock = child.Dock,
                    Bounds = child.Bounds, Padding = child.Padding, Margin = child.Margin,
                    Minimum = child.MinimumSize, Maximum = child.MaximumSize, FontPoints = child.Font.SizeInPoints
                };
                DataGridView grid = child as DataGridView;
                if (grid != null)
                {
                    item.GridHeaderPoints = (grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font).SizeInPoints;
                    item.GridCellPoints = (grid.DefaultCellStyle.Font ?? grid.Font).SizeInPoints;
                }
                TableLayoutPanel table = child as TableLayoutPanel;
                if (table != null)
                {
                    item.Rows = table.RowStyles.Cast<RowStyle>().Select(r => r.SizeType == SizeType.Absolute ? r.Height : -1f).ToArray();
                    item.Columns = table.ColumnStyles.Cast<ColumnStyle>().Select(c => c.SizeType == SizeType.Absolute ? c.Width : -1f).ToArray();
                    item.ColumnWidths = table.GetColumnWidths();
                }
                state.Baselines.Add(item);
                CaptureGeometry(child, state);
            }
        }

        private static bool HasFontContent(Control control)
        {
            return control is Label || control is TextBoxBase || control is ComboBox || control is DateTimePicker
                || control is DataGridView || control is Button || control is ButtonX || control is PetroXButton
                || control is GroupBox || control.GetType().Name == "LabelX"
                || control is PanelEx && !string.IsNullOrWhiteSpace(control.Text);
        }

        private static Padding ScalePadding(Padding value, float factor)
        {
            return new Padding((int)Math.Round(value.Left * factor), (int)Math.Round(value.Top * factor),
                (int)Math.Round(value.Right * factor), (int)Math.Round(value.Bottom * factor));
        }

        private static Size ScaleSize(Size value, float factor)
        {
            return new Size((int)Math.Ceiling(value.Width * factor), (int)Math.Ceiling(value.Height * factor));
        }

        private static void FitFontCanvas(FormState state)
        {
            if (state.Content == null || state.Content.IsDisposed) return;
            // Font changes affect measured content height, never coordinates,
            // column widths, padding or the whole designer canvas.
            state.FontScale = 1f;
            RefreshTree(state.Content);
            state.Content.PerformLayout();
            state.MinimumContent = MinimumContent(state.Content);
        }

        private static void ResizeViewport(Form form, FormState state)
        {
            if (state.Content == null || state.Content.IsDisposed || state.Updating || form.IsDisposed || RecordFormLayout.IsInstalled(form)) return;
            state.Updating = true;
            try
            {
                if (!form.TopLevel || form.MdiParent != null)
                {
                    // A menu page owns exactly its tab's client area. A scrollable
                    // minimum designer canvas hides actions and steals grid space.
                    form.MinimumSize = Size.Empty;
                    form.AutoScroll = false;
                    form.AutoScrollMinSize = Size.Empty;
                    state.Content.MinimumSize = Size.Empty;
                    state.Content.Location = Point.Empty;
                    state.Content.Dock = DockStyle.Fill;
                    state.Content.Size = form.ClientSize;
                    return;
                }
                if (state.ContentSizedDialog && form.WindowState == FormWindowState.Normal)
                {
                    form.AutoScroll = false;
                    form.AutoScrollMinSize = Size.Empty;
                    state.Content.Dock = DockStyle.Fill;
                    if (!state.MinimumContent.IsEmpty)
                    {
                        // Fill-docked panels do not contribute to their parent's WinForms preferred size.
                        var size = state.Content.GetPreferredSize(Size.Empty);
                        foreach (Control child in state.Content.Controls)
                        {
                            if (child.Dock != DockStyle.Fill || !LocallyVisible(child)) continue;
                            Size preferred = child.GetPreferredSize(Size.Empty);
                            size.Width = Math.Max(size.Width, preferred.Width);
                            size.Height += preferred.Height;
                        }
                        SetDialogClientSize(form, size, DialogWorkArea(form));
                    }
                    return;
                }
                state.Content.Dock = DockStyle.None;
                form.AutoScroll = true;
                // Reserve scrollbar space so both axes remain reachable at the minimum canvas size.
                int width = Math.Max(state.MinimumContent.Width, form.ClientSize.Width);
                int height = Math.Max(state.MinimumContent.Height, form.ClientSize.Height);
                if (width > form.ClientSize.Width) height = Math.Max(state.MinimumContent.Height, form.ClientSize.Height - SystemInformation.HorizontalScrollBarHeight);
                if (height > form.ClientSize.Height) width = Math.Max(state.MinimumContent.Width, form.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
                state.Content.Size = new Size(width, height);
                form.AutoScrollMinSize = width > form.ClientSize.Width || height > form.ClientSize.Height
                    ? state.Content.Size : Size.Empty;
            }
            finally { state.Updating = false; }
        }

        private static void ConstrainTopLevelForm(Form form)
        {
            if (!form.TopLevel || form.IsDisposed || form.WindowState != FormWindowState.Normal) return;
            Rectangle work = Screen.FromControl(form).WorkingArea;
            if (form.MinimumSize.Width > work.Width || form.MinimumSize.Height > work.Height)
                form.MinimumSize = new Size(Math.Min(form.MinimumSize.Width, work.Width), Math.Min(form.MinimumSize.Height, work.Height));
            Size border = form.Size - form.ClientSize;
            Size largestClient = new Size(Math.Max(100, work.Width - border.Width), Math.Max(100, work.Height - border.Height));
            if (form.ClientSize.Width > largestClient.Width || form.ClientSize.Height > largestClient.Height)
                form.ClientSize = new Size(Math.Min(form.ClientSize.Width, largestClient.Width), Math.Min(form.ClientSize.Height, largestClient.Height));
            if (form.IsHandleCreated)
                form.Location = new Point(Math.Max(work.Left, Math.Min(form.Left, work.Right - form.Width)), Math.Max(work.Top, Math.Min(form.Top, work.Bottom - form.Height)));
        }

        internal static Rectangle DialogWorkArea(Form form)
        {
            return Screen.FromControl(form.Visible ? form : form.Owner ?? form).WorkingArea;
        }

        internal static void SetDialogClientSize(Form form, Size desired, Rectangle work)
        {
            Size available = work.Size - (form.Size - form.ClientSize);
            var size = new Size(Math.Max(1, Math.Min(available.Width, desired.Width)),
                Math.Max(1, Math.Min(available.Height, desired.Height)));
            if (form.ClientSize != size) form.ClientSize = size;
            if (form.Visible && !work.Contains(form.Bounds))
                form.Location = new Point(Math.Max(work.Left, Math.Min(form.Left, work.Right - form.Width)),
                    Math.Max(work.Top, Math.Min(form.Top, work.Bottom - form.Height)));
        }

        internal static void RefreshMetrics(Control root)
        {
            if (root == null || root.IsDisposed || IsDashboard(root)) return;
            Form form = root as Form ?? root.FindForm();
            if (RecordFormLayout.IsInstalled(form) || form != null && form.GetType().Name == "frm_container") return;
            FormState state = null;
            if (form != null && Forms.TryGetValue(form, out state))
            {
                if (state.Metrics) return;
                state.Metrics = true;
            }
            try
            {
                if (state != null && state.Content != null) FitFontCanvas(state);
                else RefreshTree(form ?? root);
                if (state != null && state.Content != null)
                {
                    ResizeViewport(form, state);
                }
            }
            finally { if (state != null) state.Metrics = false; }
        }

        private static void RefreshTree(Control control)
        {
            if (control.IsDisposed || control is RecordFormLayout || IsDashboard(control) || control is IDataGridViewEditingControl) return;
            if (control is PetroXLabeledField field)
            {
                // Its native editors are measured by the component itself. Resizing
                // them again as unrelated children creates a second, conflicting pass.
                field.ApplyPreferences(PetroXDisplay.Current);
                if (field is PetroXPeriodField period)
                {
                    period.RefreshPeriod();
                    return;
                }
                int minimum = field.MinimumFieldHeight;
                if (field.MinimumSize != new Size(0, minimum)) field.MinimumSize = new Size(0, minimum);
                if (field.Height != minimum) field.Height = minimum;
                field.LayoutField();
                return;
            }
            PL.PetroXIcons.ApplyButton(control);
            var contentTable = control as TableLayoutPanel;
            if (contentTable != null) contentTable.SuspendLayout();
            foreach (Control child in control.Controls.Cast<Control>().ToArray()) RefreshTree(child);
            PetroXDisplay.ApplySpacing(control);
            Button ordinary = control as Button;
            ButtonX dotNet = control as ButtonX;
            PetroXButton petro = control as PetroXButton;
            if (ordinary != null)
            {
                ordinary.AutoEllipsis = false;
                if (ordinary.Image != null && ordinary.TextImageRelation == TextImageRelation.Overlay)
                    ordinary.TextImageRelation = ordinary.RightToLeft == RightToLeft.Yes ? TextImageRelation.TextBeforeImage : TextImageRelation.ImageBeforeText;
                SetCompactSize(control, ButtonMinimum(ordinary, ordinary.Image == null ? Size.Empty : ordinary.Image.Size, 3));
            }
            else if (dotNet != null)
            {
                Size image = dotNet.Image == null ? Size.Empty : dotNet.Image.Size;
                if (image.IsEmpty && !string.IsNullOrWhiteSpace(dotNet.Symbol))
                {
                    int symbol = (int)Math.Ceiling(dotNet.SymbolSize > 0 ? dotNet.SymbolSize : 16f * ScaleFactor);
                    image = new Size(symbol, symbol);
                }
                dotNet.ImageTextSpacing = image.IsEmpty ? 0 : 3;
                SetCompactSize(control, ButtonMinimum(control, image, dotNet.ImageTextSpacing));
            }
            else if (petro != null) SetCompactSize(control, petro.GetPreferredSize(Size.Empty));
            else if (control is Label || control.GetType().Name == "LabelX")
            {
                if (control.Parent is TableLayoutPanel)
                {
                    var label = control as Label;
                    if (label != null) label.AutoSize = false;
                    int textWidth = TextRenderer.MeasureText(control.Text ?? string.Empty, control.Font, Size.Empty,
                        TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
                    Geometry baseline = OriginalGeometry(control);
                    textWidth = TextWidth(control) + control.Padding.Horizontal;
                    control.MinimumSize = new Size(textWidth, 0);
                    if (baseline != null) control.Width = Math.Max(baseline.Bounds.Width, textWidth);
                    control.Height = LineHeight(control.Font) + control.Padding.Vertical;
                }
            }
            else if (control is TextBoxBase && !((TextBoxBase)control).Multiline || control is ComboBox || control is DateTimePicker || control is NumericUpDown)
            {
                var box = control as TextBoxBase;
                if (box != null) box.AutoSize = false;
                SetCompactSize(control, new Size(control.Width, InputHeight(control)));
            }
            else if (control is TextBoxBase)
            {
                Geometry baseline = OriginalGeometry(control);
                int originalHeight = baseline == null ? control.Height : baseline.Bounds.Height;
                SetCompactSize(control, new Size(control.Width, Math.Max(originalHeight, LineHeight(control.Font) + (int)Math.Ceiling(2 * ScaleFactor))));
            }
            else if (control is CheckBox || control is RadioButton || control.GetType().Name == "CheckBoxX")
                SetCompactSize(control, new Size(control.Width, LineHeight(control.Font) + (int)Math.Ceiling(2 * ScaleFactor)));
            else if (control is DataGridView)
            { control.Margin = Padding.Empty; control.MinimumSize = Size.Empty; }
            else if (control is PanelEx && control.Controls.Count == 0 && !string.IsNullOrWhiteSpace(control.Text))
                SetCompactSize(control, new Size(control.Width, LineHeight(control.Font) + control.Padding.Vertical + (int)Math.Ceiling(2 * ScaleFactor)));
            TableLayoutPanel table = control as TableLayoutPanel;
            if (table is PL.frm_accounts.AccountActionRows actions) { actions.FitRows(); table.ResumeLayout(true); }
            else if (table is dataAcess.forms.DatabaseConnectionActions connections) { connections.FitButtons(); table.ResumeLayout(true); }
            else if (table != null) { PetroXActionLayout.Apply(table); FitTableRows(table); table.ResumeLayout(true); }
            else if (control is SuperTabControl tabs && !(tabs is special_layout.CustomTabControl) && !ContainsGrid(tabs))
            {
                tabs.MinimumSize = Size.Empty;
                tabs.Height = TabContentHeight(tabs);
                if (!TabMetricHooks.TryGetValue(tabs, out object tabHook))
                {
                    TabMetricHooks.Add(tabs, new object());
                    tabs.SelectedTabChanged += delegate { RefreshMetrics(tabs); PL.PetroXMenuLayout.Refresh(tabs.FindForm()); };
                }
            }
            else if (control is PL.PetroXMenuLayout) { }
            else if (PetroXTitleBarLayout.Apply(control)) { }
            else if (FitPlainRows(control)) { }
            else
            {
                FitSiblingFieldBlocks(control);
                if ((control is Panel || control is PanelEx || control is FlowLayoutPanel) && control.Name != "petroXDisplayContent") FitContainer(control);
            }
        }

        private static Size ButtonMinimum(Control control, Size image, int spacing)
        {
            Size text = TextRenderer.MeasureText(control.Text ?? string.Empty, control.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            int border = Math.Max(2, (int)Math.Ceiling(2 * ScaleFactor));
            return new Size(TextWidth(control) + image.Width + (image.IsEmpty ? 0 : spacing) + border + control.Padding.Horizontal,
                Math.Max(Math.Max(LineHeight(control.Font), text.Height), image.Height) + border + control.Padding.Vertical);
        }

        internal static int LineHeight(Font font)
        { return Math.Max(1, (int)Math.Ceiling(font.GetHeight(ReferenceDpi) * ScaleFactor)); }

        private static readonly float TextRasterDpi = GetTextRasterDpi();
        private static float GetTextRasterDpi()
        { using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero)) return graphics.DpiX; }

        internal static int TextWidth(Control control)
            => TextWidth(control, control.Text ?? string.Empty);

        internal static int TextWidth(Control control, string text)
        {
            int width = TextRenderer.MeasureText(text, control.Font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
            return (int)Math.Ceiling(width * SystemDpi / TextRasterDpi);
        }

        internal static int MinimumInputWidth(Control input) => MeasureInputWidth(input, true);

        internal static int MeasureInputWidth(Control input, bool includeSystemIdeal)
        {
            DateTimePicker date = input as DateTimePicker;
            if (date == null) return NativeFieldPin.ExtraWidth(input) + Math.Min(OriginalBounds(input).Width, (int)Math.Ceiling(64 * ScaleFactor));
            // Dates retain their native segmented editor. Reserve its complete
            // formatted text and the native calendar/spinner/check-box chrome
            // rather than treating it as an arbitrary short text entry.
            int edge = Math.Max(6, (int)Math.Ceiling(10 * ScaleFactor));
            int chrome = SystemInformation.VerticalScrollBarWidth + edge;
            if (date.ShowCheckBox) chrome += (int)Math.Ceiling((SystemInformation.MenuCheckSize.Width + 2) * SystemDpi / TextRasterDpi);
            int textWidth = TextWidth(date);
            if (date.Format == DateTimePickerFormat.Custom && date.CustomFormat == "dd/MM/yyyy")
                textWidth = Math.Max(textWidth, TextWidth(date, "88/88/8888"));
            int width = textWidth + chrome;
            if (date.IsHandleCreated)
            {
                var info = new NativeDateInfo { Size = Marshal.SizeOf(typeof(NativeDateInfo)) };
                SendMessage(date.Handle, 0x100E, IntPtr.Zero, ref info);
                int nativeChrome = Math.Max(0, info.Button.Right - info.Button.Left)
                    + (date.ShowCheckBox ? Math.Max(0, info.Check.Right - info.Check.Left) + 2 : 0) + edge;
                width = Math.Max(width, textWidth + nativeChrome);
                Size ideal = Size.Empty;
                if (includeSystemIdeal && SendMessage(date.Handle, 0x100F, IntPtr.Zero, ref ideal) != IntPtr.Zero)
                    width = Math.Max(width, ideal.Width + edge);
            }
            return Math.Max(1, width) + NativeFieldPin.ExtraWidth(input);
        }

        private static int MinimumPlainFieldWidth(PlainColumn column, int captionWidth)
        {
            int input = column.Composite == null
                ? MinimumInputWidth(column.Input.Control) + column.Input.Control.Padding.Horizontal + column.Input.Control.Margin.Horizontal
                : column.Composite.Inputs.Sum(item => MinimumInputWidth(item) + item.Padding.Horizontal)
                    + Math.Max(0, column.Composite.Inputs.Count - 1) + 2;
            return captionWidth + column.Caption.Control.Margin.Horizontal + input
                + (column.Composite == null ? 0 : column.Composite.Margin.Horizontal);
        }

        private static int WrappedLabelHeight(Control control, int width)
        {
            using (var font = new Font(control.Font.FontFamily, control.Font.SizeInPoints * SystemDpi / TextRasterDpi,
                control.Font.Style, GraphicsUnit.Point))
                return Math.Max(LineHeight(control.Font), TextRenderer.MeasureText(control.Text ?? string.Empty, font,
                    new Size(Math.Max(1, width - control.Padding.Horizontal), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height) + control.Padding.Vertical;
        }

        private static Geometry OriginalGeometry(Control control)
        {
            Form owner = control.FindForm(); FormState state;
            return owner != null && Forms.TryGetValue(owner, out state)
                ? state.Baselines.FirstOrDefault(item => item.Control == control) : null;
        }

        internal static Rectangle OriginalBounds(Control control)
        {
            Geometry original = OriginalGeometry(control);
            return original == null ? control.Bounds : original.Bounds;
        }

        private static int InputHeight(Control control)
        {
            PetroXLabeledField composite = control as PetroXLabeledField;
            if (composite != null) return composite.MinimumFieldHeight;
            int result = LineHeight(control.Font) + (int)Math.Ceiling(2 * ScaleFactor);
            var combo = control as ComboBox;
            if (combo != null)
            {
                // Owner-drawn drop-downs derive PreferredHeight from ItemHeight.
                // Measure the current font rather than the previous font's row.
                Size minimum = combo.MinimumSize;
                int itemHeight = combo.ItemHeight;
                combo.MinimumSize = Size.Empty;
                if (combo.DrawMode == DrawMode.OwnerDrawFixed) combo.ItemHeight = Math.Max(1, Math.Min(255, LineHeight(combo.Font)));
                result = Math.Max(result, combo.PreferredHeight);
                combo.ItemHeight = itemHeight;
                combo.MinimumSize = minimum;
            }
            var date = control as DateTimePicker;
            if (date != null)
            {
                Size minimum = date.MinimumSize;
                date.MinimumSize = Size.Empty;
                result = Math.Max(result, date.GetPreferredSize(Size.Empty).Height);
                date.MinimumSize = minimum;
            }
            return result + control.Padding.Vertical;
        }

        internal static void RefreshComboHeight(ComboBox combo)
        {
            if (combo == null || combo.IsDisposed) return;
            SetCompactSize(combo, new Size(combo.Width, InputHeight(combo)));
        }

        internal static void RefreshTextHeight(TextBoxBase text)
        {
            if (text == null || text.IsDisposed || text.Multiline) return;
            SetCompactSize(text, new Size(text.Width, InputHeight(text)));
        }

        private static void SetCompactSize(Control control, Size preferred)
        {
            if (control.Parent == null) return;
            if (control is PetroXPeriodField period) { period.RefreshPeriod(); return; }
            bool button = control is Button || control is ButtonX || control is PetroXButton;
            bool singleLine = control is TextBoxBase text && !text.Multiline || control is ComboBox || control is DateTimePicker || control is NumericUpDown;
            if (singleLine && control.Dock == DockStyle.Fill)
            {
                // Fill in a tall table cell must not turn a value editor into a
                // textarea. Keep horizontal stretching and native line height.
                control.Dock = DockStyle.None;
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            }
            if (singleLine && control.Parent is TableLayoutPanel && control.Dock == DockStyle.None)
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            if (singleLine && control.Parent is TableLayoutPanel && control.Dock == DockStyle.Bottom)
                control.Dock = DockStyle.Top;
            int minimumWidth = button ? PetroXActionLayout.FitsButton(control) ? 0 : preferred.Width : control is DateTimePicker ? MinimumInputWidth(control) + control.Padding.Horizontal : 0;
            var table = control.Parent as TableLayoutPanel;
            if (table != null && (control is TextBoxBase || control is ComboBox || control is DateTimePicker))
            {
                int column = table.GetColumn(control), span = table.GetColumnSpan(control);
                bool autoColumn = Enumerable.Range(Math.Max(0, column), Math.Max(1, span))
                    .Any(index => index >= table.ColumnStyles.Count || table.ColumnStyles[index].SizeType == SizeType.AutoSize);
                Geometry baseline = OriginalGeometry(control);
                if (autoColumn && baseline != null) minimumWidth = Math.Max(minimumWidth, baseline.Bounds.Width);
            }
            control.MinimumSize = new Size(minimumWidth, preferred.Height);
            var combo = control as ComboBox;
            if (combo != null && combo.DropDownStyle != ComboBoxStyle.Simple)
            {
                // Native drop-down controls ignore Height and MinimumSize.Height.
                // ItemHeight supplies the measured height without changing fonts.
                if (combo.DrawMode == DrawMode.Normal)
                {
                    combo.DrawMode = DrawMode.OwnerDrawFixed;
                    if (!ComboDrawHooks.TryGetValue(combo, out object hook))
                    {
                        ComboDrawHooks.Add(combo, new object());
                        combo.DrawItem += DrawCompactComboItem;
                    }
                }
                int chrome = Math.Max(2, combo.PreferredHeight - combo.ItemHeight);
                combo.ItemHeight = Math.Max(1, Math.Min(255, preferred.Height - chrome));
            }
            control.Height = preferred.Height;
            if (button && control.Dock == DockStyle.None)
            {
                Geometry original = OriginalGeometry(control);
                control.Width = Math.Max(original == null ? 0 : original.Bounds.Width, preferred.Width);
            }
        }

        private static readonly ConditionalWeakTable<ComboBox, object> ComboDrawHooks = new ConditionalWeakTable<ComboBox, object>();
        private static void DrawCompactComboItem(object sender, DrawItemEventArgs e)
        {
            var combo = (ComboBox)sender;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            Color background = selected ? SystemColors.Highlight : combo.BackColor;
            Color foreground = !combo.Enabled ? SystemColors.GrayText : selected ? SystemColors.HighlightText : combo.ForeColor;
            using (var brush = new SolidBrush(background)) e.Graphics.FillRectangle(brush, e.Bounds);
            string text = e.Index >= 0 && e.Index < combo.Items.Count ? combo.GetItemText(combo.Items[e.Index]) : combo.Text;
            TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
            if (combo.RightToLeft == RightToLeft.Yes) flags |= TextFormatFlags.Right | TextFormatFlags.RightToLeft;
            TextRenderer.DrawText(e.Graphics, text, combo.Font, e.Bounds, foreground, flags);
            e.DrawFocusRectangle();
        }

        private static readonly System.Reflection.MethodInfo LocalVisibleMethod = typeof(Control).GetMethod("GetState", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        private static bool LocallyVisible(Control control)
        {
            // Visible includes ancestors; designer forms may be hidden while their
            // controls still participate in layout. Preserve explicit hidden fields.
            try { return LocalVisibleMethod == null ? true : (bool)LocalVisibleMethod.Invoke(control, new object[] { 2 }); }
            catch { return true; }
        }

        private static bool ContainsGrid(Control control)
        { return control is DataGridView || control.Controls.Cast<Control>().Any(ContainsGrid); }

        private static int DesiredHeight(Control control)
        {
            if (!LocallyVisible(control)) return 0;
            PetroXLabeledField composite = control as PetroXLabeledField;
            if (composite != null) return Math.Max(composite.MinimumFieldHeight, composite.MinimumSize.Height);
            if (PetroXTitleBarLayout.IsTitleBar(control)) return Math.Max(control.Height, control.MinimumSize.Height);
            if (control is DataGridView) return (int)Math.Ceiling(60 * ScaleFactor);
            if (control is SuperTabControl tabs && !(tabs is special_layout.CustomTabControl) && !ContainsGrid(tabs)) return TabContentHeight(tabs);
            if (control is FlowLayoutPanel flow) return flow.GetPreferredSize(new Size(Math.Max(1, flow.ClientSize.Width), 0)).Height;
            if (control is GroupBox && control.Controls.Count == 0) return 0;
            PlainLayoutState plain;
            if (PlainLayouts.TryGetValue(control, out plain) && plain.MinimumHeight > 0) return plain.MinimumHeight;
            if (control is TableLayoutPanel) return MinimumContent(control).Height;
            if (control.Controls.Count > 0 && !(control is TextBoxBase) && !(control is ComboBox)) return MinimumContent(control).Height;
            if (control is Label || control.GetType().Name == "LabelX") return LineHeight(control.Font) + control.Padding.Vertical;
            return Math.Max(control.Height, control.MinimumSize.Height);
        }

        private static int TabContentHeight(SuperTabControl tabs)
        {
            if (tabs.GetType() != typeof(SuperTabControl))
                return tabs.GetPreferredSize(new Size(Math.Max(1, tabs.Width), 0)).Height;
            Control selected = tabs.SelectedTab?.AttachedControl;
            int chrome = selected == null ? (int)Math.Ceiling(30 * ScaleFactor) : Math.Max(0, selected.Top);
            int content = selected == null ? 0 : MinimumContent(selected).Height;
            return Math.Max(1, chrome + content);
        }

        private static bool IsPlainField(Control control)
        { return control is TextBoxBase || control is ComboBox || control is DateTimePicker || control is NumericUpDown || control is PetroXLabeledField; }

        private static TextBoxBase MultilineInput(Control control)
        {
            var text = control as TextBoxBase;
            if (text != null) return text.Multiline ? text : null;
            var field = control as PetroXLabeledField;
            return field == null ? null : field.Inputs.OfType<TextBoxBase>().FirstOrDefault(input => input.Multiline);
        }

        private static int PlainTopInset(Control parent)
        {
            int inset = parent.Padding.Top;
            if (parent is GroupBox)
                inset += string.IsNullOrWhiteSpace(parent.Text) ? (int)Math.Ceiling(2 * ScaleFactor)
                    : LineHeight(parent.Font) + (int)Math.Ceiling(2 * ScaleFactor);
            return inset;
        }

        private static bool IsPlainLabel(Control control)
        { return control is Label || control.GetType().Name == "LabelX"; }

        private static bool IsPlainLeaf(Control control)
        {
            return IsPlainField(control) || IsPlainLabel(control) || control is Button || control is ButtonX
                || control is PetroXButton || control is CheckBox || control is RadioButton || control.GetType().Name == "CheckBoxX";
        }

        private static bool HasPairedField(Control control)
        { return control is PetroXLabeledField || IsPlainField(control) && PetroXCompactFields.IsPaired(control) || control.Controls.Cast<Control>().Any(HasPairedField); }

        private static Geometry SameRowInput(Geometry label, Geometry[] inputs)
        {
            // The decoration engine already resolved the nearest real caption.
            // Reuse that association so AutoSize font rasterization at a different
            // DPI cannot make geometry guess a different neighboring field.
            Control associated = PetroXCompactFields.AssociatedInput(label.Control);
            Geometry input = inputs.FirstOrDefault(item => item.Control == associated);
            return input != null && Math.Min(input.Bounds.Bottom, label.Bounds.Bottom) - Math.Max(input.Bounds.Top, label.Bounds.Top)
                >= Math.Min(input.Bounds.Height, label.Bounds.Height) / 2 ? input : null;
        }

        private static int FitPlainColumns(Control parent, List<PlainRow> rows, Dictionary<Control, Geometry> sameRow)
        {
            var rowColumns = new List<List<PlainColumn>>();
            foreach (PlainRow row in rows)
            {
                var used = new HashSet<Control>();
                var columns = new List<PlainColumn>();
                foreach (Geometry item in row.Items.OrderBy(item => item.Bounds.Left))
                {
                    if (used.Contains(item.Control)) continue;
                    Geometry caption = IsPlainField(item.Control)
                        ? row.Items.FirstOrDefault(label => IsPlainLabel(label.Control) && sameRow[label.Control] == item)
                        : IsPlainLabel(item.Control) && sameRow[item.Control] != null ? item : null;
                    Geometry input = caption == null ? null : sameRow[caption.Control];
                    var column = new PlainColumn { Original = item.Bounds };
                    PetroXLabeledField composite = item.Control as PetroXLabeledField;
                    CompositeGeometry compositeGeometry;
                    if (composite != null && CompositeFields.TryGetValue(composite, out compositeGeometry))
                    {
                        column.Composite = composite;
                        column.Caption = new Geometry { Control = composite.LabelControl, Bounds = compositeGeometry.Caption };
                        column.Input = new Geometry { Control = composite.InputControl, Bounds = compositeGeometry.Input };
                        column.Items.Add(item); column.Width = item.Bounds.Width;
                    }
                    else if (caption != null && input != null)
                    {
                        column.Caption = caption; column.Input = input;
                        column.Original = Rectangle.Union(caption.Bounds, input.Bounds);
                        column.Items.Add(caption); column.Items.Add(input);
                        column.Width = column.Original.Width;
                    }
                    else
                    {
                        column.Items.Add(item);
                        PlainLayoutState nested;
                        column.Width = IsPlainLabel(item.Control)
                            ? item.Bounds.Width
                            : PlainLayouts.TryGetValue(item.Control, out nested) && nested.MinimumWidth > 0
                                ? Math.Max(item.Bounds.Width, nested.MinimumWidth)
                                : Math.Max(item.Bounds.Width, item.Control.MinimumSize.Width);
                        item.Control.Width = column.Width;
                    }
                    foreach (Geometry member in column.Items) used.Add(member.Control);
                    columns.Add(column);
                }
                rowColumns.Add(columns.OrderBy(column => column.Original.Left).ToList());
            }
            var fields = rowColumns.SelectMany(columns => columns).Where(column => column.Caption != null).ToArray();
            int tolerance = Math.Max(2, (int)Math.Ceiling(8 * ScaleFactor));
            // Caption outside edges identify vertical columns in the designer.
            // A second field inside a full-width row belongs to the same band.
            var groups = new List<PlainBand>();
            foreach (PlainColumn field in fields)
            {
                bool right = field.Composite == null ? field.Caption.Bounds.Left > field.Input.Bounds.Left : field.Composite.LabelOnRight;
                CompositeGeometry metadata;
                bool stacked = field.Composite != null && CompositeFields.TryGetValue(field.Composite, out metadata) && metadata.Stacked;
                int anchor = stacked ? right ? field.Original.Right : field.Original.Left : right ? field.Caption.Bounds.Left : field.Caption.Bounds.Right;
                PlainBand group = groups.FirstOrDefault(band => band.LabelOnRight == right &&
                    Math.Abs(band.Anchor - anchor) <= tolerance);
                if (group == null)
                { group = new PlainBand { Original = field.Original, LabelOnRight = right, Anchor = anchor }; groups.Add(group); }
                group.Original = Rectangle.Union(group.Original, field.Original);
                group.Fields.Add(field);
            }
            var bands = new List<PlainBand>();
            foreach (PlainBand group in groups.OrderByDescending(group => group.Fields.Count).ThenByDescending(group => group.Original.Width))
            {
                PlainBand containing = bands.FirstOrDefault(band => band.LabelOnRight == group.LabelOnRight &&
                    group.Original.Left >= band.Original.Left - tolerance && group.Original.Right <= band.Original.Right + tolerance);
                if (containing != null) { containing.Fields.AddRange(group.Fields); continue; }
                // A wide note spanning two already-established columns retains
                // its span rather than replacing those columns with one band.
                if (bands.Count(band => band.Original.Left >= group.Original.Left - tolerance &&
                    band.Original.Right <= group.Original.Right + tolerance) >= 2) continue;
                bands.Add(group);
            }
            foreach (PlainBand band in bands)
            {
                foreach (PlainColumn field in band.Fields) field.Band = band;
                band.CaptionWidth = band.Fields.Max(field => field.Composite != null ? field.Composite.PreferredLabelWidth : Math.Max(field.Caption.Bounds.Width,
                    TextWidth(field.Caption.Control) + field.Caption.Control.Padding.Horizontal + (int)Math.Ceiling(2 * ScaleFactor)));
                band.Width = Math.Max(band.Original.Width, rowColumns.Select(columns => columns.Where(column => column.Band == band).ToArray())
                    .Where(columns => columns.Length > 0).Select(columns => columns.Length * columns.Max(column => MinimumPlainFieldWidth(column, band.CaptionWidth))).DefaultIfEmpty(0).Max());
            }
            // Equal-width peer columns keep both the caption and the editable
            // segment aligned, even when one designer column started narrower.
            int sharedWidth = bands.Select(band => band.Width).DefaultIfEmpty(0).Max();
            int sharedCaption = bands.Select(band => band.CaptionWidth).DefaultIfEmpty(0).Max();
            int bandCursor = 0;
            foreach (PlainBand band in bands.OrderBy(band => band.Original.Left))
            {
                band.CaptionWidth = sharedCaption;
                band.Width = Math.Max(sharedWidth, rowColumns.Select(columns => columns.Where(column => column.Band == band).ToArray())
                    .Where(columns => columns.Length > 0).Select(columns => columns.Length * columns.Max(column => MinimumPlainFieldWidth(column, sharedCaption))).DefaultIfEmpty(0).Max());
                band.Left = Math.Max(bandCursor, band.Original.Left); bandCursor = band.Left + band.Width;
            }
            int finalWidth = bands.Select(band => band.Width).DefaultIfEmpty(sharedWidth).Max();
            bandCursor = 0;
            foreach (PlainBand band in bands.OrderBy(band => band.Original.Left))
            { band.Width = finalWidth; band.Left = Math.Max(bandCursor, band.Original.Left); bandCursor = band.Left + band.Width; }
            int minimumWidth = bandCursor;
            foreach (var columns in rowColumns)
            {
                foreach (PlainBand band in bands)
                {
                    var members = columns.Where(column => column.Band == band).OrderBy(column => column.Original.Left).ToArray();
                    int memberCursor = band.Left;
                    for (int index = 0; index < members.Length; index++)
                    {
                        PlainColumn member = members[index];
                        member.Width = (index == members.Length - 1 ? band.Left + band.Width : band.Left + band.Width * (index + 1) / members.Length) - memberCursor;
                        PositionPlainField(member, memberCursor, band.CaptionWidth); memberCursor += member.Width;
                    }
                }
                bool buttonRow = columns.Count > 0 && columns.All(column => column.Items.All(item =>
                    item.Control is Button || item.Control is ButtonX || item.Control is PetroXButton));
                int cursor = columns.Count == 0 ? 0 : columns[0].Original.Left;
                // Start from the original geometry on every refresh. Growing a
                // caption borrows space inside its field first; row neighbors
                // move only when their measured contents would overlap.
                foreach (PlainColumn column in columns)
                {
                    if (column.Band != null) { cursor = Math.Max(cursor, column.Band.Left + column.Band.Width); continue; }
                    var spannedBands = bands.Where(band => band.Original.Left >= column.Original.Left - tolerance &&
                        band.Original.Right <= column.Original.Right + tolerance).OrderBy(band => band.Left).ToArray();
                    if (column.Caption != null && spannedBands.Length > 1)
                    {
                        int spanLeft = spannedBands[0].Left;
                        column.Width = spannedBands.Last().Left + spannedBands.Last().Width - spanLeft;
                        PositionPlainField(column, spanLeft, sharedCaption);
                        cursor = Math.Max(cursor, spanLeft + column.Width); continue;
                    }
                    int left = buttonRow ? cursor : Math.Max(cursor, column.Original.Left);
                    if (column.Items.Count == 2)
                    {
                        PositionPlainField(column, left, Math.Max(column.Caption.Bounds.Width,
                            TextWidth(column.Caption.Control) + column.Caption.Control.Padding.Horizontal + (int)Math.Ceiling(2 * ScaleFactor)));
                    }
                    else column.Items[0].Control.Left = left;
                    cursor = left + column.Width;
                }
                minimumWidth = Math.Max(minimumWidth, cursor + (parent is GroupBox ? (int)Math.Ceiling(2 * ScaleFactor) : 0));
            }
            return minimumWidth;
        }

        private static void PositionPlainField(PlainColumn column, int left, int captionWidth)
        {
            if (column.Composite != null)
            {
                column.Composite.Left = left + column.Composite.Margin.Left;
                column.Composite.Width = Math.Max(1, column.Width - column.Composite.Margin.Horizontal);
                column.Composite.LabelWidth = captionWidth; column.Composite.LayoutField(); return;
            }
            Control caption = column.Caption.Control, input = column.Input.Control;
            caption.Width = captionWidth;
            input.Width = Math.Max(1, column.Width - captionWidth - caption.Margin.Horizontal - input.Margin.Horizontal);
            bool right = column.Caption.Bounds.Left > column.Input.Bounds.Left;
            if (right)
            { input.Left = left + input.Margin.Left; caption.Left = left + column.Width - caption.Margin.Right - captionWidth; }
            else
            { caption.Left = left + caption.Margin.Left; input.Left = left + captionWidth + caption.Margin.Horizontal + input.Margin.Left; }
        }

        private static bool FitPlainRows(Control parent)
        {
            // Only recognizable field blocks participate. A report viewer, flow
            // layout, toolbar or arbitrary designer canvas retains its own layout.
            if (!(parent is GroupBox || parent is Panel || parent is PanelEx) || parent is TableLayoutPanel
                || parent is FlowLayoutPanel || IsDashboard(parent) || parent.Controls.Count == 0) return false;
            var originals = parent.Controls.Cast<Control>().Where(LocallyVisible).Select(OriginalGeometry)
                .Where(item => item != null && item.Parent == parent).ToArray();
            if (originals.Length == 0) return false;
            Geometry[] positioned = originals.Where(item => item.Dock == DockStyle.None).ToArray();
            if (positioned.Length == 0) return false;
            PlainLayoutState nested;
            bool hasFields = positioned.Any(item => IsPlainField(item.Control))
                || positioned.Any(item => PlainLayouts.TryGetValue(item.Control, out nested) && nested.HasFields);
            bool buttonsInFieldBlock = parent is GroupBox && parent.Parent != null && HasPairedField(parent.Parent)
                && positioned.All(item => item.Control is Button || item.Control is ButtonX || item.Control is PetroXButton
                    || item.Control is CheckBox || item.Control is RadioButton || item.Control.GetType().Name == "CheckBoxX");
            if (!hasFields && !buttonsInFieldBlock) return false;
            if (positioned.Any(item => !IsPlainLeaf(item.Control)
                && !(PlainLayouts.TryGetValue(item.Control, out nested) && nested.MinimumHeight > 0))) return false;
            // Side/fill docking is a separate layout model. Direct field panels
            // above a fill grid remain eligible, while mixed canvases do not.
            if (originals.Any(item => item.Dock == DockStyle.Left || item.Dock == DockStyle.Right || item.Dock == DockStyle.Fill)) return false;

            PlainLayoutState state = PlainLayouts.GetValue(parent, key => new PlainLayoutState());
            if (state.Updating) return true;
            state.Updating = true;
            parent.SuspendLayout();
            try
            {
                var inputs = positioned.Where(item => IsPlainField(item.Control)).ToArray();
                var sameRow = positioned.Where(item => IsPlainLabel(item.Control))
                    .ToDictionary(item => item.Control, item => SameRowInput(item, inputs));
                var rows = new List<PlainRow>();
                int tolerance = Math.Max(2, (int)Math.Ceiling(8 * ScaleFactor));
                foreach (Geometry item in positioned.OrderBy(item => IsPlainLabel(item.Control) && sameRow[item.Control] != null
                    ? sameRow[item.Control].Bounds.Top : item.Bounds.Top))
                {
                    int top = IsPlainLabel(item.Control) && sameRow[item.Control] != null ? sameRow[item.Control].Bounds.Top : item.Bounds.Top;
                    PlainRow row = rows.LastOrDefault();
                    if (row == null || top - row.OriginalTop > tolerance)
                    { row = new PlainRow { OriginalTop = top }; rows.Add(row); }
                    row.Items.Add(item);
                }
                int fieldHeight = inputs.Where(item => MultilineInput(item.Control) == null)
                    .Select(item => InputHeight(item.Control) + item.Control.Margin.Vertical)
                    .Concat(sameRow.Where(pair => pair.Value != null).Select(pair => LineHeight(pair.Key.Font) + pair.Key.Padding.Vertical + pair.Key.Margin.Vertical + (int)Math.Ceiling(2 * ScaleFactor)))
                    .DefaultIfEmpty(0).Max();
                var heights = new int[rows.Count];
                var spans = new Dictionary<Control, int>();
                for (int index = 0; index < rows.Count; index++)
                foreach (Geometry item in rows[index].Items)
                {
                    Control control = item.Control;
                    Geometry input = IsPlainLabel(control) ? sameRow[control] : null;
                    var multiline = MultilineInput(input == null ? control : input.Control);
                    int span = 1;
                    if (multiline != null && multiline.Multiline)
                    {
                        Rectangle bounds = input == null ? item.Bounds : input.Bounds;
                        while (index + span < rows.Count && rows[index + span].OriginalTop < bounds.Bottom - tolerance) span++;
                    }
                    spans[control] = span;
                    int height;
                    if (IsPlainField(control))
                    {
                        height = MultilineInput(control) != null
                            ? control is PetroXLabeledField ? InputHeight(control) : Math.Max(item.Bounds.Height, InputHeight(control))
                            : fieldHeight - control.Margin.Vertical;
                        SetCompactSize(control, new Size(control.Width, height));
                    }
                    else if (IsPlainLabel(control))
                    {
                        var label = control as Label;
                        if (label != null) label.AutoSize = false;
                        var pairedText = input == null ? null : input.Control as TextBoxBase;
                        height = input == null ? WrappedLabelHeight(control, item.Bounds.Width) : pairedText != null && pairedText.Multiline
                            ? Math.Max(input.Bounds.Height, InputHeight(input.Control)) : fieldHeight - control.Margin.Vertical;
                        control.MinimumSize = new Size(control.MinimumSize.Width, 0);
                        control.Height = height;
                    }
                    else height = DesiredHeight(control);
                    if (span == 1) heights[index] = Math.Max(heights[index], height + control.Margin.Vertical);
                }
                // A multiline note occupies its original bands, just as a table
                // cell spans rows. Compact neighboring single-line rows first,
                // then reserve only the note's existing measured height.
                for (int index = 0; index < rows.Count; index++)
                foreach (Geometry item in rows[index].Items)
                {
                    int span = spans[item.Control];
                    if (span <= 1) continue;
                    int available = Enumerable.Range(index, span).Sum(row => heights[row]);
                    int required = item.Control.Height + item.Control.Margin.Vertical;
                    // Put any extra band spacing before the final neighboring
                    // row so its natural-height editor reaches the note's end.
                    // Adding it after that row only leaves an empty strip under
                    // the ordinary editor while the note extends below it.
                    if (available < required) heights[index + span - 2] += required - available;
                }
                int topInset = PlainTopInset(parent);
                topInset = Math.Max(topInset, originals.Where(item => item.Dock == DockStyle.Top)
                    .Select(item => item.Control.Bottom).DefaultIfEmpty(0).Max());
                int topPosition = topInset;
                for (int index = 0; index < rows.Count; index++)
                {
                    foreach (Geometry item in rows[index].Items) item.Control.Top = topPosition + item.Control.Margin.Top;
                    topPosition += heights[index];
                }
                foreach (var caption in sameRow.Where(pair => pair.Value != null && pair.Value.Control is ComboBox))
                {
                    caption.Key.Top = caption.Value.Control.Top;
                    caption.Key.Height = caption.Value.Control.Height;
                }
                state.MinimumWidth = FitPlainColumns(parent, rows, sameRow);
                FitLooseActions(parent, positioned);
                state.HasFields = hasFields;
                state.MinimumHeight = topPosition + originals.Where(item => item.Dock == DockStyle.Bottom).Sum(item => DesiredHeight(item.Control))
                    + parent.Padding.Bottom + (parent is GroupBox ? (int)Math.Ceiling(2 * ScaleFactor) : 0);
                state.MinimumHeight = Math.Max(state.MinimumHeight, positioned.Select(item => item.Control.Bottom + item.Control.Margin.Bottom)
                    .DefaultIfEmpty(0).Max() + parent.Padding.Bottom + (parent is GroupBox ? (int)Math.Ceiling(2 * ScaleFactor) : 0));
                parent.MinimumSize = new Size(state.MinimumWidth, 0);
                if (parent.Name != "petroXDisplayContent" && (parent.Dock == DockStyle.None || parent.Dock == DockStyle.Top || parent.Dock == DockStyle.Bottom))
                    parent.Height = state.MinimumHeight;
                if (parent.Name != "petroXDisplayContent" && parent.Dock == DockStyle.None)
                {
                    Geometry original = OriginalGeometry(parent);
                    parent.Width = Math.Max(original == null ? 0 : original.Bounds.Width, state.MinimumWidth);
                }
                if (!state.Hooked)
                {
                    state.Hooked = true;
                    parent.Layout += delegate { if (!state.Updating) FitPlainRows(parent); };
                }
                parent.Invalidate();
            }
            finally { parent.ResumeLayout(true); state.Updating = false; }
            return true;
        }

        private static void FitLooseActions(Control parent, Geometry[] positioned)
        {
            if (PetroXActionLayout.FitPlain(parent)) return;
            int width = parent.ClientSize.Width - parent.Padding.Right;
            foreach (Control action in positioned.Select(item => item.Control).Where(control => control is Button || control is ButtonX || control is PetroXButton))
            {
                if (action.Left >= parent.Padding.Left && action.Right <= width) continue;
                int left = Math.Max(parent.Padding.Left, Math.Min(action.Left, width - action.Width));
                Rectangle candidate = new Rectangle(left, action.Top, action.Width, action.Height);
                bool overlaps = positioned.Any(item => item.Control != action && candidate.IntersectsWith(item.Control.Bounds));
                action.Left = left;
                if (overlaps)
                    action.Top = positioned.Where(item => item.Control != action).Select(item => item.Control.Bottom + item.Control.Margin.Bottom)
                        .DefaultIfEmpty(PlainTopInset(parent)).Max() + action.Margin.Top;
            }
        }

        private static void FitContainer(Control control)
        {
            if (control is PL.PetroXMenuLayout) return;
            if (control is FlowLayoutPanel flow)
            {
                flow.MinimumSize = Size.Empty;
                flow.Height = flow.GetPreferredSize(new Size(Math.Max(1, flow.ClientSize.Width), 0)).Height;
                return;
            }
            control.Margin = Padding.Empty; control.Padding = Padding.Empty;
            if (ContainsGrid(control)) { control.MinimumSize = Size.Empty; return; }
            if (control.Controls.Count == 0 || control.Dock != DockStyle.Top && control.Dock != DockStyle.Bottom) return;
            var positioned = control.Controls.Cast<Control>().Where(c => LocallyVisible(c) && c.Dock == DockStyle.None).ToArray();
            bool singleRow = positioned.Length > 0 && positioned.Max(c => c.Top) - positioned.Min(c => c.Top)
                < positioned.Select(DesiredHeight).DefaultIfEmpty(1).Max() / 2;
            int height = 0;
            foreach (Control child in control.Controls)
            {
                if (!LocallyVisible(child)) continue;
                if (child is TextBoxBase || child is ComboBox || child is DateTimePicker || child is Button || child is ButtonX || child is PetroXButton)
                    if (singleRow && child.Dock == DockStyle.None) child.Top = 0;
                height = Math.Max(height, child.Dock == DockStyle.None ? child.Top + DesiredHeight(child) : DesiredHeight(child));
            }
            if (height > 0) { control.MinimumSize = Size.Empty; control.Height = height; }
        }

        private static void FitSiblingFieldBlocks(Control parent)
        {
            if (parent is PL.PetroXMenuLayout) return;
            if (!(parent is Panel || parent is GroupBox) || parent is TableLayoutPanel || parent is FlowLayoutPanel || IsDashboard(parent)) return;
            var siblings = parent.Controls.Cast<Control>().Where(LocallyVisible).Select(OriginalGeometry)
                .Where(item => item != null && item.Parent == parent && item.Dock == DockStyle.None).OrderBy(item => item.Bounds.Top).ToArray();
            var blocks = siblings.Where(item => item.Control is PetroXLabeledField || HasPairedField(item.Control)).ToArray();
            if (blocks.Length == 0) return;
            PlainLayoutState state = PlainLayouts.GetValue(parent, key => new PlainLayoutState());
            if (state.Updating) return;
            state.Updating = true; parent.SuspendLayout();
            try
            {
                foreach (Geometry sibling in siblings)
                {
                    int? reflowTop = null;
                    foreach (Geometry block in blocks)
                    {
                        if (block == sibling || sibling.Bounds.Top < block.Bounds.Bottom - 2 * ScaleFactor) continue;
                        if (Math.Min(sibling.Bounds.Right, block.Bounds.Right) <= Math.Max(sibling.Bounds.Left, block.Bounds.Left)) continue;
                        int gap = (int)Math.Ceiling(2 * ScaleFactor);
                        int candidate = block.Control.Bottom + block.Control.Margin.Bottom + sibling.Control.Margin.Top + gap;
                        reflowTop = Math.Max(reflowTop ?? candidate, candidate);
                    }
                    if (!reflowTop.HasValue && blocks.Contains(sibling))
                    {
                        int top = PlainTopInset(parent);
                        top = Math.Max(top, parent.Controls.Cast<Control>().Where(child => LocallyVisible(child) && child.Dock == DockStyle.Top)
                            .Select(child => child.Bottom).DefaultIfEmpty(0).Max());
                        reflowTop = top + sibling.Control.Margin.Top + (int)Math.Ceiling(2 * ScaleFactor);
                    }
                    sibling.Control.Top = reflowTop ?? sibling.Bounds.Top;
                }
                state.HasFields = true;
                state.MinimumWidth = siblings.Select(item => item.Control.Right).DefaultIfEmpty(0).Max();
                state.MinimumHeight = siblings.Select(item => item.Control.Bottom + item.Control.Margin.Bottom).DefaultIfEmpty(0).Max()
                    + parent.Padding.Bottom + (int)Math.Ceiling(2 * ScaleFactor);
                Geometry original = OriginalGeometry(parent);
                if (parent.Name != "petroXDisplayContent" && (parent.Dock == DockStyle.None || parent.Dock == DockStyle.Top || parent.Dock == DockStyle.Bottom))
                    if (!ContainsGrid(parent)) parent.Height = state.MinimumHeight;
                if (parent.Name != "petroXDisplayContent" && parent.Dock == DockStyle.None)
                    parent.Width = Math.Max(original == null ? 0 : original.Bounds.Width, state.MinimumWidth);
            }
            finally { parent.ResumeLayout(true); state.Updating = false; }
        }

        private static void FitTableRows(TableLayoutPanel table)
        {
            table.Margin = Padding.Empty; table.Padding = Padding.Empty; table.MinimumSize = Size.Empty;
            while (table.RowStyles.Count < table.RowCount) table.RowStyles.Add(new RowStyle());
            int rowCount = Math.Max(table.RowCount, table.RowStyles.Count);
            var heights = new int[rowCount];
            var flexible = new bool[rowCount];
            var children = table.Controls.Cast<Control>().Where(LocallyVisible).ToArray();
            Geometry originalTable = OriginalGeometry(table);
            for (int column = 0; column < table.ColumnStyles.Count; column++)
            {
                if (table.ColumnStyles[column].SizeType != SizeType.Absolute) continue;
                float originalWidth = originalTable != null && originalTable.Columns != null && column < originalTable.Columns.Length && originalTable.Columns[column] >= 0
                    ? originalTable.Columns[column] : table.ColumnStyles[column].Width;
                int minimumWidth = children.Where(c => table.GetColumn(c) == column && table.GetColumnSpan(c) == 1)
                    .Select(c => c.MinimumSize.Width).DefaultIfEmpty(0).Max();
                table.ColumnStyles[column].Width = Math.Max(originalWidth, minimumWidth);
            }
            if (!string.Equals(table.Tag as string, "PetroX.MenuFields", StringComparison.Ordinal) &&
                !string.Equals(table.Tag as string, "PetroX.MenuHeader", StringComparison.Ordinal))
                FitFieldTableColumns(table, children, originalTable);
            else
                foreach (var band in children.OfType<PetroXLabeledField>().GroupBy(table.GetColumn))
                {
                    int caption = band.Max(field => field.PreferredLabelWidth);
                    foreach (PetroXLabeledField field in band) field.LabelWidth = caption;
                }
            var fields = children.Where(c => IsPlainField(c) && MultilineInput(c) == null && table.GetRowSpan(c) == 1).ToArray();
            var fieldRows = new HashSet<int>(fields.Select(table.GetRow));
            int fieldHeight = fields.Select(c => InputHeight(c) + c.Margin.Vertical).Concat(children.Where(c => (c is Label || c.GetType().Name == "LabelX") && fieldRows.Contains(table.GetRow(c)))
                .Select(c => LineHeight(c.Font) + c.Padding.Vertical + c.Margin.Vertical + (int)Math.Ceiling(2 * ScaleFactor))).DefaultIfEmpty(0).Max();
            foreach (Control child in fields)
                SetCompactSize(child, new Size(child.Width, Math.Max(1, fieldHeight - child.Margin.Vertical)));
            foreach (Control child in table.Controls)
            {
                int row = table.GetRow(child);
                if (row < 0 || row >= table.RowStyles.Count || table.GetRowSpan(child) != 1) continue;
                if (!LocallyVisible(child)) continue;
                if (ContainsGrid(child)) flexible[row] = true;
                else heights[row] = Math.Max(heights[row], DesiredHeight(child) + child.Margin.Vertical);
            }
            foreach (Control child in children)
            {
                int row = table.GetRow(child), span = table.GetRowSpan(child);
                if (row < 0 || span < 2 || row + span > heights.Length || ContainsGrid(child)) continue;
                int required = DesiredHeight(child) + child.Margin.Vertical, available = Enumerable.Range(row, span).Sum(i => heights[i]);
                if (available < required) heights[row + span - 1] += required - available;
            }
            // A summary grid beside an editor follows that editor's measured
            // height. Only rows made entirely of grids consume spare height.
            foreach (Control child in children)
            {
                int row = table.GetRow(child);
                if (row >= 0 && row < flexible.Length && !ContainsGrid(child) &&
                    (IsPlainField(child) || child.Controls.Count > 0)) flexible[row] = false;
            }
            var actionHeights = PetroXActionLayout.RequiredRowHeights(table);
            bool rowsChanged = false;
            for (int row = 0; row < table.RowStyles.Count; row++)
            {
                int actionHeight; actionHeights.TryGetValue(row, out actionHeight);
                heights[row] = Math.Max(heights[row], actionHeight);
                SizeType type = flexible[row] ? SizeType.Percent : SizeType.Absolute;
                float height = flexible[row] ? 100f : heights[row];
                if (table.RowStyles[row].SizeType != type) { table.RowStyles[row].SizeType = type; rowsChanged = true; }
                if (table.RowStyles[row].Height != height) { table.RowStyles[row].Height = height; rowsChanged = true; }
            }
            if (!flexible.Any(value => value) && (table.Dock == DockStyle.Top || table.Dock == DockStyle.Bottom || table.Dock == DockStyle.None))
            {
                table.Height = heights.Sum();
                if (table.Dock == DockStyle.None && !string.Equals(table.Tag as string, "PetroX.MenuHeader", StringComparison.Ordinal))
                {
                    Size content = MinimumContent(table);
                    table.Width = Math.Max(originalTable == null ? 0 : originalTable.Bounds.Width, content.Width);
                }
            }
            if (rowsChanged) table.PerformLayout();
        }

        private static void FitFieldTableColumns(TableLayoutPanel table, Control[] children, Geometry originalTable)
        {
            PetroXLabeledField[] composites = children.OfType<PetroXLabeledField>().ToArray();
            if (composites.Length > 0) { FitCompositeTableColumns(table, composites, originalTable); return; }
            var groups = new List<TableBand>();
            bool rtl = table.RightToLeft == RightToLeft.Yes;
            foreach (Control label in children.Where(PetroXCompactFields.IsAssociatedLabel))
            {
                Control input = PetroXCompactFields.AssociatedInput(label);
                if (input == null || input.Parent != table) continue;
                int captionColumn = table.GetColumn(label), inputColumn = table.GetColumn(input);
                int start = Math.Min(captionColumn, inputColumn);
                int end = Math.Max(captionColumn + table.GetColumnSpan(label), inputColumn + table.GetColumnSpan(input));
                Control current = input;
                while (true)
                {
                    int nextColumn = rtl ? table.GetColumn(current) + table.GetColumnSpan(current) : table.GetColumn(current) - 1;
                    if (nextColumn < 0 || nextColumn >= table.ColumnCount) break;
                    Control next = table.GetControlFromPosition(nextColumn, table.GetRow(input));
                    if (next == null || !IsPlainField(next) || table.GetRow(next) != table.GetRow(input)) break;
                    start = Math.Min(start, table.GetColumn(next));
                    end = Math.Max(end, table.GetColumn(next) + table.GetColumnSpan(next)); current = next;
                }
                TableBand group = groups.FirstOrDefault(band => band.LabelColumn == captionColumn);
                if (group == null) { group = new TableBand { Start = start, End = end, LabelColumn = captionColumn }; groups.Add(group); }
                group.Start = Math.Min(group.Start, start); group.End = Math.Max(group.End, end); group.Labels.Add(label);
            }
            if (groups.Count == 0) return;
            // A full-row input can span the cells used by two shorter fields.
            // Those subordinate captions stay in their original cells.
            var bands = groups.Where(group => !groups.Any(other => other != group && other.Start <= group.Start &&
                other.End >= group.End && (other.Start < group.Start || other.End > group.End) && other.Labels.Count >= group.Labels.Count)).ToArray();
            if (bands.Length == 0) return;
            int captionWidth = groups.SelectMany(group => group.Labels).Max(label => TextWidth(label) + label.Padding.Horizontal +
                label.Margin.Horizontal + (int)Math.Ceiling(2 * ScaleFactor));
            foreach (int column in groups.Select(group => group.LabelColumn).Distinct())
            {
                if (column < 0 || column >= table.ColumnStyles.Count) continue;
                table.ColumnStyles[column].SizeType = SizeType.Absolute; table.ColumnStyles[column].Width = captionWidth;
                foreach (Control label in groups.Where(group => group.LabelColumn == column).SelectMany(group => group.Labels))
                    label.MinimumSize = new Size(Math.Max(1, captionWidth - label.Margin.Horizontal), label.MinimumSize.Height);
            }
            int[] originalWidths = originalTable?.ColumnWidths;
            if (originalWidths == null || originalWidths.Length < table.ColumnCount) originalWidths = table.GetColumnWidths();
            int bandWidth = bands.Select(band => Enumerable.Range(band.Start, band.End - band.Start).Sum(column => originalWidths[column]))
                .Concat(bands.Select(band => groups.Where(group => group.LabelColumn >= band.Start && group.LabelColumn < band.End).Sum(group => captionWidth) +
                    children.Where(child => IsPlainField(child) && table.GetColumn(child) >= band.Start && table.GetColumn(child) < band.End)
                        .Select(child => OriginalBounds(child).Width + child.Padding.Horizontal + child.Margin.Horizontal).DefaultIfEmpty((int)Math.Ceiling(64 * ScaleFactor)).Max()))
                .DefaultIfEmpty(0).Max();
            foreach (TableBand band in bands)
            {
                var labelColumns = new HashSet<int>(groups.Where(group => group.LabelColumn >= band.Start && group.LabelColumn < band.End).Select(group => group.LabelColumn));
                int[] inputs = Enumerable.Range(band.Start, band.End - band.Start).Where(column => !labelColumns.Contains(column)).ToArray();
                if (inputs.Length == 0) continue;
                int remaining = Math.Max(inputs.Length, bandWidth - captionWidth * labelColumns.Count);
                int totalOriginal = inputs.Sum(column => Math.Max(1, originalWidths[column]));
                int assigned = 0;
                for (int index = 0; index < inputs.Length; index++)
                {
                    int column = inputs[index];
                    int width = index == inputs.Length - 1 ? remaining - assigned : Math.Max(1, (int)Math.Floor(remaining * Math.Max(1, originalWidths[column]) / (double)totalOriginal));
                    table.ColumnStyles[column].SizeType = SizeType.Absolute; table.ColumnStyles[column].Width = width; assigned += width;
                }
            }
        }

        private static void FitCompositeTableColumns(TableLayoutPanel table, PetroXLabeledField[] fields, Geometry originalTable)
        {
            int captionWidth = fields.Max(field => field.PreferredLabelWidth);
            foreach (PetroXLabeledField field in fields) field.LabelWidth = captionWidth;
            var groups = fields.GroupBy(table.GetColumn).Select(group => new TableBand
            { Start = group.Key, End = group.GroupBy(field => table.GetColumn(field) + table.GetColumnSpan(field))
                .OrderByDescending(ends => ends.Count()).ThenByDescending(ends => ends.Key).First().Key, LabelColumn = group.Key }).ToArray();
            foreach (TableBand group in groups) group.Labels.AddRange(fields.Where(field => table.GetColumn(field) == group.Start));
            var bands = groups.Where(group => !groups.Any(other => other != group && other.Start <= group.Start && other.End >= group.End &&
                (other.Start < group.Start || other.End > group.End) && other.Labels.Count >= group.Labels.Count)).ToArray();
            int[] originalWidths = originalTable?.ColumnWidths;
            if (originalWidths == null || originalWidths.Length < table.ColumnCount) originalWidths = table.GetColumnWidths();
            int commonWidth = bands.Select(band => Enumerable.Range(band.Start, band.End - band.Start).Sum(column => originalWidths[column])).DefaultIfEmpty(0).Max();
            int naturalWidth = 0;
            foreach (TableBand band in bands)
            {
                int required = fields.Where(field => table.GetColumn(field) >= band.Start && table.GetColumn(field) + table.GetColumnSpan(field) <= band.End)
                    .GroupBy(table.GetRow).Select(row => row.Sum(field => captionWidth + field.Margin.Horizontal + field.Inputs.Sum(input =>
                        input.Padding.Horizontal + Math.Min(OriginalBounds(input).Width, (int)Math.Ceiling(64 * ScaleFactor))))).DefaultIfEmpty(0).Max();
                commonWidth = Math.Max(commonWidth, required);
                naturalWidth = Math.Max(naturalWidth, required);
                int bandWeight = Enumerable.Range(band.Start, band.End - band.Start).Sum(column => Math.Max(1, originalWidths[column]));
                foreach (PetroXLabeledField field in fields.Where(field => field.Inputs.Any(input => input is DateTimePicker)
                    && table.GetColumn(field) >= band.Start && table.GetColumn(field) + table.GetColumnSpan(field) <= band.End))
                {
                    int fieldWeight = Enumerable.Range(table.GetColumn(field), table.GetColumnSpan(field)).Sum(column => Math.Max(1, originalWidths[column]));
                    int minimum = captionWidth + field.Margin.Horizontal + 2 + field.Inputs.Sum(input => MinimumInputWidth(input) + input.Padding.Horizontal)
                        + Math.Max(0, field.Inputs.Count - 1);
                    int requiredBand = (int)Math.Ceiling(minimum * bandWeight / (double)fieldWeight) + band.End - band.Start;
                    commonWidth = Math.Max(commonWidth, requiredBand);
                    naturalWidth = Math.Max(naturalWidth, requiredBand);
                }
            }
            if (bands.Length > 0)
            {
                var occupied = new HashSet<int>(bands.SelectMany(band => Enumerable.Range(band.Start, band.End - band.Start)));
                int[] spacers = Enumerable.Range(0, table.ColumnStyles.Count).Where(column => !occupied.Contains(column) && table.ColumnStyles[column].SizeType == SizeType.Percent).ToArray();
                bool emptySpacers = spacers.Length > 0 && !table.Controls.Cast<Control>().Where(IsPlainField).Any(field =>
                    spacers.Any(column => table.GetColumn(field) <= column && table.GetColumn(field) + table.GetColumnSpan(field) > column));
                if (bands.Length > 1 && occupied.Count == table.ColumnCount &&
                    (table.Dock == DockStyle.Top || table.Dock == DockStyle.Bottom || table.Dock == DockStyle.Fill))
                {
                    // WinForms gives unused width in an absolute-column table to
                    // its last column. Share it among complete peer field bands.
                    int available = Math.Max(0, table.ClientSize.Width - table.Padding.Horizontal) / bands.Length;
                    commonWidth = Math.Max(naturalWidth, available);
                }
                if (emptySpacers)
                {
                    int outside = Enumerable.Range(0, table.ColumnStyles.Count).Where(column => !occupied.Contains(column) && table.ColumnStyles[column].SizeType == SizeType.Absolute)
                        .Sum(column => (int)Math.Ceiling(table.ColumnStyles[column].Width));
                    int available = Math.Max(0, table.ClientSize.Width - table.Padding.Horizontal - outside) / bands.Length;
                    if (available >= naturalWidth) commonWidth = Math.Min(commonWidth, available);
                }
            }
            foreach (TableBand band in bands)
            {
                int totalOriginal = Enumerable.Range(band.Start, band.End - band.Start).Sum(column => Math.Max(1, originalWidths[column]));
                int assigned = 0;
                for (int column = band.Start; column < band.End; column++)
                {
                    int width = column == band.End - 1 ? commonWidth - assigned : Math.Max(1, (int)Math.Floor(commonWidth * Math.Max(1, originalWidths[column]) / (double)totalOriginal));
                    table.ColumnStyles[column].SizeType = SizeType.Absolute; table.ColumnStyles[column].Width = width; assigned += width;
                }
            }
            foreach (PetroXLabeledField field in fields) field.LayoutField();
        }

        private static Size MinimumContent(Control control)
        {
            if (control is PL.PetroXMenuLayout) return Size.Empty;
            if (control is FlowLayoutPanel flow) return flow.GetPreferredSize(new Size(Math.Max(1, flow.ClientSize.Width), 0));
            if (control is SuperTabControl tabs && !(tabs is special_layout.CustomTabControl) && !ContainsGrid(tabs)) return new Size(0, TabContentHeight(tabs));
            if (control is DataGridView) return new Size((int)Math.Ceiling(96 * ScaleFactor), (int)Math.Ceiling(60 * ScaleFactor));
            var table = control as TableLayoutPanel;
            if (table != null)
            {
                int height = table.RowStyles.Cast<RowStyle>().Sum(style => style.SizeType == SizeType.Percent
                    ? (int)Math.Ceiling(60 * ScaleFactor) : (int)Math.Ceiling(style.Height));
                int[] widths = table.GetColumnWidths();
                int width = 0;
                for (int i = 0; i < widths.Length; i++)
                {
                    bool percent = i < table.ColumnStyles.Count && table.ColumnStyles[i].SizeType == SizeType.Percent;
                    if (!percent) width += widths[i];
                    else width += table.Controls.Cast<Control>().Where(c => LocallyVisible(c) && table.GetColumn(c) == i && table.GetColumnSpan(c) == 1)
                        .Select(c => ContainsGrid(c) ? (int)Math.Ceiling(96 * ScaleFactor) : MinimumContent(c).Width).DefaultIfEmpty(0).Max();
                }
                return new Size(width, height);
            }
            int minimumWidth = 0, fixedHeight = 0, fillHeight = 0;
            foreach (Control child in control.Controls)
            {
                if (!LocallyVisible(child) || IsDashboard(child)) continue;
                Size size = child is TableLayoutPanel || child.Controls.Count > 0 && !(child is ComboBox) && !(child is TextBoxBase)
                    ? MinimumContent(child) : new Size(child is DataGridView ? (int)Math.Ceiling(96 * ScaleFactor) : child.Width, DesiredHeight(child));
                if (child.Dock == DockStyle.Top || child.Dock == DockStyle.Bottom) fixedHeight += size.Height;
                else if (child.Dock == DockStyle.Fill) fillHeight = Math.Max(fillHeight, size.Height);
                else fillHeight = Math.Max(fillHeight, child.Top + size.Height);
                minimumWidth = Math.Max(minimumWidth, (child.Dock == DockStyle.None ? child.Left : 0) + size.Width);
            }
            PlainLayoutState plain;
            int minimumHeight = PlainLayouts.TryGetValue(control, out plain) && plain.MinimumHeight > 0
                ? plain.MinimumHeight : fixedHeight + fillHeight;
            if (plain != null) minimumWidth = Math.Max(minimumWidth, plain.MinimumWidth);
            return new Size(minimumWidth, minimumHeight);
        }

        [DllImport("user32.dll")] private static extern bool SetProcessDPIAware();
        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect { internal int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)]
        private struct NativeDateInfo
        {
            internal int Size;
            internal NativeRect Check;
            internal int CheckState;
            internal NativeRect Button;
            internal int ButtonState;
            internal IntPtr Edit, Spinner, Calendar;
        }
        [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref NativeDateInfo info);
        [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref Size size);
        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr window);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr window, IntPtr dc);
        [DllImport("gdi32.dll")] private static extern int GetDeviceCaps(IntPtr dc, int index);
    }
}
