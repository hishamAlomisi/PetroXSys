using System.Reflection;
using System.Windows.Forms;

namespace dataAcess
{
	public class layoutSettings
	{
		public static void checkTableLay(Control cont)
		{
			foreach (object control2 in cont.Controls)
			{
				Control control = (Control)control2;
				if (control.GetType() == typeof(TableLayoutPanel))
				{
					TableLayoutPanel tableLayoutPanel = (TableLayoutPanel)control;
					tableLayoutPanel.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(tableLayoutPanel, true, null);
				}
				else
				{
					checkTableLay(control);
				}
			}
		}
	}
}
