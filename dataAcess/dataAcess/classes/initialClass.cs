using System;
using System.Data;
using System.Windows.Forms;

namespace dataAcess.classes
{
	public class initialClass
	{
		public static DataTable dtGeneralAccounts = new DataTable();

		public static void initalData()
		{
			LoadAccounts();
			dataClass.dtCurrencies = ReferenceData.Read(ReferenceKind.Currencies, "select * from tblCurrencies");
			dataClass.dtShowTypes = new DataTable();
			dataClass.dtShowTypes.Columns.Add("thevalue");
			dataClass.dtShowTypes.Columns.Add("theText");
			dataClass.dtShowTypes.Rows.Add("عرض حسب تاريخ", "عرض حسب تاريخ");
			dataClass.dtShowTypes.Rows.Add("عرض كافة السجلات", "عرض كافة السجلات");
			dataClass.dtReportsShowType = new DataTable();
			dataClass.dtReportsShowType.Columns.Add("thevalue");
			dataClass.dtReportsShowType.Columns.Add("theText");
			dataClass.dtReportsShowType.Rows.Add("vewMain2.theDate<=", "حتى يوم");
			dataClass.dtReportsShowType.Rows.Add("vewMain2.theDate=", "خلال يوم");
			dataClass.dtReportsShowType.Rows.Add("between", "خلال الفترة من");
			dataClass.dtReportsShowType.Rows.Add("month(vewMain2.theDate)=", "خلال شهر");
			dataClass.dtReportsShowType.Rows.Add("year(vewMain2.theDate)=", "خلال سنة");
		}

		private static void LoadAccounts()
		{
			dtGeneralAccounts = ReferenceData.RawAccounts();
			dataClass.dtFunds = dataAcess.ConfiguredAccounts.Children(dtGeneralAccounts, "CashParentAccountNumber");
			dataClass.dtAllAccounts = myData.cloneDataTable(dtGeneralAccounts, "accounttype='فرعي'");
		}

		internal static DataTable AccountDirectory()
		{
			return AccountVisibility.Filter(ReferenceData.Read(ReferenceKind.Accounts, accountModel.DirectoryQuery), "رقم");
		}

		public static void RefreshAccounts()
		{
			ReferenceData.Invalidate(ReferenceKind.Accounts);
			LoadAccounts();
		}

		public static void AccountDirectorySaved(Form origin)
		{
			var previous = dtGeneralAccounts;
			RefreshAccounts();
			Presentation.AccountDirectoryUpdates.Publish(origin, previous, dtGeneralAccounts);
		}

		public static void RefreshCurrencies()
		{
			ReferenceData.Invalidate(ReferenceKind.Currencies);
			dataClass.dtCurrencies = ReferenceData.Read(ReferenceKind.Currencies, "select * from tblCurrencies");
		}

		public static string getGroupAccount(string objectName = "tblAccounts.", bool withAnd = true, bool madenType = false, bool daenType = false, bool ShowAccounts = false)
		{
			var permissions = new System.Collections.Generic.List<string>();
			if (madenType) permissions.Add(AccountVisibility.Debit);
			if (daenType) permissions.Add(AccountVisibility.Credit);
			if (ShowAccounts) permissions.Add(AccountVisibility.Report);
			return withAnd ? AccountVisibility.And(objectName + "ID", permissions.ToArray())
				: AccountVisibility.Condition(objectName + "ID", permissions.ToArray());
		}


        public static bool CanViewOtherUsers() => BranchPermissions.CanViewOthers;

        public static bool chkUserPerm(CheckBox ob)
        {
            if (ob == null || ob.IsDisposed) return false;
            ob.CheckedChanged -= CheckRecordScope;
            ob.Checked = !CanViewOtherUsers();
            ob.CheckedChanged += CheckRecordScope;
            return true;
        }

        private static void CheckRecordScope(object sender, EventArgs e)
        {
            var filter = (CheckBox)sender;
            if (filter.Checked || CanViewOtherUsers()) return;
            filter.Checked = true;
            BranchPermissions.Check("frm_Users", "ViewOthers");
        }
	}
}
