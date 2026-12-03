using System;
using System.Windows.Forms;
using Station_System.DAL;
using Station_System.PL;
using dataAcess.forms;

namespace Station_System
{
	internal static class Program
	{
		public static string DviceID;

		public static string Confi_notes;

		public static string FoundID = "";

		public static int groupUser_id = 0;

		public static int Perm_groupID = 0;

		public static int NotesDone;

		public static int DeffRef = 0;

		public static int TestConnection = 0;

		public static string accountsList;

		public static string accountgroupID;

		public static string q;

		public static DataAccessLayer dal;

		[STAThread]
		private static void Main()
		{
			PetroXDpi.InitializeApplication();
			PetroXSettingsMigration.RestorePreviousSettings();
			PetroXBrand.InitializeApplication();
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			PetroXDisplay.InitializeApplication();
			dataAcess.Presentation.StatementDocuments.OpenRequested = document => frm_container.get_container.NavigateToStatementDocument(document);
			if (Control.ModifierKeys == (Keys.Shift | Keys.Control))
			{
				Application.Run(new TrayIconApplicationContext(new frmActiveSys()));
			}
			if (Control.ModifierKeys == Keys.Shift)
			{
				Application.Run(new TrayIconApplicationContext(new frmFirstSettings()));
			}
			else
			{
				Application.Run(new TrayIconApplicationContext(new frmSplash()));
			}
		}
	}
}
