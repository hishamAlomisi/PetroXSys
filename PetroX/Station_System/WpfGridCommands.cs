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

        internal static void Attach(DataGrid grid,Forms.Form form) => tables.GetValue(grid,g=>new WpfGridCommands(g,form)).Queue();
        private WpfGridCommands(DataGrid grid,Forms.Form form) : base(form.GetType().FullName+"/"+grid.Name)
        {
            this.grid=grid;this.form=form;
            grid.CanUserResizeColumns=true;
            var menu=new ContextMenu { FlowDirection=FlowDirection.RightToLeft };
            for(int i=0;i<items.Length;i++)
            {
                int cmd=i;
                items[i]=new MenuItem {Header=GridCommandNames.Labels[i],InputGestureText=GridCommandNames.Gestures[i]};
                items[i].Click+=(s,e)=>Execute(cmd,target);
                menu.Items.Add(items[i]);
            }
            grid.ContextMenu=menu;
            grid.PreviewMouseRightButtonDown+=(s,e)=>{
                var node=e.OriginalSource as DependencyObject;
                target=Ancestor<DataGridCell>(node)?.Column ?? Ancestor<DataGridColumnHeader>(node)?.Column;
                rightClick=true;
            };
            grid.ContextMenuOpening+=(s,e)=>{
                if (!rightClick || e.CursorLeft<0) target=grid.CurrentCell.Column;
                rightClick=false;
                items[0].IsEnabled=target?.Visibility==Visibility.Visible;
                items[4].IsEnabled=Total(target,out _);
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
        protected override IEnumerable<DataGridColumn> Columns => grid.Columns;
        private static string PathOf(DataGridColumn c) => ((c as DataGridBoundColumn)?.Binding as Binding)?.Path?.Path ??
            (string.IsNullOrEmpty(c.SortMemberPath) ? null : c.SortMemberPath);
        protected override string Key(DataGridColumn c) => PathOf(c) ?? Convert.ToString(c.Header);
        protected override bool Visible(DataGridColumn c) => c.Visibility==Visibility.Visible;
        protected override void Show(DataGridColumn c,bool visible) => c.Visibility=visible ? Visibility.Visible : Visibility.Collapsed;
        protected override double Width(DataGridColumn c) => Math.Max(c.MinWidth,c.ActualWidth);
        protected override void SetWidth(DataGridColumn c,double width)
        {
            if (c.MinWidth>width) c.MinWidth=width;
            c.Width=new DataGridLength(width);
        }
        protected override Action CaptureDefault(DataGridColumn c)
        {
            var original=c.Width;
            double minimum=c.MinWidth;
            return ()=>{ c.MinWidth=minimum; c.Width=original; };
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
