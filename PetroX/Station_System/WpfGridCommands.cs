using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using dataAcess.Presentation;
using Forms = System.Windows.Forms;

namespace Station_System
{
    internal sealed class WpfGridCommands : GridColumnLayout<DataGridColumn>
    {
        private static readonly ConditionalWeakTable<DataGrid,WpfGridCommands> tables=new ConditionalWeakTable<DataGrid,WpfGridCommands>();
        private readonly DataGrid grid;
        private readonly Forms.Form form;
        private readonly MenuItem[] items=new MenuItem[5];
        private DataGridColumn target;
        private bool rightClick,queued;
        private readonly MenuItem[] alignments = new MenuItem[3];
        private readonly MenuItem wrapText = new MenuItem { Header = "التفاف النص", IsCheckable = true };
        private readonly MenuItem autoSize = new MenuItem { Header = "العرض التلقائي للعمود", IsCheckable = true };
        private readonly Dictionary<DataGridColumn,GridColumnChoice> presentation = new Dictionary<DataGridColumn,GridColumnChoice>();
        private double displayRowHeight;
        private sealed class ColumnStyles { internal Style Cell,Element,Editing; internal double Minimum,Maximum; internal bool Resizable; }
        private readonly Dictionary<DataGridColumn,ColumnStyles> originalStyles=new Dictionary<DataGridColumn,ColumnStyles>();

        internal static void Attach(DataGrid grid,Forms.Form form) => tables.GetValue(grid,g=>new WpfGridCommands(g,form)).Queue();
        internal static void Refresh(DataGrid grid) { if(tables.TryGetValue(grid,out var commands))commands.Queue(); }
        internal static bool Automatic(DataGrid grid,DataGridColumn column) => tables.TryGetValue(grid,out var commands) && commands.Presentation(column).AutoSize==true;
        internal static void ApplyDisplay(DataGrid grid, Style cellStyle, double rowHeight)
        {
            grid.CellStyle = cellStyle;
            if (!tables.TryGetValue(grid, out var commands))
            {
                grid.RowHeight = rowHeight;
                return;
            }

            commands.displayRowHeight = rowHeight;
            foreach (var column in commands.presentation.Keys)
                commands.ApplyCellStyle(column, commands.originalStyles[column].Cell);
            commands.ApplyRowHeight();
        }

