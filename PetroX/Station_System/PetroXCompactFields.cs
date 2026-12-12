using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Padding = System.Windows.Forms.Padding;

namespace Station_System
{
    // Resolve legacy captions once, then adopt their exact controls into reusable
    // field components. Existing form fields, bindings and event handlers survive.
    internal static class PetroXCompactFields
    {
        private sealed class Pair
        {
            internal TableLayoutPanel Table;
            internal Control Owner;
            internal Control Label, Input;
            internal Control EditorHost;
            internal List<Control> Inputs = new List<Control>();
            internal DisplayPreferences Preferences;
            internal PetroXLabeledField Wrapper;
            internal bool Preview, Stacked, LabelOnRight, Wrapping;
            internal Control Parent => (Control)Wrapper ?? Table ?? Owner;
            internal bool Active => !Label.IsDisposed && Label.Parent == Parent && Inputs.All(input => !input.IsDisposed &&
                (input.Parent == Parent || EditorHost != null && input.Parent == EditorHost && EditorHost.Parent == Parent));
        }
        private sealed class FieldState
        {
            internal Pair Pair;
            internal bool IsLabel, Hooked, CompositeInput, ReceiptFilter;
            internal FrameWindow Window;
            internal BorderStyle? OriginalBorder;
            internal string OriginalBorderClass;
            internal bool? OriginalFocusHighlight;
            internal bool? OriginalAutoSize;
        }
        private sealed class TableState
        {
            internal bool Applying, Hooked;
            internal TableLayoutPanelCellBorderStyle? OriginalCellBorder;
            internal readonly List<Pair> Pairs = new List<Pair>();
        }
        private sealed class PlainState
        {
            internal bool Applying, Hooked;
            internal readonly List<Pair> Pairs = new List<Pair>();
        }
        private sealed class Candidate
        {
            internal Control Label, Input;
            internal bool Stacked, LabelOnRight;
            internal int Score;
        }
        private static readonly ConditionalWeakTable<Control, FieldState> fields = new ConditionalWeakTable<Control, FieldState>();
        private static readonly ConditionalWeakTable<TableLayoutPanel, TableState> tables = new ConditionalWeakTable<TableLayoutPanel, TableState>();
        private static readonly ConditionalWeakTable<Control, PlainState> plainParents = new ConditionalWeakTable<Control, PlainState>();
        private static readonly Dictionary<string, Font> labelFonts = new Dictionary<string, Font>(StringComparer.Ordinal);
        private static readonly Action<Control> RecreateEditorHandle = (Action<Control>)Delegate.CreateDelegate(
            typeof(Action<Control>), typeof(Control).GetMethod("RecreateHandle", BindingFlags.Instance | BindingFlags.NonPublic));

        internal static void AddToFieldHost(Control host, Control child)
        {
            // These native controls remember their original notification window. A live
            // picker moved with SetParent alone can display a new day while Value stays stale.
            bool recreate = child.IsHandleCreated && (child is DateTimePicker ||
                child is ComboBox combo && combo.DrawMode != DrawMode.Normal);
            if (recreate) _ = host.Handle;
            host.Controls.Add(child);
            if (recreate) RecreateEditorHandle(child);
        }

        internal static bool IsAssociatedLabel(Control control)
        {
            if (!IsLabel(control) || PetroXDisplay.Excluded(control)) return false;
            if (control.Parent is PetroXLabeledField composite && composite.LabelControl == control) return true;
            if (IsPaired(control)) return true;
            if (control.Parent is TableLayoutPanel table) return FindInput(table, control) != null;
            return IsPlainParent(control.Parent) && PlainCandidates(control.Parent).Any(candidate => candidate.Label == control);
        }
        internal static bool IsPaired(Control control)
        {
            PetroXLabeledField composite = ComponentFor(control);
            if (composite != null)
                return composite.LabelControl == control || composite.Inputs.Contains(control);
            FieldState state; return control != null && fields.TryGetValue(control, out state) && state.Pair != null && state.Pair.Active;
        }
        internal static Control AssociatedInput(Control label)
        {
            if (label?.Parent is PetroXLabeledField composite && composite.LabelControl == label) return composite.InputControl;
            FieldState state;
            return IsLabel(label) && fields.TryGetValue(label, out state) && state.Pair != null && state.Pair.Active
                ? state.Pair.Input : null;
        }
        internal static PetroXLabeledField ComponentFor(Control control)
        {
            for (Control parent = control?.Parent; parent != null; parent = parent.Parent)
                if (parent is PetroXLabeledField composite) return composite;
            return null;
        }
        internal static void ApplyInputSpacing(Control input)
        {
            if (input == null || input.IsDisposed || !IsInput(input)) return;
            FieldState state = fields.GetValue(input, control => new FieldState());
            if (state.Window == null) state.Window = new FrameWindow(input, state);
            state.Window.Attach();
            state.Window.ApplyPadding();
        }

        internal static void ConfigureReportDate(DateTimePicker date)
        {
            PetroXDisplay.ApplyDateFormat(date);
            ApplyInputSpacing(date);
        }
        internal static void ConfigureCompositeInput(Control input)
        {
            if (input == null || input.IsDisposed || !IsInput(input)) return;
            FieldState state = fields.GetValue(input, control => new FieldState());
            state.Pair = null;
            state.CompositeInput = true;
            RemoveBorder(input, state);
            if (state.Window == null) state.Window = new FrameWindow(input, state);
            state.Window.Attach();
            state.Window.ApplyPadding();
            input.Invalidate(true);
        }
        internal static void ArrangeStandardInput(Control input, Rectangle bounds)
        {
            input.Bounds = bounds;
            if (input.IsHandleCreated && input.Height != bounds.Height && (input is ComboBox || input is DateTimePicker))
                SetWindowPos(input.Handle,IntPtr.Zero,bounds.X,bounds.Y,bounds.Width,bounds.Height,0x0004 | 0x0010);
        }
        internal static void ConfigureReceiptFilterInput(Control input)
        {
            fields.GetValue(input, control => new FieldState()).ReceiptFilter = true;
            ConfigureCompositeInput(input);
            input.GotFocus += (s,e) => input.Invalidate();
            input.LostFocus += (s,e) => input.Invalidate();
        }
        internal static void Apply(Control root)
        {
            if (root == null || root.IsDisposed || PetroXDisplay.Excluded(root)) return;
            if (root is PetroXLabeledField composite) { composite.ApplyPreferences(); return; }
            if (root is TableLayoutPanel table) ApplyTable(table);
            else if (IsPlainParent(root)) ApplyPlain(root);
            foreach (Control child in root.Controls.Cast<Control>().ToArray()) Apply(child);
        }
        internal static void Refresh(Control root)
        {
            if (root == null || root.IsDisposed || PetroXDisplay.Excluded(root)) return;
            if (root is PetroXLabeledField composite) { composite.LayoutField(); return; }
            if (root is TableLayoutPanel table)
            {
                TableState state;
                if (tables.TryGetValue(table, out state))
                {
                    foreach (Pair pair in state.Pairs)
                    {
                        if (!pair.Preview) pair.Preferences = PetroXDisplay.Current;
                        if (pair.Active) { pair.Label.Invalidate(); foreach (Control input in pair.Inputs) input.Invalidate(true); }
                    }
                    table.Invalidate();
                }
            }
            else
            {
                PlainState state;
                if (plainParents.TryGetValue(root, out state))
                {
                    foreach (Pair pair in state.Pairs)
                    {
                        pair.Preferences = PetroXDisplay.Current;
                        if (pair.Active) { pair.Label.Invalidate(); foreach (Control input in pair.Inputs) input.Invalidate(true); }
                    }
                    root.Invalidate();
                }
            }
            foreach (Control child in root.Controls.Cast<Control>().ToArray()) Refresh(child);
        }
        internal static void ApplyPreview(TableLayoutPanel table, Control label, Control input, DisplayPreferences preferences)
        {
            if (table == null || label == null || input == null || preferences == null) return;
            TableState state = tables.GetValue(table, key => new TableState());
            if (!state.OriginalCellBorder.HasValue) state.OriginalCellBorder = table.CellBorderStyle;
            table.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
            Pair pair = state.Pairs.FirstOrDefault(p => p.Label == label && p.Input == input);
            if (pair == null) { pair = new Pair { Table = table, Label = label, Input = input, Inputs = new List<Control> { input }, Preview = true }; state.Pairs.Add(pair); }
            pair.Preferences = preferences;
            pair.LabelOnRight = table.GetPositionFromControl(label).Column < table.GetPositionFromControl(input).Column
                ? table.RightToLeft == RightToLeft.Yes : table.RightToLeft != RightToLeft.Yes;
            ConfigurePair(pair);
            HookTable(table, state);
        }

