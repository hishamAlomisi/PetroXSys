using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using dataAcess;
using Wpf=System.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.Integration;
using dataAcess.Presentation;
using DevComponents.DotNetBar.Controls;

namespace Station_System.PL
{
    public partial class QuickSalesView : UserControl
    {
        internal RecordPage Page { get; }
        internal Button New, Save, Edit, Print, Cancel, Exit;
        private bool dailySalesLayout;
        internal QuickSalesView(DataGridViewX history,DataGridViewX pumps)
        {
            InitializeComponent();
            WpfAmountHint.Attach(Paid,Currency);
            var body=(FrameworkElement)Content;
            Content=null;
            Page=new RecordPage { Title="عمليات البيع اليومية – إدخال سريع", PreferredCardWidth=940, Fields=body };
            Page.PlaceActionsIn(EntryPane);
            Content=Page;
            Exit=RecordTemplates.AddAction(Page,RecordAction.Exit,"خروج");
            Cancel=RecordTemplates.AddAction(Page,RecordAction.Cancel,"إلغاء");
            Print=RecordTemplates.AddAction(Page,RecordAction.Print,"طباعة");
            Edit=RecordTemplates.AddAction(Page,RecordAction.Edit,"تعديل");
            Save=RecordTemplates.AddAction(Page,RecordAction.Save,"حفظ");
            New=RecordTemplates.AddAction(Page,RecordAction.Add,"جديد");
            int tab=20;
            foreach(var button in new[]{New,Save,Edit,Print,Cancel,Exit}) button.TabIndex=tab++;
            HistoryHost.PropertyMap.Clear();
            HistoryHost.Child=history;
            var pumpHost=new WindowsFormsHost();
            pumpHost.PropertyMap.Clear();
            pumpHost.Child=pumps;
            Page.UseLedger(pumpHost);
            Tabs.SelectionChanged+=(s,e)=>
            {
                bool entering=Tabs.SelectedIndex==0;
                // Keep both panes measured so switching tabs leaves the card and detail ledger in place.
                EntryPane.Visibility=entering ? Visibility.Visible : Visibility.Hidden;
                History.Visibility=entering ? Visibility.Hidden : Visibility.Visible;
            };
        }

        internal void ConfigureDailySalesLayout()
        {
            dailySalesLayout = true;
            Page.PreferredCardWidth = 960;
            SalesDetailsColumn.Width = InvoiceNumberColumn.Width = new GridLength(4, GridUnitType.Star);
            InvoiceColumn.Width = InvoiceDateColumn.Width = new GridLength(5, GridUnitType.Star);
            InvoiceHeader.ColumnDefinitions[1].Width = new GridLength(4);
        }

        internal void FitFields(DisplayPreferences preferences, IEnumerable<InputField> fields)
        {
            // A WindowsFormsHost measured inside the card's scroll viewer otherwise requests the full native grid height.
            HistoryHost.Height = RecordDisplay.ColumnHeaderHeight(preferences.GridHeader) + 3 * RecordDisplay.RowHeight(preferences.GridCell);
            if (!dailySalesLayout)
            {
                if (ReturnPayment.Visibility == Visibility.Visible) FitReturnFields(preferences);
                return;
            }
            string captionGroup = ((InputField)InvoiceDate.Parent).CaptionGroup;
            double captionWidth = fields.Where(field => field.CaptionGroup == captionGroup)
                .Max(field => RecordDisplay.CaptionWidth(preferences.Label, field.Caption));
            // The date editor needs room for its pin as well as the text and calendar arrow.
            InvoiceDateColumn.MinWidth = captionWidth + RecordDisplay.FilterDateWidth(preferences.DateTime) + 24;
            InvoiceNumberColumn.MinWidth = captionWidth + 76;
            InvoiceColumn.MinWidth = InvoiceDateColumn.MinWidth + InvoiceNumberColumn.MinWidth + InvoiceHeader.ColumnDefinitions[1].Width.Value;
            double insets = RecordPage.CardContentMargin.Left + RecordPage.CardContentMargin.Right + 2;
            Page.MinimumFieldsWidth = Math.Max(Page.MinimumFieldsWidth,
                InvoiceColumn.MinWidth + 190 + EntryFields.ColumnDefinitions[1].Width.Value + insets);
        }

        private Action fitNarrowFields;