        private WpfGridCommands(DataGrid grid,Forms.Form form) : base(form.GetType().FullName+"/"+grid.Name)
        {
            this.grid=grid;this.form=form;
            RecordNumberPresentation.Attach(grid);
            displayRowHeight = grid.RowHeight;
            grid.CanUserResizeColumns=true;
            var menu=new ContextMenu { FlowDirection=FlowDirection.RightToLeft };
            for(int i=0;i<items.Length;i++)
            {
                int cmd=i;
                items[i]=new MenuItem {Header=GridCommandNames.Labels[i],InputGestureText=GridCommandNames.Gestures[i]};
                items[i].Click+=(s,e)=>Execute(cmd,target);
                menu.Items.Add(items[i]);
            }
            var alignmentMenu = new MenuItem { Header = "محاذاة النص" };
            for (int i=0;i<alignments.Length;i++)
            {
                string alignment = GridTextPresentation.Alignments[i];
                var item = alignments[i] = new MenuItem { Header = GridTextPresentation.Labels[i], IsCheckable = true };
                item.Click += (s,e) => { SetPresentation(target,alignment,null); for(int n=0;n<alignments.Length;n++) alignments[n].IsChecked=GridTextPresentation.Alignments[n]==alignment; };
                alignmentMenu.Items.Add(item);
            }
            wrapText.Click += (s,e) => { if(CanWrap(target)) SetPresentation(target,null,wrapText.IsChecked); };
            menu.Items.Add(alignmentMenu);
            menu.Items.Add(wrapText);
            autoSize.Click+=(s,e)=>{if(target!=null)SetPresentation(target,null,null,autoSize.IsChecked);};
            menu.Items.Add(autoSize);
            grid.ContextMenu=menu;
            grid.PreviewMouseRightButtonDown+=(s,e)=>{
                var node=e.OriginalSource as DependencyObject;
                target=Ancestor<DataGridCell>(node)?.Column ?? Ancestor<DataGridColumnHeader>(node)?.Column;
                rightClick=true;
            };
            grid.ContextMenuOpening+=(s,e)=>{
                if (!rightClick || e.CursorLeft<0) target=grid.CurrentCell.Column;
                rightClick=false;
                autoSize.IsEnabled=target is DataGridTextColumn && target.Visibility==Visibility.Visible;
                autoSize.IsChecked=target!=null && Presentation(target).AutoSize==true;
                items[0].IsEnabled=target?.Visibility==Visibility.Visible;
                items[4].IsEnabled=Total(target,out _);
                alignmentMenu.IsEnabled=target?.Visibility==Visibility.Visible;
                string alignment=target==null ? null : Presentation(target).Alignment;
                for(int i=0;i<alignments.Length;i++) alignments[i].IsChecked=alignment==GridTextPresentation.Alignments[i];
                wrapText.IsEnabled=CanWrap(target);
                wrapText.IsChecked=target!=null && Presentation(target).Wrap==true;
            };
            menu.PreviewKeyDown+=(s,e)=>{
                int index=CommandIndex(e);
                if(index<0)return;
                menu.IsOpen=false; Execute(index,target); e.Handled=true;
            };
            grid.PreviewKeyDown+=(s,e)=>{
                int index=CommandIndex(e);
                if(index<0)return;
                Execute(index,grid.CurrentCell.Column);e.Handled=true;
            };
            grid.AddHandler(Thumb.DragStartedEvent,new DragStartedEventHandler((s,e)=>{
                var thumb=e.OriginalSource as Thumb;
                var header=Ancestor<DataGridColumnHeader>(thumb);
                if(header?.Column==null)return;
                BeginResize();
                var column=header.Column;
                if(thumb.Name=="PART_LeftHeaderGripper")
                    column=Columns.Where(c=>Visible(c) && c.DisplayIndex<column.DisplayIndex).OrderBy(c=>c.DisplayIndex).LastOrDefault();
                if(column!=null) column.MinWidth=Math.Min(column.MinWidth,12);
            }),true);
            grid.AddHandler(Thumb.DragCompletedEvent,new DragCompletedEventHandler((s,e)=>{
                if(!Dragging)return;
                EndResize();
            }),true);
            ((INotifyCollectionChanged)grid.Columns).CollectionChanged+=(s,e)=>{
                if(e.OldItems!=null) foreach(DataGridColumn c in e.OldItems) Forget(c);
                Queue();
            };
            grid.Loaded+=(s,e)=>Queue();
            grid.IsVisibleChanged+=(s,e)=>Queue();
            grid.SourceUpdated+=(s,e)=>Queue();
            grid.CellEditEnding+=(s,e)=>Queue();
            grid.DataContextChanged+=(s,e)=>Queue();
            grid.SizeChanged+=(s,e)=>Queue();
            DependencyPropertyDescriptor.FromProperty(ItemsControl.ItemsSourceProperty,typeof(DataGrid)).AddValueChanged(grid,(s,e)=>WatchRows());
            WatchRows();
        }
        private static int CommandIndex(KeyEventArgs e) => Array.IndexOf(GridCommandNames.KeysForCommand,
            (Forms.Keys)KeyInterop.VirtualKeyFromKey(e.Key) | Forms.Control.ModifierKeys);
        private static T Ancestor<T>(DependencyObject node) where T:DependencyObject
        {
            while(node!=null && !(node is T)) node=node is Visual ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node);
            return node as T;
        }
        private void Queue()
        {
            if(queued)return;
            queued=true;grid.Dispatcher.BeginInvoke(DispatcherPriority.Loaded,new Action(()=>{
                queued=false;if(grid.IsLoaded && grid.IsVisible)Synchronize();
            }));
        }
        private INotifyCollectionChanged watchedRows;
        private IBindingList watchedList;
        private void WatchRows()
        {
            if(watchedRows!=null)watchedRows.CollectionChanged-=RowsChanged;
            if(watchedList!=null)watchedList.ListChanged-=ListChanged;
            watchedRows=grid.ItemsSource as INotifyCollectionChanged;watchedList=grid.ItemsSource as IBindingList;
            if(watchedRows!=null)watchedRows.CollectionChanged+=RowsChanged;
            if(watchedList!=null)watchedList.ListChanged+=ListChanged;
            Queue();
        }
        private void RowsChanged(object sender,NotifyCollectionChangedEventArgs args)=>Queue();
        private void ListChanged(object sender,ListChangedEventArgs args)=>Queue();
        protected override IEnumerable<DataGridColumn> Columns => grid.Columns;
        private static string PathOf(DataGridColumn c) => ((c as DataGridBoundColumn)?.Binding as Binding)?.Path?.Path ??
            (string.IsNullOrEmpty(c.SortMemberPath) ? null : c.SortMemberPath);
        protected override string Key(DataGridColumn c) => !string.IsNullOrEmpty(c.SortMemberPath) ? c.SortMemberPath : PathOf(c) ?? Convert.ToString(c.Header);
        protected override bool Visible(DataGridColumn c) => c.Visibility==Visibility.Visible;
        protected override void Show(DataGridColumn c,bool visible) => c.Visibility=visible ? Visibility.Visible : Visibility.Collapsed;
        protected override double Width(DataGridColumn c) => Math.Max(c.MinWidth,c.ActualWidth);
        protected override void SetWidth(DataGridColumn c,double width)
        {
            if(!double.IsPositiveInfinity(c.MaxWidth) && width>c.MaxWidth)c.MaxWidth=double.PositiveInfinity;
            if (c.MinWidth>width) c.MinWidth=width;
            c.Width=new DataGridLength(width);
        }
        private GridColumnChoice Presentation(DataGridColumn column)
        {
            if(presentation.TryGetValue(column,out var value)) return value;
            var text=column as DataGridTextColumn;
            object alignment=text?.ElementStyle?.Setters.OfType<Setter>().LastOrDefault(s=>s.Property==TextBlock.TextAlignmentProperty)?.Value;
            object wrap=text?.ElementStyle?.Setters.OfType<Setter>().LastOrDefault(s=>s.Property==TextBlock.TextWrappingProperty)?.Value;
            return new GridColumnChoice { Alignment=alignment?.ToString() ?? "Right", Wrap=wrap is TextWrapping wrapping && wrapping==TextWrapping.Wrap,AutoSize=DefaultAutomatic(column) };
        }
        private IEnumerable<object> Values(DataGridColumn column)
        {
            string field=PathOf(column)?.Trim('[',']');
            if(string.IsNullOrEmpty(field)) return Enumerable.Empty<object>();
            return Records().Select(record=> record is DataRowView row && row.Row.Table.Columns.Contains(field) ? row[field] : TypeDescriptor.GetProperties(record)[field]?.GetValue(record));
        }
        private bool CanWrap(DataGridColumn column)
        {
            if(!(column is DataGridTextColumn) || !Visible(column)) return false;
            string field=PathOf(column)?.Trim('[',']');
            Type type=grid.ItemsSource is DataView view && field!=null && view.Table.Columns.Contains(field) ? view.Table.Columns[field].DataType : null;
            return GridTextPresentation.TextColumn(type,Values(column));
        }
        protected override void ReadPresentation(DataGridColumn column,GridColumnChoice choice)
        { var value=Presentation(column);choice.Alignment=value.Alignment;choice.Wrap=value.Wrap;choice.AutoSize=value.AutoSize; }
        private bool DefaultAutomatic(DataGridColumn column)
        {
            string field=PathOf(column)?.Trim('[',']');
            Type type=grid.ItemsSource is DataView view && field!=null && view.Table.Columns.Contains(field) ? view.Table.Columns[field].DataType : null;
            if(type==null)type=Values(column).FirstOrDefault(value=>!GridNumbers.Empty(value))?.GetType();
            return column is DataGridTextColumn && GridTextPresentation.Automatic(type,Key(column),Convert.ToString(column.Header),grid.IsReadOnly || column.IsReadOnly);
        }
        private void FitColumn(DataGridColumn column)
        {
            var culture=System.Globalization.CultureInfo.CurrentCulture;
            var family=grid.FontFamily;double fontSize=grid.FontSize;
            double measure(string text,FontWeight weight,double size)=>new FormattedText(text ?? "",culture,FlowDirection.LeftToRight,new Typeface(family,FontStyles.Normal,weight,FontStretches.Normal),size,Brushes.Black,VisualTreeHelper.GetDpi(grid).PixelsPerDip).WidthIncludingTrailingWhitespace;
            double headerSize=(double?)(grid.ColumnHeaderStyle?.Setters.OfType<Setter>().LastOrDefault(setter=>setter.Property==Control.FontSizeProperty)?.Value) ?? fontSize;
            double minimum=Math.Ceiling(measure(Convert.ToString(column.Header),FontWeights.Bold,headerSize))+30;
            double width=Math.Max(minimum,column.MinWidth);
            var binding=(column as DataGridBoundColumn)?.Binding as Binding;
            var displayed=Values(column);
            foreach(object value in displayed)
            {
                object display=value;
                if(binding?.Converter!=null)display=binding.Converter.Convert(value,typeof(string),binding.ConverterParameter,binding.ConverterCulture ?? culture);
                else if(!string.IsNullOrEmpty(binding?.StringFormat))display=string.Format(culture,binding.StringFormat.Contains("{0") ? binding.StringFormat : "{0:"+binding.StringFormat+"}",value);
                else display=dataAcess.DisplayNumbers.CellText(value,Convert.ToString(column.Header)) ?? value;
                width=Math.Max(width,Math.Ceiling(measure(Convert.ToString(display,culture),grid.FontWeight,fontSize))+24);
            }
            width=Math.Min(65536,width);
            column.MaxWidth=double.PositiveInfinity;column.Width=new DataGridLength(width);column.MaxWidth=width;column.CanUserResize=false;
        }
        protected override void ApplyPresentation(DataGridColumn column,GridColumnChoice choice)
        {
            var current=Presentation(column);
            string alignment=GridTextPresentation.Alignments.Contains(choice.Alignment) ? choice.Alignment : current.Alignment;
            bool wrap=choice.Wrap.HasValue ? choice.Wrap.Value && CanWrap(column) : current.Wrap==true;
            bool fit=choice.AutoSize ?? (choice.Wrap==true ? false : DefaultAutomatic(column));
            if(fit)wrap=false;
            if(presentation.TryGetValue(column,out var previous) && previous.Alignment==alignment && previous.Wrap==wrap && previous.AutoSize==fit)
            {if(fit)FitColumn(column);return;}
            if(!originalStyles.TryGetValue(column,out var originals))
            {
                var originalText=column as DataGridTextColumn;
                // CellStyle may be inherited from the grid. Only keep a column's explicit override.
                originals=new ColumnStyles {Cell=column.ReadLocalValue(DataGridColumn.CellStyleProperty) as Style,Element=originalText?.ElementStyle,Editing=originalText?.EditingElementStyle,Minimum=column.MinWidth,Maximum=column.MaxWidth,Resizable=column.CanUserResize};
                originalStyles.Add(column,originals);
            }
            presentation[column]=new GridColumnChoice { Alignment=alignment,Wrap=wrap,AutoSize=fit };
            if(fit)FitColumn(column);
            else {column.MaxWidth=originals.Maximum;column.MinWidth=originals.Minimum;column.CanUserResize=originals.Resizable;}
            ApplyCellStyle(column, originals.Cell);
            if(column is DataGridTextColumn text)
            {
                var elements=new Style(typeof(TextBlock),originals.Element);
                elements.Setters.Add(new Setter(TextBlock.TextAlignmentProperty,(TextAlignment)Enum.Parse(typeof(TextAlignment),alignment)));
                elements.Setters.Add(new Setter(TextBlock.TextWrappingProperty,wrap ? TextWrapping.Wrap : TextWrapping.NoWrap));
                text.ElementStyle=elements;
                var editing=new Style(typeof(TextBox),originals.Editing);
                editing.Setters.Add(new Setter(TextBox.TextAlignmentProperty,(TextAlignment)Enum.Parse(typeof(TextAlignment),alignment)));
                editing.Setters.Add(new Setter(TextBox.TextWrappingProperty,wrap ? TextWrapping.Wrap : TextWrapping.NoWrap));
                text.EditingElementStyle=editing;
            }
            ApplyRowHeight();
        }

