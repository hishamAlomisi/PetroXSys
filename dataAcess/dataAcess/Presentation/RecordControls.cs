using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Calendar = System.Windows.Controls.Calendar;

namespace dataAcess.Presentation
{
    public sealed class InputField : ContentControl
    {
        public static readonly DependencyProperty CanPinProperty = DependencyProperty.Register(nameof(CanPin), typeof(bool), typeof(InputField));
        public bool CanPin { get => (bool)GetValue(CanPinProperty); private set => SetValue(CanPinProperty, value); }
        public static readonly DependencyProperty IsPinnedProperty = DependencyProperty.Register(nameof(IsPinned), typeof(bool), typeof(InputField),
            new PropertyMetadata(false, (d,e) => ((InputField)d).PinChanged()));
        public bool IsPinned { get => (bool)GetValue(IsPinnedProperty); set => SetValue(IsPinnedProperty,value); }
        private bool allowPin = true;
        private Func<Action> customPin;
        public bool AllowPin
        {
            get => allowPin;
            set { allowPin = value; UpdatePinAvailability(); }
        }

        internal void ConfigurePin(Func<Action> capture)
        {
            customPin = capture;
            UpdatePinAvailability();
        }

        private void UpdatePinAvailability()
        {
            CanPin = AllowPin && (customPin != null || Content is AccountEntry || Content is DateSelector);
            if (!CanPin) IsPinned = false;
        }

        protected override void OnContentChanged(object oldContent, object newContent)
        {
            if (IsPinned) IsPinned = false;
            base.OnContentChanged(oldContent,newContent);
            UpdatePinAvailability();
        }

        private void PinChanged()
        {
            DependencyObject page = this;
            while (page != null && !(page is RecordPage)) page = VisualTreeHelper.GetParent(page);
            EntryFieldPins.SetPinned(page,this,IsPinned,CapturePinnedValue);
        }

        private Action CapturePinnedValue()
        {
            if (customPin != null) return customPin();
            if (Content is AccountEntry account) return account.CaptureSelection();
            var date = (DateSelector)Content;
            date.TryCommit();
            DateTime value = date.Value;
            return () => { if (date.Value != value) date.Value = value; };
        }
        // Let the opposite column determine a trailing note's height, even for a long pasted note.
        public bool FillAvailableHeight { get; set; }
        protected override Size MeasureOverride(Size availableSize)
        {
            Size wanted=base.MeasureOverride(availableSize);
            return FillAvailableHeight ? new Size(wanted.Width,MinHeight) : wanted;
        }
        public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(nameof(Caption), typeof(string), typeof(InputField));
        public static readonly DependencyProperty CaptionGroupProperty = DependencyProperty.Register(nameof(CaptionGroup), typeof(string), typeof(InputField));
        public static readonly DependencyProperty CaptionMarginProperty = DependencyProperty.Register(nameof(CaptionMargin), typeof(Thickness), typeof(InputField));
        public static readonly DependencyProperty EditorMarginProperty = DependencyProperty.Register(nameof(EditorMargin), typeof(Thickness), typeof(InputField));
        public Thickness CaptionMargin { get => (Thickness)GetValue(CaptionMarginProperty); set => SetValue(CaptionMarginProperty,value); }
        public Thickness EditorMargin { get => (Thickness)GetValue(EditorMarginProperty); set => SetValue(EditorMarginProperty,value); }
        public string CaptionGroup { get => (string)GetValue(CaptionGroupProperty); set => SetValue(CaptionGroupProperty,value); }
        public string Caption { get => (string)GetValue(CaptionProperty); set => SetValue(CaptionProperty, value); }
    }

    public enum DatePeriodFormat { Day, Month, Year }

