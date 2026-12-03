using System;
using System.Windows.Forms;
using Station_System.Properties;
using dataAcess.Properties;

namespace Station_System
{
	public class TrayIconApplicationContext : ApplicationContext
	{
		public TrayIconApplicationContext(Form form)
			: base(form)
		{
			Application.ApplicationExit += ApplicationExitHandler;
			dataAcess.Properties.Settings.Default.databaseType = "backUp";
			Station_System.Properties.Settings.Default.localserver = dataAcess.Properties.Settings.Default.server;
			Station_System.Properties.Settings.Default.Save();
			dataAcess.Properties.Settings.Default.ourKey = "HGSSALSE";
			dataAcess.Properties.Settings.Default.Save();
		}

		protected override void OnMainFormClosed(object sender, EventArgs e)
		{
			if (Application.OpenForms.Count > 0)
			{
				base.MainForm = Application.OpenForms[0];
				return;
			}
			Application.Exit();
			base.OnMainFormClosed(sender, e);
		}

		protected virtual void OnApplicationExit(EventArgs e)
		{
			Application.Exit();
		}

		private void ApplicationExitHandler(object sender, EventArgs e)
		{
			OnApplicationExit(e);
		}
	}
}