        private void ApplyCellStyle(DataGridColumn column, Style original)
        {
            var cell = new Style(typeof(DataGridCell), original ?? grid.CellStyle);
            cell.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch));
            column.CellStyle = cell;
        }

        private void ApplyRowHeight() =>
            grid.RowHeight = presentation.Values.Any(value => value.Wrap == true) ? double.NaN : displayRowHeight;

        protected override Action CapturePresentationDefault(DataGridColumn column)
        {
            var cell=column.ReadLocalValue(DataGridColumn.CellStyleProperty) as Style;
            var text=column as DataGridTextColumn;
            var element=text?.ElementStyle;
            var editing=text?.EditingElementStyle;
            var original=Presentation(column);
            return () => { if(cell==null) column.ClearValue(DataGridColumn.CellStyleProperty); else column.CellStyle=cell;
                if(text!=null) {text.ElementStyle=element;text.EditingElementStyle=editing;} presentation.Remove(column);originalStyles.Remove(column);
                ApplyRowHeight();
                ApplyPresentation(column,new GridColumnChoice {Alignment=original.Alignment,Wrap=original.Wrap,AutoSize=DefaultAutomatic(column)}); };
        }
        protected override Action CaptureDefault(DataGridColumn c)
        {
            var original=c.Width;
            double minimum=c.MinWidth;
            double maximum=c.MaxWidth;bool resizable=c.CanUserResize;
            return ()=>{ c.MaxWidth=double.PositiveInfinity;c.MinWidth=minimum;c.Width=original;c.MaxWidth=maximum;c.CanUserResize=resizable; };
        }
        private IEnumerable<object> Records() => grid.Items.Cast<object>().Where(item=>
            item!=null && item!=CollectionView.NewItemPlaceholder && (!(item is DataRowView row) ||
                !GridSummaryRows.Contains(row.Row) && row.Row.ItemArray.Any(value=>!GridNumbers.Empty(value))));
        internal int RecordCount() => Records().Count();
        internal bool Total(DataGridColumn col,out decimal sum)
        {
            sum=0;
            if(col==null || !Visible(col) || !(col is DataGridTextColumn))return false;
            string path=string.IsNullOrEmpty(col.SortMemberPath)?PathOf(col):col.SortMemberPath;
            if(string.IsNullOrEmpty(path))return false;
            string field=path.Trim('[',']');
            if(grid.ItemsSource is DataView view && view.Table.Columns.Contains(field))
                return GridNumbers.TryTotal(Records().Cast<DataRowView>().Select(row=>row[field]),view.Table.Columns[field].DataType,out sum);
            var records=Records();
            var first=records.FirstOrDefault();
            if(first==null)return false;
            var property=TypeDescriptor.GetProperties(first)[field];
            return property!=null && GridNumbers.TryTotal(records.Select(property.GetValue),property.PropertyType,out sum);
        }
        private void Execute(int cmd,DataGridColumn col)
        {
            try
            {
                switch(cmd)
                {
                    case 0: Hide(col);break;
                    case 1: Save();break;
                    case 2: Restore();break;
                    case 3: Result(3,RecordCount().ToString());break;
                    case 4: if(Total(col,out var sum))Result(4,col.Header+Environment.NewLine+dataAcess.DisplayNumbers.Format(sum));break;
                }
            }
            catch(Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException)
            { MessageBox.Show(form,ex.Message,GridCommandNames.Labels[cmd],Forms.MessageBoxButtons.OK,Forms.MessageBoxIcon.Error); }
        }
        private void Result(int cmd,string text) => MessageBox.Show(form,text,GridCommandNames.Labels[cmd],Forms.MessageBoxButtons.OK,
            Forms.MessageBoxIcon.Information,Forms.MessageBoxDefaultButton.Button1,Forms.MessageBoxOptions.RightAlign|Forms.MessageBoxOptions.RtlReading);
    }
}
