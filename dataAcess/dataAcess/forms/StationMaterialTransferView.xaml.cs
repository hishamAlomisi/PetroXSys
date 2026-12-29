using System;
using System.Windows;
using System.Windows.Controls;
using dataAcess.Presentation;

namespace dataAcess.forms
{
    public partial class StationMaterialTransferView : UserControl
    {
        internal readonly Button Add, Edit, Remove, Refresh, Print, Search, Exit;
        public RecordPage Page { get; }

        public StationMaterialTransferView(bool receiving)
        {
            using (FormOpeningTiming.Measure("StationMaterialTransferView XAML")) InitializeComponent();
            PumpEnabled.Content = receiving ? "توريد من مضخة" : "صرف من مضخة";
            CounterpartField.Caption = receiving ? "الفرع المورد" : "الفرع الهدف";
            SourceStorageField.Caption = receiving ? "مخزون الفرع المورد" : "المخزون المصدر";
            SourceTankField.Caption = receiving ? "خزان الفرع المورد" : "خزان المصدر";
            DestinationStorageField.Caption = receiving ? "مخزون الفرع الحالي" : "مخزون الفرع الهدف";
            DestinationTankField.Caption = receiving ? "خزان الفرع الحالي" : "خزان الفرع الهدف";
            var fields = (FrameworkElement)Content;
            Content = null;
            Page = new RecordPage
            {
                Title = receiving ? "توريد كميات بين الفروع" : "صرف كميات بين الفروع",
                Fields = fields,
                PreferredCardWidth = 1120,
                MinimumFieldsWidth = 900
            };
            var fieldsGrid = (Grid)fields;
            void FitFields()
            {
                double cardWidth = Page.NavigationContextHost.ActualWidth;
                if (cardWidth > 0) fieldsGrid.Width = Math.Max(Page.MinimumFieldsWidth, cardWidth - 20);
            }
            Page.NavigationContextHost.SizeChanged += (sender, args) => FitFields();
            Page.Loaded += (sender, args) => FitFields();
            Content = Page;
            Exit = RecordTemplates.AddAction(Page, RecordAction.Exit, "خروج");
            Search = RecordTemplates.AddAction(Page, RecordAction.Search, "بحث");
            Print = RecordTemplates.AddAction(Page, RecordAction.Print, "طباعة", 1.15);
            Refresh = RecordTemplates.AddAction(Page, RecordAction.Refresh, "تحديث");
            Edit = RecordTemplates.AddAction(Page, RecordAction.Edit, "تعديل");
            Remove = RecordTemplates.AddAction(Page, RecordAction.Remove, "حذف");
            Add = RecordTemplates.AddAction(Page, RecordAction.Add, "إضافة");
        }
    }
}
