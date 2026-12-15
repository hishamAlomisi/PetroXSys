using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace dataAcess.Presentation
{
    public sealed class AmountDisplayConverter : IValueConverter
    {
        public static AmountDisplayConverter ForDataColumn(string name) =>
            new AmountDisplayConverter { Caption = name + " [" + name + "]" };

        public IValueConverter Original {get;set;}
        public object OriginalParameter {get;set;}
        public string Caption {get;set;}
        public string OriginalStringFormat {get;set;}
        public bool Editable {get;set;}
        public object Convert(object value,Type targetType,object parameter,CultureInfo culture)
        {
            object display=Original==null ? value : Original.Convert(value,targetType,OriginalParameter,culture);
            string date = BusinessDate.CellText(display, Caption, OriginalStringFormat);
            if (date != null) return date;
            string number=Editable ? DisplayNumbers.EditorText(display,Caption) : DisplayNumbers.CellText(display,Caption);
            if(number!=null)return number;
            return string.IsNullOrEmpty(OriginalStringFormat) ? display : string.Format(culture,OriginalStringFormat.Contains("{0") ? OriginalStringFormat : "{0:"+OriginalStringFormat+"}",display);
        }
        public object ConvertBack(object value,Type targetType,object parameter,CultureInfo culture)
        {
            if (Original != null) return Original.ConvertBack(value, targetType, OriginalParameter, culture);
            Type numberType = Nullable.GetUnderlyingType(targetType) ?? targetType;
            if (numberType == typeof(DateTime))
                return BusinessDate.TryRead(value, out var date) ? (object)date : DependencyProperty.UnsetValue;
            if (Editable && value is string text && numberType != typeof(string) &&
                (numberType == typeof(decimal) || numberType == typeof(double) || numberType == typeof(float) ||
                 numberType == typeof(int) || numberType == typeof(long) || numberType == typeof(short)))
            {
                try { return System.Convert.ChangeType(NumberBox.Normalize(text), numberType, CultureInfo.InvariantCulture); }
                catch (FormatException) { return DependencyProperty.UnsetValue; }
                catch (OverflowException) { return DependencyProperty.UnsetValue; }
            }
            return value;
        }
    }

    public static class RecordNumberPresentation
    {
        private sealed class State {internal bool Queued;}
        private static readonly ConditionalWeakTable<DataGrid,State> states=new ConditionalWeakTable<DataGrid,State>();
        static RecordNumberPresentation() => EventManager.RegisterClassHandler(typeof(TextBlock),
            ToolTipService.ToolTipOpeningEvent, new ToolTipEventHandler(FormatToolTip), true);

        private static void FormatToolTip(object sender, ToolTipEventArgs args)
        {
            var text = (TextBlock)sender;
            DependencyObject source = text;
            while (source != null && !(source is DataGridCell))
                source = source is System.Windows.Media.Visual ? System.Windows.Media.VisualTreeHelper.GetParent(source) : LogicalTreeHelper.GetParent(source);
            if (!(source is DataGridCell cell) || !(cell.Column is DataGridTextColumn column)) return;
            while (source != null && !(source is DataGrid))
                source = source is System.Windows.Media.Visual ? System.Windows.Media.VisualTreeHelper.GetParent(source) : LogicalTreeHelper.GetParent(source);
            if (!(source is DataGrid grid) || !states.TryGetValue(grid, out _)) return;
            string display = DisplayNumbers.CellText(text.Text, System.Convert.ToString(column.Header) + " " + (column.Binding as Binding)?.Path?.Path);
            if (display != null) text.SetCurrentValue(FrameworkElement.ToolTipProperty, display);
        }

        public static void Attach(DataGrid grid)
        {
            if(states.TryGetValue(grid,out _))return;
            var state=new State();states.Add(grid,state);
            void apply()
            {
                if(state.Queued)return;state.Queued=true;
                grid.Dispatcher.BeginInvoke(DispatcherPriority.DataBind,new Action(()=>
                {
                    state.Queued=false;
                    foreach(var column in grid.Columns.OfType<DataGridTextColumn>())
                    {
                        if(!(column.Binding is Binding original) || original.Converter is AmountDisplayConverter)continue;
                        bool editable = !(grid.IsReadOnly || column.IsReadOnly || original.Mode == BindingMode.OneWay);
                        string caption = System.Convert.ToString(column.Header) + " " + original.Path?.Path;
                        if (editable && !DisplayNumbers.IsQuantity(caption) && !BusinessDate.IsDateColumn(caption)) continue;
                        var binding=new Binding {Path=original.Path,Mode=original.Mode,UpdateSourceTrigger=original.UpdateSourceTrigger,
                            ConverterCulture=original.ConverterCulture,Converter=new AmountDisplayConverter {Original=original.Converter,OriginalParameter=original.ConverterParameter,OriginalStringFormat=original.StringFormat,
                                Editable=editable,Caption=caption},
                            FallbackValue=original.FallbackValue,TargetNullValue=original.TargetNullValue,NotifyOnSourceUpdated=original.NotifyOnSourceUpdated,
                            NotifyOnTargetUpdated=original.NotifyOnTargetUpdated,NotifyOnValidationError=original.NotifyOnValidationError,
                            ValidatesOnDataErrors=original.ValidatesOnDataErrors,ValidatesOnExceptions=original.ValidatesOnExceptions,
                            ValidatesOnNotifyDataErrors=original.ValidatesOnNotifyDataErrors,UpdateSourceExceptionFilter=original.UpdateSourceExceptionFilter,
                            BindingGroupName=original.BindingGroupName,BindsDirectlyToSource=original.BindsDirectlyToSource,
                            IsAsync=original.IsAsync,AsyncState=original.AsyncState,Delay=original.Delay,XPath=original.XPath};
                        if(original.Source!=null)binding.Source=original.Source;
                        else if(original.RelativeSource!=null)binding.RelativeSource=original.RelativeSource;
                        else if(!string.IsNullOrEmpty(original.ElementName))binding.ElementName=original.ElementName;
                        foreach(var rule in original.ValidationRules)binding.ValidationRules.Add(rule);
                        column.Binding=binding;
                    }
                }));
            }
            grid.Columns.CollectionChanged+=(sender,args)=>apply();
            grid.AutoGeneratedColumns+=(sender,args)=>apply();
            grid.Loaded+=(sender,args)=>apply();
            apply();
        }
    }
}
