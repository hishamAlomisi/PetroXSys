using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using dataAcess.Presentation;
using W = System.Windows;
using WC = System.Windows.Controls;

internal static class GridCommandsRegression
{
    private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static void Check(bool condition,string message) { if (!condition) throw new Exception(message); }

    private sealed class IsolatedStore : IDisposable
    {
        private readonly FieldInfo path;
        private readonly string original, temporary;
        internal IsolatedStore(Assembly app)
        {
            path=app.GetType("Station_System.GridLayoutStore").GetField("DirectoryPath",Members);
            original=(string)path.GetValue(null);
            temporary=Path.Combine(Path.GetTempPath(),"PetroX-GridChecks-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temporary);
            path.SetValue(null,temporary);
        }
        public void Dispose()
        {
            path.SetValue(null,original);
            foreach(string file in Directory.GetFiles(temporary)) File.Delete(file);
            Directory.Delete(temporary);
        }
    }
    internal static IDisposable IsolateSettings(Assembly app) { return new IsolatedStore(app); }

    private static DataTable Data()
    {
        var table=new DataTable();
        table.Columns.Add("InternalID",typeof(int)); table.Columns.Add("Amount",typeof(decimal));
        table.Columns.Add("Serial",typeof(string)); table.Columns.Add("Memo",typeof(string));
        table.Columns.Add("Day",typeof(DateTime)); table.Columns.Add("EmptyText",typeof(string)); table.Columns.Add("__PetroXSummary",typeof(int));
        table.Rows.Add(1,11.125m,"١٬٠٠٠٫٥","الاجمالي",new DateTime(2026,11,30),DBNull.Value,0);
        table.Rows.Add(2,-1.025m,"٤٫٢٥","51",DBNull.Value,DBNull.Value,0);
        table.Rows.Add(DBNull.Value,99m,"80","الرصيد",DBNull.Value,DBNull.Value,1);
        table.Rows.Add();
        GridSummaryRows.Extract(table);
        Check(table.Columns.Count==6 && GridSummaryRows.Contains(table.Rows[2]),"SQL total flag or original column schema");
        return table;
    }
    private static object Call(object instance,string name,params object[] args)
    {
        return instance.GetType().GetMethod(name,Members).Invoke(instance,args);
    }
    private static void Counts(object commands,object amount,object serial,object memo,object date,object empty)
    {
        Check((int)Call(commands,"RecordCount")==2,"count included summary or empty rows");
        foreach (var pair in new[]{new{ Column=amount, Sum=10.100m},new{ Column=serial, Sum=1004.75m}})
        {
            var args=new object[]{pair.Column,0m};
            Check((bool)Call(commands,"Total",args) && (decimal)args[1]==pair.Sum,"incorrect record-only numeric sum for "+pair.Column+" = "+args[1]);
        }
        foreach (var column in new[]{memo,date,empty})
            Check(!(bool)Call(commands,"Total",column,0m),"sum enabled on a mixed, empty or date column");
    }
    private static void Pump()
    {
        Application.DoEvents();
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle,new Action(delegate{}));
        Application.DoEvents();
    }
    private sealed class NativeFixture : IDisposable
    {
        internal readonly Form Window=new Form {ShowInTaskbar=false,Opacity=0,ClientSize=new Size(900,320)};
        internal readonly DataGridView Grid;
        internal readonly object Commands;
        internal NativeFixture(Assembly app,string name)
        {
            Grid=new DataGridView {Name=name,Dock=DockStyle.Fill,AutoGenerateColumns=true,AllowUserToAddRows=true};
            Window.Controls.Add(Grid);
            Grid.DataBindingComplete+=delegate{
                if (Grid.Columns.Contains("InternalID")) Grid.Columns["InternalID"].Visible=false;
            };
            Grid.DataSource=Data();
            Commands=app.GetType("Station_System.NativeGridCommands").GetMethod("Attach",Members).Invoke(null,new object[]{Grid,Window});
            Window.Show();Pump();
        }
        internal void Click(string column,int command)
        {
            var cell=Grid.GetCellDisplayRectangle(Grid.Columns[column].Index,0,true);
            var pos=new Point(cell.X+cell.Width/2,cell.Y+cell.Height/2);
            typeof(DataGridView).GetMethod("OnMouseDown",Members).Invoke(Grid,new object[]{new MouseEventArgs(MouseButtons.Right,1,pos.X,pos.Y,0)});
            Grid.ContextMenuStrip.Show(Grid,pos);
            var item=(ToolStripMenuItem)Grid.ContextMenuStrip.Items[command];
            Check(item.Enabled,"disabled menu action "+command);
            item.PerformClick();Grid.ContextMenuStrip.Close();Pump();
        }
        public void Dispose(){Window.Dispose();}
    }