        internal static void ReplaceWithComponents(Control root)
        {
            if (root == null || root.IsDisposed || PetroXDisplay.Excluded(root) || root is PetroXLabeledField) return;
            if (root is TableLayoutPanel table)
            {
                TableState state;
                if (tables.TryGetValue(table, out state))
                {
                    bool previous = state.Applying; state.Applying = true;
                    try { foreach (Pair pair in state.Pairs.ToArray()) WrapPair(pair); }
                    finally { state.Applying = previous; }
                }
            }
            else
            {
                PlainState state;
                if (plainParents.TryGetValue(root, out state))
                {
                    bool previous = state.Applying; state.Applying = true;
                    try { foreach (Pair pair in state.Pairs.ToArray()) WrapPair(pair); }
                    finally { state.Applying = previous; }
                }
            }
            foreach (Control child in root.Controls.Cast<Control>().ToArray()) ReplaceWithComponents(child);
        }

        private static void WrapPair(Pair pair)
        {
            if (pair.Wrapper != null || !pair.Active || pair.Preview) return;
            Control parent = pair.Parent;
            Rectangle originalBounds = PetroXDpi.OriginalBounds(pair.Label);
            Rectangle bounds = pair.Label.Bounds;
            Control[] slots = pair.EditorHost == null ? pair.Inputs.ToArray() : new[] { pair.EditorHost };
            foreach (Control input in slots)
            { originalBounds = Rectangle.Union(originalBounds, PetroXDpi.OriginalBounds(input)); bounds = Rectangle.Union(bounds, input.Bounds); }
            int index = parent.Controls.GetChildIndex(pair.EditorHost ?? pair.Input), row = -1, column = -1, columns = 1, rows = 1;
            AnchorStyles originalAnchor = (pair.EditorHost ?? pair.Input).Anchor;
            if (pair.Table != null)
            {
                row = pair.Table.GetRow(pair.Label);
                column = new[] { pair.Label }.Concat(slots).Min(control => pair.Table.GetColumn(control));
                columns = new[] { pair.Label }.Concat(slots).Max(control => pair.Table.GetColumn(control) + pair.Table.GetColumnSpan(control)) - column;
                rows = new[] { pair.Label }.Concat(slots).Max(control => pair.Table.GetRow(control) + pair.Table.GetRowSpan(control)) - row;
            }
            parent.SuspendLayout(); pair.Wrapping = true;
            try
            {
                PetroXLabeledField wrapper = pair.Input is ComboBox ? (PetroXLabeledField)new PetroXComboField(pair.Label, pair.Inputs, pair.LabelOnRight, pair.EditorHost)
                    : pair.Input is DateTimePicker ? new PetroXDateField(pair.Label, pair.Inputs, pair.LabelOnRight, pair.EditorHost)
                    : pair.Input is NumericUpDown ? new PetroXNumericField(pair.Label, pair.Inputs, pair.LabelOnRight, pair.EditorHost)
                    : new PetroXTextField(pair.Label, pair.Inputs, pair.LabelOnRight, pair.EditorHost);
                pair.Wrapper = wrapper;
                wrapper.Name = "field_" + pair.Input.Name;
                wrapper.Bounds = bounds;
                wrapper.TabIndex = pair.Inputs.Min(input => input.TabIndex);
                wrapper.TabStop = false;
                wrapper.Anchor = originalAnchor;
                if (pair.Table != null)
                {
                    wrapper.Dock = DockStyle.Fill;
                    pair.Table.Controls.Add(wrapper, column, row);
                    pair.Table.SetColumnSpan(wrapper, columns); pair.Table.SetRowSpan(wrapper, rows);
                }
                else { parent.Controls.Add(wrapper); parent.Controls.SetChildIndex(wrapper, Math.Min(index, parent.Controls.Count - 1)); }
                PetroXDpi.RegisterCompositeField(wrapper, pair.Label, slots, parent, originalBounds);
                wrapper.ApplyPreferences(pair.Preferences);
            }
            finally { pair.Wrapping = false; parent.ResumeLayout(true); }
        }

