using System.Data;
using System.Data.SqlClient;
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
		private string result;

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

		public void deleteDesc(string billID, string BillType)
		{
			dtx = new DataTable();
			dtx = Requests.getData("select * from tbl_Descounts where billID=" + billID + " and BillType='" + BillType + "'");
			if (dtx.Rows.Count > 0)
			{
				resul = Requests.setDataWithTransaction("delete from tblEntries where id=" + dtx.Rows[0]["entryID"]?.ToString() + " and DocType='خصم فاتورة مبيعات/مشتريات'");
				resul = Requests.setDataWithTransaction("delete from tbl_Descounts where id=" + dtx.Rows[0]["id"]);
			}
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

		public string get_accountsList(string gID)
		{
			list = "";
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select accountgroupID from tbl_users_accounts where usergroupID=" + gID);
			if (dataTable.Rows.Count <= 0)
			{
				list = "77528883";
			}
			else
			{
				string text = dataTable.Rows[0][0].ToString();
				dataTable = new DataTable();
				dataTable = Requests.getData("select accountslist from tblAccountsGroups where id=" + text);
				if (dataTable.Rows.Count <= 0)
				{
					list = "77528883";
				}
				else if (!(dataTable.Rows[0]["accountslist"].ToString() != "") || !(dataTable.Rows[0]["accountslist"].ToString() != " "))
				{
					list = "77528883";
				}
				else
				{
					list = dataTable.Rows[0][0].ToString();
				}
			}
			dtx = new DataTable();
			dtx = Requests.getData("select accountID from tbl_Accounts_permessions where groupID=" + gID);
			if (dtx.Rows.Count > 0)
			{
				if (list == "")
				{
					list = "775288883";
				}
				for (int i = 0; i < dtx.Rows.Count; i++)
				{
					list = list + "," + dtx.Rows[i][0].ToString();
				}
			}
			return list;
		}

		public string get_Deff_accountsList(string gID)
		{
			list = "";
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select accountgroupID from tbl_users_accounts where usergroupID not in(" + gID + ")");
			if (dataTable.Rows.Count <= 0)
			{
				list = "77528883";
			}
			else
			{
				list = "77528883";
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					string text = dataTable.Rows[i][0].ToString();
					dtsd = new DataTable();
					dtsd = Requests.getData("select accountslist from tblAccountsGroups where id=" + text);
					if (dtsd.Rows.Count > 0 && dtsd.Rows[0]["accountslist"].ToString() != "" && dtsd.Rows[0]["accountslist"].ToString() != " " && dtsd.Rows[0]["accountslist"].ToString() != "0" && dtsd.Rows[0]["accountslist"].ToString() != "775288883")
					{
						list = list + "," + dtsd.Rows[0][0].ToString();
					}
				}
			}
			dtx = new DataTable();
			dtx = Requests.getData("select tbl_Accounts_permessions.accountID from tbl_Accounts_permessions,tblAccounts where tblAccounts.id=tbl_Accounts_permessions.accountId and tblAccounts.accounttype<>'رئيسي' and tbl_Accounts_permessions.groupID not in(" + gID + ")");
			if (dtx.Rows.Count > 0)
			{
				if (list == "")
				{
					list = "775288883";
				}
				for (int j = 0; j < dtx.Rows.Count; j++)
				{
					list = list + "," + dtx.Rows[j][0].ToString();
				}
			}
			return list;
		}

		public string get_deffrentAccount(string branchID)
		{
			acco = "";
			acco = get_Deff_accountsList(branchID);
			if (acco == "")
			{
				accountsList = "";
			}
			else
			{
				accountsList = "," + acco;
			}
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select DISTINCT tblAccounts.id,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tblAccounts.accounttype<>'رئيسي' and tbl_Accounts_permessions.groupId not in(" + branchID + ") ");
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId not in(" + branchID + ") and accountnumber like '" + Station_System.Properties.Settings.Default.cusomersFather + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.cusomersFather);
			if (dataTable2.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable2.Rows.Count; i++)
				{
					dataTable.Merge(Requests.getData("select  tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[i][0].ToString() + "%' and tblAccounts.accounttype<>'رئيسي' and accountnumber<>" + dataTable2.Rows[i][0].ToString()));
				}
			}
			dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId not in(" + branchID + ") and accountnumber like '" + Station_System.Properties.Settings.Default.mordenID + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.mordenID);
			if (dataTable2.Rows.Count > 0)
			{
				for (int j = 0; j < dataTable2.Rows.Count; j++)
				{
					dataTable.Merge(Requests.getData("select DISTINCT tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[j][0].ToString() + "%' and tblAccounts.accounttype<>'رئيسي' and accountnumber<>" + dataTable2.Rows[j][0].ToString()));
				}
			}
			accounts = "";
			if (dataTable.Rows.Count > 0)
			{
				for (int k = 0; k < dataTable.Rows.Count; k++)
				{
					accounts += dataTable.Rows[k][0].ToString();
					if (k + 1 < dataTable.Rows.Count)
					{
						accounts += ",";
					}
				}
				accounts += accountsList;
			}
			else if (accountsList == "")
			{
				accounts = "556633,7744555";
			}
			else
			{
				accounts = acco;
			}
			return accounts;
		}

		public string get_Spacial_Deffrent_accountsList(string gID)
		{
			list = "";
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select accountgroupID from tbl_users_accounts where usergroupID in(" + gID + ")");
			if (dataTable.Rows.Count <= 0)
			{
				list = "77528883";
			}
			else
			{
				list = "77528883";
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					string text = dataTable.Rows[i][0].ToString();
					dtsd = new DataTable();
					dtsd = Requests.getData("select accountslist from tblAccountsGroups where id=" + text);
					if (dtsd.Rows.Count > 0 && dtsd.Rows[0]["accountslist"].ToString() != "" && dtsd.Rows[0]["accountslist"].ToString() != " " && dtsd.Rows[0]["accountslist"].ToString() != "0" && dtsd.Rows[0]["accountslist"].ToString() != "775288883")
					{
						list = list + "," + dtsd.Rows[0][0].ToString();
					}
				}
			}
			dtx = new DataTable();
			dtx = Requests.getData("select tbl_Accounts_permessions.accountID from tbl_Accounts_permessions,tblAccounts where tblAccounts.id=tbl_Accounts_permessions.accountId and tblAccounts.accounttype<>'رئيسي' and tbl_Accounts_permessions.groupID in(" + gID + ")");
			if (dtx.Rows.Count > 0)
			{
				if (list == "")
				{
					list = "775288883";
				}
				for (int j = 0; j < dtx.Rows.Count; j++)
				{
					list = list + "," + dtx.Rows[j][0].ToString();
				}
			}
			return list;
		}

		public string get_Spacial_DeffrentAccount(string branchID)
		{
			acco = "";
			acco = get_Spacial_Deffrent_accountsList(branchID);
			if (acco == "")
			{
				accountsList = "";
			}
			else
			{
				accountsList = "," + acco;
			}
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select DISTINCT tblAccounts.id,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tblAccounts.accounttype<>'رئيسي' and tbl_Accounts_permessions.groupId in(" + branchID + ") ");
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId in(" + branchID + ") and accountnumber like '" + Station_System.Properties.Settings.Default.cusomersFather + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.cusomersFather);
			if (dataTable2.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable2.Rows.Count; i++)
				{
					dataTable.Merge(Requests.getData("select  tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[i][0].ToString() + "%' and tblAccounts.accounttype<>'رئيسي' and accountnumber<>" + dataTable2.Rows[i][0].ToString()));
				}
			}
			dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId in(" + branchID + ") and accountnumber like '" + Station_System.Properties.Settings.Default.mordenID + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.mordenID);
			if (dataTable2.Rows.Count > 0)
			{
				for (int j = 0; j < dataTable2.Rows.Count; j++)
				{
					dataTable.Merge(Requests.getData("select DISTINCT tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[j][0].ToString() + "%' and tblAccounts.accounttype<>'رئيسي' and accountnumber<>" + dataTable2.Rows[j][0].ToString()));
				}
			}
			accounts = "";
			if (dataTable.Rows.Count > 0)
			{
				for (int k = 0; k < dataTable.Rows.Count; k++)
				{
					accounts += dataTable.Rows[k][0].ToString();
					if (k + 1 < dataTable.Rows.Count)
					{
						accounts += ",";
					}
				}
				accounts += accountsList;
			}
			else if (accountsList == "")
			{
				accounts = "556633,7744555";
			}
			else
			{
				accounts = acco;
			}
			return accounts;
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
				dataTable = Requests.getData("select tblUsers.id,tblUsers.userName,tblUserGroup.usergroupName from tblUsers inner join tblUserGroup on tblUserGroup.id=tblUsers.usergroupID");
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

		public void getBranchaccountsList(string gID)
		{
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select accountgroupID from tbl_users_accounts where usergroupID=" + gID);
			if (dataTable.Rows.Count <= 0)
			{
				Program.accountsList = "";
			}
			else
			{
				string text = (Program.accountgroupID = dataTable.Rows[0][0].ToString());
				dataTable = new DataTable();
				dataTable = Requests.getData("select accountslist from tblAccountsGroups where id=" + text);
				if (dataTable.Rows.Count <= 0)
				{
					Program.accountsList = "";
				}
				else if (!(dataTable.Rows[0]["accountslist"].ToString() != "") || !(dataTable.Rows[0]["accountslist"].ToString() != " "))
				{
					Program.accountsList = "";
				}
				else
				{
					Program.accountsList = dataTable.Rows[0][0].ToString();
				}
			}
			dtx = new DataTable();
			dtx = Requests.getData("select accountID from tbl_Accounts_permessions where groupID=" + gID);
			if (dtx.Rows.Count > 0)
			{
				if (Program.accountsList == "")
				{
					Program.accountsList = "775288883";
				}
				for (int i = 0; i < dtx.Rows.Count; i++)
				{
					Program.accountsList = Program.accountsList + "," + dtx.Rows[i][0].ToString();
				}
			}
		}

		public void getBranches(ComboBox cmb)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "all";
			dataTable.Rows[0]["sho_diplay"] = "<كافة الفروع>";
			dataTable.Merge(ReferenceData.Read(ReferenceKind.Branches, "select convert(varchar,id) as sho_type,case when userGroupName='مدراء النظام' then 'المركز الرئيسي' else userGroupName end as sho_diplay from tblUserGroup where userGroupName='مدراء النظام'"));
			if (dataTable.Rows.Count >= 2)
			{
				dataTable.Rows[0][0] = dataTable.Rows[1][0];
			}
			dataTable.Merge(ReferenceData.Read(ReferenceKind.Branches, "select convert(varchar,id) as sho_type,case when userGroupName='مدراء النظام' then 'المركز الرئيسي' else userGroupName end as sho_diplay from tblUserGroup where userGroupName<>'مدراء النظام'"));
			if (cmb.Name.Contains("cmb_branches_Deff"))
			{
				dataTable.Rows.RemoveAt(0);
			}
			cmb.DataSource = dataTable;
			cmb.DisplayMember = "sho_diplay";
			cmb.ValueMember = "sho_type";
		}

		public DataTable getselect_Accounts(string where, string lstx)
		{
			if (lstx == "")
			{
				list_accounts = "";
			}
			else
			{
				list_accounts = " and id in(" + lstx + ") ";
			}
			new DataTable();
			return ReferenceData.Accounts("accounttype<>'رئيسي' " + where + " " + list_accounts);
		}

		public string getMordensCustomers()
		{
			string text = "";
			if (!clsSettings.userName.Contains("مدير النظام"))
			{
				text = getsList_OFAccount(Program.groupUser_id.ToString(), "id");
			}
			return " and (accountnumber not like '121%' and accountnumber not like '11%' and accountnumber not like '3%' and accountnumber not like'4%') " + text;
		}

		public void getFounds(ComboBox cmb, string branchID)
		{
			DataTable dataTable = new DataTable();
			query = "and accountnumber like '1211%' and accountnumber<>'1211' and accountType<>'رئيسي'";
			lst = "";
			if (branchID == "1" && clsSettings.userName.Contains("مدير النظام"))
			{
				lst = "";
			}
			else
			{
				if (Program.FoundID != "" && !clsSettings.userName.Contains("مدير النظام"))
				{
					query = query + " and id=" + Program.FoundID;
				}
				lst = get_accountsList(branchID);
			}
			dataTable = getselect_Accounts(query, lst);
			if (dataTable.Columns.Count > 0)
			{
				cmb.DataSource = dataTable;
				cmb.DisplayMember = dataTable.Columns[2].ToString();
				cmb.ValueMember = dataTable.Columns[0].ToString();
				if (dataTable.Rows.Count > 0 && clsSettings.FoundName != "")
				{
					cmb.Text = clsSettings.FoundName;
				}
			}
		}

		public void getStorages(ComboBox cmb, string branchID)
		{
			DataTable dataTable = new DataTable();
			query = "and accountnumber like '" + Station_System.Properties.Settings.Default.storageID + "%' and accountnumber<>'" + Station_System.Properties.Settings.Default.storageID + "' and accountType<>'رئيسي'";
			lst = "";
			if (branchID == "1" && clsSettings.userName.Contains("مدير النظام"))
			{
				lst = "";
			}
			else
			{
				lst = get_accountsList(branchID);
			}
			dataTable = getselect_Accounts(query, lst);
			if (dataTable.Columns.Count > 0)
			{
				cmb.DataSource = dataTable;
				cmb.DisplayMember = dataTable.Columns[2].ToString();
				cmb.ValueMember = dataTable.Columns[0].ToString();
			}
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
					case "4121":
						Station_System.Properties.Settings.Default.buyGoldDeff = dataTable.Rows[i][0].ToString();
						break;
					case "4122":
						Station_System.Properties.Settings.Default.SellGoldDeff = dataTable.Rows[i][0].ToString();
						break;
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
					Program.FoundID = dataTable2.Rows[0][2].ToString();
					clsSettings.FoundName = dataTable2.Rows[0][1].ToString();
				}
			}
		}

		public DataTable getDesc(string billID, string BillType)
		{
			dtx = new DataTable();
			dtx = Requests.getData("select * from tbl_Descounts where billID=" + billID + " and BillType in('" + BillType + "')");
			return dtx;
		}

		public bool getDescAccount(string DescAccount)
		{
			if (!(DescAccount == "") && !(DescAccount == string.Empty) && DescAccount != null && !(DescAccount == " "))
			{
				return true;
			}
			MessageBox.Show("يجب عليك تعيين حساب الخصوم لهذا الفرع", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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

		public void getGroups(ComboBox cmb)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("gName");
			dataTable.Columns.Add("grID");
			dataTable.Rows.Add("<<كافة المجموعات>>", "allgroups");
			dataTable.Merge(Requests.getData("select d.groupName_Arabic as[gName], (SELECT LEFT(mm.unitss,Len(mm.unitss)-2) FROM     (           (SELECT case when ( SELECT CONVERT(varchar,proG.id)+','  AS [text()]                 FROM tbl_ProductGroups proG               where d.id=proG.fatherid                 FOR XML PATH ('')             )<>'' then ''''+convert(varchar,d.id)+''''+','+''''+( SELECT CONVERT(varchar,proG.id)+''''+','+''''  AS [text()]                 FROM tbl_ProductGroups proG               where d.id=proG.fatherid                 FOR XML PATH ('')             ) else ''''+convert(varchar,d.id)+''''+',,' end  as [unitss]             )             ) mm             ) as grID from tbl_ProductGroups d"));
			cmb.DataSource = dataTable;
			cmb.DisplayMember = "gName";
			cmb.ValueMember = "grID";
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

		public string getsList_OFAcc(string branchID)
		{
			acco = "";
			acco = get_accountsList(branchID);
			if (acco == "")
			{
				accountsList = "";
			}
			else
			{
				accountsList = "," + acco;
			}
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select DISTINCT tblAccounts.id,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + branchID + " ");
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + branchID + " and accountnumber like '" + Station_System.Properties.Settings.Default.cusomersFather + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.cusomersFather);
			if (dataTable2.Rows.Count > 0)
			{
				dataTable.Merge(Requests.getData("select  tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[0][0].ToString() + "%'  and accountnumber<>" + dataTable2.Rows[0][0].ToString()));
			}
			dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + branchID + " and accountnumber like '" + Station_System.Properties.Settings.Default.mordenID + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.mordenID);
			if (dataTable2.Rows.Count > 0)
			{
				dataTable.Merge(Requests.getData("select DISTINCT tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[0][0].ToString() + "%'  and accountnumber<>" + dataTable2.Rows[0][0].ToString()));
			}
			accounts = "";
			if (dataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					accounts += dataTable.Rows[i][0].ToString();
					if (i + 1 < dataTable.Rows.Count)
					{
						accounts += ",";
					}
				}
				accounts += accountsList;
			}
			else if (accountsList == "")
			{
				accounts = "556633,7744555";
			}
			else
			{
				accounts = acco;
			}
			return accounts;
		}

		public string getsList_OFAccount(string branchID, string where)
		{
			acco = "";
			acco = get_accountsList(branchID);
			if (acco == "")
			{
				accountsList = "";
			}
			else
			{
				accountsList = "," + acco;
			}
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select DISTINCT tblAccounts.id,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + branchID + " ");
			DataTable dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + branchID + " and accountnumber like '" + Station_System.Properties.Settings.Default.cusomersFather + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.cusomersFather);
			if (dataTable2.Rows.Count > 0)
			{
				dataTable.Merge(Requests.getData("select  tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[0][0].ToString() + "%'  and accountnumber<>" + dataTable2.Rows[0][0].ToString()));
			}
			dataTable2 = new DataTable();
			dataTable2 = Requests.getData("select DISTINCT tblAccounts.accountNumber,accountName from tblAccounts,tbl_Accounts_permessions where tblAccounts.id=tbl_Accounts_permessions.accountId and tbl_Accounts_permessions.groupId=" + branchID + " and accountnumber like '" + Station_System.Properties.Settings.Default.mordenID + "%' and accountnumber<>" + Station_System.Properties.Settings.Default.mordenID);
			if (dataTable2.Rows.Count > 0)
			{
				dataTable.Merge(Requests.getData("select DISTINCT tblAccounts.id,accountName from tblAccounts where tblAccounts.accountNumber like '" + dataTable2.Rows[0][0].ToString() + "%'  and accountnumber<>" + dataTable2.Rows[0][0].ToString()));
			}
			accounts = " and " + where + " in(";
			if (dataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (dataTable.Rows[i][0].ToString() != "" && dataTable.Rows[i][0].ToString() != " ")
					{
						accounts += dataTable.Rows[i][0].ToString();
						if (i + 1 < dataTable.Rows.Count)
						{
							accounts += ",";
						}
					}
				}
				accounts = accounts + accountsList + ") ";
			}
			else if (accountsList == "")
			{
				accounts = " and " + where + " in(556633,7744555) ";
			}
			else
			{
				accounts = " and " + where + " in(" + acco + ") ";
			}
			accounts = accounts.Replace(", ", ",");
			accounts = accounts.Replace(" ,", ",");
			accounts = accounts.Replace(",,", ",");
			accounts = accounts.Replace(",)", ")");
			return accounts;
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

		public string updatePassword(string userPassword, int userID)
		{
			SqlParameter[] array = new SqlParameter[2]
			{
				new SqlParameter("@userid", SqlDbType.BigInt),
				null
			};
			array[0].Value = userID;
			array[1] = new SqlParameter("@NewPassword", SqlDbType.VarChar, 100);
			array[1].Value = userPassword;
			result = Requests.setDataWithStoredProcedure("NewPassword", array);
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}
	}
}
