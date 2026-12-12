using System;
using System.Data;
using dataAcess;

namespace Station_System.BL
{
	internal class cls_newTables
	{
		private static string resul;

		private static int test;

		private static DataTable dtC = new DataTable();

		private static newDataBase cls_string = new newDataBase();

		private static salsePoints_databaseTables cls_SalsePoints = new salsePoints_databaseTables();

		private static string qui;

		private static string q2;

		public cls_newTables(object da)
		{
		}

		private static string getNewT()
		{
			dtC = new DataTable();
			dtC = Requests.getData("SELECT COL_LENGTH('tblentries', 'notes') AS Result");
			if (dtC.Rows.Count <= 0 || !(dtC.Rows[0][0].ToString().Trim() == "255"))
			{
				return null;
			}
			qui = "ALTER TABLE tblEntries \r\nALTER COLUMN notes VARCHAR(max);\r\nALTER TABLE tbl_PermissionsGroup \r\nALTER COLUMN Notes VARCHAR(500);\r\n\r\nALTER TABLE tblBuyCurrencies \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblEntriesDetails \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblReceiving \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblReceiving \r\nALTER COLUMN Monawalat VARCHAR(1500);\r\n\r\n\r\nALTER TABLE tblSellCurrencies \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblSimpleTies \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblSpending \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblSpending \r\nALTER COLUMN Monawalat VARCHAR(1500);";
			Requests.setDataWithTransaction(qui);
			try
			{
				qui = "";
				string[] array = new string[11]
				{
					"AddDocumentsFounds", "sp_AddReciveFound", "sp_AddFundInventory", "sp_AddMixTise", "sp_AddSellbuycurrency2", "sp_AddSimpleTise", "sp_AddSpeandingFound",
					"sp_EditSellBuyCurrency2", "sp_EditSellBuyCurrency", "sp_MixesTies", "sp_SimpleTi"
				};
				DataTable dataTable = new DataTable();
				for (int i = 0; i < array.Length; i++)
				{
					qui = "";
					dataTable = new DataTable();
					dataTable = Requests.getData("SELECT Object_definition(object_id) as val\r\nFROM   sys.procedures\r\nWHERE  name = '" + array[i] + "'");
					if (dataTable.Rows.Count > 0)
					{
						qui = dataTable.Rows[0][0].ToString();
						qui = qui.ToLower().Replace("@notes2 varchar(500)", "@notes2 varchar(max)").Replace("@notes varchar(200)", "@notes varchar(max)")
							.Replace("@monawalat varchar(200)", "@monawalat varchar(2000)")
							.Replace("create procedure", "alter procedure");
						q2 = Requests.setDataWithTransaction(qui);
					}
				}
			}
			catch (Exception ex)
			{
				return ex.Message + "\n" + ex.StackTrace;
			}
			return null;
		}

