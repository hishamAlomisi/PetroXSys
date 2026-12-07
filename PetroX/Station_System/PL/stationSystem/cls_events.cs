using System.Data;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.Properties;

namespace Station_System.PL.stationSystem
{
	internal class cls_events
	{
		private BalloonTip ballon = new BalloonTip();

		public static DataTable dtPerm = new DataTable();

		public cls_events()
		{
			ballon.CaptionImage = Resources.Info;
			ballon.DefaultBalloonWidth = 60;
			ballon.MinimumBalloonWidth = 40;
			ballon.ShowBalloonOnFocus = true;
		}

		public void checkMumbers(object sender, KeyPressEventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			if (!char.IsControl(e.KeyChar))
			{
				if (char.IsDigit(e.KeyChar) || e.KeyChar == '.')
				{
					ballon.CloseBalloon();
					return;
				}
				e.Handled = true;
				ballon.SetBalloonCaption(textBox, "ارقام فقط !!");
				ballon.SetBalloonText(textBox, "لايمكن اضافة حروف في هذا الحقل");
				ballon.ShowBalloon(textBox);
				dataAcess.Presentation.NativeInputState.Focus(textBox);
			}
		}
	}
}
