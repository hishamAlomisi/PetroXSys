using System.Windows.Controls;

namespace dataAcess.Presentation
{
    public partial class RecordHeading : UserControl
    {
        public RecordHeading() { InitializeComponent(); }
        public TextBlock Caption => Heading;
        public Border Stripe => TitleBar;
        public Button Filters => FilterToggle;
    }
}
