using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using dataAcess.Presentation;

namespace dataAcess.forms
{
    public partial class CustomerVoucherView : UserControl
    {
        internal readonly Button Add, Edit, Remove, Refresh, Print, Search, Exit;
        public RecordPage Page { get; }

        public CustomerVoucherView(bool journal)
        {
            using (FormOpeningTiming.Measure("CustomerVoucherView XAML")) InitializeComponent();
            if (journal)
            {
                FirstAccountField.Caption = "من حساب";
                SecondAccountField.Caption = "إلى حساب";
                HandlerField.Visibility = Visibility.Hidden;
            }
            var fields = (FrameworkElement)Content;
            Content = null;
            Page = new RecordPage
            {
                Title = journal ? "القيود البسيطة" : "سند صرف عملاء",
                Fields = fields,
                VoucherMoneyRow = MoneyRow
            };
            Page.SetVoucherWidths(VoucherLayout.PreferredDetailsWidth,
                VoucherLayout.ReceiptCurrencyCaptionAndInsets, VoucherLayout.ReceiptAmountCaptionAndInsets);
            Content = Page;
            WpfAmountHint.Attach(Amount, Currency);
            Exit = RecordTemplates.AddAction(Page, RecordAction.Exit, "خروج");
            Search = RecordTemplates.AddAction(Page, RecordAction.Search, "بحث");
            Print = RecordTemplates.AddAction(Page, RecordAction.Print, "طباعة السند", 1.35);
            Refresh = RecordTemplates.AddAction(Page, RecordAction.Refresh, "تحديث");
            Edit = RecordTemplates.AddAction(Page, RecordAction.Edit, "تعديل");
            Remove = RecordTemplates.AddAction(Page, RecordAction.Remove, "حذف");
            Add = RecordTemplates.AddAction(Page, RecordAction.Add, "إضافة");
            Add.IsDefault = true;
            KeyDown += (sender, args) =>
            {
                if (args.Key != Key.Escape || !Exit.IsEnabled) return;
                Exit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                args.Handled = true;
            };
        }
    }
}
