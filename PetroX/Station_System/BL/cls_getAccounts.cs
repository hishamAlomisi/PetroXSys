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
		public string[] AccountsProducts;

		public string AccountsException;

		private List<string> accountList = new List<string>();

		private string accounts;

		private string allAccountslist = "0";

		private DataTable dtContent;

		private DataTable dtException = new DataTable();

		private DataTable dtEx = new DataTable();

		private DataTable dtEx2 = new DataTable();

		private string list_accounts;

		private string accountsL;

		private cls_login bl = new cls_login();

		private bool checkAccount;

		private int xco;

		private string result;

		public cls_getAccounts()
		{
			getAccountsList();
			AccountsProtected();
		}

		public void AccountsProtected()
		{
			try
			{
				dtException = new DataTable();
				dtEx.Columns.Add("pername");
				dtEx.Columns.Add("values");
				dtEx2.Columns.Add("pername");
				dtEx2.Columns.Add("values");
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData("select accountslist,pername from tblProtectedAccountsExceptions,tblAccountsGroups  where  tblAccountsGroups.id=tblProtectedAccountsExceptions.accountsgroupid and tblProtectedAccountsExceptions.authuserid=" + clsSettings.userID);
				if (dataTable.Rows.Count > 0)
				{
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						dtException = Requests.getData("select value from fn_split('" + dataTable.Rows[i][0].ToString() + "',',')");
						if (dtException.Rows.Count > 0)
						{
							for (int j = 0; j < dtException.Rows.Count; j++)
							{
								dtEx.Rows.Add(dataTable.Rows[i][1].ToString(), dtException.Rows[j][0].ToString());
								dtEx2.Rows.Add(dataTable.Rows[i][1].ToString(), dtException.Rows[j][0].ToString());
							}
						}
					}
				}
				AccountsException = "0";
				if (dtEx.Rows.Count > 0)
				{
					for (int k = 0; k < dtEx.Rows.Count; k++)
					{
						if ((dtEx.Rows[k][0].ToString().Equals("ShowAccounts") || dtEx.Rows[k][0].ToString().Equals("AllProcess")) && accountList.Contains(dtEx.Rows[k][1].ToString()))
						{
							accountList.Remove(dtEx.Rows[k][1].ToString());
						}
					}
				}
				for (int l = 0; l < accountList.Count; l++)
				{
					AccountsException = AccountsException + "," + accountList[l];
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public string add_new_account(string[] paramin)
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
				if (result == "ok") initialClass.RefreshAccounts();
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
			array2[4].Value = DateTime.Now.ToString();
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
			array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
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

		public string AddEdite_Fundiventory(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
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
			result = AccountCeilingPosting.RunProcedure("sp_AddFundInventory", array, Convert.ToInt64(parameters[12]), LegacyCeilingPlans.Voucher(true));
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string AddEdite_MixesT(string[] parameters, string process_type, SqlTransaction transaction = null)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length + 1];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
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
				array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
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
                    result = Requests.getDataWithStoredProcedure("sp_getMaxEntryID", array2).Rows[0][0].ToString();
                else
                    using (var cmd = new SqlCommand("SELECT MAX(ID) FROM dbo.tblEntries WITH(UPDLOCK,HOLDLOCK) WHERE DocType=@process_type", transaction.Connection, transaction))
                    {
                        cmd.Parameters.AddRange(array2);
                        result = Convert.ToInt64(cmd.ExecuteScalar()).ToString();
                    }
			}
			return result;
		}

		public string AddEdite_simpleties(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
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

		public string AddEdite_Storageiventory(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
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
			array[15] = new SqlParameter("@productID", SqlDbType.BigInt);
			array[16] = new SqlParameter("@StorageQuintity", SqlDbType.VarChar, 50);
			array[17] = new SqlParameter("@realQuintity", SqlDbType.VarChar, 50);
			array[18] = new SqlParameter("@DeffQuintity", SqlDbType.VarChar, 50);
			array[19] = new SqlParameter("@barcodes", SqlDbType.VarChar, 50);
			array[20] = new SqlParameter("@productTypes", SqlDbType.VarChar, 250);
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i].Value = parameters[i];
			}
			result = AccountCeilingPosting.RunProcedure("sp_Add_EditeStorageiventory", array, Convert.ToInt64(parameters[12]), LegacyCeilingPlans.Voucher(true));
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string AddSellBuy(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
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
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i].Value = parameters[i];
			}
			string plan = LegacyCeilingPlans.CurrencyDocument(parameters[16],false,out long entry,parameters[10]);
			result = AccountCeilingPosting.RunProcedure("sp_AddSellbuycurrency", array,entry,plan);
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
			array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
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
			string plan = LegacyCeilingPlans.CurrencyDocument(parameters[16],true,out long entry,parameters[10]);
            string procedure = parameters[16] == "SellGold2" || parameters[16] == "updateSellGold2" ? "sp_Add_SellDeff" : "sp_AddSellbuycurrency2";
            result = AccountCeilingPosting.RunProcedure(procedure, array,entry,plan);
            if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public bool checkAccountProteced(object item)
		{
			xco = 0;
			ComboBox comboBox = (ComboBox)item;
			checkAccount = false;
			if (!SuspendedAccounts.CanUse(comboBox.SelectedValue)) return false;
			if (!AccountsProducts.Contains(comboBox.SelectedValue.ToString()) || Program.Perm_groupID == 1)
			{
				checkAccount = true;
			}
			else
			{
				if (dtEx.Rows.Count > 0)
				{
					for (int i = 0; i < dtEx.Rows.Count; i++)
					{
						if (dtEx.Rows[i][1].ToString().Equals(comboBox.SelectedValue.ToString()) && (comboBox.Name.Equals(dtEx.Rows[i][0].ToString()) || dtEx.Rows[i][0].ToString().Equals("AllProcess")))
						{
							xco++;
						}
					}
				}
				if (xco <= 0)
				{
					MessageBox.Show("لايمكنك التعامل مع هذا الحساب", "خطأ ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					checkAccount = false;
					comboBox.Focus();
				}
				else
				{
					checkAccount = true;
				}
			}
			return checkAccount;
		}

		public bool checkAccountProtecedReport(object item)
		{
			xco = 0;
			ListBox listBox = (ListBox)item;
			checkAccount = false;
			if (!SuspendedAccounts.CanUse(listBox.SelectedValue)) return false;
			if (!AccountsProducts.Contains(listBox.SelectedValue.ToString()) || Program.groupUser_id == 1)
			{
				checkAccount = true;
			}
			else
			{
				if (dtEx.Rows.Count > 0)
				{
					for (int i = 0; i < dtEx.Rows.Count; i++)
					{
						if (dtEx.Rows[i][1].ToString().Equals(listBox.SelectedValue.ToString()) && (dtEx.Rows[i][0].ToString().Equals("ShowAccounts") || dtEx.Rows[i][0].ToString().Equals("AllProcess")))
						{
							xco++;
						}
					}
				}
				if (xco <= 0)
				{
					MessageBox.Show("ليس لديك صلاحية للتعامل مع هذا الحساب", "خطأ ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					checkAccount = false;
					listBox.Focus();
				}
				else
				{
					checkAccount = true;
				}
			}
			return checkAccount;
		}

		public string deleted(string acco_id, string pro_type)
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
				if (result == "ok" && pro_type == "account") initialClass.RefreshAccounts();
				if (result == "ok" && pro_type == "currency") initialClass.RefreshCurrencies();
			}
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string Edit_account(string[] paramin)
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
				if (result == "ok") initialClass.RefreshAccounts();
			}
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string EditeTransfers(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
			array[2] = new SqlParameter("@insert_type", SqlDbType.VarChar, 50);
			array[3] = new SqlParameter("@process_type", SqlDbType.VarChar, 50);
			array[4] = new SqlParameter("@entertime", SqlDbType.VarChar, 50);
			array[5] = new SqlParameter("@theyear", SqlDbType.BigInt);
			array[6] = new SqlParameter("@Transfer_type", SqlDbType.VarChar, 20);
			array[7] = new SqlParameter("@Transfer_amount", SqlDbType.VarChar, 50);
			array[8] = new SqlParameter("@target", SqlDbType.VarChar, 20);
			array[9] = new SqlParameter("@Transfer_currencyID", SqlDbType.BigInt);
			array[10] = new SqlParameter("@incommingAccoID", SqlDbType.BigInt);
			array[11] = new SqlParameter("@incomming_comm", SqlDbType.VarChar, 20);
			array[12] = new SqlParameter("@incommingComm_currencyID", SqlDbType.BigInt);
			array[13] = new SqlParameter("@incomming_notes", SqlDbType.VarChar, 200);
			array[14] = new SqlParameter("@OutAgen_id", SqlDbType.BigInt);
			array[15] = new SqlParameter("@Outgoing_comm", SqlDbType.VarChar, 20);
			array[16] = new SqlParameter("@OutgoingComm_currencyID", SqlDbType.BigInt);
			array[17] = new SqlParameter("@Outgoing_notes", SqlDbType.VarChar, 200);
			array[18] = new SqlParameter("@Source", SqlDbType.VarChar, 20);
			array[19] = new SqlParameter("@enterWayID", SqlDbType.BigInt);
			array[20] = new SqlParameter("@ReceiveName", SqlDbType.VarChar, 200);
			array[21] = new SqlParameter("@reciveTell", SqlDbType.VarChar, 20);
			array[22] = new SqlParameter("@SenderName", SqlDbType.VarChar, 200);
			array[23] = new SqlParameter("@senderTell", SqlDbType.VarChar, 20);
			array[24] = new SqlParameter("@incomming_id", SqlDbType.BigInt);
			array[25] = new SqlParameter("@outgoing_id", SqlDbType.BigInt);
			array[26] = new SqlParameter("@doc_id", SqlDbType.BigInt);
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i].Value = parameters[i];
			}
			result = AccountCeilingPosting.RunProcedure("sp_EditeTransfers", array, 0, LegacyCeilingPlans.Transfer(true));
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

		public DataTable getAccounts()
		{
			new DataTable();
			return ReferenceData.Accounts("accounttype<>'رئيسي' and id not in(" + accounts + ")");
		}

		public void getAccountsList()
		{
			DataTable dataTable = new DataTable();
			dataTable = ReferenceData.Read(ReferenceKind.Permissions, "select accountslist from tblAccountsGroups where id=5");
			DataTable dataTable2 = new DataTable();
			dataTable2 = ReferenceData.Read(ReferenceKind.Permissions, "select accountslist from tblAccountsGroups");
			allAccountslist = "0";
			if (dataTable.Rows.Count <= 0)
			{
				accounts = "0";
			}
			else if (!(dataTable.Rows[0]["accountslist"].ToString() != "") || !(dataTable.Rows[0]["accountslist"].ToString() != " "))
			{
				accounts = "0";
			}
			else
			{
				accounts = dataTable.Rows[0][0].ToString();
			}
			if (dataTable2.Rows.Count <= 0)
			{
				allAccountslist = "0";
			}
			else
			{
				for (int i = 0; i < dataTable2.Rows.Count; i++)
				{
					if (!dataTable2.Columns.Contains("error") && !dataTable2.Rows[i][0].ToString().Equals("0") && dataTable2.Rows[i][0].ToString() != "" && dataTable2.Rows[i][0].ToString() != " ")
					{
						allAccountslist = allAccountslist + "," + dataTable2.Rows[i][0].ToString();
					}
				}
			}
			if (allAccountslist.Equals("0"))
			{
				AccountsProducts = new string[1] { "0" };
				return;
			}
			dtContent = new DataTable();
			dtContent = ReferenceData.Read(ReferenceKind.Permissions, "select value from fn_split('" + allAccountslist + "',',')");
			if (dtContent.Rows.Count <= 0)
			{
				return;
			}
			for (int j = 0; j < dtContent.Rows.Count; j++)
			{
				if (!dtContent.Rows[j][0].ToString().Equals("0"))
				{
					accountList.Add(dtContent.Rows[j][0].ToString());
				}
			}
			if (accountList.Count <= 0)
			{
				AccountsProducts = new string[1] { "0" };
				return;
			}
			AccountsProducts = new string[accountList.Count];
			for (int k = 0; k < accountList.Count; k++)
			{
				AccountsProducts[k] = accountList[k].ToString();
			}
		}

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

		public DataTable getBranch_Accounts(string where)
		{
			accountsL = "";
			list_accounts = "";
			if (!clsSettings.userGroupName.Contains("مدراء النظام"))
			{
				accountsL = bl.getsList_OFAcc(Program.groupUser_id.ToString());
				if (accountsL != "" && accountsL != "0")
				{
					list_accounts = " and id in(" + accountsL + ")";
				}
			}
			new DataTable();
			return ReferenceData.Accounts("accounttype<>'رئيسي' " + where + " " + list_accounts);
		}

		public DataTable GetMyBranchAccounts(string where, string BranchID)
		{
			accountsL = "";
			list_accounts = "";
			if (BranchID != "" && BranchID != "0")
			{
				accountsL = bl.getsList_OFAcc(BranchID);
				if (accountsL != "" && accountsL != "0")
				{
					list_accounts = " and id in(" + accountsL + ")";
				}
			}
			new DataTable();
			return ReferenceData.Accounts("accounttype<>'رئيسي' " + where + " " + list_accounts);
		}

		public DataTable getselect_Accounts(string where, string lst)
		{
			if (lst == "")
			{
				list_accounts = "";
			}
			else
			{
				list_accounts = " and id in(" + lst + ") ";
			}
			new DataTable();
			return ReferenceData.Accounts("accounttype<>'رئيسي' " + where + " " + list_accounts);
		}

		public DataTable getselect_Accounts2(string where, string lst)
		{
			if (lst == "")
			{
				list_accounts = "";
			}
			else
			{
				list_accounts = " and id in(" + lst + ") ";
			}
			new DataTable();
			return Requests.getData("select convert(varchar,id) as id,accountName from tblAccounts where accounttype<>'رئيسي' " + where + " " + list_accounts + " ");
		}

		public DataTable search_accounts(string acco_name)
		{
			DataTable dataTable = new DataTable();
			try
			{
				dataTable = Requests.getData("select tblAccounts.id,tblAccounts.accountnumber,accountname,fathernumber,accountreference from tblAccounts where tblAccounts.accountname like '%" + acco_name + "%' and id not in(" + accounts + ")");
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

		public DataTable ShowTransfers(string insert_type, string date_time, string show_type, string value, string hidestate)
		{
			SqlParameter[] array = new SqlParameter[5]
			{
				new SqlParameter("@insert_type", SqlDbType.VarChar, 20),
				null,
				null,
				null,
				null
			};
			array[0].Value = insert_type;
			array[1] = new SqlParameter("@date_time", SqlDbType.VarChar, 20);
			array[1].Value = date_time;
			array[2] = new SqlParameter("@show_type", SqlDbType.VarChar, 20);
			array[2].Value = show_type;
			array[3] = new SqlParameter("@value", SqlDbType.VarChar, 50);
			array[3].Value = value;
			array[4] = new SqlParameter("@hideAgree", SqlDbType.VarChar, 20);
			array[4].Value = hidestate;
			new DataTable();
			return Requests.getDataWithStoredProcedure("sp_ShowTransfers", array);
		}

		public string Transfers(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
			array[2] = new SqlParameter("@insert_type", SqlDbType.VarChar, 50);
			array[3] = new SqlParameter("@process_type", SqlDbType.VarChar, 50);
			array[4] = new SqlParameter("@entertime", SqlDbType.VarChar, 50);
			array[5] = new SqlParameter("@theyear", SqlDbType.BigInt);
			array[6] = new SqlParameter("@Transfer_type", SqlDbType.VarChar, 20);
			array[7] = new SqlParameter("@Transfer_amount", SqlDbType.Float);
			array[8] = new SqlParameter("@target", SqlDbType.VarChar, 20);
			array[9] = new SqlParameter("@Transfer_currencyID", SqlDbType.BigInt);
			array[10] = new SqlParameter("@incommingAccoID", SqlDbType.BigInt);
			array[11] = new SqlParameter("@incomming_comm", SqlDbType.Float);
			array[12] = new SqlParameter("@incommingComm_currencyID", SqlDbType.BigInt);
			array[13] = new SqlParameter("@incomming_notes", SqlDbType.VarChar, 200);
			array[14] = new SqlParameter("@OutAgen_id", SqlDbType.BigInt);
			array[15] = new SqlParameter("@Outgoing_comm", SqlDbType.Float);
			array[16] = new SqlParameter("@OutgoingComm_currencyID", SqlDbType.BigInt);
			array[17] = new SqlParameter("@Outgoing_notes", SqlDbType.VarChar, 200);
			array[18] = new SqlParameter("@Source", SqlDbType.VarChar, 20);
			array[19] = new SqlParameter("@enterWayID", SqlDbType.BigInt);
			array[20] = new SqlParameter("@ReceiveName", SqlDbType.VarChar, 200);
			array[21] = new SqlParameter("@reciveTell", SqlDbType.VarChar, 20);
			array[22] = new SqlParameter("@SenderName", SqlDbType.VarChar, 200);
			array[23] = new SqlParameter("@senderTell", SqlDbType.VarChar, 20);
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i].Value = parameters[i];
			}
			result = AccountCeilingPosting.RunProcedure("sp_AddTransfers", array, 0, LegacyCeilingPlans.Transfer(false));
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string update_SellBuycurrency(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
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
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i].Value = parameters[i];
			}
			result = AccountCeilingPosting.RunProcedure("sp_EditSellBuyCurrency", array, Convert.ToInt64(parameters[9]), LegacyCeilingPlans.Currency(parameters[17]=="buy",true,false));
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}

		public string update_SellBuycurrency2(string[] parameters)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			array[0] = new SqlParameter("@user_id", SqlDbType.BigInt);
			array[1] = new SqlParameter("@thedate", SqlDbType.DateTime);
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
