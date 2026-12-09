using System;
using System.Data;
using System.Windows.Forms;
using Station_System.Properties;
using dataAcess;

namespace Station_System.BL
{
	internal class cls_gets
	{
		private static cls_login bl2 = new cls_login();

		public static string motbagiatAccount;

		public static string[] arrNul = new string[3] { "0", "", "." };


		public static void getFounds(ComboBox cmb_founds, string permission)
		{
			bl2.getFounds(cmb_founds, permission);
		}

		public static string getMotbgiatAccount(string accountID)
		{
			if (accountID != "" && accountID != "0")
			{
				motbagiatAccount = accountID;
			}
			motbagiatAccount = Station_System.Properties.Settings.Default.Ajoor;
			return motbagiatAccount;
		}

		public static string getAccounts()
		{
			return bl2.getMordensCustomers();
		}

		public static void getstorage(ComboBox cmb_storage, string branchID)
		{
			bl2.getStorages(cmb_storage, branchID);
		}
	}
}
