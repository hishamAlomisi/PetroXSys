using System;
using System.Drawing;
using System.Windows.Forms;

namespace Station_System
{
    internal enum DisplayElement { Title, Label, TextBox, ComboBox, GridHeader, GridCell, DateTime, MainMenu, Button }
    internal enum FieldLabelAlignment { TowardInput, Left, Center, Right }

    internal sealed class DisplayStyle
    {
        public string FontFamily { get; set; }
        public float FontSize { get; set; }
        public FontStyle FontStyle { get; set; }
        public int ForeArgb { get; set; }
        public int BackArgb { get; set; }
        public int MarginLeft { get; set; }
        public int MarginTop { get; set; }
        public int MarginRight { get; set; }
        public int MarginBottom { get; set; }
        public int PaddingLeft { get; set; }
        public int PaddingTop { get; set; }
        public int PaddingRight { get; set; }
        public int PaddingBottom { get; set; }

        // Saved values are logical pixels at 96 DPI; apply scaling only when rendering.
        internal Padding GetMargin(float scale = 1f)
        { return ScaledSpacing(MarginLeft, MarginTop, MarginRight, MarginBottom, scale); }
        internal Padding GetPadding(float scale = 1f)
        { return ScaledSpacing(PaddingLeft, PaddingTop, PaddingRight, PaddingBottom, scale); }
        private static Padding ScaledSpacing(int left, int top, int right, int bottom, float scale)
        { return new Padding((int)Math.Round(left * scale), (int)Math.Round(top * scale), (int)Math.Round(right * scale), (int)Math.Round(bottom * scale)); }
        internal void ValidateSpacing()
        {
            foreach (int value in new[] { MarginLeft, MarginTop, MarginRight, MarginBottom, PaddingLeft, PaddingTop, PaddingRight, PaddingBottom })
                if (value < 0 || value > 64) throw new ArgumentException("قيم الهوامش والمسافة الداخلية يجب أن تكون من 0 إلى 64.");
        }

        public DisplayStyle Clone() { return (DisplayStyle)MemberwiseClone(); }

        internal Font CreateFont(FontStyle extraStyle = FontStyle.Regular, float? pointSize = null)
        {
            FontStyle style = FontStyle | extraStyle;
            float size = pointSize ?? FontSize;
            if (string.Equals(FontFamily, "Tajawal", StringComparison.OrdinalIgnoreCase))
                return PetroXTypography.Create(size, style);
            try { return new Font(FontFamily, size, style, GraphicsUnit.Point); }
            catch (ArgumentException) { return new Font("Segoe UI", size, style, GraphicsUnit.Point); }
        }
    }

    internal sealed class DisplayPreferences
    {
        public int ScreenBackArgb { get; set; }
        public int GridBackArgb { get; set; }
        public int FieldBorderArgb { get; set; }
        public bool ButtonColorsConfigured { get; set; }
        public bool ButtonFillAvailableSpace { get; set; } = true;
        public FieldLabelAlignment FieldLabelAlignment { get; set; }
        public DisplayStyle Title { get; set; }
        public DisplayStyle Label { get; set; }
        public DisplayStyle TextBox { get; set; }
        public DisplayStyle ComboBox { get; set; }
        public DisplayStyle GridHeader { get; set; }
        public DisplayStyle GridCell { get; set; }
        public DisplayStyle DateTime { get; set; }
        public DisplayStyle MainMenu { get; set; }
        public DisplayStyle Button { get; set; }

        public DisplayStyle GetStyle(DisplayElement element)
        {
            switch (element)
            {
                case DisplayElement.Title: return Title;
                case DisplayElement.Label: return Label;
                case DisplayElement.TextBox: return TextBox;
                case DisplayElement.ComboBox: return ComboBox;
                case DisplayElement.GridHeader: return GridHeader;
                case DisplayElement.GridCell: return GridCell;
                case DisplayElement.DateTime: return DateTime;
                case DisplayElement.MainMenu: return MainMenu;
                case DisplayElement.Button: return Button;
                default: throw new ArgumentOutOfRangeException(nameof(element));
            }
        }

