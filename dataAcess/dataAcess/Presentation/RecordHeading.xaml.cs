using System;
using System.Windows;
using System.Windows.Controls;

namespace dataAcess.Presentation
{
    public partial class RecordHeading : UserControl
    {
        public RecordHeading() { InitializeComponent(); }
        public TextBlock Caption => Heading;
        public Border Stripe => TitleBar;
        public Button Filters => FilterToggle;
        private Action selectBranches;
        private bool selectorConnected;

        internal void SetBranchSelector(Action select)
        {
            if (!selectorConnected)
            {
                BranchSelector.Click += (sender, args) => selectBranches?.Invoke();
                selectorConnected = true;
            }
            selectBranches = select;
            BranchSelector.Visibility = select == null ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}
