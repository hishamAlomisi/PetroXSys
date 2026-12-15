using System.Windows;
using System.Windows.Controls;

namespace dataAcess.Presentation
{
    public sealed class BranchAccountEntry : UserControl
    {
        public AccountEntry Account { get; }
        public ComboBox Branch { get; }

        public BranchAccountEntry(AccountEntry account)
        {
            Account = account;
            FlowDirection = FlowDirection.LeftToRight;
            Focusable = false;
            IsTabStop = false;
            var parts = new Grid();
            parts.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(65, GridUnitType.Star) });
            parts.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(35, GridUnitType.Star) });
            Branch = new ComboBox { Name = "cmbAccountBranch", TabIndex = 3, FlowDirection = FlowDirection.LeftToRight,
                Margin = new Thickness(0), BorderThickness = new Thickness(0) };
            Branch.SetResourceReference(StyleProperty, "Choice");
            System.Windows.Automation.AutomationProperties.SetName(Branch, "فرع الحساب");
            System.Windows.Automation.AutomationProperties.SetName(Account.Editor, "الحساب في الفرع المحدد");
            Grid.SetColumn(Branch, 1);
            System.Windows.Input.KeyboardNavigation.SetTabIndex(Account, 4);
            parts.Children.Add(Account);
            parts.Children.Add(Branch);
            Content = parts;
        }
    }
}