    public sealed class DateSelector : Control
    {
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(nameof(Value), typeof(DateTime), typeof(DateSelector),
            new FrameworkPropertyMetadata(DateTime.Today, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (d,e) => ((DateSelector)d).OnValueChanged()));
        public DateTime Value { get => (DateTime)GetValue(ValueProperty); set => SetValue(ValueProperty,value.Date); }
        internal DateTime MinDate { get; set; } = System.Data.SqlTypes.SqlDateTime.MinValue.Value.Date;
        internal DateTime MaxDate { get; set; } = DateTime.MaxValue.Date;
        private DatePeriodFormat periodFormat;
        public DatePeriodFormat PeriodFormat
        {
            get => periodFormat;
            set { periodFormat = value; RenderDate(); }
        }
        public event EventHandler ValueChanged;
        private TextBox editor;
        private bool dirty;
        private bool rendering;
        private Calendar calendar;
        private static readonly CultureInfo Invariant=CultureInfo.InvariantCulture;

        private void OnValueChanged()
        {
            RenderDate();
            ValueChanged?.Invoke(this,EventArgs.Empty);
        }

        // The positions are the same for a full date, a month/year filter and a year filter.
        private enum Part { Day, Month, Year }
        private Part firstPart => PeriodFormat == DatePeriodFormat.Day ? Part.Day :
            PeriodFormat == DatePeriodFormat.Month ? Part.Month : Part.Year;
        private Part selectedPart;
        private string digits = "";
        private int Start(Part part) => 3 * ((int)part - (int)firstPart);
        private static int Width(Part part) => part == Part.Year ? 4 : 2;

        private void SelectPart(Part part)
        {
            selectedPart = (Part)Math.Max((int)firstPart, Math.Min((int)Part.Year, (int)part));
            editor.Select(Start(selectedPart), Width(selectedPart));
        }

        private void RenderDate()
        {
            if (editor == null) return;
            rendering = true;
            editor.Text = Value.ToString(PeriodFormat == DatePeriodFormat.Year ? "yyyy" :
                PeriodFormat == DatePeriodFormat.Month ? "MM-yyyy" : BusinessDate.DisplayFormat, Invariant);
            rendering = false;
            digits = "";
            dirty = false;
            editor.ClearValue(ToolTipProperty);
            editor.ClearValue(ForegroundProperty);
            if (editor.IsKeyboardFocused) SelectPart(selectedPart);
        }

        public DateSelector() { Value = DateTime.Today; }
        private void BeginEdit(object sender, KeyboardFocusChangedEventArgs e) => SelectPart(dirty ? selectedPart : firstPart);

        private void FocusEditor(object sender, MouseButtonEventArgs e)
        {
            int index = editor.GetCharacterIndexFromPoint(e.GetPosition(editor), true);
            Part part = (Part)Math.Min((int)Part.Year, (int)firstPart + Math.Max(0, index) / 3);
            editor.Focus();
            if (TryCommit()) SelectPart(part);
            e.Handled = true;
        }

        private void Edited(object sender, TextChangedEventArgs e)
        {
            if (!rendering) { digits = ""; dirty = true; }
        }

        private void LeaveEditor(object sender, KeyboardFocusChangedEventArgs e) => TryCommit();

        public bool TryCommit()
        {
            if (!dirty || editor == null) return true;
            string raw = NumberBox.Normalize(editor.Text.Trim()).Replace('-', '/');
            DateTime date;
            bool valid = PeriodFormat == DatePeriodFormat.Day ? BusinessDate.TryRead(raw, out date) :
                DateTime.TryParseExact(raw, PeriodFormat == DatePeriodFormat.Year ? "yyyy" : "M/yyyy",
                    Invariant, DateTimeStyles.None, out date);
            if (valid && date >= MinDate && date <= MaxDate && (selectedPart != Part.Year || digits.Length == 0 || digits.Length == 4))
            {
                SetCurrentValue(ValueProperty, date.Date);
                RenderDate();
                return true;
            }
            editor.ToolTip = "أدخل " + (PeriodFormat == DatePeriodFormat.Year ? "سنة صحيحة" :
                PeriodFormat == DatePeriodFormat.Month ? "شهراً وسنة صحيحين" : "تاريخاً صحيحاً بصيغة يوم/شهر/سنة");
            editor.Foreground = Brushes.Maroon;
            return false;
        }

