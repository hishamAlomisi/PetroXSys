using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Management;
using System.Net;
using System.Windows.Forms;
using Station_System.DAL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.BL
{
	internal class cls_login
	{
		private string list;

		private DataTable dtsd = new DataTable();

		private DataTable dtsd2 = new DataTable();

		private DataTable dtx = new DataTable();

		private DataTable dtAmounts = new DataTable();

		private string accounts;

		private string accountsList;

		private string acco = "";

		private string resul;

		private newDataBase cls_string = new newDataBase();

		private DataTable dtC = new DataTable();

		private cls_newTables newTables;

		private string lst;

		private string query;

		private string list_accounts;

		public cls_login()
		{
			if (Program.dal == null)
			{
				Program.dal = new DataAccessLayer("frms");
			}
			newTables = new cls_newTables(Program.dal);
		}

		public bool checkLoc(string type, string date1, string date2)
		{
			if (type != "update")
			{
				dtsd.Clear();
				dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + date1 + "' ORDER BY tblLockProsesses. id DESC");
				if (dtsd.Rows.Count <= 0)
				{
					return true;
				}
				MessageBox.Show(" لايمكن الاضافة بهذا التاريخ بسبب قيود اقفال العمليات  ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			dtsd.Clear();
			dtsd2.Clear();
			dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + date2 + "' ORDER BY tblLockProsesses. id DESC");
			dtsd2 = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + date1 + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd.Rows.Count <= 0 && dtsd2.Rows.Count <= 0)
			{
				return true;
			}
			MessageBox.Show(" لايمكن التغيير بهذا التاريخ بسبب قيود اقفال العمليات  ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}

		public string get_AccountAmount(string accountID, string currencyID)
		{
			dtAmounts.Clear();
			if (currencyID != "")
			{
				dtAmounts = Requests.getData("select sum(Amount) as amount from vewMain where accountID=" + accountID + " and currencyID=" + currencyID + " having count(amount)>0");
			}
			else
			{
				dtAmounts = Requests.getData("select sum(exchangeAmount) as amount from vewMain where accountID=" + accountID + " having count(amount)>0");
			}
			if (dtAmounts.Rows.Count <= 0)
			{
				return "0";
			}
			return dtAmounts.Rows[0][0].ToString();
		}











		public DataTable get_users()
		{
			DataTable dataTable = new DataTable();
			try
			{
				dataTable = Requests.getDataWithStoredProcedure("sp_getusers", null);
			}
			catch
			{
				dataTable.Columns.Add("err");
				dataTable.Columns.Add("err2");
				dataTable.Rows.Add();
				dataTable.Rows[0][0] = "err";
				dataTable.Rows[0][1] = "err";
			}
			return dataTable;
		}

		public DataTable get_users2()
		{
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			try
			{
				dataTable = Requests.getData("select tblUsers.id,tblUsers.userName,tblUserGroup.usergroupName from tblUsers left join tblUserGroup on tblUserGroup.id=tblUsers.usergroupID");
				dataTable2 = Requests.getData("select name from sys.servers");
				if (dataTable2.Rows.Count > 0)
				{
					Station_System.Properties.Settings.Default.localserver = dataTable2.Rows[0][0].ToString();
					Station_System.Properties.Settings.Default.Save();
				}
			}
			catch
			{
				dataTable.Columns.Add("err");
				dataTable.Columns.Add("err2");
				dataTable.Rows.Add();
				dataTable.Rows[0][0] = "err";
				dataTable.Rows[0][1] = "err";
			}
			return dataTable;
		}





		public string getMordensCustomers()
		{
			return " and (accountnumber not like '121%' and accountnumber not like '11%' and accountnumber not like '3%' and accountnumber not like'4%') " + AccountVisibility.And("id");
		}

		public void getFounds(ComboBox cmb, string permission)
		{
			dataClass.BindAccountList(cmb, ReferenceData.Funds(permission));
			dataClass.SelectDefaultFund(cmb);
		}

		public void getStorages(ComboBox cmb, string ignoredGroupId)
		{
			string prefix = Station_System.Properties.Settings.Default.storageID;
			dataClass.BindAccountList(cmb, ReferenceData.Accounts("accounttype='فرعي' and accountnumber like '" + prefix + "%'"));
		}

		public string getCPUID()
		{
			string text = "";
			foreach (ManagementBaseObject instance in new ManagementClass("win32_processor").GetInstances())
			{
				ManagementObject managementObject = (ManagementObject)instance;
				if (!(text != ""))
				{
					text = managementObject.Properties["processorID"].Value.ToString();
					return text + Dns.GetHostName();
				}
			}
			return text + Dns.GetHostName();
		}

		public void getDeffAccounts(string groupID)
		{
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select DISTINCT tblAccounts.id,tbl_Accounts_permessions.fathernumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + groupID + " ");
			if (dataTable.Rows.Count > 0)
			{
				Station_System.Properties.Settings.Default.firstAccount = 1;
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					switch (dataTable.Rows[i]["fathernumber"].ToString())
					{
					case "4123":
						Station_System.Properties.Settings.Default.BuyCurrDeff = dataTable.Rows[i][0].ToString();
						break;
					case "4124":
						Station_System.Properties.Settings.Default.SellCurrDeff = dataTable.Rows[i][0].ToString();
						break;
					case "4125":
						Station_System.Properties.Settings.Default.Ajoor = dataTable.Rows[i][0].ToString();
						break;
					case "4126":
						Station_System.Properties.Settings.Default.CurrencyDeffAccountID = dataTable.Rows[i][0].ToString();
						break;
					case "4127":
						Station_System.Properties.Settings.Default.D_Desc = dataTable.Rows[i][0].ToString();
						Station_System.Properties.Settings.Default.M_Desc = dataTable.Rows[i][0].ToString();
						break;
					}
				}
				Station_System.Properties.Settings.Default.Save();
			}
			Station_System.Properties.Settings.Default.Save();
			if (dataTypes.getInt(clsSettings.userID) > 0)
			{
				DataTable dataTable2 = new DataTable();
				dataTable2 = Requests.getData("SELECT dbo.tblDocumentsFunds.ID, dbo.tblAccounts.AccountName FoundName,tblDocumentsFunds.AccountID\r\nFROM  dbo.tblDocumentsFunds, dbo.tblAccounts where dbo.tblDocumentsFunds.AccountID = dbo.tblAccounts.ID\r\nand tblDocumentsFunds.TheUserID = " + clsSettings.userID);
				if (dataTable2.Rows.Count > 0)
				{
					clsSettings.DefaultFundID = Convert.ToInt64(dataTable2.Rows[0][2]);
					clsSettings.FoundName = dataTable2.Rows[0][1].ToString();
				}
			}
		}

		public bool getDescAccount(string DescAccount)
		{
			if (!(DescAccount == "") && !(DescAccount == string.Empty) && DescAccount != null && !(DescAccount == " "))
			{
				return true;
			}
			MessageBox.Show("يجب تعيين حساب الخصوم لمجموعة المستخدم", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}

		public void getDocuments(ComboBox cmb)
		{
			cmb.DataSource = new DataTable
			{
				Columns = { "sho_type", "sho_diplay" },
				Rows = 
				{
					new object[2] { "AllDocs", " <<كافة المستندات>>" },
					new object[2] { "فاتورة مبيعات", "فاتورة مبيعات" },
					new object[2] { "فاتورة مشتريات", "فاتورة مشتريات" },
					new object[2] { "فاتورة مردودات المبيعات", "فاتورة مردودات المبيعات" },
					new object[2] { "فاتورة مردودات المشتريات", "فاتورة مردودات المشتريات" },
					new object[2] { "رصيد افتتاحي للمخزون", "رصيد افتتاحي للمخزون" },
					new object[2] { "فاتورة تصريف التالف", "فاتورة تصريف التالف" },
					new object[2] { "امر صرف مخزني", "امر صرف مخزني" },
					new object[2] { "امر توريد مخزني", "امر توريد مخزني" },
					new object[2] { "جرد الصندوق", "جرد الصندوق" },
					new object[2] { "رصيد افتتاحي", "رصيد افتتاحي" },
					new object[2] { "قبض عملاء ", "سند قبض عملاء نقدا\u064b" },
					new object[2] { "صرف عملاء ", "سند صرف عملاء نقدا\u064b" },
					new object[2] { "شراء عملة", "شراء عملة" },
					new object[2] { "بيع عملة", "بيع عملة" },
					new object[2] { "قيد بسيط", "سند قيد بسيط" },
					new object[2] { "قيد مزدوج", "سند قيد مزدوج" }
				}
			};
			cmb.DisplayMember = "sho_diplay";
			cmb.ValueMember = "sho_type";
		}

		public string getNewsBar()
		{
			dtC = new DataTable();
			dtC = Requests.getData("SELECT 1 FROM sysobjects WHERE name = 'tbl_newsBar'");
			if (dtC.Rows.Count <= 0)
			{
				return "";
			}
			dtC = new DataTable();
			dtC = Requests.getData("select * from tbl_newsBar");
			if (dtC.Rows.Count <= 0)
			{
				return "";
			}
			return dtC.Rows[0][1].ToString();
		}





		public void getStorage_Documents(ComboBox cmb)
		{
			cmb.DataSource = new DataTable
			{
				Columns = { "sho_type", "sho_diplay" },
				Rows = 
				{
					new object[2] { "AllDocs", " <<كافة العمليات>>" },
					new object[2] { "FristAmountBill", "رصيد اول المدة" },
					new object[2] { "BuiesBill", "عمليات الشراء" },
					new object[2] { "SalseBill", "عمليات البيع" },
					new object[2] { "عمليات مردودات الشراء", "عمليات مردودات الشراء" },
					new object[2] { "عمليات مردودات المبيعات", "عمليات مردودات المبيعات" },
					new object[2] { "عملية امر صرف مخزني", "عملية امر صرف مخزني" },
					new object[2] { "عملية امر قبض مخزني", "عملية امر قبض مخزني" },
					new object[2] { "عمليات تصريف البضاعة التالفة", "عمليات تصريف البضاعة التالفة" },
					new object[2] { "عمليات ادخال الكميات المجانية", "عمليات ادخال الكميات المجانية" },
					new object[2] { "عمليات صرف الكميات المجانية", "عمليات صرف الكميات المجانية" }
				}
			};
			cmb.DisplayMember = "sho_diplay";
			cmb.ValueMember = "sho_type";
		}

		public void getUsers(ComboBox cmb)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("id");
			dataTable.Columns.Add("userName");
			dataTable.Rows.Add("0", "<<كافة المستخدمين>>");
			dataTable.Merge(Requests.getData("select convert(varchar,id) as id,userName from tblUsers"));
			cmb.DataSource = dataTable;
			cmb.DisplayMember = "userName";
			cmb.ValueMember = "id";
		}

		public DataTable login(string user_name, string user_password)
		{
			return Requests.getData(string.Format(clsSettings.loginQuery(), user_name.Replace("'", "''"), user_password.Replace("'", "''")));
		}

		private static long LoginUserId => long.Parse(clsSettings.userID, CultureInfo.InvariantCulture);

		public string getCurrentPassword()
		{
			using var connection = dataAccessLayer.CreateConnection();
			using var command = new SqlCommand("SELECT UserPassword FROM dbo.tblUsers WHERE ID=@userid", connection);
			command.Parameters.Add("@userid", SqlDbType.BigInt).Value = LoginUserId;
			BranchDatabase.Open(connection);
			return command.ExecuteScalar()?.ToString();
		}

		public bool updatePassword(string userPassword)
		{
			var parameters = new[]
			{
				new SqlParameter("@userid", SqlDbType.BigInt) { Value = LoginUserId },
				new SqlParameter("@NewPassword", SqlDbType.VarChar, 100) { Value = userPassword }
			};
			return string.Equals(Requests.setDataWithStoredProcedure("NewPassword", parameters), "ok", StringComparison.OrdinalIgnoreCase);
		}
	}
}
