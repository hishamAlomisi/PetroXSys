using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Station_System
{
	internal static class PetroXBrand
	{
		internal static readonly Color Navy = Color.FromArgb(5, 31, 73);

		internal static readonly Color Blue = Color.FromArgb(0, 138, 239);

		internal static readonly Icon Icon = LoadIcon();

		internal static readonly Image Logo = LoadImage("Logo.png");

		internal static readonly Image HeaderLogo = LoadImage("HeaderLogo.png");

		internal static readonly Image ContainerBackground = LoadImage("Container.jpg");

		internal static readonly Image LoginBackground = LoadImage("Login.png");

		internal static readonly Image SplashBackground = LoadImage("Splash.png");

		private static Stream Open(string name)
		{
			return typeof(PetroXBrand).Assembly.GetManifestResourceStream("Station_System.Branding." + name);
		}

		private static Image LoadImage(string name)
		{
			using (Stream stream = Open(name))
			{
				using (Image original = Image.FromStream(stream))
				{
					return new Bitmap(original);
				}
			}
		}

		private static Icon LoadIcon()
		{
			using (Stream stream = Open("PetroX.ico"))
			{
				using (Icon icon = new Icon(stream))
				{
					return (Icon)icon.Clone();
				}
			}
		}

		internal static bool IsDesignMode(Control control)
		{
			if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
			{
				return true;
			}
			for (Control control2 = control; control2 != null; control2 = control2.Parent)
			{
				if (control2.Site != null && control2.Site.DesignMode)
				{
					return true;
				}
			}
			return false;
		}

		internal static void InitializeApplication()
		{
			SetCurrentProcessExplicitAppUserModelID("PetroX.FuelStationAccounting");
			Application.Idle += delegate
			{
				foreach (Form openForm in Application.OpenForms)
				{
					if (!openForm.IsDisposed && openForm.Icon != Icon)
					{
						openForm.Icon = Icon;
					}
				}
			};
		}

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		private static extern int SetCurrentProcessExplicitAppUserModelID(string appID);
	}
}