        public void ResetText() => RenderDate();

        private void TypeDigits(string input)
        {
            if (editor.SelectionLength == editor.Text.Length && firstPart != Part.Year) SelectPart(firstPart);
            int width = Width(selectedPart);
            if (digits.Length + input.Length > width) digits = "";
            digits += input;
            string partText = digits.PadLeft(width, '0');
            // Rebuild from the committed date so retrying an invalid segment never changes its neighbours.
            DateTime date = Value;
            int day = date.Day, month = date.Month, year = date.Year;
            int number = int.Parse(digits, Invariant);
            if (selectedPart == Part.Month && number >= 1 && number <= 12) month = number;
            if (selectedPart == Part.Year && number >= 1 && number <= 9999) year = number;
            if (selectedPart != Part.Day) day = Math.Min(day, DateTime.DaysInMonth(year, month));
            string text = new DateTime(year, month, day).ToString(PeriodFormat == DatePeriodFormat.Day ?
                BusinessDate.DisplayFormat : PeriodFormat == DatePeriodFormat.Month ? "MM-yyyy" : "yyyy", Invariant);
            rendering = true;
            editor.Text = text.Remove(Start(selectedPart), width).Insert(Start(selectedPart), partText);
            rendering = false;
            dirty = true;
            SelectPart(selectedPart);
            if (digits.Length == width) TryCommit();
        }

        private void EditText(object sender, TextCompositionEventArgs e)
        {
            string input = NumberBox.Normalize(e.Text);
            e.Handled = true;
            if (input.Length == 1 && input[0] >= '0' && input[0] <= '9') TypeDigits(input);
            else if ((input == "/" || input == "-") && TryCommit()) SelectPart(selectedPart + 1);
        }

        private void PasteDate(object sender, DataObjectPastingEventArgs e)
        {
            if (!e.DataObject.GetDataPresent(DataFormats.UnicodeText)) { e.CancelCommand(); return; }
            string text = NumberBox.Normalize((string)e.DataObject.GetData(DataFormats.UnicodeText)).Trim();
            e.CancelCommand();
            if (text.Length > 0 && text.Length <= Width(selectedPart) && text.All(c => c >= '0' && c <= '9'))
            {
                digits = "";
                TypeDigits(text);
                return;
            }
            editor.Text = text;
            TryCommit();
        }

