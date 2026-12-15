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
        internal ComboBox AccountBranch { get; private set; }
        internal ComboBox DebitBranch { get; private set; }
        internal ComboBox CreditBranch { get; private set; }

        private static ComboBox Compose(InputField field, AccountEntry account)
        {
            field.Content = null;
            var composite = new BranchAccountEntry(account);
            field.Content = composite;
            field.ConfigurePin(() =>
            {
                object branch = composite.Branch.SelectedValue;
                var restore = account.CaptureSelection();
                return () => { composite.Branch.SelectedValue = branch; restore(); };
            });
            return composite.Branch;
        }

        public CustomerVoucherView(bool journal, bool branchSpending = false, bool branchReceiving = false, bool branchJournal = false)
        {
            using (FormOpeningTiming.Measure("CustomerVoucherView XAML")) InitializeComponent();
            if (journal)
            {
                FirstAccountField.Caption = "من حساب";
                SecondAccountField.Caption = "إلى حساب";
                HandlerField.Visibility = Visibility.Hidden;
            }
            if (branchSpending)
            {
                SecondAccountField.Caption = "الحساب";
                SecondAccountField.Content = null;
                var accountParts = new BranchAccountEntry(SecondAccount);
                AccountBranch = accountParts.Branch;
                SecondAccountField.Content = accountParts;
                SecondAccountField.ConfigurePin(() =>
                {
                    object branch = AccountBranch.SelectedValue;
                    var restoreAccount = SecondAccount.CaptureSelection();
                    return () => { AccountBranch.SelectedValue = branch; restoreAccount(); };
                });
            }
            if (branchJournal)
            {
                DebitBranch = Compose(FirstAccountField, FirstAccount);
                CreditBranch = Compose(SecondAccountField, SecondAccount);
                DebitBranch.Name = "cmbDebitBranch";
                CreditBranch.Name = "cmbCreditBranch";
                System.Windows.Automation.AutomationProperties.SetName(DebitBranch, "الفرع المدين");
                System.Windows.Automation.AutomationProperties.SetName(CreditBranch, "الفرع الدائن");
            }
            var fields = (FrameworkElement)Content;
            Content = null;
            Page = new RecordPage
            {
                Title = branchJournal ? "سند قيد بين الفروع" : branchReceiving ? "سند قبض بين الفروع" : branchSpending ? "سند صرف بين الفروع" : journal ? "القيود البسيطة" : "سند صرف عملاء",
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
