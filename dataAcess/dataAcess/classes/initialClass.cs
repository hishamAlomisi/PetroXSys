using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace dataAcess.classes
{
	public class initialClass
	{
		public static DataTable dtAccountsView = new DataTable();

		public static DataTable dtGeneralAccounts = new DataTable();

		public static void initalData()
		{
			dtAccountsView = Requests.getData("select a.id as [رقم],father.accountName as [الحساب الاب],a.accountName as [اسم الحساب],a.accountNumber as [رقم الحساب],a.tradingName as [الاسم التجاري],a.phone as [التلفون],a.accountType as [نوع الحساب],a.AccountReference as[الحساب الختامي],a.note as [ملاحظات],branchName as[الفرع],case when a.isSystem=1 then 'system' else 'user' end as [النوع],userName as[المستخدم],a.enterTime as [وقت الادخال],(select count(b.id) from tblAccounts as b where b.fatherNumber=a.accountNumber) as hasAccouts from tblAccounts as a,tblAccounts as father ,tblBranches,tblUsers where a.fatherNumber=father.accountNumber and a.branchID=tblBranches.id and a.userID=tblUsers.id");
			dtGeneralAccounts = Requests.getData("select * from tblAccounts");
			dataClass.dtFunds = myData.cloneDataTable(dtGeneralAccounts, "accounttype='فرعي' and accountnumber like '" + clsSettings.fundsAccounts + "%'");
			dataClass.dtAllAccounts = myData.cloneDataTable(dtGeneralAccounts, "accounttype='فرعي'");
			dataClass.dtCurrencies = Requests.getData("select * from tblCurrencies");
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
			dataClass.dtBranches = new DataTable();
			dataClass.dtBranches.Columns.Add("id");
			dataClass.dtBranches.Columns.Add("branchName");
			dataClass.dtBranches.Rows.Add("0", "<كافة الفروع>");
			dataClass.dtBranches.Merge(Requests.getData("select convert(varchar,id) as id,branchName from tblBranches2"));
		}

		public static string getGroupAccount(string objectName = "tblAccounts.", bool withAnd = true, bool madenType = false, bool daenType = false, bool ShowAccounts = false)
		{
			if (!long.TryParse(clsSettings.userID, out long userId) || userId <= 0) return " ";
			string permissions = "'AllProcess'" + (madenType ? ",'cmb_from_account'" : "") +
				(daenType ? ",'cmb_to_account'" : "") + (ShowAccounts ? ",'ShowAccounts'" : "");
			string restricted = userId == 3 ? "" : " OR NOT EXISTS (SELECT 1 FROM dbo.tblProtectedAccountsExceptions AS rule" +
				" WHERE rule.AccountsGroupID = g.ID AND rule.AuthUserID = " + userId.ToString(CultureInfo.InvariantCulture) +
				" AND rule.pername IN (" + permissions + "))";
			DataTable groups = Requests.getData("SELECT AccountsList FROM dbo.tblAccountsGroups AS g WHERE g.ID = 5" + restricted);
			if (groups.Columns.Contains("error")) throw new InvalidOperationException(Convert.ToString(groups.Rows[0][0]));
			var ids = groups.Rows.Cast<DataRow>().SelectMany(row => Convert.ToString(row[0]).Split(','))
				.Select(value => long.TryParse(value, out long id) ? id : 0).Where(id => id > 0).Distinct()
				.Select(id => id.ToString(CultureInfo.InvariantCulture)).ToArray();
			if (ids.Length == 0) return " ";
			return (withAnd ? " and " : "") + objectName + "ID not in (" + string.Join(",", ids) + ") ";
		}


        public static bool CanViewOtherUsers()
        {
            if(clsSettings.userID=="3") return true;
            DataTable data = Requests.getData("select r.RolStatu from tblPermissions as p,tblRols as r where r.PermissionID=p.ID and p.TheValues='tS_chkUser' and r.GroupID=(select groupID from tbl_PermissionsGroup_users where userID=" + clsSettings.userID + ")");
            return data.Rows.Count>0 && Convert.ToString(data.Rows[0][0])=="1";
        }

        public static bool chkUserPerm(CheckBox ob)
        {
            try {
                bool allowed=CanViewOtherUsers();
                ob.Checked=!allowed;
                ob.Enabled=allowed;
                return true;
            }
            catch (Exception) { return false; }
        }
	}
}