        private void EditKey(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) { RenderDate(); SelectPart(selectedPart); e.Handled = true; return; }
            if (e.Key == Key.F4 || (e.Key == Key.System && e.SystemKey == Key.Down && Keyboard.Modifiers == ModifierKeys.Alt))
            { popup.SetCurrentValue(Popup.IsOpenProperty, true); e.Handled = true; return; }
            if (e.Key == Key.Enter) { TryCommit(); e.Handled = true; return; }
            if (Keyboard.Modifiers != ModifierKeys.None) return;
            if (e.Key == Key.Back || e.Key == Key.Delete)
            {
                RenderDate();
                SelectPart(selectedPart);
                e.Handled = true;
                return;
            }
            if (e.Key != Key.Up && e.Key != Key.Down && e.Key != Key.Left && e.Key != Key.Right) return;
            e.Handled = true;
            if (!TryCommit()) return;
            if (e.Key == Key.Left || e.Key == Key.Right)
            {
                SelectPart(selectedPart + (e.Key == Key.Right ? 1 : -1));
                return;
            }
            int step = e.Key == Key.Up ? 1 : -1;
            var date = Value;
            int year = date.Year, month = date.Month, day = date.Day;
            if (selectedPart == Part.Day)
            {
                int days = DateTime.DaysInMonth(year, month);
                day = (day - 1 + step + days) % days + 1;
            }
            else
            {
                if (selectedPart == Part.Month) month = (month - 1 + step + 12) % 12 + 1;
                else year = Math.Max(1, Math.Min(9999, year + step));
                day = Math.Min(day, DateTime.DaysInMonth(year, month));
            }
            var next = new DateTime(year, month, day);
            if (next >= MinDate && next <= MaxDate) SetCurrentValue(ValueProperty, next);
            SelectPart(selectedPart);
        }
        private Popup popup;
        public override void OnApplyTemplate()
        {
            if (calendar != null)
            {
                calendar.RemoveHandler(Mouse.MouseUpEvent, new MouseButtonEventHandler(Pick));
                calendar.PreviewKeyDown -= CalendarKey;
                calendar.DisplayModeChanged -= CalendarPeriodChanged;
            }
            if (popup != null) popup.Opened -= OpenCalendar;
            if(editor!=null)
            {
                editor.GotKeyboardFocus-=BeginEdit;
                editor.PreviewMouseLeftButtonDown-=FocusEditor;
                editor.TextChanged-=Edited;
                editor.PreviewKeyDown-=EditKey;
                editor.PreviewTextInput -= EditText;
                DataObject.RemovePastingHandler(editor, PasteDate);
                editor.LostKeyboardFocus-=LeaveEditor;
            }
            base.OnApplyTemplate();
            editor=(TextBox)GetTemplateChild("DateText");
            editor.GotKeyboardFocus+=BeginEdit;
            editor.PreviewMouseLeftButtonDown+=FocusEditor;
            editor.TextChanged+=Edited;
            editor.PreviewKeyDown+=EditKey;
            editor.PreviewTextInput += EditText;
            DataObject.AddPastingHandler(editor, PasteDate);
            editor.LostKeyboardFocus+=LeaveEditor;
            RenderDate();
            calendar = (Calendar)GetTemplateChild("Calendar");
            popup = (Popup)GetTemplateChild("Popup");
            popup.Opened += OpenCalendar;
            calendar.AddHandler(Mouse.MouseUpEvent, new MouseButtonEventHandler(Pick), true);
            calendar.PreviewKeyDown += CalendarKey;
            calendar.DisplayModeChanged += CalendarPeriodChanged;
        }
        private void OpenCalendar(object sender, EventArgs e)
        {
            TryCommit();
            calendar.DisplayDateStart = MinDate;
            calendar.DisplayDateEnd = MaxDate;
            calendar.DisplayDate = Value;
            calendar.SelectedDate = Value;
            calendar.DisplayMode = PeriodFormat == DatePeriodFormat.Year ? CalendarMode.Decade :
                PeriodFormat == DatePeriodFormat.Month ? CalendarMode.Year : CalendarMode.Month;
            calendar.Focus();
        }
        private void CalendarPeriodChanged(object sender, CalendarModeChangedEventArgs e)
        {
            if (!popup.IsOpen ||
                !(PeriodFormat == DatePeriodFormat.Year && e.OldMode == CalendarMode.Decade && e.NewMode == CalendarMode.Year ||
                  PeriodFormat == DatePeriodFormat.Month && e.OldMode == CalendarMode.Year && e.NewMode == CalendarMode.Month)) return;
            SetCurrentValue(ValueProperty, calendar.DisplayDate.Date);
            RenderDate();
            popup.SetCurrentValue(Popup.IsOpenProperty, false);
        }
        private void Pick(object sender, MouseButtonEventArgs e)
        {
            var element = e.OriginalSource as DependencyObject;
            while (element is Visual && !(element is CalendarDayButton))
                element = VisualTreeHelper.GetParent(element);
            if (e.ChangedButton == MouseButton.Left && element is CalendarDayButton day && day.IsEnabled && calendar.SelectedDate.HasValue)
            {
                CommitCalendarDate();
            }
        }
        private void CalendarKey(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape || (e.Key == Key.Enter && calendar.DisplayMode == CalendarMode.Month))
            {
                if (e.Key == Key.Enter && calendar.SelectedDate.HasValue) CommitCalendarDate();
                else popup.SetCurrentValue(Popup.IsOpenProperty, false);
                e.Handled = true;
            }
        }

        private void CommitCalendarDate()
        {
            SetCurrentValue(ValueProperty,calendar.SelectedDate.Value.Date);
            RenderDate();
            popup.SetCurrentValue(Popup.IsOpenProperty, false);
            if (calendar.IsMouseCaptureWithin) Mouse.Capture(null);
        }
    }

    public sealed class NumberBox : TextBox
    {
        private string lastValid="";
        private decimal? exact;
        public NumberBox()
        {
            AllowDrop=false;
            DataObject.AddPastingHandler(this,ValidatePaste);
        }

        public static string Normalize(string text)
        {
            return new string(text.Select(c => c>='٠' && c<='٩' ? (char)('0'+c-'٠') :
                c>='۰' && c<='۹' ? (char)('0'+c-'۰') : c=='٫' ? '.' : c=='٬' ? ',' : c).ToArray());
        }

        public static bool CanEdit(string text)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(Normalize(text), @"\A(?:[0-9]*|[0-9]{1,3}(?:,[0-9]{3})+)(?:\.[0-9]*)?\z");
        }

        private bool AllowsInsertion(string input) => CanEdit(Text.Remove(SelectionStart,SelectionLength).Insert(SelectionStart,input));

        protected override void OnPreviewTextInput(TextCompositionEventArgs e)
        {
            if(!AllowsInsertion(e.Text)) e.Handled=true;
            base.OnPreviewTextInput(e);
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            if(e.Key==Key.Space) e.Handled=true;
            base.OnPreviewKeyDown(e);
        }

        private void ValidatePaste(object sender,DataObjectPastingEventArgs e)
        {
            if(!(e.DataObject.GetData(DataFormats.UnicodeText,true) is string text) || !AllowsInsertion(text)) e.CancelCommand();
            else e.FormatToApply=DataFormats.UnicodeText;
        }
        private bool formatting;
        public static string Format(decimal number) => dataAcess.DisplayNumbers.Format(number);
        public void SetNumber(decimal? value)
        {
            exact = value;
            formatting = true;
            Text = value.HasValue ? (IsKeyboardFocused ? dataAcess.DisplayNumbers.EditorText(value.Value, "amount") : Format(value.Value)) : "";
            formatting = false;
        }
        protected override void OnTextChanged(TextChangedEventArgs e)
        {
            if(!formatting && !CanEdit(Text))
            {
                int caret=CaretIndex;
                formatting=true;
                try { SetCurrentValue(TextProperty,lastValid); CaretIndex=Math.Min(caret,Text.Length); }
                finally { formatting=false; }
                return;
            }
            lastValid=Text;
            if (!formatting && !IsKeyboardFocused)
            {
                string clean = dataAcess.DisplayNumbers.EditorText(Text, "amount");
                if (clean != null && clean != Text)
                {
                    exact = null;
                    formatting = true;
                    try { SetCurrentValue(TextProperty, clean); }
                    finally { formatting = false; }
                    return;
                }
            }
            if (!formatting) exact = null;
            base.OnTextChanged(e);
        }
        public bool TryNumber(out decimal number)
        {
            if (exact.HasValue) { number=exact.Value; return true; }
            string raw = Normalize(Text);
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
        private double[] widths=Array.Empty<double>();
        private double offset;
        public void UpdateColumns()
        {
            if(Grid==null) return;
            bool changed=widths.Length!=Grid.Columns.Count;
            if(changed) widths=new double[Grid.Columns.Count];
            foreach(var col in Grid.Columns)
            {
                int i=col.DisplayIndex;
                if(i<0 || i>=widths.Length) continue;
                double width=col.Visibility==Visibility.Visible ? col.ActualWidth : 0;
                if(widths[i]!=width) { widths[i]=width; changed=true; }
            }
            var scroll=Grid.Template?.FindName("DG_ScrollViewer",Grid) as ScrollViewer;
            double current=scroll?.HorizontalOffset ?? 0;
            if(changed || current!=offset){offset=current;InvalidateVisual();}
        }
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
            double right=w+offset;
            foreach (double width in widths)
            {
                right-=width;
                if (right>0 && right<w) dc.DrawLine(pen,new Point(Math.Round(right)+0.5,header),new Point(Math.Round(right)+0.5,h));
            }
        }
    }
}
