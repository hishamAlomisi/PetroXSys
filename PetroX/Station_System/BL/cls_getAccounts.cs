using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using dataAcess;
using dataAcess.classes;

namespace Station_System.BL
{
	internal class cls_getAccounts
	{
		private string result;





		public string add_new_account(string[] paramin, Form origin = null)
		{
			if (paramin != null)
			{
				SqlParameter[] array = new SqlParameter[paramin.Length];
				array[0] = new SqlParameter("@father_id", SqlDbType.VarChar, 20);
				array[0].Value = paramin[0];
				array[1] = new SqlParameter("@acco_name", SqlDbType.VarChar, 150);
				array[1].Value = paramin[1];
				array[2] = new SqlParameter("@acco_number", SqlDbType.VarChar, 20);
				array[2].Value = paramin[2];
				array[3] = new SqlParameter("@acco_type", SqlDbType.VarChar, 50);
				array[3].Value = paramin[3];
				array[4] = new SqlParameter("@acco_ref", SqlDbType.VarChar, 50);
				array[4].Value = paramin[4];
				array[5] = new SqlParameter("@enter_time", SqlDbType.VarChar, 50);
				array[5].Value = paramin[5];
				array[6] = new SqlParameter("@user_id", SqlDbType.VarChar, 20);
				array[6].Value = paramin[6];
				result = Requests.setDataWithStoredProcedure("AddNewAcco", array);
				if (result == "ok") initialClass.AccountDirectorySaved(origin);
			}
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string add_new_currency(string[] paramin, string pro_name)
		{
			if (paramin != null)
			{
				SqlParameter[] array = new SqlParameter[paramin.Length];
				array[0] = new SqlParameter("@c_id", SqlDbType.BigInt);
				array[0].Value = paramin[0];
				array[1] = new SqlParameter("@c_name", SqlDbType.VarChar, 50);
				array[1].Value = paramin[1];
				array[2] = new SqlParameter("@c_mac", SqlDbType.VarChar, 10);
				array[2].Value = paramin[2];
				array[3] = new SqlParameter("@c_bay", SqlDbType.VarChar, 10);
				array[3].Value = paramin[3];
				array[4] = new SqlParameter("@c_sell", SqlDbType.VarChar, 10);
				array[4].Value = paramin[4];
				array[5] = new SqlParameter("@c_min", SqlDbType.VarChar, 10);
				array[5].Value = paramin[5];
				array[6] = new SqlParameter("@c_max", SqlDbType.VarChar, 10);
				array[6].Value = paramin[6];
				array[7] = new SqlParameter("@c_arabic", SqlDbType.VarChar, 10);
				array[7].Value = paramin[7];
				array[8] = new SqlParameter("@c_english", SqlDbType.VarChar, 10);
				array[8].Value = paramin[8];
				array[9] = new SqlParameter("@user_id", SqlDbType.VarChar, 10);
				array[9].Value = paramin[9];
				array[10] = new SqlParameter("@date_time", SqlDbType.VarChar, 20);
				array[10].Value = paramin[10];
				result = Requests.setDataWithStoredProcedure(pro_name, array);
				if (result == "ok") initialClass.RefreshCurrencies();
			}
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string AddDoucumentsFounds(string[] array, string processType, string docid)
		{
			SqlParameter[] array2 = new SqlParameter[8]
			{
				new SqlParameter("@user_id", SqlDbType.BigInt),
				new SqlParameter("@found_ID", SqlDbType.BigInt),
				new SqlParameter("@document", SqlDbType.VarChar, 50),
				new SqlParameter("@notes", SqlDbType.VarChar),
				new SqlParameter("@enter_time", SqlDbType.VarChar, 20),
				null,
				null,
				null
			};
			array2[4].Value = BusinessDate.SqlTimestamp(DateTime.Now);
			array2[5] = new SqlParameter("@userid", SqlDbType.BigInt);
			array2[5].Value = clsSettings.userID.ToString();
			array2[6] = new SqlParameter("@docID", SqlDbType.BigInt);
			array2[6].Value = docid;
			array2[7] = new SqlParameter("@processType", SqlDbType.VarChar, 50);
			array2[7].Value = processType;
			for (int i = 0; i < 4; i++)
			{
				array2[i].Value = array[i];
			}
			result = Requests.setDataWithStoredProcedure("AddDocumentsFounds", array2);
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string AddEdite_Found(string[] parameters, string pro_name)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.VarChar, 8);
			array[2] = new SqlParameter("@notes", SqlDbType.VarChar);
			array[3] = new SqlParameter("@insert_type", SqlDbType.VarChar, 50);
			array[4] = new SqlParameter("@entertime", SqlDbType.VarChar, 50);
			array[5] = new SqlParameter("@theyear", SqlDbType.VarChar, 20);
			array[6] = new SqlParameter("@amount", SqlDbType.VarChar, 50);
			array[7] = new SqlParameter("@currency_id", SqlDbType.BigInt);
			array[8] = new SqlParameter("@from_acco_id", SqlDbType.BigInt);
			array[9] = new SqlParameter("@from_acco_name", SqlDbType.VarChar, 100);
			array[10] = new SqlParameter("@to_acco_id", SqlDbType.BigInt);
			array[11] = new SqlParameter("@to_acco_name", SqlDbType.VarChar, 100);
			array[12] = new SqlParameter("@entry_id", SqlDbType.BigInt);
			array[13] = new SqlParameter("@monawalat", SqlDbType.VarChar, 2000);
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i].Value = parameters[i];
			}
			result = AccountCeilingPosting.RunProcedure(pro_name, array, Convert.ToInt64(parameters[12]), LegacyCeilingPlans.Voucher(false));
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public long AddEdite_Fundiventory(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.VarChar, 8);
			array[2] = new SqlParameter("@notes", SqlDbType.VarChar);
			array[3] = new SqlParameter("@insert_type", SqlDbType.VarChar, 50);
			array[4] = new SqlParameter("@entertime", SqlDbType.VarChar, 50);
			array[5] = new SqlParameter("@theyear", SqlDbType.VarChar, 20);
			array[6] = new SqlParameter("@amount", SqlDbType.VarChar, 50);
			array[7] = new SqlParameter("@currency_id", SqlDbType.BigInt);
			array[8] = new SqlParameter("@from_acco_id", SqlDbType.BigInt);
			array[9] = new SqlParameter("@from_acco_name", SqlDbType.VarChar, 100);
			array[10] = new SqlParameter("@to_acco_id", SqlDbType.BigInt);
			array[11] = new SqlParameter("@to_acco_name", SqlDbType.VarChar, 100);
			array[12] = new SqlParameter("@entry_id", SqlDbType.BigInt);
			array[13] = new SqlParameter("@invent_Amount", SqlDbType.VarChar, 50);
			array[14] = new SqlParameter("@deff", SqlDbType.VarChar, 50);
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i].Value = parameters[i];
			}
			long entry = Convert.ToInt64(parameters[12]);
			if (entry > 0)
			{
				AccountCeilingPosting.RunProcedure("sp_AddFundInventory", array, entry, LegacyCeilingPlans.Voucher(true));
				return entry;
			}

			// The installed procedure does not return the entry number. Lock the insertion
			// range through the existing posting transaction and require one new voucher.
			const string insert = @"