        private static bool IsLabel(Control control)
        { return (control is Label || control is LabelX) && !string.IsNullOrWhiteSpace(control.Text) && control.Text.IndexOf('\n') < 0; }
        private static bool IsInput(Control control)
        { return control is TextBoxBase || control is ComboBox || control is DateTimePicker || control is NumericUpDown; }
        private static bool IsPlainParent(Control control)
        { return control != null && !(control is TableLayoutPanel) && !(control is FlowLayoutPanel) && (control is Panel || control is GroupBox || control is Form); }
        private static bool IsPlainLabel(Control label)
        {
            if (!IsLabel(label) || label.Text.Length > 52) return false;
            string name = label.Name ?? "";
            foreach (string heading in new[] { "title", "heading", "header", "hint", "diagnostic", "message" })
                if (name.IndexOf(heading, StringComparison.OrdinalIgnoreCase) >= 0) return false;
            string text = label.Text.Trim();
            int placeholder;
            return !(text.StartsWith("label", StringComparison.OrdinalIgnoreCase) && int.TryParse(text.Substring(5), out placeholder));
        }
        private static IEnumerable<Candidate> PlainCandidates(Control parent)
        {
            var labels = parent.Controls.Cast<Control>().Where(IsPlainLabel).ToArray();
            var inputs = parent.Controls.Cast<Control>().Where(IsInput).ToArray();
            bool rtl = parent.RightToLeft == RightToLeft.Yes;
            float designScale = PetroXDisplay.DesignScaleFactor(parent);
            int gapLimit = (int)Math.Ceiling(36 * designScale);
            int edgeTolerance = (int)Math.Ceiling(2 * designScale);
            float captionScale;
            using (Graphics desktop = Graphics.FromHwnd(IntPtr.Zero))
                captionScale = Math.Max(1f, PetroXDpi.SystemDpi / desktop.DpiX);
            foreach (Control input in inputs)
                foreach (Control label in labels)
                {
                    Rectangle caption = PetroXDpi.OriginalBounds(label), entry = PetroXDpi.OriginalBounds(input);
                    FieldState labelState;
                    bool autoCaption = label is Label standard &&
                        (fields.TryGetValue(label, out labelState) && labelState.OriginalAutoSize.HasValue
                            ? labelState.OriginalAutoSize.Value : standard.AutoSize);
                    // Point-sized AutoSize captions measure in the font raster's DPI.
                    // Coordinate scaling may be larger (for example a virtual DPI
                    // preview), so compare their effective span in the same units.
                    if (autoCaption && captionScale > 1f && parent.FindForm()?.AutoScaleMode != AutoScaleMode.Dpi)
                        caption.Size = new Size((int)Math.Ceiling(caption.Width * captionScale), (int)Math.Ceiling(caption.Height * captionScale));
                    if (caption.Width < 1 || caption.Height < 1 || entry.Width < 1 || entry.Height < 1) continue;
                    int verticalOverlap = Math.Min(caption.Bottom, entry.Bottom) - Math.Max(caption.Top, entry.Top);
                    bool right = caption.Left >= entry.Right - edgeTolerance && caption.Left + caption.Width / 2 > entry.Left + entry.Width / 2;
                    bool left = caption.Right <= entry.Left + edgeTolerance && caption.Left + caption.Width / 2 < entry.Left + entry.Width / 2;
                    int gap = right ? Math.Max(0, caption.Left - entry.Right) : left ? Math.Max(0, entry.Left - caption.Right) : -1;
                    if (gap >= 0 && gap <= gapLimit && verticalOverlap * 2 >= Math.Min(caption.Height, entry.Height)
                        && caption.Width <= Math.Max(220 * designScale, entry.Width * 1.25))
                    {
                        yield return new Candidate { Label = label, Input = input, LabelOnRight = right,
                            Score = (right == rtl ? 0 : gapLimit + 1) + gap };
                        continue;
                    }
                    int aboveGap = entry.Top - caption.Bottom;
                    // An above caption must fit inside one field's horizontal span.
                    // Headings crossing several fields cannot claim a stacked input.
                    if (aboveGap < 0 || aboveGap > (int)Math.Ceiling(18 * designScale)
                        || caption.Left < entry.Left - gapLimit || caption.Right > entry.Right + gapLimit
                        || caption.Width > entry.Width * 1.25) continue;
                    int horizontalOverlap = Math.Min(caption.Right, entry.Right) - Math.Max(caption.Left, entry.Left);
                    if (horizontalOverlap * 4 < caption.Width * 3) continue;
                    yield return new Candidate { Label = label, Input = input, Stacked = true,
                        Score = 1000 + aboveGap * 2 + Math.Abs(caption.Left + caption.Width / 2 - entry.Left - entry.Width / 2) / 10 };
                }
        }
        private static void ApplyPlain(Control parent)
        {
            PlainState state = plainParents.GetValue(parent, key => new PlainState());
            if (state.Applying) return;
            state.Applying = true;
            try
            {
                var next = new List<Pair>();
                var usedLabels = new HashSet<Control>();
                var usedInputs = new HashSet<Control>();
                // Retain established relationships through font/row metrics refreshes.
                foreach (Pair pair in state.Pairs.Where(pair => pair.Active && IsPlainLabel(pair.Label)))
                {
                    next.Add(pair); usedLabels.Add(pair.Label); usedInputs.Add(pair.Input);
                    pair.Preferences = PetroXDisplay.Current; ConfigurePair(pair);
                }
                foreach (Candidate candidate in PlainCandidates(parent).OrderBy(candidate => candidate.Score))
                {
                    if (usedLabels.Contains(candidate.Label) || usedInputs.Contains(candidate.Input)) continue;
                    var pair = new Pair { Owner = parent, Label = candidate.Label, Input = candidate.Input,
                        Inputs = new List<Control> { candidate.Input }, Stacked = candidate.Stacked,
                        LabelOnRight = candidate.LabelOnRight, Preferences = PetroXDisplay.Current };
                    next.Add(pair); usedLabels.Add(pair.Label); usedInputs.Add(pair.Input); ConfigurePair(pair);
                }
                foreach (Pair old in state.Pairs.Where(pair => !next.Contains(pair)))
                {
                    FieldState field;
                    if (fields.TryGetValue(old.Label, out field)) field.Pair = null;
                    if (fields.TryGetValue(old.Input, out field)) { field.Pair = null; RestoreBorder(old.Input, field); }
                }
                state.Pairs.Clear(); state.Pairs.AddRange(next);
                if (!state.Hooked)
                {
                    state.Hooked = true;
                    parent.Layout += delegate { InvalidateOwner(parent); };
                    parent.SizeChanged += delegate { InvalidateOwner(parent); };
                    parent.Paint += delegate(object sender, PaintEventArgs e)
                    { foreach (Pair pair in state.Pairs) if (pair.Active) DrawPlainField(e.Graphics, pair); };
                    parent.ControlAdded += delegate { ApplyPlain(parent); };
                    parent.ControlRemoved += delegate { ApplyPlain(parent); };
                }
                parent.Invalidate();
            }
            finally { state.Applying = false; }
        }
        private static void InvalidateOwner(Control parent)
        { if (parent != null && !parent.IsDisposed) parent.Invalidate(); }
        private static Control FindInput(TableLayoutPanel table, Control label)
        {
            Control adjacent = FindAdjacentInput(table, label);
            if (adjacent != null) return adjacent;
            if (!IsPlainLabel(label) || table.GetRowSpan(label) != 1) return null;
            var position = table.GetPositionFromControl(label);
            if (position.Row < 0 || position.Column < 0 || position.Row + 1 >= table.RowCount) return null;
            Control below = table.GetControlFromPosition(position.Column, position.Row + 1);
            if (below == null || table.GetColumn(below) != position.Column || table.GetRow(below) != position.Row + 1
                || table.GetColumnSpan(below) != table.GetColumnSpan(label)) return null;
            if (IsInput(below)) return below;
            if (!(below is Panel || below is TableLayoutPanel)) return null;
            Control[] children = below.Controls.Cast<Control>().ToArray();
            var editors = children.Where(IsInput).ToArray();
            return editors.Length == 1 && children.All(control => IsInput(control) || control is Button || control is ButtonX)
                ? editors[0] : null;
        }
        private static Control FindAdjacentInput(TableLayoutPanel table, Control label)
        {
            if (!IsLabel(label) || table.GetRowSpan(label) != 1) return null;
            TableLayoutPanelCellPosition position = table.GetPositionFromControl(label);
            if (position.Row < 0 || position.Column < 0) return null;
            bool rtl = table.RightToLeft == RightToLeft.Yes;
            int adjacent = rtl ? position.Column + table.GetColumnSpan(label) : position.Column - 1;
            if (adjacent < 0 || adjacent >= table.ColumnCount) return null;
            Control candidate = table.GetControlFromPosition(adjacent, position.Row);
            if (candidate == null || !IsInput(candidate)) return null;
            var inputPosition = table.GetPositionFromControl(candidate);
            if (inputPosition.Row != position.Row) return null;
            // A multiline input may span several original rows. Decorate the empty
            // label area below it, without changing either control's original span.
            for (int row = position.Row + 1; row < position.Row + table.GetRowSpan(candidate); row++)
                for (int column = position.Column; column < position.Column + table.GetColumnSpan(label); column++)
                {
                    Control below = table.GetControlFromPosition(column, row);
                    if (below != null && below != label) return null;
                }
            // Exact adjacent cells prevent a caption from claiming an unrelated field
            // across an empty column, a nested panel, or a diagnostic heading.
            if (rtl && inputPosition.Column != adjacent || !rtl && inputPosition.Column + table.GetColumnSpan(candidate) != position.Column) return null;
            return candidate;
        }
        private static List<Control> FindInputs(TableLayoutPanel table, Control first)
        {
            var result = new List<Control> { first };
            bool rtl = table.RightToLeft == RightToLeft.Yes;
            Control current = first;
            while (true)
            {
                var position = table.GetPositionFromControl(current);
                int column = rtl ? position.Column + table.GetColumnSpan(current) : position.Column - 1;
                if (column < 0 || column >= table.ColumnCount) break;
                Control next = table.GetControlFromPosition(column, position.Row);
                if (next == null || !IsInput(next) || table.GetRowSpan(next) != table.GetRowSpan(first)) break;
                var nextPosition = table.GetPositionFromControl(next);
                if (nextPosition.Row != position.Row || (rtl ? nextPosition.Column != column : nextPosition.Column + table.GetColumnSpan(next) != position.Column)) break;
                result.Add(next); current = next;
            }
            return result;
        }
        private static void ApplyTable(TableLayoutPanel table)
        {
            TableState state = tables.GetValue(table, key => new TableState());
            if (state.Applying || state.Pairs.Any(p => p.Preview)) return;
            state.Applying = true;
            try
            {
                var pairedInputs = new HashSet<Control>();
                var next = state.Pairs.Where(pair => pair.Wrapper != null && pair.Active).ToList();
                foreach (Pair pair in next) { pair.Preferences = PetroXDisplay.Current; ConfigurePair(pair); }
                foreach (Control label in table.Controls.Cast<Control>().Where(IsLabel).ToArray())
                {
                    Control input = FindInput(table, label);
                    if (input == null || pairedInputs.Contains(input)) continue;
                    List<Control> inputs = table.GetRow(input) == table.GetRow(label) ? FindInputs(table, input) : new List<Control> { input };
                    if (inputs.Any(pairedInputs.Contains)) continue;
                    foreach (Control associated in inputs) pairedInputs.Add(associated);
                    Pair pair = state.Pairs.FirstOrDefault(p => p.Label == label && p.Input == input)
                        ?? new Pair { Table = table, Label = label, Input = input };
                    pair.Preferences = PetroXDisplay.Current;
                    pair.Inputs = inputs;
                    pair.EditorHost = input.Parent == table ? null : input.Parent;
                    pair.Stacked = pair.EditorHost != null || table.GetRow(input) != table.GetRow(label);
                    pair.LabelOnRight = pair.Stacked ? table.RightToLeft == RightToLeft.Yes : table.GetPositionFromControl(label).Column < table.GetPositionFromControl(input).Column
                        ? table.RightToLeft == RightToLeft.Yes : table.RightToLeft != RightToLeft.Yes;
                    next.Add(pair); ConfigurePair(pair);
                }
                foreach (Pair old in state.Pairs.Where(p => !next.Contains(p)).ToArray())
                {
                    FieldState labelState, inputState;
                    if (fields.TryGetValue(old.Label, out labelState)) labelState.Pair = null;
                    foreach (Control oldInput in old.Inputs)
                        if (fields.TryGetValue(oldInput, out inputState)) { inputState.Pair = null; RestoreBorder(oldInput, inputState); }
                }
                state.Pairs.Clear(); state.Pairs.AddRange(next);
                // The table is a layout container; each associated field paints
                // its own frame instead of inheriting a shared grid border.
                if (next.Count > 0)
                {
                    if (!state.OriginalCellBorder.HasValue) state.OriginalCellBorder = table.CellBorderStyle;
                    table.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
                }
                else if (state.OriginalCellBorder.HasValue) table.CellBorderStyle = state.OriginalCellBorder.Value;
                foreach (Control input in table.Controls.Cast<Control>().Where(IsInput))
                {
                    FieldState inputState;
                    if (fields.TryGetValue(input, out inputState) && inputState.Pair != null && !next.Any(p => p.Inputs.Contains(input)))
                    { inputState.Pair = null; RestoreBorder(input, inputState); }
                }
                HookTable(table, state);
            }
            finally { state.Applying = false; }
        }
        private static void HookTable(TableLayoutPanel table, TableState state)
        {
            if (state.Hooked) return;
            state.Hooked = true;
            // A table layout only moves its own frames. Reapplying every nested
            // field's theme here creates another layout while this one is running.
            table.Layout += delegate { if (!state.Applying && state.Pairs.Any(pair => pair.Wrapper == null && pair.Active)) table.Invalidate(); };
            table.Paint += delegate(object sender, PaintEventArgs e)
            { foreach (Pair pair in state.Pairs) if (pair.Active) DrawTableField(e.Graphics, pair); };
            table.ControlAdded += delegate { ApplyTable(table); };
            table.ControlRemoved += delegate { ApplyTable(table); };
        }
        private static Font LabelFont(DisplayStyle style, Control control)
        {
            float pointSize = style.FontSize * PetroXDpi.PointScale * PetroXDisplay.DesignPercentFactor(control);
            string key = style.FontFamily + "|" + pointSize + "|" + (int)style.FontStyle;
            Font font;
            if (!labelFonts.TryGetValue(key, out font)) { font = style.CreateFont(FontStyle.Regular, pointSize); labelFonts.Add(key, font); }
            return font;
        }
        private static void ConfigurePair(Pair pair)
        {
            if (pair.Wrapper != null) { pair.Wrapper.ApplyPreferences(pair.Preferences); return; }
            FieldState labelState = fields.GetValue(pair.Label, control => new FieldState { IsLabel = true });
            labelState.Pair = pair;
            if (pair.Table == null && pair.Label is Label originalLabel && !labelState.OriginalAutoSize.HasValue)
                labelState.OriginalAutoSize = originalLabel.AutoSize;
            float labelScale = PetroXDisplay.DesignScaleFactor(pair.Label);
            pair.Label.Padding = pair.Preferences.Label.GetPadding(labelScale);
            pair.Label.Margin = pair.Preferences.Label.GetMargin(labelScale);
            if (pair.Table != null) pair.Label.Dock = DockStyle.Fill;
            Color background = Color.FromArgb(pair.Preferences.Label.BackArgb);
            pair.Label.BackColor = background.A == 0 ? ParentBackground(pair.Parent) : background;
            pair.Label.ForeColor = Color.FromArgb(pair.Preferences.Label.ForeArgb);
            PetroXDisplay.SetControlFont(pair.Label, LabelFont(pair.Preferences.Label, pair.Label));
            ContentAlignment alignment = LabelAlignment(pair);
            if (pair.Label is Label label) { label.AutoSize = false; label.TextAlign = alignment; label.BorderStyle = BorderStyle.None; }
            if (pair.Label is LabelX labelX)
            {
                labelX.TextAlignment = alignment == ContentAlignment.MiddleLeft ? StringAlignment.Near
                    : alignment == ContentAlignment.MiddleRight ? StringAlignment.Far : StringAlignment.Center;
                labelX.TextLineAlignment = StringAlignment.Center;
                labelX.BackgroundStyle.Class = "";
            }
            if (!labelState.Hooked)
            {
                labelState.Hooked = true;
                pair.Label.Paint += delegate(object sender, PaintEventArgs e)
                { FieldState active; if (fields.TryGetValue((Control)sender, out active) && active.Pair != null && active.Pair.Active && active.Pair.Wrapper == null) DrawLabel(e.Graphics, (Control)sender, active.Pair); };
                pair.Label.LocationChanged += delegate { InvalidateOwner(labelState.Pair?.Parent); };
                pair.Label.SizeChanged += delegate { InvalidateOwner(labelState.Pair?.Parent); };
            }
            foreach (Control input in pair.Inputs)
            {
                FieldState inputState = fields.GetValue(input, control => new FieldState());
                inputState.Pair = pair;
                DisplayStyle inputStyle = InputStyle(pair.Preferences, input);
                float inputScale = PetroXDisplay.DesignScaleFactor(input);
                input.Padding = inputStyle.GetPadding(inputScale);
                input.Margin = inputStyle.GetMargin(inputScale);
                RemoveBorder(input, inputState);
                if (!inputState.Hooked)
                {
                    inputState.Hooked = true;
                    if (inputState.Window == null) inputState.Window = new FrameWindow(input, inputState);
                    input.BackColorChanged += delegate { input.Invalidate(true); InvalidateOwner(inputState.Pair?.Parent); };
                    input.GotFocus += delegate { InvalidateOwner(inputState.Pair?.Parent); };
                    input.LostFocus += delegate { InvalidateOwner(inputState.Pair?.Parent); };
                    input.LocationChanged += delegate { InvalidateOwner(inputState.Pair?.Parent); };
                    input.SizeChanged += delegate { InvalidateOwner(inputState.Pair?.Parent); };
                    input.ParentChanged += delegate
                    {
                        Pair previous = inputState.Pair;
                        if (previous != null && previous.Wrapping) return;
                        if (previous != null && (input.Parent != previous.Parent || !previous.Inputs.Contains(input)))
                        { inputState.Pair = null; RestoreBorder(input, inputState); }
                    };
                }
                inputState.Window.Attach(); inputState.Window.ApplyPadding(); input.Invalidate();
            }
            pair.Label.Invalidate();
            InvalidateOwner(pair.Parent);
        }
        private static DisplayStyle InputStyle(DisplayPreferences preferences, Control input)
        { return input is ComboBox ? preferences.ComboBox : input is DateTimePicker ? preferences.DateTime : preferences.TextBox; }
        private static ContentAlignment LabelAlignment(Pair pair)
        {
            switch (pair.Preferences.FieldLabelAlignment)
            {
                case FieldLabelAlignment.Left: return ContentAlignment.MiddleLeft;
                case FieldLabelAlignment.Center: return ContentAlignment.MiddleCenter;
                case FieldLabelAlignment.Right: return ContentAlignment.MiddleRight;
                default: return pair.LabelOnRight || pair.Stacked ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleRight;
            }
        }
        private static bool SeparateFrames(Pair pair)
        {
            Padding margin = pair.Label.Margin;
            // Matching vertical margins separate whole rows, while the label and
            // input still form one element. Per-segment horizontal gaps or uneven
            // vertical margins need individual outlines to leave that space clear.
            return margin.Horizontal > 0 || pair.Inputs.Any(input => input.Margin.Horizontal > 0 ||
                input.Margin.Top != margin.Top || input.Margin.Bottom != margin.Bottom);
        }
        private static Color ParentBackground(Control parent)
        {
            for (Control node = parent; node != null; node = node.Parent)
                if (node.BackColor.A == 255) return node.BackColor;
            return SystemColors.Control;
        }
        private static void RemoveBorder(Control input, FieldState state)
        {
            if (input is TextBoxBase text)
            { if (!state.OriginalBorder.HasValue) state.OriginalBorder = text.BorderStyle; text.BorderStyle = BorderStyle.None; }
            else if (input is NumericUpDown numeric)
            { if (!state.OriginalBorder.HasValue) state.OriginalBorder = numeric.BorderStyle; numeric.BorderStyle = BorderStyle.None; }
            if (input is TextBoxX textX)
            {
                if (state.OriginalBorderClass == null) state.OriginalBorderClass = textX.Border.Class;
                textX.Border.Class = "";
                textX.Border.BorderTop = textX.Border.BorderBottom = textX.Border.BorderLeft = textX.Border.BorderRight = eStyleBorderType.None;
                if (!state.OriginalFocusHighlight.HasValue) state.OriginalFocusHighlight = textX.FocusHighlightEnabled;
                textX.FocusHighlightEnabled = false;
            }
            if (input is ComboBoxEx comboX)
            {
                if (!state.OriginalFocusHighlight.HasValue) state.OriginalFocusHighlight = comboX.FocusHighlightEnabled;
                comboX.FocusHighlightEnabled = false;
            }
        }
        private static void RestoreBorder(Control input, FieldState state)
        {
            if (input.IsDisposed) return;
            if (state.OriginalBorder.HasValue)
            {
                if (input is TextBoxBase text) text.BorderStyle = state.OriginalBorder.Value;
                else if (input is NumericUpDown numeric) numeric.BorderStyle = state.OriginalBorder.Value;
            }
            if (input is TextBoxX textX)
            {
                if (state.OriginalBorderClass != null) textX.Border.Class = state.OriginalBorderClass;
                if (state.OriginalFocusHighlight.HasValue) textX.FocusHighlightEnabled = state.OriginalFocusHighlight.Value;
            }
            if (input is ComboBoxEx comboX && state.OriginalFocusHighlight.HasValue) comboX.FocusHighlightEnabled = state.OriginalFocusHighlight.Value;
            input.Invalidate();
        }
        private static void DrawLabel(Graphics graphics, Control label, Pair pair)
        {
            if (label.Width < 2 || label.Height < 2) return;
            using (var brush = new SolidBrush(label.BackColor)) graphics.FillRectangle(brush, label.ClientRectangle);
            Padding inset = label.Padding;
            Rectangle text = Rectangle.FromLTRB(1 + inset.Left, 1 + inset.Top,
                Math.Max(1 + inset.Left, label.ClientSize.Width - 1 - inset.Right),
                Math.Max(1 + inset.Top, label.ClientSize.Height - 1 - inset.Bottom));
            ContentAlignment alignment = LabelAlignment(pair);
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping;
            if (alignment == ContentAlignment.MiddleLeft) flags |= TextFormatFlags.Left;
            else if (alignment == ContentAlignment.MiddleRight) flags |= TextFormatFlags.Right;
            else flags |= TextFormatFlags.HorizontalCenter;
            if (label.RightToLeft == RightToLeft.Yes) flags |= TextFormatFlags.RightToLeft;
            // Physical alignment stays literal for both WinForms and DotNetBar;
            // the RTL flag controls text direction without mirroring the requested edge.
            TextRenderer.DrawText(graphics, label.Text, label.Font, text, label.Enabled ? label.ForeColor : SystemColors.GrayText, flags);
            if (SeparateFrames(pair))
            {
                using (var pen = new Pen(Color.FromArgb(pair.Preferences.FieldBorderArgb)))
                    graphics.DrawRectangle(pen, 0, 0, label.Width - 1, label.Height - 1);
                return;
            }
            if (pair.Table == null) { DrawPlainFrame(graphics, pair, label.Location); return; }
            using (var pen = new Pen(Color.FromArgb(pair.Preferences.FieldBorderArgb)))
            {
                // The right segment owns the divider and the outside right edge.
                graphics.DrawLine(pen, 0, 0, label.Width - 1, 0);
                graphics.DrawLine(pen, 0, 0, 0, label.Height - 1);
                graphics.DrawLine(pen, label.Width - 1, 0, label.Width - 1, label.Height - 1);
                if (label.Bottom == FieldBounds(pair).Bottom) graphics.DrawLine(pen, 0, label.Height - 1, label.Width - 1, label.Height - 1);
            }
        }
        private static Rectangle FieldBounds(Pair pair)
        {
            Rectangle result = pair.Label.Bounds;
            foreach (Control input in pair.Inputs) result = Rectangle.Union(result, input.Bounds);
            return result;
        }
        private static void DrawTableField(Graphics graphics, Pair pair)
        {
            if (pair.Wrapper != null) return;
            Rectangle bounds = FieldBounds(pair);
            if (bounds.Width < 2 || bounds.Height < 2) return;
            if (SeparateFrames(pair)) { DrawSeparateFields(graphics, pair); return; }
            foreach (Control input in pair.Inputs)
                using (var brush = new SolidBrush(input.BackColor)) graphics.FillRectangle(brush, input.Left, bounds.Top, input.Width, bounds.Height);
            using (var brush = new SolidBrush(pair.Label.BackColor)) graphics.FillRectangle(brush, pair.Label.Left, bounds.Top, pair.Label.Width, bounds.Height);
            using (var pen = new Pen(Color.FromArgb(pair.Preferences.FieldBorderArgb)))
            {
                graphics.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
                int divider = pair.LabelOnRight ? pair.Label.Left : pair.Label.Right;
                graphics.DrawLine(pen, divider, bounds.Top, divider, bounds.Bottom - 1);
            }
        }
        private static void DrawPlainField(Graphics graphics, Pair pair)
        {
            if (pair.Wrapper != null) return;
            Rectangle bounds = FieldBounds(pair);
            if (bounds.Width < 2 || bounds.Height < 2) return;
            if (SeparateFrames(pair)) { DrawSeparateFields(graphics, pair); return; }
            using (var brush = new SolidBrush(pair.Input.BackColor)) graphics.FillRectangle(brush, bounds);
            Rectangle segment = pair.Stacked
                ? Rectangle.FromLTRB(bounds.Left, bounds.Top, bounds.Right, pair.Input.Top)
                : pair.LabelOnRight
                    ? Rectangle.FromLTRB(pair.Input.Right, bounds.Top, bounds.Right, bounds.Bottom)
                    : Rectangle.FromLTRB(bounds.Left, bounds.Top, pair.Input.Left, bounds.Bottom);
            if (segment.Width > 0 && segment.Height > 0)
                using (var brush = new SolidBrush(pair.Label.BackColor)) graphics.FillRectangle(brush, segment);
            DrawPlainFrame(graphics, pair, Point.Empty);
        }
        private static void DrawSeparateFields(Graphics graphics, Pair pair)
        {
            using (var pen = new Pen(Color.FromArgb(pair.Preferences.FieldBorderArgb)))
                foreach (Control control in new[] { pair.Label }.Concat(pair.Inputs))
                {
                    Rectangle rectangle = control.Bounds;
                    if (rectangle.Width < 2 || rectangle.Height < 2) continue;
                    using (var brush = new SolidBrush(control.BackColor)) graphics.FillRectangle(brush, rectangle);
                    graphics.DrawRectangle(pen, rectangle.X, rectangle.Y, rectangle.Width - 1, rectangle.Height - 1);
                }
        }
        private static void DrawPlainFrame(Graphics graphics, Pair pair, Point origin)
        {
            Rectangle bounds = FieldBounds(pair); bounds.Offset(-origin.X, -origin.Y);
            if (bounds.Width < 2 || bounds.Height < 2) return;
            using (var pen = new Pen(Color.FromArgb(pair.Preferences.FieldBorderArgb)))
            {
                graphics.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
                if (pair.Stacked)
                    graphics.DrawLine(pen, bounds.Left, pair.Input.Top - origin.Y, bounds.Right - 1, pair.Input.Top - origin.Y);
                else
                {
                    int divider = (pair.LabelOnRight ? pair.Input.Right : pair.Input.Left) - origin.X;
                    graphics.DrawLine(pen, divider, bounds.Top, divider, bounds.Bottom - 1);
                }
            }
        }
        private static void DrawInput(Graphics graphics, Control input, Pair pair, bool outerCoordinates = false)
        {
            if (input.Width < 2 || input.Height < 2) return;
            int width = outerCoordinates ? input.Width : input.ClientSize.Width, height = outerCoordinates ? input.Height : input.ClientSize.Height;
            if (width < 2 || height < 2) return;
            using (var brush = new SolidBrush(input.BackColor))
            {
                // Native combo/date controls draw their own bezel. Erase only that
                // boundary after native painting, leaving text, arrow and focus intact.
                graphics.FillRectangle(brush, 0, 0, width, 1);
                graphics.FillRectangle(brush, 0, height - 1, width, 1);
                graphics.FillRectangle(brush, 0, 0, 1, height);
                graphics.FillRectangle(brush, width - 1, 0, 1, height);
                if (outerCoordinates)
                {
                    Padding inset = input.Padding;
                    graphics.FillRectangle(brush, 0, 0, width, inset.Top);
                    graphics.FillRectangle(brush, 0, height - inset.Bottom, width, inset.Bottom);
                    graphics.FillRectangle(brush, 0, 0, inset.Left, height);
                    graphics.FillRectangle(brush, width - inset.Right, 0, inset.Right, height);
                }
            }
            if (SeparateFrames(pair))
            {
                using (var pen = new Pen(Color.FromArgb(pair.Preferences.FieldBorderArgb))) graphics.DrawRectangle(pen, 0, 0, width - 1, height - 1);
            }
            else if (pair.Table == null) DrawPlainFrame(graphics, pair, input.Location);
            else
                using (var pen = new Pen(Color.FromArgb(pair.Preferences.FieldBorderArgb)))
                {
                    graphics.DrawLine(pen, 0, 0, width - 1, 0);
                    if (input.Bottom == FieldBounds(pair).Bottom) graphics.DrawLine(pen, 0, height - 1, width - 1, height - 1);
                    if (pair.Inputs.Last() == input)
                    {
                        int outside = pair.LabelOnRight ? 0 : width - 1;
                        graphics.DrawLine(pen, outside, 0, outside, height - 1);
                    }
                }
            if (outerCoordinates) graphics.TranslateTransform(input.Padding.Left, input.Padding.Top);
            DrawFlatDropDown(graphics, input);
            if (outerCoordinates) graphics.TranslateTransform(-input.Padding.Left, -input.Padding.Top);
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect { internal int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)]
        private struct ComboInfo
        { internal int Size; internal NativeRect Item, Button; internal int ButtonState; internal IntPtr Combo, ItemWindow, ListWindow; }
        internal static IntPtr GetComboEditHandle(ComboBox combo)
        {
            var info = new ComboInfo { Size = Marshal.SizeOf(typeof(ComboInfo)) };
            return GetComboBoxInfo(combo.Handle, ref info) ? info.ItemWindow : IntPtr.Zero;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct DateInfo
        { internal int Size; internal NativeRect Check; internal int CheckState; internal NativeRect Button; internal int ButtonState; internal IntPtr Edit, UpDown, Calendar; }
        private static void DrawFlatDropDown(Graphics graphics, Control input)
        {
            NativeRect button;
            if (input is ComboBox combo && combo.DropDownStyle != ComboBoxStyle.Simple)
            {
                var info = new ComboInfo { Size = Marshal.SizeOf(typeof(ComboInfo)) };
                if (!GetComboBoxInfo(input.Handle, ref info)) return;
                button = info.Button;
            }
            else if (input is DateTimePicker date && !date.ShowUpDown)
            {
                var info = new DateInfo { Size = Marshal.SizeOf(typeof(DateInfo)) };
                SendMessage(input.Handle, 0x100E, IntPtr.Zero, ref info);
                button = info.Button;
            }
            else return;
            if (button.Right <= button.Left) return;
            int left = button.Left, right = button.Right;
            if (left < 0 || right > input.ClientSize.Width)
            { Point point = input.PointToClient(new Point(left, button.Top)); right = point.X + button.Right - button.Left; left = point.X; }
            Rectangle area = Rectangle.FromLTRB(Math.Max(1, left - 1), 1, Math.Min(input.ClientSize.Width - 1, right + 1), input.ClientSize.Height - 1);
            if (area.Width <= 0 || area.Height <= 0) return;
            using (var brush = new SolidBrush(input.BackColor)) graphics.FillRectangle(brush, area);
            int centerX = area.Left + area.Width / 2, centerY = area.Top + area.Height / 2;
            using (var pen = new Pen(input.Enabled ? input.ForeColor : SystemColors.GrayText, 1.5f))
                graphics.DrawLines(pen, new[] { new Point(centerX - 3, centerY - 1), new Point(centerX, centerY + 2), new Point(centerX + 3, centerY - 1) });
        }

        private static bool DrawReceiptFilterFace(Graphics graphics, Control input)
        {
            bool mode = input is ComboBox;
            if (!mode) return false;

            var bounds = input.ClientRectangle;
            int arrow = RecordFormLayout.VoucherPixels(PetroXPeriodField.ReceiptArrowWidth);
            int edge = RecordFormLayout.VoucherPixels(PetroXPeriodField.ReceiptTextInset);
            var textBounds = mode ? Rectangle.FromLTRB(arrow,0,bounds.Width-edge,bounds.Height) :
                Rectangle.FromLTRB(edge,0,bounds.Width-arrow,bounds.Height);
            Color ink = input.Enabled ? input.ForeColor : SystemColors.GrayText;
            using (var fill = new SolidBrush(input.BackColor)) graphics.FillRectangle(fill, bounds);
            if (textBounds.Width > 0)
            {
                string text = input.Text;
                var flags = TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
                if (mode) flags |= TextFormatFlags.RightToLeft | TextFormatFlags.Right;
                TextRenderer.DrawText(graphics, text, input.Font, textBounds, ink, flags);
                if (mode && input.Focused) ControlPaint.DrawFocusRectangle(graphics, Rectangle.Inflate(bounds,-1,-1));
            }
            int x = mode ? arrow/2 : bounds.Right-arrow/2;
            int y = bounds.Top + bounds.Height/2;
            int radius = RecordFormLayout.VoucherPixels(3.5);
            using (var stroke = new Pen(ink,1.4f * PetroXDisplay.DesignScaleFactor(input)))
                graphics.DrawLines(stroke,new[] {new Point(x-radius,y-1),new Point(x,y+radius/2),new Point(x+radius,y-1)});
            return true;
        }

        private sealed class FrameWindow : NativeWindow
        {
            private readonly Control control;
            private readonly FieldState state;
            private bool painting;
            private IntPtr editBrush;
            private int editBrushColor;
            private Padding? appliedPadding;
            private bool printingClient;
            private bool InComposite
            {
                get
                {
                    for (Control ancestor = control.Parent; ancestor != null; ancestor = ancestor.Parent)
                        if (ancestor is PetroXLabeledField) return true;
                    return false;
                }
            }
            private Padding EffectivePadding => InComposite ? Padding.Empty : control.Padding;
            internal FrameWindow(Control control, FieldState state)
            {
                this.control = control; this.state = state;
                control.HandleCreated += delegate { appliedPadding = null; Attach(); ApplyPadding(); };
                control.HandleDestroyed += delegate { Detach(); };
                control.Disposed += delegate { Detach(); };
                control.PaddingChanged += delegate { ApplyPadding(); };
                control.ParentChanged += delegate { ApplyPadding(); };
            }
            internal void Attach()
            {
                if (!control.IsHandleCreated || control.IsDisposed) return;
                if (Handle != control.Handle)
                {
                    if (Handle != IntPtr.Zero) ReleaseHandle();
                    AssignHandle(control.Handle);
                }
                if ((state.Pair != null || state.CompositeInput) && control is DateTimePicker)
                {
                    int style = GetWindowLong(Handle, -16), extended = GetWindowLong(Handle, -20);
                    if ((style & 0x00800000) != 0 || (extended & 0x00000200) != 0)
                    {
                        SetWindowLong(Handle, -16, style & ~0x00800000);
                        SetWindowLong(Handle, -20, extended & ~0x00000200);
                        SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0004 | 0x0020 | 0x0010);
                    }
                }
            }
            internal void ApplyPadding()
            {
                if (control.IsDisposed || !control.IsHandleCreated || appliedPadding == EffectivePadding) return;
                appliedPadding = EffectivePadding;
                // Native inputs ignore Control.Padding. A nonclient inset keeps the
                // original control, caret, popup and data-binding behavior intact.
                SetWindowPos(control.Handle, IntPtr.Zero, 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0004 | 0x0020 | 0x0010);
                control.Invalidate(true);
            }
            internal void Detach()
            {
                if (editBrush != IntPtr.Zero) { DeleteObject(editBrush); editBrush = IntPtr.Zero; }
                if (Handle != IntPtr.Zero) ReleaseHandle();
            }
            protected override void WndProc(ref Message message)
            {
                bool printMessage = (message.Msg == 0x0317 || message.Msg == 0x0318) && message.WParam != IntPtr.Zero;
                bool nestedPrint = printMessage && printingClient;
                int savedDC = 0;
                if (printMessage && !nestedPrint && EffectivePadding != Padding.Empty)
                {
                    printingClient = true;
                    savedDC = SaveDC(message.WParam);
                    OffsetViewportOrgEx(message.WParam, EffectivePadding.Left, EffectivePadding.Top, IntPtr.Zero);
                }
                try { base.WndProc(ref message); }
                finally
                {
                    if (savedDC != 0) RestoreDC(message.WParam, savedDC);
                    if (printMessage && !nestedPrint) printingClient = false;
                }
                if (nestedPrint) return;
                if (control.IsDisposed) return;
                if (message.Msg == 0x0083 && message.LParam != IntPtr.Zero && EffectivePadding != Padding.Empty)
                {
                    // NCCALCSIZE_PARAMS starts with the same RECT when wParam is
                    // nonzero; wParam zero passes that RECT directly.
                    NativeRect area = (NativeRect)Marshal.PtrToStructure(message.LParam, typeof(NativeRect));
                    Padding inset = EffectivePadding;
                    area.Left = Math.Min(area.Right - 1, area.Left + inset.Left);
                    area.Top = Math.Min(area.Bottom - 1, area.Top + inset.Top);
                    area.Right = Math.Max(area.Left + 1, area.Right - inset.Right);
                    area.Bottom = Math.Max(area.Top + 1, area.Bottom - inset.Bottom);
                    Marshal.StructureToPtr(area, message.LParam, false);
                    return;
                }
                if (painting) return;
                if ((message.Msg == 0x000F || printMessage) && control is TextBox box && !(box is PL.PurchaseNumberBox) && !box.Multiline &&
                    !box.Focused && !box.UseSystemPasswordChar && box.PasswordChar == '\0' &&
                    dataAcess.DisplayNumbers.IsQuantity(box.Name))
                {
                    string display = dataAcess.DisplayNumbers.CellText(box.Text, box.Name);
                    if (display != null && display != box.Text)
                    {
                        using (Graphics g = printMessage ? Graphics.FromHdc(message.WParam) : Graphics.FromHwnd(Handle))
                        using (var brush = new SolidBrush(box.BackColor))
                        {
                            g.FillRectangle(brush, box.ClientRectangle);
                            var flags = TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;
                            flags |= box.TextAlign == HorizontalAlignment.Center ? TextFormatFlags.HorizontalCenter :
                                box.TextAlign == HorizontalAlignment.Right ? TextFormatFlags.Right : TextFormatFlags.Left;
                            TextRenderer.DrawText(g, display, box.Font, box.ClientRectangle, box.Enabled ? box.ForeColor : SystemColors.GrayText, flags);
                        }
                    }
                }
                bool paired = state.Pair != null && state.Pair.Active;
                bool composite = state.CompositeInput && InComposite;
                if (!paired && !composite && EffectivePadding == Padding.Empty) return;
                if (paired && (message.Msg == 0x0133 || message.Msg == 0x0138) && control is ComboBox)
                {
                    var info = new ComboInfo { Size = Marshal.SizeOf(typeof(ComboInfo)) };
                    if (GetComboBoxInfo(control.Handle, ref info) && info.ItemWindow == message.LParam && info.ItemWindow != IntPtr.Zero)
                    {
                        // Editable native combo text must share the input's background;
                        // otherwise a green focus surface surrounds a second white box.
                        int background = ColorRef(control.BackColor);
                        SetBkColor(message.WParam, background);
                        SetTextColor(message.WParam, ColorRef(control.Enabled ? control.ForeColor : SystemColors.GrayText));
                        if (editBrush == IntPtr.Zero || editBrushColor != background)
                        {
                            if (editBrush != IntPtr.Zero) DeleteObject(editBrush);
                            editBrush = CreateSolidBrush(background); editBrushColor = background;
                        }
                        message.Result = editBrush;
                    }
                    return;
                }
                if (message.Msg != 0x000F && message.Msg != 0x0317 && message.Msg != 0x0318 && message.Msg != 0x0085) return;
                painting = true;
                try
                {
                    bool print = (message.Msg == 0x0317 || message.Msg == 0x0318) && message.WParam != IntPtr.Zero;
                    if (EffectivePadding == Padding.Empty)
                    {
                        using (Graphics graphics = print ? Graphics.FromHdc(message.WParam) : Graphics.FromHwnd(Handle))
                        {
                            if (paired) DrawInput(graphics, control, state.Pair);
                            else if (composite && !(state.ReceiptFilter && DrawReceiptFilterFace(graphics,control)))
                            {
                                int width = control.ClientSize.Width, height = control.ClientSize.Height;
                                using (var brush = new SolidBrush(control.BackColor))
                                {
                                    graphics.FillRectangle(brush, 0, 0, width, 1);
                                    graphics.FillRectangle(brush, 0, height - 1, width, 1);
                                    graphics.FillRectangle(brush, 0, 0, 1, height);
                                    graphics.FillRectangle(brush, width - 1, 0, 1, height);
                                }
                                DrawFlatDropDown(graphics, control);
                            }
                        }
                    }
                    else
                    {
                        IntPtr dc = print ? message.WParam : GetWindowDC(Handle);
                        if (dc != IntPtr.Zero)
                            try
                            {
                                using (Graphics graphics = Graphics.FromHdc(dc))
                                {
                                    if (paired) DrawInput(graphics, control, state.Pair, true);
                                    else DrawUnpairedPadding(graphics, print);
                                }
                            }
                            finally { if (!print) ReleaseDC(Handle, dc); }
                    }
                }
                finally { painting = false; }
            }
            private void DrawUnpairedPadding(Graphics graphics, bool print)
            {
                Rectangle window;
                NativeRect nativeWindow;
                if (!GetWindowRect(Handle, out nativeWindow)) return;
                window = Rectangle.FromLTRB(nativeWindow.Left, nativeWindow.Top, nativeWindow.Right, nativeWindow.Bottom);
                Point origin = control.PointToScreen(Point.Empty);
                int clientLeft = origin.X - window.Left, clientTop = origin.Y - window.Top;
                Padding inset = EffectivePadding;
                Rectangle area = new Rectangle(clientLeft - inset.Left, clientTop - inset.Top,
                    control.ClientSize.Width + inset.Horizontal, control.ClientSize.Height + inset.Vertical);
                if (print) area = new Rectangle(0, 0, control.Width, control.Height);
                bool borderless = control is TextBoxBase text && text.BorderStyle == BorderStyle.None ||
                    control is NumericUpDown numeric && numeric.BorderStyle == BorderStyle.None;
                int edge = borderless ? 1 : 0;
                using (var brush = new SolidBrush(control.BackColor))
                {
                    graphics.FillRectangle(brush, area.Left, area.Top, area.Width, inset.Top + edge);
                    graphics.FillRectangle(brush, area.Left, area.Bottom - inset.Bottom - edge, area.Width, inset.Bottom + edge);
                    graphics.FillRectangle(brush, area.Left, area.Top, inset.Left + edge, area.Height);
                    graphics.FillRectangle(brush, area.Right - inset.Right - edge, area.Top, inset.Right + edge, area.Height);
                }
            }
        }
        [DllImport("user32.dll")] private static extern IntPtr GetWindowDC(IntPtr handle);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr handle, IntPtr dc);
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr handle, out NativeRect rectangle);
        [DllImport("gdi32.dll")] private static extern int SaveDC(IntPtr dc);
        [DllImport("gdi32.dll")] private static extern bool RestoreDC(IntPtr dc, int state);
        [DllImport("gdi32.dll")] private static extern bool OffsetViewportOrgEx(IntPtr dc, int x, int y, IntPtr point);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] private static extern int GetWindowLong(IntPtr handle, int index);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")] private static extern int SetWindowLong(IntPtr handle, int index, int value);
        [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr handle, IntPtr after, int x, int y, int width, int height, int flags);
        [DllImport("user32.dll")] private static extern bool GetComboBoxInfo(IntPtr handle, ref ComboInfo info);
        [DllImport("user32.dll", EntryPoint = "SendMessageW")] private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, ref DateInfo info);
        private static int ColorRef(Color color) { return color.R | color.G << 8 | color.B << 16; }
        [DllImport("gdi32.dll")] private static extern IntPtr CreateSolidBrush(int color);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr handle);
        [DllImport("gdi32.dll")] private static extern int SetBkColor(IntPtr context, int color);
        [DllImport("gdi32.dll")] private static extern int SetTextColor(IntPtr context, int color);
    }
}
