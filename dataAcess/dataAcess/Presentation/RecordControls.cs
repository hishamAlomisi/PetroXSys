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
        public bool DayFirst { get; set; } = true;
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

        private void RenderDate()
        {
            if(editor==null) return;
            rendering=true;
            editor.Text=Value.ToString(PeriodFormat == DatePeriodFormat.Year ? "yyyy" :
                PeriodFormat == DatePeriodFormat.Month ? "MM-yyyy" : DayFirst ? "dd/MM/yyyy" : "yyyy/MM/dd",Invariant);
            rendering=false;
            dirty=false;
            editor.ClearValue(ToolTipProperty);
            editor.ClearValue(ForegroundProperty);
        }

        public DateSelector() { Value=DateTime.Today; }
        private void BeginEdit(object sender,KeyboardFocusChangedEventArgs e) => editor.SelectAll();
        private void FocusEditor(object sender,MouseButtonEventArgs e)
        {
            if(editor.IsKeyboardFocused) return;
            editor.Focus();
            e.Handled=true;
        }
        private void Edited(object sender,TextChangedEventArgs e) { if(!rendering) dirty=true; }
        private void LeaveEditor(object sender,KeyboardFocusChangedEventArgs e) => TryCommit();
        public bool TryCommit()
        {
            if(!dirty || editor==null) return true;
            string raw=NumberBox.Normalize(editor.Text.Trim()).Replace('-','/');
            string[] formats = PeriodFormat == DatePeriodFormat.Year ? new[] { "yyyy" } :
                PeriodFormat == DatePeriodFormat.Month ? new[] { "M/yyyy", "yyyy/M" } : new[] { "yyyy/M/d", "d/M/yyyy" };
            if(DateTime.TryParseExact(raw,formats,Invariant,DateTimeStyles.None,out var date))
            {
                SetCurrentValue(ValueProperty,date.Date);
                RenderDate();
                return true;
            }
            editor.ToolTip=PeriodFormat == DatePeriodFormat.Year ? "أدخل سنة صحيحة" :
                PeriodFormat == DatePeriodFormat.Month ? "أدخل شهراً وسنة صحيحين" :
                DayFirst ? "أدخل تاريخاً صحيحاً بصيغة يوم/شهر/سنة" : "أدخل تاريخاً صحيحاً بصيغة سنة/شهر/يوم";
            editor.Foreground=Brushes.Maroon;
            return false;
        }

        public void ResetText() => RenderDate();

        private void EditKey(object sender,KeyEventArgs e)
        {
            if(e.Key==Key.Escape) { RenderDate(); editor.SelectAll(); e.Handled=true; return; }
            if(e.Key==Key.F4 || (e.Key==Key.System && e.SystemKey==Key.Down && Keyboard.Modifiers==ModifierKeys.Alt))
            { popup.SetCurrentValue(Popup.IsOpenProperty,true); e.Handled=true; return; }
            if(e.Key==Key.Enter) { TryCommit(); e.Handled=true; return; }
            if((e.Key!=Key.Up && e.Key!=Key.Down && e.Key!=Key.Left && e.Key!=Key.Right) || Keyboard.Modifiers!=ModifierKeys.None) return;
            if((e.Key==Key.Left || e.Key==Key.Right) && dirty) return;
            if (PeriodFormat != DatePeriodFormat.Day)
            {
                if (e.Key != Key.Up && e.Key != Key.Down) return;
                if (TryCommit())
                {
                    int offset = e.Key == Key.Up ? 1 : -1;
                    try { Value = PeriodFormat == DatePeriodFormat.Year ? Value.AddYears(offset) : Value.AddMonths(offset); }
                    catch (ArgumentOutOfRangeException) { }
                    editor.SelectAll();
                }
                e.Handled = true;
                return;
            }
            int caret=editor.SelectionStart;
            int middle=DayFirst ? 3 : 5;
            int last=DayFirst ? 6 : 8;
            int part=caret<middle ? 0 : caret<last ? 1 : 2;
            if(!TryCommit()) { e.Handled=true; return; }
            int step=(e.Key==Key.Up || e.Key==Key.Right) ? 1 : -1;
            if(e.Key==Key.Left || e.Key==Key.Right) part=Math.Max(0,Math.Min(2,part+step));
            else
            {
                int segment=DayFirst ? 2-part : part;
                try { SetCurrentValue(ValueProperty, segment==0 ? Value.AddYears(step) : segment==1 ? Value.AddMonths(step) : Value.AddDays(step)); }
                catch(ArgumentOutOfRangeException) { }
            }
            editor.Select(part==0 ? 0 : part==1 ? middle : last,part==(DayFirst ? 2 : 0) ? 4 : 2);
            e.Handled=true;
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
                editor.LostKeyboardFocus-=LeaveEditor;
            }
            base.OnApplyTemplate();
            editor=(TextBox)GetTemplateChild("DateText");
            editor.GotKeyboardFocus+=BeginEdit;
            editor.PreviewMouseLeftButtonDown+=FocusEditor;
            editor.TextChanged+=Edited;
            editor.PreviewKeyDown+=EditKey;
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
            Value = calendar.DisplayDate;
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
            Text = value.HasValue ? (IsKeyboardFocused ? dataAcess.DisplayNumbers.Format(value.Value, false, CultureInfo.InvariantCulture) : Format(value.Value)) : "";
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
