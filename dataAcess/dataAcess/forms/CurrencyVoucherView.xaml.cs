using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using dataAcess.Presentation;

namespace dataAcess.forms
{
    public partial class CurrencyVoucherView : UserControl
    {
        internal readonly Button Add, Edit, Remove, Refresh, Print, Search, Exit;
        public RecordPage Page { get; }

        public CurrencyVoucherView()
        {
            InitializeComponent();
            var fields = (FrameworkElement)Content;
            Content = null;
            Page = new RecordPage { Fields = fields, PreferredCardWidth = 846 };
            Content = Page;
            Filter.ModeFrame.MinWidth = 129;
            Filter.DateFrame.MinWidth = 110;
            Filter.ModeFrame.SetBinding(MinHeightProperty, new Binding(nameof(Height)) { Source = Filter.DateFrame });
            Filter.DateFrame.SetBinding(MinHeightProperty, new Binding(nameof(Height)) { Source = Filter.ModeFrame });
            Exit = RecordTemplates.AddAction(Page, RecordAction.Exit, "خــــروج");
            Search = RecordTemplates.AddAction(Page, RecordAction.Search, "بحث");
            Print = RecordTemplates.AddAction(Page, RecordAction.Print, "طباعة السند", 1.35);
            Refresh = RecordTemplates.AddAction(Page, RecordAction.Refresh, "تحديث");
            Edit = RecordTemplates.AddAction(Page, RecordAction.Edit, "تعديل");
            Remove = RecordTemplates.AddAction(Page, RecordAction.Remove, "حذف");
            Add = RecordTemplates.AddAction(Page, RecordAction.Add, "اضافة");
            Add.IsDefault = true;
            KeyDown += (sender, args) =>
            {
                if (args.Key != Key.Escape || !Exit.IsEnabled) return;
                Exit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                args.Handled = true;
            };
            WpfAmountHint.Attach(Amount, Currency);
            WpfAmountHint.Attach(ValueAmount, ValueCurrency);
        }

        internal void UseLedger(System.Windows.Forms.DataGridView records)
        {
            var host = new WindowsFormsHost();
            host.PropertyMap.Clear();
            records.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            host.Child = records;
            Page.UseLedger(host);
        }
    }
}