        private void FitReturnFields(DisplayPreferences preferences)
        {
            double FieldWidth(FrameworkElement editor, double width) =>
                RecordDisplay.CaptionWidth(preferences.Label, ((InputField)editor.Parent).Caption) + width;
            // The date, total and notes use the total's wider caption. The other pair uses the invoice number's.
            double dateWidth = RecordDisplay.FilterDateWidth(preferences.DateTime);
            double half = Math.Max(FieldWidth(Total, Math.Max(110, dateWidth * .8 + 24)) / .6,
                Math.Max(FieldWidth(Number, 94) / .4, FieldWidth(Account, 170) / .75));
            double typeWidth = FieldWidth(PaymentType, 8 + Math.Max(
                RecordDisplay.FilterModeWidth(preferences.ComboBox, SalesReturnPayment.Cash),
                RecordDisplay.FilterModeWidth(preferences.ComboBox, SalesReturnPayment.Deferred)));
            double numberWidth = FieldWidth(Number, RecordDisplay.FilterModeWidth(preferences.TextBox, "888888"));
            double preferred = Math.Max(typeWidth / .25, numberWidth / .4);
            var padding = RecordPage.CardContentMargin;
            double CardWidth(double column) => Math.Ceiling(column + 6) * 2 + EntryFields.ColumnDefinitions[1].Width.Value
                + padding.Left + padding.Right + 2;
            Page.MinimumFieldsWidth = Math.Max(Page.MinimumFieldsWidth, CardWidth(Math.Max(half, preferred * .8)));
            Page.PreferredCardWidth = Math.Max(1100, CardWidth(preferred));
            ((InputField)Notes.Parent).MinHeight = 2 * RecordDisplay.FieldHeight(preferences.Label, preferences.TextBox);

            // Fit text on narrow displays without widening the card or changing the shared captions.
            void Fit(Control editor, DisplayStyle style, double width)
            {
                var field = (InputField)editor.Parent;
                if (field.ActualWidth <= 0) return;
                double scale = Math.Min(1, field.ActualWidth / width);
                if (field.CaptionGroup == null) field.FontSize = preferences.Label.FontSize * 96d / 72d * scale;
                editor.FontSize = style.FontSize * 96d / 72d * scale;
            }
            fitNarrowFields = () =>
            {
                Fit(PaymentType, preferences.ComboBox, typeWidth);
                Fit(Number, preferences.TextBox, numberWidth);
                var style = preferences.DateTime;
                const double dateInsets = 35; // Calendar button and text insets in RecordDisplay.FilterDateWidth.
                double textWidth = dateWidth - style.MarginLeft - style.MarginRight - dateInsets;
                if (InvoiceDate.ActualWidth > dateInsets)
                    InvoiceDate.FontSize = style.FontSize * 96d / 72d * Math.Min(1, (InvoiceDate.ActualWidth - dateInsets) / textWidth);
            };
            fitNarrowFields();
        }

        internal void ConfigureReturn()
        {
            Page.Title="فاتورة مرتجع مبيعات";
            ((TabItem)Tabs.Items[0]).Header="إضافة مرتجع";
            ((TabItem)Tabs.Items[1]).Header="عرض المرتجعات";
            ((InputField)Shift.Parent).Visibility=Visibility.Collapsed;
            EntryFields.SizeChanged += (sender, args) => fitNarrowFields?.Invoke();
            InvoiceDate.SizeChanged += (sender, args) => fitNarrowFields?.Invoke();
            for (int i = 0; i < ReturnAmounts.ColumnDefinitions.Count; i++)
                InvoiceHeader.ColumnDefinitions[i].Width = ReturnAmounts.ColumnDefinitions[i].Width;
            ((InputField)Number.Parent).CaptionGroup = ((InputField)Currency.Parent).CaptionGroup = "ReturnNumber";
            ReturnPayment.Visibility = ReturnAmounts.Visibility = DistributeReturn.Visibility = Visibility.Visible;
            foreach (var field in new[] { (InputField)Total.Parent, (InputField)Currency.Parent })
            {
                EntryFields.Children.Remove(field);
                Grid.SetRow(field, 0);
                ReturnAmounts.Children.Add(field);
            }
            Currency.TabIndex = 5;
            var notes = (InputField)Notes.Parent;
            Grid.SetColumn(notes, 0);
            Grid.SetColumnSpan(notes, 3);
            Grid.SetRowSpan(notes, 1);
            ((InputField)Worker.Parent).Visibility=Visibility.Collapsed;
            ((InputField)Material.Parent).Visibility=Visibility.Collapsed;
            ((InputField)Remaining.Parent).Caption="المبلغ المتبقي";
            ((InputField)DifferenceAccount.Parent).Caption="حساب المتبقي";
        }

        internal static bool HasSelection(AccountEntry field,string caption)
        {
            if(field.SelectedAccount!=null) return true;
            msg.errorMsg("يجب تحديد "+caption+" بشكل صحيح");
            field.Editor.Focus();
            return false;
        }

        internal static void BindChoice(Wpf.ComboBox choice, DataTable table, string display, string value)
		{
			choice.DisplayMemberPath=table.Columns[display].ColumnName;
			choice.SelectedValuePath=table.Columns[value].ColumnName;
			choice.ItemsSource=table.DefaultView;
			choice.SelectedIndex=table.Rows.Count==0 ? -1 : 0;
		}

		internal static void SelectText(Wpf.ComboBox choice,string text)
		{
			choice.SelectedItem=choice.Items.Cast<DataRowView>().FirstOrDefault(row=>
				string.Equals(Convert.ToString(row[choice.DisplayMemberPath]),text,StringComparison.CurrentCultureIgnoreCase));
		}

		internal static bool HasSelection(Wpf.ComboBox choice,string caption)
		{
			if(choice.SelectedIndex>=0) return true;
			msg.errorMsg("يجب تحديد "+caption+" بشكل صحيح");
			dataAcess.Presentation.NativeInputState.Focus(choice);
			return false;
		}

		internal static void BindAccounts(AccountEntry field, DataTable source)
		{
			var accounts=DailySalesPaymentAccountCatalog.FromDataTable(source);
			field.SetAccounts(accounts);
			field.Choose(accounts.FirstOrDefault());
		}

		internal static string ChoiceText(Wpf.ComboBox choice) =>
			choice.SelectedItem is DataRowView row ? Convert.ToString(row[choice.DisplayMemberPath]) : "";
    }
}