        public static DisplayPreferences CreateDefaults()
        {
            var defaults = new DisplayPreferences
            {
                ScreenBackArgb = -986896,
                GridBackArgb = -1,
                FieldBorderArgb = -6115398,
                Title = Make("Segoe UI", 13.5f, FontStyle.Bold, Color.Black, Color.FromArgb(16777215)),
                Label = Make("Segoe UI", 9.75f, FontStyle.Bold, Color.FromArgb(-16364466), Color.FromArgb(-723713)),
                TextBox = Make("Segoe UI", 9.75f, FontStyle.Regular, SystemColors.WindowText, SystemColors.Window),
                ComboBox = Make("Segoe UI", 9.75f, FontStyle.Regular, SystemColors.WindowText, SystemColors.Window),
                GridHeader = Make("Segoe UI", 9.75f, FontStyle.Bold, SystemColors.WindowText, SystemColors.Control),
                GridCell = Make("Segoe UI", 9.75f, FontStyle.Regular, SystemColors.ControlText, SystemColors.Window, horizontalPadding: 5),
                DateTime = Make("Segoe UI", 10.5f, FontStyle.Regular, SystemColors.WindowText, SystemColors.Window),
                MainMenu = Make("Tajawal", 10.5f, FontStyle.Bold, Color.White, PetroXBrand.Navy),
                Button = Make("Segoe UI", 9.75f, FontStyle.Regular, Color.Black, Color.FromArgb(-986896))
            };
            defaults.Button.MarginLeft = defaults.Button.MarginRight = 2;
            return defaults;
        }

        private static DisplayStyle Make(string family, float size, FontStyle style, Color fore, Color back, int rowMargin = 0, int horizontalPadding = 0, int verticalPadding = 0)
        { return new DisplayStyle { FontFamily = family, FontSize = size, FontStyle = style, ForeArgb = fore.ToArgb(), BackArgb = back.ToArgb(), MarginLeft = rowMargin, MarginTop = rowMargin, MarginRight = rowMargin, MarginBottom = rowMargin, PaddingLeft = horizontalPadding, PaddingRight = horizontalPadding, PaddingTop = verticalPadding, PaddingBottom = verticalPadding }; }

        public DisplayPreferences Clone()
        {
            return new DisplayPreferences { ScreenBackArgb = ScreenBackArgb, GridBackArgb = GridBackArgb,
                FieldBorderArgb = FieldBorderArgb, ButtonColorsConfigured = ButtonColorsConfigured, ButtonFillAvailableSpace = ButtonFillAvailableSpace, FieldLabelAlignment = FieldLabelAlignment,
                Title = Title.Clone(), Label = Label.Clone(),
                TextBox = TextBox.Clone(), ComboBox = ComboBox.Clone(), GridHeader = GridHeader.Clone(),
                GridCell = GridCell.Clone(), DateTime = DateTime.Clone(), MainMenu = MainMenu.Clone(), Button = Button.Clone() };
        }

        internal void Validate() { ValidateCore(true); }
        // Shared settings retain the chosen family even when this computer renders a fallback.
        internal void ValidateStored() { ValidateCore(false); }

        private void ValidateCore(bool requireAvailableFonts)
        {
            if (!Enum.IsDefined(typeof(FieldLabelAlignment), FieldLabelAlignment))
                throw new ArgumentException("اختر محاذاة صحيحة لتسميات الحقول.");
            if (Color.FromArgb(ScreenBackArgb).A != 255)
                throw new ArgumentException("يجب أن تكون خلفية الشاشة لوناً غير شفاف.");
            if (Color.FromArgb(GridBackArgb).A != 255 || Color.FromArgb(FieldBorderArgb).A != 255)
                throw new ArgumentException("اختر لوناً غير شفاف لخلفية الجدول وإطار الحقل.");
            foreach (DisplayElement element in Enum.GetValues(typeof(DisplayElement)))
            {
                DisplayStyle style = GetStyle(element);
                float maximum = 18f;
                if (style == null || string.IsNullOrWhiteSpace(style.FontFamily) || style.FontFamily.Length > 120 ||
                    float.IsNaN(style.FontSize) || float.IsInfinity(style.FontSize) || style.FontSize < 7f || style.FontSize > maximum ||
                    ((int)style.FontStyle & ~15) != 0)
                    throw new ArgumentException("اختر خطاً صحيحاً بحجم من 7 إلى " + maximum + " نقطة.");
                int alpha = Color.FromArgb(style.BackArgb).A;
                bool transparentAllowed = element == DisplayElement.Title || element == DisplayElement.Label;
                if (Color.FromArgb(style.ForeArgb).A != 255 || (alpha != 255 && !(transparentAllowed && alpha == 0)))
                    throw new ArgumentException("اختر لوناً غير شفاف؛ يسمح بالخلفية الشفافة للعناوين وتسميات الحقول فقط.");
                style.ValidateSpacing();
                using (Font font = style.CreateFont())
                {
                    if (requireAvailableFonts && !string.Equals(font.FontFamily.Name, style.FontFamily, StringComparison.OrdinalIgnoreCase))
                        throw new ArgumentException("الخط المحدد غير متوفر: " + style.FontFamily);
                }
            }
        }
    }
}
