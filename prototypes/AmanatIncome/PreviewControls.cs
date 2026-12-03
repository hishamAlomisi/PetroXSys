using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Calendar = System.Windows.Controls.Calendar;

namespace PetroX.AmanatPreview
{
    public sealed class InputField : ContentControl
    {
        public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(nameof(Caption), typeof(string), typeof(InputField));
        public static readonly DependencyProperty CaptionWidthProperty = DependencyProperty.Register(nameof(CaptionWidth), typeof(double), typeof(InputField), new PropertyMetadata(98d));
        public string Caption { get => (string)GetValue(CaptionProperty); set => SetValue(CaptionProperty, value); }
        public double CaptionWidth { get => (double)GetValue(CaptionWidthProperty); set => SetValue(CaptionWidthProperty, value); }
    }

    public sealed class DateSelector : Control
    {
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(nameof(Value), typeof(DateTime), typeof(DateSelector),
            new FrameworkPropertyMetadata(DateTime.Today, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (d,e) => ((DateSelector)d).ValueChanged?.Invoke(d,EventArgs.Empty)));
        public DateTime Value { get => (DateTime)GetValue(ValueProperty); set => SetValue(ValueProperty,value.Date); }
        public event EventHandler ValueChanged;
        private Calendar calendar;
        private Popup popup;
        public override void OnApplyTemplate()
        {
            if (calendar != null)
            {
                calendar.RemoveHandler(Mouse.MouseUpEvent, new MouseButtonEventHandler(Pick));
                calendar.PreviewKeyDown -= CalendarKey;
            }
            if (popup != null) popup.Opened -= OpenCalendar;
            base.OnApplyTemplate();
            calendar = (Calendar)GetTemplateChild("Calendar");
            popup = (Popup)GetTemplateChild("Popup");
            popup.Opened += OpenCalendar;
            calendar.AddHandler(Mouse.MouseUpEvent, new MouseButtonEventHandler(Pick), true);
            calendar.PreviewKeyDown += CalendarKey;
        }
        private void OpenCalendar(object sender, EventArgs e)
        {
            calendar.SelectedDate = Value;
            calendar.DisplayDate = Value;
            calendar.DisplayMode = CalendarMode.Month;
            calendar.Focus();
        }
        private void Pick(object sender, MouseButtonEventArgs e)
        {
            var element = e.OriginalSource as DependencyObject;
            while (element is Visual && !(element is CalendarDayButton))
                element = VisualTreeHelper.GetParent(element);
            if (e.ChangedButton == MouseButton.Left && element is CalendarDayButton day && day.DataContext is DateTime date)
            {
                Value = date;
                popup.SetCurrentValue(Popup.IsOpenProperty, false);
                Mouse.Capture(null);
            }
        }
        private void CalendarKey(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape || (e.Key == Key.Enter && calendar.DisplayMode == CalendarMode.Month))
            {
                if (e.Key == Key.Enter && calendar.SelectedDate.HasValue) Value = calendar.SelectedDate.Value;
                popup.SetCurrentValue(Popup.IsOpenProperty, false);
                e.Handled = true;
            }
        }
    }

    public sealed class NumberBox : TextBox
    {
        private decimal? exact;
        private bool formatting;
        private const string AllDigits = "0.############################";
        public static string Format(decimal number) => Math.Round(number, 3, MidpointRounding.AwayFromZero).ToString("#,##0.###", CultureInfo.InvariantCulture);
        public void SetNumber(decimal? value)
        {
            exact = value;
            formatting = true;
            Text = value.HasValue ? (IsKeyboardFocused ? value.Value.ToString(AllDigits, CultureInfo.InvariantCulture) : Format(value.Value)) : "";
            formatting = false;
        }
        protected override void OnTextChanged(TextChangedEventArgs e)
        {
            if (!formatting) exact = null;
            base.OnTextChanged(e);
        }
        public bool TryNumber(out decimal number)
        {
            if (exact.HasValue) { number=exact.Value; return true; }
            string raw = new string(Text.Trim().Select(ch => ch >= '٠' && ch <= '٩' ? (char)('0'+ch-'٠') :
                ch >= '۰' && ch <= '۹' ? (char)('0'+ch-'۰') : ch=='٫' ? '.' : ch=='٬' ? ',' : ch).ToArray());
            return decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out number);
        }
        protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
        {
            base.OnGotKeyboardFocus(e);
            if (exact.HasValue) SetNumber(exact);
            SelectAll();
        }
        protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
        {
            base.OnLostKeyboardFocus(e);
            if (TryNumber(out var number)) SetNumber(number);
        }
    }

    // Continue the ruled ledger below the last record, using the same widths as the grid.
    public sealed class LedgerPaper : FrameworkElement
    {
        public DataGrid Grid { get; set; }
        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            double w=ActualWidth, h=ActualHeight;
            var even=new SolidColorBrush(Color.FromRgb(249,251,255));
            var odd=new SolidColorBrush(Color.FromRgb(237,242,253));
            dc.DrawRectangle(even,null,new Rect(0,0,w,h));
            if (Grid == null) return;
            double row=Grid.RowHeight, header=Grid.ColumnHeaderHeight;
            for (double y=header+row;y<h;y+=2*row) dc.DrawRectangle(odd,null,new Rect(0,y,w,Math.Min(row,h-y)));
            var pen=new Pen(new SolidColorBrush(Color.FromRgb(197,211,233)),1);
            double right=w;
            foreach (var col in Grid.Columns.OrderBy(c=>c.DisplayIndex))
            {
                right-=col.ActualWidth;
                if (right>0 && right<w) dc.DrawLine(pen,new Point(Math.Round(right)+0.5,header),new Point(Math.Round(right)+0.5,h));
            }
        }
    }
}
