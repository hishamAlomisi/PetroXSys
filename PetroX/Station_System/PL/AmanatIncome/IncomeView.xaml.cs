using System.Windows.Controls;
using dataAcess.Presentation;

namespace Station_System.PL.AmanatIncome
{
    public partial class IncomeView : UserControl
    {
        public RecordPage Page { get; private set; }
        public IncomeView()
        {
            InitializeComponent();
            var fields=(System.Windows.FrameworkElement)Content;
            Content=null;
            Page=new RecordPage {Title="شاشة كمية أمانات وارد جديد",Fields=fields};
            Content=Page;
            foreach(var col in (DataGridColumn[])Resources["LedgerColumns"]) Page.Columns.Add(col);
            ExitButton=RecordTemplates.AddAction(Page,RecordAction.Exit,"خروج",1.12);
            PrintButton=RecordTemplates.AddAction(Page,RecordAction.Print,"طباعة السند",1.27);
            RefreshButton=RecordTemplates.AddAction(Page,RecordAction.Refresh,"تحديث",1);
            EditButton=RecordTemplates.AddAction(Page,RecordAction.Edit,"تعديل",1);
            RemoveButton=RecordTemplates.AddAction(Page,RecordAction.Remove,"حذف",.9);
            AddButton=RecordTemplates.AddAction(Page,RecordAction.Add,"إضافة",.93);
        }
        internal void ApplyDisplay(DisplayPreferences prefs) => RecordDisplay.Apply(Page,prefs);
        internal DataGrid Ledger => Page.Records;
        internal DateSelector FilterDate => Filter.Date;
        internal Border FilterDateBorder => Filter.DateFrame;
        internal ComboBox FilterMode => Filter.Mode;
        internal Button ExitButton { get; }
        internal Button PrintButton { get; }
        internal Button RefreshButton { get; }
        internal Button EditButton { get; }
        internal Button RemoveButton { get; }
        internal Button AddButton { get; }
    }
}