		public static string create2()
		{
			try
			{
				test = 0;
				resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_fristSittings905'))  BEGIN      EXECUTE('" + cls_string.tbl_fristSittings905 + "');                   END; ");
				resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'viewTrialBalanc'))  BEGIN      EXECUTE('" + cls_SalsePoints.viewTrialBalanc().Replace("'", "''") + "');                   END; ");
				dtC = new DataTable();
				dtC = Requests.getData("select * from tbl_fristSittings905");
				if (dtC.Rows.Count <= 0)
				{
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_PermissionsGroup'))  BEGIN      EXECUTE('" + cls_SalsePoints.tbl_PermissionsGroup().Replace("'", "''") + "');                     END; ");
					DataTable dataTable = new DataTable();
					dataTable = Requests.getData("select * from tblpermissions");
					if (dataTable.Rows.Count <= 0)
					{
						resul = Requests.setDataWithTransaction(cls_newPerm.getPer());
						dataTable = new DataTable();
						dataTable = Requests.getData("select id from tblpermissions");
						if (dataTable.Rows.Count > 0)
						{
							dtC = new DataTable();
							dtC = Requests.getData("select ID from tbl_PermissionsGroup");
							if (dtC.Rows.Count > 0)
							{
								for (int i = 0; i < dataTable.Rows.Count; i++)
								{
									for (int j = 0; j < dtC.Rows.Count; j++)
									{
										resul = Requests.setDataWithTransaction("insert into tblRols (PermissionID,GroupID,RolStatu) values(" + dataTable.Rows[i][0].ToString() + "," + dtC.Rows[j][0].ToString() + ",1)");
									}
								}
							}
						}
					}
					else
					{
						dataTable = new DataTable();
						dataTable = Requests.getData("select * from tblRols");
						if (dataTable.Rows.Count <= 0)
						{
							dataTable = new DataTable();
							dataTable = Requests.getData("select * from tblpermissions");
							dtC = new DataTable();
							dtC = Requests.getData("select ID from tbl_PermissionsGroup");
							if (dtC.Rows.Count > 0)
							{
								for (int k = 0; k < dataTable.Rows.Count; k++)
								{
									for (int l = 0; l < dtC.Rows.Count; l++)
									{
										resul = Requests.setDataWithTransaction("insert into tblRols (PermissionID,GroupID,RolStatu) values(" + dataTable.Rows[k][0].ToString() + "," + dtC.Rows[l][0].ToString() + ",1)");
									}
								}
							}
						}
					}
					test++;
					dtC = new DataTable();
					dtC = Requests.getData("select * from tblaccounts where id=103");
					if (dtC.Columns.Count > 0 && dtC.Rows[0]["accountName"].ToString().Contains("فوارق"))
					{
						resul = Requests.setDataWithTransaction("update tblaccounts set accountName='خصم مسموح به' where id=103;update tblaccounts set accountName='خصم مكتسب' where id=102;");
					}
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_newsBar'))  BEGIN      EXECUTE('" + cls_string.tbl_newsBar + "');  insert into tbl_newsBar values('يستخدم هذا الشريط لعرض رسائل مدير النظام لجميع الموظفين','" + BusinessDate.SqlText(DateTime.Now) + "') ;                  END; ");
					test++;
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_Accounts_permessions'))  BEGIN      EXECUTE('" + cls_string.tbl_Accounts_permessions() + "');                   END; ");
					test++;
					test++;
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_users_accounts'))  BEGIN      EXECUTE('" + cls_string.tbl_users_accounts + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'viewTrialBalanc'))  BEGIN      EXECUTE('drop view viewTrialBalanc');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewUsers'))  BEGIN      EXECUTE('drop view vewUsers');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewEx_Deff'))  BEGIN      EXECUTE('drop view vewEx_Deff');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewMain'))  BEGIN      EXECUTE('drop view vewMain');                   END;                                                      IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewAccountsBranshes'))  BEGIN      EXECUTE('drop view vewAccountsBranshes');                   END;     \r\n \r\n\r\n\r\n\r\n                         \r\n\r\n                    ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewUsers'))  BEGIN      EXECUTE('" + cls_SalsePoints.vewUsers().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'viewTrialBalanc'))  BEGIN      EXECUTE('" + cls_SalsePoints.viewTrialBalanc().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewAccountsBranshes'))  BEGIN      EXECUTE('" + cls_string.vewAccountsBranshes.Replace("'", "''") + "');                   END; ");
					test++;
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewMain'))  BEGIN      EXECUTE('" + cls_string.vewMain.Replace("'", "''") + "');                   END; ");
					test++;
					test++;
					test++;
					test++;
					test++;
					test++;
					test++;
					test++;
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewEx_Deff'))  BEGIN      EXECUTE('" + cls_string.vewEx_Deff.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'proc_Professor'))  BEGIN      EXECUTE('drop procedure proc_Professor');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_EditSellBuyCurrency2'))  BEGIN      EXECUTE('drop procedure sp_EditSellBuyCurrency2');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_login'))  BEGIN      EXECUTE('drop procedure sp_login');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddReciveFound'))  BEGIN      EXECUTE('drop procedure sp_AddReciveFound');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddSpeandingFound'))  BEGIN      EXECUTE('drop procedure sp_AddSpeandingFound');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'proc_Professor'))  BEGIN      EXECUTE('" + cls_SalsePoints.proc_Professor().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_EditSellBuyCurrency2'))  BEGIN      EXECUTE('" + cls_SalsePoints.sp_EditSellBuyCurrency2().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddSellbuycurrency2'))  BEGIN      EXECUTE('" + cls_SalsePoints.sp_AddSellbuycurrency2().Replace("'", "''") + "');                   END; ");
					test++;
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_login'))  BEGIN      EXECUTE('" + cls_string.sp_login().Replace("'", "''") + "');    END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddReciveFound'))  BEGIN      EXECUTE('" + cls_string.sp_AddReciveFound.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddSpeandingFound'))  BEGIN      EXECUTE('" + cls_string.sp_AddSpeandingFound.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("insert into tbl_fristSittings905 values(" + test + ")");
					DataTable dataTable2 = new DataTable();
					dataTable2 = Requests.getData("select groupID from tbl_PermissionsGroup_users where userID=" + clsSettings.userID);
					if (dataTable2.Rows.Count > 0)
					{
						Program.Perm_groupID = Convert.ToInt32(dataTable2.Rows[0][0].ToString());
					}
				}
				resul = Requests.setDataWithTransaction("delete from tblEntries where (select count(tblEntriesDetails.ParentID) from tblEntriesDetails where tblEntries.id=tblEntriesDetails.parentID)=0");
				return getNewT();
			}
			catch
			{
				return null;
			}
		}

	}
}
