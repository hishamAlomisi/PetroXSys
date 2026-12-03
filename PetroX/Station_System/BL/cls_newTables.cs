using System;
using System.Data;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.BL
{
	internal class cls_newTables
	{
		private static string resul;

		private static int test;

		private static DataTable dtC = new DataTable();

		private static newDataBase cls_string = new newDataBase();

		private static string quiery;

		private static salsePoints_databaseTables cls_SalsePoints = new salsePoints_databaseTables();

		private static string qui;

		private static string q2;

		public cls_newTables(object da)
		{
		}

		private string insertAllMenuButtons()
		{
			return "insert into tblMainButtons values('المخازن والأصناف','ادارةالنظامToolStripMenuItem','ادارة مجموعات الاصناف','ادارةمجموعاتالاصنافToolStripMenuItem','frm_ProductsGroup','frm_ProductsGroup');\r\ninsert into tblMainButtons values('المخازن والأصناف','ادارةالنظامToolStripMenuItem','ادارة الاصناف والمنتجات','ادارةالأصنافوالمنتجاتToolStripMenuItem','frm_productsManager','frm_productsManager');\r\ninsert into tblMainButtons values('المخازن والأصناف','ادارةالنظامToolStripMenuItem','اسعار الأصناف','تقريراسعارالأصنافToolStripMenuItem1','frm_productsPrices','frm_productsPrices');\r\ninsert into tblMainButtons values('المخازن والأصناف','ادارةالنظامToolStripMenuItem','تقرير الأصناف','تقريرالأضنافToolStripMenuItem','frm_productsRpt','frm_productsRpt');\r\ninsert into tblMainButtons values('المخازن والأصناف','ادارةالنظامToolStripMenuItem','تقرير المخازن','تقريرالمخازنToolStripMenuItem','frm_storageReport','frm_storageReport');\r\ninsert into tblMainButtons values('إدارة الحسابات','ts5','دليل الحسابات','دليلالحساباتToolStripMenuItem','frm_accounts','frm_accounts');\r\ninsert into tblMainButtons values('إدارة الحسابات','ts5','معلومات الحسابات','toolStripMenuItem15','frm_PersonalInfo','frm_PersonalInfo');\r\ninsert into tblMainButtons values('إدارة الحسابات','ts5','مطابقة الارصدة','toolStripMenuItem16','frm_AccountsMatching','frm_AccountsMatching');\r\ninsert into tblMainButtons values('إدارة الحسابات','ts5','تسقيف الحسابات','toolStripMenuItem17','frm_AccountsCeiling','frm_AccountsCeiling');\r\ninsert into tblMainButtons values('إدارة الحسابات','ts5','استثاء الحسابات المحمية بمجموعات','toolStripMenuItem5','frm_ProtectedAccountException','frm_ProtectedAccountException');\r\ninsert into tblMainButtons values('إدارة الحسابات','ts5','مجموعات الحسابات','مجموعاتالحساباتToolStripMenuItem','frm_AccountsGroups','frm_AccountsGroups');\r\ninsert into tblMainButtons values('إدارة الحسابات','ts5','دليل الصناديق','دليلالصناديقToolStripMenuItem','frm_DocumentFound','frm_DocumentFound');\r\ninsert into tblMainButtons values('إدارة الحسابات','ts5','جرد الصناديق','جردالصناديقToolStripMenuItem','frm_Document_inventory','frm_Document_inventory');\r\ninsert into tblMainButtons values('الفواتيــــر','toolStripMenuItem6','فاتورة المبيعات','فاتورةالمبيعاتToolStripMenuItem','frm_showBillsDetails','frm_testSalseUserControl');\r\ninsert into tblMainButtons values('الفواتيــــر','toolStripMenuItem6','فاتورة مردودات المبيعات','فاتورةمردوداتالمبيعاتToolStripMenuItem1','frm_showSalseMardodatBill','frm_SalseMardodatUserControl');\r\ninsert into tblMainButtons values('الفواتيــــر','toolStripMenuItem6','فاتورة المشتريات','فاتورةالمشترياتToolStripMenuItem','frm_showBuiesBillDetails','frm_BuiesUserControl');\r\ninsert into tblMainButtons values('الفواتيــــر','toolStripMenuItem6','فاتورة مردودات المشتريات','فاتورةمردوداتالمشترياتToolStripMenuItem','frm_showBuiesMardodatBill','frm_BuiesMardodatUserControl');\r\ninsert into tblMainButtons values('الفواتيــــر','toolStripMenuItem6','فاتورة رصيد افتتاحي منتجات','فاتورةرصيدافتتاحيمنتجاتToolStripMenuItem','frm_showFirstAmountBillsDetails','frm_FristAmountProducts');\r\ninsert into tblMainButtons values('الفواتيــــر','toolStripMenuItem6','تقرير الفواتير بجميع انواعها','تقريرالفواتيرToolStripMenuItem','frm_BillsRpt','frm_BillsRpt');\r\ninsert into tblMainButtons values('بيع وشراء العملات','ts3','دليل العملات','دليلالعملاتToolStripMenuItem','frm_currencies','frm_currencies');\r\ninsert into tblMainButtons values('بيع وشراء العملات','ts3','شراء العملات','شراءالعملاتToolStripMenuItem','frm_buy_currencies','frm_buy_currencies');\r\n\r\ninsert into tblMainButtons values('بيع وشراء العملات','ts3','بيع العملات','بيعالعملاتToolStripMenuItem','frm_sell_currencies','frm_sell_currencies');\r\n\r\ninsert into tblMainButtons values('بيع وشراء العملات','ts3','تقارير البيع والشراء','تقاريرالبيعوالشراءToolStripMenuItem','frm_SellsAndBuyReports','frm_SellsAndBuyReports');\r\ninsert into tblMainButtons values('الســـندات','ts2','سند قبض عملاء','سندقبضعملاءToolStripMenuItem','frm_RecivingFound','frm_RecivingFound');\r\ninsert into tblMainButtons values('الســـندات','ts2','سند صرف عملاء','سندصرفعملاءToolStripMenuItem','frm_SpeandingFound','frm_SpeandingFound');\r\ninsert into tblMainButtons values('الســـندات','ts2','القيود البسيطة','القيودالبسيطةToolStripMenuItem','frm_SimpleTies','frm_SimpleTies');\r\ninsert into tblMainButtons values('الســـندات','ts2','القيود المزدوجة','القيودالمزدوجةToolStripMenuItem','frm_MixesTies','frm_MixesTies');\r\ninsert into tblMainButtons values('الســـندات','ts2','رصيد افتتاحي','رصيدافتتاحيToolStripMenuItem','frm_StartsAmount','frm_StartsAmount');\r\ninsert into tblMainButtons values('تقارير دورية','ts6','تقرير كشف حساب','كشفحسابToolStripMenuItem','frm_AccountingReport','frm_AccountingReport');\r\ninsert into tblMainButtons values('تقارير دورية','ts6','العمليات اليومية','اليــــــوميةToolStripMenuItem','frm_Daily','frm_Daily');\r\ninsert into tblMainButtons values('تقارير دورية','ts6','نقدية الصناديق','نقديةالصندوقToolStripMenuItem','frm_FoundAmounts','frm_FoundAmounts');\r\ninsert into tblMainButtons values('تقارير دورية','ts6','تقرير دفتر الاستاذ العام','تقريردفترالاستاذالعامToolStripMenuItem','frm_ProfessorNoteBook','frm_ProfessorNoteBook');\r\ninsert into tblMainButtons values('تقارير دورية','ts6','تقرير الأرصدة الشهرية للحسابات','تقريرالأرصدةالشهريةللحساباتToolStripMenuItem','frm_MonthAmounts','frm_MonthAmounts');\r\ninsert into tblMainButtons values('تقارير دورية','ts6','محفوظات العمليات','toolStripMenuItem2','frm_History','frm_History');\r\ninsert into tblMainButtons values('تقارير دورية','ts6','تقرير كشف حساب تجميع حسب الفروع','تقريركشفحسابتجميعحسبالفروعToolStripMenuItem','frm_BranchesAccountingReport','frm_BranchesAccountingReport');\r\ninsert into tblMainButtons values('تقارير دورية','ts6','تقرير حسابات الفوارق','تقريرفوارقصرفالعملاتToolStripMenuItem','frm_CurrenciesExchDeffReport','frm_CurrenciesExchDeffReport');\r\ninsert into tblMainButtons values('تقارير دورية','ts6','تقرير عمليات البيع والشراء اليومي','تقريرعملياتالبيعوالشراءاليوميToolStripMenuItem','frm_BillsDetailsRpt','frm_BillsDetailsRpt');\r\ninsert into tblMainButtons values('التقاير المالية','ts7','ميزان المراجعة','ميزانالمراجعةToolStripMenuItem','frm_TrialBalance','frm_TrialBalance');\r\ninsert into tblMainButtons values('التقاير المالية','ts7','حساب الأرباح والخسائر','قيودالاقفالToolStripMenuItem','frm_arbahLock','frm_arbahLock');\r\ninsert into tblMainButtons values('التقاير المالية','ts7','قائمة المركز المالي','قائمةالمركزالماليToolStripMenuItem','frm_MoniesCenterMenu','frm_MoniesCenterMenu');\r\ninsert into tblMainButtons values('التقاير المالية','ts7','فوارق صرف العملات','فوارقصرفالعملاتToolStripMenuItem','frm_ExchangeDefrent','frm_ExchangeDefrent');\r\ninsert into tblMainButtons values('التقاير المالية','ts7','قيود الإقفال','قيودالإقفالToolStripMenuItem','frm_ConstLocks','frm_ConstLocks');\r\ninsert into tblMainButtons values('التقاير المالية','ts7','مخطط الاحصائيات لحركة الحسابات','مخططالاحصائياتلحركةالحساباتToolStripMenuItem','Form1','Form1');\r\ninsert into tblMainButtons values('الحماية والأمان','ts8','ادارة المستخدمين','دليلالمستخدمينToolStripMenuItem','frm_Users','frm_Users');\r\ninsert into tblMainButtons values('الحماية والأمان','ts8','ادارة مجموعات المستخدمين','دليلمجموعاتالمستخدمينToolStripMenuItem','frm_UsersGroups','frm_UsersGroups');\r\ninsert into tblMainButtons values('الحماية والأمان','ts8','ادارة الصلاحيات','الصلاحياتToolStripMenuItem','frm_permissions','frm_permissions');\r\ninsert into tblMainButtons values('أخرى','toolStripMenuItem4','دليل الموظفين','toolStripMenuItem20','frm_Emploies','frm_Emploies');\r\ninsert into tblMainButtons values('أخرى','toolStripMenuItem4','معلومات شخصية','معلوماتشخصيةToolStripMenuItem','frm_PersonalInfo','frm_PersonalInfo');\r\ninsert into tblMainButtons values('أخرى','toolStripMenuItem4','قفل العمليات','قفلالعملياتToolStripMenuItem','frm_LockProsesses','frm_LockProsesses');\r\ninsert into tblMainButtons values('تهيئة النظام','ts9','الاعدادات','الاعداداتToolStripMenuItem','frmDakhl','frm_BranshesAccounts');\r\ninsert into tblMainButtons values('تهيئة النظام','ts9','اعدادات الفروع','اعداداتالفروعToolStripMenuItem','frm_BranshesAccounts','frm_BranshesAccounts');\r\ninsert into tblMainButtons values('تهيئة النظام','ts9','SQL QUERY','sQLQUERYToolStripMenuItem','frm_Sql','frm_Sql');\r\n\r\ninsert into tblMainButtons values('اعدادات النظام','ts_settings','الاتصال بقاعدة بيانات','MenuConnectionDB','Home','Home');\r\ninsert into tblMainButtons values('اعدادات النظام','ts_settings','انشاء قاعدة بيانات','MenucreateDB','Home','Home');\r\ninsert into tblMainButtons values('اعدادات النظام','ts_settings','انشاء نسخة احتياطية','MenucreateBackup','Home','Home');\r\ninsert into tblMainButtons values('اعدادات النظام','ts_settings','استعادة نسخة احتياطية','MenuRestorBackup','Home','Home');\r\ninsert into tblMainButtons values('اعدادات النظام','ts_settings','عرض اسم قاعدة البيانات','MenushowDB','Home','Home');\r\ninsert into tblMainButtons values('اعدادات النظام','ts_settings','خـــــــروج','MenuClose','Home','Home');\r\n";
		}

		private static void getNewT()
		{
			dtC = new DataTable();
			dtC = Requests.getData("SELECT COL_LENGTH('tblentries', 'notes') AS Result");
			if (dtC.Rows.Count <= 0 || !(dtC.Rows[0][0].ToString().Trim() == "255"))
			{
				return;
			}
			qui = "ALTER TABLE tblEntries \r\nALTER COLUMN notes VARCHAR(max);\r\nALTER TABLE tbl_PermissionsGroup \r\nALTER COLUMN Notes VARCHAR(500);\r\n\r\nALTER TABLE tbl_SalseBills \r\nALTER COLUMN notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblBuyCurrencies \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblEntriesDetails \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblReceiving \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblReceiving \r\nALTER COLUMN Monawalat VARCHAR(1500);\r\n\r\n\r\nALTER TABLE tblSellCurrencies \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblSimpleTies \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblSpending \r\nALTER COLUMN Notes VARCHAR(max);\r\n\r\n\r\nALTER TABLE tblSpending \r\nALTER COLUMN Monawalat VARCHAR(1500);";
			Requests.setDataWithTransaction(qui);
			try
			{
				qui = "";
				string[] array = new string[14]
				{
					"AddDocumentsFounds", "sp_AddReciveFound", "sp_Add_EditeStorageiventory", "sp_Add_SellDeff", "sp_AddFundInventory", "sp_AddMixTise", "sp_AddSellbuycurrency", "sp_AddSellbuycurrency2", "sp_AddSimpleTise", "sp_AddSpeandingFound",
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
				MessageBox.Show(ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void create2()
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
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_SalseBills'))  BEGIN      EXECUTE('" + cls_SalsePoints.tbl_SalseBills() + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_ProductGroups'))  BEGIN      EXECUTE('" + cls_SalsePoints.tbl_ProductGroups() + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_ProductsAll'))  BEGIN      EXECUTE('" + cls_SalsePoints.tbl_ProductsAll() + "'); END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_firstTest'))  BEGIN      EXECUTE('" + cls_SalsePoints.tbl_firstTest() + "'); END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_Units'))  BEGIN      EXECUTE('" + cls_SalsePoints.tbl_Units() + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_UnitsProducts'))  BEGIN      EXECUTE('" + cls_SalsePoints.tbl_UnitsProducts() + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_productStorage'))  BEGIN      EXECUTE('" + cls_SalsePoints.tbl_productStorage() + "');                     END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_Mardodat'))  BEGIN      EXECUTE('" + cls_SalsePoints.tbl_Mardodat() + "');                     END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_PermissionsGroup'))  BEGIN      EXECUTE('" + cls_SalsePoints.tbl_PermissionsGroup().Replace("'", "''") + "');                     END; ");
					dtC = new DataTable();
					dtC = Requests.getData("select * from tbl_ProductsAll");
					if (dtC.Columns.Count < 12)
					{
						resul = Requests.setDataWithTransaction(cls_SalsePoints.alterProductAll());
						resul = Requests.setDataWithTransaction("update tbl_ProductsAll set productVisable='true',productColor='',productType='',ProductName_English='';");
					}
					string text = cls_string.sp_Add_SellDeff.Replace("'", "''");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_Add_SellDeff'))  BEGIN      EXECUTE('" + text + "');                   END; ");
					test++;
					dtC = new DataTable();
					dtC = Requests.getData("select * from tbl_ProductGroups");
					if (dtC.Rows.Count <= 0)
					{
						resul = Requests.setDataWithTransaction("insert into tbl_ProductGroups values(  'المجموعة الرئيسية','','','',0)");
					}
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_AllStorages'))                    BEGIN                EXECUTE('" + cls_string.tbl_AllStorages + "');                   END; ");
					test++;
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
										resul = Requests.setDataWithTransaction("insert into tblRols values(" + dataTable.Rows[i][0].ToString() + "," + dtC.Rows[j][0].ToString() + ",1)");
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
										resul = Requests.setDataWithTransaction("insert into tblRols values(" + dataTable.Rows[k][0].ToString() + "," + dtC.Rows[l][0].ToString() + ",1)");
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
					dtC = new DataTable();
					dtC = Requests.getData("select * from tbl_GoldsStorage");
					if (dtC.Columns.Count < 13)
					{
						resul = Requests.setDataWithTransaction("alter TABLE tbl_GoldsStorage add  [StorageID] [bigint] NULL ;");
						test++;
					}
					dtC = new DataTable();
					dtC = Requests.getData("select * from tbl_GoldsStorage");
					if (dtC.Columns.Count < 14)
					{
						resul = Requests.setDataWithTransaction("alter TABLE tbl_GoldsStorage add  [WaznF] [float] NULL ;");
						test++;
					}
					dtC = new DataTable();
					dtC = Requests.getData("select * from tbl_importGolds");
					if (dtC.Columns.Count < 13)
					{
						resul = Requests.setDataWithTransaction("alter TABLE tbl_importGolds add  [WaznF] [float] NULL ;");
						test++;
					}
					dtC = new DataTable();
					dtC = Requests.getData("select * from tbl_Salse");
					if (dtC.Columns.Count < 13)
					{
						resul = Requests.setDataWithTransaction("alter TABLE tbl_Salse add  [WaznF] [float] NULL ;");
						test++;
					}
					dtC = new DataTable();
					dtC = Requests.getData("select * from tbl_firstAmountGold");
					if (dtC.Columns.Count < 10)
					{
						resul = Requests.setDataWithTransaction("alter TABLE tbl_firstAmountGold add  [WaznF] [float] NULL ;");
					}
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_newsBar'))  BEGIN      EXECUTE('" + cls_string.tbl_newsBar + "');  insert into tbl_newsBar values('هذا الشريط يستخدم لعرض السعر اليومي للذهب والمجموهرات . . . وكذلك يستخدم لعرض رسالة توضيحية لجميع الموظفين من قبل مدير النظام . . . مع تحيات خبراء سوفت لتكنولوجيا المعلومات والانظمة الخاصة','" + DateTime.Now.Date.ToString("M/d/yyyy") + "') ;                  END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_GoldsStorageIN'))  BEGIN      EXECUTE('" + cls_string.tbl_GoldsStorageIN + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_Accounts_permessions'))  BEGIN      EXECUTE('" + cls_string.tbl_Accounts_permessions() + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_BuysGolds'))  BEGIN      EXECUTE('" + cls_string.tbl_BuysGolds + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_ExportIntoBrock'))  BEGIN      EXECUTE('" + cls_string.tbl_ExportIntoBrock + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_SalseMardodat'))  BEGIN      EXECUTE('" + cls_string.tbl_SalseMardodat + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_users_accounts'))  BEGIN      EXECUTE('" + cls_string.tbl_users_accounts + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tblStorageInventory'))  BEGIN      EXECUTE('" + cls_string.tblStorageInventory + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_Descounts'))  BEGIN      EXECUTE('" + cls_string.tbl_Descounts + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'tbl_SalseBrockens'))  BEGIN      EXECUTE('" + cls_string.tbl_SalseBrockens + "');                   END; ");
					dtC = new DataTable();
					dtC = Requests.getData("select * from tbl_BuysGolds");
					if (dtC.Columns.Count < 14)
					{
						resul = Requests.setDataWithTransaction("alter TABLE tbl_BuysGolds add  [ajoor] [float] NULL ;");
						test++;
					}
					resul = Requests.setDataWithTransaction(cls_SalsePoints.updateProducts_OnUpGrade());
					test++;
					dtC = new DataTable();
					dtC = Requests.getData("select * from tblStorageInventory");
					if (dtC.Columns.Count < 20)
					{
						resul = Requests.setDataWithTransaction("alter TABLE tblStorageInventory add  [productTypes] [varchar] (250) COLLATE Arabic_CI_AS  NULL  ;");
						test++;
					}
					dtC = new DataTable();
					dtC = Requests.getData("select * from tbl_SalseMardodat");
					if (dtC.Columns.Count < 14)
					{
						resul = Requests.setDataWithTransaction("alter TABLE tbl_SalseMardodat add  [SalseID] [bigint] NULL  ;");
						test++;
					}
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewSalseBrocken'))  BEGIN      EXECUTE('drop view vewSalseBrocken');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'viewTrialBalanc'))  BEGIN      EXECUTE('drop view viewTrialBalanc');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewUsers'))  BEGIN      EXECUTE('drop view vewUsers');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'view_storageQuintity'))  BEGIN      EXECUTE('drop view view_storageQuintity');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'view_salseBills'))  BEGIN      EXECUTE('drop view view_salseBills');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'view_getAllSalse'))  BEGIN      EXECUTE('drop view view_getAllSalse');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewEx_Deff'))  BEGIN      EXECUTE('drop view vewEx_Deff');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewMain'))  BEGIN      EXECUTE('drop view vewMain');                   END;  IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewImportFromBrock'))  BEGIN      EXECUTE('drop view vewImportFromBrock');                   END;  IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewbrockens_FromMored'))  BEGIN      EXECUTE('drop view vewbrockens_FromMored');                   END;  IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewStorageinventory'))  BEGIN      EXECUTE('drop view vewStorageinventory');                   END;  IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewBuysGolds'))  BEGIN      EXECUTE('drop view vewBuysGolds');                   END;  IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewBuysGoldsAjel'))  BEGIN      EXECUTE('drop view vewBuysGoldsAjel');                   END;    IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewFirstAmountGolds'))  BEGIN      EXECUTE('drop view vewFirstAmountGolds');                   END;    IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewExportIntoBrocken'))  BEGIN      EXECUTE('drop view vewExportIntoBrocken');                   END;      IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'viewMardodat'))  BEGIN      EXECUTE('drop view viewMardodat');                   END;      IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewImportAjel'))  BEGIN      EXECUTE('drop view vewImportAjel');                   END;      IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewImportGolds'))  BEGIN      EXECUTE('drop view vewImportGolds');                   END;    IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewSalse'))  BEGIN      EXECUTE('drop view vewSalse');                   END;    IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewSalseAjel'))  BEGIN      EXECUTE('drop view vewSalseAjel');                   END;    IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewExportBrocken'))  BEGIN      EXECUTE('drop view vewExportBrocken');                   END;    IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewBrockens'))  BEGIN      EXECUTE('drop view vewBrockens');                   END;  IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewAccountsBranshes'))  BEGIN      EXECUTE('drop view vewAccountsBranshes');                   END;  IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'view_allProducts'))  BEGIN      EXECUTE('drop view view_allProducts');                   END;  IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vew_StorageRpt'))  BEGIN      EXECUTE('drop view vew_StorageRpt');                   END; \r\nIF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'view_BillsDetails'))  \r\nBEGIN\r\nEXECUTE('drop view view_BillsDetails');   \r\nEND; \r\nIF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vew_justMardodat'))\r\nBEGIN \r\nEXECUTE('drop view vew_justMardodat'); \r\nEND;\r\n\r\n\r\n                         IF(EXISTS(SELECT 1 FROM sysobjects WHERE name = 'vew_getProductsGroup'))  BEGIN      EXECUTE('drop view vew_getProductsGroup'); END;\r\nIF(EXISTS(SELECT 1 FROM sysobjects WHERE name = 'view_getAllStoragesDetails'))  BEGIN      EXECUTE('drop view view_getAllStoragesDetails'); END;\r\n                    ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vew_getProductsGroup'))  BEGIN   EXECUTE('" + cls_SalsePoints.vew_getProductsGroup().Replace("'", "''") + "');  END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewSalseBrocken'))  BEGIN      EXECUTE('" + cls_string.vewSalseBrocken.Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'view_storageQuintity'))  BEGIN      EXECUTE('" + cls_SalsePoints.view_storageQuintity().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewUsers'))  BEGIN      EXECUTE('" + cls_SalsePoints.vewUsers().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'viewTrialBalanc'))  BEGIN      EXECUTE('" + cls_SalsePoints.viewTrialBalanc().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'view_getAllSalse'))  BEGIN      EXECUTE('" + cls_SalsePoints.view_getAllSalse().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewAccountsBranshes'))  BEGIN      EXECUTE('" + cls_string.vewAccountsBranshes.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewImportFromBrock'))  BEGIN      EXECUTE('" + cls_string.vewImportFromBrock.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewMain'))  BEGIN      EXECUTE('" + cls_string.vewMain.Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'view_allProducts'))  BEGIN      EXECUTE('" + cls_SalsePoints.view_allProducts().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'view_salseBills'))  BEGIN      EXECUTE('" + cls_SalsePoints.view_salseBills().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vew_StorageRpt'))  BEGIN      EXECUTE('" + cls_SalsePoints.vew_StorageRpt().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vew_justMardodat'))  BEGIN      EXECUTE('" + cls_SalsePoints.vew_justMardodat().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'view_getAllStoragesDetails'))  BEGIN      EXECUTE('" + cls_SalsePoints.view_getAllStoragesDetails().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'view_BillsDetails'))  BEGIN      EXECUTE('" + cls_SalsePoints.view_BillsDetails().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewbrockens_FromMored'))  BEGIN       EXECUTE('" + cls_string.vewbrockens_FromMored.Replace("'", "''") + "');                     END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewStorageinventory'))  BEGIN      EXECUTE('" + cls_string.vewStorageinventory.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewBuysGolds'))  BEGIN      EXECUTE('" + cls_string.vewBuysGolds.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewBuysGoldsAjel'))  BEGIN      EXECUTE('" + cls_string.vewBuysGoldsAjel.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewFirstAmountGolds'))  BEGIN      EXECUTE('" + cls_string.vewFirstAmountGolds.Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewExportIntoBrocken'))  BEGIN      EXECUTE('" + cls_string.vewExportIntoBrocken.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'viewMardodat'))  BEGIN      EXECUTE('" + cls_string.viewMardodat.Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewImportAjel'))  BEGIN      EXECUTE('" + cls_string.vewImportAjel.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewImportGolds'))  BEGIN      EXECUTE('" + cls_string.vewImportGolds.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewSalse'))  BEGIN      EXECUTE('" + cls_string.vewSalse.Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewSalseAjel'))  BEGIN      EXECUTE('" + cls_string.vewSalseAjel.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewBrockens'))  BEGIN      EXECUTE('" + cls_string.vewBrockens.Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewExportBrocken'))  BEGIN      EXECUTE('" + cls_string.vewExportBrocken.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'vewEx_Deff'))  BEGIN      EXECUTE('" + cls_string.vewEx_Deff.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_getProducts'))  BEGIN      EXECUTE('drop procedure sp_getProducts');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'proc_Professor'))  BEGIN      EXECUTE('drop procedure proc_Professor');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_EditSellBuyCurrency2'))  BEGIN      EXECUTE('drop procedure sp_EditSellBuyCurrency2');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddSellbuycurrency2'))  BEGIN      EXECUTE('drop procedure sp_AddSellbuycurrency2');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddTransfers'))  BEGIN      EXECUTE('drop procedure sp_AddTransfers');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_EditeTransfers'))  BEGIN      EXECUTE('drop procedure sp_EditeTransfers');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'ProductsGroup_procedure'))  BEGIN      EXECUTE('drop procedure ProductsGroup_procedure');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_get_TotalBuyProduct_Products'))  BEGIN      EXECUTE('drop procedure sp_get_TotalBuyProduct_Products');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_login'))  BEGIN      EXECUTE('drop procedure sp_login');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddReciveFound'))  BEGIN      EXECUTE('drop procedure sp_AddReciveFound');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_Add_EditeStorageiventory'))  BEGIN      EXECUTE('drop procedure sp_Add_EditeStorageiventory');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddSpeandingFound'))  BEGIN      EXECUTE('drop procedure sp_AddSpeandingFound');                   END; ");
					resul = Requests.setDataWithTransaction("IF (EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_get_TotalProducts'))  BEGIN      EXECUTE('drop procedure sp_get_TotalProducts');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_getProducts'))  BEGIN      EXECUTE('" + cls_string.sp_getProducts.Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'proc_Professor'))  BEGIN      EXECUTE('" + cls_SalsePoints.proc_Professor().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_EditSellBuyCurrency2'))  BEGIN      EXECUTE('" + cls_SalsePoints.sp_EditSellBuyCurrency2().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddSellbuycurrency2'))  BEGIN      EXECUTE('" + cls_SalsePoints.sp_AddSellbuycurrency2().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddTransfers'))  BEGIN      EXECUTE('" + cls_SalsePoints.sp_AddTransfers().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_EditeTransfers'))  BEGIN      EXECUTE('" + cls_SalsePoints.sp_EditeTransfers().Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_Add_EditeStorageiventory'))  BEGIN      EXECUTE('" + cls_string.sp_Add_EditeStorageiventory.Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_get_TotalProducts'))  BEGIN      EXECUTE('" + cls_string.sp_get_TotalProducts.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'ProductsGroup_procedure'))  BEGIN      EXECUTE('" + cls_string.ProductsGroup_procedure().Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_get_TotalBuyProduct_Products'))  BEGIN      EXECUTE('" + cls_string.sp_get_TotalBuyProduct_Products.Replace("'", "''") + "');                   END; ");
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_login'))  BEGIN      EXECUTE('" + cls_string.sp_login().Replace("'", "''") + "');    END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddReciveFound'))  BEGIN      EXECUTE('" + cls_string.sp_AddReciveFound.Replace("'", "''") + "');                   END; ");
					test++;
					resul = Requests.setDataWithTransaction("IF (NOT EXISTS (SELECT 1 FROM sysobjects WHERE name = 'sp_AddSpeandingFound'))  BEGIN      EXECUTE('" + cls_string.sp_AddSpeandingFound.Replace("'", "''") + "');                   END; ");
					test++;
					insertStorageValues();
					resul = Requests.setDataWithTransaction("insert into tbl_fristSittings905 values(" + test + ")");
					DataTable dataTable2 = new DataTable();
					dataTable2 = Requests.getData("select groupID from tbl_PermissionsGroup_users where userID=" + clsSettings.userID);
					if (dataTable2.Rows.Count > 0)
					{
						Program.Perm_groupID = Convert.ToInt32(dataTable2.Rows[0][0].ToString());
					}
					resul = Requests.setDataWithTransaction("IF (EXISTS (select 1 from sysobjects where name='IX_tbl_tbl_ProductsAll'))  BEGIN   EXECUTE('alter table tbl_ProductsAll drop IX_tbl_tbl_ProductsAll') end;");
				}
				resul = Requests.setDataWithTransaction("delete from tblEntries where (select count(tblEntriesDetails.ParentID) from tblEntriesDetails where tblEntries.id=tblEntriesDetails.parentID)=0");
				cls_gets.the_ProductsIDs = "(select id from tbl_ProductsAll)";
				cls_gets.UpdateStatues();
				getNewT();
			}
			catch
			{
			}
		}

		private static void insertStorageValues()
		{
			try
			{
				dtC = new DataTable();
				dtC = Requests.getData("select * from tbl_GoldsStorage");
				if (dtC.Rows.Count > 0)
				{
					for (int i = 0; i < dtC.Rows.Count; i++)
					{
						quiery = "insert into tbl_AllStorages values(" + dtC.Rows[i]["storageID"].ToString() + "," + dtC.Rows[i]["billID"].ToString() + ",'" + dtC.Rows[i]["barcode"].ToString() + "'," + dtC.Rows[i]["productID"].ToString() + ",convert(float," + dtC.Rows[i]["wazn"].ToString() + "),convert(float," + dtC.Rows[i]["waznF"].ToString() + ")," + dtC.Rows[i]["quintity"].ToString() + ",'" + dtC.Rows[i]["earType"].ToString() + "'," + dtC.Rows[i]["DocID"].ToString() + ",5)";
						resul = Requests.setDataWithTransaction("IF (NOT EXISTS (select id from tbl_AllStorages  where storageID=" + dtC.Rows[i]["StorageID"].ToString() + " and billID=" + dtC.Rows[i]["billID"].ToString() + " and productID=" + dtC.Rows[i]["productID"].ToString() + " and entryID=" + dtC.Rows[i]["DocID"].ToString() + ")) begin EXECUTE('" + quiery.Replace("'", "''") + "'); end;");
						test++;
					}
				}
				dtC = new DataTable();
				dtC = Requests.getData("select * from tbl_GoldsStorageIN");
				if (dtC.Rows.Count > 0)
				{
					for (int j = 0; j < dtC.Rows.Count; j++)
					{
						quiery = "insert into tbl_AllStorages values(" + dtC.Rows[j]["storageID"].ToString() + "," + dtC.Rows[j]["billID"].ToString() + ",'" + dtC.Rows[j]["barcode"].ToString() + "'," + dtC.Rows[j]["productID"].ToString() + ",-1*convert(float," + dtC.Rows[j]["wazn"].ToString() + "),-1*convert(float," + dtC.Rows[j]["waznF"].ToString() + "),-1*" + dtC.Rows[j]["quintity"].ToString() + ",'" + dtC.Rows[j]["earType"].ToString() + "'," + dtC.Rows[j]["DocID"].ToString() + ",5)";
						resul = Requests.setDataWithTransaction("IF (NOT EXISTS (select id from tbl_AllStorages  where storageID=" + dtC.Rows[j]["StorageID"].ToString() + " and billID=" + dtC.Rows[j]["billID"].ToString() + " and productID=" + dtC.Rows[j]["productID"].ToString() + " and entryID=" + dtC.Rows[j]["DocID"].ToString() + ")) begin EXECUTE('" + quiery.Replace("'", "''") + "'); end;");
						test++;
					}
				}
			}
			catch
			{
			}
		}
	}
}
