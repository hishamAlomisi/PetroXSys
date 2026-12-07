using System.Windows;
using System.Windows.Controls;

namespace dataAcess.Presentation
{
    public partial class RecordFilter : UserControl
    {
        public RecordFilter() { using (FormOpeningTiming.Measure("RecordFilter XAML")) InitializeComponent(); }
        public ComboBox Mode => ModeControl;
        public DateSelector Date => DateControl;
        public Border DateFrame => DateBorder;
        public Border ModeFrame => ModeBorder;
        public Orientation Orientation
        {
            get => Parts.Orientation;
            set
            {
                Parts.Orientation=value;
                bool inline=value==Orientation.Horizontal;
                Parts.FlowDirection=inline ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
                DateBorder.Margin=inline ? new Thickness(4,0,0,0) : new Thickness(0,2,0,0);
            }
        }
    }
}