DECLARE @before bigint;
SELECT @before = ISNULL(MAX(ID),0) FROM dbo.tblFundsInventory WITH (UPDLOCK,HOLDLOCK);
EXEC dbo.sp_AddFundInventory @thedate=@thedate, @notes=@notes, @user_id=@user_id, @entertime=@entertime,
    @theyear=@theyear, @amount=@amount, @currency_id=@currency_id, @to_acco_id=@to_acco_id,
    @to_acco_name=@to_acco_name, @from_acco_id=@from_acco_id, @from_acco_name=@from_acco_name,
    @insert_type=@insert_type, @entry_id=@entry_id, @invent_amount=@invent_Amount, @deff=@deff;
SET @savedEntry = (SELECT EntryID FROM dbo.tblFundsInventory WHERE ID > @before AND UserID = @user_id);
IF ISNULL(@savedEntry,0) <= 0 RAISERROR(N'تعذر تحديد رقم سند الجرد الجديد.',16,1);";
			var saved = new SqlParameter("@savedEntry", SqlDbType.BigInt) { Direction = ParameterDirection.Output };
			AccountCeilingPosting.ExecuteBatch(insert, 0, LegacyCeilingPlans.Voucher(true), array.Concat(new[] { saved }).ToArray());
			return Convert.ToInt64(saved.Value);
		}

		public string AddEdite_MixesT(string[] parameters, string process_type, SqlTransaction transaction = null)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length + 1];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.VarChar, 8);
			array[2] = new SqlParameter("@notes", SqlDbType.VarChar);
			array[3] = new SqlParameter("@Entry_id", SqlDbType.BigInt);
			array[4] = new SqlParameter("@entertime", SqlDbType.VarChar, 50);
			array[5] = new SqlParameter("@theyear", SqlDbType.VarChar, 20);
			array[6] = new SqlParameter("@insert_type", SqlDbType.VarChar, 50);
			array[7] = new SqlParameter("@amount", SqlDbType.Float);
			array[8] = new SqlParameter("@total_amount", SqlDbType.Float);
			array[9] = new SqlParameter("@currency_id", SqlDbType.BigInt);
			array[10] = new SqlParameter("@acco_id", SqlDbType.BigInt);
			array[11] = new SqlParameter("@acco_name", SqlDbType.VarChar, 50);
			array[12] = new SqlParameter("@process_type", SqlDbType.VarChar, 50);
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i].Value = parameters[i];
			}
			array[12].Value = process_type;
			result = transaction != null ? AccountCeilingPosting.CallProcedure(transaction, "sp_AddMixTise", array) :
				AccountCeilingPosting.RunProcedure("sp_AddMixTise", array, Convert.ToInt64(parameters[3]),
				AccountCeilingPosting.DetailPlan(Convert.ToInt64(parameters[10]),"ROUND(CONVERT(float,@amount),3)","ROUND(CONVERT(float,@total_amount),3)"));
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string AddEdite_MixesTies(string[] parameters, string insert_type, string process_type, SqlTransaction transaction = null)
		{
			if (insert_type != "get_maxEntryID")
			{
				SqlParameter[] array = new SqlParameter[parameters.Length + 2];
				array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
				array[1] = new SqlParameter("@thedate", SqlDbType.VarChar, 8);
				array[2] = new SqlParameter("@notes", SqlDbType.VarChar);
				array[3] = new SqlParameter("@Entry_id", SqlDbType.BigInt);
				array[4] = new SqlParameter("@entertime", SqlDbType.VarChar, 50);
				array[5] = new SqlParameter("@theyear", SqlDbType.VarChar, 20);
				array[6] = new SqlParameter("@insert_type", SqlDbType.VarChar, 50);
				array[7] = new SqlParameter("@process_type", SqlDbType.VarChar, 50);
				for (int i = 0; i < parameters.Length; i++)
				{
					array[i].Value = parameters[i];
				}
				array[6].Value = insert_type;
				array[7].Value = process_type;
				result = transaction != null ? AccountCeilingPosting.CallProcedure(transaction, "sp_MixesTies", array) :
					AccountCeilingPosting.RunProcedure("sp_MixesTies", array, Convert.ToInt64(parameters[3]), insert_type == "send" ? AccountCeilingPosting.ExistingDocumentDebits : "");
				result = ((result.ToLower() == "ok") ? "1" : result);
			}
			else
			{
				SqlParameter[] array2 = new SqlParameter[1]
				{
					new SqlParameter("@process_type", SqlDbType.VarChar, 50)
				};
				array2[0].Value = process_type;
				if (transaction == null)
				{
					result = Requests.getDataWithStoredProcedure("sp_getMaxEntryID", array2).Rows[0][0].ToString();
				}
				else
				{
					const string sql = "SELECT MAX(ID) FROM dbo.tblEntries WITH(UPDLOCK,HOLDLOCK) WHERE DocType=@process_type";
					long branchID = clsSettings.BranchID;
					bool useBranch = BranchDatabase.IsInstalled && branchID > 0;
					using var cmd = new SqlCommand(useBranch ? sql + " AND BranchID=@branch" : sql, transaction.Connection, transaction);
					cmd.Parameters.AddRange(array2);
					if (useBranch) cmd.Parameters.Add("@branch", SqlDbType.BigInt).Value = branchID;
					result = Convert.ToInt64(cmd.ExecuteScalar()).ToString();
				}
			}
			return result;
		}

		public string AddEdite_simpleties(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.VarChar, 8);
			array[2] = new SqlParameter("@notes", SqlDbType.VarChar);
			array[3] = new SqlParameter("@insert_type", SqlDbType.VarChar, 50);
			array[4] = new SqlParameter("@entertime", SqlDbType.VarChar, 50);
			array[5] = new SqlParameter("@theyear", SqlDbType.VarChar, 20);
			array[6] = new SqlParameter("@amount", SqlDbType.VarChar, 50);
			array[7] = new SqlParameter("@currency_id", SqlDbType.BigInt);
			array[8] = new SqlParameter("@from_acco_id", SqlDbType.BigInt);
			array[9] = new SqlParameter("@from_acco_name", SqlDbType.VarChar, 100);
			array[10] = new SqlParameter("@to_acco_id", SqlDbType.BigInt);
			array[11] = new SqlParameter("@to_acco_name", SqlDbType.VarChar, 100);
			array[12] = new SqlParameter("@entry_id", SqlDbType.BigInt);
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i].Value = parameters[i];
			}
			result = AccountCeilingPosting.RunProcedure("sp_AddSimpleTise", array, Convert.ToInt64(parameters[12]), LegacyCeilingPlans.Voucher(false));
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string AddSellBuy2(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.VarChar, 8);
			array[2] = new SqlParameter("@notes", SqlDbType.VarChar);
			array[3] = new SqlParameter("@deb", SqlDbType.BigInt);
			array[4] = new SqlParameter("@entertime", SqlDbType.VarChar, 50);
			array[5] = new SqlParameter("@theyear", SqlDbType.VarChar, 20);
			array[6] = new SqlParameter("@amount", SqlDbType.Float);
			array[7] = new SqlParameter("@cu_id1", SqlDbType.BigInt);
			array[8] = new SqlParameter("@cu_id2", SqlDbType.BigInt);
			array[9] = new SqlParameter("@total_amount", SqlDbType.Float);
			array[10] = new SqlParameter("@cash_customer", SqlDbType.VarChar, 50);
			array[11] = new SqlParameter("@price", SqlDbType.VarChar, 50);
			array[12] = new SqlParameter("@prop", SqlDbType.VarChar, 50);
			array[13] = new SqlParameter("@source", SqlDbType.VarChar, 50);
			array[14] = new SqlParameter("@acco_id", SqlDbType.BigInt);
			array[15] = new SqlParameter("@acco_name", SqlDbType.VarChar, 100);
			array[16] = new SqlParameter("@insert_type", SqlDbType.VarChar, 50);
			array[17] = new SqlParameter("@Notes2", SqlDbType.VarChar);
			array[18] = new SqlParameter("@DeffID", SqlDbType.VarChar, 50);
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i].Value = parameters[i];
			}
			string plan = LegacyCeilingPlans.Currency(parameters[16] == "buy", false);
			result = AccountCeilingPosting.RunProcedure("sp_AddSellbuycurrency2", array, 0, plan);
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public bool checkAccountProteced(object item)
		{
			var control = (ComboBox)item;
			if (!SuspendedAccounts.CanUse(control.SelectedValue)) return false;
			try
			{
				if (AccountVisibility.IsVisible(control.SelectedValue, control.Name)) return true;
				msg.errorMsg("ليس لديك صلاحية للتعامل مع هذا الحساب");
			}
			catch (InvalidOperationException error) { msg.errorMsg(error.Message); }
			control.Focus();
			return false;
		}

		public bool checkAccountProtecedReport(object item)
		{
			var control = (ListBox)item;
			if (!SuspendedAccounts.CanUse(control.SelectedValue)) return false;
			try
			{
				if (AccountVisibility.IsVisible(control.SelectedValue, AccountVisibility.Report)) return true;
				msg.errorMsg("ليس لديك صلاحية للتعامل مع هذا الحساب");
			}
			catch (InvalidOperationException error) { msg.errorMsg(error.Message); }
			control.Focus();
			return false;
		}

		public string deleted(string acco_id, string pro_type, Form origin = null)
		{
			if (acco_id == null)
			{
				result = "لم يتم اختيار حساب";
			}
			else
			{
				SqlParameter[] array = new SqlParameter[2]
				{
					new SqlParameter("@acco_id", SqlDbType.BigInt),
					null
				};
				array[0].Value = acco_id;
				array[1] = new SqlParameter("@process_type", SqlDbType.VarChar, 50);
				array[1].Value = pro_type;
				result = Requests.setDataWithStoredProcedure("sp_delete", array);
				if (result == "ok" && pro_type == "account") initialClass.AccountDirectorySaved(origin);
				if (result == "ok" && pro_type == "currency") initialClass.RefreshCurrencies();
			}
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string Edit_account(string[] paramin, Form origin = null)
		{
			if (paramin != null)
			{
				SqlParameter[] array = new SqlParameter[paramin.Length];
				array[0] = new SqlParameter("@father_id", SqlDbType.BigInt);
				array[0].Value = paramin[0];
				array[1] = new SqlParameter("@acco_name", SqlDbType.VarChar, 150);
				array[1].Value = paramin[1];
				array[2] = new SqlParameter("@acco_number", SqlDbType.VarChar, 100);
				array[2].Value = paramin[2];
				array[3] = new SqlParameter("@acco_type", SqlDbType.VarChar, 50);
				array[3].Value = paramin[3];
				array[4] = new SqlParameter("@acco_ref", SqlDbType.VarChar, 50);
				array[4].Value = paramin[4];
				array[5] = new SqlParameter("@enter_time", SqlDbType.VarChar, 50);
				array[5].Value = paramin[5];
				array[6] = new SqlParameter("@user_id", SqlDbType.BigInt);
				array[6].Value = paramin[6];
				array[7] = new SqlParameter("@acco_id", SqlDbType.BigInt);
				array[7].Value = paramin[7];
				result = Requests.setDataWithStoredProcedure("EditAccount", array);
				if (result == "ok") initialClass.AccountDirectorySaved(origin);
			}
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public DataTable get_accounts(string procedure_name)
		{
			new DataTable();
			return Requests.getDataWithStoredProcedure(procedure_name, null);
		}

		public DataTable get_all_buy_sell(string param, string pro_name)
		{
			SqlParameter[] array = new SqlParameter[1]
			{
				new SqlParameter("@date_time", SqlDbType.VarChar, 50)
			};
			array[0].Value = param;
			new DataTable();
			return Requests.getDataWithStoredProcedure(pro_name, array);
		}

		public DataTable get_currences(string procedure_name, string param)
		{
			SqlParameter[] array = new SqlParameter[1]
			{
				new SqlParameter("@select_type", SqlDbType.VarChar, 20)
			};
			array[0].Value = param;
			new DataTable();
			return Requests.getDataWithStoredProcedure(procedure_name, array);
		}

		public DataTable get_MixTies(string dateTime, int statu, string Entry_id, string process_type)
		{
			SqlParameter[] array = new SqlParameter[4]
			{
				new SqlParameter("@date_time", SqlDbType.VarChar, 50),
				null,
				null,
				null
			};
			array[0].Value = dateTime;
			array[1] = new SqlParameter("@statues", SqlDbType.BigInt);
			array[1].Value = statu;
			array[2] = new SqlParameter("@Entry_id", SqlDbType.VarChar, 50);
			array[2].Value = Entry_id;
			array[3] = new SqlParameter("@process_type", SqlDbType.VarChar, 50);
			array[3].Value = process_type;
			new DataTable();
			return Requests.getDataWithStoredProcedure("sp_GetMixesTies", array);
		}

		public DataTable getAccounts() => GetLeafAccounts();



		public DataTable getbackUpPath(string path)
		{
			DataTable dataTable = new DataTable();
			if (path != string.Empty)
			{
				SqlParameter[] array = new SqlParameter[1]
				{
					new SqlParameter("@pathes", SqlDbType.VarChar, 5000)
				};
				array[0].Value = path;
				dataTable = Program.dal.select_dataSpacial("getDataFiles", array);
			}
			return dataTable;
		}

		public static DataTable getDBFiles(string path)
		{
			DataTable dataTable = new DataTable();
			if (path != string.Empty)
			{
				dataTable = Requests.getData("RESTORE FILELISTONLY FROM DISK=N'" + path + "'");
				if (dataTable.Columns.Count <= 0)
				{
					dataTable.Columns.Add("LogicalName");
				}
				if (dataTable.Rows.Count <= 0)
				{
					dataTable.Rows.Add("FOREX_DATA_Data");
					dataTable.Rows.Add("FOREX_DATA_Log");
				}
				else if (dataTable.Rows.Count == 1 && dataTable.Rows[0][0].ToString().EndsWith("_Data"))
				{
					if (dataTable.Rows[0][0].ToString().Length > 5)
					{
						dataTable.Rows.Add(dataTable.Rows[0][0].ToString().Substring(0, dataTable.Rows[0][0].ToString().Length - 5) + "_Log");
					}
					else
					{
						dataTable.Rows.Add("FOREX_DATA_Log");
					}
				}
			}
			return dataTable;
		}

		public DataTable GetLeafAccounts(string where = "", params string[] allowedPermissions)
		{
			return ReferenceData.Accounts("accounttype='فرعي' " + where, allowedPermissions);
		}





		public DataTable search_accounts(string acco_name)
		{
			DataTable dataTable = new DataTable();
			try
			{
				dataTable = Requests.getData("select tblAccounts.id,tblAccounts.accountnumber,accountname,fathernumber,accountreference from tblAccounts where tblAccounts.accountname like '%" + acco_name + "%'" + AccountVisibility.And("id"));
			}
			catch
			{
			}
			return dataTable;
		}

		public DataTable search_accountsss(string acco_name, string param1, string param2)
		{
			DataTable dataTable = new DataTable();
			try
			{
				SqlParameter[] array = new SqlParameter[2]
				{
					new SqlParameter("@gID", SqlDbType.VarChar, 50),
					null
				};
				array[0].Value = param1;
				array[1] = new SqlParameter("@vals", SqlDbType.VarChar, 50);
				array[1].Value = param2;
				dataTable = Requests.getDataWithStoredProcedure(acco_name, array);
			}
			catch
			{
			}
			return dataTable;
		}

		public string update_SellBuycurrency2(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.VarChar, 8);
			array[2] = new SqlParameter("@notes", SqlDbType.VarChar);
			array[3] = new SqlParameter("@deb", SqlDbType.VarChar, 20);
			array[4] = new SqlParameter("@entertime", SqlDbType.VarChar, 50);
			array[5] = new SqlParameter("@theyear", SqlDbType.VarChar, 20);
			array[6] = new SqlParameter("@amount", SqlDbType.VarChar, 50);
			array[7] = new SqlParameter("@cu_id1", SqlDbType.BigInt);
			array[8] = new SqlParameter("@cu_id2", SqlDbType.BigInt);
			array[9] = new SqlParameter("@entry_id", SqlDbType.VarChar, 50);
			array[10] = new SqlParameter("@cash_customer", SqlDbType.VarChar, 50);
			array[11] = new SqlParameter("@price", SqlDbType.VarChar, 50);
			array[12] = new SqlParameter("@prop", SqlDbType.VarChar, 50);
			array[13] = new SqlParameter("@source", SqlDbType.VarChar, 50);
			array[14] = new SqlParameter("@acco_id", SqlDbType.BigInt);
			array[15] = new SqlParameter("@acco_name", SqlDbType.VarChar, 100);
			array[16] = new SqlParameter("@total_amount", SqlDbType.VarChar, 50);
			array[17] = new SqlParameter("@insert_type", SqlDbType.VarChar, 50);
			array[18] = new SqlParameter("@notes2", SqlDbType.VarChar);
			array[19] = new SqlParameter("@DeffID", SqlDbType.VarChar, 50);
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i].Value = parameters[i];
			}
			result = AccountCeilingPosting.RunProcedure("sp_EditSellBuyCurrency2", array, Convert.ToInt64(parameters[9]), LegacyCeilingPlans.Currency(parameters[17]=="buy",true));
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}
	}
}
