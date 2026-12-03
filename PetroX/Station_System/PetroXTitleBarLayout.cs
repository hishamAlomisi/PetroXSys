using System;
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
    internal sealed class PetroXTitleBarLayout
    {
        private static readonly ConditionalWeakTable<Control, PetroXTitleBarLayout> layouts = new ConditionalWeakTable<Control, PetroXTitleBarLayout>();
        private static readonly MethodInfo localVisible = typeof(Control).GetMethod("GetState", BindingFlags.Instance | BindingFlags.NonPublic);
        private readonly Control host;
        private bool arranging;

        private PetroXTitleBarLayout(Control control)
        {
            host = control;
            host.Layout += delegate { Arrange(); };
        }

        internal static bool IsTitleBar(Control control)
        {
            if (!(control is PanelEx) || string.IsNullOrWhiteSpace(control.Text) || PetroXDisplay.Excluded(control)) return false;
            Control[] children = control.Controls.Cast<Control>().ToArray();
            return children.Length > 0 && children.All(item => Button(item) || Editor(item) || item is Label || item.GetType().Name == "LabelX");
        }

        internal static bool Apply(Control control)
        {
            if (!IsTitleBar(control)) return false;
            layouts.GetValue(control, value => new PetroXTitleBarLayout(value)).Arrange();
            return true;
        }

        private static bool Button(Control control)
        { return control is System.Windows.Forms.Button || control is ButtonX || control is PetroXButton; }

        private static bool Editor(Control control)
        { return control is TextBoxBase || control is ComboBox || control is DateTimePicker || control is NumericUpDown || control is PetroXLabeledField; }

        private static bool Visible(Control control)
        { return localVisible == null || (bool)localVisible.Invoke(control, new object[] { 2 }); }

        private static string Caption(Control control)
        { return new string((control.Text ?? "").Where(character => !char.IsWhiteSpace(character) && character != 'ـ').ToArray()); }

        private static Size ButtonImage(Control control)
        {
            Size image = Size.Empty;
            if (control is ButtonBase native && native.Image != null) image = native.Image.Size;
            if (control is ButtonX action)
            {
                if (action.Image != null) image = action.Image.Size;
                else if (!string.IsNullOrWhiteSpace(action.Symbol)) image = new Size((int)Math.Ceiling(action.SymbolSize > 0 ? action.SymbolSize : 16 * PetroXDpi.ScaleFactor), 0);
            }
            return image;
        }

        private static int ButtonHeight(Control control)
        { return Math.Max(PetroXDpi.LineHeight(control.Font), ButtonImage(control).Height) + (int)Math.Ceiling(2 * PetroXDpi.ScaleFactor) + control.Padding.Vertical; }

        private static int ButtonWidth(Control control)
        {
            Size image = ButtonImage(control);
            int text = PetroXDpi.TextWidth(control);
            return text + image.Width + (image.IsEmpty ? 0 : (int)Math.Ceiling(4 * PetroXDpi.ScaleFactor)) + (int)Math.Ceiling(12 * PetroXDpi.ScaleFactor);
        }

        private static int EditorWidth(Control control, int dateWidth)
        {
            if (control is DateTimePicker || control is ComboBox selector && PetroXPeriodFields.IsPeriodSelector(selector)) return dateWidth;
            if (control is PetroXLabeledField field)
                return field.LabelWidth + field.Inputs.Sum(input => EditorWidth(input, dateWidth)) + 2;
            if (control is Label || control.GetType().Name == "LabelX")
                return PetroXDpi.TextWidth(control) + (int)Math.Ceiling(4 * PetroXDpi.ScaleFactor);
            int minimum = (int)Math.Ceiling(90 * PetroXDpi.ScaleFactor);
            return Math.Max(minimum, Math.Min(PetroXDpi.OriginalBounds(control).Width, (int)Math.Ceiling(180 * PetroXDpi.ScaleFactor)));
        }

        private void Arrange()
        {
            if (arranging || host.IsDisposed || host.ClientSize.Width < 1) return;
            arranging = true;
            host.SuspendLayout();
            try
            {
                Control[] children = host.Controls.Cast<Control>().Where(Visible).ToArray();
                Control[] buttons = children.Where(Button).ToArray();
                Control[] fields = children.Where(item => !Button(item)).OrderBy(item => PetroXDpi.OriginalBounds(item).Left).ToArray();
                int gap = Math.Max(1, (int)Math.Ceiling(2 * PetroXDpi.ScaleFactor));
                int dateWidth = fields.OfType<DateTimePicker>().Select(date => PetroXDpi.MinimumInputWidth(date) + date.Padding.Horizontal).DefaultIfEmpty((int)Math.Ceiling(110 * PetroXDpi.ScaleFactor)).Max();
                int titleHeight = PetroXDpi.LineHeight(host.Font) + host.Padding.Vertical + gap * 2;
                int height = Math.Max(titleHeight,
                    children.Select(item => item is PetroXLabeledField field ? field.MinimumFieldHeight : Button(item) ? ButtonHeight(item) : item.Height).DefaultIfEmpty(0).Max());
                int leftContent = buttons.Where(item => !Caption(item).Contains("جديد")).Sum(ButtonWidth)
                    + fields.Sum(item => EditorWidth(item, dateWidth) + gap);
                bool separateTitle = fields.Length > 0 && leftContent + gap > (host.ClientSize.Width - PetroXDpi.TextWidth(host)) / 2;
                if (separateTitle)
                    height = Math.Max(height, titleHeight + fields.Select(item => item is PetroXLabeledField field ? field.MinimumFieldHeight : item.Height).Max());
                ((PanelEx)host).Style.LineAlignment = separateTitle ? StringAlignment.Near : StringAlignment.Center;
                host.MinimumSize = new Size(0, height);
                host.Height = height;
                int left = 0, right = host.ClientSize.Width;
                foreach (Control button in buttons.OrderBy(item => Caption(item).Contains("خروج") || Caption(item).Contains("إغلاق") ? 0 : 1))
                {
                    bool start = Caption(button).Contains("جديد");
                    int width = ButtonWidth(button);
                    button.Dock = DockStyle.None;
                    button.Anchor = start ? AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right : AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
                    button.Margin = Padding.Empty;
                    button.MinimumSize = Size.Empty;
                    int inset = (int)Math.Ceiling(6 * PetroXDpi.ScaleFactor);
                    button.Padding = new Padding(inset, button.Padding.Top, inset, button.Padding.Bottom);
                    if (button is ButtonBase native) native.AutoSize = false;
                    if (start) { right -= width; button.SetBounds(right, 0, width, height); }
                    else { button.SetBounds(left, 0, width, height); left += width; }
                }
                foreach (Control field in fields)
                {
                    int width = EditorWidth(field, dateWidth);
                    int fieldHeight = field is PetroXLabeledField composite ? composite.MinimumFieldHeight : field.Height;
                    field.Dock = DockStyle.None;
                    field.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
                    field.Margin = Padding.Empty;
                    field.MinimumSize = new Size(0, field.MinimumSize.Height);
                    field.SetBounds(left + gap, Math.Max(0, height - fieldHeight), width, fieldHeight);
                    if (field is ComboBox selector && PetroXPeriodFields.IsPeriodSelector(selector)) selector.DropDownWidth = width;
                    left += width + gap;
                }
            }
            finally { host.ResumeLayout(false); arranging = false; }
        }
    }
}
