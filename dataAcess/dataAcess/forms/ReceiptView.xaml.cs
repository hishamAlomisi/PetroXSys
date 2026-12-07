using System;
using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using dataAcess.Presentation;

namespace dataAcess.forms
{
    public partial class ReceiptView : UserControl
    {
        internal readonly Button Add, Edit, Remove, Refresh, Print, Search, Exit;
        public RecordPage Page { get; private set; }
        public ReceiptView()
        {
            using (FormOpeningTiming.Measure("ReceiptView XAML")) InitializeComponent();
            WpfAmountHint.Attach(Amount,Currency);
            var fields=(System.Windows.FrameworkElement)Content;
            Content=null;
            Page=new RecordPage
            {
                Title="سند قبض نقد", Fields=fields, VoucherMoneyRow=MoneyRow
            };
            Page.SetVoucherWidths(VoucherLayout.PreferredDetailsWidth,
                VoucherLayout.ReceiptCurrencyCaptionAndInsets, VoucherLayout.ReceiptAmountCaptionAndInsets);
            Content=Page;
            Exit=RecordTemplates.AddAction(Page,RecordAction.Exit,"خروج");
            Search=RecordTemplates.AddAction(Page,RecordAction.Search,"بحث");
            Print=RecordTemplates.AddAction(Page,RecordAction.Print,"طباعة السند",1.35);
            Refresh=RecordTemplates.AddAction(Page,RecordAction.Refresh,"تحديث");
            Edit=RecordTemplates.AddAction(Page,RecordAction.Edit,"تعديل");
            Remove=RecordTemplates.AddAction(Page,RecordAction.Remove,"حذف");
            Add=RecordTemplates.AddAction(Page,RecordAction.Add,"إضافة");
            Add.IsDefault=true;
            var headers=new[]{"الرقم","الدفع","مبلغ الدفع","عملة الدفع","مبلغ الحساب","عملة الحساب",
                "اسم الحساب","التاريخ","ملاحظات","مناولة","الصندوق","المستخدم","الطبعات","وقت الإدخال"};
            for(int i=0;i<headers.Length;i++)
            {
                string header=headers[i];
                bool amount=i==2 || i==4;
                var binding=new Binding("["+header+"]"){Mode=BindingMode.OneWay};
                if(amount) binding.Converter=AmountText.Instance;
                if(i==7){ binding.StringFormat="yyyy/MM/dd"; binding.ConverterCulture=CultureInfo.InvariantCulture; }
                Page.Columns.Add(new DataGridTextColumn{Header=header,Binding=binding,
                    Width=new DataGridLength(i==6 || i==8 ? 1.65 : 1,DataGridLengthUnitType.Star),
                    MinWidth=(i==7 || amount)?84:62,
                    ElementStyle=(Style)Page.FindResource(amount || i==0 || i==7 ? "CellNumber" : "CellText")});
            }
        }

        internal void BindRecords(DataTable table)
        {
            Page.Records.ItemsSource=table.DefaultView;
            Page.Records.SelectedItem=null;
        }

        private sealed class AmountText : IValueConverter
        {
            internal static readonly AmountText Instance=new AmountText();
            public object Convert(object value,Type type,object parameter,CultureInfo culture) =>
                value==null || value==DBNull.Value ? "" : DisplayNumbers.Format(System.Convert.ToDecimal(value,CultureInfo.InvariantCulture));
            public object ConvertBack(object value,Type type,object parameter,CultureInfo culture) => Binding.DoNothing;
        }
    }
}

