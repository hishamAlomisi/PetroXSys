using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

using dataAcess.Presentation;
namespace Station_System
{
    internal static class RecordDisplay
    {
        private static readonly DependencyProperty WeightProperty=DependencyProperty.RegisterAttached("Weight",typeof(double),typeof(RecordDisplay),new PropertyMetadata(1d));
        private static readonly DependencyProperty DesignMinimumProperty=DependencyProperty.RegisterAttached("DesignMinimum",typeof(double),typeof(RecordDisplay),new PropertyMetadata(0d));
        private static double Measure(string text,FontFamily face,double size,bool bold)
        {
            return new FormattedText(text,System.Globalization.CultureInfo.CurrentCulture,FlowDirection.RightToLeft,
                new Typeface(face,FontStyles.Normal,bold ? FontWeights.SemiBold : FontWeights.Normal,FontStretches.Normal),
                size,Brushes.Black,1).WidthIncludingTrailingWhitespace;
        }

        private static System.Collections.Generic.IEnumerable<T> Descendants<T>(DependencyObject root) where T:DependencyObject
        {
            if(root==null) yield break;
            if(root is T item) yield return item;
            if(root is Control && !(root is ContentControl)) yield break;
            foreach(var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
                foreach(var match in Descendants<T>(child)) yield return match;
        }

        private static Thickness MarginOf(DisplayStyle s) => new Thickness(s.MarginLeft,s.MarginTop,s.MarginRight,s.MarginBottom);
        private static Thickness PaddingOf(DisplayStyle s) => new Thickness(s.PaddingLeft,s.PaddingTop,s.PaddingRight,s.PaddingBottom);
        private static double Dips(DisplayStyle s) => s.FontSize * 96d / 72d;
        internal static double TitleHeight(DisplayStyle style) => Math.Max(42, Dips(style)*1.5+style.PaddingTop+style.PaddingBottom);
        internal static double ActionHeight(DisplayStyle style) => Math.Max(42, Math.Ceiling(Dips(style)*1.5+style.PaddingTop+style.PaddingBottom+2));
        internal static double RowHeight(DisplayStyle style) => Math.Max(27, Math.Ceiling(Dips(style)*1.45+style.PaddingTop+style.PaddingBottom+2));
        internal static double ColumnHeaderHeight(DisplayStyle style) => Math.Max(33, Math.Ceiling(Dips(style)*1.45+style.PaddingTop+style.PaddingBottom+2));
        internal static double FieldHeight(DisplayStyle caption, DisplayStyle editor) => Math.Max(27, Math.Ceiling(Math.Max(
            Dips(caption)*1.45+caption.MarginTop+caption.MarginBottom,
            Dips(editor)*1.45+editor.MarginTop+editor.MarginBottom)+2));
        internal static double CaptionWidth(DisplayStyle style, string text) => Math.Ceiling(Measure(text,new FontFamily(style.FontFamily),
            Dips(style),true))+8+style.MarginLeft+style.MarginRight;

        internal static double FilterDateWidth(DisplayStyle style) => Math.Ceiling(Measure("88/88/8888",new FontFamily(style.FontFamily),
            Dips(style),false)+35+style.MarginLeft+style.MarginRight);

        internal static double FilterModeWidth(DisplayStyle style, string text) =>
            Measure(text,new FontFamily(style.FontFamily),Dips(style)*12d/13d,true)+30;

        internal static double FilterCheckboxWidth(DisplayStyle style, string text, double horizontalMargin) =>
            Measure(text,new FontFamily(style.FontFamily),Dips(style),false)+24+horizontalMargin;

        internal static double InlineFilterContentWidth(DisplayPreferences prefs, double checkboxWidth, double modeWidth = 0)
        {
            var mode = prefs.ComboBox;
            double width = Math.Max(modeWidth, FilterModeWidth(mode,"عرض كافة السجلات"))
                + FilterDateWidth(prefs.DateTime) + 4 + checkboxWidth;
            return Math.Ceiling(width);
        }

        private static void FontFor(Control control,DisplayStyle style)
        {
            control.FontFamily=new FontFamily(style.FontFamily);
            control.FontSize=Dips(style);
        }

        internal static void Apply(RecordPage page, DisplayPreferences p)
        {
            float scale = PetroXDpi.PointScale;
            if (Math.Abs(scale - 1f) < .001f) page.LayoutTransform = System.Windows.Media.Transform.Identity;
            else if (!(page.LayoutTransform is ScaleTransform previous) || Math.Abs(previous.ScaleX - scale) >= .001)
                page.LayoutTransform = new ScaleTransform(scale, scale);
            page.TitleText.FontFamily=new FontFamily(p.Title.FontFamily);
            page.TitleText.FontSize=Dips(p.Title);
            page.TitleStripe.Margin=MarginOf(p.Title);
            page.TitleText.Padding=PaddingOf(p.Title);
            page.TitleStripe.MinHeight=TitleHeight(p.Title);
            var fields=Descendants<InputField>(page.Fields).ToList();
            var editorCurrency = fields.FirstOrDefault(field => field.Caption.Contains("عملة") && field.Content is ComboBox)?.Content as ComboBox;
            foreach(var field in fields)
            {
                var editor=(Control)field.Content;
                if (editor is NumberBox amount && !amount.IsReadOnly && NativeAmountEditors.IsAmount(amount.Name, field.Caption))
                    WpfAmountHint.Attach(amount, editorCurrency);
                var s=editor is DateSelector ? p.DateTime : editor is ComboBox || editor is AccountEntry ? p.ComboBox : p.TextBox;
                FontFor(field,p.Label);
                FontFor(editor,s);
                field.CaptionMargin=MarginOf(p.Label);
                field.EditorMargin=MarginOf(s);
                field.MinHeight=FieldHeight(p.Label,s);
                if(!(editor is TextBox box && box.AcceptsReturn)) field.Height=field.MinHeight;
            }
            double inlineWidth=0;
            foreach(var check in Descendants<CheckBox>(page.Fields)) FontFor(check,p.Label);
            foreach(var filter in Descendants<RecordFilter>(page.Fields))
            {
                var FilterMode=filter.Mode;
                var FilterDate=filter.Date;
                var FilterDateBorder=filter.DateFrame;
                FontFor(FilterMode,p.ComboBox);
                FilterMode.FontSize*=12d/13d;
                FilterMode.Margin=MarginOf(p.ComboBox);
                FontFor(FilterDate,p.DateTime);
                FilterDate.Margin=MarginOf(p.DateTime);
                ((Border)FilterMode.Parent).Height=Math.Max(26,Math.Ceiling(FilterMode.FontSize*1.5)+FilterMode.Margin.Top+FilterMode.Margin.Bottom);
                FilterDateBorder.Height=Math.Max(28,Math.Ceiling(FilterDate.FontSize*1.5)+FilterDate.Margin.Top+FilterDate.Margin.Bottom+2);

                filter.ModeFrame.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
                filter.DateFrame.Width=FilterDateWidth(p.DateTime);
                if(filter.Orientation==Orientation.Horizontal && filter.Parent is StackPanel strip)
                {
                    double checks=strip.Children.OfType<CheckBox>().Sum(check=>FilterCheckboxWidth(p.Label,Convert.ToString(check.Content),check.Margin.Left+check.Margin.Right));
                    double width=InlineFilterContentWidth(p,checks,filter.ModeFrame.DesiredSize.Width);
                    inlineWidth=Math.Max(inlineWidth,width);
                }
            }

            double icon=Math.Round(19 * Dips(p.Button) / 13);
            page.Resources["ActionIconSize"]=icon;
            foreach(var button in page.Buttons.Children.OfType<Button>().Concat(Descendants<Button>(page.Fields).Where(b=>b.Style!=null && b.Tag is Geometry)))
            {
                FontFor(button,p.Button);
                button.Margin=MarginOf(p.Button);
                button.Padding=PaddingOf(p.Button);
                button.Height=ActionHeight(p.Button);
                button.MinWidth=button.Parent==page.Buttons && p.ButtonFillAvailableSpace ? 0 :
                    Math.Ceiling(Measure(Convert.ToString(button.Content),button.FontFamily,button.FontSize,true)+icon+button.Padding.Left+button.Padding.Right+20);
            }
            page.Buttons.HorizontalAlignment=p.ButtonFillAvailableSpace ? HorizontalAlignment.Stretch : HorizontalAlignment.Right;
            foreach(var col in page.Buttons.ColumnDefinitions) {
                if(col.ReadLocalValue(WeightProperty)==DependencyProperty.UnsetValue) col.SetValue(WeightProperty,col.Width.Value);
                col.Width=p.ButtonFillAvailableSpace ? new GridLength((double)col.GetValue(WeightProperty),GridUnitType.Star) : GridLength.Auto;
            }
            var Ledger=page.Records;
            Ledger.ColumnHeaderStyle=CellStyle(page,"LedgerHeader",typeof(DataGridColumnHeader),p.GridHeader);
            Ledger.CellStyle=CellStyle(page,"LedgerCell",typeof(DataGridCell),p.GridCell);
            foreach(var column in Ledger.Columns)
            {
                if(column.ReadLocalValue(DesignMinimumProperty)==DependencyProperty.UnsetValue)
                    column.SetValue(DesignMinimumProperty,column.MinWidth);
                column.MinWidth=Math.Max((double)column.GetValue(DesignMinimumProperty),
                    Math.Ceiling(Measure(Convert.ToString(column.Header),new FontFamily(p.GridHeader.FontFamily),Dips(p.GridHeader),true)
                        +p.GridHeader.PaddingLeft+p.GridHeader.PaddingRight+8));
            }
            Ledger.RowHeight=RowHeight(p.GridCell);
            Ledger.ColumnHeaderHeight=ColumnHeaderHeight(p.GridHeader);
            if (page.VoucherMoneyRow != null)
            {
                var amount = fields.Single(field => field.Caption == "المبلغ");
                var currency = fields.Single(field => field.Caption == "العملة");
                double amountCaption = fields.Where(field => field.CaptionGroup == amount.CaptionGroup)
                    .Max(field => CaptionWidth(p.Label,field.Caption));
                page.SetVoucherWidths(inlineWidth + 2, CaptionWidth(p.Label,currency.Caption) + currency.EditorMargin.Left + currency.EditorMargin.Right + 2,
                    amountCaption + amount.EditorMargin.Left + amount.EditorMargin.Right + 2);
            }
            else
                page.MinimumFieldsWidth=Math.Max(Math.Max(580,inlineWidth*2+32),fields.Select(f=>CaptionWidth(p.Label,f.Caption)).DefaultIfEmpty(0).Max()*2+Math.Max(320, Dips(p.ComboBox)*21));
            foreach(var grid in Descendants<System.Windows.Forms.Integration.WindowsFormsHost>(page.Fields).Concat(Descendants<System.Windows.Forms.Integration.WindowsFormsHost>(page.CustomLedger)))
                if(grid.Child is RecordLedger native) native.ApplyDisplay(p);
            page.FitCard();
        }

        private static Style CellStyle(RecordPage page,string key,Type type,DisplayStyle s)
        {
            var style=new Style(type,(Style)page.FindResource(key));
            style.Setters.Add(new Setter(Control.FontSizeProperty,Dips(s)));
            style.Setters.Add(new Setter(Control.FontFamilyProperty,new FontFamily(s.FontFamily)));
            style.Setters.Add(new Setter(Control.PaddingProperty,PaddingOf(s)));
            return style;
        }
    }
}
