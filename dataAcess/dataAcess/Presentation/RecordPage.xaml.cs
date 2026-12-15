using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace dataAcess.Presentation
{
    public partial class RecordPage : UserControl
    {
        public const int CardSideMargin = 12;
        public static Thickness CardMargin { get; } = new Thickness(CardSideMargin, 15, CardSideMargin, 12);
        public static Thickness CardContentMargin { get; } = new Thickness(8, 10, 8, 8);
        public static Thickness LedgerMargin { get; } = new Thickness(9, 0, 9, 10);
        public const int LedgerInset = 7;

        public RecordPage()
        {
            using (FormOpeningTiming.Measure("RecordPage XAML")) InitializeComponent();
            RecordNumberPresentation.Attach(Ledger);
            KeyDown += EntryTab;
            Resources["ActionIconSize"]=19d;
            Paper.Grid = Ledger;
            Ledger.SizeChanged += (s,e) => Paper.InvalidateVisual();
            Ledger.LayoutUpdated += (s,e) => Paper.UpdateColumns();
            Ledger.ColumnDisplayIndexChanged += (s,e) => Paper.InvalidateVisual();
            SizeChanged += (s,e) => FitCard();
            Loaded += (s,e) => { FitCard(); StartEntryFocus(); };
        }

        public string Title { get => TitleText.Text; set => TitleText.Text=value; }
        public FrameworkElement Fields { get => FieldsHost.Content as FrameworkElement; set => FieldsHost.Content=value; }
        public ObservableCollection<DataGridColumn> Columns => Ledger.Columns;
        public DataGrid Records => Ledger;
        public FrameworkElement NavigationContextHost => InputCard;
        public Grid Buttons => Actions;
        public void SetActionsVisible(bool visible) => ActionSeparator.Visibility=Actions.Visibility=visible ? Visibility.Visible : Visibility.Collapsed;
        public void PlaceActionsIn(Panel panel)
        {
            var previous = (Panel)Actions.Parent;
            previous.Children.Remove(ActionSeparator);
            previous.Children.Remove(Actions);
            panel.Children.Add(ActionSeparator);
            panel.Children.Add(Actions);
        }

        public FrameworkElement CustomLedger { get; private set; }
        public void UseLedger(FrameworkElement content)
        {
            Ledger.Visibility=Paper.Visibility=Visibility.Collapsed;
            if(CustomLedger!=null) LedgerLayer.Children.Remove(CustomLedger);
            CustomLedger=content;
            LedgerLayer.Children.Add(content);
        }
        public RecordHeading Heading => PageHeading;
        public TextBlock TitleText => PageHeading.Caption;
        public Border TitleStripe => PageHeading.Stripe;
        public double PreferredCardWidth { get; set; } = 794;
        public double MinimumFieldsWidth { get; set; } = 580;
        public HorizontalAlignment CardHorizontalAlignment { get; set; } = HorizontalAlignment.Center;
        public Grid VoucherMoneyRow { get; set; }

        public void SetVoucherWidths(double details, double currencyCaptionAndInsets, double amountCaptionAndInsets)
        {
            var fields = (Grid)Fields;
            double currency = VoucherLayout.MoneyEditorWidth + currencyCaptionAndInsets;
            double amount = VoucherLayout.MoneyEditorWidth + amountCaptionAndInsets;
            double entries = currency + VoucherLayout.AmountRowGap + amount;
            details = Math.Max(details, VoucherLayout.PreferredDetailsWidth);
            fields.ColumnDefinitions[0].Width = new GridLength(details);
            fields.ColumnDefinitions[2].Width = new GridLength(entries);
            VoucherMoneyRow.ColumnDefinitions[0].Width = new GridLength(currency);
            VoucherMoneyRow.ColumnDefinitions[2].Width = new GridLength(amount);
            PreferredCardWidth = MinimumFieldsWidth = details + VoucherLayout.ColumnGap + entries + CardContentMargin.Left + CardContentMargin.Right + 2;
        }

        public FrameworkElement SidePanel
        {
            get => SideContent.Content as FrameworkElement;
            set
            {
                SideContent.Content = value;
                SideContent.Visibility = value == null ? Visibility.Collapsed : Visibility.Visible;
                FitCard();
            }
        }

        public void FitCard()
        {
            using var timing = FormOpeningTiming.Measure("FitCard");
            double actionWidth=0;
            foreach (Button button in Actions.Children)
            {
                button.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
                Actions.ColumnDefinitions[Grid.GetColumn(button)].MinWidth=button.DesiredSize.Width;
                actionWidth+=button.DesiredSize.Width;
            }
            // Preserve the field order and a single action row even on a narrow or magnified display.
            double minWidth=Math.Max(MinimumFieldsWidth,actionWidth+18);
            double side=0;
            if(SidePanel!=null)
            {
                SidePanel.Measure(new Size(double.PositiveInfinity,Math.Max(0,ActualHeight)));
                side=Math.Ceiling(SidePanel.DesiredSize.Width)+SideContent.Margin.Left;
            }
            InputCard.Width=Math.Max(minWidth, Math.Min(PreferredCardWidth, Math.Max(0,ActualWidth-2*CardSideMargin-side)));
            double gutters = Math.Max(0, ActualWidth - InputCard.Width - InputCard.Margin.Left - InputCard.Margin.Right);
            double left = Math.Max(side, CardHorizontalAlignment == HorizontalAlignment.Right ? gutters : Math.Floor(gutters / 2));
            SideColumn.Width = new GridLength(left);
            BalanceColumn.Width = new GridLength(Math.Max(0, gutters - left));
            Upper.MaxHeight=Math.Max(0,ActualHeight-Math.Min(108,ActualHeight/3));
            double height = Upper.MaxHeight -
                (side+InputCard.Width+InputCard.Margin.Left+InputCard.Margin.Right>ActualWidth ? SystemParameters.HorizontalScrollBarHeight : 0);
            InputCard.MaxHeight = Math.Max(0, height - InputCard.Margin.Top - InputCard.Margin.Bottom);
            SideContent.MaxHeight = Math.Max(0, height - SideContent.Margin.Top - SideContent.Margin.Bottom);
            Paper.InvalidateVisual();
        }
    }

    public interface IRecordPageHost { RecordPage Page { get; } }

    public enum RecordAction { Exit, Search, Print, Refresh, Edit, Remove, Add, Save, Cancel }

    public sealed class RecordButton : Button
    {
        public RecordAction? Action { get; internal set; }
        private bool permitted=true;
        public bool Permitted
        {
            get => permitted;
            set { permitted=value; CoerceValue(IsEnabledProperty); }
        }
        protected override bool IsEnabledCore => permitted && base.IsEnabledCore;
    }

    public static class RecordTemplates
    {
        public static System.Windows.Forms.Integration.ElementHost Host(FrameworkElement view,string name)
        {
            using var timing = FormOpeningTiming.Measure("ElementHost");
            var host=new System.Windows.Forms.Integration.ElementHost {Name=name,Dock=System.Windows.Forms.DockStyle.Fill,
                RightToLeft=System.Windows.Forms.RightToLeft.No};
            host.PropertyMap.Clear();
            host.Child=view;
            return host;
        }

        public static Button AddAction(RecordPage page, RecordAction action, string caption, double weight=1)
        {
            var button=new RecordButton { Action=action, Content=caption, Style=(Style)page.FindResource(action+"Action"),
                TabIndex=30-(int)action };
            page.Buttons.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(weight,GridUnitType.Star) });
            Grid.SetColumn(button,page.Buttons.Children.Count);
            page.Buttons.Children.Add(button);
            return button;
        }
    }
}

