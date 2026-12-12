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
            if (!dailySalesLayout) return;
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

        internal void ConfigureReturn()
        {
            Page.Title="فاتورة مرتجع مبيعات";
            ((TabItem)Tabs.Items[0]).Header="إضافة مرتجع";
            ((TabItem)Tabs.Items[1]).Header="عرض المرتجعات";
            ((InputField)Shift.Parent).Visibility=Visibility.Collapsed;
            DistributeReturn.Visibility=Visibility.Visible;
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

        internal void ApplyRestrictedControls(ICollection<string> names)
		{
			var restricted=new HashSet<string>(names,StringComparer.OrdinalIgnoreCase);
			((RecordButton)New).Permitted=!restricted.Contains("buttonX1");
			((RecordButton)Save).Permitted=!restricted.Contains("buttonX6");
			((RecordButton)Edit).Permitted=!restricted.Contains("buttonX9");
			((RecordButton)Print).Permitted=!restricted.Contains("buttonX7");
			((RecordButton)Cancel).Permitted=!restricted.Contains("buttonX8");
			((RecordButton)Exit).Permitted=!restricted.Contains("buttonX2");
			((InputField)Number.Parent).IsEnabled=!restricted.Contains("txtBillNumber");
			((InputField)Total.Parent).IsEnabled=!restricted.Contains("txtAllAmount");
			((InputField)Paid.Parent).IsEnabled=!restricted.Contains("txtPayAmount");
			((InputField)Remaining.Parent).IsEnabled=!restricted.Contains("txtPaidAmount");
			((InputField)Shift.Parent).IsEnabled=!restricted.Contains("cmbTime");
			((InputField)Currency.Parent).IsEnabled=!restricted.Contains("cmbCurrencies");
			((InputField)PaymentType.Parent).IsEnabled=!restricted.Contains("txtPushType");
			((InputField)Account.Parent).IsEnabled=!restricted.Contains("txtAccount");
			((InputField)DifferenceAccount.Parent).IsEnabled=!restricted.Contains("cmbPaidAccount");
			((InputField)Worker.Parent).IsEnabled=!restricted.Contains("cmbWorker");
			((InputField)Material.Parent).IsEnabled=!restricted.Contains("cmbMaterial");
			((InputField)Notes.Parent).IsEnabled=!restricted.Contains("txtNote");
			((InputField)InvoiceDate.Parent).IsEnabled=!restricted.Contains("dtp");
			DistributeReturn.IsEnabled=!restricted.Contains("chk_dep");
			Filter.DateFrame.IsEnabled=!restricted.Contains("dtp_show");
			Filter.ModeFrame.IsEnabled=!restricted.Contains("cmbShow");
			Refresh.IsEnabled=!restricted.Contains("btnRefresh");
            var pumps = (WindowsFormsHost)Page.CustomLedger;
            pumps.IsEnabled = pumps.Child.Enabled = !restricted.Contains("dgvPumps");
            HistoryHost.IsEnabled = HistoryHost.Child.Enabled = !restricted.Contains("dataGridViewX1");
		}
    }
}