    [DllImport("user32.dll")] private static extern bool GetKeyboardState(byte[] keys);
    [DllImport("user32.dll")] private static extern bool SetKeyboardState(byte[] keys);
    [DllImport("kernel32.dll")] private static extern int GetCurrentThreadId();
    private delegate bool WindowVisitor(IntPtr window,IntPtr ignored);
    [DllImport("user32.dll")] private static extern bool EnumThreadWindows(int thread,WindowVisitor visit,IntPtr ignored);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] private static extern int GetClassName(IntPtr window,StringBuilder name,int capacity);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] private static extern int GetWindowText(IntPtr window,StringBuilder text,int capacity);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] private static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string cls,string name);
    [DllImport("user32.dll")] private static extern bool EndDialog(IntPtr dialog,IntPtr result);
    private static bool Key(Control focus,Keys key)
    {
        var saved=new byte[256];GetKeyboardState(saved);
        var pressed=(byte[])saved.Clone();
        pressed[(int)Keys.ControlKey]=128;
        pressed[(int)Keys.ShiftKey]=(byte)(((key&Keys.Shift)!=0)?128:0);
        try
        {
            SetKeyboardState(pressed);
            var message=Message.Create(focus.Handle,0x100,(IntPtr)(key&Keys.KeyCode),IntPtr.Zero);
            return Application.FilterMessage(ref message);
        }
        finally {SetKeyboardState(saved);}
    }
    private static void CheckPopup(DataGridView grid,Keys key,int command,string expected)
    {
        string title=null,value=null;
        using(var timer=new Timer {Interval=50})
        {
            timer.Tick+=delegate {
                EnumThreadWindows(GetCurrentThreadId(),delegate(IntPtr win,IntPtr unused){
                    var text=new StringBuilder(512);GetClassName(win,text,text.Capacity);
                    if(text.ToString()!="#32770")return true;
                    GetWindowText(win,text,text.Capacity);title=text.ToString();
                    var child=IntPtr.Zero;
                    while((child=FindWindowEx(win,child,"Static",null))!=IntPtr.Zero)
                        if(GetWindowText(child,text,text.Capacity)>0)value=text.ToString();
                    timer.Stop();EndDialog(win,(IntPtr)1);return false;
                },IntPtr.Zero);
            };
            timer.Start();Check(Key(grid,key),"grid did not route keyboard shortcut "+key);timer.Stop();
        }
        Check(title==grid.ContextMenuStrip.Items[command].Text && value==expected,"incorrect shortcut dialog "+title+" / "+value+" expected "+expected);
    }
    private static void Native(Assembly app)
    {
        int ordinary=0,widened=0;
        using(var f=new NativeFixture(app,"Invoices"))
        {
            var g=f.Grid;
            Check(g.ContextMenuStrip.Items.Count==5 && g.AllowUserToResizeColumns,"native menu or resizers");
            Counts(f.Commands,g.Columns["Amount"],g.Columns["Serial"],g.Columns["Memo"],g.Columns["Day"],g.Columns["EmptyText"]);
            g.CurrentCell=g.Rows[0].Cells["Amount"];
            CheckPopup(g,Keys.Control|Keys.Y,3,"2");
            CheckPopup(g,Keys.Control|Keys.T,4,"Amount"+Environment.NewLine+dataAcess.DisplayNumbers.Format(10.1m));
            g.CurrentCell=g.Rows[0].Cells["Day"];Check(Key(g,Keys.Control|Keys.H) && !g.Columns["Day"].Visible,"Ctrl+H did not hide the active column");
            Check(Key(g,Keys.Control|Keys.Shift|Keys.D) && g.Columns["Day"].Visible,"Ctrl+Shift+D did not restore defaults");
            g.CurrentCell=g.Rows[0].Cells["Amount"];
            ordinary=g.Columns["Amount"].Width;
            RecordAppearanceRegression.DragColumn(g,g.Columns["Amount"],29);widened=g.Columns["Amount"].Width;
            Check(widened==ordinary+29,"native header did not resize");
            f.Click("Memo",0);
            Check(g.Columns["Amount"].Visible && !g.Columns["Memo"].Visible,"hide ignored the right-clicked cell");
            f.Click("Amount",1);
        }
        using(var f=new NativeFixture(app,"Invoices"))
        {
            var g=f.Grid;
            Check(!g.Columns["InternalID"].Visible && !g.Columns["Memo"].Visible && g.Columns["Amount"].Width==widened,"native saved layout did not reopen");
            g.DataSource=null;g.DataSource=Data();Pump();
            Check(!g.Columns["Memo"].Visible && g.Columns["Amount"].Width==widened,"native refresh lost saved preferences");
            f.Click("Amount",2);
            Check(g.Columns["Memo"].Visible && !g.Columns["InternalID"].Visible && g.Columns["Amount"].Width==ordinary,"native temporary defaults or internal column exposed");
        }
        using(var f=new NativeFixture(app,"Invoices"))
        {
            var g=f.Grid;
            Check(!g.Columns["Memo"].Visible && g.Columns["Amount"].Width==widened,"native restore was saved without user action");
            GridNavigation.SetAvailable(g.Columns["Memo"],false);
            f.Click("Amount",2);Check(!g.Columns["Memo"].Visible,"restore exposed a column disabled by the current report mode");
            GridNavigation.SetAvailable(g.Columns["Memo"],true);Pump();
            while(g.Columns.Cast<DataGridViewColumn>().Any(c=>c.Visible))
                f.Click(g.Columns.Cast<DataGridViewColumn>().First(c=>c.Visible).Name,0);
            g.ContextMenuStrip.Show(g,new Point(15,15));
            ((ToolStripMenuItem)g.ContextMenuStrip.Items[2]).PerformClick();g.ContextMenuStrip.Close();Pump();
            Check(g.Columns["Memo"].Visible && !g.Columns["InternalID"].Visible,"cannot restore after hiding last column");
            Check(Key(g,Keys.Control|Keys.Shift|Keys.S),"Ctrl+Shift+S did not save");
        }
        using(var f=new NativeFixture(app,"Invoices"))
            Check(f.Grid.Columns["Memo"].Visible && f.Grid.Columns["Amount"].Width==ordinary,"saving restored native defaults did not replace the previous layout");
        using(var f=new NativeFixture(app,"IndependentGrid"))
            Check(f.Grid.Columns["Memo"].Visible && f.Grid.Columns["Amount"].Width==ordinary,"grid identity isolation");
    }

    private static T Descendant<T>(W.DependencyObject parent) where T : W.DependencyObject
    {
        if(parent==null)return null;
        if(parent is T)return (T)parent;
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(parent);i++)
        {
            var found=Descendant<T>(VisualTreeHelper.GetChild(parent,i));
            if(found!=null)return found;
        }
        return null;
    }
    private sealed class WpfFixture : IDisposable
    {
        internal readonly Form Owner=new Form {ShowInTaskbar=false,Opacity=0,ClientSize=new Size(950,520)};
        internal readonly RecordPage Page=new RecordPage();
        internal readonly object Commands;
        internal WpfFixture(Assembly app)
        {
            var grid=Page.Records;
            var table=Data();foreach(DataColumn c in table.Columns)
                Page.Columns.Add(new WC.DataGridTextColumn{Header=c.ColumnName,Binding=new System.Windows.Data.Binding("["+c.ColumnName+"]"),
                    Width=new WC.DataGridLength(100),Visibility=c.Ordinal==0?W.Visibility.Collapsed:W.Visibility.Visible});
            grid.ItemsSource=table.DefaultView;
            Owner.Controls.Add(RecordTemplates.Host(Page,"gridHost"));
            var type=app.GetType("Station_System.WpfGridCommands");
            type.GetMethod("Attach",Members).Invoke(null,new object[]{grid,Owner});
            var lookup=type.GetField("tables",Members).GetValue(null);
            var args=new object[]{grid,null};Call(lookup,"TryGetValue",args);Commands=args[1];
            Owner.Show();Pump();grid.UpdateLayout();
        }
        internal void Menu(int command,WC.DataGridColumn col)
        {
            Commands.GetType().GetField("target",Members).SetValue(Commands,col);
            var menu=(WC.MenuItem)Page.Records.ContextMenu.Items[command];
            menu.RaiseEvent(new W.RoutedEventArgs(WC.MenuItem.ClickEvent));Pump();
        }
        public void Dispose(){Owner.Dispose();}
    }

    private static void Wpf(Assembly app)
    {
        using(var f=new WpfFixture(app))
        {
            var grid=f.Page.Records;var c=f.Page.Columns;
            Check(grid.ContextMenu.Items.Count==5 && grid.CanUserResizeColumns,"WPF menu or resize policy");
            var header=Descendant<DataGridColumnHeader>(grid);
            Check(header!=null && header.Template.FindName("PART_RightHeaderGripper",header) is Thumb,"WPF themed header lacks a resize gripper");
            var face=Descendant<WC.Border>(header);
            Check(face!=null && face.Background is SolidColorBrush && face.Background.ToString()=="#FFD4E5FF" &&
                face.BorderBrush.ToString()=="#FFB7CBED" && face.BorderThickness==new W.Thickness(1) &&
                header.Foreground.ToString()=="#FF090F59","WPF record column fill, outline or text color");
            Counts(f.Commands,c[1],c[2],c[3],c[4],c[5]);
            c[1].Width=new WC.DataGridLength(145);grid.UpdateLayout();
            f.Menu(0,c[3]);f.Menu(1,c[1]);
        }
        using(var f=new WpfFixture(app))
        {
            var c=f.Page.Columns;
            Check(c[1].ActualWidth==145 && c[3].Visibility!=W.Visibility.Visible,"WPF saved widths and hidden column");
            f.Menu(2,c[1]);
            Check(c[1].ActualWidth==100 && c[3].Visibility==W.Visibility.Visible && c[0].Visibility!=W.Visibility.Visible,"WPF default restoration");
        }
        using(var f=new WpfFixture(app))
        {
            var c=f.Page.Columns;Check(c[1].ActualWidth==145 && c[3].Visibility!=W.Visibility.Visible,"temporary WPF restore wrote to disk");
            f.Menu(2,c[1]);c[1].Width=new WC.DataGridLength(131);f.Page.Records.UpdateLayout();f.Menu(1,c[1]);
        }
        using(var f=new WpfFixture(app))
            Check(f.Page.Columns[1].ActualWidth==131 && f.Page.Columns[3].Visibility==W.Visibility.Visible,"save after restore lost the current WPF width");
    }

    internal static void Run(Assembly app)
    {
        Native(app);
        Console.WriteLine("PASS WinForms clicked column, data-only counts/totals, resize, rebind, persistence, protected columns and temporary restore");
        Wpf(app);
        Console.WriteLine("PASS WPF themed header resizer, numeric-only totals, explicit save and temporary restore");
    }
}
