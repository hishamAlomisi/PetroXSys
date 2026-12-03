using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using dataAcess.models;
using dataAcess.Presentation;
using Station_System.PL;

namespace dataAcess.forms
{
    public partial class MultiReceiptView : UserControl
    {
        internal readonly Button New, Add, Edit, Remove, Post, Unpost, Print, Exit;
        internal List<ReceiptCurrency> Currencies=new List<ReceiptCurrency>();
        internal List<DailySalesPaymentAccount> Accounts=new List<DailySalesPaymentAccount>();
        public RecordPage Page { get; }
        public event Action<MultiReceiptLine> SaveRow, RemoveRow;
        public MultiReceiptView()
        {
            InitializeComponent();
            var fields=(FrameworkElement)Content;Content=null;
            Page=new RecordPage {Title=MultiReceiptStore.DocumentType,Fields=fields,PreferredCardWidth=1120,MinimumFieldsWidth=940};
            Content=Page;
            Exit=Action(RecordAction.Exit,"خروج","btnClose");
            Print=Action(RecordAction.Print,"طباعة السند","btnPrint");
            Unpost=Action(RecordAction.Cancel,"إلغاء الترحيل","btnUnpost");
            Post=Action(RecordAction.Save,"ترحيل","btnPost");
            Post.Tag=Geometry.Parse("M2,10 H14 V4 L22,12 14,20 V14 H2 Z");
            Unpost.Tag=Geometry.Parse("M22,10 H10 V4 L2,12 10,20 V14 H22 Z");
            Remove=Action(RecordAction.Remove,"حذف","btnDelete");
            Edit=Action(RecordAction.Edit,"تعديل","btnEdit");
            Add=Action(RecordAction.Add,"إضافة","btnAdd");
            New=Action(RecordAction.Add,"جديد","btnNew");
            Page.Records.IsReadOnly=false;
            Page.Records.SelectionUnit=DataGridSelectionUnit.Cell;
            Page.Records.RowHeight=double.NaN;
            Page.Records.MinRowHeight=30;
            Page.Records.PreviewKeyDown+=GridKey;
            DeleteColumn();
            NumericColumn("المبلغ","Amount",112);
            CurrencyColumn("العملة","CurrencyID");
            NumericColumn("سعر الصرف","Rate",105);
            NumericColumn("مبلغ الحساب","AccountAmount",118);
            CurrencyColumn("عملة الحساب","AccountCurrencyID");
            NumericColumn("سعر الصرف","AccountRate",105);
            AccountColumn();
            var notes=new FrameworkElementFactory(typeof(TextBox));
            Editable(notes);
            notes.SetValue(StyleProperty,FindResource("TextEntry"));
            notes.SetValue(FlowDirectionProperty,FlowDirection.RightToLeft);
            notes.SetValue(TextBox.MaxLengthProperty,1500);
            notes.SetBinding(TextBox.TextProperty,EditBinding("Notes"));
            Column("البيان",new DataTemplate{VisualTree=notes},160,2);
            Page.Columns.Add(new DataGridTextColumn {Header="تاريخ الإدخال",IsReadOnly=true,MinWidth=145,
                Binding=new Binding("EnterTime"){StringFormat="dd/MM/yyyy HH:mm:ss",ConverterCulture=CultureInfo.InvariantCulture},
                ElementStyle=(Style)FindResource("CellNumber"),Width=new DataGridLength(155)});
        }
        private Button Action(RecordAction action,string caption,string name)
        {
            var button=RecordTemplates.AddAction(Page,action,caption);button.Name=name;return button;
        }
        private static Binding EditBinding(string property) => new Binding(property){Mode=BindingMode.TwoWay,UpdateSourceTrigger=UpdateSourceTrigger.PropertyChanged};
        private static void Editable(FrameworkElementFactory editor)
        {
            editor.SetBinding(IsEnabledProperty,new Binding("IsReadOnly") {
                RelativeSource=new RelativeSource(RelativeSourceMode.FindAncestor,typeof(DataGrid),1),Converter=NotBoolean.Instance});
        }
        private void Column(string title,DataTemplate template,double minimum,double weight=1)
        {
            Page.Columns.Add(new DataGridTemplateColumn {Header=title,CellTemplate=template,MinWidth=minimum,
                Width=new DataGridLength(weight,DataGridLengthUnitType.Star)});
        }
        private void NumericColumn(string title,string property,double minimum)
        {
            var editor=new FrameworkElementFactory(typeof(NumberBox));
            Editable(editor);
            editor.SetValue(StyleProperty,FindResource("TextEntry"));
            editor.SetValue(FlowDirectionProperty,FlowDirection.LeftToRight);
            editor.SetValue(TextBox.TextAlignmentProperty,TextAlignment.Center);
            var binding=EditBinding(property);binding.Converter=DecimalText.Instance;
            editor.SetBinding(TextBox.TextProperty,binding);
            Column(title,new DataTemplate{VisualTree=editor},minimum);
            Page.Columns.Last().SortMemberPath=property;
        }
        private void CurrencyColumn(string title,string property)
        {
            var editor=new FrameworkElementFactory(typeof(ComboBox));
            Editable(editor);
            editor.SetValue(StyleProperty,FindResource("Choice"));
            editor.SetValue(ComboBox.DisplayMemberPathProperty,"Name");
            editor.SetValue(ComboBox.SelectedValuePathProperty,"ID");
            editor.SetBinding(ComboBox.SelectedValueProperty,EditBinding(property));
            editor.AddHandler(LoadedEvent,new RoutedEventHandler((sender,args)=>((ComboBox)sender).ItemsSource=Currencies));
            Column(title,new DataTemplate{VisualTree=editor},96);
        }
        private void AccountColumn()
        {
            var editor=new FrameworkElementFactory(typeof(AccountEntry));
            Editable(editor);
            editor.AddHandler(LoadedEvent,new RoutedEventHandler((sender,args)=>{
                var entry=(AccountEntry)sender;
                if(!(entry.DataContext is MultiReceiptLine line))return;
                if(entry.Tag is EventHandler oldHandler)entry.SelectionChanged-=oldHandler;
                long id=line.AccountID;entry.SetAccounts(Accounts);entry.SelectId(id);
                EventHandler handler=(source,change)=>{if(entry.DataContext is MultiReceiptLine current)current.AccountID=entry.SelectedAccount?.Id??0;};
                entry.Tag=handler;entry.SelectionChanged+=handler;
            }));
            Column("الحساب",new DataTemplate{VisualTree=editor},225,2);
        }
        private void DeleteColumn()
        {
            var button=new FrameworkElementFactory(typeof(Button));
            Editable(button);
            var icon=new FrameworkElementFactory(typeof(System.Windows.Shapes.Path));
            icon.SetValue(System.Windows.Shapes.Path.DataProperty,FindResource("RemoveIcon"));
            icon.SetValue(System.Windows.Shapes.Path.FillProperty,Brushes.DarkRed);
            icon.SetValue(WidthProperty,14d);icon.SetValue(HeightProperty,14d);
            icon.SetValue(System.Windows.Shapes.Path.StretchProperty,Stretch.Uniform);button.AppendChild(icon);
            button.SetValue(ToolTipProperty,"حذف الصف");
            button.SetValue(Control.ForegroundProperty,Brushes.DarkRed);
            button.SetValue(Control.FontSizeProperty,20d);
            button.SetValue(Control.BackgroundProperty,Brushes.Transparent);
            button.SetValue(Control.BorderThicknessProperty,new Thickness(0));
            button.AddHandler(Button.ClickEvent,new RoutedEventHandler((sender,args)=>{
                if(((FrameworkElement)sender).DataContext is MultiReceiptLine line)RemoveRow?.Invoke(line);
            }));
            Page.Columns.Add(new DataGridTemplateColumn {Header="",CellTemplate=new DataTemplate{VisualTree=button},Width=30,MinWidth=30,CanUserResize=false});
        }
        private static T Ancestor<T>(DependencyObject node) where T:DependencyObject
        {
            while(node!=null){if(node is T target)return target;node=VisualTreeHelper.GetParent(node);}return null;
        }
        private void GridKey(object sender,KeyEventArgs args)
        {
            if(args.Key!=Key.Enter || (Keyboard.Modifiers&ModifierKeys.Shift)!=0)return;
            var source=args.OriginalSource as DependencyObject;
            var account=Ancestor<AccountEntry>(source);
            if(account?.IsDropDownOpen==true)return;
            var combo=Ancestor<ComboBox>(source);
            if(combo?.IsDropDownOpen==true)return;
            var row=Ancestor<DataGridRow>(source);
            var line=row?.Item as MultiReceiptLine ?? Page.Records.CurrentItem as MultiReceiptLine;
            if(line==null)return;
            args.Handled=true;
            if(source is TextBox text)text.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            if(!Page.Records.CommitEdit(DataGridEditingUnit.Cell,true) || !Page.Records.CommitEdit(DataGridEditingUnit.Row,true))return;
            SaveRow?.Invoke(line);
        }
        internal void FocusAmount(MultiReceiptLine line)
        {
            Page.Records.CurrentCell=new DataGridCellInfo(line,Page.Columns[1]);
            Page.Records.SelectedCells.Clear();
            Page.Records.SelectedCells.Add(Page.Records.CurrentCell);
            Page.Records.ScrollIntoView(line,Page.Columns[1]);Page.Records.UpdateLayout();
            var row=Page.Records.ItemContainerGenerator.ContainerFromItem(line) as DataGridRow;
            var number=Descendants(row).OfType<NumberBox>().FirstOrDefault();
            number?.Focus();number?.SelectAll();
        }
        private static IEnumerable<DependencyObject> Descendants(DependencyObject parent)
        {
            if(parent==null)yield break;
            for(int index=0;index<VisualTreeHelper.GetChildrenCount(parent);index++)
            {var child=VisualTreeHelper.GetChild(parent,index);yield return child;foreach(var descendant in Descendants(child))yield return descendant;}
        }
        private sealed class DecimalText:IValueConverter
        {
            internal static readonly DecimalText Instance=new DecimalText();
            public object Convert(object value,Type target,object parameter,CultureInfo culture) => value==null?"":System.Convert.ToDecimal(value).ToString("0.##########",CultureInfo.InvariantCulture);
            public object ConvertBack(object value,Type target,object parameter,CultureInfo culture)
            {
                string text=NumberBox.Normalize(System.Convert.ToString(value)).Replace(",","");
                if(string.IsNullOrWhiteSpace(text))return null;
                return decimal.TryParse(text,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out decimal amount)?(object)amount:Binding.DoNothing;
            }
        }
        private sealed class NotBoolean:IValueConverter
        {
            internal static readonly NotBoolean Instance=new NotBoolean();
            public object Convert(object value,Type target,object parameter,CultureInfo culture) => !(value is bool flag && flag);
            public object ConvertBack(object value,Type target,object parameter,CultureInfo culture) => Binding.DoNothing;
        }
    }
}
